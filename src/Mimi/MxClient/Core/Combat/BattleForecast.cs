using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using MxClient.Core.Combat.Rules;

namespace MxClient.Core.Combat;

internal sealed record BattleForecast(string Outgoing, string Incoming, string Race, string SwitchRisk,
	bool InDanger, [property: JsonIgnore] BattleAdvice? Finisher, [property: JsonIgnore] BattleAdvice? Switch)
{
	[JsonIgnore] internal AdviceControl? Control { get; init; }
	public AdviceStrategy? Strategy { get; init; }
	public string Survival { get; init; } = "";
	public string? Matchup { get; init; }
	[JsonIgnore] internal int UnsafeSwitches { get; init; }
	[JsonIgnore] internal int SafeRecovery { get; init; }
	[JsonIgnore] internal int LethalBeforeMove { get; init; }
	[JsonIgnore] internal bool CanContestTome { get; init; }
	[JsonIgnore] internal bool PreferRelay { get; init; }
	public string? ControlRisk => Control?.Summary;
	private sealed record Hit(int Slot, int Priority, int Min, int Max, string Text, bool Uncertain, bool MissingDamage);

	internal static BattleForecast Build(BattleState state, CombatCatalog? catalog)
	{
		var mine = state.MyActive!;
		var rival = state.RivalActive!;
		int field = state.Weather.ActiveId;
		var control = AdviceControl.Evaluate(state, catalog);
		int health = mine.Hp + Math.Max(0, mine.Shield);
		int enemyHealth = rival.Hp + Math.Max(0, rival.Shield);
		var outgoing = mine.Died || !state.Bar.CanAttack ? [] : Hits(mine, rival, true);
		var incoming = mine.Died ? [] : Hits(rival, mine, false);
		var danger = incoming.Where(hit => hit.Max >= health && !(mine.ContractSelfDamage > 0 && rival.SkillIds[hit.Slot - 1] == 2798))
			.OrderByDescending(hit => field == 7 ? -hit.Priority : hit.Priority).FirstOrDefault();
		bool? forcedFirst = state.ForcedMineFirst;
		bool MineFirst(int own, int enemy) => forcedFirst ?? (field == 7 ? own < enemy : own > enemy);
		bool EnemyFirst(int enemy, int own) => !forcedFirst ?? (field == 7 ? enemy < own : enemy > own);
		string race = "";
		BattleAdvice? finisher = null;
		foreach (var hit in outgoing.Where(hit => hit.Max > 0 && hit.Max >= enemyHealth).OrderByDescending(hit => hit.Min >= enemyHealth).ThenByDescending(hit => field == 7 ? -hit.Priority : hit.Priority))
		{
			bool lowRoll = hit.Min >= enemyHealth;
			string order = danger == null ? "" : hit.Priority > danger.Priority ? "我方基础先手高" :
				hit.Priority < danger.Priority ? "对方基础先手高" : "同先手，速度未定";
			if (danger?.Priority == hit.Priority && rival.Level == 100 && mine.OwnPanelSpeed is > 0 &&
				BattlePetSpeeds.FromBattle(state, catalog).RivalMaximum is double maximum)
			{
				int ownSpeed = (int)(mine.OwnPanelSpeed.Value * BattleDamageCalculator.StageMultiplier(mine.Stages[4]));
				int rivalSpeed = (int)(maximum * BattleDamageCalculator.StageMultiplier(rival.Stages[4]));
				order = $"同先手，我方约{ownSpeed}，对方满速估{rivalSpeed}，仍看修正";
			}
			if (field == 7 && danger != null) order = "梦境反序，需复核";
			if (forcedFirst.HasValue) order = forcedFirst.Value ? "我方先动" : "对方先动";
			string verdict = lowRoll ? "低值也够" : "需高伤";
			race = $"第{hit.Slot}格{verdict}" + (danger != null ? $"；双方有击倒机会，{order}" : "");
			if (control?.AtRisk.Contains(hit.Slot) == true) { race += "，可能先被控制"; continue; }
			if (rival.Id == 3300 && rival.Hp < rival.MaxHp && !MineFirst(hit.Priority, 14) &&
				Array.IndexOf(rival.SkillIds, (ushort)3650) is >= 0 and var charge && rival.KnownPpAt(charge) != 0 &&
				hit.Min < enemyHealth + Math.Min(rival.MaxHp - rival.Hp, (rival.MaxHp + 1) / 2))
			{
				race += "，14电荷可先回，非稳杀";
				continue;
			}
			if (!hit.Uncertain && lowRoll && (danger == null || MineFirst(hit.Priority, danger.Priority)))
			{
				finisher = new BattleAdvice(hit.Slot, danger == null ? "估伤低值够，尝试收尾" : $"先手较高，{verdict}，抢收尾");
				break;
			}
		}
		if (danger != null && race.Length == 0) race = "对方有击倒机会，优先检查防控或换宠";
		if (forcedFirst.HasValue) race = (forcedFirst.Value ? "对方带控阵亡，我方本次强制先手" : "我方带控阵亡，补位后本次强制后手") +
			(race.Length == 0 ? "" : "；" + race);
		var strategy = AdviceStrategy.Evaluate(state, catalog, control, danger != null,
			danger != null && catalog?.Skill(1429) is { } trade && EnemyFirst(danger.Priority, trade.Speed), finisher != null);
		int unsafeSwitches = 0, late = 0, recovery = 0;
		int worstHit = incoming.Max(hit => (int?)hit.Max) ?? 0;
		if (danger != null && state.Bar.CanAttack)
		{
			for (int slot = 0; slot < 4; slot++)
			{
				if (!BattleAdvisor.Available(mine, slot) || catalog?.Skill(mine.SkillIds[slot]) is not { } move) continue;
				if (!MineFirst(move.Speed, danger.Priority) || control?.AtRisk.Contains(slot + 1) == true)
				{
					late |= 1 << (slot + 1);
					continue;
				}
				if (move.Id is 3997 or 4002 or 3983 && mine.KnownPpAt(slot) > 0 && mine.HealingRate is null or 0 or 100 &&
					!incoming.Any(hit => hit.Uncertain || hit.MissingDamage) && !mine.TalentDisplayMarks.Values.Any(mark => mark.FlatHealingReduction) &&
					Math.Min(mine.MaxHp, mine.Hp + mine.MaxHp / 2) + mine.Shield > worstHit &&
					(control == null || control.AtRisk.Length == 0 || control.GuardSlot == slot + 1)) recovery = slot + 1;
			}
		}
		string survival = mine.Died ? "阵亡补位" : worstHit == 0 ? "无可量化伤害，不代表安全" :
			$"留场含盾{health}，单招已计最高约{worstHit}，" + (danger != null ? "有击倒风险" :
				incoming.Any(hit => hit.Uncertain || hit.MissingDamage) ? "仍有未定因素" : $"预计余{health - worstHit}");
		if (recovery > 0) survival += $"；第{recovery}格先手回复有望保住";
		if (mine.FrostSwordIntent > 0 || mine.Stages.Any(stage => stage > 0)) survival += "；换下损失强化或剑意";
		var risks = new List<string>();
		bool hitBeforeSwitch = !mine.Died && incoming.Any(hit => EnemyFirst(hit.Priority, 8) && hit.Max >= health);
		if (hitBeforeSwitch) risks.Add("8速换宠前原宠可能先被击倒");
		if (control?.RiskBeforeSwitch == true && state.Bar.CanChangeSpirit) risks.Add("8速换宠前原宠可能被控");
		BattleAdvice? change = null;
		double best = double.NegativeInfinity;
		bool forced = mine.Died || !state.Bar.CanAttack || (mine.SkillIds.Any(id => id != 0) &&
			Enumerable.Range(0, 4).All(slot => mine.SkillIds[slot] == 0 || mine.KnownPpAt(slot) == 0));
		bool preferRelay = false;
		bool canLeave = !forced && danger == null && control?.RiskBeforeSwitch != true && field != 7 && forcedFirst == null &&
			!outgoing.Any(hit => hit.Max >= enemyHealth || hit.MissingDamage && mine.OrpheusEchoEndRound > state.Round);
		bool preserveMirror = canLeave && mine.Id == 3244 && rival.Id == 3300 && strategy.Preserve(mine.Index) &&
			incoming.Any(hit => rival.SkillIds[hit.Slot - 1] == 1768 && hit.Max > 0);
		bool leaveConcert = canLeave && mine.Id == 3004 && rival.Id == 3244 && FixedDamageForecast.Concert(rival, mine) &&
			incoming.Any(hit => rival.SkillIds[hit.Slot - 1] is 3454 or 3455);
		foreach (var pet in state.MySpirits.Where(pet => BattleAdvisor.CanEnter(state, pet)))
		{
			var nextHits = Hits(rival, pet, false);
			var threats = mine.Died ? nextHits : nextHits.Where(hit => !EnemyFirst(hit.Priority, 8)).ToList();
			int worst = threats.Max(hit => (int?)hit.Max) ?? 0;
			int hp = pet.Hp + Math.Max(0, pet.Shield);
			bool unknown = nextHits.Count == 0 || threats.Any(hit => hit.Uncertain || hit.MissingDamage || hit.Max == 0);
			bool exposed = ((control?.ExposedOnEntry ?? 0) & (1 << pet.Index)) != 0;
			bool vulnerable = control != null && !control.ImmuneSwitches.Contains(pet.Index);
			bool avoidsControl = control is { GuardSlot: 0, AtRisk.Length: > 0, RiskBeforeSwitch: false } && !exposed;
			bool unsafeEntry = exposed || (vulnerable && control?.RiskBeforeSwitch == true) || worst >= hp || unknown || worst * 2 >= hp;
			if (unsafeEntry) unsafeSwitches |= 1 << pet.Index;
			risks.Add($"{pet.Index}号" + (mine.Died ? "补位后下轮" : "换入后") + (worst == 0 ? unknown ? "承伤未知" : "对手估算攻击先动" : $"最高约{worst}/{hp}" + (unknown ? "另有未知" : "")) +
				(exposed ? "可能被控" : vulnerable ? "，下轮需防控" : "") + (worst >= hp ? "可能阵亡" : !unsafeEntry && !vulnerable ? "可考虑接招" : "") +
				(strategy.Preserve(pet.Index) ? "需保留" : ""));
			bool poemReady = (preserveMirror || leaveConcert) && pet.Id == 2908 &&
				Array.IndexOf(pet.SkillIds, (ushort)2590) is >= 0 and var poem && pet.KnownPpAt(poem) > 0;
			bool canRelieve = poemReady && preserveMirror && !unsafeEntry && pet.Hp * 2 > pet.MaxHp &&
				nextHits.All(hit => hit.Priority < 13 && hit.Max < hp && !hit.MissingDamage);
			bool breakLoop = poemReady && leaveConcert && !exposed && pet.OrpheusStates is 0 or 1 &&
				pet.Index < mine.Index && worst < hp && threats.All(hit => !hit.MissingDamage) &&
				!incoming.Any(hit => hit.MissingDamage) &&
				nextHits.All(hit => hit.Priority < 13 || !hit.MissingDamage && worst + hit.Max < hp);
			if (!forced && !canRelieve && !breakLoop && (unsafeEntry || danger == null && (!avoidsControl || mine.FrostSwordIntent > 0 || mine.Stages.Any(stage => stage >= 2)))) continue;
			var reply = rival.Died ? [] : Hits(pet, rival, true);
			if (!forced && !Enumerable.Range(0, 4).Any(slot => pet.SkillIds[slot] != 0 && pet.KnownPpAt(slot) > 0)) continue;
			int nextWorst = nextHits.Max(hit => (int?)hit.Max) ?? 0;
			bool rescue = mine.Died && AdviceMatchup.RescueBeforeMountain(state, pet) > 0 &&
				nextHits.All(hit => hit.Priority < 11);
			bool empty = pet.SkillIds.Any(id => id != 0) && Enumerable.Range(0, 4).All(slot => pet.SkillIds[slot] == 0 || pet.KnownPpAt(slot) == 0);
			double score = (hp - (rescue ? 0 : worst)) / (double)Math.Max(1, (int)pet.MaxHp) - (unknown ? 0.35 : 0) +
				Math.Min(1, (reply.Max(hit => (int?)hit.Max) ?? 0) / (double)Math.Max(1, enemyHealth)) * 0.4 -
				(exposed ? 0.5 : 0) - (strategy.Preserve(pet.Index) ? 0.2 : 0) - (empty ? 2 : 0) -
				(nextWorst >= hp ? 0.5 : 0) - (strategy.ReserveSupport(pet.Index) ? 0.65 : 0);
			if (score <= best) continue;
			best = score;
			preferRelay = canRelieve || breakLoop;
			string reason = rescue ? "11绝境抢在泰山前群删救队" :
				forced ? "比较剩余精力和反打能力" :
				canRelieve ? "趁能扛泰山转史妹，留俄尔内战" :
				breakLoop ? "转未协奏史妹，仍防流徵抓换" :
				hitBeforeSwitch ? "换宠有风险，原宠可能先倒" :
				avoidsControl ? "换入免控，预估承伤较低" : "规避击倒，换入承伤较低";
			change = new BattleAdvice(-pet.Index, reason, SwitchName: catalog?.Spirit(pet.Id)?.Name ?? $"宠物#{pet.Id}");
		}
		return new BattleForecast(Describe(outgoing), Describe(incoming), race, string.Join("，", risks), danger != null, finisher, change)
		{
			Control = control, Strategy = strategy, Survival = survival, SafeRecovery = recovery,
			Matchup = AdviceMatchup.Describe(state, catalog),
			CanContestTome = forcedFirst != false && danger is { Priority: 10 } && field != 7 &&
				!incoming.Any(hit => hit.Priority >= 10 && hit.Min >= health),
			UnsafeSwitches = unsafeSwitches, LethalBeforeMove = late, PreferRelay = preferRelay
		};

		List<Hit> Hits(SpiritState source, SpiritState target, bool own)
		{
			var hits = new List<Hit>();
			if (catalog == null || source.Died) return hits;
			var attacker = catalog.Spirit(source.Id);
			var defender = catalog.Spirit(target.Id);
			var offense = own ? state.MyGuardianStats : state.RivalGuardianStats;
			var defense = own ? state.RivalGuardianStats : state.MyGuardianStats;
			var team = own ? state.RivalSpirits : state.MySpirits;
			for (int index = 0; index < 4; index++)
			{
				if (own ? !BattleAdvisor.Available(source, index) : source.KnownPpAt(index) == 0) continue;
				var skill = catalog.Skill(source.SkillIds[index]);
				if (skill == null) continue;
				int priority = skill.Speed;
				string label = $"{skill.Name}({priority}速)";
				if (!own) label += AdviceStrategy.Pp(source, index);
				var guard = AdviceGuard.For(source, skill, field);
				void Add(BattleDamageCalculator.DamageRange power, string effects, bool uncertain)
				{
					var estimate = FixedDamageForecast.Estimate(state, catalog, source, target, skill, power, own);
					var total = estimate.Total;
					if (total.Max == 0 && !uncertain && !estimate.Uncertain && !estimate.MissingDamage) return;
					string text = total.Max > 0 ? $"{total.Min}～{total.Max}" : "";
					hits.Add(new(index + 1, priority, total.Min, total.Max, label + text + effects + estimate.Details,
						uncertain || estimate.Uncertain, estimate.MissingDamage));
				}
				if (skill.DamageType is not (1 or 2))
				{
					bool pending = guard is { Damage.Length: > 0 } && skill.Id != 2797 &&
						(guard.Direct || AdviceGuard.CanTriggerCounter(source, target, catalog, skill, field));
					Add(default, pending ? guard!.Label + "数值未定" : "", pending);
					continue;
				}
				if (guard != null) label += guard.Label + "·";
				bool physical = skill.DamageType == 1;
				int stat = physical ? 0 : 2;
				double attackBase = (physical ? attacker?.Stats.Atk : attacker?.Stats.Ma) ?? 0;
				double defenseBase = (physical ? defender?.Stats.Def : defender?.Stats.Md) ?? 0;
				if (attackBase <= 0 || defenseBase <= 0 || source.Level == 0 || target.Level == 0 || skill.PowerValue <= 0)
				{
					bool missing = skill.Id is not (619 or 622 or 654 or 1069 or 1076 or 1086);
					Add(default, missing ? "威力未定" : "", missing);
					continue;
				}
				int attack = physical && source.OwnPanelEvidence is { Attack: > 0 } panel ? panel.Attack :
					PrisonFlameEstimate.HD0HPmQ1hdX(attackBase, source.Level, 255);
				int defend = PrisonFlameEstimate.HD0HPmQ1hdX(defenseBase, target.Level, 128);
				attack += (physical ? offense?.Attack : offense?.MagicAttack) ?? 0;
				defend += (physical ? defense?.Defend : defense?.MagicDefend) ?? 0;
				attack += PrisonFlameEstimate.Equipment(source, (byte)(stat + 1));
				defend += PrisonFlameEstimate.Equipment(target, (byte)(stat + 2));
				bool aria = BloodRules.HasAwakenedTalent(source, 118);
				bool recitative = BloodRules.HasAwakenedTalent(source, 119);
				int relation = BattleMatchup.Relation(skill.Property, defender, field, aria);
				if (relation > 0 && source.Charmed && BloodRules.HasAwakenedTalent(target, 119)) relation = 0;
				if (relation < 0 && ((aria || recitative) && source.Chorus >= 3 && source.SkillIds.Contains((ushort)3810) ||
					source.SkillIds.Contains((ushort)3915) && source.TalentDisplayMarks.TryGetValue("computation/self", out var mark) &&
					mark.Summary is "演算 1/3" or "演算 2/3" or "演算 3/3")) relation = 0;
				string effects = relation > 0 ? "克制" : relation < 0 ? "抵抗" : "";
				double power = skill.Id switch
				{
					1401 => skill.PowerValue + (source.Hp * 4 <= source.MaxHp ? 100 : source.Hp * 2 < source.MaxHp ? 50 : 0),
					1768 => Math.Min(420, 120 + 50 * source.Stages.Sum(stage => Math.Max(0, (int)stage))),
					2346 => Math.Min(360, 120 + 18 * target.Stages.Sum(stage => Math.Abs((int)stage)) +
						30 * Enumerable.Range(0, 4).Count(slot => target.SkillIds[slot] != 0 && target.KnownPpAt(slot) == 0)),
					2592 => Math.Min(200, 105 + FixedDamageForecast.DefenseGap(defender, target.Level) * 0.2),
					3995 => skill.PowerValue + Math.Min(80, 20 * target.Stages.Sum(stage => Math.Max(0, (int)stage))),
					_ => skill.PowerValue
				};
				power += source.PowerBonus + source.ContractPower;
				if (source.ContractPower > 0) effects += $"契约增威+{source.ContractPower:0.#}";
				if (aria || recitative) power *= BloodRules.SalemSongMultiplier(source.Chorus);
				double multiplier = Math.Pow(2, relation);
				bool concert = FixedDamageForecast.Concert(source, target);
				if (concert) { multiplier *= 1.5; effects += "协奏×1.5"; }
				if (skill.Property == 10 && BloodRules.HasAwakenedTalent(source, 90)) { multiplier *= 1.25; effects += "翼系血脉×1.25"; }
				if (recitative && BloodRules.IsEnvironment(field, catalog)) { multiplier *= 1.25; effects += "环境+25%"; }
				if (relation > 0 && (aria || BloodRules.HasAwakenedTalent(target, 118))) { multiplier *= 0.75; effects += "咏叹-25%"; }
				if (AdviceMatchup.HasSketchBoost(source, target))
				{ multiplier *= 1.2; effects += "墨菲斯写生×1.2"; }
				if (relation > 0 && Protected(target, 3997))
				{
					int ice = team.Count(other => other.Index != target.Index && other.Hp > 0 && catalog.Spirit(other.Id)?.Features.Contains(6) == true);
					int penalty = Math.Min(40, ice * 10);
					power = Math.Max(1, power - penalty);
					if (penalty > 0) effects += $"冰霜映魄威力-{penalty}";
				}
				if (target.Id == 3448 && target.FrostSwordEntrySkillId > 0 && Protected(target, target.FrostSwordEntrySkillId))
				{
					int reduction = FrostSwordRules.DamageReduction(target.FrostSwordIntent);
					multiplier *= 1 - reduction / 100d;
					effects += $"剑意-{reduction}%";
				}
				bool uncertain = false;
				if (own && (control?.TomeMissRisk & (1 << (index + 1))) is > 0)
				{ effects += "若典籍先命中免恐目标则可能落空"; uncertain = true; }
				if (target.ContractSelfDamage > 0 && skill.Id == 2798)
				{ effects += "若典籍先于目标下次出招则闪避"; uncertain = true; }
				if (own && skill.Id == 1768 && BattleAdvisor.PossibleDodge(state)) { effects += "丹成闪避待定"; uncertain = true; }
				if (Protected(target, 3208) && target.MaxHp > 0)
				{
					multiplier *= Math.Clamp((double)target.Hp / target.MaxHp, 0.5, 1);
					effects += "焚血按现血减伤";
					uncertain = true;
				}
				if (Protected(target, 3993)) effects += "招魂逐段减伤";
				if (Protected(target, 3846) || Protected(target, 3983))
				{ effects += "防控减伤未定"; uncertain = true; }
				if (Protected(target, 2208)) { effects += "青天是否限伤180看施放时血线"; uncertain = true; }
				if (skill.Id is 2207 or 2209 or 3022 or 3991 or 3992) { effects += "动态威力未定"; uncertain = true; }
				if (source.SkillIds.Contains((ushort)3810)) { effects += "瑶阶增伤未计"; uncertain = true; }
				if (target.SkillIds.Contains((ushort)3810) || Protected(target, 3915)) { effects += "减伤未定"; uncertain = true; }
				if (BloodRules.HasAwakenedTalent(source, 128)) { effects += "演算攻型及先手待定"; uncertain = true; }
				if (BloodRules.HasAwakenedTalent(target, 128)) { effects += "演算减威待定"; uncertain = true; }
				int boost = BattleMatchup.WeatherFactor(field, skill.Property);
				if (field == 13 && boost > 0)
				{
					multiplier *= 1.3;
					effects += "血月×1.3";
				}
				else if (field == 1 && skill.Property == 2)
				{
					multiplier *= 1.4;
					effects += "暴晒×1.4";
				}
				else if (boost != 0)
				{
					effects += boost > 0 ? "天气增伤未计" : "天气减伤未计";
					uncertain = true;
				}
				int attackStage = skill.Id switch
				{
					1540 or 3455 => Math.Min(6, source.Stages[stat] + 1),
					3454 when concert => Math.Min(6, source.Stages[stat] + 1),
					3651 => Math.Max(1, (int)source.Stages[stat]),
					_ => source.Stages[stat]
				};
				var range = BattleDamageCalculator.Power(source.Level, power, attack, defend, attackStage, target.Stages[stat + 1], multiplier);
				if (range is not { } damage) { Add(default, "威力未定", true); continue; }
				if (skill.Id == OrpheusMechanics.FlowSkill && source.SkillIds.Contains((ushort)OrpheusMechanics.ChordSkill) &&
					BattleDamageCalculator.Power(source.Level, power + 80, attack, defend, attackStage, target.Stages[stat + 1], multiplier) is { } boosted)
				{
					damage = new(damage.Min, boosted.Max);
					effects += "引商记录未定，增威0～80";
					uncertain = true;
				}
				if (skill.Id == 2593)
				{
					int limit = FixedDamageForecast.Stat(attackBase, source.Level, 255) * 4 / 10;
					damage = new(Math.Min(limit, damage.Min), Math.Min(limit, damage.Max));
				}
				if (Protected(target, 2796))
				{
					int reduction = field is 0 or 21 or 100 ? 60 : 80;
					damage = new(Math.Max(1, damage.Min - reduction), Math.Max(1, damage.Max - reduction));
					effects += $"幽冥-{reduction}";
				}
				if (BattleMatchup.PerHitCap(target) is int cap) effects += $"谜画单段上限{cap}";
				Add(damage, effects, uncertain);
			}
			return hits;
		}
	}

	private static bool Protected(SpiritState pet, uint skill) => pet.Guards.Any(guard => guard.Active && !guard.CountdownUnknown && guard.SkillId == skill);
	private static string Describe(List<Hit> hits) => string.Join("；", hits.Select(hit => hit.Text));
}
