using AnoMech.Core.Game.Ai;
using AnoMech.Core.SimObjects;

namespace AnoMech.Scenarios.Umad.P2Forsaken.Ai;

public sealed class UmadP2ForsakenLpduBuddies225Ai : IScenarioAi<UmadP2ForsakenState>
{
    public string Name => "[LPDU] Buddies (22.5°)";
    public string? Group => "EU";

    public void Run(UmadP2ForsakenState state, SimWorld world)
        => new UmadP2ForsakenLpduBuddiesAiHelper(
               UmadP2ForsakenLpduBuddiesAiHelper.Circle225Odd,
               UmadP2ForsakenLpduBuddiesAiHelper.Circle225Even,
               UmadP2ForsakenLpduBuddiesAiHelper.KroxyReorder).Run(state, world);
}
