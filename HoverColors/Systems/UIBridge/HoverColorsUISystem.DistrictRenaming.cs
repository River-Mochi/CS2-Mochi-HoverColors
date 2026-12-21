// <copyright file="HoverColorsUISystem.DistrictRenaming.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors.UI
{
    using Colossal.Entities;
    using Colossal.UI.Binding;
    using Game;
    using Game.Areas;
    using Game.Common;
    using Game.Prefabs;
    using Game.SceneFlow;
    using Game.Tools;
    using Game.UI;
    using Game.UI.Localization;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class HoverColorsUISystem
    {
        // Vanilla EllipsisTextInput: 64 (index.js, 1.7.0f1).
        private const int kMaxDistrictNameLength = 64;

        private RawValueBinding m_DistrictRenamePreview = null!;
        private Entity m_PreviewEntity;
        private int m_PreviewRequest;
        private int m_PreviewIndex = -1;
        private string m_PreviewName = string.Empty;

        private void RegisterDistrictRenameBindings()
        {
            m_DistrictRenamePreview = new RawValueBinding(Mod.ModId, "DistrictRenamePreview", writer =>
            {
                writer.TypeBegin("HoverColors.DistrictRenamePreview");
                writer.PropertyName("entity"); writer.Write(m_PreviewEntity);
                writer.PropertyName("request"); writer.Write(m_PreviewRequest);
                writer.PropertyName("index"); writer.Write(m_PreviewIndex);
                writer.PropertyName("name"); writer.Write(m_PreviewName);
                writer.TypeEnd();
            });
            AddBinding(m_DistrictRenamePreview);
            AddBinding(new TriggerBinding<Entity, int>(Mod.ModId, "PreviewDistrictName", PreviewDistrictName));
            AddBinding(new TriggerBinding<Entity, string, string>(Mod.ModId, "RenameDistrict", RenameDistrict));
            AddBinding(new TriggerBinding<Entity, int, string, string>(Mod.ModId, "ApplyRandomDistrictName", ApplyRandomDistrictName));
        }

        private void ClearDistrictRenamePreview()
        {
            if (m_PreviewRequest == 0) return;
            m_PreviewEntity = Entity.Null;
            m_PreviewRequest = 0;
            m_PreviewIndex = -1;
            m_PreviewName = string.Empty;
            m_DistrictRenamePreview.Update();
        }

        private void PreviewDistrictName(Entity entity, int request)
        {
            m_PreviewEntity = entity;
            m_PreviewRequest = request;
            TryPreviewDistrictName(entity, out m_PreviewName, out m_PreviewIndex);
            m_DistrictRenamePreview.Update();
        }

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

        private bool TryPreviewDistrictName(Entity entity, out string name, out int indexValue)
        {
            name = string.Empty;
            indexValue = -1;
            if (!CanRenameDistrict(entity)) return false;

            NameSystem names = World.GetOrCreateSystemManaged<NameSystem>();
            if (!names.CanRandomizeName(entity) ||
                !EntityManager.HasComponent<PrefabRef>(entity) ||
                !EntityManager.HasBuffer<RandomLocalizationIndex>(entity)) return false;

            Entity prefabEntity = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
            if (!m_DistrictToolPrefabs.TryGetPrefab<PrefabBase>(prefabEntity, out PrefabBase prefab) ||
                !prefab.TryGet<Game.Prefabs.Localization>(out Game.Prefabs.Localization localization) ||
                !(localization is RandomLocalization)) return false;

            if (!EntityManager.Exists(prefabEntity) || !EntityManager.HasBuffer<LocalizationCount>(prefabEntity)) return false;
            DynamicBuffer<LocalizationCount> counts = EntityManager.GetBuffer<LocalizationCount>(prefabEntity, true);
            // Vanilla district names use the first localization index.
            if (counts.Length != 1 || counts[0].m_Count <= 0 ||
                EntityManager.GetBuffer<RandomLocalizationIndex>(entity, true).Length != 1) return false;

            Random random = RandomSeed.Next().GetRandom(entity.Index);
            string currentName = names.GetRenderedLabelName(entity);
            // Bound the work to a single user request, even for incomplete name pools.
            for (int attempt = 0; attempt < 8; attempt++)
            {
                RandomLocalizationIndex index = new RandomLocalizationIndex(random.NextInt(counts[0].m_Count));
                string id = LocalizationUtils.AppendIndex(localization.m_LocalizationID, index);
                if (!GameManager.instance.localizationManager.activeDictionary.TryGetValue(id, out string localized) ||
                    string.IsNullOrWhiteSpace(localized) || localized == currentName) continue;

                name = localized;
                indexValue = index.m_Index;
                return true;
            }
            return false;
        }

        private void ApplyRandomDistrictName(Entity entity, int index, string expectedName, string originalName)
        {
            if (!CanRenameDistrict(entity) || index < 0) return;
            NameSystem names = World.GetOrCreateSystemManaged<NameSystem>();
            if (!names.CanRandomizeName(entity) || names.GetRenderedLabelName(entity) != originalName ||
                !EntityManager.HasComponent<PrefabRef>(entity) ||
                !EntityManager.HasBuffer<RandomLocalizationIndex>(entity)) return;
            Entity prefabEntity = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
            if (!m_DistrictToolPrefabs.TryGetPrefab<PrefabBase>(prefabEntity, out PrefabBase prefab) ||
                !prefab.TryGet<Game.Prefabs.Localization>(out Game.Prefabs.Localization localization) ||
                !(localization is RandomLocalization)) return;
            if (!EntityManager.Exists(prefabEntity) || !EntityManager.HasBuffer<LocalizationCount>(prefabEntity)) return;
            DynamicBuffer<LocalizationCount> counts = EntityManager.GetBuffer<LocalizationCount>(prefabEntity, true);
            if (counts.Length != 1 || index >= counts[0].m_Count) return;
            RandomLocalizationIndex value = new RandomLocalizationIndex(index);
            string id = LocalizationUtils.AppendIndex(localization.m_LocalizationID, value);
            if (!GameManager.instance.localizationManager.activeDictionary.TryGetValue(id, out string localized) ||
                localized != expectedName || string.IsNullOrWhiteSpace(localized) ||
                names.GetRenderedLabelName(entity) == localized) return;

            DynamicBuffer<RandomLocalizationIndex> indices = EntityManager.GetBuffer<RandomLocalizationIndex>(entity);
            if (indices.Length != 1) return;
            indices[0] = value;
            names.SetCustomName(entity, null);
            World.GetOrCreateSystemManaged<EndFrameBarrier>().CreateCommandBuffer().AddComponent<BatchesUpdated>(entity);
            World.GetExistingSystemManaged<Game.UI.InGame.SelectedInfoUISystem>()?.RequestUpdate();
            RefreshDistrictNameRows(true);
        }

        private void RenameDistrict(Entity entity, string name, string originalName)
        {
            if (name == null || name.Length > kMaxDistrictNameLength || string.IsNullOrWhiteSpace(name) ||
                !CanRenameDistrict(entity)) return;

            NameSystem names = World.GetOrCreateSystemManaged<NameSystem>();
            string trimmed = name.Trim();
            string current = names.GetRenderedLabelName(entity);
            if (current != originalName || current == trimmed) return;

            names.SetCustomName(entity, trimmed);
            World.GetExistingSystemManaged<Game.UI.InGame.SelectedInfoUISystem>()?.RequestUpdate();
            RefreshDistrictNameRows(true);
        }
    }
}
