// <copyright file="DistrictVisibilityLauncher.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import React from "react";
import { trigger, bindValue, useValue } from "cs2/api";
import { Button, PanelSection, PanelSectionRow } from "cs2/ui";
import { ModuleRegistry } from "cs2/modding";
import { Entity } from "cs2/bindings";
import { usePanelLocalization } from "../localization";
import { CHANNEL, districtsLocked$ } from "../panel/bindings/MochiPanelBindings";

export interface DistrictLaunchRequest {
    park: boolean;
    entity: Entity;
}
const selectedEntity$ = bindValue<Entity>("selectedInfo", "selectedEntity");
let pending: DistrictLaunchRequest | undefined;
let listener: (() => void) | undefined;
export function takeDistrictLaunchRequest() {
    const request = pending;
    pending = undefined;
    return request;
}
export function listenForDistrictLaunch(callback: () => void) {
    listener = callback;
    callback();
    return () => { if (listener === callback) listener = undefined; };
}

const Launcher = ({ park }: { park: boolean }) => {
    const l = usePanelLocalization();
    const entity = useValue(selectedEntity$);
    const locked = useValue(districtsLocked$);
    if (locked || !entity || !entity.index) return null;
    // Public CS2 UI exports are PanelSection/PanelSectionRow, not their internal names.
    // If a future game version removes them, leave its entire Visibility tab intact.
    if (!Button) return null;
    const open = () => {
        pending = { park, entity };
        trigger(CHANNEL, "SetPanelCollapsed", false);
        trigger(CHANNEL, "SetAreasExpanded", true);
        trigger(CHANNEL, "SetPanelOpen", true);
        listener?.();
    };
    const label = l("HoverColors.UI.DistrictNames.OpenColors");
    const icon = "Media/Game/Icons/NewUI/Palette_Button.svg";
    const arrow = <img src="Media/Glyphs/ThickStrokeArrowRight.svg" alt="" style={{ width: "14rem", height: "14rem" }} />;
    if (!PanelSection || !PanelSectionRow) {
        return <Button variant="flat" style={{ width: "100%" }} onSelect={open}>
            <img src={icon} alt="" style={{ width: "18rem", height: "18rem", marginRight: "6rem" }} />
            <span>{label}</span>{arrow}
        </Button>;
    }
    return <PanelSection>
        <Button variant="flat" style={{ width: "100%" }} onSelect={open}>
            <PanelSectionRow disableFocus icon={icon} left={label} right={arrow} />
        </Button>
    </PanelSection>;
};

// A render failure in an optional mod launcher must never unmount the game UI.
class LauncherErrorBoundary extends React.Component<{ children: React.ReactNode }, { failed: boolean }> {
    state = { failed: false };
    static getDerivedStateFromError() { return { failed: true }; }
    componentDidCatch(error: Error) {
        try {
            trigger(CHANNEL, "ReportUIRegistrationFailure", "DistrictVisibilityLauncher render: " + error.message);
        } catch { /* The native section remains available even if HC's bridge is unavailable. */ }
    }
    render() { return this.state.failed ? null : this.props.children; }
}

export function registerDistrictVisibilityLauncher(registry: ModuleRegistry) {
    const key = "Game.UI.InGame.DistrictVisibilitySection";
    registry.extend("game-ui/game/components/selected-info-panel/selected-info-sections/selected-info-sections.tsx",
        "selectedInfoSectionComponents", ((list: any) => {
            const Vanilla = list?.[key];
            if (typeof Vanilla !== "function" || Vanilla.__hcWrapped) return list;
            const Wrapped = (props: any) => <>
                <Vanilla {...props} />
                <LauncherErrorBoundary>
                    <Launcher park={props.districtType === 1} />
                </LauncherErrorBoundary>
            </>;
            Object.assign(Wrapped, { __hcWrapped: true });
            return { ...list, [key]: Wrapped };
        }) as any);
}
