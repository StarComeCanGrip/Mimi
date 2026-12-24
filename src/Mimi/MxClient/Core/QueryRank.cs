using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;

namespace MxClient.Core;

internal record struct QueryRank
{
	public uint Uin { get; init; }

	public int RankLevel { get; init; }

	public QueryStar? MaxStar { get; set; }

	public int WinNums { get; init; }

	public int WinTimes { get; init; }

	public int FightTimes { get; init; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Source { get; init; }

	public QueryRank(uint Uin, int RankLevel, QueryStar? MaxStar, int WinNums, int WinTimes, int FightTimes, string? Source = null)
	{
		this.Uin = Uin;
		this.RankLevel = RankLevel;
		this.MaxStar = MaxStar;
		this.WinNums = WinNums;
		this.WinTimes = WinTimes;
		this.FightTimes = FightTimes;
		this.Source = Source;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Uin, out int RankLevel, out QueryStar? MaxStar, out int WinNums, out int WinTimes, out int FightTimes, out string? Source)
	{
		Uin = this.Uin;
		RankLevel = this.RankLevel;
		MaxStar = this.MaxStar;
		WinNums = this.WinNums;
		WinTimes = this.WinTimes;
		FightTimes = this.FightTimes;
		Source = this.Source;
	}

	static QueryRank()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
