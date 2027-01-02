using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    internal int RevealRolls { get; private set; }

    private void Reveal(bool mine,SpiritState p,SpiritState t,MoveEffects cast)
    {
        int negatives=t.Stages.Count(x=>x<0);
        int room=t.MaxHp-t.Hp;
        int restored=Heal(t,p.MaxHp/5);
        if(restored>room)Bench(!mine,Math.Min(80,restored-room));
        int boosts=p.Stages.Count(x=>x>0);
        if(boosts>0)Slot(t,Fx(t).LastSkill,-Math.Min(4,1+boosts));
        int draw=SkillRoll is int seed ? (mine?seed:seed/400)%20 : Sample(mine,20,3654);
        int outcome=DragonflyRules.RevealOutcome(draw);
        RevealRolls|=outcome<<(mine?0:2);
        switch(outcome)
        {
            case 1:
                cast.Fixed(Math.Min(300,t.Hp/5+50*negatives));
                break;
            case 2:
                if(p.StageLockTurns==0)for(int i=0;i<7;i++)Up(p,i);
                break;
            case 3:
                Fx(p).RevealReverse=Fx(t).RevealReverse=2;
                Heal(t,50);
                break;
        }
    }

    // 待复核：主动星瀚浮漩（3655），2026-12-31 17:20:26 败局，梦魇猪蜻蜓对蔓羽毒后。
    // R20 开光之守护（1097）。R21 毒后先用娑罗蔓羽，星瀚未暴击，蜻蜓护盾 595→571。
    // R22 毒后先用幻魅之瞳覆盖虚弱无力，蜻蜓满血、571 盾，梦魇戏法剩 1 回合，
    // 无空 PP 变化技，连续对同一目标主动用星瀚最后 1 PP，暴击。曙光下魔攻招内 +1，行动后归零。
    // 实战毒后 686→22（共扣 664），旧记录无分段。模拟中值 120 前置固伤 + 148 威力 + 80 追固
    // 共 348，剩 338。光之守护仅为共同线索，未证实增伤或免疫虚弱。
    // 再遇时对比有无 1097 的 StarSettlement 精力变化、魔攻和魔防变化及模拟分段，再判断原因。
    // A different active move can bring out the extra hit, with its own critical roll.
    private void StarFollow(bool mine,SpiritState p,SpiritState t)
    {
        ref var f=ref Fx(p);
        bool crit=false,miss=false;
        if(line.FollowRolls!=null)
            foreach(var roll in line.FollowRolls)
                if(roll.Turn==turn && roll.Mine==mine && roll.Skill==3655)
                {crit=roll.Critical;miss=roll.Miss;break;}
        if(ConsumeBlade(p,3655) || miss || Fx(t).WindDodge || Fx(t).Dodge || Fx(t).HuntDodge)
        {
            log?.Add("星瀚浮漩续段未中");
            return;
        }
        log?.Add("星瀚浮漩续段");
        bool previous=f.Critical,follow=f.Ladder.Visit.Follow;
        f.Critical=crit && !WuSuppressChanceCritical() && !Carries(p,3910) && Fx(t).Ladder.Visit.NoCrit==0;
        f.Ladder.Visit.Follow=true;
        Power(p,t,catalog.Skill(3655)!);
        f.Critical=previous;
        f.Ladder.Visit.Follow=follow;
        if(Negative(t)==0)return;
        LockTeamStages(!mine);
    }

    // 星瀚浮漩与虚空遁隐共用全队锁强及提前换下的延续规则。
    private void LockTeamStages(bool mine,int ticks=4)
    {
        foreach(var q in Team(mine))
        {
            if(q.Died || q.StageLockTurns>Math.Min(ticks,3) || Fx(q).StarLock<0)continue;
            q.StageLockTurns=Math.Min(ticks,3);
            Fx(q).StarLock=ticks;
        }
    }

    private void TickStarLock(SpiritState pet)
    {
        ref var n=ref Fx(pet).StarLock;
        if(n<0)return;
        if(pet.StageLockTurns!=Math.Min(n,3)){n=0;return;}
        pet.StageLockTurns=--n;
    }

    private void LeaveStarLock(bool mine,SpiritState old)
    {
        Fx(old).StarFollowRound=null;
        if(Fx(old).StarLock<0)
            foreach(var q in Team(mine))
                if(Fx(q).StarLock<0)
                {
                    if(q.StageLockTurns==1)q.StageLockTurns=0;
                    Fx(q).StarLock=0;
                }
        if(!Carries(old,3655) && !Carries(old,1862))return;
        foreach(var q in Team(!mine))
            if(Fx(q).StarLock>0 && q.StageLockTurns is >0 and <=3)
            {
                Fx(q).StarLock=-1;
                q.StageLockTurns=1;
            }
    }
}
