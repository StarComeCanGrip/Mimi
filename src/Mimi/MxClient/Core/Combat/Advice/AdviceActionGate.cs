using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Behavior.Recovered;

namespace MxClient.Core.Combat;

internal readonly record struct AdviceAction(int Actor, ushort Skill, int Target, uint Species, bool Replacement = false);

internal sealed class AdviceActionGate
{
	private readonly record struct Turn(int Generation, DateTime Start, uint Round);
	private sealed record Reservation(Turn Turn, uint ActorSpecies, int RivalIndex, uint RivalSpecies,
		int Slot, AdviceAction Action);
	private sealed class Choice
	{
		internal long? LastAttempt;
		internal int ReplacementRetries;
		internal bool Done;
	}

	private Turn? _turn;
	private Reservation? _reservation;
	private sealed record PendingReplacement(Turn Turn, int Actor, int Target, long SentAt, bool Warned = false);
	private PendingReplacement? _pendingReplacement;

	// 本地提交只用于去重。等到同局同回合观察到新宠，才能报告补位结果。
	internal AdviceNotice? CheckReplacement(BattleSnapshot snapshot, long now)
	{
		if (_pendingReplacement is not { } pending) return null;
		var state = snapshot.State;
		if (!snapshot.InBattle || state.Finished != 0 ||
			pending.Turn != new Turn(snapshot.BroadcastGeneration, state.StartedAt, state.Round))
		{
			_pendingReplacement = null;
			return null;
		}
		if (state.MyActive is { Id: > 0, Index: >= 1 and <= 6 } active && active.Index != pending.Actor)
		{
			_pendingReplacement = null;
			return active.Index == pending.Target
				? new(AdviceKind.Info, $"阵亡补位确认 · {active.Index} 号已上场")
				: new(AdviceKind.Warning, $"补位请求 {pending.Target} 号，实际为 {active.Index} 号，按实际阵容重新判断");
		}
		if (pending.Warned || now - pending.SentAt < 3000) return null;
		_pendingReplacement = pending with { Warned = true };
		return new(AdviceKind.Warning, $"尚未确认 {pending.Target} 号补位，请手动核对。联动不会重复提交");
	}
	internal bool Reserved => _reservation != null;
	private bool _cancelledDuringClick;

	internal void CancelReservation()
	{
		_reservation = null;
		// Flash 可在返回 Waiting 之前触发停止联动或手动接管。
		if (_busy) _cancelledDuringClick = true;
	}

	// Unlike a manual reservation, this can never be carried into the next round.
	internal void Observe(BattleSnapshot snapshot)
	{
		if (_reservation is not { } pending) return;
		var state = snapshot.State;
		if (!BattleAdvisor.CanChoose(snapshot) ||
			pending.Turn != new Turn(snapshot.BroadcastGeneration, state.StartedAt, state.Round) ||
			state.MyActive!.Id != pending.ActorSpecies || state.RivalActive!.Index != pending.RivalIndex ||
			state.RivalActive.Id != pending.RivalSpecies || Resolve(state, pending.Slot) != pending.Action)
			CancelReservation();
	}

	internal void ObserveRecommendation(BattleAdvice? advice)
	{
		if (_reservation is { } pending && pending.Slot != advice?.Slot) CancelReservation();
	}

	private readonly Dictionary<int, Choice> _choices = new();
	private bool _busy;

	internal static AdviceAction? Resolve(BattleState state, int slot)
	{
		var actor = state.MyActive!;
		if (!actor.Died && HardControl.StopsCommand(state,actor)) return null;
		if (slot is >= 1 and <= 4)
		{
			if (actor.Died || !state.Bar.CanAttack || !BattleAdvisor.Available(actor, slot - 1) ||
				actor.KnownPpAt(slot - 1) is not > 0) return null;
			return new(actor.Index, actor.SkillIds[slot - 1], 0, 0);
		}
		if (slot is not (>= -6 and < 0)) return null;
		var target = state.MySpirits.Find(pet => pet.Index == -slot);
		if (target == null || target.Died || !BattleAdvisor.CanEnter(state, target)) return null;
		return new(actor.Index, 0, target.Index, target.Id, actor.Died);
	}

	internal CombatBarClickResult? TryClick(BattleSnapshot snapshot, BattleAdvice? advice, bool waitingForModel,
		long? decisionRevision, Func<AdviceAction, CombatBarClickResult?> click, bool retryReservation = false)
	{
		if (_busy) return null;
		Observe(snapshot);
		// 补位开放时可能没有普通出招栏的修订号，提交前仍由微端复核本回合状态。
		if (decisionRevision == 0 && snapshot.State.MyActive?.Died != true ||
			!BattleAdvisor.CanChoose(snapshot)) return null;
		ObserveRecommendation(advice);
		if (decisionRevision == null) CancelReservation();
		if (retryReservation && !Reserved) return null;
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
		// A new UI paint is not another opportunity to submit the same action.
		// A manual request may retry a confirmed non-click without another packet.
		if (choice.Done || decisionRevision is long revision && choice.LastAttempt is long last &&
			(revision < last || revision == last && !retryReservation)) return null;
		if (advice == null) return null;
		// A forced replacement with only one legal target needs no model choice.
		if (waitingForModel && !advice.FromCodex && (!actor.Died || state.MySpirits.Any(pet =>
			pet.Index != -advice.Slot && BattleAdvisor.CanEnter(state, pet)))) return null;
		if (Resolve(state, advice.Slot) is not { } action) return null;

		_cancelledDuringClick = false;
		_busy = true;
		try
		{
			var result = click(action);
			if (result == null) return null;
			if (decisionRevision.HasValue) choice.LastAttempt = decisionRevision;
			// 补位通知可能早于游戏换宠面板。仅在明确未点选时，给原目标两次定时复核机会。
			bool retryReplacement = result == CombatBarClickResult.Unavailable && action.Replacement &&
				decisionRevision.HasValue && snapshot.DecisionOpenedAtMs.HasValue && choice.ReplacementRetries < 2;
			if (retryReplacement || result is CombatBarClickResult.Waiting or CombatBarClickResult.SelectionBarClosed)
			{
				if (retryReplacement) choice.ReplacementRetries++;
				if (decisionRevision.HasValue && !_cancelledDuringClick)
					_reservation ??= new(turn, actor.Id, state.RivalActive!.Index, state.RivalActive.Id, advice.Slot, action);
				return CombatBarClickResult.Waiting;
			}
			CancelReservation();
			if (result == CombatBarClickResult.Unavailable) return result;
			choice.Done = true;
			if (action.Replacement && result == CombatBarClickResult.Clicked)
				_pendingReplacement = new(turn, action.Actor, action.Target, Environment.TickCount64);
			return result;
		}
		catch
		{
			CancelReservation();
			choice.Done = true;
			throw;
		}
		finally { _busy = false; }
	}
}
