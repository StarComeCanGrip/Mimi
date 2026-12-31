using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private bool EagleHealingCut(SpiritState p) =>
        (p==Mine ? Rival : p==Rival ? Mine : null)?.Eagle?.TheftThrough>State.Round;

    private void EndEagleRound(SpiritState p,SpiritState target)
    {
        if(p.Eagle is not {} memory)return;
        if(!p.Died && !target.Died && Has(p,3463) && target.StageLockTurns==0 &&
            memory.PreviousPositive>HarpyEagleRules.Positive(p)) Up(target,1,-1);
        if(memory.CryThrough>State.Round)
        {
            ref var fx=ref Fx(target);
            target.ExtraPp=memory.CryThrough>State.Round+1 || fx.Extra>0 || fx.ExtraFloor>0 || fx.Electron>0;
        }
    }

    private void EagleCast(bool mine,SpiritState p,SpiritState target,CombatSkill move,bool miss)
    {
        uint round=State.Round+1;
        var memory=(p.Eagle??new()) with {LastAction=round};
        if(move.Id==3464 && memory.Continuing(State.Round))
        {
            var follow=memory.Follow(target.Hp,State.Round>memory.Start, !miss);
            p.Eagle=memory;
            if(miss)return;
            Damage(target,follow.Damage,element:move.Property);
            if(follow.RestorePp>0) OtherPp(p,0,follow.RestorePp);
            if(!p.Died && follow.Returned.Length>0) HarpyEagleRules.ReturnStages(p,follow.Returned);
            return;
        }
        int bonus=memory.Bonus;
        if(move.DamageType is 1 or 2 && memory.Boosts>0) memory=memory with {Boosts=memory.Boosts-1};
        p.Eagle=memory with {Start=0};
        switch(move.Id)
        {
            case 3463:
                Cleanse(p);
                Heal(p,HarpyEagleRules.Heal(p));
                if(p.Died)return;
                if(p.StageLockTurns==0){Up(p,0);Up(p,1);Up(p,4);}
                Guard(p,3463,5,true);
                Summon(6,5);
                break;
            case 3464:
                p.Eagle=HarpyEagleRules.StartCombo(p,memory,round,miss);
                if(miss)return;
                if(!RejectStatus(target,8)) Stop(target,8);
                if(p.StageLockTurns==0) Array.Clear(p.Stages);
                Power(p,target,move,bonus);
                break;
            case 3465:
                OtherPp(target,0,-1);
                if(p.StageLockTurns==0)
                {
                    var cry=HarpyEagleRules.Cry(p,target);
                    if(cry.Reset>0)
                    {
                        for(int i=0;i<p.Stages.Length;i++) if(i is not (0 or 1 or 4) && p.Stages[i]>0) p.Stages[i]=0;
                        Damage(target,cry.Splash,element:move.Property);
                        Bench(!mine,cry.Splash);
                    }
                }
                Power(p,target,move,bonus);
                if(p.Died)return;
                if(HarpyEagleRules.Positive(p)==0)
                {
                    OtherPp(target,0,-1);
                    int drain=target.MaxHp/5;
                    Damage(target,drain,element:move.Property);
                    Heal(p,drain);
                    if(!p.Died && p.StageLockTurns==0) Up(p,0);
                }
                else
                {
                    p.Eagle=p.Eagle with {CryThrough=round+2};
                    target.ExtraPp=true;
                }
                break;
            case 3466:
                int levels=HarpyEagleRules.Theft(p)??1;
                OtherPp(p,3466,1);
                Span<int> available=stackalloc int[p.Stages.Length];
                int count=0;
                for(int i=0;i<p.Stages.Length;i++) if(p.Stages[i]<=0) available[count++]=i;
                if(count>0 && p.StageLockTurns==0) Up(p,available[LeagueRoll(mine,count)]);
                p.Eagle=p.Eagle with {TheftThrough=round+3};
                bool blocked=!AdviceField.CanSummon(Field,13,catalog);
                Summon(13,4);
                if(blocked && target.StageLockTurns==0)
                    for(int i=0;i<target.Stages.Length;i++) if(target.Stages[i]>0)
                    {
                        Up(target,i,-levels);
                        if(p.StageLockTurns==0) Up(p,i,levels);
                    }
                Power(p,target,move,bonus);
                break;
        }
    }
}
