// <copyright file="DistrictNameVisibilitySystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// HC owns names only. CWD 1.5.2 owns its combined native/extra marker state.
namespace HoverColors.Systems
{
    using System;
    using System.Reflection;
    using Colossal.Serialization.Entities;
    using Colossal.UI.Binding;
    using Game;
    using Game.Areas;
    using Game.City;
    using Game.Rendering;
    using Game.SceneFlow;
    using Game.Simulation;
    using Game.UI.InGame;
    using Unity.Entities;
    using UnityEngine;

    public partial class DistrictNameVisibilitySystem : GameSystemBase
    {
        private AreaBufferSystem m_AreaBuffer = null!;
        private CitySystem m_CitySystem = null!;
        private bool m_RestorePending;
        private SelectedInfoUISystem m_SelectedInfo = null!;
        private FieldInfo? m_AreaDataField;
        private FieldInfo? m_ReadyField;
        private readonly AreaType[] m_Types = { AreaType.District, AreaType.OverlayDistrict };
        private readonly object?[] m_AreaData = new object?[2];
        private static readonly object s_Hidden = false;
        private uint m_HiddenMask;
        private uint m_SuppressedMask;
        private bool m_NameLayersResolved;
        private bool m_CityReady;
        private bool m_CheckedCwd;
        private bool m_CwdActive;
        private bool m_Failed;
        private TriggerBinding<int>? m_NativeModeBinding;

        // Bind the CWD 1.5.2 methods once per city, without a hard
        // dependency or direct writes to its private marker mask or settings.
        private Action<DynamicBuffer<DistrictVisibilitySetting>>? m_CwdRestore;
        private Action<DynamicBuffer<DistrictVisibilitySetting>, bool>? m_CwdSync;
        private Func<DynamicBuffer<DistrictVisibilitySetting>, DistrictVisibilityType, bool, bool, bool>? m_CwdSetType;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            m_CitySystem = World.GetOrCreateSystemManaged<CitySystem>();
            m_SelectedInfo = World.GetOrCreateSystemManaged<SelectedInfoUISystem>();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            m_AreaDataField = typeof(AreaBufferSystem).GetField("m_AreaTypeData", flags);
            m_ReadyField = m_AreaDataField?.FieldType.GetElementType()?.GetField("m_HasNameMesh", flags);
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            if (mode != GameMode.Game || purpose == Purpose.NewGame || purpose == Purpose.LoadGame)
                ResetCity();
            base.OnGamePreload(purpose, mode);
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            if (mode == GameMode.Game && (purpose == Purpose.NewGame || purpose == Purpose.LoadGame))
            {
                m_CityReady = true;
                m_RestorePending = true;
                // Wait until all mods have completed their city-loading callbacks.
            }
        }

        protected override void OnDestroy()
        {
            ResetCity();
            base.OnDestroy();
        }

        private void ResetCity()
        {
            RestoreVanilla();
            m_HiddenMask = 0;
            m_CityReady = false;
            m_RestorePending = false;
            m_CheckedCwd = false;
            m_CwdActive = false;
            m_CwdRestore = null;
            m_CwdSync = null;
            m_CwdSetType = null;
            m_Failed = false;
            m_NameLayersResolved = false;
            Array.Clear(m_AreaData, 0, m_AreaData.Length);
            if (m_NativeModeBinding != null)
            {
                GameManager.instance?.userInterface?.bindings.RemoveBinding(m_NativeModeBinding);
                m_NativeModeBinding = null;
            }
        }

        private void BindCityWatchdog()
        {
            if (m_CheckedCwd || !m_CityReady) return;
            m_CheckedCwd = true;
            try
            {
                const BindingFlags staticFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
                const BindingFlags instanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type? mod = assembly.GetType("CityWatchdog.Mod", false);
                    if (mod == null) continue;
                    if (mod.GetProperty("Settings", staticFlags)?.GetValue(null) == null) continue;
                    m_CwdActive = true;
                    Type? type = assembly.GetType("CityWatchdog.Systems.DistrictNameControlSystem", false);
                    if (type == null) break;
                    ComponentSystemBase? system = World.GetExistingSystemManaged(type);
                    if (system == null) break;

                    Type buffer = typeof(DynamicBuffer<DistrictVisibilitySetting>);
                    MethodInfo? restore = type.GetMethod("RestorePreferences", instanceFlags, null, new[] { buffer }, null);
                    MethodInfo? sync = type.GetMethod("SyncFromNative", instanceFlags, null, new[] { buffer, typeof(bool) }, null);
                    MethodInfo? set = type.GetMethod("SetType", instanceFlags, null,
                        new[] { buffer, typeof(DistrictVisibilityType), typeof(bool), typeof(bool) }, null);
                    if (restore?.ReturnType != typeof(void) || sync?.ReturnType != typeof(void) || set?.ReturnType != typeof(bool)) break;

                    m_CwdRestore = (Action<DynamicBuffer<DistrictVisibilitySetting>>)restore.CreateDelegate(
                        typeof(Action<DynamicBuffer<DistrictVisibilitySetting>>), system);
                    m_CwdSync = (Action<DynamicBuffer<DistrictVisibilitySetting>, bool>)sync.CreateDelegate(
                        typeof(Action<DynamicBuffer<DistrictVisibilitySetting>, bool>), system);
                    m_CwdSetType = (Func<DynamicBuffer<DistrictVisibilitySetting>, DistrictVisibilityType, bool, bool, bool>)set.CreateDelegate(
                        typeof(Func<DynamicBuffer<DistrictVisibilitySetting>, DistrictVisibilityType, bool, bool, bool>), system);
                    break;
                }

                // Only the standalone both-hidden state needs this listener.
                // A vanilla Name Only click, even if repeated, explicitly shows names.
                if (!m_CwdActive)
                {
                    m_NativeModeBinding = new TriggerBinding<int>("DistrictVisibilitySection", "setVisibilityMode", OnNativeModeSelected);
                    GameManager.instance.userInterface.bindings.AddBinding(m_NativeModeBinding);
                }
            }
            catch (Exception ex)
            {
                m_Failed = true;
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] Visibility bridge unavailable: {ex.Message}");
            }

            // CWD owns effective name/marker state when installed. Do not replay
            // HC's standalone preference or leave it pending for a later load.
            if (m_CwdActive)
                SetHiddenMask(0);

            if (m_CwdActive && m_CwdSetType == null)
                CS2Shared.RiverMochi.LogUtils.Warn("[DistrictNames] City Watchdog name controls require a compatible visibility bridge (1.5.2).");
        }

        internal bool Available
        {
            get
            {
                BindCityWatchdog();
                return m_CityReady && !m_Failed && (m_CwdActive
                    ? m_CwdRestore != null && m_CwdSync != null && m_CwdSetType != null
                    : m_ReadyField?.FieldType == typeof(bool));
            }
        }

        internal bool IsNameVisible(DistrictVisibilitySetting setting)
        {
            BindCityWatchdog();
            // Standalone suppression is only valid while vanilla keeps markers off.
            return DistrictVisibilityUtils.IsNameVisible(setting.m_Mode) &&
                (m_CwdActive || m_Failed || setting.m_Mode != DistrictVisibilityMode.NameOnly ||
                 (m_HiddenMask & DistrictVisibilityUtils.GetTypeMask(setting.m_Type)) == 0);
        }

        internal bool SetNameVisible(DynamicBuffer<DistrictVisibilitySetting> buffer, DistrictVisibilityType type, bool visible, bool includeParks = false)
        {
            if (!Available) return false;
            if (m_CwdActive)
            {
                // Same sequence as CWD's global button, limited to the requested types.
                // Its SetType preserves effective marker visibility, including both hidden.
                try
                {
                    m_CwdRestore!(buffer);
                    m_CwdSync!(buffer, false);
                    m_CwdSetType!(buffer, type, true, !visible);
                    if (includeParks)
                        m_CwdSetType!(buffer, DistrictVisibilityType.LeisureDistrict, true, !visible);
                    m_CwdSync!(buffer, true);
                    SavePreferences(buffer);
                    return true;
                }
                catch (Exception ex)
                {
                    m_Failed = true;
                    CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] City Watchdog name action failed: {ex.Message}");
                    return false;
                }
            }

            RestorePreferences(buffer);
            SetStandaloneNameVisible(buffer, type, visible);
            if (includeParks)
                SetStandaloneNameVisible(buffer, DistrictVisibilityType.LeisureDistrict, visible);
            SavePreferences(buffer);
            return true;
        }

        internal void EnsureDistrictPreferences()
        {
            if (!m_RestorePending || !Available) return;
            Entity city = m_CitySystem.City;
            if (city == Entity.Null || !EntityManager.Exists(city) ||
                !EntityManager.HasBuffer<DistrictVisibilitySetting>(city)) return;

            try
            {
                DynamicBuffer<DistrictVisibilitySetting> buffer = EntityManager.GetBuffer<DistrictVisibilitySetting>(city, false);
                // CWD's own pending flag makes this a no-op if it has already restored.
                if (m_CwdActive)
                {
                    m_CwdRestore!(buffer);
                    m_CwdSync!(buffer, true);
                }
                RestorePreferences(buffer);
            }
            catch (Exception ex)
            {
                m_Failed = true;
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] Visibility restore failed: {ex.Message}");
            }
        }

        internal void ResetDistrictPreferences()
        {
            if (!m_CityReady || !Available || m_CwdActive) return;
            m_RestorePending = true;
            EnsureDistrictPreferences();
        }

        private void RestorePreferences(DynamicBuffer<DistrictVisibilitySetting> buffer)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (!m_RestorePending || settings == null) return;
            m_RestorePending = false;
            // The first city seeds HC from native modes, after CWD has restored
            // its effective visibility when present. Do not change markers.
            if (!settings.DistrictNameVisibilityInitialized)
            {
                SavePreferences(buffer);
                return;
            }
            if (m_CwdActive) return;
            SetStandaloneNameVisible(buffer, DistrictVisibilityType.CityDistrict, !settings.HideDistrictNames);
            SetStandaloneNameVisible(buffer, DistrictVisibilityType.LeisureDistrict, !settings.HideParkDistrictNames);
            m_SelectedInfo.RequestUpdate();
        }

        private void SavePreferences(DynamicBuffer<DistrictVisibilitySetting> buffer)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null || m_Failed) return;
            bool city = !IsNameVisible(DistrictVisibilityUtils.GetSetting(buffer, DistrictVisibilityType.CityDistrict));
            bool park = !IsNameVisible(DistrictVisibilityUtils.GetSetting(buffer, DistrictVisibilityType.LeisureDistrict));
            if (settings.DistrictNameVisibilityInitialized &&
                settings.HideDistrictNames == city && settings.HideParkDistrictNames == park) return;
            settings.HideDistrictNames = city;
            settings.HideParkDistrictNames = park;
            settings.DistrictNameVisibilityInitialized = true;
            settings.ApplyAndSave();
        }

        private void SetHiddenMask(uint mask)
        {
            m_HiddenMask = mask & 3u;
        }

        private void SetStandaloneNameVisible(DynamicBuffer<DistrictVisibilitySetting> buffer, DistrictVisibilityType type, bool visible)
        {
            DistrictVisibilitySetting setting = DistrictVisibilityUtils.GetSetting(buffer, type);
            uint bit = DistrictVisibilityUtils.GetTypeMask(type);
            if (setting.m_Mode == DistrictVisibilityMode.NameOnly)
            {
                // Vanilla lacks a both-hidden mode. Keep its markers off and hide
                // only this type's name mesh, using HC's existing name filter.
                if (visible)
                {
                    SetHiddenMask(m_HiddenMask & ~bit);
                    RestoreType(bit);
                }
                else
                {
                    SetHiddenMask(m_HiddenMask | bit);
                }
            }
            else
            {
                SetHiddenMask(m_HiddenMask & ~bit);
                RestoreType(bit);
                DistrictVisibilityMode mode = visible ? DistrictVisibilityMode.NameAndMarker : DistrictVisibilityMode.MarkerOnly;
                if (setting.m_Mode != mode)
                {
                    setting.m_Type = type;
                    setting.m_Mode = mode;
                    DistrictVisibilityUtils.SetSetting(buffer, setting);
                }
            }
        }

        private void OnNativeModeSelected(int mode)
        {
            if (!m_CityReady || m_CwdActive || m_RestorePending || mode < 0 || mode > 2) return;
            Entity selected = m_SelectedInfo.selectedEntity;
            if (selected == Entity.Null || !EntityManager.Exists(selected) ||
                !EntityManager.HasComponent<Area>(selected) ||
                (!EntityManager.HasComponent<District>(selected) && !EntityManager.HasComponent<OverlayDistrict>(selected))) return;

            DistrictVisibilityType type = DistrictVisibilityUtils.GetVisibilityType(EntityManager.HasComponent<LeisureDistrict>(selected));
            uint bit = DistrictVisibilityUtils.GetTypeMask(type);
            SetHiddenMask(m_HiddenMask & ~bit);
            RestoreType(bit);
        }

        protected override void OnUpdate()
        {
            if (!m_CityReady || m_Failed) return;
            BindCityWatchdog();
            if (!Available) return;
            Entity city = m_CitySystem.City;
            if (city == Entity.Null || !EntityManager.Exists(city) || !EntityManager.HasBuffer<DistrictVisibilitySetting>(city)) return;

            try
            {
                EnsureDistrictPreferences();
                if (m_RestorePending || m_Failed) return;
                DynamicBuffer<DistrictVisibilitySetting> buffer = EntityManager.GetBuffer<DistrictVisibilitySetting>(city, true);
                if (m_CwdActive)
                {
                    SavePreferences(buffer);
                    return;
                }
                for (int i = 0; i < m_Types.Length; i++)
                {
                    uint bit = 1u << i;
                    if ((m_HiddenMask & bit) != 0 &&
                        DistrictVisibilityUtils.GetSetting(buffer, DistrictVisibilityUtils.GetVisibilityType(i == 1)).m_Mode != DistrictVisibilityMode.NameOnly)
                    {
                        SetHiddenMask(m_HiddenMask & ~bit);
                        RestoreType(bit);
                    }
                }
                SavePreferences(buffer);
                if (m_HiddenMask == 0) return;
                if (!m_NameLayersResolved)
                {
                    if (m_AreaDataField?.GetValue(m_AreaBuffer) is not Array data) return;
                    for (int i = 0; i < m_Types.Length; i++)
                        m_AreaData[i] = data.GetValue((int)m_Types[i]);
                    m_NameLayersResolved = true;
                }

                for (int i = 0; i < m_Types.Length; i++)
                {
                    uint bit = 1u << i;
                    if ((m_HiddenMask & bit) == 0) continue;
                    if (m_AreaData[i] == null) continue;
                    m_AreaBuffer.GetNameMesh(m_Types[i], out _, out _);
                    m_ReadyField!.SetValue(m_AreaData[i], s_Hidden);
                    m_SuppressedMask |= bit;
                }
            }
            catch (Exception ex)
            {
                m_Failed = true;
                SetHiddenMask(0);
                RestoreVanilla();
                CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] Name visibility unavailable: {ex.Message}");
            }
        }

        internal void RestoreVanilla()
        {
            RestoreType(1u);
            RestoreType(2u);
        }

        private void RestoreType(uint bit)
        {
            if ((m_SuppressedMask & bit) == 0) return;
            m_SuppressedMask &= ~bit;
            int i = bit == 1u ? 0 : 1;
            if (m_AreaData[i] == null) return;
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
