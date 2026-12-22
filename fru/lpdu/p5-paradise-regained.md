# P5 · Paradise Regained (LPDU audit)

- **Code:** [FruP5ParadiseRegainedAi.cs](../../AnoMech/Scenarios/Fru/P5ParadiseRegained/FruP5ParadiseRegainedAi.cs) · [FruP5ParadiseRegainedScenario.cs](../../AnoMech/Scenarios/Fru/P5ParadiseRegained/FruP5ParadiseRegainedScenario.cs) · [FruP5ParadiseRegainedState.cs](../../AnoMech/Scenarios/Fru/P5ParadiseRegained/FruP5ParadiseRegainedState.cs)
- **Tests:** [FruP5ParadiseRegainedScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P5ParadiseRegained/FruP5ParadiseRegainedScenarioTests.cs)
- **LPDU reference:** LPDU FRU Cheatsheet v0.5 (P5 Towers + Polarising Strikes).
- **Status:** **Already matches LPDU** on every assignment depicted in the cheatsheet. Only minor audit checks and optional EU labeling remain.

## Audit against LPDU FRU Cheatsheet v0.5

Relative orientation: 1st tower = South (`(0, 0, +7)`), rotated by `-Rotation * 120°`. Other two towers sit at NW (`(-6.06, -3.5)`) and NE (`(+6.06, -3.5)`), radius `3y`.

### 1. Towers & Wings Dark and Light (`FirstWingSpot`, `SecondWingSpot`, lines 39–61)

| Requirement (LPDU Cheatsheet v0.5) | Current `FruP5ParadiseRegainedAi` behavior | Match? |
|---|---|---|
| 1st tower: `H1 + H2` | `H1 (-0.65, 7)`, `H2 (+0.65, 7)` inside 1st tower at `TowerHitAt(0)` | Yes |
| G1 (`M1 + R1`) NW tower, G2 (`M2 + R2`) NE tower | `M1/R1` at `(-5.0/-5.2, -4.5/-4.7)`, `M2/R2` at `(+5.0/+5.2, -4.5/-4.7)` | Yes |
| *"Dodge 2nd cleave by standing on side closer to other tower"* | `M1/R1` stand on NE edge of NW tower; `M2/R2` stand on NW edge of NE tower; `H1/H2` stand between them at `(±0.65, -7.5)` | Yes |
| `Light = TB on furthest`, `Dark = TB on closest` | Wing 1 (`OT`): `DarkFirst ? (0, 1) : (10, 10)`; Wing 2 (`MT`): `DarkFirst ? (0, -14) : (0, -1)` | Yes |
| `Tank Cleaves: Light = Right, Dark = Left` | Wing 1 (`MT`): `DarkFirst ? NW (-6.06, -3.5) : NE (+6.06, -3.5)`; Wing 2 (`OT`): `DarkFirst ? SW (-6.06, +3.5) : SE (+6.06, +3.5)` | Yes |

### 2. Polarising Strikes (`BaitOrder`, `StartsWest`, `LineSpot`, lines 63–89)

| Requirement (LPDU Cheatsheet v0.5) | Current `FruP5ParadiseRegainedAi` behavior | Match? |
|---|---|---|
| `G1` Left (West), `G2` Right (East) | `StartsWest`: `MT, H1, M1, R1` = `-X` (West); `OT, H2, M2, R2` = `+X` (East) | Yes |
| Bait order `1: T, 2: M, 3: R, 4: H` | `BaitOrder`: `MT/OT = 0`, `M1/M2 = 1`, `R1/R2 = 2`, `H1/H2 = 3` | Yes |
| Swap sides after taking each hit to avoid same-color vuln | `crossed = dodged ? order <= round : order < round` | Yes |

## Minor audit checks & optional polish

1. **Tank assignment order on Wings 1 & 2 — UNVERIFIED:**
   - Current AI has `MT` take Wing 1 Cleave + Wing 2 Tether Buster, and `OT` take Wing 1 Tether Buster + Wing 2 Cleave (and `FruP5ParadiseRegainedScenario` lines 59 & 64 hardcode `FaceTank(MainTank)` for Wing 1 and `FaceTank(OffTank)` for Wing 2, matching the tank swap). Confirm in-game that LPDU uses `MT` first cleave / `OT` second cleave.
2. **2nd tower vs 3rd tower soak timing (`TowerHitAt(1) = 19.2s`, `TowerHitAt(2) = 22.7s`):**
   - Current AI moves both `G1` and `G2` into their respective NW/NE towers at `16.5s` (`arrivalTime: TowerHitAt(1)`), where both pairs stay parked on the inner-cleave-safe edge through both `TowerHitAt(1)` and `TowerHitAt(2)`. Confirm this doesn't interfere with a human player practicing LPDU movement.
3. **Region labeling:**
   - Currently `Name => "H first / M1-R1 NW / M2-R2 NE; lines T-M-R-H"` with `Group => null` (ungrouped). Because the strat is identical to LPDU, no separate code path is needed unless an LPDU variant differs on tank cleave placement.
