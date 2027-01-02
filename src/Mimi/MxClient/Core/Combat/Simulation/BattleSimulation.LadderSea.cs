using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool Sea(SpiritState p)=>Talent(p,46)||Talent(p,48);
    private void SeaRage(SpiritState p,int gain)
    {
        ref var a=ref Fx(p).Ladder;
        a.Rage=Math.Min(Talent(p,48)?300:200,a.Rage+gain);
    }
    private void SeaMomentum(SpiritState p)
    {
        ref var a=ref Fx(p).Ladder;
        a.Momentum=Math.Min(5,a.Momentum+1);
    }
    private void SeaEnd(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p).Ladder;
        if(a.Visit.WinningCast)
        {
            if(a.Visit.PowerCast)SeaMomentum(p);
            else if(Talent(p,48))
            {
                int overflow=0;
                foreach(var q in Team(p==Mine))if(q!=p && !q.Died)
                {
                    int amount=60+15*a.Momentum;
                    overflow+=Math.Max(0,q.Hp+amount-q.MaxHp);Heal(q,amount);
                }
                Bench(p!=Mine,Math.Min(300,overflow/Math.Max(1,Team(p!=Mine).Count(q=>q!=t && !q.Died))));
                a.Momentum=Math.Max(1,a.Momentum-1);
            }
            else a.Momentum=Math.Max(1,a.Momentum-2);
        }
        if(Talent(p,46) && 2*t.Hp<=t.MaxHp)SeaMomentum(p);
        Heal(p,a.Momentum);
    }
    private void SeaTransfer(SpiritState holder,SpiritState next)
    {
        byte status=Fx(holder).Ladder.StoredStatus;
        if(status==0)return;
        Fx(holder).Ladder.StoredStatus=0;
        if(status==13){Bind(next);return;}
        bool deepSleep=Fx(holder).Ladder.StoredDeepSleep;
        if(RejectStatus(next,status,deepSleep))return;
        if(HardControl.IsHard(status))Stop(next,status,deepSleep);
        else if(status==2)Fx(next).Paralyzed=true;
        else if(status is 7 or 11)Fx(next).Confused=1;
        else if(!next.Buffs.Exists(b=>b.Id==status))next.Buffs.Add(new BuffInfo(status,1,0));
    }
    private bool SeaMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id,n,bonus=0,max=p.MaxHp;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var a=ref Fx(p).Ladder;
        ref var v=ref a.Visit;
        ref var b=ref Fx(t).Ladder.Visit;
        var team=Team(p==Mine);
        switch(id)
        {
            case 3016:
                bool freeze=c.Control(4),dry=Field is not (2 or 19);
                if(!freeze || dry)CallField(p,2,3);
                v.CatchStatus=!freeze && dry && first && a.StoredStatus==0;
                if(v.ScreenPower>0)
                {
                    var range=BattleDamageCalculator.Power(p.Level,v.ScreenPower,Stat(p,2),Stat(t,3),p.Stages[2],t.Stages[3],BattleMatchup.DamageMultiplier(v.ScreenRelation));
                    if(!miss && range is {} r)c.Fixed(BattleDamageCalculator.ResolvePower(r,DamageRoll(p),false,100));
                    v.ScreenPower=0;
                }
                v.Screen=true;v.ScreenNow=first;c.Hit();break;
            case 3044:
                v.SeaPp=0;
                c.Protect(6);Heal(p,max*3/5);Summon(19,6);
                if(t.Buffs.RemoveAll(x=>x.Id==1)>0){Fx(t).ControlLeft=0;Fx(t).DeepSleep=false;OtherPp(p,0,2);}
                break;
            case 3046:
                bonus=t.Shield*3/10;
                if(p.Hp<=t.Hp){n=60+a.Rage/5;c.Fixed(n);Heal(p,n);}else c.Refund();
                c.Delete(Fx(p).Hurt && !v.BonusDrain?2:1);
                c.Hit(bonus);
                if(2*p.Hp<max)foreach(var x in p.SkillIds)if(!Ready(p,x))Slot(p,x,1);
                break;
            case 3047:
                if(miss)break;
                bonus=a.Rage/4;
                bool field=CallField(p,19,3);
                if(!field){Fx(t).Extra=4;t.ExtraPp=true;}
                int prior=PpOf(p,3045)+PpOf(p,3016);
                Slot(p,3045,field?1:2);Slot(p,3016,field?1:2);
                bool extra=PpOf(p,3045)+PpOf(p,3016)-prior>=2;
                if(extra && Sea(p))SeaRage(p,50);
                Slot(t,Fx(t).LastActive,extra?-4:-3);c.Hit(bonus);break;
            case 1743:
                c.Protect(4,true);Shield(p,max,ShieldMode.Replace);Clear(t);v.Wall=4;
                p.ImmuneExpel=true;
                break;
            case 3634:
                if(first)v.MistCut=60+30*Math.Abs(p.Stages[4]);
                c.Protect(6,true);if(p.StageLockTurns==0)p.Stages[4]=-2;
                Heal(p,max/2);MistShield(p);break;
            case 3633:
                if(follow){c.Hit(v.Wave-m.PowerValue);break;}
                bool shield=p.Shield>0,reset=false;
                c.Delete(shield?1:2);
                if(t.StageLockTurns==0)
                {
                    for(int i=0;i<7;i++)if(t.Stages[i]!=0 && (!shield || i is 1 or 3 || t.Stages[i]<0))
                    {t.Stages[i]=0;reset=true;}
                    if(reset)Up(t,3,-1);
                }
                if(!shield)CallField(p,2,4);else if(Field!=2 && Field!=21)SetField(0,0);
                int waveRoll=miss?0:PowerRoll(p,t,m,Fx(p).Previous==id?40:0);
                ApplyPower(p,t,m,waveRoll);
                if(shield)
                {
                    // R53 对手逐段减伤不能同时减去施法者自身的盾损。
                    n=Math.Min(200,waveRoll*35/100);c.Fixed(n);Damage(p,n,self:true);
                    if(n>0 && p.Shield>0){c.Repeat(1);v.Wave=Math.Min(150,n);}
                }
                break;
            case 3631:
                if(miss)break;
                if(t.Hp<=100+50*Best(p)){c.Fixed(9999);break;}
                c.Control(4);b.Blocked=enemy;b.Uses=2;v.ShareHeal=2;
                bool cleaned=false;
                foreach(var q in team)if(!q.Died)
                {
                    Heal(q,max/4);cleaned|=Bad(q)>0;Cleanse(q);
                }
                Shield(p,100,ShieldMode.Stack,300);
                if(cleaned)c.Refund();else {Up(p,6,-1);Up(t,6,-1);}
                break;
            default:return false;
        }
        return true;
    }
    private static void MistShield(SpiritState p)=>Shield(p,p.Hp<100+50*Math.Max(0,p.Stages[4])?300:100,ShieldMode.Stack,300);
}
