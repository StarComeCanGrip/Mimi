using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private int Mind(SpiritState p)=>Carries(p,2682)?PpOf(p,2682):4;
    private void MirrorGain(SpiritState p,int n)=>Fx(p).Ladder.MirrorPool=Math.Min(p.MaxHp,Fx(p).Ladder.MirrorPool+Math.Max(0,n));
    private void DrainFifth(SpiritState t,int id)
    {
        if(id>0)Slot(t,id,-Math.Min(4,(catalog.Skill((uint)id)!.PpMax+4)/5));
    }
    private bool SunMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var a=ref Fx(p).Ladder;
        ref var v=ref a.Visit;
        ref var b=ref Fx(t).Ladder.Visit;
        int n,hit,bonus=0,max=p.MaxHp,previous=Fx(p).Previous,last=Fx(t).LastActive;
        bool mine=p==Mine;
        var team=Team(mine);var foes=Team(!mine);
        bool env=BloodRules.IsEnvironment(Field,catalog);
        bool clear=Field is 0 or 100 or 21;
        bool dawn=Ready(p,2331);
        switch(id)
        {
            case 2564:
                n=max/2+50*(StageTotal(p)+StageTotal(t));
                if(p.Hp*5<max)MirrorGain(p,n);
                c.Protect(6,true,20);Heal(p,n);Fx(p).WindDodge=first;break;
            case 2565:
                if(!c.Control()){if(previous==id)c.Refund();else v.Refund=true;}
                CallField(p,1,5);v.Penetrate=5;
                if(StageTotal(p)==Math.Abs(p.Stages[2]))
                {Up(p,1);Up(p,3);Heal(p,(Health(mine)-p.Hp)/20);}
                else if(Negative(p)>0)
                {
                    n=StageTotal(p);Array.Clear(p.Stages);
                    c.Fixed(Math.Min(400,Math.Max(80*n,(max-p.Hp)*(3+n)/10)));
                    v.Cap=2;v.Ceiling=max*Math.Max(15,40-10*n)/100;
                }
                if(previous==id && v.PriorSpecies==t.Id && team.Find(q=>q.Id==t.Id && !q.Died) is {} same)
                {
                    foreach(ref var f in effects.AsSpan())f.Ladder.Link=0;
                    Fx(same).Ladder.Link=t.SimulationSlot+1;Fx(t).Ladder.Link=same.SimulationSlot+1;
                    Heal(p,10);if(!a.Linked){a.Linked=true;OtherPp(p,0,1);}
                }
                v.PriorSpecies=t.Id;break;
            case 2566:
                if(p.Stages[2]<3)Up(p,2);
                bool effective=false;
                if(!miss)
                {
                    int raw=PowerRoll(p,t,m);
                    bool strong=PowerRelation(p,t,m,PowerElement(p,t,m),Field)>0;
                    hit=ApplyPower(p,t,m,raw);
                    effective=strong && hit>0;
                    c.Fixed(Math.Min(120,(t.MaxHp-t.Hp)/5));
                    Heal(p,raw*(!clear && p.Hp*10<max*3?5:3)/10);
                }
                int prior=Fx(t).Previous;
                if(enemy>0 && enemy==prior)c.Delete(2);
                else if(!effective || Carries(p,2565) && Carries(p,2567))
                {DrainFifth(t,enemy);DrainFifth(t,prior);}
                break;
            case 2567:
                Clear(t);
                hit=c.Hit(5*(team.Count(q=>q.Died)+foes.Count(q=>q.Died)));
                c.Fixed(Math.Min(150,(max-p.Hp)/5));Bench(!mine,Math.Min(150,hit/5));Heal(p,hit*3/10);
                if(t.SkillIds.Sum(x=>(int)(catalog.Skill(x)?.PpMax??0))>35)
                {foreach(int x in t.SkillIds)DrainFifth(t,x);}
                else c.Delete(Carries(p,2565)?2:1);
                if(!clear){v.Half=first;v.NoCrit=2;}
                break;
            case 2682:
                n=Mind(p);c.Protect(6);CallField(p,23,6);
                Heal(p,max*Math.Max(1,8-2*n)/10+(n>=3?(max-p.Hp)/4:0));
                if(n<=2)c.Refund();
                if(n<=1 && LowestMove(p,true) is >0 and var low){Slot(p,low,1);Heal(p,catalog.Skill((uint)low)!.Speed);}
                Change(p,Array.IndexOf(p.SkillIds,(ushort)2682),v.Streak>=3?-255:255);break;
            case 2683:
                if(!follow)
                {
                    v.Wave=1;c.Repeat(env?1:2);
                    bonus=Math.Max(0,40-10*(Mind(p)+Math.Max(0,p.Stages[0])+Math.Max(0,p.Stages[2])));
                    if((a.Visited & 1<<t.Index)==0)
                    {Heal(p,max*3/10);GrantImmunity(p,m.Id,2);a.Visited|=1<<t.Index;}
                    else Curse(t);
                }
                else CallField(p,++v.Wave==2?23:1,5);
                if(t.StageLockTurns==0 && !t.ImmuneDebuff)
                    for(int i=0;i<7;i++)if(v.Wave==3?t.Stages[i]<0:t.Stages[i]>0 && (i is 0 or 2)==(v.Wave==1))t.Stages[i]=0;
                hit=c.Hit(bonus);
                foreach(var q in foes)if(q!=t && q.Hp*5>3*q.MaxHp)SplashOne(q,Math.Min(50,hit),t);
                v.LateImmune=first;break;
            case 2684:
                CallField(p,1,6);
                if((previous==0 || Attack(previous)) && !c.Control())
                {
                    if(Mind(p)==0)OtherPp(p,0,1);
                    else if(p.SkillIds.Any(x=>x!=id && PpOf(p,x)==0))c.Refund();
                    else foreach(int x in p.SkillIds)if(x!=id && Refundable(x)){Slot(p,x,2);break;}
                }
                if(previous>0 && enemy>0 && Attack(previous)==Attack(enemy))
                {
                    n=PpOf(t,enemy);Slot(t,enemy,-6);n=35*(n-PpOf(t,enemy));c.Fixed(n);Heal(p,n);
                }
                else b.Quarter=3;
                if(Attack(enemy)){b.Suppress=enemy;b.SuppressLeft=3;b.SuppressBy=Math.Clamp(40+10*p.Stages.Min()-10*Mind(p),0,40);}
                else if(enemy>0)b.BlindChanges=3;
                break;
            case 2685:
                if(miss)break;
                n=Stat(p,0)>Stat(p,2)?1:0;
                int strength=p.Buffs.Select(x=>x.Id).Distinct().Count();
                if(p.StageLockTurns==0)for(int i=0;i<7;i++)strength+=Math.Abs(p.Stages[i])*(i is 0 or 2?1:2);
                ClearAbnormal(p);Clear(p,true,true);
                if(strength>0)n++;
                strength=Math.Clamp(Math.Max(strength,Positive(t)),1,3);
                int defenseBefore=t.Stages[1];
                if(t.StageLockTurns==0 && !t.ImmuneDebuff && defenseBefore>-6)Up(t,1,-strength);
                if(t.Stages[1]==defenseBefore && !Fx(t).Ladder.Locked)
                {
                    CallField(p,23,3);n++;
                    if(strength==1)bonus=10;else Fx(p).Critical=true;
                }
                c.Delete(Math.Min(2,n));hit=c.Hit(bonus);
                if(Mind(p)==0)Heal(p,Math.Min(180,hit*35/100));break;
            case 3639:
                if(miss)break;
                n=Math.Min(150,Math.Max(foes.Where(q=>!q.Died && q!=t).Sum(q=>q.MaxHp-q.Hp)/10,t.Hp/4));
                c.Fixed(n);Heal(p,n);if(Field==24)c.Fixed(n);
                if(env)SetField(21,3);else if(clear)v.Reflect=first;
                if(enemy>0 && PpOf(t,enemy)*2<=catalog.Skill((uint)enemy)?.PpMax){Slot(t,enemy,-2);c.Refund();}
                v.Milk=true;break;
            case 2331:
                v.Safe=true;Heal(p,max);
                Slot(p,previous>0?previous:p.SkillIds.FirstOrDefault(x=>Refundable(x)),10);
                a.Immune=-1;break;
            case 2332:
                if(miss)break;
                if(!follow)
                {
                    c.Repeat(2);if(clear)Fx(t).Extra=3;Blackout(t,enemy);
                    if(foes.Where(q=>q!=t && !q.Died && Fx(q).Ladder.Scorch).MaxBy(q=>q.Hp) is {} top)
                    {n=Math.Max(80,top.MaxHp/5);SplashOne(top,n,t);Heal(p,n);}
                    if(dawn)Fx(t).Ladder.Scorch=true;
                }
                if(dawn)Clear(t);else Slot(t,last,-2);
                c.Fixed(max*8/100+20*(3-Fx(p).RepeatLeft));break;
            case 2330:
                InvertBad(p);c.Protect(5,true);Heal(p,max*3/10);
                if(dawn)c.Delete(2);else Fx(p).Critical=true;
                hit=c.Hit(dawn?0:10);
                if(!dawn)
                {
                    n=45-5*foes.Count(q=>q!=t && Fx(q).Ladder.Scorch);
                    foreach(var q in foes)if(q!=t && Fx(q).Ladder.Scorch)SplashOne(q,hit*n/100,t);
                }
                break;
            case 2333:
                if(!miss){Up(p,0);if(!c.Control())SetField(21,3);}
                Heal(p,c.Hit()*4/10);
                if(dawn)Bench(!mine,Speed(p)/5+(t.MaxHp-t.Hp)*15/100);
                else
                {
                    n=0;
                    if(p.StageLockTurns==0)for(int i=0;i<7;i++)if(p.Stages[i]!=0 && (i!=0 || p.Stages[i]<0)){n++;p.Stages[i]=0;}
                    foreach(var q in team)if(q!=p && Element(q,18) && q.StageLockTurns==0)
                    {n+=Good(q);Clear(q,true);}
                    Up(p,0,n);if(!p.ImmuneDebuff)p.Stages[0]=Math.Min(4,p.Stages[0]);
                }
                break;
            default:return false;
        }
        if(!follow && id is >=2330 and <=2333)
        {
            if(id!=2330 && !Ready(p,2330))Slot(p,2330,1);
            if(id!=2331 && !dawn && PpOf(p,id)>0)foreach(var x in p.SkillIds)if(PpOf(p,x)==0)Slot(p,x,1);
        }
        return true;
    }
}
