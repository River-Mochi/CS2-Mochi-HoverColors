// <copyright file="Setting.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Settings/Setting.cs
// Purpose: Defines Hover Colors settings, persistent storage, and the Options UI surface.
// Note: the in-city panel color settings are intentionally NOT decorated for Options UI — they are
// persisted here, read by cs2/api bindings, and applied by Systems/HoverColorsUISystem.cs.

namespace HoverColors
{
    using Colossal.IO.AssetDatabase; // FileLocation
    using Game.Input;       // BindingKeyboard
    using Game.Modding;     // IMod
    using Game.Settings;    // ModSetting, attributes
    using Game.UI;          // Unit.kPercentage

    [FileLocation("ModsSettings/HoverColors/HoverColors")]
    [SettingsUITabOrder(Actions, KeyBindings, About)]
    [SettingsUIGroupOrder(kToolColors, kPanel, kReset, kKeyBindings, kAboutInfo, kAboutLinks, kAboutDedication)]
    [SettingsUIShowGroupName(kToolColors, kPanel, kReset, kKeyBindings, kAboutDedication)]
    public partial class HoverColorsSettings : ModSetting
    {
        // Tab IDs
        public const string Actions = "Actions";
        public const string KeyBindings = "KeyBindings";
        public const string About = "About";

        // Group IDs
        internal const string kToolColors = "kToolColors";
        internal const string kPanel = "kPanel";
        internal const string kReset = "kReset";
        internal const string kKeyBindings = "kKeyBindings";
        internal const string kAboutInfo = "kAboutInfo";
        internal const string kAboutLinks = "kAboutLinks";
        internal const string kAboutDedication = "kAboutDedication";

        // Default to the game's dark panel style.
        internal const int kPanelStyleDark = 0;
        internal const int kPanelStyleStandard = 1;

        internal const int kLauncherTopLeft = 0;
        internal const int kLauncherTopRight = 1;
        internal const int kLauncherUniversalMenu = 2;

        private int m_PanelStyle = kPanelStyleDark;

        internal const int kMinPanelOpacityPercent = 30;
        internal const int kMaxPanelOpacityPercent = 100;

        // Glass Custom panel new install slider opacity setting 70% as a little transparent starter since player should see instant difference from Dark panel.
        internal const int kDefaultPanelOpacityPercent = 70;

        private int m_PanelOpacityPercent = kDefaultPanelOpacityPercent;

        internal static int ClampPanelOpacity(int value)
        {
            int snapped = (int)System.Math.Round(value / 5.0) * 5;
            return System.Math.Max(kMinPanelOpacityPercent, System.Math.Min(kMaxPanelOpacityPercent, snapped));
        }

        internal const int kToolColorModeRecommended = 0;
        internal const int kToolColorModeVanilla = 1;
        internal const int kToolColorModeCustom = 2;

        internal const int kGuidelineColorPresetVanilla = 0;
        internal const int kGuidelineColorPresetCustom = 4;

        internal const int kGuidelineDashedColorPresetVanilla = 0;
        internal const int kGuidelineDashedColorPresetYellow = 1;
        internal const int kGuidelineDashedColorPresetGreen = 2;
        // Value 3 used to be an old test color; now it is Mochi Blue.
        internal const int kGuidelineDashedColorPresetMochiBlue = 3;
        internal const int kGuidelineDashedColorPresetCyanBlue = 4;
        internal const int kGuidelineDashedColorPresetCustom = 5;

        // Outline thickness is stored as a multiplier on the vanilla shader width, not as a raw
        // width, so 1.0 always means "whatever this game build's _OutlineWidth actually is".
        internal const float kMinOutlineThicknessScale = 0f;
        internal const float kMaxOutlineThicknessScale = 2f;

        // Two distinct meanings that used to share one constant:
        //   mod default  - what a fresh install / never-initialized save starts on
        //   vanilla      - the captured runtime _OutlineWidth, i.e. "no change vs the game"
        // Fresh installs start at the vanilla width; players who want thinner or thicker set it
        // themselves. Equal to kVanillaOutlineThicknessScale today, kept separate because they mean
        // different things: one is "what a new install gets", the other is "what the game shipped".
        internal const float kModDefaultOutlineThicknessScale = 1f;
        internal const float kVanillaOutlineThicknessScale = 1f;

        // Overlay buffers can be narrowed without changing their authored geometry or bounds.
        // Values above vanilla would require expanding the renderer's draw/culling geometry.
        internal const float kMinOverlayThicknessScale = 0.1f;
        internal const float kMaxOverlayThicknessScale = 1f;

        // Centralized default for the guideline opacity slider.
        // Vanilla CS2 is 100; lower = more transparent. Keep TSX fallback bindings in sync.
        internal const int kDefaultGuidelineOpacityPercent = 70;

        // Kept for old local test .coc files. The city icon now resets guidelines to mod defaults.
        public int GuidelineDefaultPercent { get; set; }

        private const string kAboutLinksRow = "kAboutLinksRow";
        internal const string kResetRow = "kResetRow";

        // Same Paradox URL pattern as CityWatchdog — lands on River-Mochi's author page filtered to CS2.
        private const string kUrlParadox =
            "https://mods.paradoxplaza.com/authors/River-mochi/cities_skylines_2?games=cities_skylines_2&orderBy=desc&sortBy=best&time=alltime";

        // -----------------------------------------------------------------------
        // In-city color-picker bindings (driven by Systems/HoverColorsUISystem)
        // These are data fields the cs2/api bindings read/write
        // and the OutlineColorSystem applies. Field layout after the post-alpha redesign:
        //   - OutlineR/G/B → regular hover outline/fill color
        //   - OwnerR/G/B   → parent/owner highlight color, e.g. main building while placing sub-buildings
        //   - OutlineA     → outline halo edge opacity  (material _OuterColor.a)
        //   - FillA        → fill overlay opacity inside the silhouette (material _InnerColor.a)
        //   - FillR/G/B    → fill tint inside the silhouette             (material _InnerColor.RGB)
        //   - OutlineThicknessScale → multiplier on the captured vanilla material _OutlineWidth
        // -----------------------------------------------------------------------

        [SettingsUIHidden]
        public float OutlineR { get; set; }

        [SettingsUIHidden]
        public float OutlineG { get; set; }

        [SettingsUIHidden]
        public float OutlineB { get; set; }

        [SettingsUIHidden]
        public float OutlineA { get; set; }

        [SettingsUIHidden]
        public float OwnerR { get; set; }

        [SettingsUIHidden]
        public float OwnerG { get; set; }

        [SettingsUIHidden]
        public float OwnerB { get; set; }

        [SettingsUIHidden]
        public float OwnerA { get; set; }

        [SettingsUIHidden]
        public float FillA { get; set; }

        // Fill tint. The outline material carries this as _InnerColor.RGB, which the fullscreen
        // outline pass combines with the per-object hover color, so white reproduces the old
        // behavior of the fill simply taking the Outline color.
        [SettingsUIHidden]
        public float FillR { get; set; }

        [SettingsUIHidden]
        public float FillG { get; set; }

        [SettingsUIHidden]
        public float FillB { get; set; }

        // Inert. SetDefaults() sets this true and nothing in the mod ever clears it, so it is always
        // true: it never differs from the default instance and is therefore never written to the
        // .coc, and the few `&& ...Initialized` reads in Triggers.cs always evaluate to true.
        //
        // These five flags were meant to tell an upgrading save from a fresh install. They cannot -
        // see Setting.Defaults.cs and docs for why. Removing them and simplifying their reads is
        // safe and is a candidate for a quiet release; it is left alone here to keep the settings
        // load path untouched before a publish.
        [SettingsUIHidden]
        public bool FillColorInitialized { get; set; }

        [SettingsUIHidden]
        public float OutlineThicknessScale { get; set; }

        [SettingsUIHidden]
        public float SurfaceBorderThicknessScale { get; set; }

        [SettingsUIHidden]
        public float SurfaceControlPointScale { get; set; } = 1f;

        [SettingsUIHidden]
        public float ExtractorBorderThicknessScale { get; set; }

        [SettingsUIHidden]
        public float ExtractorControlPointScale { get; set; } = 1f;

        [SettingsUIHidden]
        public bool SurfaceScaleWithZoom { get; set; }

        [SettingsUIHidden]
        public bool ExtractorScaleWithZoom { get; set; }

        [SettingsUIHidden]
        public float GuidelineDashedThicknessScale { get; set; }

        // Legacy serialized preference; RRE now owns the live filter.
        [SettingsUIHidden]
        public bool RoadAngleTooltipsHidden { get; set; }

        internal const float kDefaultAngleArcR = 89f / 255f;
        internal const float kDefaultAngleArcG = 1f;
        internal const float kDefaultAngleArcB = 115f / 255f;

        [SettingsUIHidden]
        public float AngleArcR { get; set; } = kDefaultAngleArcR;

        [SettingsUIHidden]
        public float AngleArcG { get; set; } = kDefaultAngleArcG;

        [SettingsUIHidden]
        public float AngleArcB { get; set; } = kDefaultAngleArcB;

        // Inert, like FillColorInitialized. Triggers.cs reads it in three places, but it is always
        // true so `&& OutlineThicknessInitialized` never changes the result.
        [SettingsUIHidden]
        public bool OutlineThicknessInitialized { get; set; }

        // District overlay color. Disabled by default so we do not touch vanilla/other-mod
        // district prefabs until the player picks a color from the in-game District picker.
        [SettingsUIHidden]
        public bool DistrictColorEnabled { get; set; }

        [SettingsUIHidden]
        public float DistrictR { get; set; }

        [SettingsUIHidden]
        public float DistrictG { get; set; }

        [SettingsUIHidden]
        public float DistrictB { get; set; }

        [SettingsUIHidden]
        public float DistrictA { get; set; }

        // Latest "All" name and park colors the player picked. Each city saves its own effective
        // colors (HCDistrictCityColors); these only initialize cities without HC data.
        [SettingsUIHidden]
        public bool DistrictNameColorEnabled { get; set; }

        // Global visibility preferences, independent of city-save colors.
        // Import native visibility once, when the first city is ready.
        [SettingsUIHidden]
        public bool DistrictNameVisibilityInitialized { get; set; }

        [SettingsUIHidden]
        public bool DistrictAreaVisibilityInitialized { get; set; }

        [SettingsUIHidden]
        public bool HideDistrictNames { get; set; }

        [SettingsUIHidden]
        public bool HideParkDistrictNames { get; set; }

        [SettingsUIHidden]
        public bool ShowCityDistrictAreas { get; set; }

        [SettingsUIHidden]
        public bool ShowParkDistrictAreas { get; set; }

        [SettingsUIHidden]
        public float DistrictNameR { get; set; }

        [SettingsUIHidden]
        public float DistrictNameG { get; set; }

        [SettingsUIHidden]
        public float DistrictNameB { get; set; }

        [SettingsUIHidden]
        public bool ParkAreaColorEnabled { get; set; }

        [SettingsUIHidden]
        public float ParkAreaR { get; set; }

        [SettingsUIHidden]
        public float ParkAreaG { get; set; }

        [SettingsUIHidden]
        public float ParkAreaB { get; set; }

        [SettingsUIHidden]
        public bool ParkNameColorEnabled { get; set; }

        [SettingsUIHidden]
        public float ParkNameR { get; set; }

        [SettingsUIHidden]
        public float ParkNameG { get; set; }

        [SettingsUIHidden]
        public float ParkNameB { get; set; }

        [SettingsUIHidden]
        public float DistrictBorderWidthScale { get; set; } = 1f;

        [SettingsUIHidden]
        public float DistrictDrawingWidthScale { get; set; } = 1f;

        // A negative opacity inherits the authored or existing global color opacity.
        [SettingsUIHidden]
        public float DistrictBorderOpacityOverride { get; set; } = -1f;

        [SettingsUIHidden]
        public float DistrictFillOpacityOverride { get; set; } = -1f;

        // Existing saves inherit the previously shared appearance once.
        [SettingsUIHidden]
        public bool DistrictAppearanceInitialized { get; set; }

        [SettingsUIHidden]
        public float ParkDistrictBorderWidthScale { get; set; } = 1f;

        [SettingsUIHidden]
        public float ParkDistrictBorderOpacityOverride { get; set; } = -1f;

        [SettingsUIHidden]
        public float ParkDistrictFillOpacityOverride { get; set; } = -1f;

        [SettingsUIHidden]
        public bool DistrictScaleWithZoom { get; set; }

        [SettingsUIHidden]
        public bool ParkDistrictScaleWithZoom { get; set; }

        [SettingsUIHidden]
        public float DistrictGlowStrength { get; set; } = 1f;

        [SettingsUIHidden]
        public float ParkDistrictGlowStrength { get; set; } = 1f;

        // -----------------------------------------------------------------------
        // Player-editable preset slots (slots 1 + 2 on the in-city panel)
        // Not decorated for Options UI. Each slot stores the same values as the
        // live swatch (Outline RGBA + Fill RGBA). The panel's Save button overwrites a slot
        // with the current live color; the slot button applies it back. Persisted in the
        // .coc like the live values, so the in-city panel restores them after a reboot.
        // -----------------------------------------------------------------------

        [SettingsUIHidden]
        public float Preset1R { get; set; }

        [SettingsUIHidden]
        public float Preset1G { get; set; }

        [SettingsUIHidden]
        public float Preset1B { get; set; }

        [SettingsUIHidden]
        public float Preset1A { get; set; }

        [SettingsUIHidden]
        public float Preset1FillA { get; set; }

        [SettingsUIHidden]
        public float Preset1FillR { get; set; }

        [SettingsUIHidden]
        public float Preset1FillG { get; set; }

        [SettingsUIHidden]
        public float Preset1FillB { get; set; }

        [SettingsUIHidden]
        public float Preset2R { get; set; }

        [SettingsUIHidden]
        public float Preset2G { get; set; }

        [SettingsUIHidden]
        public float Preset2B { get; set; }

        [SettingsUIHidden]
        public float Preset2A { get; set; }

        [SettingsUIHidden]
        public float Preset2FillA { get; set; }

        [SettingsUIHidden]
        public float Preset2FillR { get; set; }

        [SettingsUIHidden]
        public float Preset2FillG { get; set; }

        [SettingsUIHidden]
        public float Preset2FillB { get; set; }

        // Four persisted preset slots shown as two buttons in the in-city panel.
        // ActivePresetSet 0 = Set A, 1 = Set B. The panel still shows P1/P2 only.
        // Save P1/P2 writes to the currently active set, so players can keep four colors.
        internal const int kPresetSetA = 0;
        internal const int kPresetSetB = 1;

        // Set A, slot 1: pale warm cream, approx RGB 224, 224, 202. Exact picker values are kept
        // rather than rounded to x/255 so the shipped swatch is the colour that was chosen.
        // Stored preset colors are independent of the fresh-install live Outline color.
        internal const float kPresetA1R = 0.8770671f, kPresetA1G = 0.879998f, kPresetA1B = 0.7919982f;
        internal const float kPresetA1A = 0.80f, kPresetA1FillA = 0f;

        internal const float kPresetA2R = 140f / 255f, kPresetA2G = 140f / 255f, kPresetA2B = 171f / 255f;
        internal const float kPresetA2A = 0.5f, kPresetA2FillA = 0f;

        internal const float kPresetB1R = 121f / 255f, kPresetB1G = 155f / 255f, kPresetB1B = 156f / 255f;
        internal const float kPresetB1A = 0.70f, kPresetB1FillA = 0f;


        internal const float kPresetB2R = 0.25f, kPresetB2G = 0.15f, kPresetB2B = 0.25f;
        internal const float kPresetB2A = 0.5f, kPresetB2FillA = 0f;

        // Inert, like FillColorInitialized. Never read.
        [SettingsUIHidden]
        public bool PresetSetsInitialized { get; set; }

        [SettingsUIHidden]
        public int ActivePresetSet { get; set; }

        [SettingsUIHidden]
        public float PresetAlt1R { get; set; }

        [SettingsUIHidden]
        public float PresetAlt1G { get; set; }

        [SettingsUIHidden]
        public float PresetAlt1B { get; set; }

        [SettingsUIHidden]
        public float PresetAlt1A { get; set; }

        [SettingsUIHidden]
        public float PresetAlt1FillA { get; set; }

        [SettingsUIHidden]
        public float PresetAlt1FillR { get; set; }

        [SettingsUIHidden]
        public float PresetAlt1FillG { get; set; }

        [SettingsUIHidden]
        public float PresetAlt1FillB { get; set; }

        [SettingsUIHidden]
        public int PresetAlt1GuidelinePercent { get; set; }

        [SettingsUIHidden]
        public float PresetAlt2R { get; set; }

        [SettingsUIHidden]
        public float PresetAlt2G { get; set; }

        [SettingsUIHidden]
        public float PresetAlt2B { get; set; }

        [SettingsUIHidden]
        public float PresetAlt2A { get; set; }

        [SettingsUIHidden]
        public float PresetAlt2FillA { get; set; }

        [SettingsUIHidden]
        public float PresetAlt2FillR { get; set; }

        [SettingsUIHidden]
        public float PresetAlt2FillG { get; set; }

        [SettingsUIHidden]
        public float PresetAlt2FillB { get; set; }

        [SettingsUIHidden]
        public int PresetAlt2GuidelinePercent { get; set; }


        // Non-destructive preset defaults toggle.
        // Reset temporarily shows the four mod default colors; second click restores this backup.
        [SettingsUIHidden]
        public bool PresetDefaultsToggleActive { get; set; }

        [SettingsUIHidden]
        public bool PresetDefaultsToggleHasBackup { get; set; }

        [SettingsUIHidden]
        public int PresetDefaultsBackupActiveSet { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup1R { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup1G { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup1B { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup1A { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup1FillA { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup1FillR { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup1FillG { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup1FillB { get; set; }

        [SettingsUIHidden]
        public int PresetDefaultsBackup1GuidelinePercent { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup2R { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup2G { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup2B { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup2A { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup2FillA { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup2FillR { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup2FillG { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackup2FillB { get; set; }

        [SettingsUIHidden]
        public int PresetDefaultsBackup2GuidelinePercent { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt1R { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt1G { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt1B { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt1A { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt1FillA { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt1FillR { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt1FillG { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt1FillB { get; set; }

        [SettingsUIHidden]
        public int PresetDefaultsBackupAlt1GuidelinePercent { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt2R { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt2G { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt2B { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt2A { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt2FillA { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt2FillR { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt2FillG { get; set; }

        [SettingsUIHidden]
        public float PresetDefaultsBackupAlt2FillB { get; set; }

        [SettingsUIHidden]
        public int PresetDefaultsBackupAlt2GuidelinePercent { get; set; }



        // Guideline opacity saved per outline preset; guideline colors stay independent.
        [SettingsUIHidden]
        public int Preset1GuidelinePercent { get; set; }

        [SettingsUIHidden]
        public int Preset2GuidelinePercent { get; set; }


        // Large guide circles/spacing lines (GuideLineSettingsData Low + VeryLow).
        // Alpha is independent from the dashed alignment guideline opacity slider.
        [SettingsUIHidden]
        public float GuidelineLinesR { get; set; }

        [SettingsUIHidden]
        public float GuidelineLinesG { get; set; }

        [SettingsUIHidden]
        public float GuidelineLinesB { get; set; }

        [SettingsUIHidden]
        public float GuidelineLinesA { get; set; }

        // Road/tool preview overlay body (GuideLineSettingsData Medium).
        [SettingsUIHidden]
        public float GuidelinePreviewR { get; set; }

        [SettingsUIHidden]
        public float GuidelinePreviewG { get; set; }

        [SettingsUIHidden]
        public float GuidelinePreviewB { get; set; }

        [SettingsUIHidden]
        public float GuidelinePreviewA { get; set; }

        // Dashed alignment guide line color (GuideLineSettingsData High).
        // Opacity stays controlled by GuidelineOpacityPercent.
        [SettingsUIHidden]
        public int GuidelineDashedColorPreset { get; set; }

        [SettingsUIHidden]
        public float GuidelineDashedR { get; set; }

        [SettingsUIHidden]
        public float GuidelineDashedG { get; set; }

        [SettingsUIHidden]
        public float GuidelineDashedB { get; set; }

        // Guidelines icon toggle backup. First click saves S1/S2/S3 + opacity and applies vanilla;
        // next click restores those values.
        [SettingsUIHidden]
        public bool GuidelineVanillaToggleActive { get; set; }

        [SettingsUIHidden]
        public bool GuidelineVanillaToggleHasBackup { get; set; }

        [SettingsUIHidden]
        public int GuidelineBackupLinesColorPreset { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupLinesR { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupLinesG { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupLinesB { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupLinesA { get; set; }

        [SettingsUIHidden]
        public int GuidelineBackupPreviewColorPreset { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupPreviewR { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupPreviewG { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupPreviewB { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupPreviewA { get; set; }

        [SettingsUIHidden]
        public int GuidelineBackupDashedColorPreset { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupDashedR { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupDashedG { get; set; }

        [SettingsUIHidden]
        public float GuidelineBackupDashedB { get; set; }

        [SettingsUIHidden]
        public int GuidelineBackupOpacityPercent { get; set; }

        // -----------------------------------------------------------------------
        // Actions tab — Tool color behavior
        // -----------------------------------------------------------------------
        // This controls temporary effective colors only. It never overwrites the
        // player's saved swatch color in ModsSettings/HoverColors/HoverColors.coc.

        [SettingsUIDropdown(typeof(HoverColorsSettings), nameof(GetToolColorModeItems))]
        [SettingsUISection(Actions, kToolColors)]
        public int ToolColorMode { get; set; }

        [SettingsUISection(Actions, kToolColors)]
        public bool UseOverlapWarningColor { get; set; }

        // NetLanes cover EDT-style fences/hedges/markings through NetTool.
        // ON lets those detail tools use custom HC colors while normal roads keep road overrides.
        [SettingsUISection(Actions, kToolColors)]
        public bool UseCustomColorsForNetLanes { get; set; }

        // Legacy experimental overlay preference; retained for settings compatibility.
        [SettingsUIHidden]
        public bool BoostInvisibleNetworks { get; set; }

        [SettingsUIHidden]
        public int InvisibleNetworkIntensityPercent { get; set; } = 50;

        // -----------------------------------------------------------------------
        // Actions tab — Panel readability and help
        // -----------------------------------------------------------------------
        // Options UI lists a group in declaration order, so this block is ordered the way it should
        // read on screen: Panel style, then Panel opacity.

        // Superseded by PanelStyle. Kept as persisted field so an upgrading player's existing
        // choice survives, and kept in sync by the PanelStyle setter so anything still reading it
        // (the UI binding, presets) sees the same answer. Hidden, never shown in Options again.
        [SettingsUIHidden]
        public bool UseDarkerPanel { get; set; }

        // Inert, like FillColorInitialized. Never read. The legacy UseDarkerPanel field below is a
        // separate matter: PanelStyle's setter mirrors into it so both agree.
        [SettingsUIHidden]
        public bool PanelStyleInitialized { get; set; }

        // Dark hands the surface to the vanilla panel: it follows the game's Legacy/Modern skin and
        // the game's own Interface Opacity. Standard is the Hover Colors glass surface and is the
        // only one the opacity slider below applies to.
        [SettingsUIDropdown(typeof(HoverColorsSettings), nameof(GetPanelStyleItems))]
        [SettingsUISection(Actions, kPanel)]
        public int PanelStyle
        {
            get => m_PanelStyle;
            set
            {
                m_PanelStyle = value == kPanelStyleStandard ? kPanelStyleStandard : kPanelStyleDark;
                UseDarkerPanel = m_PanelStyle == kPanelStyleDark;
            }
        }

        // Drives SettingsUIHideByCondition on the opacity slider below.
        public bool IsDarkPanel() => PanelStyle == kPanelStyleDark;

        // Background alpha for the in-city panel, 30-100 in steps of 5. Applied as discrete
        // background classes in SCSS; CSS opacity is deliberately not used because it would fade
        // the text, icons and swatches too.
        //
        // Hidden rather than greyed out when Dark is selected. Dark is painted by the game, so this
        // slider has nothing to act on there, and a disabled control still invites the question of
        // why it does nothing - the previous greyed-out version was the confusing part.
        [SettingsUISlider(min = kMinPanelOpacityPercent, max = kMaxPanelOpacityPercent, step = 5, scalarMultiplier = 1, unit = Unit.kPercentage)]
        [SettingsUIHideByCondition(typeof(HoverColorsSettings), nameof(IsDarkPanel))]
        [SettingsUISection(Actions, kPanel)]
        public int PanelOpacityPercent
        {
            get => m_PanelOpacityPercent;
            set => m_PanelOpacityPercent = ClampPanelOpacity(value);
        }


        [SettingsUIDropdown(typeof(HoverColorsSettings), nameof(GetLauncherLocationItems))]
        [SettingsUISetter(typeof(HoverColorsSettings), nameof(SetLauncherLocation))]
        [SettingsUISection(Actions, kPanel)]
        public int LauncherLocation { get; set; }


        // Legacy serialized preference. Old settings may still contain false.
        // Keep the property for asset compatibility, but always show help.
        [SettingsUIHidden]
        public bool PanelTooltipsEnabled
        {
            get => true;
            set { }
        }

        // Hidden in-city preference: collapses panel to outline row only.
        // Title-bar arrow toggle (no Options UI setting for it)
        [SettingsUIHidden]
        public bool PanelCollapsed { get; set; }

        [SettingsUIHidden]
        public bool GuidelinesExpanded { get; set; }

        [SettingsUIHidden]
        public bool AreasExpanded { get; set; }

        [SettingsUIHidden]
        public bool DistrictAppearanceExpanded { get; set; } = true;

        [SettingsUIHidden]
        public bool PanelPositionSet { get; set; }

        [SettingsUIHidden]
        public int PanelPositionX { get; set; }

        [SettingsUIHidden]
        public int PanelPositionY { get; set; }

        // Eye button state. Keeps player's saved color/alpha untouched while normal hover is hidden.
        [SettingsUIHidden]
        public bool HoverHighlightsSuppressed { get; set; }

        // Hidden in-city preference for Surface tool button/hotkey.
        // Default ON because players mainly use this to see layered surfaces clearly.
        [SettingsUIHidden]
        public bool SurfaceToolAreasSuppressed { get; set; }

        // Hidden in-city preference for Specialized Industry area fill previews.
        // This is AreaTypeMask.Lots, must be handled with Surface in one system.
        [SettingsUIHidden]
        public bool SpecializedIndustryAreasSuppressed { get; set; }

        // Inert, like FillColorInitialized. Triggers.cs reads it once, where it is always true.
        [SettingsUIHidden]
        public bool SpecializedIndustryAreasSuppressionInitialized { get; set; }

        // -----------------------------------------------------------------------
        // Guidelines (in-city panel only)
        // -----------------------------------------------------------------------
        // All guideline controls live on the city panel now, so none of these appear in Options.
        // They are still persisted here and still read by the cs2/api bindings.

        [SettingsUIHidden]
        public int GuidelineLinesColorPreset { get; set; }

        [SettingsUIHidden]
        public int GuidelinePreviewColorPreset { get; set; }

        [SettingsUIHidden]
        public int GuidelineOpacityPercent { get; set; }

        // -----------------------------------------------------------------------
        // Key Bindings tab
        // -----------------------------------------------------------------------

        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.J, Mod.kTogglePanelActionName)]
        public ProxyBinding TogglePanelBinding { get; set; }

        // Unbound keybind by default so HC cannot collide with other mod/game shortcut.
        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.None, Mod.kToggleHighlightsActionName)]
        public ProxyBinding ToggleHoverHighlightsBinding { get; set; }

        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.None, Mod.kToggleInvisibleNetworksActionName)]
        public ProxyBinding ToggleInvisibleNetworksBinding { get; set; }

        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.K, Mod.kTogglePresetActionName)]
        public ProxyBinding TogglePresetBinding { get; set; }



        // -----------------------------------------------------------------------
        // About tab
        // -----------------------------------------------------------------------

        [SettingsUISection(About, kAboutInfo)]
        public string NameText => Mod.ModName;

        [SettingsUISection(About, kAboutInfo)]
        public string VersionText => Mod.ModVersion + " " + Mod.BuildDisplayName;

        [SettingsUIButtonGroup(kAboutLinksRow)]
        [SettingsUIButton]
        [SettingsUISection(About, kAboutLinks)]
        public bool OpenParadox
        {
            set
            {
                if (value)
                {
                    TryOpenUrl(kUrlParadox);
                }
            }
        }

        [SettingsUISection(About, kAboutDedication)]
        public string MochiDedicationText => string.Empty;

        // -----------------------------------------------------------------------
        // Construction
        // -----------------------------------------------------------------------

        public HoverColorsSettings(IMod mod) : base(mod)
        {
            SetDefaults();
        }
    }
}
