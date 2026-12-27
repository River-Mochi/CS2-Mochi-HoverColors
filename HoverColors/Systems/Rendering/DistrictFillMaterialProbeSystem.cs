// <copyright file="DistrictFillMaterialProbeSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

#if DEBUG
namespace HoverColors.Systems
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Text;
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Areas;
    using Game.Rendering;
    using UnityEngine;

    // Read-only Phase 3 research. Opt-in and never registered in Release.
    public partial class DistrictFillMaterialProbeSystem : GameSystemBase
    {
        internal const string kLaunchArgument = "--hovercolors-district-fill-probe";
        private const float kTimeoutSeconds = 30f;
        private const float kPollSeconds = 0.5f;
        private readonly AreaType[] m_Types = { AreaType.District, AreaType.OverlayDistrict };
        private readonly bool[] m_Dumped = new bool[2];
        private AreaBufferSystem m_AreaBuffer = null!;
        private FieldInfo? m_AreaData;
        private FieldInfo? m_Material;
        private bool m_Ready;
        private float m_Deadline;
        private float m_NextPoll;

        internal static bool Requested => Array.Exists(Environment.GetCommandLineArgs(),
            value => string.Equals(value, kLaunchArgument, StringComparison.OrdinalIgnoreCase));

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            m_AreaData = typeof(AreaBufferSystem).GetField("m_AreaTypeData", flags);
            m_Material = m_AreaData?.FieldType.GetElementType()?.GetField("m_Material", flags);
            if (m_Material?.FieldType != typeof(Material))
                CS2Shared.RiverMochi.LogUtils.Info("[DistrictFillProbe] Native material field unavailable; no probe will run.");
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode) => m_Ready = false;

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            Array.Clear(m_Dumped, 0, m_Dumped.Length);
            m_Ready = mode == GameMode.Game && m_Material?.FieldType == typeof(Material);
            m_NextPoll = UnityEngine.Time.unscaledTime;
            m_Deadline = m_NextPoll + kTimeoutSeconds;
        }

        protected override void OnUpdate()
        {
            if (!m_Ready) return;
            float now = UnityEngine.Time.unscaledTime;
            if (now < m_NextPoll) return;
            m_NextPoll = now + kPollSeconds;
            try
            {
                // Read the cloned materials directly. GetAreaBuffer can upload and
                // consume a pending native triangle list, so do not call it here.
                Array? data = m_AreaData?.GetValue(m_AreaBuffer) as Array;
                for (int i = 0; i < m_Types.Length; i++)
                {
                    if (m_Dumped[i] || data == null || (int)m_Types[i] >= data.Length) continue;
                    object? layer = data.GetValue((int)m_Types[i]);
                    Material? material = layer == null ? null : m_Material?.GetValue(layer) as Material;
                    if (material == null || material.shader == null) continue;

                    StringBuilder text = new StringBuilder();
                    text.AppendLine($"[DistrictFillProbe] {m_Types[i]} active material (read-only)");
                    NativeMarkerDiagnosticSystem.DumpMaterial(text, "area", material,
                        new HashSet<int>(), new Dictionary<int, string>());
                    DumpVector(text, material, "colossal_AreaParameters");
                    DumpVector(text, material, "colossal_EdgeFadeRange");
                    CS2Shared.RiverMochi.LogUtils.Info(text.ToString());
                    m_Dumped[i] = true;
                }

                if (m_Dumped[0] && m_Dumped[1])
                {
                    m_Ready = false;
                    CS2Shared.RiverMochi.LogUtils.Info("[DistrictFillProbe] Both native materials captured.");
                }
                else if (now >= m_Deadline)
                {
                    m_Ready = false;
                    CS2Shared.RiverMochi.LogUtils.Info($"[DistrictFillProbe] Timeout; District captured={m_Dumped[0]}, Park captured={m_Dumped[1]}.");
                }
            }
            catch (Exception ex)
            {
                m_Ready = false;
                CS2Shared.RiverMochi.LogUtils.Info($"[DistrictFillProbe] Stopped: {ex.Message}");
            }
        }

        private static void DumpVector(StringBuilder text, Material material, string name)
        {
            int id = Shader.PropertyToID(name);
            text.AppendLine(material.HasProperty(id)
                ? $"   {name} (explicit query)={material.GetVector(id)}"
                : $"   {name} not exposed as a material property");
        }
    }
}
#endif
