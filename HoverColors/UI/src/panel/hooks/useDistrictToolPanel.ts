// <copyright file="useDistrictToolPanel.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/hooks/useDistrictToolPanel.ts
// Purpose: Open the vanilla District tool and close only its matching Areas menu.

import React from "react";
import { bindValue, trigger, useValue } from "cs2/api";
import { Entity, toolbar } from "cs2/bindings";
import { CHANNEL } from "../bindings/MochiPanelBindings";

// Vanilla Entity bindings serialize the index and version. Match both so a
// different selected toolbar menu can never be cleared by the District toggle.
const nullEntity = { index: 0, version: 0 };
const districtAreasMenu$ = bindValue<Entity>(CHANNEL, "DistrictAreasMenu", nullEntity);

export const useDistrictToolPanel = (editorMode: boolean) => {
    const districtAreasMenu = useValue(districtAreasMenu$);
    const selectedAssetMenu = useValue(toolbar.selectedAssetMenu$);
    const areasToolOpen = !editorMode && !!districtAreasMenu && !!selectedAssetMenu
        && Number.isInteger(districtAreasMenu.index) && districtAreasMenu.index > 0
        && districtAreasMenu.index === selectedAssetMenu.index
        && districtAreasMenu.version === selectedAssetMenu.version;

    const openAreasToolPanel = React.useCallback(() => {
        if (!editorMode) trigger(CHANNEL, "OpenDistrictTool");
    }, [editorMode]);

    const closeAreasToolPanel = React.useCallback(() => {
        if (areasToolOpen) toolbar.clearAssetSelection();
    }, [areasToolOpen]);

    return { areasToolOpen, openAreasToolPanel, closeAreasToolPanel };
};
