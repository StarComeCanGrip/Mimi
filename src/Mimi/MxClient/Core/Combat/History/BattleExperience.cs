using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Behavior;

namespace MxClient.Core.Combat;

internal sealed record ExperienceBoard(int Weather, int WeatherLeft, bool MyBud, bool RivalBud,
	AdvicePet[] Mine, AdvicePet[] Rival)
{
	internal static ExperienceBoard Capture(BattleState state) => new(state.WeatherId, state.WeatherLeft,
		state.MyLingYa, state.RivalLingYa, Team(state.MySpirits, state.MyActiveIndex, state.Round, state.MyGuardianStats), Team(state.RivalSpirits, state.RivalActiveIndex, state.Round, state.RivalGuardianStats));

	private static AdvicePet[] Team(List<SpiritState> team, int active, uint round, GuardianPetStats? guardian) => team
		.Where(pet => pet.Id != 0 && pet.Index is >= 1 and <= 6).Take(6)
		.Select(pet => AdviceBoard.Project(pet, pet.Index == active, null, round) with { Guardian = guardian }).ToArray();
}

internal sealed record ExperienceAction(string Side, int Index, string Kind, byte Type, uint? Skill = null,
	int? SwitchTo = null, bool Miss = false, bool Critical = false, ExperienceDecision? Decision = null, int DirectHit = 0, bool? TookPriorDamage = null, bool DeerRestored = false, int ObservedWhite = 0, SimEvent.HitFacts Facts = 0, ClawTrigger? Claw = null, int TargetLoss = 0,
    int PrisonHeal = 0, int PrisonPercent = 0, SimEvent.CastReceipt? Receipt = null,
    StarSettlement? Star = null);

// Keep the ordered target HP entries for replay diagnostics only. One reported
// change may cover several hits. It is never a sample for offensive stat fitting.
internal sealed record StarSettlement(int TargetSlot, int MagicDelta, int ResistDelta, HpVar[] Changes)
{
    internal static StarSettlement? Capture(AttackResInfo cast, uint opponent, int slot)
    {
        if (cast.SkillId != 3655 || opponent == 0 || opponent == cast.OffenseId || slot is < 1 or > 6)
            return null;
        int magic = 0, resist = 0;
        var changes = new List<HpVar>();
        foreach (var hit in cast.AttackAffects)
        {
            if (hit.IsPp) continue;
            if (hit.Id == cast.OffenseId && hit.Index == cast.OffenseIndex)
                magic += hit.ProVars.Ma;
            if (hit.Id != opponent || hit.Index != slot) continue;
            resist += hit.ProVars.Md;
            if (hit.HpVar is { } hp && (hp.HpV != 0 || hp.HitTimes > 0)) changes.Add(hp);
        }
        return new(slot, magic, resist, changes.ToArray());
    }
}

internal sealed record ExperienceStep(uint Round, ExperienceBoard Before, ExperienceAction[] Actions, ExperienceBoard After);

internal sealed record BattleExperience(int Version, DateTime EndedUtc, byte Mode, byte ResultCode,
	string Outcome, string? Winner, ExperienceStep[] Steps, UnresolvedChoice[]? UnresolvedChoices = null);

internal sealed class BattleExperienceSession
{
	private readonly List<ExperienceStep> _steps = [];
	internal ExperienceDecisions Decisions { get; } = new();

	internal void Submit(DecisionKey key, DecisionSource source, DisplayedChoice? choice)
	{
		if (!_closed) Decisions.Submit(key, source, choice, _steps);
	}
	private ExperienceBoard? _decision;
    private AdvicePet? _waitingPet;
    private uint _waitingRound;
	private uint _decisionRound;
	private bool _closed;

	internal static BattleExperienceSession? Start(BattleState state, bool live, bool routine, bool enabled)
	{
		if (!enabled || !live || routine || state.CombatType is not (3 or 17 or 21 or 23) ||
			state.MyUin == 0 || state.MyUin == state.RivalUin || !RecordPolicy.IsPlayer(state.CombatType, state.RivalUin))
			return null;
		return new BattleExperienceSession();
	}

	private static string? Side(BattleState state, uint owner) =>
		owner == state.MyUin ? "Mine" : owner == state.RivalUin ? "Rival" : null;

	internal void Ready(BattleState state)
	{
		uint round = state.Round + 1;
		if (_decisionRound == round) return;
		_decisionRound = round;
		_decision = Before(state);
	}

	internal ExperienceBoard? Before(BattleState state, uint? round = null)
	{
		if (_closed) return null;
		if (round == _decisionRound && _decision != null) return _decision;
		try { return ExperienceBoard.Capture(state); }
		catch (Exception error)
		{
			Fail(error);
			return null;
		}
	}

	internal void Switched(ExperienceBoard? before, BattleState state, ReplaceSpirit change)
	{
		if (_closed || before == null || change.OldIndex == change.NewIndex || change.NewIndex is < 1 or > 6 ||
			Side(state, change.Id) is not string side) return;
		try
		{
			var team = side == "Mine" ? before.Mine : before.Rival;
			int active = side == "Mine" ? state.MyActiveIndex : state.RivalActiveIndex;
			if (active != change.NewIndex || team.Any(pet => pet.Active && pet.Index == active)) return;
            _decision = null;
            var action = new ExperienceAction(side, change.OldIndex, "Switch", change.Type, SwitchTo: active);
            var after=ExperienceBoard.Capture(state);
            // A waiting player may have submitted a skill before the replacement
            // packet. Its cost belongs to the upcoming action, never to the swap.
            if(side=="Rival" && change.Type is 17 or 21 && before.Rival.Any(q=>q.Active && q.Hp==0) &&
                before.Mine.FirstOrDefault(q=>q.Active && q.Hp>0) is {} waiting)
            {
                _waitingPet=waiting;
                _waitingRound=state.Round+1;
                after=BeforeQueuedCost(after,waiting);
            }
            _steps.Add(new(state.Round + 1, before, [Decisions.Confirm(state.Round + 1, action)], after));
		}
		catch (Exception error) { Fail(error); }
	}

    internal static ExperienceBoard BeforeQueuedCost(ExperienceBoard board,AdvicePet waiting)
    {
        int pos=Array.FindIndex(board.Mine,p=>p.Active && p.Index==waiting.Index && p.Species==waiting.Species);
        if(pos<0)return board;
        var pet=board.Mine[pos];
        int changed=0;
        AdviceMove? Restore(AdviceMove? old,AdviceMove? current)
        {
            if(old?.Pp is not byte previous || current?.Pp is not byte pp || old.Id!=current.Id || previous==pp)return current;
            changed+=previous-pp is >=1 and <=3?1:2;
            return current with {Pp=previous};
        }
        var restored=pet with {Slot1=Restore(waiting.Slot1,pet.Slot1),Slot2=Restore(waiting.Slot2,pet.Slot2),
            Slot3=Restore(waiting.Slot3,pet.Slot3),Slot4=Restore(waiting.Slot4,pet.Slot4)};
        if(changed!=1)return board;
        var mine=(AdvicePet[])board.Mine.Clone();
        mine[pos]=restored;
        return board with {Mine=mine};
    }

	internal void Settled(ExperienceBoard? before, BattleState state, FightResult result, ContinuationMechanics continuations)
	{
		if (_closed || before == null) return;
		try
		{
            if(_waitingPet!=null && _waitingRound==result.Round)before=BeforeQueuedCost(before,_waitingPet);
            _waitingPet=null;
			var actions = new List<ExperienceAction>();
			int order = 0;
			foreach (var block in result.Blocks)
			{
				if (block.Value is not AttackResInfo attack) continue;
				order++;
				if (Side(state, attack.OffenseId) is not string side) continue;
				if (attack.SkillType == 2 && attack.SkillId is >= 1 and <= 6)
				{
					int target = (int)attack.SkillId;
					if (_steps.AsEnumerable().Reverse().TakeWhile(step => step.Round == result.Round)
						.Any(step => step.Actions.Any(action => action.Kind == "Switch" && action.Side == side && action.SwitchTo == target))) continue;
					actions.Add(new(side, attack.OffenseIndex, "Switch", attack.SkillType, SwitchTo: target));
					continue;
				}
				uint? skill = attack.SkillType is 1 or 5 && attack.SkillId is > 0 and <= ushort.MaxValue ? attack.SkillId : null;
				string kind = skill == null ? "Other" : attack.SkillType == 5 ? "Effect" :
					continuations.IsConfirmedContinuation(attack, order) ? "Continuation" : "Skill";
                ClawTrigger? claw=null;
                if(skill==3279 && !attack.IsMiss && kind=="Skill")
                {
                    bool own=side=="Mine";
                    var user=(own?before.Mine:before.Rival).FirstOrDefault(x=>x.Index==attack.OffenseIndex);
                    var foe=(own?before.Rival:before.Mine).FirstOrDefault(x=>attack.DefenseIndex is >=1 and <=6?x.Index==attack.DefenseIndex:x.Active);
                    if(user!=null && foe!=null)
                        claw=ClawEffects.Observed(result.Blocks.Select(b=>b.Value).OfType<AttackResInfo>().Take(order-1),
                            attack,user.Hp,own?state.RivalUin:state.MyUin,foe.Index,foe.Hp);
                }
                uint opponent = side=="Mine" ? state.RivalUin : state.MyUin;
                int targetSlot = attack.DefenseIndex is >=1 and <=6 ? attack.DefenseIndex :
                    side=="Mine" ? state.RivalActiveIndex : state.MyActiveIndex;
                var facts=SimEvent.Inspect(attack,side=="Mine"?state.RivalActive:state.MyActive,opponent);
                if(skill==3913 && !attack.IsMiss && kind=="Skill")
                {
                    var party=side=="Mine"?before.Mine:before.Rival;
                    facts|=SimEvent.PandoraFacts(attack.OffenseIndex,
                        party.Any(q=>q.Index==attack.OffenseIndex && q.TalentId==127 && q.TalentLevel>0),
                        party.Select(q=>(q.Index,(int)q.Hp,q.PandoraShadow)));
                }
                var openingActor=skill is 2690 or 2810?(side=="Mine"?before.Mine:before.Rival)
                    .FirstOrDefault(q=>q.Index==attack.OffenseIndex):null;
				actions.Add(new(side, attack.OffenseIndex, kind, attack.SkillType, skill, Miss: attack.IsMiss, Critical: attack.IsShaut, DirectHit: DuelReading.CleanHit(attack),Claw:claw,
                    Facts:facts,
                    Receipt:kind=="Skill"?SimEvent.ReadReceipt(attack,opponent,targetSlot,
                        skill==3903?result.Blocks.Select(b=>b.Value).OfType<AttackResInfo>().Take(order-1):null,
                        openingPp:openingActor?.Moves().FirstOrDefault(m=>m.Id==2690)?.Pp??0,
                        afterPp:skill==2690?SimEvent.RuinPpAt(BattleState.Find(side=="Mine"?state.MySpirits:state.RivalSpirits,attack.OffenseIndex))??-1:-1,
                        maxHp:openingActor?.MaxHp??0):null,
                    PrisonHeal:kind=="Skill"?VeilRules.GuardReceipt(attack):0,
                    PrisonPercent:skill==3817 && kind=="Skill"?attack.MyDetreat:0,
                    TargetLoss:SimEvent.TargetHpLoss(attack,opponent,targetSlot),
                    Star:skill==3655 ? StarSettlement.Capture(attack,opponent,targetSlot) : null,
                    ObservedWhite:kind=="Skill"?SimEvent.WhiteFromHeal(attack,
                        BattleState.Find(side=="Mine"?state.MySpirits:state.RivalSpirits,attack.OffenseIndex)):0,
                    DeerRestored:SimEvent.DeerRecovery(attack,side=="Mine"?state.RivalActive:state.MyActive,
                        side=="Mine"?state.RivalUin:state.MyUin,
                        BattleState.Find(side=="Mine"?state.MySpirits:state.RivalSpirits,attack.OffenseIndex)),
                    TookPriorDamage: skill==3008 && kind=="Skill"
                        ? DuelReading.TookDamage(result.Blocks.Select(b=>b.Value).OfType<AttackResInfo>().Take(order-1),
                            attack,side=="Mine"?state.RivalUin:state.MyUin) : null));
			}
			_steps.Add(new(result.Round, before, actions.Select(action => Decisions.Confirm(result.Round, action)).ToArray(), ExperienceBoard.Capture(state)));
			if (_decisionRound <= result.Round) _decision = null;
		}
		catch (Exception error) { Fail(error); }
	}

    // A truncated replay can still be audited. Keep it out of completed-game training.
    internal BattleExperience? AuditSnapshot(byte mode) => !_closed && _steps.Count>0
        ? new(1,DateTime.UnixEpoch,mode,0,"Incomplete",null,_steps.ToArray(),Decisions.Unresolved()) : null;

	internal BattleExperience? Finish(byte mode, byte result)
	{
		if (_closed || result == 0) return null;
		_closed = true;
		string outcome = result switch { 2 => "Win", 1 => "Loss", 3 => "Escape", _ => "Unknown" };
		string? winner = result switch { 2 => "Mine", 1 => "Rival", _ => null };
		return new(1, DateTime.UtcNow, mode, result, outcome, winner, _steps.ToArray(), Decisions.Unresolved());
	}

	private void Fail(Exception error)
	{
		_closed = true;
		_steps.Clear();
		System.Diagnostics.Trace.TraceWarning("对局经验提取失败：{0}", error.GetType().Name);
	}
}
