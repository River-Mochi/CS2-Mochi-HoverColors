// <copyright file="usePanelDrag.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/hooks/usePanelDrag.ts
// Purpose: keeps the Editor or City panel draggable and restores its saved city position.

import { useCallback, useEffect, useLayoutEffect, useRef, useState, type MouseEvent as ReactMouseEvent } from "react";

type PanelOffset = {
    x: number;
    y: number;
};

type PanelDragState = {
    pointerX: number;
    pointerY: number;
    originX: number;
    originY: number;
    originLeft: number;
    originTop: number;
    originWidth: number;
    originHeight: number;
    moved: boolean;
};

type PanelDragContext = "game" | "editor" | "road";

type PanelPosition = { left: number; top: number };

export const PANEL_EDGE_MARGIN_PX = 10;

const clampLeft = (left: number, width: number) =>
    Math.max(PANEL_EDGE_MARGIN_PX, Math.min(left, window.innerWidth - width - PANEL_EDGE_MARGIN_PX));
const clampTop = (top: number, height: number) =>
    Math.max(0, Math.min(top, window.innerHeight - height - PANEL_EDGE_MARGIN_PX));

// A position saved on a larger display may be completely outside the new viewport.
// Start inside it even before Cohtml has measured the panel; do not overwrite the saved position.
const offsetFromSavedPosition = (saved: PanelPosition, origin: PanelPosition): PanelOffset => {
    const left = saved.left >= window.innerWidth - PANEL_EDGE_MARGIN_PX
        ? PANEL_EDGE_MARGIN_PX : Math.max(PANEL_EDGE_MARGIN_PX, saved.left);
    const top = saved.top >= window.innerHeight - PANEL_EDGE_MARGIN_PX
        ? 0 : Math.max(0, saved.top);
    return { x: left - origin.left, y: top - origin.top };
};

const sessionPanelOffsets: Record<PanelDragContext, PanelOffset> = {
    game: { x: 0, y: 0 },
    editor: { x: 0, y: 0 },
    road: { x: 0, y: 0 },
};

export const usePanelDrag = (
    context: PanelDragContext,
    origin: PanelPosition,
    savedPosition: PanelPosition | null,
    onPositionChanged: (left: number, top: number) => void,
    layoutRevision?: string,
) => {
    const [panelOffset, setPanelOffset] = useState<PanelOffset>(() => savedPosition === null
        ? (context === "game" ? { x: 0, y: 0 } : sessionPanelOffsets[context])
        : offsetFromSavedPosition(savedPosition, origin));

    const [panelDragging, setPanelDragging] = useState(false);

    const panelElementRef = useRef<HTMLDivElement | null>(null);
    const panelDragFrameRef = useRef<number | null>(null);
    const panelDragPendingOffsetRef = useRef(panelOffset);
    const panelDragRef = useRef<PanelDragState | null>(null);

    const hadSavedPositionRef = useRef(savedPosition !== null);
    useLayoutEffect(() => {
        if (context === "editor" || panelDragRef.current !== null) return;
        const hadSavedPosition = hadSavedPositionRef.current;
        hadSavedPositionRef.current = savedPosition !== null;
        if (savedPosition === null && !hadSavedPosition) return;
        const restored = savedPosition === null
            ? { x: 0, y: 0 }
            : offsetFromSavedPosition(savedPosition, origin);
        sessionPanelOffsets[context] = restored;
        panelDragPendingOffsetRef.current = restored;
        setPanelOffset(restored);
    }, [context, origin.left, origin.top, savedPosition?.left, savedPosition?.top]);

    useEffect(() => {
        const clamp = () => {
            const rect = panelElementRef.current?.getBoundingClientRect();
            if (rect === undefined || rect.width <= 0 || rect.height <= 0 || panelDragRef.current !== null) return;
            // Keep a screen-edge gap and prioritize the header if the panel is oversized.
            const left = clampLeft(rect.left, rect.width);
            const top = clampTop(rect.top, rect.height);
            const x = panelDragPendingOffsetRef.current.x + left - rect.left;
            const y = panelDragPendingOffsetRef.current.y + top - rect.top;
            if (Math.abs(x - panelDragPendingOffsetRef.current.x) >= 0.5 || Math.abs(y - panelDragPendingOffsetRef.current.y) >= 0.5) {
                panelDragPendingOffsetRef.current = { x, y };
                sessionPanelOffsets[context] = { x, y };
                setPanelOffset({ x, y });
            }
        };
        let frame: number | null = null;
        let timeout: number | null = null;
        const scheduleClamp = () => {
            if (frame !== null) window.cancelAnimationFrame(frame);
            if (timeout !== null) window.clearTimeout(timeout);
            frame = window.requestAnimationFrame(() => {
                frame = null;
                clamp();
            });
            // Cohtml can finish changing its layout after the first frame.
            timeout = window.setTimeout(() => {
                timeout = null;
                clamp();
            }, 150);
        };
        scheduleClamp();
        window.addEventListener("resize", scheduleClamp);
        return () => {
            if (frame !== null) window.cancelAnimationFrame(frame);
            if (timeout !== null) window.clearTimeout(timeout);
            window.removeEventListener("resize", scheduleClamp);
        };
    }, [context, origin.left, origin.top, savedPosition?.left, savedPosition?.top, layoutRevision]);

    useEffect(() => {
        if (!panelDragging) {
            return;
        }

        const onMove = (event: MouseEvent) => {
            const dragState = panelDragRef.current;
            if (dragState === null) {
                return;
            }

            const deltaX = event.clientX - dragState.pointerX;
            const deltaY = event.clientY - dragState.pointerY;
            if (deltaX !== 0 || deltaY !== 0) dragState.moved = true;
            let nextX = dragState.originX + deltaX;
            let nextY = dragState.originY + deltaY;
            const nextLeft = dragState.originLeft + deltaX;
            const nextTop = dragState.originTop + deltaY;
            nextX += clampLeft(nextLeft, dragState.originWidth) - nextLeft;
            nextY += clampTop(nextTop, dragState.originHeight) - nextTop;

            panelDragPendingOffsetRef.current = { x: nextX, y: nextY };
            if (panelDragFrameRef.current === null) {
                panelDragFrameRef.current = window.requestAnimationFrame(() => {
                    panelDragFrameRef.current = null;
                    sessionPanelOffsets[context] = panelDragPendingOffsetRef.current;
                    setPanelOffset(panelDragPendingOffsetRef.current);
                });
            }
        };

        const onUp = () => {
            const dragState = panelDragRef.current;
            if (panelDragFrameRef.current !== null) {
                window.cancelAnimationFrame(panelDragFrameRef.current);
                panelDragFrameRef.current = null;
            }

            panelDragRef.current = null;
            setPanelDragging(false);
            sessionPanelOffsets[context] = panelDragPendingOffsetRef.current;
            setPanelOffset(panelDragPendingOffsetRef.current);
            if (context !== "editor" && dragState?.moved) {
                // Save the actual viewport position, including right-anchored defaults.
                onPositionChanged(
                    dragState.originLeft + panelDragPendingOffsetRef.current.x - dragState.originX,
                    dragState.originTop + panelDragPendingOffsetRef.current.y - dragState.originY,
                );
            }
        };

        window.addEventListener("mousemove", onMove);
        window.addEventListener("mouseup", onUp);

        return () => {
            window.removeEventListener("mousemove", onMove);
            window.removeEventListener("mouseup", onUp);
      };
    }, [panelDragging, context, onPositionChanged]);

    useEffect(() => () => {
        if (panelDragFrameRef.current !== null) {
            window.cancelAnimationFrame(panelDragFrameRef.current);
            panelDragFrameRef.current = null;
        }
    }, []);

    const handlePanelDragStart = useCallback((event: ReactMouseEvent<HTMLDivElement>) => {
        if (event.button !== 0) return;
        event.preventDefault();
        event.stopPropagation();

        const rect = panelElementRef.current?.getBoundingClientRect();
        if (rect === undefined) {
            return;
        }

        panelDragPendingOffsetRef.current = panelOffset;
        panelDragRef.current = {
            pointerX: event.clientX,
            pointerY: event.clientY,
            originX: panelOffset.x,
            originY: panelOffset.y,
            originLeft: rect.left,
            originTop: rect.top,
            originWidth: rect.width,
            originHeight: rect.height,
            moved: false,
        };
        setPanelDragging(true);
    }, [panelOffset]);

    return {
        panelOffset,
        panelDragging,
        panelElementRef,
        handlePanelDragStart,
    };
};
