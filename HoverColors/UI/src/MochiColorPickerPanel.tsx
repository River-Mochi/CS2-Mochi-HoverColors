// <copyright file="MochiColorPickerPanel.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/MochiColorPickerPanel.tsx
// Purpose: Compact in-city hover-color panel anchored under the selected launcher.
// Layout: title bar + color control rows + bottom action bar.

import React from "react";
import { Button, FormattedParagraphs } from "cs2/ui";
import { Color } from "cs2/bindings";
import { bindValue, trigger, useValue } from "cs2/api";
import { VanillaComponentResolver } from "./utils/vanilla/VanillaComponentResolver";
import { getLastLauncherLocation, getRecentLauncherBounds } from "./entry/launcherSelection";
import {
    CHANNEL,
    COMPACT_PICKER_BODY_CLASS,
    PICKER_OPEN_BODY_CLASS,
    districtA$,
    districtB$,
    districtG$,
    districtR$,
    fillA$,
    fillB$,
    fillG$,
    fillR$,
    hoverHighlightsSuppressed$,
    guidelineLinesColorA$,
    guidelineLinesColorB$,
    guidelineLinesColorG$,
    guidelineLinesColorR$,
    guidelineDashedColorB$,
    angleArcB$,
    guidelineDashedColorG$,
    angleArcG$,
    guidelineDashedColorR$,
    angleArcR$,
    guidelineDashedThicknessScale$,
    extractorBorderThicknessScale$,
    guidelineOpacity$,
    guidelinePreviewColorA$,
    guidelinePreviewColorB$,
    guidelinePreviewColorG$,
    guidelinePreviewColorR$,
    outlineA$,
    outlineThicknessScale$,
    outlineB$,
    outlineG$,
    outlineR$,
    ownerA$,
    ownerB$,
    ownerG$,
    ownerR$,
    panelCollapsed$,
    guidelinesExpanded$,
    areasExpanded$,
    panelPositionSet$,
    panelPositionX$,
    panelPositionY$,
    panelOpacityPercent$,
    panelTooltipsEnabled$,
    preset1A$,
    preset1Active$,
    preset1B$,
    preset1G$,
    preset1R$,
    preset2A$,
    preset2Active$,
    preset2B$,
    preset2G$,
    preset2R$,
    specializedIndustryAreasSuppressed$,
    surfaceToolAreasSuppressed$,
    surfaceBorderThicknessScale$,
    useDarkerPanel$,
    vanillaOutlineActive$,
} from "./panel/bindings/MochiPanelBindings";
import { MochiPanelActionBar } from "./panel/components/MochiPanelActionBar";
import { DistrictNameControls } from "./panel/components/DistrictNameControls";
import { useSideFlyout } from "./panel/hooks/useSideFlyout";
import { MochiPanelControlRows } from "./panel/components/MochiPanelControlRows";
import { DragGrip } from "./panel/components/MochiPanelPieces";
import { normalizeColorFieldValue } from "./panel/helpers/MochiPanelColorUtils";
import { useDistrictToolPanel } from "./panel/hooks/useDistrictToolPanel";
import { useMochiPanelText } from "./panel/hooks/useMochiPanelText";
import { DistrictLaunchRequest, listenForDistrictLaunch, takeDistrictLaunchRequest } from "./entry/DistrictVisibilityLauncher";
import { usePanelDrag } from "./panel/hooks/usePanelDrag";
import { usePresetHold } from "./panel/hooks/usePresetHold";
import { SideTooltip, SideTooltipProvider } from "./panel/tooltip/SideTooltip";
import infoIconSrc from "../images/AdvisorInfoViewWhite.svg";
// Highlights-OFF eye: mod icon so the slash can be red. ON state keeps the vanilla eye.
import eyeOffIconSrc from "../images/EyeOffRedSlash.svg";
import eyeOnIconSrc from "../images/EyeOnTransparent.svg";
import styles from "./MochiColorPickerPanel.module.scss";

const interfaceTextScale$ = bindValue<number>(CHANNEL, "InterfaceTextScale", 1);

// Snaps to the 5-step grid the Options slider produces and looks up the matching background
// class. CSS opacity is deliberately avoided: it would fade text, icons, sliders and swatches too.
// Both fallbacks are the C# kDefaultPanelOpacityPercent. They only apply for the frame before the
// real setting arrives, or if a save carries a value no class was generated for.
const panelOpacityClassFor = (value: number) => {
    const normalized = Math.round(Math.min(100, Math.max(30, Number.isFinite(value) ? value : 70)) / 5) * 5;
    return styles[`panelOpacity${normalized}`] ?? styles.panelOpacity70;
};

type MochiColorPickerPanelProps = {
    editorMode?: boolean;
};

type PanelOrigin = { left: number; top: number };

// Used when the launcher cannot be measured. The fixed corner keeps the panel visible.
const FALLBACK_ORIGIN: PanelOrigin = { left: 16, top: 64 };

// Gap between the launcher button and the top of the panel, matching the old margin-top: 6rem.
const LAUNCHER_GAP_PX = 6;

// The panel no longer lives inside the launcher, so it has to find out where the launcher is. This
// is the one measurement in the panel, and it is the well-behaved case: the button has been laid out
// since the game UI loaded, so unlike a freshly mutated tooltip its rect is settled by the time this
// runs. A 0x0 rect still means Gameface had nothing useful to report - a hidden or not-yet-laid-out
// element reads that way - so that answer is rejected rather than trusted, and the panel falls back
// to a fixed corner. Read only: nothing here mutates the DOM.
const getGamePanelOrigin = (panelWidth = 0): PanelOrigin => {
    if (typeof document === "undefined") {
        return FALLBACK_ORIGIN;
    }

    const lastLocation = getLastLauncherLocation();
    const preferredLauncher = lastLocation === null
        ? null
        : document.querySelector(`[data-hc-launcher-location='${lastLocation}']`);
    const preferredRect = preferredLauncher?.getBoundingClientRect();
    const recentBounds = lastLocation === null ? null : getRecentLauncherBounds(lastLocation);
    const clickedBounds = preferredRect != null && (preferredRect.width !== 0 || preferredRect.height !== 0)
        ? preferredRect
        : recentBounds;
    if (clickedBounds != null && lastLocation != null) {
        const left = lastLocation === 0 ? clickedBounds.left : clickedBounds.right - panelWidth;
        return { left: Math.max(0, left), top: clickedBounds.bottom + LAUNCHER_GAP_PX };
    }

    const launcher = document.querySelector("[data-hc-launcher='true']");
    if (launcher == null) {
        return FALLBACK_ORIGIN;
    }

    const rect = (launcher as HTMLElement).getBoundingClientRect();
    if (rect.width === 0 && rect.height === 0) {
        return FALLBACK_ORIGIN;
    }

    const location = Number((launcher as HTMLElement).getAttribute("data-hc-launcher-location"));
    const left = location === 0 ? rect.left : rect.right - panelWidth;
    return { left: Math.max(0, left), top: rect.bottom + LAUNCHER_GAP_PX };
};

export const MochiColorPickerPanel = ({ editorMode = false }: MochiColorPickerPanelProps) => {
    const boundOutline: Color = {
        r: useValue(outlineR$),
        g: useValue(outlineG$),
        b: useValue(outlineB$),
        a: useValue(outlineA$),
    };
    const boundOwner: Color = {
        r: useValue(ownerR$),
        g: useValue(ownerG$),
        b: useValue(ownerB$),
        a: useValue(ownerA$),
    };
    const boundDistrict: Color = {
        r: useValue(districtR$),
        g: useValue(districtG$),
        b: useValue(districtB$),
        a: useValue(districtA$),
    };
    const boundGuidelineLinesColor: Color = {
        r: useValue(guidelineLinesColorR$),
        g: useValue(guidelineLinesColorG$),
        b: useValue(guidelineLinesColorB$),
        a: useValue(guidelineLinesColorA$),
    };
    const boundGuidelinePreviewColor: Color = {
        r: useValue(guidelinePreviewColorR$),
        g: useValue(guidelinePreviewColorG$),
        b: useValue(guidelinePreviewColorB$),
        a: useValue(guidelinePreviewColorA$),
    };
    const boundFillA = useValue(fillA$);
    const boundFill: Color = {
        r: useValue(fillR$),
        g: useValue(fillG$),
        b: useValue(fillB$),
        a: boundFillA,
    };
    const boundOutlineThicknessScale = useValue(outlineThicknessScale$);
    const boundSurfaceBorderThicknessScale = useValue(surfaceBorderThicknessScale$);
    const boundExtractorBorderThicknessScale = useValue(extractorBorderThicknessScale$);
    const boundGuidelineDashedThicknessScale = useValue(guidelineDashedThicknessScale$);
    const boundGuideline = useValue(guidelineOpacity$);
    const boundGuidelineDashedColor: Color = {
        r: useValue(guidelineDashedColorR$),
        g: useValue(guidelineDashedColorG$),
        b: useValue(guidelineDashedColorB$),
        a: Math.max(0, Math.min(1, boundGuideline / 100)),
    };
    const boundAngleArcColor: Color = {
        r: useValue(angleArcR$),
        g: useValue(angleArcG$),
        b: useValue(angleArcB$),
        a: 1,
    };
    const interfaceTextScale = useValue(interfaceTextScale$);
    const useDarkerPanel = useValue(useDarkerPanel$);
    const panelOpacityPercent = useValue(panelOpacityPercent$);
    const surfaceToolAreasSuppressed = useValue(surfaceToolAreasSuppressed$);
    const specializedIndustryAreasSuppressed = useValue(specializedIndustryAreasSuppressed$);
    const vanillaOutlineActive = useValue(vanillaOutlineActive$);
    const preset1Active = useValue(preset1Active$);
    const preset2Active = useValue(preset2Active$);

    // Stored preset slots. Preview uses RGB for readability; alpha is still saved/applied by C#.
    const preset1Color: Color = { r: useValue(preset1R$), g: useValue(preset1G$), b: useValue(preset1B$), a: useValue(preset1A$) };
    const preset2Color: Color = { r: useValue(preset2R$), g: useValue(preset2G$), b: useValue(preset2B$), a: useValue(preset2A$) };

    const text = useMochiPanelText();
    const tooltipsEnabled = useValue(panelTooltipsEnabled$);
    const panelCollapsed = useValue(panelCollapsed$);
    const guidelinesExpanded = useValue(guidelinesExpanded$);
    const areasExpanded = useValue(areasExpanded$);
    const panelPositionSet = useValue(panelPositionSet$);
    const panelPositionX = useValue(panelPositionX$);
    const panelPositionY = useValue(panelPositionY$);
    const hoverHighlightsSuppressed = useValue(hoverHighlightsSuppressed$);

    // FormattedParagraphs lets vanilla Tooltip render JSON \n as real line breaks.
    const tt = React.useCallback(
        (s: string): React.ReactElement | undefined => (
            tooltipsEnabled
                ? <FormattedParagraphs>{s.split("\n")}</FormattedParagraphs>
                : undefined
        ),
        [tooltipsEnabled],
    );

    const ttAlways = React.useCallback(
        (s: string): React.ReactElement => <FormattedParagraphs>{s.split("\n")}</FormattedParagraphs>,
        [],
    );

    const [outline, setOutline] = React.useState<Color>(boundOutline);
    const [ownerColor, setOwnerColor] = React.useState<Color>(boundOwner);
    const [fillA, setFillA] = React.useState<number>(boundFillA);
    const [fillColor, setFillColor] = React.useState<Color>(boundFill);
    const [outlineThicknessScale, setOutlineThicknessScale] = React.useState<number>(boundOutlineThicknessScale);
    const [surfaceBorderThicknessScale, setSurfaceBorderThicknessScale] = React.useState<number>(boundSurfaceBorderThicknessScale);
    const [extractorBorderThicknessScale, setExtractorBorderThicknessScale] = React.useState<number>(boundExtractorBorderThicknessScale);
    const [guidelineDashedThicknessScale, setGuidelineDashedThicknessScale] = React.useState<number>(boundGuidelineDashedThicknessScale);
    const [districtColor, setDistrictColor] = React.useState<Color>(boundDistrict);
    const [guidelineLinesColor, setGuidelineLinesColor] = React.useState<Color>(boundGuidelineLinesColor);
    const [guidelinePreviewColor, setGuidelinePreviewColor] = React.useState<Color>(boundGuidelinePreviewColor);
    const [guidelineDashedColor, setGuidelineDashedColor] = React.useState<Color>(boundGuidelineDashedColor);
    const [angleArcColor, setAngleArcColor] = React.useState<Color>(boundAngleArcColor);
    const [guidelineOpacity, setGuidelineOpacity] = React.useState<number>(boundGuideline);

    const [colorPickerDirection, setColorPickerDirection] = React.useState<"up" | "down">("down");
    const [fillPickerDirection, setFillPickerDirection] = React.useState<"up" | "down">("down");
    const [ownerPickerDirection, setOwnerPickerDirection] = React.useState<"up" | "down">("down");
    const [guidelineLinesPickerDirection, setGuidelineLinesPickerDirection] = React.useState<"up" | "down">("up");
    const [guidelinePreviewPickerDirection, setGuidelinePreviewPickerDirection] = React.useState<"up" | "down">("up");
    const [guidelineDashedPickerDirection, setGuidelineDashedPickerDirection] = React.useState<"up" | "down">("up");
    const [angleArcPickerDirection, setAngleArcPickerDirection] = React.useState<"up" | "down">("up");
    const [districtPickerDirection, setDistrictPickerDirection] = React.useState<"up" | "down">("up");

    const [outlinePickerOpen, setOutlinePickerOpen] = React.useState(false);
    const [fillPickerOpen, setFillPickerOpen] = React.useState(false);
    const [ownerPickerOpen, setOwnerPickerOpen] = React.useState(false);
    const [districtPickerOpen, setDistrictPickerOpen] = React.useState(false);
    const [mapBoundaryPickerOpen, setMapBoundaryPickerOpen] = React.useState(false);
    const [districtMenuOpen, setDistrictMenuOpen] = React.useState(false);
    const [districtLaunch, setDistrictLaunch] = React.useState<DistrictLaunchRequest>();
    React.useEffect(() => {
        if (editorMode) return;
        return listenForDistrictLaunch(() => {
            const request = takeDistrictLaunchRequest();
            if (!request) return;
            setDistrictLaunch(request);
            setDistrictMenuOpen(true);
            setMapBoundaryPickerOpen(false);
        });
    }, [editorMode]);
    const [guidelineLinesPickerOpen, setGuidelineLinesPickerOpen] = React.useState(false);
    const [guidelinePreviewPickerOpen, setGuidelinePreviewPickerOpen] = React.useState(false);
    const [guidelineDashedPickerOpen, setGuidelineDashedPickerOpen] = React.useState(false);
    const [angleArcPickerOpen, setAngleArcPickerOpen] = React.useState(false);

    // ColorField can swallow hover events; React hover state keeps the visible rings reliable in COHTML.
    const [swatchHovered, setSwatchHovered] = React.useState(false);
    const [fillSwatchHovered, setFillSwatchHovered] = React.useState(false);
    const [ownerSwatchHovered, setOwnerSwatchHovered] = React.useState(false);
    const [guidelineLinesHovered, setGuidelineLinesHovered] = React.useState(false);
    const [guidelinePreviewHovered, setGuidelinePreviewHovered] = React.useState(false);
    const [guidelineDashedHovered, setGuidelineDashedHovered] = React.useState(false);
    const [angleArcHovered, setAngleArcHovered] = React.useState(false);
    const [districtSwatchHovered, setDistrictSwatchHovered] = React.useState(false);
    const [preset1Hovered, setPreset1Hovered] = React.useState(false);
    const [preset2Hovered, setPreset2Hovered] = React.useState(false);

    const panelAnchorRef = React.useRef<HTMLDivElement>(null);
    const outlineSwatchRef = React.useRef<HTMLDivElement>(null);
    const fillSwatchRef = React.useRef<HTMLDivElement>(null);
    const ownerSwatchRef = React.useRef<HTMLDivElement>(null);
    const guidelineLinesPickerRef = React.useRef<HTMLDivElement>(null);
    const guidelinePreviewPickerRef = React.useRef<HTMLDivElement>(null);
    const guidelineDashedPickerRef = React.useRef<HTMLDivElement>(null);
    const angleArcPickerRef = React.useRef<HTMLDivElement>(null);
    const districtPickerRef = React.useRef<HTMLDivElement>(null);
    const districtMenuRef = React.useRef<HTMLDivElement>(null);
    const panelContentRef = React.useRef<HTMLDivElement>(null);
    const [districtLayoutRevision, setDistrictLayoutRevision] = React.useState(0);
    const onDistrictLayoutChanged = React.useCallback(() => setDistrictLayoutRevision(value => value + 1), []);
    const districtColorSwatchRef = React.useRef<HTMLDivElement>(null);

    const [gamePanelOrigin, setGamePanelOrigin] = React.useState<PanelOrigin>(getGamePanelOrigin);
    const savedPanelPosition = panelPositionSet ? { left: panelPositionX, top: panelPositionY } : null;
    const savePanelPosition = React.useCallback((left: number, top: number) => {
        trigger(CHANNEL, "SetPanelPosition", `${Math.round(left)},${Math.round(top)}`);
    }, []);
    const {
        holdSlot,
        holdProgress,
        cancelHold,
        handlePresetMouseDown,
        handlePresetMouseUp,
    } = usePresetHold();
    const {
        panelOffset,
        panelDragging,
        panelElementRef,
        handlePanelDragStart,
    } = usePanelDrag(editorMode ? "editor" : "game", gamePanelOrigin, editorMode ? null : savedPanelPosition, savePanelPosition, `${interfaceTextScale}:${panelCollapsed}:${guidelinesExpanded}:${areasExpanded}`);

    // Anchor to the stationary panel content, not the moving Areas action bar.
    const districtFlyout = useSideFlyout(!panelCollapsed && areasExpanded && districtMenuOpen,
        panelContentRef, panelElementRef, 280, 380, true, districtMenuRef,
        `${gamePanelOrigin.left + panelOffset.x}:${gamePanelOrigin.top + panelOffset.y}:${panelDragging}:${interfaceTextScale}:${panelCollapsed}:${guidelinesExpanded}:${areasExpanded}`,
        districtLayoutRevision);

    // Re-measured on open rather than once at module load, so the origin is right even when the
    // launcher has shifted, the selected host changed, or the UI rescaled.
    React.useLayoutEffect(() => {
        if (!editorMode) {
            setGamePanelOrigin(getGamePanelOrigin(panelElementRef.current?.getBoundingClientRect().width ?? 0));
        }
    }, [editorMode]);
    const { areasToolOpen, openAreasToolPanel, closeAreasToolPanel } = useDistrictToolPanel(editorMode);

    // Keep local controls synced when C# settings change through presets, reset buttons, or game reload.
    React.useEffect(() => { setOutline(boundOutline); }, [boundOutline.r, boundOutline.g, boundOutline.b, boundOutline.a]);
    React.useEffect(() => { setOwnerColor(boundOwner); }, [boundOwner.r, boundOwner.g, boundOwner.b, boundOwner.a]);
    React.useEffect(() => { setFillA(boundFillA); }, [boundFillA]);
    React.useEffect(() => { setFillColor(boundFill); }, [boundFill.r, boundFill.g, boundFill.b, boundFill.a]);
    React.useEffect(() => { setOutlineThicknessScale(boundOutlineThicknessScale); }, [boundOutlineThicknessScale]);
    React.useEffect(() => { setSurfaceBorderThicknessScale(boundSurfaceBorderThicknessScale); }, [boundSurfaceBorderThicknessScale]);
    React.useEffect(() => { setExtractorBorderThicknessScale(boundExtractorBorderThicknessScale); }, [boundExtractorBorderThicknessScale]);
    React.useEffect(() => { setGuidelineDashedThicknessScale(boundGuidelineDashedThicknessScale); }, [boundGuidelineDashedThicknessScale]);
    React.useEffect(() => { setDistrictColor(boundDistrict); }, [boundDistrict.r, boundDistrict.g, boundDistrict.b, boundDistrict.a]);
    React.useEffect(() => { setGuidelineLinesColor(boundGuidelineLinesColor); }, [boundGuidelineLinesColor.r, boundGuidelineLinesColor.g, boundGuidelineLinesColor.b, boundGuidelineLinesColor.a]);
    React.useEffect(() => { setGuidelinePreviewColor(boundGuidelinePreviewColor); }, [boundGuidelinePreviewColor.r, boundGuidelinePreviewColor.g, boundGuidelinePreviewColor.b, boundGuidelinePreviewColor.a]);
    React.useEffect(() => { setGuidelineDashedColor(boundGuidelineDashedColor); }, [boundGuidelineDashedColor.r, boundGuidelineDashedColor.g, boundGuidelineDashedColor.b, boundGuidelineDashedColor.a]);
    React.useEffect(() => { setAngleArcColor(boundAngleArcColor); }, [boundAngleArcColor.r, boundAngleArcColor.g, boundAngleArcColor.b, boundAngleArcColor.a]);
    React.useEffect(() => { setGuidelineOpacity(boundGuideline); }, [boundGuideline]);

    // The vanilla picker popup rides the game's anchored-balloon layer, whose z-index is
    // var(--tooltipIndex) = 20 by default. The panel carries no z-index of its own any more, but it
    // is mounted at a UI root and so paints after the balloon on document order alone. Raising
    // --tooltipIndex to the value the game itself uses behind a modal backdrop puts the popup back
    // above the panel, in the city and in the Editor alike.
    React.useEffect(() => {
        if (typeof document === "undefined") {
            return;
        }

        const anyPickerOpen = outlinePickerOpen
            || fillPickerOpen
            || ownerPickerOpen
            || districtPickerOpen
            || mapBoundaryPickerOpen
            || guidelineLinesPickerOpen
            || guidelinePreviewPickerOpen
            || guidelineDashedPickerOpen
            || angleArcPickerOpen;

        document.body.classList.toggle(PICKER_OPEN_BODY_CLASS, anyPickerOpen);

        return () => document.body.classList.remove(PICKER_OPEN_BODY_CLASS);
    }, [
        districtPickerOpen,
        mapBoundaryPickerOpen,
        fillPickerOpen,
        guidelineDashedPickerOpen,
        angleArcPickerOpen,
        guidelineLinesPickerOpen,
        guidelinePreviewPickerOpen,
        outlinePickerOpen,
        ownerPickerOpen,
    ]);

    React.useEffect(() => {
        if (typeof document === "undefined") {
            return;
        }

        // Fill is a compact (colorWheel=false) picker too, so it needs the hex spacing fix.
        const compactPickerOpen = fillPickerOpen || ownerPickerOpen || districtPickerOpen || mapBoundaryPickerOpen || guidelineLinesPickerOpen || guidelinePreviewPickerOpen || guidelineDashedPickerOpen || angleArcPickerOpen;
        document.body.classList.toggle(COMPACT_PICKER_BODY_CLASS, compactPickerOpen);

        // The Outline picker is full-size, but it still has to close on an outside click.
        if (!compactPickerOpen && !outlinePickerOpen) {
            return () => document.body.classList.remove(COMPACT_PICKER_BODY_CLASS);
        }

        const onMouseDown = (event: MouseEvent) => {
            const target = event.target as Element | null;
            if (target == null) {
                return;
            }

            // Vanilla ColorField closes on outside clicks but does not always call onClosePicker.
            if (
                districtMenuRef.current?.contains(target)
                || districtPickerRef.current?.contains(target)
                || districtColorSwatchRef.current?.contains(target)
                || ownerSwatchRef.current?.contains(target)
                || guidelineLinesPickerRef.current?.contains(target)
                || guidelinePreviewPickerRef.current?.contains(target)
                || guidelineDashedPickerRef.current?.contains(target)
                || angleArcPickerRef.current?.contains(target)
                || target.closest(".color-picker-container_Sj5")
            ) {
                return;
            }

            setOutlinePickerOpen(false);
            setFillPickerOpen(false);
            setDistrictPickerOpen(false);
            setOwnerPickerOpen(false);
            setGuidelineLinesPickerOpen(false);
            setGuidelinePreviewPickerOpen(false);
            setGuidelineDashedPickerOpen(false);
            setAngleArcPickerOpen(false);
        };

        document.addEventListener("mousedown", onMouseDown);
        return () => {
            document.removeEventListener("mousedown", onMouseDown);
            document.body.classList.remove(COMPACT_PICKER_BODY_CLASS);
        };
    }, [districtPickerOpen, mapBoundaryPickerOpen, fillPickerOpen, guidelineDashedPickerOpen, angleArcPickerOpen, guidelineLinesPickerOpen, guidelinePreviewPickerOpen, outlinePickerOpen, ownerPickerOpen]);

    const handleResetDistrict = React.useCallback(() => {
        trigger(CHANNEL, "ResetDistrictToVanilla");
        setDistrictPickerOpen(false);
    }, []);

    // A real editing panel: world clicks and changes to the active vanilla tool
    // must not dismiss it. Explicit close only; the vanilla tool is independent.
    const handleCloseDistrictMenu = React.useCallback(() => {
        setDistrictMenuOpen(false);
        setDistrictLaunch(undefined);
        setDistrictPickerOpen(false);
    }, []);

    const handleOpenDistrictMenu = React.useCallback(() => {
        if (districtMenuOpen) {
            handleCloseDistrictMenu();
        } else {
            setDistrictMenuOpen(true);
        }
    }, [districtMenuOpen, handleCloseDistrictMenu]);


    const handleOutlineChange = (value: Color) => {
        setOutline(value);
        trigger(CHANNEL, "SetOutlineColor", value.r, value.g, value.b, value.a);
    };

    const handleOwnerColorChange = (value: Color) => {
        const syncedValue = normalizeColorFieldValue(value);
        setOwnerColor(syncedValue);
        trigger(CHANNEL, "SetOwnerColor", syncedValue.r, syncedValue.g, syncedValue.b, syncedValue.a);
    };

    const handleFillAChange = (v: number) => {
        const value = Math.max(0, Math.min(1, v));
        setFillA(value);
        setFillColor(prev => ({ ...prev, a: value }));
        trigger(CHANNEL, "SetFillAlpha", value);
    };

    // Slider steps in 0.1; rounding here keeps the readout off floating-point drift.
    const handleOutlineThicknessChange = (v: number) => {
        const value = Math.round(Math.max(0, Math.min(2, v)) * 10) / 10;
        setOutlineThicknessScale(value);
        trigger(CHANNEL, "SetOutlineThickness", value);
    };

    const handleSurfaceBorderThicknessChange = (v: number) => {
        const value = Math.round(Math.max(0.1, Math.min(3, v)) * 10) / 10;
        setSurfaceBorderThicknessScale(value);
        trigger(CHANNEL, "SetSurfaceBorderThickness", value);
    };

    const handleExtractorBorderThicknessChange = (v: number) => {
        const value = Math.round(Math.max(0.1, Math.min(3, v)) * 10) / 10;
        setExtractorBorderThicknessScale(value);
        trigger(CHANNEL, "SetExtractorBorderThickness", value);
    };

    const handleGuidelineDashedThicknessChange = (v: number) => {
        const value = Math.round(Math.max(0.1, Math.min(1, v)) * 10) / 10;
        setGuidelineDashedThicknessScale(value);
        trigger(CHANNEL, "SetGuidelineDashedThickness", value);
    };

    // Swatch owns tint + opacity; the slider is the same alpha shown a second way.
    const handleFillColorChange = (value: Color) => {
        const syncedValue = normalizeColorFieldValue(value);
        const alpha = Math.max(0, Math.min(1, typeof syncedValue.a === "number" ? syncedValue.a : 1));
        const fillValue = { ...syncedValue, a: alpha };
        setFillColor(fillValue);
        setFillA(alpha);
        trigger(CHANNEL, "SetFillColor", fillValue.r, fillValue.g, fillValue.b, alpha);
    };

    const handleDistrictColorChange = (value: Color) => {
        setDistrictColor(value);
        trigger(CHANNEL, "SetDistrictColor", value.r, value.g, value.b, value.a);
    };

    const handleGuidelineLinesColorChange = (value: Color) => {
        const syncedValue = normalizeColorFieldValue(value);
        setGuidelineLinesColor(syncedValue);
        trigger(CHANNEL, "SetGuidelineLinesColor", syncedValue.r, syncedValue.g, syncedValue.b, syncedValue.a);
    };

    const handleGuidelinePreviewColorChange = (value: Color) => {
        const syncedValue = normalizeColorFieldValue(value);
        setGuidelinePreviewColor(syncedValue);
        trigger(CHANNEL, "SetGuidelinePreviewColor", syncedValue.r, syncedValue.g, syncedValue.b, syncedValue.a);
    };

    const handleAngleArcColorChange = (value: Color) => {
        const color = { ...value, a: 1 };
        setAngleArcColor(color);
        trigger(CHANNEL, "SetAngleArcColor", color.r, color.g, color.b);
    };

    const handleGuidelineDashedColorChange = (value: Color) => {
        const syncedValue = normalizeColorFieldValue(value);
        const alpha = typeof syncedValue.a === "number" ? syncedValue.a : 1;
        const percent = Math.max(0, Math.min(100, Math.round((alpha * 100) / 5) * 5));
        const dashedValue = { ...syncedValue, a: percent / 100 };
        setGuidelineDashedColor(dashedValue);
        setGuidelineOpacity(percent);
        trigger(CHANNEL, "SetGuidelineDashedColor", dashedValue.r, dashedValue.g, dashedValue.b, dashedValue.a);
    };

    const handleGuidelineChange = (v: number) => {
        const value = Math.max(0, Math.min(100, Math.round(v / 5) * 5));
        setGuidelineOpacity(value);
        setGuidelineDashedColor(prev => ({ ...prev, a: value / 100 }));
        trigger(CHANNEL, "SetGuidelineOpacity", value);
    };

    const handleClosePanel = () => trigger(CHANNEL, "SetPanelOpen", false);
    const handleToggleHighlights = () => trigger(CHANNEL, "ToggleHighlights");
    const handleToggleCollapse = () => {
        if (!panelCollapsed && districtMenuOpen) handleCloseDistrictMenu();
        trigger(CHANNEL, "SetPanelCollapsed", !panelCollapsed);
    };
    const handleResetOutline = () => trigger(CHANNEL, "ResetOutlineToVanilla");
    const handleResetFill = () => trigger(CHANNEL, "ResetFillToVanilla");
    const handleResetOutlineThickness = () => trigger(CHANNEL, "ResetOutlineThickness");
    const handleResetSurfaceBorderThickness = () => trigger(CHANNEL, "ResetSurfaceBorderThickness");
    const handleResetExtractorBorderThickness = () => trigger(CHANNEL, "ResetExtractorBorderThickness");
    const handleResetGuidelineDashedThickness = () => trigger(CHANNEL, "ResetGuidelineDashedThickness");
    const handleResetGuidelines = () => trigger(CHANNEL, "ResetGuidelines");
    const handleToggleSurfaceToolAreas = () => trigger(CHANNEL, "ToggleSurfaceToolAreas");
    const handleToggleSpecializedIndustryAreas = () => trigger(CHANNEL, "ToggleSpecializedIndustryAreas");
    const handleTogglePresetDefaults = () => trigger(CHANNEL, "TogglePresetDefaults");
    const handleRestorePresetDefaults = () => trigger(CHANNEL, "RestorePresetDefaults");
    const handleInfoButtonClick = () => {
        if (!tooltipsEnabled) {
            trigger(CHANNEL, "SetPanelTooltipsEnabled", true);
        }
    };

    const updatePickerDirection = React.useCallback((element: HTMLElement | null, setDirection: React.Dispatch<React.SetStateAction<"up" | "down">>) => {
        if (element == null) {
            return;
        }

        const rect = element.getBoundingClientRect();
        setDirection(rect.top + rect.height / 2 < window.innerHeight / 2 ? "down" : "up");
    }, []);

    const updateColorPickerDirection = React.useCallback(() => updatePickerDirection(outlineSwatchRef.current, setColorPickerDirection), [updatePickerDirection]);
    const updateFillPickerDirection = React.useCallback(() => updatePickerDirection(fillSwatchRef.current, setFillPickerDirection), [updatePickerDirection]);
    const updateOwnerPickerDirection = React.useCallback(() => updatePickerDirection(ownerSwatchRef.current, setOwnerPickerDirection), [updatePickerDirection]);
    const updateDistrictPickerDirection = React.useCallback(() => updatePickerDirection(districtColorSwatchRef.current ?? districtPickerRef.current, setDistrictPickerDirection), [updatePickerDirection]);
    const updateGuidelineLinesPickerDirection = React.useCallback(() => updatePickerDirection(guidelineLinesPickerRef.current, setGuidelineLinesPickerDirection), [updatePickerDirection]);
    const updateGuidelinePreviewPickerDirection = React.useCallback(() => updatePickerDirection(guidelinePreviewPickerRef.current, setGuidelinePreviewPickerDirection), [updatePickerDirection]);
    const updateGuidelineDashedPickerDirection = React.useCallback(() => updatePickerDirection(guidelineDashedPickerRef.current, setGuidelineDashedPickerDirection), [updatePickerDirection]);
    const updateAngleArcPickerDirection = React.useCallback(() => updatePickerDirection(angleArcPickerRef.current, setAngleArcPickerDirection), [updatePickerDirection]);

    const resolver = VanillaComponentResolver.instance;
    const ColorField = resolver.ColorField;
    const focusDisabled = resolver.FOCUS_DISABLED;
    const numberFieldClass = resolver.mouseToolOptionsTheme["number-field"];
    const roundHighlightButtonTheme = resolver.roundHighlightButtonTheme;
    const panelBaseTheme = resolver.panelBaseTheme;
    const panelTheme = resolver.panelTheme;
    const infoviewMenuTheme = resolver.infoviewMenuTheme;
    const eyeButtonClass = `${roundHighlightButtonTheme["button"] ?? ""} ${styles.eyeButton}`;
    const collapseButtonClass = `${roundHighlightButtonTheme["button"] ?? ""} ${styles.collapseButton}`;
    const closeButtonClass = `${roundHighlightButtonTheme["button"] ?? ""} ${styles.closeButton}`;
    // Standard strips the vanilla fill so Hover Colors is the only painter. Dark keeps it: the
    // vanilla surface is the whole reason to pick that style, so the HC opacity class is left off
    // too and the panel follows the game's Interface Opacity instead.
    const panelFrameClass = `${panelBaseTheme.panel ?? "panel_YqS"} ${infoviewMenuTheme.menu ?? "menu_O_M"} ${styles.panelFrame} ${useDarkerPanel ? "" : styles.panelFrameCustom}`;
    const panelSurfaceClass = useDarkerPanel ? styles.panelDarker : styles.panelStandard;
    const panelOpacityClass = useDarkerPanel ? "" : panelOpacityClassFor(panelOpacityPercent);
    const panelContentClass = `${panelTheme.content ?? "content_XD5 content_AD7 child-opacity-transition_nkS"} ${infoviewMenuTheme.content ?? "content_Hzl"} ${styles.panelContent} ${panelSurfaceClass} ${panelOpacityClass}`;

    return (
        <div
            ref={panelAnchorRef}
            className={`${styles.panelAnchor} ${editorMode ? styles.panelAnchorEditor : styles.panelAnchorGame}`}
            style={{
                left: editorMode ? undefined : `${gamePanelOrigin.left}px`,
                top: editorMode ? undefined : `${gamePanelOrigin.top}px`,
                transform: `translate(${panelOffset.x}px, ${panelOffset.y}px)`,
            }}
        >
            <SideTooltipProvider anchorRef={panelAnchorRef} panelRef={panelElementRef} panelWidthRem={246 * interfaceTextScale} disabled={panelDragging}>
            <div ref={panelElementRef} className={panelFrameClass}>
                <div ref={panelContentRef} className={panelContentClass} style={{ "--hc-panel-width": `${246 * interfaceTextScale}rem`, "--hc-value-width": `${40 * interfaceTextScale}rem`, "--hc-stepper-width": `${76 + 38 * (interfaceTextScale - 1)}rem`, "--hc-step-value-width": `${38 * interfaceTextScale}rem`, "--hc-input-height": `${24 * interfaceTextScale}rem`, "--hc-rename-input-height": `${34 * interfaceTextScale}rem`, "--hc-rename-font-size": `${20 * interfaceTextScale}rem`, "--hc-rename-line-height": `${32 * interfaceTextScale}rem`, "--hc-district-width": `${280 * interfaceTextScale}rem`, "--hc-map-width": `${195 * interfaceTextScale}rem` } as React.CSSProperties}>
                    <div className={styles.titleBar}>
                        <SideTooltip tooltip={ttAlways(text.tooltipInfo)} side="above">
                            <Button
                                className={`${styles.infoButton} ${!tooltipsEnabled ? styles.infoButtonTooltipsOff : ""}`}
                                variant="icon"
                                onSelect={handleInfoButtonClick}
                                focusKey={focusDisabled}
                                aria-pressed={!tooltipsEnabled}
                            >
                                <img src={infoIconSrc} className={`${styles.infoIcon} ${styles.idleIcon}`} alt="" />
                            </Button>
                        </SideTooltip>

                        <SideTooltip tooltip={tt(text.tooltipDraggable)} side="above" align="center">
                            <div
                                className={`${styles.titleDragHandle} ${panelDragging ? styles.titleDragHandleActive : ""}`}
                                onMouseDown={handlePanelDragStart}
                            >
                                <span className={styles.titleText}>{text.title}</span>
                            </div>
                        </SideTooltip>

                        <SideTooltip tooltip={tt(text.tooltipHoverToggle)} side="right">
                            <Button
                                className={eyeButtonClass}
                                variant="icon"
                                onSelect={handleToggleHighlights}
                                focusKey={focusDisabled}
                                aria-pressed={hoverHighlightsSuppressed}
                            >
                                <img
                                    src={hoverHighlightsSuppressed
                                        ? eyeOffIconSrc
                                        : eyeOnIconSrc}
                                    className={`${styles.eyeIcon} ${hoverHighlightsSuppressed ? styles.eyeIconOff : ""}`}
                                    alt=""
                                />
                            </Button>
                        </SideTooltip>

                        <SideTooltip tooltip={tt(text.tooltipCollapse)} side="right">
                            <Button
                                className={collapseButtonClass}
                                variant="icon"
                                onSelect={handleToggleCollapse}
                                focusKey={focusDisabled}
                                aria-pressed={panelCollapsed}
                            >
                                <img
                                    src={panelCollapsed ? "Media/Glyphs/ThickStrokeArrowRight.svg" : "Media/Glyphs/ThickStrokeArrowDown.svg"}
                                    className={styles.collapseIcon}
                                    alt=""
                                />
                            </Button>
                        </SideTooltip>

                        <SideTooltip tooltip={tt(text.tooltipClose)} side="right">
                            <Button
                                className={closeButtonClass}
                                variant="icon"
                                onSelect={handleClosePanel}
                                focusKey={focusDisabled}
                                aria-label={text.ariaClosePanel}
                            >
                                <img src="Media/Glyphs/Close.svg" className={styles.closeIcon} alt="" />
                            </Button>
                        </SideTooltip>
                    </div>

                    <MochiPanelControlRows
                        text={text}
                        tt={tt}
                        ColorField={ColorField}
                        focusDisabled={focusDisabled}
                        numberFieldClass={numberFieldClass}
                        useDarkerPanel={useDarkerPanel}
                        collapsed={panelCollapsed}
                        guidelinesExpanded={guidelinesExpanded}
                        handleToggleGuidelines={() => {
                            trigger(CHANNEL, "SetGuidelinesExpanded", !guidelinesExpanded);
                            setGuidelineLinesPickerOpen(false);
                            setGuidelinePreviewPickerOpen(false);
                            setGuidelineDashedPickerOpen(false);
                            setAngleArcPickerOpen(false);
                        }}
                        outline={outline}
                        ownerColor={ownerColor}
                        fillA={fillA}
                        fillColor={fillColor}
                        outlineThicknessScale={outlineThicknessScale}
                        guidelineDashedThicknessScale={guidelineDashedThicknessScale}
                        guidelineLinesColor={guidelineLinesColor}
                        guidelinePreviewColor={guidelinePreviewColor}
                        guidelineDashedColor={guidelineDashedColor}
                        angleArcColor={angleArcColor}
                        guidelineOpacity={guidelineOpacity}
                        preset1Color={preset1Color}
                        preset2Color={preset2Color}
                        colorPickerDirection={colorPickerDirection}
                        fillPickerDirection={fillPickerDirection}
                        ownerPickerDirection={ownerPickerDirection}
                        guidelineLinesPickerDirection={guidelineLinesPickerDirection}
                        guidelinePreviewPickerDirection={guidelinePreviewPickerDirection}
                        guidelineDashedPickerDirection={guidelineDashedPickerDirection}
                        angleArcPickerDirection={angleArcPickerDirection}
                        vanillaOutlineActive={vanillaOutlineActive}
                        preset1Active={preset1Active}
                        preset2Active={preset2Active}
                        swatchHovered={swatchHovered}                  
                        fillSwatchHovered={fillSwatchHovered}
                        ownerSwatchHovered={ownerSwatchHovered}
                        guidelineLinesHovered={guidelineLinesHovered}
                        guidelinePreviewHovered={guidelinePreviewHovered}
                        guidelineDashedHovered={guidelineDashedHovered}
                        angleArcHovered={angleArcHovered}
                        preset1Hovered={preset1Hovered}
                        preset2Hovered={preset2Hovered}
                        setSwatchHovered={setSwatchHovered}
                        setFillSwatchHovered={setFillSwatchHovered}
                        setOwnerSwatchHovered={setOwnerSwatchHovered}
                        setGuidelineLinesHovered={setGuidelineLinesHovered}
                        setGuidelinePreviewHovered={setGuidelinePreviewHovered}
                        setGuidelineDashedHovered={setGuidelineDashedHovered}
                        setAngleArcHovered={setAngleArcHovered}
                        setPreset1Hovered={setPreset1Hovered}
                        setPreset2Hovered={setPreset2Hovered}
                        setOutlinePickerOpen={setOutlinePickerOpen}
                        setFillPickerOpen={setFillPickerOpen}
                        setOwnerPickerOpen={setOwnerPickerOpen}
                        setGuidelineLinesPickerOpen={setGuidelineLinesPickerOpen}
                        setGuidelinePreviewPickerOpen={setGuidelinePreviewPickerOpen}
                        setGuidelineDashedPickerOpen={setGuidelineDashedPickerOpen}
                        setAngleArcPickerOpen={setAngleArcPickerOpen}
                        holdSlot={holdSlot}
                        holdProgress={holdProgress}
                        cancelHold={cancelHold}
                        handlePresetMouseDown={handlePresetMouseDown}
                        handlePresetMouseUp={handlePresetMouseUp}
                        outlineSwatchRef={outlineSwatchRef}
                        fillSwatchRef={fillSwatchRef}
                        ownerSwatchRef={ownerSwatchRef}
                        guidelineLinesPickerRef={guidelineLinesPickerRef}
                        guidelinePreviewPickerRef={guidelinePreviewPickerRef}
                        guidelineDashedPickerRef={guidelineDashedPickerRef}
                        angleArcPickerRef={angleArcPickerRef}
                        handleOutlineChange={handleOutlineChange}
                        handleOwnerColorChange={handleOwnerColorChange}
                        handleFillAChange={handleFillAChange}
                        handleFillColorChange={handleFillColorChange}
                        handleOutlineThicknessChange={handleOutlineThicknessChange}
                        handleResetOutlineThickness={handleResetOutlineThickness}
                        handleGuidelineDashedThicknessChange={handleGuidelineDashedThicknessChange}
                        handleResetGuidelineDashedThickness={handleResetGuidelineDashedThickness}
                        handleGuidelineLinesColorChange={handleGuidelineLinesColorChange}
                        handleGuidelinePreviewColorChange={handleGuidelinePreviewColorChange}
                        handleGuidelineDashedColorChange={handleGuidelineDashedColorChange}
                        handleAngleArcColorChange={handleAngleArcColorChange}
                        handleGuidelineChange={handleGuidelineChange}
                        handleResetOutline={handleResetOutline}
                        handleResetFill={handleResetFill}
                        handleResetGuidelines={handleResetGuidelines}
                        handleTogglePresetDefaults={handleTogglePresetDefaults}
                        handleRestorePresetDefaults={handleRestorePresetDefaults}
                        updateColorPickerDirection={updateColorPickerDirection}
                        updateFillPickerDirection={updateFillPickerDirection}
                        updateOwnerPickerDirection={updateOwnerPickerDirection}
                        updateGuidelineLinesPickerDirection={updateGuidelineLinesPickerDirection}
                        updateGuidelinePreviewPickerDirection={updateGuidelinePreviewPickerDirection}
                        updateGuidelineDashedPickerDirection={updateGuidelineDashedPickerDirection}
                        updateAngleArcPickerDirection={updateAngleArcPickerDirection}
                    />

                    {!panelCollapsed && (
                        <>
                            <MochiPanelActionBar
                                editorMode={editorMode}
                                text={text}
                                tt={tt}
                                ColorField={ColorField}
                                focusDisabled={focusDisabled}
                                useDarkerPanel={useDarkerPanel}
                                areasExpanded={areasExpanded}
                                handleToggleAreas={() => {
                                    trigger(CHANNEL, "SetAreasExpanded", !areasExpanded);
                                    setDistrictMenuOpen(false);
                                    setDistrictPickerOpen(false);
                                    setMapBoundaryPickerOpen(false);
                                }}
                                onMapOpen={() => {
                                    setDistrictMenuOpen(false);
                                    setDistrictPickerOpen(false);
                                }}
                                onMapPickerOpenChange={setMapBoundaryPickerOpen}
                                surfaceBorderThicknessScale={surfaceBorderThicknessScale}
                                handleSurfaceBorderThicknessChange={handleSurfaceBorderThicknessChange}
                                handleResetSurfaceBorderThickness={handleResetSurfaceBorderThickness}
                                extractorBorderThicknessScale={extractorBorderThicknessScale}
                                handleExtractorBorderThicknessChange={handleExtractorBorderThicknessChange}
                                handleResetExtractorBorderThickness={handleResetExtractorBorderThickness}
                                surfaceToolAreasSuppressed={surfaceToolAreasSuppressed}
                                specializedIndustryAreasSuppressed={specializedIndustryAreasSuppressed}
                                districtMenuOpen={districtMenuOpen}
                                districtAreasOpen={areasToolOpen}
                                onToggleDistrictPreview={areasToolOpen ? closeAreasToolPanel : openAreasToolPanel}
                                panelElementRef={panelElementRef}
                                positionRevision={`${gamePanelOrigin.left + panelOffset.x}:${gamePanelOrigin.top + panelOffset.y}:${panelDragging}:${interfaceTextScale}:${panelCollapsed}:${guidelinesExpanded}:${areasExpanded}`}
                                districtPickerDirection={districtPickerDirection}
                                districtSwatchHovered={districtSwatchHovered}

                                districtPickerRef={districtPickerRef}
                                districtColorSwatchRef={districtColorSwatchRef}
                                setDistrictSwatchHovered={setDistrictSwatchHovered}

                                updateDistrictPickerDirection={updateDistrictPickerDirection}
                                handleToggleSurfaceToolAreas={handleToggleSurfaceToolAreas}
                                handleToggleSpecializedIndustryAreas={handleToggleSpecializedIndustryAreas}


                                handleDistrictClickCapture={handleOpenDistrictMenu}
                            />

                            <DragGrip
                                active={panelDragging}
                                tooltip={tt(text.tooltipDraggable)}
                                tooltipSide="below"
                                onMouseDown={handlePanelDragStart}
                            />
                        </>
                    )}
                    {!panelCollapsed && areasExpanded && districtMenuOpen && (
                        <div ref={districtMenuRef} className={styles.districtMenu} style={districtFlyout.style ?? { visibility: "hidden" }}>
                            <SideTooltipProvider anchorRef={districtMenuRef} panelRef={districtMenuRef} panelWidthRem={280} adaptivePanelWidth preferOppositeSide>
                                <DistrictNameControls menuRef={districtMenuRef} launch={districtLaunch} districtEditActive={areasToolOpen}
                                    ColorField={ColorField} focusDisabled={focusDisabled} areaColor={districtColor}
                                    onPickerOpenChange={setDistrictPickerOpen} tt={tt} onClose={handleCloseDistrictMenu}
                                    onLayoutChanged={onDistrictLayoutChanged} onGlobalAreaChange={handleDistrictColorChange}
                                    onGlobalAreaReset={handleResetDistrict} />
                            </SideTooltipProvider>
                        </div>
                    )}
                </div>
            </div>
            </SideTooltipProvider>
        </div>
    );
};
