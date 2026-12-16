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
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Areas;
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
            public Color AreaColor;
            public bool AreaCustom;
            public float DefaultFillOpacity;
            public float DefaultEdgeOpacity;
        }

        // What one label anchor should become. Vanilla is the prefab AreaNameData color that
        // vanilla already multiplied into every glyph vertex of that label.
        private struct AnchorTarget
        {
            public Color32 Target;
            public Color32 Vanilla;
            public bool Recolor;
        }

        private sealed class Layer
        {
            public readonly AreaType Type;
            public EntityQuery Query;
            public EntityQuery AnchorQuery;
            public readonly Dictionary<Entity, Color32> Overrides = new Dictionary<Entity, Color32>();
            public Color32? Global;
            public bool Dirty;
            public bool ReportedMatch;
            public Mesh? Mesh;
            public readonly List<Color32> Original = new List<Color32>();
            public readonly List<Color32> Colors = new List<Color32>();
            public readonly List<Vector3> Anchors = new List<Vector3>();
            public readonly Dictionary<Vector3, AnchorTarget> Targets = new Dictionary<Vector3, AnchorTarget>();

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
        private readonly System.Random m_ColorRandom = new System.Random();
        private readonly List<Entity> m_Removed = new List<Entity>();
        private AreaBufferSystem m_AreaBuffer = null!;
        private NameSystem m_NameSystem = null!;
        private FieldInfo? m_AreaDataField;
        private FieldInfo? m_PendingField;
        private bool m_CityReady;
        private EntityQuery m_AreaPrefabQuery;
        private Entity m_ParkPrefab;
        private bool m_ParkPrefabChecked;
        private bool m_LayoutUnsupported;
        private bool m_Failed;

        internal bool Available => m_CityReady && !m_Failed && !m_LayoutUnsupported && m_PendingField != null;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            m_NameSystem = World.GetOrCreateSystemManaged<NameSystem>();
            m_AreaPrefabQuery = GetEntityQuery(ComponentType.ReadOnly<AreaGeometryData>(),
                ComponentType.ReadOnly<Game.Prefabs.AreaColorData>(), ComponentType.ReadOnly<AreaNameData>());
            m_Layers[0].Query = CreateQuery<District>();
            m_Layers[1].Query = CreateQuery<OverlayDistrict>();
            m_Layers[0].AnchorQuery = CreateAnchorQuery<District>();
            m_Layers[1].AnchorQuery = CreateAnchorQuery<OverlayDistrict>();

            // Read-only compatibility check. Vanilla's public GetNameMesh consumes this pending flag.
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            m_AreaDataField = typeof(AreaBufferSystem).GetField("m_AreaTypeData", flags);
            m_PendingField = m_AreaDataField?.FieldType.GetElementType()?.GetField("m_HasNameMeshData", flags);
            if (m_PendingField?.FieldType != typeof(bool))
            {
                m_LayoutUnsupported = true;
                Mod.s_Log.Warn("[DistrictNames] Unsupported vanilla name-buffer layout; name coloring disabled.");
            }
        }

        private EntityQuery CreateQuery<T>() where T : unmanaged, IComponentData =>
            GetEntityQuery(ComponentType.ReadOnly<Area>(), ComponentType.ReadOnly<T>(),
                ComponentType.ReadOnly<Geometry>(), ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.ReadOnly<Node>(), ComponentType.ReadOnly<Triangle>(),
                ComponentType.ReadOnly<LabelVertex>(), ComponentType.Exclude<Deleted>());

        // Ambiguity guard only. This mirrors AreaBufferSystem's own m_AreaQuery (no LabelVertex,
        // no PrefabRef) so an area that currently has no glyphs still claims its label anchor and
        // a coincident neighbour is still detected.
        private EntityQuery CreateAnchorQuery<T>() where T : unmanaged, IComponentData =>
            GetEntityQuery(ComponentType.ReadOnly<Area>(), ComponentType.ReadOnly<T>(),
                ComponentType.ReadOnly<Geometry>(), ComponentType.ReadOnly<Node>(),
                ComponentType.ReadOnly<Triangle>(), ComponentType.Exclude<Deleted>());

        // Runs before every transition: new game, load, editor, main menu. Overrides are
        // session-only and per-city, so they are always dropped here and can never leak into the
        // next city or into the Editor. A recoverable runtime failure also gets a fresh chance;
        // only an unsupported vanilla layout stays disabled for the whole session.
        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            m_CityReady = false;
            m_ParkPrefab = Entity.Null;
            m_ParkPrefabChecked = false;
            m_Failed = false;
            foreach (Layer layer in m_Layers) layer.Clear();
        }

        // Only normal gameplay gets the district list; the Editor keeps vanilla label colors.
        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            m_CityReady = mode == GameMode.Game;
            if (!m_CityReady)
            {
                foreach (Layer layer in m_Layers) layer.Clear();
            }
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
            if (entity == Entity.Null || !EntityManager.Exists(entity)) return AreaNameData.GetDefaults().m_Color;
            if (EntityManager.HasComponent<AreaNameData>(entity)) return EntityManager.GetComponentData<AreaNameData>(entity).m_Color;
            if (EntityManager.HasComponent<PrefabRef>(entity))
            {
                Entity prefab = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
                if (EntityManager.Exists(prefab) && EntityManager.HasComponent<AreaNameData>(prefab))
                    return EntityManager.GetComponentData<AreaNameData>(prefab).m_Color;
            }
            return AreaNameData.GetDefaults().m_Color;
        }

        private Entity DefaultPrefab(AreaType type)
        {
            if (type == AreaType.District)
            {
                DistrictColorSystem district = World.GetExistingSystemManaged<DistrictColorSystem>();
                return district != null && district.TryGetDefaultDistrictPrefab(out Entity prefab) ? prefab : Entity.Null;
            }
            if (!m_ParkPrefabChecked)
            {
                m_ParkPrefabChecked = true;
                PrefabSystem? prefabs = World.GetExistingSystemManaged<PrefabSystem>();
                using (NativeArray<Entity> entities = m_AreaPrefabQuery.ToEntityArray(Allocator.Temp))
                {
                    foreach (Entity candidate in entities)
                    {
                        if (EntityManager.GetComponentData<AreaGeometryData>(candidate).m_Type != AreaType.OverlayDistrict) continue;
                        if (prefabs != null && prefabs.TryGetPrefab(candidate, out PrefabBase prefab) && prefab is LeisureDistrictPrefab)
                        {
                            m_ParkPrefab = candidate;
                            break;
                        }
                    }
                }
            }
            return m_ParkPrefab;
        }

        internal void GetRows(List<Row> rows, DistrictAreaColorSystem areas, bool parksOwned)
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
                            Color = color, Custom = custom,
                            AreaColor = areas.GetColor(entity, false), AreaCustom = areas.HasOverride(entity)
                        });
                    }
                }
                bool empty = rows.Count == start;
                if (empty && layer.Type == AreaType.OverlayDistrict && !parksOwned) continue;
                rows.Sort(start, rows.Count - start, Comparer<Row>.Create((a, b) =>
                {
                    int order = StringComparer.CurrentCultureIgnoreCase.Compare(a.Name, b.Name);
                    return order != 0 ? order : a.Entity.Index.CompareTo(b.Entity.Index);
                }));
                Entity representative = empty ? DefaultPrefab(layer.Type) : rows[start].Entity;
                Color32 globalColor = layer.Global ?? VanillaColor(representative);
                globalColor.a = 255;
                Game.Prefabs.AreaColorData areaDefaults = areas.GetPrefabColors(representative);
                rows.Insert(start, new Row
                {
                    Type = layer.Type, Entity = Entity.Null, Name = string.Empty,
                    Color = globalColor, Global = true, Custom = layer.Active,
                    AreaColor = areas.GetGlobalColor(layer.Type, areaDefaults), AreaCustom = areas.HasOverrides((int)layer.Type),
                    DefaultFillOpacity = areaDefaults.m_FillColor.a / 255f,
                    DefaultEdgeOpacity = areaDefaults.m_EdgeColor.a / 255f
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
            // Color pickers and palettes supply display (sRGB) colors. The native
            // glyph mesh is rendered in linear space, so store the linear equivalent.
            Color32 color = new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f).linear;
            if (entity == Entity.Null)
            {
                if (layer.Global.HasValue && layer.Global.Value.Equals(color) && layer.Overrides.Count == 0) return;
                layer.Overrides.Clear();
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

        // A single explicit player action, not a per-frame operation. Uses its own RNG,
        // leaving the game's simulation RNG untouched.
        internal void RandomizeColors(int type)
        {
            Layer? layer = GetLayer(type);
            if (!Available || layer == null) return;
            Color32[] palette =
            {
                new Color32(110, 231, 224, 255), new Color32(255, 183, 109, 255),
                new Color32(255, 159, 189, 255), new Color32(179, 219, 123, 255),
                new Color32(170, 194, 255, 255), new Color32(224, 174, 255, 255),
                new Color32(112, 204, 255, 255), new Color32(255, 223, 120, 255),
                new Color32(255, 155, 142, 255)
            };
            for (int i = palette.Length - 1; i > 0; i--)
            {
                int j = m_ColorRandom.Next(i + 1);
                Color32 swap = palette[i];
                palette[i] = palette[j];
                palette[j] = swap;
            }

            layer.Global = null;
            layer.Overrides.Clear();
            int index = 0;
            using (NativeArray<Entity> entities = layer.Query.ToEntityArray(Allocator.Temp))
            {
                foreach (Entity entity in entities)
                {
                    if (!IsEditable(entity, layer)) continue;
                    layer.Overrides[entity] = ((Color)palette[index++ % palette.Length]).linear;
                }
            }
            layer.Dirty = true;
        }

        internal void ResetColor(int type, Entity entity)
        {
            Layer? layer = GetLayer(type);
            if (!Available || layer == null) return;
            if (entity == Entity.Null)
            {
                if (!layer.Active) return;
                layer.Overrides.Clear();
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
                    if (areaData == null)
                        throw new InvalidOperationException("Missing area buffer data.");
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

                        // Every glyph vertex of one label shares its UV2 anchor and the quads of a
                        // label are written consecutively inside a submesh, so the dictionary is
                        // only consulted when the run changes (roughly once per district).
                        Vector3 runAnchor = default;
                        AnchorTarget runTarget = default;
                        bool haveRun = false;
                        for (int i = 0; i < layer.Original.Count; i++)
                        {
                            Vector3 anchor = layer.Anchors[i];
                            if (!haveRun || anchor != runAnchor)
                            {
                                runAnchor = anchor;
                                haveRun = true;
                                if (!layer.Targets.TryGetValue(anchor, out runTarget))
                                {
                                    runTarget = default;
                                }
                            }

                            Color32 color = layer.Original[i];
                            if (runTarget.Recolor)
                            {
                                matched++;
                                color = Retarget(color, runTarget.Vanilla, runTarget.Target);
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

            // AnchorQuery is vanilla's own area set, so an area with no glyphs still claims its
            // anchor. Any coincident anchor is treated as ambiguous and left vanilla, which is what
            // keeps selection highlights and tool previews untouched: a selected district and its
            // Temp clone share one label position.
            using (NativeArray<Entity> entities = layer.AnchorQuery.ToEntityArray(Allocator.Temp))
            {
                foreach (Entity entity in entities)
                {
                    float3 center = AreaUtils.CalculateLabelPosition(EntityManager.GetComponentData<Geometry>(entity));
                    Vector3 anchor = new Vector3(center.x, center.y, center.z);
                    if (layer.Targets.TryGetValue(anchor, out AnchorTarget existing))
                    {
                        if (existing.Recolor)
                        {
                            existing.Recolor = false;
                            layer.Targets[anchor] = existing;
                        }
                        continue;
                    }

                    AnchorTarget target = default;
                    if (IsEditable(entity, layer))
                    {
                        Color32? wanted = layer.Overrides.TryGetValue(entity, out Color32 color) ? color : layer.Global;
                        if (wanted.HasValue)
                        {
                            target.Recolor = true;
                            target.Target = wanted.Value;
                            target.Vanilla = VanillaColor(entity);
                        }
                    }
                    layer.Targets.Add(anchor, target);
                }
            }
        }

        // Vanilla bakes the label color into every glyph vertex as (glyph * areaColor) >> 8, so the
        // stored color still carries TextMeshPro's own per-vertex modulation (face, outline, tags).
        // Dividing the old area color back out and multiplying the new one in keeps that modulation
        // instead of flattening it. Alpha is whatever vanilla wrote, so per-type fades survive.
        private static Color32 Retarget(Color32 original, Color32 vanilla, Color32 target)
        {
            // When a vanilla channel is zero it carried no glyph information at all. Recover the
            // best glyph estimate from the channels that did, or assume an unmodulated glyph.
            int glyph = -1;
            if (vanilla.r != 0) glyph = Math.Max(glyph, (original.r << 8) / vanilla.r);
            if (vanilla.g != 0) glyph = Math.Max(glyph, (original.g << 8) / vanilla.g);
            if (vanilla.b != 0) glyph = Math.Max(glyph, (original.b << 8) / vanilla.b);
            glyph = glyph < 0 ? byte.MaxValue : Math.Min(glyph, byte.MaxValue);

            return new Color32(
                Channel(original.r, vanilla.r, target.r, glyph),
                Channel(original.g, vanilla.g, target.g, glyph),
                Channel(original.b, vanilla.b, target.b, glyph),
                original.a);
        }

        private static byte Channel(byte original, byte vanilla, byte target, int glyph)
        {
            int value = vanilla != 0
                ? original * target / vanilla   // == (glyph * target) >> 8
                : glyph * target >> 8;
            return (byte)Math.Min(Math.Max(value, 0), byte.MaxValue);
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
