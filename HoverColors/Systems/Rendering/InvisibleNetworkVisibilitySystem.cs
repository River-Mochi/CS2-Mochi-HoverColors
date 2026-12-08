// <copyright file="InvisibleNetworkVisibilitySystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

using Colossal.Mathematics;
using Game;
using Game.Common;
using Game.Net;
using Game.Prefabs;
using Game.Rendering;
using Game.Tools;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Scripting;

namespace HoverColors.Systems
{
    [Preserve]
    public partial class InvisibleNetworkVisibilitySystem : GameSystemBase
    {
        private RenderingSystem m_Rendering = null!;
        private PreCullingSystem m_Culling = null!;
        private OverlayRenderSystem m_Overlay = null!;
        private ToolSystem m_Tools = null!;

        [Preserve]
        protected override void OnCreate()
        {
            base.OnCreate();
            m_Rendering = World.GetOrCreateSystemManaged<RenderingSystem>();
            m_Culling = World.GetOrCreateSystemManaged<PreCullingSystem>();
            m_Overlay = World.GetOrCreateSystemManaged<OverlayRenderSystem>();
            m_Tools = World.GetOrCreateSystemManaged<ToolSystem>();
        }

        [Preserve]
        protected override void OnUpdate()
        {
            if (Mod.Settings?.BoostInvisibleNetworks != true || !m_Rendering.markersVisible ||
                m_Rendering.hideOverlay || !m_Tools.actionMode.IsGame())
            {
                return;
            }

            NativeList<PreCullingData> visible = m_Culling.GetCullingData(true, out JobHandle cullingDependency);
            OverlayRenderSystem.Buffer buffer = m_Overlay.GetBuffer(out JobHandle overlayDependency);
            JobHandle draw = new DrawMarkersJob
            {
                Visible = visible,
                Buffer = buffer,
                Curves = GetComponentLookup<Curve>(true),
                Edges = GetComponentLookup<Edge>(true),
                Nodes = GetComponentLookup<Node>(true),
                Owners = GetComponentLookup<Owner>(true),
                Markers = GetComponentLookup<Game.Net.Marker>(true),
                PrefabRefs = GetComponentLookup<PrefabRef>(true),
                MarkerPrefabs = GetComponentLookup<MarkerNetData>(true),
                NetworkPrefabs = GetComponentLookup<NetData>(true),
                CarLanePrefabs = GetComponentLookup<CarLaneData>(true),
                PedestrianLanes = GetComponentLookup<Game.Net.PedestrianLane>(true),
                HiddenObjects = GetComponentLookup<Hidden>(true),
                OverriddenObjects = GetComponentLookup<Overridden>(true),
                PreviewObjects = GetComponentLookup<Temp>(true),
                Sublanes = GetBufferLookup<Game.Net.SubLane>(true),
                LaneMeshes = GetBufferLookup<Game.Prefabs.SubMesh>(true)
            }.Schedule(JobHandle.CombineDependencies(Dependency, cullingDependency, overlayDependency));

            m_Culling.AddCullingDataReader(draw);
            m_Overlay.AddBufferWriter(draw);
            Dependency = draw;
        }

        [BurstCompile]
        private struct DrawMarkersJob : IJob
        {
            private const PreCullingFlags kNetworkTypes = PreCullingFlags.Net | PreCullingFlags.Lane;
            private const Layer kRoadLayers = Layer.Road | Layer.PublicTransportRoad;
            private const Layer kPathLayers = Layer.Pathway | Layer.MarkerPathway;

            [ReadOnly] public NativeList<PreCullingData> Visible;
            [ReadOnly] public ComponentLookup<Curve> Curves;
            [ReadOnly] public ComponentLookup<Edge> Edges;
            [ReadOnly] public ComponentLookup<Node> Nodes;
            [ReadOnly] public ComponentLookup<Owner> Owners;
            [ReadOnly] public ComponentLookup<Game.Net.Marker> Markers;
            [ReadOnly] public ComponentLookup<PrefabRef> PrefabRefs;
            [ReadOnly] public ComponentLookup<MarkerNetData> MarkerPrefabs;
            [ReadOnly] public ComponentLookup<NetData> NetworkPrefabs;
            [ReadOnly] public ComponentLookup<CarLaneData> CarLanePrefabs;
            [ReadOnly] public ComponentLookup<Game.Net.PedestrianLane> PedestrianLanes;
            [ReadOnly] public ComponentLookup<Hidden> HiddenObjects;
            [ReadOnly] public ComponentLookup<Overridden> OverriddenObjects;
            [ReadOnly] public ComponentLookup<Temp> PreviewObjects;
            [ReadOnly] public BufferLookup<Game.Net.SubLane> Sublanes;
            [ReadOnly] public BufferLookup<Game.Prefabs.SubMesh> LaneMeshes;
            public OverlayRenderSystem.Buffer Buffer;

            public void Execute()
            {
                for (int i = 0; i < Visible.Length; i++)
                {
                    PreCullingData entry = Visible[i];
                    if ((entry.m_Flags & kNetworkTypes) == 0 ||
                        (entry.m_Flags & (PreCullingFlags.PassedCulling | PreCullingFlags.Deleted)) != PreCullingFlags.PassedCulling ||
                        !Curves.TryGetComponent(entry.m_Entity, out Curve curve) || curve.m_Length <= 0.1f ||
                        !CanDraw(entry.m_Entity))
                    {
                        continue;
                    }

                    if ((entry.m_Flags & PreCullingFlags.Lane) != 0)
                    {
                        if (IsLaneOwnerEligible(entry.m_Entity) && TryClassifyMarkerLane(entry.m_Entity, out bool laneIsRoad))
                        {
                            DrawCurve(curve.m_Bezier, laneIsRoad, 0.34f);
                        }
                    }
                    else if (TryClassifyMarkerEdge(entry.m_Entity, out bool edgeIsRoad))
                    {
                        DrawCurve(curve.m_Bezier, edgeIsRoad, 0.45f);
                    }
                }
            }

            private bool CanDraw(Entity entity)
            {
                return !HiddenObjects.HasComponent(entity) && !OverriddenObjects.HasComponent(entity) &&
                    (!PreviewObjects.TryGetComponent(entity, out Temp temp) ||
                        (temp.m_Flags & (TempFlags.Hidden | TempFlags.Delete | TempFlags.Cancel)) == 0);
            }

            private bool IsMarkedNetwork(Entity entity)
            {
                return Markers.HasComponent(entity) ||
                    (PrefabRefs.TryGetComponent(entity, out PrefabRef prefab) && MarkerPrefabs.HasComponent(prefab.m_Prefab));
            }

            private bool IsLaneOwnerEligible(Entity lane)
            {
                // Asset-owned lanes (such as internal roads on industry lots) can have marker
                // meshes too. Exclude lanes belonging to normal road/path edges and junctions.
                return !Owners.TryGetComponent(lane, out Owner owner) ||
                    ((!Edges.HasComponent(owner.m_Owner) && !Nodes.HasComponent(owner.m_Owner)) ||
                        IsMarkedNetwork(owner.m_Owner));
            }

            private bool TryClassifyMarkerLane(Entity lane, out bool road)
            {
                road = false;
                if (!PrefabRefs.TryGetComponent(lane, out PrefabRef prefab))
                {
                    return false;
                }

                road = CarLanePrefabs.TryGetComponent(prefab.m_Prefab, out CarLaneData carLane) &&
                    (carLane.m_RoadTypes & RoadTypes.Car) != 0;
                bool path = PedestrianLanes.HasComponent(lane) || (carLane.m_RoadTypes & RoadTypes.Bicycle) != 0;
                if ((!road && !path) || !LaneMeshes.TryGetBuffer(prefab.m_Prefab, out DynamicBuffer<Game.Prefabs.SubMesh> meshes))
                {
                    return false;
                }

                for (int i = 0; i < meshes.Length; i++)
                {
                    if ((meshes[i].m_Flags & SubMeshFlags.RequireEditor) != 0)
                    {
                        return true;
                    }
                }

                return false;
            }

            private bool TryClassifyMarkerEdge(Entity edge, out bool road)
            {
                road = false;
                if (!Edges.HasComponent(edge) || !IsMarkedNetwork(edge) ||
                    !PrefabRefs.TryGetComponent(edge, out PrefabRef prefab) ||
                    !NetworkPrefabs.TryGetComponent(prefab.m_Prefab, out NetData network))
                {
                    return false;
                }

                // Some marker networks use an edge mesh and others use separate lane meshes.
                // Draw an edge centerline only when the individual marker lanes won't draw it.
                bool hasVehicleLane = false;
                if (Sublanes.TryGetBuffer(edge, out DynamicBuffer<Game.Net.SubLane> lanes))
                {
                    for (int i = 0; i < lanes.Length; i++)
                    {
                        Entity lane = lanes[i].m_SubLane;
                        if (CanDraw(lane) && TryClassifyMarkerLane(lane, out _))
                        {
                            return false;
                        }

                        hasVehicleLane |= PrefabRefs.TryGetComponent(lane, out PrefabRef lanePrefab) &&
                            CarLanePrefabs.TryGetComponent(lanePrefab.m_Prefab, out CarLaneData carLane) &&
                            (carLane.m_RoadTypes & RoadTypes.Car) != 0;
                    }
                }

                road = hasVehicleLane || (network.m_RequiredLayers & kRoadLayers) != 0;
                return road || (network.m_RequiredLayers & kPathLayers) != 0;
            }

            private void DrawCurve(Bezier4x3 curve, bool road, float width)
            {
                const float kLift = 0.10f;
                curve.a.y += kLift;
                curve.b.y += kLift;
                curve.c.y += kLift;
                curve.d.y += kLift;

                Color color = road ? new Color(0.36f, 0.71f, 1f, 0.88f) : new Color(0.56f, 0.86f, 0.32f, 0.88f);
                Buffer.DrawDashedCurve(color, color, 0f, OverlayRenderSystem.StyleFlags.DepthFadeBelow, curve, width, 2.6f, 1.3f);
            }
        }
    }
}
