// <copyright file="AreaToolOverlaySystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Systems/Rendering/AreaToolOverlaySystem.cs
// Purpose: One owner for Area-tool overlay suppression (Surface, Extractor and districts).

namespace HoverColors.Systems
{
    using System;
    using System.Reflection;
    using Colossal.Serialization.Entities;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Areas;
    using Game.City;
    using Game.SceneFlow;
    using Game.Simulation;
    using Game.Tools;
    using Unity.Entities;

    public partial class AreaToolOverlaySystem : GameSystemBase
    {
        private static readonly PropertyInfo? s_RequireAreasProperty =
            typeof(ToolBaseSystem).GetProperty(
                nameof(ToolBaseSystem.requireAreas),
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private ToolSystem? m_ToolSystem;
        private AreaToolSystem? m_AreaToolSystem;
        private AreaTypeMask m_OriginalMask;
        private AreaTypeMask m_LastSuppressedMask;
        private bool m_HasSuppressedMask;
        private CitySystem m_CitySystem = null!;
        private Entity m_ObservedCity;
        private AreaTypeMask m_LastVisibleDistricts;
        private AreaTypeMask m_ExplicitlyHiddenDistricts;

        public static bool SuppressSurfaceToolAreas { get; private set; }
        public static bool SuppressSpecializedIndustryToolAreas { get; private set; }

        public static void ToggleSurfaceSuppression()
        {
            SuppressSurfaceToolAreas = !SuppressSurfaceToolAreas;
        }

        public static void SetSurfaceSuppression(bool enabled)
        {
            SuppressSurfaceToolAreas = enabled;
        }

        public static void ToggleSpecializedIndustrySuppression()
        {
            SuppressSpecializedIndustryToolAreas = !SuppressSpecializedIndustryToolAreas;
        }

        public static void SetSpecializedIndustrySuppression(bool enabled)
        {
            SuppressSpecializedIndustryToolAreas = enabled;
        }

        protected override void OnCreate()
        {
            base.OnCreate();

            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_AreaToolSystem = World.GetOrCreateSystemManaged<AreaToolSystem>();
            m_CitySystem = World.GetOrCreateSystemManaged<CitySystem>();
            Enabled = true;
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            RestoreIfNeeded();
            ResetDistrictVisibility();
        }

        protected override void OnDestroy()
        {
            RestoreIfNeeded();
            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            if (!IsInGameOrEditor() || m_ToolSystem == null || m_AreaToolSystem == null)
            {
                RestoreIfNeeded();
                ResetDistrictVisibility();
                return;
            }

            // Observe native SIP changes even while HC is closed. Only two city settings.
            ObserveDistrictVisibility();
            bool activeAreaTool = ReferenceEquals(m_ToolSystem.activeTool, m_AreaToolSystem);
            AreaTypeMask suppressMask = GetSuppressMask();
            if (suppressMask == AreaTypeMask.None || !activeAreaTool)
            {
                RestoreIfNeeded();
                return;
            }

            // A show action must restore its bit even if another overlay remains suppressed.
            if (m_HasSuppressedMask && (m_LastSuppressedMask & ~suppressMask) != AreaTypeMask.None)
            {
                RestoreIfNeeded();
            }

            AreaTypeMask current = m_AreaToolSystem.requireAreas;
            if (m_HasSuppressedMask && current != (m_OriginalMask & ~m_LastSuppressedMask))
            {
                // Selected Area prefab changed; drop stale restore data before applying a new mask.
                m_HasSuppressedMask = false;
                m_LastSuppressedMask = AreaTypeMask.None;
            }

            AreaTypeMask applicableMask = current & suppressMask;
            if (applicableMask == AreaTypeMask.None)
            {
                return;
            }

            m_OriginalMask = current;
            m_LastSuppressedMask = applicableMask;
            AreaTypeMask stripped = current & ~applicableMask;
            if (SetRequireAreas(m_AreaToolSystem, stripped))
            {
                m_HasSuppressedMask = true;
            }
        }

        private void RestoreIfNeeded()
        {
            if (!m_HasSuppressedMask || m_AreaToolSystem == null)
            {
                m_HasSuppressedMask = false;
                return;
            }

            AreaTypeMask current = m_AreaToolSystem.requireAreas;
            AreaTypeMask expected = m_OriginalMask & ~m_LastSuppressedMask;
            if (current == expected)
            {
                SetRequireAreas(m_AreaToolSystem, m_OriginalMask);
            }

            m_HasSuppressedMask = false;
            m_LastSuppressedMask = AreaTypeMask.None;
        }

        // Native defaults are OFF, but vanilla shows the active Area prefab anyway.
        // Only an explicit hide action suppresses that tool request for this city session.
        private void ObserveDistrictVisibility()
        {
            Entity city = m_CitySystem.City;
            if (GameManager.instance?.gameMode != GameMode.Game || city == Entity.Null
                || !EntityManager.Exists(city) || !EntityManager.HasBuffer<DistrictVisibilitySetting>(city))
            {
                ResetDistrictVisibility();
                return;
            }

            DynamicBuffer<DistrictVisibilitySetting> buffer = EntityManager.GetBuffer<DistrictVisibilitySetting>(city, true);
            AreaTypeMask visible = AreaTypeMask.None;
            if (DistrictVisibilityUtils.GetSetting(buffer, DistrictVisibilityType.CityDistrict).m_AreaVisible)
                visible |= AreaTypeMask.Districts;
            if (DistrictVisibilityUtils.GetSetting(buffer, DistrictVisibilityType.LeisureDistrict).m_AreaVisible)
                visible |= AreaTypeMask.OverlayDistricts;

            if (city != m_ObservedCity)
            {
                ResetDistrictVisibility();
                m_ObservedCity = city;
            }
            else
            {
                m_ExplicitlyHiddenDistricts |= m_LastVisibleDistricts & ~visible;
                m_ExplicitlyHiddenDistricts &= ~visible;
            }

            m_LastVisibleDistricts = visible;
        }

        private void ResetDistrictVisibility()
        {
            m_ObservedCity = Entity.Null;
            m_LastVisibleDistricts = AreaTypeMask.None;
            m_ExplicitlyHiddenDistricts = AreaTypeMask.None;
        }

        public void RecordDistrictVisibility(DistrictVisibilityType type, bool visible)
        {
            ObserveDistrictVisibility();
            if (m_ObservedCity == Entity.Null) return;

            AreaTypeMask bit = AreaUtils.GetTypeMask(DistrictVisibilityUtils.GetAreaType(type));
            if (visible)
                m_ExplicitlyHiddenDistricts &= ~bit;
            else
                m_ExplicitlyHiddenDistricts |= bit;
        }

        public bool IsDistrictAreaVisible(DistrictVisibilityType type, bool nativeVisible)
        {
            if (nativeVisible) return true;

            // HC's eye reflects the Area tool's temporary overlay too. Other tools retain
            // their own vanilla snap/infoview controls.
            AreaTypeMask bit = AreaUtils.GetTypeMask(DistrictVisibilityUtils.GetAreaType(type));
            return m_ToolSystem != null && m_AreaToolSystem != null
                && ReferenceEquals(m_ToolSystem.activeTool, m_AreaToolSystem)
                && (m_ExplicitlyHiddenDistricts & bit) == AreaTypeMask.None
                && (m_AreaToolSystem.requireAreas & bit) != AreaTypeMask.None;
        }

        private AreaTypeMask GetSuppressMask()
        {
            AreaTypeMask mask = AreaTypeMask.None;
            if (SuppressSurfaceToolAreas)
            {
                mask |= AreaTypeMask.Surfaces;
            }

            if (SuppressSpecializedIndustryToolAreas)
            {
                mask |= AreaTypeMask.Lots;
            }

            return mask | m_ExplicitlyHiddenDistricts;
        }

        private static bool SetRequireAreas(ToolBaseSystem tool, AreaTypeMask mask)
        {
            if (s_RequireAreasProperty == null)
            {
                LogUtils.WarnOnce(
                    "surface-tool-require-areas-missing",
                    () => $"{Mod.ModTag} Cannot toggle Area tool overlays: requireAreas property not found.");
                return false;
            }

            try
            {
                s_RequireAreasProperty.SetValue(tool, mask);
                return true;
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce(
                    "surface-tool-require-areas-set-failed",
                    () => $"{Mod.ModTag} Cannot toggle Area tool overlays: {ex.GetType().Name}: {ex.Message}",
                    ex);
                return false;
            }
        }

        private static bool IsInGameOrEditor()
        {
            return GameManager.instance != null && GameManager.instance.gameMode.IsGameOrEditor();
        }

    }
}
