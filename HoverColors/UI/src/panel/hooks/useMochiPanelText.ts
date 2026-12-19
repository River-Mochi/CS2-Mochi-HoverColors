// <copyright file="useMochiPanelText.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/hooks/useMochiPanelText.ts
// Purpose: Centralized panel text lookup so the main panel component stays focused on UI state.

import React from "react";
import { useValue } from "cs2/api";
import { LocaleKey, usePanelLocalization } from "../../localization";
import { panelTooltipsEnabled$ } from "../bindings/MochiPanelBindings";

export const useMochiPanelText = () => {
    const translatePanel = usePanelLocalization();
    const tooltipsEnabled = useValue(panelTooltipsEnabled$);

    return React.useMemo(() => {
        const l = (key: LocaleKey) => translatePanel(key);
        return {
            ariaClosePanel: l("HoverColors.UI.Aria.ClosePanel"),
            title: l("HoverColors.UI.Title"),
            sectionHighlights: l("HoverColors.UI.Section.Highlights"),
            sectionGuidelines: l("HoverColors.UI.Section.Guidelines"),
            sectionAreas: l("HoverColors.UI.Section.Areas"),
            tooltipClose: l("HoverColors.UI.Tooltip.Close"),
            tooltipCollapse: l("HoverColors.UI.Tooltip.CollapsePanel"),
            tooltipDraggable: l("HoverColors.UI.Tooltip.Draggable"),
            tooltipFillOpacity: l("HoverColors.UI.Tooltip.FillOpacity"),
            tooltipFillSwatch: l("HoverColors.UI.Tooltip.FillSwatch"),
            tooltipGuidelinesColor: l("HoverColors.UI.Tooltip.GuidelinesColor"),
            tooltipGuidelinesPreviewColor: l("HoverColors.UI.Tooltip.GuidelinesPreviewColor"),
            tooltipGuidelinesDashedColor: l("HoverColors.UI.Tooltip.GuidelinesDashedColor"),
            tooltipGuidelinesOpacity: l("HoverColors.UI.Tooltip.GuidelinesOpacity"),
            tooltipHoverToggle: l("HoverColors.UI.Tooltip.HoverToggle"),
            tooltipInfo: tooltipsEnabled
                ? l("HoverColors.UI.Tooltip.Info")
                : l("HoverColors.UI.Tooltip.InfoDisabled"),
            tooltipOutlineSwatch: l("HoverColors.UI.Tooltip.OutlineSwatch"),
            tooltipOutlineThickness: l("HoverColors.UI.Tooltip.OutlineThickness"),
            tooltipResetOutlineThickness: l("HoverColors.UI.Tooltip.ResetOutlineThickness"),
            tooltipSurfaceBorderThickness: l("HoverColors.UI.Tooltip.SurfaceBorderThickness"),
            tooltipResetSurfaceBorderThickness: l("HoverColors.UI.Tooltip.ResetSurfaceBorderThickness"),
            tooltipExtractorBorderThickness: l("HoverColors.UI.Tooltip.ExtractorBorderThickness"),
            tooltipResetExtractorBorderThickness: l("HoverColors.UI.Tooltip.ResetExtractorBorderThickness"),
            tooltipGuidelineDashedThickness: l("HoverColors.UI.Tooltip.GuidelineDashedThickness"),
            tooltipAngleArcColor: l("HoverColors.UI.Tooltip.AngleArcColor"),
            tooltipRoadEngineerPanel: l("HoverColors.UI.Tooltip.RoadEngineerPanel"),
            tooltipResetGuidelineDashedThickness: l("HoverColors.UI.Tooltip.ResetGuidelineDashedThickness"),
            labelSurfaceBorder: l("HoverColors.UI.Label.SurfaceBorder"),
            labelAreaThickness: l("HoverColors.UI.Label.AreaThickness"),
            tooltipSurfaceSettings: l("HoverColors.UI.Tooltip.SurfaceSettings"),
            tooltipExtractorSettings: l("HoverColors.UI.Tooltip.ExtractorSettings"),
            labelSurfacePoints: l("HoverColors.UI.Label.SurfacePoints"),
            labelScaleWithZoom: l("HoverColors.UI.Label.ScaleWithZoom"),
            tooltipScaleWithZoom: l("HoverColors.UI.Tooltip.ScaleWithZoom"),
            tooltipSurfacePoints: l("HoverColors.UI.Tooltip.SurfacePoints"),
            tooltipResetSurfacePoints: l("HoverColors.UI.Tooltip.ResetSurfacePoints"),
            labelExtractorBorder: l("HoverColors.UI.Label.ExtractorBorder"),
            labelDashedGuides: l("HoverColors.UI.Label.DashedGuides"),
            tooltipOwnerSwatch: l("HoverColors.UI.Tooltip.OwnerSwatch"),
            tooltipPreset1: l("HoverColors.UI.Tooltip.Preset1"),
            tooltipPreset2: l("HoverColors.UI.Tooltip.Preset2"),
            tooltipResetFill: l("HoverColors.UI.Tooltip.ResetFill"),
            tooltipResetGuidelines: l("HoverColors.UI.Tooltip.ResetGuidelines"),
            tooltipResetOutline: l("HoverColors.UI.Tooltip.ResetOutline"),
            tooltipResetPresets: l("HoverColors.UI.Tooltip.ResetPresets"),
            tooltipRestorePresetDefaults: l("HoverColors.UI.Tooltip.RestorePresetDefaults"),
            tooltipSurfaceToggle: l("HoverColors.UI.Tooltip.SurfaceToggle"),
            tooltipSpecializedIndustryToggle: l("HoverColors.UI.Tooltip.SpecializedIndustryToggle"),
            invisibleNetworkIntensity: l("HoverColors.UI.InvisibleNetworkIntensity"),
            invisibleNetworkIntensityReset: l("HoverColors.UI.InvisibleNetworkIntensityReset"),
            tooltipInvisibleNetworks: l("HoverColors.UI.Tooltip.InvisibleNetworks"),
            tooltipInvisibleNetworkIntensity: l("HoverColors.UI.Tooltip.InvisibleNetworkIntensity"),
            tooltipInvisibleNetworkBrightness: l("HoverColors.UI.Tooltip.InvisibleNetworkBrightness"),
            ariaInvisibleNetworksHidden: l("HoverColors.UI.Aria.InvisibleNetworksHidden"),
            ariaInvisibleNetworksVanilla: l("HoverColors.UI.Aria.InvisibleNetworksVanilla"),
            ariaInvisibleNetworksStronger: l("HoverColors.UI.Aria.InvisibleNetworksStronger"),
            tooltipDistrictColors: l("HoverColors.UI.Tooltip.DistrictColors"),
            tooltipDistrictsLocked: l("HoverColors.UI.Tooltip.DistrictsLocked"),
            mapBoundaryTitle: l("HoverColors.UI.MapBoundary.Title"),
            mapBoundaryTile: l("HoverColors.UI.MapBoundary.Tile"),
            mapBoundaryMap: l("HoverColors.UI.MapBoundary.Map"),
            mapBoundaryWidth: l("HoverColors.UI.MapBoundary.Width"),
            mapBoundaryDashes: l("HoverColors.UI.MapBoundary.Dashes"),
            mapBoundaryReset: l("HoverColors.UI.MapBoundary.Reset"),
            tooltipMapBoundary: l("HoverColors.UI.Tooltip.MapBoundary"),
            tooltipMapBoundaryVisibility: l("HoverColors.UI.Tooltip.MapBoundaryVisibility"),
            tooltipMapBoundaryTile: l("HoverColors.UI.Tooltip.MapBoundaryTile"),
            tooltipMapBoundaryMap: l("HoverColors.UI.Tooltip.MapBoundaryMap"),
            tooltipMapBoundaryTileVisible: l("HoverColors.UI.Tooltip.MapBoundaryTileVisible"),
            tooltipMapBoundaryMapVisible: l("HoverColors.UI.Tooltip.MapBoundaryMapVisible"),
            tooltipMapBoundaryWidth: l("HoverColors.UI.Tooltip.MapBoundaryWidth"),
            tooltipMapBoundaryDashes: l("HoverColors.UI.Tooltip.MapBoundaryDashes"),
            tooltipMapBoundaryReset: l("HoverColors.UI.Tooltip.MapBoundaryReset"),
            tooltipResetDistrictColors: l("HoverColors.UI.Tooltip.ResetDistrictColors"),
            districtRandomArea: l("HoverColors.UI.DistrictNames.RandomArea"),
            districtEditArea: l("HoverColors.UI.DistrictNames.EditArea"),
            districtMenuAllDistricts: l("HoverColors.UI.DistrictMenu.AllDistricts"),
            districtMenuResetAll: l("HoverColors.UI.DistrictMenu.ResetAll"),
        };
    }, [translatePanel, tooltipsEnabled]);
};
