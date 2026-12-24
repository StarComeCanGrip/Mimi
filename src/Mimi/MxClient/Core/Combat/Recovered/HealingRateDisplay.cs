using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class HealingRateDisplay
{
	internal static TalentDisplayMark? hdBHq51iJiX(byte? P_0, IEnumerable<TalentDisplayMark>? marks = null)
	{
		bool flag;
		if (P_0.HasValue)
		{
			byte valueOrDefault = P_0.GetValueOrDefault();
			if (valueOrDefault != 0 && valueOrDefault != 100)
			{
				flag = false;
				goto IL_03d3;
			}
		}
		flag = true;
		goto IL_03d3;
		IL_03d3:
		if (flag)
		{
			return null;
		}
		string text = ((P_0 < 100) ? "减疗" : "增疗");
		TalentDisplayMark[] source = (marks ?? Array.Empty<TalentDisplayMark>()).ToArray();
		bool flag2 = source.Any((TalentDisplayMark m) => m.HealingPreviewName != "日月齐光" && (m.Key == "healing_rate_window" || (m.Key == "healing_down" && !m.FlatHealingReduction)));
		if (P_0 == 70 && !flag2 && source.Any((TalentDisplayMark m) => m.ExclusiveDaylightRate && m.HealingPreviewHidden))
		{
			return null;
		}
		string[] array = (from m in source
			where !m.HealingPreviewHidden && (m.Count == null || BattleMarkTextNormalizer.XIpHINxBr0R(m.Count) != null)
			select (m.Key == "healing_rate_window") ? BattleMarkTextNormalizer.eqZHI9t2mUv(m.Tip) : ((!(m.Key == "healing_down") || m.FlatHealingReduction) ? "" : Regex.Match(BattleMarkTextNormalizer.eqZHI9t2mUv(m.Tip), "(?:还剩|剩余|持续)?\\s*\\d+\\s*回合").Value.Trim()) into s
			where s.Length > 0
			select s).Distinct<string>(StringComparer.Ordinal).ToArray();
		string text2 = $"{text} · 精力回复系数{P_0}%";
		if (array.Length != 0)
		{
			text2 = text2 + "\n" + string.Join("\n", array);
		}
		object obj = ((P_0 < 100) ? "healing_rate_down" : "healing_rate_up");
		string tip = text2;
		byte? b = P_0;
		byte? b2 = b;
		string count = b2 + "%";
		string text3 = text;
		b = P_0;
		string key = (string)obj;
		b2 = b;
		return new TalentDisplayMark(key, tip, count, HoverOnly: false, text3 + b2 + "%");
	}

	internal static TalentDisplayMark XrPHqLJv9AE(TalentDisplayMark P_0)
	{
		string healingPreviewCount = P_0.HealingPreviewCount;
		if (healingPreviewCount != null)
		{
			string healingPreviewName = P_0.HealingPreviewName;
			if (healingPreviewName != null)
			{
				TalentDisplayMark talentDisplayMark = P_0.Clone();
				talentDisplayMark.Count = healingPreviewCount;
				talentDisplayMark.Tip = healingPreviewName + "：减疗预告" + healingPreviewCount + "回合\n" + P_0.Tip;
				string summary = P_0.Summary;
				talentDisplayMark.Summary = (((summary != null) ? summary.Split('·')[0] : null) ?? healingPreviewName) + "·" + healingPreviewCount + "回合";
				P_0 = talentDisplayMark;
			}
		}
		if (P_0.FlatHealingReduction || P_0.Key == "pandora_healing_flat_settled")
		{
			TalentDisplayMark talentDisplayMark2 = P_0.Clone();
			talentDisplayMark2.Key = "healing_down";
			return talentDisplayMark2;
		}
		if (P_0.Key == "healing_down")
		{
			string text = BattleMarkTextNormalizer.eqZHI9t2mUv(P_0.Tip);
			Match match = Regex.Match(text, "(?:降低|减少|削减)\\s*(\\d+)%");
			int result;
			object obj = (((P_0.Count != null && BattleMarkTextNormalizer.XIpHINxBr0R(P_0.Count) == null) || !match.Success || !int.TryParse(match.Groups[1].Value, out result)) ? null : (Math.Max(0, 100 - result) + "%"));
			string text2 = (string)obj;
			TalentDisplayMark talentDisplayMark3 = P_0.Clone();
			talentDisplayMark3.Key = "healing_rate_down";
			talentDisplayMark3.Tip = ((text2 == null) ? "减疗" : ("减疗 · 精力回复系数" + text2 + "（技能推断）\n" + text));
			talentDisplayMark3.Count = text2;
			talentDisplayMark3.Summary = ((text2 == null) ? "减疗" : ("减疗" + text2));
			return talentDisplayMark3;
		}
		return P_0;
	}

	static HealingRateDisplay()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
