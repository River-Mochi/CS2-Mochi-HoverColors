// <copyright file="NativeMarkerDiagnosticSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

#if DEBUG
// <copyright file="NativeMarkerDiagnosticSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Colossal.Rendering;
using Game;
using Game.Common;
using Game.Prefabs;
using Game.Rendering;
using Game.Tools;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace HoverColors.Systems
{
    // Temporary, opt-in and read-only. No material/default writes or extra rendering.
    [Preserve]
    public partial class NativeMarkerDiagnosticSystem : GameSystemBase
    {
        internal const string kLaunchArgument = "--hovercolors-marker-diagnostics";
        private const int kMaxSnapshots = 3;
        private const int kMaxBatches = 96;
        private const int kMaxMaterials = 24;
        private const int kMaxProperties = 256;

        private BatchManagerSystem m_Batches = null!;
        private PrefabSystem m_Prefabs = null!;
        private RenderingSystem m_Rendering = null!;
        private UndergroundViewSystem m_Underground = null!;
        private ToolSystem m_Tools = null!;
        private int m_Snapshots;
        private float m_NextCapture = -1f;

        internal static bool Requested => Array.Exists(Environment.GetCommandLineArgs(),
            value => string.Equals(value, kLaunchArgument, StringComparison.OrdinalIgnoreCase));

        [Preserve]
        protected override void OnCreate()
        {
            base.OnCreate();
            m_Batches = World.GetOrCreateSystemManaged<BatchManagerSystem>();
            m_Prefabs = World.GetOrCreateSystemManaged<PrefabSystem>();
            m_Rendering = World.GetOrCreateSystemManaged<RenderingSystem>();
            m_Underground = World.GetOrCreateSystemManaged<UndergroundViewSystem>();
            m_Tools = World.GetOrCreateSystemManaged<ToolSystem>();
        }

        [Preserve]
        protected override void OnUpdate()
        {
            if (!m_Tools.actionMode.IsGame() || !m_Rendering.markersVisible)
            {
                return;
            }

            float now = UnityEngine.Time.realtimeSinceStartup;
            if (m_NextCapture < 0f)
            {
                m_NextCapture = now + 10f;
            }
            if (now < m_NextCapture)
            {
                return;
            }

            // A failed capture consumes its slot too, so exceptions cannot flood the log.
            m_NextCapture = now + 10f;
            ++m_Snapshots;
            try
            {
                Capture();
            }
            catch (Exception ex)
            {
                CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkers] Capture {m_Snapshots} failed: {ex}");
            }
            if (m_Snapshots >= kMaxSnapshots)
            {
                Enabled = false;
                CS2Shared.RiverMochi.LogUtils.Info("[NativeMarkers] Finished three captures; diagnostic disabled.");
            }
        }

        private void Capture()
        {
            NativeBatchGroups<CullingData, GroupData, BatchData, InstanceData> groups =
                m_Batches.GetNativeBatchGroups(true, out JobHandle groupDependency);
            NativeBatchInstances<CullingData, GroupData, BatchData, InstanceData> instances =
                m_Batches.GetNativeBatchInstances(true, out JobHandle instanceDependency);
            JobHandle.CombineDependencies(groupDependency, instanceDependency, Dependency).Complete();
            ManagedBatches<OptionalProperties> managed = m_Batches.GetManagedBatches();
            StringBuilder text = new StringBuilder(32768);
            text.AppendLine($"[NativeMarkers] Capture {m_Snapshots}/{kMaxSnapshots}; Game MVID={typeof(RenderingSystem).Assembly.ManifestModule.ModuleVersionId}");
            text.AppendLine($"markersVisible={m_Rendering.markersVisible}; hideOverlay={m_Rendering.hideOverlay}; underground={m_Underground.undergroundOn}; tunnels={m_Underground.tunnelsOn}; markersOn={m_Underground.markersOn}; linearColor={QualitySettings.activeColorSpace}; depthFadeTexture={Shader.IsKeywordEnabled("DEPTH_FADE_FROM_TEXTURE")}");
            text.AppendLine($"Camera={Camera.main?.name}; mask={Camera.main?.cullingMask}; groups={groups.GetGroupCount()}; managedSlots={managed.BatchCount}");
            text.AppendLine("GPU entries below describe metadata and source inputs, not a readback of GPU memory. Instance ownership is sampled (three per group).");

            HashSet<int> materialIds = new();
            HashSet<int> targetMaterialIds = new();
            HashSet<string> targetSurfaceIds = new();
            Dictionary<int, string> propertyNames = new();
            int count = 0;
            int groupCount = 0;
            for (int group = 0; group < groups.GetGroupCount(); ++group)
            {
                if (!groups.IsValidGroup(group)) continue;
                GroupData data = groups.GetGroupData(group);
                if (data.m_Layer != MeshLayer.Marker ||
                    (data.m_MeshType != MeshType.Lane && data.m_MeshType != MeshType.Net)) continue;
                if (++groupCount > kMaxBatches) break;
                int instanceCount = instances.GetInstanceCount(group);
                text.AppendLine($"GROUP {group}: type={data.m_MeshType}; layer={data.m_Layer}; mesh={PrefabName(data.m_Mesh)}; instances={instanceCount}");
                for (int sample = 0; sample < Math.Min(instanceCount, 3); ++sample)
                {
                    Entity entity = instances.GetInstanceData(group, sample).m_Entity;
                    text.AppendLine($"  instance={entity}; mergedGroup={instances.GetMergedInstanceGroupIndex(group, sample)}; {OwnerChain(entity)}");
                }
                for (int batch = 0; batch < groups.GetBatchCount(group); ++batch)
                {
                    int index = groups.GetManagedBatchIndex(group, batch);
                    if (index < 0 || !(managed.GetBatch(index) is CustomBatch custom)) continue;
                    if (++count > kMaxBatches) break;
                    BatchData batchData = groups.GetBatchData(group, batch);
                    string surfaceId = custom.sourceSurface?.id.guid.ToString() ?? "none";
                    text.AppendLine($" BATCH slot={index}; groupBatch={batch}; source={PrefabName(custom.sourceMeshEntity)}; shared={PrefabName(custom.sharedMeshEntity)}; submesh={custom.sourceSubMeshIndex}; flags={custom.sourceFlags}; lod={batchData.m_LodIndex}; surface={custom.sourceSurface?.name}; surfaceId={surfaceId}");
                    if (custom.sourceSurface != null) targetSurfaceIds.Add(surfaceId);
                    foreach (Material material in new[] { custom.material, custom.loadedMaterial, custom.defaultMaterial })
                    {
                        if (material != null) targetMaterialIds.Add(material.GetInstanceID());
                    }
                    DumpMaterial(text, "active", custom.material, materialIds, propertyNames);
                    DumpMaterial(text, "loaded", custom.loadedMaterial, materialIds, propertyNames);
                    DumpMaterial(text, "default", custom.defaultMaterial, materialIds, propertyNames);
                    DumpMaterial(text, "source", custom.sourceMaterial, materialIds, propertyNames);
                    if (custom.sourceSurface != null)
                    {
                        // These properties are already loaded by vanilla batch creation.
                        text.AppendLine($"  templateHash={custom.sourceSurface.materialTemplateHash}");
                        DumpMaterial(text, "template", custom.sourceSurface.GetTemplateMaterial(), materialIds, propertyNames);
                        foreach (KeyValuePair<string, Color> value in custom.sourceSurface.colors)
                            text.AppendLine($"  surface.color {value.Key}={ColorText(value.Value)}; linear={ColorText(value.Value.linear)}");
                        foreach (KeyValuePair<string, float> value in custom.sourceSurface.floats)
                            text.AppendLine($"  surface.float {value.Key}={Number(value.Value)}");
                        foreach (KeyValuePair<string, Vector4> value in custom.sourceSurface.vectors)
                            text.AppendLine($"  surface.vector {value.Key}={VectorText(value.Value)}");
                        foreach (KeyValuePair<string, int> value in custom.sourceSurface.ints)
                            text.AppendLine($"  surface.int {value.Key}={value.Value}");
                        foreach (KeyValuePair<string, Colossal.IO.AssetDatabase.TextureAsset> value in custom.sourceSurface.textures)
                            text.AppendLine($"  surface.texture {value.Key}={value.Value?.name}; id={value.Value?.id}");
                    }
                    Mesh mesh = custom.mesh;
                    if (mesh != null)
                    {
                        text.AppendLine($"  mesh={mesh.name}; id={mesh.GetInstanceID()}; vertices={mesh.vertexCount}; readable={mesh.isReadable}; colorAttribute={mesh.HasVertexAttribute(VertexAttribute.Color)}");
                        if (mesh.isReadable && mesh.vertexCount <= 4096)
                        {
                            Color[] colors = mesh.colors;
                            float min = 1f, max = 0f;
                            foreach (Color color in colors) { min = Math.Min(min, color.a); max = Math.Max(max, color.a); }
                            text.AppendLine($"  vertexColors={colors.Length}; alphaRange={Number(min)}..{Number(max)} (range meaningful only if count > 0)");
                        }
                    }
                    if (custom.material != null)
                    {
                        Shader shader = custom.material.shader;
                        for (int prop = 0; prop < Math.Min(shader.GetPropertyCount(), kMaxProperties); ++prop)
                        {
                            int id = shader.GetPropertyNameId(prop);
                            if (custom.customProps != null && custom.customProps.HasProperty(id))
                            {
                                ShaderPropertyType type = shader.GetPropertyType(prop);
                                string value = type == ShaderPropertyType.Color ? ColorText(custom.customProps.GetColor(id)) :
                                    type == ShaderPropertyType.Vector ? VectorText(custom.customProps.GetVector(id)) :
                                    type == ShaderPropertyType.Texture ? custom.customProps.GetTexture(id)?.name ?? "null" : Number(custom.customProps.GetFloat(id));
                                text.AppendLine($"  customProps {shader.GetPropertyName(prop)}={value}");
                            }
                        }
                    }
                    NativeBatchPropertyAccessor accessor = groups.GetBatchPropertyAccessor(group, batch);
                    uint size = 0;
                    for (int prop = 0; prop < Math.Min(accessor.PropertyCount, kMaxProperties); ++prop)
                    {
                        MetadataValue metadata = accessor.GetMetaData(prop, ref size);
                        string name = propertyNames.TryGetValue(metadata.NameID, out string found) ? found : "unresolved";
                        text.AppendLine($"  GPU metadata {name}; nameId={metadata.NameID}; address=0x{metadata.Value:X8}; perInstance={(metadata.Value & 0x80000000u) != 0}");
                    }
                }
                if (count >= kMaxBatches) break;
            }
            text.AppendLine($"Candidate batches={Math.Min(count, kMaxBatches)}; candidateGroups={Math.Min(groupCount, kMaxBatches)}; capReached={count >= kMaxBatches || groupCount > kMaxBatches}; material dump cap={kMaxMaterials}; property cap={kMaxProperties}");
            // Scan all layers to detect sharing with objects outside the candidate set.
            Dictionary<string, int> sharing = new();
            for (int group = 0; group < groups.GetGroupCount(); ++group)
            {
                if (!groups.IsValidGroup(group)) continue;
                GroupData data = groups.GetGroupData(group);
                for (int batch = 0; batch < groups.GetBatchCount(group); ++batch)
                {
                    int index = groups.GetManagedBatchIndex(group, batch);
                    if (index < 0 || !(managed.GetBatch(index) is CustomBatch custom)) continue;
                    bool surface = custom.sourceSurface != null && targetSurfaceIds.Contains(custom.sourceSurface.id.guid.ToString());
                    bool active = custom.material != null && targetMaterialIds.Contains(custom.material.GetInstanceID());
                    bool loaded = custom.loadedMaterial != null && targetMaterialIds.Contains(custom.loadedMaterial.GetInstanceID());
                    if (!surface && !active && !loaded) continue;
                    string key = $"layer={data.m_Layer}; type={data.m_MeshType}; sameSurface={surface}; sameActive={active}; sameLoaded={loaded}";
                    sharing.TryGetValue(key, out int total);
                    sharing[key] = total + 1;
                }
            }
            foreach (KeyValuePair<string, int> value in sharing)
                text.AppendLine($"SHARING {value.Key}; batches={value.Value}");
            CS2Shared.RiverMochi.LogUtils.Info(text.ToString());
        }

        private string PrefabName(Entity entity)
        {
            return m_Prefabs.TryGetPrefab<PrefabBase>(entity, out PrefabBase prefab) ? $"{prefab.name} ({entity})" : entity.ToString();
        }

        private string OwnerChain(Entity entity)
        {
            StringBuilder chain = new StringBuilder();
            for (int depth = 0; depth < 6 && entity != Entity.Null && EntityManager.Exists(entity); ++depth)
            {
                Entity prefab = EntityManager.HasComponent<PrefabRef>(entity) ? EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab : Entity.Null;
                chain.Append($"[{entity}: prefab={PrefabName(prefab)}; building={EntityManager.HasComponent<Game.Buildings.Building>(entity)}; edge={EntityManager.HasComponent<Game.Net.Edge>(entity)}; marker={EntityManager.HasComponent<Game.Net.Marker>(entity)}]");
                if (!EntityManager.HasComponent<Owner>(entity)) break;
                entity = EntityManager.GetComponentData<Owner>(entity).m_Owner;
                chain.Append(" -> ");
            }
            return chain.ToString();
        }

        internal static void DumpMaterial(StringBuilder text, string role, Material material,
            HashSet<int> seen, Dictionary<int, string> names)
        {
            if (material == null) { text.AppendLine($"  {role}=null"); return; }
            int instanceId = material.GetInstanceID();
            Shader shader = material.shader;
            text.AppendLine($"  {role}={material.name}; id={instanceId}; shader={shader.name}; queue={material.renderQueue}");
            if (seen.Contains(instanceId) || seen.Count >= kMaxMaterials) return;
            seen.Add(instanceId);
            text.AppendLine($"   keywords={string.Join(",", material.shaderKeywords)}; shaderProperties={shader.GetPropertyCount()}");
            for (int prop = 0; prop < Math.Min(shader.GetPropertyCount(), kMaxProperties); ++prop)
            {
                string name = shader.GetPropertyName(prop);
                int id = shader.GetPropertyNameId(prop);
                names[id] = name;
                ShaderPropertyType type = shader.GetPropertyType(prop);
                string value;
                switch (type)
                {
                    case ShaderPropertyType.Color: value = ColorText(material.GetColor(id)); break;
                    case ShaderPropertyType.Vector: value = VectorText(material.GetVector(id)); break;
                    case ShaderPropertyType.Int: value = material.GetInteger(id).ToString(CultureInfo.InvariantCulture); break;
                    case ShaderPropertyType.Texture:
                        Texture texture = material.GetTexture(id);
                        value = texture == null ? "null" : $"{texture.name}; id={texture.GetInstanceID()}; size={texture.width}x{texture.height}; format={texture.graphicsFormat}";
                        break;
                    default: value = Number(material.GetFloat(id)); break;
                }
                text.AppendLine($"   {name} [{type}]={value}");
            }
        }

        private static string Number(float value) => value.ToString("R", CultureInfo.InvariantCulture);
        private static string ColorText(Color value) => $"({Number(value.r)},{Number(value.g)},{Number(value.b)},{Number(value.a)})";
        private static string VectorText(Vector4 value) => $"({Number(value.x)},{Number(value.y)},{Number(value.z)},{Number(value.w)})";
    }
}
#endif
