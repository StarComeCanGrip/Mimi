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
	public string? ControlRisk => Control?.Summary;
	private sealed record Hit(int Slot, int Priority, int Min, int Max, string Text, bool Uncertain);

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
		var danger = incoming.Where(hit => hit.Max >= health).OrderByDescending(hit => hit.Priority).FirstOrDefault();
		string race = "";
		BattleAdvice? finisher = null;
		foreach (var hit in outgoing.Where(hit => hit.Max >= enemyHealth).OrderByDescending(hit => hit.Min >= enemyHealth).ThenByDescending(hit => hit.Priority))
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
			string verdict = lowRoll ? "低值也够" : "需高伤";
			race = $"第{hit.Slot}格{verdict}" + (danger != null ? $"；双方有击倒机会，{order}" : "");
			if (control?.AtRisk.Contains(hit.Slot) == true) { race += "，可能先被控制"; continue; }
			if (field != 7 && !hit.Uncertain && (danger == null ? lowRoll : hit.Priority > danger.Priority))
			{
				finisher = new BattleAdvice(hit.Slot, danger == null ? "估伤低值够，尝试收尾" : $"先手较高，{verdict}，抢收尾");
				break;
			}
		}
		if (danger != null && race.Length == 0) race = "对方有击倒机会，优先检查防控或换宠";
		var risks = new List<string>();
		BattleAdvice? change = null;
		double best = double.NegativeInfinity;
		bool forced = mine.Died || !state.Bar.CanAttack || (mine.SkillIds.Any(id => id != 0) &&
			Enumerable.Range(0, 4).All(slot => mine.SkillIds[slot] == 0 || mine.KnownPpAt(slot) == 0));
		foreach (var pet in state.MySpirits.Where(pet => BattleAdvisor.CanEnter(state, pet)))
		{
			var threats = Hits(rival, pet, false);
			int worst = threats.Max(hit => (int?)hit.Max) ?? 0;
			int hp = pet.Hp + Math.Max(0, pet.Shield);
			bool unknown = worst == 0 || threats.Any(hit => hit.Uncertain);
			risks.Add($"{pet.Index}号" + (worst == 0 ? "未知" : $"最高约{worst}/{hp}" + (unknown ? "另有未知" : "")));
			bool avoidsControl = control is { GuardSlot: 0, AtRisk.Length: > 0 } && control.ImmuneSwitches.Contains(pet.Index);
			if (!forced && ((danger == null && !avoidsControl) || unknown || worst * 2 >= hp || mine.FrostSwordIntent > 0 || mine.Stages.Any(stage => stage >= 2))) continue;
			var reply = Hits(pet, rival, true);
			if (!forced && !reply.Any(hit => hit.Max > 0)) continue;
			double score = (hp - worst) / (double)Math.Max(1, (int)pet.MaxHp) - (unknown ? 0.35 : 0) +
				Math.Min(1, (reply.Max(hit => (int?)hit.Max) ?? 0) / (double)Math.Max(1, enemyHealth)) * 0.4;
			if (score <= best) continue;
			best = score;
			change = new BattleAdvice(-pet.Index, forced ? "比较剩余精力和反打能力" : avoidsControl ? "换入免控，预估承伤较低" : "规避击倒，换入承伤较低",
				SwitchName: catalog?.Spirit(pet.Id)?.Name ?? $"宠物#{pet.Id}");
		}
		return new BattleForecast(Describe(outgoing), Describe(incoming), race, string.Join("，", risks), danger != null, finisher, change) { Control = control };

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
				if (skill == null || skill.DamageType is not (1 or 2)) continue;
				int priority = skill.Speed;
				string label = $"{skill.Name}({priority}速)";
				bool physical = skill.DamageType == 1;
				int stat = physical ? 0 : 2;
				double attackBase = (physical ? attacker?.Stats.Atk : attacker?.Stats.Ma) ?? 0;
				double defenseBase = (physical ? defender?.Stats.Def : defender?.Stats.Md) ?? 0;
				if (attackBase <= 0 || defenseBase <= 0 || source.Level == 0 || target.Level == 0 || skill.PowerValue <= 0)
				{
					hits.Add(new(index + 1, priority, 0, 0, label + "未定", true));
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
				double power = skill.PowerValue + source.PowerBonus;
				if (aria || recitative) power *= BloodRules.SalemSongMultiplier(source.Chorus);
				double multiplier = Math.Pow(2, relation);
				if (recitative && BloodRules.IsEnvironment(field, catalog)) { multiplier *= 1.25; effects += "环境+25%"; }
				if (relation > 0 && (aria || BloodRules.HasAwakenedTalent(target, 118))) { multiplier *= 0.75; effects += "咏叹-25%"; }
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
				if (source.SkillIds.Contains((ushort)3810)) { effects += "瑶阶增伤未计"; uncertain = true; }
				if (target.SkillIds.Contains((ushort)3810) || Protected(target, 3915)) { effects += "减伤未定"; uncertain = true; }
				if (BloodRules.HasAwakenedTalent(source, 128)) { effects += "演算攻型及先手待定"; uncertain = true; }
				if (BloodRules.HasAwakenedTalent(target, 128)) { effects += "演算减威待定"; uncertain = true; }
				int boost = BattleMatchup.WeatherFactor(field, skill.Property);
				if (boost != 0)
				{
					effects += boost > 0 ? "天气增伤未计" : "天气减伤未计";
					uncertain = true;
				}
				var range = BattleDamageCalculator.Power(source.Level, power, attack, defend, source.Stages[stat], target.Stages[stat + 1], multiplier);
				if (range is not { } damage) continue;
				hits.Add(new(index + 1, priority, damage.Min, damage.Max, $"{label}{damage.Min}～{damage.Max}{effects}", uncertain));
			}
			return hits;
		}
	}

	private static bool Protected(SpiritState pet, uint skill) => pet.Guards.Any(guard => guard.Active && !guard.CountdownUnknown && guard.SkillId == skill);
	private static string Describe(List<Hit> hits) => string.Join("；", hits.Select(hit => hit.Text));
}
