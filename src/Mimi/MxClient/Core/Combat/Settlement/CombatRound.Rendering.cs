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
		private IReadOnlyList<FightSettlementContext.Death> deaths;
		private ILookup<(int Order, uint Owner, byte Slot), ContinuationEffectNotice>? onDeathEffects;
		private int deathIndex;
		private int effectIndex;
		private int entryIndex;
		private int blindIndex;

		private void PrepareDeaths()
		{
			deaths = context.xmKgUmDnQNx();
			if (deaths.Count > 0)
			{
				onDeathEffects = effects.Where(effect => effect.OnDeath)
					.ToLookup(effect => (effect.AfterOrder, effect.OwnerUin, effect.SourceIndex));
				if (onDeathEffects.Count > 0) effects = effects.Where(effect => !effect.OnDeath).ToArray();
			}
			effects = broadcast.UIPgDAVcMDs(result, effects);
		}

		private void Render(IReadOnlyList<BattleEvent> events, bool escaped, bool delayed)
		{
			using var batch = broadcast.SGPgJ3Tw2ja();
			if (!escaped)
			{
				foreach (var item in events)
				{
					if (item is RoundEndedEvent) continue;
					if (item is SkillCastEvent cast) RenderCast(cast);
					else broadcast.Render(item, model.State, cat);
				}
				RenderEntriesUntil(int.MaxValue);
				RenderEffectsUntil(int.MaxValue);
				RenderBlindUntil(int.MaxValue);
				foreach (var cast in rules.Panlong.FoldedSettlements(result.Round))
					broadcast.Render(cast, model.State, cat);
			}
			bool hasCutoff = context.eXfgUXlYe6X();
			bool flushTail = broadcast.PKWgJXYfmt7(model.State, result);
			if (hasCutoff) broadcast.C8ggJ2AQhe6(model.State, cat);
			else broadcast.HSIgJddST6k(model.State, cat);
			RenderDeathsUntil(int.MaxValue);
			if (!hasCutoff)
			{
				if (delayed) broadcast.DelayNotice(result.Round, rules.Delay.Count);
				if (!escaped || !broadcast.ShowExtras) broadcast.RenderRoundTail(model.State, cat, immediateConfirmed: true);
				if (flushTail) broadcast.C8ggJ2AQhe6(model.State, cat);
			}
			foreach (var end in events.OfType<RoundEndedEvent>()) broadcast.Render(end, model.State, cat);
			if (result.CombatResInfo is { Finished: not 0 })
			{
				if (rules.Delay.Snapshot.Active && rules.Delay.Count > 0) broadcast.MMbgJaAmacd(rules.Delay.Count);
				rules.Delay.Stop();
			}
		}

		private void RenderCast(SkillCastEvent cast)
		{
			RenderEntriesUntil(cast.Order);
			RenderDeathsUntil(cast.Order - 1);
			RenderEffectsUntil(cast.Order - 1);
			RenderBlindUntil(cast.Order - 1);
			var readout = projected[cast.Order];
			bool adjacentDeath = readout is { SkillId: 3229, SkillType: 1, TargetLock: byte.MaxValue } &&
				deaths.Any(death => death.WQTEcabDvPS() == cast.Order && death.iAFEcjNFDrF() == cast.CasterUin &&
					!death.PEfEcC9EoTD() && Math.Abs(death.QXPEcmSreBk() - cast.CasterIndex) == 1);
			broadcast.YfAgJomJb8J(rules.Garuru.mQMgp2pwJbL(readout), model.State, cat, adjacentDeath ? RenderDeathsUntil : null);
			broadcast.m8PgJCcswt2(cast);
			foreach (var folded in rules.Blindness.FoldedSettlements(result.Round, cast.Order))
				broadcast.Render(folded, model.State, cat);
			RenderBlindUntil(cast.Order);
		}

		private void RenderBlindUntil(int order)
		{
			while (blindIndex < blindChanges.Count && blindChanges[blindIndex].Order <= order)
				broadcast.Render(blindChanges[blindIndex++], model.State, cat);
		}

		private void RenderEffectsUntil(int order)
		{
			while (effectIndex < effects.Length && effects[effectIndex].AfterOrder <= order)
			{
				var effect = effects[effectIndex++];
				int index = effect.AfterOrder - 1;
				var action = index >= 0 && index < attacks.Length ? attacks[index] : null;
				bool afterOwnAction = action is { SkillType: 1 or 5 } && action.OffenseId == effect.OwnerUin &&
					action.OffenseIndex == effect.SourceIndex;
				broadcast.RenderContinuationEffect(effect, model.State, cat, afterOwnAction);
			}
		}

		private void RenderDeathsUntil(int order)
		{
			while (deathIndex < deaths.Count)
			{
				var death = deaths[deathIndex];
				int deathOrder = death.WQTEcabDvPS();
				if (deathOrder > order || (order != int.MaxValue && deathOrder >= context.CHvgUwSJQh3())) break;
				deathIndex++;
				RenderEffectsUntil(deathOrder);
				broadcast.MIogJNDq96k(result.Round, death, model.State, cat);
				if (onDeathEffects is not { Count: > 0 }) continue;
				foreach (var effect in onDeathEffects[(deathOrder, death.iAFEcjNFDrF(), death.QXPEcmSreBk())])
					broadcast.RenderContinuationEffect(effect, model.State, cat);
			}
		}

		private void RenderEntriesUntil(int order)
		{
			while (entryIndex < orderedEntries.Length && orderedEntries[entryIndex].Order <= order)
			{
				var entry = orderedEntries[entryIndex++];
				if (entry.Order > context.CHvgUwSJQh3()) continue;
				RenderDeathsUntil(entry.Order - 1);
				RenderEffectsUntil(entry.Order - 1);
				uint owner = entry.Mine ? model.MyUin : model.RivalUin;
				if (entry.Suppress)
				{
					if (queue == null || queue.Emitted.Add((result.Round, owner, (byte)entry.OldIndex, (byte)entry.NewIndex)))
						broadcast.KcagJ0QUNHn(owner);
					continue;
				}
				bool? fainted = entry.Order == int.MaxValue ? null : faintedOnField.Contains((entry.Order, owner, entry.OldIndex));
				broadcast.QXMgJEawJWW(model.State, entry.Mine, entry.OldIndex, entry.NewIndex, result.Round, cat,
					entry.Buffs, entry.Activation, fainted, entry.ForcedAfterFaint);
			}
		}
	}
}
