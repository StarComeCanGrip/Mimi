using System;
using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed partial class CombatRules
{
	private void AdvanceGuard(GuardSettlement settlement, SpiritState spirit, GuardState guard, bool mine)
	{
		if (settlement.Started.Contains(guard) || (guard.Turns <= 0 && !(guard.CountdownUnknown && guard.MaximumTurns > 0))) return;
		bool active = spirit.Index == ActiveIndex(mine);
		if (!active && ControlGuard.PersistsOnBench(guard.SkillId)) return;
		uint owner = Owner(mine);
		uint delta = settlement.Elapsed;
		bool interrupted = _interruptedOwners.Contains(owner);
		if (ControlGuard.PausesWhenInterrupted(guard.SkillId) || interrupted)
		{
			if (settlement.Round <= guard.LastSettledRound) return;
			if (!settlement.Repeated.Contains(guard))
			{
				bool missed = ControlGuard.PausesAfterMiss(guard.SkillId) && _missedActions.Contains((owner, spirit.Index));
				if (missed) return;
				bool confirmed = active && guard.StartedAtRound != 0 &&
					settlement.Result.wi2gqyHa9Yj?.I5mgUI3YUQl(owner, (byte)spirit.Index, guard.SkillId) == true;
				if (!confirmed && (delta == 0 || interrupted)) return;
			}
			delta = 1;
		}
		if (delta != 0) guard.LastSettledRound = settlement.Round;
		if (guard.ElapsedTurns > 0) guard.ElapsedTurns += (int)delta;
		if (guard.SkillId == QiYunSkill && !guard.CountdownUnknown && guard.ElapsedTurns > 1 &&
			delta != 0 && delta <= (uint)guard.Turns && active && !spirit.Died)
			RecordGuardNotice(settlement, spirit, owner, guard);

		if (guard.CountdownUnknown && guard.MaximumTurns > 0)
		{
			if (delta >= (uint)guard.MaximumTurns)
			{
				guard.Clear();
				return;
			}
			guard.MinimumTurns = Math.Max(0, guard.MinimumTurns - (int)delta);
			guard.MaximumTurns -= (int)delta;
			if (guard.MinimumTurns == guard.MaximumTurns) guard.SetDuration(guard.MinimumTurns);
			return;
		}
		if (delta < (uint)guard.Turns)
		{
			guard.Turns -= (int)delta;
			return;
		}
		if (guard.SkillId == 1605 && guard.ElapsedTurns == 3 && settlement.Elapsed == 1 && settlement.ActionCount > 0 &&
			active && !spirit.Died && !settlement.Repeated.Contains(guard))
			RecordGuardNotice(settlement, spirit, owner, guard);
		guard.Clear();
	}

	private void RecordGuardNotice(GuardSettlement settlement, SpiritState spirit, uint owner, GuardState guard)
	{
		_guardNotices.Add(new ContinuationEffectNotice(settlement.Round, settlement.ActionCount, owner, (byte)spirit.Index,
			guard.SkillId, ImplicitContinuationCatalog.GuardPhase(guard), Permanent: false, IsGuard: true));
	}

	private void RefreshComputationGuard(GuardSettlement settlement, SpiritState spirit, uint owner)
	{
		int? remaining = Computation.yc5gR0U1Obw(owner, (byte)spirit.Index);
		if (remaining is null or 0)
		{
			spirit.RemoveGuard(3915);
			return;
		}
		if (remaining < 0) return;
		var guard = spirit.GetOrCreateGuard(3915);
		guard.SetDuration(remaining.Value);
		guard.SkillId = 3915;
		guard.Skill = settlement.Catalog?.Skill(3915)?.Name ?? "思维跳跃";
		guard.Source = GuardSource.Inferred;
		guard.Scope = "AllAbnormal";
		guard.LastSettledRound = settlement.Round;
	}

	private void RemoveTerminatedGuards(FightResult result)
	{
		foreach (var spirit in AllSpirits)
		{
			uint owner = Owner(_model.MySpirits.Contains(spirit));
			if (DessertGuard.WasTerminated(owner, spirit.Index)) spirit.RemoveGuard(3761);
		}
		foreach (var block in result.Blocks)
		{
			if (block.Value is not AttackResInfo { SkillId: 2622, SkillType: 1 or 5, SuperformType: 2 or 4 } action ||
				A101Guard.IsConfirmedPrimary(action.OffenseId, action.OffenseIndex) || !TrySide(action.OffenseId, out bool mine)) continue;
			var caster = Team(mine).FirstOrDefault(spirit => spirit.Index == action.OffenseIndex);
			if (caster?.Id == 2930) caster.RemoveGuard(2622);
		}
	}
}
