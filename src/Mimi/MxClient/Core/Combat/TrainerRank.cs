using Mimi.Deobfuscation;
using System;
using MxClient.Core.Server;

namespace MxClient.Core.Combat;

public static class TrainerRank
{
	private static readonly string[] TierNames = { "见习", "初级", "中级", "高级", "大师" };
	private const int DivisionsPerTier = 5;

	public static bool IsMaster(int? level) => level is >= 21 and <= 25;

	internal static string? ForBattle(BattleSnapshot snapshot, bool mine, QueryRank? observed, BattleRankAnswer? shared, Func<uint, int?> lookupCachedLevel)
	{
		switch (snapshot.State.CombatType)
		{
			case 17:
				int? level = observed?.RankLevel is >= 0 and <= 25 ? observed.Value.RankLevel : null;
				level ??= mine ? snapshot.MyLadderRank : snapshot.RivalLadderRank;
				if (level.HasValue)
					return level is >= 0 and <= 25 ? Text(level.Value) : null;

				uint player = mine ? snapshot.State.MyUin : snapshot.State.RivalUin;
				int? cached = lookupCachedLevel(player);
				level = shared?.RankLevel ?? cached;
				if (level is not (>= 0 and <= 25))
					return null;
				return Text(level.Value) + (cached == null && shared?.RankLevel != null ? "·共享" : "");
			case 21:
				string? label = observed?.MaxStar is QueryStar observedStar && observedStar.IsValid()
					? observedStar.Label() : mine ? snapshot.IrOgesp8Mox : snapshot.Fjxge1s6wb0;
				if (label == null && shared?.MaxStar is QueryStar sharedStar && sharedStar.IsValid())
					label = sharedStar.Label();
				return string.IsNullOrWhiteSpace(label) ? null : "系别最高 " + label;
			default:
				int trainerLevel = mine ? snapshot.MyTrainerLevel : snapshot.RivalTrainerLevel;
				return trainerLevel > 0 ? Text(trainerLevel) : null;
		}
	}

	public static string Text(int trainerLevel)
	{
		if (trainerLevel <= 0)
			return "未定级";
		if (trainerLevel > TierNames.Length * DivisionsPerTier)
			return "未知段位";

		int tierIndex = (trainerLevel - 1) / DivisionsPerTier;
		int division = (trainerLevel - 1) % DivisionsPerTier + 1;
		return $"{TierNames[tierIndex]}训练师{division}段";
	}

	static TrainerRank()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
