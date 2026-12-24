using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core;

public readonly record struct RoutineSpec(
    string Name,
    uint Rival,
    ushort Skill,
    int Rounds,
    string Note)
{

	public static RoutineSpec? Parse(string? raw)
	{
		object obj = raw;
		if (obj == null)
		{
			obj = "";
		}
		string text = ((string)obj).Trim().ToLowerInvariant();
		if (!(text == "fangkong"))
		{
			switch (text)
			{
			case "战前微操":
				goto case "weicao";
			case "yajingli":
			case "压精力":
				return new RoutineSpec("yajingli", 800501u, 2433, 3, "压精力：壁立长云 0x981 → 逃跑（FUN_1400a6260 分支）");
			case "weicao":
				return new RoutineSpec("weicao", 803648u, 2686, 1, "战前微操：金灯烛夜 0xA7E ×1（第三抓实证）");
			default:
				return null;
			case "压防控":
				break;
			}
		}
		return new RoutineSpec("fangkong", 803648u, 2682, 3, "压防控：乾明四至 0xA7A ×3 → 逃跑（FUN_1400a7850）");
	}

	static RoutineSpec()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

