using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

public sealed partial class CombatModel
{
	private readonly HashSet<(uint Round, bool Mine, byte Index, int Slot)> _frostThornPpEstimates = new();
	internal bool HasSubmittedSkill => _pendingPpUse is { } pending && pending.Round > Round && pending.Pet.Index == MyActiveIndex;

	public void NoteSkillSent(uint skillId, byte spiritIndex = 0, bool playbackClick = false)
	{
		if (playbackClick || skillId == 0) return;
		var pet = Find(MySpirits, spiritIndex > 0 ? spiritIndex : MyActiveIndex);
		if (pet == null) return;
		int slot = skillId <= ushort.MaxValue ? Array.IndexOf(pet.SkillIds, (ushort)skillId, 0, 4) : -1;
		if (slot < 0) return;

		uint nextRound = Math.Max(Round + 1, _decisionRound);
		GetActionRequestTracker().RecordSkillRequest(nextRound, (byte)pet.Index, slot, skillId);
		ClearPendingPpUse();
		if (_lastAckRoundBySlot.GetValueOrDefault(((byte)pet.Index, slot)) >= nextRound) return;
		if (pet.Index is >= 1 and <= 6 && _lastPpReportRound[0, pet.Index, slot] == nextRound) return;

		_pendingPpUse = (pet, slot, nextRound);
		pet.PreviewSkillUse(slot);
	}

	public bool NoteActionAck(byte reqType, byte spiritIndex, byte skillIndex, byte ppLeft)
	{
		uint nextRound = Math.Max(Round + 1, _decisionRound);
		var tracker = GetActionRequestTracker();
		if (reqType != 1)
		{
			tracker.RecordActionAck(Round, nextRound, reqType, spiritIndex, -1, 0);
			return false;
		}

		var pet = Find(MySpirits, spiritIndex);
		int slot = skillIndex - 1;
		if (pet == null || slot is < 0 or >= 4) return false;
		uint skill = pet.SkillIds[slot];
		tracker.RecordActionAck(Round, nextRound, reqType, spiritIndex, slot, skill);
		_lastAckRoundBySlot[(spiritIndex, slot)] = tracker.HasMatchingAck(Round, spiritIndex, skill) ? Round : nextRound;
		pet.SetKnownPp(slot, ppLeft);
		PpTrace?.Invoke($"ack id=0x{pet.Id:X} idx={pet.Index} ackSlot={skillIndex} slot={slot} ppLeft={ppLeft}");
		return true;
	}

	private void ClearPendingPpUse()
	{
		_pendingPpUse?.Pet.ClearPpPreview();
		_pendingPpUse = null;
	}

	private void ApplyReportedPp(AttackAffect effect, SpiritState pet, SpiritState? attacker, AttackResInfo attack,
		bool newRound, ref bool awardedFireFeather)
	{
		string? previous = PpTrace == null ? null : string.Join(",", pet.Pps);
		for (int slot = 0; slot < Math.Min(pet.Pps.Length, effect.PpVar.Length); slot++)
		{
			pet.SetKnownPp(slot, effect.PpVar[slot]);
			if (effect.Index is >= 1 and <= 6)
				_lastPpReportRound[effect.Id == MyUin ? 0 : 1, effect.Index, slot] = Round;
		}

		if (newRound)
		{
			int slot = Array.IndexOf(pet.SkillIds, (ushort)2891);
			if (slot >= 0 && slot < effect.PpVar.Length)
			{
				int remaining = effect.PpVar[slot];
				if (!awardedFireFeather && pet.HasUsedFireFeatherSkill && pet == attacker && !pet.Died &&
					attack.SkillType == 1 && attack.SkillId == 2891 && BloodRules.HasAwakenedTalent(pet, 40))
				{
					// 火羽单独记录本次消耗，技能栏仍采用回包中的剩余 PP。
					remaining = 0;
					if (pet.LastFireFeatherSkillPp > 0)
					{
						pet.FireFeathers = Math.Min(5, pet.FireFeathers + 1);
						awardedFireFeather = true;
					}
				}
				pet.LastFireFeatherSkillPp = remaining;
			}
		}
		PpTrace?.Invoke($"round={Round} id=0x{pet.Id:X} idx={pet.Index} skills=[{string.Join(",", pet.SkillIds.Select(id => $"0x{id:X}"))}] {previous} -> {string.Join(",", pet.Pps)}");
	}

	private void ReconcileSkillPp(AttackResInfo attack, FightResult result, bool firstBlockOfNewRound, bool? rivalHadExtraCost)
	{
		if (attack.OffenseId == 0 || attack.SkillId is 0 or 2434 or 3268 or > ushort.MaxValue) return;
		bool mine = attack.OffenseId == MyUin;
		var pet = Find(mine ? MySpirits : RivalSpirits, attack.OffenseIndex);
		if (pet == null) return;
		int slot = Array.IndexOf(pet.SkillIds, (ushort)attack.SkillId);
		if (slot < 0) return;
		byte? known = pet.KnownPpAt(slot);
		if (known == 0 || (!mine && known == null)) return;
		if (mine && _lastAckRoundBySlot.GetValueOrDefault((attack.OffenseIndex, slot)) >= result.Round) return;

		// 同一结算内后续动作也可能报告 PP，整轮检查完再决定是否推算。
		if (result.Blocks.Any(block => block.Value is AttackResInfo action && action.AttackAffects.Any(effect =>
			effect.IsPp && effect.Id == attack.OffenseId && effect.Index == attack.OffenseIndex && slot < effect.PpVar.Length)))
			return;

		bool frostThornDeletion = attack.OffenseIndex == (mine ? MyActiveIndex : RivalActiveIndex) &&
			result.Blocks.Any(block => block.Value is AttackResInfo action && action.SkillId == 4004 && action.SkillType == 1 &&
				action.OffenseId == (mine ? RivalUin : MyUin) &&
				Find(mine ? RivalSpirits : MySpirits, action.OffenseIndex)?.FrostSwordComboStart == result.Round);
		if (frostThornDeletion && _frostThornPpEstimates.Add((result.Round, mine, attack.OffenseIndex, slot)))
		{
			if (known.HasValue)
			{
				int regularCost = mine ? 0 : InferRivalPpCost(pet, attack, firstBlockOfNewRound, rivalHadExtraCost ?? false);
				if (mine) pet.RetainPpEstimate(slot, _pendingPpUse == (pet, slot, result.Round));
				pet.DecreasePpEstimate(slot, regularCost + 3);
			}
			return;
		}

		bool active = attack.OffenseIndex == (mine ? MyActiveIndex : RivalActiveIndex);
		int cost = active ? InferSkillPpCost(pet, attack, firstBlockOfNewRound) : 0;
		if (cost == 0 && !mine && active && rivalHadExtraCost.HasValue)
			cost = InferRivalPpCost(pet, attack, firstBlockOfNewRound, rivalHadExtraCost.Value);

		bool includePreview = _pendingPpUse == (pet, slot, result.Round);
		if ((mine || cost > 0) && result.Round != 0 && attack.OffenseIndex is >= 1 and <= 6 &&
			_lastPpReportRound[mine ? 0 : 1, attack.OffenseIndex, slot] == result.Round)
		{
			if (mine) pet.RetainPpEstimate(slot, includePreview);
			return;
		}
		if (cost > 0 && known is > 0)
		{
			pet.SetKnownPp(slot, (byte)Math.Max(0, known.Value - cost));
			return;
		}
		if (mine)
		{
			pet.RetainPpEstimate(slot, includePreview);
			if (known.HasValue)
				PpTrace?.Invoke($"round={Round} mine-use id=0x{pet.Id:X} idx={pet.Index} slot={slot} no-confirmed-pp");
		}
	}

	private static int InferRivalPpCost(SpiritState pet, AttackResInfo attack, bool firstBlockOfNewRound, bool hadExtraCost)
	{
		if (pet.Died || (pet.Id == 3277 && attack.SkillId == 3600 && AppliedToxic(attack)) ||
			(pet.Id == 3317 && attack.SkillId == 3701 && HasNegativeRestraint(attack))) return 0;
		if (firstBlockOfNewRound && pet.Id == 2030 && attack.SkillId is 2564 or 2565) return hadExtraCost ? 2 : 1;
		if (attack.MyUsePp == 0 && !pet.ExtraPp) return 1;
		return hadExtraCost && attack.MyUsePp != 0 && pet.ExtraPp ? 2 : 0;
	}

	private static int InferSkillPpCost(SpiritState pet, AttackResInfo attack, bool firstBlockOfNewRound)
	{
		if (pet.Hp == 0 || attack.IsMiss) return 0;
		if (pet.Id == 3317 && !pet.IsOpeningEntry && BloodRules.HasAwakenedTalent(pet, 109) &&
			attack.MyUsePp == 1 && attack.OtherUsePp == 1 &&
			((attack.SkillId == 3699 && AttackerRecoveredHp(attack)) ||
			(attack.SkillId == 3701 && DefenderLostHp(attack) && !HasNegativeRestraint(attack)))) return 2;

		if (pet.ExtraPp || attack.MyUsePp != 0 || attack.OtherUsePp != 0) return 0;
		if (pet.Id == 3361 && attack.SkillId == 3807 && attack.Weather == 18 && attack.SkillBgFlag == 6)
			return AttackerRecoveredHp(attack) ? 1 : 0;

		if (firstBlockOfNewRound)
		{
			bool noWeather = attack.Weather == 0 && attack.SkillBgFlag == 0;
			bool MatchesWeather(byte id) => attack.Weather == id && attack.SkillBgFlag == 6;
			bool matchesRecovery = (pet.Id, attack.SkillId) switch
			{
				(3018, 2855) => MatchesWeather(22),
				(3172, 3267) => MatchesWeather(11),
				(3266, 3497) => MatchesWeather(14),
				(3362, 3810) => (attack.MyImbuff & 0x8000) != 0 && (noWeather || MatchesWeather(20)),
				(3407, 3910) => noWeather || MatchesWeather(24),
				_ => false
			};
			if (matchesRecovery && AttackerRecoveredHp(attack, 9)) return 1;
			if (pet.Id == 3277 && attack.SkillId == 3600 && (attack.OtherImbuff & 0x8000) != 0 &&
				DefenderLostHp(attack) && DefenderReportedPp(attack) && !AppliedToxic(attack) &&
				attack.AttackAffects.Any(e => AffectsAttacker(attack, e) && !e.IsPp && e.ProVars.Pa > 0)) return 1;
		}
		if (pet.Id != LieMarkMechanics.Species) return 0;
		return attack.SkillId switch
		{
			LieMarkMechanics.Words when AttackerRecoveredHp(attack) && DefenderLostHp(attack) => 1,
			LieMarkMechanics.Drama when attack.AttackAffects.Any(e => AffectsAttacker(attack, e) && !e.IsPp && e.ProVars.Ma > 0)
				&& DefenderReportedPp(attack) => 1,
			_ => 0
		};
	}

	private static bool AffectsAttacker(AttackResInfo attack, AttackAffect effect) =>
		effect.Id == attack.OffenseId && effect.Index == attack.OffenseIndex;

	private static bool AffectsDefender(AttackResInfo attack, AttackAffect effect) =>
		effect.Id == attack.DefenseId && effect.Index == attack.DefenseIndex;

	private static bool AttackerRecoveredHp(AttackResInfo attack, int minimum = 1) =>
		attack.AttackAffects.Any(e => AffectsAttacker(attack, e) && !e.IsPp && e.HpVar.HitTimes > 0 && e.HpVar.HpV >= minimum);

	private static bool DefenderLostHp(AttackResInfo attack) =>
		attack.AttackAffects.Any(e => AffectsDefender(attack, e) && !e.IsPp && e.HpVar is { HitTimes: > 0, HpV: < 0 });

	private static bool DefenderReportedPp(AttackResInfo attack) =>
		attack.AttackAffects.Any(e => AffectsDefender(attack, e) && e.IsPp);

	private static bool HasNegativeRestraint(AttackResInfo attack) =>
		attack.AttackAffects.Any(e => AffectsDefender(attack, e) && e.RestrainType < 0);

	private static bool AppliedToxic(AttackResInfo attack) =>
		attack.AttackAffects.Any(e => AffectsDefender(attack, e) && e.BuffVars.Any(buff => buff is { Id: 6, BuffType: 1 }));
}
