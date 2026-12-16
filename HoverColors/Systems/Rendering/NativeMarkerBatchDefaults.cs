// <copyright file="NativeMarkerBatchDefaults.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================
using System.Collections.Generic;
using Colossal.IO.AssetDatabase;
using Colossal.Rendering;
using Game.Prefabs;
using Game.Rendering;
using Unity.Jobs;
using UnityEngine;

namespace HoverColors.Systems
{
    internal sealed class NativeMarkerBatchDefaults
    {
        internal const float kStrongestAlphaMultiplier = 1.9921875f;

        private static readonly Colossal.Hash128 s_OneWayVehicle = Colossal.Hash128.Parse("9aed088a95f5dc15c9d1cca97ef042ca");
        private static readonly Colossal.Hash128 s_TwoWayVehicle = Colossal.Hash128.Parse("00802f839129f8356927165a502ea49a");
        private static readonly Colossal.Hash128 s_Pedestrian = Colossal.Hash128.Parse("d2a036bbfe47d7c55b624b66d7689857");

        private readonly BatchManagerSystem m_Manager;
        private readonly int m_ColorId = Shader.PropertyToID("_BaseColor");
        private readonly HashSet<CustomBatch> m_Touched = new HashSet<CustomBatch>();
        private readonly HashSet<CustomBatch> m_CurrentTargets = new HashSet<CustomBatch>();
        private readonly HashSet<int> m_ChangedGroups = new HashSet<int>();
        private readonly Dictionary<string, Color> m_Colors = new Dictionary<string, Color>();

        internal NativeMarkerBatchDefaults(BatchManagerSystem manager)
        {
            m_Manager = manager;
        }

        internal void Apply(float multiplier, float rgbMultiplier = 1f)
        {
            UpdateDefaults(multiplier, rgbMultiplier, restore: false);
        }

        internal void Restore()
        {
            if (m_Touched.Count == 0) return;
            UpdateDefaults(1f, 1f, restore: true);
            m_Touched.Clear();
        }

        private void UpdateDefaults(float multiplier, float rgbMultiplier, bool restore)
        {
            NativeBatchGroups<CullingData, GroupData, BatchData, InstanceData> groups = m_Manager.GetNativeBatchGroups(false, out JobHandle dependency);
            dependency.Complete();
            ManagedBatches<OptionalProperties> managed = m_Manager.GetManagedBatches();
            m_ChangedGroups.Clear();
            m_CurrentTargets.Clear();
            for (int group = 0; group < groups.GetGroupCount(); ++group)
            {
                if (!groups.IsValidGroup(group)) continue;
                GroupData data = groups.GetGroupData(group);
                if (!restore && data.m_Layer != MeshLayer.Marker) continue;
                for (int batch = 0; batch < groups.GetBatchCount(group); ++batch)
                {
                    int index = groups.GetManagedBatchIndex(group, batch);
                    if (index < 0 || !(managed.GetBatch(index) is CustomBatch custom)) continue;
                    if (restore ? !m_Touched.Contains(custom) : !IsTarget(custom, data)) continue;
                    SurfaceAsset surface = custom.sourceSurface;
                    if (surface == null) continue;
                    m_Colors.Clear();
                    foreach (KeyValuePair<string, Color> pair in surface.colors) m_Colors.Add(pair.Key, pair.Value);
                    if (!m_Colors.TryGetValue("_BaseColor", out Color original)) continue;
                    MaterialPropertyBlock? props = custom.customProps;
                    bool customColor = props != null && props.HasProperty(m_ColorId);
                    Color previous = customColor ? props!.GetColor(m_ColorId) : original;
                    Color adjusted = previous;
                    if (rgbMultiplier != 1f)
                    {
                        // SetDefaults converts serialized colors to linear in a linear project.
                        // Scale in GPU color space, then encode back for that conversion.
                        // Do not clamp HDR components: that would change channel ratios.
                        bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
                        Color gpuColor = linear ? previous.linear : previous;
                        gpuColor.r *= rgbMultiplier;
                        gpuColor.g *= rgbMultiplier;
                        gpuColor.b *= rgbMultiplier;
                        adjusted = linear ? gpuColor.gamma : gpuColor;
                    }
                    adjusted.a = previous.a * multiplier;
                    m_Colors["_BaseColor"] = adjusted;
                    BatchFlags flags = custom.sourceFlags;
                    if (!m_Manager.IsMotionVectorsEnabled()) flags &= ~BatchFlags.MotionVectors;
                    if (!m_Manager.IsLodFadeEnabled()) flags &= ~BatchFlags.LodFade;
                    NativeBatchProperties properties = managed.GetBatchProperties(custom.material.shader,
                        new OptionalProperties(flags, custom.sourceType));
                    // Track before writing so an exception still triggers restoration.
                    if (!restore)
                    {
                        m_Touched.Add(custom);
                        m_CurrentTargets.Add(custom);
                    }
                    try
                    {
                        // Preserve every existing property; restore even the temporary override.
                        if (customColor) props!.SetColor(m_ColorId, adjusted);
                        managed.SetDefaults(ManagedBatchSystem.GetTemplate(surface), surface.floats,
                            surface.ints, surface.vectors, m_Colors, props, properties,
                            groups.GetBatchDefaultsAccessor(group, batch));
                    }
                    finally { if (customColor) props!.SetColor(m_ColorId, previous); }
                    m_ChangedGroups.Add(group);
                }
            }
            // Keep only live targets after a successful refresh. Disposed batches can be replaced as the city grows.
            if (!restore) m_Touched.IntersectWith(m_CurrentTargets);
            if (m_ChangedGroups.Count == 0) return;

            // A merged child can have no active instances. Its parent must rebuild too.
            for (int group = 0; group < groups.GetGroupCount(); ++group)
            {
                if (!groups.IsValidGroup(group)) continue;
                for (int merge = 0; merge < groups.GetMergedGroupCount(group); ++merge)
                {
                    if (!m_ChangedGroups.Contains(groups.GetMergedGroupIndex(group, merge))) continue;
                    for (int batch = 0; batch < groups.GetBatchCount(group); ++batch)
                        groups.GetBatchDefaultsAccessor(group, batch);
                    break;
                }
            }
        }

        internal static bool IsTarget(CustomBatch batch, GroupData group)
        {
            if (group.m_Layer != MeshLayer.Marker || batch.sourceSurface == null) return false;
            Colossal.Hash128 id = batch.sourceSurface.id.guid;
            return id.Equals(s_OneWayVehicle) || id.Equals(s_TwoWayVehicle) || id.Equals(s_Pedestrian);
        }
    }
}
