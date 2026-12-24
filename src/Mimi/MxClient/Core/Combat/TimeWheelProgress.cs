using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class TimeWheelProgress : IEquatable<TimeWheelProgress>
{

	[CompilerGenerated]
	private Type S2tH4CqN1jl
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.TimeWheelProgress).TypeHandle);
		}
	}

	public long Min { get; init; }

	public long? Max { get; init; }

	public int MaxHp { get; init; }

	public int Half => MaxHp / 2 + 1;

	public int SixtyFive => (int)((long)MaxHp * 65L / 100) + 1;

	public int Limit => Math.Max(667, SixtyFive);

	public string? Display
	{
		get
		{
			if (Max != Min)
			{
				return null;
			}
			return Min.ToString(CultureInfo.InvariantCulture);
		}
	}

	public int[] Nodes => (from n in new int[4] { Half, SixtyFive, 600, 667 }.Distinct()
		orderby n
		select n).ToArray();

	public string BonusText => string.Join(" · ", new string[2]
	{
		UfaH4mbkphS("迷境", 0.15m, 100),
		(Min >= SixtyFive) ? UfaH4mbkphS("裁光", 0.1m, 60) : ""
	}.Where((string text) => text.Length > 0));

	public string Tip
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 2);
			defaultInterpolatedStringHandler.AppendFormatted(Half);
			defaultInterpolatedStringHandler.AppendLiteral("（严格大于50%最大精力）：裁光视对手魔防为−1；迷境后续威力伤害＜120时可提升魔攻。");
			defaultInterpolatedStringHandler.AppendLiteral("\n");
			defaultInterpolatedStringHandler.AppendFormatted(SixtyFive);
			defaultInterpolatedStringHandler.AppendLiteral("（严格大于65%最大精力）：裁光必中并开始获得10%时轮的增威。");
			return defaultInterpolatedStringHandler.ToStringAndClear() + "\n600：裁光增威达到60点上限。\n667：迷境增威达到100点上限。自身换下清零。";
		}
	}

	public TimeWheelProgress(long Min, long? Max, int MaxHp)
	{
		this.Min = Min;
		this.Max = Max;
		this.MaxHp = MaxHp;
	}

	private string UfaH4mbkphS(string P_0, decimal P_1, int P_2)
	{
		int num = (int)Math.Min(P_2, (decimal)Min * P_1);
		long? max = Max;
		int num2;
		if (!max.HasValue)
		{
			num2 = P_2;
		}
		else
		{
			long valueOrDefault = max.GetValueOrDefault();
			num2 = (int)Math.Min(P_2, (decimal)valueOrDefault * P_1);
		}
		int num3 = num2;
		if (num != num3)
		{
			return "";
		}
		return $"{P_0}＋{num}威力";
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TimeWheelProgress");
		stringBuilder.Append(" { ");
		if (PpNH4tTqvq0(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PpNH4tTqvq0(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Min = ");
		P_0.Append(Min.ToString());
		P_0.Append(", Max = ");
		P_0.Append(Max.ToString());
		P_0.Append(", MaxHp = ");
		P_0.Append(MaxHp.ToString());
		P_0.Append(", Half = ");
		P_0.Append(Half.ToString());
		P_0.Append(", SixtyFive = ");
		P_0.Append(SixtyFive.ToString());
		P_0.Append(", Limit = ");
		P_0.Append(Limit.ToString());
		P_0.Append(", Display = ");
		P_0.Append((object?)Display);
		P_0.Append(", Nodes = ");
		P_0.Append(Nodes);
		P_0.Append(", BonusText = ");
		P_0.Append((object?)BonusText);
		P_0.Append(", Tip = ");
		P_0.Append((object?)Tip);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TimeWheelProgress? left, TimeWheelProgress? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TimeWheelProgress? left, TimeWheelProgress? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(S2tH4CqN1jl) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Min)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(this.Max)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.MaxHp);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TimeWheelProgress);
	}

	[CompilerGenerated]
	public bool Equals(TimeWheelProgress? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && S2tH4CqN1jl == other.S2tH4CqN1jl)
			{
				if (EqualityComparer<long>.Default.Equals(this.Min, other.Min) && EqualityComparer<long?>.Default.Equals(this.Max, other.Max))
				{
					return EqualityComparer<int>.Default.Equals(this.MaxHp, other.MaxHp);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private TimeWheelProgress(TimeWheelProgress original)
	{
		this.Min = original.Min;
		this.Max = original.Max;
		this.MaxHp = original.MaxHp;
	}

	[CompilerGenerated]
	public void Deconstruct(out long Min, out long? Max, out int MaxHp)
	{
		Min = this.Min;
		Max = this.Max;
		MaxHp = this.MaxHp;
	}

	static TimeWheelProgress()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
