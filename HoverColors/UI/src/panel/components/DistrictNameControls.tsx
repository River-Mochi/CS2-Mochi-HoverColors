// <copyright file="DistrictNameControls.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import React from "react";
import { bindValue, trigger, useValue } from "cs2/api";
import { Color, Entity } from "cs2/bindings";
import { CHANNEL } from "../bindings/MochiPanelBindings";
import { usePanelLocalization } from "../../localization";
import { SideTooltip } from "../tooltip/SideTooltip";
import { Scrollable } from "cs2/ui";
import sortAZIcon from "../../../images/sort-arrow-az.svg";
import sortZAIcon from "../../../images/sort-arrow-za.svg";
import resetIcon from "../../../images/intensity-reset.svg";
import markerFallbackIcon from "../../../images/DistrictMarkerFallback.svg";
import randomIcon from "../../../images/district-random.svg";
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
const borderWidth$ = bindValue<number>(CHANNEL, "DistrictBorderWidth", 1);
const borderOpacity$ = bindValue<number>(CHANNEL, "DistrictBorderOpacity", 0.5);
const fillOpacity$ = bindValue<number>(CHANNEL, "DistrictFillOpacity", 0.25);

type TooltipFn = (text: string) => React.ReactNode | undefined;

interface Props {
    ColorField: React.ComponentType<any>;
    focusDisabled: any;
    areaColor: Color;
    onPickerOpenChange: (open: boolean) => void;
    tt: TooltipFn;
}

interface ControlsProps extends Props {
    areaControls: React.ReactNode;
    onClose: () => void;
}

const palette = [0x6ee7e0, 0xffb76d, 0xff9fbd, 0xb3db7b, 0xaac2ff, 0xe0aeff, 0x70ccff, 0xffdf78, 0xff9b8e];
export const randomDistrictColor = (current: Color): Color => {
    const candidates = palette.filter(value => {
        const r = (value >> 16) / 255, g = ((value >> 8) & 255) / 255, b = (value & 255) / 255;
        return Math.abs(r - current.r) + Math.abs(g - current.g) + Math.abs(b - current.b) > 0.25;
    });
    const choices = candidates.length ? candidates : palette;
    const value = choices[Math.floor(Math.random() * choices.length)];
    return { r: (value >> 16) / 255, g: ((value >> 8) & 255) / 255, b: (value & 255) / 255, a: current.a };
};

export const DistrictIconAction = ({ label, icon, onClick, inactive = false, compact = false, tt }: {
    label: string; icon: "reset" | "marker" | "random" | "close"; onClick: () => void; inactive?: boolean; compact?: boolean; tt: TooltipFn;
}) => (
    <SideTooltip tooltip={tt(label)} side="right">
        <button type="button" aria-label={label} aria-disabled={inactive}
            className={`${styles.districtIconAction} ${inactive ? styles.districtIconInactive : ""} ${compact ? styles.districtIconCompact : ""}`}
            onClick={inactive ? undefined : onClick}>
            {icon === "marker" ? (
                <img src="Media/Game/Icons/MapMarker.svg" alt="" style={{ width: "18rem", height: "18rem" }}
                    onError={event => {
                        if (event.currentTarget.getAttribute("src") !== markerFallbackIcon)
                            event.currentTarget.src = markerFallbackIcon;
                    }} />
            ) : <img src={icon === "close" ? "Media/Glyphs/Close.svg" : icon === "reset" ? resetIcon : randomIcon} alt="" />}
        </button>
    </SideTooltip>
);

const rgb = (color: Color) => `rgb(${Math.round(color.r * 255)}, ${Math.round(color.g * 255)}, ${Math.round(color.b * 255)})`;

const DistrictNameColorRow = ({ row, ColorField, focusDisabled, areaColor, onPickerOpenChange, tt }: Props & { row: DistrictNameRow }) => {
    const l = usePanelLocalization();
    const nameRef = React.useRef<HTMLDivElement>(null);
    const [direction, setDirection] = React.useState<"up" | "down">("up");
    const updateDirection = () => {
        const rect = nameRef.current?.getBoundingClientRect();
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
    const dimName = 0.2126 * row.color.r + 0.7152 * row.color.g + 0.0722 * row.color.b < 0.36;

    return (
        <div className={`${styles.districtMenuRow} ${styles.districtNameRow}`}>
            {!row.global && row.type !== 5 && (
                <SideTooltip tooltip={tt(l("HoverColors.UI.DistrictNames.SharedArea"))} side="right">
                    <span className={styles.districtAreaStrip} style={{ backgroundColor: rgb(areaColor) }} aria-hidden="true" />
                </SideTooltip>
            )}
            <SideTooltip tooltip={tt(name + " · " + l("HoverColors.UI.DistrictNames.EditColor"))} side="right">
                <div ref={nameRef} className={styles.districtNamePicker} onMouseDown={updateDirection} onMouseOver={updateDirection}>
                    <span className={`${styles.districtNamePreview} ${dimName ? styles.districtNamePreviewDark : ""}`}
                        style={{ color: rgb(row.color) }}>{name}</span>
                    <ColorField focusKey={focusDisabled} className={styles.districtColorField}
                        value={row.color} alpha={false} popupDirection={direction} hideHint={true}
                        hexInput={true} colorWheel={false} onChange={change}
                        onOpenPicker={() => onPickerOpenChange(true)}
                        onClosePicker={() => onPickerOpenChange(false)} />
                </div>
            </SideTooltip>
            <DistrictIconAction tt={tt} icon="random"
                onClick={() => row.global ? trigger(CHANNEL, "RandomizeAllDistrictNameColors", row.type) : change(randomDistrictColor(row.color))}
                label={l(row.global ? "HoverColors.UI.DistrictNames.RandomAllNames" : "HoverColors.UI.DistrictNames.RandomName")} />
            <DistrictIconAction tt={tt} icon="reset" onClick={reset} inactive={!row.custom}
                label={l(row.global ? "HoverColors.UI.DistrictNames.ResetAllNames" : "HoverColors.UI.DistrictNames.ResetName")} />
            {!row.global && <DistrictIconAction tt={tt} icon="marker" onClick={() => trigger("camera", "focusEntity", row.entity)}
                label={l("HoverColors.UI.DistrictNames.Focus") + ": " + name} />}
        </div>
    );
};

// Clicking the same sort icon flips the order. Keep parks (if present) after ordinary districts.
export const DistrictNameControls = (props: ControlsProps) => {
    const l = usePanelLocalization();
    const rows = useValue(rows$);
    const available = useValue(available$);
    const borderWidth = useValue(borderWidth$);
    const borderOpacity = useValue(borderOpacity$);
    const fillOpacity = useValue(fillOpacity$);
    const [descending, setDescending] = React.useState(false);
    React.useEffect(() => { trigger(CHANNEL, "RefreshDistrictNameRows"); }, []);

    const individualRows = React.useMemo(() => {
        const list = rows.filter(item => !item.global);
        // The backend already sorts names within each area type.
        if (!descending) return list;
        return list.filter(item => item.type !== 5).reverse().concat(list.filter(item => item.type === 5).reverse());
    }, [rows, descending]);

    const row = (item: DistrictNameRow) => (
        <DistrictNameColorRow key={item.global ? "all-" + item.type : item.entity.index + ":" + item.entity.version}
            row={item} {...props} />
    );

    const stepper = (label: string, tip: string, binding: number, kind: string, width = false) => {
        const value = Math.round(binding * 100);
        const min = width ? 30 : 0;
        const stepSize = width ? 10 : 5;
        const max = width ? 300 : 100;
        const step = (delta: number) => {
            // A vanilla reset can produce a non-grid value (e.g. 99%). Preserve it
            // until a click, then step to the next clean 5% / 10% increment.
            const next = delta < 0 ? (Math.ceil(value / stepSize) - 1) * stepSize : (Math.floor(value / stepSize) + 1) * stepSize;
            trigger(CHANNEL, "SetDistrict" + kind, Math.min(max, Math.max(min, next)) / 100);
        };
        const stepButton = (delta: number, inactive: boolean) => (
            <button type="button" aria-label={label + (delta < 0 ? " -" : " +") + stepSize + "%"} aria-disabled={inactive}
                className={`${styles.districtStepButton} ${inactive ? styles.districtIconInactive : ""}`}
                onClick={inactive ? undefined : () => step(delta)}>{delta < 0 ? "-" : "+"}</button>
        );
        return (
            <div className={styles.districtStepper}>
                <div className={styles.districtStepperHeading}>
                    <SideTooltip tooltip={props.tt(tip)} side="right">
                        <span className={styles.districtStepperLabel}>{label}</span>
                    </SideTooltip>
                    <DistrictIconAction compact tt={props.tt} icon="reset"
                        label={l("HoverColors.UI.DistrictNames.ResetControl") + ": " + label}
                        onClick={() => trigger(CHANNEL, "ResetDistrict" + kind)} />
                </div>
                <div className={styles.districtStepControl}>
                    {stepButton(-stepSize, value <= min)}
                    <span className={styles.districtStepValue}>{value}%</span>
                    {stepButton(stepSize, value >= max)}
                </div>
            </div>
        );
    };

    const globalRows = rows.filter(item => item.global);
    const listHeight = Math.min(218 - Math.max(0, globalRows.length - 1) * 28, individualRows.length * 28);
    const sortTip = l(descending ? "HoverColors.UI.DistrictNames.SortAZ" : "HoverColors.UI.DistrictNames.SortZA");
    return (
        <>
            <div className={styles.districtHeader}>
                <SideTooltip tooltip={props.tt(l("HoverColors.UI.DistrictNames.SessionOnly"))} side="right">
                    <div className={styles.districtHeaderTitle}>
                        <span>{l("HoverColors.UI.DistrictNames.Title")}</span>
                        <span className={styles.districtCount}>{individualRows.length}</span>
                    </div>
                </SideTooltip>
                <SideTooltip tooltip={props.tt(sortTip)} side="right">
                    <button type="button" className={styles.districtIconAction} aria-label={sortTip}
                        onClick={() => setDescending(value => !value)}>
                        <img src={descending ? sortZAIcon : sortAZIcon} alt="" />
                    </button>
                </SideTooltip>
                <DistrictIconAction tt={props.tt} icon="close" label={l("HoverColors.UI.DistrictNames.Close")}
                    onClick={props.onClose} />
            </div>
            {globalRows.map(row)}
            {props.areaControls}
            <div className={styles.districtStepperRow}>
                {stepper(l("HoverColors.UI.DistrictNames.Width"), l("HoverColors.UI.DistrictNames.WidthTip"), borderWidth, "BorderWidth", true)}
                {stepper(l("HoverColors.UI.DistrictNames.BorderOpacity"), l("HoverColors.UI.DistrictNames.BorderOpacityTip"), borderOpacity, "BorderOpacity")}
                {stepper(l("HoverColors.UI.DistrictNames.FillOpacity"), l("HoverColors.UI.DistrictNames.FillOpacityTip"), fillOpacity, "FillOpacity")}
            </div>
            <div className={styles.districtNameList}>
                {!available ? (
                    <div className={styles.districtNamesStatus}>{l("HoverColors.UI.DistrictNames.Unavailable")}</div>
                ) : individualRows.length === 0 ? (
                    <div className={styles.districtNamesStatus}>{l("HoverColors.UI.DistrictNames.Empty")}</div>
                ) : (
                    <Scrollable vertical horizontal={false} trackVisibility="scrollable" className={styles.districtNameScroll}
                        style={{ height: `${listHeight}rem` }}>
                        {individualRows.map(row)}
                    </Scrollable>
                )}
            </div>
        </>
    );
};
