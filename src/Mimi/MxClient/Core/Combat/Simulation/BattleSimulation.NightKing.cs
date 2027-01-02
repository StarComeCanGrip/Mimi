using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private const int NightKing = 2980;
    private struct NightKingState
    {
        internal int Layers, BoneTargets, StarTargets, HealCut, HealCutPercent, BlindMove, BlindUses;
        internal bool Entered, ActivePower, ReplyHeal, Hurt;
    }

    internal int BloodInheritance(SpiritState p) => Fx(p).NightKing.Layers;

    private static int NightThreshold(int layers,int field) => 10+layers+(field is 5 or 13?5:0);

    private void EnterNightKing(SpiritState p)
    {
        if(p.Id!=NightKing)return;
        ref var night=ref Fx(p).NightKing;
        night.Layers=night.Entered?2:0;
        night.Entered=true;
    }

    private void LeaveNightKing(SpiritState p)
    {
        ref var night=ref Fx(p).NightKing;
        night.Layers-=night.Layers/2;
        night.HealCut=night.BlindMove=night.BlindUses=0;
        night.ReplyHeal=false;
    }

    private bool NightNewTarget(SpiritState p,SpiritState t,int id)
    {
        ref var night=ref Fx(p).NightKing;
        int used=id==2712?night.BoneTargets:night.StarTargets;
        return (used & (1<<t.Index))==0;
    }

    private void NightMarkTarget(SpiritState p,SpiritState t,int id)
    {
        ref var night=ref Fx(p).NightKing;
        if(id==2712)night.BoneTargets|=1<<t.Index;
        else night.StarTargets|=1<<t.Index;
        night.Layers=Math.Min(5,night.Layers+1);
    }

    private HitRule NightAccuracy(SpiritState p,SpiritState t,int id,HitRule rule) => id switch
    {
        2711 => HitRule.Guaranteed,
        2712 => BloodInheritance(p)>=3?HitRule.Guaranteed:HitRule.Normal,
        2713 => BloodInheritance(p)>=5 || NightNewTarget(p,t,id)?HitRule.Guaranteed:HitRule.Normal,
        _ => rule
    };

    private bool NightBlind(SpiritState p,int id)
    {
        ref var night=ref Fx(p).NightKing;
        if(night.BlindUses<=0 || night.BlindMove!=id)return false;
        night.BlindUses--;
        return !SkillBlindImmunityCatalog.ncAHrusO56c((uint)id);
    }

    private int NightPowerBonus(SpiritState p,SpiritState t)
    {
        int bonus=10*Math.Max(0,BloodInheritance(p)-Positive(p));
        if(Positive(t)==0)bonus=bonus*3/2;
        return Field==13?bonus:bonus*6/5;
    }

    private void NightAfterPower(SpiritState p,SpiritState t,int hit,int? powerHp=null)
    {
        ref var fx=ref Fx(p);
        ref var night=ref fx.NightKing;
        if(!night.ActivePower || hit<=0 || p.Died || powerHp==null && fx.LastSkill is (2712 or 2713))return;
        bool execute=100*(powerHp??t.Hp)<t.MaxHp*NightThreshold(night.Layers,Field);
        if(!execute)night.Layers=Math.Min(5,night.Layers+1);
        // 224629 R27 斩杀只回血月56，全技能各回1PP；R28 非斩杀另回传承5点。
        if(!execute && powerHp!=null && !HealingBlocked(p))ApplyHealing(p,night.Layers,false);
        if(execute)
        {
            Damage(t,9999);
            OtherPp(t,0,-1);
            OtherPp(p,0,1);
            night.Layers-=night.Layers/2;
        }
        else if(!t.Died && !t.Buffs.Exists(b=>b.Id==10) && !RejectStatus(t,10))
            t.Buffs.Add(new BuffInfo(10,1,0));
    }

    private void NightMove(bool mine,SpiritState p,SpiritState t,CombatSkill move,int enemy,bool first,bool miss)
    {
        if(miss)return;
        int id=(int)move.Id;
        ref var night=ref Fx(p).NightKing;
        ref var rival=ref Fx(t).NightKing;
        var cast=new MoveEffects(this,p,t,move,false);
        switch(id)
        {
            case 2710:
                cast.Protect(6,negative:true);
                Heal(p,p.MaxHp*60/100);
                CallField(p,5,6);
                break;
            case 2711:
                int opponentPositive=Positive(t);
                bool feared=cast.Control();
                bool reset=Clear(t);
                int deleted=(feared?0:1)+(reset?0:1)+(!feared && !reset?1:0);
                if(deleted>0)cast.Delete(deleted);
                int random=SkillRoll is int roll?(mine?roll:roll/400)%31:Sample(mine,31,id);
                cast.Fixed(75*Math.Min(2,Positive(p)+Empty(p))+75*(opponentPositive+Empty(t))+20+random);
                if(night.Hurt)
                {
                    p.GetOrCreateGuard(move.Id).SetDuration(3);
                    if(enemy>0)
                    {
                        rival.BlindMove=enemy;
                        rival.BlindUses=3;
                    }
                }
                else
                {
                    rival.HealCut=3;
                    rival.HealCutPercent=15+5*night.Layers;
                    night.ReplyHeal=first;
                }
                break;
            case 2712:
                CallField(p,13,4);
                int extra=0;
                if(NightNewTarget(p,t,id))
                {
                    extra=15*Math.Max(0,3-night.Layers);
                    NightMarkTarget(p,t,id);
                }
                int raw=PowerRoll(p,t,move,extra);
                int hit=ApplyPower(p,t,move,raw);
                cast.Fixed(20+15*night.Layers);
                // 223359 R53：凯瑞尔630上限，威力段后135高于19%斩杀线，
                // 固伤80后剩55，随即出现9999。仅漆骨据此调整，不外推呼星。
                int boneThresholdHp=t.Hp;
                if(!t.ImmuneDebuff || Positive(t)==0)
                    Slot(t,Fx(t).LastActive,!t.ImmuneDebuff && Items(t)>0?-3:-2);
                if(p.Hp*10<p.MaxHp*3)Heal(p,(p.MaxHp-p.Hp)*30/100+20*night.Layers);
                // 223359 R60 牦牛限伤150，火王458→642，不能将群疗基数截断到150。
                else cast.HealTeam((YakBlood(t)?raw:hit)*30/100+20*night.Layers);
                NightAfterPower(p,t,hit,boneThresholdHp);
                break;
            case 2713:
                if(p.Stages[0]<2)Up(p,0);
                bool fresh=NightNewTarget(p,t,id);
                if(fresh)
                {
                    NightMarkTarget(p,t,id);
                    cast.Delete();
                }
                int relation=PowerRelation(p,t,move,PowerElement(p,t,move),Field);
                int starHit=cast.Hit();
                int starPowerHp=t.Hp;
                int fixedHit=Math.Min(150,t.Hp*(relation<0?20:15)/100+10*night.Layers);
                cast.Fixed(fixedHit);
                Bench(!mine,fixedHit*80/100);
                if(!p.Died)Shield(p,fixedHit,ShieldMode.Replace);
                cast.Refund();
                if(!t.ImmuneDebuff || Positive(t)==0)cast.Delete();
                NightAfterPower(p,t,starHit,starPowerHp);
                break;
        }
    }

    private void InitializeNightKing()
    {
        var kings=State.MySpirits.Concat(State.RivalSpirits).Where(p=>p.Id==NightKing).ToArray();
        if(kings.Length==0)return;
        foreach(var p in State.MySpirits.Concat(State.RivalSpirits))Fx(p).NightKing=default;
        var history=new Stack<SimEvent>();
        for(var e=State.SimHistory;e!=null;e=e.Previous)
            if(e.Move!=0 && !e.Follow)history.Push(e);
        while(history.TryPop(out var e))
        {
            var p=BattleState.Find(Team(e.Mine),e.Actor);
            var t=BattleState.Find(Team(!e.Mine),e.Target);
            if(p==null)continue;
            if(p.Id==NightKing && !Fx(p).NightKing.Entered)EnterNightKing(p);
            if(t?.Id==NightKing && !Fx(t).NightKing.Entered)EnterNightKing(t);
            if(e.Move<0)
            {
                LeaveNightKing(p);
                if(BattleState.Find(Team(e.Mine),-e.Move) is {} entrant)EnterNightKing(entrant);
                continue;
            }
            NightBlind(p,e.Move);
            if(t==null || e.Missed)continue;
            if(p.Id!=NightKing)continue;
            ref var night=ref Fx(p).NightKing;
            ref var rival=ref Fx(t).NightKing;
            if(e.Move==2711)
            {
                var reply=e.EarlierOpponentCast();
                if(reply!=null && (reply.TargetLoss>0 || reply.TargetDamageHits>0))
                {
                    rival.BlindMove=reply.Move;
                    rival.BlindUses=3;
                }
                else
                {
                    rival.HealCut=(int)Math.Max(0L,e.Round+2L-State.Round);
                    rival.HealCutPercent=15+5*night.Layers;
                }
            }
            if(catalog.Skill((uint)e.Move)?.DamageType is not (1 or 2))continue;
            if(e.Move is 2712 or 2713 && NightNewTarget(p,t,e.Move))NightMarkTarget(p,t,e.Move);
            // 224629 R28 两段都由盾承受，仍叠至5层，R29 漆骨固伤为95。
            if(e.DirectHit<=0 && e.TargetLoss<=0 && !(e.TargetDamageHits>0 && e.Move is 2712 or 2713))continue;
            if(e.NightPowerHpLeft is int hp)
            {
                int field=e.Move==2712 && AdviceField.CanSummon(e.FieldBefore,13,catalog)?13:e.FieldBefore;
                night.Layers=100*hp<t.MaxHp*NightThreshold(night.Layers,field)?night.Layers-night.Layers/2:Math.Min(5,night.Layers+1);
            }
            else night.Layers=e.DefeatedTarget?night.Layers-night.Layers/2:Math.Min(5,night.Layers+1);
        }
        foreach(var p in kings)
        {
            ref var night=ref Fx(p).NightKing;
            if(!night.Entered && (p==Mine || p==Rival))EnterNightKing(p);
            var mark=p.TalentDisplayMarks.GetValueOrDefault("night_king/self");
            if(mark?.Summary is string summary && summary.Length>5 && summary[5]=='/' && summary[4] is >= '0' and <= '5')
                night.Layers=summary[4]-'0';
        }
    }
}
