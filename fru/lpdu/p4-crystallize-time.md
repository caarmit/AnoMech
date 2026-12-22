# P4 · Crystallize Time (LPDU)

- **Code:** [FruP4CrystallizeTimeAi.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeAi.cs) · [FruP4CrystallizeTimeRoutes.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeRoutes.cs) · [FruP4CrystallizeTimeScenario.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeScenario.cs) · [FruP4CrystallizeTimeState.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeState.cs)
- **Tests:** [FruP4CrystallizeTimeScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeScenarioTests.cs)
- **LPDU reference:** LPDU FRU Cheatsheet v0.5 (P4 Crystallize Time) · Raidplan (`https://raidplan.io/plan/PPZ2sl43DYxq2vZ8`, Fast Dragons).
- **Status:** Missing LPDU strat (`AiStrats` currently only has `NA priority / 7-1 Akh Morn (MT solo)`).

## What the scenario simulates (timeline)

All mechanics are already modeled in `FruP4CrystallizeTimeScenario` and `FruP4CrystallizeTimeState`:

| Time | Event | Notes |
|---|---|---|
| `11.80s` | Debuffs assigned (`2× RedAero, 2× RedIce, BlueEruption, BlueIce, BlueDarkness, BlueWater`) + 6 hourglasses | `SlowNorthwest` (`bool`), `Corner` (`NW/NE/SE/SW`) |
| `15.10s` | Speed tethers (N/S quickened = yellow, NW/SE or NE/SW slowed = purple) | — |
| `15.30s` / `20.20s` | 2 Dragon Heads spawn North and fly circularly down W & E sides at `r = 12.6y` | Catching cleanses `Wyrmclaw` (Red) and drops cleanse puddle (`17.8s` life) |
| `21.50s` | `Maelstrom(0)` (N/S yellow hourglasses) | — |
| `23.90s` | `DarkWater` (4-man stack on `BlueWater`) | — |
| `25.90s` | `Fireworks` (`RedAero` knockbacks, `RedIce` & `BlueIce` donuts, `BlueEruption` spread) | `RedIce` cleanses dragons at E/W (~`26.2s`) |
| `27.00s` | `Maelstrom(1)` (unmarked hourglasses) | — |
| `28.80s` | `UnholyDarkness` (5-man stack on `BlueDarkness`) + `RedIceCleanseBy` | `RedAero` catches dragons early at SW/SE (~`30.2s`) |
| `29.30s` | 1st `TidalLight` wave set (crosses E↔W toward `Corner`) | — |
| `31.95s` | `Maelstrom(2)` (final slow purple hourglasses) | — |
| `35.70s` | 2nd `TidalLight` wave set (crosses N↔S toward `Corner`) | — |
| `42.90s` | `Quietus` (raidwide on 3 random carriers) | — |
| `44.80s` | `SaveReturns` (snapshots Rewind spots for all 8 players) | — |
| `48.50s` | `SpiritTaker` (spread away from Fragment at `(0, 0, -16)`) | — |
| `51.80s` | `Stun` + `CleanseBy` (un-cleansed `Wyrmclaw`/`Wyrmfang` kills) → `52.80s` `Rewind` | — |
| `53.70s` / `58.30s` | 2× `HallowedWingsKnockback` (from 1st then 2nd `TidalLight` sides; front 4 take `WildCharge` with front 1 `TankBuster` + `MagicVulnUp`) | Requires G1/G2 split with tanks in front |
| `69.00s–72.15s` | `AkhMorn` ×4 (Usurper on `MT`, Oracle on `OT`, `Stack(4, understacked: TankBuster)`) | Supports both `4-4` and `7-1` in `FruActions` |

## What ALREADY matches LPDU in the existing code

Checked directly against the LPDU FRU Cheatsheet v0.5 (`Inner Circle` waymarks: `B = E`, `D = W`, `3 = SE`, `4 = SW`):

1. **West/East priority (`Priority`, lines 29–31):**
   - Cheatsheet: `West < H2 H1 OT MT M1 M2 R1 R2 > East`.
   - Code: `[ShieldHealer, RegenHealer, OffTank, MainTank, MeleeDpsA, MeleeDpsB, PhysRangedDps, CasterDps]` — **exact match**.
2. **Opening & Fast Dragons catches ([FruP4CrystallizeTimeRoutes.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeRoutes.cs)):**
   - `BlueEruption` starts NW (when `SlowNorthwest`) / NE (`!SlowNorthwest`); `RedIce` West/East at W (`D`) / E (`B`); `RedAero` West at SW; `RedAero` East + `BlueIce` + `BlueWater` + `BlueDarkness` at SE (mirrored when `!SlowNorthwest`), curving inward after `Maelstrom(0)`.
   - `RedIce` pops dragons at E/W (~`26.2s`); `RedAero` catches the dragons early at SW/SE (`POST_HG_2` at `28.5s`, catching at ~`30.2s` **before** `Maelstrom(2)` at `31.95s`) — **already Fast Dragons**.
3. **Blue cleanse waymark assignments:**
   - Cheatsheet: **`3` = Blue Water**, **`4` = Blue Ice**, **`B` = Blue Darkness**, **`D` = Blue Eruption**.
   - Code: `BlueWater → Puddle(AeroEast)` (`3`), `BlueIce → Puddle(AeroWest)` (`4`), `BlueDarkness → Puddle(IceEast)` (`B`), `BlueEruption → Puddle(IceWest)` (`D`) — **exact match**.

## LPDU differences & items to verify before coding

Compare [FruP4CrystallizeTimeAi.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeAi.cs) and [FruP4CrystallizeTimeRoutes.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeRoutes.cs) against `https://raidplan.io/plan/PPZ2sl43DYxq2vZ8`:

1. **Post-final-hourglass Sprint & cleanse/Rewind pacing:**
   - Cheatsheet explicitly instructs: *"Pop sprint after final traffic light explodes and go cleanse & place rewind asap."*
   - Current NA AI walks at a constant `RunSpeed = 6f` (never calls `UseSprint`) and waits until `StopCleansingAt = 41.1f` to move to `RewindSpot` (arriving by `42.5f`).
   - Verify against `PPZ2sl43DYxq2vZ8` whether LPDU bots should sprint (`8.3 y/s`, calling `partyMember?.UseSprint(...)`) right after `Maelstrom(2)` (`31.95s`) and move to their Rewind spot earlier once cleansed (so human players practicing LPDU see bots in their Rewind corner at the expected time rather than waiting around `POST_EXA_4`).
2. **Rewind corner split for `HallowedWingsKnockback` (`RewindSpot`, lines 218–228) — UNVERIFIED:**
   - Current NA AI places **G1 (`MT, H1, M1, R1`) CCW of `Corner`** and **G2 (`OT, H2, M2, R2`) CW of `Corner`**, with `MT` leading G1 and `OT` leading G2 (`front = 22.7 / 20.5`, `back = 18.2 / 15.4` in reference scale).
   - Confirm against `PPZ2sl43DYxq2vZ8` whether LPDU uses the same **G1 CCW / G2 CW** rule or a different rule (e.g. **G1 North/West, G2 South/East**, or **knockback 1 = G1 / knockback 2 = G2** regardless of corner, or **Red/Blue split**).
3. **Spirit Taker spread after Rewind (`45.9s -> 48.5s`):**
   - Current NA AI dynamically picks grid candidates (`SpreadAwayFromPlayerForSpiritTaker`, lines 244–259) keeping `>= 6y` from player/other bots and `>= 9y` from Fragment at `(0, 0, -16)`. Confirm whether LPDU expects fixed spread spots or if dynamic player-avoidance is preferred for practice.
4. **Ending Akh Morn (`AkhMornSpot`, line 230) — `4-4` vs `7-1` — UNVERIFIED:**
   - Current NA AI explicitly names itself `"NA priority / 7-1 Akh Morn (MT solo)"` and puts `MT` solo at `(-9.3, 0, 0)` and the other 7 at `(0, 0, 0)`.
   - Confirm whether LPDU after CT uses **4-4** (G1 West on Usurper / G2 East on Oracle) or **7-1** (and if 7-1, whether `MT` or `OT` solos depending on who invulned `SomberDance` in Darklit!).
   - As in Darklit, `FruActions.AkhMornUsurperHit` / `AkhMornOracleHit` already support `Stack(4, understacked: TankBuster)`, so `4-4` only requires changing `AkhMornSpot` (ensure the two stacks sit far enough apart that they don't cross-hit `LightsDesign`/`DarknessDesign`).

## Implementation checklist

- Add `public enum FruP4CrystallizeTimeStrat { Na, EuLpdu }` to [FruP4CrystallizeTimeAi.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeAi.cs) (`Name => "EU · LPDU"`, `Group => "EU"`) and register both in [FruP4CrystallizeTimeScenario.cs](../../AnoMech/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeScenario.cs).
- Apply verified LPDU adjustments for post-`31.95s` Sprint / Rewind timing, `RewindSpot` G1/G2 split, and `AkhMornSpot` (`4-4` or LPDU `7-1`).
- Add deterministic `Probe` tests in [FruP4CrystallizeTimeScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P4CrystallizeTime/FruP4CrystallizeTimeScenarioTests.cs) verifying:
  - Priority `West < H2 H1 OT MT M1 M2 R1 R2 > East` on both `RedAero` and `RedIce` pairs.
  - All 4 Blue cleanse puddle targets (`3=Water, 4=Ice, B=Darkness, D=Eruption`).
  - `RewindSpot` positions for all 4 `Corner` values (`NW, NE, SE, SW`) with tanks in front.
  - `AkhMorn` group split at `69.0s`.
  - 200-seed `ScenarioCatalogTests.SunnyDay` soak on both strats.
