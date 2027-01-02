// <copyright file="DistrictOutlineWidthSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors.Systems
{
    using System;
    using System.Reflection;
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Areas;
    using Game.Rendering;
    using UnityEngine;

    // Scale only the regular district overlay material, not tool strokes or map tile lines.
    public partial class DistrictOutlineWidthSystem : GameSystemBase
    {
        private static readonly int s_AreaParameters = Shader.PropertyToID("colossal_AreaParameters");
        private AreaBufferSystem m_AreaBuffer = null!;
        private CameraUpdateSystem m_CameraSystem = null!;

        // Wider native edge band at a distance, without enlarging the transparent edge gap.
        private const float kZoomStart = 200f;
        private const float kZoomFull = 5000f;
        private const float kMaxZoomFactor = 32f;
        private const float kFarZoomStart = 2500f;
        private const float kFarZoomFull = 10000f;
        private const float kFarZoomBoost = 64f;
        private const float kMaxZoomWidth = 64f;
        private FieldInfo? m_AreaData;
        private FieldInfo? m_Material;
        private sealed class MaterialState
        {
            public Material? Material;
            public Vector4 Original;
            public Vector4 LastWritten;

            public void Restore()
            {
                if (Material != null && Material.GetVector(s_AreaParameters).Equals(LastWritten))
                    Material.SetVector(s_AreaParameters, Original);
                Material = null;
            }
        }

        private readonly AreaType[] m_Types = { AreaType.District, AreaType.OverlayDistrict };
        private readonly MaterialState[] m_States = { new(), new() };
        private bool m_InCity;
        private bool m_Failed;

        internal static float Normalize(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) || value <= 0f ? 1f : Mathf.Clamp(value, 0.3f, 3f);

        internal static float NormalizeGlow(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) ? 1f : Mathf.Clamp01(value);

        private static float ZoomFactor(float zoom)
        {
            if (float.IsNaN(zoom) || float.IsInfinity(zoom)) return 1f;
            float t = Mathf.InverseLerp(kZoomStart, kZoomFull, zoom);
            float far = Mathf.InverseLerp(kFarZoomStart, kFarZoomFull, zoom);
            return 1f + Mathf.Round((t * (kMaxZoomFactor - 1f) + far * kFarZoomBoost) * 4f) / 4f;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            m_CameraSystem = World.GetOrCreateSystemManaged<CameraUpdateSystem>();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            m_AreaData = typeof(AreaBufferSystem).GetField("m_AreaTypeData", flags);
            m_Material = m_AreaData?.FieldType.GetElementType()?.GetField("m_Material", flags);
            if (m_Material?.FieldType != typeof(Material))
            {
                m_Failed = true;
                CS2Shared.RiverMochi.LogUtils.Warn("[DistrictWidth] Native district outline material unavailable.");
            }
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            RestoreVanilla();
            m_InCity = false;
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode) =>
            m_InCity = mode == GameMode.Game;

        protected override void OnUpdate()
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (!m_InCity || m_Failed || settings == null)
            {
                RestoreVanilla();
                return;
            }

            float cityScale = Normalize(settings.DistrictBorderWidthScale);
            float parkScale = Normalize(settings.ParkDistrictBorderWidthScale);
            float cityGlow = NormalizeGlow(settings.DistrictGlowStrength);
            float parkGlow = NormalizeGlow(settings.ParkDistrictGlowStrength);
            float factor = settings.DistrictScaleWithZoom || settings.ParkDistrictScaleWithZoom
                ? ZoomFactor(m_CameraSystem.zoom) : 1f;
            float cityZoom = settings.DistrictScaleWithZoom ? factor : 1f;
            float parkZoom = settings.ParkDistrictScaleWithZoom ? factor : 1f;
            if (cityScale == 1f && parkScale == 1f && cityGlow == 1f && parkGlow == 1f &&
                cityZoom == 1f && parkZoom == 1f)
            {
                RestoreVanilla();
                return;
            }

            try
            {
                Array? data = m_AreaData?.GetValue(m_AreaBuffer) as Array;
                for (int i = 0; i < m_Types.Length; i++)
                {
                    MaterialState state = m_States[i];
                    bool park = m_Types[i] == AreaType.OverlayDistrict;
                    float scale = park ? parkScale : cityScale;
                    float zoomFactor = park ? parkZoom : cityZoom;
                    float glow = park ? parkGlow : cityGlow;
                    if (scale == 1f && zoomFactor == 1f && glow == 1f)
                    {
                        state.Restore();
                        continue;
                    }
                    object? layer = data?.GetValue((int)m_Types[i]);
                    Material? material = layer == null ? null : m_Material?.GetValue(layer) as Material;
                    if (material != state.Material) state.Restore();
                    if (material == null) continue;

                    Vector4 current = material.GetVector(s_AreaParameters);
                    if (!(current.x > 0f && current.y > 0f) || float.IsInfinity(current.x) || float.IsInfinity(current.y)) continue;
                    if (state.Material == null || !current.Equals(state.LastWritten))
                        state.Original = current;

                    // Width and style are independent. Preserve the signed city/park style
                    // and height fade, and apply zoom only to the edge-colour band.
                    float manualWidth = state.Original.y * scale;
                    float width = Mathf.Min(manualWidth * zoomFactor, Mathf.Max(manualWidth, kMaxZoomWidth));
                    Vector4 target = new(state.Original.x * scale, width, state.Original.z, state.Original.w * glow);
                    if (!current.Equals(target)) material.SetVector(s_AreaParameters, target);
                    state.Material = material;
                    state.LastWritten = target;
                }
            }
            catch (Exception ex)
            {
                m_Failed = true;
                RestoreVanilla();
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictWidth] Disabled: {ex.Message}");
            }
        }

        internal void RestoreVanilla()
        {
            foreach (MaterialState state in m_States) state.Restore();
        }
    }
}
