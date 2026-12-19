// <copyright file="DistrictVisibilityLauncher.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import { trigger, bindValue, useValue } from "cs2/api";
import { Button, InfoSection, InfoRow } from "cs2/ui";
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
    return <InfoSection>
        <Button variant="flat" style={{ width: "100%" }} onSelect={() => {
            pending = { park, entity };
            trigger(CHANNEL, "SetPanelCollapsed", false);
            trigger(CHANNEL, "SetAreasExpanded", true);
            trigger(CHANNEL, "SetPanelOpen", true);
            listener?.();
        }}>
            <InfoRow disableFocus icon="Media/Game/Icons/NewUI/Palette_Button.svg"
                left={l("HoverColors.UI.DistrictNames.OpenColors")}
                right={<img src="Media/Glyphs/ThickStrokeArrowRight.svg" style={{ width: "14rem", height: "14rem" }} />} />
        </Button>
    </InfoSection>;
};

export function registerDistrictVisibilityLauncher(registry: ModuleRegistry) {
    const key = "Game.UI.InGame.DistrictVisibilitySection";
    registry.extend("game-ui/game/components/selected-info-panel/selected-info-sections/selected-info-sections.tsx",
        "selectedInfoSectionComponents", ((list: any) => {
            const Vanilla = list?.[key];
            if (typeof Vanilla !== "function" || Vanilla.__hcWrapped) return list;
            const Wrapped = (props: any) => <>
                <Vanilla {...props} />
                <Launcher park={props.districtType === 1} />
            </>;
            Object.assign(Wrapped, { __hcWrapped: true });
            return { ...list, [key]: Wrapped };
        }) as any);
}
