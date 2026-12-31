using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    internal int ArenaChance {get;private set;}
    private int arenaDraws;
    // One replayable stream per turn. Multiple hits roll independently. The
    // search key only branches on realised events, not on all 160000 seeds.
    private bool ArenaRoll(SpiritState p,int percent)
    {
        if(percent>=100)return true;
        if(percent<=0)return false;
        int i=arenaDraws++;
        int seed=SkillRoll??Sample(p==Mine,160000,3196);
        int roll=i<4?seed/(i switch{0=>1,1=>20,2=>400,_=>8000})%20:
            Sample(p==Mine,20,unchecked(seed+3196+i*97));
        bool hit=5*roll<percent;
        if(hit)ArenaChance|=1<<(i%27);
        return hit;
    }
    private bool PotionMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id,n,hit,max=p.MaxHp;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var a=ref Fx(p).Ladder;
        ref var v=ref a.Visit;
        var team=Team(p==Mine);
        var foes=Team(p!=Mine);
        int luck=Has(p,3195)?2:1;
        switch(id)
        {
            case 3195:c.Protect(5);Heal(p,200);break;
            case 3196:
                c.Protect(6,true,4);n=max*3/5;
                if(p.Hp+n>max)Shield(p,(p.Hp+n-max)/2,ShieldMode.Stack,max);
                Heal(p,n);c.HealTeam(100);
                if(ArenaRoll(p,35*luck))OtherPp(p,0,2);
                if(ArenaRoll(p,20*luck))Slot(p,id,255);
                if(ArenaRoll(p,10*luck))Damage(p,999,self:true);
                break;
            case 3197:
                CallField(p,4,3);InvertBad(p);Up(p,2);
                // Derive all three fixed amounts from the same rolled power.
                // A per-hit cap on the defender applies separately to each hit.
                hit=miss?0:PowerRoll(p,t,m);
                ApplyPower(p,t,m,hit);
                Slot(t,Fx(t).LastActive,-2);
                c.Fixed(hit*3/10);
                bool extra=ArenaRoll(p,20*luck),recoil=ArenaRoll(p,20*luck);
                if(extra)c.Fixed(hit*3/10);
                if(recoil)Damage(p,hit/2,self:true);
                break;
            case 3204:
                if(miss)break;
                CallField(p,1,3);v.DoubleNext=true;
                c.Hit(Fx(p).Hurt?0:m.PowerValue);
                if(ArenaRoll(p,20*luck))foreach(var q in team)if(q!=p && !q.Died){Up(q,0);Up(q,2);}
                if(ArenaRoll(p,20*luck))foreach(var q in foes)if(q!=t && !q.Died){Up(q,0);Up(q,2);}
                break;
            case 3240:
                if(Has(p,3241))p.GetOrCreateGuard(3241).Turns=0;
                c.Protect(7,false,13);Heal(p,max/2);c.Refund();break;
            case 1452:
                int boost=Has(p,3240)?foes.Where(q=>q!=t && !q.Died).Select(Best).DefaultIfEmpty().Max():0;
                c.Hit(Math.Min(320,50*foes.Sum(Positive)),Math.Min(6,p.Stages[2]+boost));
                if(Has(p,3240))c.Fixed(Math.Min(150,30*foes.Where(q=>q!=t && !q.Died).Sum(Good)));
                break;
            case 3243:
                n=FieldTime;if(CallField(p,13,3))c.Fixed(Math.Min(150,40*Math.Abs(n-FieldTime)));
                if(first && Attack(enemy))Fx(t).BlockHealing=true;
                if(Has(p,3240))
                {
                    int saved=Math.Max(0,p.Stages[2]);
                    n=StageTotal(p)-saved;
                    if(Clear(p,true,true)){p.Stages[2]=saved;Up(p,2,n+1);}else Up(p,2);
                    Shield(p,c.Hit(40)*3/10,ShieldMode.Stack,200);
                }
                else if(Has(p,3241)){Fx(t).PriorityPenalty++;Heal(p,c.Hit()*3/10);}
                else c.Hit();
                break;
            case 3674:
                Fx(t).BlockHealing=first;Fx(t).DrainChange=true;CallField(p,22,6);
                Shield(p,60+30*a.Harmony,ShieldMode.Stack,200);
                if(a.Harmony>0)
                {
                    c.Delete();Heal(p,60*a.Harmony);c.Fixed(Math.Min(200,90*a.Harmony));v.Pending=40+20*Rewinds(p);
                    if(a.Harmony==3){a.Harmony-=2;Bench(p!=Mine,120);c.Delete();c.Refund();v.Echo=true;}
                }
                break;
            case 3911:
                if(!follow)
                {
                    n=SpendAdjacent(p,40);
                    if(t.Hp*2<=t.MaxHp){c.Delete(2);c.Refund(2);}else n/=2;
                    int given=Heal(t,n);
                    Fx(t).Ladder.Visit.ShadowCut=2;
                    Fx(t).Ladder.Visit.TorrentSource=p.Index;
                    Fx(p).Ladder.Visit.TorrentDamage=TorrentAmount(given);
                    Fx(p).Ladder.Visit.TorrentLeft=2;
                }
                else
                {
                    n=Fx(p).Ladder.Visit.TorrentDamage;
                    c.Fixed(n);Heal(p,n);
                    // Replays show the flat cut on the first action after the last pulse.
                    // Refresh the two-turn window on the original target only.
                    if(Fx(t).Ladder.Visit.TorrentSource==p.Index && Fx(t).Ladder.Visit.ShadowCut>0)
                        Fx(t).Ladder.Visit.ShadowCut=2;
                    if(Fx(p).Ladder.Visit.TorrentLeft==0)
                    {
                        foreach(var q in team)if(!q.Died && Math.Abs(q.Index-p.Index)==1)
                        {
                            if(Talent(p,127) && !q.ImmuneDebuff && q.StageLockTurns==0)Up(q,6,-1);
                            if(Fx(q).Ladder.Shadow)Heal(q,(q.MaxHp-q.Hp)/2,applyField:false);
                        }
                        Mana(p);
                    }
                }
                break;
            case 3912:
                if(p.Stages[2]<2){Up(p,2);Slot(p,3910,1);}
                c.Control(11);Slot(t,Fx(t).LastActive,-3);
                n=Good(t);if(n>0)CallField(p,24,4);c.Hit(15*n);
                if(n>0)
                {
                    SpendAdjacent(p,40);
                    if(t.StageLockTurns==0)
                        for(int j=0;j<2;j++)
                        {
                            int best=-1;
                            for(int i=0;i<7;i++)
                                if(t.Stages[i]>0 && (best<0 || t.Stages[i]>t.Stages[best]))best=i;
                            if(best<0)break;
                            t.Stages[best]=0;SoulStageDrop(t);
                        }
                    if(Positive(t)>0){n=50+30*Good(t);c.Fixed(n);Heal(p,n);}
                    else {Slot(t,Fx(t).LastActive,-1);Slot(p,p.SkillIds[0],1);}
                }
                break;
            case 3914:
                c.Delete();c.Refund();
                var adjacent=team.Where(q=>!q.Died && Math.Abs(q.Index-p.Index)==1).ToArray();
                if(Talent(p,127) && p.StageLockTurns==0 && Negative(p)>0 && adjacent.Any(q=>q.StageLockTurns==0))
                {
                    for(int i=0;i<7;i++)if(p.Stages[i]<0)
                    {
                        foreach(var q in adjacent)if(q.StageLockTurns==0)Up(q,i,p.Stages[i]);
                        p.Stages[i]=0;
                    }
                    Slot(p,id,1);
                }
                if(p.StageLockTurns==0 && p.Stages[2]<2 && team.Any(q=>q!=p && !q.Died && Fx(q).Ladder.Shadow))
                {
                    Up(p,2);
                    foreach(var q in team)if(Talent(p,127) && q!=p && !q.Died && Fx(q).Ladder.Shadow &&
                        !q.ImmuneDebuff && q.StageLockTurns==0)Up(q,2,-1);
                }
                n=adjacent.Sum(q=>q.Stages.Count(x=>x<0));
                if(n>0)
                {
                    CallField(p,24,4);
                    if(t.StageLockTurns==0)
                        foreach(int i in Enumerable.Range(0,7).Where(i=>i!=3 && t.Stages[i]<=0).Take(1+n))Up(t,i);
                }
                else if(Talent(p,127))foreach(var q in adjacent)if(!q.ImmuneDebuff && q.StageLockTurns==0)Up(q,6,-1);
                bool cleanse=Good(t)>=3;
                if(cleanse){c.Delete();c.Fixed(Math.Min(200,(int)Boosted(p,2)/10));}
                c.Hit();
                if(cleanse)foreach(var q in adjacent)CleanNegative(q);
                break;
            default:return false;
        }
        return true;
    }
    private static int TorrentAmount(int given)=>Math.Min(200,40+3*given/2);
}
