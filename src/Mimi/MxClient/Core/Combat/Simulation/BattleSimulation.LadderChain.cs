using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool QiUser(SpiritState p)=>Talent(p,78)||Talent(p,79);
    private void LinkStrike(SpiritState t,SpiritState center,int n)
    {
        foreach(var q in Team(t==Mine))if(!q.Died && Math.Abs(q.Index-center.Index)<=1)
        {
            if(q==t)Damage(t,n);
            else q.Hp-=(ushort)Math.Min(q.Hp,n);
        }
    }
    private void BeginChain(SpiritState p,SpiritState t,CombatSkill m,bool power)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        v.Doubled=v.DoubleNext;v.DoubleNext=false;
        if(power && Carries(p,3674)){v.Bonus+=v.Pending;v.Pending=0;}
        if(Talent(p,101))
        {
            if(power)b.Chain=Math.Min(6,1+b.Chain);
            if(m.DamageType==2)Damage(p,p.MaxHp/5,self:true,nonlethal:true);
        }
        if(power && QiUser(p) && m.Id!=3270)ApplyQiStrike(p,t,m);
    }
    private int QiExtraTurns(bool mine)=>
        GangQiPolicy.QiYunLength(Team(!mine).Sum(q=>Fx(q).Ladder.Embedded))-1;

    private void ApplyQiStrike(SpiritState p,SpiritState t,CombatSkill m)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        // 同属性直接打入，不消耗此前该攻击者对这个目标的奇数次进度。
        int bit=1<<p.Index;
        if(catalog.Spirit(t.Id)?.Features.Take(2).Any(attr=>GangQiPolicy.SameElement(m.Property,attr))!=true)
        {
            b.QiHits^=bit;
            if((b.QiHits&bit)!=0)return;
        }
        if(!GangQiPolicy.CanApply(a.Qi,b.Embedded,GangQiPolicy.CapForTalent(p.TalentId)))return;
        a.Qi--;b.Embedded++;b.Pierced=Talent(p,79);
    }
    private void RecoverQi(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        a.Qi=Math.Min(6,a.Qi+b.Embedded);b.Embedded=0;
    }
    private void EndChain(SpiritState p,SpiritState t,CombatSkill m)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        v.Doubled=false;
        if(Talent(p,101))
        {
            if(v.ChangeCast && m.Id==p.SkillIds[0])
            {
                int n=StageTotal(p);Clear(p,true,true);b.Chain=Math.Min(6,b.Chain+1+n);
            }
            if(!p.Died && !HealingBlocked(p))p.Hp=(ushort)Math.Min(p.MaxHp,p.Hp+b.Chain);
        }
        if(v.Turtle>0)Damage(t,p.Shield);
        if(Talent(p,44))
        {
            if(m.DamageType==3)v.DragonSoul=Math.Min(5,v.DragonSoul+DragonSoulGain(Fx(p).LastMartialPriority));
            else if(v.PowerCast)
            {
                DragonPowerCast(p);
                v.DragonHalfPower=false;
            }
        }
        if(QiUser(p) && b.Embedded>0 && v.PowerCast)
        {
            v.LateImmune=true;
            if(Talent(p,78) && b.Embedded>=2)Heal(p,40);
            if(t.Died)RecoverQi(p,t);
        }
    }

    private static int DragonSoulGain(int priority)=>(1+Math.Abs(priority-10))/2;

    private static void DragonShield(SpiritState p,int amount)=>Shield(p,amount,ShieldMode.Stack,150);

    private void DragonPowerCast(SpiritState p)
    {
        ref var v=ref Fx(p).Ladder.Visit;
        if(!Talent(p,44) || !v.PowerCast || v.Follow || v.DragonPowerStarted)return;
        v.DragonPowerStarted=true;
        v.DragonHalfPower=p.Hp*2<=p.MaxHp;
        if(Dragons(p)>=4)ExtendDragonField();
        if(v.DragonHalfPower)ExtendDragonField();
    }

    private void DragonPowerExtra(SpiritState p,SpiritState t,CombatSkill m,int power)
    {
        ref var v=ref Fx(p).Ladder.Visit;
        if(!v.DragonHalfPower || v.Follow)return;
        v.DragonHalfPower=false;
        int extra=BattleDamageCalculator.FixedFromPower(power,30,150);
        Damage(t,extra,element:m.Property);
        if(!p.Died)DragonShield(p,extra);
    }

    private void ExtendDragonField()
    {
        if(Field==10)SetField(10,FieldTime+1);
        else if(Field is 0 or 100)SetField(10,1);
        else if(BloodRules.IsEnvironment(Field,catalog))SetField(10,FieldTime);
    }

    private bool ChainMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id,n,hit,bonus=0,max=p.MaxHp,lost=max-p.Hp;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        var team=Team(p==Mine);
        var foes=Team(p!=Mine);
        switch(id)
        {
            case 1657:
                if(miss)break;
                if(t.Sex==1)Up(p,0,2);
                if(t.Sex==2){Heal(t,t.MaxHp/10);Up(t,1);QueueExpel(t);}
                break;
            case 1698:
                if(!miss && Fx(p).Hurt)c.Fixed(2*Fx(p).LastHit);
                n=2;
                if(t.StageLockTurns==0 && !t.ImmuneDebuff && Positive(t)>0)
                {
                    for(int i=0;i<7;i++)if(t.Stages[i]>0)Up(p,i,t.Stages[i]);
                    Clear(t);n=1;
                }
                c.Delete(n);OtherPp(p,0,n);break;
            case 2004:c.Protect(5,false,11);Heal(p,max*35/100);break;
            case 2006:
                if(Curse(t)){Clear(t);Slot(t,Fx(t).LastActive,-4);c.Fixed(t.MaxHp/4);Heal(p,t.MaxHp/4);}
                else v.CatBoost=3;
                c.Hit();break;
            case 429:
                (p.Hp,t.Hp)=(Math.Min(p.MaxHp,t.Hp),Math.Min(t.MaxHp,p.Hp));break;
            case 1252:
                if(miss)break;
                if(!t.ImmuneDebuff && t.StageLockTurns==0)foreach(int i in new[]{0,2})t.Stages[i]=Math.Min(0,t.Stages[i]);
                Weaken(t,2,50);c.Hit();break;
            case 1730:
                c.Protect(4);
                n=team.Concat(foes).Count(q=>q!=t && q!=p && !q.Died && q.Sex==2);
                Shield(p,Heal(p,max*n/5)/2,ShieldMode.Stack);a.Dance=true;break;
            case 1731:
                if(p.Sex==1){c.Fixed(p.Shield);p.Shield=0;}
                if(p.Sex==2)foreach(var q in team)if(q.Sex==2 && !q.Died)Up(q,2);
                Fx(p).Critical|=p.Sex>0 && p.Sex==t.Sex && foes.All(q=>q.Died || q.Sex==t.Sex);
                c.Hit();break;
            case 3267:c.Protect(6,false,11);Heal(p,max/2);break;
            case 3268:
                if(miss)break;
                if(first)v.QiCut=10*a.Qi;
                if(!follow)
                {
                    if(Element(t,6))c.Control();
                    else if(ArenaRoll(p,50,RollKind.Control) || !c.Control())c.Control(4);
                    GrantImmunity(p,m.Id,4);v.QiLow=p.Hp*2<=max;
                    v.QiBase=Math.Max(40,lost/4);
                    v.QiHeal=Heal(p,v.QiBase);
                    if(v.QiLow)c.Refund(2);else Slot(p,LowestMove(p,true),2);
                    c.Repeat(QiExtraTurns(p==Mine));
                    if(QiUser(p))ApplyQiStrike(p,t,m);
                }
                else
                {
                    c.Fixed(v.QiHeal);Heal(p,v.QiBase);
                    if(v.QiLow)foreach(var q in foes)if(!q.Died && Fx(q).Ladder.Embedded>0)
                    {n=20*(6-a.Qi);if(q==t)c.Fixed(n);else q.Hp-=(ushort)Math.Min(q.Hp,n);Heal(p,n);}
                }
                break;
            case 3269:
                Curse(t);Slot(t,enemy,-3);InvertBad(p);hit=c.Hit(Math.Min(165,t.MaxHp/10));
                n=Math.Min(200,hit/4+35*b.Embedded);int excess=p.Hp+n-max;Heal(p,n);
                if(excess>0){for(int i=0;i<b.Embedded;i++)c.Fixed(excess/2+35*b.Embedded);}else Slot(t,enemy,-1);
                if(Empty(t)>0){v.Fast=true;Heal(p,10);}break;
            case 3270:
                if(miss){if(QiUser(p))ApplyQiStrike(p,t,m);break;}
                bonus=Math.Min(200,(10+35*b.Embedded)*foes.Count(q=>Fx(q).Ladder.Embedded>0));
                c.Delete();c.Refund();if(b.Embedded>0)CallField(p,11,4);
                n=Bad(p);Cleanse(p);if(n>0)Heal(p,50*(n+1));
                // 飞霰首段先结算，刚打入的寸劲从追加固伤生效。
                int rainbow=PowerRoll(p,t,m,bonus);
                ApplyPower(p,t,m,rainbow);
                if(QiUser(p))ApplyQiStrike(p,t,m);
                c.Fixed(Math.Min(200,rainbow*15/100+35*b.Embedded));
                if(a.LastQiPp-PpOf(p,id)>=2){c.Delete();Heal(p,10);}
                a.LastQiPp=PpOf(p,id);break;
            case 3598:
                c.Protect(6);Heal(p,max/2);
                foreach(var x in p.SkillIds)if(x!=id && Attack(x) && PpOf(p,x)*2<=catalog.Skill(x)!.PpMax)Slot(p,x,1);
                if(!CallField(p,13,6))CallField(p,8,6);
                c.Hit();break;
            case 3600:
                if(follow){c.Fixed(v.Wave);break;}
                CallField(p,8,3);n=Math.Min(300,t.Hp*(2+b.Chain)/20);c.Fixed(n);
                if(!Element(t,8) && !RejectStatus(t,6) && !t.Buffs.Exists(x=>x.Id==6))
                {t.Buffs.Add(new BuffInfo(6,1,0));OtherPp(p,0,2);b.Visit.ChainBlock=2;}
                if(!Fx(p).Hurt){Up(p,0);c.Delete(2);}
                foreach(var q in foes)if(q!=t && Fx(q).Ladder.Chain is >0 and var amount)
                {LinkStrike(t,q,50+20*amount);Fx(q).Ladder.Chain=0;b.Chain=Math.Min(6,b.Chain+amount);}
                if(b.Chain>=3){v.Wave=Math.Min(150,n*7/10);c.Repeat(1);}
                break;
            case 3601:
                CallField(p,13,3);Curse(t);
                Slot(t,Fx(t).LastActive,b.Chain==6?-5:b.Chain>=3?-4:-3);
                if(t.StageLockTurns==0)
                {
                    for(int i=0;i<7;i++)if(t.Stages[i]>0)t.Stages[i]-=t.Stages[i]/2;
                    if(b.Chain>=5)Up(t,1,b.Chain==6?-2:-1);
                }
                if(!Fx(p).Hurt)Up(p,0);
                hit=c.Hit(20*team.Count(q=>q.Died && Math.Abs(q.Index-p.Index)==1),Fx(p).Hurt?Math.Max(1,p.Stages[0]):null);
                if(Fx(p).Hurt)c.Fixed(Math.Min(150,hit/2));
                n=50+20*((b.Chain+1)/2);b.Chain/=2;LinkStrike(t,t,n);c.HealTeam(n);break;
            case 3602:
                if(miss)break;
                c.Control(13);c.Delete();if(p.Hp<=t.Hp)b.Chain=Math.Min(6,b.Chain+1);
                if(b.Chain>=3){Heal(p,100);if(p.Hp<=t.Hp){c.Delete();Up(p,0);}}
                n=Empty(p);if(n>0){foreach(var x in p.SkillIds)if(n>=2 || !Ready(p,x))Slot(p,x,1);CallField(p,8,6);}
                c.Hit(Math.Min(115,lost*3/10));if(Field==8)c.Fixed(Math.Min(150,20+(t.MaxHp-t.Hp)/5));
                break;
            default:return false;
        }
        return true;
    }
}
