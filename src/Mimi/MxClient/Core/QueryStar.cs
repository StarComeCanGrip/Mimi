using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core;

internal readonly record struct QueryStar
{
	public int Rank { get; init; }

	public int SmallRank { get; init; }

	public int Star { get; init; }

	public QueryStar(int Rank, int SmallRank, int Star)
	{
		this.Rank = Rank;
		this.SmallRank = SmallRank;
		this.Star = Star;
	}

	public bool IsValid()
	{
		int rank = Rank;
		if (rank >= 0 && rank <= 5)
		{
			rank = SmallRank;
			if (rank >= 0 && rank <= 4)
			{
				rank = Star;
				if (rank >= 0)
				{
					return rank <= 10000000;
				}
				return false;
			}
		}
		return false;
	}

	public string Label()
	{
		if (Rank == 5)
		{
			return $"圣魔导师{Star}星";
		}
		string[] array = new string[5] { "学徒魔法师", "初级魔法师", "中级魔法师", "高级魔法师", "魔导士" };
		int rank = Rank;
		if (rank >= 0 && rank <= 4)
		{
			return $"{array[Rank]}{SmallRank + 1}段{Star}星";
		}
		return "未知段位";
	}

	[CompilerGenerated]
	public void Deconstruct(out int Rank, out int SmallRank, out int Star)
	{
		Rank = this.Rank;
		SmallRank = this.SmallRank;
		Star = this.Star;
	}

	static QueryStar()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
