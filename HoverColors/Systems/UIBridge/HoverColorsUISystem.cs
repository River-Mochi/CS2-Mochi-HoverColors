// <copyright file="HoverColorsUISystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Systems/UIBridge/HoverColorsUISystem.cs
// Purpose: Connect HC settings, UI bindings and hotkeys.

namespace HoverColors.UI
{
    using System;
    using System.Collections.Generic;
    using Colossal.UI.Binding;
    using CS2Shared.RiverMochi;
    using Game;     // GameMode
    using Game.Input;
   // using Game.Tools;
    using Game.UI;
    using HoverColors.Systems;

    public partial class HoverColorsUISystem : UISystemBase
    {
        public override GameMode gameMode => GameMode.GameOrEditor;
        private static bool s_PanelOpen;

        // Toggle target for both the GTL button (via SetPanelOpen trigger) and the J hotkey poll below.
        public static void TogglePanel() => s_PanelOpen = !s_PanelOpen;

        // ProxyActions registered by Setting.RegisterKeyBindings() in Mod.OnLoad.
        // Cached actions are checked with WasReleasedThisFrame(); lookup is retried only if an action is missing.
        private ProxyAction? m_TogglePanelAction;

        // Live color bindings
        private ValueBinding<float> m_OutlineRBinding = null!;
        private ValueBinding<float> m_OutlineGBinding = null!;
        private ValueBinding<float> m_OutlineBBinding = null!;
        private ValueBinding<float> m_OutlineABinding = null!;
        private ValueBinding<float> m_OwnerRBinding = null!;
        private ValueBinding<float> m_OwnerGBinding = null!;
        private ValueBinding<float> m_OwnerBBinding = null!;
        private ValueBinding<float> m_OwnerABinding = null!;
        private ValueBinding<float> m_FillABinding = null!;
        private ValueBinding<float> m_FillRBinding = null!;
        private ValueBinding<float> m_FillGBinding = null!;
        private ValueBinding<float> m_FillBBinding = null!;
        private ValueBinding<float> m_OutlineThicknessScaleBinding = null!;
        private ValueBinding<float> m_SurfaceBorderThicknessScaleBinding = null!;
        private ValueBinding<float> m_SurfaceControlPointScaleBinding = null!;
        private ValueBinding<bool> m_SurfaceScaleWithZoomBinding = null!;
        private ValueBinding<bool> m_ExtractorScaleWithZoomBinding = null!;
        private ValueBinding<float> m_ExtractorControlPointScaleBinding = null!;
        private ValueBinding<float> m_ExtractorBorderThicknessScaleBinding = null!;
        private ValueBinding<float> m_GuidelineDashedThicknessScaleBinding = null!;
        private ValueBinding<bool> m_RoadAngleTooltipsHiddenBinding = null!;
        private ValueBinding<bool> m_RoadRailEngineerAvailableBinding = null!;
        private ValueBinding<bool> m_RoadRailEngineerPanelVisibleBinding = null!;
        private ValueBinding<float> m_AngleArcRBinding = null!;
        private ValueBinding<float> m_AngleArcGBinding = null!;
        private ValueBinding<float> m_AngleArcBBinding = null!;
        private ValueBinding<int> m_PanelOpacityPercentBinding = null!;
        private ValueBinding<float> m_DistrictRBinding = null!;
        private ValueBinding<float> m_DistrictGBinding = null!;
        private ValueBinding<float> m_DistrictBBinding = null!;
        private ValueBinding<float> m_DistrictABinding = null!;
        private ValueBinding<float> m_GuidelineLinesColorRBinding = null!;
        private ValueBinding<float> m_GuidelineLinesColorGBinding = null!;
        private ValueBinding<float> m_GuidelineLinesColorBBinding = null!;
        private ValueBinding<float> m_GuidelineLinesColorABinding = null!;
        private ValueBinding<float> m_GuidelinePreviewColorRBinding = null!;
        private ValueBinding<float> m_GuidelinePreviewColorGBinding = null!;
        private ValueBinding<float> m_GuidelinePreviewColorBBinding = null!;
        private ValueBinding<float> m_GuidelinePreviewColorABinding = null!;
        private ValueBinding<float> m_GuidelineDashedColorRBinding = null!;
        private ValueBinding<float> m_GuidelineDashedColorGBinding = null!;
        private ValueBinding<float> m_GuidelineDashedColorBBinding = null!;
        private ValueBinding<int> m_GuidelineOpacityBinding = null!;
        private ValueBinding<int> m_GuidelineDefaultBinding = null!;
        private ValueBinding<bool> m_PanelOpenBinding = null!;
        private ValueBinding<float> m_InterfaceTextScaleBinding = null!;
        private ValueBinding<bool> m_PanelTooltipsEnabledBinding = null!;
        private ValueBinding<bool> m_PanelCollapsedBinding = null!;
        private ValueBinding<bool> m_GuidelinesExpandedBinding = null!;
        private ValueBinding<bool> m_AreasExpandedBinding = null!;
        private ValueBinding<bool> m_PanelPositionSetBinding = null!;
        private ValueBinding<int> m_PanelPositionXBinding = null!;
        private ValueBinding<int> m_PanelPositionYBinding = null!;
        private ValueBinding<int> m_LauncherLocationBinding = null!;
        private ValueBinding<bool> m_UseDarkerPanelBinding = null!;
        private ValueBinding<bool> m_SurfaceToolAreasSuppressedBinding = null!;
        private ValueBinding<bool> m_SpecializedIndustryAreasSuppressedBinding = null!;
        private ValueBinding<bool> m_VanillaOutlineActiveBinding = null!;

        // Preset slot bindings — panel reads stored colors for swatch previews + active-state dots.
        private ValueBinding<float> m_Preset1RBinding = null!;
        private ValueBinding<float> m_Preset1GBinding = null!;
        private ValueBinding<float> m_Preset1BBinding = null!;
        private ValueBinding<float> m_Preset1ABinding = null!;
        private ValueBinding<float> m_Preset1FillABinding = null!;
        private ValueBinding<float> m_Preset2RBinding = null!;
        private ValueBinding<float> m_Preset2GBinding = null!;
        private ValueBinding<float> m_Preset2BBinding = null!;
        private ValueBinding<float> m_Preset2ABinding = null!;
        private ValueBinding<float> m_Preset2FillABinding = null!;
        private ValueBinding<bool> m_Preset1ActiveBinding = null!;
        private ValueBinding<bool> m_Preset2ActiveBinding = null!;

         // Preset reset switches between persisted Set A and Set B.
        // The panel still shows only P1/P2, but Save writes to the currently active set.

        // K hotkey toggle: alternates between applying preset 1 and preset 2.
        private ProxyAction? m_TogglePresetAction;
        private int m_LastAppliedPreset = 1;

        protected override void OnCreate()
        {
            base.OnCreate();

            InitializeKeybindActions();
            RegisterValueBindings();
            RegisterTriggerBindings();
            RegisterMapBoundaryTriggerBindings();
            RegisterHoverToggleBindings();  // Behavior: toggle Outlines all off, only click object shows it.
            RegisterInvisibleNetworkVisibility();
            RegisterDistrictNameBindings();

            // If this appears but no frontend "registrar-start" follows, the C# bridge
            // loaded successfully and failure is on the UI/TypeScript side.
            int launcherLocation = HoverColorsSettings.NormalizeLauncherLocation(
                Mod.Settings?.LauncherLocation ?? HoverColorsSettings.kLauncherTopLeft);

            LogUtils.Info(
                $"{Mod.ModTag} UI bridge ready: launcher=" +
                $"{HoverColorsSettings.GetLauncherLocationName(launcherLocation)} ({launcherLocation})");
        }

        protected override void OnUpdate()
        {
            // CWD-style push bindings: do not call base.OnUpdate() because there are no
            // GetterValueBindings to poll. This keeps the panel idle unless a value actually changes.
            SyncValueBindings();
            RefreshDistrictNameRows();


            // Re-fetch if the action wasn't ready at OnCreate (RegisterKeyBindings race) or got dropped.
            RefreshKeybindActions();

            // Read current shared state and flip it — works whether button or previous hotkey set it.
            if (m_TogglePanelAction?.WasReleasedThisFrame() == true)
            {
                TogglePanel();

                int launcherLocation = HoverColorsSettings.NormalizeLauncherLocation(
                    Mod.Settings?.LauncherLocation ?? HoverColorsSettings.kLauncherTopLeft);

                // Release diagnostic: proves the backend received the panel hotkey even
                // if a broken frontend and player sees no main icon onscreen.
                LogUtils.Info(
                    $"{Mod.ModTag} Panel hotkey: open={s_PanelOpen}, launcher=" +
                    $"{HoverColorsSettings.GetLauncherLocationName(launcherLocation)} ({launcherLocation})");

                SyncValueBindings();
            }

            UpdateHoverToggleHotkey();
            UpdateInvisibleNetworkHotkey();



            // K toggles between preset slot 1 and slot 2.
            if (m_TogglePresetAction?.WasReleasedThisFrame() == true)
            {
                m_LastAppliedPreset = (m_LastAppliedPreset == 1) ? 2 : 1;
                ApplyPresetSlot(m_LastAppliedPreset);
            }
        }

        private void RegisterValueBindings()
        {
            HoverColorsSettings? settings = Mod.Settings;
            bool suppressSurfaceToolAreas = settings?.SurfaceToolAreasSuppressed ?? true;
            bool suppressSpecializedIndustryAreas = settings?.SpecializedIndustryAreasSuppressed ?? true;
            AreaToolOverlaySystem.SetSurfaceSuppression(suppressSurfaceToolAreas);
            AreaToolOverlaySystem.SetSpecializedIndustrySuppression(suppressSpecializedIndustryAreas);

            m_OutlineRBinding = AddValueBinding("OutlineR", settings?.OutlineR ?? 0.502f);
            m_OutlineGBinding = AddValueBinding("OutlineG", settings?.OutlineG ?? 0.869f);
            m_OutlineBBinding = AddValueBinding("OutlineB", settings?.OutlineB ?? 1f);
            m_OutlineABinding = AddValueBinding("OutlineA", settings?.OutlineA ?? 0.855f);
            m_OwnerRBinding = AddValueBinding("OwnerR", settings?.OwnerR ?? 0.247f);
            m_OwnerGBinding = AddValueBinding("OwnerG", settings?.OwnerG ?? 0.981f);
            m_OwnerBBinding = AddValueBinding("OwnerB", settings?.OwnerB ?? 0.247f);
            m_OwnerABinding = AddValueBinding("OwnerA", settings?.OwnerA ?? 0.702f);
            m_FillABinding = AddValueBinding("FillA", settings?.FillA ?? 0f);
            m_FillRBinding = AddValueBinding("FillR", settings?.FillR ?? 1f);
            m_FillGBinding = AddValueBinding("FillG", settings?.FillG ?? 1f);
            m_FillBBinding = AddValueBinding("FillB", settings?.FillB ?? 1f);
            m_OutlineThicknessScaleBinding = AddValueBinding(
                "OutlineThicknessScale",
                settings?.OutlineThicknessScale ?? HoverColorsSettings.kModDefaultOutlineThicknessScale);
            m_SurfaceBorderThicknessScaleBinding = AddValueBinding(
                "SurfaceBorderThicknessScale",
                settings?.SurfaceBorderThicknessScale ?? HoverColorsSettings.kMaxOverlayThicknessScale);
            m_SurfaceControlPointScaleBinding = AddValueBinding("SurfaceControlPointScale", settings?.SurfaceControlPointScale ?? 1f);
            m_SurfaceScaleWithZoomBinding = AddValueBinding("SurfaceScaleWithZoom", settings?.SurfaceScaleWithZoom ?? false);
            m_ExtractorScaleWithZoomBinding = AddValueBinding("ExtractorScaleWithZoom", settings?.ExtractorScaleWithZoom ?? false);
            m_ExtractorControlPointScaleBinding = AddValueBinding("ExtractorControlPointScale", settings?.ExtractorControlPointScale ?? 1f);
            m_ExtractorBorderThicknessScaleBinding = AddValueBinding(
                "ExtractorBorderThicknessScale",
                settings?.ExtractorBorderThicknessScale ?? HoverColorsSettings.kMaxOverlayThicknessScale);
            m_GuidelineDashedThicknessScaleBinding = AddValueBinding(
                "GuidelineDashedThicknessScale",
                settings?.GuidelineDashedThicknessScale ?? 0.7f);
            m_RoadAngleTooltipsHiddenBinding = AddValueBinding(
                "RoadAngleTooltipsHidden", false);
            m_RoadRailEngineerAvailableBinding = AddValueBinding("RoadRailEngineerAvailable", false);
            m_RoadRailEngineerPanelVisibleBinding = AddValueBinding("RoadRailEngineerPanelVisible", false);
            UnityEngine.Color angleIndicatorColor = GuidelineColorSystem.GetAngleIndicatorColor(settings);
            m_AngleArcRBinding = AddValueBinding("AngleArcR", angleIndicatorColor.r);
            m_AngleArcGBinding = AddValueBinding("AngleArcG", angleIndicatorColor.g);
            m_AngleArcBBinding = AddValueBinding("AngleArcB", angleIndicatorColor.b);
            m_PanelOpacityPercentBinding = AddValueBinding(
                "PanelOpacityPercent",
                settings?.PanelOpacityPercent ?? HoverColorsSettings.kDefaultPanelOpacityPercent);
            m_DistrictRBinding = AddValueBinding("DistrictR", settings?.DistrictR ?? 128f / 255f);
            m_DistrictGBinding = AddValueBinding("DistrictG", settings?.DistrictG ?? 128f / 255f);
            m_DistrictBBinding = AddValueBinding("DistrictB", settings?.DistrictB ?? 128f / 255f);
            m_DistrictABinding = AddValueBinding("DistrictA", settings?.DistrictA ?? 64f / 255f);
            RegisterMapBoundaryValueBindings(settings);

            UnityEngine.Color guidelineLinesColor = GuidelineColorSystem.GetGuidelineLinesColor(settings);
            UnityEngine.Color guidelinePreviewColor = GuidelineColorSystem.GetGuidelinePreviewColor(settings);
            UnityEngine.Color guidelineDashedColor = GuidelineColorSystem.GetGuidelineDashedColor(settings);
            m_GuidelineLinesColorRBinding = AddValueBinding("GuidelineLinesColorR", guidelineLinesColor.r);
            m_GuidelineLinesColorGBinding = AddValueBinding("GuidelineLinesColorG", guidelineLinesColor.g);
            m_GuidelineLinesColorBBinding = AddValueBinding("GuidelineLinesColorB", guidelineLinesColor.b);
            m_GuidelineLinesColorABinding = AddValueBinding("GuidelineLinesColorA", settings?.GuidelineLinesA ?? 1f);
            m_GuidelinePreviewColorRBinding = AddValueBinding("GuidelinePreviewColorR", guidelinePreviewColor.r);
            m_GuidelinePreviewColorGBinding = AddValueBinding("GuidelinePreviewColorG", guidelinePreviewColor.g);
            m_GuidelinePreviewColorBBinding = AddValueBinding("GuidelinePreviewColorB", guidelinePreviewColor.b);
            m_GuidelinePreviewColorABinding = AddValueBinding("GuidelinePreviewColorA", settings?.GuidelinePreviewA ?? 1f);
            m_GuidelineDashedColorRBinding = AddValueBinding("GuidelineDashedColorR", guidelineDashedColor.r);
            m_GuidelineDashedColorGBinding = AddValueBinding("GuidelineDashedColorG", guidelineDashedColor.g);
            m_GuidelineDashedColorBBinding = AddValueBinding("GuidelineDashedColorB", guidelineDashedColor.b);
            m_GuidelineOpacityBinding = AddValueBinding("GuidelineOpacityPercent", settings?.GuidelineOpacityPercent ?? HoverColorsSettings.kDefaultGuidelineOpacityPercent);
            m_GuidelineDefaultBinding = AddValueBinding("GuidelineDefaultPercent", settings?.GuidelineDefaultPercent ?? HoverColorsSettings.kDefaultGuidelineOpacityPercent);
            m_PanelOpenBinding = AddValueBinding("PanelOpen", s_PanelOpen);
            m_InterfaceTextScaleBinding = AddValueBinding("InterfaceTextScale", GetInterfaceTextScale());
            m_PanelTooltipsEnabledBinding = AddValueBinding("PanelTooltipsEnabled", settings?.PanelTooltipsEnabled ?? true);
            m_PanelCollapsedBinding = AddValueBinding("PanelCollapsed", settings?.PanelCollapsed ?? false);
            m_GuidelinesExpandedBinding = AddValueBinding("GuidelinesExpanded", settings?.GuidelinesExpanded ?? true);
            m_AreasExpandedBinding = AddValueBinding("AreasExpanded", settings?.AreasExpanded ?? true);
            m_PanelPositionSetBinding = AddValueBinding("PanelPositionSet", settings?.PanelPositionSet ?? false);
            m_PanelPositionXBinding = AddValueBinding("PanelPositionX", settings?.PanelPositionX ?? 0);
            m_PanelPositionYBinding = AddValueBinding("PanelPositionY", settings?.PanelPositionY ?? 0);
            m_LauncherLocationBinding = AddValueBinding("LauncherLocation", settings?.LauncherLocation ?? HoverColorsSettings.kLauncherTopLeft);
            // Read PanelStyle, not the legacy bool: PanelStyle is the value Options writes, and a
            // missing settings object should fall back to Dark, the default style.
            m_UseDarkerPanelBinding = AddValueBinding("UseDarkerPanel", settings == null || settings.PanelStyle == HoverColorsSettings.kPanelStyleDark);
            m_SurfaceToolAreasSuppressedBinding = AddValueBinding("SurfaceToolAreasSuppressed", suppressSurfaceToolAreas);
            m_SpecializedIndustryAreasSuppressedBinding = AddValueBinding("SpecializedIndustryAreasSuppressed", suppressSpecializedIndustryAreas);
            m_VanillaOutlineActiveBinding = AddValueBinding("VanillaOutlineActive", IsVanillaOutlineActive());

            // Preset slot stored-color bindings (swatch previews + active-state).
            GetPresetBindingValues(settings, 1, out float p1R, out float p1G, out float p1B, out float p1A, out float p1FillA);
            GetPresetBindingValues(settings, 2, out float p2R, out float p2G, out float p2B, out float p2A, out float p2FillA);

            m_Preset1RBinding = AddValueBinding("Preset1R", p1R);
            m_Preset1GBinding = AddValueBinding("Preset1G", p1G);
            m_Preset1BBinding = AddValueBinding("Preset1B", p1B);
            m_Preset1ABinding = AddValueBinding("Preset1A", p1A);
            m_Preset1FillABinding = AddValueBinding("Preset1FillA", p1FillA);
            m_Preset2RBinding = AddValueBinding("Preset2R", p2R);
            m_Preset2GBinding = AddValueBinding("Preset2G", p2G);
            m_Preset2BBinding = AddValueBinding("Preset2B", p2B);
            m_Preset2ABinding = AddValueBinding("Preset2A", p2A);
            m_Preset2FillABinding = AddValueBinding("Preset2FillA", p2FillA);

            m_Preset1ActiveBinding = AddValueBinding("Preset1Active", IsPresetActive(1));
            m_Preset2ActiveBinding = AddValueBinding("Preset2Active", IsPresetActive(2));
        }

        private ValueBinding<T> AddValueBinding<T>(string name, T initialValue)
        {
            ValueBinding<T> binding = new(Mod.ModId, name, initialValue);
            AddBinding(binding);
            return binding;
        }

        private void SyncValueBindings()
        {
            HoverColorsSettings? settings = Mod.Settings;
            UpdateIfChanged(m_OutlineRBinding, settings?.OutlineR ?? 0.502f);
            UpdateIfChanged(m_OutlineGBinding, settings?.OutlineG ?? 0.869f);
            UpdateIfChanged(m_OutlineBBinding, settings?.OutlineB ?? 1f);
            UpdateIfChanged(m_OutlineABinding, settings?.OutlineA ?? 0.855f);
            UpdateIfChanged(m_OwnerRBinding, settings?.OwnerR ?? 0.247f);
            UpdateIfChanged(m_OwnerGBinding, settings?.OwnerG ?? 0.981f);
            UpdateIfChanged(m_OwnerBBinding, settings?.OwnerB ?? 0.247f);
            UpdateIfChanged(m_OwnerABinding, settings?.OwnerA ?? 0.702f);
            UpdateIfChanged(m_FillABinding, settings?.FillA ?? 0f);
            UpdateIfChanged(m_FillRBinding, settings?.FillR ?? 1f);
            UpdateIfChanged(m_FillGBinding, settings?.FillG ?? 1f);
            UpdateIfChanged(m_FillBBinding, settings?.FillB ?? 1f);
            UpdateIfChanged(
                m_OutlineThicknessScaleBinding,
                settings?.OutlineThicknessScale ?? HoverColorsSettings.kModDefaultOutlineThicknessScale);
            UpdateIfChanged(
                m_SurfaceBorderThicknessScaleBinding,
                settings?.SurfaceBorderThicknessScale ?? HoverColorsSettings.kMaxOverlayThicknessScale);
            UpdateIfChanged(m_SurfaceControlPointScaleBinding, settings?.SurfaceControlPointScale ?? 1f);
            UpdateIfChanged(m_SurfaceScaleWithZoomBinding, settings?.SurfaceScaleWithZoom ?? false);
            UpdateIfChanged(m_ExtractorScaleWithZoomBinding, settings?.ExtractorScaleWithZoom ?? false);
            UpdateIfChanged(m_ExtractorControlPointScaleBinding, settings?.ExtractorControlPointScale ?? 1f);
            UpdateIfChanged(
                m_ExtractorBorderThicknessScaleBinding,
                settings?.ExtractorBorderThicknessScale ?? HoverColorsSettings.kMaxOverlayThicknessScale);
            UpdateIfChanged(
                m_GuidelineDashedThicknessScaleBinding,
                settings?.GuidelineDashedThicknessScale ?? 0.7f);
            UpdateIfChanged(m_RoadAngleTooltipsHiddenBinding, RoadEngineerBridge.Claimed && RoadEngineerBridge.ClutterEnabled);
            UpdateIfChanged(m_RoadRailEngineerAvailableBinding, RoadEngineerBridge.Claimed);
            UpdateIfChanged(m_RoadRailEngineerPanelVisibleBinding, RoadEngineerBridge.PanelVisible);
            UnityEngine.Color angleIndicatorColor = GuidelineColorSystem.GetAngleIndicatorColor(settings);
            UpdateIfChanged(m_AngleArcRBinding, angleIndicatorColor.r);
            UpdateIfChanged(m_AngleArcGBinding, angleIndicatorColor.g);
            UpdateIfChanged(m_AngleArcBBinding, angleIndicatorColor.b);
            UpdateIfChanged(
                m_PanelOpacityPercentBinding,
                settings?.PanelOpacityPercent ?? HoverColorsSettings.kDefaultPanelOpacityPercent);
            // The District swatch shows this city's color, never the remembered preference.
            UnityEngine.Color district = CurrentDistrictColor();
            UpdateIfChanged(m_DistrictRBinding, district.r);
            UpdateIfChanged(m_DistrictGBinding, district.g);
            UpdateIfChanged(m_DistrictBBinding, district.b);
            UpdateIfChanged(m_DistrictABinding, district.a);
            SyncMapBoundaryValueBindings(settings);

            UnityEngine.Color guidelineLinesColor = GuidelineColorSystem.GetGuidelineLinesColor(settings);
            UnityEngine.Color guidelinePreviewColor = GuidelineColorSystem.GetGuidelinePreviewColor(settings);
            UnityEngine.Color guidelineDashedColor = GuidelineColorSystem.GetGuidelineDashedColor(settings);
            UpdateIfChanged(m_GuidelineLinesColorRBinding, guidelineLinesColor.r);
            UpdateIfChanged(m_GuidelineLinesColorGBinding, guidelineLinesColor.g);
            UpdateIfChanged(m_GuidelineLinesColorBBinding, guidelineLinesColor.b);
            UpdateIfChanged(m_GuidelineLinesColorABinding, settings?.GuidelineLinesA ?? 1f);
            UpdateIfChanged(m_GuidelinePreviewColorRBinding, guidelinePreviewColor.r);
            UpdateIfChanged(m_GuidelinePreviewColorGBinding, guidelinePreviewColor.g);
            UpdateIfChanged(m_GuidelinePreviewColorBBinding, guidelinePreviewColor.b);
            UpdateIfChanged(m_GuidelinePreviewColorABinding, settings?.GuidelinePreviewA ?? 1f);
            UpdateIfChanged(m_GuidelineDashedColorRBinding, guidelineDashedColor.r);
            UpdateIfChanged(m_GuidelineDashedColorGBinding, guidelineDashedColor.g);
            UpdateIfChanged(m_GuidelineDashedColorBBinding, guidelineDashedColor.b);
            UpdateIfChanged(m_GuidelineOpacityBinding, settings?.GuidelineOpacityPercent ?? HoverColorsSettings.kDefaultGuidelineOpacityPercent);
            UpdateIfChanged(m_GuidelineDefaultBinding, settings?.GuidelineDefaultPercent ?? HoverColorsSettings.kDefaultGuidelineOpacityPercent);
            UpdateIfChanged(m_PanelOpenBinding, s_PanelOpen);
            UpdateIfChanged(m_InterfaceTextScaleBinding, GetInterfaceTextScale());
            UpdateIfChanged(m_PanelTooltipsEnabledBinding, settings?.PanelTooltipsEnabled ?? true);
            UpdateIfChanged(m_PanelCollapsedBinding, settings?.PanelCollapsed ?? false);
            UpdateIfChanged(m_GuidelinesExpandedBinding, settings?.GuidelinesExpanded ?? true);
            UpdateIfChanged(m_AreasExpandedBinding, settings?.AreasExpanded ?? true);
            UpdateIfChanged(m_PanelPositionSetBinding, settings?.PanelPositionSet ?? false);
            UpdateIfChanged(m_PanelPositionXBinding, settings?.PanelPositionX ?? 0);
            UpdateIfChanged(m_PanelPositionYBinding, settings?.PanelPositionY ?? 0);
            UpdateIfChanged(m_LauncherLocationBinding, settings?.LauncherLocation ?? HoverColorsSettings.kLauncherTopLeft);
            UpdateIfChanged(m_UseDarkerPanelBinding, settings == null || settings.PanelStyle == HoverColorsSettings.kPanelStyleDark);
            UpdateIfChanged(m_SurfaceToolAreasSuppressedBinding, AreaToolOverlaySystem.SuppressSurfaceToolAreas);
            UpdateIfChanged(m_SpecializedIndustryAreasSuppressedBinding, AreaToolOverlaySystem.SuppressSpecializedIndustryToolAreas);
            UpdateIfChanged(m_VanillaOutlineActiveBinding, IsVanillaOutlineActive());
            SyncHoverToggleBinding();
            SyncInvisibleNetworkVisibility();

            // Preset stored colors + active flags
            GetPresetBindingValues(settings, 1, out float syncP1R, out float syncP1G, out float syncP1B, out float syncP1A, out float syncP1FillA);
            GetPresetBindingValues(settings, 2, out float syncP2R, out float syncP2G, out float syncP2B, out float syncP2A, out float syncP2FillA);

            UpdateIfChanged(m_Preset1RBinding, syncP1R);
            UpdateIfChanged(m_Preset1GBinding, syncP1G);
            UpdateIfChanged(m_Preset1BBinding, syncP1B);
            UpdateIfChanged(m_Preset1ABinding, syncP1A);
            UpdateIfChanged(m_Preset1FillABinding, syncP1FillA);
            UpdateIfChanged(m_Preset2RBinding, syncP2R);
            UpdateIfChanged(m_Preset2GBinding, syncP2G);
            UpdateIfChanged(m_Preset2BBinding, syncP2B);
            UpdateIfChanged(m_Preset2ABinding, syncP2A);
            UpdateIfChanged(m_Preset2FillABinding, syncP2FillA);
            UpdateIfChanged(m_Preset1ActiveBinding, IsPresetActive(1));
            UpdateIfChanged(m_Preset2ActiveBinding, IsPresetActive(2));

        }

        private static float GetInterfaceTextScale() =>
            UnityEngine.Mathf.Clamp(Game.Settings.SharedSettings.instance?.userInterface?.textScale ?? 1f, 1f, 1.5f);

        private static void UpdateIfChanged<T>(ValueBinding<T> binding, T value)
        {
            if (EqualityComparer<T>.Default.Equals(binding.value, value))
            {
                return;
            }

            binding.Update(value);
        }

        private void SetPanelOpen(bool open)
        {
            s_PanelOpen = open;

            // This path comes from a UI launcher button and not the keyboard action.
            LogUtils.Info($"{Mod.ModTag} Panel UI trigger: open={s_PanelOpen}");

            UpdateIfChanged(m_PanelOpenBinding, s_PanelOpen);
        }

        private void InitializeKeybindActions()
        {
            m_TogglePanelAction = EnableAction(Mod.kTogglePanelActionName);
            m_TogglePresetAction = EnableAction(Mod.kTogglePresetActionName);
        }

        private void RefreshKeybindActions()
        {
            // Cached ProxyAction can still be disabled later by game/UI state.
            // Re-enable and recover any missing reference.
            m_TogglePanelAction =
                EnsureActionEnabled(
                    m_TogglePanelAction,
                    Mod.kTogglePanelActionName);


            m_TogglePresetAction =
                EnsureActionEnabled(
                    m_TogglePresetAction,
                    Mod.kTogglePresetActionName);
        }

        private static ProxyAction? EnsureActionEnabled(
            ProxyAction? action,
            string actionName)
        {
            if (action == null)
            {
                return EnableAction(actionName);
            }

            if (!action.shouldBeEnabled)
            {
                action.shouldBeEnabled = true;

                LogUtils.WarnOnce(
                    "reenabled-keybind-" + actionName,
                    () => $"{Mod.ModTag} Re-enabled keybinding '{actionName}'.");
            }

            return action;
        }

        // CWD-style: fetch the ProxyAction registered by the [SettingsUIKeyboardBinding] attribute
        // and flip shouldBeEnabled so it actually receives input. Returns null on miss.
        private static ProxyAction? EnableAction(string actionName)
        {
            try
            {
                ProxyAction? action = Mod.Settings?.GetAction(actionName);
                if (action != null)
                {
                    action.shouldBeEnabled = true;
                }
                return action;
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce(
                    "missing-keybind-" + actionName,
                    () => $"{Mod.ModTag} Keybinding '{actionName}' unavailable: {ex.GetType().Name}: {ex.Message}",
                    ex);
                return null;
            }
        }

        public void UpdateLauncherLocation(int location)
        {
            int normalized = HoverColorsSettings.NormalizeLauncherLocation(location);

            HoverColorsSettings? settings = Mod.Settings;
            if (settings != null)
            {
                settings.LauncherLocation = normalized;
            }

            UpdateIfChanged(m_LauncherLocationBinding, normalized);

            LogUtils.Info(
                $"{Mod.ModTag} Launcher location changed: " +
                $"{HoverColorsSettings.GetLauncherLocationName(normalized)} ({normalized})");
        }

    }
}
