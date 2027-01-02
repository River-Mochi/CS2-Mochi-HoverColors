// <copyright file="DistrictNameControls.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import React from "react";
import renameIcon from "../../../images/district-rename.svg";
import undoNameIcon from "../../../images/district-rename-undo.svg";
import applyNameIcon from "../../../images/district-rename-apply.svg";
import randomNameIcon from "../../../images/district-rename-random.svg";
import { useRepeatStep } from "../hooks/useRepeatStep";
import { bindValue, trigger, useValue } from "cs2/api";
import { Color, Entity } from "cs2/bindings";
import { CHANNEL, districtsLocked$ } from "../bindings/MochiPanelBindings";
import { DistrictLaunchRequest } from "../../entry/DistrictVisibilityLauncher";
import { usePanelLocalization, type LocaleKey } from "../../localization";
import { SideTooltip } from "../tooltip/SideTooltip";
import { PanelSectionToggle } from "./MochiPanelPieces";
import { Button, Scrollable } from "cs2/ui";
import sortAZIcon from "../../../images/sort-arrow-az.svg";
import sortZAIcon from "../../../images/sort-arrow-za.svg";
import resetIcon from "../../../images/intensity-reset.svg";
import markerFallbackIcon from "../../../images/DistrictMarkerFallback.svg";
import randomIcon from "../../../images/district-random.svg";
import eyeOnIcon from "../../../images/EyeOnTransparent.svg";
import eyeOffIcon from "../../../images/EyeOffRedSlash.svg";
import styles from "../../MochiColorPickerPanel.module.scss";

interface DistrictNameRow {
    entity: Entity;
    type: number;
    name: string;
    canUndoName: boolean;
    color: Color;
    custom: boolean;
    global: boolean;
    areaColor: Color;
    areaCustom: boolean;
    defaultFillOpacity: number;
    defaultEdgeOpacity: number;
}

const textScale$ = bindValue<number>(CHANNEL, "InterfaceTextScale", 1);
const rows$ = bindValue<DistrictNameRow[]>(CHANNEL, "DistrictNameRows", []);
const parksAvailable$ = bindValue<boolean>(CHANNEL, "ParkDistrictsAvailable", false);
const parksLocked$ = bindValue<boolean>(CHANNEL, "ParkDistrictsLocked", false);
const areasAvailable$ = bindValue<boolean>(CHANNEL, "IndividualDistrictAreasAvailable", false);
const available$ = bindValue<boolean>(CHANNEL, "DistrictNamesAvailable", false);
const nameVisibilityAvailable$ = bindValue<boolean>(CHANNEL, "DistrictNameVisibilityAvailable", false);
const cityNamesVisible$ = bindValue<boolean>(CHANNEL, "CityDistrictNamesVisible", true);
const parkNamesVisible$ = bindValue<boolean>(CHANNEL, "ParkDistrictNamesVisible", true);
const cityAreasVisible$ = bindValue<boolean>(CHANNEL, "CityDistrictAreasVisible", false);
const parkAreasVisible$ = bindValue<boolean>(CHANNEL, "ParkDistrictAreasVisible", false);
const borderWidth$ = bindValue<number>(CHANNEL, "DistrictBorderWidth", 1);
const drawingWidth$ = bindValue<number>(CHANNEL, "DistrictDrawingWidth", 1);
const borderOpacity$ = bindValue<number>(CHANNEL, "DistrictBorderOpacity", 0.5);
const fillOpacity$ = bindValue<number>(CHANNEL, "DistrictFillOpacity", 0.25);
const parkBorderWidth$ = bindValue<number>(CHANNEL, "ParkDistrictBorderWidth", 1);
const parkBorderOpacity$ = bindValue<number>(CHANNEL, "ParkDistrictBorderOpacity", -1);
const parkFillOpacity$ = bindValue<number>(CHANNEL, "ParkDistrictFillOpacity", -1);
const districtZoom$ = bindValue<boolean>(CHANNEL, "DistrictScaleWithZoom", false);
const parkZoom$ = bindValue<boolean>(CHANNEL, "ParkDistrictScaleWithZoom", false);
const districtGlow$ = bindValue<number>(CHANNEL, "DistrictGlowStrength", 1);
const parkGlow$ = bindValue<number>(CHANNEL, "ParkDistrictGlowStrength", 1);
const appearanceExpanded$ = bindValue<boolean>(CHANNEL, "DistrictAppearanceExpanded", true);

interface RenameDraft { name: string; index: number; }
interface RenamePreview extends RenameDraft { entity: Entity; request: number; }
const renamePreview$ = bindValue<RenamePreview | null>(CHANNEL, "DistrictRenamePreview", null);
const maxDistrictNameLength = 64;
let nextRenameRequest = 0;
const entityKey = (entity: Entity) => entity.index + ":" + entity.version;

type TooltipFn = (text: string) => React.ReactNode | undefined;

interface Props {
    ColorField: React.ComponentType<any>;
    focusDisabled: any;
    areaColor: Color;
    onPickerOpenChange: (open: boolean) => void;
    tt: TooltipFn;
}

interface ControlsProps extends Props {
    launch?: DistrictLaunchRequest;
    districtEditActive: boolean;
    menuRef: React.RefObject<HTMLDivElement>;
    onGlobalAreaChange: (color: Color) => void;
    onGlobalAreaReset: () => void;
    onClose: () => void;
    onLayoutChanged: () => void;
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
    label: string; icon: "reset" | "marker" | "random" | "close" | "apply"; onClick: () => void; inactive?: boolean; compact?: boolean; tt: TooltipFn;
}) => (
    <SideTooltip tooltip={tt(label)} side="right">
        <button type="button" aria-label={label} aria-disabled={inactive}
            className={`${styles.districtIconAction} ${icon === "close" ? styles.districtCloseAction : ""} ${inactive ? styles.districtIconInactive : ""} ${compact ? styles.districtIconCompact : ""}`}
            onClick={inactive ? undefined : onClick}>
            {icon === "marker" ? (
                <img src="Media/Game/Icons/MapMarker.svg" alt="" style={{ width: "18rem", height: "18rem" }}
                    onError={event => {
                        if (event.currentTarget.getAttribute("src") !== markerFallbackIcon)
                            event.currentTarget.src = markerFallbackIcon;
                    }} />
            ) : <img src={icon === "close" ? "Media/Glyphs/Close.svg" : icon === "reset" ? resetIcon : icon === "apply" ? applyNameIcon : randomIcon} alt="" />}
        </button>
    </SideTooltip>
);

const rgb = (color: Color) => `rgb(${Math.round(color.r * 255)}, ${Math.round(color.g * 255)}, ${Math.round(color.b * 255)})`;

// Both global color rows share the same swatch layout. Individual rows
// give the strip a larger click target without taking width from names.
const DistrictPicker = ({ color, change, ColorField, focusDisabled, onPickerOpenChange, label, tt, global = false, name, unavailable = false, alpha = false }: Props & {
    color: Color; change: (color: Color) => void; label: string; global?: boolean; name?: string; unavailable?: boolean; alpha?: boolean;
}) => {
    const ref = React.useRef<HTMLDivElement>(null);
    const [direction, setDirection] = React.useState<"up" | "down">("up");
    const updateDirection = () => {
        const rect = ref.current?.getBoundingClientRect();
        if (rect) setDirection(window.innerHeight - rect.bottom > rect.top ? "down" : "up");
    };
    const dimName = 0.2126 * color.r + 0.7152 * color.g + 0.0722 * color.b < 0.36;
    return (
        <SideTooltip tooltip={tt(label)} side="right">
            <div ref={ref} onMouseDown={updateDirection} onMouseOver={updateDirection}
                className={name !== undefined ? styles.districtNamePicker : global ? styles.districtGlobalSwatch : styles.districtAreaPicker}>
                {name !== undefined ? (
                    <span className={`${styles.districtNamePreview} ${dimName ? styles.districtNamePreviewDark : ""}`} style={{ color: rgb(color) }}>{name}</span>
                ) : <span className={global ? styles.districtGlobalSwatchPreview : styles.districtAreaStrip} style={{ backgroundColor: rgb(color) }} />}
                {!unavailable && <ColorField focusKey={focusDisabled} className={styles.districtColorField}
                    value={color} alpha={alpha} popupDirection={direction} hideHint={true}
                    hexInput={true} colorWheel={false} onChange={change}
                    onOpenPicker={() => onPickerOpenChange(true)} onClosePicker={() => onPickerOpenChange(false)} />}
            </div>
        </SideTooltip>
    );
};

const DistrictNameColorRow = ({ row, editing, onToggleRename, ...props }: ControlsProps & {
    row: DistrictNameRow; areasAvailable: boolean; editing: boolean; onToggleRename: () => void;
}) => {
    const l = usePanelLocalization();
    const changeName = (color: Color) => trigger(CHANNEL, "SetDistrictNameColor", row.entity, color.r, color.g, color.b);
    const changeArea = (color: Color) => trigger(CHANNEL, "SetIndividualDistrictAreaColor", row.entity, color.r, color.g, color.b);
    const reset = () => {
        trigger(CHANNEL, "ResetDistrictNameColor", row.entity);
        trigger(CHANNEL, "ResetIndividualDistrictAreaColor", row.entity);
    };
    return (
        <div className={`${styles.districtMenuRow} ${styles.districtNameRow}`}>
            <DistrictPicker {...props} color={row.areaColor} change={changeArea}
                label={l(props.areasAvailable ? "HoverColors.UI.DistrictNames.EditIndividualArea" : "HoverColors.UI.DistrictNames.AreaUnavailable")}
                unavailable={!props.areasAvailable} />
            <DistrictPicker {...props} color={row.color} change={changeName} name={row.name}
                label={row.name + " · " + l("HoverColors.UI.DistrictNames.EditColor")} />
            <SideTooltip tooltip={editing ? undefined : props.tt(l("HoverColors.UI.DistrictNames.Rename"))} side="right" hideOnClick>
                <button type="button" aria-label={l("HoverColors.UI.DistrictNames.Rename")} aria-pressed={editing}
                    className={`${styles.districtIconAction} ${styles.districtPencil} ${editing ? styles.districtPencilActive : ""}`} onClick={onToggleRename}>
                    <img src={renameIcon} alt="" />
                </button>
            </SideTooltip>
            <DistrictIconAction tt={props.tt} icon="random"
                onClick={() => {
                    changeName(randomDistrictColor(row.color));
                    if (props.areasAvailable) changeArea(randomDistrictColor(row.areaColor));
                }} label={l("HoverColors.UI.DistrictNames.RandomBoth")} />
            <DistrictIconAction tt={props.tt} icon="reset" onClick={reset} inactive={!row.custom && !row.areaCustom}
                label={l("HoverColors.UI.DistrictNames.ResetBoth")} />
            <DistrictIconAction tt={props.tt} icon="marker" onClick={() => trigger("camera", "focusEntity", row.entity)}
                label={l("HoverColors.UI.DistrictNames.Focus") + ": " + row.name} />
        </div>
    );
};

const DistrictRenameEditor = ({ row, close, tt }: { row: DistrictNameRow; close: () => void; tt: TooltipFn }) => {
    const l = usePanelLocalization();
    const editorRef = React.useRef<HTMLDivElement>(null);
    const preview = useValue(renamePreview$);
    const [draft, setDraft] = React.useState<RenameDraft>({ name: row.name, index: -1 });
    const [history, setHistory] = React.useState<RenameDraft[]>([]);
    const [pending, setPending] = React.useState(0);
    const [failed, setFailed] = React.useState(false);
    const originalName = React.useRef(row.name);
    const appliedDraft = React.useRef<RenameDraft | null>(null);
    React.useEffect(() => {
        if (row.name === originalName.current) return;
        originalName.current = row.name;
        const applied = appliedDraft.current;
        appliedDraft.current = null;
        setDraft(applied?.name === row.name ? applied : { name: row.name, index: -1 });
        // Keep three alternatives plus the applied draft while deciding.
        // One ordinary rename uses the native applied-name undo stack instead.
        setHistory(old => applied?.name === row.name && old.length > 1 ? old : []);
        setPending(0);
        setFailed(false);
    }, [row.name]);
    React.useEffect(() => {
        if (!pending || !preview || preview.request !== pending || entityKey(preview.entity) !== entityKey(row.entity)) return;
        setPending(0);
        if (preview.index < 0 || !preview.name) { setFailed(true); return; }
        if (preview.name === draft.name) { setFailed(true); return; }
        setHistory(old => [...old.filter(item => item.name !== draft.name && item.name !== preview.name), draft].slice(-3));
        setDraft({ name: preview.name, index: preview.index });
    }, [preview, pending, row.entity, draft]);
    const canApply = !pending && !!draft.name.trim() && draft.name.trim() !== row.name &&
        (draft.index >= 0 || draft.name.trim().length <= maxDistrictNameLength);
    const apply = () => {
        if (!canApply) return;
        appliedDraft.current = { name: draft.name.trim(), index: draft.index };
        if (draft.index >= 0) trigger(CHANNEL, "ApplyRandomDistrictName", row.entity, draft.index, draft.name, originalName.current);
        else trigger(CHANNEL, "RenameDistrict", row.entity, draft.name.trim(), originalName.current);
        close();
    };
    const action = (key: LocaleKey, icon: string, inactive: boolean, click: () => void) => (
        <SideTooltip tooltip={tt(l(key))} side="below" avoidRef={editorRef} hideOnClick>
            <button type="button" aria-label={l(key)} aria-disabled={inactive}
                className={`${styles.districtIconAction} ${styles.districtRenameAction} ${inactive ? styles.districtIconInactive : ""}`}
                onClick={inactive ? undefined : click}><img src={icon} alt="" /></button>
        </SideTooltip>
    );
    return <div ref={editorRef} className={styles.districtRenameRow}>
        <input type="text" className={styles.districtRenameInput} value={draft.name} maxLength={maxDistrictNameLength}
            aria-label={l("HoverColors.UI.DistrictNames.Rename")}
            onChange={event => {
                setPending(0); setFailed(false);
                let name = event.target.value.slice(0, maxDistrictNameLength);
                // Never leave half of a UTF-16 surrogate pair after a pasted name is capped.
                if (/[\uD800-\uDBFF]$/.test(name)) name = name.slice(0, -1);
                // Remember a draft once per typing session, not once per keystroke.
                if (draft.index >= 0 || draft.name === row.name) setHistory(old => [...old.filter(item => item.name !== draft.name), draft].slice(-3));
                setDraft({ name, index: -1 });
            }}
            onKeyUp={event => event.stopPropagation()}
            onKeyDown={event => {
                event.stopPropagation();
                if (event.nativeEvent.isComposing) return;
                if (event.key === "Enter" || event.key === "Escape") {
                    event.preventDefault();
                    if (event.key === "Enter") apply(); else close();
                }
            }} />
        {action(failed ? "HoverColors.UI.DistrictNames.RandomNameUnavailable" : "HoverColors.UI.DistrictNames.PreviewRandomName", randomNameIcon, !!pending, () => {
            const request = ++nextRenameRequest;
            setPending(request); setFailed(false);
            trigger(CHANNEL, "PreviewDistrictName", row.entity, request);
        })}
        {action(history.length ? "HoverColors.UI.DistrictNames.CycleNames" : "HoverColors.UI.DistrictNames.UndoName", undoNameIcon, !!pending || (!history.length && draft.name === row.name && !row.canUndoName), () => {
            if (history.length) {
                // Cycle recent previews instead of consuming them. Apply still commits explicitly.
                setDraft(history[history.length - 1]);
                setHistory(old => [draft, ...old.slice(0, -1)].filter((item, i, list) =>
                    item.name !== history[history.length - 1].name && list.findIndex(other => other.name === item.name) === i).slice(-3));
            } else if (draft.name !== row.name) {
                setDraft({ name: row.name, index: -1 });
            } else {
                trigger(CHANNEL, "UndoDistrictName", row.entity, row.name);
            }
            setFailed(false);
        })}
        {action("HoverColors.UI.DistrictNames.ApplyName", applyNameIcon, !canApply, apply)}
    </div>;
};

const RepeatDistrictButton = ({ label, inactive, action, children }: {
    label: string; inactive: boolean; action: () => boolean; children: React.ReactNode;
}) => {
    const { select, ...mouse } = useRepeatStep(action, inactive);
    return <button type="button" aria-label={label} aria-disabled={inactive}
        className={`${styles.districtStepButton} ${inactive ? styles.districtIconInactive : ""}`}
        {...mouse} onClick={select}>{children}</button>;
};

export const DistrictNameControls = (props: ControlsProps) => {
    const l = usePanelLocalization();
    const rows = useValue(rows$);
    const available = useValue(available$);
    const nameVisibilityAvailable = useValue(nameVisibilityAvailable$);
    const cityNamesVisible = useValue(cityNamesVisible$);
    const parkNamesVisible = useValue(parkNamesVisible$);
    const cityAreasVisible = useValue(cityAreasVisible$);
    const parkAreasVisible = useValue(parkAreasVisible$);
    const areasAvailable = useValue(areasAvailable$);
    const parksAvailable = useValue(parksAvailable$);
    const parksLocked = useValue(parksLocked$);
    const districtsLocked = useValue(districtsLocked$);
    const textScale = useValue(textScale$);
    const borderWidth = useValue(borderWidth$);
    const drawingWidth = useValue(drawingWidth$);
    const borderOpacity = useValue(borderOpacity$);
    const fillOpacity = useValue(fillOpacity$);
    const parkBorderWidth = useValue(parkBorderWidth$);
    const parkBorderOpacity = useValue(parkBorderOpacity$);
    const parkFillOpacity = useValue(parkFillOpacity$);
    const districtZoom = useValue(districtZoom$);
    const parkZoom = useValue(parkZoom$);
    const districtGlow = useValue(districtGlow$);
    const parkGlow = useValue(parkGlow$);
    const appearanceExpanded = useValue(appearanceExpanded$);
    const [descending, setDescending] = React.useState(false);
    const [parks, setParks] = React.useState(props.launch?.park ?? false);
    React.useEffect(() => {
        if (props.launch) setParks(props.launch.park);
    }, [props.launch]);
    React.useEffect(() => {
        trigger(CHANNEL, "RefreshDistrictNameRows");
        return () => { trigger(CHANNEL, "ClearDistrictRenameHistory"); };
    }, []);
    // Preserve a requested park tab while its availability bindings initialize.
    // The effective type below still prevents access to unavailable parks.
    React.useEffect(() => {
        if (parksLocked) setParks(false);
    }, [parksLocked]);
    const type = parks && parksAvailable && !parksLocked ? 5 : 1;
    const appearancePrefix = type === 5 ? "ParkDistrict" : "District";
    const scaleWithZoom = type === 5 ? parkZoom : districtZoom;
    const individualRows = React.useMemo(() => {
        const list = rows.filter(item => !item.global && item.type === type);
        return descending ? list.reverse() : list;
    }, [rows, descending, type]);
    const [editingKey, setEditingKey] = React.useState<string | null>(null);
    const [frozenOrder, setFrozenOrder] = React.useState<string[]>([]);
    const closeRename = React.useCallback(() => { setEditingKey(null); setFrozenOrder([]); }, []);
    React.useEffect(() => { if (props.launch) closeRename(); }, [props.launch, closeRename]);
    React.useEffect(() => {
        if (!editingKey) return;
        const closeOutside = (event: MouseEvent) => {
            if (!props.menuRef.current?.contains(event.target as Node)) closeRename();
        };
        document.addEventListener("mousedown", closeOutside);
        return () => document.removeEventListener("mousedown", closeOutside);
    }, [editingKey, closeRename, props.menuRef]);
    React.useEffect(() => {
        if (editingKey && (!available || districtsLocked || !individualRows.some(row => entityKey(row.entity) === editingKey))) closeRename();
    }, [individualRows, editingKey, available, districtsLocked]);
    const displayRows = React.useMemo(() => {
        if (!editingKey) return individualRows;
        const order = new Map(frozenOrder.map((key, index) => [key, index]));
        return [...individualRows].sort((a, b) =>
            (order.get(entityKey(a.entity)) ?? frozenOrder.length) - (order.get(entityKey(b.entity)) ?? frozenOrder.length));
    }, [individualRows, editingKey, frozenOrder]);
    const listRef = React.useRef<HTMLDivElement>(null);
    const scrollRef = React.useRef<HTMLDivElement>(null);
    const renameAnchorRef = React.useRef<HTMLDivElement>(null);
    const renameOverlayRef = React.useRef<HTMLDivElement>(null);
    const renameScrollUpdate = React.useRef<(() => void) | null>(null);
    const editingRow = displayRows.find(row => entityKey(row.entity) === editingKey);
    // Keep the editor outside the scroll clipping region, anchored to the selected row.
    React.useLayoutEffect(() => {
        if (!editingKey) return;
        const update = () => {
            const list = listRef.current;
            const anchor = renameAnchorRef.current;
            const overlay = renameOverlayRef.current;
            if (!list || !anchor || !overlay) return;
            const bounds = list.getBoundingClientRect();
            const scroll = scrollRef.current;
            const scrollBounds = typeof scroll?.getBoundingClientRect === "function" ? scroll.getBoundingClientRect() : undefined;
            const visibleTop = Math.max(bounds.top, scrollBounds && scrollBounds.height > 0 ? scrollBounds.top : bounds.top);
            const visibleBottom = Math.min(bounds.bottom, scrollBounds && scrollBounds.height > 0 ? scrollBounds.bottom : bounds.bottom);
            const row = anchor.getBoundingClientRect();
            if (row.bottom <= visibleTop || row.top >= visibleBottom) {
                overlay.style.visibility = "hidden";
                return;
            }

            // A constrained flyout can itself clip the editor; respect its edges in that case.
            const menu = props.menuRef.current;
            const clipped = menu?.style.overflowY === "auto";
            const menuBounds = clipped ? menu?.getBoundingClientRect() : undefined;
            const minX = Math.max(0, menuBounds?.left ?? 0);
            const maxX = Math.min(window.innerWidth, menuBounds?.right ?? window.innerWidth);
            const minY = Math.max(0, menuBounds?.top ?? 0);
            const maxY = Math.min(window.innerHeight - 4, menuBounds?.bottom ?? window.innerHeight);
            const width = Math.min(row.width * 1.25, Math.max(0, maxX - minX));
            const left = Math.max(minX, Math.min(row.left, maxX - width));
            overlay.style.left = (left - bounds.left - list.clientLeft) + "px";
            overlay.style.width = width + "px";
            const height = overlay.getBoundingClientRect().height || row.height * 1.5;
            // Prefer below; flip above near the bottom of the screen instead of clipping.
            const preferredTop = row.bottom + height <= maxY || row.top - height < minY
                ? row.bottom : row.top - height;
            const top = Math.max(minY, Math.min(preferredTop, maxY - height));
            overlay.style.top = (top - bounds.top - list.clientTop) + "px";
            overlay.style.visibility = "visible";
        };

        // Native Scrollable notifications can precede Cohtml's layout update.
        // Measure on the next two frames and once after scrolling settles, only while editing.
        let frame = 0;
        let settle = 0;
        const scheduleUpdate = () => {
            if (!frame) {
                frame = requestAnimationFrame(() => {
                    update();
                    frame = requestAnimationFrame(() => { frame = 0; update(); });
                });
            }
            if (settle) window.clearTimeout(settle);
            settle = window.setTimeout(() => { settle = 0; update(); }, 80);
        };
        renameScrollUpdate.current = scheduleUpdate;
        update();
        scheduleUpdate();
        const menu = props.menuRef.current;
        menu?.addEventListener("scroll", scheduleUpdate, true);
        menu?.addEventListener("wheel", scheduleUpdate, true);
        window.addEventListener("resize", scheduleUpdate);
        return () => {
            renameScrollUpdate.current = null;
            if (frame) cancelAnimationFrame(frame);
            if (settle) window.clearTimeout(settle);
            menu?.removeEventListener("scroll", scheduleUpdate, true);
            menu?.removeEventListener("wheel", scheduleUpdate, true);
            window.removeEventListener("resize", scheduleUpdate);
        };
    }, [editingKey, displayRows, textScale, props.menuRef]);
    // Recheck placement when the containing panel is moved or laid out again.
    React.useLayoutEffect(() => { renameScrollUpdate.current?.(); });
    const launchRowRef = React.useRef<HTMLDivElement>(null);
    const handledLaunch = React.useRef<DistrictLaunchRequest>();
    React.useLayoutEffect(() => {
        if (!props.launch || handledLaunch.current === props.launch || !launchRowRef.current) return;
        const row = launchRowRef.current;
        if (typeof row.scrollIntoView !== "function") return;
        try {
            row.scrollIntoView({ block: "nearest" });
        } catch {
            // Older Cohtml implementations may only accept the boolean overload.
            try { row.scrollIntoView(false); } catch { return; }
        }
        handledLaunch.current = props.launch;
    }, [props.launch, displayRows, type]);
    const global = rows.find(item => item.global && item.type === type);
    const globalArea = type === 1 ? props.areaColor : global?.areaColor;
    // "All" pickers never clear individual colors; only the Reset All buttons do.
    const changeGlobalArea = (color: Color) => {
        if (type === 1) props.onGlobalAreaChange(color);
        else trigger(CHANNEL, "SetAllParkAreaColors", color.r, color.g, color.b);
    };
    const resetGlobalArea = () => {
        trigger(CHANNEL, "ResetAllDistrictAreaColors", type);
    };
    const visibilityEye = (name: boolean) => {
        const visible = name ? (type === 5 ? parkNamesVisible : cityNamesVisible)
            : (type === 5 ? parkAreasVisible : cityAreasVisible);
        const inactive = districtsLocked || (name && !nameVisibilityAvailable);
        const label = l(name
            ? visible ? "HoverColors.UI.DistrictNames.HideNames" : "HoverColors.UI.DistrictNames.ShowNames"
            : visible ? "HoverColors.UI.DistrictNames.HideAreas" : "HoverColors.UI.DistrictNames.ShowAreas");
        return (
            <SideTooltip tooltip={props.tt(label)} side="right">
                <button type="button" className={`${styles.districtIconAction} ${styles.districtVisibilityEye} ${inactive ? styles.districtIconInactive : ""}`}
                    aria-label={label} aria-pressed={visible} aria-disabled={inactive}
                    onClick={inactive ? undefined : () => trigger(CHANNEL, name ? "ToggleDistrictNames" : "ToggleDistrictAreas", type)}>
                    <img src={visible ? eyeOnIcon : eyeOffIcon} alt="" />
                </button>
            </SideTooltip>
        );
    };
    const globalRow = (name: boolean, color: Color) => (
        <div className={styles.districtMenuRow}>
            <DistrictPicker {...props} global color={color} alpha={!name && type === 1}
                label={l("HoverColors.UI.DistrictNames.EditAll")}
                change={name ? c => trigger(CHANNEL, "SetAllDistrictNameColors", type, c.r, c.g, c.b) : changeGlobalArea}
                unavailable={!name && type === 5 && !areasAvailable} />
            <span className={styles.districtMenuName}>{l(name
                ? type === 5 ? "HoverColors.UI.DistrictNames.AllParks" : "HoverColors.UI.DistrictNames.AllDistricts"
                : type === 5 ? "HoverColors.UI.DistrictNames.AllParkAreas" : "HoverColors.UI.DistrictMenu.AllDistricts")}</span>
            {visibilityEye(name)}
            <DistrictIconAction tt={props.tt} icon="apply" label={l(name ? "HoverColors.UI.DistrictNames.ApplyAllNames" : "HoverColors.UI.DistrictNames.ApplyAllAreas")}
                inactive={districtsLocked || (!name && !areasAvailable)}
                onClick={() => trigger(CHANNEL, name ? "ApplyAllDistrictNameColors" : "ApplyAllDistrictAreaColors", type)} />
            <DistrictIconAction tt={props.tt} icon="random" label={l(name ? "HoverColors.UI.DistrictNames.RandomAllNames" : "HoverColors.UI.DistrictNames.RandomAllAreas")}
                inactive={!name && !areasAvailable}
                onClick={() => {
                    if (name) trigger(CHANNEL, "RandomizeAllDistrictNameColors", type);
                    else trigger(CHANNEL, "RandomizeAllDistrictAreaColors", type);
                }} />
            <DistrictIconAction tt={props.tt} icon="reset"
                inactive={name ? !global?.custom : type === 5 && !global?.areaCustom}
                label={l(name
                    ? type === 5 ? "HoverColors.UI.DistrictNames.ResetAllParkNames" : "HoverColors.UI.DistrictNames.ResetAllDistrictNames"
                    : type === 5 ? "HoverColors.UI.DistrictNames.ResetAllParkAreas" : "HoverColors.UI.DistrictNames.ResetAllDistrictAreas")}
                onClick={name ? () => trigger(CHANNEL, "ResetAllDistrictNameColors", type) : resetGlobalArea} />
        </div>
    );

    const stepper = (label: string, tip: string, binding: number, kind: string, width = false) => {
        const prefix = kind === "DrawingWidth" ? "District" : appearancePrefix;
        const value = Math.round(binding * 100);
        const min = width ? (kind === "DrawingWidth" ? 20 : 30) : 0;
        const stepSize = width ? 10 : 5;
        const max = width ? (kind === "DrawingWidth" ? 200 : 300) : 100;
        const step = (delta: number) => {
            // A vanilla reset can produce a non-grid value (e.g. 99%). Preserve it
            // until a click, then step to the next clean 5% / 10% increment.
            const next = delta < 0 ? (Math.ceil(value / stepSize) - 1) * stepSize : (Math.floor(value / stepSize) + 1) * stepSize;
            const clamped = Math.min(max, Math.max(min, next));
            if (clamped === value) return false;
            trigger(CHANNEL, "Set" + prefix + kind, clamped / 100);
            return clamped > min && clamped < max;
        };
        const stepButton = (delta: number, inactive: boolean) => (
            <RepeatDistrictButton label={label + (delta < 0 ? " -" : " +") + stepSize + "%"} inactive={inactive}
                action={() => step(delta)}>{delta < 0 ? "-" : "+"}</RepeatDistrictButton>
        );
        const heading = (
            <div className={`${styles.districtStepperHeading} ${kind === "FillOpacity" ? styles.districtFillHeading : ""}`}>
                <SideTooltip tooltip={props.tt(tip)} side="right">
                    <span className={styles.districtStepperLabel}>{label}</span>
                </SideTooltip>
                <DistrictIconAction compact tt={props.tt} icon="reset"
                    label={l("HoverColors.UI.DistrictNames.ResetControl") + ": " + label}
                    onClick={() => trigger(CHANNEL, "Reset" + prefix + kind)} />
            </div>
        );
        return (
            <div className={`${styles.districtStepper} ${kind === "DrawingWidth" ? styles.districtDrawingStepper : ""}`}>
                {heading}
                <div className={styles.districtStepControl}>
                    {stepButton(-stepSize, value <= min)}
                    <div className={styles.districtStepValue}>{`${value}%`}</div>
                    {stepButton(stepSize, value >= max)}
                </div>
            </div>
        );
    };

    const listHeight = Math.min(218, individualRows.length * Math.max(28, 24 * textScale + 4));
    React.useLayoutEffect(() => {
        props.onLayoutChanged();
    }, [listHeight, type, available, parksAvailable, appearanceExpanded, !!global, !!globalArea, props.onLayoutChanged]);
    const sortTip = l(descending ? "HoverColors.UI.DistrictNames.SortZA" : "HoverColors.UI.DistrictNames.SortAZ");
    const districtCount = rows.filter(item => !item.global && item.type === 1).length;
    const parkCount = rows.filter(item => !item.global && item.type === 5).length;
    const tab = (isPark: boolean, count: number) => (
        <SideTooltip tooltip={props.tt(l(isPark ? parksLocked ? "HoverColors.UI.Tooltip.ParkDistrictsLocked" : "HoverColors.UI.DistrictNames.Parks" : "HoverColors.UI.DistrictNames.Title"))} side="right">
        <button type="button" className={`${(type === 5) === isPark ? styles.districtTabActive : styles.districtTab} ${isPark && parksLocked ? styles.districtIconInactive : ""}`}
            aria-pressed={(type === 5) === isPark} aria-disabled={isPark && parksLocked}
            onClick={isPark && parksLocked ? undefined : () => {
                closeRename();
                setParks(isPark);
            }}>
            <span className={styles.districtTabLabel}>{l(isPark ? "HoverColors.UI.DistrictNames.Parks" : "HoverColors.UI.DistrictNames.Title")}</span>
            <span className={styles.districtCount}>{count}</span>
        </button>
        </SideTooltip>
    );
    return (
        <>
            <div className={styles.districtHeader}>
                    <div className={styles.districtTabs}>
                        {tab(false, districtCount)}
                        {parksAvailable && tab(true, parkCount)}
                    </div>
                <DistrictIconAction tt={props.tt} icon="close" label={l("HoverColors.UI.DistrictNames.Close")}
                    onClick={props.onClose} />
            </div>
            {global && globalRow(true, global.color)}
            {globalArea && globalRow(false, globalArea)}
            <PanelSectionToggle label={l("HoverColors.UI.Section.Appearance")} expanded={appearanceExpanded}
                onToggle={() => trigger(CHANNEL, "SetDistrictAppearanceExpanded", !appearanceExpanded)} focusDisabled={props.focusDisabled} />
            {appearanceExpanded && <>
                <div key={type} className={styles.districtStepperRow}>
                    {stepper(l("HoverColors.UI.DistrictNames.Width"), l("HoverColors.UI.DistrictNames.WidthTip"), type === 5 ? parkBorderWidth : borderWidth, "BorderWidth", true)}
                    {stepper(l("HoverColors.UI.DistrictNames.BorderOpacity"), l("HoverColors.UI.DistrictNames.BorderOpacityTip"), type === 5 ? parkBorderOpacity >= 0 ? parkBorderOpacity : global?.defaultEdgeOpacity ?? 0.5 : borderOpacity, "BorderOpacity")}
                    {stepper(l("HoverColors.UI.DistrictNames.FillOpacity"), l("HoverColors.UI.DistrictNames.FillOpacityTip"), type === 5 ? parkFillOpacity >= 0 ? parkFillOpacity : (global?.defaultFillOpacity ?? 1) * 0.25 : fillOpacity, "FillOpacity")}
                </div>
                <div className={styles.districtStepperRow}>
                    {stepper(l("HoverColors.UI.DistrictNames.DrawingWidth"), l("HoverColors.UI.DistrictNames.DrawingWidthTip"), drawingWidth, "DrawingWidth", true)}
                    {stepper(l("HoverColors.UI.DistrictNames.GlowStrength"), l("HoverColors.UI.DistrictNames.GlowStrengthTip"), type === 5 ? parkGlow : districtGlow, "GlowStrength")}
                </div>
            </>}
            <div className={styles.districtListToolbar}>
                <SideTooltip tooltip={props.tt(sortTip)} side="right">
                    <button type="button" className={`${styles.districtIconAction} ${styles.districtHeaderHover}`} aria-label={sortTip}
                        onClick={editingKey ? undefined : () => setDescending(value => !value)} aria-disabled={!!editingKey}>
                        <img src={descending ? sortZAIcon : sortAZIcon} alt="" />
                    </button>
                </SideTooltip>
                <div className={styles.districtZoomOption}>
                    <SideTooltip tooltip={props.tt(l("HoverColors.UI.DistrictNames.ScaleWithZoomTip"))} side="right">
                        <Button variant="icon" focusKey={props.focusDisabled} className={styles.areaZoomToggle}
                            aria-pressed={scaleWithZoom} onSelect={() => trigger(CHANNEL, "Set" + appearancePrefix + "ScaleWithZoom", !scaleWithZoom)}>
                            <span className={`${styles.areaZoomCheck} ${scaleWithZoom ? styles.areaZoomChecked : ""}`} aria-hidden="true">
                                {scaleWithZoom && <span className={styles.areaZoomTick} />}
                            </span>
                            <span className={styles.areaZoomLabel}>{l("HoverColors.UI.Label.ScaleWithZoom")}</span>
                        </Button>
                    </SideTooltip>
                </div>
            </div>

            <div ref={listRef} className={styles.districtNameList} style={{ position: "relative" }}>
                {!available ? (
                    <div className={styles.districtNamesStatus}>{l("HoverColors.UI.DistrictNames.Unavailable")}</div>
                ) : individualRows.length === 0 ? (
                    <div className={styles.districtNamesStatus}>{l("HoverColors.UI.DistrictNames.Empty")}</div>
                ) : (
                    <Scrollable ref={scrollRef} vertical horizontal={false} trackVisibility="scrollable" className={styles.districtNameScroll}
                        onScroll={() => renameScrollUpdate.current?.()} style={{ height: `${listHeight}rem` }}>
                        {displayRows.map(item => {
                            const key = entityKey(item.entity);
                            const editing = editingKey === key;
                            return <div key={key} ref={props.launch && key === entityKey(props.launch.entity) ? launchRowRef : undefined}>
                                <div ref={editing ? renameAnchorRef : undefined}>
                                <DistrictNameColorRow row={item} {...props} areasAvailable={areasAvailable}
                                    editing={editing} onToggleRename={() => {
                                        if (editing) closeRename();
                                        else { setFrozenOrder(displayRows.map(row => entityKey(row.entity))); setEditingKey(key); }
                                    }} />
                                </div>
                            </div>;
                        })}
                    </Scrollable>
                )}
                {editingRow && <div key={editingKey} ref={renameOverlayRef} style={{ position: "absolute", zIndex: 10, visibility: "hidden", backgroundColor: "rgb(38, 53, 65)", pointerEvents: "auto" }}>
                    <DistrictRenameEditor row={editingRow} close={closeRename} tt={props.tt} />
                </div>}
            </div>
        </>
    );
};
