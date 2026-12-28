# District Painter — native placement research

Status: static source research, not a gameplay-tested implementation. Keep out of HC 2.0.2. No runtime changes in this commit.

## Baseline

- HC main: `640a03d` (published 2.0.1 baseline). Merge the released maintenance branch when ready.
- `feat/ph3-District-fill` at `5a24085` is already based on that main. Its only net changes are the opt-in DEBUG material probe, its registration in Mod.cs and a diagnostic adjustment. Preserve that branch; do not bring the shader probe into the painter.
- [Game 1.7.0f1 decompile](https://github.com/River-Mochi/decomp-game/tree/512a8120d419e31e49202cfede49b3cfd229933e) — inspected version is the actual public release (per repo commit).
- [CIV surface fill](https://github.com/River-Mochi/CS2-CivilEngineer/blob/d2326a451cd6d749fa87f43247d426120e806668/CivilEngineer/Systems/MeasureToolSystem.SurfaceFill.cs) — inspected initial native placement implementation; not a brush implementation yet. [CIV research](https://github.com/River-Mochi/CS2-CivilEngineer/blob/d2326a451cd6d749fa87f43247d426120e806668/SurfaceFill.md).

## Confirmed native paths

1. **Creation**: `Game.Tools.AreaToolSystem.CreateDefinitionsJob.Edit` creates an entity with `CreationDefinition.m_Prefab`, `Game.Areas.Node` buffer, and `Updated`. The closed creation ring repeats the first point at the end. `GenerateAreasSystem` sets `TempFlags.Create`, recognizes the closure and drops the repeated vertex. `Game.Areas.GeometrySystem` triangulates. Use terrain-relative nodes with `float.MinValue` elevation as native does; verify the actual placement result.
2. **Editing**: the existing area supplies `CreationDefinition.m_Original` and vanilla uses `CreationFlags.Relocate`. `GenerateAreasSystem` takes the original prefab and sets `TempFlags.Modify` and complete geometry. `ApplyAreasSystem.ApplyJob.Update` copies the new Node buffer onto the original entity, updates its local node cache when required, removes Hidden, marks it Updated, and deletes the temporary entity. Do not use Replace; that path deletes the original. An in-place update is the basis for preserving names, policies, color components, service references and park statistics. Confirm those fields by gameplay tests before claiming retention.
3. **Type differences**: `DistrictPrefab` adds District, label geometry, policies and modifiers. `LeisureDistrictPrefab` adds OverlayDistrict, LeisureDistrict, policies, modifiers, statistics, provider/review/economy data and sets AreaGeometryData type to OverlayDistrict. Reuse HC's existing unlock/availability checks and actual loaded prefabs; don't derive park availability from visibility or assume its data is identical to city districts. Do not add SurfaceLayerData just because CIV does.
4. **Validation and overlap**: `Game.Tools.ValidationSystem` calls `Game.Areas.ValidationHelpers.ValidateArea` and ValidateTriangle. The latter uses native spatial trees; the helper checks short edges, shape, intersection and collisions. Same-type and cross-type overlaps are handled differently based on prefab geometry flags and ownership. Do not assume native will clip a brush or automatically transfer land between districts. First prototype must refuse ambiguous/multiple targets, invalid geometry and blocking warnings/errors/overrides. Test city/city, park/park and city/park overlaps separately with actual prefabs. No bypass of vanilla validation or Anarchy-dependent acceptance.
5. **Apply/cancel**: `ToolOutputSystem` dispatches ClearTool or ApplyTool globally. `ToolApplySystem` consumes all Temp/Warning/Override targets. CIV guards that query before submission and before apply, identifies its preview by prefab and vertices, and applies only if the target set is isolated. Reuse the idea, not a hard CIV dependency. Unlike new-surface creation, modifying a district hides its original while the preview is active. `ToolClearSystem` removes Hidden and requests BatchesUpdated on original entities while marking temporary output Deleted. A cleanup routine that merely removes Temp from a preview can strand the original Hidden. Use the native clear path under exclusive tool ownership, confirm original restoration before leaving; never clear another active tool's preview. Validate scheduling and late cancellation in installed game before exposing a feature.
6. **Snapping**: native AreaToolSystem offers Snap.NetMiddle for both district types. Its SnapJob.NetIterator uses the native network search tree and curve projection. Reuse bounded queries, check readers/dependencies; Game.Areas.SearchSystem exposes GetSearchTree(readOnly, out dependencies) and AddSearchTreeReader. Need to confirm network tree and curve filtering (roads vs rails, elevated/underground) independently. Centerline snapping first; curb-side selection later.

## First prototype (not implemented yet)

- Dedicated HC tool, active only while selected; no idle jobs, persistent entities, patches, or additional dependencies.
- Use the existing district edit entry and availability checks. Start with a tiny point ring, explicit Apply/Cancel, no brush and no bucket.
- Build a definition only after a user action. Check current tool ownership, city loading state, prefab/type, finite XZ vertices, minimum edge length, closed geometry, self-intersection and vertex count.
- Submit a single definition. Wait for native generation, geometry and validation phases. Confirm preview identity, requested original/prefab and valid complete triangulation. Guard the global output query. Apply once. Confirm created entity or same original updated. Clean up owned preview and definition on all exit paths.
- For an existing district, test same original entity identity, name, policies, custom color, service eligibility and park data; test cancel, ESC, switching to road tool, city load and removing HC from save. Ensure the original is never left hidden.
- Keep disabled/hidden until prototype passes city and DLC testing.

## Brush design after prototype

- Points (vanilla), Brush (new); Bucket future only. Compact attached painter panel with diameter, erase, Snap to roads, smoothing, Clear/Undo/Apply. No excessive mode switches.
- Sparse bounded grid/tile mask, incremental updates and gap-free interpolated strokes; cap cells and polygon size, reconstruct outline at stroke end, simplify without flipping winding or creating intersections. First version handles a single connected exterior without holes; reject unsupported topology rather than silently deleting a district or creating multiple districts.
- Snap using locally queried roads, preserve crossings and corners, validate resulting ring. Undo strokes using bounded temporary data.
- Add expand/subtract only after identity-preserving edit test. Never take another district's land automatically without explicit scope and verified native rules.

References for further research only (review source licenses before adapting, independent implementation preferred):
[Placemaker](https://github.com/jackwrichards/placemaker), [Grid Road Generator](https://github.com/Ti4goc/GridRoadGenerator), [ParkingLotTool](https://github.com/KruemelGames/ParkingLotTool), [ParkManager](https://github.com/tomkpunkt/ParkManager), [AreaBucket](https://github.com/Cmyna/AreaBucket), [LineTool](https://github.com/algernon-A/LineTool-CS2).

## Remaining validation

Static inspection supports the proposed native transaction but does not prove it works in-game. Check the installed game references, actual available prefab flags/spacing and exact ECS phase ordering; run the new tool on a disposable save. No brush code should be merged until basic creation, cancellation and identity-preserving update pass.

Ownership: HC handles districts and parks, CIV decorative surfaces and measurement. Both remain independent. Main and maintenance branches stay unaffected.
