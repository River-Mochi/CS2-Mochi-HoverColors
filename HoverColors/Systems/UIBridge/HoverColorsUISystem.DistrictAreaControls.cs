// <copyright file="HoverColorsUISystem.DistrictAreaControls.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors.UI
{
    using Colossal.UI.Binding;
    using HoverColors.Systems;
    using UnityEngine;

    public partial class HoverColorsUISystem
    {
        private ValueBinding<float> m_DistrictBorderWidth = null!;
        private ValueBinding<float> m_DistrictDrawingWidth = null!;
        private ValueBinding<float> m_DistrictBorderOpacity = null!;
        private ValueBinding<float> m_DistrictFillOpacity = null!;
        private float m_DistrictAreaSaveDue;

        private void RegisterDistrictAreaControls()
        {
            m_DistrictBorderWidth = AddValueBinding("DistrictBorderWidth", 1f);
            m_DistrictDrawingWidth = AddValueBinding("DistrictDrawingWidth", 1f);
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetDistrictDrawingWidth", SetDistrictDrawingWidth));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetDistrictDrawingWidth", () => SetDistrictDrawingWidth(1f)));
            m_DistrictBorderOpacity = AddValueBinding("DistrictBorderOpacity", 0.5f);
            m_DistrictFillOpacity = AddValueBinding("DistrictFillOpacity", 0.25f);

            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetDistrictBorderWidth", scale => SetDistrictBorderWidth(scale)));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetDistrictBorderWidth", () => SetDistrictBorderWidth(1f)));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetDistrictBorderOpacity", opacity => SetDistrictOpacity(opacity, false, false)));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetDistrictBorderOpacity", () => SetDistrictOpacity(0f, false, true)));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetDistrictFillOpacity", opacity => SetDistrictOpacity(opacity, true, false)));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetDistrictFillOpacity", () => SetDistrictOpacity(0f, true, true)));
        }

        private void SetDistrictDrawingWidth(float value)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(value) || float.IsInfinity(value)) return;
            float scale = Mathf.Round(DistrictOutlineWidthSystem.Normalize(value) * 10f) / 10f;
            if (Mathf.Approximately(scale, settings.DistrictDrawingWidthScale)) return;
            settings.DistrictDrawingWidthScale = scale;
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void SetDistrictBorderWidth(float value)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(value) || float.IsInfinity(value)) return;
            float scale = Mathf.Round(DistrictOutlineWidthSystem.Normalize(value) * 10f) / 10f;
            if (Mathf.Approximately(scale, settings.DistrictBorderWidthScale)) return;
            settings.DistrictBorderWidthScale = scale;
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void SetDistrictOpacity(float value, bool fill, bool reset)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(value) || float.IsInfinity(value)) return;
            float opacity = reset ? -1f : Mathf.Clamp01(value) * (fill ? 4f : 1f);
            float old = fill ? settings.DistrictFillOpacityOverride : settings.DistrictBorderOpacityOverride;
            if (Mathf.Approximately(old, opacity)) return;
            if (fill) settings.DistrictFillOpacityOverride = opacity;
            else settings.DistrictBorderOpacityOverride = opacity;
            Game.Rendering.AreaBufferSystem areaBuffer = World.GetOrCreateSystemManaged<Game.Rendering.AreaBufferSystem>();
            areaBuffer.SetAreaTypeDirty(Game.Areas.AreaType.District);
            areaBuffer.SetAreaTypeDirty(Game.Areas.AreaType.OverlayDistrict);
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void RefreshDistrictAreaControls()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            float fill = settings.DistrictFillOpacityOverride;
            float edge = settings.DistrictBorderOpacityOverride;
            UpdateIfChanged(m_DistrictDrawingWidth, DistrictOutlineWidthSystem.Normalize(settings.DistrictDrawingWidthScale));
            UpdateIfChanged(m_DistrictBorderWidth, DistrictOutlineWidthSystem.Normalize(settings.DistrictBorderWidthScale));
            UpdateIfChanged(m_DistrictFillOpacity, fill >= 0f ? Mathf.Clamp01(fill * 0.25f) :
                DistrictColorSystem.CapturedDistrictFillColor.a * 0.25f);
            UpdateIfChanged(m_DistrictBorderOpacity, edge >= 0f ? Mathf.Clamp01(edge) :
                DistrictColorSystem.CapturedDistrictEdgeColor.a);

            if (m_DistrictAreaSaveDue > 0f && UnityEngine.Time.unscaledTime >= m_DistrictAreaSaveDue)
                FlushDistrictAreaSettings();
        }

        internal void FlushDistrictAreaSettings()
        {
            if (m_DistrictAreaSaveDue <= 0f) return;
            m_DistrictAreaSaveDue = 0f;
            Mod.Settings?.ApplyAndSave();
        }
    }
}
