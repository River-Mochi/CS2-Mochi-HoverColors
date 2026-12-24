// <copyright file="NativeMarkerIntensityExperiment.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

#if DEBUG
// <copyright file="NativeMarkerIntensityExperiment.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================
using System;
using System.Collections.Generic;
using System.Reflection;
using Colossal.Rendering;
using Colossal.Serialization.Entities;
using Game;
using Game.Prefabs;
using Game.Rendering;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace HoverColors.Systems
{
    // Temporary launch-argument experiment. Never changes shared materials or visibility.
    [Preserve]
    public partial class NativeMarkerIntensityExperiment : GameSystemBase
    {
        internal static bool Requested => Array.Exists(Environment.GetCommandLineArgs(),
            x => x == "--hovercolors-marker-intensity-ab");
        private const float kStageDuration = 20f;
        private const int kStageCount = 7;
        private NativeMarkerBatchDefaults m_Defaults = null!;
        private BatchManagerSystem m_Manager = null!;
        private RenderingSystem m_Rendering = null!;
        private CameraUpdateSystem m_Cameras = null!;
        private ToolSystem m_Tools = null!;
        private UndergroundViewSystem m_View = null!;
        private Camera? m_Camera;
        private Vector3 m_CameraPosition;
        private Quaternion m_CameraRotation;
        private float m_CameraFieldOfView;
        private ToolBaseSystem? m_Tool;
        private bool m_Underground;
        private bool m_Tunnels;
        private bool m_SawMarkersHidden;
        private float m_Start = -1f;
        private float m_NextApply;
        private float m_NextReadyCheck;
        private int m_Stage = -1;
        private int m_LastStageSample;
        private int m_ReadyAttempts;
        private readonly HashSet<int> m_SampledTextures = new();
        private static readonly FieldInfo? s_BufferField = typeof(ManagedBatches<OptionalProperties>).GetField("m_GpuBuffer", BindingFlags.Instance | BindingFlags.NonPublic);
        private bool m_Finished;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Manager = World.GetOrCreateSystemManaged<BatchManagerSystem>();
            m_Defaults = new NativeMarkerBatchDefaults(m_Manager);
            m_Rendering = World.GetOrCreateSystemManaged<RenderingSystem>();
            m_Cameras = World.GetOrCreateSystemManaged<CameraUpdateSystem>();
            m_Tools = World.GetOrCreateSystemManaged<ToolSystem>();
            m_View = World.GetOrCreateSystemManaged<UndergroundViewSystem>();
        }

        protected override void OnUpdate()
        {
            if (m_Finished) return;
            float now = UnityEngine.Time.realtimeSinceStartup;
            try
            {
                if (m_Start < 0f)
                {
                    if (!TryStart(now)) return;
                }
                else if (!ViewMatchesStart())
                {
                    Stop("Comparison invalidated by a camera, tool, or visibility change. Restart to repeat.");
                    return;
                }

                float elapsed = now - m_Start;
                int stage = (int)(elapsed / kStageDuration);
                if (stage >= kStageCount)
                {
                    Stop($"Comparison finished at elapsed={elapsed:F2}s.");
                    return;
                }

                float alpha = stage == 1 ? NativeMarkerBatchDefaults.kStrongestAlphaMultiplier : 1f;
                float rgb = stage == 3 ? 2f : stage == 5 ? 4f : 1f;
                bool boosted = alpha != 1f || rgb != 1f;
                if (stage != m_Stage)
                {
                    m_Stage = stage;
                    m_LastStageSample = 0;
                    if (!boosted) Restore();
                    CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB] stage={stage}; elapsed={elapsed:F2}s; frame={UnityEngine.Time.frameCount}; alphaMultiplier={alpha}; rgbMultiplier={rgb}.");
                    m_NextApply = now;
                }

                float stageElapsed = elapsed - stage * kStageDuration;
                int sample = stageElapsed >= 16f ? 2 : stageElapsed >= 6f ? 1 : 0;
                if (sample > m_LastStageSample)
                {
                    m_LastStageSample = sample;
                    // Read the previous upload before refreshing the defaults again.
                    CaptureGpu(stage, sample == 1 ? "early" : "late", elapsed, sample == 1);
                }

                if (boosted && now >= m_NextApply)
                {
                    m_Defaults.Apply(alpha, rgb);
                    m_NextApply = now + 2f;
                }
            }
            catch (Exception ex)
            {
                CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkerAB] Experiment stopped: {ex}");
                Stop("Comparison ended after an error. Restart to repeat.");
            }
        }

        private bool TryStart(float now)
        {
            if (!m_Tools.actionMode.IsGame()) return false;
            if (!m_Rendering.markersVisible)
            {
                m_SawMarkersHidden = true;
                m_ReadyAttempts = 0;
                m_NextReadyCheck = 0f;
                return false;
            }

            Camera camera = m_Cameras.activeCamera;
            if (!m_SawMarkersHidden || camera == null || !m_View.markersOn || now < m_NextReadyCheck) return false;
            if (CaptureGpu(-1, "ready", 0f, true) == 0)
            {
                m_NextReadyCheck = now + 10f;
                if (++m_ReadyAttempts >= 12)
                    Stop("Readiness timed out waiting for sampleable marker instances. Restart to repeat.");
                return false;
            }

            m_Camera = camera;
            m_CameraPosition = camera.transform.position;
            m_CameraRotation = camera.transform.rotation;
            m_CameraFieldOfView = camera.fieldOfView;
            m_Tool = m_Tools.activeTool;
            m_Underground = m_View.undergroundOn;
            m_Tunnels = m_View.tunnelsOn;
            m_Start = now;
            CS2Shared.RiverMochi.LogUtils.Info("[NativeMarkerAB] Starting 140-second fixed-camera comparison. Keep the camera, tool and visibility fixed. Stages 0=baseline, 1=high alpha, 2=baseline, 3=RGB x2, 4=baseline, 5=RGB x4, 6=restored.");
            return true;
        }

        private bool ViewMatchesStart()
        {
            Camera? camera = m_Camera;
            return camera != null && camera == m_Cameras.activeCamera &&
                m_Tools.actionMode.IsGame() && m_Tool == m_Tools.activeTool &&
                m_Rendering.markersVisible && m_View.markersOn &&
                m_Underground == m_View.undergroundOn && m_Tunnels == m_View.tunnelsOn &&
                (camera.transform.position - m_CameraPosition).sqrMagnitude <= 0.01f &&
                Quaternion.Angle(camera.transform.rotation, m_CameraRotation) <= 0.1f &&
                Math.Abs(camera.fieldOfView - m_CameraFieldOfView) <= 0.1f;
        }

        private void Stop(string reason)
        {
            m_Finished = true;
            Enabled = false;
            try { Restore(); }
            catch (Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkerAB] Restoration failed; will retry at teardown: {ex}"); }
            CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB] {reason}");
        }

        public void Restore() => m_Defaults?.Restore();

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            if (m_Start >= 0f && !m_Finished) Stop("Comparison invalidated by a city load. Restart to repeat.");
            m_SawMarkersHidden = false;
            base.OnGamePreload(purpose, mode);
        }

        protected override void OnDestroy()
        {
            try { Restore(); }
            finally { base.OnDestroy(); }
        }

        private int CaptureGpu(int stage, string sample, float elapsed, bool captureRenderState)
        {
            // Read-only reflection is limited to locating the renderer's private buffer.
            // Addresses come from CURRENT native metadata, never a previous capture.
            ManagedBatches<OptionalProperties> managed = m_Manager.GetManagedBatches();
            string capture = $"stage={stage}; sample={sample}; elapsed={elapsed:F2}s; frame={UnityEngine.Time.frameCount}";
            GraphicsBuffer? buffer = s_BufferField?.GetValue(managed) as GraphicsBuffer;
            if (buffer == null || !SystemInfo.supportsAsyncGPUReadback)
            {
                CS2Shared.RiverMochi.LogUtils.Warn("[NativeMarkerAB] GPU readback unavailable; no GPU verification claimed.");
                return 0;
            }
            NativeBatchGroups<CullingData, GroupData, BatchData, InstanceData> groups = m_Manager.GetNativeBatchGroups(true, out JobHandle groupDependency);
            NativeBatchInstances<CullingData, GroupData, BatchData, InstanceData> instances = m_Manager.GetNativeBatchInstances(true, out JobHandle instanceDependency);
            groupDependency.Complete();
            instanceDependency.Complete();
            HashSet<string> sampled = new();
            int markerGroups = 0, activeInstances = 0, missingColor = 0, unmatchedInstances = 0, targetBatches = 0;
            int colorId = Shader.PropertyToID("_BaseColor");
            for (int group = 0; group < groups.GetGroupCount() && sampled.Count < 3; ++group)
            {
                if (!groups.IsValidGroup(group)) continue;
                GroupData data = groups.GetGroupData(group);
                if (data.m_Layer != MeshLayer.Marker) continue;
                ++markerGroups;
                int instanceCount = instances.GetInstanceCount(group);
                activeInstances += instanceCount;
                for (int batch = 0; batch < groups.GetBatchCount(group); ++batch)
                {
                    NativeBatchPropertyAccessor accessor = groups.GetBatchPropertyAccessor(group, batch);
                    int managedIndex = groups.GetManagedBatchIndex(group, batch);
                    if (managedIndex >= 0 && managed.GetBatch(managedIndex) is CustomBatch candidate && NativeMarkerBatchDefaults.IsTarget(candidate, data))
                    {
                        ++targetBatches;
                        CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB Scan] {capture}; surface={candidate.sourceSurface.id.guid}; group={group}; type={data.m_MeshType}; instances={instanceCount}; properties={accessor.PropertyCount}; mergedChildren={groups.GetMergedGroupCount(group)}");
                    }
                    if (instanceCount == 0) continue;
                    uint size = 0;
                    uint address = 0;
                    bool found = false;
                    for (int property = 0; property < accessor.PropertyCount; ++property)
                    {
                        MetadataValue metadata = accessor.GetMetaData(property, ref size);
                        if (metadata.NameID == colorId) { address = metadata.Value; found = true; break; }
                    }
                    if (!found) { ++missingColor; continue; }
                    for (int instance = 0; instance < instanceCount && sampled.Count < 3; ++instance)
                    {
                        int sourceGroup = instances.GetMergedInstanceGroupIndex(group, instance);
                        if (sourceGroup < 0) sourceGroup = group;
                        if (!groups.IsValidGroup(sourceGroup) || batch >= groups.GetBatchCount(sourceGroup)) continue;
                        int slot = groups.GetManagedBatchIndex(sourceGroup, batch);
                        if (slot < 0 || !(managed.GetBatch(slot) is CustomBatch source) || !NativeMarkerBatchDefaults.IsTarget(source, groups.GetGroupData(sourceGroup))) { ++unmatchedInstances; continue; }
                        string id = source.sourceSurface.id.guid.ToString();
                        if (sampled.Contains(id)) continue;
                        bool perInstance = (address & 0x80000000u) != 0;
                        long offset = (address & 0x7fffffffu) + (perInstance ? instance * 16L : 0L);
                        if (offset + 16 > (long)buffer.count * buffer.stride || offset > int.MaxValue)
                        {
                            CS2Shared.RiverMochi.LogUtils.Warn("[NativeMarkerAB] Readback outside current buffer; skipped.");
                            continue;
                        }
                        Entity entity = instances.GetInstanceData(group, instance).m_Entity;
                        string label = $"{capture}; surface={id}; type={data.m_MeshType}; group={group}; sourceGroup={sourceGroup}; instance={instance}; entity={entity.Index}:{entity.Version}; perInstance={perInstance}";
                        AsyncGPUReadback.Request(buffer, 16, (int)offset, request =>
                        {
                            if (request.hasError) { CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkerAB GPU] {label}; readback failed"); return; }
                            NativeArray<float> values = request.GetData<float>();
                            CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB GPU] {label}; actualLinearRGBA=({values[0]:R},{values[1]:R},{values[2]:R},{values[3]:R})");
                        });
                        sampled.Add(id);
                        if (captureRenderState) CaptureRenderState(stage, id, source);
                    }
                }
            }
            CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB GPU] {capture}; submittedSurfaces={sampled.Count}/3; targetBatches={targetBatches}; markerGroups={markerGroups}; activeInstances={activeInstances}; batchesWithoutBaseColor={missingColor}; unmatchedInstances={unmatchedInstances}. Submitted requests are not completed readbacks or proof of visible pixels.");
            return sampled.Count;
        }

        private void CaptureRenderState(int stage, string surface, CustomBatch batch)
        {
            Material material = batch.material;
            UndergroundViewSystem view = World.GetOrCreateSystemManaged<UndergroundViewSystem>();
            string label = $"stage={stage}; surface={surface}; material={material.name}#{material.GetInstanceID()}";
            CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB Path] {label}; shader={material.shader.name}; queue={material.renderQueue}; underground={view.undergroundOn}; tunnels={view.tunnelsOn}; markers={view.markersOn}; keywords={string.Join(",", material.shaderKeywords)}");
            foreach (string property in new[] { "_SurfaceType", "_BlendMode", "_SrcBlend", "_DstBlend", "_AlphaSrcBlend", "_AlphaDstBlend", "_ZWrite", "_ZTestDepthEqualForOpaque", "_AlphaCutoffEnable", "_AlphaCutoff" })
                if (material.HasProperty(property))
                    CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB Path] {label}; {property}={material.GetFloat(property):R}");
            for (int pass = 0; pass < material.passCount; ++pass)
            {
                string name = material.GetPassName(pass);
                CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB Path] {label}; pass={name}; enabled={material.GetShaderPassEnabled(name)}");
            }
            // Record atlas coordinates without changing any existing custom properties.
            PropertyData area = m_Manager.GetPropertyData(MaterialProperty.TextureArea);
            if (batch.customProps != null && batch.customProps.HasProperty(area.m_NameID))
                CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB Path] {label}; textureArea={batch.customProps.GetVector(area.m_NameID)}");
            foreach (string property in material.GetTexturePropertyNames())
            {
                Texture texture = material.GetTexture(property);
                if (texture == null) continue;
                string textureLabel = $"{label}; property={property}; texture={texture.name}#{texture.GetInstanceID()}";
                CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB Path] {textureLabel}; size={texture.width}x{texture.height}; format={texture.graphicsFormat}; mips={texture.mipmapCount}; filter={texture.filterMode}; wrap={texture.wrapModeU}/{texture.wrapModeV}; aniso={texture.anisoLevel}; mipBias={texture.mipMapBias}");
                // Bounded read-only inspection, once per texture and at most three textures.
                // Whole-texture extrema are not necessarily extrema of this surface's atlas region.
                if (!(texture is Texture2D) || m_SampledTextures.Count >= 3 ||
                    (long)texture.width * texture.height > 4194304 || !m_SampledTextures.Add(texture.GetInstanceID())) continue;
                // Unity validates the SOURCE format even when a conversion is requested.
                // Compressed DXT5 cannot be read on some devices. Skip before Request,
                // which otherwise logs a Unity error before our callback can handle it.
                GraphicsFormat destinationFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
                if (!SystemInfo.supportsAsyncGPUReadback ||
                    !SystemInfo.IsFormatSupported(texture.graphicsFormat, UnityEngine.Experimental.Rendering.FormatUsage.ReadPixels) ||
                    !SystemInfo.IsFormatSupported(destinationFormat, UnityEngine.Experimental.Rendering.FormatUsage.ReadPixels))
                {
                    CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB Texture] {textureLabel}; skipped: source or destination format does not support GPU ReadPixels. Color-buffer readbacks remain enabled.");
                    continue;
                }
                AsyncGPUReadback.Request(texture, 0, destinationFormat, request =>
                {
                    if (request.hasError) { CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkerAB Texture] {textureLabel}; readback failed"); return; }
                    NativeArray<Color32> pixels = request.GetData<Color32>();
                    int min = 255, max = 0, nonzero = 0, aboveHalf = 0;
                    for (int i = 0; i < pixels.Length; ++i)
                    {
                        int alpha = pixels[i].a;
                        min = Math.Min(min, alpha);
                        max = Math.Max(max, alpha);
                        if (alpha > 0) ++nonzero;
                        if (alpha > 128) ++aboveHalf;
                    }
                    CS2Shared.RiverMochi.LogUtils.Info($"[NativeMarkerAB Texture] {textureLabel}; mip=0; wholeTextureAlphaBytes={min}..{max}; nonzero={nonzero}/{pixels.Length}; above128={aboveHalf}. RGBA32-converted readback; no texture writes.");
                });
            }
        }

    }
}
#endif
