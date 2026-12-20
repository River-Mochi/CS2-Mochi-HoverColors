// <copyright file="MochiPanelActionBar.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/components/MochiPanelActionBar.tsx
// Purpose: Surface boundary controls, area fill toggles, and the District color menu.

import React from "react";
import { useRepeatStep } from "../hooks/useRepeatStep";
import { bindValue, trigger, useValue } from "cs2/api";
import { Button } from "cs2/ui";
import { Color, Entity } from "cs2/bindings";
import { SideTooltip, SideTooltipProvider } from "../tooltip/SideTooltip";
import { PanelSectionToggle } from "./MochiPanelPieces";
import { useSideFlyout } from "../hooks/useSideFlyout";
import { useMochiPanelText } from "../hooks/useMochiPanelText";
import { MapBoundaryControls } from "./MapBoundaryControls";
import { DistrictLaunchRequest } from "../../entry/DistrictVisibilityLauncher";
import { DistrictNameControls } from "./DistrictNameControls";
import { CHANNEL, invisibleNetworkVisibility$, invisibleNetworkIntensity$, surfaceControlPointScale$, extractorControlPointScale$, surfaceScaleWithZoom$, extractorScaleWithZoom$, districtsLocked$ } from "../bindings/MochiPanelBindings";
import surfaceIconFallback from "../../../images/SurfaceAreaTool.svg";
import extractorIconFallback from "../../../images/LotTool-game.svg";
import districtIconFallback from "../../../images/Districts.svg";
import invisibleNetworksOffIcon from "../../../images/invisible-network-muted.svg";
import invisibleNetworksOnIcon from "../../../images/invisible-network-bright.svg";
import chevronDownIcon from "../../../images/chevron-down.svg";
import chevronUpIcon from "../../../images/chevron-up.svg";
import chevronDownBoldIcon from "../../../images/chevron-down-bold.svg";
import chevronUpBoldIcon from "../../../images/chevron-up-bold.svg";
import intensityResetIcon from "../../../images/intensity-reset.svg";
import eyeOnIcon from "../../../images/EyeOnTransparent.svg";
import eyeOffIcon from "../../../images/EyeOffRedSlash.svg";
import { usePanelLocalization } from "../../localization";
import styles from "../../MochiColorPickerPanel.module.scss";

// Prefer the installed game artwork so icons follow vanilla UI updates.
// Use the bundled 1.7 artwork if Cohtml reports an image load error.
const AreaToolIcon = ({ src, fallbackSrc, className }: {
    src: string;
    fallbackSrc: string;
    className: string;
}) => {
    const [useFallback, setUseFallback] = React.useState(false);
    return (
        <img
            src={useFallback ? fallbackSrc : src}
            className={className}
            alt=""
            onError={useFallback ? undefined : () => setUseFallback(true)}
        />
    );
};

const districtVisibilityState$ = bindValue<number>(CHANNEL, "DistrictVisibilityState", 0);
const nameVisibilityAvailable$ = bindValue<boolean>(CHANNEL, "DistrictNameVisibilityAvailable", false);

type PickerDirection = "up" | "down";
type TooltipFn = (text: string) => React.ReactNode | undefined;
type ColorFieldComponent = React.ComponentType<any>;
type PanelText = ReturnType<typeof useMochiPanelText>;

type AreaMenu = "surface" | "extractor" | "intensity";

interface AreaStepperProps {
    label: string;
    tooltip: string;
    resetTooltip: string;
    value: number;
    min: number;
    max: number;
    step: number;
    format: (value: number) => string;
    change: (value: number) => void;
    reset: () => void;
    resetValue?: number;
    tt: TooltipFn;
    focusDisabled: any;
}

const AreaStepper = ({ label, tooltip, resetTooltip, value, min, max, step, format, change, reset, resetValue = max, tt, focusDisabled }: AreaStepperProps) => {
    const atMin = value <= min;
    const atMax = value >= max;
    const atReset = value === resetValue;
    const adjust = (delta: number) => {
        const next = Math.max(min, Math.min(max, value + delta));
        if (next === value) return false;
        change(next);
        return next > min && next < max;
    };
    const { select: minusSelect, ...minusMouse } = useRepeatStep(() => adjust(-step), atMin);
    const { select: plusSelect, ...plusMouse } = useRepeatStep(() => adjust(step), atMax);
    return (
        <div className={styles.areaSettingRow}>
            <SideTooltip tooltip={tt(tooltip)} side="right">
                <span className={styles.areaSettingLabel}>{label}</span>
            </SideTooltip>
            <div className={styles.areaSettingStepper}>
                <Button variant="icon" focusKey={focusDisabled}
                    className={`${styles.areaSettingStepButton} ${atMin ? styles.areaSettingInactive : ""}`}
                    aria-label={label + " -"} aria-disabled={atMin}
                    {...minusMouse} onSelect={minusSelect}>-</Button>
                <span className={styles.areaSettingValue}>{format(value)}</span>
                <Button variant="icon" focusKey={focusDisabled}
                    className={`${styles.areaSettingStepButton} ${atMax ? styles.areaSettingInactive : ""}`}
                    aria-label={label + " +"} aria-disabled={atMax}
                    {...plusMouse} onSelect={plusSelect}>+</Button>
            </div>
            <SideTooltip tooltip={tt(resetTooltip)} side="right">
                <Button variant="icon" focusKey={focusDisabled}
                    className={`${styles.areaSettingStepButton} ${styles.areaSettingReset} ${styles.invisibleNetworkReset} ${atReset ? styles.areaSettingInactive : ""}`}
                    aria-label={resetTooltip} aria-disabled={atReset}
                    onSelect={() => { if (!atReset) reset(); }}>
                    <img src={intensityResetIcon} className={styles.invisibleNetworkResetIcon} alt="" />
                </Button>
            </SideTooltip>
        </div>
    );
};

interface MochiPanelActionBarProps {
    editorMode: boolean;
    text: PanelText;
    tt: TooltipFn;
    ColorField: ColorFieldComponent;
    focusDisabled: any;
    useDarkerPanel: boolean;
    areasExpanded: boolean;
    handleToggleAreas: () => void;
    onMapOpen: () => void;
    onMapPickerOpenChange: (open: boolean) => void;
    surfaceBorderThicknessScale: number;
    handleSurfaceBorderThicknessChange: (value: number) => void;
    handleResetSurfaceBorderThickness: () => void;
    extractorBorderThicknessScale: number;
    handleExtractorBorderThicknessChange: (value: number) => void;
    handleResetExtractorBorderThickness: () => void;

    surfaceToolAreasSuppressed: boolean;
    specializedIndustryAreasSuppressed: boolean;
    districtLaunch?: DistrictLaunchRequest;
    districtMenuOpen: boolean;
    onDistrictClose: () => void;
    districtAreasOpen: boolean;
    onToggleDistrictPreview: () => void;
    panelElementRef: React.RefObject<HTMLDivElement>;
    positionRevision: string;
    districtColor: Color;
    districtPickerDirection: PickerDirection;
    districtSwatchHovered: boolean;


    districtPickerRef: React.RefObject<HTMLDivElement>;
    districtMenuRef: React.RefObject<HTMLDivElement>;
    districtColorSwatchRef: React.RefObject<HTMLDivElement>;

    setDistrictPickerOpen: React.Dispatch<React.SetStateAction<boolean>>;
    setDistrictSwatchHovered: React.Dispatch<React.SetStateAction<boolean>>;

    updateDistrictPickerDirection: () => void;

    handleToggleSurfaceToolAreas: () => void;
    handleToggleSpecializedIndustryAreas: () => void;


    handleDistrictClickCapture: () => void;
    handleDistrictColorChange: (value: Color) => void;
    handleResetDistrict: () => void;
}

export const MochiPanelActionBar = ({
    editorMode,
    text,
    tt,
    ColorField,
    focusDisabled,
    useDarkerPanel,
    areasExpanded,
    handleToggleAreas,
    onMapOpen,
    onMapPickerOpenChange,
    surfaceBorderThicknessScale,
    handleSurfaceBorderThicknessChange,
    handleResetSurfaceBorderThickness,
    extractorBorderThicknessScale,
    handleExtractorBorderThicknessChange,
    handleResetExtractorBorderThickness,
    surfaceToolAreasSuppressed,
    specializedIndustryAreasSuppressed,
    districtLaunch,
    districtMenuOpen,
    onDistrictClose,
    districtAreasOpen,
    onToggleDistrictPreview,
    panelElementRef,
    positionRevision,
    districtColor,
    districtPickerDirection,
    districtSwatchHovered,

    districtPickerRef,
    districtMenuRef,
    districtColorSwatchRef,
    setDistrictPickerOpen,
    setDistrictSwatchHovered,

    updateDistrictPickerDirection,
    handleToggleSurfaceToolAreas,
    handleToggleSpecializedIndustryAreas,


    handleDistrictClickCapture,
    handleDistrictColorChange,
    handleResetDistrict,
}: MochiPanelActionBarProps) => {
    const surfaceScaleWithZoom = useValue(surfaceScaleWithZoom$);
    const extractorScaleWithZoom = useValue(extractorScaleWithZoom$);
    const surfaceControlPointScale = useValue(surfaceControlPointScale$);
    const surfacePointPercent = Math.max(0, Math.min(300, Math.round(surfaceControlPointScale * 100)));
    const extractorControlPointScale = useValue(extractorControlPointScale$);
    const extractorPointPercent = Math.max(0, Math.min(300, Math.round(extractorControlPointScale * 100)));
    const invisibleNetworkVisibility = useValue(invisibleNetworkVisibility$);
    const invisibleNetworkIntensity = useValue(invisibleNetworkIntensity$);
    const [openMenu, setOpenMenu] = React.useState<AreaMenu | null>(null);
    const intensityOpen = openMenu === "intensity";
    const intensityRef = React.useRef<HTMLDivElement>(null);
    const toggleMenu = (menu: AreaMenu) => setOpenMenu(current => current === menu ? null : menu);
    const actionsRef = React.useRef<HTMLDivElement>(null);
    const districtsLocked = useValue(districtsLocked$);
    const districtVisibilityState = useValue(districtVisibilityState$);
    const nameVisibilityAvailable = useValue(nameVisibilityAvailable$);
    const l = usePanelLocalization();
    const districtMenuWidthRem = 280;
    const [districtLayoutRevision, setDistrictLayoutRevision] = React.useState(0);
    const onDistrictLayoutChanged = React.useCallback(() => setDistrictLayoutRevision(value => value + 1), []);
    const onFocusDistrict = (entity: Entity) => {
        const panel = panelElementRef.current?.getBoundingClientRect();
        const menu = districtMenuRef.current?.getBoundingClientRect();
        if (!panel || !menu || window.innerWidth <= 0 || window.innerHeight <= 0) {
            trigger("camera", "focusEntity", entity);
            return;
        }

        // Leave the saved panel position alone. Find a nearby viewport point
        // outside the combined panel bounds, with room for the district label.
        const width = window.innerWidth;
        const height = window.innerHeight;
        const cx = width * 0.5;
        const cy = height * 0.5;
        const margin = Math.max(24, panel.width * 0.16);
        const left = Math.min(panel.left, menu.left) - margin;
        const right = Math.max(panel.right, menu.right) + margin;
        const top = Math.min(panel.top, menu.top) - margin;
        const bottom = Math.max(panel.bottom, menu.bottom) + margin;
        if (cx < left || cx > right || cy < top || cy > bottom) {
            // Clear any prior HC offset when neither panel covers the center.
            trigger(CHANNEL, "FocusDistrictWithOffset", entity, 0, 0);
            return;
        }
        const candidates = [
            { x: left, y: cy }, { x: right, y: cy },
            { x: cx, y: top }, { x: cx, y: bottom },
        ].filter(point => point.x >= width * 0.15 && point.x <= width * 0.85 &&
            point.y >= height * 0.15 && point.y <= height * 0.85);
        candidates.sort((a, b) =>
            Math.hypot(a.x - cx, a.y - cy) - Math.hypot(b.x - cx, b.y - cy));
        const target = candidates[0];
        if (!target) {
            trigger(CHANNEL, "FocusDistrictWithOffset", entity, 0, 0);
            return;
        }
        trigger(CHANNEL, "FocusDistrictWithOffset", entity, (target.x - cx) / width, (target.y - cy) / height);
    };
    const districtFlyout = useSideFlyout(districtMenuOpen, actionsRef, panelElementRef, districtMenuWidthRem, 380, true, districtMenuRef,
        positionRevision, districtLayoutRevision);
    React.useEffect(() => {
        // Drawing requires repeated world clicks: Surface and Extractor settings
        // remain open until explicitly closed. Only brightness dismisses outside.
        if (openMenu !== "intensity") return;
        const closeOutside = (event: MouseEvent) => {
            if (!intensityRef.current?.contains(event.target as Node)) setOpenMenu(null);
        };
        document.addEventListener("mousedown", closeOutside);
        return () => document.removeEventListener("mousedown", closeOutside);
    }, [openMenu]);
    React.useEffect(() => {
        setOpenMenu(null);
    }, [areasExpanded, districtMenuOpen]);
    React.useEffect(() => {
        if (editorMode) setOpenMenu(current => current === "intensity" ? null : current);
    }, [editorMode]);
    const invisibleNetworksVisible = invisibleNetworkVisibility !== 0;
    const invisibleNetworksBoosted = invisibleNetworkIntensity > 50;
    const invisibleNetworksLabel = !invisibleNetworksVisible
        ? text.ariaInvisibleNetworksHidden
        : invisibleNetworksBoosted ? text.ariaInvisibleNetworksStronger : text.ariaInvisibleNetworksVanilla;

    return (
        <div ref={actionsRef} className={styles.actions}>
            <PanelSectionToggle label={text.sectionAreas} expanded={areasExpanded} onToggle={handleToggleAreas} focusDisabled={focusDisabled} />
            {areasExpanded && (
                <>
            <div className={styles.areaSplitRow}>
                {(["surface", "extractor"] as const).map(menu => {
                    const surface = menu === "surface";
                    const open = openMenu === menu;
                    const scale = surface ? surfaceBorderThicknessScale : extractorBorderThicknessScale;
                    const widthTenths = Math.max(1, Math.min(30, Math.round(scale * 10)));
                    const suppressed = surface ? surfaceToolAreasSuppressed : specializedIndustryAreasSuppressed;
                    const pointPercent = surface ? surfacePointPercent : extractorPointPercent;
                    const pointsTrigger = surface ? "SetSurfaceControlPointScale" : "SetExtractorControlPointScale";
                    const scaleWithZoom = surface ? surfaceScaleWithZoom : extractorScaleWithZoom;
                    const zoomTrigger = surface ? "SetSurfaceScaleWithZoom" : "SetExtractorScaleWithZoom";
                    const customized = widthTenths !== 10 || pointPercent !== 100 || scaleWithZoom;
                    const label = surface ? text.labelSurfaceBorder : text.labelExtractorBorder;
                    const toggleTip = surface ? text.tooltipSurfaceToggle : text.tooltipSpecializedIndustryToggle;
                    const settingsTip = surface ? text.tooltipSurfaceSettings : text.tooltipExtractorSettings;
                    const thicknessTip = surface ? text.tooltipSurfaceBorderThickness : text.tooltipExtractorBorderThickness;
                    const resetThicknessTip = surface ? text.tooltipResetSurfaceBorderThickness : text.tooltipResetExtractorBorderThickness;
                    const changeWidth = surface ? handleSurfaceBorderThicknessChange : handleExtractorBorderThicknessChange;
                    const resetWidth = surface ? handleResetSurfaceBorderThickness : handleResetExtractorBorderThickness;
                    return (
                        <div key={menu} className={styles.areaSplitGroup}>
                            <div className={styles.areaSplitButtons}>
                                <SideTooltip tooltip={tt(toggleTip)} side="below">
                                    <Button
                                        className={`${styles.actionButton} ${styles.surfaceButton} ${suppressed ? styles.surfaceButtonActive : ""}`}
                                        variant="icon" focusKey={focusDisabled} aria-label={toggleTip} aria-pressed={suppressed}
                                        onSelect={surface ? handleToggleSurfaceToolAreas : handleToggleSpecializedIndustryAreas}>
                                        <AreaToolIcon src={surface ? "Media/Game/Icons/SurfaceAreaTool.svg" : "Media/Game/Icons/LotTool.svg"}
                                            fallbackSrc={surface ? surfaceIconFallback : extractorIconFallback}
                                            className={`${styles.controlIcon} ${styles.idleIcon} ${styles.areaToggleIcon}`} />
                                        {suppressed && <span className={styles.activeToggleBar} aria-hidden="true" />}
                                    </Button>
                                </SideTooltip>
                                <SideTooltip tooltip={tt(settingsTip)} side="below">
                                    <Button
                                        className={`${styles.actionButton} ${styles.invisibleNetworkArrow} ${surface ? "" : styles.areaArrowCentered} ${customized ? styles.areaSettingsActive : ""}`}
                                        variant="icon" focusKey={focusDisabled} aria-label={settingsTip} aria-expanded={open}
                                        onSelect={() => toggleMenu(menu)}>
                                        <span className={styles.invisibleNetworkArrowIcon} aria-hidden="true">
                                            <img src={open ? chevronUpIcon : chevronDownIcon} className={styles.invisibleNetworkArrowNormal} alt="" />
                                            <img src={open ? chevronUpBoldIcon : chevronDownBoldIcon} className={styles.invisibleNetworkArrowBold} alt="" />
                                        </span>
                                    </Button>
                                </SideTooltip>
                            </div>
                            {open && (
                                <div className={`${styles.areaSettingsMenu} ${styles.areaSettingsLeft}`}>
                                    <div className={styles.areaSettingsHeader}>
                                        <span className={styles.areaSettingsTitle}>{label}</span>
                                        <SideTooltip tooltip={tt(text.ariaClosePanel)} side="right">
                                            <Button variant="icon" focusKey={focusDisabled}
                                                className={`${styles.areaSettingStepButton} ${styles.areaSettingsClose}`}
                                                aria-label={text.ariaClosePanel} onSelect={() => setOpenMenu(null)}>
                                                <img src="Media/Glyphs/Close.svg" alt="" />
                                            </Button>
                                        </SideTooltip>
                                    </div>
                                    <AreaStepper label={text.labelAreaThickness} tooltip={thicknessTip} resetTooltip={resetThicknessTip}
                                        value={widthTenths} min={1} max={30} step={1} format={value => value * 10 + "%"}
                                        change={value => changeWidth(value / 10)} reset={resetWidth} resetValue={10} tt={tt} focusDisabled={focusDisabled} />
                                    <AreaStepper label={text.labelSurfacePoints} tooltip={text.tooltipSurfacePoints} resetTooltip={text.tooltipResetSurfacePoints}
                                        value={pointPercent} min={0} max={300} step={10} format={value => value + "%"}
                                        change={value => trigger(CHANNEL, pointsTrigger, value / 100)}
                                        reset={() => trigger(CHANNEL, pointsTrigger, 1)} resetValue={100} tt={tt} focusDisabled={focusDisabled} />
                                    <SideTooltip tooltip={tt(text.tooltipScaleWithZoom)} side="right">
                                        <Button variant="icon" focusKey={focusDisabled} className={styles.areaZoomToggle}
                                            aria-pressed={scaleWithZoom} onSelect={() => trigger(CHANNEL, zoomTrigger, !scaleWithZoom)}>
                                            <span className={`${styles.areaZoomCheck} ${scaleWithZoom ? styles.areaZoomChecked : ""}`} aria-hidden="true">
                                                {scaleWithZoom && <span className={styles.areaZoomTick} />}
                                            </span>
                                            <span className={styles.areaZoomLabel}>{text.labelScaleWithZoom}</span>
                                        </Button>
                                    </SideTooltip>
                                </div>
                            )}
                        </div>
                    );
                })}
                <div className={styles.areaSplitSpacer} />
                {!editorMode && (
                    <div ref={intensityRef} className={`${styles.areaSplitGroup} ${styles.areaSplitRight}`}>
                    <div className={styles.areaSplitButtons}>
                    <SideTooltip tooltip={tt(text.tooltipInvisibleNetworks)} side="below">
                        <Button
                            className={`${styles.actionButton} ${styles.surfaceButton} ${styles.invisibleNetworksButton} ${invisibleNetworksVisible ? styles.invisibleNetworksVisible : ""}`}
                            variant="icon"
                            focusKey={focusDisabled}
                            aria-label={invisibleNetworksLabel}
                            aria-pressed={invisibleNetworksVisible}
                            onSelect={() => trigger(CHANNEL, "ToggleInvisibleNetworkVisibility")}
                        >
                            <img src={invisibleNetworksVisible ? invisibleNetworksOnIcon : invisibleNetworksOffIcon} className={styles.controlIcon} alt="" />
                        </Button>
                    </SideTooltip>
                    <SideTooltip tooltip={tt(text.tooltipInvisibleNetworkBrightness)} side="below">
                        <Button className={`${styles.actionButton} ${styles.invisibleNetworkArrow} ${styles.areaArrowCentered} ${invisibleNetworksBoosted ? styles.invisibleNetworksBoosted : ""}`}
                            variant="icon" focusKey={focusDisabled}
                            aria-label={text.tooltipInvisibleNetworkBrightness} aria-expanded={intensityOpen}
                            onSelect={() => toggleMenu("intensity")}>
                            <span className={styles.invisibleNetworkArrowIcon} aria-hidden="true">
                                <img src={intensityOpen ? chevronUpIcon : chevronDownIcon} className={styles.invisibleNetworkArrowNormal} alt="" />
                                <img src={intensityOpen ? chevronUpBoldIcon : chevronDownBoldIcon} className={styles.invisibleNetworkArrowBold} alt="" />
                            </span>
                        </Button>
                    </SideTooltip>
                    </div>
                    {intensityOpen && (
                        <div className={styles.invisibleNetworkIntensityMenu}>
                            <AreaStepper label={text.invisibleNetworkIntensity}
                                tooltip={text.tooltipInvisibleNetworkIntensity}
                                resetTooltip={text.invisibleNetworkIntensityReset}
                                value={invisibleNetworkIntensity} min={50} max={100} step={25}
                                format={value => value + "%"}
                                change={value => trigger(CHANNEL, "SetInvisibleNetworkIntensity", value)}
                                reset={() => trigger(CHANNEL, "SetInvisibleNetworkIntensity", 50)}
                                resetValue={50} tt={tt} focusDisabled={focusDisabled} />
                        </div>
                    )}
                    </div>
                )}
            </div>

            <div className={styles.districtActionsRow}>
                <MapBoundaryControls
                    text={text}
                    tt={tt}
                    ColorField={ColorField}
                    focusDisabled={focusDisabled}
                    useDarkerPanel={useDarkerPanel}
                    districtMenuOpen={districtMenuOpen}
                    actionsRef={actionsRef}
                    panelElementRef={panelElementRef}
                    positionRevision={positionRevision}
                    onOpen={() => { setOpenMenu(null); onMapOpen(); }}
                    onPickerOpenChange={onMapPickerOpenChange}
                />
                <div className={styles.districtActionSpacer} />
                <div className={styles.districtActionLauncher}>
                    <SideTooltip tooltip={tt(districtsLocked ? text.tooltipDistrictsLocked : text.tooltipDistrictColors)} side="below">
                    <div ref={districtPickerRef}>
                        <Button
                            className={`${styles.actionButton} ${styles.surfaceButton} ${styles.districtPickerButton} ${districtsLocked ? styles.districtPickerButtonLocked : ""} ${districtMenuOpen ? styles.districtPickerButtonActive : ""}`}
                            variant="icon"
                            onMouseOver={updateDistrictPickerDirection}
                            onSelect={handleDistrictClickCapture}
                            focusKey={focusDisabled}
                        >

                            <AreaToolIcon src="Media/Game/Icons/Districts.svg" fallbackSrc={districtIconFallback} className={`${styles.controlIcon} ${styles.idleIcon} ${styles.districtPickerIcon}`} />
                        </Button>
                    </div>
                    </SideTooltip>
                    <SideTooltip tooltip={tt(districtsLocked ? text.tooltipDistrictsLocked : l(districtVisibilityState === 2 ? "HoverColors.UI.DistrictNames.HidePreview" : "HoverColors.UI.DistrictNames.ShowPreview"))} side="below">
                        <Button className={`${styles.actionButton} ${styles.surfaceButton} ${styles.districtSecondaryButton} ${districtsLocked || !nameVisibilityAvailable ? styles.districtPickerButtonLocked : ""} ${!districtsLocked && districtVisibilityState === 2 ? styles.districtPickerButtonActive : ""}`} variant="icon"
                            aria-label={l(districtVisibilityState === 2 ? "HoverColors.UI.DistrictNames.HidePreview" : "HoverColors.UI.DistrictNames.ShowPreview")}
                            aria-pressed={districtVisibilityState === 2} aria-disabled={districtsLocked || !nameVisibilityAvailable}
                            onSelect={() => { if (!districtsLocked && nameVisibilityAvailable) trigger(CHANNEL, "ToggleDistrictOverlay"); }} focusKey={focusDisabled}>
                            <img src={districtVisibilityState !== 0 ? eyeOnIcon : eyeOffIcon} className={styles.controlIcon} alt="" />
                            {districtVisibilityState === 1 && <span className={styles.districtEyeMixed} aria-hidden="true" />}
                        </Button>
                    </SideTooltip>
                    <SideTooltip tooltip={tt(districtsLocked ? text.tooltipDistrictsLocked : l("HoverColors.UI.DistrictNames.OpenTool"))} side="below">
                        <Button className={`${styles.actionButton} ${styles.surfaceButton} ${styles.districtSecondaryButton} ${districtsLocked ? styles.districtPickerButtonLocked : ""} ${!districtsLocked && districtAreasOpen ? styles.districtPickerButtonActive : ""}`} variant="icon"
                            aria-label={l("HoverColors.UI.DistrictNames.OpenTool")} aria-pressed={districtAreasOpen}
                            onSelect={() => { if (!districtsLocked) onToggleDistrictPreview(); }} focusKey={focusDisabled}>
                            <AreaToolIcon src="Media/Glyphs/ChangeArea.svg" fallbackSrc={districtIconFallback} className={styles.controlIcon} />
                        </Button>
                    </SideTooltip>
                </div>
            </div>

            {districtMenuOpen && (
                <div ref={districtMenuRef} className={styles.districtMenu} style={districtFlyout.style}>
                    <SideTooltipProvider anchorRef={districtMenuRef} panelRef={districtMenuRef} panelWidthRem={districtMenuWidthRem} adaptivePanelWidth preferOppositeSide>
                    <DistrictNameControls launch={districtLaunch} ColorField={ColorField} focusDisabled={focusDisabled}
                        areaColor={districtColor} onPickerOpenChange={setDistrictPickerOpen} tt={tt}
                        onClose={onDistrictClose}
                        onLayoutChanged={onDistrictLayoutChanged}
                        onFocusDistrict={onFocusDistrict}
                        onGlobalAreaChange={handleDistrictColorChange}
                        onGlobalAreaReset={handleResetDistrict} />
                    </SideTooltipProvider>
                </div>
            )}
                </>
            )}
        </div>
    );
};
