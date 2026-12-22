# P2 · Light Rampant (LPDU audit)

- **Code:** [FruP2LightRampantAi.cs](../../AnoMech/Scenarios/Fru/P2LightRampant/FruP2LightRampantAi.cs) · [FruP2LightRampantScenario.cs](../../AnoMech/Scenarios/Fru/P2LightRampant/FruP2LightRampantScenario.cs) · [FruP2LightRampantState.cs](../../AnoMech/Scenarios/Fru/P2LightRampant/FruP2LightRampantState.cs)
- **Tests:** [FruP2LightRampantScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P2LightRampant/FruP2LightRampantScenarioTests.cs)
- **LPDU reference:** LPDU FRU Cheatsheet v0.5 (P2 Light Rampant) · Raidplan (`https://raidplan.io/plan/4u8G`).
- **Status:** **Implemented** (`EU · LPDU` added in commit `4804a8f`), with minor audit and test gaps listed below.

## What is already implemented in `EuLpdu`

Verified line-by-line against the LPDU FRU Cheatsheet v0.5:

1. **Preposition (`Preposition`, lines 79–89):**
   - North lineup (W→E): `H1, H2, MT, OT`.
   - South lineup (W→E): `R1, R2, M1, M2`.
2. **Puddle assignment & CW adjustment (`IsEuNorthPuddle`, lines 64–70; `FruP2LightRampantState`, lines 54–58):**
   - `EuPuddlePriority = [H1, H2, MT, OT, R1, R2, M1, M2]`.
   - When 2 puddles are on North, the CW-most support (`OT/MT/H2`) moves to the South puddle and `R1` moves CW into the North box (`NW`).
   - When 2 puddles are on South, the CW-most DPS (`R1/R2/M1`) moves CW to the North puddle and `OT` moves CW into the South box (`SE`).
   - Puddles start North (`FromSim(21, 0)`) and South (`FromSim(-21, 0)`) and drop 5 Luminous Hammers down the East/West inner lanes (`HammerSpot`, lines 125–135) to join the opposite group (`NorthGroup`, lines 72–75).
3. **Tether/Tower solve (`TowerSpot`, lines 108–121):**
   - `NW` (`index 2`) ↔ `NE` (`index 0`) cross.
   - `N` (`index 1`) ↔ `S` (`index 4`) cross.
   - `SW` (`index 3`) and `SE` (`index 5`) take their own corners.
4. **Post-tower stacks & orb dodge (`GroupSpot`, `Intermediate`, `OrbSafeSpot`, lines 146–156):**
   - Stacks form at `NNE` and `SSW` (`FromSim(±43, ±10.8)`) and rotate CW into the orb safe spots.

## Remaining audit items & gaps

1. **Banish III pairs & spreads (`BanishSpot`, `ClockSpot`, lines 162–182) — UNVERIFIED:**
   - `EuLpdu` currently reuses NA's `ClockSpot` (`MT=N, OT=E, H1=W, H2=S, M1=SW, M2=SE, R1=NW, R2=NE`) and pair assignments (`MT+R1`, `OT+R2`, `H1+M1`, `H2+M2`).
   - Confirm against `raidplan.io/plan/4u8G` whether LPDU uses those exact Banish clock spots and support/DPS pairs (and House of Light final clock spots).
2. **Chain-loop simplification (`FruP2LightRampantState.cs`, lines 14–16):**
   - The sim generates the 6-player chain loop already in conga order rather than an arbitrary permutation. This is transparent when bots and the player solve the box normally, so no state change is required unless testing arbitrary unsorted chain shapes.
3. **Unit tests:**
   - [FruP2LightRampantScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P2LightRampant/FruP2LightRampantScenarioTests.cs) currently only runs negative tests against `strat = 0` (`NA · Conga`). Add deterministic `strat = 1` (`EU · LPDU`) `Probe` tests asserting:
     - Both puddles on South (`R1 + M1` → `R1` North puddle, `M1` South puddle, `OT` adjusts to SE box).
     - Both puddles on North (`H1 + MT` → `H1` North puddle, `MT` South puddle, `R1` adjusts to NW box).
     - `NW↔NE` and `N↔S` tower crossing positions at `TowerAt = 19f`.
     - Post-puddle `NorthGroup` join (North puddle joins South stack and vice versa).
