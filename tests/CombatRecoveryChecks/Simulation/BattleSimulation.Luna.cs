using MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void LunaMove(SpiritState p,SpiritState t,bool mine,CombatSkill move,bool first)
    {
        void DeleteRecent(bool half)
        {
            int last=Fx(t).LastSkill;
            int index=Array.IndexOf(t.SkillIds,(ushort)last);
            if(last==0 || index<0) { log.Add("最近已用技能未知"); return; }
            int n=half?LunaRules.Delete(catalog.Skill((uint)last)!.PpMax):4;
            Change(t,index,-n);
            log.Add($"定删{last}最多{n}PP");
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
                p.Shield=Math.Max(p.Shield,150);
                break;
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
                p.Buffs.Clear();Fx(p).Confused=0;Fx(p).Paralyzed=false;
                if(AdviceControl.Immune(t,8,Field))
                {
                    for(int k=0;k<7;k++) if(t.Stages[k]>0)
                    {
                        t.Stages[k]=0;
                        p.Stages[k]=Math.Max(-6,p.Stages[k]-1);
                    }
                }
                else if(first) Fx(t).Fear=true;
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
                }
                Power(p,t,move,LunaRules.Strength(n)-move.PowerValue);
                ClearNegative();
                break;
            case 1429:
                int amount=LunaRules.Sacrifice(Stat(p,0),p.Stages[0],line.Roll);
                Damage(p,p.Hp,element:16);
                Damage(t,amount,element:16);
                Bench(!mine,LunaRules.Splash(amount));
                break;
        }
        if(Field==13 && catalog.Spirit(p.Id)!.Features.Contains(16))
        {
            if(move.Id==1429 && p.Died && !Fx(p).Reverse && Fx(p).Duel.Reverse==0)
                p.Hp=(ushort)Math.Min((int)p.MaxHp,80);
            else Heal(p,80);
        }
        Fx(p).Duel.Reverse=0;
    }
}
