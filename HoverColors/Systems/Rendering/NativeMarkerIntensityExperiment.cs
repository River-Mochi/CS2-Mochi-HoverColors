// <copyright file="NativeMarkerIntensityExperiment.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================
using System;
using System.Reflection;
using UnityEngine.Rendering;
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
        private int m_ReadbackStage = -1;
        private static readonly FieldInfo? s_BufferField = typeof(ManagedBatches<OptionalProperties>).GetField("m_GpuBuffer", BindingFlags.Instance | BindingFlags.NonPublic);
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
            int stage = Math.Min(5, (int)((UnityEngine.Time.realtimeSinceStartup - m_Start) / 20f));
            try
            {
                if (stage != m_ReadbackStage && UnityEngine.Time.realtimeSinceStartup - m_Start - stage * 20f >= 6f)
                {
                    m_ReadbackStage = stage;
                    CaptureGpu(stage);
                }
                int count = Apply(stage == 1 ? 0.1f : stage == 3 ? 1.9921875f : 1f, stage >= 4, stage == 2);
                if (stage != m_Stage)
                {
                    Mod.s_Log.Info($"[NativeMarkerAB] stage={stage}; multiplier={(stage == 1 ? 0.1f : stage == 3 ? 1.9921875f : 1f)}; red={stage == 2}; batches={count}. Stages: 0=baseline, 1=alpha 0.1, 2=red RGB original alpha, 3=alpha 1.9921875, 4=restored, 5=finished.");
                    m_Stage = stage;
                }
                if (stage == 5) { m_Finished = true; Enabled = false; }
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

        private int Apply(float multiplier, bool restore, bool red = false)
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
                    if (red) { adjusted.r = 1f; adjusted.g = 0f; adjusted.b = 0f; }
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

        private void CaptureGpu(int stage)
        {
            // Read-only reflection is limited to locating the renderer's private buffer.
            // Addresses come from CURRENT native metadata, never a previous capture.
            var managed = m_Manager.GetManagedBatches();
            GraphicsBuffer? buffer = s_BufferField?.GetValue(managed) as GraphicsBuffer;
            if (buffer == null || !SystemInfo.supportsAsyncGPUReadback)
            {
                Mod.s_Log.Warn("[NativeMarkerAB] GPU readback unavailable; no GPU verification claimed.");
                return;
            }
            var groups = m_Manager.GetNativeBatchGroups(true, out var groupDependency);
            var instances = m_Manager.GetNativeBatchInstances(true, out var instanceDependency);
            groupDependency.Complete();
            instanceDependency.Complete();
            HashSet<string> sampled = new HashSet<string>();
            int colorId = Shader.PropertyToID("_BaseColor");
            for (int group = 0; group < groups.GetGroupCount() && sampled.Count < 3; ++group)
            {
                if (!groups.IsValidGroup(group)) continue;
                GroupData data = groups.GetGroupData(group);
                if (data.m_Layer != MeshLayer.Marker || data.m_MeshType != MeshType.Lane) continue;
                int instanceCount = instances.GetInstanceCount(group);
                for (int batch = 0; batch < groups.GetBatchCount(group); ++batch)
                {
                    var accessor = groups.GetBatchPropertyAccessor(group, batch);
                    uint size = 0;
                    uint address = 0;
                    bool found = false;
                    for (int property = 0; property < accessor.PropertyCount; ++property)
                    {
                        MetadataValue metadata = accessor.GetMetaData(property, ref size);
                        if (metadata.NameID == colorId) { address = metadata.Value; found = true; break; }
                    }
                    if (!found) continue;
                    for (int instance = 0; instance < instanceCount && sampled.Count < 3; ++instance)
                    {
                        int sourceGroup = instances.GetMergedInstanceGroupIndex(group, instance);
                        if (sourceGroup < 0) sourceGroup = group;
                        if (!groups.IsValidGroup(sourceGroup) || batch >= groups.GetBatchCount(sourceGroup)) continue;
                        int slot = groups.GetManagedBatchIndex(sourceGroup, batch);
                        if (slot < 0 || !(managed.GetBatch(slot) is CustomBatch source) || !Target(source, groups.GetGroupData(sourceGroup))) continue;
                        string id = source.sourceSurface.id.guid.ToString();
                        if (!sampled.Add(id)) continue;
                        bool perInstance = (address & 0x80000000u) != 0;
                        long offset = (address & 0x7fffffffu) + (perInstance ? instance * 16L : 0L);
                        if (offset + 16 > (long)buffer.count * buffer.stride || offset > int.MaxValue)
                        {
                            Mod.s_Log.Warn("[NativeMarkerAB] Readback outside current buffer; skipped.");
                            continue;
                        }
                        string label = $"stage={stage}; surface={id}; group={group}; sourceGroup={sourceGroup}; instance={instance}; perInstance={perInstance}";
                        AsyncGPUReadback.Request(buffer, 16, (int)offset, request =>
                        {
                            if (request.hasError) { Mod.s_Log.Warn($"[NativeMarkerAB GPU] {label}; readback failed"); return; }
                            var values = request.GetData<float>();
                            Mod.s_Log.Info($"[NativeMarkerAB GPU] {label}; actualLinearRGBA=({values[0]:R},{values[1]:R},{values[2]:R},{values[3]:R})");
                        });
                    }
                }
            }
            Mod.s_Log.Info($"[NativeMarkerAB GPU] stage={stage}; sampledSurfaces={sampled.Count}/3. Readbacks describe the submitted allocation, not a later frame.");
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
