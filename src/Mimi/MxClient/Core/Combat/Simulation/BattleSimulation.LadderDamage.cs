using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static int SoulFlatReduction(int souls)=>50+10*souls;

    private int SoulPowerPercent(SpiritState p) =>
        Fx(p).Ladder.Visit is {Mode:1,PowerCast:true,Follow:false}
            ?115+5*p.SkillIds.Count(x=>Attack(x)):100;

    private void LadderPower(SpiritState p,SpiritState t,CombatSkill m,int rel,int stat,ref int atk,ref int def,
        ref int stage,ref int guard,ref int bonus,ref double rate)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        bool active=!v.Follow;
        if(active && v.MoonCast)bonus+=v.MoonBonus+40*v.MoonBoost;
        if(active && a.Photos.Full && a.Photos.Ghosts>0)bonus+=100;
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
        if(Has(p,1584))rate*=1.5;
        if(v.Rest>0)rate*=1+Math.Min(3,Positive(p))*.1;
        if(b.Visit.Rest>0)rate*=1-Math.Min(3,Positive(t))*.1;
        if(v.Penetrate>0)def=def*9/10;
        if(b.Rebirth>0)def=def*(10-b.Rebirth)/10;
        if(b.Visit.Half)rate*=.5;
        if(Has(p,2564))rate*=1+.05*Team(p==Mine).Count(q=>Team(p!=Mine).Exists(r=>r.Id==q.Id));
        if(b.Visit.IceTier>0)def+=80+20*b.Visit.IceTier;
        if(stat==2)atk+=FrostMagicBonus(p);
        if(Has(t,3997) && rel>0)bonus-=Math.Min(40,10*Team(t==Mine).Count(q=>q!=t && Element(q,6)));
        if(a.BlessThrough>State.Round && a.Bless>0)rate*=1+a.Bless*.002;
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
            // 同次出招才由狩猎补满的共鸣仍结算溢出及消耗，暂按未预先满层计算虚拟物攻。
            if(active && v.Full && v.FullBeforeHunt && stat==0)stage=Math.Min(3,stage+1);
            v.Resisted=rel<0;
        }
        if(active && v.NextEffective && rel>0){rate*=1.25;v.NextEffective=false;}
        if(active && v.Ignore && stat==2)guard=Math.Min(0,guard);
        if(stat==0 && (active && v.FirstPower || m.Id==3384 && Angel(p)))guard=-1;
        if(Talent(p,99))
        {
            // 224629 R11、12、39 的翠芽续段暂按真实魔攻结算，保留末段置1及已采目标威力加成。
            // 和生息通用描述有差异，待其他芬芳续段录像复核。主动技能照常享受虚拟魔攻。
            if(stat==2 && a.Flowers>0 && Field==16 && (active || m.Id!=3491))stage=Math.Min(6,stage+1);
            if(b.Bud<0)bonus+=Math.Min(60,10+15*Good(t));
        }
        if(v.Mode==2 && !SalemGuarded(t))rate*=.8-.1*p.SkillIds.Count(x=>x!=0 && !Attack(x));
        if(v.FireTurns>0)bonus+=v.FirePower+5*(Positive(p)+Negative(p)+Positive(t)+Negative(t));
        if(active)
        {
            if(Talent(p,92) && v.PowerCast && !v.ShieldSpent && p.Shield>0)
            {
                p.Shield=Math.Max(0,p.Shield-40);
                bonus+=40;v.ShieldSpent=true;
            }
            // 掠魂在暴击取整后单独结算游灵，保留吸取精力所需的原值。
            if(v.Mode==1 && m.Id!=2365)rate*=SoulPowerPercent(p)/100.0;
            bonus+=v.Bonus+15*v.Overflow+30*a.Refractions+Math.Min(80,30*v.Edge);
            if(v.Boost>0)bonus+=30;
            if(Has(p,3383))bonus+=30;
            if(v.Charged)rate*=1.5;
            if(Has(p,3938) && m.Property!=18)rate*=1.2;
            if(Talent(p,36))bonus+=Math.Min(150,a.Aura/4);
            if(Talent(p,76))
            {
                rate*=LionPowerRate(p);
                if(v.LionPhysical && m.DamageType==1)stage=Math.Max(0,p.Stages.Max());
            }
        }
        if(Talent(p,23))stage=Math.Min(3,1+Empty(p)+Empty(t));
        if(Has(t,3225))def+=Stat(t,0)*3/10;
        if(b.Visit.Armor>0)def=Math.Max(1,def*(100-Math.Min(80,30*b.Visit.Armor))/100);
        if(Talent(t,121) && b.Visit.ChangeCast || Has(t,3938) && rel>0 && !AttrChart.IsGod(m.Property))stage=Math.Min(0,stage);
    }
    private int LadderDamage(SpiritState p,SpiritState t,int n,bool power,int element,int rel,bool self,bool fieldTick,bool shieldParry)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref b.Visit;
        if(v.Safe || v.Hide && !self)return 0;
        if(power && Has(t,3263))
        {
            n-=Math.Min(150,50+v.SpringFixed);
            if(n<=0)return 0;
        }
        bool photoGuard=v.PhotoGuard && Has(t,3968) && n>0 && !v.PhotoHealing;
        if(photoGuard)
        {
            // 揭幕倒疗造成的嵌套伤害不能再次触发同一笔受击回血。
            v.PhotoHealing=true;
            Heal(t,40);
            v.PhotoHealing=false;
        }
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
            if(!power && Field==18 && (Carries(p,3807) || Carries(t,3807)))
                n+=30+5*(Carries(p,3807)?a.Collections:b.Collections);
            if(power && Talent(t,127) && b.Awake)
            {
                // 魔能 amplifies the direct hit, not the HP paid by the neighbours.
                int transferBase=a.Visit.Charged && !a.Visit.Follow?n*2/3:n;
                // 20:15 R10~13：相邻转伤基数不包含攻击方鏖斗的主动增幅。
                if(Talent(p,76) && !a.Visit.Follow)transferBase=(int)Math.Round(transferBase/LionPowerRate(p));
                // 相邻队友承担的伤害同样受到魔能初现的属性减伤。
                if(Has(t,3910))transferBase=transferBase*(100-PandoraGuardCut(p,element))/100;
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
                if(power)v.GuardCut=PandoraGuardCut(p,element);
                n=n*(100-v.GuardCut)/100;
            }
        }
        if(Talent(t,53) && ArenaRoll(t,Has(t,3195)?100:50,RollKind.Guard))n/=2;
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
        if(!self && a.Pierced && power && Fx(p).Critical)n/=2;
        if(!power && Has(t,3240))n-=80;
        if(Has(t,2969)){v.Saved=n/4;n-=v.Saved;}
        if(Has(t,2570) && v.Hits==0 && !v.WingHealUsed)
        {
            // A reversed heal can deal damage before LadderReceived increments Hits.
            v.WingHealUsed=true;
            Heal(t,v.WingCap==200?100:80);
        }
        // R41 织梦迷魂：先应用游灵的输出修正，再扣构图的固定减免。
        if(photoGuard && !power)n=Math.Max(1,n-40);
        if(!power && Has(t,3044) && Field==19)n-=50;
        if(!self && n>0 && v.MistCut>0)n=Math.Max(1,n-v.MistCut);
        // 迷宫行动扣血独立于技能伤害。诺格佩勒在迷宫中也扣足 80。
        if(!fieldTick && Talent(t,34) && !(power && element==19))n-=40+(Has(t,2682)?15*Mind(t):0);
        if(Talent(t,31) && v.Odd && n>0)
        {
            n=Carries(t,1571)?n-Math.Max(0,75-15*v.Reduction):n*Math.Min(80,40+10*v.Reduction)/100;
            // 16:10 R3 星河全盾接电浆雨反弹23，R4 动合吸125只扣63，符合此前仅受击一次。
            // 暂按全盾反弹享受减伤但不累进，保留穿盾及其他反伤的原判定。
            // 12:53 R2～4 迷宫行动扣血连续为40，享受减伤但不增加机甲受击数。
            if(!shieldParry && !fieldTick)v.Reduction=Math.Min(8,v.Reduction+1);
            if(n<=0)return 0;
        }
        if(!self && a.Visit.SuppressLeft>0 && a.Visit.Suppress==Fx(p).LastActive)n=n*(100-a.Visit.SuppressBy)/100;
        if(b.Rewound)n=n*5/4;
        if(b.Curse)n=n*5/4;
        if(!self && v.FirstGuard)n/=2;
        if(v.Armor>0)n=n*(100-Math.Min(80,30*v.Armor))/100;
        if(Has(t,3807))n=n*(t.Hp*2<=t.MaxHp?60:75)/100;
        if(power && Rewinds(t)>0)n=n*(100-15*Rewinds(t))/100;
        if(!power && Has(t,3673) && v.PowerCast)n=n*55/100;
        // 瑰姿沐兰计入本段，首段减70，威力伤害后的第二段减80。
        if(!power && Has(t,3489) && element!=20)n-=Math.Min(100,70+10*v.Hits);
        if(!power && Has(t,3383))n-=30;
        if(Has(t,3225))n-=50;
        if(Has(t,3938))n-=70+10*Kinds(t);
        if(Talent(t,76) && v.Count<2)n-=30+20*Team(t==Mine).Count(q=>q.Died && Math.Abs(q.Index-t.Index)==1);
        if(Carries(t,3642))
        {
            n-=SoulFlatReduction(b.Souls);
        }
        bool control=Fx(t).BoundTurns>0 || Fx(t).ControlLeft>0 || Fx(t).Confused>0 || Fx(t).Paralyzed || t.Buffs.Any(x=>BuffNames.IsControl(x.Id));
        if(Talent(t,68) && control)n/=2;
        if(Carries(t,3665) && !control)n-=Math.Min(120,60+10*Best(p)-10*Math.Min(0,t.Stages.Min()));
        if(Has(t,3497))
        {
            int count=Good(t);
            if(!power && n>30+10*count)n-=45+15*count;
        }
        // 寸劲加伤在浮影的单段减免后追加，短段不会因为这笔加伤而跨过减免门槛。
        if(!self && !power && b.Pierced)n+=QiUser(p)?40:20;
        n=LadderLimit(t,n,power,element,rel);
        if(Talent(t,36))
        {
            n=DeerHit(n,b.Aura/100,b.Spirit,v.Hits+1,out int saved);
            b.Aura=Math.Clamp(b.Aura+saved,0,Math.Min(650,(int)t.MaxHp));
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
            fx.ControlLeft=fx.BoundTurns=fx.Confused=0;fx.Paralyzed=fx.DeepSleep=false;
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
            // 13:06 R13 宣叙凝华减疗后回复500/667，同一回合的萦空咏叹仍能造成伤害。
            b.Revived=true;
            Heal(t,t.MaxHp);
            // The sacrifice receipt grants the same magic stage as a fallen active shadow.
            if(Talent(t,127)){Mana(t);Up(t,2);}
            return 0;
        }
        return Math.Max(1,n);
    }
    private static int PandoraGuardCut(SpiritState p,int element) =>
        element==12?Math.Min(80,50+10*Good(p)):AttrChart.IsGod(element)?Math.Min(60,25+5*Good(p)):0;

    private int LadderLimit(SpiritState t,int incoming,bool power,int element,int relation)
    {
        if(incoming<=t.Shield)return incoming;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref b.Visit;
        int shield=t.Shield,hpDamage=incoming-shield;
        if(v.GrassLimitThrough>State.Round && v.GrassLimit>0)hpDamage=Math.Min(hpDamage,v.GrassLimit);
        if(Carries(t,3968))hpDamage=Math.Min(hpDamage,200);
        if(Has(t,2570))hpDamage=Math.Min(hpDamage,v.WingCap>0?v.WingCap:220);
        if(Sea(t) && element!=21 && hpDamage>200)
        {
            SeaRage(t,hpDamage-200);hpDamage=200;
            if(Talent(t,48))SeaMomentum(t);
        }
        if(v.Cap>0)hpDamage=Math.Min(hpDamage,v.Ceiling);
        if(Has(t,1838) || v.Protect>0)hpDamage=Math.Min(hpDamage,150);
        if(Has(t,2330))hpDamage=Math.Min(hpDamage,200);
        if(Talent(t,31) && !v.Odd && hpDamage>MachineShellLimit(t,v.Limit))
        {hpDamage=MachineShellLimit(t,v.Limit);v.Limit=Math.Min(3,v.Limit+1);}
        if(relation>0 && Carries(t,3642))hpDamage=Math.Min(hpDamage,t.MaxHp*(60-5*b.Souls)/100);
        if(Has(t,3497))hpDamage=Math.Min(hpDamage,Math.Max(150,t.MaxHp*(25+5*Good(t))/100));
        if(power && FlowerUser(t) && Field!=16)hpDamage=Math.Min(hpDamage,t.MaxHp*(30+5*b.Flowers)/100);
        if(b.Ash>0 && hpDamage>Math.Max(110,t.Hp/4))
        {
            hpDamage=Math.Max(110,t.Hp/4);
            if(!v.Capped){v.Capped=v.RuinHealPending=true;b.Ash=Math.Max(0,b.Ash-2);}
        }
        return shield+hpDamage;
    }
    internal static int DeerReduction(bool spirit,int count) =>
        spirit?Math.Max(20,70-20*count):Math.Min(50,20*count);

    // 203905 实战反推：通灵后 6 点标记，R28 自伤 93→43，R31 自伤 120→57，
    // R33 第三段 9999→7994。先扣标记再向下取整，不能把标记再送进普通护盾扣一次。
    internal static int DeerHit(int incoming,int marker,bool spirit,int hitNumber,out int saved)
    {
        int basis=Math.Max(0,incoming-marker);
        int loss=Math.Max(1,basis*(100-DeerReduction(spirit,hitNumber))/100);
        saved=Math.Max(0,basis-loss);
        return loss;
    }

    internal static (int Min,int Max) DeerSavedRange(int loss,int reduction)
    {
        int keep=100-reduction;
        int min=loss<=1?0:(loss*100+keep-1)/keep-loss;
        int max=((loss+1)*100-1)/keep-loss;
        return (min,max);
    }
    private void DeerRestore(SpiritState p)
    {
        if(p.Died)return;
        p.FieldStatusKnown=true;
        p.ImmuneStatus=32768;
        Heal(p,p.Hp*10>7*p.MaxHp?50:p.MaxHp*7/10-p.Hp);
    }
    private void LadderReceived(SpiritState p,SpiritState t,int lost,int absorbed,bool power,bool self,int powerSkill,int incoming,int element)
    {
        ref var a=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        v.Hits++;
        if(v.RuinHealPending)
        {
            v.RuinHealPending=false;
            if(!t.Died && a.Ash>0)Heal(t,a.Ash);
        }
        v.DragonIncoming+=lost+absorbed;
        if(Has(t,3263))
        {
            if(!power && lost+absorbed>0)v.SpringFixed=lost+absorbed;
            if(t.Died && !self)p.Stages[0]=p.Stages[2]=-2;
        }
        if(!self && power && lost+absorbed>0 && Field==10 && Element(t,15) && v.DragonDrainRound!=State.Round+1)
        {
            v.DragonDrainRound=State.Round+1;
            if(Element(p,15))Slot(p,powerSkill>0?powerSkill:Fx(p).LastSkill,-1);
            else foreach(var id in p.SkillIds)if(Attack(id))Slot(p,id,-1);
        }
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
        if(!self && Talent(t,33) && absorbed>0 && t.Shield==0 && Fx(p).LastActive>0)
        {
            int retaliation=Math.Min(80,8*(catalog.Skill((uint)Fx(p).LastActive)?.PpMax??0));
            Damage(p,retaliation);
            SplashHighest(p,retaliation);
        }
        if(Talent(t,36))
        {
            t.DeerMarker=a.Aura/100;
            if(v.Burst){v.Burst=false;DeerRestore(t);}
        }
        // 204024 R4：扬灵后带出的平波击倒狂狮，两个相邻位仍各扣50。
        // 主动威力段直接击倒时仍不触发，固伤也不触发。
        if(power && !self && Talent(t,76) &&
            (!t.Died || Fx(p).Ladder.Visit.Follow || Fx(p).Duel.Repeat))
        {
            a.Fighting=Math.Min(100,a.Fighting+10*Team(t==Mine).Count(q=>Math.Abs(q.Index-t.Index)==1));
            LionLoss(t);
        }
        if(power && v.Storm && PpOf(t,2415)<=7 && PpOf(t,2412)<=2)Slot(t,2412,1);
        if(!self && power && v.Counter>0)Damage(p,lost+absorbed);
        // 反弹取龙魂减免前的威力并保留来招属性。224629 中神草续段的反伤穿过瑰姿沐兰。
        if(!self && power && State.CombatType!=2 && !v.DragonReflectSpent &&
            v.DragonArmorRound>0 && State.Round<=v.DragonArmorRound+1)
        {
            // 224629 R3、R4 先回66再反伤，带出的翠芽不会再回一次。
            FragranceHeal(p);
            Damage(p,incoming,element:element,rated:true);
        }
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
        if(a.BlessThrough>State.Round && Carries(t,1750))ExtendBlessing(t,State.Round+1);
        if(a.Shadow)foreach(var q in Team(t==Mine))if(!q.Died && Talent(q,127)){Mana(q);Up(q,2);}
        if(Carries(t,3673))Fx(p).Ladder.Curse=true;
        if(Carries(t,3807))Damage(p,t.MaxHp*(15+5*a.Collections)/100);
        if(Talent(t,68) && t.Buffs.Count>0)
        {
            int max=t.SkillIds.Sum(x=>(int)(catalog.Skill(x)?.PpMax??0));
            Damage(p,t.SkillIds.Sum(x=>(int)(catalog.Skill(x)?.PowerValue??0))*TotalPp(t)/Math.Max(1,max));
        }
    }
    private void LadderHeal(SpiritState p,ref int amount,ref double rate,bool resistCut)
    {
        ref var a=ref Fx(p).Ladder;
        bool active=p==Mine || p==Rival;
        // Stacks within a single effect add. Independent effects multiply.
        rate*=1+.05*a.Flowers;
        // R48 场下姝绒收到黯月凝风166，与其他队友相同，5张残影不额外增疗。
        if(active && a.Photos.Ghosts>0 && Carries(p,3968))rate*=1+.02*a.Photos.Ghosts;
        if(!resistCut && active && Fx(p==Mine?Rival:Mine).Ladder.Visit.PhotoCut)rate*=.6;
        if(active && a.Bud>1)rate*=1+.05*(a.Bud-1);
        if(active && Carries(p,3497))rate*=1+.05*a.Chorus;
        if(Carries(p,3665))rate*=1+.01*a.Lies;
        // 18:18 R32、44 三次折射时面板增疗130%，一啸的100回复实为130。
        rate*=1+.1*a.Refractions;
        if(!resistCut && a.Visit.ShadowCut>0)amount=Math.Max(1,amount-60);
        if(!resistCut && a.Visit.LionHealCut)rate*=.85;
        if(!resistCut && a.Visit.MoonCut>0)rate*=1-.1*a.Visit.MoonCut;
        if(!resistCut && a.Visit.MoonHealCut>0)amount=Math.Max(1,amount-50);
        if(!resistCut && a.Visit.MoonHeavyCut==1)amount=Math.Max(1,amount-100);
        if(!resistCut && a.Visit.HalfRecovery>0)rate*=.5;
        if(active && QiUser(p))rate*=1+.05*a.Qi;
        if(!resistCut && a.Link>0)rate*=.8;
        if(a.Visit.IceTier>=12)rate*=1.2;
        if(!resistCut && a.Visit.Quarter>0)rate*=.75;
        if(!active)return;
        var t=p==Mine?Rival:Mine;
        ref var v=ref Fx(t).Ladder.Visit;
        if(!resistCut && QiUser(t))rate*=1-.05*a.Embedded;
        if(Has(p,3267))rate=Math.Max(1,rate);
        if(Talent(p,92))rate*=1+.05*v.Light;
        // 20:39 R25 鹿先动，R26 萌少先出游灵惊魂仍只回 240，而非 343。
        if(!resistCut && Has(t,2855) && v.DeerCutThrough>State.Round)rate*=.7;
        if(!resistCut && v.FireCut>0)rate*=1-v.FireCut*.01;
        if(!resistCut && a.Visit.Cut>0)amount=Math.Max(1,amount-50);
        else if(!resistCut && a.Visit.Weaken)amount=Math.Max(0,amount-50);
    }
    private void LadderPowerEnd(SpiritState p,SpiritState t,int relation,int hit,bool hurtHp,CombatSkill move,int raw)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder.Visit;
        if(a.Visit.MoonCast && a.Visit.PowerCast && !a.Visit.Follow && !p.Died)MoonPowerEnd(p,t);
        if(a.Visit.Echo && !a.Visit.Follow){a.Visit.Echo=false;Damage(t,Math.Min(200,hit*3/5));}
        if(Talent(p,33) && !a.Visit.Follow && hit>0 && relation>0)a.Visit.RuinEffective=true;
        if(Fx(p).RepeatId==2865 && Fx(p).RepeatLeft>0)Shield(p,5*Fx(t).Ladder.StarGrid,ShieldMode.Stack);
        if((hurtHp || !a.Visit.Follow && hit>0) && relation<0 && Talent(p,98))a.Chorus=Math.Min(4,a.Chorus+1);
        if(Talent(p,36) && !a.Visit.Follow && hit>0)
        {
            // R16 通灵前是限伤200回130；R24通灵后前台133，按减免前约213回138。
            int basis=a.Spirit && move.Id is 2857 or 2858?raw:hit;
            Heal(p,Math.Min(180,basis*a.Aura/1000));
        }
        if(hit>0 && Talent(p,45) && Fx(t).Ladder.Torn)Heal(p,25);
        if(Talent(p,92) && a.Visit.PowerCast && !a.Visit.Follow && b.Light>=3)
        {
            b.Light=0;int n=Math.Min(150,(t.MaxHp-t.Hp)/4);
            Damage(t,n);Shield(p,n,ShieldMode.Stack,200);
        }
    }
}
