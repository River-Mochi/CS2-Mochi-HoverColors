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
        private ValueBinding<float> m_ParkDistrictBorderWidth = null!;
        private ValueBinding<float> m_ParkDistrictBorderOpacity = null!;
        private ValueBinding<float> m_ParkDistrictFillOpacity = null!;
        private ValueBinding<bool> m_DistrictScaleWithZoom = null!;
        private ValueBinding<bool> m_ParkDistrictScaleWithZoom = null!;
        private ValueBinding<float> m_DistrictGlowStrength = null!;
        private ValueBinding<float> m_ParkDistrictGlowStrength = null!;
        private ValueBinding<bool> m_DistrictAppearanceExpanded = null!;
        private float m_DistrictAreaSaveDue;

        private void RegisterDistrictAreaControls()
        {
            m_DistrictBorderWidth = AddValueBinding("DistrictBorderWidth", 1f);
            m_DistrictDrawingWidth = AddValueBinding("DistrictDrawingWidth", 1f);
            AddBinding(new TriggerBinding<float>(Mod.ModId, "SetDistrictDrawingWidth", SetDistrictDrawingWidth));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetDistrictDrawingWidth", () => SetDistrictDrawingWidth(1f)));
            m_DistrictBorderOpacity = AddValueBinding("DistrictBorderOpacity", 0.5f);
            m_DistrictFillOpacity = AddValueBinding("DistrictFillOpacity", 0.25f);

            m_ParkDistrictBorderWidth = AddValueBinding("ParkDistrictBorderWidth", 1f);
            m_ParkDistrictBorderOpacity = AddValueBinding("ParkDistrictBorderOpacity", -1f);
            m_ParkDistrictFillOpacity = AddValueBinding("ParkDistrictFillOpacity", -1f);
            m_DistrictScaleWithZoom = AddValueBinding("DistrictScaleWithZoom", false);
            m_ParkDistrictScaleWithZoom = AddValueBinding("ParkDistrictScaleWithZoom", false);
            m_DistrictGlowStrength = AddValueBinding("DistrictGlowStrength", 1f);
            m_ParkDistrictGlowStrength = AddValueBinding("ParkDistrictGlowStrength", 1f);

            m_DistrictAppearanceExpanded = AddValueBinding("DistrictAppearanceExpanded", Mod.Settings?.DistrictAppearanceExpanded ?? true);
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetDistrictAppearanceExpanded", SetDistrictAppearanceExpanded));

            RegisterDistrictAppearanceTriggers(false);
            RegisterDistrictAppearanceTriggers(true);
        }

        private void RegisterDistrictAppearanceTriggers(bool park)
        {
            string prefix = park ? "ParkDistrict" : "District";
            AddBinding(new TriggerBinding<float>(Mod.ModId, "Set" + prefix + "BorderWidth", scale => SetDistrictBorderWidth(scale, park)));
            AddBinding(new TriggerBinding(Mod.ModId, "Reset" + prefix + "BorderWidth", () => SetDistrictBorderWidth(1f, park)));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "Set" + prefix + "BorderOpacity", opacity => SetDistrictOpacity(opacity, false, false, park)));
            AddBinding(new TriggerBinding(Mod.ModId, "Reset" + prefix + "BorderOpacity", () => SetDistrictOpacity(0f, false, true, park)));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "Set" + prefix + "FillOpacity", opacity => SetDistrictOpacity(opacity, true, false, park)));
            AddBinding(new TriggerBinding(Mod.ModId, "Reset" + prefix + "FillOpacity", () => SetDistrictOpacity(0f, true, true, park)));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "Set" + prefix + "ScaleWithZoom", enabled => SetDistrictScaleWithZoom(enabled, park)));
            AddBinding(new TriggerBinding<float>(Mod.ModId, "Set" + prefix + "GlowStrength", strength => SetDistrictGlowStrength(strength, park)));
            AddBinding(new TriggerBinding(Mod.ModId, "Reset" + prefix + "GlowStrength", () => SetDistrictGlowStrength(1f, park)));
        }

        private void SetDistrictAppearanceExpanded(bool expanded)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || settings.DistrictAppearanceExpanded == expanded) return;
            settings.DistrictAppearanceExpanded = expanded;
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void SetDistrictScaleWithZoom(bool enabled, bool park)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || enabled == (park ? settings.ParkDistrictScaleWithZoom : settings.DistrictScaleWithZoom)) return;
            if (park) settings.ParkDistrictScaleWithZoom = enabled;
            else settings.DistrictScaleWithZoom = enabled;
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void SetDistrictGlowStrength(float value, bool park)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(value) || float.IsInfinity(value)) return;
            float strength = Mathf.Round(DistrictOutlineWidthSystem.NormalizeGlow(value) * 20f) / 20f;
            float old = park ? settings.ParkDistrictGlowStrength : settings.DistrictGlowStrength;
            if (Mathf.Approximately(strength, old)) return;
            if (park) settings.ParkDistrictGlowStrength = strength;
            else settings.DistrictGlowStrength = strength;
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void SetDistrictDrawingWidth(float value)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(value) || float.IsInfinity(value)) return;
            float scale = Mathf.Round(DistrictDrawingWidthSystem.Normalize(value) * 10f) / 10f;
            if (Mathf.Approximately(scale, settings.DistrictDrawingWidthScale)) return;
            settings.DistrictDrawingWidthScale = scale;
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void SetDistrictBorderWidth(float value, bool park)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(value) || float.IsInfinity(value)) return;
            float scale = Mathf.Round(DistrictOutlineWidthSystem.Normalize(value) * 10f) / 10f;
            float old = park ? settings.ParkDistrictBorderWidthScale : settings.DistrictBorderWidthScale;
            if (Mathf.Approximately(scale, old)) return;
            if (park) settings.ParkDistrictBorderWidthScale = scale;
            else settings.DistrictBorderWidthScale = scale;
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void SetDistrictOpacity(float value, bool fill, bool reset, bool park)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(value) || float.IsInfinity(value)) return;
            float opacity = reset ? -1f : Mathf.Clamp01(value) * (fill ? 4f : 1f);
            float old = park
                ? (fill ? settings.ParkDistrictFillOpacityOverride : settings.ParkDistrictBorderOpacityOverride)
                : (fill ? settings.DistrictFillOpacityOverride : settings.DistrictBorderOpacityOverride);
            if (Mathf.Approximately(old, opacity)) return;
            if (park)
            {
                if (fill) settings.ParkDistrictFillOpacityOverride = opacity;
                else settings.ParkDistrictBorderOpacityOverride = opacity;
            }
            else
            {
                if (fill) settings.DistrictFillOpacityOverride = opacity;
                else settings.DistrictBorderOpacityOverride = opacity;
            }
            Game.Rendering.AreaBufferSystem areaBuffer = World.GetOrCreateSystemManaged<Game.Rendering.AreaBufferSystem>();
            areaBuffer.SetAreaTypeDirty(park ? Game.Areas.AreaType.OverlayDistrict : Game.Areas.AreaType.District);
            m_DistrictAreaSaveDue = UnityEngine.Time.unscaledTime + 0.35f;
            RefreshDistrictAreaControls();
        }

        private void RefreshDistrictAreaControls()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null) return;

            float fill = settings.DistrictFillOpacityOverride;
            float edge = settings.DistrictBorderOpacityOverride;
            UpdateIfChanged(m_DistrictDrawingWidth, DistrictDrawingWidthSystem.Normalize(settings.DistrictDrawingWidthScale));
            UpdateIfChanged(m_DistrictBorderWidth, DistrictOutlineWidthSystem.Normalize(settings.DistrictBorderWidthScale));
            UpdateIfChanged(m_DistrictFillOpacity, fill >= 0f ? Mathf.Clamp01(fill * 0.25f) :
                DistrictColorSystem.CapturedDistrictFillColor.a * 0.25f);
            UpdateIfChanged(m_DistrictBorderOpacity, edge >= 0f ? Mathf.Clamp01(edge) :
                DistrictColorSystem.CapturedDistrictEdgeColor.a);

            UpdateIfChanged(m_ParkDistrictBorderWidth, DistrictOutlineWidthSystem.Normalize(settings.ParkDistrictBorderWidthScale));
            float parkFill = settings.ParkDistrictFillOpacityOverride;
            float parkEdge = settings.ParkDistrictBorderOpacityOverride;
            UpdateIfChanged(m_ParkDistrictFillOpacity, parkFill >= 0f ? Mathf.Clamp01(parkFill * 0.25f) : -1f);
            UpdateIfChanged(m_ParkDistrictBorderOpacity, parkEdge >= 0f ? Mathf.Clamp01(parkEdge) : -1f);
            UpdateIfChanged(m_DistrictScaleWithZoom, settings.DistrictScaleWithZoom);
            UpdateIfChanged(m_ParkDistrictScaleWithZoom, settings.ParkDistrictScaleWithZoom);
            UpdateIfChanged(m_DistrictGlowStrength, DistrictOutlineWidthSystem.NormalizeGlow(settings.DistrictGlowStrength));
            UpdateIfChanged(m_ParkDistrictGlowStrength, DistrictOutlineWidthSystem.NormalizeGlow(settings.ParkDistrictGlowStrength));
            UpdateIfChanged(m_DistrictAppearanceExpanded, settings.DistrictAppearanceExpanded);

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
