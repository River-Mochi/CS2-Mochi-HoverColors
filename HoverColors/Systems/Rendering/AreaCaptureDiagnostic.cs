// <copyright file="AreaCaptureDiagnostic.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

#if DEBUG
// <copyright file="AreaCaptureDiagnostic.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

using System;

namespace HoverColors.Systems
{
    // Temporary, opt-in and read-only. Logs what AreaBorderWidthCaptureSystem decided and what the
    // scale job matched, only when the reported values change. No rendering or setting writes.
    internal static class AreaCaptureDiagnostic
    {
        internal const string kLaunchArgument = "--hovercolors-area-capture-diagnostics";
        private static string s_LastKey = string.Empty;

        internal static readonly bool Enabled = Array.Exists(Environment.GetCommandLineArgs(),
            value => string.Equals(value, kLaunchArgument, StringComparison.OrdinalIgnoreCase));

        internal static void LogIfChanged(string key, string detail)
        {
            if (!Enabled || key == s_LastKey) return;
            s_LastKey = key;
            CS2Shared.RiverMochi.LogUtils.Info("[AreaCapture] " + detail);
        }
    }
}
#endif
