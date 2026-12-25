using System;
using MxClient.Core.Behavior.Recovered;

namespace MxClient.Core.Combat;

internal readonly record struct AdviceAction(int Actor, ushort Skill, int Target, uint Species);

internal sealed class AdviceActionGate
{
	internal const int ModelWaitMs = 12000;
	private readonly record struct Turn(int Generation, DateTime Start, uint Round);
	private Turn? _turn;
	private (int Mine, int Rival) _leads;
	private long _firstChoiceAt;
	private long _retryAt;
	private int _attempts;
	private bool _done;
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
			_done = false;
			_attempts = 0;
			_retryAt = 0;
			_leads = default;
		}
		if (_done || now < _retryAt) return null;
		if (_leads != (state.MyActiveIndex, state.RivalActiveIndex))
		{
			_leads = (state.MyActiveIndex, state.RivalActiveIndex);
			_firstChoiceAt = now;
		}
		if (advice == null || (waitingForModel && !advice.FromCodex && now - _firstChoiceAt < ModelWaitMs)) return null;
		var actor = state.MyActive!;
		if (actor.Index is < 1 or > 6 || actor.Died || actor.Hp == 0) return null;
		AdviceAction action;
		if (advice.Slot is >= 1 and <= 4)
		{
			int slot = advice.Slot - 1;
			if (!state.Bar.CanAttack || !BattleAdvisor.Available(actor, slot) || actor.KnownPpAt(slot) is not > 0) return null;
			action = new(actor.Index, actor.SkillIds[slot], 0, 0);
		}
		else if (advice.Slot is >= -6 and < 0)
		{
			var target = state.MySpirits.Find(pet => pet.Index == -advice.Slot);
			if (target == null || target.Died || !BattleAdvisor.CanEnter(state, target)) return null;
			action = new(actor.Index, 0, target.Index, target.Id);
		}
		else return null;

		_busy = true;
		try
		{
			var result = click(action);
			if (result == null) return null;
			if (result == CombatBarClickResult.Waiting && ++_attempts < 5)
				_retryAt = now + 500;
			else
			{
				_done = true;
				if (result == CombatBarClickResult.Waiting) return CombatBarClickResult.Unavailable;
			}
			return result;
		}
		catch
		{
			_done = true;
			throw;
		}
		finally { _busy = false; }
	}
}
