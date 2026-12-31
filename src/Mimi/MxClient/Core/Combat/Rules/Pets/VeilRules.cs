using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class VeilRules
{
    internal const int Fog = 1, Blade = 2;
    internal const int MaxExits = 2;
    internal const int MechanicalBonus = 30;
    // Empirical only: 104606, mean observed / simulated mid power hit = 1.42955
    // across eight incoming chains with Prison active and 610 estimated attack.
    // Recheck after panel decoding changes. Never scale the fixed follow-up.
    internal static double ChainPowerRate(int skill,bool prisonActive) =>
        skill==3818 && prisonActive ? 1.43 : 1;
    internal static int PrisonTurns(bool first) => first ? 5 : 8;
    internal static bool MechanicalPower(CombatSkill move) =>
        move.Property==17 && move.DamageType is 1 or 2;
    internal static int PrisonRelation(int relation,int marks,bool activeGuard) =>
        activeGuard && marks==(Fog|Blade) ? Math.Max(0,relation) : relation;
    internal static int Marks(SpiritState pet) =>
        (pet.TalentDisplayMarks.ContainsKey("veil_fog") ? Fog : 0) |
        (pet.TalentDisplayMarks.ContainsKey("veil_blade") ? Blade : 0);

    internal static void SetMarks(SpiritState p,int marks)
    {
        if(VeilRules.Marks(p)==marks) return;
        void Mark(int bit,string key,string label)
        {
            if ((marks&bit)==0) p.TalentDisplayMarks.Remove(key);
            else p.TalentDisplayMarks[key]=new TalentDisplayMark(key,label,null,true,label);
        }
        Mark(1,"veil_fog","雾灵"); Mark(2,"veil_blade","仗剑");
    }

    internal static double TurnRate(int ownRoll,int otherRoll) =>
        (ownRoll==Blade?1.15:1)*(otherRoll==Fog?.85:1);
    // MyDetreat excludes both temporary modifiers. Only use settled healing,
    // allowing a point of rounding drift and requiring a unique pair.
    internal static (int Own,int Other) GuardDraws(int uses,int percent,int healed,bool opposingRoll)
    {
        if(uses<=0 || percent<=0 || healed<=0)return default;
        long basis=(long)GuardHeal(uses)*percent;
        (int Own,int Other) found=default;
        for(int own=Fog;own<=Blade;own++)
        for(int other=opposingRoll?Fog:0;other<=(opposingRoll?Blade:0);other++)
        {
            int rate=(int)Math.Round(10000*TurnRate(own,other));
            if(Math.Abs(basis*rate/1000000-healed)>1 && Math.Abs(basis/100*rate/10000-healed)>1)continue;
            if(found.Own!=0)return default;
            found=(own,other);
        }
        return found;
    }
    internal static (int Mine,int Rival) MergeDraws((int Own,int Other) mine,(int Own,int Other) rival)
    {
        static int Agree(int direct,int inferred)=>direct==0?inferred:inferred==0 || direct==inferred?direct:0;
        return (Agree(mine.Own,rival.Other),Agree(rival.Own,mine.Other));
    }
    internal static int GuardReceipt(AttackResInfo attack)
    {
        if(attack.SkillId!=3817 || attack.SkillType!=1 || attack.IsMiss)return 0;
        foreach(var hit in attack.AttackAffects)
            if(!hit.IsPp && hit.Id==attack.OffenseId && hit.Index==attack.OffenseIndex &&
               hit.HpVar is {HitTimes:1,HpV:>0} hp)return hp.HpV;
        return 0;
    }
    internal static int GuardHeal(int uses) => Math.Min(550, 200 + 50 * uses);
    internal static int Reduction(int uses) => Math.Min(20, 5 + 5 * uses);
    internal static int PierceBonus(int negativeLevels, int positiveLevels) =>
        Math.Min(110, 15 * negativeLevels + 25 * positiveLevels);
    internal static int PierceHeal(int statuses, int negativeLevels) =>
        Math.Min(300, 50 * (statuses + negativeLevels));
    internal static int Splash(int damage, bool moon) => Math.Min(200, damage * (moon ? 60 : 40) / 100);
    internal static int ChainHeal(int negativeStats) => 120 + 30 * negativeStats;
    internal static int ChainFixed(int lost) => Math.Min(150, 50 + 40 * lost / 100);
    internal static int BranchSplash(int own, int enemy) => Math.Max(15, 15 * (enemy - own));
    internal static int BranchAttack(int stage) => stage < 3 ? stage + 1 : stage;
    internal static int BranchFixed(int gap) => Math.Clamp(gap, 0, 120);

    internal static bool RandomPriority(SpiritState pet, CombatSkill skill) =>
        skill.Property == 16 && BloodRules.HasAwakenedTalent(pet, 120);
    internal static int Priority(SpiritState pet, CombatSkill skill, bool early, int field) =>
        BindRules.Priority(UnboundPriority(pet,skill,early,field),BindRules.Active(pet));
    internal static string PriorityText(SpiritState pet,CombatSkill skill,int field)
    {
        int first=Priority(pet,skill,true,field), last=Priority(pet,skill,false,field);
        return first==last?first.ToString():$"{Math.Min(first,last)}或{Math.Max(first,last)}";
    }
    internal static int UnboundPriority(SpiritState pet, CombatSkill skill, bool early, int field)
    {
        if (RandomPriority(pet, skill)) return skill.Speed + (early != (field == 7) ? 1 : -1);
        return skill.Speed + AdviceField.MistPriority(skill,field)
            - (skill.Id == 3818 && (Marks(pet) & Blade) != 0 ? 1 : 0);
    }

    internal static string? Describe(BattleState state, SpiritState pet, bool own)
    {
        if (pet.Id != 3366 || pet.Died) return null;
        var enemies = own ? state.RivalSpirits : state.MySpirits;
        var target = own ? state.RivalActive : state.MyActive;
        var bench = enemies.Where(p => p.Hp > 0 && p.Index != target?.Index).OrderBy(p => p.Index).ToArray();
        bool veil = BloodRules.HasAwakenedTalent(pet, 120);
        string text = (own ? "我方" : "对方") + "恶灵总长";
        if (veil)
        {
            int empty = Enumerable.Range(0, 4).Count(i => pet.SkillIds[i] != 0 && pet.KnownPpAt(i) == 0);
            text += $"确认空槽{empty}，结算后两空查剩余驱逐次数";
            if (bench.Length > 0) text += $"，按现血可能拉敌{bench.MinBy(p => p.Hp)!.Index}号";
        }
        if (Array.IndexOf(pet.SkillIds, (ushort)3819) is >= 0 and var slot && pet.KnownPpAt(slot) != 0)
        {
            text += veil ? "，骸灵9或11速" : "，骸灵基础10速";
            if (bench.Length > 0) text += $"，命中波及敌{bench.MaxBy(p => p.Hp)!.Index}号";
        }
        return text;
    }
}
