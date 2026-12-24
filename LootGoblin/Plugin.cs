using Dalamud.Interface.ManagedFontAtlas;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.Command;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Interface.Windowing;
using Dalamud.Interface;
using Dalamud.Plugin.Services;
using ECommons;
using LootGoblin.IPC;
using LootGoblin.Models;
using LootGoblin.Services;
using LootGoblin.Windows;
using AethertekUI;
using AethertekUI.Dalamud;
using Dalamud.Interface.ImGuiFileDialog;
using Dalamud.Interface.Utility;
using Dalamud.Bindings.ImGui;
using System.Numerics;

namespace LootGoblin;

public sealed class Plugin : IDalamudPlugin
{
    private readonly System.Collections.Generic.Dictionary<Dalamud.Interface.Windowing.IWindow, AethertekUI.MaterialWindowOpacity> windowOpacities = new();
    private readonly AethertekUI.MaterialWindowOpacity fontStatusOpacity = new();
    private static Plugin? instance;
    internal static Plugin? Instance => instance;

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IPlayerState PlayerState { get; private set; } = null!;
    [PluginService] internal static IGameGui GameGui { get; private set; } = null!;
    [PluginService] internal static IObjectTable ObjectTable { get; private set; } = null!;
    [PluginService] internal static IPartyList PartyList { get; private set; } = null!;
    [PluginService] internal static ICondition Condition { get; private set; } = null!;
    [PluginService] internal static IChatGui ChatGui { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static ITargetManager TargetManager { get; private set; } = null!;
    [PluginService] internal static IToastGui ToastGui { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;

    internal Dalamud.Interface.Textures.TextureWraps.IDalamudTextureWrap OriginalIcon
        => TextureProvider.GetFromFile(System.IO.Path.Combine(
            PluginInterface.AssemblyLocation.DirectoryName ?? "", "icon.png")).GetWrapOrEmpty();
    [PluginService] internal static ISigScanner SigScanner { get; private set; } = null!;
    [PluginService] internal static IGameInteropProvider GameInteropProvider { get; private set; } = null!;
    [PluginService] internal static IDutyState DutyState { get; private set; } = null!;

    private const string CommandName = "/lootgoblin";
    private const string CommandAlias = "/lg";

    public Configuration Configuration { get; init; }
    private LootGoblinFonts uiFonts = null!;
    private MaterialTextHost shapedText = null!;
    private UiText uiText = null!;
    private MaterialTheme uiTheme = null!;
    private readonly MaterialWindowFold fontStatusFold = new();
    private readonly MaterialWindowDecorations fontStatusDecorations = new();
    private MaterialOptions<string> languageOptions = null!;
    private string appliedLanguage = "";
    private bool loadedMain;
    private uint appliedAccent;
    private Vector3 accentDraft;
    private MaterialColorSettings colorDraft = new();
    private MaterialColorSettings? appliedSavedColors;
    private MaterialColorSettings? appliedColors;
    private int checkedFontGeneration = -1;
    private int checkedHindiGeneration = -1;
    private bool fontIssueLogged;
    private MaterialGlassRenderer? backgroundGlass;
    private bool backgroundWasBlurred;
    private readonly FileDialogManager glassImagePicker = new();
    private bool backgroundImagePickerOpen;
    internal bool BackgroundBlurEnabled => Configuration.UiStylingEnabled &&
        Configuration.UiColors.HasBackgroundBlur(Configuration.UiColors.Mode);
    private MaterialUiSoundPlayer? uiSoundPlayer;
    private readonly Dictionary<Window, TitleBarButton> soundTitleButtons = new();
    internal MapGatherCharacterConfig ActiveMapGatherConfig { get; private set; } = new();
    internal ulong ActiveMapGatherContentId { get; private set; }
    internal string ActiveMapGatherCharacterKey { get; private set; } = string.Empty;
    internal DedicatedDiagnosticLog DedicatedDiagnosticLog { get; init; }

    public readonly WindowSystem WindowSystem = new("LootGoblin");
    private ConfigWindow ConfigWindow { get; init; }
    private MainWindow MainWindow { get; init; }
    public AlexandriteMapWindow AlexandriteMapWindow { get; init; }

    // Services
    public InventoryService InventoryService { get; init; }
    public MapDetectionService MapDetectionService { get; init; }
    public NavigationService NavigationService { get; init; }
    public PartyService PartyService { get; init; }
    public StateManager StateManager { get; init; }
    public ChestDetectionService ChestDetectionService { get; init; }
    public MapLocationDatabase MapLocationDatabase { get; init; }
    public TreasureMapLocationService TreasureMapLocationService { get; init; }
    public SpecialNavigationDatabase SpecialNavigationDatabase { get; init; }
    public AetherytePositionDatabase AetherytePositionDatabase { get; init; }
    public AdsStatusService AdsStatusService { get; init; }
    public AdsReflectionIpcService AdsReflectionIpcService { get; init; }
    public RetainerMapRetrievalService RetainerMapRetrievalService { get; init; }
    public FateSyncService FateSyncService { get; init; }
    public FoodService FoodService { get; init; }
    public JobSwitchService JobSwitchService { get; init; }
    public MapAllowanceService MapAllowanceService { get; init; }
    public GatherBuddyRebornService GatherBuddyRebornService { get; init; }
    public LootGoblinMapGatherIpcService MapGatherIpcService { get; init; }
    public LootGoblinMapRunIpcService MapRunIpcService { get; init; }

    // IPC
    public MapFlagService MapFlagService { get; init; }
    public VNavIPC VNavIPC { get; init; }
    public YesAlreadyIPC YesAlreadyIPC { get; init; }
    public EmptorIPC EmptorIPC { get; init; }
    public LifestreamIPC LifestreamIPC { get; init; }

    // Mount data
    public string[] MountNames { get; private set; } = Array.Empty<string>();
    public RotationPluginIPC RotationPluginIPC { get; init; }

    // TextAdvance dependency check
    public bool IsTextAdvanceAvailable => IsPluginLoaded("TextAdvance");
    public bool IsLifestreamAvailable => IsPluginLoaded("Lifestream", "Lifestream");
    public bool IsXaDatabaseAvailable => IsPluginLoaded("xadb", "XADatabase") || IsPluginLoaded("xadb", "XA Database");
    public bool IsXaSlaveAvailable => IsPluginLoaded("xaslave", "XASlave") || IsPluginLoaded("xaslave", "XA Slave");
    public bool IsMapPartyAssistAvailable => IsPluginLoaded("MapPartyAssist", "Map Party Assist");

    public List<string> DebugLog { get; } = new();
    private const int MaxDebugLogLines = 200;
    private DateTime lastAdsMissingToastAt = DateTime.MinValue;
    private DateTime lastLifestreamMissingToastAt = DateTime.MinValue;
    private DateTime lastDependencyRefreshAt = DateTime.MinValue;
    private IChatGui.OnHandleableChatMessageDelegate? chatMessageObserver;
    private static readonly TimeSpan DependencyRefreshInterval = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan PluginAvailabilityCacheTtl = TimeSpan.FromSeconds(2);
    private static readonly string[] LegacyFinishCommandDefaults = { "/li fc", "/rotation cancel", "/bmrai off", "/vbmai off", string.Empty };
    private readonly Dictionary<string, PluginAvailabilityCacheEntry> pluginAvailabilityCache = new(StringComparer.Ordinal);
    private bool ecommonsInitialized;
    private bool pendingInitialDiagnosticSnapshot;
    private DateTime nextFrameworkHitchLogUtc = DateTime.MinValue;
    private double lastSlowUpdateMs;
    private string lastSlowUpdateSource = "none";
    private IReadOnlyList<uint> cachedRetainerRunnableMapIds = Array.Empty<uint>();
    private string cachedRetainerRunnableMapIdsSignature = string.Empty;
    private IReadOnlyList<uint> marketableKnownMapItemIds = Array.Empty<uint>();
    private bool observedEnabledState;
    private readonly MogtomeEventClient mogtomeEventClient;
    private long mogtomeReminderGeneration;

    private sealed record PluginAvailabilityCacheEntry(bool IsLoaded, DateTime ExpiresAtUtc);

    public bool IsAdsAvailable
    {
        get
        {
            return IsPluginLoaded("ADS", "ADS");
        }
    }

    public Plugin()
    {
        instance = this;
        var loadedConfiguration = PluginInterface.GetPluginConfig() as Configuration;
        var isNewConfiguration = loadedConfiguration == null;
        Configuration = loadedConfiguration ?? new Configuration();
        if (ApplyConfigurationMigrations(Configuration, isNewConfiguration))
            Configuration.Save();
        observedEnabledState = Configuration.Enabled;

        var diagnosticDirectory = Path.Combine(PluginInterface.GetPluginConfigDirectory(), "Diagnostics");
        DedicatedDiagnosticLog = new DedicatedDiagnosticLog(diagnosticDirectory);
        if (Configuration.EnableDedicatedDiagnosticLog && !TryEnableDedicatedDiagnosticLog("plugin load"))
        {
            Configuration.EnableDedicatedDiagnosticLog = false;
            Configuration.Save();
        }

        try
        {
            ECommonsMain.Init(PluginInterface, this);
            ecommonsInitialized = true;
            AddDebugLog("ECommons initialized.");
        }
        catch (Exception ex)
        {
            LogError($"Failed to initialize ECommons: {ex}");
        }

        // Initialize services
        InventoryService = new InventoryService(this, DataManager, Log);
        MapDetectionService = new MapDetectionService(this, GameGui, Log);

        // Initialize IPC
        MapFlagService = new MapFlagService(this, Log);
        VNavIPC = new VNavIPC(this, PluginInterface, Log);
        EmptorIPC = new EmptorIPC(PluginInterface, Log);
        marketableKnownMapItemIds = GetMarketableKnownMapItemIds();
        LifestreamIPC = new LifestreamIPC(PluginInterface, Log);
        RotationPluginIPC = new RotationPluginIPC(this, PluginInterface, Log);
        YesAlreadyIPC = new YesAlreadyIPC(this, Log);

        // Initialize navigation (after IPC so VNavIPC is available)
        NavigationService = new NavigationService(this, Condition, ClientState, DataManager, Log);

        // Initialize party service
        PartyService = new PartyService(this, PartyList, ObjectTable, ClientState, Condition, Log);

        // Initialize chest detection
        ChestDetectionService = new ChestDetectionService(this, Log);

        // Initialize map location database
        MapLocationDatabase = new MapLocationDatabase(this, Log);
        MapLocationDatabase.PopulateFromTreasureSpot(DataManager);
        TreasureMapLocationService = new TreasureMapLocationService(this, DataManager, SigScanner, GameInteropProvider, Log);

        // Initialize special navigation database
        SpecialNavigationDatabase = new SpecialNavigationDatabase(this, Log);

        // Initialize aetheryte position database (records player positions at aetherytes)
        AddDebugLog("[Plugin] Initializing AetherytePositionDatabase...");
        AetherytePositionDatabase = new AetherytePositionDatabase(this, Log);
        AddDebugLog($"[Plugin] AetherytePositionDatabase initialized: {(AetherytePositionDatabase != null ? "OK" : "NULL")}");
        if (AetherytePositionDatabase != null)
        {
            AddDebugLog($"[Plugin] AetherytePositionDatabase has {AetherytePositionDatabase.Count} positions loaded");
        }

        AdsStatusService = new AdsStatusService(this, PluginInterface, Log);
        AdsReflectionIpcService = new AdsReflectionIpcService(this, PluginInterface, Log);
        RetainerMapRetrievalService = new RetainerMapRetrievalService(this, Log);
        FateSyncService = new FateSyncService(this);
        FoodService = new FoodService(this);
        JobSwitchService = new JobSwitchService(this, Log);
        MapAllowanceService = new MapAllowanceService(this, Log);
        GatherBuddyRebornService = new GatherBuddyRebornService(this, PluginInterface, Log);
        RefreshActiveMapGatherCharacterBinding();
        mogtomeEventClient = new MogtomeEventClient(Log);

        // Auto-update community data on login
        ClientState.Login += OnLogin;
        if (ClientState.IsLoggedIn)
        {
            QueueCommunityLocationRefresh("plugin load while already logged in");
            QueueMogtomeReminder("plugin load while already logged in");
        }

        // Initialize state machine
        StateManager = new StateManager(this, Framework, Log);
        MapGatherIpcService = new LootGoblinMapGatherIpcService(this, PluginInterface, Log);
        MapRunIpcService = new LootGoblinMapRunIpcService(StateManager, PluginInterface);
        pendingInitialDiagnosticSnapshot = DedicatedDiagnosticLog.IsEnabled;
        SubscribeChatObservers();

        ConfigWindow = new ConfigWindow(this);
        MainWindow = new MainWindow(this);
        AlexandriteMapWindow = new AlexandriteMapWindow(this);

        WindowSystem.AddWindow(ConfigWindow);
        WindowSystem.AddWindow(MainWindow);
        WindowSystem.AddWindow(AlexandriteMapWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open the Loot Goblin main window. Args: config, start, stop, on, off, status, style [on|off], lock, unlock"
        });

        CommandManager.AddHandler(CommandAlias, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open the Loot Goblin main window. Args: config, start, stop, on, off, status, style [on|off], lock, unlock"
        });

        PluginInterface.UiBuilder.Draw += DrawUi;
        PluginInterface.UiBuilder.ResizeBuffers += ReleaseBackgroundGlassResources;
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;
        Framework.Update += OnFrameworkUpdate;

        // Load mount names from game data
        LoadMountNames();

        AddDebugLog("Loot Goblin loaded.");
        Log.Information("===Loot Goblin loaded!===");
    }

    private readonly System.Collections.Generic.Dictionary<Dalamud.Interface.Windowing.Window, AethertekUI.Dalamud.MaterialAppearanceTitleBar> appearanceTitleBars = new();

    private void PrepareAppearanceTitleBars()
    {
        foreach (var owner in WindowSystem.Windows.OfType<Dalamud.Interface.Windowing.Window>())
        {
            if ((owner.Flags & ImGuiWindowFlags.NoTitleBar) != 0) continue;
            if (!appearanceTitleBars.ContainsKey(owner))
            {
                var actions = AethertekUI.Dalamud.MaterialAppearanceTitleBar.Register(owner,
                () => new(UiText.T("Language"), UiText.T("Compact mode"), UiText.T("Transparency"), UiText.T("Color")),
                DrawLanguageSelector,
                () => { Configuration.UiCompact = !Configuration.UiCompact; Configuration.Save(); },
                DrawWindowSettings, DrawTitleColour,
                () => { Configuration.KrangleNames = !Configuration.KrangleNames; Configuration.Save(); },
                () => UiText.T("Krangle Names"),
                () => owner is MainWindow
                    ? new(Configuration.UiLanguageVisibleOnMainWindow, Configuration.UiCompactVisibleOnMainWindow, Configuration.UiTransparencyVisibleOnMainWindow, true)
                    : new(true, true, true, true));
                actions.RegisterWindowControls(
                    () => { Configuration.UiStylingEnabled = !Configuration.UiStylingEnabled; Configuration.Save(); },
                    () => UiText.T(Configuration.UiStylingEnabled ? "Use native UI" : "Use styled UI"),
                    () => { Configuration.UiWindowsLocked = !Configuration.UiWindowsLocked; Configuration.Save(); },
                    () => UiText.T(Configuration.UiWindowsLocked ? "Unlock windows" : "Lock windows"));
                appearanceTitleBars.Add(owner, actions);
            }
            appearanceTitleBars[owner].SetLcarsIcons(uiTheme.IsLcars);
            if (!soundTitleButtons.TryGetValue(owner, out var sound))
            {
                sound = new TitleBarButton
                {
                    Priority = (int)Math.Max(int.MinValue + 1L, owner.TitleBarButtons.Select(static button => (long)button.Priority).DefaultIfEmpty(0).Min() - 1),
                    IconOffset = new(2, 1),
                    Click = mouse => { if (mouse == ImGuiMouseButton.Left && LcarsActive) SetLcarsSounds(Configuration.UiLcarsSoundsMuted); },
                    ShowTooltip = () => MaterialText.SetTooltip(UiText.T(Configuration.UiLcarsSoundsMuted ? "UI sounds muted" : "UI sounds on")),
                };
                soundTitleButtons.Add(owner, sound);
            }
            sound.Icon = Configuration.UiLcarsSoundsMuted ? FontAwesomeIcon.VolumeMute : FontAwesomeIcon.VolumeUp;
            if (uiTheme.IsLcars && !owner.TitleBarButtons.Contains(sound)) owner.TitleBarButtons.Add(sound);
            else if (!uiTheme.IsLcars) owner.TitleBarButtons.Remove(sound);
        }
    }

    private void DrawAppearanceTitleBarPopups()
    {
        foreach (var (owner, actions) in appearanceTitleBars)
        {
            SetWindowBackgroundOpacity(owner);
            actions.DrawPopups();
        }
    }

    internal MaterialTitlebarStatus? TitlebarStatus()
    {
        if (!Configuration.UiShowTitlebarStatus) return null;
        var runtime = StateManager;
        var state = UiText.T(!ClientState.IsLoggedIn ? "Titlebar.NotLoggedIn" : runtime.IsPaused ? "Paused" : runtime.State.ToString());
        var detail = UiText.T(runtime.StateDetail);
        var counts = runtime.State == LootGoblin.Models.BotState.AlexandriteFarming
            ? UiText.T("Runs") + $": {runtime.AlexandriteRunsCompleted}/{runtime.AlexandriteRunsCompleted + runtime.AlexandriteRunsRemaining}"
            : string.Empty;
        var concise = string.IsNullOrEmpty(counts) ? state : state + " | " + counts;
        var tooltip = string.Join("\n", concise, detail, UiText.T(runtime.WarningMessage));
        Vector4? color = runtime.State == BotState.Error ? MaterialTheme.Current.Colors.Error : null;
        return new(Configuration.UiDetailedTitlebarStatus && !string.IsNullOrWhiteSpace(detail)
            ? concise + " | " + detail : concise, state, tooltip, color);
    }

    private bool DrawColourEditor(string id)
    {
        var contrast = Configuration.UiHighlightContrastPercent;
        bool contrastChanged;
        ImGui.PushID(id);
        try
        {
            if (MaterialSettings.Field("##UiHighlightContrastPercent", UiText.T("Highlight contrast"), 180 * MaterialTheme.Metrics.Scale,
                native => { using var field = MaterialSkin.NativeFieldStyle(); return ImGui.SliderInt(native, ref contrast, 0, 100, "%d%%", ImGuiSliderFlags.AlwaysClamp); }))
                Configuration.UiHighlightContrastPercent = contrast;
            contrastChanged = ImGui.IsItemDeactivatedAfterEdit();
            MaterialText.Text(UiText.T("Makes controls and selection states more distinct."), Math.Max(1, ImGui.GetContentRegionAvail().X));
            ImGui.Spacing();
        }
        finally { ImGui.PopID(); }
        var changed = contrastChanged;
        changed |= MaterialAppearanceSelector.DrawColors(id, ref colorDraft, ref accentDraft,
            new(UiText.T("Color"), UiText.T("Language"), UiText.T("Teal"), UiText.T("Blue"), UiText.T("Pink"), UiText.T("Custom RGB")),
            new(UiText.T("Auto"), UiText.T("Picker"), UiText.T("Default"), UiText.T("Background, controls and text follow your theme."), UiText.T("Theme colour"), UiText.T("Choose each colour independently."), UiText.T("Background"), UiText.T("Controls"), UiText.T("Text"), UiText.T("Aa  Preview text"), UiText.T("Control"), UiText.T("Switch to Picker to set each colour yourself."), UiText.T("Switch back to Auto to use the automatic theme."))
            {
                Lcars = UiText.T("LCARS"), LcarsHelp = UiText.T("LCARS panels, bars and controls"),
                LcarsBar1 = UiText.T("LCARS bar 1"), LcarsBar2 = UiText.T("LCARS bar 2"), LcarsBar3 = UiText.T("LCARS bar 3"),
                Glassmorphism = UiText.T("Glassmorphism"), Spatial = UiText.T("Spatial"), Cyberpunk = UiText.T("Cyberpunk"),
                Reset = UiText.T("Reset"), ResetColors = UiText.T("Reset colours"),
                Animation = UiText.T("Animation"), AnimationSpeed = UiText.T("Animation speed (0.1–10x; default 1x)"),
                WaveColors = UiText.T("Wave colours"), GlassWave1 = UiText.T("Wave colour 1"),
                GlassWave2 = UiText.T("Wave colour 2"), GlassWave3 = UiText.T("Wave colour 3"), ResetWaveColors = UiText.T("Reset wave colours"),
                BackgroundMode = UiText.T("Background mode"), Waves = UiText.T("Waves"), Lights = UiText.T("Lights"), Image = UiText.T("Image"),
                LightEffect = UiText.T("Light effect"), AmbientGlows = UiText.T("Ambient glows"),
                SweepingBeams = UiText.T("Sweeping beams"), PointerGlow = UiText.T("Mouse-following glow"),
                LightColors = UiText.T("Light colours"), GlassLight1 = UiText.T("Light colour 1"),
                GlassLight2 = UiText.T("Light colour 2"), GlassLight3 = UiText.T("Light colour 3"), ResetLightColors = UiText.T("Reset light colours"),
                ImageFile = UiText.T("Image file"), BrowseImage = UiText.T("Browse..."), LoadImage = UiText.T("Load image"),
                ImageHelp = UiText.T("The image fills the window. Blur (%) applies to the image."),
                BackgroundBlur = UiText.T("Background blur"), BlurPercent = UiText.T("Blur (%)"),

            },
            new MaterialColorSettings(), MaterialColorSettings.Rgb(LootGoblinPresentation.ReferenceAccent), BrowseBackgroundImage,
            Configuration.UiCompact ? 298 : 316);
        if (backgroundGlass?.ImageProblem is { } problem) UiGui.TextWrapped(problem);
        DrawScreenshotPause(id + "-screenshots");
        if (!changed) return false;
        Configuration.UiColors = colorDraft;
        Configuration.UiAccentRgb = MaterialColorSettings.ToRgb(accentDraft);
        return true;
    }

    private void DrawTitleColour()
    {
        using var controls = MaterialControls.Push(LootGoblinPresentation.Controls(28, 18));
        if (DrawColourEditor("titlebar-colour")) Configuration.Save();
    }


    private void BrowseBackgroundImage()
    {
        glassImagePicker.OpenFileDialog(UiText.T("Choose background image") + "###LootGoblinBackgroundImagePicker",
    UiText.T("Images") + "{.png,.jpg,.jpeg,.bmp,.gif,.webp,.tif,.tiff,.dds,.tga},.*",
    (accepted, path) =>
    {
        backgroundImagePickerOpen = false;
        if (!accepted || path == Configuration.UiColors.GlassImagePath) return;
        Configuration.UiColors = colorDraft = Configuration.UiColors with { GlassImagePath = path };
        Configuration.Save();
    });
        backgroundImagePickerOpen = true;
    }

    private void DrawScreenshotPause(string id)
    {
        if (colorDraft.Mode == MaterialColorMode.Glassmorphism && colorDraft.GlassBackground == MaterialGlassBackground.Image)
        { UiGui.TextWrapped("Image backgrounds remain visible to screenshots."); return; }
        var paused = backgroundGlass?.ScreenshotsPaused == true;
        ImGui.BeginDisabled(!paused && backgroundGlass?.CanPauseForScreenshots != true);
        try
        {
            if (UiGui.Checkbox("Pause backdrop for screenshots###" + id, ref paused))
                backgroundGlass?.TrySetScreenshotsPaused(paused);
        }
        finally { ImGui.EndDisabled(); }
    }

    private void DisposeBackgroundGlass()
    {
        backgroundGlass?.Dispose();
        backgroundGlass = null;
        backgroundWasBlurred = false;
    }

    private void ReleaseUiSounds()
    {
        uiSoundPlayer?.Dispose();
        uiSoundPlayer = null;
    }

    private void ReleaseWindowResources()
    {
        DisposeBackgroundGlass();
        ReleaseUiSounds();
        uiFonts?.Dispose();
        uiFonts = null!;
        shapedText?.Dispose();
        shapedText = null!;
        uiTheme = null!;
        languageOptions = null!;
        uiText?.Dispose();
        uiText = null!;
    }

    private void ReleaseBackgroundGlassResources() => backgroundGlass?.ReleaseResources();

    private void SetWindowBackgroundOpacity(Window owner)
    {
        if (backgroundGlass == null) return;
        var nativeOwner = ImGuiP.FindWindowByName(owner.WindowName);
        backgroundGlass.Opacity = !Configuration.UiTransparencyEnabled ? 1 :
            !nativeOwner.IsNull && !nativeOwner.Appearing && windowOpacities.TryGetValue(owner, out var opacity)
                ? opacity.CurrentOpacity : Configuration.UiWindowOpacityPercent / 100f;
    }

    internal void DrawWindowBackdrop(Window window)
    {
        SetWindowBackgroundOpacity(window);
        MaterialSkin.Backdrop();
    }

    private void DrawUi()
    {
        try { DrawUiFrame(); }
        catch
        {
            backgroundGlass?.EndFrame(false);
            throw;
        }
    }

    private void DrawUiFrame()
    {
        if (backgroundImagePickerOpen) glassImagePicker.Draw();
        if (!WindowSystem.Windows.Any(window => window.IsOpen))
        {
            if (uiFonts is not null) ReleaseWindowResources();
            return;
        }

        ApplyAppearance();
        using var text = uiText.Enter();
        using var shaping = shapedText.Push();
        if (!uiFonts.Ready)
        {
            DisposeBackgroundGlass();
            if (!fontIssueLogged && uiFonts.LoadException is { } error)
            {
                Log.Error(error, "[LootGoblin] Required UI fonts failed to load.");
                fontIssueLogged = true;
            }
            DrawFontStatus(uiFonts.LoadException is null);
            return;
        }
        if (checkedHindiGeneration != uiFonts.Generation)
        {
            var generation = uiFonts.Generation;
            var hindiAvailable = true;
            foreach (var role in uiFonts.Roles)
                hindiAvailable &= shapedText.Renderer.TryCheckGlyphs(["हिन्दी"], LootGoblinPresentation.AtlasHeight(role) * ImGuiHelpers.GlobalScale, out _);
            languageOptions.Replace(UiText.Languages.Select(l => new MaterialOption<string>(l.Code, l.Code,
                l.Code == "hi" && !hindiAvailable ? "Hindi (unavailable)" : l.Name, l.Code == "hi" && !hindiAvailable)).ToArray());
            checkedHindiGeneration = generation;
        }
        if (checkedFontGeneration != uiFonts.Generation)
        {
            try
            {
                var generation = uiFonts.Generation;
                foreach (var role in uiFonts.Roles)
                    shapedText.Renderer.CheckGlyphs(uiText.RequiredText, LootGoblinPresentation.AtlasHeight(role) * ImGuiHelpers.GlobalScale);
                uiFonts.CheckGlyphs(uiText.RequiredText.Select(MaterialText.NativeGlyphText));
                checkedFontGeneration = generation;
            }
            catch (Exception ex)
            {
                DisposeBackgroundGlass();
                if (!fontIssueLogged) { Log.Error(ex, "[LootGoblin] Required UI glyph coverage failed."); fontIssueLogged = true; }
                DrawFontStatus(false);
                return;
            }
        }
        var useGlass = BackgroundBlurEnabled;
        var useImage = Configuration.UiStylingEnabled && colorDraft.Mode == MaterialColorMode.Glassmorphism &&
            colorDraft.GlassBackground == MaterialGlassBackground.Image;
        if (useGlass || useImage)
        {
            backgroundGlass ??= new(PluginInterface, Log);
            if (backgroundWasBlurred && !useGlass) backgroundGlass.ReleaseResources();
            backgroundGlass.BeginFrame(useGlass, useImage);
            backgroundGlass.ConfigureImage(TextureProvider, useImage, colorDraft.GlassImagePath);
            backgroundWasBlurred = useGlass;
        }
        else
        {
            DisposeBackgroundGlass();
        }
        var completed = false;
        try
        {
            using var background = MaterialSkin.PushBackgroundRenderer(useGlass || useImage ? backgroundGlass : null,
                useGlass, colorDraft.BackgroundBlurPercent / 100f);
            using var theme = MaterialTheme.Push(uiTheme, ImGuiHelpers.GlobalScale, Configuration.UiStylingEnabled ? MaterialStyleMode.ColorsOnly : MaterialStyleMode.Native);
            using var geometry = new MaterialStyleScope();
            var compact = Configuration.UiCompact;
            var scale = ImGuiHelpers.GlobalScale;
            if (Configuration.UiStylingEnabled)
            {
                geometry.Style(ImGuiStyleVar.WindowPadding, new Vector2(compact ? 12 : 16) * scale);
                geometry.Style(ImGuiStyleVar.ItemSpacing, new Vector2(compact ? 8 : 12, compact ? 6 : 10) * scale);
                geometry.Style(ImGuiStyleVar.FramePadding, new Vector2(compact ? 8 : 12, compact ? 4 : 7) * scale);
                geometry.Style(ImGuiStyleVar.CellPadding, new Vector2(compact ? 8 : 12, compact ? 5 : 8) * scale);
                geometry.Style(ImGuiStyleVar.FrameRounding, 4 * scale);
                geometry.Style(ImGuiStyleVar.FrameBorderSize, scale);
                geometry.Style(ImGuiStyleVar.ChildRounding, 4 * scale);
            }
            using var body = uiFonts.Push(UiFontRole.Body);
            using var chrome = MaterialWindowChrome.Push();
            using var nativeButtons = MaterialSkin.NativeButtonStyle();
            PrepareAppearanceTitleBars();
            foreach (var actions in appearanceTitleBars.Values) actions.RefreshVisibility();
            foreach (var window in WindowSystem.Windows) window.AllowBackgroundBlur = false;
            WindowSystem.Draw();
            DrawAppearanceTitleBarPopups();
            foreach (var window in WindowSystem.Windows)
            {
                if (!windowOpacities.TryGetValue(window, out var opacity))
                    windowOpacities.Add(window, opacity = new());
                ApplyWindowOpacity(opacity, window.WindowName, window is MainWindow { IsGuideOpen: true });
            }
            completed = true;
        }
        finally { backgroundGlass?.EndFrame((useGlass || useImage) && completed); }
    }

    private void DrawFontStatus(bool loading)
    {
        using var statusPalette = MaterialTheme.Push(uiTheme, ImGuiHelpers.GlobalScale, Configuration.UiStylingEnabled ? MaterialStyleMode.ColorsOnly : MaterialStyleMode.Native);
        using var statusChrome = MaterialWindowChrome.Push();
        using var statusButtons = MaterialSkin.NativeButtonStyle();
        using var statusSpacing = new MaterialStyleScope();
        var scale = ImGuiHelpers.GlobalScale;
        if (Configuration.UiStylingEnabled)
        {
            statusSpacing.Style(ImGuiStyleVar.WindowPadding, new Vector2(Configuration.UiCompact ? 12 : 16) * scale);
            statusSpacing.Style(ImGuiStyleVar.ItemSpacing, new Vector2(Configuration.UiCompact ? 8 : 12, Configuration.UiCompact ? 6 : 10) * scale);
            statusSpacing.Style(ImGuiStyleVar.FramePadding, new Vector2(Configuration.UiCompact ? 8 : 12, Configuration.UiCompact ? 4 : 7) * scale);
        }
        ImGui.SetNextWindowSize(new Vector2(460 * ImGuiHelpers.GlobalScale, 0), ImGuiCond.Always);
        fontStatusFold.PreDraw("Loot Goblin##FontStatus", null, null, reducedMotion: !Configuration.UiStylingEnabled,
            prepareDecorations: Configuration.UiStylingEnabled ? fontStatusDecorations.Prepare : null);
        try
        {
            bool visible;
            using (MaterialSkin.BackdropStyle())
                visible = ImGui.Begin("Loot Goblin##FontStatus", ImGuiWindowFlags.AlwaysAutoResize |
                    (Configuration.UiWindowsLocked ? ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize : ImGuiWindowFlags.None));
            if (visible)
            {
                MaterialSkin.Backdrop();
                if (Configuration.UiStylingEnabled) fontStatusDecorations.Paint();
                if (appliedLanguage == "hi")
                {
                    ImGui.TextWrapped(loading ? "Loading Hindi UI fonts..." : "Hindi UI fonts are unavailable. See the plugin log.");
                    if (!loading)
                    {
                        var material = LootGoblinPresentation.HasMaterial;
                        var drawing = ImGui.GetWindowDrawList();
                        var splitter = material ? ImGui.ImDrawListSplitter() : default;
                        var useEnglish = false;
                        try
                        {
                            if (material) { splitter.Split(drawing, 2); splitter.SetCurrentChannel(drawing, 1); }
                            {
                                using var face = material ? MaterialSkin.TransparentButtonFace() : new MaterialStyleScope();
                                useEnglish = ImGui.Button("Use English");
                            }
                            if (material)
                            {
                                var min = ImGui.GetItemRectMin(); var max = ImGui.GetItemRectMax();
                                splitter.SetCurrentChannel(drawing, 0);
                                MaterialSkin.PaintButton(min, max, ImGui.GetStyle().Alpha, ImGui.GetStyle().FrameRounding);
                            }
                        }
                        finally { if (material) { splitter.Merge(drawing); splitter.Destroy(); } }
                        if (useEnglish) { Configuration.UiLanguage = "en"; Configuration.Save(); }
                    }
                }
                else MaterialText.TextWrapped(UiText.T(loading ? "Loading UI fonts..." : "UI fonts failed to load. See the plugin log."));
            }
        }
        finally
        {
            ImGui.End();
            if (Configuration.UiStylingEnabled) fontStatusDecorations.Paint();
            fontStatusFold.PostDraw();
            ApplyWindowOpacity(fontStatusOpacity, "Loot Goblin##FontStatus");
        }
    }

    private void ApplyAppearance()
    {
        var language = UiText.Languages.Any(l => l.Code == Configuration.UiLanguage) ? Configuration.UiLanguage : "en";
        if (uiText?.Language != language)
        {
            uiText?.Dispose();
            uiText = new(language, role => uiFonts.Push(role));
        }
        var main = MainWindow.IsOpen;
        if (uiFonts is null || language != appliedLanguage || loadedMain != main)
        {
            uiFonts?.Dispose();
            uiFonts = null!;
            if (language != appliedLanguage)
            {
                shapedText?.Dispose();
                shapedText = null!;
            }
            shapedText ??= new(TextureProvider);
            var ranges = uiText.GlyphRanges();
            var atlas = PluginInterface.UiBuilder.CreateFontAtlas(FontAtlasAutoRebuildMode.OnNewFrame, true, "LootGoblin UI");
            UiFontRole[] roles = main
                ? [UiFontRole.Body, UiFontRole.BodyStrong, UiFontRole.PluginName, UiFontRole.Title, UiFontRole.Counter, UiFontRole.Action]
                : [UiFontRole.Body, UiFontRole.BodyStrong, UiFontRole.PluginName];
            uiFonts = new(atlas, ranges, language, PluginInterface.AssemblyLocation.DirectoryName!, roles);
            languageOptions = new(UiText.Languages.Select(l => new MaterialOption<string>(l.Code, l.Code, l.Name)).ToArray());
            appliedLanguage = language;
            loadedMain = main;
            checkedFontGeneration = -1;
            checkedHindiGeneration = -1;
            fontIssueLogged = false;
        }
        var savedColors = Configuration.UiColors ??= new MaterialColorSettings();
        if (savedColors != appliedSavedColors)
        {
            colorDraft = savedColors;
            appliedSavedColors = savedColors;
        }
        if (uiTheme is null || appliedAccent != (Configuration.UiAccentRgb & 0xFFFFFF) || colorDraft != appliedColors)
        {
            appliedAccent = Configuration.UiAccentRgb & 0xFFFFFF;
            appliedColors = colorDraft;
            uiTheme = LootGoblinPresentation.Theme(appliedAccent, colorDraft);
            uiTheme.Feedback = PlayLcarsSound;
            var rgb = LootGoblinPresentation.Rgb(appliedAccent);
            accentDraft = new(rgb.X, rgb.Y, rgb.Z);
        }
        uiTheme.HighlightContrastPercent = Configuration.UiHighlightContrastPercent;
        uiTheme.Density = Configuration.UiCompact ? MaterialDensity.Compact : MaterialDensity.Standard;
        if (!LcarsActive || Configuration.UiLcarsSoundsMuted) ReleaseUiSounds();
    }

    internal void DrawAppearanceSelector()
    {
        var language = appliedLanguage;
        using var controls = MaterialControls.Push(LootGoblinPresentation.Controls(28, 18));
        var colorChanged = DrawColourEditor("appearance");
        var languageChanged = MaterialAppearanceSelector.DrawLanguage("appearance", ref language, languageOptions, 140);
        if (languageChanged) Configuration.UiLanguage = language;
        if (colorChanged || languageChanged) Configuration.Save();
    }

    internal void DrawCompactSelector()
    {
        var compact = Configuration.UiCompact;
        if (ImGui.Checkbox("C", ref compact)) { Configuration.UiCompact = compact; Configuration.Save(); }
        if (ImGui.IsItemHovered()) MaterialText.SetTooltip(UiText.T("Compact mode"));
    }

    public void Dispose()
    {
        pendingInitialDiagnosticSnapshot = false;
        SaveActiveMapGatherConfig("plugin unload");
        StateManager?.WriteDiagnosticSnapshot("plugin-unload");
        DedicatedDiagnosticLog.Flush();

        PluginInterface.UiBuilder.Draw -= DrawUi;
        PluginInterface.UiBuilder.ResizeBuffers -= ReleaseBackgroundGlassResources;
        glassImagePicker.Reset();
        ReleaseWindowResources();
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;
        Framework.Update -= OnFrameworkUpdate;
        UnsubscribeChatObservers();

        StateManager?.Dispose();
        NavigationService?.Dispose();
        PartyService?.Dispose();
        TreasureMapLocationService?.Dispose();
        SpecialNavigationDatabase?.Dispose();
        WindowSystem.RemoveAllWindows();

        ConfigWindow?.Dispose();
        MainWindow?.Dispose();
        AlexandriteMapWindow?.Dispose();

        YesAlreadyIPC.Dispose();
        ChestDetectionService.Dispose();
        RotationPluginIPC.Dispose();
        VNavIPC.Dispose();
        EmptorIPC.Dispose();
        LifestreamIPC.Dispose();
        MapFlagService.Dispose();
        MapDetectionService.Dispose();
        InventoryService.Dispose();
        AdsStatusService.Dispose();
        AdsReflectionIpcService.Dispose();
        RetainerMapRetrievalService.Dispose();
        GatherBuddyRebornService.Dispose();
        MapGatherIpcService.Dispose();
        MapRunIpcService.Dispose();
        MapAllowanceService.Dispose();
        JobSwitchService.Dispose();
        Interlocked.Increment(ref mogtomeReminderGeneration);
        mogtomeEventClient.Dispose();

        CommandManager.RemoveHandler(CommandName);
        CommandManager.RemoveHandler(CommandAlias);

        if (ecommonsInitialized)
        {
            try
            {
                ECommonsMain.Dispose();
                ecommonsInitialized = false;
                AddDebugLog("ECommons disposed.");
            }
            catch (Exception ex)
            {
                LogError($"Failed to dispose ECommons: {ex}");
            }
        }

        ClientState.Login -= OnLogin;

        Log.Information("===Loot Goblin unloaded!===");
        DedicatedDiagnosticLog.Disable("plugin unload");
        instance = null;
    }

    private void OnLogin()
    {
        RefreshActiveMapGatherCharacterBinding();
        QueueCommunityLocationRefresh("login");
        QueueMogtomeReminder("login");
    }

    private void QueueMogtomeReminder(string reason)
    {
        var generation = Interlocked.Increment(ref mogtomeReminderGeneration);
        _ = ObserveMogtomeReminderAsync(generation, reason);
    }

    private async Task ObserveMogtomeReminderAsync(long generation, string reason)
    {
        try
        {
            var events = await mogtomeEventClient.GetEventsAsync().ConfigureAwait(false);
            if (!MogtomeEventPolicy.IsActive(events, DateTimeOffset.UtcNow))
                return;

            await Framework.RunOnFrameworkThread(() =>
            {
                if (!ClientState.IsLoggedIn || generation != Volatile.Read(ref mogtomeReminderGeneration))
                    return;

                ToastGui.ShowNormal(
                    "Moogle Treasure Trove is active — check the current rewards for treasure maps and riches to hunt with Loot Goblin.");
            }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Log.Debug(
                $"[LootGoblin][Mogtome] Reminder check during {reason} failed: {ex.GetType().Name}: {ex.Message}");
        }
    }

    internal uint SelectedGatherJobId => ActiveMapGatherConfig.SelectedGatherJobId;

    internal IReadOnlyList<uint> ActiveGatherEnabledMapTypes
        => ActiveMapGatherConfig.GatherEnabledMapTypes is { } mapTypes
            ? mapTypes
            : Array.Empty<uint>();

    internal bool IsMapGatherEnabled(uint itemId)
        => ActiveMapGatherConfig.IsMapGatherEnabled(itemId);

    internal void SetSelectedGatherJobId(uint jobId)
    {
        if (!ClassJobOptions.IsGatherJob(jobId))
            jobId = 0;

        if (ActiveMapGatherConfig.SelectedGatherJobId == jobId)
            return;

        ActiveMapGatherConfig.SelectedGatherJobId = jobId;
        ActiveMapGatherConfig.Normalize();
        SaveActiveMapGatherConfig("gather job changed");
    }

    internal void SetMapGatherEnabled(uint itemId, bool enabled)
    {
        ActiveMapGatherConfig.SetMapGatherEnabled(itemId, enabled);
        SaveActiveMapGatherConfig("gather map selection changed");
    }

    internal void SetActiveMapAllowanceStatus(ulong contentId, MapAllowanceStatus status)
    {
        if (!MapAllowanceSnapshotPolicy.ShouldWrite(ActiveMapGatherContentId, contentId))
            return;

        ActiveMapGatherConfig.SetMapAllowanceSnapshot(status);
        SaveActiveMapGatherConfig("map allowance snapshot");
    }

    private void RefreshActiveMapGatherCharacterBinding()
    {
        if (!TryResolveCurrentMapGatherCharacter(out var contentId, out var characterKey))
        {
            if (!ClientState.IsLoggedIn && ActiveMapGatherContentId != 0)
                ClearActiveMapGatherCharacterBinding("logout");

            return;
        }

        if (ActiveMapGatherContentId == contentId &&
            string.Equals(ActiveMapGatherCharacterKey, characterKey, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        SaveActiveMapGatherConfig("character switch");

        Configuration.MapGatherCharacterConfigs ??= new MapGatherCharacterConfigStore();
        ActiveMapGatherConfig = Configuration.MapGatherCharacterConfigs.BindCharacter(
            characterKey,
            Configuration.SelectedGatherJobId,
            Configuration.GatherEnabledMapTypes,
            out var migratedLegacySettings);
        ActiveMapGatherContentId = contentId;
        ActiveMapGatherCharacterKey = characterKey;
        MapAllowanceService?.OnActiveCharacterChanged(contentId);
        Configuration.Save();

        AddDebugLog(migratedLegacySettings
            ? $"[GatherProfile] Bound character {characterKey}; migrated legacy gather settings."
            : $"[GatherProfile] Bound character {characterKey}.");
    }

    private static bool TryResolveCurrentMapGatherCharacter(out ulong contentId, out string characterKey)
    {
        contentId = 0;
        characterKey = string.Empty;

        if (!ClientState.IsLoggedIn || !PlayerState.IsLoaded)
            return false;

        contentId = PlayerState.ContentId;
        if (contentId == 0)
            return false;

        characterKey = contentId.ToString("X");
        return true;
    }

    private void ClearActiveMapGatherCharacterBinding(string reason)
    {
        SaveActiveMapGatherConfig(reason);
        ActiveMapGatherContentId = 0;
        ActiveMapGatherCharacterKey = string.Empty;
        ActiveMapGatherConfig = new MapGatherCharacterConfig();
        MapAllowanceService?.ClearActiveCharacterState();
        AddDebugLog($"[GatherProfile] Cleared active character binding ({reason}).");
    }

    internal void SaveActiveMapGatherConfig(string reason)
    {
        if (ActiveMapGatherContentId == 0)
            return;

        ActiveMapGatherConfig.Normalize();
        Configuration.Save();
        Log.Debug($"[GatherProfile] Saved character {ActiveMapGatherCharacterKey} ({reason}).");
    }

    private void QueueCommunityLocationRefresh(string reason)
    {
        if (!Configuration.AutoUpdateLocOnLogin)
            return;

        var currentVersion = GetCurrentPluginVersion();
        if (string.Equals(Configuration.LastCommunityLocationsRefreshPluginVersion, currentVersion, StringComparison.Ordinal))
        {
            AddDebugLog($"[MapLocDB] Community data already refreshed for plugin v{currentVersion}");
            return;
        }

        AddDebugLog($"[MapLocDB] Auto-updating community data for plugin v{currentVersion} ({reason})...");
        _ = ObserveCommunityLocationsRefreshAsync(reason);
    }

    private async Task ObserveCommunityLocationsRefreshAsync(string reason)
    {
        try
        {
            await DownloadCommunityLocationsForCurrentVersionAsync();
        }
        catch (Exception ex)
        {
            LogError($"[MapLocDB] Auto-update failed during {reason}: {ex}");
            AddDebugLog($"[MapLocDB] Auto-update failed during {reason}: {ex.GetType().Name}: {ex.Message}");
        }
    }

    public async Task<bool> DownloadCommunityLocationsForCurrentVersionAsync()
    {
        var currentVersion = GetCurrentPluginVersion();
        var success = await MapLocationDatabase.DownloadCommunityDataAsync();

        if (!success)
        {
            AddDebugLog($"[MapLocDB] Community refresh version remains '{Configuration.LastCommunityLocationsRefreshPluginVersion}'");
            return false;
        }

        Configuration.LastCommunityLocationsRefreshPluginVersion = currentVersion;
        Configuration.Save();
        AddDebugLog($"[MapLocDB] Community refresh marked complete for plugin v{currentVersion}");
        return true;
    }

    private static string GetCurrentPluginVersion()
    {
        return typeof(Plugin).Assembly.GetName().Version?.ToString() ?? "0.0.0.0";
    }

    private void OnFrameworkUpdate(IFramework framework)
    {
        if (pendingInitialDiagnosticSnapshot)
        {
            pendingInitialDiagnosticSnapshot = false;
            if (DedicatedDiagnosticLog.IsEnabled)
            {
                StateManager.WriteDiagnosticSnapshot("dedicated-log-initial");
                DedicatedDiagnosticLog.Flush();
            }
        }

        RefreshActiveMapGatherCharacterBinding();
        ObserveEnabledState();

        var updateStopwatch = Stopwatch.StartNew();
        var slowestSection = "none";
        var slowestMs = 0d;
        var now = DateTime.Now;

        void Measure(string section, Action action)
        {
            var sectionStopwatch = Stopwatch.StartNew();
            action();
            sectionStopwatch.Stop();

            var elapsedMs = sectionStopwatch.Elapsed.TotalMilliseconds;
            if (elapsedMs > slowestMs)
            {
                slowestMs = elapsedMs;
                slowestSection = section;
            }
        }

        try
        {
            var loading = IsAreaTransitionActive();
            if (!loading)
            {
                Measure("emptor-prices", () => EmptorIPC.UpdatePrices(
                    ClientState.IsLoggedIn,
                    marketableKnownMapItemIds,
                    GetEmptorPriceLookupScope()));
                Measure("fate-sync", FateSyncService.Update);
                Measure("food", FoodService.Update);
                Measure("ads-reflection", () => AdsReflectionIpcService.Update());
            }

            Measure("navigation", NavigationService.Update);

            if (!loading && RetainerMapRetrievalService.IsRunning)
            {
                Measure("retainer-map", () =>
                {
                    var enabledMaps = StateManager.HasOwnedMapRun
                        ? StateManager.GetRunnableMapIdsForCurrentRun()
                        : GetCachedRetainerRunnableMapIds();
                    RetainerMapRetrievalService.StartOrTick(enabledMaps);
                });
            }

            if (!loading && now - lastDependencyRefreshAt >= DependencyRefreshInterval)
            {
                lastDependencyRefreshAt = now;
                Measure("dependency-refresh", () => RefreshDependencyStatus(logStatus: false));
            }
        }
        finally
        {
            updateStopwatch.Stop();
            ReportFrameworkHitch(updateStopwatch.Elapsed.TotalMilliseconds, slowestSection, slowestMs);
        }
    }

    private static bool IsAreaTransitionActive()
        => Condition[ConditionFlag.BetweenAreas] || Condition[ConditionFlag.BetweenAreas51];

    private void ReportFrameworkHitch(double elapsedMs, string slowestSection, double slowestMs)
    {
        lastSlowUpdateMs = elapsedMs;
        lastSlowUpdateSource = slowestSection;
        if (elapsedMs < 100d)
            return;

        var now = DateTime.UtcNow;
        if (now < nextFrameworkHitchLogUtc)
            return;

        nextFrameworkHitchLogUtc = now.AddSeconds(5);
        LogWarning(
            "[LootGoblin][HITCH] plugin framework update slow elapsedMs={ElapsedMs:0.0}; slowSection={SlowSection}; slowSectionMs={SlowSectionMs:0.0}; transition={Transition}; state={State}; navState={NavState}; enabled={Enabled}.",
            elapsedMs,
            slowestSection,
            slowestMs,
            IsAreaTransitionActive(),
            StateManager.State,
            NavigationService.State,
            Configuration.Enabled);
    }

    public void RefreshDependencyStatus(bool logStatus = false)
    {
        pluginAvailabilityCache.Clear();
        VNavIPC.CheckAvailability(logStatus);
        MapFlagService.CheckAvailability(logStatus);
        TreasureMapLocationService.CheckAvailability(logStatus);
        RotationPluginIPC.CheckAvailability(logStatus);
        GatherBuddyRebornService.CheckAvailability(logStatus);
        EmptorIPC.RefreshStatus();
    }

    internal EmptorPriceLookupScope GetEmptorPriceLookupScope()
    {
        if (Configuration.IncludeDataCenterTravelForMapPurchases)
        {
            return Configuration.IncludeOceTravelForMapPurchases
                ? EmptorPriceLookupScope.Reachable
                : EmptorPriceLookupScope.Region;
        }

        return Configuration.EnableSameDataCenterMapTravel
            ? EmptorPriceLookupScope.DataCenter
            : EmptorPriceLookupScope.World;
    }

    private static IReadOnlyList<uint> GetMarketableKnownMapItemIds()
    {
        var itemSheet = DataManager.GetExcelSheet<Lumina.Excel.Sheets.Item>();
        if (itemSheet == null)
            return Array.Empty<uint>();

        return TreasureMapData.AllMapItemIds
            .Where(itemId => itemSheet.GetRow(itemId) is { } item && item.ItemSearchCategory.RowId != 0)
            .OrderBy(itemId => itemId)
            .ToArray();
    }

    private IReadOnlyList<uint> GetCachedRetainerRunnableMapIds()
    {
        var enabledSignature = Configuration.EnabledMapTypes is { } enabledMapTypes
            ? string.Join(",", enabledMapTypes)
            : string.Empty;
        var countSignature = Configuration.MapRunCounts == null
            ? string.Empty
            : string.Join(
                ",",
                Configuration.MapRunCounts
                    .OrderBy(kvp => kvp.Key)
                    .Select(kvp => $"{kvp.Key}:{kvp.Value}"));
        var signature = $"{enabledSignature}|{countSignature}";
        if (string.Equals(signature, cachedRetainerRunnableMapIdsSignature, StringComparison.Ordinal))
            return cachedRetainerRunnableMapIds;

        cachedRetainerRunnableMapIds = Configuration.GetRunnableMapIds(TreasureMapData.AllMapItemIds);
        cachedRetainerRunnableMapIdsSignature = signature;
        return cachedRetainerRunnableMapIds;
    }

    private bool TryAppearanceCommand(string args)
    {
        if (!ApplyAppearanceCommand(Configuration, args)) return false;
        Configuration.Save();
        return true;
    }

    internal static bool ApplyAppearanceCommand(Configuration configuration, string args)
    {
        switch (args.Trim().ToLowerInvariant())
        {
            case "lock": configuration.UiWindowsLocked = true; return true;
            case "unlock": configuration.UiWindowsLocked = false; return true;
            case "style":
            case "styling": configuration.UiStylingEnabled = !configuration.UiStylingEnabled; return true;
            case "style on":
            case "styling on": configuration.UiStylingEnabled = true; return true;
            case "style off":
            case "styling off": configuration.UiStylingEnabled = false; return true;
            default: return false;
        }
    }

    private void OnCommand(string command, string args)
    {
        if (TryAppearanceCommand(args)) return;
        var trimmedArgs = args.Trim();
        var arg = trimmedArgs.ToLowerInvariant();

        switch (arg)
        {
            case "config":
            case "settings":
                ConfigWindow.Toggle();
                break;

            case "on":
            case "enable":
                SetBotEnabled(true, "command:on");
                PrintChat("Loot Goblin enabled.");
                break;

            case "start":
                SetBotEnabled(true, "command:start");
                PrintChat(StateManager.Start()
                    ? "Loot Goblin started."
                    : string.IsNullOrWhiteSpace(StateManager.WarningMessage)
                        ? "Loot Goblin not started."
                        : StateManager.WarningMessage);
                break;

            case "stop":
                SetBotEnabled(false, "command:stop");
                StateManager.Stop("command:stop");
                PrintChat("Loot Goblin stopped.");
                break;

            case "off":
            case "disable":
                SetBotEnabled(false, "command:off");
                PrintChat("Loot Goblin disabled.");
                break;

            case "status":
                var status = Configuration.Enabled ? "ENABLED" : "DISABLED";
                PrintChat($"Loot Goblin is {status}.");
                break;

            case "debug":
                Configuration.ShowDebugMapCompletion = !Configuration.ShowDebugMapCompletion;
                Configuration.Save();
                var debugState = Configuration.ShowDebugMapCompletion ? "ON" : "OFF";
                PrintChat($"Diagnostics: {debugState}");
                AddDebugLog($"Diagnostics toggled via command: {debugState}");
                break;

            case "fetchretainer":
                if (RetainerMapRetrievalService.StartManualFetch())
                {
                    PrintChat("Retainer map retrieval started.");
                    AddDebugLog("[RetainerMap] Manual fetch requested.");
                }
                else
                {
                    PrintChat($"Retainer map retrieval not started: {RetainerMapRetrievalService.StatusText}");
                    AddDebugLog($"[RetainerMap] Manual fetch not started: {RetainerMapRetrievalService.StatusText}");
                }
                break;

            default:
                if (arg == "gather")
                {
                    StateManager.StartConfiguredMapGatherCommand();
                    break;
                }

                if (arg.StartsWith("gather ", StringComparison.Ordinal))
                {
                    StateManager.StartMapGatherCommand(trimmedArgs["gather".Length..].Trim());
                    break;
                }

                MainWindow.Toggle();
                break;
        }
    }

    public void PrintChat(string message)
    {
        ChatGui.Print($"[LootGoblin] {message}");
    }

    private void SubscribeChatObservers()
    {
        chatMessageObserver = message => ObserveChatMessage(message.Message.TextValue);
        ChatGui.ChatMessage += chatMessageObserver;
    }

    private void UnsubscribeChatObservers()
    {
        if (chatMessageObserver == null)
            return;

        ChatGui.ChatMessage -= chatMessageObserver;
        chatMessageObserver = null;
    }

    private void ObserveChatMessage(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        StateManager.NotifyChatMessage(text);

        var isPathFailure = IsVnavPathFailure(text);
        var isNavmeshMissing = text.Contains("navmesh", StringComparison.OrdinalIgnoreCase) &&
                               text.Contains("missing", StringComparison.OrdinalIgnoreCase);
        if (!isPathFailure && !isNavmeshMissing)
            return;

        if (NavigationService.NotifyVnavCommandRejectedWhileNavmeshBuilding(text))
            return;

        if (!isPathFailure)
            return;

        StateManager.NotifyVnavPathFailure(text);
    }

    private static bool IsVnavPathFailure(string text)
    {
        return text.Contains("Failed to find path", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("failed to resolve path", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("failed to resolve nav", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("could not find path", StringComparison.OrdinalIgnoreCase) ||
               text.Contains("unable to find path", StringComparison.OrdinalIgnoreCase);
    }

    private bool IsPluginLoaded(string internalName, string? nameFragment = null)
    {
        var key = $"{internalName}|{nameFragment ?? string.Empty}";
        var now = DateTime.UtcNow;
        if (pluginAvailabilityCache.TryGetValue(key, out var cached) && now < cached.ExpiresAtUtc)
            return cached.IsLoaded;

        var loaded = false;
        try
        {
            foreach (var p in PluginInterface.InstalledPlugins)
            {
                if (!p.IsLoaded)
                    continue;

                if (string.Equals(p.InternalName, internalName, StringComparison.OrdinalIgnoreCase))
                {
                    loaded = true;
                    break;
                }

                if (!string.IsNullOrWhiteSpace(nameFragment) &&
                    (p.Name.Contains(nameFragment, StringComparison.OrdinalIgnoreCase) ||
                     p.InternalName.Contains(nameFragment, StringComparison.OrdinalIgnoreCase)))
                {
                    loaded = true;
                    break;
                }
            }
        }
        catch
        {
        }

        pluginAvailabilityCache[key] = new PluginAvailabilityCacheEntry(loaded, now + PluginAvailabilityCacheTtl);
        return loaded;
    }

    public void ShowAdsMissingToast()
    {
        if ((DateTime.Now - lastAdsMissingToastAt).TotalSeconds < 10.0)
            return;

        lastAdsMissingToastAt = DateTime.Now;

        const string message = "ADS is enabled for LootGoblin dungeon phase, but ADS is not installed or loaded. Install ADS or disable it in LootGoblin settings.";
        ToastGui.ShowError(message);
        PrintChat(message);
        AddDebugLog($"[ADS] {message}");
    }

    public void ShowLifestreamMissingToast()
    {
        if ((DateTime.Now - lastLifestreamMissingToastAt).TotalSeconds < 10.0)
            return;

        lastLifestreamMissingToastAt = DateTime.Now;

        const string message = "Lifestream is not installed or loaded. LootGoblin uses Lifestream for /li travel, so install Lifestream before running map travel.";
        ToastGui.ShowError(message);
        PrintChat(message);
        AddDebugLog($"[Lifestream] {message}");
    }

    public void AddDebugLog(string message)
    {
        var entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
        DebugLog.Add(entry);
        if (DebugLog.Count > MaxDebugLogLines)
            DebugLog.RemoveAt(0);

        if (Configuration.DebugMode)
            Log.Debug(message);

        DedicatedDiagnosticLog.Write("EVENT", message);
    }

    internal static void AddDebugLogStatic(string message)
    {
        try
        {
            instance?.AddDebugLog(message);
        }
        catch
        {
            // Diagnostics must never affect plugin behavior.
        }
    }

    public void SetBotEnabled(bool enabled, string source, bool save = true)
    {
        if (!enabled)
            StateManager?.MapRunRequests.RequestCancelCurrent();

        var previous = Configuration.Enabled;
        if (previous == enabled)
        {
            AddDebugLog($"[Control] Enabled already {enabled}; source={source}.");
            return;
        }

        if (!enabled)
            StateManager?.WritePreTerminalSnapshot($"enabled-disable:{source}");

        Configuration.Enabled = enabled;
        observedEnabledState = enabled;
        if (save)
            Configuration.Save();

        AddDebugLog($"[Control] Enabled {previous} -> {enabled}; source={source}.");
        if (enabled)
        {
            StateManager?.ResetDiagnosticTerminalTracking();
            StateManager?.WriteDiagnosticSnapshot($"enabled-enable:{source}");
        }
        else
            DedicatedDiagnosticLog.Flush();
    }

    public void SetDedicatedDiagnosticLogEnabled(bool enabled)
    {
        if (Configuration.EnableDedicatedDiagnosticLog == enabled && DedicatedDiagnosticLog.IsEnabled == enabled)
            return;

        if (enabled)
        {
            if (!TryEnableDedicatedDiagnosticLog("Advanced settings"))
            {
                Configuration.EnableDedicatedDiagnosticLog = false;
                Configuration.Save();
                return;
            }

            Configuration.EnableDedicatedDiagnosticLog = true;
            Configuration.Save();
            AddDebugLog("[Diagnostics] Dedicated diagnostic log enabled from Advanced settings.");
            StateManager?.ResetDiagnosticTerminalTracking();
            StateManager?.WriteDiagnosticSnapshot("dedicated-log-enabled");
            DedicatedDiagnosticLog.Flush();
            return;
        }

        StateManager?.WritePreTerminalSnapshot("dedicated-log-disabled");
        AddDebugLog("[Diagnostics] Dedicated diagnostic log disabled from Advanced settings.");
        DedicatedDiagnosticLog.Flush();
        Configuration.EnableDedicatedDiagnosticLog = false;
        Configuration.Save();
        DedicatedDiagnosticLog.Disable("disabled from Advanced settings");
    }

    public void WriteDiagnosticSnapshotNow()
    {
        StateManager.WriteDiagnosticSnapshot("manual");
        DedicatedDiagnosticLog.Flush();
    }

    public void OpenDiagnosticLogFolder()
    {
        try
        {
            Directory.CreateDirectory(DedicatedDiagnosticLog.DirectoryPath);
            Process.Start("explorer.exe", DedicatedDiagnosticLog.DirectoryPath);
        }
        catch (Exception ex)
        {
            LogError($"[Diagnostics] Could not open diagnostic log folder: {ex.Message}");
        }
    }

    public static void LogWarning(string messageTemplate, params object[] values)
    {
        Log.Warning(messageTemplate, values);
        instance?.DedicatedDiagnosticLog?.WriteCritical("WARN", RenderDiagnosticMessage(messageTemplate, values));
    }

    public static void LogError(string messageTemplate, params object[] values)
    {
        Log.Error(messageTemplate, values);
        instance?.DedicatedDiagnosticLog?.WriteCritical("ERROR", RenderDiagnosticMessage(messageTemplate, values));
    }

    private bool TryEnableDedicatedDiagnosticLog(string source)
    {
        try
        {
            DedicatedDiagnosticLog.Enable();
            return DedicatedDiagnosticLog.IsEnabled;
        }
        catch (Exception ex)
        {
            LogError($"[Diagnostics] Could not enable dedicated diagnostic log from {source}: {ex.Message}");
            return false;
        }
    }

    private void ObserveEnabledState()
    {
        if (Configuration.Enabled == observedEnabledState)
            return;

        var previous = observedEnabledState;
        observedEnabledState = Configuration.Enabled;
        if (!Configuration.Enabled)
        {
            StateManager.MapRunRequests.RequestCancelCurrent();
            StateManager.WritePreTerminalSnapshot("enabled-disable:unattributed");
        }

        AddDebugLog($"[Control][WARN] Unattributed Enabled change {previous} -> {Configuration.Enabled}.");
        if (Configuration.Enabled)
        {
            StateManager.ResetDiagnosticTerminalTracking();
            StateManager.WriteDiagnosticSnapshot("enabled-enable:unattributed");
        }
        else
            DedicatedDiagnosticLog.Flush();
    }

    private static string RenderDiagnosticMessage(string messageTemplate, IReadOnlyList<object> values)
    {
        if (values.Count == 0)
            return messageTemplate;

        return $"{messageTemplate} | values=[{string.Join(", ", values.Select(value => value?.ToString() ?? "null"))}]";
    }

    public void ToggleConfigUi() => ConfigWindow.Toggle();
    internal void OpenMarketboardSettings() => ConfigWindow.OpenMarketboardTab();
    public void ToggleMainUi() => MainWindow.Toggle();

    private static bool ApplyConfigurationMigrations(Configuration configuration, bool isNewConfiguration)
    {
        var changed = configuration.ApplyCompactDefaults();
        if (configuration.Version < 1)
        {
            if (configuration.FinishCommandTriggers != null
                && configuration.FinishCommandTriggers.SequenceEqual(LegacyFinishCommandDefaults, StringComparer.Ordinal))
            {
                configuration.FinishCommandTriggers.Clear();
                configuration.FinishCommandTriggers.AddRange(Configuration.FinishCommandTriggerDefaults);
                changed = true;
            }

            configuration.Version = 1;
            changed = true;
        }

        if (configuration.Version < 2)
        {
            configuration.EnabledMapTypes ??= new List<uint>();
            if (configuration.EnabledMapTypes.Any())
                configuration.UseMapTypeFilter = true;

            configuration.Version = 2;
            changed = true;
        }

        if (configuration.Version < 3)
        {
            configuration.EnabledMapTypes ??= new List<uint>();
            configuration.EnabledMapTypes = configuration.UseMapTypeFilter
                ? configuration.EnabledMapTypes
                    .Where(itemId => itemId != 0)
                    .Distinct()
                    .ToList()
                : new List<uint>();
            configuration.UseMapTypeFilter = true;
            configuration.Version = 3;
            changed = true;
        }

        if (configuration.Version < 4)
        {
            configuration.MapRunCounts ??= new Dictionary<uint, int>();
            foreach (var itemId in configuration.EnabledMapTypes ?? new List<uint>())
            {
                if (itemId != 0 && !configuration.MapRunCounts.ContainsKey(itemId))
                    configuration.MapRunCounts[itemId] = Configuration.MapRunCountMax;
            }

            configuration.NormalizeConfiguredMapRuns();
            configuration.Version = 4;
            changed = true;
        }

        if (configuration.Version < 5)
        {
            configuration.BmrReduceActivationRangeForOutdoorAreas = true;
            configuration.BmrDisableHuntModules = true;
            configuration.Version = 5;
            changed = true;
        }

        if (configuration.Version < 6)
        {
            configuration.TreasureHighLowMode = TreasureHighLowMode.SolveExpectedValue;
            configuration.Version = 6;
            changed = true;
        }

        if (configuration.Version < 7)
        {
            configuration.SelectedCombatJobId = 0;
            configuration.SelectedGatherJobId = 0;
            configuration.GatherEnabledMapTypes ??= new List<uint>();
            configuration.Version = 7;
            changed = true;
        }

        if (configuration.Version < 8)
        {
            configuration.MapGatherCharacterConfigs ??= new MapGatherCharacterConfigStore();
            configuration.Version = 8;
            changed = true;
        }

        if (configuration.Version < 9)
        {
            configuration.MaxMapAllowanceWaitMinutes = 10;
            configuration.Version = 9;
            changed = true;
        }

        if (configuration.Version < 10)
        {
            configuration.PurchaseEnabledMapTypes = new List<uint>();
            configuration.MapPurchaseGilCaps = new Dictionary<uint, int>();
            configuration.EnableSameDataCenterMapTravel = false;
            configuration.MarketWorldStartMode = MarketWorldStartMode.StickySuccess;
            configuration.IncludeDataCenterTravelForMapPurchases = false;
            configuration.IncludeOceTravelForMapPurchases = false;
            configuration.ContinueAfterPartialPartyRestore = true;
            configuration.PartyRestoreTimeoutSeconds = 300;
            configuration.Version = 10;
            changed = true;
        }

        if (configuration.Version < 11)
        {
            if (string.IsNullOrWhiteSpace(configuration.EmptorMarketboardCityKey))
                configuration.EmptorMarketboardCityKey = "limsa";
            configuration.Version = 11;
            changed = true;
        }

        if (configuration.Version < 12)
        {
            // Only an exact previous factory list is migrated. Custom lists and
            // subsequent choices are retained, including per-character overrides.
            LandingCommandDefaults.MigratePreviousFactory(configuration.Version, configuration.LandingOrDutyCommandTriggers,
                configuration.MapGatherCharacterConfigs?.Characters?.Values);
            configuration.Version = 12;
            changed = true;
        }

        configuration.NormalizeConfiguredMapRuns();
        configuration.NormalizeConfiguredJobAndGatherMaps();
        configuration.NormalizeMapPurchaseSettings();
        configuration.MaxMapAllowanceWaitMinutes = Math.Clamp(configuration.MaxMapAllowanceWaitMinutes, 0, 1440);
        configuration.MapGatherCharacterConfigs ??= new MapGatherCharacterConfigStore();
        configuration.MapGatherCharacterConfigs.Normalize();

        if (isNewConfiguration || configuration.LandingOrDutyCommandTriggers == null)
        {
            configuration.LandingOrDutyCommandTriggers = Configuration.CreateDefaultLandingOrDutyCommandTriggers();
            changed = true;
        }

        if (isNewConfiguration || configuration.FinishCommandTriggers == null)
        {
            configuration.FinishCommandTriggers = Configuration.CreateDefaultFinishCommandTriggers();
            changed = true;
        }

        var clampedRepairThreshold = Math.Clamp(configuration.RepairThresholdPercent, 0, 100);
        if (configuration.RepairThresholdPercent != clampedRepairThreshold)
        {
            configuration.RepairThresholdPercent = clampedRepairThreshold;
            changed = true;
        }

        if (!Enum.IsDefined(typeof(RepairMode), configuration.RepairMode))
        {
            configuration.RepairMode = RepairMode.NpcNoInn;
            changed = true;
        }

        if (!Enum.IsDefined(typeof(ReturnWhenDoneDestination), configuration.ReturnWhenDoneDestination))
        {
            configuration.ReturnWhenDoneDestination = ReturnWhenDoneDestination.FC;
            changed = true;
        }

        if (!Enum.IsDefined(typeof(TreasureHighLowMode), configuration.TreasureHighLowMode))
        {
            configuration.TreasureHighLowMode = TreasureHighLowMode.SolveExpectedValue;
            changed = true;
        }

        if (!Enum.IsDefined(typeof(RsrTargetHostileType), configuration.RsrTargetHostileType))
        {
            configuration.RsrTargetHostileType = Configuration.DefaultRsrTargetHostileType;
            changed = true;
        }

        return changed;
    }

    private void LoadMountNames()
    {
        try
        {
            var names = new List<string> { "Mount Roulette" };
            var sheet = DataManager.GetExcelSheet<Lumina.Excel.Sheets.Mount>();
            if (sheet != null)
            {
                foreach (var row in sheet)
                {
                    var name = row.Singular.ToString();
                    if (!string.IsNullOrWhiteSpace(name))
                        names.Add(name);
                }
            }
            names.Sort(1, names.Count - 1, StringComparer.OrdinalIgnoreCase);
            MountNames = names.ToArray();
            Log.Information($"Loaded {MountNames.Length} mount names from game data");
        }
        catch (Exception ex)
        {
            LogError($"Failed to load mount names: {ex.Message}");
            MountNames = new[] { "Mount Roulette", "Company Chocobo" };
        }
    }

    internal void ApplyWindowOpacity(AethertekUI.MaterialWindowOpacity opacity, string windowName, bool guideOpen = false)
    {
        var config = Configuration;
        opacity.Apply(windowName, config.UiWindowOpacityPercent / 100f, config.UiTransparencyEnabled,
            config.UiAutoFade && !guideOpen, config.UiFadedOpacityPercent / 100f, config.UiUnfocusedDelaySeconds, reducedMotion: guideOpen);
    }

    internal void DrawTransparencyToggle()
    {
        var enabled = Configuration.UiTransparencyEnabled;
        if (Dalamud.Bindings.ImGui.ImGui.Checkbox(UiText.T("Transparency") + "###window-transparency-main", ref enabled))
        { Configuration.UiTransparencyEnabled = enabled; Configuration.Save(); }
    }

    internal void DrawWindowSettings()
    {
        var config = Configuration;
        var changed = false;
        var styling = config.UiStylingEnabled;
        if (UiGui.Checkbox("UI styling###UiStylingEnabled", ref styling))
        { config.UiStylingEnabled = styling; changed = true; }
        var locked = config.UiWindowsLocked;
        if (UiGui.Checkbox("Lock window movement and resizing###UiWindowsLocked", ref locked))
        { config.UiWindowsLocked = locked; changed = true; }
        var blur = config.UiColors.HasBackgroundBlur(config.UiColors.Mode);
        if (UiGui.Checkbox("Background blur###UiBackgroundBlur", ref blur))
        { config.UiColors = colorDraft = config.UiColors.WithBackgroundBlur(config.UiColors.Mode, blur); changed = true; }
        ImGui.BeginDisabled(!blur);
        try
        {
            var percent = config.UiColors.BackgroundBlurPercent;
            ImGui.SetNextItemWidth(180 * MaterialTheme.Metrics.Scale);
            if (ImGui.SliderInt(UiText.T("Blur (%)") + "###UiBackgroundBlurPercent", ref percent, 0, 100, "%d%%", ImGuiSliderFlags.AlwaysClamp))
            { config.UiColors = colorDraft = config.UiColors with { BackgroundBlurPercent = percent }; changed = true; }
        }
        finally { ImGui.EndDisabled(); }
        DrawScreenshotPause("transparency-screenshots");
        var showStatus = config.UiShowTitlebarStatus;
        if (ImGui.Checkbox(UiText.T("Show titlebar status") + "###UiShowTitlebarStatus", ref showStatus))
        { config.UiShowTitlebarStatus = showStatus; changed = true; }
        var detailedStatus = config.UiDetailedTitlebarStatus;
        if (ImGui.Checkbox(UiText.T("Detailed titlebar status") + "###UiDetailedTitlebarStatus", ref detailedStatus))
        { config.UiDetailedTitlebarStatus = detailedStatus; changed = true; }
        var compactVisible = config.UiCompactVisibleOnMainWindow;
        if (ImGui.Checkbox(UiText.T("Compact visible on main window") + "###window-compact-visible", ref compactVisible))
        { config.UiCompactVisibleOnMainWindow = compactVisible; changed = true; }
        var transparencyVisible = config.UiTransparencyVisibleOnMainWindow;
        if (ImGui.Checkbox(UiText.T("Transparency visible on main window") + "###window-transparency-visible", ref transparencyVisible))
        { config.UiTransparencyVisibleOnMainWindow = transparencyVisible; changed = true; }
        var languageVisible = config.UiLanguageVisibleOnMainWindow;
        if (ImGui.Checkbox(UiText.T("Language visible on main window") + "###window-language-visible", ref languageVisible))
        { config.UiLanguageVisibleOnMainWindow = languageVisible; changed = true; }
        var enabled = config.UiTransparencyEnabled;
        if (ImGui.Checkbox(UiText.T("Transparency") + "###window-transparency", ref enabled))
        { config.UiTransparencyEnabled = enabled; changed = true; }
        ImGui.BeginDisabled(!config.UiTransparencyEnabled);
        ImGui.SetNextItemWidth(96 * AethertekUI.MaterialTheme.Metrics.Scale);
        var normal = config.UiWindowOpacityPercent;
        if (ImGui.InputInt(UiText.T("Opacity (%)") + "###window-opacity", ref normal))
        { config.UiWindowOpacityPercent = normal; changed = true; }
        var autoFade = config.UiAutoFade;
        if (ImGui.Checkbox(UiText.T("Auto-fade when unfocused") + "###window-auto-fade", ref autoFade))
        { config.UiAutoFade = autoFade; changed = true; }
        ImGui.BeginDisabled(!config.UiAutoFade);
        ImGui.SetNextItemWidth(96 * AethertekUI.MaterialTheme.Metrics.Scale);
        var faded = config.UiFadedOpacityPercent;
        if (ImGui.InputInt(UiText.T("Unfocused opacity (%)") + "###window-faded-opacity", ref faded))
        { config.UiFadedOpacityPercent = faded; changed = true; }
        ImGui.SetNextItemWidth(96 * AethertekUI.MaterialTheme.Metrics.Scale);
        var delay = config.UiUnfocusedDelaySeconds;
        if (ImGui.InputInt(UiText.T("Unfocused delay (seconds)") + "###window-unfocused-delay", ref delay))
        { config.UiUnfocusedDelaySeconds = delay; changed = true; }
        ImGui.EndDisabled();
        ImGui.EndDisabled();
        if (changed) Configuration.Save();
        DrawLcarsSounds();
    }

    private bool LcarsActive => Configuration.UiStylingEnabled && Configuration.UiColors?.Mode == MaterialColorMode.Lcars;

    private void PlayLcarsSound(MaterialUiSoundCue cue)
    {
        if (!LcarsActive || Configuration.UiLcarsSoundsMuted) return;
        (uiSoundPlayer ??= new MaterialUiSoundPlayer()).TryPlay(cue);
    }

    private void SetLcarsSounds(bool enabled)
    {
        Configuration.UiLcarsSoundsMuted = !enabled;
        if (!enabled) ReleaseUiSounds();
        Configuration.Save();
    }

    private void DrawLcarsSounds()
    {
        MaterialSettings.Section(UiText.T("LCARS UI sounds"));
        ImGui.BeginDisabled(!LcarsActive);
        try
        {
            var enabled = !Configuration.UiLcarsSoundsMuted;
            if (UiGui.Checkbox("UI sounds", ref enabled)) SetLcarsSounds(enabled);
            UiGui.TextWrapped("Custom UI tones. The titlebar speaker toggles the same setting.");
            ImGui.BeginDisabled(Configuration.UiLcarsSoundsMuted);
            try
            {
                var activeTheme = MaterialTheme.Current;
                var feedback = activeTheme.Feedback;
                bool preview;
                try { activeTheme.Feedback = null; preview = UiGui.Button("Preview sound"); }
                finally { activeTheme.Feedback = feedback; }
                MaterialLcars.Feedback(preview, MaterialUiSoundCue.Preview);
            }
            finally { ImGui.EndDisabled(); }
            if (uiSoundPlayer?.Error is not null) UiGui.TextWrapped("Audio output is unavailable.");
        }
        finally { ImGui.EndDisabled(); }
        if (!LcarsActive) UiGui.TextDisabled("Select LCARS to use UI sounds.");
        else if (Configuration.UiLcarsSoundsMuted) UiGui.TextDisabled("Turn on UI sounds to preview.");
    }

    internal void DrawLcarsQuickPreferences()
    {
        MaterialLcars.PanelHeading(UiText.T("Window appearance"), 0);
        foreach (var mode in new[] { MaterialColorMode.Auto, MaterialColorMode.Picker, MaterialColorMode.Lcars })
        {
            var caption = mode == MaterialColorMode.Lcars ? "LCARS" : mode.ToString();
            if (mode != MaterialColorMode.Auto)
            {
                var right = ImGui.GetWindowPos().X + ImGui.GetWindowContentRegionMax().X;
                var required = ImGui.GetFrameHeight() + MaterialText.Measure(UiText.T(caption)).X + ImGui.GetStyle().ItemInnerSpacing.X;
                if (ImGui.GetItemRectMax().X + ImGui.GetStyle().ItemSpacing.X + required <= right) ImGui.SameLine();
            }
            if (UiGui.RadioButton(caption + "##MainColour", Configuration.UiColors.Mode == mode)
                && Configuration.UiColors.Mode != mode)
            {
                Configuration.UiColors = Configuration.UiColors with { Mode = mode };
                Configuration.Save();
            }
        }
        var enabled = !Configuration.UiLcarsSoundsMuted;
        ImGui.BeginDisabled(!LcarsActive);
        try { if (UiGui.Checkbox("UI sounds", ref enabled)) SetLcarsSounds(enabled); }
        finally { ImGui.EndDisabled(); }
    }

    internal void DrawLanguageSelector()
    {
        var language = appliedLanguage;
        using var controls = MaterialControls.Push(LootGoblinPresentation.Controls(Configuration.UiCompact ? 28 : 32, 18));
        if (!MaterialAppearanceSelector.DrawLanguage("appearance", ref language, languageOptions, 140)) return;
        Configuration.UiLanguage = language;
        Configuration.Save();
    }
}
