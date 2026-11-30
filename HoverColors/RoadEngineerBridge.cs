// Copyright (C) 2026 River-Mochi.
// GPL-3.0-or-later with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION.
namespace HoverColors
{
    using System;

    // Public integration contract for Road & Rail Engineer. No RRE assembly reference.
    // RRE is the sole construction tooltip processor; HC forwards controls only.
    // The legacy openSettings callback name is retained for bridge compatibility.
    // Current RRE uses that callback to toggle its main panel.
    public static class RoadEngineerBridge
    {
        private static Func<bool>? s_ClutterEnabled;
        private static Action? s_ToggleClutter;
        private static Action? s_OpenSettings;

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

        public static void Release()
        {
            s_ToggleClutter = null;
            s_ClutterEnabled = null;
            s_OpenSettings = null;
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
