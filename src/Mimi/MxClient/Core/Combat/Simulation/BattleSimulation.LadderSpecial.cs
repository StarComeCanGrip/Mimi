using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void ApplyLadderSpecial(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id;
        bool mine=p==Mine;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        int max=p.MaxHp,n,hit,bonus=0;
        bool last=follow && Fx(p).RepeatLeft==0;
        bool env=BloodRules.IsEnvironment(Field,catalog);
        bool weather=Field is not (0 or 100 or 21) && !env;
        int slot=Array.IndexOf(p.SkillIds,(ushort)id);
        switch(id)
        {
            case 1094:
                if(!t.ImmuneDebuff && t.StageLockTurns==0)
                    for(int i=0;i<5;i++)t.Stages[i]=Math.Min(0,t.Stages[i]);
                Heal(p,c.Hit()/2);
                break;
            case 1665:
                if(!follow)
                {
                    a.Visit.BlizzardHit=false;
                    if(State.CombatType!=2)c.Repeat(2);
                }
                if(miss)break;
                // 20:39 R44 石王速度 -3，冰龙 608 精力，盾 732→552。
                // 暂按强化前读取等级，每级分别取整，待非零正强化样本复核。
                n=Stat(p,2)*15/100*Best(p)+max/10*Math.Max(0,-t.Stages.Min());
                if(!a.Visit.BlizzardHit){Up(p,2);a.Visit.BlizzardHit=true;}
                c.Fixed(State.CombatType==2?200:n);
                if(Team(mine).Any(q=>q!=p && Element(q,6)))c.Delete();
                break;
            case 2365:
                bool hurt=Fx(p).EnemyHit;
                bonus=Math.Min(75,(hurt?max-p.Hp:t.MaxHp-t.Hp)*15/100);
                Clear(p,true,true);
                Fx(p).Critical=true;
                // 224629 R31、34、37：暴击后分别为86、182、172，游灵三威力招再乘1.30，
                // 实扣111、236、223。治疗按增伤前的一半，再计滋养，分别显示49、104、86。
                int rolled=miss?0:PowerRoll(p,t,m,bonus);
                int boosted=rolled*SoulPowerPercent(p)/100;
                hit=ApplyPower(p,t,m,boosted);
                Heal(p,Math.Min(rolled,hit)/2);
                if(line.RecordedAccuracy && log!=null)
                    log.Add($"掠魂 威力{m.PowerValue+bonus} 暴击后{rolled} 游灵增伤后{boosted} 结算{hit}");
                if(hurt)Change(p,slot,1);
                else if(!t.Died)Fx(t).Mark=true;
                // 224629 R37 游灵惊魂不可常规回复，排除本技能与不可回的格子后，等PP取靠左。
                int refill=0;
                foreach(int candidate in p.SkillIds)
                    if(candidate>0 && candidate!=id && Refundable(candidate) &&
                        (refill==0 || PpOf(p,candidate)<PpOf(p,refill)))refill=candidate;
                Slot(p,refill,1);
                break;
            case 1451:
                Heal(t,Stat(p,2)/4+25+Sample(mine,26,id));
                Bench(!mine,t.Hp*3/10+25*Math.Max(0,p.Stages[2]));break;
            case 3641:
                if(follow){c.Fixed(80);break;}
                Bind(t);c.Delete();
                n=ResetExceptMagic(p);
                // 13:06 R54 首段穿盾仅扣85精力，未触发群伤、额外群删和续段。
                int beforeShield=t.Shield;
                hit=c.Fixed(DerivedFixed(p,t,Math.Min(160,100+20*n),0));
                hit=Math.Max(0,hit-Math.Max(0,beforeShield-t.Shield));
                line.ObserveSoulHit?.Invoke(mine,hit);
                if(hit<200)
                {
                    Up(p,2);Up(p,3);a.Visit.Evade=enemy;a.Visit.EvadeLeft=3;
                }
                else
                {
                    n=Math.Min(100,hit-150);c.Fixed(n);Bench(!mine,n);c.Delete();c.Repeat(3);
                }
                break;
            case 3640:
                a.Visit.DreamGuard=true;p.ImmuneDebuff=true;c.Control(11);
                if(!CallField(p,24,4))
                {
                    // 20:39 R20 状态立即可见，已选的极横四海没有额耗，R21～24 各扣一次。
                    if(b.Visit.DreamCost==0)b.Visit.DreamCostAfter=State.Round+1;
                    b.Visit.DreamCost=4;
                    t.ExtraPp=true;
                }
                if(p.Stages[2]<2)Up(p,2);
                if(!Fx(p).Hurt)Up(p,3);
                c.Hit();
                if(Good(t)<Good(p))c.Refund();
                else
                {
                    ResetExceptMagic(p);
                    for(int i=0;i<7;i++)if(t.Stages[i]>0)Up(p,i,t.Stages[i]);
                }
                c.Fixed(Math.Min(150,40+15*(Positive(p)+Positive(t))));
                if(a.Souls==0){Slot(t,Fx(t).LastActive,-3);Heal(p,80);}
                break;
            case 3642:
                Heal(p,max*(2+a.Souls)/10);CallField(p,17,3);
                int drain=3;
                if(a.Souls<=1)
                {
                    if(t.StageLockTurns==0)Invert(t);
                    drain+=Math.Min(3,1+t.Stages.Count(x=>x<0)/2);
                    Change(p,slot,1,ownUse:true);
                }
                Slot(t,enemy,-drain);
                if(Fx(p).Previous==id)Change(p,slot,-1,ownUse:true);
                c.Hit(20*a.Souls);
                for(int i=0;i<(a.Souls+1)/2;i++)c.Fixed(40);
                break;
            case 3673:
                c.Protect(6);Heal(p,260+80*Rewinds(p));CallField(p,22,6);break;
            case 3675:
                Heal(p,60+30*a.Harmony);
                bool blocked=t.ImmuneDebuff || t.StageLockTurns>0 || t.Stages[3]<=-6;
                if(!blocked)Up(t,3,b.Rewound?-2:-1);
                if((blocked || t.Stages[3]>=0) && FieldTime>0)State.WeatherEndRound+=2;
                Slot(t,enemy,FieldTime<=1?-5:-3);
                if(FieldTime<=1){Slot(p,p.SkillIds[0],1);c.Fixed(Math.Min(150,t.MaxHp/5));}
                else bonus=90;
                if(FieldTime>=6){a.Harmony=Math.Min(3,a.Harmony+1);b.Shorter=b.Rewound?5:3;}
                c.Hit(bonus);break;
            case 3676:
                if(!follow)
                {
                    c.Control(11);n=Rewinds(p);c.Repeat(n);last=n==0;
                }
                else if(Aligned(p,enemy))
                {
                    if(env || weather)SetField(Field,FieldTime-3);Slot(p,3673,1);
                }
                int marked=Team(!mine).Count(q=>Fx(q).Ladder.Rewound);
                if(last){SetField(21,6);if(marked>0)Up(p,2);}
                c.Hit();
                foreach(var q in Team(!mine))if(Fx(q).Ladder.Rewound && !q.Died)
                {
                    if(q==t)c.Fixed(50);else q.Hp-=(ushort)Math.Min(50,(int)q.Hp);
                }
                Heal(p,50*marked);break;
            case 3677:
                bonus=Math.Min(185,Team(!mine).Where(q=>Fx(q).Ladder.Rewound).Sum(q=>(int)q.MaxHp)/10);
                if(Bad(p)>0)a.Harmony=Math.Min(3,a.Harmony+1);
                Cleanse(p);
                if(env || weather){b.Visit.Blind=enemy;b.Visit.BlindLeft=4;}
                else {CallField(p,22,3);c.Fixed(Math.Min(150,Stat(t,3)/4));}
                if(Rewinds(p)==3)p.Stages[2]=Math.Max(1,p.Stages[2]);
                c.Refund();c.Delete((Items(p)>0?1:0)+(Items(t)>0?1:0));
                if(Rewinds(p)==0)OtherPp(p,0,1);
                c.Hit(bonus);break;
            case 3665:
                if(Bind(t))a.Visit.FollowHeal=4;
                int bound=Fx(p).BoundTurns;
                n=(p.Buffs.Any(x=>x.Id!=13)?1:0)+(Negative(p)>0?1:0);
                Cleanse(p);
                if(bound>0){Fx(p).BoundTurns=bound;p.Buffs.Add(new BuffInfo(13,1,0));}
                Heal(p,max*4/10);
                if(n>0)foreach(var x in p.SkillIds)if(Attack(x))Slot(p,x,n);
                if(!first)c.Fixed(MaxPower(p));
                CallField(p,15,4);a.Visit.Mask=4;break;
            case 3668:
                var right=RightOf(p);
                var q1=right??p;
                int stat=right!=null && Stat(q1,0)>=Stat(q1,2)?0:2;
                int element=right==null?0:catalog.Spirit(q1.Id)!.Features[0];
                n=Math.Min(200,DerivedFixed(q1,t,120,element,stat));
                c.Fixed(a.Lies>=5?n*13/10:n);
                if(right is {Died:false})
                {
                    if(BattleMatchup.Relation(element,catalog.Spirit(t.Id),Field,false)>=0)Up(right,4);
                    Heal(right,80);Fx(right).Ladder.Puppet=p.Index;
                }
                c.Delete(a.Lies>=8?2:1);
                if(a.Lies>=8)
                {
                    a.Lies=0;Cleanse(p);
                    if(!RejectStatus(p,3))p.Buffs.Add(new BuffInfo(3,1,0));
                    Slot(p,p.SkillIds[0],1);
                }
                break;
            case 3666:
                Heal(p,120);
                hit=c.Hit(15*p.Stages.Take(7).Count(stage=>stage!=0));
                if(p.Hp<t.Hp)a.Visit.Boost=3;
                n=Math.Clamp(200+40*Math.Max(Best(p),Best(t))-hit,80,120);c.Fixed(n);
                if(n>=100 && t.StageLockTurns==0)
                {
                    GiveStage(p,t,5);for(int i=0;i<7;i++)if(i!=5 && t.Stages[i]>0)Up(t,i,-1);
                }
                else if(n<100)Bench(!mine,n);
                if((a.Visited & 1<<t.Index)==0){c.Delete();a.Visited|=1<<t.Index;}
                break;
            case 3667:
                if(!follow)
                {
                    c.Repeat(1);bonus=5*a.Lies;if(p.Stages[2]<4)Up(p,2);
                    if(env)CallField(p,15,FieldTime);else if(DramaWeather(Field))SetField(0,0);
                    a.Visit.OldField=FieldTime;
                }
                else
                {
                    bonus=10*Math.Clamp(RightOf(p)?.Stages[4]??0,0,3);
                    int dramaDrain=Math.Min(120,30+30*Math.Abs(FieldTime-a.Visit.OldField));
                    c.Fixed(dramaDrain);
                    Heal(p,dramaDrain);
                }
                int active=follow && Fx(p).LastActiveRound==State.Round+1?Fx(p).LastActive:id;
                a.Lies=DramaLayers(a.Lies,active,enemy);
                Slot(t,enemy,-Math.Max(1,(a.Lies+3)/4));c.Hit(bonus);
                break;
            case 2672:
                c.Protect(6);Heal(p,max*6/10);CallField(p,1,6);break;
            case 2673:
                if(!a.Flame && Positive(t)>0){Clear(t,true);a.Flame=true;}
                if(!c.Control()){Clear(t);b.Visit.ClearOnExit=true;}
                c.Fixed(Stat(t,3)/5+Math.Max(0,t.Stages[3])*10);
                if(!Carries(p,2690))
                {
                    n=Team(mine).Count(q=>q!=p && Element(q,2));
                    c.Delete();c.Refund();Heal(p,Math.Min(100,60+20*n));
                    a.Visit.FireTurns=Math.Min(5,3+n);a.Visit.FirePower=15+5*n;
                }
                break;
            case 2674:
                if(p.AbsorbingShield==0 && Fx(t).LastActive>0)Shield(p,10*(catalog.Skill((uint)Fx(t).LastActive)?.Speed??0));
                // 先结算先后手修正，再按剩余场地和此时的负面等级分支。
                if(weather || env)SetField(Field,FieldTime-(first?3:2));
                if(!first && !p.ImmuneDebuff && p.StageLockTurns==0 && p.Stages[0]>-2)Up(p,0,-1);
                n=FieldTime;
                if(n>0 && Field!=21)
                {
                    for(int i=0;i<Math.Min(2,n);i++)c.Fixed(t.MaxHp*Math.Min(12,8+2*Negative(p))/100);
                    Slot(t,enemy,-Math.Min(4,2+n*2/5));
                }
                else
                {
                    c.Fixed(Math.Min(110,(t.MaxHp-t.Hp)/5));c.Delete(2);
                    a.FireCost=b.FireCost=4;
                }
                c.Hit();break;
            case 2675:
                c.Delete();
                if(a.Ash>0)Weaken(t,1,100-Math.Min(40,5*a.Ash));
                n=Negative(p);
                if(n>0){bonus=15*(1+n);CleanNegative(p);}
                if(p.Stages[2]<3 && p.StageLockTurns==0)Up(p,2);
                bool feared=t.Buffs.Exists(x=>x.Id==8);
                c.Hit(bonus);
                if(!t.Died && !p.Died)
                {
                    if(!Element(t,2) && !t.Buffs.Exists(x=>x.Id==3) && !RejectStatus(t,3))
                    {
                        t.Buffs.Add(new BuffInfo(3,1,0));
                        if(feared)c.Fixed(999);
                    }
                    else if(!p.ImmuneDebuff && p.StageLockTurns==0)Up(p,0,-1);
                }
                if(first){n=Math.Min(80,(t.MaxHp-t.Hp)/5);c.Fixed(n);Heal(p,n);c.HealTeam(n);}
                else c.Refund();
                break;
        }
    }
    private bool DramaWeather(int field)=>field is not (0 or 100 or 21) && !BloodRules.IsEnvironment(field,catalog);
    private int DramaLayers(int layers,int selected,int enemy)=>
        Math.Clamp(layers+(enemy>0 && Attack(selected)==Attack(enemy)?2:-1),0,10);

    private bool Aligned(SpiritState p,int enemy)=>enemy>0 && Attack(Fx(p).LastActive)==Attack(enemy);
    private void CleanNegative(SpiritState p)
    {
        for(int i=0;i<7;i++)if(p.Stages[i]<0)Up(p,i,-p.Stages[i]);
    }
}
