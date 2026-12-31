using System;
using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // Conditional formulae from the detailed species sheets. These augment the
    // basic catalog. Keep the coverage note for unmodeled passives and marks.
    private static bool HasFormula(int id) => id is 195 or 1440 or 1665 or 1666 or 1680
        or 2590 or 2603 or 2648 or 2947 or 2984
        or 3453 or 3867 or 3984;

    private void FormulaMove(SpiritState p,SpiritState t,CombatSkill move,int enemy,bool first,bool miss)
    {
        int id=(int)move.Id;
        if(miss && id is not (195 or 1666 or 2603)) return;
        bool mine=p==Mine;
        var team=Team(mine);
        var rivals=Team(!mine);
        ref var a=ref Fx(p);ref var b=ref Fx(t);
        int slot=Array.IndexOf(p.SkillIds,(ushort)id);
        int n, count, max=p.MaxHp, lost=max-p.Hp;
        int remaining=p.KnownPpAt(slot)??0;
        int allies=team.Count(x=>x.Died), enemies=rivals.Count(x=>x.Died);
        int Magic()=> (int)(Stat(p,2)*BattleDamageCalculator.StageMultiplier(p.Stages[2]));
        var cast=new MoveEffects(this,p,t,move,miss);
        switch(id)
        {
            case 195: Summon(18,6); cast.Repeat(4); Pulse(p,t,id); break;
            case 1440: cast.Repeat(2);Pulse(p,t,id);break;
            case 1665: Up(p,2); cast.Repeat(2);Pulse(p,t,id);break;
            case 1666:
                cast.Fixed(lost*4/5+50*p.Stages.Count(x=>x<0));
                for(int i=0;i<7;i++) p.Stages[i]=Math.Max(0,p.Stages[i]);
                count=0;
                foreach(var q in team.Where(q=>q!=p && !q.Died && Element(q,6)))
                {
                    count++;
                    n=Positive(q);if(Clear(q)) Up(p,2,n);
                }
                if(count>=2)
                {
                    cast.Control(4);cast.Refund();
                    foreach(var q in team.Where(q=>!q.Died && Element(q,6))) OtherPp(q,0,1);
                }
                break;
            case 1680:
                if(p.Id!=2348) {Unresolved=true;break;}
                foreach(var q in team) Heal(q,max*3/10);
                if(!cast.Control(4)) {n=State.CombatType==2?200:t.MaxHp/5; cast.Fixed(n);Bench(!mine,n);Heal(p,State.CombatType==2?100:n);}
                break;
            case 2315:
                Cleanse(p);Heal(p,max*(team.Any(q=>q.Id is 2740 or 2838)?6:4)/10);
                Guard(p,move.Id,5,true);
                if(!AdviceField.CanSummon(Field,6,catalog)) cast.Refund();else Summon(6,5);
                if(allies>=enemies) Bench(!mine,10*(allies+enemies));
                else a.BoostPriority=3;
                break;
            case 2590:
                Cleanse(p);Heal(p,100*p.SkillIds.Concat(t.SkillIds).Count(x=>catalog.Skill(x)?.DamageType is 1 or 2));
                a.FailedWeather=!AdviceField.CanSummon(Field,18,catalog);
                Guard(p,move.Id,a.FailedWeather?6:5,false);Summon(18,5);
                a.SongTurns=0;
                break;
            case 2603:
                if(RejectStatus(t,8)) cast.Delete(); else Stop(t,8);
                if(Field==18 || !AdviceField.CanSummon(Field,18,catalog)) cast.Delete();else Summon(18,5);
                bool force=p.Pps.Sum(x=>(int)x)>t.Pps.Sum(x=>(int)x);
                if((force || !t.ImmuneDebuff) && t.StageLockTurns==0) {Up(t,1,-1);Up(t,3,-1);}
                int highest=Enumerable.Range(0,4).MaxBy(x=>p.KnownPpAt(x)??0);
                if(force) Change(p,highest,-2);
                else
                {
                    cast.Refund();
                    if(2*p.Pps.Sum(x=>(int)x)<p.SkillIds.Sum(x=>catalog.Skill(x)?.PpMax??0)) Change(p,highest,1);
                }
                break;
            case 2648:
                cast.Delete(Math.Min(2,(allies+enemies+3)/4));
                cast.Fixed(lost*35/100); cast.Fixed(a.LastHit*4/10+25*Empty(p));
                foreach(var q in team.Where(q=>q!=p)) Heal(q,Math.Min(max/2,Stat(p,2)*(2+allies)/10));
                break;
            case 2830:
                cast.Repeat(2);Pulse(p,t,id);
                if(RejectStatus(t,7)) {if(p.Stages[0]<3) Up(p,0);a.Flight+=2;} else b.Confused=1;
                break;
            case 2947:
                if(enemy>0 && ImplicitContinuationCatalog.IsContinuousSkill((uint)enemy))
                {
                    cast.Repeat(Math.Max(2,((catalog.Skill((uint)enemy)!.PpMax-remaining)*3+5)/10)-1);
                    Pulse(p,t,id);
                }
                else {cast.Fixed(Math.Min(200,20+30*team.Concat(rivals).Count(q=>Element(q,3))));a.BoostPriority=1;}
                cast.Refund();
                if(!first)
                {
                    Shield(p,max/5+10*team.Count(q=>q!=p && (Element(q,3)||Element(q,5))),ShieldMode.Stack,300);
                    a.Dodge=true;
                }
                break;
            case 2984:
                count=1;
                if(!RejectStatus(t,2)) b.Paralyzed=true;
                else if(!Clear(t,Items(p)==0,true)) count++;
                cast.Fixed(80+(t.MaxHp-t.Hp)/10);cast.Delete(count);break;
            case 3453:
                b.Extra=3;t.ExtraPp=true;
                foreach(var q in team) Heal(q,max*15/100);
                if(AdviceField.CanSummon(Field,17,catalog) && !p.ImmuneDebuff) Up(p,4,-1);
                Summon(17,6);cast.Fixed(Math.Min(200,60+Items(t)*30));
                if(enemy>0 && catalog.Skill((uint)enemy)?.DamageType==3 && !p.ImmuneDebuff) {Up(p,1,-1);Up(p,3,-1);}
                break;
            case 3867:
                bool charged=Positive(t)>0 && t.ImmuneDebuff;
                Clear(t,true);cast.Fixed(Math.Min(120,Magic()/10));
                if(t.Buffs.Any(x=>x.Id==4)) {QueueExpel(t);Up(p,2,2);}
                else cast.Control(4);
                Slot(t,enemy,-(1+(remaining*3+4)/5));cast.Fixed(Math.Min(120,Magic()/10));
                if(charged) Change(p,slot,-1);
                if(a.Previous==id) Change(p,slot,-1);
                if(enemy>0 && Array.IndexOf(t.SkillIds,(ushort)enemy) is >=0 and var reply && t.KnownPpAt(reply)<remaining)
                    Change(p,slot,1+(charged?1:0)+(a.Previous==id?1:0));
                break;
            case 3984:
                if(first) {t.XiaoyuHat=true; cast.Repeat(2);}
                cast.Control(4);
                if(t.StageLockTurns==0)
                    for(int i=0;i<7;i++) if(t.Stages[i]>0) t.Stages[i]=a.HatInvert?-t.Stages[i]:t.Stages[i]/2;
                a.HatInvert=false;Pulse(p,t,id);break;
        }
    }

    private int ChangePp(SpiritState p)
    {
        int n=0;
        for(int i=0;i<4;i++) if(catalog.Skill(p.SkillIds[i])?.DamageType==3) n+=p.KnownPpAt(i)??0;
        return n;
    }

    private void ProcessSong(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p);
        if(p.Died || a.SongTurns==0 || !p.SkillIds.Contains((ushort)2590) || ChangePp(p)>=a.OwnChange) return;
        if(t.Index==a.RivalSlot)
        {
            Heal(p,200);
            if(ChangePp(t)>=a.RivalChange) Slot(t,Fx(t).LastSkill,a.FailedWeather?-3:-2);
        }
        else
        {
            Heal(p,200);
            int Best(SpiritState q,int sign)=>Enumerable.Range(0,4).Where(i=>q.SkillIds[i]!=0)
                .DefaultIfEmpty(-1).MaxBy(i=>i<0?0:sign*(q.KnownPpAt(i)??0));
            int high=Best(t,1),low=Best(p,-1);
            if(high>=0) Slot(t,t.SkillIds[high],-3);
            if(low>=0) Slot(p,p.SkillIds[low],3);
        }
    }

    private void Pulse(SpiritState p,SpiritState t,int id)
    {
        bool mine=p==Mine;
        ref var a=ref Fx(p);
        int n;
        void Hit(int amount)=>Damage(t,amount,element:catalog.Skill((uint)id)!.Property);
        switch(id)
        {
            case 195:
                if(!Element(t,9) && !Element(t,13) && !Element(t,17)) Hit((int)(p.MaxHp*(.15+.1*line.Roll)));
                break;
            case 1305:
                int element=catalog.Spirit(t.Id)!.Features.FirstOrDefault();
                Hit(element is 4 or 9?25:element is 3 or 10?100:75);
                if(element is 3 or 10) OtherPp(t,0,-1);
                break;
            case 1330: p.Shield=p.MaxHp*35/100;break;
            case 1440: case 1448:
                Hit(FixedDamageForecast.FrenzyHit(Stat(p,0),p.Stages[0],
                    id==1448 && line.MineDraws!=null?LeagueRoll(mine,16)/15d:line.Roll));break;
            case 1665:
                Hit((15*Stat(p,2)*Math.Max(0,p.Stages.Max())-10*p.MaxHp*Math.Min(0,t.Stages.Min()))/100);
                if(Team(mine).Any(q=>q!=p && Element(q,6))) OtherPp(t,0,-1);
                break;
            case 2830:
                Hit(Math.Min(140,20*(Team(mine).Count(q=>q!=p && (Element(q,10)||Element(q,18)))+a.Flight)));
                if(a.RepeatLeft==0) OtherPp(p,id,1);
                break;
            case 2947: Hit(Math.Min(200,t.MaxHp*12/100));break;
            case 3984:
                Cleanse(p);
                int power=50+10*Team(!mine).Sum(q=>(q.XiaoyuHat?1:0)+(q.XiaoyuClothes?1:0)+(q.XiaoyuShoes?1:0));
                var range=BattleDamageCalculator.Power(p.Level,power,Stat(p,2),Stat(t,3),p.Stages[2],t.Stages[3],
                    Math.Pow(2,BattleMatchup.Relation(6,catalog.Spirit(t.Id),Field,false)));
                if(range is {} r) {n=BattleDamageCalculator.ResolvePower(r,DamageRoll(p),false,100);Hit(n);Heal(p,n);}
                if(a.RepeatLeft==0) {a.WindDodge=true;a.HatInvert=t.XiaoyuHat && t.XiaoyuClothes && t.XiaoyuShoes;}
                break;
        }
    }
}
