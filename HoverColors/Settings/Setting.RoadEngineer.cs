// <copyright file="Setting.RoadEngineer.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors
{
    using System.Globalization;
    using System.Collections.Generic;
    using CS2Shared.RiverMochi;
    using Game.Prefabs;
    using Unity.Collections;
    using Unity.Entities;
    using Game.Settings;
    using Unity.Mathematics;
    using Game.UI;

    public partial class HoverColorsSettings
    {
        // Development diagnostic: one read-only loaded-prefab scan per click.
        [SettingsUIButton]
        [SettingsUISection(Actions, kPanel)]
        public bool DumpNetworkSlopeLimits
        {
            set
            {
                if (!value) return;
                World? world = World.DefaultGameObjectInjectionWorld;
                if (world == null || !world.IsCreated)
                {
                    LogUtils.Info("[Road Engineer] Slope limits: game world unavailable.");
                    return;
                }
                PrefabSystem? prefabs = world.GetExistingSystemManaged<PrefabSystem>();
                if (prefabs == null)
                {
                    LogUtils.Info("[Road Engineer] Slope limits: prefab system unavailable.");
                    return;
                }
                EntityManager manager = world.EntityManager;
                using EntityQuery query = manager.CreateEntityQuery(
                    ComponentType.ReadOnly<PrefabData>(), ComponentType.ReadOnly<NetGeometryData>());
                using NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp);
                List<string> rows = new();
                for (int i = 0; i < entities.Length; i++)
                {
                    Entity entity = entities[i];
                    if (!prefabs.TryGetPrefab<NetGeometryPrefab>(entity, out NetGeometryPrefab prefab)) continue;
                    string category;
                    if (prefab is RoadPrefab road)
                        category = road.m_HighwayRules ? "Highway" : "Road";
                    else if (prefab is TrackPrefab) category = "Track";
                    else if (prefab is PathwayPrefab) category = "Path";
                    else continue;
                    NetGeometryData geometry = manager.GetComponentData<NetGeometryData>(entity);
                    rows.Add(category + " | " + prefab.name + " | runtime="
                        + (geometry.m_MaxSlopeSteepness * 100f).ToString("0.###", CultureInfo.InvariantCulture)
                        + "% | asset=" + (prefab.m_MaxSlopeSteepness * 100f).ToString("0.###", CultureInfo.InvariantCulture) + "%");
                }
                rows.Sort(System.StringComparer.Ordinal);
                LogUtils.Info("[Road Engineer] Loaded network slope limits: " + rows.Count);
                foreach (string row in rows) LogUtils.Info("[Road Engineer] " + row);
                LogUtils.Info("[Road Engineer] End slope limit scan.");
            }
        }

        internal const float kDefaultRoadBadgeR = 8f / 255f;
        internal const float kDefaultRoadBadgeG = 41f / 255f;
        internal const float kDefaultRoadBadgeB = 2f / 255f;

        [SettingsUIHidden]
        public float RoadBadgeR { get; set; } = kDefaultRoadBadgeR;
        [SettingsUIHidden]
        public float RoadBadgeG { get; set; } = kDefaultRoadBadgeG;
        [SettingsUIHidden]
        public float RoadBadgeB { get; set; } = kDefaultRoadBadgeB;
        [SettingsUIHidden]
        public float RoadBadgeA { get; set; } = 1f;
        [SettingsUIHidden]
        public bool RoadBadgeNativeBackground { get; set; }
        [SettingsUIHidden]
        public bool RoadBadgeCustomText { get; set; } = true;
        [SettingsUIHidden]
        public float RoadBadgeTextR { get; set; } = 1f;
        [SettingsUIHidden]
        public float RoadBadgeTextG { get; set; } = 235f / 255f;
        [SettingsUIHidden]
        public float RoadBadgeTextB { get; set; } = 128f / 255f;
        [SettingsUIHidden]
        public bool RoadEngineerUseUnits { get; set; }
        [SettingsUIHidden]
        public int RoadDistanceDecimals { get; set; } = 2;
        [SettingsUIHidden]
        public int RoadAngleDecimals { get; set; } = 2;
        [SettingsUIHidden]
        public bool RoadPreciseFloatingLabels { get; set; }
        [SettingsUIHidden]
        public int RoadLabelFontPercent { get; set; } = 100;

        [SettingsUIHidden]
        public bool RoadLabelBold { get; set; }
        [SettingsUIHidden]
        public bool RoadQuadrantBearing { get; set; }
        [SettingsUIHidden]
        public bool RoadLabelsHidden { get; set; }
        [SettingsUIHidden]
        public string RoadCustomPreset { get; set; } = string.Empty;
        [SettingsUIHidden]
        public string RoadLastBuiltinPreset { get; set; } = string.Empty;
        [SettingsUIHidden]
        public string RoadAutomaticPresetBackup { get; set; } = string.Empty;

        internal string CaptureRoadLabelPreset()
        {
            return string.Join("|", new[]
            {
                RoadBadgeR.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeG.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeB.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeA.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeNativeBackground ? "1" : "0",
                RoadBadgeCustomText ? "1" : "0",
                RoadBadgeTextR.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeTextG.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeTextB.ToString("R", CultureInfo.InvariantCulture),
                RoadEngineerUseUnits ? "1" : "0",
                RoadDistanceDecimals.ToString(CultureInfo.InvariantCulture),
                RoadAngleDecimals.ToString(CultureInfo.InvariantCulture),
                RoadPreciseFloatingLabels ? "1" : "0",
                RoadLabelFontPercent.ToString(CultureInfo.InvariantCulture),
                RoadLabelBold ? "1" : "0",
            });
        }

        internal bool RestoreRoadLabelPreset(string snapshot)
        {
            if (string.IsNullOrEmpty(snapshot)) return false;
            string[] parts = snapshot.Split('|');
            if (parts.Length != 15) return false;
            float[] values = new float[15];
            for (int i = 0; i < values.Length; i++)
            {
                if (!float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i])
                    || !math.isfinite(values[i])) return false;
            }
            RoadBadgeR = math.saturate(values[0]);
            RoadBadgeG = math.saturate(values[1]);
            RoadBadgeB = math.saturate(values[2]);
            RoadBadgeA = math.saturate(values[3]);
            RoadBadgeNativeBackground = values[4] == 1f;
            RoadBadgeCustomText = values[5] == 1f;
            RoadBadgeTextR = math.saturate(values[6]);
            RoadBadgeTextG = math.saturate(values[7]);
            RoadBadgeTextB = math.saturate(values[8]);
            RoadEngineerUseUnits = values[9] == 1f;
            RoadDistanceDecimals = (int)math.clamp(values[10], 0f, 2f);
            RoadAngleDecimals = (int)math.clamp(values[11], 0f, 2f);
            RoadPreciseFloatingLabels = values[12] == 1f;
            RoadLabelFontPercent = NormalizeRoadLabelFontPercent((int)math.clamp(values[13], 100f, 120f));
            RoadLabelBold = values[14] == 1f;
            return true;
        }

        internal static int NormalizeRoadLabelFontPercent(int value)
        {
            return value >= 120 ? 120 : value >= 110 ? 110 : 100;
        }

        [SettingsUISection(Actions, kPanel)]
        public bool RoadEngineerEnabled { get; set; } = true;

        [SettingsUISection(Actions, kPanel)]
        public bool RoadEngineerMatchHC { get; set; }

        [SettingsUISection(Actions, kPanel)]
        [SettingsUISlider(min = 60, max = 100, step = 5, scalarMultiplier = 1, unit = Unit.kPercentage)]
        public int RoadEngineerPanelOpacity { get; set; } = 100;

        [SettingsUIHidden]
        public bool RoadEngineerPositionSet { get; set; }

        [SettingsUIHidden]
        public int RoadEngineerOffsetX { get; set; }

        [SettingsUIHidden]
        public int RoadEngineerOffsetY { get; set; }

        internal void ResetRoadEngineerAppearance()
        {
            RoadBadgeR = kDefaultRoadBadgeR;
            RoadBadgeG = kDefaultRoadBadgeG;
            RoadBadgeB = kDefaultRoadBadgeB;
            RoadBadgeA = 1f;
            RoadBadgeNativeBackground = false;
            RoadBadgeCustomText = true;
            RoadBadgeTextR = 1f;
            RoadBadgeTextG = 235f / 255f;
            RoadBadgeTextB = 128f / 255f;
            RoadEngineerUseUnits = false;
            RoadDistanceDecimals = RoadAngleDecimals = 2;
            RoadPreciseFloatingLabels = false;
            RoadLabelFontPercent = 100;
            RoadLabelBold = false;
            RoadQuadrantBearing = false;
            RoadLabelsHidden = false;
            RoadCustomPreset = string.Empty;
            RoadLastBuiltinPreset = string.Empty;
            RoadAutomaticPresetBackup = string.Empty;
            RoadEngineerEnabled = true;
            RoadEngineerMatchHC = false;
            RoadEngineerPanelOpacity = 100;
            RoadEngineerPositionSet = false;
            RoadEngineerOffsetX = 0;
            RoadEngineerOffsetY = 0;
        }
    }
}
