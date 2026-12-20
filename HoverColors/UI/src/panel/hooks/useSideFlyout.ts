// <copyright file="useSideFlyout.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/hooks/useSideFlyout.ts
// Purpose: Keep the District and Map Borders flyouts outside the main panel.

import React from "react";
import { bindValue, useValue } from "cs2/api";
import { CHANNEL } from "../bindings/MochiPanelBindings";

const textScale$ = bindValue<number>(CHANNEL, "InterfaceTextScale", 1);

type Side = "right" | "left" | "below" | "above";
type Placement = { side: Side; style?: React.CSSProperties };

export const useSideFlyout = (
    open: boolean,
    actionsRef: React.RefObject<HTMLDivElement>,
    panelRef: React.RefObject<HTMLDivElement>,
    widthRem: number,
    heightRem: number,
    stableTop = false,
    menuRef?: React.RefObject<HTMLDivElement>,
    positionRevision?: string,
    contentRevision?: number,
    pinnedTop?: React.MutableRefObject<number | undefined>,
): Placement => {
    const textScale = useValue(textScale$);
    const [placement, setPlacement] = React.useState<Placement>({ side: "right" });

    const previousPositionRevision = React.useRef(positionRevision);
    React.useLayoutEffect(() => {
        // A tab switch pins the visible header before its list changes height.
        // Moving, resizing or reopening the main panel starts a fresh alignment.
        if (!open || previousPositionRevision.current !== positionRevision) {
            if (pinnedTop) pinnedTop.current = undefined;
        }
        previousPositionRevision.current = positionRevision;
        if (!open) return;
        const place = () => {
            const actions = actionsRef.current?.getBoundingClientRect();
            const panel = panelRef.current?.getBoundingClientRect();
            if (!actions || !panel || panel.width <= 0) return;

            // Match the main panel's 246rem width, as in SideTooltip.
            const scale = Number.isFinite(textScale) && textScale > 0 ? textScale : 1;
            const rem = panel.width / (246 * scale);
            const gap = Math.max(3, 3 * rem);
            const edge = 4;
            const menu = menuRef?.current?.getBoundingClientRect();
            const width = Math.max(menu?.width ?? 0, widthRem * rem * scale);
            const measuredHeight = menu?.height;
            const height = Math.max(measuredHeight ?? 0, menuRef?.current?.scrollHeight ?? 0) || heightRem * rem * scale;
            const right = panel.right + gap;
            const left = panel.left - width - gap;
            let side: Side;
            let x: number;
            let y: number;
            let transform = "none";
            let bottomAnchor: number | undefined;
            let availableHeight = window.innerHeight - 2 * edge;

            if (right + width <= window.innerWidth - edge || left >= edge) {
                side = right + width <= window.innerWidth - edge ? "right" : "left";
                x = side === "right" ? right : left;
                // Keep the header stationary when the District tab changes.
                // If a longer list would leave the screen, move up only as far as needed.
                if (stableTop && pinnedTop?.current !== undefined) {
                    y = Math.max(edge, Math.min(pinnedTop.current, window.innerHeight - edge - height));
                    availableHeight = window.innerHeight - edge - y;
                } else if (Math.min(panel.bottom, window.innerHeight - edge) - height >= edge) {
                    // Initial open / main panel movement: align bottoms.
                    y = Math.min(panel.bottom, window.innerHeight - edge);
                    if (stableTop) {
                        // Anchor the actual bottom, not a potentially stale measured height.
                        bottomAnchor = actions.bottom - y;
                    } else {
                        transform = "translateY(-100%)";
                    }
                } else {
                    y = edge;
                }
            } else {
                x = Math.max(edge, Math.min(panel.left, window.innerWidth - edge - width));
                // Prefer below if there is room, otherwise above. In a very constrained
                // viewport choose the larger free vertical space.
                const below = window.innerHeight - edge - panel.bottom - gap;
                const above = panel.top - gap - edge;
                if (below >= height || below >= above) {
                    side = "below";
                    y = panel.bottom + gap;
                    availableHeight = Math.max(0, below);
                } else {
                    side = "above";
                    availableHeight = Math.max(0, above);
                    y = panel.top - gap - (stableTop ? Math.min(height, availableHeight) : 0);
                    if (stableTop && pinnedTop?.current !== undefined) {
                        y = Math.max(edge, Math.min(pinnedTop.current, y));
                    }
                    transform = stableTop ? "none" : "translateY(-100%)";
                }
            }
            const next: Placement = {
                side,
                style: {
                    left: `${x - actions.left}px`,
                    top: bottomAnchor === undefined ? `${y - actions.top}px` : "auto",
                    bottom: bottomAnchor === undefined ? (stableTop ? "auto" : undefined) : `${bottomAnchor}px`,
                    marginLeft: 0,
                    transform,
                    ...(width > window.innerWidth - 2 * edge ? { maxWidth: `${Math.max(0, window.innerWidth - 2 * edge)}px` } : {}),
                    ...(availableHeight < height ? { maxHeight: `${availableHeight}px`, overflowY: "auto" as const } : {}),
                },
            };
            setPlacement(previous => previous.side === next.side &&
                previous.style?.left === next.style?.left &&
                previous.style?.top === next.style?.top &&
                previous.style?.bottom === next.style?.bottom &&
                previous.style?.transform === next.style?.transform &&
                previous.style?.maxWidth === next.style?.maxWidth &&
                previous.style?.maxHeight === next.style?.maxHeight &&
                previous.style?.overflowY === next.style?.overflowY ? previous : next);
        };
        place();
        // Cohtml may report the previous layout during the first mount/expand pass.
        // Recheck after layout settles, without a permanent per-frame update.
        let frame = requestAnimationFrame(() => {
            place();
            frame = requestAnimationFrame(place);
        });
        const resize = () => {
            if (pinnedTop) pinnedTop.current = undefined;
            place();
        };
        window.addEventListener("resize", resize);
        return () => {
            cancelAnimationFrame(frame);
            window.removeEventListener("resize", resize);
        };
    }, [open, actionsRef, panelRef, widthRem, heightRem, stableTop, menuRef, positionRevision, contentRevision, pinnedTop, textScale]);

    return placement;
};
