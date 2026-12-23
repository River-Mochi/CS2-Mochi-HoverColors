// <copyright file="useDistrictToolPanel.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/hooks/useDistrictToolPanel.ts
// Purpose: Open and close the actual vanilla District editing tool.

import React from "react";
import { bindValue, trigger, useValue } from "cs2/api";
import { CHANNEL } from "../bindings/MochiPanelBindings";

const districtEditActive$ = bindValue<boolean>(CHANNEL, "DistrictEditActive", false);

export const useDistrictToolPanel = (editorMode: boolean) => {
    const districtEditActive = useValue(districtEditActive$);
    const areasToolOpen = !editorMode && districtEditActive;

    const openAreasToolPanel = React.useCallback(() => {
        if (!editorMode) trigger(CHANNEL, "OpenDistrictTool");
    }, [editorMode]);

    const closeAreasToolPanel = React.useCallback(() => {
        if (areasToolOpen) trigger(CHANNEL, "CloseDistrictTool");
    }, [areasToolOpen]);

    return { areasToolOpen, openAreasToolPanel, closeAreasToolPanel };
};
