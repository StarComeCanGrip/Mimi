using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private struct OathState
    {
        internal int Fallen, RecordedType;
        internal bool Berserk, Quick;
        internal uint DefenseThrough, ReplyRound, GiftRound;
    }

    private static bool OathBearer(SpiritState p) => p.Id==3400 && Talent(p,125);
    private int OathMoveType(int move) =>
        move>0 && catalog.Skill((uint)move) is {DamageType:>=1 and <=3} skill ? skill.DamageType : 0;

    private void RecordOathReply(ref OathState s,int move,uint round)
    {
        s.RecordedType=OathMoveType(move);
        s.ReplyRound=s.RecordedType==0?0:round+1;
    }

    private void RestoreOath(SimEvent e,SimEvent? history)
    {
        if(e.Round==0 || BattleState.Find(Team(e.Mine),e.Actor) is not {} p ||
            BattleState.Find(Team(!e.Mine),e.Target) is not {} t || p.Id!=3400 && t.Id!=3400)return;
        if(e.Move<0)
        {
            OathExit(p,t,e.ForcedExit,e.EntryRound.HasValue);
            return;
        }
        if(e.HitReserve && OathBearer(t))Fx(t).Oath.Berserk=true;
        if(e.Follow || e.Move<=0 || catalog.Skill((uint)e.Move) is not {} move)return;
        OathObserve(t,move,e.RaisedOffense);
        if(p.Id!=3400)return;
        ref var s=ref Fx(p).Oath;
        if(Attack(e.Move))s.Quick=false;
        if(e.Move==3891)
        {
            s.GiftRound=e.Round+1;
            if(e.FieldBefore!=24)s.Quick=true;
        }
        if(e.Move==3892 && !e.Missed && Stat(p,4)<Stat(t,4))s.DefenseThrough=e.Round+1;
        if(e.Move!=3893)return;
        s.ReplyRound=0;
        for(var reply=history;reply!=null && reply.Round>=e.Round;reply=reply.Previous)
            if(reply.Round==e.Round && reply.Mine!=e.Mine && !reply.Follow && reply.Move>0 &&
                reply.Actor==e.Target)
            {
                RecordOathReply(ref s,reply.Move,e.Round);
                break;
            }
    }

    private void GainFallen(SpiritState p)
    {
        ref var s=ref Fx(p).Oath;
        s.Fallen=Math.Min(4,s.Fallen+1);
    }

    private void OathExit(SpiritState p,SpiritState foe,bool expelled,bool fainted)
    {
        if(p.Id==3400)
        {
            ref var s=ref Fx(p).Oath;
            s=new(){Berserk=s.Berserk || expelled && OathBearer(p),GiftRound=s.GiftRound};
        }
        if(!fainted && OathBearer(foe))GainFallen(foe);
    }

    private void OathObserve(SpiritState t,CombatSkill skill,bool raised)
    {
        if(!OathBearer(t))return;
        // 分别判定两种属性。双攻同时提升只算一次。
        if(AttrChart.Of(skill.Property,17)>0 || AttrChart.Of(skill.Property,11)>0)GainFallen(t);
        if(raised)GainFallen(t);
    }

    private void OathAfterCast(SpiritState p,SpiritState t,CombatSkill move,int enemy,bool gift,
        int oldAttack,int oldMagic)
    {
        ref var s=ref Fx(p).Oath;
        if(gift && !p.Died)
        {
            // 双攻来自褪色笑颜。15:30 R27 铦钢刃物攻停在四级，保留为待复核样本。
            Up(p,0);
            Up(p,2);
        }
        OathObserve(t,move,p.Stages[0]>oldAttack || p.Stages[2]>oldMagic);
        if(p.Id!=3400 || p.Died)return;
        // 15:30 R24–28：即使嬉戏零落未中，也按乐园的 125% 回复 37、56、75。
        if(OathBearer(p))Heal(p,15*s.Fallen);
        if(Attack((int)move.Id))s.Quick=false;
        if(move.Id==3893 || s.ReplyRound!=JanNormalRound || t.Died)return;
        int replyType=OathMoveType(enemy);
        if(replyType==0 || replyType==s.RecordedType)return;
        Up(p,0);
        bool critical=Fx(p).Critical;
        Fx(p).Critical=false;
        log?.Add("空铃守誓续段");
        Power(p,t,catalog.Skill(3893)!);
        Fx(p).Critical=critical;
        if(!t.Died)Damage(t,30+30*s.Fallen,element:17);
    }

    private void OathDrain(SpiritState t,int id,int divisor)
    {
        if(id>0 && catalog.Skill((uint)id) is {} m)
            Slot(t,id,-Math.Min(5,m.PpMax/divisor));
    }

    private void OathMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss)
    {
        ref var s=ref Fx(p).Oath;
        var c=new MoveEffects(this,p,t,m,miss);
        int speed=Stat(p,4);
        switch(m.Id)
        {
            case 3890:
                c.Protect(6);
                Heal(p,p.MaxHp/2);
                CallField(p,24,6);
                break;
            case 3891:
                c.Control();
                OathDrain(t,Fx(t).LastActive,5);
                c.Fixed(speed/2);
                // 15:30 R26、29 均在半血以上，682/708 回12（乐园），591/708 回46。
                Heal(p,Math.Min(200,(p.MaxHp-p.Hp)*2/5));
                s.GiftRound=JanNormalRound+1;
                Fx(p).WindDodge=true;
                if(Field!=24)s.Quick=true;
                break;
            case 3892:
                if(miss)return;
                if(s.Berserk)CallField(p,24,3);
                bool reset=Math.Max(0,t.Stages[0])+Math.Max(0,t.Stages[2])>=2;
                bool Lower()
                {
                    int before=t.Stages[1];
                    if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,1,-1);
                    return t.Stages[1]<before;
                }
                bool failed=!Lower();
                if(reset){Clear(t,force:true);failed|=!Lower();}
                // 15:30 两次嬉戏均未中，无法反推降防失败的总增幅。允许离线对照，默认取下界。
                int bonus=10*s.Fallen;
                if(failed)
                {
                    if(line.OathFailurePower is int extra)bonus+=extra;
                    else log?.Add("嬉戏零落降防失败，额外威力待核实");
                }
                int hit=c.Hit(bonus);
                if(speed>=Stat(t,4))
                {
                    OathDrain(t,enemy,4);
                    Heal(p,Math.Min(120,hit*3/10));
                }
                else s.DefenseThrough=JanNormalRound+1;
                break;
            case 3893:
                c.Refund();
                if(first)c.Delete();
                RecordOathReply(ref s,enemy,JanNormalRound);
                c.Hit(first?0:speed*3/10);
                break;
        }
    }
}
