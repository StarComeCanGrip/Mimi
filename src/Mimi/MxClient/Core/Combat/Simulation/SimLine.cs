using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed record ExpectedTurn(uint? Round = null, int[]? MineHp = null, int[]? RivalHp = null,
    int[]? MinePp = null, int[]? RivalPp = null, int? MineLock = null, int? RivalLock = null)
{
    internal void Verify(BattleSimulation.Turn turn)
    {
        if (Round != null && turn.Round != Round || MineLock != null && turn.Mine.Lock != MineLock ||
            RivalLock != null && turn.Rival.Lock != RivalLock)
            throw new InvalidOperationException($"R{turn.Round} 回合或禁锢余量与预期不符");
        Test(MineHp,turn.Mine.Hp,"我方血量");
        Test(RivalHp,turn.Rival.Hp,"敌方血量");
        Test(MinePp,turn.Mine.Pp,"我方前台PP");
        Test(RivalPp,turn.Rival.Pp,"敌方前台PP");
        static void Test(int[]? expected,int[] actual,string field)
        {
            if (expected != null && !expected.SequenceEqual(actual))
                throw new InvalidOperationException($"{field} 预期 [{string.Join("/",expected)}] 实际 [{string.Join("/",actual)}]");
        }
    }
}

internal sealed record SimLine(string Name, int[][] Turns, double Roll = 0.5,
    bool MineWinsTie = true, int[]? ThroughDodge = null, int[]? MissMine = null, int[]? MissRival = null,
    int[]? Paralyzed = null, bool NewShieldImmediate = false, ExpectedTurn? Expect = null,
    System.Collections.Generic.IReadOnlyList<int>? MineDraws = null, System.Collections.Generic.IReadOnlyList<int>? RivalDraws = null,
    int[]? MineDrops = null, int[]? RivalDrops = null,
    byte? ExpelChoice = null,
    // 已结算录像复核专用。主动招和带出招独立判定，固伤不再另乘暴击倍率。
    int[]? CriticalMine = null, int[]? CriticalRival = null, int? OathFailurePower = null)
{
    // Offline diagnostics only. Excludes fixed damage, healing, recoil and residual status ticks.
    [System.Text.Json.Serialization.JsonIgnore]
    internal bool? ReplayFirst {get;init;}
    internal bool RecordedAccuracy {get;init;}
    // 回放基线不猜解除时机，另跑有实际后手指令的秒解分支。
    internal bool AuditInstantThaw {get;init;}
    internal bool MinePlannerRecoil {get;init;}
    internal bool RivalPlannerRecoil {get;init;}
    internal bool MineSelfTarget {get;init;}
    internal bool RivalSelfTarget {get;init;}
    internal bool MineFollowOnly {get;init;}
    internal bool RivalFollowOnly {get;init;}
    internal readonly record struct FollowRoll(int Turn,bool Mine,uint Skill,bool Critical,bool Miss);
    internal FollowRoll[]? FollowRolls {get;init;}
    internal readonly record struct ChaiKeRoll(int Turn,bool Mine,ChaiKeExpression Expression);
    internal ChaiKeRoll[]? ChaiKeRolls {get;init;}
    internal Action<bool,uint,int>? ObservePower { get; init; }
    // 华光首段是按魔攻、魔防结算的固伤，独立于威力伤害日志。
    internal Action<bool,int>? ObserveSoulHit { get; init; }
    // Offline replay sensitivity only. Do not widen the draw shared with fixed damage.
    internal BattleSimulation.PowerRolls? AuditPowerScale { get; init; }
}
