// <copyright file="RoadEngineerFormat.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import slopeNeutral from "../../images/slope-neutral.svg";
import slopeGreen from "../../images/slope-green.svg";
import slopeYellow from "../../images/slope-yellow.svg";
import slopeRed from "../../images/slope-red.svg";

export const slopeStatus = (values: number[]) => {
    const grade = values[7];
    const limit = values[8];
    if (!Number.isFinite(grade) || !Number.isFinite(limit) || limit <= 0) return slopeNeutral;
    if (grade >= limit) return slopeRed;
    if (grade >= Math.min(15, limit * 0.75)) return slopeYellow;
    return slopeGreen;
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
