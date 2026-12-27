using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Behavior.Recovered;

namespace MxClient.Core.Combat;

internal readonly record struct AdviceAction(int Actor, ushort Skill, int Target, uint Species, bool Replacement = false);

internal sealed class AdviceActionGate
{
	internal const int ModelWaitMs = 13000;
	private const int SelectionWindowMs = 15000;
	private const int SelectionRetryMs = 250;
	internal const int ReplacementWaitMs = 2000;
	private const int ReplacementRetryMs = 500;
	private const int AnimationProbeLimit = 45000 / ReplacementRetryMs;
	private const int ReplacementRetryLimit = 14000 / ReplacementRetryMs;
	private readonly record struct Turn(int Generation, DateTime Start, uint Round);
	private sealed class Choice
	{
		internal (int Mine, int Rival) Leads;
		internal long FirstChoiceAt;
		internal long RetryAt;
		internal int AnimationProbes;
		internal int Attempts;
		internal bool Done;
	}

	private Turn? _turn;
	private readonly Dictionary<int, Choice> _choices = new();
	private bool _busy;

	internal CombatBarClickResult? TryClick(BattleSnapshot snapshot, BattleAdvice? advice, bool waitingForModel,
		long now, Func<AdviceAction, CombatBarClickResult?> click)
	{
		if (_busy || !BattleAdvisor.CanChoose(snapshot)) return null;
		var state = snapshot.State;
		var turn = new Turn(snapshot.BroadcastGeneration, state.StartedAt, state.Round);
		if (_turn != turn)
		{
			if (_turn is { } previous && previous.Generation == turn.Generation && previous.Start == turn.Start &&
				previous.Round > turn.Round) return null;
			_turn = turn;
			_choices.Clear();
		}
		var actor = state.MyActive!;
		if (actor.Index is < 1 or > 6 || (actor.Hp == 0 && !actor.Died)) return null;
		int phase = actor.Died ? actor.Index : 0;
		if (!_choices.TryGetValue(phase, out var choice))
			_choices[phase] = choice = new Choice();
		if (choice.Done || now < choice.RetryAt) return null;
		bool probingReplacement = actor.Died && snapshot.Phase == DecisionPhase.Animation;
		if (probingReplacement && choice.AnimationProbes >= AnimationProbeLimit) return null;
		if (choice.Leads != (state.MyActiveIndex, state.RivalActiveIndex))
		{
			choice.Leads = (state.MyActiveIndex, state.RivalActiveIndex);
			choice.FirstChoiceAt = !actor.Died && snapshot.DecisionOpenedAtMs is long openedAt ? Math.Min(now, openedAt) : now;
		}
		if (!actor.Died && now - choice.FirstChoiceAt >= SelectionWindowMs)
		{
			choice.Done = true;
			return CombatBarClickResult.SelectionBarClosed;
		}
		if (advice == null) return null;
		if (waitingForModel && !advice.FromCodex)
		{
			int wait = actor.Died ? ReplacementWaitMs : ModelWaitMs;
			if (now - choice.FirstChoiceAt < wait && (!actor.Died || state.MySpirits.Any(pet =>
				pet.Index != -advice.Slot && BattleAdvisor.CanEnter(state, pet)))) return null;
		}
		AdviceAction action;
		if (advice.Slot is >= 1 and <= 4)
		{
			int slot = advice.Slot - 1;
			if (actor.Died || !state.Bar.CanAttack || !BattleAdvisor.Available(actor, slot) || actor.KnownPpAt(slot) is not > 0) return null;
			action = new(actor.Index, actor.SkillIds[slot], 0, 0);
		}
		else if (advice.Slot is >= -6 and < 0)
		{
			var target = state.MySpirits.Find(pet => pet.Index == -advice.Slot);
			if (target == null || target.Died || !BattleAdvisor.CanEnter(state, target)) return null;
			action = new(actor.Index, 0, target.Index, target.Id, actor.Died);
		}
		else return null;

		_busy = true;
		try
		{
			var result = click(action);
			if (result == null)
			{
				choice.RetryAt = now + SelectionRetryMs;
				return null;
			}
			if (result is CombatBarClickResult.Waiting or CombatBarClickResult.SelectionBarClosed or CombatBarClickResult.Unavailable)
			{
				if (!action.Replacement)
				{
					choice.RetryAt = now + SelectionRetryMs;
					return CombatBarClickResult.Waiting;
				}
				if (probingReplacement)
				{
					choice.RetryAt = now + ReplacementRetryMs;
					return ++choice.AnimationProbes < AnimationProbeLimit ? CombatBarClickResult.Waiting : CombatBarClickResult.Unavailable;
				}
				if (++choice.Attempts < ReplacementRetryLimit)
				{
					choice.RetryAt = now + ReplacementRetryMs;
					return CombatBarClickResult.Waiting;
				}
				result = CombatBarClickResult.Unavailable;
			}
			choice.Done = true;
			return result;
		}
		catch
		{
			choice.Done = true;
			throw;
		}
		finally { _busy = false; }
	}
}
