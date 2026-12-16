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
import { trigger, useValue } from "cs2/api";
import { Button } from "cs2/ui";
import { Color } from "cs2/bindings";
import { SideTooltip, SideTooltipProvider } from "../tooltip/SideTooltip";
import { MochiSlider } from "./MochiSlider";
import { PanelSectionToggle } from "./MochiPanelPieces";
import { compactSwatchStyle, holdBarStyle } from "../helpers/MochiPanelColorUtils";
import { useSideFlyout } from "../hooks/useSideFlyout";
import { useMochiPanelText } from "../hooks/useMochiPanelText";
import { MapBoundaryControls } from "./MapBoundaryControls";
import { DistrictIconAction, DistrictNameControls, randomDistrictColor } from "./DistrictNameControls";
import { CHANNEL, invisibleNetworkVisibility$, invisibleNetworkIntensity$ } from "../bindings/MochiPanelBindings";
import surfaceIconFallback from "../../../images/SurfaceAreaTool.svg";
import extractorIconFallback from "../../../images/LotTool-game.svg";
import districtIconFallback from "../../../images/Districts.svg";
import outlineThicknessIconSrc from "../../../images/outline-thickness.svg";
import invisibleNetworksOffIcon from "../../../images/invisible-network-muted.svg";
import invisibleNetworksOnIcon from "../../../images/invisible-network-bright.svg";
import chevronDownIcon from "../../../images/chevron-down.svg";
import chevronUpIcon from "../../../images/chevron-up.svg";
import chevronDownBoldIcon from "../../../images/chevron-down-bold.svg";
import chevronUpBoldIcon from "../../../images/chevron-up-bold.svg";
import intensityResetIcon from "../../../images/intensity-reset.svg";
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

type PickerDirection = "up" | "down";
type TooltipFn = (text: string) => React.ReactNode | undefined;
type ColorFieldComponent = React.ComponentType<any>;
type PanelText = ReturnType<typeof useMochiPanelText>;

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
    districtMenuOpen: boolean;
    onDistrictClose: () => void;
    districtAreasOpen: boolean;
    panelElementRef: React.RefObject<HTMLDivElement>;
    districtColor: Color;
    districtPickerDirection: PickerDirection;
    districtSwatchHovered: boolean;
    districtHoldProgress: number;

    districtPickerRef: React.RefObject<HTMLDivElement>;
    districtMenuRef: React.RefObject<HTMLDivElement>;
    districtColorSwatchRef: React.RefObject<HTMLDivElement>;

    setDistrictPickerOpen: React.Dispatch<React.SetStateAction<boolean>>;
    setDistrictSwatchHovered: React.Dispatch<React.SetStateAction<boolean>>;

    cancelDistrictHold: () => void;
    updateDistrictPickerDirection: () => void;

    handleToggleSurfaceToolAreas: () => void;
    handleToggleSpecializedIndustryAreas: () => void;
    handleDistrictMouseDownCapture: React.MouseEventHandler;
    handleDistrictMouseUpCapture: React.MouseEventHandler;
    handleDistrictClickCapture: React.MouseEventHandler;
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
    districtMenuOpen,
    onDistrictClose,
    districtAreasOpen,
    panelElementRef,
    districtColor,
    districtPickerDirection,
    districtSwatchHovered,
    districtHoldProgress,
    districtPickerRef,
    districtMenuRef,
    districtColorSwatchRef,
    setDistrictPickerOpen,
    setDistrictSwatchHovered,
    cancelDistrictHold,
    updateDistrictPickerDirection,
    handleToggleSurfaceToolAreas,
    handleToggleSpecializedIndustryAreas,
    handleDistrictMouseDownCapture,
    handleDistrictMouseUpCapture,
    handleDistrictClickCapture,
    handleDistrictColorChange,
    handleResetDistrict,
}: MochiPanelActionBarProps) => {
    const invisibleNetworkVisibility = useValue(invisibleNetworkVisibility$);
    const invisibleNetworkIntensity = useValue(invisibleNetworkIntensity$);
    const [intensityOpen, setIntensityOpen] = React.useState(false);
    const intensityRef = React.useRef<HTMLDivElement>(null);
    const actionsRef = React.useRef<HTMLDivElement>(null);
    const districtMenuWidthRem = 254;
    const districtFlyout = useSideFlyout(districtMenuOpen, actionsRef, panelElementRef, districtMenuWidthRem, 376);
    React.useEffect(() => {
        if (!intensityOpen) return;
        const closeOutside = (event: MouseEvent) => {
            if (!intensityRef.current?.contains(event.target as Node)) setIntensityOpen(false);
        };
        document.addEventListener("mousedown", closeOutside);
        return () => document.removeEventListener("mousedown", closeOutside);
    }, [intensityOpen]);
    React.useEffect(() => {
        if (!areasExpanded || editorMode || districtMenuOpen) setIntensityOpen(false);
    }, [areasExpanded, editorMode, districtMenuOpen]);
    const invisibleNetworksVisible = invisibleNetworkVisibility !== 0;
    const invisibleNetworksBoosted = invisibleNetworkIntensity > 50;
    const invisibleNetworksLabel = !invisibleNetworksVisible
        ? text.ariaInvisibleNetworksHidden
        : invisibleNetworksBoosted ? text.ariaInvisibleNetworksStronger : text.ariaInvisibleNetworksVanilla;

    const districtShellStyle = React.useCallback(
        (color: Color, hovered: boolean) => compactSwatchStyle(color, hovered, useDarkerPanel),
        [useDarkerPanel],
    );

    return (
        <div ref={actionsRef} className={styles.actions}>
            <PanelSectionToggle label={text.sectionAreas} expanded={areasExpanded} onToggle={handleToggleAreas} focusDisabled={focusDisabled} />
            {areasExpanded && (
                <>
            <div className={styles.surfaceControlsRow}>
                <SideTooltip tooltip={tt(text.tooltipResetSurfaceBorderThickness)} side="left">
                    <Button
                        className={styles.controlIconButton}
                        variant="icon"
                        onSelect={handleResetSurfaceBorderThickness}
                        focusKey={focusDisabled}
                    >
                        <img src={outlineThicknessIconSrc} className={`${styles.controlIcon} ${styles.idleIcon}`} alt="" />
                    </Button>
                </SideTooltip>

                <SideTooltip tooltip={tt(text.tooltipSurfaceBorderThickness)} side="right">
                    <div className={styles.areaThicknessControl}>
                        <div className={styles.areaThicknessTrack}>
                            <MochiSlider
                                focusKey={focusDisabled}
                                className={styles.areaThicknessSlider}
                                value={surfaceBorderThicknessScale}
                                start={0.1}
                                end={1}
                                gamepadStep={0.1}
                                onChange={handleSurfaceBorderThicknessChange}
                            />
                            <span className={styles.areaThicknessValue}>{surfaceBorderThicknessScale.toFixed(1)}</span>
                        </div>
                        <span className={styles.areaThicknessLabel}>{text.labelSurfaceBorder}</span>
                    </div>
                </SideTooltip>

                <SideTooltip tooltip={tt(text.tooltipSurfaceToggle)} side="below">
                    <Button
                        className={`${styles.actionButton} ${styles.surfaceButton} ${surfaceToolAreasSuppressed ? styles.surfaceButtonActive : ""}`}
                        variant="icon"
                        onSelect={handleToggleSurfaceToolAreas}
                        focusKey={focusDisabled}
                        aria-label={text.tooltipSurfaceToggle}
                        aria-pressed={surfaceToolAreasSuppressed}
                    >
                        <AreaToolIcon src="Media/Game/Icons/SurfaceAreaTool.svg" fallbackSrc={surfaceIconFallback} className={`${styles.controlIcon} ${styles.idleIcon} ${styles.areaToggleIcon}`} />
                        {surfaceToolAreasSuppressed && <span className={styles.activeToggleBar} aria-hidden="true" />}
                    </Button>
                </SideTooltip>

            </div>

            <div className={styles.extractorControlsRow}>
                <SideTooltip tooltip={tt(text.tooltipResetExtractorBorderThickness)} side="left">
                    <Button
                        className={styles.controlIconButton}
                        variant="icon"
                        onSelect={handleResetExtractorBorderThickness}
                        focusKey={focusDisabled}
                    >
                        <img src={outlineThicknessIconSrc} className={`${styles.controlIcon} ${styles.idleIcon}`} alt="" />
                    </Button>
                </SideTooltip>

                <SideTooltip tooltip={tt(text.tooltipExtractorBorderThickness)} side="right">
                    <div className={styles.areaThicknessControl}>
                        <div className={styles.areaThicknessTrack}>
                            <MochiSlider
                                focusKey={focusDisabled}
                                className={styles.areaThicknessSlider}
                                value={extractorBorderThicknessScale}
                                start={0.1}
                                end={1}
                                gamepadStep={0.1}
                                onChange={handleExtractorBorderThicknessChange}
                            />
                            <span className={styles.areaThicknessValue}>{extractorBorderThicknessScale.toFixed(1)}</span>
                        </div>
                        <span className={styles.areaThicknessLabel}>{text.labelExtractorBorder}</span>
                    </div>
                </SideTooltip>

                <SideTooltip tooltip={tt(text.tooltipSpecializedIndustryToggle)} side="below">
                    <Button
                        className={`${styles.actionButton} ${styles.surfaceButton} ${specializedIndustryAreasSuppressed ? styles.surfaceButtonActive : ""}`}
                        variant="icon"
                        onSelect={handleToggleSpecializedIndustryAreas}
                        focusKey={focusDisabled}
                        aria-label={text.tooltipSpecializedIndustryToggle}
                        aria-pressed={specializedIndustryAreasSuppressed}
                    >
                        <AreaToolIcon src="Media/Game/Icons/LotTool.svg" fallbackSrc={extractorIconFallback} className={`${styles.controlIcon} ${styles.idleIcon} ${styles.areaToggleIcon}`} />
                        {specializedIndustryAreasSuppressed && <span className={styles.activeToggleBar} aria-hidden="true" />}
                    </Button>
                </SideTooltip>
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
                    onOpen={onMapOpen}
                    onPickerOpenChange={onMapPickerOpenChange}
                />
                {!editorMode && (
                    <div ref={intensityRef} className={styles.invisibleNetworkSplit}>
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
                        <Button className={`${styles.actionButton} ${styles.invisibleNetworkArrow} ${invisibleNetworksBoosted ? styles.invisibleNetworksBoosted : ""}`}
                            variant="icon" focusKey={focusDisabled}
                            aria-label={text.tooltipInvisibleNetworkBrightness} aria-expanded={intensityOpen}
                            onSelect={() => setIntensityOpen(open => !open)}>
                            <span className={styles.invisibleNetworkArrowIcon} aria-hidden="true">
                                <img src={intensityOpen ? chevronUpIcon : chevronDownIcon} className={styles.invisibleNetworkArrowNormal} alt="" />
                                <img src={intensityOpen ? chevronUpBoldIcon : chevronDownBoldIcon} className={styles.invisibleNetworkArrowBold} alt="" />
                            </span>
                        </Button>
                    </SideTooltip>
                    {intensityOpen && (
                        <div className={styles.invisibleNetworkIntensityMenu}>
                            <div className={styles.invisibleNetworkIntensityHeader}>
                                <span>{text.invisibleNetworkIntensity}</span>
                                <span>{invisibleNetworkIntensity}%</span>
                                <Button className={`${styles.actionButton} ${styles.invisibleNetworkReset}`} focusKey={focusDisabled}
                                    aria-label={text.invisibleNetworkIntensityReset}
                                    onSelect={() => trigger(CHANNEL, "SetInvisibleNetworkIntensity", 50)}>
                                    <img src={intensityResetIcon} className={styles.invisibleNetworkResetIcon} alt="" />
                                </Button>
                            </div>
                            <SideTooltip tooltip={tt(text.tooltipInvisibleNetworkIntensity)} side="below">
                                <div>
                                    <MochiSlider value={invisibleNetworkIntensity} start={50} end={100} step={25}
                                         style={{ "--thumbSize": "13rem" }}
                                        gamepadStep={25} focusKey={focusDisabled}
                                        onChange={(value: number) => trigger(CHANNEL, "SetInvisibleNetworkIntensity", Math.round(value))} />
                                </div>
                            </SideTooltip>
                        </div>
                    )}
                    </div>
                )}
                <div className={styles.districtActionSpacer} />
                <div className={styles.districtActionLauncher}>
                    <SideTooltip tooltip={tt(text.tooltipDistrictColors)} side="below">
                    <div ref={districtPickerRef}>
                        <Button
                            className={`${styles.actionButton} ${styles.surfaceButton} ${styles.districtPickerButton} ${districtMenuOpen || districtAreasOpen ? styles.districtPickerButtonActive : ""}`}
                            variant="icon"
                            onMouseOver={updateDistrictPickerDirection}
                            // Hold resets District colors; quick click opens the mini menu.
                            onMouseDown={handleDistrictMouseDownCapture}
                            onMouseUp={handleDistrictMouseUpCapture}
                            onMouseLeave={cancelDistrictHold}
                            onClick={handleDistrictClickCapture}
                            focusKey={focusDisabled}
                        >
                            {districtHoldProgress > 0 && <span className={styles.holdBar} style={holdBarStyle(districtHoldProgress)} />}
                            <AreaToolIcon src="Media/Game/Icons/Districts.svg" fallbackSrc={districtIconFallback} className={`${styles.controlIcon} ${styles.idleIcon} ${styles.districtPickerIcon}`} />
                        </Button>
                    </div>
                    </SideTooltip>
                </div>
            </div>

            {districtMenuOpen && (
                <div ref={districtMenuRef} className={styles.districtMenu} style={districtFlyout.style}>
                    <SideTooltipProvider anchorRef={districtMenuRef} panelRef={districtMenuRef} panelWidthRem={districtMenuWidthRem} preferOppositeSide>
                    <DistrictNameControls ColorField={ColorField} focusDisabled={focusDisabled}
                        areaColor={districtColor} onPickerOpenChange={setDistrictPickerOpen} tt={tt} onClose={onDistrictClose} areaControls={
                    <div className={styles.districtMenuRow}>
                        <SideTooltip tooltip={tt(text.districtEditArea)} side="right">
                        <div
                            ref={districtColorSwatchRef}
                            className={styles.districtMenuSwatch}
                            style={districtShellStyle(districtColor, districtSwatchHovered)}
                            onMouseOver={() => {
                                if (!districtSwatchHovered) {
                                    setDistrictSwatchHovered(true);
                                }
                                updateDistrictPickerDirection();
                            }}
                            onMouseMove={() => {
                                if (!districtSwatchHovered) {
                                    setDistrictSwatchHovered(true);
                                }
                            }}
                            onMouseLeave={() => setDistrictSwatchHovered(false)}
                            onMouseDown={updateDistrictPickerDirection}
                        >
                            <span
                                className={styles.districtMenuSwatchPreview}
                                style={compactSwatchStyle(districtColor, false)}
                                aria-hidden="true"
                            />

                            <ColorField
                                focusKey={focusDisabled}
                                className={styles.districtColorField}
                                value={districtColor}
                                alpha={false}
                                popupDirection={districtPickerDirection}
                                hideHint={true}
                                hexInput={true}
                                colorWheel={false}
                                onChange={(color: Color) => handleDistrictColorChange({ ...color, a: districtColor.a })}
                                onOpenPicker={() => {
                                    cancelDistrictHold();
                                    setDistrictPickerOpen(true);
                                    updateDistrictPickerDirection();
                                }}
                                onClosePicker={() => setDistrictPickerOpen(false)}
                            />
                        </div>

                        </SideTooltip>
                        <span className={styles.districtMenuName}>
                            {text.districtMenuAllDistricts}
                        </span>

                        <DistrictIconAction tt={tt} icon="random" label={text.districtRandomArea}
                            onClick={() => handleDistrictColorChange(randomDistrictColor(districtColor))} />
                        <DistrictIconAction tt={tt} icon="reset" label={text.tooltipResetDistrictColors}
                            onClick={handleResetDistrict} />
                    </div>
                    } />
                    </SideTooltipProvider>
                </div>
            )}
                </>
            )}
        </div>
    );
};
