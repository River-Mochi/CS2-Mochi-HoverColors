// <copyright file="HoverColorsUISystem.InvisibleNetworks.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

using Colossal.UI.Binding;
using Game;
using Game.Rendering;
using Game.Tools;

namespace HoverColors.UI
{
    public partial class HoverColorsUISystem
    {
        // UI-facing values used by the city panel's dashed network button.
        private const int kInvisibleNetworksHidden = 0;
        private const int kInvisibleNetworksVanilla = 1;
        private const int kInvisibleNetworksStronger = 2;

        private RenderingSystem m_MarkerRenderingSystem = null!;
        private ToolSystem m_MarkerToolSystem = null!;
        private ValueBinding<int> m_InvisibleNetworkVisibilityBinding = null!;
        private ValueBinding<int> m_InvisibleNetworkIntensityBinding = null!;

        private void RegisterInvisibleNetworkVisibility()
        {
            m_MarkerRenderingSystem = World.GetOrCreateSystemManaged<RenderingSystem>();
            m_MarkerToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_InvisibleNetworkVisibilityBinding =
                AddValueBinding("InvisibleNetworkVisibility", GetInvisibleNetworkVisibility());
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleInvisibleNetworkVisibility", ToggleInvisibleNetworkVisibility));
            m_InvisibleNetworkIntensityBinding = AddValueBinding("InvisibleNetworkIntensityPercent", GetInvisibleNetworkIntensity());
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetInvisibleNetworkIntensity", SetInvisibleNetworkIntensity));
        }

        private int GetInvisibleNetworkVisibility()
        {
            if (!m_MarkerRenderingSystem.markersVisible)
            {
                return kInvisibleNetworksHidden;
            }

            return GetInvisibleNetworkIntensity() > 50
                ? kInvisibleNetworksStronger
                : kInvisibleNetworksVanilla;
        }

        private void SyncInvisibleNetworkVisibility()
        {
            UpdateIfChanged(m_InvisibleNetworkVisibilityBinding, GetInvisibleNetworkVisibility());
            UpdateIfChanged(m_InvisibleNetworkIntensityBinding, GetInvisibleNetworkIntensity());
        }

        private static int GetInvisibleNetworkIntensity()
        {
            return System.Math.Max(50, System.Math.Min(100, Mod.Settings?.InvisibleNetworkIntensityPercent ?? 50));
        }

        private void SetInvisibleNetworkIntensity(int value)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || !m_MarkerToolSystem.actionMode.IsGame()) return;
            int intensity = System.Math.Max(50, System.Math.Min(100, value));
            if (settings.InvisibleNetworkIntensityPercent != intensity)
            {
                settings.InvisibleNetworkIntensityPercent = intensity;
                settings.ApplyAndSave();
            }
            SyncInvisibleNetworkVisibility();
        }

        private void ToggleInvisibleNetworkVisibility()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || !m_MarkerToolSystem.actionMode.IsGame())
            {
                return;
            }

            // Visibility is independent of the intensity preference in Options.
            m_MarkerRenderingSystem.markersVisible = !m_MarkerRenderingSystem.markersVisible;
            SyncInvisibleNetworkVisibility();
        }
    }
}
