# P5 · Fulgent Blade (LPDU audit)

- **Code:** [FruP5FulgentBladeAi.cs](../../AnoMech/Scenarios/Fru/P5FulgentBlade/FruP5FulgentBladeAi.cs) · [FruP5FulgentBladeScenario.cs](../../AnoMech/Scenarios/Fru/P5FulgentBlade/FruP5FulgentBladeScenario.cs) · [FruP5FulgentBladeState.cs](../../AnoMech/Scenarios/Fru/P5FulgentBlade/FruP5FulgentBladeState.cs)
- **Tests:** [FruP5FulgentBladeScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P5FulgentBlade/FruP5FulgentBladeScenarioTests.cs)
- **LPDU reference:** `yass-xiv.co.uk` FRU Phase 5 (Fulgent Blade + Akh Morn).
- **Status:** **Already matches LPDU.** No functional AI differences needed.

## Audit against LPDU

1. **Exalines (`Dodge`, lines 37–47):**
   - Purely geometric safe-pocket dodge (`state.Origin` → 6 steps across the three rolling seam groups). Identical across NA and LPDU.
2. **Ending Akh Morn (`LightPartyStack`, lines 49–55):**
   - LPDU rule (from `yass-xiv.co.uk`): **G1 left, G2 right** looking at Pandora from the safe pocket, staying clear of the dead-center front indicator.
   - Current code:
     ```csharp
     var outward = Vector3.Normalize(state.Origin);
     var bossLeft = new Vector3(outward.Z, 0f, -outward.X);
     var side = (int)role % 2 == 0 ? -1f : 1f;
     return outward * (14.6f * FruSimUnitsToYalms) + bossLeft * (side * 9.6f * FruSimUnitsToYalms);
     ```
   - Since `(int)role % 2 == 0` is `MT (0), H1 (2), M1 (4), R1 (6)` (**G1**) and `-bossLeft` is **left when facing Pandora from `state.Origin`** (e.g. `-X` / West when `Origin` is South `(0, 0, +7)`), **G1 stacks left and G2 (`OT, H2, M2, R2`) stacks right**, cleanly separated by `~8.1y` across Pandora's bearing line.

## Optional polish

- Currently `FruP5FulgentBladeAi` has `Name => "Standard"` and `Group => null` (ungrouped, shown for all regions). Keep as-is unless you want an explicit `EU` region filter option across every FRU scenario.
- If you add tests, verify `LightPartyStack` places G1 on the viewer-left of `state.Origin → (0, 0, 0)` and G2 on the viewer-right across all 4 `PositionIndex` values (`0..3`) and `Mirrored = true/false`.
