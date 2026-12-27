// <copyright file="SideTooltip.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/tooltip/SideTooltip.tsx
// Purpose: Panel-anchored tooltips that render OFF the panel (left / right / above / below), never over it.
// The vanilla cs2/ui Tooltip only centers over the hovered control, so it always covered the panel.
// This renders a single tooltip layer positioned relative to the panel anchor. Because the panel
// uses a CSS transform, position:fixed would be broken, so the tooltip is an absolute child of the
// (transformed) anchor and is positioned with anchor-relative coordinates measured on hover.
//
// NOTHING about the tooltip itself is measured, on purpose. Earlier versions measured the layer
// after mounting it and placed it from that; in Cohtml a getBoundingClientRect() taken in the same
// frame the content changed is not reliable, so identical hovers produced different placements and
// tooltips sometimes landed on top of the control. Every number here comes from the anchor, panel
// and control rects, which are stable because those elements were laid out long before the hover.
//
// Instead of a measured size the layer is capped at the panel's own width, and the edges the layout
// needs are produced by CSS transforms (-100% to right-align, -50% to centre) rather than by
// arithmetic. That makes placement a pure function of the panel's position:
//
//   left   right edge on the panel's left edge,  vertically centred on the control
//   right  left edge on the panel's right edge,  vertically centred on the control
//   above  bottom edge on the panel's top edge,  left edge flush with the panel
//   below  top edge on the panel's bottom edge,  left edge flush with the panel
//
// Because the cap equals the panel width, an above/below tooltip can never stick out past the panel,
// and a left/right one can never reach back over it. Only the horizontal sides can run out of room,
// so only those fall back (to "below"); above/below never flip, which is what keeps the title-bar
// tooltip reliably above the panel.

import React, { createContext, useCallback, useContext, useEffect, useRef, useState, type ReactNode, type RefObject } from "react";

export type SideTooltipSide = "left" | "right" | "above" | "below";

// Horizontal alignment for above/below only. "start" keeps the long-standing behavior of
// sitting flush with the panel's left edge, so existing tooltips are unaffected.
export type SideTooltipAlign = "start" | "center";

type ShowFn = (owner: object, side: SideTooltipSide, content: ReactNode, controlRect: DOMRect, align: SideTooltipAlign, avoid?: DOMRect) => void;

const SideTooltipContext = createContext<{ show: ShowFn; hide: (owner: object) => void }>({
    show: () => {},
    hide: () => {},
});

// Gap in pixels between the panel edge and the tooltip. Raise to push tooltips farther off-panel.
const GAP_PX = 8;

// Minimum pixels kept between the tooltip and the game window edge.
const EDGE_PX = 8;

// Room an "above" tooltip is assumed to need. Generous on purpose: nothing is measured, so this
// stands in for a two-line tooltip plus its padding.
const ABOVE_MIN_ROOM_REM = 70;

// The panel is a known rem width, so its measured pixel width converts rem to px without touching
// getComputedStyle. Must match --hc-panel-width in MochiColorPickerPanel.module.scss.
const PANEL_WIDTH_REM = 246;

type TipState = {
    owner: object;
    content: ReactNode;
    left: number;
    top: number;
    transform: string;
    maxWidth: number;
} | null;

type ProviderProps = {
    anchorRef: RefObject<HTMLElement | null>;
    panelRef: RefObject<HTMLElement | null>;
    disabled?: boolean;
    panelWidthRem?: number;
    adaptivePanelWidth?: boolean;
    preferOppositeSide?: boolean;
    children: ReactNode;
};

export const SideTooltipProvider = ({ anchorRef, panelRef, disabled = false, panelWidthRem = PANEL_WIDTH_REM, preferOppositeSide = false, adaptivePanelWidth = false, children }: ProviderProps) => {
    const [tip, setTip] = useState<TipState>(null);

    React.useEffect(() => {
        if (disabled) {
            setTip(null);
        }
    }, [disabled]);

    const show: ShowFn = (owner, side, content, control, align, avoid) => {
        if (disabled) {
            return;
        }

        const anchor = anchorRef.current?.getBoundingClientRect();
        const basePanel = panelRef.current?.getBoundingClientRect() ?? anchor;
        const panel = basePanel && avoid ? {
            left: Math.min(basePanel.left, avoid.left),
            right: Math.max(basePanel.right, avoid.right),
            top: Math.min(basePanel.top, avoid.top),
            bottom: Math.max(basePanel.bottom, avoid.bottom),
            width: Math.max(basePanel.right, avoid.right) - Math.min(basePanel.left, avoid.left),
            height: Math.max(basePanel.bottom, avoid.bottom) - Math.min(basePanel.top, avoid.top),
        } : basePanel;
        if (content == null || anchor == null || panel == null) {
            return;
        }

        // Anchor-relative so the absolute tooltip travels with the dragged panel.
        const panelLeft = panel.left - anchor.left;
        const panelTop = panel.top - anchor.top;
        const controlMidY = control.top - anchor.top + control.height / 2;

        // The layer is never wider than the panel, so the panel's own width is a safe stand-in for
        // the tooltip's width in the fit tests below.
        const maxWidth = panel.width;
        const nativeRem = adaptivePanelWidth ? (document.documentElement.getBoundingClientRect().width || window.innerWidth) / 1920 : 0;
        const rootFont = adaptivePanelWidth ? getComputedStyle(document.documentElement).fontSize : "";
        const remPx = adaptivePanelWidth && rootFont.endsWith("vw") ? window.innerWidth * parseFloat(rootFont) / 100
            : adaptivePanelWidth && rootFont.endsWith("px") ? parseFloat(rootFont)
            : nativeRem || panel.width / panelWidthRem;

        let placed = side;
        if (side === "left" && panel.left - GAP_PX - maxWidth < EDGE_PX) {
            placed = preferOppositeSide && panel.right + GAP_PX + maxWidth <= window.innerWidth - EDGE_PX ? "right" : "below";
        } else if (side === "right" && panel.right + GAP_PX + maxWidth > window.innerWidth - EDGE_PX) {
            placed = preferOppositeSide && panel.left - GAP_PX - maxWidth >= EDGE_PX ? "left" : "below";
        } else if (side === "above" && panel.top - GAP_PX < ABOVE_MIN_ROOM_REM * remPx) {
            // No tooltip is ever measured here, so "does it fit above" uses a generous fixed
            // allowance instead. Falls back sideways rather than below, which would land the
            // title-bar tooltip on top of the panel body.
            placed = "right";
        }

        const room = ABOVE_MIN_ROOM_REM * remPx;
        const fitsLeft = panel.left - GAP_PX - maxWidth >= EDGE_PX;
        const fitsRight = panel.right + GAP_PX + maxWidth <= window.innerWidth - EDGE_PX;
        const fitsAbove = panel.top - GAP_PX >= room + EDGE_PX;
        const belowBottom = avoid?.bottom ?? panel.bottom;
        if (placed === "below" && window.innerHeight - belowBottom - GAP_PX < room + EDGE_PX) {
            placed = fitsLeft ? "left" : fitsRight ? "right" : fitsAbove ? "above" : "below";
        }
        if (placed === "right" && !fitsRight && fitsLeft) placed = "left";
        const safeMidY = Math.max(room / 2 + EDGE_PX, Math.min(window.innerHeight - room / 2 - EDGE_PX, controlMidY + anchor.top)) - anchor.top;

        // Centered variants hang off the panel's midpoint instead of its left edge.
        const centered = align === "center" && (placed === "above" || placed === "below");
        const alignedLeft = centered ? panelLeft + panel.width / 2 : panelLeft;
        const alignX = centered ? "translateX(-50%) " : "";

        if (placed === "left") {
            setTip({ owner, content, left: panelLeft - GAP_PX, top: safeMidY, transform: "translate(-100%, -50%)", maxWidth });
        } else if (placed === "right") {
            setTip({ owner, content, left: panelLeft + panel.width + GAP_PX, top: safeMidY, transform: "translateY(-50%)", maxWidth });
        } else if (placed === "above") {
            setTip({ owner, content, left: alignedLeft, top: panelTop - GAP_PX, transform: `${alignX}translateY(-100%)`, maxWidth });
        } else {
            // Rename actions can hang below their editor rather than the entire panel.
            const belowLeft = avoid ? Math.max(EDGE_PX, Math.min(control.left + control.width / 2 - maxWidth / 2, window.innerWidth - EDGE_PX - maxWidth)) - anchor.left : alignedLeft;
            setTip({ owner, content, left: belowLeft, top: belowBottom - anchor.top + GAP_PX, transform: avoid ? "none" : alignX.trim() || "none", maxWidth });
        }
    };

    // Only the control that opened the tooltip may dismiss it.
    const hide = useCallback((owner: object) => setTip(current => current?.owner === owner ? null : current), []);

    return (
        <SideTooltipContext.Provider value={{ show, hide }}>
            {children}
            {tip && (
                <div style={{
                    position: "absolute",
                    left: `${tip.left}px`,
                    top: `${tip.top}px`,
                    transform: tip.transform,
                    zIndex: 1000050,
                    pointerEvents: "none",
                    boxSizing: "border-box",
                    maxWidth: `${tip.maxWidth}px`,
                    paddingTop: "7rem",
                    paddingRight: "10rem",
                    paddingBottom: "7rem",
                    paddingLeft: "10rem",
                    backgroundColor: "rgba(20, 23, 28, 0.96)",
                    color: "rgba(255, 255, 255, 0.95)",
                    borderTopLeftRadius: "4rem",
                    borderTopRightRadius: "4rem",
                    borderBottomRightRadius: "4rem",
                    borderBottomLeftRadius: "4rem",
                    borderTopWidth: "1rem",
                    borderRightWidth: "1rem",
                    borderBottomWidth: "1rem",
                    borderLeftWidth: "1rem",
                    borderTopStyle: "solid",
                    borderRightStyle: "solid",
                    borderBottomStyle: "solid",
                    borderLeftStyle: "solid",
                    borderTopColor: "rgba(120, 220, 255, 0.45)",
                    borderRightColor: "rgba(120, 220, 255, 0.45)",
                    borderBottomColor: "rgba(120, 220, 255, 0.45)",
                    borderLeftColor: "rgba(120, 220, 255, 0.45)",
                    fontSize: "var(--fontSizeS)",
                    lineHeight: "1.35",
                    whiteSpace: "normal",
                    overflowWrap: "break-word"
                }}>
                    {tip.content}
                </div>
            )}
        </SideTooltipContext.Provider>
    );
};

type SideTooltipProps = {
    tooltip?: ReactNode;
    side: SideTooltipSide;
    align?: SideTooltipAlign;
    avoidRef?: RefObject<HTMLElement | null>;
    hideOnClick?: boolean;
    children: React.ReactElement;
};

// Drop-in replacement for the vanilla <Tooltip>: wraps one child, adds hover handlers that drive the
// shared tooltip layer. Uses cloneElement so it adds no extra DOM and never disturbs flex layout.
export const SideTooltip = ({ tooltip, side, align = "start", avoidRef, hideOnClick = false, children }: SideTooltipProps) => {
    const { show, hide } = useContext(SideTooltipContext);
    const child = React.Children.only(children) as React.ReactElement<any>;
    const owner = useRef({}).current;
    const childDisabled = child.props.disabled === true;

    // The tooltip lives in the Provider, and a removed control never receives mouseleave.
    useEffect(() => () => hide(owner), [hide, owner]);

    // A control can also become disabled under a stationary pointer.
    useEffect(() => {
        if (childDisabled) {
            hide(owner);
        }
    }, [childDisabled, hide, owner]);

    return React.cloneElement(child, {
        onMouseEnter: (e: React.MouseEvent) => {
            if (tooltip != null) {
                show(owner, side, tooltip, (e.currentTarget as HTMLElement).getBoundingClientRect(), align, avoidRef?.current?.getBoundingClientRect());
            }
            child.props.onMouseEnter?.(e);
        },
        ...(hideOnClick ? { onClick: (e: React.MouseEvent) => {
            hide(owner);
            child.props.onClick?.(e);
        } } : {}),
        onMouseDown: (e: React.MouseEvent) => {
            hide(owner);
            child.props.onMouseDown?.(e);
        },
        onMouseLeave: (e: React.MouseEvent) => {
            hide(owner);
            child.props.onMouseLeave?.(e);
        },
    });
};
