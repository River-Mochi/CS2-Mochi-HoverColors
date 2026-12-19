// <copyright file="MochiPanelBindings.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/bindings/MochiPanelBindings.ts
// Purpose: Central binding names/defaults for the compact Hover Colors panel.

import { bindValue } from "cs2/api";

export const CHANNEL = "HoverColors";

// Hold time for saving preset slots. Increase if quick taps save too often.
export const PRESET_HOLD_MS = 700;

// Hold time for District reset. Normal click still opens the picker.
export const DISTRICT_RESET_HOLD_MS = 800;

// Body class used by MochiColorPickerPanel.global.scss while compact vanilla pickers are open.
export const COMPACT_PICKER_BODY_CLASS = "mochiCompactColorPickerOpen";

// Set while ANY panel picker is open. Used to lift the vanilla balloon layer above the panel.
export const PICKER_OPEN_BODY_CLASS = "mochiColorPickerOpen";

// Live color bindings. The pre-binding fallback matches the captured vanilla defaults.
export const outlineR$ = bindValue<number>(CHANNEL, "OutlineR", 0.502);
export const outlineG$ = bindValue<number>(CHANNEL, "OutlineG", 0.869);
export const outlineB$ = bindValue<number>(CHANNEL, "OutlineB", 1);
export const outlineA$ = bindValue<number>(CHANNEL, "OutlineA", 0.855);

export const ownerR$ = bindValue<number>(CHANNEL, "OwnerR", 0.247);
export const ownerG$ = bindValue<number>(CHANNEL, "OwnerG", 0.981);
export const ownerB$ = bindValue<number>(CHANNEL, "OwnerB", 0.247);
export const ownerA$ = bindValue<number>(CHANNEL, "OwnerA", 0.702);

export const fillA$ = bindValue<number>(CHANNEL, "FillA", 0);

// Fill tint. White is neutral: the fill renders in the Outline color, as it did before the swatch.
export const fillR$ = bindValue<number>(CHANNEL, "FillR", 1);
export const fillG$ = bindValue<number>(CHANNEL, "FillG", 1);
export const fillB$ = bindValue<number>(CHANNEL, "FillB", 1);

// Multiplier on the game's captured vanilla outline width. 1 = vanilla on any build.
// Must match kModDefaultOutlineThicknessScale - this is what the slider shows for the frame
// before the real setting arrives.
export const outlineThicknessScale$ = bindValue<number>(CHANNEL, "OutlineThicknessScale", 1);
export const surfaceBorderThicknessScale$ = bindValue<number>(CHANNEL, "SurfaceBorderThicknessScale", 1);
export const surfaceControlPointScale$ = bindValue<number>(CHANNEL, "SurfaceControlPointScale", 1);
export const surfaceScaleWithZoom$ = bindValue<boolean>(CHANNEL, "SurfaceScaleWithZoom", false);
export const extractorScaleWithZoom$ = bindValue<boolean>(CHANNEL, "ExtractorScaleWithZoom", false);
export const extractorControlPointScale$ = bindValue<number>(CHANNEL, "ExtractorControlPointScale", 1);
export const extractorBorderThicknessScale$ = bindValue<number>(CHANNEL, "ExtractorBorderThicknessScale", 1);
export const guidelineDashedThicknessScale$ = bindValue<number>(CHANNEL, "GuidelineDashedThicknessScale", 0.7);
export const roadAngleTooltipsHidden$ = bindValue<boolean>(CHANNEL, "RoadAngleTooltipsHidden", false);
export const roadRailEngineerAvailable$ = bindValue<boolean>(CHANNEL, "RoadRailEngineerAvailable", false);
export const roadRailEngineerPanelVisible$ = bindValue<boolean>(CHANNEL, "RoadRailEngineerPanelVisible", false);
export const angleArcR$ = bindValue<number>(CHANNEL, "AngleArcR", 89 / 255);
export const angleArcG$ = bindValue<number>(CHANNEL, "AngleArcG", 1);
export const angleArcB$ = bindValue<number>(CHANNEL, "AngleArcB", 115 / 255);

export const districtR$ = bindValue<number>(CHANNEL, "DistrictR", 128 / 255);
export const districtG$ = bindValue<number>(CHANNEL, "DistrictG", 128 / 255);
export const districtB$ = bindValue<number>(CHANNEL, "DistrictB", 128 / 255);
export const districtA$ = bindValue<number>(CHANNEL, "DistrictA", 64 / 255);
export const districtsLocked$ = bindValue<boolean>(CHANNEL, "DistrictsLocked", false);

// Map tile and outer-map boundary colors are independent of District overlays.
export const mapBoundaryTileR$ = bindValue<number>(CHANNEL, "MapBoundaryTileR", 1);
export const mapBoundaryTileG$ = bindValue<number>(CHANNEL, "MapBoundaryTileG", 1);
export const mapBoundaryTileB$ = bindValue<number>(CHANNEL, "MapBoundaryTileB", 1);
export const mapBoundaryTileA$ = bindValue<number>(CHANNEL, "MapBoundaryTileA", 0.75);
export const mapBoundaryMapR$ = bindValue<number>(CHANNEL, "MapBoundaryMapR", 1);
export const mapBoundaryMapG$ = bindValue<number>(CHANNEL, "MapBoundaryMapG", 1);
export const mapBoundaryMapB$ = bindValue<number>(CHANNEL, "MapBoundaryMapB", 1);
export const mapBoundaryMapA$ = bindValue<number>(CHANNEL, "MapBoundaryMapA", 0.25);
export const mapBoundaryTileVisible$ = bindValue<boolean>(CHANNEL, "MapBoundaryTileVisible", true);
export const mapBoundaryMapVisible$ = bindValue<boolean>(CHANNEL, "MapBoundaryMapVisible", true);
// Game units, updated to the captured vanilla width when the city loads.
export const mapBoundaryWidth$ = bindValue<number>(CHANNEL, "MapBoundaryWidth", 20);
export const mapBoundaryDashScale$ = bindValue<number>(CHANNEL, "MapBoundaryDashScale", 1);

export const guidelineLinesColorR$ = bindValue<number>(CHANNEL, "GuidelineLinesColorR", 0.7);
export const guidelineLinesColorG$ = bindValue<number>(CHANNEL, "GuidelineLinesColorG", 0.7);
export const guidelineLinesColorB$ = bindValue<number>(CHANNEL, "GuidelineLinesColorB", 1);
export const guidelineLinesColorA$ = bindValue<number>(CHANNEL, "GuidelineLinesColorA", 0.6);

export const guidelinePreviewColorR$ = bindValue<number>(CHANNEL, "GuidelinePreviewColorR", 171 / 255);
export const guidelinePreviewColorG$ = bindValue<number>(CHANNEL, "GuidelinePreviewColorG", 245 / 255);
export const guidelinePreviewColorB$ = bindValue<number>(CHANNEL, "GuidelinePreviewColorB", 1);
export const guidelinePreviewColorA$ = bindValue<number>(CHANNEL, "GuidelinePreviewColorA", 0.4);

// Dashed alignment guide line RGB. Opacity stays on guidelineOpacity$.
export const guidelineDashedColorR$ = bindValue<number>(CHANNEL, "GuidelineDashedColorR", 1);
export const guidelineDashedColorG$ = bindValue<number>(CHANNEL, "GuidelineDashedColorG", 252 / 255);
export const guidelineDashedColorB$ = bindValue<number>(CHANNEL, "GuidelineDashedColorB", 189 / 255);

export const guidelineOpacity$ = bindValue<number>(CHANNEL, "GuidelineOpacityPercent", 70);
export const panelOpen$ = bindValue<boolean>(CHANNEL, "PanelOpen", false);
export const panelTooltipsEnabled$ = bindValue<boolean>(CHANNEL, "PanelTooltipsEnabled", true);
export const panelCollapsed$ = bindValue<boolean>(CHANNEL, "PanelCollapsed", false);
export const guidelinesExpanded$ = bindValue<boolean>(CHANNEL, "GuidelinesExpanded", true);
export const areasExpanded$ = bindValue<boolean>(CHANNEL, "AreasExpanded", true);
export const invisibleNetworkVisibility$ = bindValue<number>(CHANNEL, "InvisibleNetworkVisibility", 0);
export const invisibleNetworkIntensity$ = bindValue<number>(CHANNEL, "InvisibleNetworkIntensityPercent", 50);
export const panelPositionSet$ = bindValue<boolean>(CHANNEL, "PanelPositionSet", false);
export const panelPositionX$ = bindValue<number>(CHANNEL, "PanelPositionX", 0);
export const panelPositionY$ = bindValue<number>(CHANNEL, "PanelPositionY", 0);
export const launcherLocation$ = bindValue<number>(CHANNEL, "LauncherLocation", 0);
export const hoverHighlightsSuppressed$ = bindValue<boolean>(CHANNEL, "HoverHighlightsSuppressed", false);

// Defaults to true so a fresh load never flashes the Standard glass panel before the real
// setting arrives. Dark is also the default panel style for new installs.
export const useDarkerPanel$ = bindValue<boolean>(CHANNEL, "UseDarkerPanel", true);

// Panel background alpha, 30-100 in steps of 5. Keep in sync with kDefaultPanelOpacityPercent.
export const panelOpacityPercent$ = bindValue<number>(CHANNEL, "PanelOpacityPercent", 70);
export const surfaceToolAreasSuppressed$ = bindValue<boolean>(CHANNEL, "SurfaceToolAreasSuppressed", true);
export const specializedIndustryAreasSuppressed$ = bindValue<boolean>(CHANNEL, "SpecializedIndustryAreasSuppressed", true);
export const vanillaOutlineActive$ = bindValue<boolean>(CHANNEL, "VanillaOutlineActive", false);

// Preset stored-color bindings. Set A is shown first.
export const preset1R$ = bindValue<number>(CHANNEL, "Preset1R", 215 / 255);
export const preset1G$ = bindValue<number>(CHANNEL, "Preset1G", 226 / 255);
export const preset1B$ = bindValue<number>(CHANNEL, "Preset1B", 194 / 255);
export const preset1A$ = bindValue<number>(CHANNEL, "Preset1A", 0.67);

export const preset2R$ = bindValue<number>(CHANNEL, "Preset2R", 140 / 255);
export const preset2G$ = bindValue<number>(CHANNEL, "Preset2G", 140 / 255);
export const preset2B$ = bindValue<number>(CHANNEL, "Preset2B", 171 / 255);
export const preset2A$ = bindValue<number>(CHANNEL, "Preset2A", 0.5);

export const preset1Active$ = bindValue<boolean>(CHANNEL, "Preset1Active", false);
export const preset2Active$ = bindValue<boolean>(CHANNEL, "Preset2Active", false);
