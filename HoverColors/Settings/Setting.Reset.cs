// <copyright file="Setting.Reset.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Settings/Setting.Reset.cs
// Purpose: Options UI reset actions - full mod defaults, and a visuals-only vanilla restore.

namespace HoverColors
{
    using Game.Settings;

    using HoverColors.Systems;

    public partial class HoverColorsSettings
    {
        // Reset to mod defaults, saved presets included.
        [SettingsUIButtonGroup(kResetRow)]
        [SettingsUIButton]
        [SettingsUIConfirmation]
        [SettingsUISection(Actions, kReset)]
        public bool ResetModDefaults
        {
            set
            {
                if (!value)
                {
                    return;
                }

                SetDefaults();
                // Reset is an explicit choice, not another first-install import.
                DistrictNameVisibilityInitialized = true;
                DistrictAreaVisibilityInitialized = true;
                DistrictAppearanceInitialized = true;
                InvalidateDistrictAppearance();

                // Reset the loaded city's shared colors too, without deleting individual overrides.
                Unity.Entities.World.DefaultGameObjectInjectionWorld?
                    .GetExistingSystemManaged<HCDistrictCityColors>()?.ClearCity();

                // AreaToolOverlaySystem keeps its own static switches, so they need the new values.
                AreaToolOverlaySystem.SetSurfaceSuppression(SurfaceToolAreasSuppressed);
                AreaToolOverlaySystem.SetSpecializedIndustrySuppression(SpecializedIndustryAreasSuppressed);

                Unity.Entities.World.DefaultGameObjectInjectionWorld?
                    .GetExistingSystemManaged<AreaToolOverlaySystem>()?.ResetDistrictPreferences();
                Unity.Entities.World.DefaultGameObjectInjectionWorld?
                    .GetExistingSystemManaged<DistrictNameVisibilitySystem>()?.ResetDistrictPreferences();

                ApplyAndSave();
            }
        }

        // Visual-only reset: hands the game's own look back without touching how the player has
        // configured tool behavior, area previews, presets, panel or keybindings.
        [SettingsUIButtonGroup(kResetRow)]
        [SettingsUIButton]
        [SettingsUIConfirmation]
        [SettingsUISection(Actions, kReset)]
        public bool ResetColorsToVanilla
        {
            set
            {
                if (!value)
                {
                    return;
                }

                ResetColorsToVanillaInternal();
            }
        }

        private static void InvalidateDistrictAppearance()
        {
            Game.Rendering.AreaBufferSystem? areaBuffer = Unity.Entities.World.DefaultGameObjectInjectionWorld?
                .GetExistingSystemManaged<Game.Rendering.AreaBufferSystem>();
            if (areaBuffer == null) return;
            areaBuffer.SetAreaTypeDirty(Game.Areas.AreaType.District);
            areaBuffer.SetAreaTypeDirty(Game.Areas.AreaType.OverlayDistrict);
        }

        private void ResetColorsToVanillaInternal()
        {
            // Hover outline, owner highlight, fill, and thickness.
            UnityEngine.Color hovered = OutlineColorSystem.CapturedHoveredColor;
            UnityEngine.Color owner = OutlineColorSystem.CapturedOwnerColor;
            UnityEngine.Color inner = OutlineColorSystem.CapturedInnerColor;

            OutlineR = hovered.r;
            OutlineG = hovered.g;
            OutlineB = hovered.b;
            OutlineA = OutlineColorSystem.CapturedOutlineA;

            OwnerR = owner.r;
            OwnerG = owner.g;
            OwnerB = owner.b;
            OwnerA = owner.a;

            FillR = inner.r;
            FillG = inner.g;
            FillB = inner.b;
            FillA = OutlineColorSystem.CapturedFillA;
            FillColorInitialized = true;

            OutlineThicknessScale = kVanillaOutlineThicknessScale;
            OutlineThicknessInitialized = true;
            SurfaceBorderThicknessScale = kMaxOverlayThicknessScale;
            SurfaceControlPointScale = 1f;
            ExtractorBorderThicknessScale = kMaxOverlayThicknessScale;
            ExtractorControlPointScale = 1f;
            SurfaceScaleWithZoom = false;
            ExtractorScaleWithZoom = false;
            GuidelineDashedThicknessScale = kMaxOverlayThicknessScale;
            RoadAngleTooltipsHidden = false;

            // Global Eye toggle: vanilla behavior is normal hover highlights visible.
            HoverHighlightsSuppressed = false;

            // Guidelines: vanilla colors and full vanilla opacity.
            UnityEngine.Color guidelineLines =
                GuidelineColorSystem.CapturedVanillaGuidelineLinesColor;

            UnityEngine.Color guidelinePreview =
                GuidelineColorSystem.CapturedVanillaGuidelinePreviewColor;

            UnityEngine.Color guidelineDashed =
                GuidelineColorSystem.CapturedVanillaGuidelineDashedColor;

            GuidelineLinesColorPreset = kGuidelineColorPresetVanilla;
            GuidelineLinesR = guidelineLines.r;
            GuidelineLinesG = guidelineLines.g;
            GuidelineLinesB = guidelineLines.b;
            GuidelineLinesA = 1f;

            GuidelinePreviewColorPreset = kGuidelineColorPresetVanilla;
            GuidelinePreviewR = guidelinePreview.r;
            GuidelinePreviewG = guidelinePreview.g;
            GuidelinePreviewB = guidelinePreview.b;
            GuidelinePreviewA = 1f;

            GuidelineDashedColorPreset = kGuidelineDashedColorPresetVanilla;
            GuidelineDashedR = guidelineDashed.r;
            GuidelineDashedG = guidelineDashed.g;
            GuidelineDashedB = guidelineDashed.b;
            AngleArcR = guidelineDashed.r;
            AngleArcG = guidelineDashed.g;
            AngleArcB = guidelineDashed.b;

            // GuidelineColorSystem multiplies the captured vanilla alpha by this percentage,
            // so 100 restores the actual vanilla alpha rather than HC's 70% default.
            GuidelineOpacityPercent = 100;

            // A full reset intentionally discards the temporary guideline-toggle backup.
            GuidelineVanillaToggleActive = false;
            GuidelineVanillaToggleHasBackup = false;

            // District override off. DistrictColorSystem restores its captured vanilla colors.
            UnityEngine.Color district = DistrictColorSystem.CapturedDistrictFillColor;

            DistrictColorEnabled = false;
            DistrictR = district.r;
            DistrictG = district.g;
            DistrictB = district.b;
            DistrictA = district.a;
            DistrictNameColorEnabled = false;
            ParkAreaColorEnabled = false;
            ParkNameColorEnabled = false;
            // The loaded city saves its own "All" colors, so hand those back too.
            // Individual district colors are left to the panel's Reset All buttons.
            Unity.Entities.World.DefaultGameObjectInjectionWorld?
                .GetExistingSystemManaged<HCDistrictCityColors>()?.ClearCity();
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
            DistrictAppearanceInitialized = true;
            InvalidateDistrictAppearance();

            // Restore the original tile/map border color, visibility and geometry as well.
            ResetMapBoundarySettings();
            ApplyAndSave();
        }
    }
}
