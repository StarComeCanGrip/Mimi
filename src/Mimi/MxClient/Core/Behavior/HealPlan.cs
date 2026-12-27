namespace MxClient.Core.Behavior;

public readonly record struct HealPlan(HealScope Scope, HealPick Pick, bool BenchOnly, int PreHealPercent = 0)
{
    public static readonly HealPlan None = new(HealScope.None, HealPick.Static, BenchOnly: false);

    public bool HealsMates => Scope is HealScope.Ally or HealScope.Team;
    public bool Specific => Pick != HealPick.Static;
    internal bool AssumeHealerActive { get; init; }
    internal int? ExtraTarget { get; init; }
}
