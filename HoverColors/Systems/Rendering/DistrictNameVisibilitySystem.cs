// <copyright file="DistrictNameVisibilitySystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// CityWatchdog owns name suppression when installed. Otherwise HC suppresses
// only the same native name mesh ready flags, never the district marker flags.
namespace HoverColors.Systems
{
    using System;
    using System.Reflection;
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Areas;
    using Game.Rendering;
    using UnityEngine;

    public partial class DistrictNameVisibilitySystem : GameSystemBase
    {
        private AreaBufferSystem m_AreaBuffer = null!;
        private FieldInfo? m_AreaDataField;
        private FieldInfo? m_ReadyField;
        private readonly AreaType[] m_Types = { AreaType.District, AreaType.OverlayDistrict };
        private readonly object?[] m_AreaData = new object?[2];
        private static readonly object s_Hidden = false;
        private bool m_Suppressed;
        private bool m_NameLayersResolved;
        private bool m_CityReady;
        private bool m_CheckedCwd;
        private bool m_CwdUnsupported;
        private Game.Settings.Setting? m_CwdSettings;
        private Func<bool>? m_CwdGetHidden;
        private Action<bool>? m_CwdSetHidden;
        private bool m_Failed;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            m_AreaDataField = typeof(AreaBufferSystem).GetField("m_AreaTypeData", flags);
            m_ReadyField = m_AreaDataField?.FieldType.GetElementType()?.GetField("m_HasNameMesh", flags);
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            RestoreVanilla();
            m_CityReady = false;
            m_CheckedCwd = false;
            m_CwdUnsupported = false;
            m_CwdSettings = null;
            m_CwdGetHidden = null;
            m_CwdSetHidden = null;
            m_Failed = false;
            m_NameLayersResolved = false;
            Array.Clear(m_AreaData, 0, m_AreaData.Length);
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            m_CityReady = mode == GameMode.Game;
        }

        protected override void OnDestroy()
        {
            RestoreVanilla();
            base.OnDestroy();
        }

        // Bind the existing CWD setting once per city. CWD's own OnUpdate
        // observes changes and updates its binding/render filter; no competing
        // mesh writes and no hard reference to the optional mod.
        private void BindCityWatchdog()
        {
            if (m_CheckedCwd || !m_CityReady) return;
            m_CheckedCwd = true;
            try
            {
                const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type? mod = assembly.GetType("CityWatchdog.Mod", false);
                    if (mod == null) continue;
                    PropertyInfo? settingsProperty = mod.GetProperty("Settings", flags);
                    if (settingsProperty == null) { m_CwdUnsupported = true; break; }
                    if (settingsProperty.GetValue(null) is not Game.Settings.Setting settings) break; // not enabled
                    PropertyInfo? hidden = settings.GetType().GetProperty("HideDistrictNames");
                    if (hidden?.PropertyType != typeof(bool) || hidden.GetMethod == null || hidden.SetMethod == null)
                    {
                        m_CwdUnsupported = true;
                        break;
                    }

                    m_CwdGetHidden = (Func<bool>)hidden.GetMethod.CreateDelegate(typeof(Func<bool>), settings);
                    m_CwdSetHidden = (Action<bool>)hidden.SetMethod.CreateDelegate(typeof(Action<bool>), settings);
                    m_CwdSettings = settings;
                    break;
                }
            }
            catch (Exception ex)
            {
                m_CwdGetHidden = null;
                m_CwdSetHidden = null;
                m_CwdSettings = null;
                m_CwdUnsupported = true;
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] CityWatchdog visibility bridge unavailable: {ex.Message}");
            }
            if (m_CwdUnsupported)
                CS2Shared.RiverMochi.LogUtils.Info("[DistrictNames] Existing CityWatchdog uses an unsupported names setting; HC will not override its visibility.");
        }

        internal bool Available
        {
            get
            {
                BindCityWatchdog();
                return m_CityReady && !m_CwdUnsupported && (m_CwdSettings != null ||
                    (!m_Failed && m_ReadyField?.FieldType == typeof(bool)));
            }
        }

        internal bool NamesHidden
        {
            get
            {
                BindCityWatchdog();
                return m_CwdGetHidden?.Invoke() ?? (Mod.Settings?.HideDistrictNames ?? false);
            }
        }

        internal bool SetNamesHidden(bool hidden)
        {
            if (!Available) return false;
            if (m_CwdSettings != null)
            {
                // CWD 1.5.2 treats this setter as a player action. Call it even when
                // the global flag matches, since the two native types can differ.
                m_CwdSetHidden?.Invoke(hidden);
                try { m_CwdSettings.ApplyAndSave(); }
                catch (Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] CityWatchdog settings save failed: {ex.Message}"); }
                return true;
            }
            if (NamesHidden == hidden) return true;
            if (Mod.Settings == null) return false;
            Mod.Settings.HideDistrictNames = hidden;
            Mod.Settings.ApplyAndSave();
            if (!hidden) RestoreVanilla();
            return true;
        }

        protected override void OnUpdate()
        {
            if (!m_CityReady || !Available || m_CwdSettings != null || !NamesHidden)
            {
                if (m_Suppressed) RestoreVanilla();
                return;
            }

            try
            {
                if (!m_NameLayersResolved)
                {
                    if (m_AreaDataField?.GetValue(m_AreaBuffer) is not Array data) return;
                    for (int i = 0; i < m_Types.Length; i++)
                        m_AreaData[i] = data.GetValue((int)m_Types[i]);
                    m_NameLayersResolved = true;
                }

                m_Suppressed = true;
                for (int i = 0; i < m_Types.Length; i++)
                {
                    if (m_AreaData[i] == null) continue;
                    // Complete any pending vanilla rebuild before hiding its ready flag.
                    m_AreaBuffer.GetNameMesh(m_Types[i], out _, out _);
                    m_ReadyField!.SetValue(m_AreaData[i], s_Hidden);
                }
            }
            catch (Exception ex)
            {
                m_Failed = true;
                RestoreVanilla();
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] Name visibility unavailable: {ex.Message}");
            }
        }

        internal void RestoreVanilla()
        {
            if (!m_Suppressed) return;
            m_Suppressed = false;
            for (int i = 0; i < m_Types.Length; i++)
            {
                if (m_AreaData[i] == null) continue;
                try
                {
                    m_AreaBuffer.GetNameMesh(m_Types[i], out Mesh mesh, out int count);
                    bool hasNames = false;
                    if (mesh != null)
                    {
                        for (int j = 0; j < Math.Min(count, mesh.subMeshCount); j++)
                            hasNames |= mesh.GetSubMesh(j).vertexCount > 0;
                    }
                    m_ReadyField?.SetValue(m_AreaData[i], hasNames);
                }
                catch (Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] Name visibility restore failed: {ex.Message}"); }
            }
        }
    }
}
