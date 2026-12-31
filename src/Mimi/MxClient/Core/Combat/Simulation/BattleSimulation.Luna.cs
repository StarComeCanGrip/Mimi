using System;
using System.Linq;
namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void LunaMove(SpiritState p,SpiritState t,bool mine,CombatSkill move,bool miss)
    {
        void DeleteRecent(bool half)
        {
            int last=Fx(t).LastSkill;
            int index=Array.IndexOf(t.SkillIds,(ushort)last);
            if(last==0 || index<0) { log?.Add("最近已用技能未知"); return; }
            int n=half?LunaRules.Delete(catalog.Skill((uint)last)?.PpMax??0):4;
            Change(t,index,-n);
            log?.Add($"定删{last}最多{n}PP");
        }
        void ClearNegative()
        {
            for(int k=0;k<7;k++) p.Stages[k]=Math.Max(0,p.Stages[k]);
        }
        switch(move.Id)
        {
            case 1952:
                bool allowed=AdviceField.CanSummon(Field,13,catalog);
                Summon(13,5);
                p.Stages[5]=Math.Max(-6,p.Stages[5]-1);
                p.Stages[6]=Math.Max(-6,p.Stages[6]-1);
                Heal(p,LunaRules.Heal(p.MaxHp,allowed));
                OtherPp(p,1952,1);
                p.GetOrCreateGuard(1952).SetDuration(4);
                Shield(p,150);
                break;
            case 1954:
            {
                // Only the power segment can miss. Each fixed hit resolves separately.
                var cast=new MoveEffects(this,p,t,move,miss);
                bool boss=State.CombatType==2;
                if(!boss)cast.Fixed(LunaRules.NewMoonOpening(Team(mine).Count(q=>q.Died)));
                cast.Hit();
                int items=LunaRules.Negative(p);
                if(items>0)
                {
                    if(!boss)
                    {
                        int drain=LunaRules.NewMoonDrain(t.MaxHp,items);
                        cast.Fixed(drain);
                        Heal(p,drain);
                    }
                    ClearNegative();
                }
                break;
            }
            case 1955:
                p.GetOrCreateGuard(1955).SetDuration(1);
                if(LunaRules.Finishes(t.Hp,LunaRules.Negative(p)))
                {
                    Damage(t,9999,element:16);
                    p.Stages[0]=Math.Min(6,p.Stages[0]+1);
                }
                else DeleteRecent(false);
                ClearNegative();
                break;
            case 1953:
                p.Buffs.Clear();Fx(p).BoundTurns=Fx(p).Confused=0;Fx(p).Paralyzed=false;
                if(RejectStatus(t,8))
                {
                    for(int k=0;k<7;k++) if(t.Stages[k]>0)
                    {
                        t.Stages[k]=0;
                        p.Stages[k]=Math.Max(-6,p.Stages[k]-1);
                    }
                }
                else Stop(t,8);
                int n=LunaRules.Negative(p);
                if(n>=3)
                {
                    DeleteRecent(true);
                    ClearNegative();
                    p.Stages[0]=Math.Min(6,p.Stages[0]+1);
                }
                else
                {
                    p.Stages[4]=Math.Max(-6,p.Stages[4]-1);
                    OtherPp(t,0,-2);
                    // 按免恐抢强之后、临时降速之前的负面项数结算。
                    Bench(!mine,LunaRules.HalfMoonSplash(n));
                }
                Power(p,t,move,LunaRules.Strength(n)-move.PowerValue);
                ClearNegative();
                break;
            case 1429:
                int attack=LunaRules.BaseAttack(p,Fx(p).Panel.Attack,mine?State.MyGuardianStats:State.RivalGuardianStats);
                int amount=LunaRules.Sacrifice(attack,p.Stages[0],line.Roll);
                // 等额自伤先扣出招时已有的盾，不能预支圆月佑后续刷新的盾。
                Damage(p,p.Hp,element:16,self:true);
                Damage(t,amount,element:16);
                Bench(!mine,LunaRules.Splash(amount));
                break;
        }
        if(Field==13 && catalog.Spirit(p.Id)!.Features.Contains(16))
        {
            if(move.Id==1429 && p.Died && !Fx(p).Reverse && Fx(p).Duel.Reverse==0 && Fx(p).RevealReverse==0)
                p.Hp=(ushort)Math.Min((int)p.MaxHp,80);
            else Heal(p,80);
        }
    }
}
