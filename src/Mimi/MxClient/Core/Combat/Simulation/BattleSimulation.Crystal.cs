using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private int CrystalReserve(SpiritState p)
    {
        int count=0;
        foreach(var ally in Team(p==Mine))
            if(ally!=p)count+=catalog.Spirit(ally.Id)?.Features.Count(k=>k is 4 or 17)??0;
        return count;
    }

    private void CrystalEnter(SpiritState p,bool initial)
    {
        // An explicit snapshot already includes the remaining entry shield, even when it is zero.
        if(p.Id!=3300 || initial && (State.Round>0 || p.CrystalExcited.HasValue))return;
        p.CrystalExcited=p.CrystalExcited==true || CrystalReserve(p)>0;
        if(p.CrystalExcited!=true && Talent(p,105))Shield(p,300);
    }

    private void CrystalCastEnd(SpiritState p,SpiritState t,CombatSkill m,int enemy)
    {
        ref var a=ref Fx(p);
        // 两条续段独立。电磁风暴作用于自身，不算消耗电子的攻击。
        if(m.Id!=3651 && a.MatrixLeft>0)
        {
            a.MatrixLeft--;
            if(!t.Died && !p.Died)
            {
                Damage(t,Math.Min(100,p.Shield/2),element:13);
                if(Positive(t)>0)
                {
                    Slot(t,enemy,-2);
                    Slot(p,(int)m.Id,1);
                }
            }
        }
        if(p.CrystalExcited!=true || !Talent(p,105) || m.Property is not (4 or 17) ||
            m.DamageType is not (1 or 2) || ++a.CrystalHits<2)return;
        a.CrystalHits=0;
        p.CrystalExcited=false;
        Up(p,1);
        Up(p,3);
        OtherPp(t,0,-1);
        OtherPp(p,0,1);
    }
}
