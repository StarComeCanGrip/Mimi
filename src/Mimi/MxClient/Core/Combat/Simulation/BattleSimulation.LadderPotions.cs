using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    internal int ArenaChance {get;private set;}
    private int arenaDraws;
    // Only the two actual arena games opt in. Search forks deliberately do not copy
    // these draws: neither controller may see future outcomes while choosing a move.
    private int[]? pairedEffects;
    private int pairedTurnSeed;
    internal void BeginPairedTurn(int seed,int round)
    {
        pairedEffects??=new int[32];
        Array.Clear(pairedEffects);
        pairedTurnSeed=unchecked(seed*397+round*7919);
    }
    private enum RollKind { Mist, Accuracy, Form, Guard, Restore, Refill, Recoil, Extra, SelfHit, Ally, Rival, Control, Nightmare, Thaw, Recover }
    // One replayable stream per turn. Multiple hits roll independently. The
    // search key only branches on realised events, not on all 160000 seeds.
    private bool ArenaRoll(SpiritState p,int percent,RollKind kind)
    {
        if(percent>=100)return true;
        if(percent<=0)return false;
        int i=arenaDraws++;
        if(pairedEffects!=null)
        {
            // One stream per team, effect and occurrence. A skipped opponent proc
            // cannot consume this side's first roll, or change the next turn.
            int key=2*(int)kind+(p==Mine?0:1);
            int ordinal=pairedEffects[key]++;
            uint draw=unchecked((uint)(pairedTurnSeed+key*1000003+ordinal*20000303));
            draw=unchecked((draw^(draw>>16))*0x7feb352du);
            draw=unchecked((draw^(draw>>15))*0x846ca68bu);
            int paired=(int)((draw^(draw>>16))%20);
            bool success=5*paired<percent;
            if(success)ArenaChance|=1<<(i%27);
            return success;
        }
        int seed=SkillRoll??Sample(p==Mine,160000,3196);
        int roll=i<4?seed/(i switch{0=>1,1=>20,2=>400,_=>8000})%20:
            Sample(p==Mine,20,unchecked(seed+3196+i*97));
        bool hit=5*roll<percent;
        if(hit)ArenaChance|=1<<(i%27);
        return hit;
    }
    private void NightmareBoosts(SpiritState p,SpiritState t,int count)
    {
        if(t.StageLockTurns>0)return;
        // 魇梦哀歌从未持有的正强中无放回抽取。R48 为命中和闪避，R49 为物防和魔攻。
        int available=0;
        for(int i=0;i<7;i++)if(i!=3 && t.Stages[i]<=0)available++;
        for(int i=0;i<7 && count>0;i++)
        {
            if(i==3 || t.Stages[i]>0)continue;
            // ArenaRoll 采用 5% 一档，按剩余名额占候选数的比例取最近一档。
            if(count>=available || ArenaRoll(p,5*((20*count+available/2)/available),RollKind.Nightmare))
            {
                Up(t,i);
                count--;
            }
            available--;
        }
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
                // 回复药剂按回复前已损精力算盾。回血量会受场地、减疗影响，盾额不随之改变。
                Cleanse(p);
                int lost=max-p.Hp;
                n=max*3/5;
                Heal(p,n);
                if(n>lost)Shield(p,(n-lost)/2,ShieldMode.Stack,max);
                c.HealTeam(100);
                Guard(p,m.Id,6,true);
                Summon(4,6);
                // 三项独立，幸运药剂仅将各自概率翻倍。999 自伤仍通过固伤结算。
                if(ArenaRoll(p,35*luck,RollKind.Restore))OtherPp(p,0,2);
                if(ArenaRoll(p,20*luck,RollKind.Refill))Slot(p,id,255);
                if(ArenaRoll(p,10*luck,RollKind.Recoil))Damage(p,999,self:true);
                break;
            case 3197:
                CallField(p,4,3);InvertBad(p);Up(p,2);
                // Derive all three fixed amounts from the same rolled power.
                // A per-hit cap on the defender applies separately to each hit.
                hit=miss?0:PowerRoll(p,t,m);
                ApplyPower(p,t,m,hit);
                Slot(t,Fx(t).LastActive,-2);
                c.Fixed(hit*3/10);
                bool extra=ArenaRoll(p,20*luck,RollKind.Extra),recoil=ArenaRoll(p,20*luck,RollKind.SelfHit);
                if(extra)c.Fixed(hit*3/10);
                if(recoil)Damage(p,hit/2,self:true);
                break;
            case 3204:
                if(miss)break;
                CallField(p,1,3);v.DoubleNext=true;
                c.Hit(Fx(p).Hurt?0:m.PowerValue);
                if(ArenaRoll(p,20*luck,RollKind.Ally))foreach(var q in team)if(q!=p && !q.Died){Up(q,0);Up(q,2);}
                if(ArenaRoll(p,20*luck,RollKind.Rival))foreach(var q in foes)if(q!=t && !q.Died){Up(q,0);Up(q,2);}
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
                    // 220719 R4 两名满血邻位各少40，204024 R22 各少40再转伤29。
                    // 暂按首发湮沦在消耗前筛选回血对象，残血队友仍在技能结束时回满。
                    if(Talent(p,127) && !a.Awake)
                        foreach(var q in team)
                            if(Math.Abs(q.Index-p.Index)==1 && q.Hp==q.MaxHp)
                                v.PandoraFullBeforeTorrent|=1<<q.Index;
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
                if(p.Stages[2]<2)
                {
                    if(p.StageLockTurns==0)Up(p,2);
                    Slot(p,3910,1);
                }
                int lastSkill=Fx(t).LastActive;
                c.Control(11);Slot(t,lastSkill,-3);
                n=Good(t);
                if(n>0)CallField(p,24,4);
                c.Hit(15*n);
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
                    int remaining=Good(t);
                    if(remaining>0){n=50+30*remaining;c.Fixed(n);Heal(p,n);}
                    else {Slot(t,lastSkill,-1);Slot(p,p.SkillIds[0],1);}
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
                    NightmareBoosts(p,t,1+n);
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
