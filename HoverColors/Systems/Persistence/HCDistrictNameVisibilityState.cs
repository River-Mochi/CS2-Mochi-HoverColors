// <copyright file="HCDistrictNameVisibilityState.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Compatibility reader for experimental saves. Visibility now lives in mod settings.
namespace HoverColors.Systems
{
    using Colossal.Serialization.Entities;
    using Game;

    public partial class HCDistrictNameVisibilityState : GameSystemBase, IDefaultSerializable
    {
        private const byte kVersion = 1;

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(kVersion);
            writer.Write((byte)0);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out byte _);
            reader.Read(out byte _);
        }

        public void SetDefaults(Context context)
        {
        }

        protected override void OnUpdate()
        {
            // Data holder only; not registered in any update phase.
        }
    }
}
