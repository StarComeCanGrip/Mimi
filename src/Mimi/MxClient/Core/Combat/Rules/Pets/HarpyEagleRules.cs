using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

// Only remember effects that cannot be reconstructed from the current packet.
internal sealed record EagleMemory(uint LastAction = 0, uint Start = 0, int Count = 0,
    string Refund = "", int Boosts = 0, uint CryThrough = 0, int? PreviousPositive = null,
    uint TheftThrough = 0)
{
    internal bool Continuing(uint settled) => Start > 0 && settled >= Start && settled - Start < 2;
    internal int Threshold => 50 + 20 * Count;
    internal int Bonus => Boosts > 0 ? 15 * Count : 0;
    internal (int Damage, int RestorePp, string Returned) Follow(int hp, bool final, bool hit)
    {
        if (!hit) return (0, 0, "");
        bool execute = hp < Threshold;
        return (execute ? 999 : Math.Min(120, Threshold), execute ? 2 : 0, final ? Refund : "");
    }
}

internal static class HarpyEagleRules
{
    private static readonly string[] Names = ["物攻", "物防", "魔攻", "魔防", "速度", "命中", "闪避", "暴击"];
    internal static int ShieldStage(int[] stages)
    {
        ReadOnlySpan<int> order=[5,6,3,1,4,2,0];
        foreach(int i in order) if(stages[i]>0) return i;
        return -1;
    }
    internal static EagleMemory StartCombo(SpiritState pet,EagleMemory memory,uint round,bool miss)
    {
        var reset=Enumerable.Range(0,pet.Stages.Length).Where(i=>!miss && pet.StageLockTurns==0 && pet.Stages[i]!=0).ToArray();
        return memory with {Start=round,Count=reset.Length,Boosts=reset.Length>0?2:0,
            Refund=string.Join("、",reset.Select(i=>Names[i]+"+"+Math.Abs(pet.Stages[i])))};
    }
    internal static void ReturnStages(SpiritState pet,string refund)
    {
        if(pet.StageLockTurns>0) return;
        foreach(string part in refund.Split('、',StringSplitOptions.RemoveEmptyEntries))
        {
            int split=part.IndexOf('+');
            if(split<=0 || !int.TryParse(part.AsSpan(split+1),out int level))continue;
            int i=Array.IndexOf(Names,part[..split]);
            if(i>=0 && i<pet.Stages.Length) pet.Stages[i]=Math.Clamp(pet.Stages[i]+level,-6,6);
        }
    }
    internal static int Heal(SpiritState pet) => 150 + Math.Max(0, pet.MaxHp - pet.Hp) * 4 / 10;
    internal static int Positive(SpiritState pet) => pet.Stages.Count(x => x > 0);
    internal static (int Reset, int Splash, int Delete, int Drain) Cry(SpiritState pet, SpiritState target)
    {
        int n = pet.Stages.Where((value, index) => value > 0 && index is not (0 or 1 or 4)).Count();
        bool empty = Positive(pet) == n;
        return (n, n == 0 ? 0 : 40 + 30 * n, empty ? 2 : 1, empty ? target.MaxHp / 5 : 0);
    }

    // Snapshot BEFORE the other slots recover. Unknown PP must not imply an empty slot.
    internal static int? Theft(SpiritState pet)
    {
        bool unknown = false;
        for (int i = 0; i < pet.SkillIds.Length; i++)
        {
            if (pet.SkillIds[i] == 0) continue;
            var pp = pet.KnownPpAt(i);
            if (pp == 0) return 2;
            if (pp == null) unknown = true;
        }
        return unknown ? null : 1;
    }

    internal sealed class GuardPath(SpiritState target)
    {
        private readonly int[] stages = (int[])target.Stages.Clone();
        internal int Hp { get; private set; } = target.Hp;
        internal int Shield { get; private set; } = Math.Max(0, target.Shield);
        internal int LastReset { get; private set; } = -1;
        private int generated;
        internal int Hit(int amount)
        {
            if (amount <= 0 || Hp <= 0) return amount;
            if (stages.Any(x => x > 0)) amount = Math.Max(1, amount * 7 / 10);
            int blocked = Math.Min(Shield, amount);
            // The forecast already includes the initial shield in target HP. Only subtract new absorption.
            int absorbed = Math.Max(0, blocked - (Shield - generated));
            generated -= absorbed;
            Shield -= blocked;
            Hp = Math.Max(0, Hp - (amount - blocked));
            if (Hp is > 0 and <= 200 && amount > blocked)
            {
                int index = target.StageLockTurns==0 ? ShieldStage(stages) : -1;
                if (index >= 0)
                {
                    LastReset = index;
                    stages[index] = 0;
                    int gain = Math.Clamp((target.MaxHp - Hp) * 3 / 10, 0, Math.Max(0, 300 - Shield));
                    generated += gain;
                    Shield += gain;
                }
            }
            return amount - absorbed;
        }
    }

    internal static void BeginRound(SpiritState? pet)
    {
        if (pet?.Id == 3250) pet.Eagle = (pet.Eagle ?? new()) with { PreviousPositive = Positive(pet) };
    }

    internal static void Observe(SpiritState? pet, AttackResInfo action, uint round, CombatCatalog? catalog)
    {
        if (pet?.Id != 3250 || pet.Index != action.OffenseIndex || pet.Eagle?.LastAction >= round) return;
        var memory = (pet.Eagle ?? new()) with { LastAction = round };
        bool follow = action.SkillId == 3464 && round > 0 && memory.Continuing(round - 1);
        if (!follow)
        {
            if (memory.Boosts > 0 && catalog?.Skill(action.SkillId)?.DamageType is 1 or 2)
                memory = memory with { Boosts = memory.Boosts - 1 };
            if (action.SkillId == 3464)
            {
                memory=StartCombo(pet,memory,round,action.IsMiss);
            }
            else
            {
                memory = memory with { Start = 0 };
                if(action.SkillId==3466 && !action.IsMiss) memory=memory with {TheftThrough=round+3};
                if (action.SkillId == 3465 && !action.IsMiss && (pet.Stages[0] > 0 || pet.Stages[1] > 0 || pet.Stages[4] > 0))
                    memory = memory with { CryThrough = round + 2 };
            }
        }
        pet.Eagle = memory;
    }

    internal static void EndMatchup(SpiritState? leaving, SpiritState? opponent)
    {
        if (leaving != null) leaving.Eagle = null;
        if (opponent?.Eagle is {} memory) opponent.Eagle = memory with { CryThrough = 0, TheftThrough=0 };
    }

    internal static string? Describe(SpiritState pet, SpiritState target, uint round)
    {
        if (pet.Id != 3250 || pet.Died) return null;
        bool Ready(ushort id) => Array.IndexOf(pet.SkillIds, id) is >= 0 and var slot && pet.KnownPpAt(slot) != 0;
        var parts = new List<string>();
        var memory = pet.Eagle;
        if (FixedDamageForecast.Protected(pet, 3463))
        {
            int n = Positive(pet);
            parts.Add($"防控中正强{n}项" + (n > 0 ? "，减伤30%" : "") +
                (memory?.PreviousPositive > n ? "，项数减少，核对强降对手物防1级" : ""));
        }
        if (memory?.CryThrough > round) parts.Add($"鹰啸额耗与威力反伤60预计余{memory.CryThrough - round}轮，换下解除");
        if (memory?.Boosts > 0) parts.Add($"后续{memory.Boosts}次威力+{memory.Bonus}");
        if (memory?.Continuing(round) == true)
        {
            bool last = round > memory.Start;
            var hit = memory.Follow(target.Hp, last, true);
            parts.Add($"困兽第{(last ? 3 : 2)}轮，首轮重置{memory.Count}项，精力<{memory.Threshold}斩杀，当前命中固伤{hit.Damage}" +
                (hit.RestorePp > 0 ? "并全回2PP" : "") + (hit.Returned.Length > 0 ? "，命中返还" + hit.Returned : ""));
        }
        else
        {
            if (Ready(3463)) parts.Add($"14蔽日基础回{Heal(pet)}，未计溢出和减疗");
            if (Ready(3465))
            {
                var cry = Cry(pet, target);
                parts.Add($"11鹰啸清{cry.Reset}项，波及{cry.Splash}，群删{cry.Delete}" +
                    (cry.Delete == 2 ? $"，吸{cry.Drain}后物攻+1" : "，额耗3轮，出威力另受60"));
            }
            if (Ready(3466)) parts.Add($"偷云回其他各1PP，召唤失败时{Positive(target)}项各转{Theft(pet)?.ToString() ?? "1或2"}级");
            if (Ready(3464))
            {
                int n = pet.Stages.Count(x => x != 0);
                parts.Add($"困兽若现在首轮命中清{n}项，后两轮精力<{50 + 20 * n}触发999");
            }
        }
        return string.Join("；", parts);
    }
}
