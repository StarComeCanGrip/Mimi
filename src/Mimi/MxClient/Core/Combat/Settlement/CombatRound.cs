using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using MxClient.Core.Behavior;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static partial class CombatRound
{
	private sealed record PendingFight(FightResult Frame, Action<string>? Trace, long ReceivedAtMs);

	private static readonly ConditionalWeakTable<BattleBroadcast, RoundEntryAccumulator> EntryQueues = new();
	private static readonly ConditionalWeakTable<BattleBroadcast, PendingFight> PendingReports = new();

	public static void Start(CombatModel model, CombatRules rules, BattleBroadcast broadcast, StartResponse start, CombatCatalog? catalog = null)
	{
		PendingReports.Remove(broadcast);
		EntryQueues.Remove(broadcast);
		model.ApplyStart(start);
		broadcast.Begin(start);
		rules.Reset();
		rules.Phase = DecisionPhase.Loading;
		rules.OnBattleStart(catalog);
		rules.GuardFormula.RefreshPrisonFlame();
		rules.Delay.Begin(start.CombatType > 2 && RecordPolicy.IsPlayer(start.CombatType, start.RivalInfo.Id));
		rules.Blood.OnBattleStart(null);
	}

	private static bool FlushContinuations(CombatModel model, CombatRules rules, BattleBroadcast broadcast, CombatCatalog? cat)
	{
		SkillBlindMechanics.PendingSkillBlindChanges pending = new SkillBlindMechanics.PendingSkillBlindChanges();
		foreach (SkillCastEvent cast in rules.Panlong.ConfirmContinuations())
		{
			if (broadcast.OZcgJbnsj2L(cast))
			{
				rules.Blindness.qNvHr4SgGJM(pending, cast.Round, cast.Order, cast.CasterUin, cast.CasterIndex, cast.SkillId, cast.ImplicitPhase.GetValueOrDefault(), cat);
				broadcast.Render(cast, model.State, cat);
			}
		}
		foreach (ContinuationEffectNotice effect in rules.Continuations.liLgwB79pfO())
		{
			if (broadcast.Ov5gDzZEd8S(effect))
			{
				rules.Blindness.qNvHr4SgGJM(pending, effect.Round, effect.AfterOrder, effect.OwnerUin, effect.SourceIndex, effect.SkillId, effect.Phase, cat);
				broadcast.RenderContinuationEffect(effect, model.State, cat);
			}
		}
		IReadOnlyList<SkillBlindChangedEvent> changes = pending.GyIua7EXD6L();
		foreach (SkillBlindChangedEvent change in changes)
		{
			broadcast.Render(change, model.State, cat);
		}
		ContinuationClosureTracker.Closure closure = rules.ContinuationClosures.XG1HxF4Lfbm(model.Round);
		if (closure != null)
		{
			foreach (ContinuationEffectNotice notice in closure.NZ4ude0ume1())
			{
				broadcast.mmLgJTr71sY(notice, model.State, cat);
			}
			foreach (ContinuationClosureTracker.Status status in closure.JU1ud7Hy0Dj())
			{
				broadcast.of9gJRnLBXL(model.Round, status, model.State);
			}
		}
		return changes.Count != 0 || closure != null;
	}

	private static void ClosePreviousRound(CombatModel model, CombatRules rules, BattleBroadcast broadcast, CombatCatalog? cat)
	{
		broadcast.zf2gDRIFr24(model.State, cat);
		FlushContinuations(model, rules, broadcast, cat);
		broadcast.sxEgJLqgLAt();
		broadcast.C8ggJ2AQhe6(model.State, cat);
	}

	public static bool Ready(CombatModel model, CombatRules rules, BattleBroadcast broadcast, CombatCatalog? cat, long now)
	{
		bool changed = FlushPending(model, rules, broadcast, cat);
		broadcast.zf2gDRIFr24(model.State, cat);
		rules.Delay.Ready(now);
		changed |= FlushContinuations(model, rules, broadcast, cat);
		changed |= broadcast.sxEgJLqgLAt();
		changed |= broadcast.C8ggJ2AQhe6(model.State, cat);
		uint nextRound = model.Round + 1;
		changed |= RivalTurnDisplay.BeginRound(model.State, nextRound);
		if (model.BeginDecision(nextRound))
		{
			changed = true;
			rules.Blood.RefreshDisplay(cat);
		}
		changed |= rules.Blood.BeginDecision(nextRound, cat);
		changed |= rules.Photography.BeginDecision(nextRound);
		changed |= rules.Computation.BeginDecision(nextRound);
		changed |= rules.Crane.BeginDecision(nextRound);
		changed |= rules.Garuru.BeginDecision(nextRound);
		changed |= rules.Diana.BeginDecision(nextRound);
		changed |= rules.FlatHealing.BeginDecision(nextRound);
		changed |= rules.HealingBlock.BeginDecision(nextRound);
		changed |= rules.TimedTargets.BeginDecision(nextRound, cat);
		changed |= rules.HealingRateWindow.BeginDecision(nextRound);
		changed |= rules.PercentageHealing.BeginDecision(nextRound);
		changed |= rules.SoulChain.BeginDecision(nextRound);
		changed |= rules.ImmortalSeals.BeginDecision(nextRound);
		changed |= rules.FlightDance.BeginDecision(nextRound);
		changed |= rules.PermanentTargets.BeginDecision(nextRound);
		changed |= rules.Sea.BeginDecision(nextRound);
		changed |= rules.GuardLifecycle.BeginDecision(nextRound);
		changed |= rules.TwinIce.BeginDecision(nextRound);
		changed |= rules.YakRage.BeginDecision(nextRound);
		changed |= rules.Morpheus.Refresh(cat);
		changed |= rules.DragonSoul.Refresh(cat);
		changed |= rules.CrownGuard.BeginDecision(nextRound);
		changed |= rules.TimeRewind.BeginDecision(nextRound);
		changed |= rules.ShadowRewind.BeginDecision(nextRound);
		changed |= rules.SandGold.BeginDecision(nextRound);
		changed |= rules.ThunderAngel.BeginDecision(nextRound);
		changed |= rules.Refraction.BeginDecision(nextRound);
		changed |= rules.MoonFlux.BeginDecision(nextRound);
		changed |= rules.FieldResources.BeginDecision(nextRound);
		changed |= rules.Panlong.Refresh();
		changed |= rules.Satiety.BeginDecision(nextRound);
		changed |= rules.PandoraTorrent.BeginDecision(nextRound);
		changed |= rules.NightKing.RefreshDisplay(cat, nextRound);
		rules.RefreshGuardMarks();
		changed |= rules.Phase != DecisionPhase.Ready;
		rules.DecisionOpenedAtMs ??= now;
		rules.DecisionRevision++;
		rules.Phase = DecisionPhase.Ready;
		rules.Experience?.Ready(model.State);
		return changed;
	}

	public static void Switch(CombatModel model, CombatRules rules, BattleBroadcast broadcast, ReplaceSpirit cs, CombatCatalog? cat, long? receivedAtMs = null)
	{
		FlushPending(model, rules, broadcast, cat);
		var beforeSwitch = rules.Experience?.Before(model.State);
		if (cs.OldIndex != cs.NewIndex && rules.ContinuationClosures.HpyHxiMFSIn(model.Round) &&
			model.State.SideOf(cs.Id) is { } team && CombatModel.Find(team, cs.OldIndex) is { Died: true })
		{
			ClosePreviousRound(model, rules, broadcast, cat);
		}
		if (cs.Id == model.MyUin)
		{
			bool afterFaint = cs.OldIndex == model.MyActiveIndex && cs.NewIndex != cs.OldIndex &&
				model.MyActive is { Died: true } && CombatModel.Find(model.MySpirits, cs.NewIndex) is { Id: > 0, Hp: > 0 };
			long now = receivedAtMs ?? Environment.TickCount64;
			if (afterFaint && rules.Phase == DecisionPhase.Ready) rules.DecisionOpenedAtMs = now;
			if (rules.Delay.MyReplacement(now, afterFaint))
				broadcast.DelayNotice(model.Round + 1, rules.Delay.Count);
		}
		bool own = cs.Id == model.MyUin;
		int previous = own ? model.MyActiveIndex : model.RivalActiveIndex;
		model.ApplyReplaceSpirit(cs);
		if (previous != cs.NewIndex && (own || cs.Id == model.RivalUin) && cs.NewIndex is >= 1 and <= 6 &&
			(own ? model.MyActiveIndex : model.RivalActiveIndex) == cs.NewIndex)
			SimEvent.Append(model.State, own, previous, -cs.NewIndex);
		rules.DecisionRevision++;
		rules.OnReplace(cs);
		rules.Blood.OnReplace(cs, cat);
		var notice = TrackSwitch(model, broadcast, cs);
		broadcast.dJEgJ5BKD3w(new SpiritSwitchedEvent(model.Round, cs), model.State, cat, notice?.Pending ?? false, notice?.CarriedBuffs);
		foreach (var change in rules.Blindness.OnReplace(cs, model.Round + 1))
			broadcast.Render(change, model.State, cat);
		rules.Experience?.Switched(beforeSwitch, model.State, cs);
	}

	private static bool FlushPending(CombatModel model, CombatRules rules, BattleBroadcast broadcast, CombatCatalog? catalog)
	{
		if (!PendingReports.TryGetValue(broadcast, out var pending)) return false;
		PendingReports.Remove(broadcast);
		return Settle(model, rules, broadcast, pending.Frame, catalog, pending.Trace, pending.ReceivedAtMs);
	}

	internal static bool ReceiveReport(CombatModel model, CombatRules rules, BattleBroadcast broadcast,
		FightResult report, CombatCatalog? catalog, Action<string>? trace, long? receivedAtMs = null)
	{
		if (report.Round < model.Round) return false;
		if (PendingReports.TryGetValue(broadcast, out var pending))
		{
			if (report.Round < pending.Frame.Round) return false;
			if (report.Round == pending.Frame.Round)
			{
				var merged = MergeFragments(pending.Frame, report);
				if (merged.CombatResInfo == null)
				{
					PendingReports.AddOrUpdate(broadcast, pending with { Frame = merged });
					return true;
				}
				PendingReports.Remove(broadcast);
				return Settle(model, rules, broadcast, merged, catalog, trace, pending.ReceivedAtMs);
			}
			FlushPending(model, rules, broadcast, catalog);
		}

		if (report.CombatResInfo == null)
		{
			var context = FightSettlementContext.QhagUBJr0RH(model.State, report, model);
			if (context.ghFgUQqgkFF() || (broadcast.ShowExtras && context.xmKgUmDnQNx().Count != 0))
			{
				PendingReports.Add(broadcast, new PendingFight(report, trace, receivedAtMs ?? Environment.TickCount64));
				rules.Phase = DecisionPhase.Resolving;
				return true;
			}
		}
		return Settle(model, rules, broadcast, report, catalog, trace, receivedAtMs, partialReport: report.CombatResInfo == null);
	}

	private static FightResult MergeFragments(FightResult earlier, FightResult later)
	{
		int overlap = Math.Min(earlier.Blocks.Count, later.Blocks.Count);
		if (overlap > 0)
		{
			var tail = earlier.Blocks.TakeLast(overlap).Select(block => JsonSerializer.Serialize(block)).ToArray();
			var head = later.Blocks.Take(overlap).Select(block => JsonSerializer.Serialize(block)).ToArray();
			while (overlap > 0 && !tail.AsSpan(tail.Length - overlap).SequenceEqual(head.AsSpan(0, overlap)))
				overlap--;
		}
		var merged = later.CopyWithoutBlocks();
		merged.Blocks.AddRange(earlier.Blocks.Take(earlier.Blocks.Count - overlap));
		merged.Blocks.AddRange(later.Blocks);
		return merged;
	}

	public static bool Settle(CombatModel model, CombatRules rules, BattleBroadcast broadcast, FightResult result, CombatCatalog? cat, Action<string>? trace, long? receivedAtMs = null, bool partialReport = false)
	{
		var before = rules.Experience?.Before(model.State, result.Round);
		var settlement = new Settlement(model, rules, broadcast, result, cat);
		if (!settlement.Run(trace, receivedAtMs, partialReport)) return false;
		rules.DecisionOpenedAtMs = null;
		rules.Phase = partialReport || result.CombatResInfo == null ? DecisionPhase.Resolving : DecisionPhase.Animation;
		if (rules.Phase == DecisionPhase.Animation) rules.DecisionRevision++;
		rules.Experience?.Settled(before, model.State, result, rules.Continuations, settlement.ContinuationPhases);
		return true;
	}
}
