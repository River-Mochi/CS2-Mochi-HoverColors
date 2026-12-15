// <copyright file="DistrictNameColorSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Experimental, session-only native district label coloring. No visibility changes or extra draws.
namespace HoverColors.Systems
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using Game;
    using Game.Areas;
    using Colossal.Serialization.Entities;
    using Game.Common;
    using Game.Prefabs;
    using Game.Rendering;
    using Game.Tools;
    using Game.UI;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class DistrictNameColorSystem : GameSystemBase
    {
        internal struct Row
        {
            public Entity Entity;
            public AreaType Type;
            public string Name;
            public Color32 Color;
            public bool Custom;
            public bool Global;
        }

        private sealed class Layer
        {
            public readonly AreaType Type;
            public EntityQuery Query;
            public readonly Dictionary<Entity, Color32> Overrides = new Dictionary<Entity, Color32>();
            public Color32? Global;
            public bool Dirty;
            public bool ReportedMatch;
            public Mesh? Mesh;
            public readonly List<Color32> Original = new List<Color32>();
            public readonly List<Color32> Colors = new List<Color32>();
            public readonly List<Vector3> Anchors = new List<Vector3>();
            public readonly Dictionary<Vector3, Color32?> Targets = new Dictionary<Vector3, Color32?>();

            public Layer(AreaType type) { Type = type; }
            public bool Active => Global.HasValue || Overrides.Count != 0;

            public void ReleaseSnapshot()
            {
                Mesh = null;
                Original.Clear();
                Colors.Clear();
                Anchors.Clear();
                Targets.Clear();
            }

            public void Clear()
            {
                Overrides.Clear();
                Global = null;
                Dirty = false;
                ReportedMatch = false;
                ReleaseSnapshot();
            }
        }

        private readonly Layer[] m_Layers =
        {
            new Layer(AreaType.District),
            new Layer(AreaType.OverlayDistrict)
        };
        private readonly List<Entity> m_Removed = new List<Entity>();
        private AreaBufferSystem m_AreaBuffer = null!;
        private NameSystem m_NameSystem = null!;
        private FieldInfo? m_AreaDataField;
        private FieldInfo? m_PendingField;
        private bool m_CityReady;
        private bool m_Failed;

        internal bool Available => m_CityReady && !m_Failed && m_PendingField != null;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            m_NameSystem = World.GetOrCreateSystemManaged<NameSystem>();
            m_Layers[0].Query = CreateQuery<District>();
            m_Layers[1].Query = CreateQuery<OverlayDistrict>();

            // Read-only compatibility check. Vanilla's public GetNameMesh consumes this pending flag.
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            m_AreaDataField = typeof(AreaBufferSystem).GetField("m_AreaTypeData", flags);
            m_PendingField = m_AreaDataField?.FieldType.GetElementType()?.GetField("m_HasNameMeshData", flags);
            if (m_PendingField?.FieldType != typeof(bool))
            {
                m_Failed = true;
                Mod.s_Log.Warn("[DistrictNames] Unsupported vanilla name-buffer layout; name coloring disabled.");
            }
        }

        private EntityQuery CreateQuery<T>() where T : unmanaged, IComponentData =>
            GetEntityQuery(ComponentType.ReadOnly<Area>(), ComponentType.ReadOnly<T>(),
                ComponentType.ReadOnly<Geometry>(), ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.ReadOnly<Node>(), ComponentType.ReadOnly<Triangle>(),
                ComponentType.ReadOnly<LabelVertex>(), ComponentType.Exclude<Deleted>());

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            if (purpose != Purpose.NewGame && purpose != Purpose.LoadGame && mode == GameMode.Game) return;
            m_CityReady = false;
            foreach (Layer layer in m_Layers) layer.Clear();
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            m_CityReady = mode == GameMode.Game;
        }

        private Layer? GetLayer(int type) =>
            type == (int)AreaType.District ? m_Layers[0] :
            type == (int)AreaType.OverlayDistrict ? m_Layers[1] : null;

        private bool IsEditable(Entity entity, Layer layer) =>
            EntityManager.Exists(entity) &&
            EntityManager.HasComponent<Area>(entity) &&
            EntityManager.HasComponent<Geometry>(entity) &&
            !EntityManager.HasComponent<Deleted>(entity) &&
            !EntityManager.HasComponent<Temp>(entity) &&
            (layer.Type == AreaType.District
                ? EntityManager.HasComponent<District>(entity)
                : EntityManager.HasComponent<OverlayDistrict>(entity) &&
                  EntityManager.HasComponent<LeisureDistrict>(entity));

        private Color32 VanillaColor(Entity entity)
        {
            if (EntityManager.HasComponent<PrefabRef>(entity))
            {
                Entity prefab = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
                if (EntityManager.Exists(prefab) && EntityManager.HasComponent<AreaNameData>(prefab))
                    return EntityManager.GetComponentData<AreaNameData>(prefab).m_Color;
            }
            return AreaNameData.GetDefaults().m_Color;
        }

        internal void GetRows(List<Row> rows)
        {
            rows.Clear();
            if (!Available) return;
            foreach (Layer layer in m_Layers)
            {
                int start = rows.Count;
                using (NativeArray<Entity> entities = layer.Query.ToEntityArray(Allocator.Temp))
                {
                    foreach (Entity entity in entities)
                    {
                        if (!IsEditable(entity, layer)) continue;
                        bool custom = layer.Overrides.TryGetValue(entity, out Color32 color);
                        if (!custom) color = layer.Global ?? VanillaColor(entity);
                        color.a = 255;
                        rows.Add(new Row
                        {
                            Entity = entity, Type = layer.Type,
                            Name = m_NameSystem.GetRenderedLabelName(entity),
                            Color = color, Custom = custom
                        });
                    }
                }
                if (rows.Count == start) continue;
                rows.Sort(start, rows.Count - start, Comparer<Row>.Create((a, b) =>
                {
                    int order = StringComparer.CurrentCultureIgnoreCase.Compare(a.Name, b.Name);
                    return order != 0 ? order : a.Entity.Index.CompareTo(b.Entity.Index);
                }));
                Color32 globalColor = layer.Global ?? VanillaColor(rows[start].Entity);
                globalColor.a = 255;
                rows.Insert(start, new Row
                {
                    Type = layer.Type, Entity = Entity.Null, Name = string.Empty,
                    Color = globalColor, Global = true, Custom = layer.Global.HasValue
                });
            }
        }

        internal void SetIndividualColor(Entity entity, float r, float g, float b)
        {
            if (!Available || !EntityManager.Exists(entity)) return;
            SetColor(EntityManager.HasComponent<District>(entity) ? (int)AreaType.District : (int)AreaType.OverlayDistrict, entity, r, g, b);
        }

        internal void ResetIndividualColor(Entity entity)
        {
            if (!Available || !EntityManager.Exists(entity)) return;
            ResetColor(EntityManager.HasComponent<District>(entity) ? (int)AreaType.District : (int)AreaType.OverlayDistrict, entity);
        }

        internal void SetColor(int type, Entity entity, float r, float g, float b)
        {
            Layer? layer = GetLayer(type);
            if (!Available || layer == null || float.IsNaN(r) || float.IsNaN(g) || float.IsNaN(b) ||
                float.IsInfinity(r) || float.IsInfinity(g) || float.IsInfinity(b)) return;
            Color32 color = new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            if (entity == Entity.Null)
            {
                if (layer.Global.HasValue && layer.Global.Value.Equals(color)) return;
                layer.Global = color;
            }
            else
            {
                if (!IsEditable(entity, layer)) return;
                if (layer.Overrides.TryGetValue(entity, out Color32 previous) && previous.Equals(color)) return;
                layer.Overrides[entity] = color;
            }
            layer.Dirty = true;
        }

        internal void ResetColor(int type, Entity entity)
        {
            Layer? layer = GetLayer(type);
            if (!Available || layer == null) return;
            if (entity == Entity.Null)
            {
                if (!layer.Global.HasValue) return;
                layer.Global = null;
            }
            else if (!layer.Overrides.Remove(entity)) return;
            layer.Dirty = true;
        }

        protected override void OnUpdate()
        {
            if (!Available) return;
            try
            {
                foreach (Layer layer in m_Layers)
                {
                    if (!layer.Active && !layer.Dirty && layer.Mesh == null) continue;

                    // Cull deleted entities (versioned Entity keys cannot leak to recycled districts).
                    m_Removed.Clear();
                    foreach (Entity entity in layer.Overrides.Keys)
                        if (!EntityManager.Exists(entity) || EntityManager.HasComponent<Deleted>(entity))
                            m_Removed.Add(entity);
                    foreach (Entity entity in m_Removed)
                    {
                        layer.Overrides.Remove(entity);
                        layer.Dirty = true;
                    }

                    // Only read/upload the mesh when vanilla has rebuilt it, or the user changed a color.
                    Array? data = m_AreaDataField?.GetValue(m_AreaBuffer) as Array;
                    object? areaData = data?.GetValue((int)layer.Type);
                    if (areaData == null) throw new InvalidOperationException("Missing area buffer data.");
                    bool pending = (bool)m_PendingField!.GetValue(areaData)!;
                    if (!pending && !layer.Dirty) continue;

                    // If vanilla already rebuilt an inactive layer, it will restore the original on draw.
                    if (pending && !layer.Active)
                    {
                        layer.ReleaseSnapshot();
                        layer.Dirty = false;
                        continue;
                    }
                    m_AreaBuffer.GetNameMesh(layer.Type, out Mesh mesh, out _);
                    if (mesh == null)
                    {
                        layer.ReleaseSnapshot();
                        layer.Dirty = false;
                        continue;
                    }

                    if (pending || layer.Mesh != mesh)
                    {
                        layer.ReleaseSnapshot();
                        layer.Mesh = mesh;
                        mesh.GetColors(layer.Original);
                        mesh.GetUVs(2, layer.Anchors);
                        if (layer.Original.Count != mesh.vertexCount || layer.Anchors.Count != mesh.vertexCount)
                            throw new InvalidOperationException("Unexpected native name vertex layout.");
                    }

                    if (layer.Active)
                    {
                        BuildTargets(layer);
                        layer.Colors.Clear();
                        int matched = 0;
                        for (int i = 0; i < layer.Original.Count; i++)
                        {
                            Color32 color = layer.Original[i];
                            if (layer.Targets.TryGetValue(layer.Anchors[i], out Color32? target) && target.HasValue)
                            {
                                matched++;
                                color.r = target.Value.r;
                                color.g = target.Value.g;
                                color.b = target.Value.b;
                            }
                            layer.Colors.Add(color);
                        }
                        if (layer.Colors.Count != 0)
                        {
                            mesh.SetColors(layer.Colors);
                            if (!layer.ReportedMatch)
                            {
                                layer.ReportedMatch = true;
                                Mod.s_Log.Info($"[DistrictNames] {layer.Type}: recolored {matched}/{layer.Colors.Count} native label vertices.");
                            }
                        }
                    }
                    else
                    {
                        if (layer.Original.Count != 0) mesh.SetColors(layer.Original);
                        layer.ReleaseSnapshot();
                    }
                    layer.Dirty = false;
                }
            }
            catch (Exception ex)
            {
                m_Failed = true;
                RestoreVanilla();
                Mod.s_Log.Warn($"[DistrictNames] Disabled after native name mesh error: {ex}");
            }
        }

        private void BuildTargets(Layer layer)
        {
            layer.Targets.Clear();
            using (NativeArray<Entity> entities = layer.Query.ToEntityArray(Allocator.Temp))
            {
                foreach (Entity entity in entities)
                {
                    // Hidden names have no vertices. Still treat any coincident anchor as ambiguous
                    // conservatively, including tool previews and non-park overlay areas.
                    float3 center = AreaUtils.CalculateLabelPosition(EntityManager.GetComponentData<Geometry>(entity));
                    Vector3 anchor = new Vector3(center.x, center.y, center.z);
                    if (layer.Targets.ContainsKey(anchor))
                    {
                        layer.Targets[anchor] = null;
                        continue;
                    }
                    Color32? target = null;
                    if (IsEditable(entity, layer))
                        target = layer.Overrides.TryGetValue(entity, out Color32 color) ? color : layer.Global;
                    layer.Targets.Add(anchor, target);
                }
            }
        }

        internal void RestoreVanilla()
        {
            foreach (Layer layer in m_Layers)
            {
                if (layer.Active || layer.Dirty || layer.Mesh != null)
                {
                    // Let vanilla regenerate rather than restoring a potentially stale mesh at teardown.
                    m_AreaBuffer.SetAreaTypeDirty(layer.Type);
                }
                layer.Clear();
            }
        }
    }
}
