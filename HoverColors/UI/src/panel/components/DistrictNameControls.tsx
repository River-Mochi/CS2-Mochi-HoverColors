// <copyright file="DistrictNameControls.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import React from "react";
import { bindValue, trigger, useValue } from "cs2/api";
import { Button } from "cs2/ui";
import { Color, Entity } from "cs2/bindings";
import { CHANNEL } from "../bindings/MochiPanelBindings";
import { compactSwatchStyle } from "../helpers/MochiPanelColorUtils";
import { usePanelLocalization } from "../../localization";
import { SideTooltip } from "../tooltip/SideTooltip";
import styles from "../../MochiColorPickerPanel.module.scss";

interface DistrictNameRow {
    entity: Entity;
    type: number;
    name: string;
    color: Color;
    custom: boolean;
    global: boolean;
}

const rows$ = bindValue<DistrictNameRow[]>(CHANNEL, "DistrictNameRows", []);
const available$ = bindValue<boolean>(CHANNEL, "DistrictNamesAvailable", false);

interface Props {
    ColorField: React.ComponentType<any>;
    focusDisabled: any;
    onPickerOpenChange: (open: boolean) => void;
    tt: (text: string) => React.ReactNode | undefined;
}

const DistrictNameColorRow = ({ row, ColorField, focusDisabled, onPickerOpenChange, tt }: Props & { row: DistrictNameRow }) => {
    const l = usePanelLocalization();
    const swatchRef = React.useRef<HTMLDivElement>(null);
    const [direction, setDirection] = React.useState<"up" | "down">("up");
    const updateDirection = () => {
        const rect = swatchRef.current?.getBoundingClientRect();
        if (rect) setDirection(window.innerHeight - rect.bottom > rect.top ? "down" : "up");
    };
    const change = (color: Color) => {
        if (row.global) trigger(CHANNEL, "SetAllDistrictNameColors", row.type, color.r, color.g, color.b);
        else trigger(CHANNEL, "SetDistrictNameColor", row.entity, color.r, color.g, color.b);
    };
    const reset = () => {
        if (row.global) trigger(CHANNEL, "ResetAllDistrictNameColors", row.type);
        else trigger(CHANNEL, "ResetDistrictNameColor", row.entity);
    };

    const name = row.global
        ? l(row.type === 5 ? "HoverColors.UI.DistrictNames.AllParks" : "HoverColors.UI.DistrictNames.AllDistricts")
        : row.name;

    return (
        <div className={styles.districtMenuRow}>
            <div ref={swatchRef} className={styles.districtMenuSwatch}
                onMouseDown={updateDirection} onMouseOver={updateDirection}>
                <span className={styles.districtMenuSwatchPreview}
                    style={compactSwatchStyle(row.color, false)} aria-hidden="true" />
                <ColorField
                    focusKey={focusDisabled}
                    className={styles.districtColorField}
                    value={row.color}
                    alpha={false}
                    popupDirection={direction}
                    hideHint={true}
                    hexInput={true}
                    colorWheel={false}
                    onChange={change}
                    onOpenPicker={() => onPickerOpenChange(true)}
                    onClosePicker={() => onPickerOpenChange(false)}
                />
            </div>
            {row.global ? (
                <span className={styles.districtMenuName}>{name}</span>
            ) : (
                <SideTooltip tooltip={tt(name + " · " + l("HoverColors.UI.DistrictNames.Focus"))} side="right">
                    <Button className={styles.districtNameFocus} focusKey={focusDisabled}
                        onSelect={() => trigger("camera", "focusEntity", row.entity)}>
                        {name}
                    </Button>
                </SideTooltip>
            )}
            <Button className={styles.districtMenuReset} focusKey={focusDisabled}
                disabled={!row.custom} onSelect={reset}>
                {l("HoverColors.UI.DistrictMenu.ResetAll")}
            </Button>
        </div>
    );
};

export const DistrictNameControls = (props: Props) => {
    const l = usePanelLocalization();
    const rows = useValue(rows$);
    const available = useValue(available$);
    React.useEffect(() => {
        trigger(CHANNEL, "RefreshDistrictNameRows");
    }, []);

    return (
        <>
            <div className={styles.districtNamesHeading}>{l("HoverColors.UI.DistrictNames.Title")}</div>
            {!available ? (
                <div className={styles.districtNamesStatus}>{l("HoverColors.UI.DistrictNames.Unavailable")}</div>
            ) : rows.length === 0 ? (
                <div className={styles.districtNamesStatus}>{l("HoverColors.UI.DistrictNames.Empty")}</div>
            ) : rows.map(row => (
                <DistrictNameColorRow
                    key={row.global ? "all-" + row.type : row.entity.index + ":" + row.entity.version}
                    row={row} {...props} />
            ))}
        </>
    );
};
