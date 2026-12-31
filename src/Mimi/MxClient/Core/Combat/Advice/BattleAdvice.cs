using System;
using System.Linq;
using MxClient.Core.Combat.Rules;

namespace MxClient.Core.Combat;

internal sealed record BattleAdvice(int Slot, string Reason, bool FromCodex = false, string? SwitchName = null)
{
    internal bool Searched { get; init; }
    internal int SearchDepth { get; init; }
    internal int SearchNodes { get; init; }
    internal string[] PartialMoves { get; init; } = [];
    internal bool LocalFallback { get; init; }
}

internal static class BattleAdvisor
{
	internal static bool CanChoose(BattleSnapshot snapshot) => !snapshot.PreviewOnly && CanPlan(snapshot);

	internal static bool CanPlan(BattleSnapshot snapshot)
	{
		var state = snapshot.State;
		if (snapshot.Phase == DecisionPhase.Resolving || !snapshot.InBattle || state.Finished != 0 || snapshot.HasSubmittedSkill ||
			snapshot.Delay is { Active: true, AckAt: not null } ||
			state.MyActive is not { Id: > 0 } pet || state.RivalActive is not { Id: > 0 } rival)
			return false;
		if (pet.Died)
			return state.MySpirits.Any(candidate => CanEnter(state, candidate)) &&
				(!rival.Died || state.RivalSpirits.Any(candidate => candidate.Index != rival.Index && candidate.Id > 0 && candidate.Hp > 0));
		if (HardControl.StopsCommand(state,pet) || rival.Died || (!state.Bar.CanAttack && !state.Bar.CanChangeSpirit)) return false;
		return pet.Eagle?.Continuing(state.Round) != true && !Continuing(pet.FrostSwordComboStart, pet.FrostSwordComboLength) &&
			!Continuing(pet.FrostDragonComboStart, pet.FrostDragonComboLength);

		bool Continuing(uint start, int length) => start > 0 && state.Round >= start && state.Round + 1 < start + length;
	}

	internal static bool Available(SpiritState pet, int slot) => slot is >= 0 and < 4 &&
		pet.SkillIds[slot] != 0 && pet.DisplayPpAt(slot) is > 0;
	internal static bool CanEnter(BattleState state, SpiritState pet) => state.Bar.CanChangeSpirit &&
		(state.MyActive is not { Died: false } current || !HardControl.StopsCommand(state,current)) &&
		pet.Index is >= 1 and <= 6 && pet.Index != state.MyActiveIndex && pet.Id > 0 && pet.Hp > 0;

	internal static BattleAdvice? Recommend(BattleState state, CombatCatalog? catalog, BattleForecast? forecast = null)
	{
		var pet = state.MyActive!;
		var rival = state.RivalActive!;
		forecast ??= BattleForecast.Build(state, catalog);
		if (pet.Died || !state.Bar.CanAttack) return forecast.Switch;
		if (AdviceMatchup.ContractLine(state, forecast) is { } contract) return contract;
		if (forecast.Finisher != null) return forecast.Finisher;
		if (forecast.PreferRelay && forecast.Switch != null) return forecast.Switch;
		if (forecast.Control is { PriorityThreat: { } threat } control && catalog != null)
		{
			if (control.GuardSlot > 0 && catalog.Skill(pet.SkillIds[control.GuardSlot - 1]) is { } move)
				return new(control.GuardSlot, $"防{threat}，抢先" + AdviceGuard.For(pet, move, state.Weather.ActiveId)?.Label);
			if (control.CounterSlot > 0 && (forecast.LethalBeforeMove & (1 << control.CounterSlot)) == 0)
				return new(control.CounterSlot, $"防{threat}，尝试抢先反控");
			if (forecast.Switch != null && control.ImmuneSwitches.Contains(-forecast.Switch.Slot)) return forecast.Switch;
			if (control.TiedGuardSlot > 0) return new(control.TiedGuardSlot, "同先手尝试开防控，仍可能先被控");
		}
		if (AdviceMatchup.TomeFeedsConcert(pet, rival) && AdviceControl.Immune(pet, 8, state.Weather.ActiveId) &&
			Array.IndexOf(pet.SkillIds, (ushort)2799) is >= 0 and var scythe && pet.KnownPpAt(scythe) > 0 &&
			(forecast.LethalBeforeMove & (1 << (scythe + 1))) == 0 && forecast.Control?.AtRisk.Contains(scythe + 1) != true)
		{
			if (pet.OrpheusStates == 64) return new(scythe + 1, "六层避开典籍撞引商，镰刀回PP");
		}
		if (pet.Id == 3004 && rival.Stages.Any(stage => stage > 0) && catalog?.Skill(2798) is { } tomeMove &&
			AdviceMatchup.HitRisk(state, tomeMove, catalog) == null)
		{
			int tome = Array.IndexOf(pet.SkillIds, (ushort)2798);
			if (tome >= 0 && Available(pet, tome) && forecast.Control?.AtRisk.Contains(tome + 1) != true &&
				((forecast.LethalBeforeMove & (1 << (tome + 1))) == 0 || forecast.CanContestTome))
			{
				string effect = pet.Stages.Skip(1).Any(stage => stage > 0) ? "典籍重置双方正强化" : "典籍先拿对应抗性";
				return new(tome + 1, effect);
			}
		}
		if (forecast.SafeRecovery > 0) return new(forecast.SafeRecovery, "抢先回血，预计能接住已算伤害");
		if (forecast.Strategy?.Exchange is { } trade && (forecast.Switch == null || !forecast.Strategy.Preserve(pet.Index))) return trade;
		if (catalog != null && PriorityAction(state, catalog, forecast) is { } priority) return priority;
		if (forecast.InDanger && forecast.Switch != null) return forecast.Switch;
		bool hurt = pet.MaxHp > 0 && pet.Hp * 2 <= pet.MaxHp;
		var bestScore = 0;
		BattleAdvice? best = null;
		BattleAdvice? beforeControl = null;
		int beforeControlScore = 0;
		for (int slot = 0; slot < 4; slot++)
		{
			if (!Available(pet, slot)) continue;
			ushort id = pet.SkillIds[slot];
			var skill = catalog?.Skill(id);
			var (score, reason) = (pet.Id, id) switch
			{
				(3250, 3463) when hurt => (120, "蔽日净化回血，补三项强化"),
				(3250, 3466) when HarpyEagleRules.Theft(pet) == 2 => (105, "偷云补空槽，若召唤失败则双倍偷强"),
				(3250, 3465) when HarpyEagleRules.Cry(pet, rival).Delete == 2 => (98, "清后无正强，群删2并吸血"),
				(3250, 3465) when !rival.ExtraPp => (91, "鹰啸群删并压制对手出招"),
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
			if (skill != null && AdviceGuard.For(pet, skill, state.Weather.ActiveId) is { Conditional: false } guard)
			{
				bool counter = AdviceGuard.CanTriggerCounter(pet, rival, catalog!, skill, state.Weather.ActiveId);
				bool healing = hurt && AdviceGuard.HealsOnUse(skill);
				bool needsGuard = forecast.Control?.GuardSlot == slot + 1;
				if (guard.Direct || counter || healing || needsGuard)
				{
					int value = (guard.Direct ? 38 : counter ? 30 : 0) + (healing ? 55 : 0) + (needsGuard ? 28 : 0);
					if (skill.Id == 3209 && state.LastRivalSkillId is > 0 and <= ushort.MaxValue)
					{
						int last = Array.IndexOf(rival.SkillIds, (ushort)state.LastRivalSkillId);
						if (last >= 0 && rival.KnownPpAt(last) is > 0 and <= 3) value += 15;
					}
					if (healing && pet.Hp * 4 <= pet.MaxHp) value += 30;
					if (value > score) (score, reason) = (value, (healing ? "抢先回复·" : "") + guard.Label);
				}
			}
			if (skill != null && AdviceMatchup.HitRisk(state, skill, catalog) is { } dodgeRisk)
			{
				// A miss can still leave healing, PP changes or other guaranteed effects.
				if (BattleAccuracy.Rule(skill, pet, rival, state.Weather.ActiveId, state, catalog) == HitRule.Normal)
					(score, reason) = (1, dodgeRisk);
				else reason += "，" + dodgeRisk;
			}
			if (pet.Id == 3244 && rival.Id == 3244 && id == 3454 && !forecast.InDanger &&
				pet.SkillIds.Where((move, index) => move is 3455 or 3456 && pet.KnownPpAt(index) > 0).Any())
				score = 1;
			if (score > beforeControlScore && pet.KnownPpAt(slot) > 0 && forecast.Control is { AtRisk.Length: > 0 } risk &&
				!risk.AtRisk.Contains(slot + 1) && (forecast.LethalBeforeMove & (1 << (slot + 1))) == 0)
			{
				beforeControl = new(slot + 1, "慢招可能先被控，抢先" + reason);
				beforeControlScore = score;
			}
			if (score == 0 && pet.KnownPpAt(slot) > 0 && id != 1429) (score, reason) = (1, "可用技能，效果待确认");
			if (score <= bestScore) continue;
			bestScore = score;
			best = new BattleAdvice(slot + 1, reason);
		}
		if (best != null && forecast.Control?.AtRisk.Contains(best.Slot) == true)
			return beforeControl ?? best with { Reason = "有先被控风险，" + best.Reason };
		return best ?? forecast.Switch;
	}

	internal static bool PossibleDodge(BattleState state) => AdviceCloud.ExistingDodge(state);

	private static BattleAdvice? PriorityAction(BattleState state, CombatCatalog catalog, BattleForecast forecast)
	{
		var pet = state.MyActive!;
		var rival = state.RivalActive!;
		int Ready(ushort skill)
		{
			int slot = Array.IndexOf(pet.SkillIds, skill);
			return slot >= 0 && pet.KnownPpAt(slot) > 0 && (forecast.LethalBeforeMove & (1 << (slot + 1))) == 0 &&
				forecast.Control?.AtRisk.Contains(slot + 1) != true ? slot + 1 : 0;
		}
		bool hurt = pet.MaxHp > 0 && pet.Hp * 2 <= pet.MaxHp;
		bool low = pet.MaxHp > 0 && pet.Hp * 3 <= pet.MaxHp;
		bool urgent = forecast.InDanger || low;
		if (VioletRules.Recommend(state, forecast) is { } violet) return violet;
		if (pet.Id == 3147 && rival.Id == 3443 && hurt && forecast.InDanger && Ready(3208) is > 0 and var blood)
			return new(blood, "焚血抢在谜画前回血，防换前倒下");
		if (AdviceMatchup.RescueBeforeMountain(state, pet) > 0 && Ready(1401) is > 0 and var rescue)
			return new(rescue, "绝境先群删救队，不先回满掉档");
		if (AdviceMatchup.FragranceLine(state, forecast.InDanger) is { } line &&
			(forecast.LethalBeforeMove & (1 << line.Slot)) == 0 && forecast.Control?.AtRisk.Contains(line.Slot) != true) return line;
		if (pet.Id == 3338 && (!urgent || Ready(3744) == 0))
		{
			int release = Ready(3748);
			if (release > 0 && Supply(state, catalog, release) is { } support) return support;
		}
		if (urgent || hurt || pet.Id == 3300 && PossibleDodge(state) && Ready(3651) == 0)
		{
			for (int slot = 0; slot < 4; slot++)
			{
				ushort skill = pet.SkillIds[slot];
				if (skill is not (2343 or 2590 or 2796 or 3452 or 3463 or 3650 or 3744 or 3993) || Ready(skill) == 0) continue;
				if (!urgent && pet.KnownPpAt(slot) == 1 && pet.Guards.Any(guard => guard.SkillId == skill && guard.Turns > 1)) continue;
				return new(slot + 1, "先回血防控，避免被连续击倒");
			}
		}
		if (forecast.InDanger) return null;
		if (pet.Id == 3244)
		{
			if (!hurt && forecast.Orpheus?.Suggestion is { } guess && Ready(pet.SkillIds[guess.Slot - 1]) == guess.Slot)
				return guess;
			int melody = Ready(3454);
			if (melody == 0) return null;
			if (rival.Id == 3446 && rival.Stages[2] >= 2 && !hurt) return new(melody, "尝试后手流徵打断魔攻累积");
			if (rival.Id == 3244 && state.Weather.ActiveId != 7 && OrpheusMirror.CanBreak(pet, rival))
				return new(melody, "若敌用含宫，后手流徵断回补");
		}
		if (pet.Id == 3338 && rival.Stages.Any(stage => stage >= 2))
		{
			int clear = Ready(3747);
			if (clear > 0) return new(clear, "毫素尝试清强并删最近技能");
		}
		return null;
	}

	private static BattleAdvice? Supply(BattleState state, CombatCatalog catalog, int slot)
	{
		var pet = state.MyActive!;
		var (layers, bench, smallest, sketch) = AdviceMatchup.SupplyTargets(state, slot - 1);
		bool Empty(SpiritState? ally)
		{
			if (ally == null) return false;
			bool depleted = false, usable = false;
			for (int index = 0; index < 4; index++)
			{
				ushort skillId = ally.SkillIds[index];
				if (skillId == 0) continue;
				if (ally.KnownPpAt(index) != 0) { usable = true; continue; }
				if (skillId == 3748) continue;
				depleted = true;
				if (catalog.Skill(skillId) is { } skill && AdviceGuard.For(ally, skill, state.Weather.ActiveId) is { Conditional: false }) return true;
			}
			return depleted && !usable;
		}
		if (layers >= 5 && Empty(sketch)) return new(slot, sketch == smallest ? "雕龙两档叠加，救回写生队友" : "雕龙给写生队友补关键PP");
		if (layers >= 3 && Empty(smallest)) return new(slot, "雕龙给低上限队友补关键PP");
		if (bench.Length <= 2 && pet.Hp * 2 <= pet.MaxHp && bench.Count(ally => ally.MaxHp > 0 && ally.Hp * 2 <= ally.MaxHp) >= 2)
			return new(slot, "雕龙救急，回复自己和场下");
		return null;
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
