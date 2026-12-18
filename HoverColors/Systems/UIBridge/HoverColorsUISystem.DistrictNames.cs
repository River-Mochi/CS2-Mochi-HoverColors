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

        private void ToggleDistrictOverlay()
        {
            if (AreDistrictsLocked() || !TryGetDistrictVisibility(out DynamicBuffer<Game.City.DistrictVisibilitySetting> buffer, false)) return;
            Game.City.DistrictVisibilitySetting setting = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.CityDistrict);
            Game.City.DistrictVisibilitySetting park = Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.LeisureDistrict);
            bool canTogglePark = m_DistrictNames.CanToggleParkOverlay();
            bool visible = !(setting.m_AreaVisible || (canTogglePark && park.m_AreaVisible));
            setting.m_AreaVisible = visible;
            Game.Areas.DistrictVisibilityUtils.SetSetting(buffer, setting);
            if (canTogglePark)
            {
                park.m_AreaVisible = visible;
                Game.Areas.DistrictVisibilityUtils.SetSetting(buffer, park);
            }
            UpdateIfChanged(m_DistrictOverlayVisible, visible);
            World.GetExistingSystemManaged<Game.UI.InGame.SelectedInfoUISystem>()?.RequestUpdate();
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
            bool visible = TryGetDistrictVisibility(out DynamicBuffer<Game.City.DistrictVisibilitySetting> buffer, true) &&
                (Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.CityDistrict).m_AreaVisible ||
                 (Game.Areas.DistrictVisibilityUtils.GetSetting(buffer, Game.Areas.DistrictVisibilityType.LeisureDistrict).m_AreaVisible &&
                  m_DistrictNames.CanToggleParkOverlay()));
            UpdateIfChanged(m_DistrictOverlayVisible, visible);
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
