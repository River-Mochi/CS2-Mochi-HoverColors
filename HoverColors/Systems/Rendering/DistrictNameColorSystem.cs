// <copyright file="DistrictNameColorSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Native district label coloring. No visibility changes or extra draws.
// Individual colors are saved in HCDistrictColor; the city's "All" colors in HCDistrictCityColors.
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
    using HoverColors.Components;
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
            public EntityQuery ColorQuery;
            public bool Dirty;
#if DEBUG
            public bool ReportedMatch;
#endif
            public Mesh? Mesh;
            public readonly List<Color32> Original = new List<Color32>();
            public readonly List<Color32> Colors = new List<Color32>();
            public readonly List<Vector3> Anchors = new List<Vector3>();
            public readonly Dictionary<Vector3, AnchorTarget> Targets = new Dictionary<Vector3, AnchorTarget>();

            public Layer(AreaType type) { Type = type; }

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
                Dirty = false;
#if DEBUG
                ReportedMatch = false;
#endif
                ReleaseSnapshot();
            }
        }

        private readonly Layer[] m_Layers =
        {
            new Layer(AreaType.District),
            new Layer(AreaType.OverlayDistrict)
        };
        private static readonly Comparer<Row> s_RowComparer = Comparer<Row>.Create((a, b) =>
        {
            int order = StringComparer.CurrentCultureIgnoreCase.Compare(a.Name, b.Name);
            return order != 0 ? order : a.Entity.Index.CompareTo(b.Entity.Index);
        });

        private readonly System.Random m_ColorRandom = new System.Random();
        private AreaBufferSystem m_AreaBuffer = null!;
        private HCDistrictCityColors m_CityColors = null!;
        private NameSystem m_NameSystem = null!;
        private FieldInfo? m_AreaDataField;
        private FieldInfo? m_PendingField;
        private bool m_CityReady;
        private Entity m_ParkPrefab;
        private bool m_LayoutUnsupported;
        private bool m_Failed;

        internal bool Available => m_CityReady && !m_Failed && !m_LayoutUnsupported && m_PendingField != null;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            m_NameSystem = World.GetOrCreateSystemManaged<NameSystem>();
            m_CityColors = World.GetOrCreateSystemManaged<HCDistrictCityColors>();
            m_Layers[0].Query = CreateQuery<District>();
            m_Layers[1].Query = CreateQuery<OverlayDistrict>();
            m_EditableParkQuery = GetEntityQuery(ComponentType.ReadOnly<Area>(),
                ComponentType.ReadOnly<OverlayDistrict>(), ComponentType.ReadOnly<LeisureDistrict>(),
                ComponentType.ReadOnly<Geometry>(), ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.ReadOnly<Node>(), ComponentType.ReadOnly<Triangle>(),
                ComponentType.ReadOnly<LabelVertex>(), ComponentType.Exclude<Deleted>(), ComponentType.Exclude<Temp>());
            m_Layers[0].AnchorQuery = CreateAnchorQuery<District>();
            m_Layers[1].AnchorQuery = CreateAnchorQuery<OverlayDistrict>();
            CreateColorQueries();

            // Read-only compatibility check. Vanilla's public GetNameMesh consumes this pending flag.
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            m_AreaDataField = typeof(AreaBufferSystem).GetField("m_AreaTypeData", flags);
            m_PendingField = m_AreaDataField?.FieldType.GetElementType()?.GetField("m_HasNameMeshData", flags);
            if (m_PendingField?.FieldType != typeof(bool))
            {
                m_LayoutUnsupported = true;
                CS2Shared.RiverMochi.LogUtils.Warn("[DistrictNames] Unsupported vanilla name-buffer layout; name coloring disabled.");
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

        // Written out per area type: the SystemAPI source generator needs concrete type arguments.
        private void CreateColorQueries()
        {
            m_Layers[0].ColorQuery = SystemAPI.QueryBuilder()
                .WithAll<HCDistrictColor, District>()
                .WithNone<Deleted, Temp>()
                .Build();
            m_Layers[1].ColorQuery = SystemAPI.QueryBuilder()
                .WithAll<HCDistrictColor, OverlayDistrict>()
                .WithNone<Deleted, Temp>()
                .Build();
        }

        // Runs before every transition: new game, load, editor, main menu. Only the mesh snapshot
        // is dropped; saved colors are replaced by the deserialization that follows. A recoverable
        // runtime failure also gets a fresh chance; only an unsupported vanilla layout stays
        // disabled for the whole session.
        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            m_CityReady = false;
            m_ParkPrefab = Entity.Null;
            m_Failed = false;
            foreach (Layer layer in m_Layers) layer.Clear();
        }

        // Only normal gameplay gets the district list; the Editor keeps vanilla label colors.
        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            m_CityReady = mode == GameMode.Game;
            foreach (Layer layer in m_Layers)
            {
                if (!m_CityReady) layer.Clear();
                else if (IsActive(layer)) layer.Dirty = true; // apply saved colors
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

        // Saved colors are display (sRGB); the native glyph mesh is rendered in linear space.
        private static Color32 ToLinear(Color32 display) => ((Color)display).linear;

        private bool TryGetNameColor(Entity entity, out Color32 display)
        {
            display = default;
            if (!SystemAPI.HasComponent<HCDistrictColor>(entity))
            {
                return false;
            }

            HCDistrictColor data = SystemAPI.GetComponent<HCDistrictColor>(entity);
            display = data.m_Name;
            return data.HasName;
        }

        // Writes one district's name color, keeping its area color. A default color removes it.
        private bool StoreNameColor(Entity entity, Color32 color)
        {
            HCDistrictColor data = SystemAPI.HasComponent<HCDistrictColor>(entity)
                ? SystemAPI.GetComponent<HCDistrictColor>(entity)
                : default;
            if (HCDistrictColor.Same(data.m_Name, color))
            {
                return false;
            }

            data.m_Name = color;
            if (HCDistrictColor.Store(EntityManager, entity, data))
            {
                // The district moved to another chunk, which changes vanilla's triangle order.
                // Rebuild so the area buffer still matches it.
                m_AreaBuffer.SetAreaTypeDirty(SystemAPI.HasComponent<District>(entity)
                    ? AreaType.District : AreaType.OverlayDistrict);
            }

            return true;
        }

        private bool HasNameColor(Layer layer)
        {
            using NativeArray<Entity> entities = layer.ColorQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in entities)
            {
                if (TryGetNameColor(entity, out _))
                {
                    return true;
                }
            }

            return false;
        }

        private bool ClearNameColors(Layer layer)
        {
            bool changed = false;
            using NativeArray<Entity> entities = layer.ColorQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in entities)
            {
                changed |= StoreNameColor(entity, default);
            }
            return changed;
        }

        private bool IsActive(Layer layer) =>
            m_CityColors.IsSet(HCDistrictCityColors.NameSlot(layer.Type)) || HasNameColor(layer);

        // This city's "All" name color, or the vanilla label color, in display space.
        private Color32 ShownAllColor(Layer layer, Entity representative) =>
            m_CityColors.TryGet(HCDistrictCityColors.NameSlot(layer.Type), out Color32 color)
                ? color
                : (Color32)((Color)VanillaColor(representative)).gamma;

        internal void MarkDirty(AreaType type)
        {
            Layer? layer = GetLayer((int)type);
            if (layer != null) layer.Dirty = true;
        }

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

        internal Entity DefaultPrefab(AreaType type)
        {
            if (type == AreaType.District)
            {
                DistrictColorSystem district = World.GetExistingSystemManaged<DistrictColorSystem>();
                return district != null && district.TryGetDefaultDistrictPrefab(out Entity prefab) ? prefab : Entity.Null;
            }
            if (m_ParkPrefab == Entity.Null || !EntityManager.Exists(m_ParkPrefab))
            {
                PrefabSystem? prefabs = World.GetExistingSystemManaged<PrefabSystem>();
                if (prefabs != null &&
                    prefabs.TryGetPrefab(new PrefabID(nameof(LeisureDistrictPrefab), "ParkArea"), out PrefabBase prefab) &&
                    prefabs.TryGetEntity(prefab, out Entity candidate))
                {
                    m_ParkPrefab = candidate;
                }
            }
            return m_ParkPrefab;
        }

        private EntityQuery m_EditableParkQuery;

        internal bool CanToggleParkOverlay()
        {
            if (!Available) return false;
            if (!m_EditableParkQuery.IsEmptyIgnoreFilter) return true;
            if (!Colossal.PSI.Common.PlatformManager.instance.IsDlcOwned(Game.Dlc.Dlc.ParkAdventures)) return false;
            Entity prefab = DefaultPrefab(AreaType.OverlayDistrict);
            return prefab != Entity.Null &&
                !(EntityManager.HasComponent<Locked>(prefab) && EntityManager.IsComponentEnabled<Locked>(prefab));
        }

        internal void GetRows(List<Row> rows, DistrictAreaColorSystem areas, out bool parksAvailable, out bool parksLocked)
        {
            parksAvailable = false;
            parksLocked = false;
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
                        bool custom = TryGetNameColor(entity, out Color32 color);
                        if (!custom) color = ShownAllColor(layer, entity);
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
                if (layer.Type == AreaType.OverlayDistrict)
                {
                    // Existing districts take precedence over ownership and unlock checks.
                    parksAvailable = !empty || Colossal.PSI.Common.PlatformManager.instance.IsDlcOwned(Game.Dlc.Dlc.ParkAdventures);
                    if (!parksAvailable) continue;
                    if (empty)
                    {
                        Entity prefab = DefaultPrefab(layer.Type);
                        parksLocked = prefab == Entity.Null ||
                            (EntityManager.HasComponent<Locked>(prefab) && EntityManager.IsComponentEnabled<Locked>(prefab));
                        if (parksLocked) continue;
                    }
                }
                if (rows.Count - start > 1)
                {
                    rows.Sort(start, rows.Count - start, s_RowComparer);
                }
                Entity representative = empty ? DefaultPrefab(layer.Type) : rows[start].Entity;
                Color32 globalColor = ShownAllColor(layer, representative);
                globalColor.a = 255;
                Game.Prefabs.AreaColorData areaDefaults = areas.GetPrefabColors(representative);
                rows.Insert(start, new Row
                {
                    Type = layer.Type, Entity = Entity.Null, Name = string.Empty,
                    Color = globalColor, Global = true,
                    Custom = IsActive(layer) || HCDistrictCityColors.HasPreference(HCDistrictCityColors.NameSlot(layer.Type)),
                    AreaColor = areas.GetGlobalColor(layer.Type, areaDefaults),
                    AreaCustom = areas.HasOverrides((int)layer.Type) ||
                        HCDistrictCityColors.HasPreference(HCDistrictCityColors.AreaSlot(layer.Type)),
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
            // Color pickers and palettes supply display (sRGB) colors, which is what gets saved.
            Color32 color = new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            if (entity == Entity.Null)
            {
                Entity representative = DefaultPrefab(layer.Type);
                Color32 shown = ShownAllColor(layer, representative);
                shown.a = 255;

                // Re-sending the shown color is not a choice, so it must not replace the
                // preference. Individually colored districts keep their colors.
                if (HCDistrictColor.Same(shown, color)) return;
                m_CityColors.Set(HCDistrictCityColors.NameSlot(layer.Type), color);
            }
            else
            {
                if (!IsEditable(entity, layer) || !StoreNameColor(entity, color)) return;
            }
            layer.Dirty = true;
        }

        // Reapply the displayed All color without changing the saved preference.
        internal void ApplyAllColor(int type)
        {
            Layer? layer = GetLayer(type);
            if (!Available || layer == null) return;
            layer.Dirty |= ClearNameColors(layer);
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

            // Only individual colors are assigned; the city's "All" color stays for new districts.
            int index = 0;
            bool changed = false;
            using (NativeArray<Entity> entities = layer.Query.ToEntityArray(Allocator.Temp))
            {
                foreach (Entity entity in entities)
                {
                    if (!IsEditable(entity, layer)) continue;
                    changed |= StoreNameColor(entity, palette[index++ % palette.Length]);
                }
            }
            layer.Dirty |= changed;
        }

        internal void ResetColor(int type, Entity entity)
        {
            Layer? layer = GetLayer(type);
            if (!Available || layer == null) return;
            if (entity == Entity.Null)
            {
                bool changed = ClearNameColors(layer);
                m_CityColors.ResetToVanilla(HCDistrictCityColors.NameSlot(layer.Type));
                layer.Dirty |= changed;
                return;
            }
            else if (!TryGetNameColor(entity, out _) || !StoreNameColor(entity, default)) return;
            layer.Dirty = true;
        }

        protected override void OnUpdate()
        {
            if (!Available) return;
            try
            {
                foreach (Layer layer in m_Layers)
                {
                    if (!layer.Dirty && layer.Mesh == null &&
                        !m_CityColors.IsSet(HCDistrictCityColors.NameSlot(layer.Type)) &&
                        layer.ColorQuery.IsEmptyIgnoreFilter) continue;

                    // Only read/upload the mesh when vanilla has rebuilt it, or the user changed a color.
                    Array? data = m_AreaDataField?.GetValue(m_AreaBuffer) as Array;
                    object? areaData = data?.GetValue((int)layer.Type);
                    if (areaData == null)
                        throw new InvalidOperationException("Missing area buffer data.");
                    bool pending = (bool)m_PendingField!.GetValue(areaData)!;
                    if (!pending && !layer.Dirty) continue;

                    // Scans the colored districts, so only reached on a rebuild or a user change.
                    bool active = IsActive(layer);

                    // If vanilla already rebuilt an inactive layer, it will restore the original on draw.
                    if (pending && !active)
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

                    if (active)
                    {
                        BuildTargets(layer);
                        layer.Colors.Clear();
#if DEBUG
                        int matched = 0;
#endif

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
#if DEBUG
                                matched++;
#endif
                                color = Retarget(color, runTarget.Vanilla, runTarget.Target);
                            }
                            layer.Colors.Add(color);
                        }
                        if (layer.Colors.Count != 0)
                        {
                            mesh.SetColors(layer.Colors);
#if DEBUG
                            if (!layer.ReportedMatch)
                            {
                                layer.ReportedMatch = true;
                                CS2Shared.RiverMochi.LogUtils.Info($"[DistrictNames] {layer.Type}: recolored {matched}/{layer.Colors.Count} native label vertices.");
                            }
#endif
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
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] Disabled after native name mesh error: {ex}");
            }
        }

        private void BuildTargets(Layer layer)
        {
            layer.Targets.Clear();
            Color32? all = m_CityColors.TryGet(HCDistrictCityColors.NameSlot(layer.Type), out Color32 city)
                ? ToLinear(city)
                : null;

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
                        Color32? wanted = TryGetNameColor(entity, out Color32 color) ? ToLinear(color) : all;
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

        // Restores visuals only. Saved district colors stay on their entities.
        internal void RestoreVanilla()
        {
            m_CityReady = false;
            foreach (Layer layer in m_Layers)
            {
                if (layer.Dirty || layer.Mesh != null)
                {
                    // Let vanilla regenerate rather than restoring a potentially stale mesh at teardown.
                    m_AreaBuffer.SetAreaTypeDirty(layer.Type);
                }
                layer.Clear();
            }
        }
    }
}
