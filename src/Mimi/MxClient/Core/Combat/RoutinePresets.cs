using System;
using System.IO;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RoutinePresets
{
	public static readonly RoutinePreset[] All;

	private static SpiritState? kMKHMi4r0rR(CombatModel P_0)
	{
		return P_0.MyActive ?? P_0.MySpirits.OrderBy((SpiritState s) => s.Index).FirstOrDefault();
	}

	public static RoutinePreset? SelectPp(CombatModel m)
	{
		SpiritState spiritState = kMKHMi4r0rR(m);
		if (spiritState != null)
		{
			ushort[] array = spiritState.SkillIds;
			if (array == null)
			{
				array = Array.Empty<ushort>();
			}
			ushort[] array2 = array;
			RoutinePreset result = null;
			int num = 0;
			RoutinePreset[] all = All;
			foreach (RoutinePreset routinePreset in all)
			{
				if (!routinePreset.Pp || routinePreset.Species != spiritState.Id)
				{
					continue;
				}
				int num2 = 100;
				ushort[] skills = routinePreset.Skills;
				foreach (ushort value in skills)
				{
					if (Array.IndexOf(array2, value) >= 0)
					{
						num2 += 10;
						break;
					}
				}
				if (num2 > num)
				{
					result = routinePreset;
					num = num2;
				}
			}
			if (num < 110)
			{
				return null;
			}
			return result;
		}
		return null;
	}

	public static RoutinePreset SelectHp(CombatModel m)
	{
		return All.First((RoutinePreset p) => p.Name.Contains("1 宠"));
	}

	public static string PathOf(RoutinePreset p)
	{
		return Path.Combine(AppContext.BaseDirectory, "data", "wpe", p.File);
	}

	static RoutinePresets()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		All = new RoutinePreset[17]
		{
			new RoutinePreset("诺格佩勒 0PP", "诺格佩勒0PP(嗑药)V2.0.0.txt", Pp: true, 2962u, new ushort[1] { 2682 }),
			new RoutinePreset("诺格佩勒 1PP", "诺格佩勒1PP(嗑药)V2.0.0.txt", Pp: true, 2962u, new ushort[1] { 2684 }),
			new RoutinePreset("阿尔戈斯 压防控", "阿尔戈斯压防控(无损HP)V2.0.0.txt", Pp: true, 2544u, new ushort[1] { 2022 }),
			new RoutinePreset("阿尔戈斯 空格子", "阿尔戈斯空格子(无损HP)V2.0.0.txt", Pp: true, 2544u, new ushort[1] { 2023 }),
			new RoutinePreset("蒂洛洛 压PP", "蒂洛洛(嗑药)V2.0.0.txt", Pp: true, 3044u, new ushort[1] { 2920 }),
			new RoutinePreset("暗雪莉 无损HP", "暗雪莉·彼岸花(无损HP)V2.0.0.txt", Pp: true, 2896u, new ushort[1] { 2546 }),
			new RoutinePreset("革凡普王 无损HP", "革凡普王(无损HP)V2.0.0.txt", Pp: true, 2689u, new ushort[1] { 2231 }),
			new RoutinePreset("权天使 嗑药", "权天使&权天使·肆意(嗑药)V2.0.0.txt", Pp: true, 2384u, new ushort[2] { 1667, 2732 }),
			new RoutinePreset("星灵北辰 无损HP", "星灵北辰(无损HP)V2.0.0.txt", Pp: true, 2707u, new ushort[2] { 2269, 1324 }),
			new RoutinePreset("雪莉再生机 嗑药", "雪莉再生机(嗑药)V2.0.0.txt", Pp: true, 2930u, new ushort[1] { 2622 }),
			new RoutinePreset("黯灭之弓 嗑药", "黯灭之弓(嗑药)V2.0.0.txt", Pp: true, 2831u, new ushort[2] { 500, 1449 }),
			new RoutinePreset("伊瑟拉 保留银心", "伊瑟拉保留银心(嗑药)(AI)V2.0.0.txt", Pp: true, 2920u, new ushort[4] { 2599, 2598, 2225, 1735 }),
			new RoutinePreset("伊瑟拉 自然之力", "伊瑟拉压自然之力(嗑药)V2.0.0.txt", Pp: true, 2920u, new ushort[1] { 1735 }),
			new RoutinePreset("通用 1 宠压血", "通用1宠压血(嗑药)(AI)V2.0.0.txt", Pp: false, 0u, Array.Empty<ushort>()),
			new RoutinePreset("通用 2 宠压血", "通用2宠压血(嗑药)(AI)V2.0.0.txt", Pp: false, 0u, Array.Empty<ushort>()),
			new RoutinePreset("通用 1+2 宠压血", "通用1+2宠压血(嗑药)(AI)V2.0.0.txt", Pp: false, 0u, Array.Empty<ushort>()),
			new RoutinePreset("通用 全体压血", "通用全体压血V2.0.0.txt", Pp: false, 0u, Array.Empty<ushort>())
		};
	}
}
