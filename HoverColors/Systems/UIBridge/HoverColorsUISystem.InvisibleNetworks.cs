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

        private void RegisterInvisibleNetworkVisibility()
        {
            m_MarkerRenderingSystem = World.GetOrCreateSystemManaged<RenderingSystem>();
            m_MarkerToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_InvisibleNetworkVisibilityBinding =
                AddValueBinding("InvisibleNetworkVisibility", GetInvisibleNetworkVisibility());
            AddBinding(new TriggerBinding(Mod.ModId, "CycleInvisibleNetworkVisibility", CycleInvisibleNetworkVisibility));
        }

        private int GetInvisibleNetworkVisibility()
        {
            if (!m_MarkerRenderingSystem.markersVisible)
            {
                return kInvisibleNetworksHidden;
            }

            return Mod.Settings?.BoostInvisibleNetworks == true
                ? kInvisibleNetworksStronger
                : kInvisibleNetworksVanilla;
        }

        private void SyncInvisibleNetworkVisibility()
        {
            UpdateIfChanged(m_InvisibleNetworkVisibilityBinding, GetInvisibleNetworkVisibility());
        }

        private void CycleInvisibleNetworkVisibility()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || !m_MarkerToolSystem.actionMode.IsGame())
            {
                return;
            }

            int current = GetInvisibleNetworkVisibility();
            m_MarkerRenderingSystem.markersVisible = current != kInvisibleNetworksStronger;

            // Reveal uses the current Options preference. The next click in Vanilla boosts
            // the markers, and hiding from Stronger returns this button to the start of its cycle.
            if (current != kInvisibleNetworksHidden)
            {
                settings.BoostInvisibleNetworks = current == kInvisibleNetworksVanilla;
                settings.ApplyAndSave();
            }

            SyncInvisibleNetworkVisibility();
        }
    }
}
