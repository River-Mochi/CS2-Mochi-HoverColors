// <copyright file="HoverColorsUISystem.DistrictNames.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// The district list is subscribed only while its flyout is open.
namespace HoverColors.UI
{
    using System.Collections.Generic;
    using Colossal.Entities;
    using Colossal.UI.Binding;
    using Game.Prefabs;
    using HoverColors.Systems;
    using Unity.Entities;
    using UnityEngine;

    public partial class HoverColorsUISystem
    {
        private DistrictNameColorSystem m_DistrictNames = null!;
        private HCDistrictCityColors m_CityColors = null!;
        private DistrictColorSystem m_DistrictPrefabColors = null!;
        private ValueBinding<bool> m_DistrictsLocked = null!;
        private Entity m_DistrictPrefab;
        private Game.Tools.ToolSystem m_DistrictToolSystem = null!;
        private Game.Tools.AreaToolSystem m_DistrictAreaTool = null!;
        private PrefabSystem m_DistrictToolPrefabs = null!;
        private ValueBinding<bool> m_DistrictEditActive = null!;
        private ValueBinding<bool> m_DistrictOverlayVisible = null!;
        private ValueBinding<int> m_DistrictVisibilityState = null!;
        private ValueBinding<bool> m_CityDistrictNamesVisible = null!;
        private ValueBinding<bool> m_ParkDistrictNamesVisible = null!;
        private ValueBinding<bool> m_CityDistrictAreasVisible = null!;
        private ValueBinding<bool> m_ParkDistrictAreasVisible = null!;
        private ValueBinding<bool> m_NameVisibilityAvailable = null!;
        private DistrictNameVisibilitySystem m_NameVisibility = null!;
        private Game.Simulation.CitySystem m_DistrictVisibilityCity = null!;
        private DistrictAreaColorSystem m_DistrictAreas = null!;
        private RawValueBinding m_DistrictNameRows = null!;
        private ValueBinding<bool> m_DistrictNamesAvailable = null!;
        private ValueBinding<bool> m_ParkDistrictsAvailable = null!;
        private ValueBinding<bool> m_ParkDistrictsLocked = null!;
        private ValueBinding<bool> m_IndividualDistrictAreasAvailable = null!;
        private readonly List<DistrictNameColorSystem.Row> m_NameRows = new();
        private readonly List<DistrictNameColorSystem.Row> m_NameScratch = new();
        private float m_NextDistrictListRefresh;
        private ValueBinding<bool> m_DistrictFillOverrideActive = null!;
        private ValueBinding<bool> m_DistrictEdgeOverrideActive = null!;

        // Preserve the apparent camera distance when entering native orbit focus.
        // On a district jump, reserve space for the entire name, not just its center.
        private void FocusDistrictWithOffset(Entity entity, float minimumLabelTop)
        {
            if (Game.SceneFlow.GameManager.instance?.gameMode != Game.GameMode.Game ||
                entity == Entity.Null || !EntityManager.Exists(entity) ||
                EntityManager.HasComponent<Game.Common.Deleted>(entity) ||
                EntityManager.HasComponent<Game.Tools.Temp>(entity) ||
                !(EntityManager.HasComponent<Game.Areas.District>(entity) ||
                  EntityManager.HasComponent<Game.Areas.OverlayDistrict>(entity))) return;

            Game.Rendering.CameraUpdateSystem? cameraSystem = World.GetExistingSystemManaged<Game.Rendering.CameraUpdateSystem>();
            if (cameraSystem == null) return;
            Game.OrbitCameraController orbit = cameraSystem.orbitCameraController;
            Game.Rendering.IGameCameraController source = cameraSystem.activeCameraController;
            if (orbit == null || source == null) return;

            // Native gameplay zoom is a requested distance; terrain/collision lift
            // can change the actual depth. Orbit adds the followed object's radius.
            Quaternion viewRotation = Quaternion.Euler(source.rotation);
            float distance = source.zoom;
            if (source == orbit)
            {
                distance += GetFocusRadius(orbit.followedEntity);
            }
            else if (source == cameraSystem.gamePlayController)
            {
                Vector3 forward = viewRotation * Vector3.forward;
                float depth = Vector3.Dot(source.pivot - source.position, forward);
                if (depth > 0f && !float.IsInfinity(depth)) distance = depth;
            }

            if (orbit.followedEntity != entity)
            {
                orbit.followedEntity = entity;
                orbit.TryMatchPosition(source);
                if (source == orbit || source == cameraSystem.gamePlayController)
                {
                    orbit.zoom = Mathf.Clamp(distance - GetFocusRadius(entity), orbit.m_ZoomRange.x, orbit.m_ZoomRange.y);
                }
                cameraSystem.activeCameraController = orbit;
            }

            orbit.xOffset = 0f;
            orbit.yOffset = 0f;
            Camera camera = cameraSystem.activeCamera;
            if (camera == null || camera.orthographic || !(minimumLabelTop >= 0f) ||
                minimumLabelTop > 0.85f) return;

            float focusDistance = orbit.zoom + GetFocusRadius(entity);
            float verticalFov = 2f * Mathf.Tan(camera.fieldOfView * Mathf.Deg2Rad * 0.5f);
            float worldHeight = focusDistance * verticalFov;
            if (!(worldHeight > 0f) || float.IsInfinity(worldHeight)) return;

            // The requested viewport coordinate is the top of the label, not its
            // center. Use the same extents, rotation and distance scale as vanilla
            // label raycasting to estimate the necessary vertical shift.
            float target = minimumLabelTop - 0.5f;
            float offset = Mathf.Max(0f, target * worldHeight);
            if (EntityManager.TryGetComponent<Game.Areas.Geometry>(entity, out var geometry) &&
                EntityManager.TryGetBuffer(entity, isReadOnly: true, out DynamicBuffer<Game.Areas.LabelExtents> extents) &&
                extents.Length > 0)
            {
                Quaternion labelRotation = Game.Areas.AreaUtils.CalculateLabelRotation(viewRotation * Vector3.right);
                Quaternion toView = Quaternion.Inverse(viewRotation) * labelRotation;
                Game.Areas.DistrictVisibilityUtils.GetScales(EntityManager, m_DistrictVisibilityCity.City,
                    out var nameScales, out _);
                int type = (int)Game.Areas.DistrictVisibilityUtils.GetVisibilityType(
                    EntityManager.HasComponent<Game.Areas.LeisureDistrict>(entity));
                float nameScale = Game.Areas.DistrictVisibilityUtils.GetLabelScale(geometry) * nameScales[type];

                // Two fixed passes account for the distance change from the offset.
                for (int pass = 0; pass < 2; pass++)
                {
                    float labelDistance = Mathf.Sqrt(focusDistance * focusDistance + offset * offset);
                    float scale = Game.Areas.AreaUtils.CalculateLabelScale(new Unity.Mathematics.float3(0f, 0f, labelDistance),
                        Unity.Mathematics.float3.zero) * nameScale;
                    float required = Mathf.Max(0f, target * worldHeight);
                    for (int i = 0; i < extents.Length; i++)
                    {
                        var bounds = extents[i].m_Bounds;
                        Vector3 lower = toView * new Vector3(0f, bounds.min.y * scale, 0f);
                        Vector3 upper = toView * new Vector3(0f, bounds.max.y * scale, 0f);
                        required = Mathf.Max(required, lower.y + target * verticalFov * (focusDistance + lower.z));
                        required = Mathf.Max(required, upper.y + target * verticalFov * (focusDistance + upper.z));
                    }
                    offset = Mathf.Clamp(required, 0f, worldHeight * 0.4f);
                }
            }
            else
            {
                // The font mesh may not have been generated yet.
                offset = Mathf.Max(0f, (target + 0.05f) * worldHeight);
            }

            orbit.yOffset = Mathf.Clamp(offset, 0f, worldHeight * 0.4f);
        }

        private float GetFocusRadius(Entity entity)
        {
            int elementIndex = -1;
            if (entity != Entity.Null && EntityManager.Exists(entity) &&
                Game.UI.InGame.SelectedInfoUISystem.TryGetPosition(entity, EntityManager, ref elementIndex,
                    out _, out _, out var bounds, out _, reinterpolate: true))
            {
                Unity.Mathematics.float3 half = (bounds.max - bounds.min) * 0.5f;
                return Mathf.Max(0f, Mathf.Min(half.x, half.y, half.z));
            }
            return 0f;
        }

        private void RegisterDistrictNameBindings()
        {
            RegisterDistrictAreaControls();
            m_DistrictToolSystem = World.GetOrCreateSystemManaged<Game.Tools.ToolSystem>();
            m_DistrictAreaTool = World.GetOrCreateSystemManaged<Game.Tools.AreaToolSystem>();
            m_DistrictToolPrefabs = World.GetOrCreateSystemManaged<PrefabSystem>();
            m_DistrictEditActive = AddValueBinding("DistrictEditActive", false);
            AddBinding(new TriggerBinding(Mod.ModId, "CloseDistrictTool", CloseDistrictTool));
            m_DistrictVisibilityCity = World.GetOrCreateSystemManaged<Game.Simulation.CitySystem>();
            m_DistrictOverlayVisible = AddValueBinding("DistrictOverlayVisible", false);
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleDistrictOverlay", ToggleDistrictOverlay));
            m_NameVisibility = World.GetOrCreateSystemManaged<DistrictNameVisibilitySystem>();
            m_DistrictVisibilityState = AddValueBinding("DistrictVisibilityState", 0);
            m_CityDistrictNamesVisible = AddValueBinding("CityDistrictNamesVisible", true);
            m_ParkDistrictNamesVisible = AddValueBinding("ParkDistrictNamesVisible", true);
            m_CityDistrictAreasVisible = AddValueBinding("CityDistrictAreasVisible", false);
            m_ParkDistrictAreasVisible = AddValueBinding("ParkDistrictAreasVisible", false);
            m_NameVisibilityAvailable = AddValueBinding("DistrictNameVisibilityAvailable", false);
            AddBinding(new TriggerBinding<int>(Mod.ModId, "ToggleDistrictNames", ToggleDistrictNames));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "ToggleDistrictAreas", ToggleDistrictAreas));
            m_CityColors = World.GetOrCreateSystemManaged<HCDistrictCityColors>();
            m_DistrictPrefabColors = World.GetOrCreateSystemManaged<DistrictColorSystem>();
            m_DistrictsLocked = AddValueBinding("DistrictsLocked", false);
            m_DistrictNames = World.GetOrCreateSystemManaged<DistrictNameColorSystem>();
            m_DistrictAreas = World.GetOrCreateSystemManaged<DistrictAreaColorSystem>();
            m_DistrictNamesAvailable = AddValueBinding("DistrictNamesAvailable", false);
            m_ParkDistrictsAvailable = AddValueBinding("ParkDistrictsAvailable", false);
            m_ParkDistrictsLocked = AddValueBinding("ParkDistrictsLocked", false);
            m_IndividualDistrictAreasAvailable = AddValueBinding("IndividualDistrictAreasAvailable", false);
            m_DistrictFillOverrideActive = AddValueBinding("DistrictFillOverrideActive", false);
            m_DistrictEdgeOverrideActive = AddValueBinding("DistrictEdgeOverrideActive", false);
            m_DistrictNameRows = new RawValueBinding(Mod.ModId, "DistrictNameRows", WriteDistrictNameRows);
            AddBinding(m_DistrictNameRows);
            RegisterDistrictRenameBindings();
            AddBinding(new TriggerBinding<Entity, float>(Mod.ModId, "FocusDistrictWithOffset", FocusDistrictWithOffset));
            AddBinding(new TriggerBinding<Entity, float, float, float>(Mod.ModId, "SetDistrictNameColor", (entity, r, g, b) =>
            {
                m_DistrictNames.SetIndividualColor(entity, r, g, b);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<Entity>(Mod.ModId, "ResetDistrictNameColor", entity =>
            {
                m_DistrictNames.ResetIndividualColor(entity);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<int, float, float, float>(Mod.ModId, "SetAllDistrictNameColors", (type, r, g, b) =>
            {
                m_DistrictNames.SetColor(type, Entity.Null, r, g, b);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "RandomizeAllDistrictNameColors", type =>
            {
                m_DistrictNames.RandomizeColors(type);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "ResetAllDistrictNameColors", type =>
            {
                m_DistrictNames.ResetColor(type, Entity.Null);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<Entity, float, float, float>(Mod.ModId, "SetIndividualDistrictAreaColor", (entity, r, g, b) =>
            {
                m_DistrictAreas.SetColor(entity, r, g, b);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<Entity>(Mod.ModId, "ResetIndividualDistrictAreaColor", entity =>
            {
                m_DistrictAreas.ResetColor(entity);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "RandomizeAllDistrictAreaColors", type =>
            {
                m_DistrictAreas.Randomize(type);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "ResetAllDistrictAreaColors", type =>
            {
                m_DistrictAreas.ResetAll(type);
                SyncValueBindings();
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<float, float, float>(Mod.ModId, "SetAllParkAreaColors", (r, g, b) =>
            {
                m_DistrictAreas.SetParkColor(r, g, b);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding(Mod.ModId, "RefreshDistrictNameRows", () => RefreshDistrictNameRows(true)));
        }

        private bool TryGetDistrictVisibility(out DynamicBuffer<Game.City.DistrictVisibilitySetting> buffer, bool readOnly)
        {
            buffer = default;
            if (Game.SceneFlow.GameManager.instance?.gameMode != Game.GameMode.Game) return false;
            Entity city = m_DistrictVisibilityCity.City;
            if (city == Entity.Null || !EntityManager.Exists(city) || !EntityManager.HasBuffer<Game.City.DistrictVisibilitySetting>(city)) return false;
            buffer = EntityManager.GetBuffer<Game.City.DistrictVisibilitySetting>(city, readOnly);
            return true;
        }

        private static Game.Areas.DistrictVisibilityType VisibilityType(int type) =>
            type == (int)Game.Areas.AreaType.OverlayDistrict
                ? Game.Areas.DistrictVisibilityType.LeisureDistrict : Game.Areas.DistrictVisibilityType.CityDistrict;

        private static void SetNativeNamesVisible(ref Game.City.DistrictVisibilitySetting setting)
        {
            // MarkerOnly is the only vanilla mode that hides names. Showing them
            // must not turn off a marker that was already visible.
            if (setting.m_Mode == Game.Areas.DistrictVisibilityMode.MarkerOnly)
                setting.m_Mode = Game.Areas.DistrictVisibilityMode.NameAndMarker;
        }

        private void ToggleDistrictNames(int type)
        {
            if (AreDistrictsLocked() || !m_NameVisibility.Available ||
                !TryGetDistrictVisibility(out DynamicBuffer<Game.City.DistrictVisibilitySetting> buffer, false)) return;
            Game.Areas.DistrictVisibilityType selected = VisibilityType(type);
            if (selected == Game.Areas.DistrictVisibilityType.LeisureDistrict && !m_DistrictNames.CanToggleParkOverlay()) return;
            Game.City.DistrictVisibilitySetting setting = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, selected);
            bool show = m_NameVisibility.NamesHidden || !Game.Areas.DistrictVisibilityUtils.IsNameVisible(setting.m_Mode);
            if (!m_NameVisibility.SetNamesHidden(!show)) return;

            // Name hiding is global (matches CWD); native marker choices stay intact.
            if (show && TryGetDistrictVisibility(out buffer, false))
            {
                Game.City.DistrictVisibilitySetting city = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.CityDistrict);
                SetNativeNamesVisible(ref city);
                Game.Areas.DistrictVisibilityUtils.SetSetting(buffer, city);
                if (m_DistrictNames.CanToggleParkOverlay())
                {
                    Game.City.DistrictVisibilitySetting park = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.LeisureDistrict);
                    SetNativeNamesVisible(ref park);
                    Game.Areas.DistrictVisibilityUtils.SetSetting(buffer, park);
                }
            }
            SyncDistrictVisibility();
        }

        private void ToggleDistrictAreas(int type)
        {
            if (AreDistrictsLocked() || !TryGetDistrictVisibility(out DynamicBuffer<Game.City.DistrictVisibilitySetting> buffer, false)) return;
            Game.Areas.DistrictVisibilityType selected = VisibilityType(type);
            if (selected == Game.Areas.DistrictVisibilityType.LeisureDistrict && !m_DistrictNames.CanToggleParkOverlay()) return;
            Game.City.DistrictVisibilitySetting setting = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, selected);
            setting.m_AreaVisible = !setting.m_AreaVisible;
            Game.Areas.DistrictVisibilityUtils.SetSetting(buffer, setting);
            SyncDistrictVisibility();
        }

        private void ToggleDistrictOverlay()
        {
            if (AreDistrictsLocked() || !m_NameVisibility.Available ||
                !TryGetDistrictVisibility(out DynamicBuffer<Game.City.DistrictVisibilitySetting> buffer, false)) return;
            Game.City.DistrictVisibilitySetting city = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.CityDistrict);
            Game.City.DistrictVisibilitySetting park = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.LeisureDistrict);
            bool canTogglePark = m_DistrictNames.CanToggleParkOverlay();
            bool namesHidden = m_NameVisibility.NamesHidden;
            bool allVisible = !namesHidden && city.m_AreaVisible && Game.Areas.DistrictVisibilityUtils.IsNameVisible(city.m_Mode)
                && (!canTogglePark || (park.m_AreaVisible && Game.Areas.DistrictVisibilityUtils.IsNameVisible(park.m_Mode)));
            bool show = !allVisible; // Mixed state -> show everything; fully on -> hide everything.
            if (!m_NameVisibility.SetNamesHidden(!show) || !TryGetDistrictVisibility(out buffer, false)) return;
            city = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.CityDistrict);
            park = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.LeisureDistrict);
            city.m_AreaVisible = show;
            if (show) SetNativeNamesVisible(ref city);
            Game.Areas.DistrictVisibilityUtils.SetSetting(buffer, city);
            if (canTogglePark)
            {
                park.m_AreaVisible = show;
                if (show) SetNativeNamesVisible(ref park);
                Game.Areas.DistrictVisibilityUtils.SetSetting(buffer, park);
            }
            SyncDistrictVisibility();
        }

        private void SyncDistrictVisibility()
        {
            UpdateDistrictVisibilityBindings(true);
            World.GetExistingSystemManaged<Game.UI.InGame.SelectedInfoUISystem>()?.RequestUpdate();
        }

        private void UpdateDistrictVisibilityBindings(bool force = false)
        {
            // No district visibility polling while neither panel is subscribed.
            if (!force && !m_DistrictVisibilityState.active && !m_DistrictOverlayVisible.active
                && !m_CityDistrictNamesVisible.active && !m_ParkDistrictNamesVisible.active
                && !m_CityDistrictAreasVisible.active && !m_ParkDistrictAreasVisible.active
                && !m_NameVisibilityAvailable.active) return;
            bool cityNames = false, parkNames = false, cityAreas = false, parkAreas = false;
            bool canTogglePark = false;
            if (TryGetDistrictVisibility(out DynamicBuffer<Game.City.DistrictVisibilitySetting> buffer, true))
            {
                bool hidden = m_NameVisibility.NamesHidden;
                canTogglePark = m_DistrictNames.CanToggleParkOverlay();
                Game.City.DistrictVisibilitySetting city = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.CityDistrict);
                Game.City.DistrictVisibilitySetting park = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.LeisureDistrict);
                cityNames = !hidden && Game.Areas.DistrictVisibilityUtils.IsNameVisible(city.m_Mode);
                parkNames = canTogglePark && !hidden && Game.Areas.DistrictVisibilityUtils.IsNameVisible(park.m_Mode);
                cityAreas = city.m_AreaVisible;
                parkAreas = canTogglePark && park.m_AreaVisible;
            }

            bool any = cityNames || cityAreas || parkNames || parkAreas;
            bool all = cityNames && cityAreas && (!canTogglePark || (parkNames && parkAreas));
            UpdateIfChanged(m_DistrictVisibilityState, all ? 2 : any ? 1 : 0);
            UpdateIfChanged(m_DistrictOverlayVisible, cityAreas || parkAreas);
            UpdateIfChanged(m_CityDistrictNamesVisible, cityNames);
            UpdateIfChanged(m_ParkDistrictNamesVisible, parkNames);
            UpdateIfChanged(m_CityDistrictAreasVisible, cityAreas);
            UpdateIfChanged(m_ParkDistrictAreasVisible, parkAreas);
            UpdateIfChanged(m_NameVisibilityAvailable, m_NameVisibility.Available);
        }

        private UnityEngine.Color CurrentDistrictColor()
        {
            if (m_CityColors.TryGet(HCDistrictCityColors.Slot.DistrictArea, out Color32 city))
            {
                return city;
            }

            UnityEngine.Color vanilla = DistrictColorSystem.CapturedDistrictFillColor;
            vanilla.a = DistrictColorSystem.CapturedDistrictSelectionEdgeColor.a;
            return vanilla;
        }

        // Vanilla's own lock state, so milestones, Unlock All and unlock mods are all respected.
        private bool AreDistrictsLocked()
        {
            if (Game.SceneFlow.GameManager.instance?.gameMode != Game.GameMode.Game)
            {
                return false;
            }

            if ((m_DistrictPrefab == Entity.Null || !EntityManager.Exists(m_DistrictPrefab))
                && !m_DistrictPrefabColors.TryGetDefaultDistrictPrefab(out m_DistrictPrefab))
            {
                return false;
            }

            return EntityManager.HasComponent<Locked>(m_DistrictPrefab) &&
                EntityManager.IsComponentEnabled<Locked>(m_DistrictPrefab);
        }

        private bool IsDistrictEditActive() =>
            Game.SceneFlow.GameManager.instance?.gameMode == Game.GameMode.Game &&
            OverlayCurveAccess.TryGetActiveAreaGeometry(EntityManager, m_DistrictToolSystem,
                m_DistrictAreaTool, m_DistrictToolPrefabs, out AreaGeometryData geometry) &&
            (geometry.m_Type == Game.Areas.AreaType.District || geometry.m_Type == Game.Areas.AreaType.OverlayDistrict);

        private void CloseDistrictTool()
        {
            if (IsDistrictEditActive())
                World.GetExistingSystemManaged<Game.UI.InGame.ToolbarUISystem>()?.ClearAssetSelection();
        }

        private void RefreshDistrictNameRows(bool force = false)
        {
            UpdateIfChanged(m_DistrictEditActive, IsDistrictEditActive());
            UpdateDistrictVisibilityBindings();
            // One enabled-bit read on the cached prefab.
            UpdateIfChanged(m_DistrictsLocked, AreDistrictsLocked());
            RefreshDistrictAreaControls();
            UpdateIfChanged(m_DistrictFillOverrideActive, (Mod.Settings?.DistrictFillOpacityOverride ?? -1f) >= 0f);
            UpdateIfChanged(m_DistrictEdgeOverrideActive, (Mod.Settings?.DistrictBorderOpacityOverride ?? -1f) >= 0f);
            bool available = m_DistrictNames.Available;
            UpdateIfChanged(m_DistrictNamesAvailable, available);
            UpdateIfChanged(m_IndividualDistrictAreasAvailable, m_DistrictAreas.Available);

            if (!available)
            {
                ClearDistrictRenamePreview();
                UpdateIfChanged(m_ParkDistrictsAvailable, false);
                UpdateIfChanged(m_ParkDistrictsLocked, false);
                m_NextDistrictListRefresh = 0f;
                m_NameScratch.Clear();
                if (m_NameRows.Count != 0)
                {
                    m_NameRows.Clear();
                    m_DistrictNameRows.Update();
                }
                return;
            }
            if (!m_DistrictNameRows.active) return;
            float now = UnityEngine.Time.unscaledTime;
            if (!force && now < m_NextDistrictListRefresh) return;
            m_NextDistrictListRefresh = now + 0.5f;

            m_DistrictNames.GetRows(m_NameScratch, m_DistrictAreas, out bool parks, out bool parksLocked);
            UpdateIfChanged(m_ParkDistrictsLocked, parksLocked);
            UpdateIfChanged(m_ParkDistrictsAvailable, parks);
            bool changed = m_NameRows.Count != m_NameScratch.Count;
            for (int i = 0; !changed && i < m_NameRows.Count; i++)
            {
                DistrictNameColorSystem.Row a = m_NameRows[i];
                DistrictNameColorSystem.Row b = m_NameScratch[i];
                changed = a.Entity != b.Entity || a.Type != b.Type || a.Name != b.Name ||
                    !a.Color.Equals(b.Color) || a.Custom != b.Custom || a.Global != b.Global || !a.AreaColor.Equals(b.AreaColor) || a.AreaCustom != b.AreaCustom ||
                    a.DefaultFillOpacity != b.DefaultFillOpacity || a.DefaultEdgeOpacity != b.DefaultEdgeOpacity;
            }
            if (!changed && !force) return;
            m_NameRows.Clear();
            m_NameRows.AddRange(m_NameScratch);
            m_DistrictNameRows.Update();
        }

        private void WriteDistrictNameRows(IJsonWriter writer)
        {
            writer.ArrayBegin((uint)m_NameRows.Count);
            foreach (DistrictNameColorSystem.Row row in m_NameRows)
            {
                writer.TypeBegin("HoverColors.DistrictNameRow");
                writer.PropertyName("entity"); writer.Write(row.Entity);
                writer.PropertyName("type"); writer.Write((int)row.Type);
                writer.PropertyName("name"); writer.Write(row.Name);
                // Row colors are already display (sRGB) values.
                writer.PropertyName("color"); writer.Write((Color)row.Color);
                writer.PropertyName("custom"); writer.Write(row.Custom);
                writer.PropertyName("areaColor"); writer.Write(row.AreaColor);
                writer.PropertyName("areaCustom"); writer.Write(row.AreaCustom);
                writer.PropertyName("defaultFillOpacity"); writer.Write(row.DefaultFillOpacity);
                writer.PropertyName("defaultEdgeOpacity"); writer.Write(row.DefaultEdgeOpacity);
                writer.PropertyName("global"); writer.Write(row.Global);
                writer.TypeEnd();
            }
            writer.ArrayEnd();
        }
    }
}
