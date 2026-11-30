// <copyright file="MochiPanelControlRows.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: UI/src/panel/components/MochiPanelControlRows.tsx
// Purpose: Visual rows for Outline, Fill, and Guidelines. Logic/state stays in MochiColorPickerPanel.tsx.

import React from "react";
import { Button } from "cs2/ui";
import { trigger, useValue } from "cs2/api";
import { CHANNEL, roadRailEngineerAvailable$ } from "../bindings/MochiPanelBindings";
import { Color } from "cs2/bindings";
import { SideTooltip } from "../tooltip/SideTooltip";
import { MochiSlider } from "./MochiSlider";
import { PanelSectionToggle, PresetSlotButton } from "./MochiPanelPieces";
import {
  compactSwatchStyle,
  holdBarStyle,
  presetNumberColor,
  presetPreviewStyle,
} from "../helpers/MochiPanelColorUtils";
import { useMochiPanelText } from "../hooks/useMochiPanelText";
import fillIconSrc from "../../../images/MainElements-Fill3.svg";
import outlineThicknessIconSrc from "../../../images/outline-thickness.svg";
import outlineIconSrc from "../../../images/MainElements_short_bigTriangle.svg";
import guidelinesIconSrc from "../../../images/GuideLines4.svg";
import protractorIcon from "../../../images/protractor.svg";
import switchIconSrc from "../../../images/icon-dbl-arrows.svg";
import styles from "../../MochiColorPickerPanel.module.scss";

type PickerDirection = "up" | "down";
type TooltipFn = (text: string) => React.ReactElement | undefined;
type ColorFieldComponent = React.ComponentType<any>;
type PanelText = ReturnType<typeof useMochiPanelText>;

interface MochiPanelControlRowsProps {
  text: PanelText;
  tt: TooltipFn;
  ColorField: ColorFieldComponent;
  focusDisabled: any;
  numberFieldClass: string;
  useDarkerPanel: boolean;
  collapsed: boolean;
  guidelinesExpanded: boolean;
  handleToggleGuidelines: () => void;

  outline: Color;
  ownerColor: Color;
  fillA: number;
  fillColor: Color;
  outlineThicknessScale: number;
  guidelineDashedThicknessScale: number;
  roadAngleTooltipsHidden: boolean;
  guidelineLinesColor: Color;
  guidelinePreviewColor: Color;
  guidelineDashedColor: Color;
  angleArcColor: Color;
  guidelineOpacity: number;
  preset1Color: Color;
  preset2Color: Color;

  colorPickerDirection: PickerDirection;
  fillPickerDirection: PickerDirection;
  ownerPickerDirection: PickerDirection;
  guidelineLinesPickerDirection: PickerDirection;
  guidelinePreviewPickerDirection: PickerDirection;
  guidelineDashedPickerDirection: PickerDirection;
  angleArcPickerDirection: PickerDirection;

  vanillaOutlineActive: boolean;
  preset1Active: boolean;
  preset2Active: boolean;

  swatchHovered: boolean;
  fillSwatchHovered: boolean;
  ownerSwatchHovered: boolean;
  guidelineLinesHovered: boolean;
  guidelinePreviewHovered: boolean;
  guidelineDashedHovered: boolean;
  angleArcHovered: boolean;
  preset1Hovered: boolean;
  preset2Hovered: boolean;

  setSwatchHovered: React.Dispatch<React.SetStateAction<boolean>>;
  setFillSwatchHovered: React.Dispatch<React.SetStateAction<boolean>>;
  setOwnerSwatchHovered: React.Dispatch<React.SetStateAction<boolean>>;
  setGuidelineLinesHovered: React.Dispatch<React.SetStateAction<boolean>>;
  setGuidelinePreviewHovered: React.Dispatch<React.SetStateAction<boolean>>;
  setGuidelineDashedHovered: React.Dispatch<React.SetStateAction<boolean>>;
  setAngleArcHovered: React.Dispatch<React.SetStateAction<boolean>>;
  setPreset1Hovered: React.Dispatch<React.SetStateAction<boolean>>;
  setPreset2Hovered: React.Dispatch<React.SetStateAction<boolean>>;
  setOutlinePickerOpen: React.Dispatch<React.SetStateAction<boolean>>;
  setFillPickerOpen: React.Dispatch<React.SetStateAction<boolean>>;
  setOwnerPickerOpen: React.Dispatch<React.SetStateAction<boolean>>;
  setGuidelineLinesPickerOpen: React.Dispatch<React.SetStateAction<boolean>>;
  setGuidelinePreviewPickerOpen: React.Dispatch<React.SetStateAction<boolean>>;
  setGuidelineDashedPickerOpen: React.Dispatch<React.SetStateAction<boolean>>;
  setAngleArcPickerOpen: React.Dispatch<React.SetStateAction<boolean>>;

  holdSlot: number | null;
  holdProgress: number;
  cancelHold: () => void;
  handlePresetMouseDown: (slot: 1 | 2) => React.MouseEventHandler;
  handlePresetMouseUp: (slot: 1 | 2) => () => void;

  outlineSwatchRef: React.RefObject<HTMLDivElement>;
  fillSwatchRef: React.RefObject<HTMLDivElement>;
  ownerSwatchRef: React.RefObject<HTMLDivElement>;
  guidelineLinesPickerRef: React.RefObject<HTMLDivElement>;
  guidelinePreviewPickerRef: React.RefObject<HTMLDivElement>;
  guidelineDashedPickerRef: React.RefObject<HTMLDivElement>;
  angleArcPickerRef: React.RefObject<HTMLDivElement>;

  handleOutlineChange: (value: Color) => void;
  handleOwnerColorChange: (value: Color) => void;
  handleFillAChange: (value: number) => void;
  handleFillColorChange: (value: Color) => void;
  handleOutlineThicknessChange: (value: number) => void;
  handleResetOutlineThickness: () => void;
  handleGuidelineDashedThicknessChange: (value: number) => void;
  handleResetGuidelineDashedThickness: () => void;
  handleToggleRoadAngleTooltips: () => void;
  handleGuidelineLinesColorChange: (value: Color) => void;
  handleGuidelinePreviewColorChange: (value: Color) => void;
  handleGuidelineDashedColorChange: (value: Color) => void;
  handleAngleArcColorChange: (value: Color) => void;
  handleGuidelineChange: (value: number) => void;
  handleResetOutline: () => void;
  handleResetFill: () => void;
  handleResetGuidelines: () => void;
  handleTogglePresetDefaults: () => void;
  handleRestorePresetDefaults: () => void;
  updateColorPickerDirection: () => void;
  updateFillPickerDirection: () => void;
  updateOwnerPickerDirection: () => void;
  updateGuidelineLinesPickerDirection: () => void;
  updateGuidelinePreviewPickerDirection: () => void;
  updateGuidelineDashedPickerDirection: () => void;
  updateAngleArcPickerDirection: () => void;
}

export const MochiPanelControlRows = ({
  text,
  tt,
  ColorField,
  focusDisabled,
  numberFieldClass,
  useDarkerPanel,
  collapsed,
  guidelinesExpanded,
  handleToggleGuidelines,
  outline,
  ownerColor,
  fillA,
  fillColor,
  outlineThicknessScale,
  guidelineDashedThicknessScale,
  roadAngleTooltipsHidden,
  guidelineLinesColor,
  guidelinePreviewColor,
  guidelineDashedColor,
  angleArcColor,
  guidelineOpacity,
  preset1Color,
  preset2Color,
  colorPickerDirection,
  fillPickerDirection,
  ownerPickerDirection,
  guidelineLinesPickerDirection,
  guidelinePreviewPickerDirection,
  guidelineDashedPickerDirection,
  angleArcPickerDirection,
  vanillaOutlineActive,
  preset1Active,
  preset2Active,
  swatchHovered,
  fillSwatchHovered,
  ownerSwatchHovered,
  guidelineLinesHovered,
  guidelinePreviewHovered,
  guidelineDashedHovered,
  angleArcHovered,
  preset1Hovered,
  preset2Hovered,
  setSwatchHovered,
  setFillSwatchHovered,
  setOwnerSwatchHovered,
  setGuidelineLinesHovered,
  setGuidelinePreviewHovered,
  setGuidelineDashedHovered,
  setAngleArcHovered,
  setPreset1Hovered,
  setPreset2Hovered,
  setOutlinePickerOpen,
  setFillPickerOpen,
  setOwnerPickerOpen,
  setGuidelineLinesPickerOpen,
  setGuidelinePreviewPickerOpen,
  setGuidelineDashedPickerOpen,
  setAngleArcPickerOpen,
  holdSlot,
  holdProgress,
  cancelHold,
  handlePresetMouseDown,
  handlePresetMouseUp,
  outlineSwatchRef,
  fillSwatchRef,
  ownerSwatchRef,
  guidelineLinesPickerRef,
  guidelinePreviewPickerRef,
  guidelineDashedPickerRef,
  angleArcPickerRef,
  handleOutlineChange,
  handleOwnerColorChange,
  handleFillAChange,
  handleFillColorChange,
  handleOutlineThicknessChange,
  handleResetOutlineThickness,
  handleGuidelineDashedThicknessChange,
  handleResetGuidelineDashedThickness,
  handleToggleRoadAngleTooltips,
  handleGuidelineLinesColorChange,
  handleGuidelinePreviewColorChange,
  handleGuidelineDashedColorChange,
  handleAngleArcColorChange,
  handleGuidelineChange,
  handleResetOutline,
  handleResetFill,
  handleResetGuidelines,
  handleTogglePresetDefaults,
  handleRestorePresetDefaults,
  updateColorPickerDirection,
  updateFillPickerDirection,
  updateOwnerPickerDirection,
  updateGuidelineLinesPickerDirection,
  updateGuidelinePreviewPickerDirection,
  updateGuidelineDashedPickerDirection,
  updateAngleArcPickerDirection,
}: MochiPanelControlRowsProps) => {
  const roadRailEngineerAvailable = useValue(roadRailEngineerAvailable$);
  const compactShellStyle = React.useCallback(
    (color: Color, hovered: boolean) => compactSwatchStyle(color, hovered, useDarkerPanel),
    [useDarkerPanel],
  );

  const outlineSwatchActive = !preset1Active && !preset2Active;
  // Gives preset slots native Button sound; apply/save stay on mouse handlers for hold timing.
  const handlePresetButtonSelect = React.useCallback(() => undefined, []);
  return (
    <div className={`${styles.body} ${collapsed ? styles.bodyCollapsed : ""}`}>
      {!collapsed && <div className={styles.highlightsHeading}>{text.sectionHighlights}</div>}
      <div className={`${styles.controlRow} ${styles.outlineRow}`}>
        <SideTooltip tooltip={tt(text.tooltipResetOutline)} side="left">
          <Button
            className={`${styles.controlIconButton} ${vanillaOutlineActive ? styles.vanillaActiveButton : ""}`}
            variant="icon"
            onSelect={handleResetOutline}
            focusKey={focusDisabled}
          >
            <img src={outlineIconSrc} className={`${styles.controlIcon} ${styles.idleIcon}`} alt="" />
          </Button>
        </SideTooltip>

        <div className={`${styles.controlBody} ${styles.outlineControlBody}`}>
          <div className={styles.outlineLeft}>
            <SideTooltip tooltip={tt(text.tooltipOutlineSwatch)} side="right">
              <div
                ref={outlineSwatchRef}
                className={`${styles.outlineFieldShell} ${swatchHovered ? styles.outlineFieldShellHovered : ""} ${outlineSwatchActive ? styles.outlineFieldShellActive : ""}`}
                onMouseOver={() => {
                  if (!swatchHovered) {
                    setSwatchHovered(true);
                  }
                  updateColorPickerDirection();
                }}
                onMouseMove={() => {
                  if (!swatchHovered) {
                    setSwatchHovered(true);
                  }
                  updateColorPickerDirection();
                }}
                onMouseLeave={() => setSwatchHovered(false)}
                onMouseDown={updateColorPickerDirection}
              >
                <ColorField
                  focusKey={focusDisabled}
                  className={styles.outlineField}
                  value={outline}
                  alpha={true}
                  popupDirection={colorPickerDirection}
                  hideHint={true}
                  hexInput={true}
                  colorWheel={true}
                  onMouseEnter={() => setSwatchHovered(true)}
                  onMouseLeave={() => setSwatchHovered(false)}
                  onChange={handleOutlineChange}
                  onOpenPicker={() => {
                    setOutlinePickerOpen(true);
                    updateColorPickerDirection();
                  }}
                  onClosePicker={() => setOutlinePickerOpen(false)}
                />
                <span className={styles.outlineFieldHoverRing} aria-hidden="true" />
                <span className={styles.outlineFieldActiveDot} aria-hidden="true" />
              </div>
            </SideTooltip>

            <SideTooltip tooltip={tt(text.tooltipOwnerSwatch)} side="right">
              <div
                ref={ownerSwatchRef}
                className={`${styles.ownerFieldShell} ${ownerSwatchHovered ? styles.ownerFieldShellHovered : ""}`}
                style={compactShellStyle(ownerColor, ownerSwatchHovered)}
                onMouseOver={() => {
                  if (!ownerSwatchHovered) {
                    setOwnerSwatchHovered(true);
                  }
                  updateOwnerPickerDirection();
                }}
                onMouseMove={() => {
                  if (!ownerSwatchHovered) {
                    setOwnerSwatchHovered(true);
                  }
                  updateOwnerPickerDirection();
                }}
                onMouseLeave={() => setOwnerSwatchHovered(false)}
                onMouseDown={updateOwnerPickerDirection}
              >
                <ColorField
                  focusKey={focusDisabled}
                  className={styles.ownerField}
                  value={ownerColor}
                  alpha={true}
                  popupDirection={ownerPickerDirection}
                  hideHint={true}
                  hexInput={true}
                  colorWheel={false}
                  onChange={handleOwnerColorChange}
                  onOpenPicker={() => {
                    setOwnerPickerOpen(true);
                    updateOwnerPickerDirection();
                  }}
                  onClosePicker={() => setOwnerPickerOpen(false)}
                />
                <span
                  className={styles.ownerColorPreview}
                  style={compactSwatchStyle(ownerColor, ownerSwatchHovered, useDarkerPanel)}
                  aria-hidden="true"
                />
              </div>
            </SideTooltip>

            <PresetSlotButton
              slot={1}
              color={preset1Color}
              active={preset1Active}
              holdActive={holdSlot === 1}
              holdProgress={holdProgress}
              tooltip={tt(text.tooltipPreset1)}
              tooltipSide="right"
              marginLeft="10rem"
              numberColor={presetNumberColor(preset1Active, preset1Hovered)}
              presetPreviewStyle={presetPreviewStyle}
              holdBarStyle={holdBarStyle}
              focusDisabled={focusDisabled}
              onMouseEnter={() => setPreset1Hovered(true)}
              onSelect={handlePresetButtonSelect}
              onMouseDown={handlePresetMouseDown(1)}
              onMouseUp={handlePresetMouseUp(1)}
              onMouseLeave={() => {
                setPreset1Hovered(false);
                cancelHold();
              }}
            />

            <PresetSlotButton
              slot={2}
              color={preset2Color}
              active={preset2Active}
              holdActive={holdSlot === 2}
              holdProgress={holdProgress}
              tooltip={tt(text.tooltipPreset2)}
              tooltipSide="right"
              marginLeft="5rem"
              numberColor={presetNumberColor(preset2Active, preset2Hovered)}
              presetPreviewStyle={presetPreviewStyle}
              holdBarStyle={holdBarStyle}
              focusDisabled={focusDisabled}
              onMouseEnter={() => setPreset2Hovered(true)}
              onSelect={handlePresetButtonSelect}
              onMouseDown={handlePresetMouseDown(2)}
              onMouseUp={handlePresetMouseUp(2)}
              onMouseLeave={() => {
                setPreset2Hovered(false);
                cancelHold();
              }}
            />
          </div>
          <div className={styles.outlineRight}>

            <SideTooltip tooltip={tt(text.tooltipResetPresets)} side="right">

              <Button
                className={styles.presetResetBare}
                variant="icon"
                onSelect={handleTogglePresetDefaults}
                focusKey={focusDisabled}
              >
                <img src={switchIconSrc} className={`${styles.resetIcon} ${styles.resetIconSwitch}`} alt="" />
              </Button>

            </SideTooltip>



            <SideTooltip tooltip={tt(text.tooltipRestorePresetDefaults)} side="right">

              <Button
                className={styles.presetResetBare}
                variant="icon"
                onSelect={handleRestorePresetDefaults}
                focusKey={focusDisabled}
              >
                <img src="Media/Game/Icons/NewUI/Reset_Button.svg" className={`${styles.resetIcon} ${styles.resetIconRestore}`} alt="" />
              </Button>

            </SideTooltip>

          </div>


        </div>
      </div>

      {!collapsed && (
        <>
          <div className={styles.controlRow}>
            <SideTooltip tooltip={tt(text.tooltipResetOutlineThickness)} side="left">
              <Button
                className={styles.controlIconButton}
                variant="icon"
                onSelect={handleResetOutlineThickness}
                focusKey={focusDisabled}
              >
                <img src={outlineThicknessIconSrc} className={`${styles.controlIcon} ${styles.idleIcon}`} alt="" />
              </Button>
            </SideTooltip>

            <SideTooltip tooltip={tt(text.tooltipOutlineThickness)} side="right">
              <div className={styles.controlBody}>
                <div className={styles.sliderRow}>
                  <MochiSlider
                    focusKey={focusDisabled}
                    className={styles.slider}
                    value={outlineThicknessScale}
                    start={0}
                    end={2}
                    gamepadStep={0.1}
                    onChange={handleOutlineThicknessChange}
                  />
                  <div className={`${styles.valueField} ${numberFieldClass}`}>
                    {outlineThicknessScale.toFixed(1)}
                  </div>
                </div>
              </div>
            </SideTooltip>
          </div>

          <div className={styles.controlRow}>
            <SideTooltip tooltip={tt(text.tooltipResetFill)} side="left">
              <Button
                className={styles.controlIconButton}
                variant="icon"
                onSelect={handleResetFill}
                focusKey={focusDisabled}
              >
                <img src={fillIconSrc} className={`${styles.controlIcon} ${styles.idleIcon}`} alt="" />
              </Button>
            </SideTooltip>

            <div className={`${styles.controlBody} ${styles.fillControlBody}`}>
              <SideTooltip tooltip={tt(text.tooltipFillSwatch)} side="right">
                <div
                  ref={fillSwatchRef}
                  className={`${styles.outlineFieldShell} ${fillSwatchHovered ? styles.outlineFieldShellHovered : ""}`}
                  onMouseOver={() => {
                    if (!fillSwatchHovered) {
                      setFillSwatchHovered(true);
                    }
                    updateFillPickerDirection();
                  }}
                  onMouseMove={() => {
                    if (!fillSwatchHovered) {
                      setFillSwatchHovered(true);
                    }
                    updateFillPickerDirection();
                  }}
                  onMouseLeave={() => setFillSwatchHovered(false)}
                  onMouseDown={updateFillPickerDirection}
                >
                  <ColorField
                    focusKey={focusDisabled}
                    className={styles.outlineField}
                    value={fillColor}
                    alpha={true}
                    popupDirection={fillPickerDirection}
                    hideHint={true}
                    hexInput={true}
                    // Compact picker, same as Owner and the guideline swatches. Only Outline gets
                    // the full wheel.
                    colorWheel={false}
                    onMouseEnter={() => setFillSwatchHovered(true)}
                    onMouseLeave={() => setFillSwatchHovered(false)}
                    onChange={handleFillColorChange}
                    onOpenPicker={() => {
                      setFillPickerOpen(true);
                      updateFillPickerDirection();
                    }}
                    onClosePicker={() => setFillPickerOpen(false)}
                  />
                  <span className={styles.outlineFieldHoverRing} aria-hidden="true" />
                </div>
              </SideTooltip>

              <SideTooltip tooltip={tt(text.tooltipFillOpacity)} side="right">
                <div className={`${styles.sliderRow} ${styles.fillSliderRow}`}>
                  <MochiSlider
                    focusKey={focusDisabled}
                    className={styles.slider}
                    value={fillA}
                    start={0}
                    end={1}
                    gamepadStep={0.01}
                    onChange={handleFillAChange}
                  />
                  <div className={`${styles.valueField} ${numberFieldClass}`}>
                    {`${Math.round(fillA * 100)}%`}
                  </div>
                </div>
              </SideTooltip>
            </div>
          </div>

          <PanelSectionToggle
            label={text.sectionGuidelines}
            expanded={guidelinesExpanded}
            onToggle={handleToggleGuidelines}
            focusDisabled={focusDisabled}
          />

          {guidelinesExpanded && (
          <>
          <div className={`${styles.controlRow} ${styles.guidelinesRow}`}>
            <SideTooltip tooltip={tt(text.tooltipResetGuidelines)} side="left">
              <Button
                className={styles.controlIconButton}
                variant="icon"
                onSelect={handleResetGuidelines}
                focusKey={focusDisabled}
              >
                <img src={guidelinesIconSrc} className={`${styles.controlIcon} ${styles.idleIcon} ${styles.guidelinesIcon}`} alt="" />
              </Button>
            </SideTooltip>

            <div className={`${styles.controlBody} ${styles.guidelineControlBody}`}>
              <div className={styles.guidelineSwatches}>
                <SideTooltip tooltip={tt(text.tooltipGuidelinesColor)} side="right">
                  <div
                    ref={guidelineLinesPickerRef}
                    className={`${styles.guidelineColorShell} ${guidelineLinesHovered ? styles.guidelineColorShellHovered : ""}`}
                    style={compactShellStyle(guidelineLinesColor, guidelineLinesHovered)}
                    onMouseOver={() => {
                      if (!guidelineLinesHovered) {
                        setGuidelineLinesHovered(true);
                      }
                      updateGuidelineLinesPickerDirection();
                    }}
                    onMouseMove={() => {
                      if (!guidelineLinesHovered) {
                        setGuidelineLinesHovered(true);
                      }
                    }}
                    onMouseLeave={() => setGuidelineLinesHovered(false)}
                    onMouseDown={updateGuidelineLinesPickerDirection}
                  >
                    <ColorField
                      focusKey={focusDisabled}
                      className={styles.guidelineColorField}
                      value={guidelineLinesColor}
                      alpha={true}
                      popupDirection={guidelineLinesPickerDirection}
                      hideHint={true}
                      hexInput={true}
                      colorWheel={false}
                      onChange={handleGuidelineLinesColorChange}
                      onOpenPicker={() => {
                        setGuidelineLinesPickerOpen(true);
                        updateGuidelineLinesPickerDirection();
                      }}
                      onClosePicker={() => setGuidelineLinesPickerOpen(false)}
                    />
                    <span
                      className={styles.guidelineColorPreview}
                      style={compactSwatchStyle(guidelineLinesColor, guidelineLinesHovered, useDarkerPanel)}
                      aria-hidden="true"
                    />
                  </div>
                </SideTooltip>

                <SideTooltip tooltip={tt(text.tooltipGuidelinesPreviewColor)} side="right">
                  <div
                    ref={guidelinePreviewPickerRef}
                    className={`${styles.guidelineColorShell} ${styles.guidelinePreviewColorShell} ${guidelinePreviewHovered ? styles.guidelineColorShellHovered : ""}`}
                    style={compactShellStyle(guidelinePreviewColor, guidelinePreviewHovered)}
                    onMouseOver={() => {
                      if (!guidelinePreviewHovered) {
                        setGuidelinePreviewHovered(true);
                      }
                      updateGuidelinePreviewPickerDirection();
                    }}
                    onMouseMove={() => {
                      if (!guidelinePreviewHovered) {
                        setGuidelinePreviewHovered(true);
                      }
                    }}
                    onMouseLeave={() => setGuidelinePreviewHovered(false)}
                    onMouseDown={updateGuidelinePreviewPickerDirection}
                  >
                    <ColorField
                      focusKey={focusDisabled}
                      className={styles.guidelineColorField}
                      value={guidelinePreviewColor}
                      alpha={true}
                      popupDirection={guidelinePreviewPickerDirection}
                      hideHint={true}
                      hexInput={true}
                      colorWheel={false}
                      onChange={handleGuidelinePreviewColorChange}
                      onOpenPicker={() => {
                        setGuidelinePreviewPickerOpen(true);
                        updateGuidelinePreviewPickerDirection();
                      }}
                      onClosePicker={() => setGuidelinePreviewPickerOpen(false)}
                    />
                    <span
                      className={styles.guidelineColorPreview}
                      style={compactSwatchStyle(guidelinePreviewColor, guidelinePreviewHovered, useDarkerPanel)}
                      aria-hidden="true"
                    />
                  </div>
                </SideTooltip>

              </div>

              <SideTooltip tooltip={tt(text.tooltipGuidelinesOpacity)} side="right">
                <div className={`${styles.sliderRow} ${styles.guidelineSliderRow}`}>
                  <MochiSlider
                    focusKey={focusDisabled}
                    className={styles.slider}
                    value={guidelineOpacity}
                    start={0}
                    end={100}
                    gamepadStep={5}
                    onChange={handleGuidelineChange}
                  />
                  <div className={`${styles.valueField} ${numberFieldClass}`}>
                    {`${guidelineOpacity}%`}
                  </div>
                </div>
              </SideTooltip>
            </div>
          </div>

          <div className={`${styles.controlRow} ${styles.surfaceControlsRow}`}>
            <SideTooltip tooltip={tt(text.tooltipResetGuidelineDashedThickness)} side="left">
              <Button
                className={styles.controlIconButton}
                variant="icon"
                onSelect={handleResetGuidelineDashedThickness}
                focusKey={focusDisabled}
              >
                <img src={outlineThicknessIconSrc} className={`${styles.controlIcon} ${styles.idleIcon}`} alt="" />
              </Button>
            </SideTooltip>

            <SideTooltip tooltip={tt(text.tooltipGuidelinesDashedColor)} side="right">
              <div
                ref={guidelineDashedPickerRef}
                className={`${styles.guidelineColorShell} ${styles.guidelineDashedColorShell} ${guidelineDashedHovered ? styles.guidelineColorShellHovered : ""}`}
                style={compactShellStyle(guidelineDashedColor, guidelineDashedHovered)}
                onMouseOver={() => {
                  if (!guidelineDashedHovered) {
                    setGuidelineDashedHovered(true);
                  }
                  updateGuidelineDashedPickerDirection();
                }}
                onMouseMove={() => {
                  if (!guidelineDashedHovered) {
                    setGuidelineDashedHovered(true);
                  }
                }}
                onMouseLeave={() => setGuidelineDashedHovered(false)}
                onMouseDown={updateGuidelineDashedPickerDirection}
              >
                <ColorField
                  focusKey={focusDisabled}
                  className={styles.guidelineColorField}
                  value={guidelineDashedColor}
                  alpha={true}
                  popupDirection={guidelineDashedPickerDirection}
                  hideHint={true}
                  hexInput={true}
                  colorWheel={false}
                  onChange={handleGuidelineDashedColorChange}
                  onOpenPicker={() => {
                    setGuidelineDashedPickerOpen(true);
                    updateGuidelineDashedPickerDirection();
                  }}
                  onClosePicker={() => setGuidelineDashedPickerOpen(false)}
                />
                <span
                  className={styles.guidelineColorPreview}
                  style={compactSwatchStyle(guidelineDashedColor, guidelineDashedHovered, useDarkerPanel)}
                  aria-hidden="true"
                />
              </div>
            </SideTooltip>
            <SideTooltip tooltip={tt("Arc color — angle arcs and right-angle guides")} side="right">
              <div
                ref={angleArcPickerRef}
                className={`${styles.guidelineColorShell} ${styles.guidelineDashedColorShell} ${angleArcHovered ? styles.guidelineColorShellHovered : ""}`}
                style={compactShellStyle(angleArcColor, angleArcHovered)}
                onMouseOver={() => {
                  if (!angleArcHovered) {
                    setAngleArcHovered(true);
                  }
                  updateAngleArcPickerDirection();
                }}
                onMouseMove={() => {
                  if (!angleArcHovered) {
                    setAngleArcHovered(true);
                  }
                }}
                onMouseLeave={() => setAngleArcHovered(false)}
                onMouseDown={updateAngleArcPickerDirection}
              >
                <ColorField
                  focusKey={focusDisabled}
                  className={styles.guidelineColorField}
                  value={angleArcColor}
                  alpha={false}
                  popupDirection={angleArcPickerDirection}
                  hideHint={true}
                  hexInput={true}
                  colorWheel={false}
                  onChange={handleAngleArcColorChange}
                  onOpenPicker={() => {
                    setAngleArcPickerOpen(true);
                    updateAngleArcPickerDirection();
                  }}
                  onClosePicker={() => setAngleArcPickerOpen(false)}
                />
                <span
                  className={styles.guidelineColorPreview}
                  style={compactSwatchStyle(angleArcColor, angleArcHovered, useDarkerPanel)}
                  aria-hidden="true"
                />
              </div>
            </SideTooltip>

            <SideTooltip tooltip={tt(text.tooltipGuidelineDashedThickness)} side="right">
              <div className={styles.areaThicknessControl}>
                <div className={styles.areaThicknessTrack}>
                  <MochiSlider
                    focusKey={focusDisabled}
                    className={styles.areaThicknessSlider}
                    value={guidelineDashedThicknessScale}
                    start={0.1}
                    end={1}
                    gamepadStep={0.1}
                    onChange={handleGuidelineDashedThicknessChange}
                  />
                  <span className={styles.areaThicknessValue}>
                    {guidelineDashedThicknessScale.toFixed(1)}
                  </span>
                </div>
                <span className={styles.areaThicknessLabel}>{text.labelDashedGuides}</span>
              </div>
            </SideTooltip>
            {roadRailEngineerAvailable && <SideTooltip tooltip={tt("Road & Rail Engineer settings")} side="right">
              <Button
                className={`${styles.actionButton} ${styles.surfaceButton} ${styles.angleTooltipButton}`}
                variant="icon"
                focusKey={focusDisabled}
                onSelect={() => trigger(CHANNEL, "OpenRoadEngineerSettings")}
                aria-label="Road & Rail Engineer settings"
              >
                <img src="Media/Glyphs/Gear.svg" className={`${styles.angleTooltipIcon} ${styles.idleIcon} ${styles.roadGearIcon}`} style={{ filter: "brightness(0) invert(1)" }} alt="" />
              </Button>
            </SideTooltip>}
            {roadRailEngineerAvailable && <SideTooltip
              tooltip={tt(roadAngleTooltipsHidden
                ? text.tooltipRoadAngleTooltipsOff
                : text.tooltipRoadAngleTooltipsOn)}
              side="right"
            >
              <Button
                className={`${styles.actionButton} ${styles.surfaceButton} ${styles.angleTooltipButton} ${roadAngleTooltipsHidden ? styles.angleTooltipButtonOff : ""}`}
                variant="icon"
                onSelect={handleToggleRoadAngleTooltips}
                focusKey={focusDisabled}
                aria-label={roadAngleTooltipsHidden ? text.tooltipRoadAngleTooltipsOff : text.tooltipRoadAngleTooltipsOn}
                aria-pressed={roadAngleTooltipsHidden}
              >
                <img src={protractorIcon} className={`${styles.angleTooltipIcon} ${styles.idleIcon}`} alt="" />
              </Button>
            </SideTooltip>}
          </div>
          </>
          )}
        </>
      )}
    </div>
  );
};
