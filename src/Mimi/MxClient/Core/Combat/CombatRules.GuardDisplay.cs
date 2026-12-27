using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed partial class CombatRules
{
	internal void RefreshGuardMarks()
	{
		foreach (var spirit in AllSpirits)
		{
			var guard = spirit.Guard;
			var marks = spirit.TalentDisplayMarks;
			if (guard.SkillId == 2622 && guard.CountdownUnknown)
			{
				marks["a101/guard-timing"] = new TalentDisplayMark("a101_guard",
					"暴走免疫计时\n原文明确退场保留暴走形态与免疫；场下计时是否暂停缺少明确依据，未把上次时长当作当前精确值。\n不延续提升威力伤害与减免固伤的退场效果。",
					null, HoverOnly: true, "暴走免疫计时未定");
			}
			else marks.Remove("a101/guard-timing");

			if (guard.Permanent)
			{
				string scope = ControlGuard.ShortScopeLabel(guard.Scope);
				string label = guard.SkillId == 3309 && guard.Scope == "ControlOnly" ? "七控免疫" : scope + " 永久";
				marks["guard/permanent"] = new TalentDisplayMark("guard_permanent",
					$"{scope}永久\n来源：{guard.Skill}\n免疫范围：{ControlGuard.ScopeLabel(guard.Scope)}", null, HoverOnly: true, label);
			}
			else if (guard.CountdownUnknown && guard.SkillId is 2104 or 2509)
			{
				marks["guard/permanent"] = new TalentDisplayMark("guard_permanent",
					"永久防控状态未定\n当前动作不能唯一判定永久分支或主动退出，不把候选冒充永久生效。", null, HoverOnly: true, "永久防控状态未定");
			}
			else marks.Remove("guard/permanent");
		}
	}

	private void RefreshPermanentGuards(CombatCatalog? catalog)
	{
		foreach (var spirit in AllSpirits)
		{
			uint owner = Owner(_model.MySpirits.Contains(spirit));
			if (spirit.Id == 2829 || spirit.SkillIds.Contains((ushort)2509) || spirit.Guard.SkillId == 2509)
				SetPermanentGuard(spirit, 2509, CrownGuard.KnownPermanent(owner, spirit.Index), catalog);
			if (spirit.Id == 2585 || spirit.SkillIds.Any(id => id is 2103 or 2104) || spirit.Guard.SkillId == 2104)
				SetPermanentGuard(spirit, 2104, DawnGuard.KnownPermanent(owner, spirit.Index), catalog);
		}
	}

	private static void SetPermanentGuard(SpiritState spirit, uint skillId, bool? permanent, CombatCatalog? catalog)
	{
		if (permanent == null && skillId == 2104) spirit.RemoveGuard(2103);
		var guard = spirit.GetOrCreateGuard(skillId);
		if (permanent == false)
		{
			if (guard.Permanent || guard.CountdownUnknown) guard.Clear();
			return;
		}
		guard.SetDuration(0);
		guard.Permanent = permanent == true;
		guard.CountdownUnknown = !permanent.HasValue;
		guard.SkillId = skillId;
		guard.Skill = catalog?.Skill(skillId)?.Name ?? (skillId == 2509 ? "七彩王冠" : "曦光霁曙");
		guard.Source = GuardSource.Inferred;
		guard.Scope = "AllAbnormal";
	}
}
