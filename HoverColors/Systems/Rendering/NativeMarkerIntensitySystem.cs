// <copyright file="NativeMarkerIntensitySystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

using System;
using Colossal.Serialization.Entities;
using Game;
using Game.Rendering;
using Game.Tools;
using UnityEngine;

namespace HoverColors.Systems
{
    public partial class NativeMarkerIntensitySystem : GameSystemBase
    {
        internal const int kVanillaIntensity = 50;
        internal const int kMaximumIntensity = 100;
        private const int kIntensityStep = 25;
        private const float kRefreshInterval = 1f;

        private NativeMarkerBatchDefaults m_Defaults = null!;
        private RenderingSystem m_Rendering = null!;
        private ToolSystem m_Tools = null!;
        private int m_AppliedIntensity = kVanillaIntensity;
        private float m_NextRefresh;

        internal static int NormalizeIntensity(int value)
        {
            int clamped = Math.Max(kVanillaIntensity, Math.Min(kMaximumIntensity, value));
            int steps = (clamped - kVanillaIntensity + kIntensityStep / 2) / kIntensityStep;
            return kVanillaIntensity + steps * kIntensityStep;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Defaults = new NativeMarkerBatchDefaults(World.GetOrCreateSystemManaged<BatchManagerSystem>());
            m_Rendering = World.GetOrCreateSystemManaged<RenderingSystem>();
            m_Tools = World.GetOrCreateSystemManaged<ToolSystem>();
        }

        protected override void OnUpdate()
        {
            try { UpdateIntensity(); }
            catch (Exception ex)
            {
                Enabled = false;
                CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkers] Intensity adjustment stopped for this session: {ex}");
                try { Restore(); }
                catch (Exception restoreError)
                {
                    CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkers] Restoration failed; will retry at teardown: {restoreError}");
                }
            }
        }

        private void UpdateIntensity()
        {
            int intensity = m_Rendering.markersVisible && m_Tools.actionMode.IsGameOrEditor()
                ? NormalizeIntensity(Mod.Settings?.InvisibleNetworkIntensityPercent ?? kVanillaIntensity)
                : kVanillaIntensity;

            if (intensity == kVanillaIntensity)
            {
                Restore();
                return;
            }

            float now = UnityEngine.Time.realtimeSinceStartup;
            if (intensity == m_AppliedIntensity && now < m_NextRefresh) return;

            // A periodic refresh catches vanilla batch creation, merges and property rebuilds.
            float strength = (float)(intensity - kVanillaIntensity) / (kMaximumIntensity - kVanillaIntensity);
            m_Defaults.Apply(Mathf.Lerp(1f, NativeMarkerBatchDefaults.kStrongestAlphaMultiplier, strength));
            m_AppliedIntensity = intensity;
            m_NextRefresh = now + kRefreshInterval;
        }

        internal void Restore()
        {
            m_Defaults?.Restore();
            m_AppliedIntensity = kVanillaIntensity;
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            Restore();
            base.OnGamePreload(purpose, mode);
        }

        protected override void OnDestroy()
        {
            try { Restore(); }
            finally { base.OnDestroy(); }
        }
    }
}
