// <copyright file="HoverColorsUISystem.Triggers.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Systems/UIBridge/HoverColorsUISystem.Triggers.cs
// Purpose: Register panel actions and validate their inputs.

namespace HoverColors.UI
{
    using System;
    using Colossal.UI.Binding;
    using CS2Shared.RiverMochi;
    using HoverColors.Systems;

    public partial class HoverColorsUISystem
    {
        // Publish the menu entity selected by the District tool, so the UI can compare
        // against vanilla's live toolbar selection without guessing a prefab name.
        private ValueBinding<Unity.Entities.Entity> m_DistrictAreasMenuBinding = null!;

        private void RegisterTriggerBindings()
        {
            m_DistrictAreasMenuBinding = AddValueBinding("DistrictAreasMenu", Unity.Entities.Entity.Null);
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetOutlineColor", SetOutlineColor));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetOwnerColor", SetOwnerColor));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetFillAlpha", SetFillAlpha));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetFillColor", SetFillColor));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetFillToVanilla", ResetFillToVanilla));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetOutlineThickness", SetOutlineThickness));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetOutlineThickness", ResetOutlineThickness));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetSurfaceBorderThickness", SetSurfaceBorderThickness));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetSurfaceBorderThickness", ResetSurfaceBorderThickness));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetSurfaceControlPointScale", SetSurfaceControlPointScale));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetExtractorControlPointScale", SetExtractorControlPointScale));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetExtractorBorderThickness", SetExtractorBorderThickness));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetExtractorBorderThickness", ResetExtractorBorderThickness));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetGuidelineDashedThickness", SetGuidelineDashedThickness));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetGuidelineDashedThickness", ResetGuidelineDashedThickness));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleRoadAngleTooltips", ToggleRoadAngleTooltips));
            AddBinding(new TriggerBinding(Mod.ModId, "OpenRoadEngineerSettings", RoadEngineerBridge.OpenSettings));
            AddBinding(new TriggerBinding<float, float, float>(Mod.ModId, "SetAngleArcColor", SetAngleArcColor));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetAngleArcColor", () => SetAngleArcColor(HoverColorsSettings.kDefaultAngleArcR, HoverColorsSettings.kDefaultAngleArcG, HoverColorsSettings.kDefaultAngleArcB)));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetGuidelineOpacity", SetGuidelineOpacity));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetGuidelineLinesColor", SetGuidelineLinesColor));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetGuidelinePreviewColor", SetGuidelinePreviewColor));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetGuidelineDashedColor", SetGuidelineDashedColor));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetDistrictColor", SetDistrictColor));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetDistrictToVanilla", ResetDistrictToVanilla));
            AddBinding(new TriggerBinding(Mod.ModId, "OpenDistrictTool", OpenDistrictTool));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetToVanilla", ResetToVanilla));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetOutlineToVanilla", ResetOutlineToVanilla));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetPanelOpen", SetPanelOpen));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetPanelTooltipsEnabled", SetPanelTooltipsEnabled));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetPanelCollapsed", SetPanelCollapsed));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetGuidelinesExpanded", SetGuidelinesExpanded));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetAreasExpanded", SetAreasExpanded));
            AddBinding(new TriggerBinding<string>(Mod.ModId, "SetPanelPosition", SetPanelPosition));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleSurfaceToolAreas", ToggleSurfaceToolAreas));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleSpecializedIndustryAreas", ToggleSpecializedIndustryAreas));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "ApplyPreset", ApplyPreset));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SavePreset", SavePreset));

            AddBinding(new TriggerBinding(Mod.ModId, "TogglePresetDefaults", TogglePresetDefaults));
            AddBinding(new TriggerBinding(Mod.ModId, "RestorePresetDefaults", RestorePresetDefaults));

            AddBinding(new TriggerBinding(Mod.ModId, "ResetGuidelines", ResetGuidelines));
            // Release diagnostics from index.tsx. Intentionally sparse:
            // registration, mount, launcher visibility and panel-open events only.
            AddBinding(new TriggerBinding<string>(Mod.ModId, "ReportUIStatus", ReportUIStatus));
            AddBinding(new TriggerBinding<string>(Mod.ModId, "ReportUIRegistrationFailure", ReportUIRegistrationFailure));

#if DEBUG

            AddBinding(new TriggerBinding<string>(Mod.ModId, "LogDebug", LogDebug));
#endif
        }

        private static void ReportUIStatus(string detail)
        {
            if (string.IsNullOrWhiteSpace(detail))
            {
                return;
            }

            string limitedDetail =
                detail.Length > 400
                    ? detail.Substring(0, 400)
                    : detail;

            CS2Shared.RiverMochi.LogUtils.Info(
                () => $"{Mod.ModTag} UI: {limitedDetail}");
        }

        private static void ReportUIRegistrationFailure(string detail)
        {
            if (string.IsNullOrEmpty(detail))
            {
                return;
            }

            string limitedDetail = detail.Length > 400 ? detail.Substring(0, 400) : detail;
            CS2Shared.RiverMochi.LogUtils.Error(() => $"{Mod.ModTag} UI module registration failed: {limitedDetail}");
        }

#if DEBUG
        // Diagnostic sink for the panel, Debug builds only. Lets UI code write into HoverColors.log
        // rather than console.log, which lands in the shared UI.log that every mod writes to.
        //
        // Deliberately has no caller in the shipped UI: this is the reusable half of a debug probe
        // whose throwaway half was removed. Reach for it when a game patch changes a vanilla class
        // or CSS variable the panel depends on and you need to see what the panel actually resolved.
        // Call it from the UI with trigger(CHANNEL, "LogDebug", someString).
        //
        // Compiled out of Release, binding and all, so a stray call can never add noise to a
        // player's log - a player's log should stay sparse. Do not prune as dead code: it is a
        // testing tool, not a leftover.
        private static void LogDebug(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            CS2Shared.RiverMochi.LogUtils.Info(() => $"{Mod.ModTag} {message}");
        }
#endif

        private void SetOutlineColor(float r, float g, float b, float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            if (SameColor(settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA, r, g, b, a))
            {
                return;
            }

            settings.OutlineR = r;
            settings.OutlineG = g;
            settings.OutlineB = b;
            settings.OutlineA = a;
            ApplySaveAndSync(settings);
        }

        private void SetOwnerColor(float r, float g, float b, float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            if (SameColor(settings.OwnerR, settings.OwnerG, settings.OwnerB, settings.OwnerA, r, g, b, a))
            {
                return;
            }

            settings.OwnerR = r;
            settings.OwnerG = g;
            settings.OwnerB = b;
            settings.OwnerA = a;
            ApplySaveAndSync(settings);
        }

        private void SetFillAlpha(float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            a = Clamp01(a);
            if (ApproxEqual(settings.FillA, a))
            {
                return;
            }

            settings.FillA = a;
            ApplySaveAndSync(settings);
        }

        // The panel's fill swatch owns both the tint and the opacity: the picker's alpha bar and the
        // fill slider are two views of FillA, the same way the dashed guideline swatch works.
        private void SetFillColor(float r, float g, float b, float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            a = Clamp01(a);
            if (SameColor(settings.FillR, settings.FillG, settings.FillB, settings.FillA, r, g, b, a))
            {
                return;
            }

            settings.FillR = r;
            settings.FillG = g;
            settings.FillB = b;
            settings.FillA = a;
            settings.FillColorInitialized = true;
            ApplySaveAndSync(settings);
        }

        // Vanilla fill is the captured material _InnerColor: white at zero opacity.
        private void ResetFillToVanilla()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            UnityEngine.Color inner = OutlineColorSystem.CapturedInnerColor;
            float fillA = OutlineColorSystem.CapturedFillA;
            if (SameColor(settings.FillR, settings.FillG, settings.FillB, settings.FillA, inner.r, inner.g, inner.b, fillA))
            {
                return;
            }

            settings.FillR = inner.r;
            settings.FillG = inner.g;
            settings.FillB = inner.b;
            settings.FillA = fillA;
            settings.FillColorInitialized = true;
            ApplySaveAndSync(settings);
        }

        // Scale on the captured vanilla shader width, so 1.0 is vanilla on any game build.
        private void SetOutlineThickness(float scale)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            scale = SnapOutlineThickness(scale);
            if (ApproxEqual(settings.OutlineThicknessScale, scale) && settings.OutlineThicknessInitialized)
            {
                return;
            }

            settings.OutlineThicknessScale = scale;
            settings.OutlineThicknessInitialized = true;
            ApplySaveAndSync(settings);
        }

        private void ResetOutlineThickness()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            if (ApproxEqual(settings.OutlineThicknessScale, HoverColorsSettings.kVanillaOutlineThicknessScale)
                && settings.OutlineThicknessInitialized)
            {
                return;
            }

            settings.OutlineThicknessScale = HoverColorsSettings.kVanillaOutlineThicknessScale;
            settings.OutlineThicknessInitialized = true;
            ApplySaveAndSync(settings);
        }

        private static bool IsVanillaOutlineThickness(HoverColorsSettings settings)
        {
            return settings.OutlineThicknessInitialized
                && ApproxEqual(settings.OutlineThicknessScale, HoverColorsSettings.kVanillaOutlineThicknessScale);
        }

        private static float SnapOutlineThickness(float scale)
        {
            float clamped = Math.Max(
                HoverColorsSettings.kMinOutlineThicknessScale,
                Math.Min(HoverColorsSettings.kMaxOutlineThicknessScale, scale));

            // Keep the stored value on the slider's 0.1 grid so the readout never shows drift.
            return (float)Math.Round(clamped * 10.0) / 10f;
        }

        private void SetSurfaceBorderThickness(float scale)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            scale = SnapOverlayThickness(scale);
            if (ApproxEqual(settings.SurfaceBorderThicknessScale, scale)) return;
            settings.SurfaceBorderThicknessScale = scale;
            ApplySaveAndSync(settings);
        }

        private void ResetSurfaceBorderThickness()
        {
            SetSurfaceBorderThickness(HoverColorsSettings.kMaxOverlayThicknessScale);
        }

        private void SetSurfaceControlPointScale(float scale)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(scale) || float.IsInfinity(scale)) return;

            scale = (float)Math.Round(Math.Max(0f, Math.Min(1f, scale)) * 10.0) / 10f;
            if (ApproxEqual(settings.SurfaceControlPointScale, scale)) return;
            settings.SurfaceControlPointScale = scale;
            ApplySaveAndSync(settings);
        }

        private void SetExtractorControlPointScale(float scale)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(scale) || float.IsInfinity(scale)) return;

            scale = (float)Math.Round(Math.Max(0f, Math.Min(1f, scale)) * 10.0) / 10f;
            if (ApproxEqual(settings.ExtractorControlPointScale, scale)) return;
            settings.ExtractorControlPointScale = scale;
            ApplySaveAndSync(settings);
        }

        private void SetExtractorBorderThickness(float scale)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            scale = SnapOverlayThickness(scale);
            if (ApproxEqual(settings.ExtractorBorderThicknessScale, scale)) return;
            settings.ExtractorBorderThicknessScale = scale;
            ApplySaveAndSync(settings);
        }

        private void ResetExtractorBorderThickness()
        {
            SetExtractorBorderThickness(HoverColorsSettings.kMaxOverlayThicknessScale);
        }

        private void SetGuidelineDashedThickness(float scale)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            scale = SnapOverlayThickness(scale);
            if (ApproxEqual(settings.GuidelineDashedThicknessScale, scale)) return;
            settings.GuidelineDashedThicknessScale = scale;
            ApplySaveAndSync(settings);
        }

        private void ResetGuidelineDashedThickness()
        {
            SetGuidelineDashedThickness(HoverColorsSettings.kMaxOverlayThicknessScale);
        }

        private static float SnapOverlayThickness(float scale)
        {
            float clamped = Math.Max(HoverColorsSettings.kMinOverlayThicknessScale,
                Math.Min(HoverColorsSettings.kMaxOverlayThicknessScale, scale));
            return (float)Math.Round(clamped * 10.0) / 10f;
        }

        private void SetGuidelineOpacity(int percent)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            percent = Math.Max(0, Math.Min(100, percent));
            if (settings.GuidelineOpacityPercent == percent)
            {
                return;
            }

            settings.GuidelineOpacityPercent = percent;
            ApplySaveAndSync(settings);
        }

        private void SetGuidelineLinesColor(float r, float g, float b, float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            a = Clamp01(a);

            bool changed = settings.GuidelineLinesColorPreset != HoverColorsSettings.kGuidelineColorPresetCustom
                || settings.GuidelineVanillaToggleActive
                || !SameColor(settings.GuidelineLinesR, settings.GuidelineLinesG, settings.GuidelineLinesB, settings.GuidelineLinesA, r, g, b, a);

            if (!changed)
            {
                return;
            }

            settings.GuidelineLinesColorPreset = HoverColorsSettings.kGuidelineColorPresetCustom;
            settings.GuidelineLinesR = r;
            settings.GuidelineLinesG = g;
            settings.GuidelineLinesB = b;
            settings.GuidelineLinesA = a;
            settings.GuidelineVanillaToggleActive = false;
            ApplySaveAndSync(settings);
        }

        private void SetGuidelinePreviewColor(float r, float g, float b, float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            a = Clamp01(a);

            bool changed = settings.GuidelinePreviewColorPreset != HoverColorsSettings.kGuidelineColorPresetCustom
                || settings.GuidelineVanillaToggleActive
                || !SameColor(settings.GuidelinePreviewR, settings.GuidelinePreviewG, settings.GuidelinePreviewB, settings.GuidelinePreviewA, r, g, b, a);

            if (!changed)
            {
                return;
            }

            settings.GuidelinePreviewColorPreset = HoverColorsSettings.kGuidelineColorPresetCustom;
            settings.GuidelinePreviewR = r;
            settings.GuidelinePreviewG = g;
            settings.GuidelinePreviewB = b;
            settings.GuidelinePreviewA = a;
            settings.GuidelineVanillaToggleActive = false;
            ApplySaveAndSync(settings);
        }


        private void SetGuidelineDashedColor(float r, float g, float b, float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            a = Clamp01(a);
            int percent = Math.Max(0, Math.Min(100, (int)(Math.Round(a * 20f) * 5f)));

            bool changed = settings.GuidelineDashedColorPreset != HoverColorsSettings.kGuidelineDashedColorPresetCustom
                || settings.GuidelineVanillaToggleActive
                || !ApproxEqual(settings.GuidelineDashedR, r)
                || !ApproxEqual(settings.GuidelineDashedG, g)
                || !ApproxEqual(settings.GuidelineDashedB, b)
                || settings.GuidelineOpacityPercent != percent;

            if (!changed)
            {
                return;
            }

            // Dashed swatch alpha and the guideline opacity slider represent the same value.
            settings.GuidelineDashedColorPreset = HoverColorsSettings.kGuidelineDashedColorPresetCustom;
            settings.GuidelineDashedR = r;
            settings.GuidelineDashedG = g;
            settings.GuidelineDashedB = b;
            settings.GuidelineOpacityPercent = percent;
            settings.GuidelineVanillaToggleActive = false;
            ApplySaveAndSync(settings);
        }
        private void OpenDistrictTool()
        {
            // The normal game toolbar is not available in the Editor.
            if (Game.SceneFlow.GameManager.instance == null
                || Game.SceneFlow.GameManager.instance.gameMode != Game.GameMode.Game)
            {
                return;
            }

            DistrictColorSystem? districtSystem = World.GetExistingSystemManaged<DistrictColorSystem>();
            Game.UI.InGame.ToolbarUISystem? toolbarSystem = World.GetExistingSystemManaged<Game.UI.InGame.ToolbarUISystem>();
            if (districtSystem == null || toolbarSystem == null
                || !districtSystem.TryGetDefaultDistrictPrefab(out Unity.Entities.Entity prefabEntity)
                || !EntityManager.HasComponent<Game.Prefabs.UIObjectData>(prefabEntity))
            {
                LogUtils.WarnOnce("district-tool-unavailable",
                    () => $"{Mod.ModTag} Cannot select the vanilla District Area tool.");
                return;
            }

            // Resolve the same asset menu as vanilla SelectAsset. The frontend compares
            // this with toolbar.selectedAssetMenu before clearing the selection.
            Game.Prefabs.UIObjectData uiObject = EntityManager.GetComponentData<Game.Prefabs.UIObjectData>(prefabEntity);
            Unity.Entities.Entity menuEntity = Unity.Entities.Entity.Null;
            if (uiObject.m_Group != Unity.Entities.Entity.Null
                && EntityManager.HasComponent<Game.Prefabs.UIAssetCategoryData>(uiObject.m_Group))
            {
                menuEntity = EntityManager.GetComponentData<Game.Prefabs.UIAssetCategoryData>(uiObject.m_Group).m_Menu;
            }
            // Vanilla resolves the asset's actual category and menu, updates the
            // selected button and activates AreaToolSystem with this exact prefab.
            toolbarSystem.SelectUIObject(prefabEntity);
            m_DistrictAreasMenuBinding.Update(menuEntity);
        }

        private void SetDistrictColor(float r, float g, float b, float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            a = Clamp01(a);

            bool changed = !settings.DistrictColorEnabled
                || !SameColor(settings.DistrictR, settings.DistrictG, settings.DistrictB, settings.DistrictA, r, g, b, a);

            if (!changed)
            {
                return;
            }

            settings.DistrictColorEnabled = true;
            settings.DistrictR = r;
            settings.DistrictG = g;
            settings.DistrictB = b;
            settings.DistrictA = a;
            ApplySaveAndSync(settings);
        }

        private void ResetDistrictToVanilla()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            UnityEngine.Color district = DistrictColorSystem.CapturedDistrictFillColor;
            district.a = DistrictColorSystem.CapturedDistrictSelectionEdgeColor.a;
            bool changed = settings.DistrictColorEnabled
                || !SameColor(settings.DistrictR, settings.DistrictG, settings.DistrictB, settings.DistrictA,
                    district.r, district.g, district.b, district.a);

            if (!changed)
            {
                return;
            }

            settings.DistrictColorEnabled = false;
            settings.DistrictR = district.r;
            settings.DistrictG = district.g;
            settings.DistrictB = district.b;
            settings.DistrictA = district.a;
            ApplySaveAndSync(settings);
        }

        private void ResetToVanilla()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            UnityEngine.Color hovered = OutlineColorSystem.CapturedHoveredColor;
            UnityEngine.Color owner = OutlineColorSystem.CapturedOwnerColor;
            UnityEngine.Color inner = OutlineColorSystem.CapturedInnerColor;
            float fillA = OutlineColorSystem.CapturedFillA;

            bool changed = !SameColor(settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA,
                    hovered.r, hovered.g, hovered.b, OutlineColorSystem.CapturedOutlineA)
                || !SameColor(settings.OwnerR, settings.OwnerG, settings.OwnerB, settings.OwnerA,
                    owner.r, owner.g, owner.b, owner.a)
                || !SameColor(settings.FillR, settings.FillG, settings.FillB, settings.FillA,
                    inner.r, inner.g, inner.b, fillA)
                || !IsVanillaOutlineThickness(settings);

            if (!changed)
            {
                return;
            }

            settings.OutlineThicknessScale = HoverColorsSettings.kVanillaOutlineThicknessScale;
            settings.OutlineThicknessInitialized = true;
            settings.OutlineR = hovered.r;
            settings.OutlineG = hovered.g;
            settings.OutlineB = hovered.b;
            settings.OutlineA = OutlineColorSystem.CapturedOutlineA;
            settings.OwnerR = owner.r;
            settings.OwnerG = owner.g;
            settings.OwnerB = owner.b;
            settings.OwnerA = owner.a;
            settings.FillR = inner.r;
            settings.FillG = inner.g;
            settings.FillB = inner.b;
            settings.FillA = fillA;
            settings.FillColorInitialized = true;
            ApplySaveAndSync(settings);
        }

        private void ResetOutlineToVanilla()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            UnityEngine.Color hovered = OutlineColorSystem.CapturedHoveredColor;
            UnityEngine.Color owner = OutlineColorSystem.CapturedOwnerColor;

            bool changed = !SameColor(settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA,
                    hovered.r, hovered.g, hovered.b, OutlineColorSystem.CapturedOutlineA)
                || !SameColor(settings.OwnerR, settings.OwnerG, settings.OwnerB, settings.OwnerA,
                    owner.r, owner.g, owner.b, owner.a)
                || !IsVanillaOutlineThickness(settings);

            if (!changed)
            {
                return;
            }

            settings.OutlineThicknessScale = HoverColorsSettings.kVanillaOutlineThicknessScale;
            settings.OutlineThicknessInitialized = true;
            settings.OutlineR = hovered.r;
            settings.OutlineG = hovered.g;
            settings.OutlineB = hovered.b;
            settings.OutlineA = OutlineColorSystem.CapturedOutlineA;
            settings.OwnerR = owner.r;
            settings.OwnerG = owner.g;
            settings.OwnerB = owner.b;
            settings.OwnerA = owner.a;
            ApplySaveAndSync(settings);
        }

        private void SetAngleArcColor(float r, float g, float b)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            if (!settings.GuidelineVanillaToggleActive
                && ApproxEqual(settings.AngleArcR, r) && ApproxEqual(settings.AngleArcG, g)
                && ApproxEqual(settings.AngleArcB, b)) return;

            settings.AngleArcR = r;
            settings.AngleArcG = g;
            settings.AngleArcB = b;
            settings.GuidelineVanillaToggleActive = false;
            ApplySaveAndSync(settings);
        }

        private void ToggleRoadAngleTooltips()
        {
            if (RoadEngineerBridge.TryToggleClutter()) SyncValueBindings();
        }

        private void SetPanelTooltipsEnabled(bool enabled)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || settings.PanelTooltipsEnabled == enabled)
            {
                return;
            }

            settings.PanelTooltipsEnabled = enabled;
            ApplySaveAndSync(settings);
        }

        private void SetPanelCollapsed(bool collapsed)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || settings.PanelCollapsed == collapsed)
            {
                return;
            }

            settings.PanelCollapsed = collapsed;
            ApplySaveAndSync(settings);
        }

        private void SetGuidelinesExpanded(bool expanded)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || settings.GuidelinesExpanded == expanded) return;
            settings.GuidelinesExpanded = expanded;
            ApplySaveAndSync(settings);
        }

        private void SetAreasExpanded(bool expanded)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || settings.AreasExpanded == expanded) return;
            settings.AreasExpanded = expanded;
            ApplySaveAndSync(settings);
        }

        private void SetPanelPosition(string payload)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || string.IsNullOrWhiteSpace(payload)) return;
            string[] parts = payload.Split(',');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int x) || !int.TryParse(parts[1], out int y)) return;
            x = Math.Max(-20000, Math.Min(20000, x));
            y = Math.Max(-20000, Math.Min(20000, y));
            if (settings.PanelPositionSet && settings.PanelPositionX == x && settings.PanelPositionY == y) return;
            settings.PanelPositionSet = true;
            settings.PanelPositionX = x;
            settings.PanelPositionY = y;
            ApplySaveAndSync(settings);
        }

        private void ToggleSurfaceToolAreas()
        {
            bool enabled = !AreaToolOverlaySystem.SuppressSurfaceToolAreas;
            AreaToolOverlaySystem.SetSurfaceSuppression(enabled);

            HoverColorsSettings? settings = Mod.Settings;
            if (settings != null && settings.SurfaceToolAreasSuppressed != enabled)
            {
                settings.SurfaceToolAreasSuppressed = enabled;
                ApplySaveAndSync(settings);
            }
            else
            {
                UpdateIfChanged(m_SurfaceToolAreasSuppressedBinding, AreaToolOverlaySystem.SuppressSurfaceToolAreas);
            }
        }

        private void ToggleSpecializedIndustryAreas()
        {
            bool enabled = !AreaToolOverlaySystem.SuppressSpecializedIndustryToolAreas;
            AreaToolOverlaySystem.SetSpecializedIndustrySuppression(enabled);

            HoverColorsSettings? settings = Mod.Settings;
            if (settings != null
                && (settings.SpecializedIndustryAreasSuppressed != enabled
                    || !settings.SpecializedIndustryAreasSuppressionInitialized))
            {
                settings.SpecializedIndustryAreasSuppressed = enabled;
                settings.SpecializedIndustryAreasSuppressionInitialized = true;
                ApplySaveAndSync(settings);
            }
            else
            {
                UpdateIfChanged(m_SpecializedIndustryAreasSuppressedBinding, AreaToolOverlaySystem.SuppressSpecializedIndustryToolAreas);
            }
        }

        private void ApplyPreset(int slot)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            if (!TryGetPresetTargets(settings, slot,
                    out float targetR,
                    out float targetG,
                    out float targetB,
                    out float targetA,
                    out float targetFillA,
                    out float targetFillR,
                    out float targetFillG,
                    out float targetFillB,
                    out int targetGuidelinePercent))
            {
                return;
            }

            bool changed = !SameColor(settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA,
                    targetR, targetG, targetB, targetA)
                || !SameColor(settings.FillR, settings.FillG, settings.FillB, settings.FillA,
                    targetFillR, targetFillG, targetFillB, targetFillA)
                || settings.GuidelineOpacityPercent != targetGuidelinePercent;

            if (!changed)
            {
                return;
            }

            settings.OutlineR = targetR;
            settings.OutlineG = targetG;
            settings.OutlineB = targetB;
            settings.OutlineA = targetA;
            settings.FillA = targetFillA;
            settings.FillR = targetFillR;
            settings.FillG = targetFillG;
            settings.FillB = targetFillB;
            settings.FillColorInitialized = true;
            settings.GuidelineOpacityPercent = targetGuidelinePercent;
            ApplySaveAndSync(settings);
        }


        private void SavePreset(int slot)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            // If defaults are being previewed, save into the player's real preset bank.
            // This keeps the mod default colors as a temporary view instead of letting
            // players accidentally overwrite the default-preview copy.
            if (settings.PresetDefaultsToggleActive)
            {
                if (settings.PresetDefaultsToggleHasBackup)
                {
                    RestorePresetToggleBackup(settings);
                }

                settings.PresetDefaultsToggleActive = false;
                settings.PresetDefaultsToggleHasBackup = false;
            }

            bool useSetB = settings.ActivePresetSet == HoverColorsSettings.kPresetSetB;

            if (slot == 1 && useSetB)
            {
                bool changed = !SameColor(settings.PresetAlt1R, settings.PresetAlt1G, settings.PresetAlt1B, settings.PresetAlt1A,
                        settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA)
                    || !SameColor(settings.PresetAlt1FillR, settings.PresetAlt1FillG, settings.PresetAlt1FillB, settings.PresetAlt1FillA,
                        settings.FillR, settings.FillG, settings.FillB, settings.FillA)
                    || settings.PresetAlt1GuidelinePercent != settings.GuidelineOpacityPercent;

                if (!changed)
                {
                    return;
                }

                settings.PresetAlt1R = settings.OutlineR;
                settings.PresetAlt1G = settings.OutlineG;
                settings.PresetAlt1B = settings.OutlineB;
                settings.PresetAlt1A = settings.OutlineA;
                settings.PresetAlt1FillA = settings.FillA;
                settings.PresetAlt1FillR = settings.FillR;
                settings.PresetAlt1FillG = settings.FillG;
                settings.PresetAlt1FillB = settings.FillB;
                settings.PresetAlt1GuidelinePercent = settings.GuidelineOpacityPercent;
            }
            else if (slot == 1)
            {
                bool changed = !SameColor(settings.Preset1R, settings.Preset1G, settings.Preset1B, settings.Preset1A,
                        settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA)
                    || !SameColor(settings.Preset1FillR, settings.Preset1FillG, settings.Preset1FillB, settings.Preset1FillA,
                        settings.FillR, settings.FillG, settings.FillB, settings.FillA)
                    || settings.Preset1GuidelinePercent != settings.GuidelineOpacityPercent;

                if (!changed)
                {
                    return;
                }

                settings.Preset1R = settings.OutlineR;
                settings.Preset1G = settings.OutlineG;
                settings.Preset1B = settings.OutlineB;
                settings.Preset1A = settings.OutlineA;
                settings.Preset1FillA = settings.FillA;
                settings.Preset1FillR = settings.FillR;
                settings.Preset1FillG = settings.FillG;
                settings.Preset1FillB = settings.FillB;
                settings.Preset1GuidelinePercent = settings.GuidelineOpacityPercent;
            }
            else if (slot == 2 && useSetB)
            {
                bool changed = !SameColor(settings.PresetAlt2R, settings.PresetAlt2G, settings.PresetAlt2B, settings.PresetAlt2A,
                        settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA)
                    || !SameColor(settings.PresetAlt2FillR, settings.PresetAlt2FillG, settings.PresetAlt2FillB, settings.PresetAlt2FillA,
                        settings.FillR, settings.FillG, settings.FillB, settings.FillA)
                    || settings.PresetAlt2GuidelinePercent != settings.GuidelineOpacityPercent;

                if (!changed)
                {
                    return;
                }

                settings.PresetAlt2R = settings.OutlineR;
                settings.PresetAlt2G = settings.OutlineG;
                settings.PresetAlt2B = settings.OutlineB;
                settings.PresetAlt2A = settings.OutlineA;
                settings.PresetAlt2FillA = settings.FillA;
                settings.PresetAlt2FillR = settings.FillR;
                settings.PresetAlt2FillG = settings.FillG;
                settings.PresetAlt2FillB = settings.FillB;
                settings.PresetAlt2GuidelinePercent = settings.GuidelineOpacityPercent;
            }
            else if (slot == 2)
            {
                bool changed = !SameColor(settings.Preset2R, settings.Preset2G, settings.Preset2B, settings.Preset2A,
                        settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA)
                    || !SameColor(settings.Preset2FillR, settings.Preset2FillG, settings.Preset2FillB, settings.Preset2FillA,
                        settings.FillR, settings.FillG, settings.FillB, settings.FillA)
                    || settings.Preset2GuidelinePercent != settings.GuidelineOpacityPercent;

                if (!changed)
                {
                    return;
                }

                settings.Preset2R = settings.OutlineR;
                settings.Preset2G = settings.OutlineG;
                settings.Preset2B = settings.OutlineB;
                settings.Preset2A = settings.OutlineA;
                settings.Preset2FillA = settings.FillA;
                settings.Preset2FillR = settings.FillR;
                settings.Preset2FillG = settings.FillG;
                settings.Preset2FillB = settings.FillB;
                settings.Preset2GuidelinePercent = settings.GuidelineOpacityPercent;
            }
            else
            {
                return;
            }

            ApplySaveAndSync(settings);
        }

        private void TogglePresetDefaults()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            int nextSet = settings.ActivePresetSet == HoverColorsSettings.kPresetSetB
                ? HoverColorsSettings.kPresetSetA
                : HoverColorsSettings.kPresetSetB;

            if (settings.ActivePresetSet == nextSet)
            {
                return;
            }

            settings.ActivePresetSet = nextSet;
            ApplySaveAndSync(settings);
        }

        private void RestorePresetDefaults()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            if (settings.PresetDefaultsToggleActive && settings.PresetDefaultsToggleHasBackup)
            {
                RestorePresetToggleBackup(settings);
                settings.PresetDefaultsToggleActive = false;
                settings.PresetDefaultsToggleHasBackup = false;
                ApplySaveAndSync(settings);
                return;
            }

            SavePresetToggleBackup(settings);
            ApplyPresetDefaults(settings);
            settings.PresetDefaultsToggleActive = true;
            settings.PresetDefaultsToggleHasBackup = true;
            ApplySaveAndSync(settings);
        }

        private static void SavePresetToggleBackup(HoverColorsSettings settings)
        {
            settings.PresetDefaultsBackupActiveSet = settings.ActivePresetSet;

            settings.PresetDefaultsBackup1R = settings.Preset1R;
            settings.PresetDefaultsBackup1G = settings.Preset1G;
            settings.PresetDefaultsBackup1B = settings.Preset1B;
            settings.PresetDefaultsBackup1A = settings.Preset1A;
            settings.PresetDefaultsBackup1FillA = settings.Preset1FillA;
            settings.PresetDefaultsBackup1FillR = settings.Preset1FillR;
            settings.PresetDefaultsBackup1FillG = settings.Preset1FillG;
            settings.PresetDefaultsBackup1FillB = settings.Preset1FillB;
            settings.PresetDefaultsBackup1GuidelinePercent = settings.Preset1GuidelinePercent;

            settings.PresetDefaultsBackup2R = settings.Preset2R;
            settings.PresetDefaultsBackup2G = settings.Preset2G;
            settings.PresetDefaultsBackup2B = settings.Preset2B;
            settings.PresetDefaultsBackup2A = settings.Preset2A;
            settings.PresetDefaultsBackup2FillA = settings.Preset2FillA;
            settings.PresetDefaultsBackup2FillR = settings.Preset2FillR;
            settings.PresetDefaultsBackup2FillG = settings.Preset2FillG;
            settings.PresetDefaultsBackup2FillB = settings.Preset2FillB;
            settings.PresetDefaultsBackup2GuidelinePercent = settings.Preset2GuidelinePercent;

            settings.PresetDefaultsBackupAlt1R = settings.PresetAlt1R;
            settings.PresetDefaultsBackupAlt1G = settings.PresetAlt1G;
            settings.PresetDefaultsBackupAlt1B = settings.PresetAlt1B;
            settings.PresetDefaultsBackupAlt1A = settings.PresetAlt1A;
            settings.PresetDefaultsBackupAlt1FillA = settings.PresetAlt1FillA;
            settings.PresetDefaultsBackupAlt1FillR = settings.PresetAlt1FillR;
            settings.PresetDefaultsBackupAlt1FillG = settings.PresetAlt1FillG;
            settings.PresetDefaultsBackupAlt1FillB = settings.PresetAlt1FillB;
            settings.PresetDefaultsBackupAlt1GuidelinePercent = settings.PresetAlt1GuidelinePercent;

            settings.PresetDefaultsBackupAlt2R = settings.PresetAlt2R;
            settings.PresetDefaultsBackupAlt2G = settings.PresetAlt2G;
            settings.PresetDefaultsBackupAlt2B = settings.PresetAlt2B;
            settings.PresetDefaultsBackupAlt2A = settings.PresetAlt2A;
            settings.PresetDefaultsBackupAlt2FillA = settings.PresetAlt2FillA;
            settings.PresetDefaultsBackupAlt2FillR = settings.PresetAlt2FillR;
            settings.PresetDefaultsBackupAlt2FillG = settings.PresetAlt2FillG;
            settings.PresetDefaultsBackupAlt2FillB = settings.PresetAlt2FillB;
            settings.PresetDefaultsBackupAlt2GuidelinePercent = settings.PresetAlt2GuidelinePercent;
        }

        private static void RestorePresetToggleBackup(HoverColorsSettings settings)
        {
            settings.ActivePresetSet = settings.PresetDefaultsBackupActiveSet == HoverColorsSettings.kPresetSetB
                ? HoverColorsSettings.kPresetSetB
                : HoverColorsSettings.kPresetSetA;

            settings.Preset1R = settings.PresetDefaultsBackup1R;
            settings.Preset1G = settings.PresetDefaultsBackup1G;
            settings.Preset1B = settings.PresetDefaultsBackup1B;
            settings.Preset1A = settings.PresetDefaultsBackup1A;
            settings.Preset1FillA = settings.PresetDefaultsBackup1FillA;
            settings.Preset1FillR = settings.PresetDefaultsBackup1FillR;
            settings.Preset1FillG = settings.PresetDefaultsBackup1FillG;
            settings.Preset1FillB = settings.PresetDefaultsBackup1FillB;
            settings.Preset1GuidelinePercent = settings.PresetDefaultsBackup1GuidelinePercent;

            settings.Preset2R = settings.PresetDefaultsBackup2R;
            settings.Preset2G = settings.PresetDefaultsBackup2G;
            settings.Preset2B = settings.PresetDefaultsBackup2B;
            settings.Preset2A = settings.PresetDefaultsBackup2A;
            settings.Preset2FillA = settings.PresetDefaultsBackup2FillA;
            settings.Preset2FillR = settings.PresetDefaultsBackup2FillR;
            settings.Preset2FillG = settings.PresetDefaultsBackup2FillG;
            settings.Preset2FillB = settings.PresetDefaultsBackup2FillB;
            settings.Preset2GuidelinePercent = settings.PresetDefaultsBackup2GuidelinePercent;

            settings.PresetAlt1R = settings.PresetDefaultsBackupAlt1R;
            settings.PresetAlt1G = settings.PresetDefaultsBackupAlt1G;
            settings.PresetAlt1B = settings.PresetDefaultsBackupAlt1B;
            settings.PresetAlt1A = settings.PresetDefaultsBackupAlt1A;
            settings.PresetAlt1FillA = settings.PresetDefaultsBackupAlt1FillA;
            settings.PresetAlt1FillR = settings.PresetDefaultsBackupAlt1FillR;
            settings.PresetAlt1FillG = settings.PresetDefaultsBackupAlt1FillG;
            settings.PresetAlt1FillB = settings.PresetDefaultsBackupAlt1FillB;
            settings.PresetAlt1GuidelinePercent = settings.PresetDefaultsBackupAlt1GuidelinePercent;

            settings.PresetAlt2R = settings.PresetDefaultsBackupAlt2R;
            settings.PresetAlt2G = settings.PresetDefaultsBackupAlt2G;
            settings.PresetAlt2B = settings.PresetDefaultsBackupAlt2B;
            settings.PresetAlt2A = settings.PresetDefaultsBackupAlt2A;
            settings.PresetAlt2FillA = settings.PresetDefaultsBackupAlt2FillA;
            settings.PresetAlt2FillR = settings.PresetDefaultsBackupAlt2FillR;
            settings.PresetAlt2FillG = settings.PresetDefaultsBackupAlt2FillG;
            settings.PresetAlt2FillB = settings.PresetDefaultsBackupAlt2FillB;
            settings.PresetAlt2GuidelinePercent = settings.PresetDefaultsBackupAlt2GuidelinePercent;
        }

        private static void ApplyPresetDefaults(HoverColorsSettings settings)
        {
            settings.Preset1R = HoverColorsSettings.kPresetA1R;
            settings.Preset1G = HoverColorsSettings.kPresetA1G;
            settings.Preset1B = HoverColorsSettings.kPresetA1B;
            settings.Preset1A = HoverColorsSettings.kPresetA1A;
            settings.Preset1FillA = HoverColorsSettings.kPresetA1FillA;
            settings.Preset1FillR = 1f;
            settings.Preset1FillG = 1f;
            settings.Preset1FillB = 1f;
            settings.Preset1GuidelinePercent = HoverColorsSettings.kDefaultGuidelineOpacityPercent;

            settings.Preset2R = HoverColorsSettings.kPresetA2R;
            settings.Preset2G = HoverColorsSettings.kPresetA2G;
            settings.Preset2B = HoverColorsSettings.kPresetA2B;
            settings.Preset2A = HoverColorsSettings.kPresetA2A;
            settings.Preset2FillA = HoverColorsSettings.kPresetA2FillA;
            settings.Preset2FillR = 1f;
            settings.Preset2FillG = 1f;
            settings.Preset2FillB = 1f;
            settings.Preset2GuidelinePercent = HoverColorsSettings.kDefaultGuidelineOpacityPercent;

            settings.PresetAlt1R = HoverColorsSettings.kPresetB1R;
            settings.PresetAlt1G = HoverColorsSettings.kPresetB1G;
            settings.PresetAlt1B = HoverColorsSettings.kPresetB1B;
            settings.PresetAlt1A = HoverColorsSettings.kPresetB1A;
            settings.PresetAlt1FillA = HoverColorsSettings.kPresetB1FillA;
            settings.PresetAlt1FillR = 1f;
            settings.PresetAlt1FillG = 1f;
            settings.PresetAlt1FillB = 1f;
            settings.PresetAlt1GuidelinePercent = HoverColorsSettings.kDefaultGuidelineOpacityPercent;

            settings.PresetAlt2R = HoverColorsSettings.kPresetB2R;
            settings.PresetAlt2G = HoverColorsSettings.kPresetB2G;
            settings.PresetAlt2B = HoverColorsSettings.kPresetB2B;
            settings.PresetAlt2A = HoverColorsSettings.kPresetB2A;
            settings.PresetAlt2FillA = HoverColorsSettings.kPresetB2FillA;
            settings.PresetAlt2FillR = 1f;
            settings.PresetAlt2FillG = 1f;
            settings.PresetAlt2FillB = 1f;
            settings.PresetAlt2GuidelinePercent = HoverColorsSettings.kDefaultGuidelineOpacityPercent;
        }

        private void ResetGuidelines()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            if (settings.GuidelineVanillaToggleActive && settings.GuidelineVanillaToggleHasBackup)
            {
                RestoreGuidelineToggleBackup(settings);
                settings.GuidelineVanillaToggleActive = false;
            }
            else
            {
                SaveGuidelineToggleBackup(settings);
                ApplyVanillaGuidelineSwatches(settings);
                settings.GuidelineVanillaToggleActive = true;
            }

            ApplySaveAndSync(settings);
        }

        private void ApplyPresetSlot(int slot)
        {
            ApplyPreset(slot);
        }
    }
}
