using System.Text.Json;
using System.Text.Json.Nodes;
using LootGoblin.Services;
using Xunit;

namespace LootGoblin.Tests;

public sealed class BossModPresetServiceTests
{
    private static readonly string PresetDirectory = Path.Combine(AppContext.BaseDirectory, "data", "bm");

    [Fact]
    public void BmrUsesGmcPresetAndReactivatesItWithoutOverwriting()
    {
        const string name = "passive - ranged";
        var published = File.ReadAllText(Path.Combine(PresetDirectory, name + ".json"))
            .Replace("BossMod.Autorotation.MiscAI.StayWithinLeylines", "BMRVariantModulePack.Autorotation.StayWithinLeylines");
        var ipc = new FakeIpc { UsesPublishedBmrPresets = true, Active = name, Ai = name };
        ipc.Presets[name] = published;
        var service = new BossModPresetService(PresetDirectory, ipc);

        Assert.False(service.PreparePassive(25, out var detail));
        Assert.Empty(ipc.Calls);

        ipc.IsGmcSuiteReady = true;
        Assert.True(service.PreparePassive(25, out detail), detail);
        Assert.Equal(new[] { "Active " + name }, ipc.Calls);
        Assert.Equal(published, ipc.Presets[name]);
    }

    [Theory]
    [InlineData(6u)]
    [InlineData(24u)]
    [InlineData(28u)]
    [InlineData(33u)]
    [InlineData(40u)]
    public void HealerFactoryPresetUsesRegisteredDhogRotation(uint job)
    {
        var ipc = new FakeIpc();
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.True(service.Prepare(job, true, out var detail), detail);
        using var preset = JsonDocument.Parse(ipc.Presets["FRENRIDER - RANGED"]);
        Assert.True(preset.RootElement.GetProperty("Modules").TryGetProperty(BossModPresetService.HealerModuleForJob(job)!, out _));
        Assert.DoesNotContain(preset.RootElement.GetProperty("Modules").EnumerateObject(),
            module => module.Name is "BossMod.Autorotation.xan.WHM" or "BossMod.Autorotation.xan.SCH"
                or "BossMod.Autorotation.xan.AST" or "BossMod.Autorotation.xan.SGE" or "BossMod.Autorotation.xan.HealerAI");
    }

    [Fact]
    public void MissingDhogRotationWarnsBeforeChangingProviderState()
    {
        var ipc = new FakeIpc { MissingRotation = BossModPresetService.HealerModuleForJob(24) };
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.False(service.Prepare(24, true, out var detail));
        Assert.Contains("Could not find God Mod Companion rotations", detail);
        Assert.Empty(ipc.Calls);
        Assert.True(service.PreparePassive(24, out _));
    }

    [Fact]
    public void SilentlyDroppedDhogModuleDoesNotEnableCombat()
    {
        var ipc = new FakeIpc { DroppedRotation = BossModPresetService.HealerModuleForJob(24) };
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.False(service.Prepare(24, true, out var detail));
        Assert.Contains("Could not find God Mod Companion rotations", detail);
        Assert.Null(ipc.Active);
        Assert.Equal(string.Empty, ipc.Ai);
    }

    [Fact]
    public void SilentlyDroppedDamageModuleDoesNotEnableCombat()
    {
        var ipc = new FakeIpc { DroppedRotation = "BossMod.Autorotation.xan.BLM" };
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.False(service.Prepare(25, true, out var detail));
        Assert.Contains("did not retain its exact modules and strategies", detail);
        Assert.Null(ipc.Active);
        Assert.Equal(string.Empty, ipc.Ai);
    }

    [Fact]
    public void SilentlyChangedDamageStrategyDoesNotEnableCombat()
    {
        var ipc = new FakeIpc { ChangedStrategy = true };
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.False(service.Prepare(25, true, out var detail));
        Assert.Contains("did not retain its exact modules and strategies", detail);
        Assert.Null(ipc.Active);
        Assert.Equal(string.Empty, ipc.Ai);
    }

    [Fact]
    public void ResettingHostRequiresFreshPresetInstallation()
    {
        var ipc = new FakeIpc();
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.True(service.PreparePassive(25, out var detail), detail);
        Assert.True(service.Refresh(out detail, install: false), detail);
        ipc.Presets.Clear();
        ipc.Active = null;
        ipc.Ai = string.Empty;
        Assert.True(service.PreparePassive(25, out detail), detail);
        Assert.Equal(BossModPresetService.PackagedNames.Length * 2, ipc.Created.Count);
    }

    [Theory]
    [InlineData(19u, "FRENRIDER - TANK")]
    [InlineData(20u, "FRENRIDER - MELEE")]
    [InlineData(24u, "FRENRIDER - RANGED")]
    public void FactoryBmrCommandsSelectPresetsWithNativeDamageModules(uint job, string name)
    {
        var ipc = new FakeIpc();
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.True(service.Prepare(job, LandingCommandDefaults.UsesBmrRotation(LandingCommandDefaults.Values), out var detail), detail);
        Assert.Equal(name, ipc.Ai);
        Assert.Equal(name, ipc.Active);
        using var definition = JsonDocument.Parse(ipc.Presets[name]);
        Assert.Contains(definition.RootElement.GetProperty("Modules").EnumerateObject(),
            module => module.Name.StartsWith("BossMod.Autorotation.xan.", StringComparison.Ordinal));
    }

    [Fact]
    public void CustomExternalRotationCommandsRetainTheMovementOnlyPreset()
    {
        var commands = LandingCommandDefaults.Values.ToArray();
        commands[0] = "/rotation Auto";
        var ipc = new FakeIpc();
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.True(service.Prepare(24, LandingCommandDefaults.UsesBmrRotation(commands), out var detail), detail);
        Assert.Equal("passive - ranged", ipc.Active);
    }

    [Theory]
    [InlineData(19u, "passive - tank")]
    [InlineData(37u, "passive - tank")]
    [InlineData(20u, "passive - melee")]
    [InlineData(41u, "passive - melee")]
    [InlineData(43u, "passive - melee")]
    [InlineData(24u, "passive - ranged")]
    [InlineData(42u, "passive - ranged")]
    public void FreshSetupInstallsSixAndSelectsBothAiAndRuntimeForTheJob(uint job, string name)
    {
        var ipc = new FakeIpc();
        var service = new BossModPresetService(PresetDirectory, ipc);

        Assert.True(service.PreparePassive(job, out var detail), detail);
        Assert.Equal(6, ipc.Created.Count);
        Assert.Equal(BossModPresetService.PackagedNames, ipc.Created);
        Assert.Equal(name, ipc.Ai);
        Assert.Equal(name, ipc.Active);
        Assert.True(ipc.Calls.IndexOf("AI " + name) < ipc.Calls.IndexOf("Active " + name));
    }

    [Fact]
    public void RefreshReplacesStaleDefinitionsAndRebindsPreviousSelections()
    {
        var ipc = new FakeIpc { Active = "passive - tank", Ai = "passive - tank" };
        foreach (var name in BossModPresetService.PackagedNames)
            ipc.Presets[name] = JsonSerializer.Serialize(new { Name = name, Modules = new Dictionary<string, object>() });
        ipc.Presets["Custom"] = "custom untouched";
        var service = new BossModPresetService(PresetDirectory, ipc);

        Assert.True(service.Refresh(out var detail), detail);
        Assert.Equal(6, ipc.Created.Count);
        Assert.Equal("passive - tank", ipc.Active);
        Assert.Equal("passive - tank", ipc.Ai);
        Assert.Equal("custom untouched", ipc.Presets["Custom"]);
        using var definition = JsonDocument.Parse(ipc.Presets["passive - tank"]);
        Assert.True(definition.RootElement.GetProperty("Modules").TryGetProperty(
            "BossMod.Autorotation.MiscAI.StayCloseToTarget", out var range));
        Assert.Equal("2.3", range[0].GetProperty("Option").GetString());
        Assert.Contains("AI passive - tank", ipc.Calls);
    }

    [Fact]
    public void NewJobAndCombatRestartSelectWithoutReinstallingDefinitions()
    {
        var ipc = new FakeIpc();
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.True(service.PreparePassive(19, out _));
        ipc.Active = null; // /bmrai off clears BMR's runtime preset between combats.

        Assert.True(service.PreparePassive(19, out var detail), detail);
        Assert.Equal("passive - tank", ipc.Active);
        Assert.True(service.PreparePassive(20, out detail), detail);
        Assert.Equal("passive - melee", ipc.Active);
        Assert.Equal("passive - melee", ipc.Ai);
        Assert.Equal(6, ipc.Created.Count);
    }

    [Theory]
    [InlineData(0u)]
    [InlineData(16u)]
    [InlineData(999u)]
    public void UnknownOrGatheringJobCannotSelectRangedOrWritePresets(uint job)
    {
        var ipc = new FakeIpc();
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.False(service.PreparePassive(job, out _));
        Assert.Empty(ipc.Calls);
    }

    [Fact]
    public void MissingBundleDoesNotDeleteExistingDefinitions()
    {
        var ipc = new FakeIpc { Active = "Custom", Ai = "Custom" };
        var service = new BossModPresetService(Path.Combine(PresetDirectory, "missing"), ipc);
        Assert.False(service.Refresh(out var detail));
        Assert.Contains("failed", detail);
        Assert.Empty(ipc.Calls);
        Assert.Equal("Custom", ipc.Active);
        Assert.Equal("Custom", ipc.Ai);
    }

    [Fact]
    public void RejectedInstallationCannotReportPrepared()
    {
        const string preset = "FRENRIDER - RANGED";
        const string saved = """{"Name":"FRENRIDER - RANGED","Modules":{}}""";
        var ipc = new FakeIpc { RejectCreate = preset, Active = preset, Ai = preset };
        ipc.Presets[preset] = saved;
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.False(service.Prepare(24, true, out var detail));
        Assert.Contains("incomplete", detail);
        Assert.Equal(preset, ipc.Active);
        Assert.Equal(preset, ipc.Ai);
        Assert.Equal(saved, ipc.Presets[preset]);
    }

    [Fact]
    public void UnconfirmedAiSelectionDoesNotActivateRuntime()
    {
        var ipc = new FakeIpc { IgnoreAiSelection = true };
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.False(service.PreparePassive(20, out var detail));
        Assert.Contains("AI preset", detail);
        Assert.Null(ipc.Active);
        Assert.DoesNotContain("Active passive - melee", ipc.Calls);
    }

    [Fact]
    public void RejectedRuntimeSelectionCannotReportPrepared()
    {
        var ipc = new FakeIpc { RejectActive = true };
        var service = new BossModPresetService(PresetDirectory, ipc);
        Assert.False(service.PreparePassive(20, out var detail));
        Assert.Contains("active preset", detail);
    }

    private sealed class FakeIpc : IBossModPresetIpc
    {
        internal readonly Dictionary<string, string> Presets = [];
        internal readonly List<string> Created = [];
        internal readonly List<string> Calls = [];
        internal string? Active;
        internal string Ai = string.Empty;
        internal string? RejectCreate;
        internal bool IgnoreAiSelection;
        internal bool RejectActive;
        internal string? MissingRotation;
        internal string? DroppedRotation;
        internal bool ChangedStrategy;

        public bool UsesPublishedBmrPresets { get; init; }
        public bool IsGmcSuiteReady { get; set; }

        public bool IsRotationModuleAvailable(string moduleName) => moduleName != MissingRotation;

        public string? GetPreset(string name) => Presets.GetValueOrDefault(name);
        public bool CreatePreset(string json)
        {
            using var definition = JsonDocument.Parse(json);
            var name = definition.RootElement.GetProperty("Name").GetString()!;
            Calls.Add("Create " + name);
            if (name == RejectCreate) return false;
            if (DroppedRotation != null)
            {
                var parsed = JsonNode.Parse(json)!;
                parsed["Modules"]!.AsObject().Remove(DroppedRotation);
                json = parsed.ToJsonString();
            }
            if (ChangedStrategy)
            {
                var parsed = JsonNode.Parse(json)!;
                if (parsed["Modules"]!["BossMod.Autorotation.xan.BLM"] is JsonArray { Count: > 0 } strategies
                    && strategies[0] is JsonObject strategy)
                    strategy["Option"] = "Changed";
                json = parsed.ToJsonString();
            }
            Presets[name] = json;
            Created.Add(name);
            return true;
        }
        public string? GetActivePreset() => Active;
        public bool SetActivePreset(string name)
        {
            Calls.Add("Active " + name);
            if (RejectActive || !Presets.ContainsKey(name)) return false;
            Active = name;
            return true;
        }
        public string GetAiPreset() => Ai;
        public void SetAiPreset(string name)
        {
            Calls.Add("AI " + name);
            if (!IgnoreAiSelection) Ai = Presets.ContainsKey(name) ? name : string.Empty;
        }
    }
}
