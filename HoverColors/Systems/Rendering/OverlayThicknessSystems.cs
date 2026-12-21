// <copyright file="OverlayThicknessSystems.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Systems/Rendering/OverlayThicknessSystems.cs
// Purpose: Adjust overlay curves emitted by Area borders, guidelines, and building lot previews.
// Capturing the list lengths on either side of each vanilla producer keeps unrelated overlays and
// the actual road-preview width untouched. The jobs preserve the game's writer dependency chain.

namespace HoverColors.Systems
{
    using System.Reflection;
    using Colossal.Collections;
    using Colossal.Mathematics;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Areas;
    using Game.Prefabs;
    using Game.Rendering;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Jobs;
    using Unity.Mathematics;

    internal static class OverlayCurveAccess
    {
        private static readonly FieldInfo? s_ProjectedField = typeof(OverlayRenderSystem).GetField(
            "m_ProjectedData", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo? s_AbsoluteField = typeof(OverlayRenderSystem).GetField(
            "m_AbsoluteData", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly FieldInfo? s_BoundsField = typeof(OverlayRenderSystem).GetField(
            "m_BoundsData", BindingFlags.Instance | BindingFlags.NonPublic);

        public static bool TryGetBounds(OverlayRenderSystem overlay, out NativeValue<OverlayRenderSystem.BoundsData> bounds)
        {
            if (s_BoundsField?.GetValue(overlay) is NativeValue<OverlayRenderSystem.BoundsData> value && value.IsCreated)
            {
                bounds = value;
                return true;
            }

            bounds = default;
            LogUtils.WarnOnce("overlay-curve-bounds-missing", () => $"{Mod.ModTag} Overlay thickness is unavailable: curve bounds were not found.");
            return false;
        }

        public static bool TryGetLists(
            OverlayRenderSystem overlay,
            out NativeList<OverlayRenderSystem.CurveData> projected,
            out NativeList<OverlayRenderSystem.CurveData> absolute,
            out JobHandle dependencies)
        {
            // GetBuffer creates the lists and returns every producer's registered writer handle.
            overlay.GetBuffer(out dependencies);
            if (s_ProjectedField?.GetValue(overlay) is NativeList<OverlayRenderSystem.CurveData> projectedList
                && projectedList.IsCreated
                && s_AbsoluteField?.GetValue(overlay) is NativeList<OverlayRenderSystem.CurveData> absoluteList
                && absoluteList.IsCreated)
            {
                projected = projectedList;
                absolute = absoluteList;
                return true;
            }

            LogUtils.WarnOnce(
                "overlay-curve-lists-missing",
                () => $"{Mod.ModTag} Overlay thickness is unavailable: curve buffers were not found.");
            projected = default;
            absolute = default;
            return false;
        }

        public static bool TryGetActiveAreaGeometry(
            EntityManager entityManager,
            ToolSystem? toolSystem,
            AreaToolSystem? areaToolSystem,
            PrefabSystem? prefabSystem,
            out AreaGeometryData geometry)
        {
            geometry = default;
            if (toolSystem == null || areaToolSystem == null || prefabSystem == null
                || !ReferenceEquals(toolSystem.activeTool, areaToolSystem)
                || areaToolSystem.GetPrefab() is not AreaPrefab prefab
                || !prefabSystem.TryGetEntity(prefab, out Entity prefabEntity)
                || !entityManager.HasComponent<AreaGeometryData>(prefabEntity))
            {
                return false;
            }

            geometry = entityManager.GetComponentData<AreaGeometryData>(prefabEntity);
            return true;
        }
    }

    // Read the active camera once per capture; jobs use projection data only.
    // Surface/Lot sizes are fixed in world space in vanilla. Preserve the user's
    // chosen size nearby, then compensate for perspective at drawing distances.
    internal struct AreaCameraScale
    {
        private const float kNearDepth = 80f;
        private const float kFullDepth = 260f;
        private const float kMaxVanillaFactor = 128f;
        private const float kMaxWorldWidth = 96f;

        public bool Enabled;
        public float3 Position;
        public float3 Forward;
        public float WorldPerReferencePixelAtUnitDepth;

        public static AreaCameraScale Read(CameraUpdateSystem? camera, bool enabled)
        {
            if (!enabled || camera == null || !camera.TryGetViewer(out _)) return default;
            UnityEngine.Camera view = camera.activeCamera;
            if (view == null || view.orthographic || view.pixelHeight <= 0) return default;
            // Use position and orientation from the same active-camera transform.
            // CameraUpdateSystem.position is cached separately by the game.
            UnityEngine.Transform transform = view.transform;
            UnityEngine.Vector3 forward = transform.forward;
            UnityEngine.Vector3 origin = transform.position;
            float3 position = new float3(origin.x, origin.y, origin.z);
            float3 direction = new float3(forward.x, forward.y, forward.z);
            // Reference sizes are in 1080p-equivalent pixels so high-resolution
            // displays do not get proportionally thinner lines.
            float projectionScale = 2f * math.tan(math.radians(view.fieldOfView) * 0.5f) / 1080f;
            if (!math.all(math.isfinite(position)) || !math.all(math.isfinite(direction))
                || !math.isfinite(projectionScale) || projectionScale <= 0f) return default;
            return new AreaCameraScale
            {
                Enabled = true, Position = position, Forward = direction,
                WorldPerReferencePixelAtUnitDepth = projectionScale
            };
        }

        // At full compensation, target a stronger 5px border / 8px point
        // at 1080p-equivalent resolution. Very thin nonzero preferences get
        // a minimum at distance, while high preferences have a target ceiling.
        // 0% points remain hidden; hit targets never change.
        public float Scale(in OverlayRenderSystem.CurveData curve, float manual, bool point)
        {
            if (!Enabled || manual <= 0f || curve.m_Size.x <= 0.0001f) return manual;
            float3 a = new float3(curve.m_Curve.m00, curve.m_Curve.m10, curve.m_Curve.m20);
            float3 d = new float3(curve.m_Curve.m03, curve.m_Curve.m13, curve.m_Curve.m23);
            float depth = math.dot(Forward, (a + d) * 0.5f - Position);
            if (!math.isfinite(depth) || depth <= kNearDepth) return manual;

            float t = math.saturate((depth - kNearDepth) / (kFullDepth - kNearDepth));
            t = t * t * (3f - 2f * t);
            float targetPixels = math.clamp((point ? 8f : 5f) * manual,
                point ? 5f : 3f, point ? 16f : 10f);
            // At oblique camera angles, the ground-plane stroke can be
            // foreshortened. Compensate conservatively, not near-infinitely.
            float groundProjection = math.max(0.6f, math.abs(Forward.y));
            float targetWidth = targetPixels * WorldPerReferencePixelAtUnitDepth * depth / groundProjection;
            float targetScale = math.min(kMaxVanillaFactor,
                math.min(kMaxWorldWidth, targetWidth) / curve.m_Size.x);
            return math.lerp(manual, math.max(manual, targetScale), t);
        }
    }

    internal sealed class OverlayCurveSpan
    {
        private readonly OverlayRenderSystem m_Overlay;
        private readonly NativeArray<int2> m_Start;
        private JobHandle m_LastJob;
        private NativeList<OverlayRenderSystem.CurveData> m_Projected;
        private NativeList<OverlayRenderSystem.CurveData> m_Absolute;
        private bool m_Resolved;
        private bool m_ResolveFailed;
        private NativeValue<OverlayRenderSystem.BoundsData> m_Bounds;
        private bool m_BoundsResolved;
        private bool m_BoundsResolveFailed;
        private bool m_Active;
        private float m_Scale;
        private float m_AreaSnapDistance;
        private float m_ControlPointScale;
        private bool m_IncludeInfoviewLotWidths;
        private float m_AngleArcWidth;
        private AreaCameraScale m_Camera;
        private float4 m_LotHoveredColor;
        private float4 m_LotOutlineColor;
        private float4 m_LotFillColor;
        private bool m_HideLot;
#if DEBUG
        private NativeArray<int> m_DebugCounts;
#endif

        public bool IsActive => m_Active;
        public bool NeedsHighPriorityColor => math.abs(m_Scale - 1f) > 0.001f || m_AngleArcWidth > 0f || math.abs(m_ControlPointScale - 1f) > 0.001f || m_Camera.Enabled;

        public OverlayCurveSpan(OverlayRenderSystem overlay)
        {
            m_Overlay = overlay;
            m_Start = new NativeArray<int2>(1, Allocator.Persistent);
#if DEBUG
            if (AreaCaptureDiagnostic.Enabled) m_DebugCounts = new NativeArray<int>(10, Allocator.Persistent);
#endif
        }

#if DEBUG
        // Previous frame's ScaleCurvesJob counters (see ScaleCurvesJob.Bump). Debug diagnostic only.
        internal bool TryReadDebug(out int[] counts)
        {
            counts = new int[10];
            if (!m_DebugCounts.IsCreated) return false;
            m_LastJob.Complete();
            for (int i = 0; i < counts.Length; i++) counts[i] = m_DebugCounts[i];
            return true;
        }

        internal AreaCameraScale DebugCamera => m_Camera;
#endif

        private bool TryGetLists(
            out NativeList<OverlayRenderSystem.CurveData> projected,
            out NativeList<OverlayRenderSystem.CurveData> absolute,
            out JobHandle dependencies)
        {
            if (!m_Resolved && !m_ResolveFailed)
            {
                m_Resolved = OverlayCurveAccess.TryGetLists(m_Overlay,
                    out m_Projected, out m_Absolute, out dependencies);
                m_ResolveFailed = !m_Resolved;
            }
            else if (m_Resolved)
            {
                m_Overlay.GetBuffer(out dependencies);
            }
            else
            {
                dependencies = default;
            }

            projected = m_Projected;
            absolute = m_Absolute;
            return m_Resolved;
        }

        public void Capture(float scale, float areaSnapDistance = 0f, float controlPointScale = 1f,
            bool includeInfoviewLotWidths = false, float angleArcWidth = 0f, AreaCameraScale camera = default)
        {
            m_Active = false;
            scale = float.IsNaN(scale) || float.IsInfinity(scale)
                ? 1f : math.clamp(scale, 0.1f, 3f);
            controlPointScale = float.IsNaN(controlPointScale) || float.IsInfinity(controlPointScale)
                ? 1f : math.clamp(controlPointScale, 0f, 3f);
            m_AngleArcWidth = angleArcWidth;
            m_Camera = camera;
            if ((math.abs(scale - 1f) <= 0.001f && math.abs(controlPointScale - 1f) <= 0.001f && angleArcWidth <= 0f && !camera.Enabled)
                || !TryGetLists(out NativeList<OverlayRenderSystem.CurveData> projected,
                    out NativeList<OverlayRenderSystem.CurveData> absolute, out JobHandle dependencies))
            {
                return;
            }

            m_Scale = scale;
            m_AreaSnapDistance = areaSnapDistance;
            m_ControlPointScale = controlPointScale;
            m_IncludeInfoviewLotWidths = includeInfoviewLotWidths;
            m_LastJob = new CaptureLengthsJob
            {
                Projected = projected,
                Absolute = absolute,
                Start = m_Start,
            }.Schedule(dependencies);
            m_Overlay.AddBufferWriter(m_LastJob);
            m_Active = true;
        }

        public void Apply(bool dashedOnly, float4 highPriorityColor = default, bool hasHighPriorityColor = false)
        {
            if (!m_Active
                || !TryGetLists(out NativeList<OverlayRenderSystem.CurveData> projected,
                    out NativeList<OverlayRenderSystem.CurveData> absolute, out JobHandle dependencies))
            {
                return;
            }

            if (!m_BoundsResolved && !m_BoundsResolveFailed)
            {
                m_BoundsResolved = OverlayCurveAccess.TryGetBounds(m_Overlay, out m_Bounds);
                m_BoundsResolveFailed = !m_BoundsResolved;
            }
            if (!m_BoundsResolved)
            {
                m_Active = false;
                return;
            }

            m_LastJob = new ScaleCurvesJob
            {
                Projected = projected,
                Absolute = absolute,
                Start = m_Start,
                Bounds = m_Bounds,
                Scale = m_Scale,
                DashedOnly = dashedOnly,
                AreaSnapDistance = m_AreaSnapDistance,
                ControlPointScale = m_ControlPointScale,
                IncludeInfoviewLotWidths = m_IncludeInfoviewLotWidths,
                HighPriorityColor = highPriorityColor,
                HasHighPriorityColor = hasHighPriorityColor,
                AngleArcWidth = m_AngleArcWidth,
                Camera = m_Camera,
                AngleArcColor = GetAngleArcColor(highPriorityColor.w),
#if DEBUG
                DebugCounts = dashedOnly ? default : m_DebugCounts,
#endif
            }.Schedule(dependencies);
            m_Overlay.AddBufferWriter(m_LastJob);
            m_Active = false;
        }

        private static UnityEngine.Color GetAngleArcColor(float alpha)
        {
            // Same alpha as the dashed swatch; only the arc RGB is changed.
            HoverColorsSettings? settings = Mod.Settings;
            UnityEngine.Color color = new UnityEngine.Color(
                math.saturate(settings?.AngleArcR ?? HoverColorsSettings.kDefaultAngleArcR),
                math.saturate(settings?.AngleArcG ?? HoverColorsSettings.kDefaultAngleArcG),
                math.saturate(settings?.AngleArcB ?? HoverColorsSettings.kDefaultAngleArcB), alpha).linear;
            return color;
        }

        public void CaptureLotPreview(float scale, float4 hoveredColor, float4 outlineColor, float4 fillColor,
            bool hideLot = false)
        {
            m_Active = false;
            if (!TryGetLists(out NativeList<OverlayRenderSystem.CurveData> projected,
                    out NativeList<OverlayRenderSystem.CurveData> absolute, out JobHandle dependencies))
            {
                return;
            }

            m_Scale = float.IsNaN(scale) || float.IsInfinity(scale)
                ? 1f : math.clamp(scale, 0f, 2f);
            m_LotHoveredColor = hoveredColor;
            m_LotOutlineColor = outlineColor;
            m_LotFillColor = fillColor;
            m_HideLot = hideLot;
            m_LastJob = new CaptureLengthsJob
            {
                Projected = projected,
                Absolute = absolute,
                Start = m_Start,
            }.Schedule(dependencies);
            m_Overlay.AddBufferWriter(m_LastJob);
            m_Active = true;
        }

        public void ApplyLotPreview()
        {
            if (!m_Active
                || !TryGetLists(out NativeList<OverlayRenderSystem.CurveData> projected,
                    out _, out JobHandle dependencies))
            {
                return;
            }

            m_LastJob = new ApplyLotPreviewJob
            {
                Projected = projected,
                Start = m_Start,
                Scale = m_Scale,
                HoveredColor = m_LotHoveredColor,
                OutlineColor = m_LotOutlineColor,
                FillColor = m_LotFillColor,
                HideLot = m_HideLot,
            }.Schedule(dependencies);
            m_Overlay.AddBufferWriter(m_LastJob);
            m_Active = false;
        }

        public void Dispose()
        {
            m_LastJob.Complete();
            if (m_Start.IsCreated)
            {
                m_Start.Dispose();
            }
#if DEBUG
            if (m_DebugCounts.IsCreated) m_DebugCounts.Dispose();
#endif
        }

        private struct CaptureLengthsJob : IJob
        {
            [ReadOnly] public NativeList<OverlayRenderSystem.CurveData> Projected;
            [ReadOnly] public NativeList<OverlayRenderSystem.CurveData> Absolute;
            public NativeArray<int2> Start;

            public void Execute()
            {
                Start[0] = new int2(Projected.Length, Absolute.Length);
            }
        }

        private struct ApplyLotPreviewJob : IJob
        {
            public NativeList<OverlayRenderSystem.CurveData> Projected;
            [ReadOnly] public NativeArray<int2> Start;
            public float Scale;
            public float4 HoveredColor;
            public float4 OutlineColor;
            public float4 FillColor;
            public bool HideLot;

            public void Execute()
            {
                for (int i = math.clamp(Start[0].x, 0, Projected.Length); i < Projected.Length; i++)
                {
                    OverlayRenderSystem.CurveData curve = Projected[i];
                    // DrawLot is the only projected 0.2/0.4 outline in this producer. The
                    // hovered RGB test preserves warning/error/owner preview feedback.
                    if ((math.abs(curve.m_OutlineWidth - 0.2f) > 0.001f
                            && math.abs(curve.m_OutlineWidth - 0.4f) > 0.001f)
                        || math.abs(curve.m_OutlineColor.r - HoveredColor.x) > 0.001f
                        || math.abs(curve.m_OutlineColor.g - HoveredColor.y) > 0.001f
                        || math.abs(curve.m_OutlineColor.b - HoveredColor.z) > 0.001f)
                    {
                        continue;
                    }

                    if (HideLot)
                    {
                        // Default Tool's selected Temp lot forces 0.25 outline alpha and a
                        // 0.05 fill even when the Eyeball zeroes the hovered render color.
                        // Warning/error lots have different alpha and remain visible.
                        if (math.abs(curve.m_OutlineColor.a - 0.25f) > 0.001f
                            || math.abs(curve.m_FillColor.a - 0.05f) > 0.001f)
                        {
                            continue;
                        }

                        curve.m_OutlineColor.a = 0f;
                        curve.m_FillColor.a = 0f;
                        Projected[i] = curve;
                        continue;
                    }

                    // Keep a visible hairline at slider zero, matching the outline slider's
                    // appearance. Geometry, snap targets, and culling bounds stay untouched.
                    curve.m_OutlineWidth *= math.max(0.1f, Scale);
                    curve.m_OutlineColor = new UnityEngine.Color(
                        OutlineColor.x, OutlineColor.y, OutlineColor.z, OutlineColor.w);
                    curve.m_FillColor = new UnityEngine.Color(
                        FillColor.x, FillColor.y, FillColor.z, FillColor.w);
                    Projected[i] = curve;
                }
            }
        }

        private struct ScaleCurvesJob : IJob
        {
            public NativeList<OverlayRenderSystem.CurveData> Projected;
            public NativeList<OverlayRenderSystem.CurveData> Absolute;
            [ReadOnly] public NativeArray<int2> Start;
            public float Scale;
            public NativeValue<OverlayRenderSystem.BoundsData> Bounds;
            public bool DashedOnly;
            public float AreaSnapDistance;
            public float ControlPointScale;
            public bool IncludeInfoviewLotWidths;
            public float4 HighPriorityColor;
            public bool HasHighPriorityColor;
            public float AngleArcWidth;
            public AreaCameraScale Camera;
            public UnityEngine.Color AngleArcColor;
#if DEBUG
            public NativeArray<int> DebugCounts;
#endif

            // Debug diagnostic counters: 0 ran, 1/2 projected/absolute range, 3 non-circle absolute,
            // 4 width matched, 5 border scaled, 6 nodes scaled, 7 first size, 8 expected size,
            // 9 first applied factor (7-9 in thousandths).
            [System.Diagnostics.Conditional("DEBUG")]
            private void Bump(int index, int amount = 1)
            {
#if DEBUG
                if (DebugCounts.IsCreated) DebugCounts[index] += amount;
#endif
            }

            [System.Diagnostics.Conditional("DEBUG")]
            private void SetFirst(int index, float value)
            {
#if DEBUG
                if (DebugCounts.IsCreated && DebugCounts[index] == 0) DebugCounts[index] = math.max(1, (int)(value * 1000f));
#endif
            }

            public void Execute()
            {
                int2 start = Start[0];
#if DEBUG
                if (DebugCounts.IsCreated)
                {
                    for (int d = 0; d < DebugCounts.Length; d++) DebugCounts[d] = 0;
                }
#endif
                Bump(0);
                Bump(1, math.max(0, Projected.Length - start.x));
                Bump(2, math.max(0, Absolute.Length - start.y));
                OverlayRenderSystem.BoundsData bounds = Bounds.value;
                bool dirty = false;
                ScaleRange(Projected, start.x, true, ref bounds.m_CurveBounds, ref dirty);
                ScaleRange(Absolute, start.y, false, ref bounds.m_CurveBounds, ref dirty);
                if (dirty) Bounds.value = bounds;
            }

            private void ScaleRange(NativeList<OverlayRenderSystem.CurveData> curves, int start, bool projected, ref Bounds3 bounds, ref bool dirty)
            {
                // Match both halves before scaling/recoloring the first half.
                // The second half is still untouched when its iteration arrives.
                int rightAngleSecond = -1;
                for (int i = math.clamp(start, 0, curves.Length); i < curves.Length; i++)
                {
                    OverlayRenderSystem.CurveData curve = curves[i];
                    if (DashedOnly)
                    {
                        bool highSolid = !projected && HasHighPriorityColor
                            && !IsCircle(curve) && MatchesHighPriorityColor(curve);
                        bool angleArc = false;
                        if (!projected && AngleArcWidth > 0f && highSolid && IsAngleStroke(curve))
                        {
                            if (i == rightAngleSecond || IsCurved(curve))
                            {
                                angleArc = true;
                            }
                            else if (i + 1 < curves.Length
                                && IsRightAnglePair(curve, curves[i + 1]))
                            {
                                angleArc = true;
                                rightAngleSecond = i + 1;
                            }
                        }
                        if ((math.abs(ControlPointScale - 1f) > 0.001f || Camera.Enabled) && !projected && HasHighPriorityColor
                            && IsFilledNodeCircle(curve, AreaSnapDistance * 0.5f)
                            && MatchesHighPriorityColor(curve))
                        {
                            // Surface/Lot active control points emitted by GuideLinesSystem.
                            ScaleNodeCircle(ref curve, Camera.Scale(in curve, ControlPointScale, true), ref bounds, ref dirty);
                        }
                        else if (Scale < 0.999f && (curve.m_DashLengths.x > 0f || highSolid))
                        {
                            // Solid high-priority angle guides share the dashed swatch. Exclude
                            // projected curves so road-width previews retain their real width.
                            curve.m_Size.x *= Scale;
                        }
                        else if (!angleArc)
                        {
                            continue;
                        }

                        if (angleArc)
                        {
                            curve.m_FillColor = AngleArcColor;
                            curve.m_OutlineColor = AngleArcColor;
                        }

                        curves[i] = curve;
                        continue;
                    }

                    if (IsCircle(curve))
                    {
                        // Surface and Lot joint dots use unprojected, filled white circles
                        // (alpha 0.5). Only the active area passes a custom point scale;
                        // line widths and warning outlines remain independent.
                        if ((math.abs(ControlPointScale - 1f) > 0.001f || Camera.Enabled) && !projected
                            && IsFilledNodeCircle(curve, AreaSnapDistance * 0.3f)
                            && IsWhiteJoint(curve))
                        {
                            ScaleNodeCircle(ref curve, Camera.Scale(in curve, ControlPointScale, true), ref bounds, ref dirty);
                            curves[i] = curve;
                            Bump(6);
                        }
                        continue;
                    }

                    // District, park district and map tile borders are projected.
                    if (projected) continue;
                    Bump(3);
                    SetFirst(7, curve.m_Size.x);
                    SetFirst(8, AreaSnapDistance * 0.3f);

                    bool authoredWidth = math.abs(curve.m_Size.x - AreaSnapDistance * 0.3f) <= 0.001f
                        || (curve.m_DashLengths.x > 0f && math.abs(curve.m_Size.x - AreaSnapDistance * 0.2f) <= 0.001f);
                    // AreaBorderRenderSystem doubles the Lot snap distance for infoview borders.
                    bool infoviewLotWidth = IncludeInfoviewLotWidths
                        && (math.abs(curve.m_Size.x - AreaSnapDistance * 0.6f) <= 0.001f
                            || (curve.m_DashLengths.x > 0f && math.abs(curve.m_Size.x - AreaSnapDistance * 0.4f) <= 0.001f));
                    if (!authoredWidth && !infoviewLotWidth)
                    {
                        continue;
                    }

                    Bump(4);
                    float oldWidth = curve.m_Size.x;
                    float newWidth = oldWidth * Camera.Scale(in curve, Scale, false);
                    SetFirst(9, newWidth / oldWidth);
                    if (math.abs(newWidth - oldWidth) <= 0.0005f) continue;
                    if (!TryGrowProxy(ref curve, newWidth - oldWidth, newWidth, ref bounds, ref dirty)) continue;
                    Bump(5);
                    curve.m_Size.x = newWidth;
                    if (curve.m_DashLengths.x == 0f)
                    {
                        curve.m_DashLengths.y += 2f * (newWidth - oldWidth);
                    }
                    curves[i] = curve;
                }
            }

            private static bool IsFilledNodeCircle(OverlayRenderSystem.CurveData curve, float diameter)
            {
                return diameter > 0f && IsCircle(curve)
                    && math.abs(curve.m_Size.x - diameter) <= 0.001f
                    && math.abs(curve.m_Size.y - diameter) <= 0.001f
                    && math.abs(curve.m_DashLengths.y - diameter) <= 0.001f
                    && curve.m_DashLengths.x == 0f && curve.m_OutlineWidth == 0f
                    && curve.m_Roundness.x == 1f && curve.m_Roundness.y == 1f
                    && curve.m_FillStyle == 0f && curve.m_DepthFadeStyle == 0f
                    && curve.m_OutlineColor.Equals(curve.m_FillColor);
            }

            private static bool IsWhiteJoint(OverlayRenderSystem.CurveData curve)
            {
                return math.abs(curve.m_FillColor.r - 1f) <= 0.001f
                    && math.abs(curve.m_FillColor.g - 1f) <= 0.001f
                    && math.abs(curve.m_FillColor.b - 1f) <= 0.001f
                    && math.abs(curve.m_FillColor.a - 0.5f) <= 0.001f;
            }

            private static void ScaleNodeCircle(ref OverlayRenderSystem.CurveData curve, float scale, ref Bounds3 bounds, ref bool dirty)
            {
                if (scale <= 0f)
                {
                    // Avoid zero-width shader geometry or changing hit testing.
                    curve.m_FillColor.a = 0f;
                    curve.m_OutlineColor.a = 0f;
                    return;
                }

                float diameter = curve.m_Size.x * scale;
                if (!TryGrowProxy(ref curve, diameter - curve.m_Size.x, diameter, ref bounds, ref dirty)) return;
                curve.m_Size *= scale;
                curve.m_DashLengths.y *= scale;
            }

            private static bool TryGrowProxy(ref OverlayRenderSystem.CurveData curve, float delta,
                float newExtend, ref Bounds3 bounds, ref bool dirty)
            {
                if (delta <= 0.0005f) return true;
                float4x4 matrix = curve.m_Matrix;
                float lx = math.length(matrix.c0.xyz);
                float lz = math.length(matrix.c2.xyz);
                if (!(lx > 0.00001f) || !(lz > 0.00001f)
                    || !math.isfinite(lx) || !math.isfinite(lz)) return false;

                matrix.c0 = new float4(matrix.c0.xyz * ((lx + delta) / lx), matrix.c0.w);
                matrix.c2 = new float4(matrix.c2.xyz * ((lz + delta) / lz), matrix.c2.w);
                float4x4 inverse = math.inverse(matrix);
                if (!math.all(math.isfinite(inverse.c0)) || !math.all(math.isfinite(inverse.c1))
                    || !math.all(math.isfinite(inverse.c2)) || !math.all(math.isfinite(inverse.c3))) return false;

                curve.m_Matrix = matrix;
                curve.m_InverseMatrix = inverse;
                float2 a = new float2(curve.m_Curve.m00, curve.m_Curve.m20);
                float2 b = new float2(curve.m_Curve.m01, curve.m_Curve.m21);
                float2 c = new float2(curve.m_Curve.m02, curve.m_Curve.m22);
                float2 d = new float2(curve.m_Curve.m03, curve.m_Curve.m23);
                bounds.min.xz = math.min(bounds.min.xz, math.min(math.min(a, b), math.min(c, d)) - newExtend);
                bounds.max.xz = math.max(bounds.max.xz, math.max(math.max(a, b), math.max(c, d)) + newExtend);
                dirty = true;
                return true;
            }

            private bool IsAngleStroke(OverlayRenderSystem.CurveData curve)
            {
                return HasHighPriorityColor && MatchesHighPriorityColor(curve)
                    && !IsCircle(curve) && curve.m_DashLengths.x == 0f
                    && math.abs(curve.m_Size.x - AngleArcWidth) <= 0.001f
                    && curve.m_OutlineWidth == 0f
                    && curve.m_FillStyle == 0f && curve.m_DepthFadeStyle == 0f;
            }

            private bool IsRightAnglePair(OverlayRenderSystem.CurveData first,
                OverlayRenderSystem.CurveData second)
            {
                // Vanilla DrawAngleIndicator(angle == 90) emits two consecutive
                // straight strokes of lengths size - width/2 and size + width/2.
                // Their near-corner endpoints differ by half a width along each
                // direction. Match that exact geometry, not merely a 90-degree
                // bend between unrelated lines. Angles are rounded in vanilla.
                if (!IsAngleStroke(second) || IsCurved(first) || IsCurved(second))
                {
                    return false;
                }

                float2 a = new(first.m_Curve.m00, first.m_Curve.m20);
                float2 b = new(first.m_Curve.m03, first.m_Curve.m23);
                float2 c = new(second.m_Curve.m00, second.m_Curve.m20);
                float2 d = new(second.m_Curve.m03, second.m_Curve.m23);
                float2 firstDir = b - a;
                float2 secondDir = d - c;
                float firstLength = math.length(firstDir);
                float secondLength = math.length(secondDir);
                float width = AngleArcWidth;
                // For ordinary road guides both source lines exceed seven widths.
                // Keep that conservative minimum for area guides too: very short
                // square marks stay native instead of risking false matches.
                float tolerance = math.max(0.015f, width * 0.04f);
                if (!(firstLength >= width * 3f - tolerance)
                    || !(math.abs(secondLength - firstLength - width) <= tolerance))
                {
                    return false;
                }

                firstDir /= firstLength;
                secondDir /= secondLength;
                if (!(math.abs(math.dot(firstDir, secondDir)) <= 0.012f))
                {
                    return false;
                }

                float2 expectedGap = (firstDir - secondDir) * (width * 0.5f);
                return math.distancesq(c - b, expectedGap) <= tolerance * tolerance;
            }

            private static bool IsCurved(OverlayRenderSystem.CurveData curve)
            {
                // BuildCurveMatrix stores the four Bezier points in its columns.
                float2 a = new(curve.m_Curve.m00, curve.m_Curve.m20);
                float2 b = new(curve.m_Curve.m01, curve.m_Curve.m21);
                float2 c = new(curve.m_Curve.m02, curve.m_Curve.m22);
                float2 d = new(curve.m_Curve.m03, curve.m_Curve.m23);
                float2 chord = d - a;
                float length = math.length(chord);
                if (length < 0.01f)
                {
                    return false;
                }
                float2 normal = new(-chord.y, chord.x);
                normal /= length;
                return math.abs(math.dot(b - a, normal)) > 0.01f
                    || math.abs(math.dot(c - a, normal)) > 0.01f;
            }

            private static bool IsCircle(OverlayRenderSystem.CurveData curve)
            {
                return curve.m_Curve.m00 == curve.m_Curve.m03
                    && curve.m_Curve.m10 == curve.m_Curve.m13
                    && curve.m_Curve.m20 == curve.m_Curve.m23;
            }

            private bool MatchesHighPriorityColor(OverlayRenderSystem.CurveData curve)
            {
                return math.abs(curve.m_FillColor.r - HighPriorityColor.x) < 0.001f
                    && math.abs(curve.m_FillColor.g - HighPriorityColor.y) < 0.001f
                    && math.abs(curve.m_FillColor.b - HighPriorityColor.z) < 0.001f
                    && math.abs(curve.m_FillColor.a - HighPriorityColor.w) < 0.001f;
            }
        }
    }

    public partial class AreaBorderWidthCaptureSystem : GameSystemBase
    {
        private OverlayCurveSpan? m_Span;
        private ToolSystem? m_ToolSystem;
        private AreaToolSystem? m_AreaToolSystem;
        private PrefabSystem? m_PrefabSystem;
        private CameraUpdateSystem? m_CameraSystem;
        private EntityQuery m_AreaBorderQuery;
        private EntityQuery m_AreaBorderInfoviewQuery;
        private EntityQuery m_LotHoverQuery;

        internal OverlayCurveSpan? Span => m_Span;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Span = new OverlayCurveSpan(World.GetOrCreateSystemManaged<OverlayRenderSystem>());
            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_AreaToolSystem = World.GetOrCreateSystemManaged<AreaToolSystem>();
            m_PrefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();
            m_CameraSystem = World.GetOrCreateSystemManaged<CameraUpdateSystem>();
            // Match the two queries used by vanilla AreaBorderRenderSystem. When its chosen
            // query is empty, it emits no curves and there is nothing for HC to scale.
            m_AreaBorderQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Game.Areas.Area>() },
                Any = new[]
                {
                    ComponentType.ReadOnly<Temp>(),
                    ComponentType.ReadOnly<Error>(),
                    ComponentType.ReadOnly<Warning>(),
                },
                None = new[]
                {
                    ComponentType.ReadOnly<Hidden>(),
                    ComponentType.ReadOnly<Game.Common.Deleted>(),
                },
            });
            m_LotHoverQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Game.Areas.Area>(), ComponentType.ReadOnly<Lot>() },
                Any = new[]
                {
                    ComponentType.ReadOnly<Temp>(),
                    ComponentType.ReadOnly<Error>(),
                    ComponentType.ReadOnly<Warning>(),
                },
                None = new[]
                {
                    ComponentType.ReadOnly<Hidden>(),
                    ComponentType.ReadOnly<Game.Common.Deleted>(),
                },
            });
            m_AreaBorderInfoviewQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Game.Areas.Area>() },
                Any = new[]
                {
                    ComponentType.ReadOnly<Temp>(),
                    ComponentType.ReadOnly<Error>(),
                    ComponentType.ReadOnly<Warning>(),
                },
                None = new[]
                {
                    ComponentType.ReadOnly<Hidden>(),
                    ComponentType.ReadOnly<Game.Common.Deleted>(),
                },
            }, new EntityQueryDesc
            {
                All = new[]
                {
                    ComponentType.ReadOnly<Lot>(),
                    ComponentType.ReadOnly<Game.Common.Owner>(),
                },
                None = new[]
                {
                    ComponentType.ReadOnly<Hidden>(),
                    ComponentType.ReadOnly<Game.Common.Deleted>(),
                    ComponentType.ReadOnly<Batch>(),
                },
            });
        }

        protected override void OnUpdate()
        {
            Decide();
#if DEBUG
            DebugReport();
#endif
        }

#if DEBUG
        private string m_DebugPath = string.Empty;
        private bool m_DebugHasArea;
        private AreaType m_DebugType;
#endif

        [System.Diagnostics.Conditional("DEBUG")]
        private void Dbg(string path, bool hasArea = false, AreaType type = default)
        {
#if DEBUG
            m_DebugPath = path;
            m_DebugHasArea = hasArea;
            m_DebugType = type;
#endif
        }

#if DEBUG
        // Opt-in (--hovercolors-area-capture-diagnostics). Logs only when the decision or the
        // previous frame's scale result changes; camera height is shown but not part of the key.
        private void DebugReport()
        {
            if (!AreaCaptureDiagnostic.Enabled || m_Span == null) return;
            m_Span.TryReadDebug(out int[] c);
            AreaCameraScale cam = m_Span.DebugCamera;
            string tool = m_ToolSystem?.activeTool?.GetType().Name ?? "none";
            string prefab = m_AreaToolSystem != null && ReferenceEquals(m_ToolSystem?.activeTool, m_AreaToolSystem)
                ? (m_AreaToolSystem.GetPrefab()?.GetType().Name ?? "null") : "-";
            bool infoview = m_ToolSystem?.activeInfoview != null;
            bool zoom = Mod.Settings?.SurfaceScaleWithZoom == true;
            bool queryEmpty = !infoview ? m_AreaBorderQuery.IsEmptyIgnoreFilter : m_AreaBorderInfoviewQuery.IsEmptyIgnoreFilter;
            string key = string.Concat(m_DebugPath, '|', tool, '|', prefab, '|', infoview, '|', zoom, '|',
                m_DebugHasArea, '|', m_DebugType, '|', cam.Enabled, '|', queryEmpty, '|',
                c[0], c[3] > 0, c[4] > 0, c[5] > 0, c[6] > 0);
            string detail = string.Concat("path=", m_DebugPath, " tool=", tool, " prefab=", prefab,
                " infoview=", infoview, " hasArea=", m_DebugHasArea, " areaType=", m_DebugType,
                " surfaceZoomSetting=", zoom, " surfaceScale=", Mod.Settings?.SurfaceBorderThicknessScale ?? 1f,
                " cameraEnabled=", cam.Enabled, " cameraY=", System.Math.Round(cam.Position.y),
                " sourceQueryEmpty=", queryEmpty,
                " | prevFrameJob ran=", c[0], " projRange=", c[1], " absRange=", c[2], " nonCircleAbs=", c[3],
                " widthMatched=", c[4], " borderScaled=", c[5], " nodesScaled=", c[6],
                " firstSize=", c[7] / 1000f, " expectedSize=", c[8] / 1000f, " firstFactor=", c[9] / 1000f);
            AreaCaptureDiagnostic.LogIfChanged(key, detail);
        }
#endif

        private void Decide()
        {
            float surfaceScale = Mod.Settings?.SurfaceBorderThicknessScale ?? 1f;
            float surfacePoints = Mod.Settings?.SurfaceControlPointScale ?? 1f;
            float extractorScale = Mod.Settings?.ExtractorBorderThicknessScale ?? 1f;
            float extractorPoints = Mod.Settings?.ExtractorControlPointScale ?? 1f;
            bool surfaceZoom = Mod.Settings?.SurfaceScaleWithZoom == true;
            bool extractorZoom = Mod.Settings?.ExtractorScaleWithZoom == true;
            if (math.abs(extractorScale - 1f) <= 0.001f && ((math.abs(surfaceScale - 1f) <= 0.001f && math.abs(surfacePoints - 1f) <= 0.001f && math.abs(extractorPoints - 1f) <= 0.001f && !surfaceZoom && !extractorZoom)
                || m_ToolSystem == null || m_AreaToolSystem == null
                || !ReferenceEquals(m_ToolSystem.activeTool, m_AreaToolSystem)))
            {
                // A node preference alone must not inspect overlay buffers for unrelated tools.
                Dbg("idle-or-not-area-tool");
                m_Span?.Capture(1f);
                return;
            }

            // Outside area editing, only Lot hover borders need the extractor preference.
            // Avoid querying unrelated temporary areas when there is no Lot overlay source.
            if (m_ToolSystem?.activeInfoview == null && m_LotHoverQuery.IsEmptyIgnoreFilter
                && !ReferenceEquals(m_ToolSystem?.activeTool, m_AreaToolSystem))
            {
                Dbg("no-lot-hover-no-infoview");
                m_Span?.Capture(1f);
                return;
            }

            EntityQuery sourceQuery = m_ToolSystem?.activeInfoview != null
                ? m_AreaBorderInfoviewQuery
                : m_AreaBorderQuery;
            if (sourceQuery.IsEmptyIgnoreFilter)
            {
                Dbg("source-query-empty");
                m_Span?.Capture(1f);
                return;
            }

            bool hasActiveArea = OverlayCurveAccess.TryGetActiveAreaGeometry(
                EntityManager, m_ToolSystem, m_AreaToolSystem, m_PrefabSystem,
                out AreaGeometryData geometry);
            if (hasActiveArea && geometry.m_Type == AreaType.Surface)
            {
                Dbg("surface", hasActiveArea, geometry.m_Type);
                m_Span?.Capture(surfaceScale, geometry.m_SnapDistance, surfacePoints,
                    camera: AreaCameraScale.Read(m_CameraSystem, surfaceZoom));
                return;
            }

            if (hasActiveArea && geometry.m_Type == AreaType.Lot)
            {
                // Only resize extractor nodes during actual Lot area editing.
                Dbg("lot", hasActiveArea, geometry.m_Type);
                m_Span?.Capture(extractorScale, geometry.m_SnapDistance, extractorPoints,
                    includeInfoviewLotWidths: true, camera: AreaCameraScale.Read(m_CameraSystem, extractorZoom));
                return;
            }

            if (hasActiveArea && (geometry.m_Type == AreaType.District
                || geometry.m_Type == AreaType.OverlayDistrict || geometry.m_Type == AreaType.MapTile))
            {
                Dbg("district-or-maptile-1f", hasActiveArea, geometry.m_Type);
                m_Span?.Capture(1f);
                return;
            }

            if (math.abs(extractorScale - 1f) > 0.001f)
            {
                // Keep the existing Lot hover width when no Lot area prefab is active.
                // Do not apply the node preference here.
                Dbg("extractor-fallback", hasActiveArea);
                m_Span?.Capture(extractorScale, AreaUtils.GetMinNodeDistance(AreaType.Lot),
                    includeInfoviewLotWidths: true);
                return;
            }

            Dbg("default-1f", hasActiveArea);
            m_Span?.Capture(1f);
        }

        protected override void OnDestroy()
        {
            m_Span?.Dispose();
            base.OnDestroy();
        }
    }

    public partial class AreaBorderWidthApplySystem : GameSystemBase
    {
        private AreaBorderWidthCaptureSystem? m_Capture;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Capture = World.GetOrCreateSystemManaged<AreaBorderWidthCaptureSystem>();
        }

        protected override void OnUpdate()
        {
            m_Capture?.Span?.Apply(dashedOnly: false);
        }
    }

    public partial class DashedGuidelineWidthCaptureSystem : GameSystemBase
    {
        private OverlayCurveSpan? m_Span;
        private ToolSystem? m_ToolSystem;
        private AreaToolSystem? m_AreaToolSystem;
        private PrefabSystem? m_PrefabSystem;
        private CameraUpdateSystem? m_CameraSystem;

        internal OverlayCurveSpan? Span => m_Span;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Span = new OverlayCurveSpan(World.GetOrCreateSystemManaged<OverlayRenderSystem>());
            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_AreaToolSystem = World.GetOrCreateSystemManaged<AreaToolSystem>();
            m_PrefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();
            m_CameraSystem = World.GetOrCreateSystemManaged<CameraUpdateSystem>();
        }

        protected override void OnUpdate()
        {
            float dashedScale = Mod.Settings?.GuidelineDashedThicknessScale ?? 1f;
            float angleArcWidth = 0f;
            bool allowAngleColor = Mod.Settings?.GuidelineVanillaToggleActive == false;
            // Read the active area geometry once for both its arc and control-point circle.
            bool hasActiveArea = OverlayCurveAccess.TryGetActiveAreaGeometry(
                EntityManager, m_ToolSystem, m_AreaToolSystem, m_PrefabSystem,
                out AreaGeometryData areaGeometry);

            // Angle color is independent of tooltip filtering. Restore native
            // guideline colors during the temporary vanilla guideline toggle.
            if (allowAngleColor
                && m_ToolSystem?.activeTool is NetToolSystem netTool
                && netTool.actualMode != NetToolSystem.Mode.Replace
                && (netTool.GetPrefab() is RoadPrefab or PathwayPrefab)
                && m_PrefabSystem != null && netTool.prefab != null
                && m_PrefabSystem.TryGetEntity(netTool.prefab, out Entity prefabEntity))
            {
                float roadSnapDistance = EntityManager.HasComponent<PlaceableNetData>(prefabEntity)
                    ? math.min(EntityManager.GetComponentData<PlaceableNetData>(prefabEntity).m_SnapDistance, 16f)
                    : 1f;
                angleArcWidth = math.max(0f, roadSnapDistance * 0.125f);
            }
            else if (allowAngleColor && hasActiveArea
                && (m_AreaToolSystem?.state is AreaToolSystem.State.Create or AreaToolSystem.State.Modify))
            {
                // Vanilla AreaToolGuideLinesJob.DrawAngles calls the same DrawAngleIndicator
                // routine as roads, with width min(snapDistance, 16) * 0.125.
                // Leave ordinary guide lines and node circles in their original colors.
                angleArcWidth = math.max(0f, math.min(areaGeometry.m_SnapDistance, 16f) * 0.125f);
            }

            if (hasActiveArea)
            {
                float controlPointScale = areaGeometry.m_Type == AreaType.Surface
                    ? Mod.Settings?.SurfaceControlPointScale ?? 1f
                    : areaGeometry.m_Type == AreaType.Lot
                        ? Mod.Settings?.ExtractorControlPointScale ?? 1f : 1f;
                bool zoom = areaGeometry.m_Type == AreaType.Surface
                    ? Mod.Settings?.SurfaceScaleWithZoom == true
                    : areaGeometry.m_Type == AreaType.Lot && Mod.Settings?.ExtractorScaleWithZoom == true;
                AreaCameraScale camera = AreaCameraScale.Read(m_CameraSystem, zoom);
                if (math.abs(controlPointScale - 1f) > 0.001f || camera.Enabled)
                {
                    m_Span?.Capture(dashedScale, areaGeometry.m_SnapDistance, controlPointScale,
                        angleArcWidth: angleArcWidth, camera: camera);
                    return;
                }
            }

            m_Span?.Capture(dashedScale, angleArcWidth: angleArcWidth);
        }

        protected override void OnDestroy()
        {
            m_Span?.Dispose();
            base.OnDestroy();
        }
    }

    public partial class DashedGuidelineWidthApplySystem : GameSystemBase
    {
        private DashedGuidelineWidthCaptureSystem? m_Capture;
        private EntityQuery m_GuidelineSettingsQuery;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Capture = World.GetOrCreateSystemManaged<DashedGuidelineWidthCaptureSystem>();
            m_GuidelineSettingsQuery = GetEntityQuery(ComponentType.ReadOnly<GuideLineSettingsData>());
        }

        protected override void OnUpdate()
        {
            OverlayCurveSpan? span = m_Capture?.Span;
            if (span?.IsActive != true)
            {
                return;
            }

            // Surface control-point circles need the native High priority color
            // match even when Dashes are at 1.0.
            if (!span.NeedsHighPriorityColor || m_GuidelineSettingsQuery.CalculateEntityCount() != 1)
            {
                span.Apply(dashedOnly: true);
                return;
            }

            GuideLineSettingsData settings = EntityManager.GetComponentData<GuideLineSettingsData>(
                m_GuidelineSettingsQuery.GetSingletonEntity());
            UnityEngine.Color high = settings.m_HighPriorityColor.linear;
            span.Apply(dashedOnly: true,
                highPriorityColor: new float4(high.r, high.g, high.b, high.a),
                hasHighPriorityColor: true);
        }
    }

    public partial class BuildingLotPreviewCaptureSystem : GameSystemBase
    {
        private OverlayCurveSpan? m_Span;
        private ToolSystem? m_ToolSystem;
        private EntityQuery m_TempQuery;
        private EntityQuery m_RenderingSettingsQuery;

        internal OverlayCurveSpan? Span => m_Span;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Span = new OverlayCurveSpan(World.GetOrCreateSystemManaged<OverlayRenderSystem>());
            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_TempQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Temp>() },
                Any = new[]
                {
                    ComponentType.ReadOnly<Game.Buildings.Building>(),
                    ComponentType.ReadOnly<Game.Buildings.Extension>(),
                    ComponentType.ReadOnly<Game.Objects.AssetStamp>(),
                    ComponentType.ReadOnly<Game.Net.Taxiway>(),
                    ComponentType.ReadOnly<Game.Objects.Tree>(),
                },
            });
            m_RenderingSettingsQuery = GetEntityQuery(ComponentType.ReadOnly<RenderingSettingsData>());
        }

        protected override void OnUpdate()
        {
            HoverColorsSettings? settings = Mod.Settings;
            bool placement = m_ToolSystem?.activeTool is ObjectToolSystem;
            bool hidePlacedLot = settings?.HoverHighlightsSuppressed == true
                && m_ToolSystem?.activeTool is DefaultToolSystem;
            if (settings == null || (!placement && !hidePlacedLot)
                || m_TempQuery.IsEmptyIgnoreFilter || m_RenderingSettingsQuery.IsEmptyIgnoreFilter)
            {
                return;
            }

            UnityEngine.Color hovered = EntityManager.GetComponentData<RenderingSettingsData>(
                m_RenderingSettingsQuery.GetSingletonEntity()).m_HoveredColor.linear;
            UnityEngine.Color outline = new UnityEngine.Color(
                settings.OutlineR, settings.OutlineG, settings.OutlineB, settings.OutlineA).linear;
            UnityEngine.Color fill = new UnityEngine.Color(
                settings.FillR, settings.FillG, settings.FillB, settings.FillA).linear;
            m_Span?.CaptureLotPreview(settings.OutlineThicknessScale,
                new float4(hovered.r, hovered.g, hovered.b, hovered.a),
                new float4(outline.r, outline.g, outline.b, outline.a),
                new float4(fill.r, fill.g, fill.b, fill.a), hidePlacedLot);
        }

        protected override void OnDestroy()
        {
            m_Span?.Dispose();
            base.OnDestroy();
        }
    }

    public partial class BuildingLotPreviewApplySystem : GameSystemBase
    {
        private BuildingLotPreviewCaptureSystem? m_Capture;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Capture = World.GetOrCreateSystemManaged<BuildingLotPreviewCaptureSystem>();
        }

        protected override void OnUpdate()
        {
            m_Capture?.Span?.ApplyLotPreview();
        }
    }
}
