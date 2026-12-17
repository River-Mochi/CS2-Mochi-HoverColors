// <copyright file="HCDistrictCityColors.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Systems/Persistence/HCDistrictCityColors.cs
// Purpose: The current city's four "All" district colors, saved inside the city by the game's
//          serializer. HC settings only remember the player's latest choice, which initializes
//          new cities and saves that have no HC data.
//
// SAVE FORMAT - permanent once released:
//   byte    version (informational)
//   byte    which slots hold a custom color (bit = Slot); a clear bit means vanilla
//   Color32 x4 in Slot order, display (sRGB) values
//   The save stores this type's assembly-qualified name, so do not rename or move the class out
//   of its namespace. The game rejects a block that is not read back exactly, so do not add
//   fields; put new data in a new type, which older HC versions skip safely.

namespace HoverColors.Systems
{
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Areas;
    using Game.Rendering;
    using UnityEngine;

    public partial class HCDistrictCityColors : GameSystemBase, IDefaultSerializable
    {
        internal enum Slot
        {
            DistrictArea,
            DistrictName,
            ParkArea,
            ParkName
        }

        private const byte kVersion = 1;
        private const int kSlotCount = 4;

        private readonly Color32[] m_Colors = new Color32[kSlotCount];
        private byte m_Custom;

        internal static Slot AreaSlot(AreaType type) =>
            type == AreaType.OverlayDistrict ? Slot.ParkArea : Slot.DistrictArea;

        internal static Slot NameSlot(AreaType type) =>
            type == AreaType.OverlayDistrict ? Slot.ParkName : Slot.DistrictName;

        // False means this city shows the vanilla color for the slot.
        internal bool IsSet(Slot slot) => (m_Custom & (1 << (int)slot)) != 0;

        internal bool TryGet(Slot slot, out Color32 color)
        {
            color = m_Colors[(int)slot];
            return IsSet(slot);
        }

        internal static bool HasPreference(Slot slot)
        {
            HoverColorsSettings? settings = Mod.Settings;
            return settings != null && ReadPreference(settings, slot, out _);
        }

        // Explicit player choice: updates this city and the remembered preference.
        internal void Set(Slot slot, Color32 color)
        {
            SetCity(slot, true, color);
            SavePreference(slot, true, color);
        }

        // Explicit Reset All: vanilla for this city and for the remembered preference.
        internal void ResetToVanilla(Slot slot)
        {
            if (IsSet(slot))
            {
                SetCity(slot, false, default);
            }

            SavePreference(slot, false, default);
        }

        // Current city only. The Options reset writes the preferences itself.
        internal void ClearCity()
        {
            for (int i = 0; i < kSlotCount; i++)
            {
                if (IsSet((Slot)i))
                {
                    SetCity((Slot)i, false, default);
                }
            }
        }

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(kVersion);
            writer.Write(m_Custom);
            for (int i = 0; i < kSlotCount; i++)
            {
                writer.Write(m_Colors[i]);
            }
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out byte _);
            reader.Read(out byte custom);
            for (int i = 0; i < kSlotCount; i++)
            {
                reader.Read(out m_Colors[i]);
            }

            m_Custom = custom;

            // Only a saved city keeps its own colors. A map file written while HC was loaded
            // also holds this block, and a city started from it must use the preferences.
            if (reader.context.purpose != Purpose.LoadGame)
            {
                SetDefaults(reader.context);
            }
        }

        // Runs when the loaded data has no HC block: new city, older save, map or main menu.
        // It only reads settings, so loading never changes the remembered preferences.
        public void SetDefaults(Context context)
        {
            m_Custom = 0;
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null)
            {
                return;
            }

            for (int i = 0; i < kSlotCount; i++)
            {
                if (ReadPreference(settings, (Slot)i, out Color32 color))
                {
                    m_Colors[i] = color;
                    m_Custom |= (byte)(1 << i);
                }
            }
        }

        protected override void OnUpdate()
        {
            // Data holder only; never registered in an update phase.
        }

        private void SetCity(Slot slot, bool custom, Color32 color)
        {
            m_Colors[(int)slot] = color;
            int bit = 1 << (int)slot;
            m_Custom = (byte)(custom ? m_Custom | bit : m_Custom & ~bit);
            Repaint(slot);
        }

        // District areas need nothing here: DistrictColorSystem notices the change itself.
        private void Repaint(Slot slot)
        {
            if (slot == Slot.ParkArea)
            {
                World.GetExistingSystemManaged<AreaBufferSystem>()?.SetAreaTypeDirty(AreaType.OverlayDistrict);
            }
            else if (slot != Slot.DistrictArea)
            {
                World.GetExistingSystemManaged<DistrictNameColorSystem>()?.MarkDirty(
                    slot == Slot.ParkName ? AreaType.OverlayDistrict : AreaType.District);
            }
        }

        private static bool ReadPreference(HoverColorsSettings settings, Slot slot, out Color32 color)
        {
            bool enabled;
            Color value;
            switch (slot)
            {
                case Slot.DistrictArea:
                    enabled = settings.DistrictColorEnabled;
                    value = new Color(settings.DistrictR, settings.DistrictG, settings.DistrictB, settings.DistrictA);
                    break;
                case Slot.DistrictName:
                    enabled = settings.DistrictNameColorEnabled;
                    value = new Color(settings.DistrictNameR, settings.DistrictNameG, settings.DistrictNameB, 1f);
                    break;
                case Slot.ParkArea:
                    enabled = settings.ParkAreaColorEnabled;
                    value = new Color(settings.ParkAreaR, settings.ParkAreaG, settings.ParkAreaB, 1f);
                    break;
                default:
                    enabled = settings.ParkNameColorEnabled;
                    value = new Color(settings.ParkNameR, settings.ParkNameG, settings.ParkNameB, 1f);
                    break;
            }

            color = value;
            return enabled;
        }

        private static void SavePreference(Slot slot, bool enabled, Color32 color)
        {
            HoverColorsSettings? settings = Mod.Settings;
            if (settings == null)
            {
                return;
            }

            bool wasEnabled = ReadPreference(settings, slot, out Color32 previous);
            if (enabled == wasEnabled && (!enabled || Components.HCDistrictColor.Same(previous, color)))
            {
                return;
            }

            Color value = color;
            switch (slot)
            {
                case Slot.DistrictArea:
                    settings.DistrictColorEnabled = enabled;
                    if (enabled)
                    {
                        settings.DistrictR = value.r;
                        settings.DistrictG = value.g;
                        settings.DistrictB = value.b;
                        settings.DistrictA = value.a;
                    }

                    break;
                case Slot.DistrictName:
                    settings.DistrictNameColorEnabled = enabled;
                    if (enabled)
                    {
                        settings.DistrictNameR = value.r;
                        settings.DistrictNameG = value.g;
                        settings.DistrictNameB = value.b;
                    }

                    break;
                case Slot.ParkArea:
                    settings.ParkAreaColorEnabled = enabled;
                    if (enabled)
                    {
                        settings.ParkAreaR = value.r;
                        settings.ParkAreaG = value.g;
                        settings.ParkAreaB = value.b;
                    }

                    break;
                default:
                    settings.ParkNameColorEnabled = enabled;
                    if (enabled)
                    {
                        settings.ParkNameR = value.r;
                        settings.ParkNameG = value.g;
                        settings.ParkNameB = value.b;
                    }

                    break;
            }

            settings.ApplyAndSave();
        }
    }
}
