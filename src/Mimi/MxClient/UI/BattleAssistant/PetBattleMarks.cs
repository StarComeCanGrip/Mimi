using System;
using System.Collections.Generic;
using System.Drawing;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.UI.Recovered;
using MxClient.UI.BattleAssistant;

namespace MxClient.UI;

internal static class PetBattleMarks
{
	// 新增由 SpiritState 直接读取的宠物标记时，在此调用它的显示方法。
	// 在 BattleDisplayOptionCatalog.Build 注册相同的键，卡片会统一处理显示开关和排序。
	internal static void AddTo(List<BattleBadgeViewModel> badges, SpiritState pet, AppConfig config,
		SharedNumericEnum disclosure, bool activeInBattle, bool mine, Color highlightedCount)
	{
		AddLongjingMarks(badges, pet, config);
		if (BattleDisplayOptionCatalog.IsMarkEnabled(config, "frost_sword"))
		{
			if (pet.FrostSwordQi > 0)
				badges.Add(BattleBadgeViewModel.Mark("frost_sword_qi", $"剑气 {pet.FrostSwordQi}/6", pet.FrostSwordQi.ToString(), summary: $"剑气{pet.FrostSwordQi}/6"));
			if (pet.FrostSwordIntent > 0)
				badges.Add(BattleBadgeViewModel.Mark("frost_sword_intent", $"剑意 {pet.FrostSwordIntent}/6", pet.FrostSwordIntent.ToString(), summary: $"剑意{pet.FrostSwordIntent}/6"));
		}
		if (pet.Id == 3447 && BattleDisplayOptionCatalog.IsMarkEnabled(config, "frost_dragon"))
		{
			string loop = FrostDragonSkillDisplay.LoopHint(pet, activeInBattle);
			string pactSummary = $"霜契{pet.FrostPact}/15" + (loop.Length > 0 ? "｜" + loop : "");
			badges.Add(BattleBadgeViewModel.Mark("frost_pact", $"霜契 {pet.FrostPact}/15", pet.FrostPact.ToString(), summary: pactSummary));
			if (pet.FrostDragonIceFrost)
			{
				string frostTip = "冰霜：重复8速保留冰霜并加1层霜契；下次登场消耗冰霜，保留霜契。" + loop;
				badges.Add(BattleBadgeViewModel.Mark("frost_armor", frostTip, summary: "冰霜✓"));
			}
		}
		if (BattleDisplayOptionCatalog.IsMarkEnabled(config, "xiaoyu") && XiaoyuSkillDisplay.Clothing(pet) is { Length: > 0 } clothes)
			badges.Add(BattleBadgeViewModel.Mark("xiaoyu", clothes, summary: clothes));
		if (config.MarkYinYang && TalentMarkDisplayPolicy.BuildYinYangMark(pet, disclosure, activeInBattle, mine) is { } yinYang)
			AddTalentBadge(badges, yinYang);
		if (pet.WuShengMarked)
			badges.Add(BattleBadgeViewModel.Mark("demon", "魔障（武圣标记）"));
		AddSalemMarks(badges, pet, highlightedCount);
	}

	internal static void AddTalentBadge(List<BattleBadgeViewModel> badges, TalentDisplayMark mark)
	{
		var badge = BattleBadgeViewModel.Mark(mark.Key, mark.Tip, mark.Count, hoverOnly: mark.HoverOnly, summary: mark.Summary) with { Origin = mark.Origin };
		badges.Add(badge);
	}

	private static void AddLongjingMarks(List<BattleBadgeViewModel> badges, SpiritState pet, AppConfig config)
	{
		if (!BattleDisplayOptionCatalog.IsMarkEnabled(config, "linglu") && !BattleDisplayOptionCatalog.IsMarkEnabled(config, "lingya"))
			return;
		if (pet.LingYaGiven)
			badges.Add(BattleBadgeViewModel.Mark("lingya", "灵芽已触发", summary: "灵芽✓"));
		if (pet.LingLu > 0)
			badges.Add(BattleBadgeViewModel.Mark("linglu", $"灵露 {pet.LingLu}", pet.LingLu.ToString(), summary: $"灵露{pet.LingLu}"));
		if (pet.LingNeng <= 0) return;
		badges.Add(BattleBadgeViewModel.Mark("lingneng", $"灵能 {pet.LingNeng}", pet.LingNeng.ToString(), summary: $"灵能{pet.LingNeng}"));
		int count = Math.Clamp(pet.LingNengCount, 0, 4);
		badges.Add(BattleBadgeViewModel.Mark("lingneng_count", $"累计强化 {count}/4", count.ToString(), summary: $"强化{count}/4"));
	}

	private static void AddSalemMarks(List<BattleBadgeViewModel> badges, SpiritState pet, Color highlightedCount)
	{
		if (pet.BloodKey == "salem")
		{
			badges.Add(BattleBadgeViewModel.Mark("salem", pet.BloodTip, pet.Chorus.ToString(), pet.Chorus >= 3 ? highlightedCount : null));
			if (pet.Melody > 0)
				badges.Add(BattleBadgeViewModel.Mark("xuanlv", $"旋律 {pet.Melody}/6（出招时攒够就转成歌曲）", pet.Melody.ToString()));
		}
		if (pet.Charmed)
			badges.Add(BattleBadgeViewModel.Mark("charm", pet.CharmNote.Length > 0 ? pet.CharmNote : "魅惑（塞勒姆在场 3 回合推断）"));
	}
}
