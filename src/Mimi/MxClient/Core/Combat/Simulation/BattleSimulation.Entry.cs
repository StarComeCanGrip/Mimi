using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void Switch(bool mine,int index,bool voluntary=false,bool forced=false)
    {
        var old = Lead(mine);
        var next = BattleState.Find(Team(mine),index) ?? throw new InvalidOperationException("换宠目标不存在");
        ref var foe=ref Fx(Lead(!mine));
        if(old.Died && Carries(old,3228) && foe.Ladder.Visit.LionSealThrough>State.Round)
            foe.Ladder.Visit.LionSealThrough=State.Round+1;
        SalemSwitch(old,Lead(!mine));
        Fx(old).Dispel.ExecuteThrough=0;
        HickoryLeave(mine,old,next);
        JanNormalSwitch(old,next,Lead(!mine));
        JanStoneExit(old);
        JanMachineExit(old);
        OathExit(old,Lead(!mine),forced,old.Died);
        ArsenalExit(old,Lead(!mine));
        WuSwitch(old,next,Lead(!mine),voluntary);
        Fx(old).RevealReverse=foe.RevealReverse=0;
        LeaveStarLock(mine,old);
        bool milk=Has(old,3901);
        if(foe.WeakTurns>0 && !foe.SelfWeak) foe.WeakTurns=-1;
        if(Has(old,2635)) ProtectTeamFromExpulsion(mine);
        if(old.Eagle?.CryThrough>State.Round) Lead(!mine).ExtraPp=foe.Extra>0 || foe.ExtraFloor>0 || foe.Electron>0;
        HarpyEagleRules.EndMatchup(old,Lead(!mine));
        if(ladder)
        {
            WheelLeave(old,next,false);
            LeaveLadder(old,Lead(!mine));
        }
        old.GuardEffects.Clear(); old.Guard.Clear();
        if(!old.Died && Fx(old).Ladder.Awakening>0)
            old.GetOrCreateGuard(1604).SetDuration(Fx(old).Ladder.Awakening);
        old.ImmuneStatus=0; old.ImmuneDebuff=old.FieldStatusKnown=false;
        Fx(old).TigerArmor=Fx(old).Frenzy=0;
        LeaveLeaguePet(old);
        Fx(old).ChaiKe=default;
        Fx(next).TigerEntry=BloodRules.HasAwakenedTalent(next,41);
        old.Shield=0;
        LeaveDragonflyStorage(old);
        // Ordinary switches preserve stages. Temporary guard turns end on exit.
        Fx(old).Hunt=Fx(old).CloudShield=Fx(old).BoostPriority=Fx(old).SongHits=0;
        if(!old.Died && BloodRules.HasAwakenedTalent(next,114))
            foreach(var ally in Team(mine)) Fx(ally).Sketch=ally==old;
        Fx(old).SeaDrain=Fx(old).SeaDefense=false;
        Fx(old).SeaTargets=0;
        Fx(old).MistHeal=Fx(old).DrainChange=false;
        Fx(old).Storm=Fx(old).Marks=Fx(old).RepeatLeft=Fx(old).Total=Fx(old).LastSkill=0;
        Fx(old).SnowHitsLeft=0;
        State.Claws=State.Claws.Exit(mine);
        LeaveLucifer(old,Lead(!mine));
        LeaveNightKing(old);
        EnterNightKing(next);
        Fx(next).Entered=true;
        Fx(old).LastActive=Fx(old).Toxic=Fx(old).AlternateMark=0;
        Fx(old).Mark = Fx(old).Dodge = Fx(old).ColdSongDodge = false;
        Fx(old).TargetExpelled = Fx(old).Duel.Expel = false;
        Fx(old).Electron = 0;
        Fx(old).PersistentElectron=false;
        Fx(old).MatrixLeft=0;
        if(old.Id==3300 && Fx(Lead(!mine)).Electron>0)Fx(Lead(!mine)).PersistentElectron=true;
        Fx(old).Duel.Marks=Fx(old).Duel.Uses=Fx(old).Duel.Reverse=0;
        Fx(old).NextReverse=Fx(old).UncertainReverse=false;
        Fx(old).PierceTurns=0;
        // These effects belong to the active target. Switching that target clears
        // them. Switching the pet that applied the effect leaves them intact.
        Weaken(old,0,100);
        // 诅咒随换下解除，束缚留在原宠身上。换回时沿用剩余回合。
        old.Buffs.RemoveAll(b=>b.Id==10);
        Fx(old).ReverseIncoming=0;
        Fx(old).FallenTreatment=false;
        old.TalentDisplayMarks.Remove("veil_fog");
        old.TalentDisplayMarks.Remove("veil_blade");
        old.ExtraPp = !old.Died && Fx(old).Extra > 0;
        if (mine) State.MyActiveIndex = index; else State.RivalActiveIndex = index;
        // 阵亡补位发生在刚结束的自然回合，主动换宠发生在下一次出招的回合。
        if(ladder){EnterLadder(next,Lead(!mine),false,entryRound:old.Died?State.Round:null,replacement:old.Died);SeaTransfer(Lead(!mine),next);}
        if(milk)MilkTransfer(old,next,false);
        EnterLucifer(next);
        if (next.Id == 3446 && next.TalentLevel > 0)
            next.Shield = Math.Min(200,100+(next.MaxHp-next.Hp)/2);
        JadeLeave(mine,old,next,forced);
        JanEnter(next,false,old.Died); JanMachineEnter(old,next);
        MedeaEntry(mine,next);
        HickoryEnter(next);
    }
}
