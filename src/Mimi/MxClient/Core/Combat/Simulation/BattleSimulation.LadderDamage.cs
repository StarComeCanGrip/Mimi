using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void LadderPower(SpiritState p,SpiritState t,CombatSkill m,int rel,int stat,ref int atk,ref int def,
        ref int stage,ref int guard,ref int bonus,ref double rate)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        bool active=!v.Follow;
        if(active && v.MoonCast)bonus+=v.MoonBonus+40*v.MoonBoost;
        if(active && v.MoonPierce && stat==2)guard=Math.Min(0,guard);
        if(m.Id==3701 && WheelAimed(p))guard=-1;
        if(v.RuinPowerTurns>0)bonus+=(p.MaxHp-p.Hp)*15/100;
        if(m.Property is 2 or 7 or 13 or 17 or 19 or 20 or 21 && Has(t,MoonOath) && !b.Visit.MoonBlocked && SpendMoon(t))
        {
            bonus-=30;
            b.Visit.MoonBlocked=true;
        }
        if(Talent(p,101) && m.DamageType==2 && active){atk=Stat(p,0);stage=Math.Max(p.Stages[0],p.Stages[2]);}
        if(v.DragonBuff>0)rate*=1+Math.Min(.30,.15+.05*Dragons(p));
        if(v.CatBoost>0)rate*=1.35;
        if(b.Visit.Petal>0)rate*=.7;
        if(QiUser(p) && b.Embedded>0)
        {
            stage=Math.Max(0,stage);guard=Math.Min(0,guard);
            if(active)rate*=1+.5*b.Embedded;
        }
        if(QiUser(t) && a.Embedded>0){stage=Math.Min(0,stage);guard=Math.Max(0,guard);}
        if(Talent(p,19) || Talent(p,37))guard=0;
        if(Talent(t,19) || Talent(t,37))stage=0;
        if(a.Rage>0 && stat==2 && active)guard=Math.Min(guard,a.Rage>200?0:a.Rage>100?1:2);
        if(Talent(p,45))
        {
            rate*=1+Math.Min(.4,.8*(t.MaxHp-t.Hp)/t.MaxHp);
            if(b.Torn && stat==0)stage=Math.Max(1,stage);
        }
        if(Has(p,2570))rate*=1+v.WingBoost*.01;
        if(Has(p,3241))bonus+=m.Property switch{13=>40,16=>-40,_=>0};
        if(m.Id==3244 && Has(p,3241) && guard>0)guard=-Math.Min(3,guard);
        if(m.Id==2330)guard=Math.Min(0,guard);
        if(Has(p,1839))rate*=1.3;
        if(v.Rest>0)rate*=1+Math.Min(3,Positive(p))*.1;
        if(b.Visit.Rest>0)rate*=1-Math.Min(3,Positive(t))*.1;
        if(v.Penetrate>0)def=def*9/10;
        if(b.Rebirth>0)def=def*(10-b.Rebirth)/10;
        if(b.Visit.Half)rate*=.5;
        if(Has(p,2564))rate*=1+.05*Team(p==Mine).Count(q=>Team(p!=Mine).Exists(r=>r.Id==q.Id));
        if(b.Visit.IceTier>0)def+=80+20*b.Visit.IceTier;
        if(v.IceTier>=6 && stat==2)atk+=80+20*v.IceTier;
        if(Has(t,3997) && rel>0)bonus-=Math.Min(40,10*Team(t==Mine).Count(q=>q!=t && Element(q,6)));
        if(a.Bless>0)rate*=1+a.Bless*.002;
        if(Has(p,3807) || Has(t,3807) || Carries(p,3807) || Carries(t,3807))
        {
            if(Field==16)rate*=1.30+.05*(Carries(p,3807)?a.Collections:b.Collections);
        }
        if(stat==0)atk+=p.MaxHp*a.Collections/10+(v.Dragon>0?v.DragonBonus:0);
        if(Has(t,3489))def=def*12/10;
        if(v.Hunter>0)rate*=1.2;
        if(Talent(p,98))
        {
            rate*=rel>0?.8:1.2;
            if(active && v.Full && stat==0)stage=Math.Min(3,stage+1);
            v.Resisted=rel<0;
        }
        if(active && v.NextEffective && rel>0){rate*=1.25;v.NextEffective=false;}
        if(active && v.Ignore && stat==2)guard=Math.Min(0,guard);
        if(stat==0 && (active && v.FirstPower || m.Id==3384 && Angel(p)))guard=-1;
        if(Talent(p,99))
        {
            if(stat==2 && a.Flowers>0 && Field==16)stage=Math.Min(6,stage+1);
            if(active && b.Bud<0)bonus+=Math.Min(60,10+15*Good(t));
        }
        if(v.Mode==2)rate*=.8-.1*p.SkillIds.Count(x=>x!=0 && !Attack(x));
        if(v.FireTurns>0)bonus+=v.FirePower+5*(Positive(p)+Negative(p)+Positive(t)+Negative(t));
        if(active)
        {
            if(Talent(p,92) && v.PowerCast && !v.ShieldSpent && p.Shield>0)
            {
                p.Shield=Math.Max(0,p.Shield-40);
                bonus+=40;v.ShieldSpent=true;
            }
            if(v.Mode==1)rate*=1.15+.05*p.SkillIds.Count(x=>Attack(x));
            bonus+=v.Bonus+15*v.Overflow+30*a.Refractions+Math.Min(80,30*v.Edge);
            if(v.Boost>0)bonus+=30;
            if(Has(p,3383))bonus+=30;
            if(v.Charged)rate*=1.5;
            if(Has(p,3938) && m.Property!=18)rate*=1.2;
            if(Talent(p,36))bonus+=Math.Min(150,a.Aura/4);
            if(Talent(p,76))rate*=1+.003*a.Fighting+.1*Team(p==Mine).Count(q=>Math.Abs(q.Index-p.Index)==1);
        }
        if(Talent(p,23))stage=Math.Min(3,1+Empty(p)+Empty(t));
        if(Has(t,3225))def+=Stat(t,0)*3/10;
        if(b.Visit.Armor>0)def=Math.Max(1,def*(100-Math.Min(80,30*b.Visit.Armor))/100);
        if(Talent(t,121) && b.Visit.ChangeCast || Has(t,3938) && rel>0 && !AttrChart.IsGod(m.Property))stage=Math.Min(0,stage);
    }
    private int LadderDamage(SpiritState p,SpiritState t,int n,bool power,int element,int rel,bool self,bool fieldTick)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref b.Visit;
        if(v.Safe || v.Hide && !self)return 0;
        if(power && Has(t,MoonOath))n=n*75/100;
        if(Has(t,3699))n=n*75/100;
        if(!power && !self && v.MoonFixedGuard>0)n=Math.Max(1,n-v.MoonFixedGuard);
        if(Has(t,3901))
        {
            if(power)n=n*7/10;
            else if(v.MilkChange && !v.MilkBlocked && n>0)
            {
                n=Math.Max(1,n-40);
                v.MilkBlocked=true;
            }
        }
        if(!power && v.OrchidGuard && n>1)
        {
            int reduced=Math.Max(1,n*6/10);
            SpiritState? low=null;
            foreach(var q in Team(t.SimulationSlot<State.MySpirits.Count))
                if(q!=t && !q.Died && (low==null || q.Hp<low.Hp || q.Hp==low.Hp && q.Index<low.Index))low=q;
            if(low!=null)Heal(low,n-reduced);
            n=reduced;
        }
        if(power)v.Raw=n;
        if(!self)
        {
            if(power && Carries(t,3910) && Fx(p).Critical)n/=2;
            if(Talent(p,92))n=n*(IsGodPet(t)?(a.GodKill?138:115):(a.GodKill?120:100))/100;
            if(!power && a.Visit.Mode==1)n=n*(80-10*p.SkillIds.Count(x=>Attack(x)))/100;
            if(!power && a.Visit.Mode==2 && a.Visit.ChangeCast && !a.Visit.Follow)
                n=n*(115+5*p.SkillIds.Count(x=>x!=0 && !Attack(x)))/100;
            if(!power && Field==18 && (Carries(p,3807) || Carries(t,3807)))
                n+=30+5*(Carries(p,3807)?a.Collections:b.Collections);
            if(power && Talent(t,127) && b.Awake)
            {
                // 魔能 amplifies the direct hit, not the HP paid by the neighbours.
                int transferBase=a.Visit.Charged && !a.Visit.Follow?n*2/3:n;
                SpendAdjacent(t,transferBase*35/200);
                n=n*65/100;
            }
            if(power && Has(t,2412))
            {
                Bench(p==Mine,Math.Max(Stat(p,0),Stat(p,2))/10);
                if(v.Mirror){Damage(p,n,self:true);return 0;}
            }
            if(Has(t,3910))
            {
                if(power)v.GuardCut=element==12?Math.Min(80,50+10*Good(p)):AttrChart.IsGod(element)?Math.Min(60,25+5*Good(p)):0;
                n=n*(100-v.GuardCut)/100;
            }
        }
        if(Talent(t,53) && ArenaRoll(t,Has(t,3195)?100:50))n/=2;
        if(Talent(t,44))n-=40+15*v.DragonSoul;
        if(Talent(t,37))
        {
            if(power)
            {
                int kind=catalog.Skill((uint)Fx(p).LastSkill)?.DamageType??0;
                v.ShellCut=kind==v.ShellType?Math.Min(60,v.ShellCut+10):0;v.ShellType=kind;
            }
            n-=40+v.ShellCut;
        }
        if(Has(t,3598))
        {
            if(t.Index>3)n-=n>(t.MaxHp-t.Hp)/2?Math.Min(200,50+(t.MaxHp-t.Hp)/2):40;
            else if(power)n=n*(75-5*a.Chain)/100;
        }
        if(QiUser(t))n=n*(100-Math.Max(t.Shield>0?50:0,v.QiCut))/100;
        if(!self && a.Pierced){if(!power)n-=QiUser(t)?40:20;else if(Fx(p).Critical)n/=2;}
        if(!power && b.Pierced)n+=QiUser(p)?40:20;
        if(!power && Has(t,3240))n-=80;
        if(Has(t,2969)){v.Saved=n/4;n-=v.Saved;}
        if(Has(t,2570) && v.Hits==0 && !v.WingHealUsed)
        {
            // A reversed heal can deal damage before LadderReceived increments Hits.
            v.WingHealUsed=true;
            Heal(t,v.WingCap==200?100:80);
        }
        if(!power && Has(t,3044) && Field==19)n-=50;
        if(!self)n-=v.MistCut;
        // 迷宫行动扣血独立于技能伤害。诺格佩勒在迷宫中也扣足 80。
        if(!fieldTick && Talent(t,34) && !(power && element==19))n-=40+(Has(t,2682)?15*Mind(t):0);
        if(Talent(t,31))
        {
            if(v.Odd){n=n*Math.Min(80,40+10*v.Reduction)/100;v.Reduction=Math.Min(8,v.Reduction+1);}
        }
        if(!self && a.Visit.SuppressLeft>0 && a.Visit.Suppress==Fx(p).LastActive)n=n*(100-a.Visit.SuppressBy)/100;
        if(b.Rewound)n=n*5/4;
        if(b.Curse)n=n*5/4;
        if(!self && v.FirstGuard)n/=2;
        if(v.Armor>0)n=n*(100-Math.Min(80,30*v.Armor))/100;
        if(Has(t,3807))n=n*(t.Hp*2<=t.MaxHp?60:75)/100;
        if(power && Rewinds(t)>0)n=n*(100-15*Rewinds(t))/100;
        if(!power && Has(t,3673) && v.PowerCast)n=n*55/100;
        if(!power && Has(t,3489) && element!=20)n-=Math.Min(100,60+10*v.Hits);
        if(!power && Has(t,3383))n-=30;
        if(Has(t,3225))n-=50;
        if(Has(t,3938))n-=70+10*Kinds(t);
        if(Talent(t,76) && v.Count<2)n-=30+20*Team(t==Mine).Count(q=>q.Died && Math.Abs(q.Index-t.Index)==1);
        if(Carries(t,3642))
        {
            n-=50+10*b.Souls;
        }
        bool control=Fx(t).BoundTurns>0 || Fx(t).ControlLeft>0 || Fx(t).Confused>0 || Fx(t).Paralyzed || t.Buffs.Any(x=>BuffNames.IsControl(x.Id));
        if(Talent(t,68) && control)n/=2;
        if(Carries(t,3665) && !control)n-=Math.Min(120,60+10*Best(p)-10*Math.Min(0,t.Stages.Min()));
        if(Has(t,3497))
        {
            int count=Good(t);
            if(!power && n>30+10*count)n-=45+15*count;
        }
        n=LadderLimit(t,n,power,element,rel);
        if(Talent(t,36))
        {
            int saved=n*DeerReduction(b.Spirit,v.Hits+1)/100;
            b.Aura=Math.Clamp(b.Aura+saved,0,Math.Min(650,(int)t.MaxHp));n-=saved;
            if(!b.Spirit && n>=t.Hp+t.Shield)
            {
                int spend=Math.Min(b.Aura,n);b.Aura-=spend;n-=spend;b.Spirit=true;v.Burst=true;
                if(n==0)
                {
                    v.Hits++;v.Burst=false;t.DeerMarker=b.Aura/100;DeerRestore(t);return 0;
                }
            }
        }
        if(Talent(t,34) && !b.Revived && n>=t.Hp+t.Shield)
        {
            b.Revived=true;v.Safe=true;t.Hp=t.MaxHp;
            t.Buffs.RemoveAll(x=>BuffNames.IsControl(x.Id));
            ref var fx=ref Fx(t);
            fx.ControlLeft=fx.BoundTurns=fx.Confused=0;fx.Paralyzed=false;
            if(Array.IndexOf(t.SkillIds,(ushort)2682) is >=0 and var slot)
                t.SetKnownPp(slot,(byte)Math.Min(4,t.MaxHp%10));
            return 0;
        }
        if(b.Link>0 && n>0)
        {
            var other=Team(t!=Mine).Find(q=>q.SimulationSlot==Fx(t).Ladder.Link-1);
            if(other is {Died:false}){int loss=Math.Min(other.Hp,n/5);other.Hp-=(ushort)loss;n-=loss;}
        }
        if(Talent(t,27) && ClawEffects.Exhausted(t) && !Has(t,2564) && b.MirrorPool>0 && b.Rebirth<3)
        {v.Safe=true;n=t.Hp+t.Shield;}
        if(Carries(t,3910) && n>=t.Hp+t.Shield && !b.Revived && Team(t==Mine).Find(q=>q!=t && !q.Died && Fx(q).Ladder.Shadow) is {} sacrifice)
        {
            sacrifice.Hp=0;
            v.Safe=true;b.Revived=true;t.Hp=t.MaxHp;
            // The sacrifice receipt grants the same magic stage as a fallen active shadow.
            if(Talent(t,127)){Mana(t);Up(t,2);}
            return 0;
        }
        return Math.Max(1,n);
    }
    private int LadderLimit(SpiritState t,int incoming,bool power,int element,int relation)
    {
        if(incoming<=t.Shield)return incoming;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref b.Visit;
        int shield=t.Shield,hpDamage=incoming-shield;
        if(Has(t,2570))hpDamage=Math.Min(hpDamage,v.WingCap>0?v.WingCap:220);
        if(Sea(t) && element!=21 && hpDamage>200)
        {
            SeaRage(t,hpDamage-200);hpDamage=200;
            if(Talent(t,48))SeaMomentum(t);
        }
        if(v.Cap>0)hpDamage=Math.Min(hpDamage,v.Ceiling);
        if(Has(t,1838) || v.Protect>0)hpDamage=Math.Min(hpDamage,150);
        if(Has(t,2330))hpDamage=Math.Min(hpDamage,200);
        if(Talent(t,31) && !v.Odd && hpDamage>120*(1+v.Limit))
        {hpDamage=120*(1+v.Limit);v.Limit=Math.Min(3,v.Limit+1);}
        if(relation>0 && Carries(t,3642))hpDamage=Math.Min(hpDamage,t.MaxHp*(60-5*b.Souls)/100);
        if(Has(t,3497))hpDamage=Math.Min(hpDamage,Math.Max(150,t.MaxHp*(25+5*Good(t))/100));
        if(power && FlowerUser(t) && Field!=16)hpDamage=Math.Min(hpDamage,t.MaxHp*(30+5*b.Flowers)/100);
        if(b.Ash>0 && hpDamage>Math.Max(110,t.Hp/4))
        {
            hpDamage=Math.Max(110,t.Hp/4);
            if(!v.Capped){v.Capped=true;b.Ash=Math.Max(0,b.Ash-2);Heal(t,b.Ash);}
        }
        return shield+hpDamage;
    }
    internal static int DeerReduction(bool spirit,int count) =>
        spirit?Math.Max(20,70-20*count):Math.Min(50,20*count);
    private void DeerRestore(SpiritState p)
    {
        if(!p.Died)Heal(p,p.Hp*10>7*p.MaxHp?50:p.MaxHp*7/10-p.Hp);
    }
    private void LadderReceived(SpiritState p,SpiritState t,int lost,int absorbed,bool power,bool self)
    {
        ref var a=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        v.Hits++;
        if(!power && lost>0)v.MilkFixedHits++;
        if(!self && absorbed>0 && t.Shield==0 && Talent(p,46) && !Fx(p).Ladder.Visit.Follow)SeaMomentum(p);
        if(v.ResetPair && !self && power){Clear(t,true);Clear(p,true);}
        if(absorbed>0 && t.Shield==0 && v.Turtle>0 && !t.Died)
            Heal(t,(t.MaxHp-t.Hp)/10+10*(catalog.Skill((uint)Fx(p).LastActive)?.PpMax??0));
        if(v.Saved>0)
        {
            int heal=v.Saved;v.Saved=0;
            foreach(var q in Team(t==Mine))Heal(q,Element(q,15)?heal:heal*7/10);
        }
        if(!self){v.PowerHurt|=power;v.FixedHurt|=!power;}
        if(Talent(t,92) && lost>0 && t.Hp*2<t.MaxHp && !v.Burst){v.Safe=v.Burst=true;}
        if(Talent(t,33) && absorbed>0 && t.Shield==0 && Fx(p).LastActive>0)
            SplashHighest(p,Math.Min(80,8*(catalog.Skill((uint)Fx(p).LastActive)?.PpMax??0)));
        if(Talent(t,36))
        {
            t.DeerMarker=a.Aura/100;
            if(v.Burst){v.Burst=false;DeerRestore(t);}
        }
        if(power && !self && Talent(t,76))
        {
            a.Fighting=Math.Min(100,a.Fighting+10*Team(t==Mine).Count(q=>Math.Abs(q.Index-t.Index)==1));
            LionLoss(t);
        }
        if(power && v.Storm && PpOf(t,2415)<=7 && PpOf(t,2412)<=2)Slot(t,2412,1);
        if(!self && power && v.Counter>0)Damage(p,lost+absorbed);
        if(!self && power && v.Reflect)Damage(p,(lost+absorbed)*3/10);
        if(!t.Died)return;
        if(MoonTalent(t) && !a.Revived){MoonRebirth(t);return;}
        if(Talent(t,27) && a.MirrorPool>0 && a.Rebirth<3)
        {
            int heal=a.MirrorPool;a.MirrorPool=0;a.Rebirth++;t.Hp=1;ClearAbnormal(t);
            Heal(t,heal);a.MirrorPool=0;OtherPp(t,0,3-a.Rebirth);return;
        }
        if(Has(t,3241))Damage(p,v.Raw);
        if(v.DeathSlow)Fx(p).PriorityPenalty+=2;
        if(a.BlessLeft>0 && Carries(t,1750))foreach(var q in Team(t==Mine))Fx(q).Ladder.BlessLeft=-1;
        if(a.Shadow)foreach(var q in Team(t==Mine))if(!q.Died && Talent(q,127)){Mana(q);Up(q,2);}
        if(Carries(t,3673))Fx(p).Ladder.Curse=true;
        if(Carries(t,3807))Damage(p,t.MaxHp*(15+5*a.Collections)/100);
        if(Talent(t,68) && t.Buffs.Count>0)
        {
            int max=t.SkillIds.Sum(x=>(int)(catalog.Skill(x)?.PpMax??0));
            Damage(p,t.SkillIds.Sum(x=>(int)(catalog.Skill(x)?.PowerValue??0))*TotalPp(t)/Math.Max(1,max));
        }
    }
    private void LadderHeal(SpiritState p,ref int amount,ref double rate)
    {
        ref var a=ref Fx(p).Ladder;
        bool active=p==Mine || p==Rival;
        // Stacks within a single effect add. Independent effects multiply.
        rate*=1+.05*a.Flowers;
        if(active && a.Bud>1)rate*=1+.05*(a.Bud-1);
        if(Carries(p,3497))rate*=1+.05*a.Chorus;
        if(Carries(p,3665))rate*=1+.01*a.Lies;
        rate*=1+.05*a.Refractions;
        if(a.Visit.ShadowCut>0)amount=Math.Max(1,amount-60);
        if(a.Visit.MoonCut>0)rate*=1-.1*a.Visit.MoonCut;
        if(a.Visit.MoonHealCut>0)amount=Math.Max(1,amount-50);
        if(a.Visit.MoonHeavyCut==1)amount=Math.Max(1,amount-100);
        if(a.Visit.HalfRecovery>0)rate*=.5;
        if(active && QiUser(p))rate*=1+.05*a.Qi;
        if(a.Link>0)rate*=.8;
        if(a.Visit.IceTier>=12)rate*=1.2;
        if(a.Visit.Quarter>0)rate*=.75;
        if(!active)return;
        var t=p==Mine?Rival:Mine;
        ref var v=ref Fx(t).Ladder.Visit;
        if(QiUser(t))rate*=1-.05*a.Embedded;
        if(Has(p,3267))rate=Math.Max(1,rate);
        if(Talent(p,92))rate*=1+.05*v.Light;
        if(Has(t,2855) && Fx(t).Lucifer.ActedFirst)rate*=.7;
        if(v.FireCut>0)rate*=1-v.FireCut*.01;
        if(a.Visit.Cut>0)amount=Math.Max(1,amount-50);
        else if(a.Visit.Weaken)amount=Math.Max(0,amount-50);
    }
    private void LadderPowerEnd(SpiritState p,SpiritState t,int relation,int hit)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder.Visit;
        if(a.Visit.MoonCast && a.Visit.PowerCast && !a.Visit.Follow && !p.Died)MoonPowerEnd(p,t);
        if(a.Visit.Echo && !a.Visit.Follow){a.Visit.Echo=false;Damage(t,Math.Min(200,hit*3/5));}
        if(Talent(p,44) && p.Hp*2<=p.MaxHp && !a.Visit.Follow)
        {Damage(t,hit*3/10);Shield(p,hit*3/10,ShieldMode.Stack,150);}
        if(Fx(p).RepeatId==2865 && Fx(p).RepeatLeft>0)Shield(p,5*Fx(t).Ladder.StarGrid,ShieldMode.Stack);
        if(hit>0 && relation<0 && Talent(p,98))a.Chorus=Math.Min(4,a.Chorus+1);
        if(Talent(p,36) && !a.Visit.Follow)Heal(p,Math.Min(180,hit*a.Aura/1000));
        if(hit>0 && Talent(p,45) && Fx(t).Ladder.Torn)Heal(p,25);
        if(Talent(p,92) && a.Visit.PowerCast && !a.Visit.Follow && b.Light>=3)
        {
            b.Light=0;int n=Math.Min(150,(t.MaxHp-t.Hp)/4);
            Damage(t,n);Shield(p,n,ShieldMode.Stack,200);
        }
    }
}
