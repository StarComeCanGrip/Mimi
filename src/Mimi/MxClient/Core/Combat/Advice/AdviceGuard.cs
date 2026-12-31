using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

internal sealed record AdviceGuard(int Turns, string Scope, bool Conditional = false, string Damage = "")
{
	internal bool Small => Turns is > 0 and <= 3 || Scope != "AllAbnormal";
	internal bool Direct => Damage is "威力伤害" or "附带固伤";
	internal static bool HealsOnUse(CombatSkill move) => move.Id is 1952 or 2397 or 3463 or 3817 or 3907 || move.Id != 3209 &&
		(move.Description.Contains("净化自身并回复精力") || move.Description.Contains("净化并回复自身精力") ||
		 move.Description.StartsWith("回复自身精力", System.StringComparison.Ordinal));
	internal string Label => (Conditional ? "条件" : "") + (Small ? "小防控" : "防控") +
		(Turns > 0 ? $"{Turns}回合" : "时长未定") + (Scope == "AllAbnormal" ? "" : "·" + ControlGuard.ShortScopeLabel(Scope)) +
		(Damage.Length == 0 ? "" : "·" + Damage);

	internal static AdviceGuard? For(SpiritState pet, CombatSkill move, int field)
	{
		var guard = Protection(pet, move, field);
		if (guard == null) return null;
		string damage = move.Id switch
		{
			2397 => "受威力伤害反击",
			2797 or 3811 or 3846 => "附带固伤",
			3915 => "后续威力技追伤",
			4002 => "先手受固伤可转剑意反击",
			1907 => "后手反弹",
			_ when move.PowerValue > 0 && move.DamageType is 1 or 2 => "威力伤害",
			_ when move.Description.Contains("反击对手") => "条件反击",
			_ when move.Description.Contains("追加固伤") || move.Description.Contains("造成固伤") => "条件固伤",
			_ => ""
		};
		return guard with { Damage = damage };
	}

	private static AdviceGuard? Protection(SpiritState pet, CombatSkill move, int field)
	{
		if (pet.Id == 3448 && (pet.FrostSwordEntrySkillId == 0 || pet.FrostSwordEntrySkillId == move.Id))
			return new(5, "AllAbnormal");
		if (move.Id == 2797)
		{
			int slot = System.Array.IndexOf(pet.SkillIds, (ushort)2796);
			return slot >= 0 && pet.KnownPpAt(slot) == 0 ? new(1, "AllAbnormal") : null;
		}
		if (move.Id==1952) return new(4,"AllAbnormal");
		if (move.Id==1955) return new(1,"AllAbnormal");
        if (move.Id is 1993 or 2206 or 1434 or 3463 or 3817) return new(5, "AllAbnormal");
        if (move.Id == 2447) return new(6, "AllAbnormal");
		if (move.Id == 2208) return field is 0 or 21 or 100 ? null : new(2, "AllAbnormal");
		if (move.Id is 3991 or 3907) return new(6, "AllAbnormal");
		if (move.Id == 2590) return new(5, "AllAbnormal");
		if (move.Id == 3209) return new(3, "AllAbnormal");
		if (move.Id == 3746) return new(3, "AllAbnormal", true);
		if (move.Id == 2397) return new(5, "AllAbnormal");
		if (move.Id == 1907) return new(0, "AllAbnormal", true);
		if (move.Id == 3915) return new(0, "AllAbnormal");
		var rule = RuleBook.Skill(move.Id);
		string scope = GuardFormulaObserver.Supports(move.Id) ? GuardFormulaObserver.Scope(move.Id) : rule?.GuardKnowledgeScope ?? "AllAbnormal";
		if (scope == "NonControl") return null;
		int turns = rule?.GuardTurns > 0 ? rule.GuardTurns : ControlGuard.SpecifiedTurns(move.Description);
		if (GuardKnowledgeCatalog.MkNgAr3KnyQ(move.Id) && turns == 0)
			return move.Description.Contains("免疫异常") || move.Description.Contains("免疫控制") ? new(0, scope, true) : null;
		return turns > 0 ? new(turns, scope) : null;
	}

	internal static bool CanTriggerCounter(SpiritState pet, SpiritState rival, CombatCatalog catalog, CombatSkill move, int field)
	{
		if (move.Id is not (2397 or 4002)) return false;
		if (move.Id == 4002)
		{
			int entry = pet.Id == 3448 && pet.FrostSwordEntrySkillId == 0 ? Rules.FrostSwordRules.EntryLayers(rival) : 0;
			if (rival.FrostSwordQi != 0 || pet.FrostSwordIntent + entry < 2) return false;
		}
		return Enumerable.Range(0, 4).Any(slot => rival.KnownPpAt(slot) != 0 && catalog.Skill(rival.SkillIds[slot]) is { } threat &&
			(field == 7 ? threat.Speed > move.Speed : threat.Speed < move.Speed) &&
			(move.Id == 2397 ? threat.PowerValue > 0 : threat.Description.Contains("追加固伤") || threat.Description.Contains("造成固伤")));
	}

	internal static string Status(SpiritState pet)
	{
		if (pet.Died) return "";
		if (pet.FieldStatusKnown && pet.ImmuneStatus == 0) return "当前无防控";
		string active = string.Join("、", pet.Guards.Where(guard => guard.Active && guard.Scope != "NonControl").Select(guard =>
		{
			string scope = guard.Scope == "AllAbnormal" ? "防控" : ControlGuard.ShortScopeLabel(guard.Scope);
			if (guard.Permanent) return scope + "永久";
			if (guard.CountdownUnknown) return scope + (guard.MinimumTurns > 0 ? $"至少{guard.MinimumTurns}回合" : "未定");
			return scope + (guard.Turns == 1 ? "末回合" : $"剩{guard.Turns}回合");
		}).Distinct());
		if (active.Length > 0) return active;
		return pet.FieldStatusKnown ? (pet.ImmuneStatus & 0x8000) != 0 ? "防控时长未定" : "部分免疫" : "无已知防控";
	}
}
