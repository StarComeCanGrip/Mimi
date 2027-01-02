using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private const int DispelBelch = 3909;

    internal struct DispelState
    {
        internal uint BelchRound, ExecuteThrough, GreedyRound;
        internal bool ExecutionUnlocked;
    }

    private void DispelMove(SpiritState p, SpiritState t, CombatSkill move, bool miss)
    {
        ref var d = ref Fx(p).Dispel;
        d.ExecuteThrough = 0;
        if (miss) return;
        d.BelchRound = State.Round + 1;
        Damage(t, Math.Min(150, DerivedFixed(p,t,70,0,stat:0)));
        if (!p.Died) Damage(t, Math.Min(150, DerivedFixed(p,t,70,0)));
        if (p.Died) return;
        Heal(p,p.MaxHp / 5);
        GrantImmunity(p,move.Id,1);
        if (p.Hp * 10 > p.MaxHp * 7) OtherPp(t,0,-1);
    }

    private bool WatchDispelReply(SpiritState p, Span<int> stages)
    {
        if (p.Died || Fx(p).Dispel.BelchRound != State.Round + 1) return false;
        p.Stages.AsSpan().CopyTo(stages);
        return true;
    }

    private void FinishDispelReply(SpiritState p, ReadOnlySpan<int> stages)
    {
        if (p.Died || p.StageLockTurns > 0) return;
        bool reversed = false;
        for (int i = 0; i < p.Stages.Length; i++)
        {
            int drop = stages[i] - p.Stages[i];
            if (drop <= 0) continue;
            p.Stages[i] = Math.Min(6,stages[i] + drop);
            reversed = true;
        }
        if (!reversed) return;
        Heal(p,p.MaxHp * 15 / 100);
        Up(p,2);
    }

    private void ScheduleDispelFollow(SpiritState p, SpiritState t)
    {
        ref var d = ref Fx(p).Dispel;
        uint round = State.Round + 1;
        if (p.Died || d.BelchRound != round) return;
        ref var target = ref Fx(t);
        if (target.LastActiveRound == round && catalog.Skill((uint)target.LastActive)?.DamageType == 3)
            d.ExecutionUnlocked = true;
        if (d.ExecutionUnlocked) d.ExecuteThrough = round + 2;
    }

    private void DispelFollow(SpiritState p, SpiritState t, int move)
    {
        ref var d = ref Fx(p).Dispel;
        uint round = State.Round + 1;
        if (p.Died || t.Died || t.Hp > 100 || move == DispelBelch ||
            d.ExecuteThrough < round || d.BelchRound >= round) return;
        ConsumeBlade(p,DispelBelch);
        log?.Add("打嗝震续段");
        Damage(t,9999);
    }

    private void RestoreDispelEvent(SimEvent e, SimEvent? history)
    {
        if (e.Move == DispelBelch && e.Round > 0 &&
            BattleState.Find(Team(e.Mine),e.Actor) is {} dispel)
        {
            ref var d = ref Fx(dispel).Dispel;
            if (e.Follow)
            {
                if (!e.Missed && e.TargetLoss > 0) d.ExecutionUnlocked = true;
            }
            else
            {
                d.ExecuteThrough = 0;
                if (!e.Missed)
                {
                    d.BelchRound = e.Round;
                    if (e.OpponentCast(history) is {} reply && catalog.Skill((uint)reply.Move)?.DamageType == 3)
                        d.ExecutionUnlocked = true;
                    if (d.ExecutionUnlocked) d.ExecuteThrough = e.Round + 2;
                }
            }
        }
        else if (e.Move < 0 && BattleState.Find(Team(e.Mine),e.Actor) is {Id:3406} outgoing)
            Fx(outgoing).Dispel.ExecuteThrough = 0;

        if (e.Move == 3907 && !e.Follow && !e.Missed &&
            !Team(!e.Mine).Any(q=>Fx(q).Duel.Marked) && BattleState.Find(Team(!e.Mine),e.Target) is {} locked)
            Fx(locked).Duel.Marked = true;
        if (e.DefeatedTarget && BattleState.Find(Team(!e.Mine),e.Target) is {} defeated)
            Fx(defeated).Duel.Marked = false;
    }

    private static int? DispelSatiety(string? text)
    {
        if (text == null || !text.Contains("饱食度")) return null;
        var match = Regex.Match(text,@"饱食度[：:]?(\d+)(?:[–-]\d+)?/10");
        return match.Success && int.TryParse(match.Groups[1].Value,out int satiety) ? Math.Clamp(satiety,0,10) : null;
    }

    private void FinishDispelCast(SpiritState p, int move)
    {
        if (!Carries(p,3907) || Shared(move) || p.Died) return;
        ref var satiety = ref Fx(p).Duel.Sat;
        if (p.Hp == p.MaxHp) satiety = Math.Min(10,satiety+2);
        WriteDispelSatiety(p,satiety);
    }

    private static void WriteDispelSatiety(SpiritState p, int satiety) =>
        p.TalentDisplayMarks["satiety/self"]=new TalentDisplayMark("satiety","饱食度",null,true,$"饱食度{satiety}/10");
}
