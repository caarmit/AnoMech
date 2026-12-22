# FRU LPDU implementation and testing pattern

Follow the pattern established by [FruP2LightRampantAi.cs](../../AnoMech/Scenarios/Fru/P2LightRampant/FruP2LightRampantAi.cs) and [FruP3UltimateRelativityAi.cs](../../AnoMech/Scenarios/Fru/P3UltimateRelativity/FruP3UltimateRelativityAi.cs).

## Code conventions

1. **Keep `*Scenario` and `*State` strat-agnostic.** All LPDU behavior belongs in `*Ai.cs`. Never branch on strat selection in `*Scenario` or `*State`. If a `*State` type currently pre-computes an NA-specific helper (like `FruP4DarklitDragonsongState.LineupOrder`), compute LPDU assignments inside `*Ai` from the underlying fight state (`ChainLink`, `TetherWater`, `FreeWater`, etc.) rather than duplicating fight rolls.
2. **Strat enum and region grouping.**
   - Add a `public enum FruP<N><Mechanic>Strat { Na..., EuLpdu }` alongside the AI class.
   - Default the constructor parameter to the existing NA strat so existing callers/tests keep index `0`:
     ```csharp
     public sealed class FruP...Ai(FruP...Strat strat = FruP...Strat.Na) : IScenarioAi<FruP...State>
     {
         public string Name => strat == FruP...Strat.EuLpdu ? "EU · LPDU" : "...";
         public string Group => strat == FruP...Strat.EuLpdu ? "EU" : "NA";
     ```
   - Append the new `EuLpdu` entry after existing entries in `AiStrats` inside `*Scenario.cs` so saved strat indices and existing `NegativeRun` tests (which default to `strat = 0`) remain unchanged.
   - Note: `MainWindow` groups strats by `IScenarioAi.Group` (`"NA"`, `"EU"`). Scenarios whose strat is identical across regions (`P5FulgentBlade`, `P5ParadiseRegained`) currently leave `Group => null` (ungrouped); only add `Group` if a distinct regional variant is added or if you intentionally want the NA/EU picker shown.
3. **No comments in `*Ai.cs`.** Per `AGENTS.md`, scenario AI files carry intent via descriptive method and constant names only.
4. **Coordinate scale note.** Several FRU AIs adapted coordinates from `WCGH/FRU-Sim` using `S = 1f / 2.358f` (`FromSim(north, east) => new(east * S, 0, -north * S)`) or `ReferenceScale = 10f / 23.74f`. Keep new spots in game yalms or reuse the file's existing helper consistently.

## Verification

Every catalog entry must pass `ScenarioCatalogTests.SunnyDay` with zero deaths across randomized seeds, **plus** deterministic position/assignment tests proving the bots actually perform the LPDU strat (not merely survive).

```sh
# Build plugin cleanly
dotnet build AnoMech/AnoMech.csproj

# Targeted mechanic tests + 200-seed randomized soak
dotnet test tests/AnoMech.Tests \
  --filter "FullyQualifiedName~FruP4DarklitDragonsong|Name~Darklit" \
  -- TestRunParameters.Parameter\(name=\"SunnySeeds\",value=\"200\"\)

# Full test suites
dotnet test tests/AnoMech.Tests
dotnet test tests/AnoMech.Relay.Tests
```

On Linux, NUnit skips `net10.0-windows` assemblies unless `SupportedOSPlatformAttribute` generation is suppressed during test execution (`DALAMUD_HOME=~/.xlcore/dalamud/Hooks/dev dotnet test -p:GenerateSupportedOSPlatformAttribute=false -p:NoWarn=CA1416 tests/AnoMech.Tests ...`); always finish with a normal `dotnet build AnoMech/AnoMech.csproj` afterward so the DLL loaded by Dalamud keeps its standard metadata.

### Required tests per LPDU strat

- Deterministic `ScenarioRun.Execute(..., strat: <lpduIndex>, ...)` with `Probe` assertions checking exact bot positions/sides at each decision snapshot for every priority pair, mirrored/rotated variant, and edge case.
- Verify no existing `NA` (`strat: 0`) negative tests regress.
- High-seed (`SunnySeeds=200`) soak covering all randomized combinations.
- In-game check: readable bot movement timing at 1x speed (avoid waiting until the final 0.25s if the human needs to read a partner/flex before moving).
