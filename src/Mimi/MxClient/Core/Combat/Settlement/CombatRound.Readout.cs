using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Behavior;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static partial class CombatRound
{
	private sealed partial class Settlement
	{
		private readonly Dictionary<int, SkillCastEvent> projected = new();
		private ContinuationEffectNotice[] effects;
		private IReadOnlyList<SkillBlindChangedEvent> blindChanges;

		private void ProjectCasts(IReadOnlyList<BattleEvent> events, bool partialReport)
		{
			foreach (var cast in events.OfType<SkillCastEvent>())
			{
				var readout = ProjectCast(cast);
				projected.Add(cast.Order, readout);
				if (rules.Experience != null && readout.ImplicitContinuation && !readout.IsImplicitExpiry)
					(ContinuationPhases ??= [])[cast.Order] =
						!readout.ContinuationPhaseUnknown && readout.ImplicitPhase > 0 ? readout.ImplicitPhase : null;
			}
			broadcast.bBUgD1qyvou(result, model.State, projected.Values, partialReport, rules.Continuations);
		}

		private SkillCastEvent ProjectCast(SkillCastEvent cast)
		{
			var readout = rules.Blindness.WithImplicitReadout(rules.WuSheng.WithWanxiangReadout(cast));
			bool mine = cast.CasterUin == model.MyUin;
			if (cast.SkillType == 1 && cast.TargetLock == byte.MaxValue &&
				cast.TargetUin == (mine ? model.RivalUin : model.MyUin) && (mine || cast.CasterUin == model.RivalUin) &&
				BloodRules.HasAwakenedTalent(BattleState.Find(mine ? model.MySpirits : model.RivalSpirits, cast.CasterIndex), 99) &&
				cat?.Skill(cast.SkillId)?.DamageType is 1 or 2 && rules.BudOf(!mine, cast.TargetIndex).Harvested)
			{
				readout = readout with { };
				readout.EcsgY7DA83h(true);
			}
			readout = rules.ExplicitContinuations.WithReadout(rules.Panlong.WithReadout(readout));
			readout = rules.Continuations.WithReadout(model.WithHolyReadout(model.WithLianYunReadout(readout)));
			return cast is { SkillId: 1654 or 2399, SkillType: 5, HasAffects: false }
				? readout with { SuppressContinuationCast = true } : readout;
		}

		private ContinuationEffectNotice[] CollectEffects(IReadOnlyList<ContinuationEffectNotice> timedEffects) =>
			rules.ExplicitContinuations.EffectNotices(result.Round)
				.Concat(rules.Continuations.ifYgwCnrIvo(result.Round))
				.Concat(timedEffects)
				.Concat(rules.FlatHealing.sEFgkOtqRjh(result))
				.Concat(rules.GuardNotices(result.Round))
				.Concat(broadcast.NvVgDTtteIW(result.Round))
				.Concat(rules.PandoraTorrent.TvYH0MAqKgC(result.Round))
				.Concat(rules.MoonFlux.qrQHySJdIyM(result.Round))
				.Concat(rules.Crane.x19ghcnBNIW(result.Round))
				.Concat(rules.Garuru.JWTgpQsVCA5(result.Round))
				.Where(broadcast.Ov5gDzZEd8S)
				.Select(AttachUniqueAttack)
				.OrderBy(notice => notice.AfterOrder).ToArray();

		private ContinuationEffectNotice AttachUniqueAttack(ContinuationEffectNotice notice)
		{
			if (notice.JN2g2g9u46R() != null || (notice.SkillId != 3673 && notice is not { SkillId: 2997, Phase: 3 }))
				return notice;
			var matches = attacks.Where((attack, index) => attack.SkillType == 5 && attack.SkillId == notice.SkillId &&
				attack.OffenseId == notice.OwnerUin && attack.OffenseIndex == notice.SourceIndex &&
				context.xrRgUqoOviR(index + 1, attack.OffenseId, attack.OffenseIndex, attack.SkillId)).Take(2).ToArray();
			if (matches.Length != 1) return notice;
			var copy = notice.Clone();
			copy.Mpag2Hfmiqd(matches[0]);
			return copy;
		}

		private void ObserveBlindness(IReadOnlyList<BattleEvent> events, SkillBlindMechanics.PendingSkillBlindChanges pending)
		{
			foreach (var cast in events.OfType<SkillCastEvent>()) ObserveCast(cast, pending);
			foreach (var effect in effects)
			{
				if (effect.Permanent || (effect.IsGuard && effect.SkillId == 3268)) continue;
				rules.Blindness.qNvHr4SgGJM(pending, effect.Round, effect.AfterOrder, effect.OwnerUin, effect.SourceIndex,
					effect.SkillId, effect.Phase, cat);
			}
			foreach (var cast in rules.Panlong.FoldedSettlements(result.Round))
			{
				if (context.xrRgUqoOviR(cast.Order, cast.CasterUin, cast.CasterIndex, cast.SkillId))
					rules.Blindness.qNvHr4SgGJM(pending, cast.Round, cast.Order, cast.CasterUin, cast.CasterIndex,
						cast.SkillId, cast.ImplicitPhase.GetValueOrDefault(), cat);
			}
			ObserveGuards(true, pending);
			ObserveGuards(false, pending);
		}

		private void ObserveCast(SkillCastEvent cast, SkillBlindMechanics.PendingSkillBlindChanges pending)
		{
			var readout = projected[cast.Order];
			if (!context.xrRgUqoOviR(cast.Order, cast.CasterUin, cast.CasterIndex, cast.SkillId)) return;
			int? phase = broadcast.aHsgDsWrMWg(readout, model.State, out bool suppressed);
			if (suppressed || (!phase.HasValue && (readout.IsImplicitExpiry || readout.SuppressContinuationCast ||
				ImplicitContinuationCatalog.IsEmptyFollowUp(readout))))
			{
				if (cast.SkillId is not (2436 or 3351))
					pending.n0HuaamFOb4.Add((cast.Order, cast.CasterUin, cast.CasterIndex, cast.SkillId));
				return;
			}
			int resolved = phase ?? (readout.ImplicitContinuation ? readout.ImplicitPhase.GetValueOrDefault() : 0);
			rules.Blindness.qNvHr4SgGJM(pending, cast.Round, cast.Order, cast.CasterUin, cast.CasterIndex, cast.SkillId,
				resolved, cat, P_8: true);
		}

		private void ObserveGuards(bool mine, SkillBlindMechanics.PendingSkillBlindChanges pending)
		{
			var active = model.State.ActiveOf(mine);
			if (active == null || active.Died) return;
			uint owner = mine ? model.MyUin : model.RivalUin;
			foreach (var guard in active.Guards)
			{
				if (guard.Permanent || guard.SkillId is 2997 or 3268 || guard.StartedAtRound == 0 ||
					guard.StartedAtRound >= result.Round || guard.LastSettledRound != result.Round) continue;
				int phase = ImplicitContinuationCatalog.GuardPhase(guard);
				int index = Array.FindLastIndex(attacks, attack => attack.OffenseId == owner &&
					attack.OffenseIndex == active.Index && attack.SkillType is 1 or 5);
				int order = index < 0 ? attacks.Length : index + 1;
				if (phase > 0 && context.xrRgUqoOviR(order, owner, (byte)active.Index, guard.SkillId))
					rules.Blindness.qNvHr4SgGJM(pending, result.Round, order, owner, (byte)active.Index,
						guard.SkillId, phase, cat, P_8: false, P_9: true);
			}
		}
	}
}
