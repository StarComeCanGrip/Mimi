using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core;

internal readonly record struct LadderProfile
{
	public uint WinPoint { get; init; }

	public uint AllNums { get; init; }

	public uint LeftPlayTimes { get; init; }

	public int RankLevel { get; init; }

	public LadderProfile(uint WinPoint, uint AllNums, uint LeftPlayTimes, int RankLevel)
	{
		this.WinPoint = WinPoint;
		this.AllNums = AllNums;
		this.LeftPlayTimes = LeftPlayTimes;
		this.RankLevel = RankLevel;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LadderProfile");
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
		builder.Append("WinPoint = ");
		builder.Append(WinPoint.ToString());
		builder.Append(", AllNums = ");
		builder.Append(AllNums.ToString());
		builder.Append(", LeftPlayTimes = ");
		builder.Append(LeftPlayTimes.ToString());
		builder.Append(", RankLevel = ");
		builder.Append(RankLevel.ToString());
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint WinPoint, out uint AllNums, out uint LeftPlayTimes, out int RankLevel)
	{
		WinPoint = this.WinPoint;
		AllNums = this.AllNums;
		LeftPlayTimes = this.LeftPlayTimes;
		RankLevel = this.RankLevel;
	}

	static LadderProfile()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
