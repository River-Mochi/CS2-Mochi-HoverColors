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
    alignTop = false,
    menuRef?: React.RefObject<HTMLDivElement>,
    positionRevision?: string,
    contentRevision?: number,
): Placement => {
    const textScale = useValue(textScale$);
    const [placement, setPlacement] = React.useState<Placement>({ side: "right" });

    React.useLayoutEffect(() => {
        if (!open) return;
        const place = () => {
            const actions = actionsRef.current?.getBoundingClientRect();
            const panel = panelRef.current?.getBoundingClientRect();
            if (!actions || !panel || panel.width <= 0 || actions.width <= 0 || (menuRef && !menuRef.current)) return;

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
            let availableHeight = window.innerHeight - 2 * edge;
            // Reserve the same space for either District tab so a short list
            // cannot change the header position, even near the screen bottom.
            const reservedHeight = Math.min(heightRem * rem * scale, Math.max(0, availableHeight));

            if (right + width <= window.innerWidth - edge || left >= edge) {
                side = right + width <= window.innerWidth - edge ? "right" : "left";
                x = side === "right" ? right : left;
                if (alignTop) {
                    // Keep the header at the main panel's top; scroll rather than jump up.
                    y = Math.max(edge, panel.top);
                    availableHeight = Math.max(0, window.innerHeight - edge - y);
                } else if (Math.min(panel.bottom, window.innerHeight - edge) - height >= edge) {
                    y = Math.min(panel.bottom, window.innerHeight - edge);
                    transform = "translateY(-100%)";
                } else {
                    y = edge;
                }
            } else {
                x = Math.max(edge, Math.min(panel.left, window.innerWidth - edge - width));
                // Prefer below if there is room, otherwise above. In a very constrained
                // viewport choose the larger free vertical space.
                const below = window.innerHeight - edge - panel.bottom - gap;
                const above = panel.top - gap - edge;
                if (below >= (alignTop ? reservedHeight : height) || below >= above) {
                    side = "below";
                    y = panel.bottom + gap;
                    availableHeight = Math.max(0, below);
                } else {
                    side = "above";
                    availableHeight = Math.max(0, above);
                    y = panel.top - gap - (alignTop ? Math.min(reservedHeight, availableHeight) : 0);
                    transform = alignTop ? "none" : "translateY(-100%)";
                }
            }
            const next: Placement = {
                side,
                style: {
                    left: `${x - actions.left}px`,
                    top: `${y - actions.top}px`,
                    marginLeft: 0,
                    transform,
                    ...(width > window.innerWidth - 2 * edge ? { maxWidth: `${Math.max(0, window.innerWidth - 2 * edge)}px` } : {}),
                    ...(alignTop || availableHeight < height ? { maxHeight: `${Math.max(0, availableHeight)}px` } : {}),
                    ...(availableHeight < height ? { overflowY: "auto" as const } : {}),
                },
            };
            setPlacement(previous => previous.side === next.side &&
                previous.style?.left === next.style?.left &&
                previous.style?.top === next.style?.top &&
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
        // Match the panel drag hook's delayed clamp after a collapse/expand.
        const settle = window.setTimeout(place, 180);
        window.addEventListener("resize", place);
        return () => {
            cancelAnimationFrame(frame);
            window.clearTimeout(settle);
            window.removeEventListener("resize", place);
        };
    }, [open, actionsRef, panelRef, widthRem, heightRem, alignTop, menuRef, positionRevision, contentRevision, textScale]);

    return placement;
};
