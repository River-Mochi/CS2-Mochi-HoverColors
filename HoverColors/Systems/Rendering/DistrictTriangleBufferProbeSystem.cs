// <copyright file="DistrictTriangleBufferProbeSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace HoverColors.Systems
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using Colossal.Serialization.Entities;
    using Game;
    using Game.Areas;
    using Game.Common;
    using Game.Rendering;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Collections.LowLevel.Unsafe;
    using Unity.Entities;
    using Unity.Jobs;
    using UnityEngine;

    // Opt-in, read-only test of native triangle ownership before implementing individual area colors.
    public partial class DistrictTriangleBufferProbeSystem : GameSystemBase
    {
        internal const string kLaunchArgument = "--hovercolors-district-buffer-probe";

        internal static bool Requested => Array.Exists(Environment.GetCommandLineArgs(),
            value => string.Equals(value, kLaunchArgument, StringComparison.OrdinalIgnoreCase));

        [StructLayout(LayoutKind.Sequential)]
        private struct ProbeTriangle
        {
            public Vector3 m_APos;
            public Vector3 m_BPos;
            public Vector3 m_CPos;
            public Vector2 m_APrevXZ;
            public Vector2 m_BPrevXZ;
            public Vector2 m_CPrevXZ;
            public Vector2 m_ANextXZ;
            public Vector2 m_BNextXZ;
            public Vector2 m_CNextXZ;
            public Vector2 m_YMinMax;
            public Vector4 m_FillColor;
            public Vector4 m_EdgeColor;
            public float m_Highlight;
        }

        private readonly struct TriangleKey : IEquatable<TriangleKey>
        {
            private readonly Vector3 m_A;
            private readonly Vector3 m_B;
            private readonly Vector3 m_C;

            public TriangleKey(Vector3 a, Vector3 b, Vector3 c)
            {
                m_A = a;
                m_B = b;
                m_C = c;
            }

            public bool Equals(TriangleKey other) =>
                m_A.Equals(other.m_A) && m_B.Equals(other.m_B) && m_C.Equals(other.m_C);

            public override bool Equals(object? other) => other is TriangleKey key && Equals(key);

            public override int GetHashCode()
            {
                unchecked { return ((m_A.GetHashCode() * 397) ^ m_B.GetHashCode()) * 397 ^ m_C.GetHashCode(); }
            }
        }

        private struct Owner
        {
            public Entity Entity;
            public bool Editable;
            public bool Ambiguous;
        }

        private readonly AreaType[] m_Types = { AreaType.District, AreaType.OverlayDistrict };
        private readonly bool[] m_Captured = new bool[2];
        private readonly Dictionary<TriangleKey, Owner> m_Owners = new Dictionary<TriangleKey, Owner>();
        private AreaBufferSystem m_AreaBuffer = null!;
        private FieldInfo m_AreaData = null!;
        private FieldInfo m_BufferData = null!;
        private FieldInfo m_Dirty = null!;
        private FieldInfo m_Dependencies = null!;
        private FieldInfo m_Query = null!;
        private Func<object, NativeArray<ProbeTriangle>> m_ReadBuffer = null!;
        private bool m_Ready;
        private bool m_RequestedRebuild;
        private bool m_Failed;
        private float m_Deadline;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_AreaBuffer = World.GetOrCreateSystemManaged<AreaBufferSystem>();
            try
            {
                const BindingFlags fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                m_AreaData = typeof(AreaBufferSystem).GetField("m_AreaTypeData", fields)
                    ?? throw new InvalidOperationException("Missing area type data.");
                Type type = m_AreaData.FieldType.GetElementType()
                    ?? throw new InvalidOperationException("Missing area type.");
                m_BufferData = type.GetField("m_BufferData", fields) ?? throw new InvalidOperationException("Missing buffer data.");
                m_Dirty = type.GetField("m_BufferDirty", fields) ?? throw new InvalidOperationException("Missing pending buffer flag.");
                m_Dependencies = type.GetField("m_DataDependencies", fields) ?? throw new InvalidOperationException("Missing dependencies.");
                m_Query = type.GetField("m_AreaQuery", fields) ?? throw new InvalidOperationException("Missing area query.");
                if (m_Dirty.FieldType != typeof(bool) || m_Dependencies.FieldType != typeof(JobHandle) ||
                    m_Query.FieldType != typeof(EntityQuery) ||
                    !m_BufferData.FieldType.IsGenericType ||
                    m_BufferData.FieldType.GetGenericTypeDefinition() != typeof(NativeList<>))
                    throw new InvalidOperationException("Unexpected area-buffer API.");

                Type nativeTriangle = m_BufferData.FieldType.GetGenericArguments()[0];
                // Guard every field type, offset and full size; do not guess if the game layout changes.
                FieldInfo[] mirrorFields = typeof(ProbeTriangle).GetFields(fields);
                if (nativeTriangle.GetFields(fields).Length != mirrorFields.Length ||
                    Marshal.SizeOf(nativeTriangle) != Marshal.SizeOf(typeof(ProbeTriangle)))
                    throw new InvalidOperationException("Unexpected triangle size/fields.");
                foreach (FieldInfo field in mirrorFields)
                {
                    FieldInfo? actual = nativeTriangle.GetField(field.Name, fields);
                    if (actual == null || actual.FieldType != field.FieldType ||
                        Marshal.OffsetOf(nativeTriangle, field.Name) != Marshal.OffsetOf(typeof(ProbeTriangle), field.Name))
                        throw new InvalidOperationException("Unexpected triangle field: " + field.Name);
                }

                MethodInfo reader = typeof(DistrictTriangleBufferProbeSystem).GetMethod(
                    nameof(ReadNativeList), BindingFlags.Static | BindingFlags.NonPublic)
                    ?? throw new InvalidOperationException("Missing list reader.");
                m_ReadBuffer = (Func<object, NativeArray<ProbeTriangle>>)reader.MakeGenericMethod(nativeTriangle)
                    .CreateDelegate(typeof(Func<object, NativeArray<ProbeTriangle>>));
                Mod.s_Log.Info($"[DistrictTriangles] Native triangle layout verified: {Marshal.SizeOf(nativeTriangle)} bytes.");
            }
            catch (Exception ex)
            {
                m_Failed = true;
                Mod.s_Log.Warn($"[DistrictTriangles] Probe disabled: {ex}");
            }
        }

        // The NativeArray aliases vanilla's NativeList. Never dispose it, retain it or write to it.
        private static NativeArray<ProbeTriangle> ReadNativeList<T>(object boxed) where T : unmanaged
        {
            NativeList<T> list = (NativeList<T>)boxed;
            if (!list.IsCreated) return default;
            if (UnsafeUtility.SizeOf<T>() != UnsafeUtility.SizeOf<ProbeTriangle>())
                throw new InvalidOperationException("Native triangle element size mismatch.");
            return list.AsArray().Reinterpret<ProbeTriangle>(UnsafeUtility.SizeOf<T>());
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            m_Ready = false;
            m_Owners.Clear();
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            m_Ready = mode == GameMode.Game && !m_Failed;
            m_RequestedRebuild = false;
            Array.Clear(m_Captured, 0, m_Captured.Length);
        }

        protected override void OnUpdate()
        {
            if (!m_Ready || m_Failed) return;
            try
            {
                if (!m_RequestedRebuild)
                {
                    // Request one ordinary vanilla rebuild; no modification of colors or visibility.
                    foreach (AreaType type in m_Types) m_AreaBuffer.SetAreaTypeDirty(type);
                    m_RequestedRebuild = true;
                    m_Deadline = UnityEngine.Time.realtimeSinceStartup + 5f;
                    return;
                }

                Array data = (Array)m_AreaData.GetValue(m_AreaBuffer)!;
                bool done = true;
                for (int i = 0; i < m_Types.Length; i++)
                {
                    if (m_Captured[i]) continue;
                    AreaType type = m_Types[i];
                    object layer = data.GetValue((int)type)!;
                    EntityQuery query = (EntityQuery)m_Query.GetValue(layer)!;
                    if (query.IsEmptyIgnoreFilter)
                    {
                        Mod.s_Log.Info($"[DistrictTriangles] {type}: no areas.");
                        m_Captured[i] = true;
                    }
                    else if ((bool)m_Dirty.GetValue(layer)!)
                    {
                        // Complete the native producer, but do not clear/replace the game's JobHandle.
                        JobHandle dependencies = (JobHandle)m_Dependencies.GetValue(layer)!;
                        dependencies.Complete();
                        NativeArray<ProbeTriangle> triangles = m_ReadBuffer(m_BufferData.GetValue(layer)!);
                        if (triangles.IsCreated)
                        {
                            Report(type, query, triangles);
                            m_Captured[i] = true;
                        }
                    }

                    if (!m_Captured[i] && UnityEngine.Time.realtimeSinceStartup >= m_Deadline)
                    {
                        Mod.s_Log.Info($"[DistrictTriangles] {type}: no pending CPU buffer observed within 5 seconds.");
                        m_Captured[i] = true;
                    }
                    done &= m_Captured[i];
                }
                if (done) m_Ready = false;
            }
            catch (Exception ex)
            {
                m_Failed = true;
                m_Owners.Clear();
                Mod.s_Log.Warn($"[DistrictTriangles] Probe disabled: {ex}");
            }
        }

        private void Report(AreaType type, EntityQuery query, NativeArray<ProbeTriangle> triangles)
        {
            m_Owners.Clear();
            int editableAreas = 0;
            int ecsTriangles = 0;
            // Borrow the actual vanilla area query and mirror its filtering, not its private iteration order.
            using (NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp))
            {
                foreach (Entity entity in entities)
                {
                    if (EntityManager.HasComponent<Hidden>(entity) ||
                        EntityManager.HasComponent<HiddenInInfoview>(entity) ||
                        (EntityManager.GetComponentData<Area>(entity).m_Flags & AreaFlags.Slave) != 0)
                        continue;
                    bool temp = EntityManager.HasComponent<Temp>(entity);
                    if (temp && (EntityManager.GetComponentData<Temp>(entity).m_Flags & TempFlags.Hidden) != 0)
                        continue;
                    bool editable = !temp && (type == AreaType.District ||
                        EntityManager.HasComponent<LeisureDistrict>(entity));
                    if (editable) editableAreas++;
                    DynamicBuffer<Node> nodes = EntityManager.GetBuffer<Node>(entity, true);
                    DynamicBuffer<Triangle> source = EntityManager.GetBuffer<Triangle>(entity, true);
                    foreach (Triangle t in source)
                    {
                        var points = AreaUtils.GetTriangle3(nodes, t);
                        TriangleKey key = new TriangleKey(points.a, points.b, points.c);
                        ecsTriangles++;
                        if (m_Owners.TryGetValue(key, out Owner previous))
                        {
                            if (previous.Entity != entity)
                            {
                                previous.Ambiguous = true;
                                m_Owners[key] = previous;
                            }
                        }
                        else m_Owners.Add(key, new Owner { Entity = entity, Editable = editable });
                    }
                }
            }

            int editableHits = 0, excluded = 0, ambiguous = 0, unmatched = 0, highlighted = 0;
            for (int i = 0; i < triangles.Length; i++)
            {
                ProbeTriangle triangle = triangles[i];
                if (triangle.m_Highlight != 0f) highlighted++;
                TriangleKey key = new TriangleKey(triangle.m_APos, triangle.m_BPos, triangle.m_CPos);
                if (!m_Owners.TryGetValue(key, out Owner owner)) unmatched++;
                else if (owner.Ambiguous) ambiguous++;
                else if (!owner.Editable) excluded++;
                else editableHits++;
            }
            Mod.s_Log.Info($"[DistrictTriangles] {type}: areas={editableAreas}, ECS={ecsTriangles}, native={triangles.Length}, " +
                $"editableMatches={editableHits}, excluded={excluded}, ambiguous={ambiguous}, unmatched={unmatched}, highlighted={highlighted}.");
            m_Owners.Clear();
        }
    }
}
