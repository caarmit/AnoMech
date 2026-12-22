# P2 · Diamond Dust (LPDU)

- **Code:** [FruP2DiamondDustAi.cs](../../AnoMech/Scenarios/Fru/P2DiamondDust/FruP2DiamondDustAi.cs) · [FruP2DiamondDustScenario.cs](../../AnoMech/Scenarios/Fru/P2DiamondDust/FruP2DiamondDustScenario.cs) · [FruP2DiamondDustRolls.cs](../../AnoMech/Scenarios/Fru/P2DiamondDust/FruP2DiamondDustRolls.cs)
- **Tests:** [FruP2DiamondDustScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P2DiamondDust/FruP2DiamondDustScenarioTests.cs)
- **LPDU reference:** Diamond Dust & Mirrors Raidplan (`https://raidplan.io/plan/VDACL8AfJQ485AxD`, linked from `yass-xiv.co.uk`; not pictured on the compact LPDU FRU Cheatsheet v0.5).
- **Status:** Missing LPDU strat (`AiStrats` currently has `NA · Partner Swap` and `JP · Mana`).

## What the scenario simulates (timeline)

All mechanics are already modeled in `FruP2DiamondDustScenario` and `FruP2DiamondDustRolls`:

| Time | Event | Roll inputs |
|---|---|---|
| `14.65s` | Wave 0 icicles (`FirstIcicle`, `+4`) | `FirstIcicle` (`Direction`, `0..3` octants CW from N) |
| `14.95s` | `AxeKick` (out) or `ScytheKick` (in) | `Kick` (`Axe` / `Scythe`) |
| `15.13s` | 4× `FrigidStone` lockons | `FrigidStones` (`RoleGroup`: Supports or DPS) |
| `18.70s` | Wave 1 icicles (`+1, +3, +5, +7`) | — |
| `21.70s` | `HouseOfLight` cones on **4 closest players** to `(0, 0)` | — |
| `22.70s` | Wave 2 icicles (`+2, +6`) | — |
| `23.30s` | `FrigidStone` drops → `25.33s` `FrigidNeedles` (5y circle + 8-way 5y-wide star) | — |
| `24.48s` | Frozen Mirror dashes to `MirrorPosition` (`radius 10`) | `Mirror` (`Direction`, `0..7`) |
| `27.60s` | `HeavenlyStrike` knockback from center | — |
| `31.70s–36.40s` | 4× `SinboundHoly` on `RegenHealer` & `ShieldHealer` (`1.57s` apart), each leaving a 6y bleeding puddle (`10.86s` fade) | — |
| `40.05s` | `ShiningArmor` gaze from `GazePosition` (`radius 20`) | `Gaze` (`Direction`, `0..7`) |
| `40.17s–52.45s` | `ThinIce` slippery floor (`SlideDistance = 32f`, `1s` slide) | — |
| `43.00s` / `48.65s` | `TwinStillness` (front→back) or `TwinSilence` (back→front) from Mirror | `Twin` (`Stillness` / `Silence`) |

## Current NA AI behavior

In [FruP2DiamondDustAi.cs](../../AnoMech/Scenarios/Fru/P2DiamondDust/FruP2DiamondDustAi.cs):

1. **Clock spots (`Clocks`, line 17):** `MT=N(0)`, `OT=E(2)`, `H1=W(6)`, `H2=S(4)`, `M1=SW(5)`, `M2=SE(3)`, `R1=NW(7)`, `R2=NE(1)`.
2. **Swap rule (`Clock`, lines 60–65):** Marked players take `(FirstIcicle + 1) & 1` parity, unmarked take `FirstIcicle & 1`. When a role's base clock has the wrong parity, **supports rotate CCW (`+7`)** and **DPS rotate CW (`+1`)** — i.e. partner swap between `(MT, R1)`, `(OT, R2)`, `(H1, M1)`, `(H2, M2)`.
3. **Kick & Stone spots (`KickSpot`, `StoneSpot`, lines 67–70):**
   - `Axe` (out): unmarked at `17y`, marked at `19y` for kick; unmarked move in to `4y` (bait `HouseOfLight`), marked drop stones at `19y`.
   - `Scythe` (in): unmarked at `1y`, marked at `3y` for kick; unmarked stay at `1y` (bait `HouseOfLight`), marked drop stones at `8y`.
4. **Knockback (`KnockbackOctant`, lines 72–76):**
   - `GroupOne` (`MT, H1, M1, R1`) knocks back toward `FirstIcicle == 0 ? 0 (N) : FirstIcicle + 4` (`N, SW, W, NW` — North/West half).
   - `GroupTwo` (`OT, H2, M2, R2`) knocks back opposite (`S, NE, E, SE` — South/East half).
   - `NeedleSafeEdgeOctant` searches `±25°` around the knockback octant (shifted `+15°` CW on `Cursed`) for maximum clearance from the 4 `FrigidNeedles` stars.
5. **Sinbound Holy bait (`RotationAroundRim`, `HolySpot`, lines 110–120):**
   - `Cursed`: `(MirrorOctant - FirstIcicle + 8) % 4 == 0` (Mirror sits directly on the knockback axis). Rotates **CW**, starting `+15°` CW, 5 steps (`0.5` octant per wave), then `IceSpot` at step 5 (`radius 17`).
   - Non-cursed: rotates **away from `MirrorPosition`** (`CW` if `KnockbackOctant + 2` has negative dot with mirror, else `CCW`), 4 steps (`0.5` octant per wave), `IceSpot` at step 4.
6. **Gaze & Thin Ice slides (`FaceAwayFromGaze`, `SlideBots`, lines 134–184):**
   - Faces away from `GazePosition` at `39.9s`.
   - On `Cursed`, bots on the mirror half take a recovery slide at `40.37s` away from the mirror; then all bots slide into the safe cone (`behind: Stillness` at `45.05s`, `!Stillness` at `47.4s`) by searching slide angles that clear live puddles.

## LPDU differences & items to verify before coding

Review `https://raidplan.io/plan/VDACL8AfJQ485AxD` (LPDU Diamond Dust & Mirrors) and confirm each item below:

1. **Base clock spots & color partners — UNVERIFIED:**
   - Check whether LPDU uses the exact same base clocks (`MT=N, OT=E, H1=W, H2=S, M1=SW, M2=SE, R1=NW, R2=NE`) or swaps `OT`/`H2` (`OT=S, H2=E`) or swaps `M1`/`R1` pairs.
   - Check the LPDU swap direction when a player's clock is blocked by `FirstIcicle`: **Partner Swap** (`Supports CCW, DPS CW`, same as NA) vs **All CW / All CCW** rotation.
2. **Frigid Stone drop radius on Scythe Kick — UNVERIFIED:**
   - Verify whether LPDU drops Scythe Kick stones at inner ring (`~8y`) or outer wall (`~18–19y`) and whether `HouseOfLight` baiters stand inside max melee (`~1–4y`).
3. **Knockback group split & cardinal tie-break — UNVERIFIED:**
   - Confirm LPDU splits `G1 (MT H1 M1 R1)` North/West and `G2 (OT H2 M2 R2)` South/East (matching LPDU's P1/P2/P5 G1/G2 convention), especially the `FirstIcicle == 1` (`NE/SW`) and `FirstIcicle == 2` (`E/W`) assignments (`G1 = SW` vs `NE`, `G1 = W` vs `E`).
4. **Sinbound Holy rotation direction & Cursed handling — UNVERIFIED:**
   - Confirm whether LPDU uses **rotate away from Frozen Mirror** (same as NA) or **default CW, CCW only if Mirror is 45° CW**, and confirm the exact Cursed starting offset (`+15°` CW vs CCW) and recovery slide behavior.
5. **Thin Ice slide targets & bot timing:**
   - `SlideBots` dynamically avoids live puddles; verify whether LPDU expects bots to finish Sinbound Holy on a specific landmark (e.g., opposite the mirror, or on exact intercardinals/cardinals) so a human player sliding alongside their group has predictable clearance.

## Implementation checklist

- Add `public enum FruP2DiamondDustStrat { NaPartnerSwap, EuLpdu }` and constructor parameter to [FruP2DiamondDustAi.cs](../../AnoMech/Scenarios/Fru/P2DiamondDust/FruP2DiamondDustAi.cs) (`Name => "EU · LPDU"`, `Group => "EU"`).
- Register both strats in [FruP2DiamondDustScenario.cs](../../AnoMech/Scenarios/Fru/P2DiamondDust/FruP2DiamondDustScenario.cs).
- Adjust `Clocks`, `Clock` swap direction, `KnockbackOctant`, `RotationAroundRim`, and `StoneSpot` per the verified raidplan rules.
- Add deterministic `Probe` tests in [FruP2DiamondDustScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P2DiamondDust/FruP2DiamondDustScenarioTests.cs) covering:
  - Both `SupportsMarked = true/false` with `FirstIcicle = 0` (cardinal) and `FirstIcicle = 1` (intercardinal) to verify LPDU clock/swap positions.
  - All 4 `FirstIcicle` values (`0..3`) for `G1`/`G2` knockback sides.
  - Normal (CW & CCW) and `Cursed` Sinbound Holy rotations plus both `Stillness = true/false`.
  - 200-seed `ScenarioCatalogTests.SunnyDay` soak on both strats.
