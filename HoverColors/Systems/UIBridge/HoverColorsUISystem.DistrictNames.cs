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
    using Colossal.UI.Binding;
    using HoverColors.Systems;
    using Unity.Entities;
    using UnityEngine;

    public partial class HoverColorsUISystem
    {
        private DistrictNameColorSystem m_DistrictNames = null!;
        private DistrictAreaColorSystem m_DistrictAreas = null!;
        private RawValueBinding m_DistrictNameRows = null!;
        private ValueBinding<bool> m_DistrictNamesAvailable = null!;
        private ValueBinding<bool> m_ParkDistrictsAvailable = null!;
        private ValueBinding<bool> m_IndividualDistrictAreasAvailable = null!;
        private readonly List<DistrictNameColorSystem.Row> m_NameRows = new List<DistrictNameColorSystem.Row>();
        private readonly List<DistrictNameColorSystem.Row> m_NameScratch = new List<DistrictNameColorSystem.Row>();
        private float m_NextDistrictListRefresh;
        private ValueBinding<bool> m_DistrictFillOverrideActive = null!;
        private ValueBinding<bool> m_DistrictEdgeOverrideActive = null!;

        private void RegisterDistrictNameBindings()
        {
            RegisterDistrictAreaControls();
            m_DistrictNames = World.GetOrCreateSystemManaged<DistrictNameColorSystem>();
            m_DistrictAreas = World.GetOrCreateSystemManaged<DistrictAreaColorSystem>();
            m_DistrictNamesAvailable = AddValueBinding("DistrictNamesAvailable", false);
            m_ParkDistrictsAvailable = AddValueBinding("ParkDistrictsAvailable", false);
            m_IndividualDistrictAreasAvailable = AddValueBinding("IndividualDistrictAreasAvailable", false);
            m_DistrictFillOverrideActive = AddValueBinding("DistrictFillOverrideActive", false);
            m_DistrictEdgeOverrideActive = AddValueBinding("DistrictEdgeOverrideActive", false);
            m_DistrictNameRows = new RawValueBinding(Mod.ModId, "DistrictNameRows", WriteDistrictNameRows);
            AddBinding(m_DistrictNameRows);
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
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding<float, float, float>(Mod.ModId, "SetAllParkAreaColors", (r, g, b) =>
            {
                m_DistrictAreas.SetParkColor(r, g, b);
                RefreshDistrictNameRows(true);
            }));
            AddBinding(new TriggerBinding(Mod.ModId, "RefreshDistrictNameRows", () => RefreshDistrictNameRows(true)));
        }

        private void RefreshDistrictNameRows(bool force = false)
        {
            RefreshDistrictAreaControls();
            UpdateIfChanged(m_DistrictFillOverrideActive, (Mod.Settings?.DistrictFillOpacityOverride ?? -1f) >= 0f);
            UpdateIfChanged(m_DistrictEdgeOverrideActive, (Mod.Settings?.DistrictBorderOpacityOverride ?? -1f) >= 0f);
            bool available = m_DistrictNames.Available;
            UpdateIfChanged(m_DistrictNamesAvailable, available);
            UpdateIfChanged(m_IndividualDistrictAreasAvailable, m_DistrictAreas.Available);

            if (!available && m_NameRows.Count != 0)
            {
                m_NameRows.Clear();
                m_DistrictNameRows.Update();
            }
            if (!m_DistrictNameRows.active) return;
            float now = UnityEngine.Time.unscaledTime;
            if (!force && now < m_NextDistrictListRefresh) return;
            m_NextDistrictListRefresh = now + 0.5f;

            bool parksOwned = available && Colossal.PSI.Common.PlatformManager.instance.IsDlcOwned(Game.Dlc.Dlc.ParkAdventures);
            m_DistrictNames.GetRows(m_NameScratch, m_DistrictAreas, parksOwned);
            bool parks = parksOwned || m_NameScratch.Exists(row => !row.Global && row.Type == Game.Areas.AreaType.OverlayDistrict);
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
                // Native label RGB is used in the linear render path; the panel
                // displays sRGB. Keep the picker and preview in display space.
                writer.PropertyName("color"); writer.Write(((Color)row.Color).gamma);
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
