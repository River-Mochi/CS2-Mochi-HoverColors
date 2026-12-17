// <copyright file="HCDistrictColor.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Components/HCDistrictColor.cs
// Purpose: Individual district or park colors, saved inside the city by the game's serializer.
//
// SAVE FORMAT - permanent once released:
//   The save stores this type's assembly-qualified name, so do not rename or move it
//   (AssemblyVersion stays pinned in the csproj).
//   The game rejects a data block that is not read back exactly, so do not change the fields.
//   Put new data in a new component type, which older HC versions skip safely.
// Version byte: written for diagnostics and deliberately not branched on. The layout is frozen,
//   so there is only one layout to read, and rejecting an unknown value would add a way for HC
//   to break a city load.

namespace HoverColors.Components
{
    using Colossal.Serialization.Entities;
    using Unity.Entities;
    using UnityEngine;

    public struct HCDistrictColor : IComponentData, IQueryTypeParameter, ISerializable
    {
        private const byte kVersion = 1;

        // Display (sRGB) colors. Alpha 0 means "no individual color".
        public Color32 m_Area;
        public Color32 m_Name;

        public readonly bool HasArea => m_Area.a != 0;

        public readonly bool HasName => m_Name.a != 0;

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(kVersion);
            writer.Write(m_Area);
            writer.Write(m_Name);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out byte _);
            reader.Read(out m_Area);
            reader.Read(out m_Name);
        }

        // Only districts with an individual color carry the component. Returns true when it
        // was added or removed: a structural change, so call outside chunk iteration.
        internal static bool Store(EntityManager manager, Entity entity, HCDistrictColor value)
        {
            bool exists = manager.HasComponent<HCDistrictColor>(entity);
            if (!value.HasArea && !value.HasName)
            {
                if (exists)
                {
                    manager.RemoveComponent<HCDistrictColor>(entity);
                }

                return exists;
            }

            if (exists)
            {
                manager.SetComponentData(entity, value);
                return false;
            }

            manager.AddComponentData(entity, value);
            return true;
        }

        internal static bool Same(Color32 a, Color32 b) =>
            a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
    }
}
