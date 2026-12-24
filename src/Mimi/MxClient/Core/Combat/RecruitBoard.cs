using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class RecruitBoard
{
	public const int PerSide = 6;

	public const int MinId = 2000;

	public const int MaxId = 4000;

	public const int StepSeconds = 60;

	public static readonly int[] Common;

	public static readonly bool[] BanOrderA;

	public static readonly bool[] PickOrderA;

	public const int PhaseSteps = 12;

	public const int MagicCap = 16;

	public static readonly IReadOnlyDictionary<int, int> MagicTable;

	public static readonly int[][] ExclusiveGroups;

	public readonly List<int> BanA;

	public readonly List<int> BanB;

	public readonly List<int> PickA;

	public readonly List<int> PickB;

	public static bool[] SnakeA => BanOrderA;

	public int Step { get; private set; }

	public bool MagicMode { get; init; }

	public bool Done => Step >= 24;

	public bool IsBanPhase => Step < 12;

	public bool TurnIsA
	{
		get
		{
			if (!Done)
			{
				if (!IsBanPhase)
				{
					return PickOrderA[Step - 12];
				}
				return BanOrderA[Step];
			}
			return false;
		}
	}

	public (int Index, int Count) TurnRun
	{
		get
		{
			if (Done)
			{
				return (Index: 0, Count: 0);
			}
			bool[] array = (IsBanPhase ? BanOrderA : PickOrderA);
			int num = Step % 12;
			int num2 = num;
			int i = num;
			while (num2 > 0 && array[num2 - 1] == array[num])
			{
				num2--;
			}
			for (; i < 11 && array[i + 1] == array[num]; i++)
			{
			}
			return (Index: num - num2 + 1, Count: i - num2 + 1);
		}
	}

	public static int Magic(int id)
	{
		if (!MagicTable.TryGetValue(id, out var value))
		{
			return 1;
		}
		return value;
	}

	public bool Used(int id)
	{
		if (!BanA.Contains(id) && !BanB.Contains(id) && !PickA.Contains(id))
		{
			return PickB.Contains(id);
		}
		return true;
	}

	public static bool InPool(int id)
	{
		if (id >= 2000)
		{
			return id <= 4000;
		}
		return false;
	}

	public int TeamMagic(bool sideA)
	{
		return ((IEnumerable<int>)(sideA ? PickA : PickB)).Sum((Func<int, int>)Magic);
	}

	public string? Check(bool sideA, int id)
	{
		if (Done)
		{
			return "BP 已经结束";
		}
		if (InPool(id))
		{
			if (!Used(id))
			{
				if (IsBanPhase)
				{
					return null;
				}
				List<int> list = (sideA ? PickA : PickB);
				int[][] exclusiveGroups = ExclusiveGroups;
				int num = 0;
				int num3;
				while (true)
				{
					if (num >= exclusiveGroups.Length)
					{
						if (MagicMode)
						{
							int num2 = 6 - list.Count - 1;
							if (TeamMagic(sideA) + Magic(id) + num2 > 16)
							{
								return $"超出魔力上限：本队 {TeamMagic(sideA)} + 这只 {Magic(id)}，还要留 {num2} 只的位置（上限 {16}）";
							}
						}
						return null;
					}
					int[] array = exclusiveGroups[num];
					if (array.Contains(id))
					{
						num3 = list.FirstOrDefault(((IEnumerable<int>)array).Contains<int>);
						if (num3 != 0)
						{
							break;
						}
					}
					num++;
				}
				return "不可同时参赛：本队已有同组宠物 #" + num3;
			}
			return "已经被禁 / 选过了";
		}
		return $"编号 {id} 不在候选范围（{2000}~{4000}）";
	}

	public string? Apply(bool sideA, RecruitMsg kind, int id)
	{
		if (Done)
		{
			return "BP 已经结束";
		}
		if (sideA != TurnIsA)
		{
			return "还没轮到这一方";
		}
		if (kind != (RecruitMsg)(IsBanPhase ? 3 : 4))
		{
			if (!IsBanPhase)
			{
				return "现在是选择阶段";
			}
			return "现在是禁用阶段";
		}
		string text = Check(sideA, id);
		if (text != null)
		{
			return text;
		}
		(IsBanPhase ? (sideA ? BanA : BanB) : (sideA ? PickA : PickB)).Add(id);
		Step++;
		return null;
	}

	public string StepText(bool meIsA, bool solo)
	{
		if (Done)
		{
			return "BP 完成";
		}
		(int Index, int Count) turnRun = TurnRun;
		int item = turnRun.Index;
		int item2 = turnRun.Count;
		object obj = ((!TurnIsA) ? "蓝方" : "红方");
		string text = (string)obj;
		string value = (solo ? text : (text + ((TurnIsA == meIsA) ? "（你）" : "（对方）")));
		return $"Step {Step % 12 + 1}/12 · {value} · {(IsBanPhase ? "禁用" : "选择")}第 {item}/{item2} 只";
	}

	public RecruitBoard()
	{
		BanA = new List<int>();
		BanB = new List<int>();
		PickA = new List<int>();
		PickB = new List<int>();
	}

	static RecruitBoard()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Common = new int[39]
		{
			3220, 3266, 2980, 3219, 3277, 3018, 2768, 2585, 3226, 2531,
			2810, 3262, 3297, 2315, 3308, 3316, 3172, 2665, 2629, 3317,
			3362, 2962, 3171, 2456, 3004, 3039, 2297, 2920, 3306, 2949,
			3092, 3294, 3159, 3174, 2631, 3361, 3309, 3285, 2449
		};
		BanOrderA = new bool[12]
		{
			true, false, false, true, true, false, false, true, true, false,
			false, true
		};
		PickOrderA = new bool[12]
		{
			false, true, true, false, false, true, true, false, false, true,
			true, false
		};
		MagicTable = new Dictionary<int, int>
		{
			[3092] = 5,
			[3172] = 5,
			[2928] = 4,
			[2962] = 4,
			[2810] = 4,
			[2585] = 4,
			[3019] = 4,
			[2920] = 4,
			[3152] = 4,
			[3262] = 4,
			[3362] = 4,
			[3124] = 3,
			[3081] = 3,
			[3039] = 3,
			[3018] = 3,
			[2949] = 3,
			[2930] = 3,
			[2030] = 3,
			[3159] = 3,
			[3138] = 3,
			[3117] = 3,
			[2889] = 3,
			[2456] = 3,
			[2371] = 3,
			[2862] = 3,
			[2696] = 3,
			[2368] = 3,
			[2379] = 3,
			[2606] = 3,
			[2376] = 3,
			[2377] = 3,
			[2378] = 3,
			[2302] = 3,
			[2466] = 3,
			[3095] = 3,
			[2824] = 3,
			[3201] = 3,
			[2396] = 3,
			[3164] = 3,
			[2689] = 3,
			[2315] = 3,
			[3219] = 3,
			[3226] = 3,
			[3220] = 3,
			[3244] = 3,
			[3266] = 3,
			[3285] = 3,
			[3316] = 3,
			[3308] = 3,
			[3309] = 3,
			[3338] = 3,
			[3361] = 3,
			[3380] = 3,
			[3407] = 3,
			[3409] = 3,
			[3422] = 3,
			[3423] = 3,
			[3144] = 2,
			[3116] = 2,
			[3103] = 2,
			[3031] = 2,
			[2908] = 2,
			[2825] = 2,
			[2661] = 2,
			[2559] = 2,
			[2549] = 2,
			[2449] = 2,
			[3139] = 2,
			[2980] = 2,
			[2806] = 2,
			[2768] = 2,
			[2419] = 2,
			[2427] = 2,
			[2297] = 2,
			[2717] = 2,
			[2060] = 2,
			[2344] = 2,
			[2991] = 2,
			[3036] = 2,
			[2402] = 2,
			[3174] = 2,
			[2528] = 2,
			[2811] = 2,
			[2956] = 2,
			[3225] = 2,
			[3260] = 2,
			[3277] = 2,
			[3297] = 2,
			[3298] = 2,
			[3330] = 2,
			[3332] = 2,
			[3355] = 2,
			[3374] = 2,
			[3392] = 2,
			[3432] = 2,
			[3402] = 2
		};
		ExclusiveGroups = new int[4][]
		{
			new int[5] { 2060, 2297, 2717, 2344, 2991 },
			new int[5] { 2376, 2377, 2378, 2379, 2606 },
			new int[6] { 2315, 2431, 2190, 2371, 2928, 3338 },
			new int[2] { 3422, 3423 }
		};
	}
}
