// <copyright file="RoadEngineerFormat.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import slopeNeutral from "../../images/slope.svg";
import slopeDown from "../../images/slope-down.svg";
import slopeDownGreen from "../../images/slope-down-green.svg";
import slopeDownYellow from "../../images/slope-down-yellow.svg";
import slopeDownRed from "../../images/slope-down-red.svg";
import slopeGreen from "../../images/slope-green.svg";
import slopeYellow from "../../images/slope-yellow.svg";
import slopeRed from "../../images/slope-red.svg";

export const slopeStatus = (values: number[], signedSlope = values[4]) => {
    const descending = Number.isFinite(signedSlope) && signedSlope < 0;
    switch (values[11]) {
        case 1: return descending ? slopeDownGreen : slopeGreen;
        case 2: return descending ? slopeDownYellow : slopeYellow;
        case 3: return descending ? slopeDownRed : slopeRed;
        default: return descending ? slopeDown : slopeNeutral;
    }
};

// Quadrant bearing in degrees, minutes, seconds. Round once, so 60 seconds
// carries into minutes/degrees instead of displaying an invalid DMS value.
export const quadrantBearing = (azimuth: number) => {
    const a = ((azimuth % 360) + 360) % 360;
    const angle = a <= 90 ? a : a <= 180 ? 180 - a : a <= 270 ? a - 180 : 360 - a;
    const seconds = Math.round(angle * 3600);
    const degrees = Math.floor(seconds / 3600);
    const minutes = Math.floor(seconds / 60) % 60;
    const remainder = seconds % 60;
    return (a <= 90 || a >= 270 ? "N" : "S") + degrees + "°"
        + ("0" + minutes).slice(-2) + "′" + ("0" + remainder).slice(-2) + "″"
        + (a <= 180 ? "E" : "W");
};
