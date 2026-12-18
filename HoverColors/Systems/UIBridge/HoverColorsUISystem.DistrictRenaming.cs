// <copyright file="HoverColorsUISystem.DistrictRenaming.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors.UI
{
    using Game.Areas;
    using Game.Common;
    using Game.Prefabs;
    using Game.SceneFlow;
    using Game.UI;
    using Game.UI.Localization;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class HoverColorsUISystem
    {
        private bool CanRenameDistrict(Entity entity) =>
            GameManager.instance?.gameMode == Game.GameMode.Game &&
            m_DistrictNames.Available &&
            entity != Entity.Null &&
            EntityManager.Exists(entity) &&
            EntityManager.HasComponent<Area>(entity) &&
            EntityManager.HasComponent<Geometry>(entity) &&
            !EntityManager.HasComponent<Deleted>(entity) &&
            !EntityManager.HasComponent<Temp>(entity) &&
            (EntityManager.HasComponent<District>(entity) ||
             (EntityManager.HasComponent<OverlayDistrict>(entity) &&
              EntityManager.HasComponent<LeisureDistrict>(entity)));

        private bool TryPreviewDistrictName(Entity entity, out string name)
        {
            name = string.Empty;
            if (!CanRenameDistrict(entity)) return false;

            NameSystem names = World.GetOrCreateSystemManaged<NameSystem>();
            if (!names.CanRandomizeName(entity) ||
                !EntityManager.HasComponent<PrefabRef>(entity)) return false;

            Entity prefabEntity = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
            if (!m_DistrictToolPrefabs.TryGetPrefab<PrefabBase>(prefabEntity, out PrefabBase prefab) ||
                !prefab.TryGet<Game.Prefabs.Localization>(out Game.Prefabs.Localization localization) ||
                !(localization is RandomLocalization)) return false;

            DynamicBuffer<LocalizationCount> counts = EntityManager.GetBuffer<LocalizationCount>(prefabEntity, true);
            // Vanilla district names use the first localization index.
            if (counts.Length != 1 || counts[0].m_Count <= 0) return false;

            Random random = RandomSeed.Next().GetRandom(entity.Index);
            RandomLocalizationIndex index = new RandomLocalizationIndex(random.NextInt(counts[0].m_Count));
            string id = LocalizationUtils.AppendIndex(localization.m_LocalizationID, index);
            // A missing translation is not a usable suggestion.
            return GameManager.instance.localizationManager.activeDictionary.TryGetValue(id, out name) &&
                !string.IsNullOrWhiteSpace(name);
        }

        private void RenameDistrict(Entity entity, string name)
        {
            if (!CanRenameDistrict(entity) || string.IsNullOrWhiteSpace(name)) return;

            NameSystem names = World.GetOrCreateSystemManaged<NameSystem>();
            string trimmed = name.Trim();
            if (names.GetRenderedLabelName(entity) == trimmed) return;

            names.SetCustomName(entity, trimmed);
            World.GetExistingSystemManaged<Game.UI.InGame.SelectedInfoUISystem>()?.RequestUpdate();
            RefreshDistrictNameRows(true);
        }
    }
}
