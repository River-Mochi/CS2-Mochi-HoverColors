// <copyright file="DistrictDrawingWidthSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors.Systems
{
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Prefabs;
    using Unity.Collections;
    using Unity.Entities;
    using UnityEngine;

    public partial class DistrictDrawingWidthSystem : GameSystemBase
    {
        private EntityQuery m_SettingsQuery;
        private Entity m_OwnedEntity;
        private float m_Original;
        private float m_Written;
        private bool m_InCity;

        internal static float Normalize(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) || value <= 0f ? 1f : Mathf.Clamp(value, 0.2f, 2f);

        protected override void OnCreate()
        {
            base.OnCreate();
            m_SettingsQuery = new EntityQueryBuilder(Allocator.Temp)
                .WithAll<AreaOutlineSettingsData>()
                .WithOptions(EntityQueryOptions.IncludeSystems)
                .Build(this);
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
            RestoreVanilla();
            if (!m_InCity) return;
            float scale = Normalize(Mod.Settings?.DistrictDrawingWidthScale ?? 1f);
            if (scale == 1f || m_SettingsQuery.CalculateEntityCount() != 1) return;

            Entity entity = m_SettingsQuery.GetSingletonEntity();
            AreaOutlineSettingsData data = EntityManager.GetComponentData<AreaOutlineSettingsData>(entity);
            float width = data.m_BorderLineWidth;
            if (width <= 0f || float.IsNaN(width) || float.IsInfinity(width)) return;
            m_Original = width;
            m_Written = width * scale;
            data.m_BorderLineWidth = m_Written;
            EntityManager.SetComponentData(entity, data);
            m_OwnedEntity = entity;
        }

        internal void RestoreVanilla()
        {
            Entity entity = m_OwnedEntity;
            m_OwnedEntity = Entity.Null;
            if (entity == Entity.Null || !EntityManager.Exists(entity) ||
                !EntityManager.HasComponent<AreaOutlineSettingsData>(entity)) return;
            AreaOutlineSettingsData data = EntityManager.GetComponentData<AreaOutlineSettingsData>(entity);
            if (!Mathf.Approximately(data.m_BorderLineWidth, m_Written)) return;
            data.m_BorderLineWidth = m_Original;
            EntityManager.SetComponentData(entity, data);
        }

        protected override void OnDestroy()
        {
            RestoreVanilla();
            base.OnDestroy();
        }
    }

    public partial class DistrictDrawingWidthRestoreSystem : GameSystemBase
    {
        private DistrictDrawingWidthSystem m_Width = null!;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Width = World.GetOrCreateSystemManaged<DistrictDrawingWidthSystem>();
        }

        protected override void OnUpdate() => m_Width.RestoreVanilla();
    }
}
