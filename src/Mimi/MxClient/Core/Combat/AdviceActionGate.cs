using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Behavior.Recovered;

namespace MxClient.Core.Combat;

internal readonly record struct AdviceAction(int Actor, ushort Skill, int Target, uint Species, bool Replacement = false);

internal sealed class AdviceActionGate
{
	private const int SelectionRetryMs = 250;
	private const int ReplacementRetryMs = 500;
	private readonly record struct Turn(int Generation, DateTime Start, uint Round);
	private sealed class Choice
	{
		internal long RetryAt;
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
		if (advice == null) return null;
		// A forced replacement with only one legal target needs no model choice.
		if (waitingForModel && !advice.FromCodex && (!actor.Died || state.MySpirits.Any(pet =>
			pet.Index != -advice.Slot && BattleAdvisor.CanEnter(state, pet)))) return null;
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
			if (result is null or CombatBarClickResult.Waiting or CombatBarClickResult.SelectionBarClosed or CombatBarClickResult.Unavailable)
			{
				choice.RetryAt = now + (action.Replacement ? ReplacementRetryMs : SelectionRetryMs);
				return result == null ? null : CombatBarClickResult.Waiting;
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
