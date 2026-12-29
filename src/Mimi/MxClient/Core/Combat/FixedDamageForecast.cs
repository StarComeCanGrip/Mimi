using System;
using System.Linq;
using System.Text.RegularExpressions;
using Range = MxClient.Core.Combat.BattleDamageCalculator.DamageRange;

namespace MxClient.Core.Combat;

internal static class FixedDamageForecast
{
	private static readonly Regex DamageText = new(@"(?:造成|追加|附加|给予|附带|扣除)[^。，；]{0,24}(?:固伤|固定伤害|定额伤害)");
	internal static bool Protected(SpiritState pet, uint skill) => pet.Guards.Any(guard =>
		guard.Active && (!guard.CountdownUnknown || guard.MinimumTurns > 0) && guard.SkillId == skill);
	internal static int Stat(double value, int level, int effort = 128) => value <= 0 || level <= 0 ? 0 :
		PrisonFlameEstimate.HD0HPmQ1hdX(value, level, effort);
	internal static int DefenseGap(CombatSpirit? defender, int level) => defender == null ? 0 :
		Math.Abs(Stat(defender.Stats.Def, level) - Stat(defender.Stats.Md, level));
	internal static bool Concert(SpiritState source, SpiritState target) => BloodRules.HasAwakenedTalent(source, 95) &&
		target.OrpheusStates == OrpheusMechanics.ConcertoState && !target.OrpheusTalentAssumed;
	internal static int Requiem(SpiritState target, int field)
	{
		bool clear = field is 0 or 21 or 100;
		return Math.Min(clear ? 150 : 200, (clear ? 40 : 60) + Math.Max(0, target.MaxHp - target.Hp) * 15 / 100);
	}

	internal static (Range Total, string Details, bool Uncertain, bool MissingDamage) Estimate(BattleState state, CombatCatalog catalog,
		SpiritState source, SpiritState target, CombatSkill skill, Range power, bool own, int? fieldOverride = null)
	{
		var attacker = catalog.Spirit(source.Id);
		var defender = catalog.Spirit(target.Id);
		int field = fieldOverride ?? state.Weather.ActiveId;
		bool unknown = false;
		bool incomplete = false;
		string notes = "";
		bool electron = target.TalentDisplayMarks.Values.Any(mark => mark.Key == "crystal_electron" && mark.Count == "1") &&
			attacker?.Features.Any(element => element is 4 or 17) == true;
		int lost = Math.Max(0, source.MaxHp - source.Hp);
		int enemyLost = Math.Max(0, target.MaxHp - target.Hp);
		int changes = target.Stages.Count(stage => stage != 0);
		int? cap = BattleMatchup.PerHitCap(target);
		int colors = Protected(target, 3744) ? (own ? state.MySpirits : state.RivalSpirits).Count(pet =>
			pet.TalentDisplayMarks.Values.Any(mark => mark.Key == "morpheus_color" && mark.Count != "?")) : -1;
		bool eagleGuard = Protected(target, 3463);
		var lowPath = eagleGuard ? new HarpyEagleRules.GuardPath(target) : null;
		var highPath = eagleGuard ? new HarpyEagleRules.GuardPath(target) : null;
		int segments = 0;
		Range Mitigate(Range raw, bool fixedHit)
		{
			if (raw.Max <= 0) return default;
			// The extra segment of this move is derived from its already modified power damage.
			if (electron && !(fixedHit && skill.Id == 1768))
				raw = new(raw.Min * 125 / 100, raw.Max * 125 / 100);
			if (Protected(target,3817))
			{
				raw=new(raw.Min*80/100,raw.Max*90/100);
				unknown=true;
			}
			int reduction = colors < 0 ? 0 : 60 + 10 * Math.Min(3, colors);
			if (fixedHit && Protected(target, 2397))
			{
				raw = new(raw.Min * 4 / 10, raw.Max * 4 / 10);
				notes += "·铠甲固伤减60%";
			}
			if (Protected(target, 2796)) reduction += fixedHit ? 40 : field is 0 or 21 or 100 ? 60 : 80;
			if (fixedHit && Protected(target, 3452)) reduction += 50;
			if (fixedHit && (Protected(target, 3997) || Protected(target, 3846) || Protected(target, 3983))) unknown = true;
			bool poem = Protected(target, 2590);
			if (poem) unknown = true;
			int Reduce(int amount, int defense)
			{
				if (amount == 0) return 0;
				if (Protected(target, 3993) && target.MaxHp > 0)
					amount = (skill.Property is 14 or 16) == (amount * 2 >= target.MaxHp) ? amount * 40 / 100 : amount - 40;
				return Math.Clamp(amount - defense, 1, Math.Max(1, cap ?? int.MaxValue));
			}
			int low = Reduce(raw.Min, reduction + (poem ? 80 : 0));
			int high = Reduce(raw.Max, reduction);
			int threshold = (target.MaxHp + 1) / 2;
			if (Protected(target, 3993) && raw.Min < threshold && raw.Max >= threshold)
			{
				low = Math.Min(low, Reduce(threshold, reduction));
				high = Math.Max(high, Reduce(threshold - 1, reduction));
			}
			if (lowPath != null && highPath != null)
			{
				// Crossing 200 HP can make a higher roll generate a shield one segment earlier.
				if (++segments > 1 && (lowPath.LastReset >= 0 || highPath.LastReset >= 0)) unknown = true;
				low = lowPath.Hit(low);
				high = highPath.Hit(high);
			}
			return new(Math.Min(low, high), Math.Max(low, high));
		}
		if (Protected(target,1952) && LunaRules.ProtectedFrom(attacker))
		{
			power=new(power.Min*3/10,power.Max*3/10);
			notes+="·圆月对武虫宠威力减70%";
		}
		double fieldReduction = AdviceCloud.NoElements(target) ? 1 : AdviceField.PowerReduction(field, defender, skill.DamageType);
		if (fieldReduction < 1 && power.Max > 0)
		{
			power = new((int)(power.Min * fieldReduction), (int)(power.Max * fieldReduction));
			notes += field == 18 ? "·陨石石系物理减50%" : "·芬芳草系威力减50%";
		}
		if (power.Max > 0 && BloodRules.HasAwakenedTalent(target, 28))
		{
			int bonus = target.Stages.Any(stage => stage < 0) ? 5 : 0;
			power = new(power.Min * (65 - bonus) / 100, power.Max * (95 - bonus) / 100);
			notes += $"·青史减{5 + bonus}～{35 + bonus}%";
		}
		Range total = default;
		var cry = skill.Id == 3465 ? HarpyEagleRules.Cry(source, target) : default;
		if (cry.Splash > 0)
		{
			Add(cry.Splash, label: "清强固");
			notes += $"·另波及{cry.Splash}";
		}
		bool follow = skill.Id == 3464 && source.Eagle?.Continuing(state.Round) == true;
		power = follow ? default : Mitigate(power, false);
		total = new(total.Min + power.Min, total.Max + power.Max);
		void Add(int low, int? high = null, string label = "固")
		{
			var segment = Mitigate(new(low, high ?? low), true);
			if (segment.Max == 0) return;
			total = new(total.Min + segment.Min, total.Max + segment.Max);
			notes += $"·{label}{segment.Min}" + (segment.Min == segment.Max ? "" : $"～{segment.Max}");
		}
		void Missing(string label = "固伤") { notes += $"·{label}未定"; incomplete = true; }
		bool Impaired(SpiritState pet) => pet.Stages.Any(stage => stage < 0) || pet.Buffs.Any(buff => BuffNames.Status(buff.Id).Length > 0);
		switch (skill.Id)
		{
			case 572: Add(0, 80); break;
			case 619: Add(120); break;
			case 622 or 1076: Add(60); break;
			case 654: if (target.Stages[4] < 0) Add(60); break;
			case 1069: Add(50); break;
			case 1086 or 1104: Add(100); break;
			case 1089: Add(0, 60); break;
			case 1429:
				int attack = Stat(attacker?.Stats.Atk ?? 0, source.Level, 255);
				int basis = attack * 6 / 10 + 70 * Math.Max(0, (int)source.Stages[0]);
				if (attack > 0) Add(basis + 55, basis + 80, "自爆固"); else Missing();
				unknown = true;
				break;
			case 1955:
				int line=LunaRules.Threshold(LunaRules.Negative(source));
				if (target.Hp<line) Add(9999,label:"暗月斩杀固");
				notes+=$"·出手时精力<{line}才斩杀，否则删最近招4PP";
				unknown=true;
				break;
			case 1768:
				var splash = new Range(power.Min * 3 / 10, power.Max * 3 / 10);
				Add(splash.Min, splash.Max);
				if (field == 9) notes += "·沃土改回自身20%，不波及";
				else if (splash.Max > 0 && target.Index == (own ? state.RivalActiveIndex : state.MyActiveIndex))
				{
					var team = own ? state.RivalSpirits : state.MySpirits;
					var bench = team.Where(pet => pet.Index != target.Index && pet.Hp > 1).ToArray();
					int Loss(int amount) => bench.Sum(pet => Math.Min(pet.Hp - 1, amount));
					if (bench.Length > 0)
						notes += $"·命中另波及{(own ? "敌" : "我")}后排{bench.Length}只合计约{Loss(splash.Min)}～{Loss(splash.Max)}（留1血）";
				}
				break;
			case 2398:
				var members = own ? state.RivalSpirits : state.MySpirits;
				var guards = own ? state.MyGuardianStats : state.RivalGuardianStats;
				int magic = source.OwnStats?.MagicAttack ?? Stat(attacker?.Stats.Ma ?? 0, source.Level, 255);
				int observed = own ? 0 : state.RivalHistory.Current(state.Round, source).ColdLoss;
				if (observed <= 0 && (magic <= 0 || source.MaxHp == 0)) { Missing("寒音全队伤害"); break; }
				magic += (guards?.MagicAttack ?? 0) + PrisonFlameEstimate.Equipment(source, 3);
				int amount = observed > 0 ? observed : VioletRules.ColdSong(source.MaxHp, magic);
				string songBasis = observed > 0 ? "按上轮后排同额损失" : source.OwnStats == null ? "按估计裸魔攻" : "按面板";
				Add(amount, label: $"寒音全队伤害（{songBasis}）命中固");
				var reserves = members.Where(pet => pet.Index != target.Index && pet.Hp > 1).ToArray();
				notes += $"·若命中闪避1回合，另{reserves.Length}只后排合计约{reserves.Sum(pet => Math.Min(pet.Hp - 1, amount))}";
				notes += field == VioletRules.Mist ? "·必中额耗1持续3回合" : "·必中倒置后手治疗并挂混乱标记";
				unknown = true;
				break;
			case 2207:
				int defense = Stat(defender?.Stats.Def ?? 0, target.Level);
				if (defense > 0) Add(0, defense * 3 / 10, "失场固"); else Missing();
				break;
			case 2208: if (source.Hp * 2 <= source.MaxHp) Add(lost * 4 / 10); break;
			case 2344: Add(0, enemyLost / 5); break;
			case 2346: Add(Math.Min(240, 40 + changes * 50)); break;
			case 2591:
				int reset = source.Stages.Where((stage, index) => stage != 0 && (index != 2 || stage < 0)).Count();
				int cleansed = source.Buffs.Count(buff => BuffNames.Status(buff.Id).Length > 0);
				Add(80, 80 + (reset + cleansed) * 60, "吸");
				if (!AdviceControl.Immune(target, 1, field) && !AdviceControl.Immune(target, 13, field)) Add(0, 999, "双控斩杀");
				unknown = true;
				break;
			case 2592:
				if (field == 18) break;
				if (defender == null || target.Level == 0) Missing();
				else Add(Math.Max(0, (target.Hp * 35 - DefenseGap(defender, target.Level) * 70) / 100));
				break;
			case 2797: Add(Requiem(target, field)); break;
			case 3022: if (target.Hp >= source.Hp) Add(80); break;
			case 3453: Add(Math.Min(200, 60 + changes * 30)); break;
			case 3455: Add(Impaired(source) || Impaired(target) ? 100 : 0, 100); break;
			case 3456:
				if (source.SkillIds.Contains((ushort)3453)) Add(0, 150, "记录固");
				int inverted = source.Stages.Sum(stage => Math.Max(0, -(int)stage));
				if (inverted > 0) Add(0, Math.Min(200, 40 + inverted * 40), "倒置固");
				break;
			case 3463 or 3466: break;
			case 3464:
				if (follow)
				{
					var memory = source.Eagle!;
					var followHit = memory.Follow(target.Hp, state.Round > memory.Start, true);
					Add(followHit.Damage, label: "困兽固");
					if (followHit.RestorePp > 0) notes += "·全回2PP";
					unknown = true;
				}
				break;
			case 3465:
				if (cry.Delete == 2 && target.MaxHp == 0) Missing("吸血");
				else if (cry.Drain > 0) Add(cry.Drain, label: "吸");
				break;
			case 3652: Add(0, lost * 35 / 100, "对威力固"); break;
			case 3745:
				var allies = own ? state.MySpirits : state.RivalSpirits;
				var sketch = allies.FirstOrDefault(pet => !pet.Died && pet.TalentDisplayMarks.Values.Any(mark => mark.Key == "morpheus_sketch"));
				if (sketch == null) break;
				int slot = Array.IndexOf(source.SkillIds, (ushort)3748);
				int? energy = slot < 0 ? 0 : source.KnownPpAt(slot);
				if (catalog.Spirit(sketch.Id) is not { } model || energy == null || attacker == null || defender == null) { Missing("写生固伤"); break; }
				bool physical = model.Stats.Atk > model.Stats.Ma;
				var sketchHit = BattleDamageCalculator.Power(source.Level, 80 + 15 * energy.Value,
					Stat(physical ? attacker.Stats.Atk : attacker.Stats.Ma, source.Level, 255), Stat(physical ? defender.Stats.Def : defender.Stats.Md, target.Level),
					restraint: Math.Pow(2, BattleMatchup.Relation(model.Element, defender, field, false)));
				if (sketchHit is { } hit) Add(Math.Min(200, hit.Min), Math.Min(200, hit.Max), "写生固"); else Missing();
				break;
			case 3908:
				Add(0,Math.Min(150,power.Max*35/100),"若对方用威力技追固");
				unknown=true;
				break;
			case 3818:
				Add(VeilRules.ChainFixed(enemyLost+Math.Max(0,power.Min-target.Shield)),
					VeilRules.ChainFixed(enemyLost+Math.Max(0,power.Max-target.Shield)),"伤后固");
				break;
			case 3819:
				notes+=$"·另波及最高血后排{VeilRules.Splash(power.Min,field==13)}～{VeilRules.Splash(power.Max,field==13)}";
				break;
			case 3008:
				Add(0,VeilRules.BranchFixed(target.Hp-source.Hp),"按现血差固");
				unknown=true;
				break;
			case 3992:
				int Powers(SpiritState pet) => pet.SkillIds.Count(id => catalog.Skill(id)?.DamageType is 1 or 2);
				if (source.SkillIds.Concat(target.SkillIds).Any(id => catalog.Skill(id) == null)) Add(0, 100);
				else if (Powers(source) >= Powers(target)) Add(100);
				break;
			case 3995:
				int magicDefense = Stat(defender?.Stats.Md ?? 0, target.Level);
				if (magicDefense > 0) Add(Math.Min(150, magicDefense / 5)); else Missing();
				int strong = target.Stages.Count(stage => stage >= 2);
				if (strong > 0) Add(Math.Min(120, 30 + power.Min * 3 / 10), Math.Min(120, 30 + power.Max * 3 / 10), "清强固");
				int Bonus(int damage) => Math.Min(120, 30 + (enemyLost + Math.Max(0, damage - target.Shield)) / 5);
				if (strong >= 2) Add(Bonus(total.Min), Bonus(total.Max), "多项固");
				break;
			case 3996: Add(Math.Min(300, 60 + lost * 4 / 10)); break;
			case 3208 or 3209 or 3452 or 3651 or 3744 or 3993 or 3994 or 4002: break;
			default:
				if (DamageText.IsMatch(skill.Description) || Codex.SkillDesc(skill.Id)?.Desc2 is { Length: > 0 } extra && DamageText.IsMatch(extra)) Missing();
				break;
		}
		if (skill.DamageType is 1 or 2 && skill.Id != 3993 && Protected(source, 3993)) Add(0, 80, "若蓄满固");
		if (BloodRules.HasAwakenedTalent(source, 95) && !Concert(source, target))
		{
			if (target.OrpheusStates is 0 or 1 && target.Index is >= 1 and <= 6 && skill.Id != 3454) Add(10 * target.Index, label: "音阶固");
			else Add(0, 70, "音阶固");
		}
		if (source.OrpheusEchoEndRound > state.Round) Missing("刻角续段");
		if (skill.Id == 2397) notes += "·净化回半血，免异常负面5回合，逐次按伤后已损和当时耗PP反伤";
		if (power.Max > 0 && Protected(target, 2397))
		{
			int slot = Array.IndexOf(target.SkillIds, (ushort)2397);
			if (slot >= 0 && target.KnownPpAt(slot) is byte remaining && catalog.Skill(2397) is { } armor)
			{
				int spent = Math.Max(0, armor.PpMax - remaining);
				int Reflect(int hit) => VioletRules.Counter(Math.Min(target.MaxHp, enemyLost + Math.Max(0, hit - target.Shield)), spent);
				notes += $"·若威力段扣血且铠甲已耗{spent}PP不变，反伤约{Reflect(power.Min)}～{Reflect(power.Max)}";
			}
			else notes += "·铠甲反伤按伤后已损和实时耗PP计算";
			notes += "·威力伤害本身不变，部分关联效果可能按2.5倍派生";
		}
		if (Protected(target,3817)) notes+="·囚界减伤10%～20%";
		if (electron) notes += "·目标电子×1.25";
		if (notes.Length > 0 && power.Max > 0) notes = $"·威{power.Min}～{power.Max}" + notes;
		if (total.Max > 0 && Protected(target, 2590)) notes += "·千古受击数未定";
		if (eagleGuard && segments > 0 && HarpyEagleRules.Positive(target) > 0)
		{
			notes += "·蔽日减伤30%";
			if (lowPath!.LastReset >= 0 || highPath!.LastReset >= 0) notes += "·低血重置生盾，逐段推算";
		}
		return (total, notes, unknown, incomplete);
	}
}
