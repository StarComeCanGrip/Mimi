using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Behavior;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static partial class CombatRound
{
	private sealed partial class Settlement(CombatModel model, CombatRules rules, BattleBroadcast broadcast,
		FightResult result, CombatCatalog? cat)
	{
		private readonly HashSet<(int Order, uint Owner, int Slot)> faintedOnField = new();
		private FightSettlementContext context;
		private AttackResInfo[] attacks;

		public bool Run(Action<string>? trace, long? receivedAtMs, bool partialReport)
		{
			if (result.Round < model.Round) return false;
			if (result.Round > model.Round) ClosePreviousRound(model, rules, broadcast, cat);
			bool delayed = rules.Delay.Settle(receivedAtMs ?? Environment.TickCount64);
			int mySlot = model.MyActiveIndex;
			int rivalSlot = model.RivalActiveIndex;
			FlushPreviousEntries();

			var prepared = broadcast.KUmgDNSIceO(model, result);
			var pending = ObserveRound(prepared, trace, out var timedEffects);
			var events = CombatEventCollector.FromRound(result);
			attacks = result.Blocks.Select(block => block.Value).OfType<AttackResInfo>().ToArray();
			bool escaped = result.CombatResInfo is { Finished: not 0 } &&
				attacks.FirstOrDefault(attack => attack.SkillType is >= 1 and <= 4)?.SkillType == 4;
			ResolveEntries(mySlot, rivalSlot, escaped);
			if (escaped)
				broadcast.zf2gDRIFr24();
			else
				ProjectCasts(events, partialReport);

			context = prepared.wi2gqyHa9Yj!;
			effects = escaped ? Array.Empty<ContinuationEffectNotice>() : CollectEffects(timedEffects);
			broadcast.mgegDfJBMYa(effects);
			if (!escaped) ObserveBlindness(events, pending);
			blindChanges = pending.GyIua7EXD6L();
			PrepareDeaths();
			Render(events, escaped, delayed);
			return true;
		}

		private SkillBlindMechanics.PendingSkillBlindChanges ObserveRound(FightResult prepared, Action<string>? trace,
			out IReadOnlyList<ContinuationEffectNotice> timedEffects)
		{
			broadcast.T6QgJwcZUBE(model.State, result, cat);
			var openingField = SummaryGuardTracker.CaptureOpening(model.State, result.Round);
			rules.Continuations.zIxgwvC2J93(result.Round);
			var owners = new HashSet<uint>();
			if (prepared.wi2gqyHa9Yj!.ghFgUQqgkFF())
			{
				owners.Add(model.MyUin);
				owners.Add(model.RivalUin);
			}
			var interruptedOwners = ControlGuard.InterruptedOwners(model.State, result);
			rules.ObserveGangQiRound(result, cat);
			rules.NightKing.ObserveRound(result, cat, trace);
			rules.A101Guard.ObserveRound(result, cat, trace);
			rules.GuardFormula.ObserveRound(result, cat, trace);
			var evidence = rules.Continuations.BxbgwkQxXTx();
			evidence.u0ngCIIVHX4(prepared);
			broadcast.TqHgD2TEVDa(prepared, model, cat, (AttackResInfo action) => rules.Continuations.nCWgw2FZXrQ(action, result.Round, prepared), rules.NightKing.ty2Hglt0nY4, owners, rules.A101Guard.YQ4gOf2WJhM, rules.GuardFormula, evidence);
			broadcast.SwsgJyCeWJf(model.State, result.Round);
			var pending = rules.Blindness.KyKHrD9BNR8(prepared, cat, trace, evidence);
			ObserveMechanics(prepared, trace);
			timedEffects = ObserveHealingAndTargets(trace);
			ApplyRound(trace, prepared, interruptedOwners, openingField);
			return pending;
		}

		private void ObserveMechanics(FightResult prepared, Action<string>? trace)
		{
			rules.Photography.ObserveRound(result, cat, trace);
			rules.Computation.ObserveRound(result, cat, trace);
			rules.Sea.ObserveRound(result, cat, trace);
			rules.TwinIce.ObserveRound(result, cat, trace);
			rules.YakRage.ObserveRound(result, cat, trace);
			rules.Morpheus.ObserveRound(result, cat, trace);
			rules.DragonSoul.ObserveRound(result, cat, trace);
			rules.DessertGuard.ObserveRound(result, cat, trace);
			rules.CrownGuard.ObserveRound(result, cat, trace);
			rules.DawnGuard.ObserveRound(result, cat, trace);
			rules.GuardLifecycle.ObserveRound(result, cat, trace);
			rules.TimeRewind.ObserveRound(result, cat, trace);
			rules.ShadowRewind.ObserveRound(result, cat, trace);
			rules.SandGold.ObserveRound(result, cat, trace);
			rules.ThunderAngel.ObserveRound(result, cat, trace);
			rules.MoonFlux.ObserveRound(result, cat, trace);
			rules.FieldResources.ObserveRound(result, cat, trace);
			rules.Panlong.ObserveRound(prepared, cat, trace);
			rules.ExplicitContinuations.ObserveRound(prepared);
			rules.Continuations.ObserveRound(prepared, cat, (AttackResInfo action, int order) => broadcast.MbCgDkBaNy6(result.Round, order, action), (AttackResInfo action, int order) => broadcast.yjwgDpqxGkb(result.Round, order, action), rules.QiYunDuration);
			rules.Refraction.ObserveRound(result, cat, trace, rules.Continuations.IsConfirmedContinuation);
			rules.FlightDance.ObserveRound(result, trace);
			rules.MirrorPhoenix.ObserveRound(result, IsImplicitFollowup, trace);
			rules.Crane.ObserveRound(prepared, cat, trace, HasImplicitUse);
			rules.Youling.ObserveRound(result, cat, trace, IsImplicitFollowup);
			rules.Garuru.ObserveRound(result, cat, trace, (attack, order) =>
				IsContinuation(attack, order) || IsImplicitFollowup(attack, order));
			rules.Diana.ObserveRound(result, cat, trace);
			rules.Satiety.ObserveRound(result, cat, trace);
			rules.SpiritLure.ObserveRound(result, cat, trace);
			rules.PandoraTorrent.ObserveRound(prepared, cat, trace);
			rules.Lies.ObserveRound(result, cat, trace);
			rules.Orpheus.ObserveRound(result, cat, trace, IsFollowupOrDifferentAction);
			int order = 0;
			foreach (var attack in result.Blocks.Select(block => block.Value).OfType<AttackResInfo>())
			{
				order++;
				if (attack.SkillType is not (1 or 2) || attack.OffenseId != model.MyUin && attack.OffenseId != model.RivalUin) continue;
				if (attack.SkillType == 1 && model.RivalUin != 0 && attack.OffenseId == model.RivalUin &&
					model.RivalActive is { } rival && !IsFollowupOrDifferentAction(attack, order))
					model.State.RivalHistory = model.State.RivalHistory.Observe(result.Round, rival, attack.OffenseIndex, attack.SkillId,
						VioletRules.Observe(model.State, attack), attack.IsMiss);
				var team = attack.OffenseId == model.MyUin ? model.State.MySpirits : model.State.RivalSpirits;
				if (attack.SkillType == 2)
				{
					foreach (var pet in team) pet.ContractSelfDamage = 0;
				}
				else if (BattleState.Find(team, attack.OffenseIndex) is { Id: 3147 } actor && !IsFollowupOrDifferentAction(attack, order))
					AdviceMatchup.ObserveContract(actor, attack);
			}
			rules.WuSheng.ObserveRound(result, cat);
			rules.Buds.ObserveRound(result, cat);
		}

		private IReadOnlyList<ContinuationEffectNotice> ObserveHealingAndTargets(Action<string>? trace)
		{
			rules.FlatHealing.ObserveRound(result, cat, trace, HasImplicitUse, StartsImplicitCycle, rules.Blindness.EnsHreXbZ6K);
			rules.HealingBlock.ObserveRound(result, cat, trace, (attack, order) =>
				rules.Continuations.IsConfirmedContinuation(attack, order) || IsImplicitFollowup(attack, order));
			var timedEffects = rules.TimedTargets.ObserveRound(result, cat, rules.Continuations.IsConfirmedContinuation);
			rules.Fairytale.xNAg9yjcbYW(result);
			rules.Veil.j3ZHeVXL4RZ(result, cat);
			rules.RedJade.ruIHGVi3H8f(result, IsContinuation);
			rules.Jinyao.dIvgzJiRWEk(result, IsContinuation);
			rules.PercentageHealing.ObserveRound(result, rules.Continuations.IsConfirmedContinuation);
			rules.HealingRateWindow.ObserveRound(result, HasImplicitUse, broadcast.FWpgD9ryl5F);
			rules.SoulChain.ObserveRound(result, cat, trace);
			rules.ImmortalSeals.ObserveRound(result, cat, trace);
			rules.PermanentTargets.ObserveRound(result, cat, trace, HasImplicitUse);
			rules.Xuanwu.hpBHFoZHZvd(result);
			return timedEffects;
		}

		private void ApplyRound(Action<string>? trace, FightResult prepared, HashSet<uint> interruptedOwners,
			SummaryGuardTracker.OpeningField openingField)
		{
			model.NLrgq281RVs(result, cat, rules.Continuations.wUQgwhvFZnv, rules.Continuations.lNSgwNEUCP1,
				rules.Continuations.IsConfirmedContinuation, faintedOnField, IsFollowupOrDifferentAction);
			rules.ContinuationClosures.iVHHx42c4WM(result);
			rules.Veil.Dy8HeW7i5jQ();
			rules.OnRound(result, cat, trace);
			rules.Panlong.Refresh();
			rules.GuardFormula.RefreshPrisonFlame();
			rules.HealingRateWindow.Refresh();
			rules.NightKing.RefreshDisplay(cat);
			rules.UpdateGuards(prepared, cat, trace, interruptedOwners);
			SummaryGuardTracker.Observe(prepared, model, rules, broadcast, openingField);
			rules.Crane.RefreshDisplay();
			rules.Youling.RefreshDisplay();
			rules.Garuru.RefreshDisplay();
			rules.Diana.RefreshDisplay();
		}

		private bool IsContinuation(AttackResInfo attack, int order) =>
			rules.Continuations.IsConfirmedContinuation(attack, order) || broadcast.MbCgDkBaNy6(result.Round, order, attack);

		private bool HasImplicitUse(AttackResInfo attack, int order) => rules.Blindness.HasImplicitUse(result.Round, order, attack);

		private bool StartsImplicitCycle(AttackResInfo attack, int order) => rules.Blindness.StartsImplicitCycle(result.Round, order, attack);

		private bool IsImplicitFollowup(AttackResInfo attack, int order) => HasImplicitUse(attack, order) && !StartsImplicitCycle(attack, order);

		private bool IsFollowupOrDifferentAction(AttackResInfo attack, int order) =>
			IsContinuation(attack, order) ||
			(attack.OffenseId == model.MyUin && model.GetActionRequestTracker().HasDifferentAck(result.Round, attack.OffenseIndex, attack.SkillId)) ||
			IsImplicitFollowup(attack, order);
	}
}
