// <copyright file="HoverColorsUISystem.RoadEngineer.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors.UI
{
    using System.Globalization;
    using Colossal.Mathematics;
    using Colossal.UI.Binding;
    using Game.Input;
    using Game.Prefabs;
    using Game.Simulation;
    using Game.Tools;
    using HoverColors.Systems;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class HoverColorsUISystem
    {
        private EntityQuery m_RoadEngineerQuery;
        private EntityQuery m_RoadEngineerSlopeEdgeQuery;
        private TerrainSystem? m_RoadEngineerTerrain;
        private PrefabSystem? m_RoadEngineerPrefabs;
        private ValueBinding<bool> m_RoadEngineerMatchHC = null!;
        private ValueBinding<bool> m_RoadEngineerActive = null!;
        private ValueBinding<float> m_RoadSelectedSlopeLimit = null!;
        private ValueBinding<string> m_RoadEngineerCourse = null!;
        private ValueBinding<float> m_RoadBadgeR = null!;
        private ValueBinding<float> m_RoadBadgeG = null!;
        private ValueBinding<float> m_RoadBadgeB = null!;
        private ValueBinding<float> m_RoadBadgeA = null!;
        private ValueBinding<bool> m_RoadBadgeNativeBackground = null!;
        private ValueBinding<bool> m_RoadBadgeCustomText = null!;
        private ValueBinding<float> m_RoadBadgeTextR = null!;
        private ValueBinding<float> m_RoadBadgeTextG = null!;
        private ValueBinding<float> m_RoadBadgeTextB = null!;
        private ValueBinding<bool> m_RoadEngineerEnabled = null!;
        private ValueBinding<bool> m_RoadEngineerSettingsOpenBinding = null!;
        private ValueBinding<bool> m_RoadEngineerSettingsPinnedBinding = null!;
        private bool m_RoadEngineerSettingsOpen;
        private bool m_RoadEngineerSettingsPinned;
        private bool m_RoadEngineerDismissed;
        private bool m_RoadEngineerWasInRoadTool;
        private ValueBinding<int> m_RoadEngineerPanelOpacity = null!;
        private ValueBinding<bool> m_RoadEngineerUnits = null!;
        private ValueBinding<int> m_RoadDistanceDecimals = null!;
        private ValueBinding<int> m_RoadAngleDecimals = null!;
        private ValueBinding<bool> m_RoadPreciseFloatingLabels = null!;
        private ValueBinding<int> m_RoadLabelFontPercent = null!;
        private ValueBinding<bool> m_RoadEngineerPositionSet = null!;
        private ValueBinding<int> m_RoadEngineerOffsetX = null!;
        private ValueBinding<int> m_RoadEngineerOffsetY = null!;
        private float m_RoadEngineerNextRead;
        private ValueBinding<bool> m_RoadLabelBold = null!;
        private ValueBinding<bool> m_RoadQuadrantBearing = null!;
        private ValueBinding<bool> m_RoadLabelsHidden = null!;
        private ValueBinding<bool> m_RoadCustomPresetAvailable = null!;
        private ValueBinding<bool> m_RoadAutomaticPresetBackupAvailable = null!;

        private void RegisterRoadEngineerBindings()
        {
            m_RoadEngineerTerrain = World.GetOrCreateSystemManaged<TerrainSystem>();
            m_RoadEngineerPrefabs = World.GetOrCreateSystemManaged<PrefabSystem>();
            m_RoadEngineerMatchHC = AddValueBinding("RoadEngineerMatchHC", false);
            m_RoadEngineerPanelOpacity = AddValueBinding("RoadEngineerPanelOpacity", 100);
            m_RoadEngineerQuery = GetEntityQuery(ComponentType.ReadOnly<CreationDefinition>(),
                ComponentType.ReadOnly<NetCourse>());
            m_RoadEngineerSlopeEdgeQuery = GetEntityQuery(ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Game.Net.Edge>(), ComponentType.ReadOnly<Game.Net.EdgeGeometry>(),
                ComponentType.ReadOnly<Game.Net.Curve>(), ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.Exclude<Game.Common.Deleted>());
            m_RoadEngineerActive = AddValueBinding("RoadEngineerActive", false);
            m_RoadSelectedSlopeLimit = AddValueBinding("RoadSelectedSlopeLimit", -1f);
            m_RoadEngineerCourse = AddValueBinding("RoadEngineerCourse", string.Empty);
            m_RoadBadgeR = AddValueBinding("RoadBadgeR", HoverColorsSettings.kDefaultRoadBadgeR);
            m_RoadBadgeG = AddValueBinding("RoadBadgeG", HoverColorsSettings.kDefaultRoadBadgeG);
            m_RoadBadgeB = AddValueBinding("RoadBadgeB", HoverColorsSettings.kDefaultRoadBadgeB);
            m_RoadBadgeA = AddValueBinding("RoadBadgeA", 1f);
            m_RoadBadgeNativeBackground = AddValueBinding("RoadBadgeNativeBackground", false);
            m_RoadBadgeCustomText = AddValueBinding("RoadBadgeCustomText", true);
            m_RoadBadgeTextR = AddValueBinding("RoadBadgeTextR", 1f);
            m_RoadBadgeTextG = AddValueBinding("RoadBadgeTextG", 235f / 255f);
            m_RoadBadgeTextB = AddValueBinding("RoadBadgeTextB", 128f / 255f);
            m_RoadEngineerEnabled = AddValueBinding("RoadEngineerEnabled", Mod.Settings?.RoadEngineerEnabled ?? true);
            m_RoadEngineerSettingsOpenBinding = AddValueBinding("RoadEngineerSettingsOpen", false);
            m_RoadEngineerSettingsPinnedBinding = AddValueBinding("RoadEngineerSettingsPinned", false);
            m_RoadEngineerUnits = AddValueBinding("RoadEngineerUseUnits", false);
            m_RoadDistanceDecimals = AddValueBinding("RoadDistanceDecimals", 2);
            m_RoadAngleDecimals = AddValueBinding("RoadAngleDecimals", 2);
            m_RoadPreciseFloatingLabels = AddValueBinding("RoadPreciseFloatingLabels", false);
            m_RoadLabelFontPercent = AddValueBinding("RoadLabelFontPercent", 100);
            m_RoadEngineerPositionSet = AddValueBinding("RoadEngineerPositionSet", false);
            m_RoadEngineerOffsetX = AddValueBinding("RoadEngineerOffsetX", 0);
            m_RoadEngineerOffsetY = AddValueBinding("RoadEngineerOffsetY", 0);
            m_RoadLabelBold = AddValueBinding("RoadLabelBold", false);
            m_RoadQuadrantBearing = AddValueBinding("RoadQuadrantBearing", false);
            m_RoadLabelsHidden = AddValueBinding("RoadLabelsHidden", false);
            m_RoadCustomPresetAvailable = AddValueBinding("RoadCustomPresetAvailable", false);
            m_RoadAutomaticPresetBackupAvailable = AddValueBinding("RoadAutomaticPresetBackupAvailable", false);
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleRoadLabelBold", ToggleRoadLabelBold));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleRoadQuadrantBearing", ToggleRoadQuadrantBearing));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleRoadLabels", ToggleRoadLabels));
            AddBinding(new TriggerBinding(Mod.ModId, "RestoreRoadCustomPreset", RestoreRoadCustomPreset));
            AddBinding(new TriggerBinding(Mod.ModId, "SaveRoadCustomPreset", SaveRoadCustomPreset));
            AddBinding(new TriggerBinding(Mod.ModId, "RestoreRoadAutomaticPresetBackup", RestoreRoadAutomaticPresetBackup));
            AddBinding(new TriggerBinding(Mod.ModId, "CloseRoadEngineer", CloseRoadEngineer));
            AddBinding(new TriggerBinding<float, float, float>(Mod.ModId, "SetRoadBadgeTextColor", SetRoadBadgeTextColor));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetRoadBadgeTextColor", ResetRoadBadgeTextColor));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "ResetRoadAppearance", ResetRoadAppearance));
            AddBinding(new TriggerBinding(Mod.ModId, "OpenRoadEngineerSettings", OpenRoadEngineerSettings));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadEngineerSettingsOpen", SetRoadEngineerSettingsOpen));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadEngineerEnabled", SetRoadEngineerEnabled));
            AddBinding(new TriggerBinding<int, int>(Mod.ModId, "SetRoadEngineerPosition", SetRoadEngineerPosition));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetRoadBadgeColor", SetRoadBadgeColor));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadEngineerUseUnits", SetRoadEngineerUnits));
            AddBinding(new TriggerBinding<bool, int>(Mod.ModId, "SetRoadPrecision", SetRoadPrecision));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadPreciseFloatingLabels", SetRoadPreciseFloatingLabels));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetRoadLabelFontPercent", SetRoadLabelFontPercent));
        }

        private void OpenRoadEngineerSettings()
        {
            // Opening explicitly outside a road session keeps the summary available
            // even after the gear is collapsed. Within a road session, close on tool exit.
            m_RoadEngineerDismissed = false;
            m_RoadEngineerSettingsPinned = true;
            SetRoadEngineerSettingsOpen(true);
        }

        private void SetRoadEngineerSettingsOpen(bool open)
        {
            // The gear never changes visibility or a saved preference.
            m_RoadEngineerSettingsOpen = open;
            UpdateIfChanged(m_RoadEngineerSettingsOpenBinding, open);
            UpdateIfChanged(m_RoadEngineerSettingsPinnedBinding, m_RoadEngineerSettingsPinned);
        }

        private void SetRoadEngineerEnabled(bool enabled)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadEngineerEnabled == enabled) return;
            settings.RoadEngineerEnabled = enabled;
            settings.ApplyAndSave();
            UpdateIfChanged(m_RoadEngineerEnabled, enabled);
            // A change made from the open panel must not close it.
            m_RoadEngineerSettingsPinned = true;
            m_RoadEngineerDismissed = false;
            UpdateIfChanged(m_RoadEngineerSettingsPinnedBinding, true);
        }

        private void CloseRoadEngineer()
        {
            // Temporary dismissal: reset on leaving the road/path tool.
            // Do not call SetRoadEngineerEnabled or save settings here.
            m_RoadEngineerDismissed = true;
            m_RoadEngineerSettingsPinned = false;
            SetRoadEngineerSettingsOpen(false);
            UpdateIfChanged(m_RoadEngineerActive, false);
            UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
            m_RoadEngineerNextRead = 0f;
        }

        private void ToggleRoadLabelBold()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            settings.RoadLabelBold = !settings.RoadLabelBold;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ToggleRoadQuadrantBearing()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            settings.RoadQuadrantBearing = !settings.RoadQuadrantBearing;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ToggleRoadLabels()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            settings.RoadLabelsHidden = !settings.RoadLabelsHidden;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SaveRoadCustomPreset()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            settings.RoadCustomPreset = settings.CaptureRoadLabelPreset();
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void RestoreRoadCustomPreset()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            string current = settings.CaptureRoadLabelPreset();
            if (current == settings.RoadCustomPreset
                || !settings.RestoreRoadLabelPreset(settings.RoadCustomPreset)) return;
            // Loading a saved appearance must not lose the player's experiment.
            // Preserve the earlier custom backup if leaving a built-in preset.
            if (current != settings.RoadLastBuiltinPreset)
                settings.RoadAutomaticPresetBackup = current;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void RestoreRoadAutomaticPresetBackup()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || !settings.RestoreRoadLabelPreset(settings.RoadAutomaticPresetBackup)) return;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ResetRoadAppearance(bool native)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            // Preserve a custom appearance before selecting either built-in.
            // Switching built-in to built-in must not overwrite the saved slot.
            string current = settings.CaptureRoadLabelPreset();
            if (current != settings.RoadLastBuiltinPreset) settings.RoadAutomaticPresetBackup = current;
            settings.RoadBadgeNativeBackground = native;
            // Native mode leaves background painting to the game's tooltip style.
            // Store a representative dark swatch for the next custom edit.
            settings.RoadBadgeR = native ? 20f / 255f : HoverColorsSettings.kDefaultRoadBadgeR;
            settings.RoadBadgeG = native ? 27f / 255f : HoverColorsSettings.kDefaultRoadBadgeG;
            settings.RoadBadgeB = native ? 34f / 255f : HoverColorsSettings.kDefaultRoadBadgeB;
            settings.RoadBadgeA = 1f;
            settings.RoadBadgeCustomText = !native;
            settings.RoadBadgeTextR = 1f;
            settings.RoadBadgeTextG = native ? 1f : 235f / 255f;
            settings.RoadBadgeTextB = native ? 1f : 128f / 255f;
            settings.RoadEngineerUseUnits = false;
            settings.RoadDistanceDecimals = settings.RoadAngleDecimals = native ? 0 : 2;
            settings.RoadPreciseFloatingLabels = false;
            settings.RoadLabelFontPercent = 100;
            settings.RoadLabelBold = false;
            settings.RoadLastBuiltinPreset = settings.CaptureRoadLabelPreset();
            // Arc color, filter, visibility and position are independent choices.
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadBadgeTextColor(float r, float g, float b)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || !math.isfinite(r) || !math.isfinite(g) || !math.isfinite(b)) return;
            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            if (settings.RoadBadgeCustomText && ApproxEqual(settings.RoadBadgeTextR, r)
                && ApproxEqual(settings.RoadBadgeTextG, g) && ApproxEqual(settings.RoadBadgeTextB, b)) return;
            settings.RoadBadgeTextR = r;
            settings.RoadBadgeTextG = g;
            settings.RoadBadgeTextB = b;
            settings.RoadBadgeCustomText = true;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ResetRoadBadgeTextColor()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || !settings.RoadBadgeCustomText) return;
            settings.RoadBadgeCustomText = false;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadEngineerPosition(int x, int y)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            x = System.Math.Max(-16384, System.Math.Min(16384, x));
            y = System.Math.Max(-16384, System.Math.Min(16384, y));
            if (settings.RoadEngineerPositionSet && settings.RoadEngineerOffsetX == x
                && settings.RoadEngineerOffsetY == y) return;
            settings.RoadEngineerPositionSet = true;
            settings.RoadEngineerOffsetX = x;
            settings.RoadEngineerOffsetY = y;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadBadgeColor(float r, float g, float b, float a)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || !math.isfinite(r) || !math.isfinite(g) || !math.isfinite(b) || !math.isfinite(a)) return;
            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            a = Clamp01(a);
            if (!settings.RoadBadgeNativeBackground && ApproxEqual(settings.RoadBadgeR, r) && ApproxEqual(settings.RoadBadgeG, g)
                && ApproxEqual(settings.RoadBadgeB, b) && ApproxEqual(settings.RoadBadgeA, a)) return;
            settings.RoadBadgeNativeBackground = false;
            settings.RoadBadgeR = r;
            settings.RoadBadgeG = g;
            settings.RoadBadgeB = b;
            settings.RoadBadgeA = a;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadEngineerUnits(bool units)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadEngineerUseUnits == units) return;
            settings.RoadEngineerUseUnits = units;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadLabelFontPercent(int percent)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            percent = HoverColorsSettings.NormalizeRoadLabelFontPercent(percent);
            if (settings.RoadLabelFontPercent == percent) return;
            settings.RoadLabelFontPercent = percent;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadPreciseFloatingLabels(bool enabled)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadPreciseFloatingLabels == enabled
                || !settings.RoadAngleTooltipsHidden) return;
            settings.RoadPreciseFloatingLabels = enabled;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadPrecision(bool angle, int decimals)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            decimals = math.clamp(decimals, 0, 2);
            if (angle)
            {
                if (settings.RoadAngleDecimals == decimals) return;
                settings.RoadAngleDecimals = decimals;
            }
            else
            {
                if (settings.RoadDistanceDecimals == decimals) return;
                settings.RoadDistanceDecimals = decimals;
            }
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SyncRoadEngineerSettings()
        {
            HoverColorsSettings? settings = Mod.Settings;
            UpdateIfChanged(m_RoadLabelBold, settings?.RoadLabelBold ?? false);
            UpdateIfChanged(m_RoadQuadrantBearing, settings?.RoadQuadrantBearing ?? false);
            UpdateIfChanged(m_RoadLabelsHidden, settings?.RoadLabelsHidden ?? false);
            UpdateIfChanged(m_RoadCustomPresetAvailable, !string.IsNullOrEmpty(settings?.RoadCustomPreset));
            UpdateIfChanged(m_RoadAutomaticPresetBackupAvailable, !string.IsNullOrEmpty(settings?.RoadAutomaticPresetBackup));
            UpdateIfChanged(m_RoadBadgeR, settings?.RoadBadgeR ?? HoverColorsSettings.kDefaultRoadBadgeR);
            UpdateIfChanged(m_RoadBadgeG, settings?.RoadBadgeG ?? HoverColorsSettings.kDefaultRoadBadgeG);
            UpdateIfChanged(m_RoadBadgeB, settings?.RoadBadgeB ?? HoverColorsSettings.kDefaultRoadBadgeB);
            UpdateIfChanged(m_RoadBadgeA, settings?.RoadBadgeA ?? 1f);
            UpdateIfChanged(m_RoadBadgeNativeBackground, settings?.RoadBadgeNativeBackground ?? false);
            UpdateIfChanged(m_RoadBadgeCustomText, settings?.RoadBadgeCustomText ?? true);
            UpdateIfChanged(m_RoadBadgeTextR, settings?.RoadBadgeTextR ?? 1f);
            UpdateIfChanged(m_RoadBadgeTextG, settings?.RoadBadgeTextG ?? 235f / 255f);
            UpdateIfChanged(m_RoadBadgeTextB, settings?.RoadBadgeTextB ?? 128f / 255f);
            UpdateIfChanged(m_RoadEngineerMatchHC, settings?.RoadEngineerMatchHC ?? false);
            UpdateIfChanged(m_RoadEngineerPanelOpacity, math.clamp(settings?.RoadEngineerPanelOpacity ?? 100, 60, 100));
            UpdateIfChanged(m_RoadEngineerEnabled, settings?.RoadEngineerEnabled ?? true);
            UpdateIfChanged(m_RoadEngineerUnits, settings?.RoadEngineerUseUnits ?? false);
            UpdateIfChanged(m_RoadDistanceDecimals, math.clamp(settings?.RoadDistanceDecimals ?? 2, 0, 2));
            UpdateIfChanged(m_RoadAngleDecimals, math.clamp(settings?.RoadAngleDecimals ?? 2, 0, 2));
            UpdateIfChanged(m_RoadPreciseFloatingLabels, settings?.RoadPreciseFloatingLabels ?? false);
            UpdateIfChanged(m_RoadLabelFontPercent, HoverColorsSettings.NormalizeRoadLabelFontPercent(settings?.RoadLabelFontPercent ?? 100));
            UpdateIfChanged(m_RoadEngineerPositionSet, settings?.RoadEngineerPositionSet ?? false);
            UpdateIfChanged(m_RoadEngineerOffsetX, settings?.RoadEngineerOffsetX ?? 0);
            UpdateIfChanged(m_RoadEngineerOffsetY, settings?.RoadEngineerOffsetY ?? 0);
        }

        private void UpdateRoadEngineer()
        {
            SyncRoadEngineerSettings();
            if (m_RoadMeasurementToolSystem?.activeTool is not NetToolSystem netTool
                || netTool.actualMode == NetToolSystem.Mode.Replace
                || (netTool.GetPrefab() is not RoadPrefab && netTool.GetPrefab() is not PathwayPrefab))
            {
                if (m_RoadEngineerWasInRoadTool)
                {
                    m_RoadEngineerSettingsPinned = false;
                    SetRoadEngineerSettingsOpen(false);
                }
                m_RoadEngineerWasInRoadTool = false;
                m_RoadEngineerDismissed = false;
                UpdateIfChanged(m_RoadEngineerActive, false);
                UpdateIfChanged(m_RoadSelectedSlopeLimit, -1f);
                UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                m_RoadEngineerNextRead = 0f;
                return;
            }

            m_RoadEngineerWasInRoadTool = true;
            bool visible = !m_RoadEngineerDismissed
                && (Mod.Settings?.RoadEngineerEnabled == true || m_RoadEngineerSettingsPinned);
            UpdateIfChanged(m_RoadEngineerActive, visible);
            if (!visible)
            {
                if (m_RoadEngineerSettingsOpen) SetRoadEngineerSettingsOpen(false);
                // The floating slope icon also needs verified course data when the
                // summary is closed. Do not read previews if neither consumer is active.
                if (Mod.Settings?.RoadLabelsHidden == true)
                {
                    UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                    m_RoadEngineerNextRead = 0f;
                    return;
                }
            }

            if (InputManager.instance.mouseOverUI) return;
            float now = UnityEngine.Time.unscaledTime;
            if (now < m_RoadEngineerNextRead) return;
            m_RoadEngineerNextRead = now + 0.1f;

            Entity selectedEntity = Entity.Null;
            float slopeLimit = float.NaN;
            if (m_RoadEngineerPrefabs != null && netTool.GetPrefab() is NetGeometryPrefab road
                && m_RoadEngineerPrefabs.TryGetEntity(road, out selectedEntity)
                && m_RoadEngineerPrefabs.TryGetComponentData<NetGeometryData>(road, out NetGeometryData geometry)
                && math.isfinite(geometry.m_MaxSlopeSteepness) && geometry.m_MaxSlopeSteepness > 0f)
            {
                slopeLimit = 100f * geometry.m_MaxSlopeSteepness;
            }
            UpdateIfChanged(m_RoadSelectedSlopeLimit, math.isfinite(slopeLimit) ? slopeLimit : -1f);

            int count = m_RoadEngineerQuery.CalculateEntityCount();
            if (count <= 0 || count > 256)
            {
                UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                return;
            }

            // The same read-only query and eligibility rules as vanilla.
            // Bound work and never report an unverified multi-chain preview.
            using NativeArray<CreationDefinition> definitions =
                m_RoadEngineerQuery.ToComponentDataArray<CreationDefinition>(Allocator.Temp);
            using NativeArray<NetCourse> courses =
                m_RoadEngineerQuery.ToComponentDataArray<NetCourse>(Allocator.Temp);
            using NativeList<NetCourse> eligible = new(courses.Length, Allocator.Temp);
            for (int i = 0; i < courses.Length; i++)
            {
                if (RoadEngineerCourseMeasurements.IsEligible(definitions[i], courses[i]))
                {
                    eligible.Add(courses[i]);
                    if (definitions[i].m_Prefab != selectedEntity) slopeLimit = float.NaN;
                }
            }

            if (!RoadEngineerCourseMeasurements.TryRead(eligible.AsArray(), out RoadEngineerCourseMeasurements result))
            {
                UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                return;
            }

            // Transmit raw values, not formatted or already-rounded tooltips.
            string snapshot = string.Join("|",
                result.TotalLength.ToString("R", CultureInfo.InvariantCulture),
                result.Distance.ToString("R", CultureInfo.InvariantCulture),
                result.Elevation.ToString("R", CultureInfo.InvariantCulture),
                result.Relief.ToString("R", CultureInfo.InvariantCulture),
                result.Slope.ToString("R", CultureInfo.InvariantCulture),
                ReadGroundOffset(result.End).ToString("R", CultureInfo.InvariantCulture),
                result.Bearing.ToString("R", CultureInfo.InvariantCulture),
                result.MaxCourseGrade.ToString("R", CultureInfo.InvariantCulture),
                slopeLimit.ToString("R", CultureInfo.InvariantCulture),
                result.TurnAngle.ToString("R", CultureInfo.InvariantCulture),
                result.MinSampledRadius.ToString("R", CultureInfo.InvariantCulture),
                ReadNativeSlopeStatus(selectedEntity, slopeLimit).ToString(CultureInfo.InvariantCulture));
            UpdateIfChanged(m_RoadEngineerCourse, snapshot);
        }

        // Match the three slope comparisons in vanilla ValidateEdge for ordinary,
        // essential, unowned temporary edges of the selected network prefab.
        // Read only; do not use or change the game's error suppression flags.
        // 0 unknown, 1 green, 2 yellow, 3 red.
        private int ReadNativeSlopeStatus(Entity selectedPrefab, float slopeLimitPercent)
        {
            if (selectedPrefab == Entity.Null || !math.isfinite(slopeLimitPercent)
                || slopeLimitPercent <= 0f) return 0;

            int count = m_RoadEngineerSlopeEdgeQuery.CalculateEntityCount();
            if (count <= 0 || count > 256) return 0;

            if (!EntityManager.HasComponent<NetGeometryData>(selectedPrefab)) return 0;
            float limit = EntityManager.GetComponentData<NetGeometryData>(selectedPrefab).m_MaxSlopeSteepness;
            if (!math.isfinite(limit) || limit <= 0f) return 0;

            using NativeArray<Entity> edges = m_RoadEngineerSlopeEdgeQuery.ToEntityArray(Allocator.Temp);
            bool found = false;
            bool uncertain = false;
            bool yellow = false;
            for (int i = 0; i < edges.Length; i++)
            {
                Entity entity = edges[i];
                Temp temp = EntityManager.GetComponentData<Temp>(entity);
                const TempFlags kExcluded = TempFlags.Delete | TempFlags.Select | TempFlags.Duplicate;
                if ((temp.m_Flags & kExcluded) != 0) continue;
                if (EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab != selectedPrefab) continue;
                if ((temp.m_Flags & TempFlags.Essential) == 0) continue;

                // Owned/optional edges can be subject to lot exemptions or
                // optional cancellation. Do not assert a vanilla rejection.
                if ((temp.m_Flags & TempFlags.Optional) != 0
                    || (EntityManager.HasComponent<Game.Common.Owner>(entity)
                        && EntityManager.GetComponentData<Game.Common.Owner>(entity).m_Owner != Entity.Null))
                {
                    uncertain = true;
                    continue;
                }

                Game.Net.EdgeGeometry edgeGeometry = EntityManager.GetComponentData<Game.Net.EdgeGeometry>(entity);
                Bezier4x3 curve = EntityManager.GetComponentData<Game.Net.Curve>(entity).m_Bezier;
                Bezier4x3 start = MathUtils.Lerp(edgeGeometry.m_Start.m_Left, edgeGeometry.m_Start.m_Right, 0.5f);
                Bezier4x3 end = MathUtils.Lerp(edgeGeometry.m_End.m_Left, edgeGeometry.m_End.m_Right, 0.5f);
                float startGrade = ReadCurveGrade(start);
                float endGrade = ReadCurveGrade(end);
                float edgeGrade = ReadCurveGrade(curve);
                if (!math.isfinite(startGrade) || !math.isfinite(endGrade) || !math.isfinite(edgeGrade))
                {
                    uncertain = true;
                    continue;
                }

                found = true;
                // Same ratio, denominator and tolerances as ValidateEdge.
                if (startGrade >= limit * 2f || endGrade >= limit * 2f
                    || edgeGrade >= limit + 0.0005f) return 3;

                if (math.max(edgeGrade, math.max(startGrade, endGrade)) >= 0.15f) yellow = true;
            }
            return !found || uncertain ? 0 : yellow ? 2 : 1;
        }

        private static float ReadCurveGrade(Bezier4x3 curve)
        {
            float length = MathUtils.Length(curve.xz);
            return math.isfinite(length) && length >= 0f && math.isfinite(curve.a.y) && math.isfinite(curve.d.y)
                ? math.abs(curve.d.y - curve.a.y) / math.max(0.1f, length)
                : float.NaN;
        }

        // Read the cached native terrain height on the main thread. No GPU
        // readback, new job, or terrain update is requested. Skip unavailable
        // data and out-of-range points rather than report a misleading depth.
        private float ReadGroundOffset(float3 endpoint)
        {
            if (m_RoadEngineerTerrain == null) return float.NaN;
            TerrainHeightData heightData = m_RoadEngineerTerrain.GetHeightData();
            int3 resolution = heightData.resolution;
            if (!heightData.isCreated || resolution.y != 65536
                || resolution.x < 2 || resolution.z < 2
                || (long)resolution.x * resolution.z != heightData.heights.Length
                || !math.all(math.isfinite(heightData.scale)) || heightData.scale.y <= 0f)
            {
                return float.NaN;
            }

            float2 sample = TerrainUtils.ToHeightmapSpace(ref heightData, endpoint).xz;
            if (!math.all(math.isfinite(sample))
                || math.any(sample < 0f)
                || math.any(sample >= new float2(resolution.x - 1, resolution.z - 1)))
            {
                return float.NaN;
            }

            float ground = TerrainUtils.SampleHeight(ref heightData, endpoint);
            return math.isfinite(ground) ? endpoint.y - ground : float.NaN;
        }
    }
}
