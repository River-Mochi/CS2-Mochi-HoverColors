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
        private FieldInfo? m_AreaData;
        private FieldInfo? m_Material;
        private Material? m_OwnedMaterial;
        private Vector4 m_Original;
        private Vector4 m_LastWritten;
        private bool m_InCity;
        private bool m_Failed;

        internal static float Normalize(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) || value <= 0f ? 1f : Mathf.Clamp(value, 0.3f, 3f);

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            m_AreaData = typeof(AreaBufferSystem).GetField("m_AreaTypeData", flags);
            m_Material = m_AreaData?.FieldType.GetElementType()?.GetField("m_Material", flags);
            if (m_Material?.FieldType != typeof(Material))
            {
                m_Failed = true;
                Mod.s_Log.Warn("[DistrictWidth] Native district outline material unavailable.");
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
            float scale = Normalize(Mod.Settings?.DistrictBorderWidthScale ?? 1f);
            if (!m_InCity || m_Failed || scale == 1f)
            {
                RestoreVanilla();
                return;
            }

            try
            {
                Array? data = m_AreaData?.GetValue(m_AreaBuffer) as Array;
                object? layer = data?.GetValue((int)AreaType.District);
                Material? material = layer == null ? null : m_Material?.GetValue(layer) as Material;
                if (material != m_OwnedMaterial) RestoreVanilla();
                if (material == null) return;

                Vector4 current = material.GetVector(s_AreaParameters);
                if (!(current.x > 0f && current.y > 0f) || float.IsInfinity(current.x) || float.IsInfinity(current.y)) return;
                if (m_OwnedMaterial == null || !current.Equals(m_LastWritten))
                    m_Original = current;

                Vector4 target = new Vector4(m_Original.x * scale, m_Original.y * scale, m_Original.z, m_Original.w);
                if (!current.Equals(target)) material.SetVector(s_AreaParameters, target);
                m_OwnedMaterial = material;
                m_LastWritten = target;
            }
            catch (Exception ex)
            {
                m_Failed = true;
                RestoreVanilla();
                Mod.s_Log.Warn($"[DistrictWidth] Disabled: {ex.Message}");
            }
        }

        internal void RestoreVanilla()
        {
            if (m_OwnedMaterial != null &&
                m_OwnedMaterial.GetVector(s_AreaParameters).Equals(m_LastWritten))
                m_OwnedMaterial.SetVector(s_AreaParameters, m_Original);
            m_OwnedMaterial = null;
        }
    }
}
