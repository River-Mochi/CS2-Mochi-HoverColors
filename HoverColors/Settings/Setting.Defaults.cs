// <copyright file="Setting.Defaults.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Settings/Setting.Defaults.cs
// Purpose: Default values for HoverColorsSettings.

namespace HoverColors
{
    using HoverColors.Systems;

    public partial class HoverColorsSettings
    {
        public override void SetDefaults()
        {
            // Start with the game's captured vanilla blue when available. The capture properties
            // contain the known vanilla fallback until the rendering system reads the live values.
            // Existing users keep their saved live color when their .coc loads.
            UnityEngine.Color hovered = OutlineColorSystem.CapturedHoveredColor;
            OutlineR = hovered.r;
            OutlineG = hovered.g;
            OutlineB = hovered.b;
            OutlineA = OutlineColorSystem.CapturedOutlineA;

            // Vanilla parent/owner green used for sub-building placement and owned objects.
            OwnerR = 0.247f;
            OwnerG = 0.981f;
            OwnerB = 0.247f;
            OwnerA = 0.702f;

            // FillA=0 matches vanilla silhouette hover behavior. It also removes the valid
            // building-lot placement fill now that those previews use the same Fill swatch.
            FillA = 0f;

            // White is the neutral tint: the fill renders in the Outline color, same as before the
            // fill had its own swatch. Matches the vanilla material _InnerColor RGB.
            FillR = 1f;
            FillG = 1f;
            FillB = 1f;
            FillColorInitialized = true;

            // 1.0 = the vanilla shader width captured at runtime, whatever that build's value is.
            OutlineThicknessScale = kModDefaultOutlineThicknessScale;
            OutlineThicknessInitialized = true;
            SurfaceBorderThicknessScale = kMaxOverlayThicknessScale;
            SurfaceControlPointScale = 1f;
            ExtractorBorderThicknessScale = kMaxOverlayThicknessScale;
            ExtractorControlPointScale = 1f;
            SurfaceScaleWithZoom = true;
            ExtractorScaleWithZoom = true;
            GuidelineDashedThicknessScale = 0.7f;
            RoadAngleTooltipsHidden = false;
            AngleArcR = kDefaultAngleArcR;
            AngleArcG = kDefaultAngleArcG;
            AngleArcB = kDefaultAngleArcB;

            PanelOpacityPercent = kDefaultPanelOpacityPercent;

            // Safe fallback for the District picker until DistrictColorSystem captures the authored
            // default district prefab colors. Not applied unless DistrictColorEnabled is true.
            DistrictColorEnabled = false;
            DistrictR = 128f / 255f;
            DistrictG = 128f / 255f;
            DistrictB = 128f / 255f;
            DistrictA = 64f / 255f;
            DistrictNameColorEnabled = false;
            HideDistrictNames = false;
            HideParkDistrictNames = false;
            ShowCityDistrictAreas = false;
            ShowParkDistrictAreas = false;
            ParkAreaColorEnabled = false;
            ParkNameColorEnabled = false;
            DistrictBorderWidthScale = 1f;
            DistrictDrawingWidthScale = 1f;
            DistrictBorderOpacityOverride = -1f;
            DistrictFillOpacityOverride = -1f;
            ParkDistrictBorderWidthScale = 1f;
            ParkDistrictBorderOpacityOverride = -1f;
            ParkDistrictFillOpacityOverride = -1f;
            DistrictScaleWithZoom = false;
            ParkDistrictScaleWithZoom = false;
            DistrictGlowStrength = 1f;
            ParkDistrictGlowStrength = 1f;
            DistrictAppearanceInitialized = false;

            // Map borders start exactly vanilla, independently of District overrides.
            ResetMapBoundarySettings();

            // Starter presets. Players can overwrite P1/P2 with the panel's Save button.
            // Set A is visible first. Reset switches the panel to Set B.
            // An upgrading save keeps its existing P1/P2 as Set A: those keys load unchanged and
            // only the Set B keys are new.
            ActivePresetSet = kPresetSetA;
            PresetSetsInitialized = true;

            // Set A: P1 = pale warm cream ~E0E0CA, P2 = original light gray-purple.
            Preset1R = kPresetA1R;
            Preset1G = kPresetA1G;
            Preset1B = kPresetA1B;
            Preset1A = kPresetA1A;
            Preset1FillA = kPresetA1FillA;
            Preset1FillR = 1f;
            Preset1FillG = 1f;
            Preset1FillB = 1f;

            Preset2R = kPresetA2R;
            Preset2G = kPresetA2G;
            Preset2B = kPresetA2B;
            Preset2A = kPresetA2A;
            Preset2FillA = kPresetA2FillA;
            Preset2FillR = 1f;
            Preset2FillG = 1f;
            Preset2FillB = 1f;

            // Set B: P1 = soft white, P2 = original dark purple-gray.
            PresetAlt1R = kPresetB1R;
            PresetAlt1G = kPresetB1G;
            PresetAlt1B = kPresetB1B;
            PresetAlt1A = kPresetB1A;
            PresetAlt1FillA = kPresetB1FillA;
            PresetAlt1FillR = 1f;
            PresetAlt1FillG = 1f;
            PresetAlt1FillB = 1f;

            PresetAlt2R = kPresetB2R;
            PresetAlt2G = kPresetB2G;
            PresetAlt2B = kPresetB2B;
            PresetAlt2A = kPresetB2A;
            PresetAlt2FillA = kPresetB2FillA;
            PresetAlt2FillR = 1f;
            PresetAlt2FillG = 1f;
            PresetAlt2FillB = 1f;

            Preset1GuidelinePercent = kDefaultGuidelineOpacityPercent;
            Preset2GuidelinePercent = kDefaultGuidelineOpacityPercent;
            PresetAlt1GuidelinePercent = kDefaultGuidelineOpacityPercent;
            PresetAlt2GuidelinePercent = kDefaultGuidelineOpacityPercent;


            PresetDefaultsToggleActive = false;
            PresetDefaultsToggleHasBackup = false;
            PresetDefaultsBackupActiveSet = kPresetSetA;

            GuidelineDefaultPercent = kDefaultGuidelineOpacityPercent;

            GuidelineLinesColorPreset = kGuidelineColorPresetVanilla;
            GuidelineLinesR = 0.7f;
            GuidelineLinesG = 0.7f;
            GuidelineLinesB = 1f;
            GuidelineLinesA = 0.6f;

            GuidelinePreviewColorPreset = kGuidelineColorPresetCustom;
            GuidelinePreviewR = 171f / 255f;
            GuidelinePreviewG = 245f / 255f;
            GuidelinePreviewB = 1f;
            GuidelinePreviewA = 0.4f;

            GuidelineDashedColorPreset = kGuidelineDashedColorPresetCustom;
            GuidelineDashedR = 1f;
            GuidelineDashedG = 252f / 255f;
            GuidelineDashedB = 189f / 255f;

            GuidelineVanillaToggleActive = false;
            GuidelineVanillaToggleHasBackup = false;
            GuidelineBackupLinesColorPreset = kGuidelineColorPresetVanilla;
            GuidelineBackupLinesR = GuidelineLinesR;
            GuidelineBackupLinesG = GuidelineLinesG;
            GuidelineBackupLinesB = GuidelineLinesB;
            GuidelineBackupLinesA = GuidelineLinesA;
            GuidelineBackupPreviewColorPreset = GuidelinePreviewColorPreset;
            GuidelineBackupPreviewR = GuidelinePreviewR;
            GuidelineBackupPreviewG = GuidelinePreviewG;
            GuidelineBackupPreviewB = GuidelinePreviewB;
            GuidelineBackupPreviewA = GuidelinePreviewA;

            PanelTooltipsEnabled = true;
            HoverHighlightsSuppressed = false;
            BoostInvisibleNetworks = false;
            InvisibleNetworkIntensityPercent = 50;
            SurfaceToolAreasSuppressed = true;
            SpecializedIndustryAreasSuppressed = true;
            SpecializedIndustryAreasSuppressionInitialized = true;

            // Release default: help players see demolition/road targets even if their custom
            // alpha is very low, without changing their saved custom color.
            ToolColorMode = kToolColorModeRecommended;
            UseOverlapWarningColor = true;
            UseCustomColorsForNetLanes = true;
            // Dark for fresh installs and for Reset to Mod Defaults: it is the game's own panel
            // surface, so it matches whatever UI skin the player already runs. The setter keeps the
            // legacy UseDarkerPanel field in step.
            PanelStyle = kPanelStyleDark;
            PanelStyleInitialized = true;
            PanelCollapsed = false;
            GuidelinesExpanded = true;
            AreasExpanded = true;
            DistrictAppearanceExpanded = true;
            PanelPositionSet = false;
            PanelPositionX = 0;
            PanelPositionY = 0;
            LauncherLocation = kLauncherTopRight;

            // 100 = vanilla default. Lower = more transparent guidelines.
            GuidelineOpacityPercent = kDefaultGuidelineOpacityPercent;
        }
    }
}
