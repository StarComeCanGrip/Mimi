using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed partial class CombatRules
{
	private uint? _guardRound;
	private readonly HashSet<uint> _guardActors = new();
	private readonly Dictionary<(uint Owner, byte Index, uint Skill), int> _guardDurations = new();
	private readonly HashSet<(uint Owner, byte Index, uint Skill)> _confirmedGuards = new();
	private readonly HashSet<uint> _interruptedOwners = new();
	private readonly HashSet<(uint Owner, int Index)> _missedActions = new();
	private readonly List<ContinuationEffectNotice> _guardNotices = new();

	internal IEnumerable<ContinuationEffectNotice> GuardNotices(uint round) => _guardNotices.Where(notice => notice.Round == round);

	private void ClearGuardRound()
	{
		_guardActors.Clear();
		_guardDurations.Clear();
		_confirmedGuards.Clear();
		_interruptedOwners.Clear();
		_missedActions.Clear();
	}

	private sealed class GuardSettlement(FightResult result, CombatCatalog? catalog, Action<string>? trace, uint elapsed)
	{
		public FightResult Result { get; } = result;
		public uint Round => Result.Round;
		public CombatCatalog? Catalog { get; } = catalog;
		public Action<string>? Trace { get; } = trace;
		public uint Elapsed { get; } = elapsed;
		public int ActionCount { get; set; }
		public HashSet<GuardState> Started { get; } = new();
		public HashSet<GuardState> Repeated { get; } = new();
	}

	public void UpdateGuards(FightResult res, CombatCatalog? cat, Action<string>? trace, IReadOnlySet<uint>? interruptedOwners = null)
	{
		_guardNotices.Clear();
		if (res.Round < _guardRound) return;
		foreach (var spirit in AllSpirits) spirit.ImportPrimaryGuard();

		uint elapsed = _guardRound.HasValue ? res.Round - _guardRound.Value : 1;
		if (elapsed != 0)
		{
			_guardRound = res.Round;
			ClearGuardRound();
		}
		if (interruptedOwners != null) _interruptedOwners.UnionWith(interruptedOwners);
		var settlement = new GuardSettlement(res, cat, trace, elapsed);
		foreach (var block in res.Blocks)
		{
			if (block.Value is not AttackResInfo action) continue;
			settlement.ActionCount++;
			if (res.wi2gqyHa9Yj?.B8VgUVEvgv7(settlement.ActionCount) == true) continue;
			ObserveGuardAction(settlement, action);
		}

		bool terminalOnly = res.CombatResInfo is { Finished: not 0 } && !res.Blocks.Any(block =>
			block.Value is AttackResInfo { SkillType: 1 or 5 } or BuffAffect);
		foreach (var spirit in AllSpirits)
		{
			bool mine = _model.MySpirits.Contains(spirit);
			if (!terminalOnly)
			{
				foreach (var guard in spirit.GuardEffects.Values)
					AdvanceGuard(settlement, spirit, guard, mine);
			}
			RefreshComputationGuard(settlement, spirit, Owner(mine));
		}
		RemoveTerminatedGuards(res);
		RefreshPermanentGuards(cat);
		GuardLifecycle.Apply(cat);
		GuardFormula.ApplyPrisonRemaining(res.Round, terminalOnly);
		foreach (var spirit in AllSpirits) spirit.ProjectPrimaryGuard();
		RefreshGuardMarks();
	}

	private void ObserveGuardAction(GuardSettlement settlement, AttackResInfo action)
	{
		uint owner = action.OffenseId;
		if (!TrySide(owner, out bool mine)) return;
		var team = Team(mine);
		int active = ActiveIndex(mine);
		byte index = action.OffenseIndex;
		uint skillId = action.SkillId;
		if (CombatModel.RRygvoGfYoa(action) && !(action.SkillType == 1 && mine &&
			_model.GetActionRequestTracker().HasMatchingAck(settlement.Round, index, skillId)))
		{
			TrackRepeatedGuard(settlement, BattleState.Find(team, index), skillId);
			return;
		}

		var (duration, primary) = ResolveGuardEvidence(owner, index, skillId);
		bool allowBench = primary && skillId is 2622 or 3383;
		var key = (owner, index, skillId);
		bool changed = primary && duration.HasValue && (!_guardDurations.TryGetValue(key, out int previous) || previous != duration.Value);
		bool firstAction = action.SkillType is >= 1 and <= 4 && (action.SkillType != 1 || index == active || allowBench) && _guardActors.Add(owner);
		if (action.SkillType is not (1 or 5)) return;
		if (action.IsMiss) _missedActions.Add((owner, index));
		if (action.SkillType != 1 || !(firstAction || changed || (primary && duration == null)))
		{
			TrackRepeatedGuard(settlement, team.FirstOrDefault(spirit => spirit.Index == index), skillId);
			return;
		}

		var caster = team.FirstOrDefault(spirit => spirit.Index == index && (index == active || allowBench) && !spirit.Died);
		if (caster != null)
		{
			foreach (uint replaced in caster.GuardEffects.Keys.Where(old => ControlGuard.ReplacesGuard(skillId, old)).ToArray())
			{
				settlement.Trace?.Invoke($"guard-replaced old=0x{replaced:X} by=0x{skillId:X} round={settlement.Round}");
				caster.RemoveGuard(replaced);
			}
		}
		var skill = settlement.Catalog?.Skill(skillId);
		var rule = RuleBook.Skill(skillId);
		var (turns, source) = ResolveGuardDuration(action, caster, settlement.Catalog, skill, rule, duration);
		string name = skill?.Name ?? rule?.Name ?? "";
		string scope = GuardFormulaObserver.Supports(skillId) ? GuardFormulaObserver.Scope(skillId) : rule?.GuardKnowledgeScope ?? "AllAbnormal";
		if (turns > 0)
		{
			if (index != active && !allowBench) return;
			foreach (var spirit in team)
			{
				if (spirit.Index != index || spirit.Died) continue;
				int actual = AdjustExhaustedGuard(spirit, skillId, rule, turns);
				var guard = spirit.GetOrCreateGuard(skillId);
				guard.RefreshedAtRound = guard.Active && guard.Skill == name ? settlement.Round : 0;
				guard.SetDuration(actual);
				guard.CountdownUnknown = skillId == 2622 && index != active;
				StartGuard(settlement, guard, skillId, name, scope, source);
				if (duration.HasValue) _guardDurations[key] = actual;
				if (primary) _confirmedGuards.Add(key);
				settlement.Trace?.Invoke($"guard-skill 0x{skillId:X} '{skill?.Name}' turns={actual} round={settlement.Round}");
			}
			return;
		}
		if (!primary) return;
		if (duration == 0 && _confirmedGuards.Remove(key)) caster?.RemoveGuard(skillId);
		if (duration.HasValue || caster == null) return;
		if (skillId == 2035)
		{
			caster.RemoveGuard(skillId);
			return;
		}
		var unknown = caster.GetOrCreateGuard(skillId);
		unknown.SetDuration(0);
		unknown.CountdownUnknown = true;
		var range = GuardFormula.ResolveRange(owner, index, skillId);
		unknown.MinimumTurns = range?.Min ?? 0;
		unknown.MaximumTurns = range?.Max ?? 0;
		StartGuard(settlement, unknown, skillId, name, scope, GuardSource.Inferred);
		_guardDurations.Remove(key);
		_confirmedGuards.Add(key);
	}

	private static void TrackRepeatedGuard(GuardSettlement settlement, SpiritState? spirit, uint skillId)
	{
		if (spirit?.GuardEffects.GetValueOrDefault(skillId) is { Active: true } guard) settlement.Repeated.Add(guard);
	}

	private static void StartGuard(GuardSettlement settlement, GuardState guard, uint skillId, string name, string scope, GuardSource source)
	{
		guard.StartedAtRound = guard.LastSettledRound = settlement.Round;
		guard.ElapsedTurns = 1;
		guard.SkillId = skillId;
		guard.Skill = name;
		guard.Scope = scope;
		guard.Source = source;
		settlement.Started.Add(guard);
	}

	private (int? Turns, bool Primary) ResolveGuardEvidence(uint owner, byte index, uint skillId)
	{
		int? duration = GuardFormula.Resolve(owner, index, skillId);
		bool primary = GuardFormula.IsConfirmedPrimary(owner, index, skillId);
		return skillId switch
		{
			2622 => (A101Guard.Resolve(owner, index), A101Guard.IsConfirmedPrimary(owner, index)),
			2509 => (CrownGuard.ResolveDuration(owner, index), CrownGuard.IsConfirmedPrimary(owner, index)),
			2103 or 2104 => (DawnGuard.ResolveDuration(owner, index, skillId), DawnGuard.IsConfirmedPrimary(owner, index, skillId)),
			_ => (duration, primary)
		};
	}

	private static bool UsesGuardFormula(uint skillId) => GuardFormulaObserver.Supports(skillId) || skillId is 2622 or 2103 or 2104 or 2509;

	private (int Turns, GuardSource Source) ResolveGuardDuration(AttackResInfo action, SpiritState? caster, CombatCatalog? catalog,
		CombatSkill? skill, SkillRule? rule, int? duration)
	{
		uint skillId = action.SkillId;
		int variable = ControlGuard.KnownVariableTurns(skillId, caster);
		int? team = GuardConditionalRules.ResolveTeamDuration(skillId, _model, catalog, action.OffenseId, action.OffenseIndex);
		bool verified = rule is { GuardTurns: > 0, Source: SourceMark.Verified or SourceMark.Server, GuardKnowledgeSource.Length: 0 };
		int turns = skillId switch
		{
			3121 or 3303 => team.GetValueOrDefault(),
			2393 => duration ?? variable,
			3915 => Computation.yc5gR0U1Obw(action.OffenseId, action.OffenseIndex).GetValueOrDefault(),
			_ when UsesGuardFormula(skillId) => duration.GetValueOrDefault(),
			_ when variable > 0 => variable,
			_ when verified || rule is { GuardTurns: > 0, GuardKnowledgeSource.Length: > 0 } => rule!.GuardTurns,
			_ when GuardKnowledgeCatalog.MkNgAr3KnyQ(skillId) => 0,
			_ => ControlGuard.SpecifiedTurns(skill?.Description)
		};
		var source = GuardSource.Inferred;
		if (!duration.HasValue && !team.HasValue)
		{
			if (variable > 0) source = GuardSource.Verified;
			else if (verified) source = rule!.Source == SourceMark.Server ? GuardSource.Server : GuardSource.Verified;
		}
		return (turns, source);
	}

	private static int AdjustExhaustedGuard(SpiritState spirit, uint skillId, SkillRule? rule, int turns)
	{
		if (UsesGuardFormula(skillId) || !spirit.PpKnown || rule?.Effect(SkillEffectKind.Guard) is not { Value: > 0 } effect) return turns;
		int slot = Array.IndexOf(spirit.SkillIds, (ushort)skillId);
		return slot >= 0 && spirit.Pps[slot] == 0 ? effect.Value : turns;
	}
}
