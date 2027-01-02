using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static int CraneRemainingChorus(SpiritState p) => Math.Max(1,3-Math.Max(0,p.Stages[0]));

    private static bool LadderMove(int id) => id is 429 or 1213 or 1252 or 1326 or 1445 or 1452 or 1540 or 1584 or 1586 or 1657 or 1698 or 1730 or 1731 or >=1852 and <=1854 or 2004 or 2006
        or >=2277 and <=2279 or 2864 or 2865 or 2873 or 2882 or >=2939 and <=2942 or >=3195 and <=3197 or 3204
        or >=1877 and <=1880 or 3240 or 3243 or 3263 or >=3267 and <=3270 or 3598 or >=3600 and <=3602 or 3674 or 3911 or 3912 or 3914 or 399 or 1181 or 1208 or 1342 or 1410 or 1714 or 1715 or >=1755 and <=1758 or 1842
        or >=2570 and <=2572 or 2965 or >=2969 and <=2971 or 3016 or 3044 or 3046 or 3047 or 1743 or 3631 or 3633 or 3634
        or 405 or 1571 or >=1838 and <=1841 or >=1914 and <=1916 or 2195 or >=2330 and <=2333
        or 2542 or >=2564 and <=2567 or >=2638 and <=2640 or >=2682 and <=2685 or 3241 or 3242 or 3244
        or 3639 or >=3998 and <=4001 or >=1748 and <=1751 or 1978 or >=2412 and <=2415 or 3225 or 3228 or 3229 or >=3383 and <=3385 or 3387 or 3913 or >=3938 and <=3941 or 1171 or 1451 or >=2672 and <=2675 or >=3264 and <=3266
        or >=3489 and <=3498 or >=3640 and <=3642 or >=3665 and <=3668
        or 3673 or >=3675 and <=3677 or >=3805 and <=3807 or 3809 or >=1434 and <=1437
        or 1737 or 3001 or 3002 or 1426 or 3901 or 3902 or 3903
        or 3378 or 3379 or 3380 or 3382 or 3808 or 2810 or 2690 or 1102
        or >=2103 and <=2106 or 1354 or >=3699 and <=3701
        or 958 or 1379 or 1464 or 1516 or 1524 or 1834 or 2811
        or 1786 or >=2646 and <=2649 or >=3810 and <=3814 or >=3968 and <=3971
        or 1094 or 1665 or 2365 or 2906
        or HickoryGuard or HickorySpin or HickoryLotus or HickoryRainbow or HickoryEmber or 3230 or >=YakGather and <=YakHorn;

    private bool Attack(int id)=>id>0 && catalog.Skill((uint)id)?.DamageType is 1 or 2;
    private static int Good(SpiritState p)=>p.Stages.Count(v=>v>0);
    private static int Best(SpiritState p)=>Math.Max(0,p.Stages.Max());
    private int MaxPower(SpiritState p)=>p.SkillIds.Max(x=>(int)(catalog.Skill(x)?.PowerValue??0));
    private static bool Carries(SpiritState p,ushort id)=>Array.IndexOf(p.SkillIds,id)>=0;
    private static bool Talent(SpiritState p,int id)=>p.TalentLevel>0 && p.TalentId==id;
    private int Rewinds(SpiritState p)=>Talent(p,107) && Carries(p,3673)?3-Fx(p).Ladder.Used:0;
    private int FieldTime=>Field is 0 or 100?0:Math.Max(0,(int)(State.WeatherEndRound-State.Round)-1);
    private void SetField(int id,int turns)
    {
        SalemFieldChanged(Field,turns>0?id:0);
        // A summon by either side is eligible, entering an existing field is not.
        if(ladder)
        {
            WheelFieldChanged(Field,turns>0?id:0);
            int royal=turns>0 && id is 1 or 23?id:0;
            Fx(Mine).Ladder.Royal=Talent(Mine,34)?royal:0;
            Fx(Rival).Ladder.Royal=Talent(Rival,34)?royal:0;
        }
        State.WeatherId=turns>0?id:0;
        State.WeatherEndRound=turns>0?State.Round+1+(uint)turns:0;
    }

    private bool CallField(SpiritState p,int field,int turns)
    {
        if(!AdviceField.CanSummon(Field,field,catalog))return false;
        turns-=Fx(p).Ladder.Shorter;
        SetField(field,turns);
        return turns>0;
    }

    private int ResetExceptMagic(SpiritState p)
    {
        int sum=0;
        if(p.StageLockTurns==0)
            for(int i=0;i<7;i++)if(i!=2 && p.Stages[i]>0)
            {
                sum+=p.Stages[i];p.Stages[i]=0;
                SoulStageDrop(p);
            }
        return sum;
    }
    private void Seed(SpiritState p)
    {
        if(!p.Died && !Element(p,5) && !Element(p,20) && !RejectStatus(p,9) && !p.Buffs.Exists(b=>b.Id==9))
            p.Buffs.Add(new BuffInfo(9,1,0));
    }
    private int DerivedFixed(SpiritState p,SpiritState t,int power,int element,int stat=2,bool plain=false,int attackBonus=0)
    {
        int rel=element==0?0:BattleMatchup.Relation(element,catalog.Spirit(t.Id),Field,false);
        var range=BattleDamageCalculator.Power(p.Level,power,Stat(p,stat)+attackBonus,Stat(t,stat+1),
            plain?0:p.Stages[stat],plain?0:t.Stages[stat+1],BattleMatchup.DamageMultiplier(rel));
        return range is {} r?BattleDamageCalculator.ResolvePower(r,plain?1:DamageRoll(p),false,100):0;
    }
    private SpiritState? RightOf(SpiritState p)=>Team(p==Mine).Find(q=>q.Index==p.Index+1 &&
        catalog.Spirit(q.Id)?.Features.FirstOrDefault() is >0 and <19);
    private void ApplyLadderMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow=false)
    {
        int id=(int)m.Id;
        if(id is >=1878 and <=1880){GrassSupport(p,t,m,first,miss,follow);return;}
        if(HickoryMove(p,t,m,enemy,first,miss,follow))return;
        if(id is >=YakGather and <=YakHorn){YakMove(p,t,m,first,miss);return;}
        if(id==1786){OverthrowFaith(p,t,m,miss);return;}
        if(id is >=2646 and <=2649){MedeaMove(p,t,p==Mine,m,enemy,miss,first);return;}
        if(id is >=3810 and <=3814){SalemMove(p,t,m,enemy,first,!follow,miss);return;}
        if(id is >=3968 and <=3971){PhotoMove(p,t,m,enemy,miss,follow);return;}
        if(id is 1426 or 3901 or 3902 or 3903){MilkMove(p,t,m,enemy,miss);return;}
        if(id is 3378 or 3379 or 3380 or 3382){MoonMove(p,t,m,enemy,first,miss);return;}
        if(id is 3808 or 2810){RockMove(p,t,m,first);return;}
        if(id is 2690 or 1102){RuinMove(p,t,m,enemy,miss);return;}
        if(id is >=2103 and <=2106)
        {
            if(follow && id==2106)DawnFlare(p,t);
            else DawnMove(p,t,m,miss);
            return;
        }
        if(id is 1354 or >=3699 and <=3701){WheelMove(p,t,m,enemy,miss);return;}
        if(id is >=1434 and <=1437){ScorpionMove(p,t,m,miss,follow);return;}
        if(id is 1737 or 3001 or 3002){OrchidMove(p,t,m,first,miss,follow);return;}
        if(StoneMove(p,t,m,enemy,first,miss,follow) || SunMove(p,t,m,enemy,first,miss,follow))return;
        if(PotionMove(p,t,m,enemy,first,miss,follow) || GuardianMove(p,t,m,enemy,first,miss,follow) ||
            ChainMove(p,t,m,enemy,first,miss,follow))return;
        if(WingMove(p,t,m,enemy,first,miss,follow) || SeaMove(p,t,m,enemy,first,miss,follow))return;
        if(ArenaMove(p,t,m,enemy,first,miss,follow))return;
        if(miss && id is not (1665 or 3492 or 2675 or 3673 or 3807 or 3497 or 3489 or 2672) && !(follow && id==3641))return;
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
            case 1445:
                if(t.StageLockTurns==0)Up(t,0);
                if(first && !follow)Fx(t).BreathRedirect=true;
                c.Hit();
                break;
            case 1584:
                Damage(p,max/5,self:true);
                c.Refund(2);
                Guard(p,m.Id,5,false);
                break;
            case 1877:
                c.Protect(6,true);Heal(p,max*45/100);CallField(p,16,6);break;
            case 3489:
                c.Protect(6);Heal(p,max/2);CallField(p,16,6);break;
            case 3490:
                StarBloom(p,t,false);break;
            case 3491:
                // 每段先按当下正魔攻计算实际威力，末段再把魔攻置至至少1级参与伤害结算。
                int sproutPower=Math.Max(60,m.PowerValue-10*Math.Max(0,p.Stages[2]));
                if(!follow)
                {
                    c.Repeat(2);
                    if(first)Fx(p).WindDodge=true;else CallField(p,16,3);
                }
                if(last)
                {
                    CallField(p,16,6);
                    if(p.StageLockTurns==0)p.Stages[2]=Math.Max(1,p.Stages[2]);
                    if(b.Bud<0 && Field!=16 && (Field==21 || !env))SetField(0,0);
                    else if(b.Bud>0)b.Bud=Math.Min(4,b.Bud+1);
                }
                c.Hit(sproutPower-m.PowerValue);break;
            case 3493:
                if(!c.Control(1))c.Control();
                c.Delete(!env || FieldTime>=5?2:1);c.Refund();
                c.Hit(b.Bud>=2?Math.Max(20,50-10*Math.Max(0,p.Stages[2])):0);
                if(t.Hp*2<t.MaxHp)c.Fixed(Math.Min(150,(t.MaxHp-t.Hp)/5));
                break;
            case 3492:
                if(!miss)
                {
                    // 224629 R11–14、R37、R45、R47 集中删所选技能，R49 净化后再删1。
                    Seed(t);
                    Slot(t,enemy,-3);
                    ref var status=ref Fx(p);
                    bool purify=Bad(p)>0 || status.BoundTurns>0 || status.ControlLeft>0 ||
                        status.Confused>0 || status.Paralyzed;
                    Cleanse(p);
                    if(purify)Slot(t,enemy,-1);
                    if(b.Bud<0)
                    {
                        // 共用出招时的额度。224629 R37 基数120，萌少实扣60，辛西娅回132。
                        int drain=Math.Min(120,80+(max-p.Hp)/10);
                        c.Fixed(drain);
                        Heal(p,drain);
                        if(!Ready(p,3489))Slot(p,3489,2);
                    }
                    if(line.RecordedAccuracy && log!=null)log.Add($"含英游仙 已采{a.Flowers} 目标已采{b.Bud<0} 净化{purify}");
                    c.Hit(15*a.Flowers);
                }
                if(t.Hp*10>=7*t.MaxHp)Slot(p,3493,1);
                if(t.Hp*2>=t.MaxHp)a.Visit.Pierce=true;
                break;
            case 3497:
                c.Protect(6);Heal(p,max/2);CallField(p,catalog.Skill(p.SkillIds[0])?.Property==12?14:2,6);break;
            case 3498:
                c.Fixed(40+20*a.Chorus);
                if(Field==2)Heal(p,Math.Min(120,60+10*FieldTime));
                c.Hit(-10*Math.Max(0,p.Stages[0]));
                if(t.Hp*10>=7*t.MaxHp)Slot(t,enemy,-3);
                if(t.Hp*2>=t.MaxHp){c.Refund();if(p.Stages[0]<2)Up(p,0);}
                break;
            case 3494:
                bonus=15*Good(p);
                // 204024 R20 先手满层、物攻+2，扬灵仅一段。暂按血脉消耗后的层数判定；
                // 保留 Full 和溢出威力供本次威力计算，后手仍按原层数判定。
                bool maze=(a.Visit.Full?CraneRemainingChorus(p):a.Chorus)>=3;
                if(maze || Field==14 && a.Chorus>=3)CallField(p,14,3);
                if(Clear(t,true) && p.StageLockTurns==0)p.Stages[4]=0;
                // 回合末会立即扣一次，保留随后四回合。
                if(Negative(p)==0){a.Visit.NoDrop=5;p.ImmuneDebuff=true;}
                Slot(t,Fx(t).LastActive,-3);
                int craneRoll=PowerRoll(p,t,m,bonus);
                hit=ApplyPower(p,t,m,craneRoll);
                if(maze && hit>0)c.Fixed(Math.Clamp(craneRoll*3/10,1,150));
                if(a.Visit.Resisted)a.Visit.NextEffective=true;
                break;
            case 3495:
                n=a.Chorus;
                c.Fixed(100+20*n);c.HealTeam(100+20*n);Heal(p,100+20*n);
                // 同局 R30、R33：三层共鸣使160回复放大至184，并转成六层狩猎。
                a.Chorus=0;b.Visit.Hunt=Math.Min(8,b.Visit.Hunt+2*n);
                // 零共鸣再用飞龙只结算本次固伤与治疗，保留原先的回合数和加成。
                if(n>0)
                {
                    GrantImmunity(p,m.Id,4);
                    a.Visit.Dragon=4;a.Visit.DragonBonus=20+15*n;
                }
                // 12月31日 R30、1月1日 R33 都是一个空槽群删2，零空槽群删1。
                // 暂按空槽数的一半上取整，三空槽时待复核。
                if(n>=2){c.Delete(Math.Min(3,1+(Empty(p)+1)/2));Up(p,4);}
                if(n==4)for(int i=0;i<4;i++)if(i!=slot && p.KnownPpAt(i)==0)Slot(p,p.SkillIds[i],2);
                break;
            case 3496:
                if(!follow)
                {
                    c.Control(4);c.Delete();CallField(p,2,3);
                    InvertBad(p);
                    if(p.StageLockTurns==0 && p.Stages[0]<2)Up(p,0);
                    bool extend=false;
                    if(!Fx(p).Hurt && p.StageLockTurns==0)
                    {
                        Up(p,4);
                        extend=p.Stages[4]>=2;
                        if(extend)p.Stages[4]=0;
                    }
                    c.Repeat(extend?2:1);
                }
                else
                {
                    Heal(p,80);
                    c.Refund();
                    if(first)b.Visit.Cut=3;
                    else bonus=20;
                    a.Chorus=Math.Min(4,a.Chorus+1);
                }
                c.Hit(bonus);break;
            case 3807:
                int speed=p.Stages[4];
                c.Protect(6);p.Stages[4]=speed;
                Heal(p,max*4/10+50*a.Collections);CallField(p,18,6);
                if(Talent(p,121) && !a.Distributed)
                {
                    a.Distributed=true;
                    foreach(var q in Team(!mine))if(!q.Died)q.QingFu=Fx(q).Ladder.Coins=2;
                }
                break;
            case 3805:
                if(!follow)
                {
                    int gap=SpeedGap(p,t);
                    if(first){if(p.StageLockTurns==0 && !p.ImmuneDebuff)Up(p,4,-1);}
                    else if(t.StageLockTurns==0)GiveStage(p,t,4);
                    bool longer=Math.Abs(p.Stages[4]-t.Stages[4])>=2;
                    c.Repeat(longer?3:1);if(longer)Heal(p,50);
                    c.Hit(Math.Min(180,gap/5));
                }
                else
                {
                    if(p.StageLockTurns==0 && !p.ImmuneDebuff)Up(p,4,-1);
                    int gap=SpeedGap(p,t);
                    c.Fixed(Math.Min(200,gap*2/5));if(last)CallField(p,16,6);
                }
                break;
            case 3809:
                p.Stages[0]=Math.Max(1,p.Stages[0]);c.Control();Slot(t,Fx(t).LastActive,-3);
                if(p.Hp*2<=max){c.Fixed(60);Heal(p,60);}
                bool reset=t.Stages[4]>0 || b.Coins>=3;
                n=Positive(t);
                if(reset && Clear(t,true) && p.StageLockTurns==0 && !p.ImmuneDebuff)Up(p,4,-n);
                int rolled=PowerRoll(p,t,m);
                ApplyPower(p,t,m,rolled);
                if(reset)c.Fixed(Math.Min(150,rolled/2));break;
            case 3806:
                n=Positive(p)+Negative(p);
                if(n>0 && !Clear(p,true,true))n=0;
                if(n>0)
                {
                    if(t.ImmuneDebuff || t.StageLockTurns>0 || t.Stages[1]<=-6)
                    {CallField(p,18,3);GiveStage(p,t,4);}
                    else Up(t,1,-Math.Min(3,(n+1)/2));
                }
                c.Delete(n>=3?2:1);c.Hit(15*b.Coins);break;
            case 1171:
                Seed(t);
                if(!t.ImmuneDebuff && t.StageLockTurns==0)for(int i=0;i<4;i++)t.Stages[i]=Math.Min(0,t.Stages[i]);
                break;
            case 2906:
                if(p.Stages[2]<3)Up(p,2);
                if(!CallField(p,16,5) && p.Stages[2]<=1)Up(p,0);
                if(Bad(t)==0)c.Refund();
                else
                {
                    var drop=Array.FindIndex(t.Stages,x=>x<0);
                    if(drop>=0)
                    {
                        int other=(drop+1+Sample(mine,6,2906))%7;
                        t.Stages[other]=Math.Max(-6,t.Stages[other]+t.Stages[drop]);
                        t.Stages[drop]=0;
                    }
                }
                c.Hit();break;
            case 3263:case 3264:case 3265:case 3266:
                int prev=id switch{3263=>6,3264=>3,3265=>5,_=>18};
                bool chain=catalog.Skill((uint)Fx(p).Previous)?.Property==prev;
                if(id==3263)
                {
                    c.Protect(6);Heal(p,400);
                }
                else if(id==3264)
                {
                    int time=FieldTime;
                    if(!CallField(p,16,5) && weather)CallField(p,Sample(mine,3,3264) switch{0=>2,1=>22,_=>3},time);
                    Seed(t);foreach(var q in Team(!mine))Fx(q).Ladder.Thorns=5;
                }
                else if(id==3265)
                {
                    c.Delete();Heal(p,180);n=ResetExceptMagic(p);
                    if(p.Stages[2]<3)Up(p,2,Math.Min(3-p.Stages[2],1+(n+1)/2));
                    int main=catalog.Spirit(t.Id)!.Features[0];
                    if(enemy>0 && catalog.Skill((uint)enemy)?.Property==main)
                        c.Fixed(25*t.SkillIds.Count(x=>catalog.Skill(x)?.Property==main));
                    else foreach(var x in t.SkillIds)if(catalog.Skill(x)?.Property!=main)Slot(t,x,-1);
                }
                else
                {
                    if(Bad(p)>0)Slot(p,id,1);
                    Cleanse(p);c.Control(4);Slot(t,Fx(t).LastActive,-3);c.Refund();
                }
                if(chain)c.Fixed(DerivedFixed(p,t,80,prev,plain:true));
                hit=c.Hit();
                if(id==3264)c.HealTeam(hit*3/10);
                if(id==3266)
                {
                    if(p.Hp*2>=max)Bench(!mine,hit*3/10);
                    else Shield(p,Math.Min(200,hit/2),ShieldMode.Replace);
                }
                if(!chain)Damage(p,Math.Min(150,hit/5),self:true);
                break;
            default:ApplyLadderSpecial(p,t,m,enemy,first,miss,follow);break;
        }
    }
    private void ScorpionMove(SpiritState p,SpiritState t,CombatSkill m,bool miss,bool follow)
    {
        var cast=new MoveEffects(this,p,t,m,miss);
        bool awake=Has(p,1434);
        switch(m.Id)
        {
            case 1434:
                cast.Protect(5,true,8,6);
                Heal(p,p.MaxHp);
                cast.Refund(2);
                break;
            case 1435:
                int best=Math.Max(0,(int)p.Stages.Max());
                if(!follow && Has(p,1437))Bench(p!=Mine,30+10*best);
                if(miss)break;
                if(!follow){cast.Repeat(2);OtherPp(p,1434,1);}
                cast.Delete();
                int units=t.Buffs.Select(x=>x.Id).Distinct().Count()+Math.Max(0,-t.Stages.Min())+Math.Max(1,best);
                cast.Fixed((awake?60:40)*units);
                break;
            case 1436:
                if(miss)break;
                if(awake)Up(p,0);
                bool immune=Element(t,8) || RejectStatus(t,6);
                if(!immune)
                {
                    if(!t.Buffs.Exists(x=>x.Id==6))t.Buffs.Add(new BuffInfo(6,1,0));
                }
                else if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,1,-1);
                cast.Hit(immune?0:180-m.PowerValue);
                break;
            case 1437:
                Weaken(t,2,75);
                GrantImmunity(p,m.Id,2);
                Shield(p,300,ShieldMode.Replace);
                break;
        }
    }

    private void GrantImmunity(SpiritState p,uint id,int turns)
    {
        p.GetOrCreateGuard(id).SetDuration(turns);
        p.FieldStatusKnown=true;p.ImmuneStatus=32768;
    }
}
