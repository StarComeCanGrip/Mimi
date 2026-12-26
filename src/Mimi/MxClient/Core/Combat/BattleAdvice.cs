using System;
using System.Linq;
using MxClient.Core.Combat.Rules;

namespace MxClient.Core.Combat;

internal sealed record BattleAdvice(int Slot, string Reason, bool FromCodex = false, string? Plan = null, string? SwitchName = null);

internal static class BattleAdvisor
{
	internal static bool CanChoose(BattleSnapshot snapshot)
	{
		var state = snapshot.State;
		if (!snapshot.InBattle || state.Finished != 0 || snapshot.HasSubmittedSkill ||
			snapshot.Delay is { Active: true, AckAt: not null } ||
			state.MyActive is not { Id: > 0 } pet || state.RivalActive is not { Id: > 0, Died: false })
			return false;
		if (pet.Died) return state.Bar.CanChangeSpirit && state.MySpirits.Any(candidate => CanEnter(state, candidate));
		if (!state.Bar.CanAttack && !state.Bar.CanChangeSpirit) return false;
		return !Continuing(pet.FrostSwordComboStart, pet.FrostSwordComboLength) &&
			!Continuing(pet.FrostDragonComboStart, pet.FrostDragonComboLength);

		bool Continuing(uint start, int length) => start > 0 && state.Round >= start && state.Round + 1 < start + length;
	}

	internal static bool Available(SpiritState pet, int slot) => slot is >= 0 and < 4 &&
		pet.SkillIds[slot] != 0 && pet.DisplayPpAt(slot) is > 0;
	internal static bool CanEnter(BattleState state, SpiritState pet) => state.Bar.CanChangeSpirit &&
		pet.Index is >= 1 and <= 6 && pet.Index != state.MyActiveIndex && pet.Id > 0 && pet.Hp > 0;

	internal static BattleAdvice? Recommend(BattleState state, CombatCatalog? catalog, BattleForecast? forecast = null)
	{
		var pet = state.MyActive!;
		var rival = state.RivalActive!;
		forecast ??= BattleForecast.Build(state, catalog);
		if (pet.Died || !state.Bar.CanAttack) return forecast.Switch;
		if (forecast.Finisher != null) return forecast.Finisher;
		bool hurt = pet.MaxHp > 0 && pet.Hp * 2 <= pet.MaxHp;
		var bestScore = 0;
		BattleAdvice? best = null;
		for (int slot = 0; slot < 4; slot++)
		{
			if (!Available(pet, slot)) continue;
			ushort id = pet.SkillIds[slot];
			var skill = catalog?.Skill(id);
			var (score, reason) = (pet.Id, id) switch
			{
				(3362, _) when skill != null => SalemAdvice.Evaluate(state, catalog!, pet, rival, skill),
				(3447, 3997) or (3448, 4002) or (3431, 3983) when hurt => (120, "低血净化，回复50%"),
				(3447, 4000) when FrostDragonRules.HasOverflow(pet.FrostPact) && !pet.ExtraPp => (105, "消耗溢出，首格回PP"),
				(3447, 3998) when slot == 0 && pet.FrostDragonIceFrost && pet.FrostPact == FrostDragonRules.OverflowThreshold &&
					!pet.ExtraPp && FrostDragonRules.HasJadeLoopSkills(pet) => (100, "留冰霜，叠契接10速"),
				(3447, 3998) when !pet.FrostDragonIceFrost => (83, "获取冰霜，保留下次霜契"),
				(3447, 4000) when pet.FrostPact >= 6 => (79, "霜契达标，追加固伤"),
				(3448, 4003) when state.RivalSpirits.Any(enemy => enemy.Died && enemy.FrostSwordQi > 0) => (98, "转移阵亡剑气，追加固伤"),
				(3448, 4004) when pet.FrostSwordIntent > 0 && rival.Stages.Any(stage => stage > 0) => (99, "有剑意，强制清强"),
				(3448, 4004) when pet.FrostSwordEntrySkillId == 0 => EntryAttack(state, rival),
				(3448, 4004) when rival.FrostSwordQi > 0 => (87, "剑气追伤，单删本回合"),
				(3448, 4003) when hurt && rival.FrostSwordQi > 0 => (90, "群吸回血，压制回复"),
				(3380, 3847) when pet.LingNeng == 0 && rival.LingLu > 0 && !pet.DaiShanExpelUsed && !rival.ImmuneExpel &&
					state.RivalSpirits.Any(enemy => enemy.Index != rival.Index && enemy.Hp > 0) => (96, "清露驱逐，回其他PP"),
				(3380, 3849) when pet.LingNeng > 0 && NeedsPp(pet, slot) => (91, "灵能回补其他技能PP"),
				(3431, 3984) when !rival.XiaoyuHat && rival.Stages.Any(stage => stage > 0) => (89, "压低正强，争取戴帽"),
				(3431, 3985) when !rival.XiaoyuClothes => (84, "补衣裳，单删最近"),
				(3431, 3986) when !rival.XiaoyuShoes => (82, "后手命中可补鞋子"),
				_ when skill is { PowerValue: > 0 } => BattleMatchup.Attack(state, catalog!, pet, rival, skill),
				_ => (0, "")
			};
			if (score <= bestScore) continue;
			bestScore = score;
			best = new BattleAdvice(slot + 1, reason);
		}
		if (best != null && forecast.Control is { } control && control.AtRisk.Contains(best.Slot))
		{
			if (control.GuardSlot != 0) return new BattleAdvice(control.GuardSlot, "对手可能先控，先开防控");
			if (forecast.Switch != null && control.ImmuneSwitches.Contains(-forecast.Switch.Slot)) return forecast.Switch;
			if (control.CounterSlot != 0) return new BattleAdvice(control.CounterSlot, "防控来不及，尝试抢先反控");
			best = best with { Reason = "有先被控风险，" + best.Reason };
		}
		if (best == null || (forecast.Switch != null && forecast.InDanger && bestScore < 80))
			return forecast.Switch ?? best;
		return best;
	}

	private static (int, string) EntryAttack(BattleState state, SpiritState rival)
	{
		int gain = FrostSwordRules.QiGain(state.RivalSpirits, rival, FrostSwordRules.EntryLayers(rival));
		return (85, gain > 0 ? $"首招剑气+{gain}，再结算" : "首回单删本回合3PP");
	}

	private static bool NeedsPp(SpiritState pet, int except)
	{
		for (int slot = 0; slot < 4; slot++)
			if (slot != except && pet.SkillIds[slot] != 0 && pet.DisplayPpAt(slot) is <= 1) return true;
		return false;
	}
}
