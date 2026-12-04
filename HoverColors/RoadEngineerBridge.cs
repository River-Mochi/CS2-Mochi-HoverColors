// <copyright file="RoadEngineerBridge.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Share engineering controls and arc color with Civil Engineer.

namespace HoverColors
{
    using System;

    // Public integration contract for Civil Engineer (CEN). No CEN assembly reference.
    // CEN is the sole construction tooltip processor; HC forwards controls only.
    // The legacy openSettings callback name is retained for bridge compatibility.
    // CEN uses that callback to toggle its Network Stats panel.
    public static class RoadEngineerBridge
    {
        private static Func<bool>? s_ClutterEnabled;
        private static Action? s_ToggleClutter;
        private static Action? s_OpenSettings;
        private static Func<bool>? s_PanelVisible;

        internal static bool PanelVisible => s_PanelVisible?.Invoke() ?? false;

        public static bool Claimed => s_ToggleClutter != null;
        internal static bool ClutterEnabled => s_ClutterEnabled?.Invoke() ?? false;

        public static bool TryClaim(Func<bool> clutterEnabled, Action toggleClutter, Action openSettings)
        {
            if (Mod.Settings == null || Claimed || clutterEnabled == null
                || toggleClutter == null || openSettings == null) return false;
            s_ClutterEnabled = clutterEnabled;
            s_OpenSettings = openSettings;
            s_ToggleClutter = toggleClutter;
            return true;
        }

        public static bool TryClaimWithPanelState(Func<bool> clutterEnabled, Action toggleClutter, Action openSettings, Func<bool> panelVisible)
        {
            if (panelVisible == null || !TryClaim(clutterEnabled, toggleClutter, openSettings)) return false;
            s_PanelVisible = panelVisible;
            return true;
        }

        // Presets may snapshot the effective arc, but HC remains the owner of the live setting.
        public static float[] GetArcColor()
        {
            UnityEngine.Color color = Systems.GuidelineColorSystem.GetAngleIndicatorColor(Mod.Settings);
            return new[] { color.r, color.g, color.b };
        }

        public static void SetArcColor(float r, float g, float b)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || float.IsNaN(r) || float.IsInfinity(r) || float.IsNaN(g) || float.IsInfinity(g) || float.IsNaN(b) || float.IsInfinity(b)) return;
            r = UnityEngine.Mathf.Clamp01(r);
            g = UnityEngine.Mathf.Clamp01(g);
            b = UnityEngine.Mathf.Clamp01(b);
            if (!settings.GuidelineVanillaToggleActive && settings.AngleArcR == r && settings.AngleArcG == g && settings.AngleArcB == b) return;
            settings.AngleArcR = r;
            settings.AngleArcG = g;
            settings.AngleArcB = b;
            settings.GuidelineVanillaToggleActive = false;
            settings.ApplyAndSave();
        }

        public static void Release()
        {
            s_ToggleClutter = null;
            s_ClutterEnabled = null;
            s_OpenSettings = null;
            s_PanelVisible = null;
        }

        internal static bool TryToggleClutter()
        {
            if (s_ToggleClutter == null) return false;
            s_ToggleClutter.Invoke();
            return true;
        }

        internal static void OpenSettings() => s_OpenSettings?.Invoke();
    }
}
