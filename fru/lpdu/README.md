# Futures Rewritten (Ultimate) · LPDU implementation specs

Audit of every FRU scenario currently registered in [ScenarioCatalog.cs](../../AnoMech/Scenarios/ScenarioCatalog.cs) under [AnoMech/Scenarios/Fru](../../AnoMech/Scenarios/Fru), detailing what is needed to add or verify **EU · LPDU** support for each one.

Use the **Inner Circle** waymark preset in [FruZone.cs](../../AnoMech/Scenarios/Fru/FruZone.cs) (`A/B/C/D` at cardinals radius 10y, `1/2/3/4` at intercardinals radius 10y: `1=NW, 2=NE, 3=SE, 4=SW`, defined in [FruConstants.cs](../../AnoMech/Scenarios/Fru/FruConstants.cs)).

## Sim inventory

| Scenario | Current `AiStrats` | LPDU status | Spec |
|---|---|---|---|
| **P2 · Diamond Dust** | `NA · Partner Swap`, `JP · Mana` | **Missing LPDU** — verify clocks, swap rule, KB octants, Holy rotation & slides | [p2-diamond-dust.md](p2-diamond-dust.md) |
| **P2 · Light Rampant** | `NA · Conga`, `EU · LPDU`, `JP · Mana` | **Implemented** — audit Banish pairs/clocks & add EU unit tests | [p2-light-rampant.md](p2-light-rampant.md) |
| **P3 · Ultimate Relativity** | `NA`, `EU · LPDU`, `JP · Mana` | **Implemented** (`NW < H1 MT OT H2 > NE`, `SW < R1 M1 M2 R2 > SE`, Ice mid-stack) | — |
| **P3 · Apocalypse** | `NA priority / static spreads / OT bait`, `LPDU permaswap`, `JP · Mana` | **Implemented** — audit Darkest Dance tank bait & add EU unit tests | [p3-apocalypse.md](p3-apocalypse.md) |
| **P4 · Darklit Dragonsong** | `NA`, `NA · you take Somber Dance`, `JP · Mana` | **Missing LPDU** — distinct lineup, Healer-plants-North graph solve, 4-4 vs 7-1 Akh Morn | [p4-darklit-dragonsong.md](p4-darklit-dragonsong.md) |
| **P4 · Crystallize Time** | `NA priority / 7-1 Akh Morn (MT solo)`, `JP · Mana` | **Missing LPDU** — Fast Dragons & cleanses match; add LPDU Sprint/Rewind/4-4 Akh Morn option | [p4-crystallize-time.md](p4-crystallize-time.md) |
| **P5 · Fulgent Blade** | `Standard` | **Matches LPDU** — G1 left / G2 right Akh Morn already matches; optional `EU` labeling | [p5-fulgent-blade.md](p5-fulgent-blade.md) |
| **P5 · Paradise Regained** | `H first / M1-R1 NW / M2-R2 NE; lines T-M-R-H`, `JP · Mana` | **Matches LPDU** — Towers & Polarising Strikes already match; optional `EU` labeling & audit | [p5-paradise-regained.md](p5-paradise-regained.md) |

## Suggested implementation order

1. **[P4 · Darklit Dragonsong](p4-darklit-dragonsong.md)** — Largest functional gap between NA and LPDU (completely different lineup and tether rule; all mechanics already exist in the scenario).
2. **[P4 · Crystallize Time](p4-crystallize-time.md)** — Priority (`West < H2 H1 OT MT M1 M2 R1 R2 > East`), waymark cleanses (`3/4/B/D`), and early Fast Dragons catches already match; mainly needs LPDU Sprint/Rewind check and `4-4` vs `7-1` Akh Morn handling.
3. **[P2 · Diamond Dust](p2-diamond-dust.md)** — Confirm exact LPDU clock/swap/knockback/Holy details against the LPDU raidplan, then add `EuLpdu` strat branch.
4. **[P5 · Paradise Regained](p5-paradise-regained.md)** & **[P5 · Fulgent Blade](p5-fulgent-blade.md)** — Confirm minor P5 details and decide whether to keep region-neutral (`Group => null`) or expose `EU · LPDU` entries.
5. **[P2 · Light Rampant](p2-light-rampant.md)** & **[P3 · Apocalypse](p3-apocalypse.md)** — Close audit items and add deterministic LPDU position tests matching [FruP3UltimateRelativityScenarioTests.cs](../../tests/AnoMech.Tests/Scenarios/Fru/P3UltimateRelativity/FruP3UltimateRelativityScenarioTests.cs).

See [implementation.md](implementation.md) for the shared enum/UI/testing pattern.

## Conventions & evidence

- Role abbreviations: `MT` = `MainTank`, `OT` = `OffTank`, `H1` = `RegenHealer`, `H2` = `ShieldHealer`, `M1` = `MeleeDpsA`, `M2` = `MeleeDpsB`, `R1` = `PhysRangedDps`, `R2` = `CasterDps`.
- Light parties: **G1** = `MT, H1, M1, R1`; **G2** = `OT, H2, M2, R2`.
- Arena coordinates are local XZ around `(0, 0)` (subtract `(100, 0, 100)` from world coordinates): `-Z` = North, `+Z` = South, `+X` = East, `-X` = West, radius `20y`.
- Evidence sources: LPDU FRU Cheatsheet v0.5 (`Credit zo.e. Adapted from Qt Baka's version`), YASS FRU LPDU raidplan links (`yass-xiv.co.uk`), and direct audit of the current AnoMech source. Items not explicitly depicted on the cheatsheet or verified in-game are marked **UNVERIFIED** — confirm them against the linked raidplans before coding.
