using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static partial class CombatRound
{
	private sealed record EntryNotice(uint Round, ReplaceSpirit Swap, BuffInfo[]? CarriedBuffs)
	{
		public bool Pending { get; set; }
		public bool Matches(AttackResInfo attack) => Swap.Id == attack.OffenseId && Swap.NewIndex == attack.SkillId &&
			(Swap.OldIndex == attack.OffenseIndex || Swap.NewIndex == attack.OffenseIndex);
	}

	private readonly record struct Entry(int Order, bool Mine, int OldIndex, int NewIndex,
		IReadOnlyList<BuffInfo>? Buffs = null, SkillActivationKind Activation = SkillActivationKind.Unknown,
		bool Suppress = false, bool ForcedAfterFaint = false);

	private sealed class RoundEntryAccumulator(int generation)
	{
		public int Generation { get; } = generation;
		public List<EntryNotice> Notices { get; } = new();
		public HashSet<(uint Round, uint Owner, byte OldIndex, byte NewIndex)> Emitted { get; } = new();
	}

	private static EntryNotice? TrackSwitch(CombatModel model, BattleBroadcast broadcast, ReplaceSpirit swap)
	{
		if (swap.OldIndex is < 1 or > 6 || swap.NewIndex is < 1 or > 6 || swap.OldIndex == swap.NewIndex ||
			(swap.Id != model.MyUin && swap.Id != model.RivalUin)) return null;

		if (!EntryQueues.TryGetValue(broadcast, out var queue) || queue.Generation != broadcast.Generation)
		{
			queue = new RoundEntryAccumulator(broadcast.Generation);
			EntryQueues.AddOrUpdate(broadcast, queue);
		}
		uint round = model.Round + 1;
		queue.Notices.RemoveAll(notice => !notice.Pending && notice.Round < round);
		queue.Emitted.RemoveWhere(key => key.Round < round);
		queue.Emitted.Remove((round, swap.Id, swap.OldIndex, swap.NewIndex));
		var team = swap.Id == model.MyUin ? model.MySpirits : model.RivalSpirits;
		var incoming = CombatModel.Find(team, swap.NewIndex);
		var next = new EntryNotice(round, swap, CombatModel.Jnygv7rNp0f(incoming))
		{
			Pending = CombatModel.Find(team, swap.OldIndex) is { Id: not 0, Hp: > 0 } && incoming is { Id: not 0 }
		};
		queue.Notices.RemoveAll(notice => notice.Round == round && notice.Swap.Id == swap.Id &&
			notice.Swap.OldIndex == swap.OldIndex && notice.Swap.NewIndex == swap.NewIndex);
		queue.Notices.Add(next);
		return next;
	}

	private static int SlotFor(AttackResInfo attack, uint owner)
	{
		if (attack.OffenseId != owner) return attack.DefenseId == owner ? attack.DefenseIndex : 0;
		if (attack.SkillType != 2) return attack.OffenseIndex;
		return attack.SkillId is >= 1 and <= 6 ? (int)attack.SkillId : 0;
	}

	private static SkillActivationKind Activation(AttackResInfo swap, int oldIndex)
	{
		if (swap.OffenseIndex == swap.SkillId) return SkillActivationKind.Active;
		return swap.OffenseIndex == oldIndex ? SkillActivationKind.Passive : SkillActivationKind.Unknown;
	}

	private static BuffInfo[] MergeBuffs(AttackResInfo attack, IEnumerable<BuffInfo>? notified) =>
		attack.AttackAffects.Where(affect => affect.Id == attack.OffenseId && affect.Index == attack.SkillId)
			.SelectMany(affect => affect.BuffVars).Concat(attack.NccgISR4gRZ())
			.Concat(notified ?? Enumerable.Empty<BuffInfo>()).ToArray();

	private sealed partial class Settlement
	{
		private RoundEntryAccumulator? queue;
		private readonly List<Entry> entries = new();
		private Entry[] orderedEntries;

		private void FlushPreviousEntries()
		{
			if (!EntryQueues.TryGetValue(broadcast, out queue)) return;
			if (queue.Generation != broadcast.Generation)
			{
				EntryQueues.Remove(broadcast);
				queue = null;
				return;
			}
			foreach (var notice in queue.Notices)
				if (notice.Pending && notice.Round < result.Round) FlushNotice(notice);
			queue.Notices.RemoveAll(notice => notice.Round < result.Round);
			queue.Emitted.RemoveWhere(key => key.Round < result.Round);
		}

		private void FlushNotice(EntryNotice notice)
		{
			var swap = notice.Swap;
			broadcast.QXMgJEawJWW(model.State, swap.Id == model.MyUin, swap.OldIndex, swap.NewIndex, notice.Round,
				cat, notice.CarriedBuffs ?? swap.BuffVars.ToArray(), SkillActivationKind.Unknown, false);
			notice.Pending = false;
		}

		private bool ShouldDefer(EntryNotice notice) => notice.Round == result.Round &&
			result.CombatResInfo is not { Finished: not 0 } && attacks.Select(attack => SlotFor(attack, notice.Swap.Id))
				.All(slot => slot == 0 || slot == notice.Swap.OldIndex);

		private EntryNotice? LastMatchingNotice(AttackResInfo swap) =>
			queue?.Notices.LastOrDefault(notice => notice.Round == result.Round && notice.Matches(swap));

		private void ResolveEntries(int mySlot, int rivalSlot, bool escaped)
		{
			if (!escaped)
			{
				CollectEntries(true, model.MyUin, mySlot, model.MyActiveIndex);
				CollectEntries(false, model.RivalUin, rivalSlot, model.RivalActiveIndex);
			}
			if (queue != null)
			{
				var pending = queue.Notices.Where(notice => notice.Pending && notice.Round == result.Round &&
					!ShouldDefer(notice) && attacks.Any(attack => SlotFor(attack, notice.Swap.Id) == notice.Swap.NewIndex)).ToArray();
				foreach (var notice in pending)
				{
					if (attacks.Any(attack => attack.SkillType == 2 && notice.Matches(attack)) ||
						entries.Any(entry => entry.Mine == (notice.Swap.Id == model.MyUin)))
						notice.Pending = false;
					else
						FlushNotice(notice);
				}
			}
			orderedEntries = entries.OrderBy(entry => entry.Order).ToArray();
		}

		private void CollectEntries(bool mine, uint owner, int oldIndex, int finalIndex)
		{
			if (owner == 0 || oldIndex <= 0 || queue?.Notices.Any(notice =>
				notice.Pending && notice.Swap.Id == owner && ShouldDefer(notice)) == true) return;
			var team = mine ? model.MySpirits : model.RivalSpirits;
			int boundary = CollectReportedSwaps(mine, owner, oldIndex, team);
			int current = oldIndex;
			int lastEntry = -1;
			for (int index = boundary; index < attacks.Length; index++)
			{
				var attack = attacks[index];
				int slot = SlotFor(attack, owner);
				if (slot <= 0 || CombatModel.Find(team, slot) is not { Id: not 0 }) continue;
				bool swap = attack.OffenseId == owner && attack.SkillType == 2;
				if (current == slot)
				{
					if (swap && lastEntry >= 0) CompleteEntry(lastEntry, attack, owner, slot);
					continue;
				}
				var buffs = mine ? attack.GvdgIJFTjRo.Item1 : attack.GvdgIJFTjRo.Item2;
				var activation = swap ? Activation(attack, current) : SkillActivationKind.Unknown;
				lastEntry = entries.Count;
				entries.Add(new Entry(index + 1, mine, current, slot, swap ? MergeBuffs(attack, buffs) : buffs, activation,
					ForcedAfterFaint: activation == SkillActivationKind.Passive && WasKnockedOut(owner, current)));
				current = slot;
			}
			if (finalIndex > 0 && current != finalIndex) entries.Add(new Entry(int.MaxValue, mine, current, finalIndex));
		}

		private int CollectReportedSwaps(bool mine, uint owner, int oldIndex, List<SpiritState> team)
		{
			if (queue == null) return 0;
			int boundary = 0;
			for (int index = 0; index < attacks.Length; index++)
			{
				var attack = attacks[index];
				if (attack.OffenseId != owner || attack.SkillType != 2) continue;
				var notice = LastMatchingNotice(attack);
				if (notice != null && (attack.SkillId == oldIndex || notice.Pending)) boundary = index + 1;
			}
			for (int index = 0; index < boundary; index++)
			{
				var attack = attacks[index];
				if (attack.OffenseId != owner || attack.SkillType != 2 || attack.SkillId is < 1 or > 6) continue;
				int slot = (int)attack.SkillId;
				if (CombatModel.Find(team, slot) is not { Id: not 0 }) continue;
				var notice = LastMatchingNotice(attack);
				if (notice is not { Pending: true })
				{
					entries.Add(new Entry(index + 1, mine, notice?.Swap.OldIndex ?? attack.OffenseIndex, slot, Suppress: true));
					continue;
				}
				var swap = notice.Swap;
				entries.Add(new Entry(index + 1, mine, swap.OldIndex, slot,
					MergeBuffs(attack, notice.CarriedBuffs ?? swap.BuffVars.ToArray()), Activation(attack, swap.OldIndex)));
				notice.Pending = false;
				queue.Emitted.Add((result.Round, owner, swap.OldIndex, swap.NewIndex));
			}
			return boundary;
		}

		private void CompleteEntry(int index, AttackResInfo attack, uint owner, int slot)
		{
			var entry = entries[index];
			if (entry.Activation != SkillActivationKind.Unknown || entry.NewIndex != slot) return;
			var activation = Activation(attack, entry.OldIndex);
			entries[index] = entry with
			{
				Buffs = MergeBuffs(attack, entry.Buffs),
				Activation = activation,
				ForcedAfterFaint = activation == SkillActivationKind.Passive && WasKnockedOut(owner, entry.OldIndex)
			};
		}

		private bool WasKnockedOut(uint owner, int slot) => attacks.Any(attack => attack.OffenseId != 0 &&
			attack.OffenseId != owner && attack.AttackAffects.Any(affect => affect.Id == owner && affect.Index == slot && !affect.IsPp &&
				(affect.HpVar is { HitTimes: > 0, HpV: < 0, HpLeft: 0 } ||
				 affect.HasAllHp && slot >= 1 && slot <= affect.AllSpiritsHp.Count && affect.AllSpiritsHp[slot - 1] == 0)));
	}
}
