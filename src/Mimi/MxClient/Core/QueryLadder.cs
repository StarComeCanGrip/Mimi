using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;


namespace MxClient.Core;

internal readonly record struct QueryLadder
{
	public uint Uin { get; init; }

	public int Rank { get; init; }

	public int WinPoint { get; init; }

	public int WinNums { get; init; }

	[JsonIgnore]
	public string Nickname { get; init; }

	public int? RankLevel { get; init; }

	public QueryLadder(uint Uin, int Rank, int WinPoint, int WinNums, string Nickname = "", int? RankLevel = null)
	{
		this.Uin = Uin;
		this.Rank = Rank;
		this.WinPoint = WinPoint;
		this.WinNums = WinNums;
		this.Nickname = Nickname;
		this.RankLevel = RankLevel;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("QueryLadder");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Uin = ");
		builder.Append(Uin.ToString());
		builder.Append(", Rank = ");
		builder.Append(Rank.ToString());
		builder.Append(", WinPoint = ");
		builder.Append(WinPoint.ToString());
		builder.Append(", WinNums = ");
		builder.Append(WinNums.ToString());
		builder.Append(", Nickname = ");
		builder.Append((object?)Nickname);
		builder.Append(", RankLevel = ");
		builder.Append(RankLevel.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Uin, out int Rank, out int WinPoint, out int WinNums, out string Nickname, out int? RankLevel)
	{
		Uin = this.Uin;
		Rank = this.Rank;
		WinPoint = this.WinPoint;
		WinNums = this.WinNums;
		Nickname = this.Nickname;
		RankLevel = this.RankLevel;
	}

	static QueryLadder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
