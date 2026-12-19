// <copyright file="useRepeatStep.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import React from "react";

// Repeat only during a held mouse press. Keep the latest bound value and
// stop at limits, on release, on leaving the button, or on unmount.
export function useRepeatStep(action: () => boolean, inactive: boolean) {
    const latest = React.useRef(action);
    latest.current = action;
    const timer = React.useRef<number | undefined>(undefined);
    const repeated = React.useRef(false);
    const stop = React.useCallback(() => {
        if (timer.current !== undefined) window.clearTimeout(timer.current);
        timer.current = undefined;
    }, []);
    React.useEffect(() => {
        if (inactive) stop();
    }, [inactive, stop]);
    React.useEffect(() => {
        window.addEventListener("mouseup", stop);
        window.addEventListener("blur", stop);
        return () => {
            stop();
            window.removeEventListener("mouseup", stop);
            window.removeEventListener("blur", stop);
        };
    }, [stop]);
    return {
        onMouseDown: (event: React.MouseEvent) => {
            if (event.button !== 0 || inactive) return;
            stop();
            repeated.current = false;
            const tick = () => {
                repeated.current = true;
                if (latest.current()) timer.current = window.setTimeout(tick, 140);
                else stop();
            };
            timer.current = window.setTimeout(tick, 400);
        },
        onMouseUp: stop,
        onMouseLeave: stop,
        select: () => {
            if (!inactive && !repeated.current) latest.current();
            repeated.current = false;
        }
    };
}
