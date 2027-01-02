// <copyright file="DistrictAreaColorSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors.Systems
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using Colossal.Mathematics;
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Areas;
    using Game.Common;
    using Game.Rendering;
    using Game.Tools;
    using HoverColors.Components;
    using Unity.Collections;
    using Unity.Collections.LowLevel.Unsafe;
    using Unity.Entities;
    using Unity.Jobs;
    using UnityEngine;

    // Recolors vanilla CPU triangles immediately before their normal GPU upload.
    public partial class DistrictAreaColorSystem : GameSystemBase
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeTriangle
        {
            public Vector3 m_APos;
            public Vector3 m_BPos;
            public Vector3 m_CPos;
            public Vector2 m_APrevXZ;
            public Vector2 m_BPrevXZ;
            public Vector2 m_CPrevXZ;
            public Vector2 m_ANextXZ;
            public Vector2 m_BNextXZ;
            public Vector2 m_CNextXZ;
            public Vector2 m_YMinMax;
            public Vector4 m_FillColor;
            public Vector4 m_EdgeColor;
            public float m_Highlight;
        }

        private AreaBufferSystem m_AreaBuffer = null!;
        private FieldInfo m_AreaData = null!;
        private FieldInfo m_BufferData = null!;
        private FieldInfo m_Dirty = null!;
        private FieldInfo m_DataDirty = null!;
        private FieldInfo m_Dependencies = null!;
        private FieldInfo m_Query = null!;
        private Func<object, NativeArray<NativeTriangle>> m_ReadBuffer = null!;
        // Individual colors live in HCDistrictColor on the district entity; there is no copy here.
        private EntityQuery m_ColorQuery;
        private readonly System.Random m_Random = new();
        private readonly List<Range> m_Ranges = new();
        private readonly AreaType[] m_Types = { AreaType.District, AreaType.OverlayDistrict };
        private Game.Tools.ToolSystem m_ToolSystem = null!;
        private RenderingSystem m_RenderingSystem = null!;
        private EntityQuery m_SelectionQuery;
        private readonly HashSet<Entity> m_Selected = new();
        private HCDistrictCityColors m_CityColors = null!;
        private bool m_Ready;
        private bool m_Failed;
        private bool m_LayoutUnsupported;
#if DEBUG
        private bool m_Reported;
#endif
        private readonly int[] m_MismatchRetries = new int[2];
        private const int kMaxMismatchRetries = 3;
        private const float kMismatchRecoveryQuietSeconds = 10f;
        private readonly float[] m_LastMismatchTime = new float[2];
        private readonly bool[] m_MismatchPending = new bool[2];
#if DEBUG
        private string m_MismatchDetail = string.Empty;
#endif

        private struct Range
        {
            public int Start;
            public int End;
            public Color Target;
            public bool Recolor;
            public float FillAlpha;
            public float EdgeAlpha;
        }

        internal bool Available => m_Ready && !m_Failed && !m_LayoutUnsupported;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            m_ToolSystem = World.GetOrCreateSystemManaged<Game.Tools.ToolSystem>();
            m_RenderingSystem = World.GetOrCreateSystemManaged<RenderingSystem>();
            m_SelectionQuery = GetEntityQuery(ComponentType.ReadOnly<SelectionInfo>(), ComponentType.ReadOnly<SelectionElement>());
            m_ColorQuery = CreateColorQuery();
            m_CityColors = World.GetOrCreateSystemManaged<HCDistrictCityColors>();
            try
            {
                const BindingFlags fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                m_AreaData = typeof(AreaBufferSystem).GetField("m_AreaTypeData", fields)
                    ?? throw new InvalidOperationException("Missing area type data.");
                Type type = m_AreaData.FieldType.GetElementType()
                    ?? throw new InvalidOperationException("Missing area type.");
                m_BufferData = type.GetField("m_BufferData", fields) ?? throw new InvalidOperationException("Missing buffer data.");
                m_Dirty = type.GetField("m_BufferDirty", fields) ?? throw new InvalidOperationException("Missing pending buffer flag.");
                m_DataDirty = type.GetField("m_BufferDataDirty", fields) ?? throw new InvalidOperationException("Missing rebuild request flag.");
                m_Dependencies = type.GetField("m_DataDependencies", fields) ?? throw new InvalidOperationException("Missing dependencies.");
                m_Query = type.GetField("m_AreaQuery", fields) ?? throw new InvalidOperationException("Missing area query.");
                if (m_Dirty.FieldType != typeof(bool) || m_DataDirty.FieldType != typeof(bool) ||
                    m_Dependencies.FieldType != typeof(JobHandle) ||
                    m_Query.FieldType != typeof(EntityQuery) ||
                    !m_BufferData.FieldType.IsGenericType ||
                    m_BufferData.FieldType.GetGenericTypeDefinition() != typeof(NativeList<>))
                    throw new InvalidOperationException("Unexpected area-buffer API.");

                Type nativeTriangle = m_BufferData.FieldType.GetGenericArguments()[0];
                // Guard every field type, offset and full size; do not guess if the game layout changes.
                FieldInfo[] mirrorFields = typeof(NativeTriangle).GetFields(fields);
                if (nativeTriangle.GetFields(fields).Length != mirrorFields.Length ||
                    Marshal.SizeOf(nativeTriangle) != Marshal.SizeOf(typeof(NativeTriangle)))
                    throw new InvalidOperationException("Unexpected triangle size/fields.");
                foreach (FieldInfo field in mirrorFields)
                {
                    FieldInfo? actual = nativeTriangle.GetField(field.Name, fields);
                    if (actual == null || actual.FieldType != field.FieldType ||
                        Marshal.OffsetOf(nativeTriangle, field.Name) != Marshal.OffsetOf(typeof(NativeTriangle), field.Name))
                        throw new InvalidOperationException("Unexpected triangle field: " + field.Name);
                }

                MethodInfo reader = typeof(DistrictAreaColorSystem).GetMethod(
                    nameof(ReadNativeList), BindingFlags.Static | BindingFlags.NonPublic)
                    ?? throw new InvalidOperationException("Missing list reader.");
                m_ReadBuffer = (Func<object, NativeArray<NativeTriangle>>)reader.MakeGenericMethod(nativeTriangle)
                    .CreateDelegate(typeof(Func<object, NativeArray<NativeTriangle>>));
#if DEBUG
                CS2Shared.RiverMochi.LogUtils.Info($"[DistrictAreas] Native triangle layout verified: {Marshal.SizeOf(nativeTriangle)} bytes.");
#endif
            }
            catch (Exception ex)
            {
                m_LayoutUnsupported = true;
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictAreas] Area coloring disabled: {ex}");
            }
        }

        // Kept out of OnCreate: SystemAPI regenerates its containing method without the
        // nullable context, and OnCreate uses nullable reflection types.
        private EntityQuery CreateColorQuery()
        {
            return SystemAPI.QueryBuilder()
                .WithAll<HCDistrictColor>()
                .WithNone<Deleted, Temp>()
                .Build();
        }

        // Alias vanilla storage only until its normal upload. Never dispose or retain it.
        private static NativeArray<NativeTriangle> ReadNativeList<T>(object boxed) where T : unmanaged
        {
            NativeList<T> list = (NativeList<T>)boxed;
            if (!list.IsCreated) return default;
            if (UnsafeUtility.SizeOf<T>() != UnsafeUtility.SizeOf<NativeTriangle>())
                throw new InvalidOperationException("Native triangle element size mismatch.");
            return list.AsArray().Reinterpret<NativeTriangle>(UnsafeUtility.SizeOf<T>());
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            m_Ready = false;
            m_Failed = false;
            m_Ranges.Clear();
#if DEBUG
            m_Reported = false;
#endif
            Array.Clear(m_MismatchRetries, 0, m_MismatchRetries.Length);
            Array.Clear(m_LastMismatchTime, 0, m_LastMismatchTime.Length);
            Array.Clear(m_MismatchPending, 0, m_MismatchPending.Length);
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            m_Ready = mode == GameMode.Game;

            // Saved colors are applied on the next vanilla buffer upload, so request one.
            if (!m_Ready)
            {
                return;
            }

            foreach (AreaType type in m_Types)
            {
                bool park = type == AreaType.OverlayDistrict;
                HoverColorsSettings? settings = Mod.Settings;
                float fill = park ? settings?.ParkDistrictFillOpacityOverride ?? -1f : settings?.DistrictFillOpacityOverride ?? -1f;
                float edge = park ? settings?.ParkDistrictBorderOpacityOverride ?? -1f : settings?.DistrictBorderOpacityOverride ?? -1f;
                if (HasOverrides((int)type) || fill >= 0f || edge >= 0f)
                {
                    m_AreaBuffer.SetAreaTypeDirty(type);
                }
            }
        }

        private bool IsPark(Entity entity) => EntityManager.HasComponent<LeisureDistrict>(entity);
        private bool IsEditable(Entity entity) => entity != Entity.Null && EntityManager.Exists(entity) &&
            EntityManager.HasComponent<Area>(entity) && !EntityManager.HasComponent<Temp>(entity) &&
            !EntityManager.HasComponent<Deleted>(entity) &&
            (EntityManager.HasComponent<District>(entity) || IsPark(entity));

        private bool TryGetAreaColor(Entity entity, out Color32 color)
        {
            color = default;
            if (!SystemAPI.HasComponent<HCDistrictColor>(entity))
            {
                return false;
            }

            HCDistrictColor data = SystemAPI.GetComponent<HCDistrictColor>(entity);
            color = data.m_Area;
            return data.HasArea;
        }

        // Writes one district's area color, keeping its name color. A default color removes it.
        private bool StoreAreaColor(Entity entity, Color32 color)
        {
            HCDistrictColor data = SystemAPI.HasComponent<HCDistrictColor>(entity)
                ? SystemAPI.GetComponent<HCDistrictColor>(entity)
                : default;
            if (HCDistrictColor.Same(data.m_Area, color))
            {
                return false;
            }

            data.m_Area = color;
            HCDistrictColor.Store(EntityManager, entity, data);
            return true;
        }

        internal bool HasOverride(Entity entity) => TryGetAreaColor(entity, out _);

        internal bool HasOverrides(int type)
        {
            bool park = type == (int)AreaType.OverlayDistrict;
            if (park && m_CityColors.IsSet(HCDistrictCityColors.Slot.ParkArea))
            {
                return true;
            }

            using NativeArray<Entity> entities = m_ColorQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in entities)
            {
                if (IsPark(entity) == park && HasOverride(entity))
                {
                    return true;
                }
            }

            return false;
        }

        internal Color GetColor(Entity entity, bool global)
        {
            bool park = IsPark(entity);
            if (!global && TryGetAreaColor(entity, out Color32 color)) return color;
            if (park)
            {
                return m_CityColors.TryGet(HCDistrictCityColors.Slot.ParkArea, out Color32 parkColor)
                    ? parkColor
                    : GetPrefabColors(entity).m_FillColor;
            }

            if (m_CityColors.TryGet(HCDistrictCityColors.Slot.DistrictArea, out Color32 districtColor))
            {
                Color opaque = districtColor;
                opaque.a = 1f;
                return opaque;
            }

            return DistrictColorSystem.CapturedDistrictFillColor;
        }

        // The "All districts" / "All parks" swatch: this city's color, or vanilla.
        internal Color GetGlobalColor(AreaType type, Game.Prefabs.AreaColorData defaults)
        {
            if (m_CityColors.TryGet(HCDistrictCityColors.AreaSlot(type), out Color32 color)) return color;
            if (type == AreaType.OverlayDistrict) return defaults.m_FillColor;
            Color result = DistrictColorSystem.CapturedDistrictFillColor;
            result.a = DistrictColorSystem.CapturedDistrictSelectionEdgeColor.a;
            return result;
        }

        internal Game.Prefabs.AreaColorData GetPrefabColors(Entity entity)
        {
            if (entity == Entity.Null || !EntityManager.Exists(entity)) return Game.Prefabs.AreaColorData.GetDefaults();
            if (EntityManager.HasComponent<Game.Prefabs.AreaColorData>(entity))
                return EntityManager.GetComponentData<Game.Prefabs.AreaColorData>(entity);
            if (EntityManager.HasComponent<Game.Prefabs.PrefabRef>(entity))
            {
                Entity prefab = EntityManager.GetComponentData<Game.Prefabs.PrefabRef>(entity).m_Prefab;
                if (EntityManager.Exists(prefab) && EntityManager.HasComponent<Game.Prefabs.AreaColorData>(prefab))
                    return EntityManager.GetComponentData<Game.Prefabs.AreaColorData>(prefab);
            }
            return Game.Prefabs.AreaColorData.GetDefaults();
        }

        private static bool Valid(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
        internal void SetColor(Entity entity, float r, float g, float b)
        {
            if (!Available || !IsEditable(entity) || !Valid(r) || !Valid(g) || !Valid(b)) return;
            Color32 color = new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            if (StoreAreaColor(entity, color))
            {
                m_AreaBuffer.SetAreaTypeDirty(IsPark(entity) ? AreaType.OverlayDistrict : AreaType.District);
            }
        }

        internal void ResetColor(Entity entity)
        {
            if (HasOverride(entity) && StoreAreaColor(entity, default))
            {
                m_AreaBuffer.SetAreaTypeDirty(IsPark(entity) ? AreaType.OverlayDistrict : AreaType.District);
            }
        }

        internal void ApplyAllColor(int type)
        {
            ClearIndividualAreaColors(type);
        }

        private void ClearIndividualAreaColors(int type)
        {
            if (type != (int)AreaType.District && type != (int)AreaType.OverlayDistrict) return;
            bool park = type == (int)AreaType.OverlayDistrict;
            bool changed = false;
            using (NativeArray<Entity> entities = m_ColorQuery.ToEntityArray(Allocator.Temp))
            {
                foreach (Entity entity in entities)
                {
                    if (IsPark(entity) == park)
                    {
                        changed |= StoreAreaColor(entity, default);
                    }
                }
            }

            if (changed)
            {
                m_AreaBuffer.SetAreaTypeDirty((AreaType)type);
            }
        }

        internal void ResetAll(int type)
        {
            if (type != (int)AreaType.District && type != (int)AreaType.OverlayDistrict) return;
            ClearIndividualAreaColors(type);
            m_CityColors.ResetToVanilla(HCDistrictCityColors.AreaSlot((AreaType)type));
        }

        internal void SetParkColor(float r, float g, float b)
        {
            if (!Available || !Valid(r) || !Valid(g) || !Valid(b)) return;
            Color32 color = new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            DistrictNameColorSystem? names = World.GetExistingSystemManaged<DistrictNameColorSystem>();
            Entity prefab = names != null ? names.DefaultPrefab(AreaType.OverlayDistrict) : Entity.Null;
            Color32 shown = GetGlobalColor(AreaType.OverlayDistrict, GetPrefabColors(prefab));
            shown.a = 255;

            // Re-sending the shown color is not a choice, so it must not replace the preference.
            // Individually colored parks keep their colors.
            if (!HCDistrictColor.Same(shown, color))
            {
                m_CityColors.Set(HCDistrictCityColors.Slot.ParkArea, color);
            }
        }

        internal void Randomize(int type)
        {
            if (!Available || (type != (int)AreaType.District && type != (int)AreaType.OverlayDistrict)) return;
            Array data = (Array)m_AreaData.GetValue(m_AreaBuffer)!;
            object layer = data.GetValue(type)!;
            EntityQuery query = (EntityQuery)m_Query.GetValue(layer)!;
            Color32[] palette =
            {
                new(110, 231, 224, 255), new(255, 183, 109, 255),
                new(255, 159, 189, 255), new(179, 219, 123, 255),
                new(170, 194, 255, 255), new(224, 174, 255, 255),
                new(112, 204, 255, 255), new(255, 223, 120, 255),
                new(255, 155, 142, 255)
            };
            for (int i = palette.Length - 1; i > 0; i--)
            {
                int j = m_Random.Next(i + 1);
                Color32 swap = palette[i];
                palette[i] = palette[j];
                palette[j] = swap;
            }
            int index = 0;
            bool changed = false;
            using (NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp))
            {
                // Bounds are a cheap approximation of neighbors. No polygon scans or
                // tracking; cap the pairwise work and reuse the existing shuffled palette.
                bool checkNeighbors = entities.Length <= 512;
                List<(Bounds3 bounds, Color32 color)> assigned = new();
                foreach (Entity entity in entities)
                {
                    if (!IsEditable(entity) || IsPark(entity) != (type == (int)AreaType.OverlayDistrict)) continue;
                    int start = index++ % palette.Length;
                    Color32 color = palette[start];
                    if (checkNeighbors && EntityManager.HasComponent<Geometry>(entity))
                    {
                        Bounds3 bounds = EntityManager.GetComponentData<Geometry>(entity).m_Bounds;
                        int bestScore = -1;
                        for (int i = 0; i < palette.Length; i++)
                        {
                            Color32 candidate = palette[(start + i) % palette.Length];
                            int score = int.MaxValue;
                            foreach ((Bounds3 other, Color32 previous) in assigned)
                            {
                                if (bounds.min.x > other.max.x + 2f || bounds.max.x + 2f < other.min.x ||
                                    bounds.min.z > other.max.z + 2f || bounds.max.z + 2f < other.min.z) continue;
                                int dr = candidate.r - previous.r;
                                int dg = candidate.g - previous.g;
                                int db = candidate.b - previous.b;
                                score = Math.Min(score, dr * dr + dg * dg + db * db);
                            }
                            if (score > bestScore)
                            {
                                bestScore = score;
                                color = candidate;
                            }
                            if (score == int.MaxValue) break;
                        }
                        assigned.Add((bounds, color));
                    }
                    changed |= StoreAreaColor(entity, color);
                }
            }
            if (changed)
            {
                m_AreaBuffer.SetAreaTypeDirty((AreaType)type);
            }
        }

        // Restores visuals only. Saved district colors stay on their entities.
        internal void RestoreVanilla()
        {
            m_Ready = false;
            m_AreaBuffer.SetAreaTypeDirty(AreaType.District);
            m_AreaBuffer.SetAreaTypeDirty(AreaType.OverlayDistrict);
        }

        protected override void OnUpdate()
        {
            if (!Available || m_RenderingSystem.hideOverlay) return;
            HoverColorsSettings? settings = Mod.Settings;
            float cityFill = settings?.DistrictFillOpacityOverride ?? -1f;
            float cityEdge = settings?.DistrictBorderOpacityOverride ?? -1f;
            float parkFill = settings?.ParkDistrictFillOpacityOverride ?? -1f;
            float parkEdge = settings?.ParkDistrictBorderOpacityOverride ?? -1f;
            if (m_ColorQuery.IsEmptyIgnoreFilter && !m_CityColors.IsSet(HCDistrictCityColors.Slot.ParkArea) &&
                cityFill < 0f && cityEdge < 0f && parkFill < 0f && parkEdge < 0f) return;
            try
            {
                AreaTypeMask visible = m_AreaBuffer.infoviewAreas | m_AreaBuffer.districtVisibilityAreas;
                if (m_ToolSystem.activeTool != null) visible |= m_ToolSystem.activeTool.requireAreas;
                if ((visible & (AreaUtils.GetTypeMask(AreaType.District) | AreaUtils.GetTypeMask(AreaType.OverlayDistrict))) == AreaTypeMask.None) return;
                m_Selected.Clear();
                if (!m_SelectionQuery.IsEmptyIgnoreFilter)
                {
                    Entity selected = m_SelectionQuery.GetSingletonEntity();
                    foreach (SelectionElement element in EntityManager.GetBuffer<SelectionElement>(selected, true))
                        m_Selected.Add(element.m_Entity);
                }
                Array data = (Array)m_AreaData.GetValue(m_AreaBuffer)!;
                foreach (AreaType type in m_Types)
                {
                    bool park = type == AreaType.OverlayDistrict;
                    float fill = park ? parkFill : cityFill;
                    float edge = park ? parkEdge : cityEdge;
                    if (((uint)visible & (1u << (int)type)) == 0) continue;
                    object layer = data.GetValue((int)type)!;
                    if ((bool)m_DataDirty.GetValue(layer)! || !(bool)m_Dirty.GetValue(layer)!) continue;
                    // Scans the colored districts, so only reached when a buffer is awaiting upload.
                    if (!HasOverrides((int)type) && !(fill >= 0f || (park && edge >= 0f))) continue;
                    ((JobHandle)m_Dependencies.GetValue(layer)!).Complete();
                    NativeArray<NativeTriangle> triangles = m_ReadBuffer(m_BufferData.GetValue(layer)!);
                    if (!triangles.IsCreated || triangles.Length == 0) continue;
                    EntityQuery query = (EntityQuery)m_Query.GetValue(layer)!;
                    int retryIndex = park ? 1 : 0;
                    float now = UnityEngine.Time.unscaledTime;
                    if (!m_MismatchPending[retryIndex] && now - m_LastMismatchTime[retryIndex] >= kMismatchRecoveryQuietSeconds)
                        m_MismatchRetries[retryIndex] = 0;
                    if (!BuildRanges(type, query, triangles, fill, edge, m_MismatchRetries[retryIndex] <= kMaxMismatchRetries))
                    {
                        m_MismatchPending[retryIndex] = true;
                        m_LastMismatchTime[retryIndex] = now;
                        if (m_MismatchRetries[retryIndex] < kMaxMismatchRetries)
                        {
                            m_MismatchRetries[retryIndex]++;
#if DEBUG
                            CS2Shared.RiverMochi.LogUtils.Info($"[DistrictAreas] {type}: native area range mismatch ({m_MismatchDetail}); requesting rebuild {m_MismatchRetries[retryIndex]}/{kMaxMismatchRetries}.");
#endif
                            m_AreaBuffer.SetAreaTypeDirty(type);
                        }
                        else if (m_MismatchRetries[retryIndex] == kMaxMismatchRetries)
                        {
                            m_MismatchRetries[retryIndex]++;
                            CS2Shared.RiverMochi.LogUtils.WarnOnce($"district-area-range-{type}",
                                () => $"[DistrictAreas] {type}: recovery exhausted; keeping vanilla buffer until the next rebuild.");
                        }
                        continue;
                    }
#if DEBUG
                    if (m_MismatchPending[retryIndex])
                        CS2Shared.RiverMochi.LogUtils.Info($"[DistrictAreas] {type}: native mapping recovered; {triangles.Length} triangles validated after {Math.Min(m_MismatchRetries[retryIndex], kMaxMismatchRetries)} rebuild requests.");
#endif
                    m_MismatchPending[retryIndex] = false;
                    // No writes until the entire native mapping passed validation.
#if DEBUG
                    int count = 0;
#endif
                    foreach (Range range in m_Ranges)
                    {
                        if (!range.Recolor && range.FillAlpha < 0f && range.EdgeAlpha < 0f) continue;
                        for (int i = range.Start; i < range.End; i++)
                        {
                            NativeTriangle triangle = triangles[i];
                            if (triangle.m_Highlight != 0f) continue;
                            if (range.Recolor)
                            {
                                triangle.m_FillColor.x = range.Target.r;
                                triangle.m_FillColor.y = range.Target.g;
                                triangle.m_FillColor.z = range.Target.b;
                                triangle.m_EdgeColor.x = range.Target.r;
                                triangle.m_EdgeColor.y = range.Target.g;
                                triangle.m_EdgeColor.z = range.Target.b;
                            }
                            if (range.FillAlpha >= 0f) triangle.m_FillColor.w = range.FillAlpha;
                            if (range.EdgeAlpha >= 0f) triangle.m_EdgeColor.w = Mathf.Clamp01(triangle.m_EdgeColor.w * range.EdgeAlpha);
                            triangles[i] = triangle;
#if DEBUG
                            count++;
#endif
                        }
                    }
#if DEBUG
                    if (!m_Reported && count > 0)
                    {
                        m_Reported = true;
                        CS2Shared.RiverMochi.LogUtils.Info($"[DistrictAreas] {type}: recolored {count}/{triangles.Length} native triangles.");
                    }
#endif
                }
            }
            catch (Exception ex)
            {
                m_Failed = true;
                m_AreaBuffer.SetAreaTypeDirty(AreaType.District);
                m_AreaBuffer.SetAreaTypeDirty(AreaType.OverlayDistrict);
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictAreas] Native coloring disabled: {ex}");
            }
        }

        private bool BuildRanges(AreaType type, EntityQuery query, NativeArray<NativeTriangle> triangles, float fill, float edge, bool reportMismatch)
        {
            m_Ranges.Clear();
            int index = 0;
            bool park = type == AreaType.OverlayDistrict;
            EntityTypeHandle handle = GetEntityTypeHandle();
            using (NativeArray<ArchetypeChunk> chunks = query.ToArchetypeChunkArray(Allocator.Temp))
            {
                foreach (ArchetypeChunk chunk in chunks)
                {
                    foreach (Entity entity in chunk.GetNativeArray(handle))
                    {
                        if (EntityManager.HasComponent<Hidden>(entity) || EntityManager.HasComponent<HiddenInInfoview>(entity) ||
                            (EntityManager.GetComponentData<Area>(entity).m_Flags & AreaFlags.Slave) != 0) continue;
                        bool temp = EntityManager.HasComponent<Temp>(entity);
                        if (temp && (EntityManager.GetComponentData<Temp>(entity).m_Flags & TempFlags.Hidden) != 0) continue;
                        DynamicBuffer<Triangle> source = EntityManager.GetBuffer<Triangle>(entity, true);
                        if (source.Length > triangles.Length - index)
                        {
#if DEBUG
                            if (reportMismatch) m_MismatchDetail = $"range overflow: entity={entity}, start={index}, source={source.Length}, native={triangles.Length}, temp={temp}";
#endif
                            return false;
                        }
                        int start = index;
                        DynamicBuffer<Node> nodes = EntityManager.GetBuffer<Node>(entity, true);
                        foreach (Triangle triangle in source)
                        {
                            Triangle3 points = AreaUtils.GetTriangle3(nodes, triangle);
                            NativeTriangle actual = triangles[index++];
                            if (!actual.m_APos.Equals((Vector3)points.a) ||
                                !actual.m_BPos.Equals((Vector3)points.b) ||
                                !actual.m_CPos.Equals((Vector3)points.c))
                            {
#if DEBUG
                                if (reportMismatch) m_MismatchDetail = $"vertex mismatch: entity={entity}, index={index - 1}, native={triangles.Length}, temp={temp}, expected=({points.a}, {points.b}, {points.c}), actual=({actual.m_APos}, {actual.m_BPos}, {actual.m_CPos})";
#endif
                                return false;
                            }
                        }
                        // Keep temporary previews and native selection highlight intact.
                        if (temp || m_Selected.Contains(entity) || !IsEditable(entity) || (park && !IsPark(entity))) continue;
                        bool recolor = TryGetAreaColor(entity, out Color32 stored);
                        Color target = stored;
                        if (!recolor && park &&
                            m_CityColors.TryGet(HCDistrictCityColors.Slot.ParkArea, out Color32 parkColor))
                        {
                            target = parkColor;
                            recolor = true;
                        }
                        // Fill uses absolute post-dimming alpha; stored units retain legacy compatibility.
                        // Park edge alpha retains its existing prefab-relative behavior.
                        float fa = fill >= 0f ? Mathf.Clamp01(fill * 0.25f) : -1f, ea = -1f;
                        if (park && (fill >= 0f || edge >= 0f))
                        {
                            Game.Prefabs.AreaColorData colors = GetPrefabColors(entity);

                            if (edge >= 0f && colors.m_EdgeColor.a != 0) ea = Mathf.Clamp01(edge) * 255f / colors.m_EdgeColor.a;
                        }
                        if (recolor || fa >= 0f || ea >= 0f)
                            m_Ranges.Add(new Range { Start = start, End = index, Target = target.linear,
                                Recolor = recolor, FillAlpha = fa, EdgeAlpha = ea });
                    }
                }
            }
            if (index == triangles.Length) return true;
#if DEBUG
            if (reportMismatch) m_MismatchDetail = $"triangle count mismatch: mapped={index}, native={triangles.Length}";
#endif
            return false;
        }
    }
}
