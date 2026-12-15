# District name colors — experimental first pass

Branch: `feat/district-colors`. Based on published HC 1.6.0. This is not a release candidate.

## Research

- [City Watchdog](https://github.com/River-Mochi/cs2-CityWatchdog), `DistrictNameControlSystem`: the best reference for accessing the native area name meshes. It suppresses their ready flags during Rendering. HC reads a different private flag (pending native mesh data) during PreCulling after AreaBufferSystem, without writing visibility flags. AreaMarkerData/notification markers are separate and untouched.
- [District Groups](https://github.com/rattledrake/cs2-district-groups): useful precedent for serialization of district entity references. Its group fill, borders, and names are custom-rendered overlays; those are not the intended HC rendering path.
- [District Colors (decompiled)](https://github.com/River-Mochi/cs2-districts): useful illustration of material and UI concepts; its additional border/triangle rendering and geometry-based matching are not desirable for HC.
- [Vanilla AreaBufferSystem](https://github.com/River-Mochi/decomp-game/blob/main/Game.Rendering/AreaBufferSystem.cs): name mesh UV2 contains the district's label center. HC changes RGB only in the existing mesh; alpha, text geometry, size, material, and visibility stay vanilla. Ambiguous coincident centers are skipped, not guessed.

## Scope

- Existing global fill/border swatch is unchanged apart from clearer English label.
- Global and per-district name RGB; Reset clears the selected override (an individual district then inherits the global name color if there is one).
- Park names appear only when there are leisure district entities. Non-leisure overlay districts, tool previews and notification icons are not recolored intentionally.
- Click district name to invoke vanilla camera focus. Actual behavior with districts and the active Areas tool needs testing.
- Session only: no save changes, settings changes, custom ECS components, Harmony, replacement overlays or extra draws.
- Native meshes are recolored on native rebuilds or color edits. The original vertex colors are cached while overrides are active so resetting does not require rebuilding district geometry. The UI only refreshes the list when subscribed, at most twice per second outside direct edits.
- Reflection is used only to observe whether vanilla has pending name mesh data. A missing field/layout disables the prototype. Mods that consume the native pending mesh earlier can interfere; check CWD compatibility.
- Individual district fill/border colors are NOT implemented: native area triangles have their own color data, and their reliably identifiable mapping and safe access need separate research.
- English strings only until the design is finalized.

## First game test

1. Build Release with the installed game SDK. Load a city with 2+ ordinary districts.
2. Open HC District flyout. Check list entries, colors, scroll and camera focus. Set one name to vivid pink and another to yellow; area fills and borders should not change. Reset one.
3. Set the global name color. Verify individual overrides win and resetting an individual inherits the global. Reset the global, then any remaining individual colors. Confirm vanilla names return.
4. Rename, resize, create and delete a district; pan/zoom, switch infoviews, close/reopen the flyout. No stale names/colors or preview changes. Check a park district if available.
5. With CWD installed, hide and show names and district markers independently. Confirm colors return when names are shown, and marker visibility is unchanged.
6. Switch to another city and back; session-only name colors must reset. Test editor/main menu transition.
7. Check HC.log and UI.log for new warnings/errors; report any `[DistrictNames]` lines and a screenshot. Expect a first recolor vertex count per layer. A zero count with a visibly present selected label needs investigation.

Do not release or merge until the local game build and tests pass. A later pass must add save-specific entity-reference persistence and finish localization.
