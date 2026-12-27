using System;
using System.Numerics;
using Dalamud.Interface.Windowing;
using Dalamud.Bindings.ImGui;
using LootGoblin.Models;
using LootGoblin.Services;
using AethertekUI;

namespace LootGoblin.Windows;

public class AlexandriteMapWindow : Window, IDisposable
{
    private readonly AethertekUI.Dalamud.MaterialWindowMotion windowMotion = new();
    private bool materialBackdropStylePushed;
    private readonly AethertekUI.Dalamud.MaterialWindowLock movementLock = new();
    private const uint MysteriousMapItemId = AlexandritePolicy.MysteriousMapItemId;

    private static readonly Vector4 ColorGreen = new(0.3f, 1f, 0.3f, 1f);
    private static readonly Vector4 ColorRed = new(1f, 0.3f, 0.3f, 1f);
    private static readonly Vector4 ColorYellow = new(1f, 1f, 0.3f, 1f);
    private static readonly Vector4 ColorGrey = new(0.5f, 0.5f, 0.5f, 1f);
    private static readonly Vector4 ColorCyan = new(0.3f, 1f, 1f, 1f);

    private readonly Plugin plugin;
    private int runCount = 1;

    public AlexandriteMapWindow(Plugin plugin)
        : base("Alexandrite Maps##AlexandriteMapWindow")
    {
        this.plugin = plugin;
        runCount = plugin.Configuration.AlexandriteRunCount;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(340, 300),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue),
        };
        Size = new Vector2(440, 440);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    public void Dispose() { }

    public override void PreDraw()
    {
        if (LootGoblinPresentation.HasMaterial || plugin.BackgroundBlurEnabled)
        {
            // The native Begin spans owner hooks, so restore this colour at content entry or skipped PostDraw.
            ImGui.PushStyleColor(ImGuiCol.WindowBg, Vector4.Zero);
            materialBackdropStylePushed = true;
        }
        windowMotion.Prepare(this, reducedMotion: !plugin.Configuration.UiStylingEnabled, roundedCorners: plugin.Configuration.UiStylingEnabled);
        movementLock.Apply(this, plugin.Configuration.UiWindowsLocked);
    }

    public override void PostDraw()
    {
        movementLock.Restore(this);
        windowMotion.Restore(this);
        if (materialBackdropStylePushed)
        {
            ImGui.PopStyleColor();
            materialBackdropStylePushed = false;
        }
        UiGui.ImageTitleWithStatus(this, UiText.T("Alexandrite Maps"), plugin.OriginalIcon, plugin.TitlebarStatus());
    }

    public override void Draw()
    {
        if (materialBackdropStylePushed)
        {
            ImGui.PopStyleColor();
            materialBackdropStylePushed = false;
        }
        windowMotion.DrawChrome();
        plugin.DrawWindowBackdrop(this);
        using var structuralBackgrounds = MaterialSkin.StructuralBackgroundStyle();
        UiGui.TitleWithButtons("Alexandrite Maps", UiText.T("Alexandrite Maps"), this, MaterialIcon.Crystal);
        using var controls = MaterialControls.Push(LootGoblinPresentation.Controls(plugin.Configuration.UiCompact ? 30 : 36));
        var sm = plugin.StateManager;
        var isRunning = sm.State == BotState.AlexandriteFarming;
        var isBusy = sm.State != BotState.Idle && sm.State != BotState.Error && sm.State != BotState.Completed;
        var isLoggedIn = Plugin.ClientState.IsLoggedIn;
        var poetics = isLoggedIn ? GameHelpers.GetCurrentPoetics() : 0;
        var inventoryMapCount = isLoggedIn ? GameHelpers.GetInventoryItemCount(MysteriousMapItemId) : 0;
        var hasActiveMysteriousMap = isLoggedIn && HasActiveMysteriousMap();
        var runLimit = AlexandritePolicy.EvaluateRunLimit(
            runCount,
            inventoryMapCount,
            hasActiveMysteriousMap,
            poetics);

        if (isLoggedIn)
        {
            ImGui.BeginGroup();
            DrawLabel("Poetics: ");
            var poeticsColor = poetics >= AlexandritePolicy.PoeticsPerMysteriousMap ? ColorGreen : ColorRed;
            UiGui.TextColored(poeticsColor, UiText.F($"{poetics}/2000"));
            ImGui.EndGroup();

            SameLineFor("Maps in inventory: ");
            ImGui.BeginGroup();
            DrawLabel("Maps in inventory: ");
            UiGui.TextColored(inventoryMapCount > 0 ? ColorGreen : ColorGrey, UiText.F($"{inventoryMapCount}"));
            ImGui.EndGroup();

            SameLineFor("Active map: ");
            ImGui.BeginGroup();
            DrawLabel("Active map: ");
            UiGui.TextColored(hasActiveMysteriousMap ? ColorGreen : ColorGrey, hasActiveMysteriousMap ? "yes" : "no");
            ImGui.EndGroup();
        }
        else
        {
            UiGui.TextColored(ColorGrey, "Log in to see Poetics.");
        }

        ImGui.Spacing();
        ImGui.Separator();
        var runEditorWidth = Math.Min(
            Math.Max(100 * MaterialTheme.Metrics.Scale, UiGui.IntMinimum(int.MaxValue)),
            ImGui.GetContentRegionAvail().X);
        var runProgress = UiText.F($"{sm.AlexandriteRunsCompleted} done, {sm.AlexandriteRunsRemaining} remaining");
        ImGui.BeginGroup();
        DrawLabel("Runs: ");
        if (!isRunning)
        {
            ImGui.SetNextItemWidth(runEditorWidth);
            UiGui.InputInt("##runcount", ref runCount);
            runLimit = AlexandritePolicy.EvaluateRunLimit(
                runCount,
                inventoryMapCount,
                hasActiveMysteriousMap,
                poetics);
            runCount = runLimit.RequestedRuns;
        }
        else
        {
            UiGui.TextColored(ColorCyan, runProgress);
        }
        ImGui.EndGroup();

        var runnable = UiText.F($"{runLimit.MaxRunnableRuns}");
        SameLineFor("Runnable: ", MaterialText.Measure(runnable).X);
        ImGui.BeginGroup();
        DrawLabel("Runnable: ");
        UiGui.TextColored(runLimit.CanStart ? ColorGreen : ColorRed, runnable);
        ImGui.EndGroup();

        var status = isRunning || sm.State == BotState.Error ? sm.StateDetail : "Idle";
        var statusColor = isRunning ? ColorCyan : sm.State == BotState.Error ? ColorRed : ColorGrey;
        SameLineFor("Status: ", MaterialText.Measure(UiText.T(status)).X);
        ImGui.BeginGroup();
        DrawLabel("Status: ");
        UiGui.TextColored(statusColor, status);
        ImGui.EndGroup();

        if (isLoggedIn)
        {
            UiGui.TextColored(
                ColorGrey,
                UiText.F($"{runLimit.InventoryMapCount} inventory + {runLimit.ActiveMapCount} active + {runLimit.PurchasableMapCount} from Poetics"));
        }

        ImGui.Spacing();

        // Start / Stop
        if (isRunning)
        {
            if (UiGui.Button("Stop##alexstop", new Vector2(-1, (plugin.Configuration.UiCompact ? 36 : 40) * MaterialTheme.Metrics.Scale), MaterialIcon.Stop))
            {
                sm.Stop("alexandrite-window:stop");
            }
        }
        else
        {
            var startDisabled = isBusy || !runLimit.CanStart;
            if (startDisabled)
                ImGui.BeginDisabled();

            ImGui.PushStyleColor(ImGuiCol.Button, MaterialTheme.Current.Colors.PrimaryContainer);
            if (UiGui.Button("Start##alexstart", new Vector2(-1, (plugin.Configuration.UiCompact ? 36 : 40) * MaterialTheme.Metrics.Scale), MaterialIcon.Play))
            {
                runLimit = AlexandritePolicy.EvaluateRunLimit(
                    runCount,
                    inventoryMapCount,
                    hasActiveMysteriousMap,
                    poetics);
                runCount = runLimit.RequestedRuns;
                plugin.Configuration.AlexandriteRunCount = runLimit.RequestedRuns;
                plugin.Configuration.Save();
                sm.StartAlexandriteFarming(runLimit.RequestedRuns);
            }
            ImGui.PopStyleColor();

            if (startDisabled)
                ImGui.EndDisabled();
        }

        ImGui.Spacing();
        LootGoblinPresentation.AccentRule();
        UiGui.TextWrapped("Buys Mysterious Maps from Auriana in Revenant's Toll (75 Poetics each), then runs each map automatically.");
    }

    private static void DrawLabel(string label)
        => MaterialText.TextColored(MaterialTheme.Current.Colors.OnSurfaceVariant, UiText.T(label).TrimEnd(' ', ':', '：'));

    private static void SameLineFor(string label, float valueWidth = 0)
    {
        var spacing = Math.Max(ImGui.GetStyle().ItemSpacing.X, 20 * MaterialTheme.Metrics.Scale);
        var width = Math.Max(MaterialText.Measure(UiText.T(label)).X, valueWidth);
        var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
        if (ImGui.GetItemRectMax().X + spacing + width <= right)
            ImGui.SameLine(0, spacing);
    }

    private bool HasActiveMysteriousMap()
        => plugin.InventoryService.TryFindTreasureMapKeyItem(out var keyItem) &&
           keyItem.KnownMapItemId == MysteriousMapItemId;
}
