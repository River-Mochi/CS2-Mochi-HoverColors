// <copyright file="NativeMarkerIntensityExperiment.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================
using System;
using System.Collections.Generic;
using Colossal.Rendering;
using Game;
using Game.Prefabs;
using Game.Rendering;
using UnityEngine;
using UnityEngine.Scripting;

namespace HoverColors.Systems
{
    // Temporary launch-argument experiment. Never changes shared materials or visibility.
    [Preserve]
    public partial class NativeMarkerIntensityExperiment : GameSystemBase
    {
        internal static bool Requested => Array.Exists(Environment.GetCommandLineArgs(),
            x => x == "--hovercolors-marker-intensity-ab");
        private readonly HashSet<CustomBatch> m_Touched = new HashSet<CustomBatch>();
        private BatchManagerSystem m_Manager = null!;
        private float m_Start = -1f;
        private float m_Next;
        private int m_Stage = -1;
        private bool m_Finished;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Manager = World.GetOrCreateSystemManaged<BatchManagerSystem>();
        }

        protected override void OnUpdate()
        {
            if (m_Finished || UnityEngine.Time.realtimeSinceStartup < m_Next) return;
            m_Next = UnityEngine.Time.realtimeSinceStartup + 2f;
            if (m_Start < 0f)
            {
                if (!World.GetOrCreateSystemManaged<Game.Tools.ToolSystem>().actionMode.IsGame() || !World.GetOrCreateSystemManaged<RenderingSystem>().markersVisible) return;
                m_Start = UnityEngine.Time.realtimeSinceStartup;
            }
            int stage = Math.Min(3, (int)((UnityEngine.Time.realtimeSinceStartup - m_Start) / 20f));
            try
            {
                int count = Apply(stage == 1 ? 1.9921875f : 1f, stage >= 2);
                if (stage != m_Stage)
                {
                    Mod.s_Log.Info($"[NativeMarkerAB] stage={stage}; multiplier={(stage == 1 ? 1.9921875f : 1f)}; batches={count}. Stages: 0=A, 1=B, 2=restored A, 3=finished.");
                    m_Stage = stage;
                }
                if (stage == 3) { m_Finished = true; Enabled = false; }
            }
            catch (Exception ex)
            {
                Mod.s_Log.Warn($"[NativeMarkerAB] Experiment stopped: {ex}");
                Restore();
                m_Finished = true;
                Enabled = false;
            }
        }

        public void Restore()
        {
            if (m_Manager == null || m_Touched.Count == 0) return;
            Apply(1f, true);
        }

        protected override void OnDestroy()
        {
            try { Restore(); }
            finally { base.OnDestroy(); }
        }

        private int Apply(float multiplier, bool restore)
        {
            var groups = m_Manager.GetNativeBatchGroups(false, out var dependency);
            dependency.Complete();
            var managed = m_Manager.GetManagedBatches();
            HashSet<int> changed = new HashSet<int>();
            int count = 0;
            for (int group = 0; group < groups.GetGroupCount(); ++group)
            {
                if (!groups.IsValidGroup(group)) continue;
                GroupData data = groups.GetGroupData(group);
                for (int batch = 0; batch < groups.GetBatchCount(group); ++batch)
                {
                    int index = groups.GetManagedBatchIndex(group, batch);
                    if (index < 0 || !(managed.GetBatch(index) is CustomBatch custom)) continue;
                    bool touched = m_Touched.Contains(custom);
                    if (restore ? !touched : !Target(custom, data)) continue;
                    var surface = custom.sourceSurface;
                    if (surface == null) continue;
                    var colors = new Dictionary<string, Color>();
                    foreach (var pair in surface.colors) colors.Add(pair.Key, pair.Value);
                    if (!colors.TryGetValue("_BaseColor", out Color original)) continue;
                    var props = custom.customProps;
                    int colorId = Shader.PropertyToID("_BaseColor");
                    bool customColor = props != null && props.HasProperty(colorId);
                    Color previous = customColor ? props!.GetColor(colorId) : original;
                    Color adjusted = previous;
                    adjusted.a *= multiplier;
                    colors["_BaseColor"] = adjusted;
                    BatchFlags flags = custom.sourceFlags;
                    if (!m_Manager.IsMotionVectorsEnabled()) flags &= ~BatchFlags.MotionVectors;
                    if (!m_Manager.IsLodFadeEnabled()) flags &= ~BatchFlags.LodFade;
                    var properties = managed.GetBatchProperties(custom.material.shader,
                        new OptionalProperties(flags, custom.sourceType));
                    // Track before writing so an exception still triggers restoration.
                    m_Touched.Add(custom);
                    try
                    {
                        // Preserve every existing property; restore even the temporary override.
                        if (customColor) props!.SetColor(colorId, adjusted);
                        managed.SetDefaults(ManagedBatchSystem.GetTemplate(surface), surface.floats,
                            surface.ints, surface.vectors, colors, props, properties,
                            groups.GetBatchDefaultsAccessor(group, batch));
                    }
                    finally { if (customColor) props!.SetColor(colorId, previous); }
                    changed.Add(group);
                    ++count;
                }
            }
            // A merged child can have no active instances. Its parent must rebuild too.
            for (int group = 0; group < groups.GetGroupCount(); ++group)
            {
                if (!groups.IsValidGroup(group)) continue;
                for (int merge = 0; merge < groups.GetMergedGroupCount(group); ++merge)
                {
                    if (!changed.Contains(groups.GetMergedGroupIndex(group, merge))) continue;
                    for (int batch = 0; batch < groups.GetBatchCount(group); ++batch)
                        groups.GetBatchDefaultsAccessor(group, batch);
                    break;
                }
            }
            // Vanilla BatchManagerSystem consumes the invalidations on its next update.
            // Retain object identities until the final restoration sweep; never retain indices.
            // Keep identities for retrying restoration until teardown.
            return count;
        }

        private static bool Target(CustomBatch batch, GroupData group)
        {
            if (group.m_Layer != MeshLayer.Marker || group.m_MeshType != MeshType.Lane || batch.sourceSurface == null) return false;
            string id = batch.sourceSurface.id.guid.ToString();
            return id == "9aed088a95f5dc15c9d1cca97ef042ca" ||
                id == "00802f839129f8356927165a502ea49a" ||
                id == "d2a036bbfe47d7c55b624b66d7689857";
        }
    }
}
