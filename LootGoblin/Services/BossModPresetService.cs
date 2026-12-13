using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LootGoblin.Services;

internal interface IBossModPresetIpc
{
    bool UsesPublishedBmrPresets => false;
    bool IsGmcSuiteReady => false;
    bool IsRotationModuleAvailable(string moduleName);
    string? GetPreset(string name);
    bool CreatePreset(string json);
    string? GetActivePreset();
    bool SetActivePreset(string name);
    string GetAiPreset();
    void SetAiPreset(string name);
}

/// <summary>Selects FrenRider presets for BossMod combat or external-rotation movement.</summary>
internal sealed class BossModPresetService(string directory, IBossModPresetIpc ipc)
{
    internal static readonly string[] PackagedNames =
    [
        "FRENRIDER - TANK", "FRENRIDER - MELEE", "FRENRIDER - RANGED",
        "passive - tank", "passive - melee", "passive - ranged",
    ];

    private bool installed;

    internal static string? HealerModuleForJob(uint jobId) => jobId switch
    {
        6 or 24 => "BMRVariantModulePack.Autorotation.Dhog.DhogWHM",
        28 => "BMRVariantModulePack.Autorotation.Dhog.DhogSCH",
        33 => "BMRVariantModulePack.Autorotation.Dhog.DhogAST",
        40 => "BMRVariantModulePack.Autorotation.Dhog.DhogSGE",
        _ => null,
    };

    internal static string? PassivePresetForJob(uint jobId) => jobId switch
    {
        1 or 3 or 19 or 21 or 32 or 37 => "passive - tank",
        2 or 4 or 20 or 22 or 29 or 30 or 34 or 39 or 41 or 43 => "passive - melee",
        5 or 6 or 7 or 23 or 24 or 25 or 26 or 27 or 28 or 31 or 33 or 35 or 36 or 38 or 40 or 42 => "passive - ranged",
        _ => null,
    };

    internal bool Refresh(out string detail, bool install = true)
    {
        installed = false;
        if (!install)
        {
            detail = string.Empty;
            return true;
        }
        try
        {
            if (ipc.UsesPublishedBmrPresets)
            {
                installed = ipc.IsGmcSuiteReady;
                detail = installed ? "Using GMC's BossMod Reborn presets."
                    : "God Mod Companion must finish loading its presets for this BossMod Reborn version.";
                return installed;
            }

            // Read all six files before replacing any definitions. An incomplete bundle must not delete presets.
            var presets = new List<(string Name, string Json)>();
            foreach (var name in PackagedNames)
            {
                var json = File.ReadAllText(Path.Combine(directory, name + ".json"));
                using var document = JsonDocument.Parse(json);
                if (!document.RootElement.TryGetProperty("Name", out var value)
                    || value.ValueKind != JsonValueKind.String || value.GetString() != name
                    || !document.RootElement.TryGetProperty("Modules", out var modules)
                    || modules.ValueKind != JsonValueKind.Object)
                {
                    detail = $"Packaged BossMod preset '{name}' is invalid.";
                    return false;
                }
                presets.Add((name, json));
            }

            var previousActive = ipc.GetActivePreset();
            var previousAi = ipc.GetAiPreset();
            var failures = new List<string>();
            foreach (var preset in presets)
            {

                // Native overwrite updates the existing preset without clearing it before the write can succeed.
                if (!ipc.CreatePreset(preset.Json))
                    failures.Add(preset.Name);
                else if (previousActive == preset.Name && !ipc.SetActivePreset(preset.Name))
                    failures.Add(preset.Name + " (active selection)");
            }

            // Rebind the host's saved AI selection to the newly created object, rather than its deleted definition.
            if (!string.IsNullOrEmpty(previousAi))
            {
                ipc.SetAiPreset(previousAi);
                if (ipc.GetAiPreset() != previousAi)
                    failures.Add("previous AI selection");
            }
            if (!string.IsNullOrEmpty(previousActive) && ipc.GetActivePreset() != previousActive)
            {
                if (!ipc.SetActivePreset(previousActive) || ipc.GetActivePreset() != previousActive)
                    failures.Add("previous active selection");
            }
            installed = failures.Count == 0;
            detail = installed ? "Six packaged BossMod presets refreshed."
                : $"BossMod preset refresh incomplete: {string.Join(", ", failures)}.";
            return installed;
        }
        catch (Exception ex)
        {
            detail = $"BossMod preset refresh failed: {ex.Message}";
            return false;
        }
    }

    internal bool PreparePassive(uint jobId, out string detail)
        => Prepare(jobId, false, out detail);

    internal bool Prepare(uint jobId, bool useBmrRotation, out string detail)
    {
        var name = PassivePresetForJob(jobId);
        if (name != null && useBmrRotation)
            name = "FRENRIDER - " + name["passive - ".Length..].ToUpperInvariant();
        if (name is null)
        {
            detail = $"No BossMod combat preset for class/job {jobId}.";
            return false;
        }
        var healerModule = useBmrRotation ? HealerModuleForJob(jobId) : null;
        if (healerModule != null && !ipc.IsRotationModuleAvailable(healerModule))
        {
            detail = "Could not find God Mod Companion rotations for the equipped healer.";
            return false;
        }
        if (!installed && !Refresh(out detail))
            return false;
        try
        {
            var loadedPreset = ipc.GetPreset(name);
            if (loadedPreset is null)
            {
                detail = $"BossMod preset '{name}' is unavailable.";
                return false;
            }
            using var actual = JsonDocument.Parse(loadedPreset);
            using var expected = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, name + ".json")));
            if (healerModule != null)
            {
                // A host can accept a preset while dropping unregistered modules or strategies.
                if (!actual.RootElement.GetProperty("Modules").TryGetProperty(healerModule, out var actualModule)
                    || !expected.RootElement.GetProperty("Modules").TryGetProperty(healerModule, out var expectedModule)
                    || !JsonElement.DeepEquals(actualModule, expectedModule))
                {
                    detail = "Could not find God Mod Companion rotations with the expected healer strategies in the loaded preset.";
                    return false;
                }
            }
            if (!ipc.UsesPublishedBmrPresets && (!actual.RootElement.TryGetProperty("Modules", out var actualModules)
                || !JsonElement.DeepEquals(actualModules, expected.RootElement.GetProperty("Modules"))))
            {
                detail = $"BossMod preset '{name}' did not retain its exact modules and strategies.";
                return false;
            }
            if (ipc.GetAiPreset() != name)
                ipc.SetAiPreset(name);
            if (ipc.GetAiPreset() != name)
            {
                detail = $"BossMod AI preset '{name}' could not be confirmed.";
                return false;
            }
            if (((ipc.UsesPublishedBmrPresets || ipc.GetActivePreset() != name) && !ipc.SetActivePreset(name))
                || ipc.GetActivePreset() != name)
            {
                detail = $"BossMod active preset '{name}' could not be confirmed.";
                return false;
            }
            detail = $"BossMod AI and active preset '{name}' confirmed for class/job {jobId}.";
            return true;
        }
        catch (Exception ex)
        {
            detail = $"BossMod preset preparation failed: {ex.Message}";
            return false;
        }
    }
}
