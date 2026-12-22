# P4 · Darklit Dragonsong (LPDU)

- **Code:** [FruP4DarklitDragonsongAi.cs](../../AnoMech/Scenarios/Fru/P4DarklitDragonsong/FruP4DarklitDragonsongAi.cs) · [FruP4DarklitDragonsongScenario.cs](../../AnoMech/Scenarios/Fru/P4DarklitDragonsong/FruP4DarklitDragonsongScenario.cs) · [FruP4DarklitDragonsongState.cs](../../AnoMech/Scenarios/Fru/P4DarklitDragonsong/FruP4DarklitDragonsongState.cs)
- **Tests:** [FruP4DarklitDragonsongScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P4DarklitDragonsong/FruP4DarklitDragonsongScenarioTests.cs)
- **LPDU reference:** LPDU FRU Cheatsheet v0.5 (P4 Darklit Dragonsong) · Raidplan (`https://raidplan.io/plan/scWeh81_SDmJyOsn`).
- **Status:** Missing LPDU strat (`AiStrats` currently only has `NA` and `NA · you take Somber Dance`). This is the largest functional difference between NA and LPDU among the remaining FRU scenarios.

## What the scenario simulates (timeline & constraints)

All mechanics are already implemented in `FruP4DarklitDragonsongScenario` and `FruActions`:

| Time | Event | Hard constraints |
|---|---|---|
| `6.60s` | `AkhRhai` snapshots + `9.15s–14.46s` 10 repeating ticks | Party baits together mid, spreads out by `8.8s`, must not hit Fragment at `(0, 0, -16)` |
| `16.00s` | `DarkWater` stack lockons (1 chained, 1 untethered) | `state.TetherWater`, `state.FreeWater` |
| `21.90s` | `RefulgentChain` tethers (4-cycle: 1 tank, 1 healer, 2 DPS) + 3× `Lightsteeped` | `state.ChainLink(0..3)` |
| `24.10s` | North tower `(0, 0, -8)` & South tower `(0, 0, +8)` appear (radius `4y`, 2 soakers each) | — |
| `28.90s–42.90s` | `RefulgentFate` active chains | Any chain link shorter than `CurseMinLength = 9.5f` wipes the raid |
| `32.20s` | `BrightHungerDarklit` (towers resolve, 2 soakers each, +1 `Lightsteeped`) | 5th `Lightsteeped` wipes; <2 soakers wipes |
| `33.05s` | `PathOfLight` cones on **4 closest players to `(0, 0, 0)`** (+1 `Lightsteeped`) | Must hit the 4 untethered players, not tower soakers or Fragment at `(0, 0, -16)` |
| `35.30s` | `HallowedWings` (East or West half-room cleave from Usurper) | `state.EastWing` (`true` = East cleaved, West safe) |
| `35.60s` | `SpiritTaker` (jump + AoE + knockback on `state.SpiritTakerTarget`) | Spread so only target is hit; keep chains `>= 9.5y`; don't hit Fragment |
| `40.15s` | `DarkWater` (two 4-man stacks on `TetherWater` & `FreeWater`) | One stack North, one South on safe half of `HallowedWings`; chains still active until `42.90s` |
| `43.80s` | `SomberDanceFar` (TankBuster + `PhysVulnUp` `3.96s` on **farthest** player from Oracle) | Oracle jumps to landing short of target |
| `47.00s` | `SomberDanceNear` (TankBuster on **closest** player to Oracle; lethal if carrying `PhysVulnUp` without 100% invuln) | — |
| `57.75s–60.90s` | `AkhMorn` ×4 (Usurper hits `MT` with `LightsDesign`, Oracle hits `OT` with `DarknessDesign`) | `Stack(4, understacked: TankBuster)` — **supports both `4-4` and `7-1`** in [FruActions.cs](../../AnoMech/Scenarios/Fru/FruActions.cs#L380-L398) |

## Critical state note: do NOT use `state.LineupOrder` for LPDU

[FruP4DarklitDragonsongState.cs](../../AnoMech/Scenarios/Fru/P4DarklitDragonsong/FruP4DarklitDragonsongState.cs#L13-L58) pre-computes `LineupOrder` specifically for NA's bowtie/box/hourglass swap against NA's lineup (`H1, H2, MT, OT` north; `R1, R2, M1, M2` south).

For LPDU, **ignore `state.LineupOrder`** and compute LPDU assignments directly inside `FruP4DarklitDragonsongAi` from:
- The 4-cycle edges `state.ChainLink(0..3)` (which gives the exact 4 chained players and which two are directly tethered to the chained healer).
- `state.TetherWater` and `state.FreeWater`.

This keeps `FruP4DarklitDragonsongState` completely untouched and strat-agnostic.

## Exact LPDU strategy (from LPDU FRU Cheatsheet v0.5)

### 1. Opening Akh Rhai & pre-chain lineup (`14.5s -> 21.9s`)

Cheatsheet rule: **"Line up with Healers North, Tanks NW, and DPS SE."**

Around the center boss hitbox ring (all facing/hugging the ring so chains are visually readable at `21.9s`):
- **Healers North:** `H1` slightly NNW, `H2` slightly NNE.
- **Tanks NW / W:** `MT` at WNW, `OT` at W (just CCW of `MT`).
- **DPS SE / S (CW from East):** `R2` at ESE, `R1` at SE, `M2` at SSE, `M1` at S.

(Compare to NA `Lineup`, lines 98–108, which puts all 4 supports in a wide North arc and all 4 DPS in a wide South arc.)

### 2. Tethered players (`21.9s -> 28.9s` Curses, `32.2s` Towers)

Cheatsheet rule:
> **Healer Plants North.**  
> **If you are *not* tethered to a healer, go north, otherwise, go south.**

Graph algorithm from `state.ChainLink(0..3)`:
1. Find the unique chained healer `H` (`IsChained && role is RegenHealer or ShieldHealer`).
2. Find the two chained players directly linked to `H` (`linkedToHealer` = neighbors of `H` in the 4-cycle) and the one chained player **not** linked to `H` (`oppositeHealer` = the remaining vertex of the 4-cycle).
3. Assign tower slots (all 4 links connect North tower ↔ South tower, length `>= 16y >> 9.5y`, automatically forming a clean bowtie/hourglass for every possible `Shape` 0/1/2 without shape-reading):
   - **North tower `(0, 0, -8)`:** `H` plants **NE** (`+x, -8`), `oppositeHealer` takes **NW** (`-x, -8`).
   - **South tower `(0, 0, +8)`:** `linkedToHealer` take **SW** (`-x, +8`) and **SE** (`+x, +8`).
     - Tie-break between the two South-tower players: Tank (if one of them is the chained tank) takes **SW** (matching its NW lineup side, as shown by `OT` SW / `R2` SE on the cheatsheet) and DPS takes **SE**. If both are DPS (`oppositeHealer` is the chained tank), keep their lineup order (`M1, M2, R1, R2` → leftmost/CCW takes SW, rightmost/CW takes SE — **UNVERIFIED** exact DPS/DPS tie-break on `raidplan.io/plan/scWeh81_SDmJyOsn`).

### 3. Untethered players (`PathOfLight` cone baits at `33.05s` & Dark Water swap)

Cheatsheet rule:
> **If you are untethered and have a stack marker, make sure to bait your cleave & take the stack on the side (N/S) opposite the other stack marker.**

From the cheatsheet diagram (right side):
- **West baits (2 untethered Supports: untethered Tank + untethered Healer):**
  - Default: Tank **NW-mid** (`WNW`, North group) and Healer **SW-mid** (`WSW`, South group) — **UNVERIFIED** default N/S order when neither support has Water (cheatsheet shows `MT` NW, `H1` SW when `H1` has Water and `R1` North has the tethered Water).
- **East baits (2 untethered DPS):**
  - Default: one **NE-mid** (`ENE`, North group) and one **SE-mid** (`ESE`, South group) — cheatsheet shows `M2` NE, `M1` SE (**UNVERIFIED** exact default priority among the 2 untethered DPS when neither has Water, e.g. `R2 > R1 > M2 > M1` North→South).
- **Dark Water N/S adjustment:**
  - Determine whether `state.TetherWater` is in the **North tower** (`tetherWaterNorth = TetherWater == H || TetherWater == oppositeHealer`).
  - If `state.FreeWater` is currently placed on the **same** N/S half as `tetherWaterNorth`, swap `FreeWater` with the other untethered player on their **same E/W side** (West supports swap with each other; East DPS swap with each other).
- **Distance invariant for `PathOfLight` (`33.05s`):**
  - All 4 untethered baiters must be **closer to `(0, 0, 0)`** than all 4 tower soakers (`r < 7.8y`, e.g. `FromSim(±6.7f, ±14.6f)` → `r = 6.8y` vs tower soakers at `FromSim(±19f, ±5.2f)` → `r = 8.35y`), and angled clear of the Fragment at `(0, 0, -16)`.

### 4. Spirit Taker (`35.6s`) & Dark Water (`40.15s`)

- **Spirit Taker spread (`33.1s -> 35.6s`):**
  - All 8 players spread apart (same clearance rules as NA: tethered players widen E/W along `z ≈ ±8`, untethered players spread along E/W `z ≈ 0` well south of Fragment at `(0, 0, -16)`). **UNVERIFIED** whether LPDU uses specific fixed Spirit Taker spread spots different from NA's `SpiritTakerSpread` (lines 116–122).
- **Dark Water + Hallowed Wings (`35.65s -> 40.15s`):**
  - North group (2 North tower + 2 North untethered) stacks at North safe side of `HallowedWings`; South group (2 South tower + 2 South untethered) stacks at South safe side (`FromSim(±17.3f, state.EastWing ? -15.5f : 15.5f)`), keeping all chains `>= 14y > 9.5y`.

### 5. Somber Dance (`43.8s` & `47.0s`) — UNVERIFIED tank rule

- Currently NA offers two strats: bot MT takes both hits (`invuln`) vs player tank takes both hits (`NA · you take Somber Dance`).
- Check `raidplan.io/plan/scWeh81_SDmJyOsn` whether LPDU assigns:
  - **One tank invulns both hits** (same mechanic as NA, choosing `MT` / `OT` or offering `EU · LPDU` + `EU · LPDU (you take Somber Dance)`), OR
  - **Two-tank swap** (untethered tank takes `SomberDanceFar`, chained tank takes `SomberDanceNear`, avoiding invuln). Note the sim already models `SomberDanceNear` cleanly for either approach (`PhysVulnUp` only kills if the *same* tank takes both without invuln).

### 6. Akh Morn (`57.75s`) — `4-4` vs `7-1` — UNVERIFIED

- Current NA AI (`FruP4DarklitDragonsongAi.cs`, line 129) hardcodes **7-1** (`MT` solo at `(-9.3, 0, 0)`, everyone else at `(0, 0, 0)`).
- Confirm whether LPDU P4 Akh Morn 1 uses **4-4** (G1 on Usurper West `(-3.55, 0, 0)` + G2 on Oracle East `(+3.53, 0, 0)` — or `MT` + North/G1 vs `OT` + South/G2, separated by `> 6y` so the two stacks don't overlap and apply opposite `LightsDesign`/`DarknessDesign`) or **7-1** (invuln tank solo, 7 on other boss).
- Note: `FruActions.AkhMornUsurperHit` and `AkhMornOracleHit` already support `Stack(4, understacked: TankBuster)`, so **4-4 works out of the box** as soon as the two 4-player groups stand on `(-6.5, 0, 0)` (Usurper/MT side) and `(+6.5, 0, 0)` (Oracle/OT side) — verify exact AoE radius in `Action.csv` before picking separation distance!

## Implementation checklist

- Replace `bool playerBaitsSomberDance` constructor with an enum (`Na`, `NaPlayerSomber`, `EuLpdu`, `EuLpduPlayerSomber` — or keep NA entries at indices `0, 1` and append `EuLpdu` entries at `2, 3`).
- Compute LPDU tower & bait assignments purely from `state.ChainLink(0..3)`, `state.TetherWater`, and `state.FreeWater` (no changes to `FruP4DarklitDragonsongState`).
- Add deterministic `Probe` tests in [FruP4DarklitDragonsongScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P4DarklitDragonsong/FruP4DarklitDragonsongScenarioTests.cs) covering:
  - All 3 `Shape` values (`0, 1, 2`) verifying the chained healer plants North-East, the player **not** linked to the healer goes North-West, and the two linked players go South.
  - Untethered Dark Water swap when both Water markers initially fall on the same N/S half (both West Support Water and East DPS Water).
  - `PathOfLight` hits all 4 untethered players and misses all 4 tower soakers + Fragment.
  - `AkhMorn` positioning (4-4 or 7-1 as verified).
  - 200-seed `ScenarioCatalogTests.SunnyDay` soak on all strats.
