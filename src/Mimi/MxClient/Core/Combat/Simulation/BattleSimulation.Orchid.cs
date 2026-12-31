using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void MarkOrchid(SpiritState target,bool targetMine)
    {
        SpiritState? best=null;
        foreach(var q in Team(targetMine))
            if(q!=target && !q.Died && (best==null || q.Hp>best.Hp || q.Hp==best.Hp && q.Index<best.Index))best=q;
        if(best!=null)Fx(best).Ladder.Orchid+=Element(target,9) || Element(target,18)?2:1;
    }

    private void OrchidMove(SpiritState p,SpiritState t,CombatSkill m,bool first,bool miss,bool follow)
    {
        var cast=new MoveEffects(this,p,t,m,miss);
        ref var v=ref Fx(p).Ladder.Visit;
        switch(m.Id)
        {
            case 1737:
                if(first)v.Hide=true;
                else {cast.Refund();v.Forest=5;}
                break;
            case 3001:
                if(!follow)
                {
                    CallField(p,8,5);
                    MarkOrchid(t,p!=Mine);
                    cast.Repeat(4);
                }
                v.OrchidGuard=true;
                foreach(var q in Team(p==Mine))if(!q.Died)Heal(q,t.MaxHp/5);
                int negative=Negative(p);
                if(negative>0)
                {
                    cast.Fixed(15*(negative+p.Stages.Count(x=>x<0)));
                    CleanNegative(p);
                }
                break;
            case 3002:
                if(miss){if(!first)Heal(p,p.MaxHp);break;}
                if(Field is not (0 or 8 or 21 or 100))SetField(0,0);
                if(Element(t,8) || RejectStatus(t,5))
                {
                    if(p.Stages[2]<3 && p.StageLockTurns==0)Up(p,2);
                }
                else if(!t.Buffs.Exists(x=>x.Id==5))t.Buffs.Add(new BuffInfo(5,1,0));
                int allies=Team(p==Mine).Count(q=>q!=p && !q.Died);
                int hit=cast.Hit(first?0:10*allies);
                if(first)cast.Fixed(15*allies+25*Team(p!=Mine).Count(q=>Fx(q).Ladder.Orchid>0));
                else Bench(p!=Mine,hit*3/10);
                break;
        }
    }
}
