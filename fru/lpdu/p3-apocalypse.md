# P3 · Apocalypse (LPDU audit)

- **Code:** [FruP3ApocalypseAi.cs](../../AnoMech/Scenarios/Fru/P3Apocalypse/FruP3ApocalypseAi.cs) · [FruP3ApocalypseScenario.cs](../../AnoMech/Scenarios/Fru/P3Apocalypse/FruP3ApocalypseScenario.cs) · [FruP3ApocalypseState.cs](../../AnoMech/Scenarios/Fru/P3Apocalypse/FruP3ApocalypseState.cs)
- **Tests:** [FruP3ApocalypseScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P3Apocalypse/FruP3ApocalypseScenarioTests.cs)
- **LPDU reference:** LPDU FRU Cheatsheet v0.5 (P3 Apoc).
- **Status:** **Implemented** (`LPDU permaswap`, `Group: "EU"`), with minor audit and test gaps listed below.

## What is already implemented in `LpduPermaswap`

Verified against the LPDU FRU Cheatsheet v0.5:

1. **Water group adjustment priority (`AdjustWaterGroups`, `Adjusters`, lines 66–78):**
   - Supports: `MT > OT > H1 > H2` (`0..3`).
   - DPS: `M1 > M2 > R1 > R2` (`4..7`).
   - Swapped players keep their new slot for the entire mechanic (`Permaswap == true`, "no freepoc").
2. **Pre-position box (`LpduBox`, lines 103–115):**
   - Support group (`1 A 4 D` / NW facing boss): `MT` front-left (`A`-side), `OT` front-right (`D`-side), `H1` back-left, `H2` back-right.
   - DPS group (`2 B 3 C` / SE facing boss): mirrored opposite (`M1`, `M2`, `R1`, `R2`).
   - Spreads wider (`LpduSpiritTakerSpread = 1.4f`) at `22.85s` for `SpiritTaker` (`24.8s`).
3. **Spreads, stacks, and Darkest Dance knockback (`Spread`, `PostEruption`, `SecondStack`, `KnockbackStack`, `ReturnStack`):**
   - Uses adjusted (`Permaswap`) group slots through `DarkEruption` (`36.0s`), second `DarkWater` (`41.8s`), `DarkestDance` knockback (`46.8s`), and third `DarkWater` (`50.8s`).

## Remaining audit items & gaps

1. **Darkest Dance tank bait (`TankBait`, line 59 & lines 145–150) — UNVERIFIED:**
   - Currently hardcoded to `PartyRole.OffTank` (rotating `180°` if OT swapped into the DPS group).
   - Confirm whether LPDU always assigns `OT` to bait Darkest Dance (or uses `MT` / tank invuln priority) and whether the swap-side angle (`angle += 180` when `Slot(OffTank) >= 4`) matches LPDU PF expectations.
2. **Strat label consistency:**
   - Currently `Name => "LPDU permaswap"` (while Light Rampant and Ultimate Relativity use `"EU · LPDU"`). Cosmetic only; keep as-is unless standardizing labels across FRU.
3. **Unit tests:**
   - [FruP3ApocalypseScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P3Apocalypse/FruP3ApocalypseScenarioTests.cs) currently only runs negative tests against `strat = 0` (`NA`). Add deterministic `strat = 1` (`LpduPermaswap`) `Probe` tests asserting:
     - Priority swap (`MT/OT` both have same Water duration → `MT` swaps, `OT` stays; `M1/M2` tie → `M1` swaps).
     - Swapped players stay in their swapped group through `DarkEruption` (`36.0s`) and all three `DarkWater` stacks (`22.8s`, `41.8s`, `50.8s`).
     - `OffTank` baits `DarkestDance` cleanly both when unswapped and when swapped into the DPS group.
