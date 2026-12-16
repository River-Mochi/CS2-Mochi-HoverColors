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
        private RawValueBinding m_DistrictNameRows = null!;
        private ValueBinding<bool> m_DistrictNamesAvailable = null!;
        private readonly List<DistrictNameColorSystem.Row> m_NameRows = new List<DistrictNameColorSystem.Row>();
        private readonly List<DistrictNameColorSystem.Row> m_NameScratch = new List<DistrictNameColorSystem.Row>();
        private float m_NextDistrictListRefresh;

        private void RegisterDistrictNameBindings()
        {
            RegisterDistrictAreaControls();
            m_DistrictNames = World.GetOrCreateSystemManaged<DistrictNameColorSystem>();
            m_DistrictNamesAvailable = AddValueBinding("DistrictNamesAvailable", false);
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
            AddBinding(new TriggerBinding(Mod.ModId, "RefreshDistrictNameRows", () => RefreshDistrictNameRows(true)));
        }

        private void RefreshDistrictNameRows(bool force = false)
        {
            RefreshDistrictAreaControls();
            bool available = m_DistrictNames.Available;
            UpdateIfChanged(m_DistrictNamesAvailable, available);

            if (!available && m_NameRows.Count != 0)
            {
                m_NameRows.Clear();
                m_DistrictNameRows.Update();
            }
            if (!m_DistrictNameRows.active) return;
            float now = UnityEngine.Time.unscaledTime;
            if (!force && now < m_NextDistrictListRefresh) return;
            m_NextDistrictListRefresh = now + 0.5f;

            m_DistrictNames.GetRows(m_NameScratch);
            bool changed = m_NameRows.Count != m_NameScratch.Count;
            for (int i = 0; !changed && i < m_NameRows.Count; i++)
            {
                var a = m_NameRows[i];
                var b = m_NameScratch[i];
                changed = a.Entity != b.Entity || a.Type != b.Type || a.Name != b.Name ||
                    !a.Color.Equals(b.Color) || a.Custom != b.Custom || a.Global != b.Global;
            }
            if (!changed && !force) return;
            m_NameRows.Clear();
            m_NameRows.AddRange(m_NameScratch);
            m_DistrictNameRows.Update();
        }

        private void WriteDistrictNameRows(IJsonWriter writer)
        {
            writer.ArrayBegin((uint)m_NameRows.Count);
            foreach (var row in m_NameRows)
            {
                writer.TypeBegin("HoverColors.DistrictNameRow");
                writer.PropertyName("entity"); writer.Write(row.Entity);
                writer.PropertyName("type"); writer.Write((int)row.Type);
                writer.PropertyName("name"); writer.Write(row.Name);
                // Native label RGB is used in the linear render path; the panel
                // displays sRGB. Keep the picker and preview in display space.
                writer.PropertyName("color"); writer.Write(((Color)row.Color).gamma);
                writer.PropertyName("custom"); writer.Write(row.Custom);
                writer.PropertyName("global"); writer.Write(row.Global);
                writer.TypeEnd();
            }
            writer.ArrayEnd();
        }
    }
}
