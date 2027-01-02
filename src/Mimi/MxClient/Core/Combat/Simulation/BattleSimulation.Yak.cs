using System;
using System.Linq;
using System.Text.RegularExpressions;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private const int YakSpecies=3238, YakTalent=94;
    private const int YakGather=3438, YakChase=3439, YakWing=3440, YakHorn=3441;
    private const int YakLimit=150;

    private struct YakState
    {
        internal int Rage, Shadows, LastMove;
    }

    private static bool YakBlood(SpiritState pet)=>pet.Id==YakSpecies && Talent(pet,YakTalent);
    private static bool YakGuarded(SpiritState pet)=>Has(pet,YakGather);

    private void GainYakRage(SpiritState pet,int gain)
    {
        ref var yak=ref Fx(pet).Yak;
        yak.Rage=Math.Min(pet.MaxHp,yak.Rage+gain);
    }

    private int YakPowerCap(SpiritState pet,int damage)
    {
        if(!YakBlood(pet))return damage;
        // 223359 R63 带20盾仍实扣150精力。怒火取原始超额，限伤只约束穿盾后的扣血。
        int capped=BattleDamageCalculator.CapAfterShield(damage,pet.Shield,YakLimit);
        GainYakRage(pet,Math.Max(0,damage-YakLimit));
        return capped;
    }

    private static void YakPower(SpiritState p,SpiritState t,int element,ref int defense,ref double rate)
    {
        if(YakGuarded(p))rate*=1.3;
        if(!YakGuarded(t))return;
        defense=Math.Max(1,defense*7/10);
        if(element is 2 or 19)rate*=1.3;
    }

    private void YakMove(SpiritState p,SpiritState t,CombatSkill move,bool first,bool missed)
    {
        if(missed)return;
        var cast=new MoveEffects(this,p,t,move,false);
        ref var yak=ref Fx(p).Yak;
        switch(move.Id)
        {
            case YakGather:
                cast.Protect(6);
                Heal(p,200+yak.Rage/10);
                CallField(p,1,6);
                return;
            case YakChase:
                GrantImmunity(p,move.Id,1);
                for(int i=0;i<7;i++)if(p.Stages[i]<0 && p.StageLockTurns==0)p.Stages[i]=-p.Stages[i];
                cast.Delete();
                cast.Refund();
                if(!first && YakBlood(p))GainYakRage(p,p.MaxHp/5);
                if(YakBlood(p) && !Fx(p).Duel.Repeat && !Fx(p).Ladder.Visit.Follow)BeginYak(p);
                if(yak.Shadows>=1)
                {
                    if(p.StageLockTurns==0)Up(p,0);
                    cast.Fixed(40+20*yak.Shadows);
                }
                if(yak.Shadows>=2 && !CallField(p,1,3))
                {
                    cast.Delete();
                    if(p.StageLockTurns==0){Up(p,1);Up(p,4);}
                }
                if(!t.Died)cast.Hit();
                return;
            case YakWing:
                Slot(t,Fx(t).LastActive,-3);
                int drop=(Positive(t)+1)/2;
                if(Clear(t,YakBlood(p) && yak.Rage==p.MaxHp))
                {
                    if(p.StageLockTurns==0){Up(p,1,-drop);Up(p,3,-drop);}
                }
                // 223359 R61 火王限伤只掉160，但焚云仍追加120，按限伤前的威力段计算。
                int raw=PowerRoll(p,t,move);
                ApplyPower(p,t,move,raw);
                if(first)
                {
                    int extra=YakWingGain(p.Hp,raw);
                    if(YakBlood(p))GainYakRage(p,extra);
                    cast.Fixed(extra);
                }
                return;
            case YakHorn:
                if(!Fx(p).EnemyHit)CallField(p,1,3);
                cast.Control();
                if(p.Hp<t.Hp && p.StageLockTurns==0)Up(p,0);
                int bonus=Math.Min(100,yak.Rage/5);
                int cleansed=Bad(p);
                if(cleansed>0)
                {
                    Cleanse(p);
                    if(YakBlood(p))GainYakRage(p,30*cleansed);
                    OtherPp(p,0,1);
                }
                if(YakBlood(p) && !Fx(p).Duel.Repeat && !Fx(p).Ladder.Visit.Follow)BeginYak(p);
                cast.Hit(bonus);
                for(int i=0;i<7;i++)if(i is not (0 or 2) && p.Stages[i]>0 && p.StageLockTurns==0)
                {
                    p.Stages[i]=0;
                    SoulStageDrop(p);
                    if(t.StageLockTurns==0)Up(t,i,-1);
                }
                return;
        }
    }

    private static int YakWingGain(int hp,int hit)=>Math.Min(120,(hp+2*hit)/10);

    // 223359 R60 连续烜角：物攻从+1到+3，威力415后固伤78，回血53。
    // 按录像及怒火观察器，满怒先判首焰，再扣120至534，固伤受魔王35%减伤。
    private static int AdvanceYak(ref YakState yak,int move,int maxHp,bool power,int wingGain=0)
    {
        bool repeat=power && yak.LastMove==move;
        yak.LastMove=move;
        if(!power)return 0;
        if(yak.Rage-wingGain>=maxHp && ++yak.Shadows>=4)
        {
            yak.Rage=yak.Shadows=0;
            return maxHp;
        }
        if(!repeat)return 0;
        int before=yak.Rage;
        yak.Rage=YakRageHpReduction.NXyHFJC0jT7(before,before).Item1;
        return before-yak.Rage;
    }

    private void BeginYak(SpiritState p)
    {
        ref var yak=ref Fx(p).Yak;
        if(yak.Rage<p.MaxHp)return;
        if(yak.Shadows==0)
        {
            if(p.StageLockTurns==0){Up(p,0);Up(p,4);}
        }
        else Shield(p,50*yak.Shadows,ShieldMode.Replace);
    }

    private void FinishYak(SpiritState p,SpiritState t,CombatSkill move,int openingRage)
    {
        if(!YakBlood(p) || p.Died)return;
        ref var yak=ref Fx(p).Yak;
        int wingGain=move.Id==YakWing?Math.Max(0,yak.Rage-openingRage):0;
        int previous=yak.Shadows;
        int spent=AdvanceYak(ref yak,(int)move.Id,p.MaxHp,move.DamageType is 1 or 2,wingGain);
        if(spent>0)Damage(t,spent);
        if(previous>=3 && yak.Shadows==0)
        {
            Damage(p,spent,self:true);
            foreach(var reserve in Team(t==Mine))if(reserve!=t)SplashOne(reserve,200,t);
        }
        if(move.DamageType is 1 or 2)Heal(p,yak.Rage/10);
    }

    private static readonly Regex YakMarks=new(@"怒火值\s*(\d+)(?:\s*[～–~-]\s*(\d+))?\s*/\s*\d+(?:\s*·\s*焰影\s*(\d+)(?:\s*[～–~-]\s*(\d+))?\s*/\s*4)?");

    private void RestoreYakMarks(SpiritState pet,string? label)
    {
        if(!YakBlood(pet) || string.IsNullOrEmpty(label))return;
        var match=YakMarks.Match(label);
        if(!match.Success || !int.TryParse(match.Groups[1].Value,out int rage))return;
        ref var yak=ref Fx(pet).Yak;
        int highRage=int.TryParse(match.Groups[2].Value,out int upperRage)?Math.Max(rage,upperRage):rage;
        // 区间只约束已有估计。读不到限伤前的威力段时，保留可证实的下界。
        yak.Rage=Math.Clamp(Math.Clamp(yak.Rage,rage,highRage),0,pet.MaxHp);
        if(!int.TryParse(match.Groups[3].Value,out int shadows))return;
        int highShadows=int.TryParse(match.Groups[4].Value,out int upperShadows)?Math.Max(shadows,upperShadows):shadows;
        yak.Shadows=Math.Clamp(Math.Clamp(yak.Shadows,shadows,highShadows),0,4);
    }

    private void RestoreYakCast(SpiritState p,SimEvent e,bool first,bool power)
    {
        if(!YakBlood(p))return;
        RestoreYakMarks(p,e.YakBefore);
        if(!e.Missed && e.Move==YakChase && !first)GainYakRage(p,p.MaxHp/5);
        ref var yak=ref Fx(p).Yak;
        int prior=yak.Rage;
        GainYakRage(p,e.YakRageGain);
        int wingGain=e.Move==YakWing?yak.Rage-prior:0;
        AdvanceYak(ref yak,e.Move,p.MaxHp,power,wingGain);
    }

    private static int RecordedYakGain(ExperienceStep step,ExperienceAction action,bool mine,bool first)
    {
        if(action.Miss || action.Skill is not (YakWing or YakHorn))return 0;
        var pet=(mine?step.Before.Mine:step.Before.Rival).FirstOrDefault(q=>q.Index==action.Index);
        if(pet is not {Species:YakSpecies,TalentId:YakTalent,TalentLevel:>0})return 0;
        if(action.Skill==YakWing)
        {
            if(!first)return 0;
            // 限伤前伤害未知时，已结算的第二段提供怒火增长的下界。
            int extra=action.TargetHpChanges?.Where(h=>h.HpV<=0 && h.HitTimes>0).Skip(1)
                .FirstOrDefault()?.HpV??0;
            return Math.Max(Math.Clamp(-extra,0,120),action.DirectHit>0?YakWingGain(pet.Hp,action.DirectHit):0);
        }
        if(!first)return 0;
        return 30*(pet.Stages.Split(',').Count(value=>value.StartsWith('-'))+
            (string.IsNullOrEmpty(pet.BuffIds)?0:pet.BuffIds.Split(',').Distinct().Count()));
    }
}
