// <copyright file="DistrictNameVisibilitySystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Dedicated city-save block for HC's standalone both-hidden name state.
// Keep the type name and two-byte layout stable once released.
// Native visibility settings and the existing district color block are unchanged.
namespace HoverColors.Systems
{
    using Colossal.Serialization.Entities;
    using Game;

    public partial class HCDistrictNameVisibilityState : GameSystemBase, IDefaultSerializable
    {
        private const byte kVersion = 1;
        private const uint kDistrictMask = 3u;

        private uint m_HiddenMask;

        internal uint HiddenMask
        {
            get => m_HiddenMask;
            set => m_HiddenMask = value & kDistrictMask;
        }

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(kVersion);
            writer.Write((byte)m_HiddenMask);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out byte _);
            reader.Read(out byte mask);
            HiddenMask = reader.context.purpose == Purpose.LoadGame ? mask : 0u;
        }

        public void SetDefaults(Context context)
        {
            m_HiddenMask = 0;
        }

        protected override void OnUpdate()
        {
            // Data holder only; not registered in any update phase.
        }
    }
}
