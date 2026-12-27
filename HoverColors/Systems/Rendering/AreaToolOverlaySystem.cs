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

        // NetTool rebuilds requireAreas every update. Bind once to avoid boxing masks per frame.
        private static readonly Action<ToolBaseSystem, AreaTypeMask>? s_WriteAreas = BindAreaSetter();

        private static Action<ToolBaseSystem, AreaTypeMask>? BindAreaSetter()
        {
            MethodInfo? setter = s_RequireAreasProperty?.GetSetMethod(true);
            if (setter == null) return null;
            try
            {
                return (Action<ToolBaseSystem, AreaTypeMask>)setter.CreateDelegate(typeof(Action<ToolBaseSystem, AreaTypeMask>));
            }
            catch (ArgumentException) { return null; }
            catch (MemberAccessException) { return null; }
        }

        private ToolSystem? m_ToolSystem;
        private AreaToolSystem? m_AreaToolSystem;
        private AreaTypeMask m_OriginalMask;
        private AreaTypeMask m_LastSuppressedMask;
        private bool m_HasSuppressedMask;
        private CitySystem m_CitySystem = null!;
        private Entity m_ObservedCity;
        private bool m_CityReady;
        private AreaTypeMask m_LastVisibleDistricts;
        private AreaTypeMask m_ExplicitlyHiddenDistricts;

        private Game.Prefabs.PrefabBase? m_EditPrefab;
        private AreaTypeMask m_RoadOverrides;
        private NetToolSystem? m_RoadTool;
        private Snap m_LastRoadSnap;
        private AreaTypeMask m_RoadChanged;
        private AreaTypeMask m_RoadOriginal;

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
            if (mode != GameMode.Game || purpose == Purpose.NewGame || purpose == Purpose.LoadGame)
            {
                m_CityReady = false;
                RestoreIfNeeded();
                ResetDistrictVisibility();
            }
            base.OnGamePreload(purpose, mode);
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            if (mode == GameMode.Game && (purpose == Purpose.NewGame || purpose == Purpose.LoadGame))
            {
                m_CityReady = true;
                EnsureDistrictPreferences();
            }
        }

        protected override void OnDestroy()
        {
            RestoreRoadOverlay();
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
            UpdateRoadOverlay();
            Game.Prefabs.PrefabBase? editPrefab = activeAreaTool ? m_AreaToolSystem.GetPrefab() : null;
            if (!ReferenceEquals(editPrefab, m_EditPrefab))
            {
                // Each new edit starts with vanilla's visible geometry, even after Hide All.
                m_EditPrefab = editPrefab;
                m_ExplicitlyHiddenDistricts = AreaTypeMask.None;
            }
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

        internal void EnsureDistrictPreferences()
        {
            if (m_CityReady && (m_ObservedCity == Entity.Null || m_ObservedCity != m_CitySystem.City))
                ObserveDistrictVisibility();
        }

        internal void ResetDistrictPreferences()
        {
            if (!m_CityReady) return;
            ResetDistrictVisibility();
            EnsureDistrictPreferences();
        }

        // Native Area tools can request geometry independently of the saved preference.
        private void ObserveDistrictVisibility()
        {
            Entity city = m_CitySystem.City;
            if (!m_CityReady || GameManager.instance?.gameMode != GameMode.Game || city == Entity.Null
                || !EntityManager.Exists(city) || !EntityManager.HasBuffer<DistrictVisibilitySetting>(city))
            {
                ResetDistrictVisibility();
                return;
            }

            DynamicBuffer<DistrictVisibilitySetting> buffer = EntityManager.GetBuffer<DistrictVisibilitySetting>(city, city == m_ObservedCity);
            AreaTypeMask visible = AreaTypeMask.None;
            if (DistrictVisibilityUtils.GetSetting(buffer, DistrictVisibilityType.CityDistrict).m_AreaVisible)
                visible |= AreaTypeMask.Districts;
            if (DistrictVisibilityUtils.GetSetting(buffer, DistrictVisibilityType.LeisureDistrict).m_AreaVisible)
                visible |= AreaTypeMask.OverlayDistricts;

            if (city != m_ObservedCity)
            {
                ResetDistrictVisibility();
                m_ObservedCity = city;
                if (Mod.Settings is HoverColorsSettings settings)
                {
                    if (!settings.DistrictAreaVisibilityInitialized)
                    {
                        // First city: keep the native SIP settings and save them globally.
                        SaveAreaPreferences(visible);
                    }
                    else
                    {
                        visible = AreaTypeMask.None;
                        if (settings.ShowCityDistrictAreas) visible |= AreaTypeMask.Districts;
                        if (settings.ShowParkDistrictAreas) visible |= AreaTypeMask.OverlayDistricts;
                        ApplyAreaPreference(buffer, DistrictVisibilityType.CityDistrict, settings.ShowCityDistrictAreas);
                        ApplyAreaPreference(buffer, DistrictVisibilityType.LeisureDistrict, settings.ShowParkDistrictAreas);
                        World.GetExistingSystemManaged<Game.UI.InGame.SelectedInfoUISystem>()?.RequestUpdate();
                    }
                    m_RoadOverrides = AreaTypeMask.Districts | AreaTypeMask.OverlayDistricts;
                }
            }
            else
            {
                if (m_LastVisibleDistricts != visible) SaveAreaPreferences(visible);
                m_RoadOverrides |= m_LastVisibleDistricts ^ visible;
                m_ExplicitlyHiddenDistricts |= m_LastVisibleDistricts & ~visible;
                m_ExplicitlyHiddenDistricts &= ~visible;
            }

            m_LastVisibleDistricts = visible;
        }

        private static void ApplyAreaPreference(DynamicBuffer<DistrictVisibilitySetting> buffer, DistrictVisibilityType type, bool visible)
        {
            DistrictVisibilitySetting setting = DistrictVisibilityUtils.GetSetting(buffer, type);
            if (setting.m_AreaVisible == visible) return;
            setting.m_Type = type;
            setting.m_AreaVisible = visible;
            DistrictVisibilityUtils.SetSetting(buffer, setting);
        }

        private static void SaveAreaPreferences(AreaTypeMask visible)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;
            bool city = (visible & AreaTypeMask.Districts) != AreaTypeMask.None;
            bool park = (visible & AreaTypeMask.OverlayDistricts) != AreaTypeMask.None;
            if (settings.DistrictAreaVisibilityInitialized &&
                settings.ShowCityDistrictAreas == city && settings.ShowParkDistrictAreas == park) return;
            settings.ShowCityDistrictAreas = city;
            settings.ShowParkDistrictAreas = park;
            settings.DistrictAreaVisibilityInitialized = true;
            settings.ApplyAndSave();
        }

        private void ResetDistrictVisibility()
        {
            RestoreRoadOverlay();
            m_RoadOverrides = AreaTypeMask.None;
            m_EditPrefab = null;
            m_ObservedCity = Entity.Null;
            m_LastVisibleDistricts = AreaTypeMask.None;
            m_ExplicitlyHiddenDistricts = AreaTypeMask.None;
        }

        public void RecordDistrictVisibility(DistrictVisibilityType type, bool visible)
        {
            // UI restores preferences before acquiring the writable native buffer.
            if (m_ObservedCity == Entity.Null) return;

            AreaTypeMask bit = AreaUtils.GetTypeMask(DistrictVisibilityUtils.GetAreaType(type));
            m_RoadOverrides |= bit;
            m_LastVisibleDistricts = visible ? m_LastVisibleDistricts | bit : m_LastVisibleDistricts & ~bit;
            SaveAreaPreferences(m_LastVisibleDistricts);
            if (visible)
                m_ExplicitlyHiddenDistricts &= ~bit;
            else
                m_ExplicitlyHiddenDistricts |= bit;
        }

        public bool IsDistrictAreaVisible(DistrictVisibilityType type, bool nativeVisible)
        {
            AreaTypeMask bit = AreaUtils.GetTypeMask(DistrictVisibilityUtils.GetAreaType(type));
            if (m_ToolSystem?.activeTool is NetToolSystem road &&
                (road.districtOverlaySnapControlledAreas & bit) != AreaTypeMask.None &&
                (m_RoadOverrides & bit) == AreaTypeMask.None)
                return (road.requireAreas & bit) != AreaTypeMask.None;
            if (nativeVisible) return true;
            return m_ToolSystem != null && m_AreaToolSystem != null
                && ReferenceEquals(m_ToolSystem.activeTool, m_AreaToolSystem)
                && (m_ExplicitlyHiddenDistricts & bit) == AreaTypeMask.None
                && (m_AreaToolSystem.requireAreas & bit) != AreaTypeMask.None;
        }

        // NetTool masks out the city preference. Mirror explicit eye actions only in
        // its render request. Assigning selectedSnap would save the player's road options.
        private void UpdateRoadOverlay()
        {
            if (m_ObservedCity == Entity.Null || m_ToolSystem?.activeTool is not NetToolSystem road)
            {
                RestoreRoadOverlay();
                return;
            }

            Snap snap = road.selectedSnap;
            if (ReferenceEquals(road, m_RoadTool))
            {
                Snap changed = snap ^ m_LastRoadSnap;
                if ((changed & Snap.ShowDistricts) != 0) m_RoadOverrides &= ~AreaTypeMask.Districts;
                if ((changed & Snap.ShowOverlayDistricts) != 0) m_RoadOverrides &= ~AreaTypeMask.OverlayDistricts;
            }
            else
            {
                RestoreRoadOverlay();
                m_RoadTool = road;
            }
            m_LastRoadSnap = snap;

            AreaTypeMask controlled = road.districtOverlaySnapControlledAreas & m_RoadOverrides;
            AreaTypeMask current = road.requireAreas;
            AreaTypeMask target = (current & ~controlled) | (m_LastVisibleDistricts & controlled);
            m_RoadChanged &= controlled;
            if (target == current) return;

            AreaTypeMask changedBits = target ^ current;
            if (SetRequireAreas(road, target))
            {
                // If the eye toggled back to vanilla, that bit no longer needs restoring.
                AreaTypeMask fresh = changedBits & ~m_RoadChanged;
                m_RoadOriginal = (m_RoadOriginal & ~fresh) | (current & fresh);
                m_RoadChanged = (m_RoadChanged | changedBits) & (target ^ m_RoadOriginal);
            }
        }

        private void RestoreRoadOverlay()
        {
            if (m_RoadTool != null && m_RoadChanged != AreaTypeMask.None &&
                ReferenceEquals(m_ToolSystem?.activeTool, m_RoadTool))
            {
                AreaTypeMask current = m_RoadTool.requireAreas;
                SetRequireAreas(m_RoadTool, (current & ~m_RoadChanged) | (m_RoadOriginal & m_RoadChanged));
            }
            m_RoadTool = null;
            m_RoadChanged = AreaTypeMask.None;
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
                if (s_WriteAreas != null) s_WriteAreas(tool, mask);
                else s_RequireAreasProperty.SetValue(tool, mask);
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
