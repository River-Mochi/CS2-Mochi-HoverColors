// <copyright file="useDistrictToolPanel.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/hooks/useDistrictToolPanel.ts
// Purpose: Ask the C# bridge to select the vanilla District Area prefab.

import React from "react";
import { trigger } from "cs2/api";
import { CHANNEL } from "../bindings/MochiPanelBindings";

export const useDistrictToolPanel = () => {
    const openAreasToolPanel = React.useCallback(() => {
        trigger(CHANNEL, "OpenDistrictTool");
    }, []);

    return { openAreasToolPanel };
};
