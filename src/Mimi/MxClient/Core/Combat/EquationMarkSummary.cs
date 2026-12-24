using System;
using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class EquationMarkSummary
{
	public const uint EnergySkill = 3148u;

	public static string Build(SpiritState spirit, int energyBasePower = 120)
	{
		if (spirit.BloodKey != "equation" && !RuleBook.IsEquation(spirit))
		{
			return "";
		}
		object obj = ((!(spirit.BloodKey == "equation") || spirit.BloodCount < 0) ? "待确认" : spirit.BloodCount.ToString());
		string text = (string)obj;
		int[] P_;
		bool flag = gV1gN2HyIiq(spirit.BloodTip, out P_);
		if (!((IEnumerable<ushort>)spirit.SkillIds).Contains((ushort)3148))
		{
			return "火力" + text + "·属性" + (flag ? P_.Length.ToString() : "待确认");
		}
		string value = ((!flag) ? "待确认" : ((P_.Length == 0) ? "无" : string.Join("、", P_.Select(AttrChart.Name))));
		string value2 = ((flag && (energyBasePower > 0 || P_.Length == 0)) ? $"{Math.Min(P_.Length * 25, Math.Max(0, 300 - energyBasePower))}点" : "待确认");
		return $"火力{text}·能源增威{value2}·属性[{value}]·修正{JEWgN9MbBL1(spirit.EquationNote)}";
	}

	internal static bool gV1gN2HyIiq(string P_0, out int[] P_1)
	{
		P_1 = Array.Empty<int>();
		string text = (from x in P_0.Split('\n')
			select x.Trim()).FirstOrDefault((string x) => x.StartsWith("能源倾泻已获取：", StringComparison.Ordinal));
		if (text == null)
		{
			return false;
		}
		string text2 = text;
		int length = "能源倾泻已获取：".Length;
		string text3 = text2.Substring(length, text2.Length - length).Trim();
		if (text3 == "无（只有机械系）" || text3 == "无")
		{
			return true;
		}
		if (text3.Length == 0)
		{
			return false;
		}
		List<int> list = new List<int>();
		string[] array = text3.Split('、');
		string[] array2 = array;
		foreach (string text4 in array2)
		{
			int num2 = Array.IndexOf(AttrChart.Names, text4.Trim());
			if ((num2 < 0 || num2 >= 18) ? true : false)
			{
				return false;
			}
			if (!list.Contains(num2 + 1))
			{
				list.Add(num2 + 1);
			}
		}
		P_1 = list.ToArray();
		return true;
	}

	private static string JEWgN9MbBL1(string P_0)
	{
		int num = P_0.LastIndexOf('：');
		if (num < 0)
		{
			return "待确认";
		}
		int num2 = num + 1;
		return P_0.Substring(num2, P_0.Length - num2).Trim() switch
		{
			"双重克制(+2)" => "克制(+2)", 
			"克制(+1)" => "克制(+1)", 
			"不克制不抵抗(0)" => "(0)", 
			"抵抗(-1)" => "抵抗(-1)", 
			"强力抵抗(-2)" => "抵抗(-2)", 
			_ => "待确认", 
		};
	}

	static EquationMarkSummary()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
