using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // 旧录像选招前会预扣标记计时，最后一次额耗仍在时，文字可能已经消失。
    // 只在额耗仍有证据时，从本次在场的极矩恢复。不能用普通额耗单独推断电子。
    private void RestoreCrystalWindow(SpiritState p,bool mine)
    {
        if(!p.ExtraPp || p.Died)return;
        ref var f=ref Fx(p);
        uint? switched=null;
        for(var e=State.SimHistory;e!=null;e=e.Previous)
        {
            if(e.Follow)continue;
            if(e.Move<0)
            {
                if(e.Mine==mine)break;
                switched=e.Round;
                continue;
            }
            if(e.Mine==mine || e.Missed || e.Target!=p.Index)continue;
            if(e.Move==3652)break;
            if(e.Move!=3651 || BattleState.Find(Team(!mine),e.Actor)?.Id!=3300)continue;
            bool persistent=switched.HasValue && switched.Value<=e.Round+3;
            if(!persistent && State.Round>=e.Round+3)break;
            f.PersistentElectron=persistent;
            f.Electron=persistent?1:(int)(e.Round+3-State.Round);
            f.Extra=0;
            break;
        }
    }

    private void FinishElectron(SpiritState p)
    {
        ref var f=ref Fx(p);
        if(f.Electron<=0)return;
        const string key="timed-target/crystal_electron";
        if(!f.PersistentElectron && f.ElectronStart!=State.Round+1 && --f.Electron==0)
        {
            p.TalentDisplayMarks.Remove(key);
            p.ExtraPp=f.Extra>0 || f.ExtraFloor>0 || f.JanNormal.ExtraCost ||
                f.Ladder.Visit.PhotoCost || f.Ladder.Visit.DreamCost>0;
        }
        else p.TalentDisplayMarks[key]=new("crystal_electron","电子","1",false,
            f.PersistentElectron?"电子1层·换下失效":$"电子1层·剩{f.Electron}回合");
    }

    private int CrystalReserve(SpiritState p)
    {
        int count=0;
        foreach(var ally in Team(p==Mine))
            if(ally!=p)count+=catalog.Spirit(ally.Id)?.Features.Count(k=>k is 4 or 17)??0;
        return count;
    }

    private void CrystalEnter(SpiritState p,bool initial,bool replacingFainted=false)
    {
        if(p.Id!=3300)return;
        // A forced replacement frame can precede the entry passive. Only a
        // just-recorded replacement of a fainted pet can still owe that shield.
        if(initial && (State.Round>0 || p.CrystalExcited.HasValue))
        {
            if(p.Shield!=0 || p.CrystalExcited!=false)return;
            var change=State.SimHistory;
            while(change!=null && change.Round>State.Round && change.Move<0 && change.Mine!=(p==Mine))
                change=change.Previous;
            if(change==null || change.Round!=State.Round+1 || change.Mine!=(p==Mine) ||
               change.Move!=-p.Index || BattleState.Find(Team(change.Mine),change.Actor)?.Died!=true)return;
        }
        p.CrystalExcited=p.CrystalExcited==true || CrystalReserve(p)>0;
        if(p.CrystalExcited!=true && Talent(p,105))
        {
            if(replacingFainted)Fx(p).PendingCrystalShield=true;
            else Shield(p,300);
        }
    }

    private void CrystalCastEnd(SpiritState p,SpiritState t,CombatSkill m,int enemy)
    {
        ref var a=ref Fx(p);
        // This is an action tick, including the cast itself. A slower attack
        // can damage or break the new shield in the same turn.
        if(!p.Died && Has(p,3650) && CrystalReserve(p)==0)Shield(p,150,ShieldMode.Stack,400);
        // 两条续段独立。电磁风暴作用于自身，不算消耗电子的攻击。
        if(m.Id!=3651 && a.MatrixLeft>0)
        {
            a.MatrixLeft--;
            if(!t.Died && !p.Died)
            {
                ConsumeBlade(p,3651);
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
