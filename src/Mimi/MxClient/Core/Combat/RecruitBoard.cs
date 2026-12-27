using System;
using System.Collections.Generic;
using System.Linq;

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

	public readonly List<int> BanA = new();
	public readonly List<int> BanB = new();
	public readonly List<int> PickA = new();
	public readonly List<int> PickB = new();
	public static bool[] SnakeA => BanOrderA;
	public int Step { get; private set; }
	public bool MagicMode { get; init; }
	public bool Done => Step >= 2 * PhaseSteps;
	public bool IsBanPhase => Step < PhaseSteps;
	private bool[] CurrentOrder => IsBanPhase ? BanOrderA : PickOrderA;
	public bool TurnIsA => !Done && CurrentOrder[Step % PhaseSteps];

	public (int Index, int Count) TurnRun
	{
		get
		{
			if (Done) return (0, 0);
			var order = CurrentOrder;
			int position = Step % PhaseSteps;
			int first = position;
			int last = position;
			while (first > 0 && order[first - 1] == order[position]) first--;
			while (last + 1 < order.Length && order[last + 1] == order[position]) last++;
			return (position - first + 1, last - first + 1);
		}
	}

	public static int Magic(int id) => MagicTable.TryGetValue(id, out int cost) ? cost : 1;
	public bool Used(int id) => BanA.Contains(id) || BanB.Contains(id) || PickA.Contains(id) || PickB.Contains(id);
	public static bool InPool(int id) => id is >= MinId and <= MaxId;
	public int TeamMagic(bool sideA) => (sideA ? PickA : PickB).Sum(Magic);

	public string? Check(bool sideA, int id)
	{
		if (Done) return "BP 已经结束";
		if (!InPool(id)) return $"编号 {id} 不在候选范围（{MinId}~{MaxId}）";
		if (Used(id)) return "已经被禁 / 选过了";
		if (IsBanPhase) return null;
		var team = sideA ? PickA : PickB;
		foreach (var group in ExclusiveGroups)
		{
			if (!group.Contains(id)) continue;
			int conflict = team.FirstOrDefault(member => group.Contains(member));
			if (conflict != 0) return "不可同时参赛：本队已有同组宠物 #" + conflict;
		}
		if (!MagicMode) return null;
		int reserved = PerSide - team.Count - 1;
		int used = TeamMagic(sideA);
		int cost = Magic(id);
		return used + cost + reserved > MagicCap
			? $"超出魔力上限：本队 {used} + 这只 {cost}，还要留 {reserved} 只的位置（上限 {MagicCap}）" : null;
	}

	public string? Apply(bool sideA, RecruitMsg kind, int id)
	{
		if (Done) return "BP 已经结束";
		if (sideA != TurnIsA) return "还没轮到这一方";
		if (kind != (IsBanPhase ? RecruitMsg.Ban : RecruitMsg.Pick))
			return IsBanPhase ? "现在是禁用阶段" : "现在是选择阶段";
		if (Check(sideA, id) is { } error) return error;
		var choices = IsBanPhase ? (sideA ? BanA : BanB) : (sideA ? PickA : PickB);
		choices.Add(id);
		Step++;
		return null;
	}

	public string StepText(bool meIsA, bool solo)
	{
		if (Done) return "BP 完成";
		var (index, count) = TurnRun;
		string side = TurnIsA ? "红方" : "蓝方";
		if (!solo) side += TurnIsA == meIsA ? "（你）" : "（对方）";
		return $"Step {Step % PhaseSteps + 1}/{PhaseSteps} · {side} · {(IsBanPhase ? "禁用" : "选择")}第 {index}/{count} 只";
	}

	static RecruitBoard()
	{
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
