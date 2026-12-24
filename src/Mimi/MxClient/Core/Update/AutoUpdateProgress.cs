using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Update;

public sealed class AutoUpdateProgress : IEquatable<AutoUpdateProgress>
{

	[CompilerGenerated]
	private Type gBeyZniFLfp
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Update.AutoUpdateProgress).TypeHandle);
		}
	}

	public long Done { get; init; }

	public long Total { get; init; }

	public double BytesPerSecond { get; init; }

	public double Ratio
	{
		get
		{
			if (Total <= 0)
			{
				return 0.0;
			}
			return Math.Clamp((double)Done / (double)Total, 0.0, 1.0);
		}
	}

	public AutoUpdateProgress(long Done, long Total, double BytesPerSecond)
	{
		this.Done = Done;
		this.Total = Total;
		this.BytesPerSecond = BytesPerSecond;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AutoUpdateProgress");
		stringBuilder.Append(" { ");
		if (zYWyZFHFJKR(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool zYWyZFHFJKR(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Done = ");
		P_0.Append(Done.ToString());
		P_0.Append(", Total = ");
		P_0.Append(Total.ToString());
		P_0.Append(", BytesPerSecond = ");
		P_0.Append(BytesPerSecond.ToString());
		P_0.Append(", Ratio = ");
		P_0.Append(Ratio.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AutoUpdateProgress? left, AutoUpdateProgress? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AutoUpdateProgress? left, AutoUpdateProgress? right)
	{
		if ((object)left == right)
		{
			return true;
		}
		return left?.Equals(right) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(gBeyZniFLfp) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Done)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Total)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.BytesPerSecond);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AutoUpdateProgress);
	}

	[CompilerGenerated]
	public bool Equals(AutoUpdateProgress? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && gBeyZniFLfp == other.gBeyZniFLfp && EqualityComparer<long>.Default.Equals(this.Done, other.Done))
			{
				if (EqualityComparer<long>.Default.Equals(this.Total, other.Total))
				{
					return EqualityComparer<double>.Default.Equals(this.BytesPerSecond, other.BytesPerSecond);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AutoUpdateProgress(AutoUpdateProgress original)
	{
		this.Done = original.Done;
		this.Total = original.Total;
		this.BytesPerSecond = original.BytesPerSecond;
	}

	[CompilerGenerated]
	public void Deconstruct(out long Done, out long Total, out double BytesPerSecond)
	{
		Done = this.Done;
		Total = this.Total;
		BytesPerSecond = this.BytesPerSecond;
	}

	static AutoUpdateProgress()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
