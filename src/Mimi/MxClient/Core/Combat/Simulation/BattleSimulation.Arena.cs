using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void DragonGuard(SpiritState p,SpiritState t,bool first)
    {
        Cleanse(p);Heal(p,150+(p.MaxHp-p.Hp)*2/5);
        Guard(p,2412,6,false);CallField(p,11,6);
        Fx(p).Ladder.Visit.Shelter=true;
        DragonPulse(p,t);
    }
    private void DragonPulse(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p).Ladder;
        if(!a.Opened){a.Opened=true;a.Visit.Mirror=true;return;}
        int shield=30+Math.Max(Stat(t,0),Stat(t,2))/5;
        Shield(p,Field is 0 or 21 or 100?shield*5/4:shield,ShieldMode.Replace);
    }
    private void SplashHighest(SpiritState t,int amount)
    {
        SpiritState? top=null;
        foreach(var q in Team(t==Mine))if(q!=t && !q.Died && (top==null || q.Hp>top.Hp || q.Hp==top.Hp && q.Index<top.Index))top=q;
        if(top!=null)SplashOne(top,amount,t);
    }
    private int SplashOne(SpiritState q,int amount,SpiritState active)
    {
        if(Has(active,2602))return 0;
        if(Talent(active,127) && Fx(active).Ladder.Awake)
        {
            // Converted splash recovers the original damage amount. It still
            // respects heal denial and reversal, but does not receive heal buffs.
            if(!q.Died && amount>0 && !HealingBlocked(q))
            {
                if(Fx(q).RevealReverse>0)Damage(q,amount,self:true);
                else ApplyHealing(q,amount,convertedDamage:false);
            }
            return 0;
        }
        int delta=Math.Min(q.Hp-1,amount);
        if(delta<=0)return 0;
        q.Hp-=(ushort)delta;
        if(OathBearer(active))Fx(active).Oath.Berserk=true;
        ref var a=ref Fx(q).Ladder;
        if(Talent(q,33) && a.Splash<4){a.Ash=Math.Min(10,a.Ash+1);a.Splash++;}
        return delta;
    }
    private void LionLoss(SpiritState p)
    {
        foreach(var q in Team(p==Mine))if(!q.Died && Math.Abs(q.Index-p.Index)==1)
        {
            q.Hp-=(ushort)Math.Min(50,(int)q.Hp);
            if(q.Died){Fx(q).Ladder.Ghost=true;White(p);}
        }
    }
    private void White(SpiritState p)=>Fx(p).Ladder.White=Math.Min(5,Fx(p).Ladder.White+2);
    private void LionTarget(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p).Ladder;
        if((a.Visited & 1<<t.Index)!=0)return;
        // 20:15 R9/R10 首次攻击牦牛、潘多拉后分别提示 1、2。击杀与游魂仍为 +2。
        a.White=Math.Min(5,a.White+1);
        a.Visited|=1<<t.Index;
    }
    private void Mana(SpiritState p)
    {
        p.Demon=Fx(p).Ladder.Energy=Math.Min(4,Fx(p).Ladder.Energy+1);
        if(Carries(p,3910))p.ImmuneDebuff=true;
    }
    private int SpendAdjacent(SpiritState p,int amount)
    {
        int spent=0;
        foreach(var q in Team(p==Mine))if(q.Hp>1 && Math.Abs(q.Index-p.Index)==1)
            spent+=SpendTeammate(p,q,amount);
        return spent;
    }
    private int SpendTeammate(SpiritState p,SpiritState q,int amount)
    {
        int delta=Math.Min(amount,q.Hp-1);
        if(delta<=0)return 0;
        q.Hp-=(ushort)delta;
        if(measuring!=null && q.Index is >=1 and <=6)
            ReadingFor(p).AllyCost[q.Index-1]+=delta;
        if(Talent(p,127) && Fx(p).Ladder.Awake && Math.Abs(q.Index-p.Index)==1 &&
            q.Hp*2<=q.MaxHp && !Fx(q).Ladder.Shadow)
        {
            q.PandoraShadow=Fx(q).Ladder.Shadow=true;
            Up(q,4,-1);
        }
        return delta;
    }
    private static void PrismStages(SpiritState p,int count)
    {
        if(count>=1)p.Stages[2]=Math.Max(1,p.Stages[2]);
        if(count>=2)p.Stages[4]=Math.Max(1,p.Stages[4]);
        if(count>=3){p.Stages[1]=Math.Max(1,p.Stages[1]);p.Stages[3]=Math.Max(1,p.Stages[3]);}
    }
    private int PrismRelation(SpiritState p,SpiritState t,int rel,int property)
    {
        if(property==18 && !Fx(p).Ladder.Visit.Follow && Fx(p).Ladder.Refractions>0)
            foreach(var q in Team(p==Mine))if(q!=p && Fx(q).Ladder.Seen)
                foreach(int x in catalog.Spirit(q.Id)!.Features)
                    // 折射只继承克制面。恶魔克制萌，不能再被潘多拉的恶魔副属性抵消。
                    if(!AttrChart.IsGod(x) && catalog.Spirit(t.Id)!.Features.Any(y=>AttrChart.Of(x,y)>0))return 1;
        return rel;
    }
    private bool IsGodPet(SpiritState p)=>catalog.Spirit(p.Id)?.Features.Any(x=>AttrChart.IsGod(x))==true;
    // Use the same enemy-directed actions as the live thunder tracker.
    private bool ThunderTarget(int id)=>id is >=3384 and <=3387 || Attack(id);
    private void RememberThunder(SpiritState p,SpiritState t,int id,bool killed)
    {
        if(!Talent(p,92))return;
        ref var a=ref Fx(p).Ladder;
        bool enemy=ThunderTarget(id);
        if(enemy)a.Visited|=1<<t.Index;
        if(!IsGodPet(t))return;
        if(enemy)a.Visit.IgnoreAll=true;
        if(killed)a.GodKill=true;
    }

    private static void TransferJade(ref VisitState v,ref VisitState foe,int id)
    {
        if(v.Jade==0 || id==3387)return;
        foe.Light=Math.Min(3,foe.Light+v.Jade);
        v.Jade=0;
    }

    private void BeginArena(SpiritState p,SpiritState t,CombatSkill m,bool power)
    {
        ref var a=ref Fx(p).Ladder;
        ref var v=ref a.Visit;
        v.Bonus=0;
        if(power)
        {
            v.Bonus=v.RockPower;
            v.RockPower=0;
            v.RockStrikeNow=v.RockStrike;
            v.RockStrike=false;
        }
        if(Has(p,2412) && m.Id!=2412)DragonPulse(p,t);
        if(!power)return;
        if(Talent(p,92))
        {
            v.ShieldSpent=false;
            if(Angel(p) && (a.Visited & 1<<t.Index)!=0)CallField(p,4,3);
        }
        if(Carries(p,3913) && v.Pending==40){v.Bonus+=40;v.Pending=0;}
        if(Talent(p,127))
        {
            // 18:18 R20、R40 双方首次缚影漩涡，相邻队友不论原先满血还是
            // 残血，结束时均为上限减80。先回满，再结算血脉及技能的两笔消耗。
            if(!a.Awake && m.Id==3912)
            {
                foreach(var q in Team(p==Mine))
                    if(!q.Died && Math.Abs(q.Index-p.Index)==1)Heal(q,q.MaxHp);
                p.PandoraShadowUnlocked=a.Awake=true;
            }
            v.Bonus+=SpendAdjacent(p,40);
            if(a.Energy>0)
            {
                p.Demon=--a.Energy;v.Charged=true;
                if(a.Energy==0)p.ImmuneDebuff=false;
            }
        }
        if(Talent(p,132) && (v.Pending==1 && m.Property==18 || v.Pending==2 && m.Property!=18))
        {v.Extra=true;v.Pending=0;}
    }
    private void EndArena(SpiritState p,SpiritState t,CombatSkill m)
    {
        ref var a=ref Fx(p).Ladder;
        ref var v=ref a.Visit;
        ref var b=ref Fx(t).Ladder.Visit;
        if(Talent(p,23))
        {
            if(v.PowerCast)v.Edge=Math.Min(3,v.Edge+1);else v.Armor=Math.Min(3,v.Armor+1);
        }
        TransferJade(ref v,ref b,(int)m.Id);
        RememberThunder(p,t,(int)m.Id,t.Died);
        if(Talent(p,76))
        {
            if(v.PowerCast)
            {
                LionTarget(p,t);
                if(m.DamageType==1)v.LionPhysical=false;
            }
            if(!HealingBlocked(p) && !p.Died)p.Hp=(ushort)Math.Min(p.MaxHp,p.Hp+a.White);
            if(t.Died)White(p);
        }
        if(Talent(p,127) && !a.Awake)
        {
            p.PandoraShadowUnlocked=a.Awake=true;
            foreach(var q in Team(p==Mine))
                if(!q.Died && Math.Abs(p.Index-q.Index)==1 && (v.PandoraFullBeforeTorrent & (1<<q.Index))==0)
                    Heal(q,q.MaxHp);
            v.PandoraFullBeforeTorrent=0;
        }
        if(Talent(p,132))
        {
            if(m.Property==18 && a.Refractions>0)Clear(t,true);
            if(v.Extra){if(m.Property!=18)Up(p,2);v.Extra=false;}
            if(!p.Died && !HealingBlocked(p))p.Hp=(ushort)Math.Min(p.MaxHp,p.Hp+a.Glow);
        }
        if(v.PowerCast)foreach(var q in Team(p==Mine))if(q!=p && !q.Died && Talent(q,132))
        {
            ref var r=ref Fx(q).Ladder;
            if(++r.Glow>=7)
            {
                r.Glow=0;
                if(r.Refractions<3)PrismStages(q,++r.Refractions);
            }
        }
    }
    private void EndArenaRound(SpiritState p,bool mine)
    {
        ref var a=ref Fx(p).Ladder;
        ref var v=ref a.Visit;
        if(a.FlowerLockPending){a.FlowerLock=true;a.FlowerLockPending=false;}
        if(a.Locked || a.FlowerLock){p.StageLockTurns=255;Fx(p).LockAtStart=0;}

        if(v.Harden>0)v.Harden--;
        if(v.Controls>0)v.Controls--;
        if(v.HalfDrop>0)v.HalfDrop--;
        if(v.Protect>0)v.Protect--;
        if(p==Lead(mine) && Has(p,3225) && !p.Died)
        {
            if(v.LastPp-TotalPp(p)>=5)
            {
                OtherPp(Lead(!mine),0,-1);
                foreach(var q in Team(mine))Heal(q,100+a.Fighting/5);
            }
            v.LastPp=TotalPp(p);
        }
        v.Safe=v.PowerHurt=v.FixedHurt=v.StageChange=v.Mirror=v.Shelter=v.Charged=v.Storm=false;
        v.YoulingSaved=false;
        v.MilkChange=v.MilkBlocked=v.Raised=false;
        v.MilkFixedHits=0;
        v.MoonConverted=v.MoonBlocked=v.MoonCast=false;
        v.MoonFixedGuard=0;
        if(v.MoonHealCut>0)v.MoonHealCut--;
        if(v.MoonHeavyCut>0)v.MoonHeavyCut--;
        if(v.RuinPowerTurns>0)v.RuinPowerTurns--;
        if(v.RuinNeutralTurns>0)v.RuinNeutralTurns--;
        if(v.MilkLocked && p.StageLockTurns==1)Fx(p).LockAtStart=0;
        v.GuardCut=0;
    }
    private int LadderPriority(SpiritState p,int id)
    {
        ref var a=ref Fx(p).Ladder;
        int n=Carries(p,3497) && p.Stages[4]>0?1:0;
        if(id==3492 && Has(p,3490))n++;
        if(id==3677 && Rewinds(p)==0 || id==3940 && p.Stages[2]<=0 || Talent(p,127) && a.Energy>0 && Attack(id))n++;
        if(id==2939)n+=Dragons(p)>=3?20:Dragons(p);
        if(Has(p,3240))n+=catalog.Skill((uint)id)?.Property switch{13 when Attack(id)=>-1,16=>1,_=>0};
        if(Has(p,3241))n+=catalog.Skill((uint)id)?.Property switch{13=>1,16=>-1,_=>0};
        if(Has(p,1839) && id==1841)n+=2;
        if(Has(p,3634) && p.Stages[4]<=0 && Attack(id))n++;
        if(a.Visit.Fast && Attack(id))n++;
        if(a.Visit.MoonFast && Attack(id))n++;
        if(id==2106)n+=DawnPriority(p,id);
        return n+(id==3225?a.White/2:0)-(a.Visit.LionSlow?1:0);
    }
    private int LadderStage(SpiritState p,int index,int count)
    {
        ref var a=ref Fx(p).Ladder;
        if(a.Locked || a.FlowerLock || a.Visit.MilkLocked || a.Visit.GrassLockThrough>State.Round)return 0;
        if(p!=Mine && p!=Rival)return count;
        var t=p==Mine?Rival:Mine;
        ref var b=ref Fx(t).Ladder.Visit;
        if(a.Visit.Doubled && count>0 || b.Doubled && count<0)count*=2;
        if(count>0 && a.Rewound)count/=2;
        if(count<0 && a.Visit.HalfDrop>0)count/=2;
        if(a.Visit.Empower && a.Visit.ChangeCast && !a.Visit.Follow && count>0)count*=2;
        if(index==2 && count>0 && Carries(p,3642) && (a.Visit.ChangeCast || a.Visit.PowerCast))
            count=Math.Clamp((p.SkillIds.All(x=>Attack(x))?3:2)-p.Stages[2],0,count);
        if(Has(t,3997) && b.IceTier>0)
        {
            int limit=b.IceTier>=12?1:b.IceTier>=6?2:3;
            if(count>0)count=Math.Clamp(limit-p.Stages[index],0,count);
            else count=Math.Clamp(-limit-p.Stages[index],count,0);
        }
        if(count>0 && Carries(p,3997))Ice(p,Math.Min(6-p.Stages[index],count));
        if(count!=0)a.Visit.StageChange=true;
        if(count>0 && p.Stages[index]<6)a.Visit.Raised=true;
        if(count>0 && b.Mode==2 && p.Stages[index]<6)SoulStageRise(t);
        if(count<0 && p.Stages[index]>-6)SoulStageDrop(p);
        return count;
    }
    private void SoulStageRise(SpiritState p)
    {
        ref var a=ref Fx(p).Ladder;
        if(a.Visit.Changed)return;
        a.Visit.Changed=true;
        // 游灵的被动魔攻不受游灵惊魂的出招上限影响，锁强仍生效。
        if(!p.Died && p.StageLockTurns==0 && !a.Locked && !a.FlowerLock && !a.Visit.MilkLocked)
            p.Stages[2]=Math.Min(6,p.Stages[2]+1);
    }
    private void SoulStageDrop(SpiritState p)
    {
        ref var v=ref Fx(p).Ladder.Visit;
        if(!v.Changed && v.Mode==1)
        {
            v.Changed=true;
            var t=p==Mine?Rival:Mine;
            if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,3,-1);
        }
    }
}
