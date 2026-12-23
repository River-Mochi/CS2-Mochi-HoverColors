// <copyright file="DistrictColorSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Systems/Rendering/DistrictColorSystem.cs
// Purpose: Applies player's District overlay color/opacity to the vanilla District area prefab.
//
// Prefab data here:
//   Districts are rendered through Game.Prefabs.AreaColorData on the default District prefab entity.
//   AreaBufferSystem reads those prefab fill + edge colors while rebuilding the overlay
//   buffer, so we write prefab-side colors and then mark live District area entities Updated.
//   Important: do not query every prefab with DistrictData. Custom assets can define their
//   own district-like area prefabs, so we now target the exact vanilla District Area prefab ID.

namespace HoverColors.Systems
{
    using Colossal.Serialization.Entities;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Common;
    using Game.Prefabs;

    using Unity.Entities;
    using UnityEngine;
    using AreaComponent = Game.Areas.Area;
    using AreaNode = Game.Areas.Node;
    using AreaTriangle = Game.Areas.Triangle;
    using DistrictComponent = Game.Areas.District;
    using PrefabAreaColorData = Game.Prefabs.AreaColorData;

    public partial class DistrictColorSystem : GameSystemBase
    {
        private static readonly PrefabID s_VanillaDistrictPrefabId =
            new(nameof(DistrictPrefab), "District Area");

        private static readonly Color s_FallbackDistrictFill = new(128f / 255f, 128f / 255f, 128f / 255f, 64f / 255f);
        private static readonly Color s_FallbackDistrictEdge = new(128f / 255f, 128f / 255f, 128f / 255f, 128f / 255f);
        private static readonly Color s_FallbackDistrictSelectionFill = new(128f / 255f, 128f / 255f, 128f / 255f, 128f / 255f);
        private static readonly Color s_FallbackDistrictSelectionEdge = new(128f / 255f, 128f / 255f, 128f / 255f, 1f);

        public static Color CapturedDistrictFillColor { get; private set; } = s_FallbackDistrictFill;
        public static Color CapturedDistrictEdgeColor { get; private set; } = s_FallbackDistrictEdge;
        private static Color CapturedDistrictSelectionFillColor { get; set; } = s_FallbackDistrictSelectionFill;
        internal static Color CapturedDistrictSelectionEdgeColor { get; set; } = s_FallbackDistrictSelectionEdge;
        public static bool HasCapturedDistrictDefaults { get; private set; }

        private PrefabSystem? m_PrefabSystem;
        private HCDistrictCityColors m_CityColors = null!;
        private EntityQuery m_DistrictAreaQuery;
        private Entity m_DefaultDistrictPrefab;

        private bool m_CaptureLogged;
        private bool m_Applied;
        private bool m_LastEnabled;
        private float m_LastR;
        private float m_LastG;
        private float m_LastB;
        private float m_LastA;
        private float m_LastFillOpacity;
        private float m_LastBorderOpacity;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_PrefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();
            m_CityColors = World.GetOrCreateSystemManaged<HCDistrictCityColors>();
            m_DistrictAreaQuery = SystemAPI.QueryBuilder()
                .WithAll<AreaComponent, DistrictComponent, AreaNode, AreaTriangle>()
                .WithNone<Deleted>()
                .Build();

            Enabled = true;
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);
            m_DefaultDistrictPrefab = Entity.Null;
            m_Applied = false;
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            m_Applied = false;
        }

        protected override void OnUpdate()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null)
            {
                return;
            }

            TryCaptureDefaults();
            if (!TryGetDefaultDistrictPrefab(out _))
            {
                return;
            }

            bool enabled = m_CityColors.TryGet(HCDistrictCityColors.Slot.DistrictArea, out Color32 stored);
            Color city = stored;
            float r = enabled ? city.r : CapturedDistrictFillColor.r;
            float g = enabled ? city.g : CapturedDistrictFillColor.g;
            float b = enabled ? city.b : CapturedDistrictFillColor.b;
            float a = enabled ? city.a : CapturedDistrictSelectionEdgeColor.a;

            float fillOpacity = settings.DistrictFillOpacityOverride;
            float borderOpacity = settings.DistrictBorderOpacityOverride;
            if (m_Applied
                && enabled == m_LastEnabled
                && ApproximatelyEqual(r, m_LastR)
                && ApproximatelyEqual(g, m_LastG)
                && ApproximatelyEqual(b, m_LastB)
                && ApproximatelyEqual(a, m_LastA)
                && ApproximatelyEqual(fillOpacity, m_LastFillOpacity)
                && ApproximatelyEqual(borderOpacity, m_LastBorderOpacity))
            {
                return;
            }

            Color customColor = new(r, g, b, a);
            Color fill = enabled ? customColor : CapturedDistrictFillColor;
            Color edge = enabled ? customColor : CapturedDistrictEdgeColor;
            fill.a = fillOpacity >= 0f ? Mathf.Clamp01(fillOpacity) : CapturedDistrictFillColor.a;
            edge.a = borderOpacity >= 0f ? Mathf.Clamp01(borderOpacity) : CapturedDistrictEdgeColor.a;

            // AreaBorderRenderSystem draws a second native selection/hover stroke.
            // Shared picker alpha controls the native hover/selection edge, independently
            // of the normal fill and outline steppers.
            Color selectionFill = enabled ? customColor : CapturedDistrictSelectionFillColor;
            Color selectionEdge = enabled ? customColor : CapturedDistrictSelectionEdgeColor;
            selectionFill.a = fillOpacity >= 0f ? Mathf.Clamp01(fillOpacity) : CapturedDistrictSelectionFillColor.a;
            selectionEdge.a = enabled ? a : CapturedDistrictSelectionEdgeColor.a;
            ApplyDistrictColors(fill, edge, selectionFill, selectionEdge);
            MarkDistrictAreasUpdated();

            m_LastEnabled = enabled;
            m_LastR = r;
            m_LastG = g;
            m_LastB = b;
            m_LastA = a;
            m_LastFillOpacity = fillOpacity;
            m_LastBorderOpacity = borderOpacity;
            m_Applied = true;
        }

        private void TryCaptureDefaults()
        {
            if (HasCapturedDistrictDefaults || !TryGetDefaultDistrictPrefab(out Entity prefabEntity))
            {
                return;
            }

            if (m_PrefabSystem != null
                && m_PrefabSystem.TryGetPrefab(prefabEntity, out PrefabBase prefabBase)
                && prefabBase is AreaPrefab areaPrefab)
            {
                CapturedDistrictFillColor = areaPrefab.m_Color;
                CapturedDistrictEdgeColor = areaPrefab.m_EdgeColor;
                CapturedDistrictSelectionFillColor = areaPrefab.m_SelectionColor;
                CapturedDistrictSelectionEdgeColor = areaPrefab.m_SelectionEdgeColor;
                HasCapturedDistrictDefaults = true;
            }
            else
            {
                PrefabAreaColorData colorData = EntityManager.GetComponentData<PrefabAreaColorData>(prefabEntity);
                CapturedDistrictFillColor = colorData.m_FillColor;
                CapturedDistrictEdgeColor = colorData.m_EdgeColor;
                CapturedDistrictSelectionFillColor = colorData.m_SelectionFillColor;
                CapturedDistrictSelectionEdgeColor = colorData.m_SelectionEdgeColor;
                HasCapturedDistrictDefaults = true;
            }

            if (!m_CaptureLogged && HasCapturedDistrictDefaults)
            {
                m_CaptureLogged = true;
#if DEBUG
                LogUtils.Info(() => $"{Mod.ModTag} Captured vanilla District fill color: " +
                    $"RGBA=({CapturedDistrictFillColor.r:F3}, {CapturedDistrictFillColor.g:F3}, " +
                    $"{CapturedDistrictFillColor.b:F3}, {CapturedDistrictFillColor.a:F3}); edge " +
                    $"RGBA=({CapturedDistrictEdgeColor.r:F3}, {CapturedDistrictEdgeColor.g:F3}, " +
                    $"{CapturedDistrictEdgeColor.b:F3}, {CapturedDistrictEdgeColor.a:F3}); selection fill " +
                    $"RGBA=({CapturedDistrictSelectionFillColor.r:F3}, {CapturedDistrictSelectionFillColor.g:F3}, " +
                    $"{CapturedDistrictSelectionFillColor.b:F3}, {CapturedDistrictSelectionFillColor.a:F3}); selection edge " +
                    $"RGBA=({CapturedDistrictSelectionEdgeColor.r:F3}, {CapturedDistrictSelectionEdgeColor.g:F3}, " +
                    $"{CapturedDistrictSelectionEdgeColor.b:F3}, {CapturedDistrictSelectionEdgeColor.a:F3})");
#endif
            }
        }

        private void ApplyDistrictColors(
            Color fillColor,
            Color edgeColor,
            Color selectionFillColor,
            Color selectionEdgeColor)
        {
            if (!TryGetDefaultDistrictPrefab(out Entity prefabEntity))
            {
                return;
            }

            PrefabAreaColorData data = EntityManager.GetComponentData<PrefabAreaColorData>(prefabEntity);

            // AreaBufferSystem consumes these colors for the District fill and its mesh edge.
            // The editable boundary with joint dots is drawn separately by AreaBorderRenderSystem.
            data.m_FillColor = fillColor;
            data.m_EdgeColor = edgeColor;
            data.m_SelectionFillColor = selectionFillColor;
            data.m_SelectionEdgeColor = selectionEdgeColor;
            EntityManager.SetComponentData(prefabEntity, data);
        }

        private void MarkDistrictAreasUpdated()
        {
            if (m_DistrictAreaQuery.IsEmptyIgnoreFilter)
            {
                return;
            }

            // AreaBufferSystem uses this exact signal when district display needs rebuilding
            // (for example on localization/name changes), so this uses same safe vanilla path.
            EntityManager.AddComponent<Updated>(m_DistrictAreaQuery);
        }

        internal bool TryGetDefaultDistrictPrefab(out Entity prefabEntity)
        {
            prefabEntity = Entity.Null;
            if (m_DefaultDistrictPrefab != Entity.Null
                && EntityManager.Exists(m_DefaultDistrictPrefab)
                && EntityManager.HasComponent<PrefabAreaColorData>(m_DefaultDistrictPrefab)
                && EntityManager.HasComponent<DistrictData>(m_DefaultDistrictPrefab))
            {
                prefabEntity = m_DefaultDistrictPrefab;
                return true;
            }

            m_DefaultDistrictPrefab = Entity.Null;
            if (m_PrefabSystem == null
                || !m_PrefabSystem.TryGetPrefab(s_VanillaDistrictPrefabId, out PrefabBase prefabBase)
                || !m_PrefabSystem.TryGetEntity(prefabBase, out Entity candidate)
                || candidate == Entity.Null
                || !EntityManager.Exists(candidate)
                || !EntityManager.HasComponent<PrefabAreaColorData>(candidate)
                || !EntityManager.HasComponent<DistrictData>(candidate))
            {
                return false;
            }

            m_DefaultDistrictPrefab = candidate;
            prefabEntity = candidate;
            return true;
        }

        private static bool ApproximatelyEqual(float a, float b)
        {
            return Mathf.Abs(a - b) < 0.0005f;
        }
    }
}
