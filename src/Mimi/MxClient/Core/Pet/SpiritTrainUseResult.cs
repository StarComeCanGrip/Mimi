using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Pet;

public sealed class SpiritTrainUseResult : IEquatable<SpiritTrainUseResult>
{

	[CompilerGenerated]
	private Type QMEyfIy7pTh
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Pet.SpiritTrainUseResult).TypeHandle);
		}
	}

	public bool Ok { get; init; }

	public string Message { get; init; }

	public int Score { get; init; }

	public int Intimacy { get; init; }

	public IReadOnlyList<int> Attrs { get; init; }

	public int Num { get; init; }

	public string Raw { get; init; }

	public SpiritTrainUseResult(bool Ok, string Message, int Score, int Intimacy, IReadOnlyList<int> Attrs, int Num, string Raw)
	{
		this.Ok = Ok;
		this.Message = Message;
		this.Score = Score;
		this.Intimacy = Intimacy;
		this.Attrs = Attrs;
		this.Num = Num;
		this.Raw = Raw;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpiritTrainUseResult");
		stringBuilder.Append(" { ");
		if (b4GyfVHnS2W(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool b4GyfVHnS2W(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Ok = ");
		P_0.Append(Ok.ToString());
		P_0.Append(", Message = ");
		P_0.Append((object?)Message);
		P_0.Append(", Score = ");
		P_0.Append(Score.ToString());
		P_0.Append(", Intimacy = ");
		P_0.Append(Intimacy.ToString());
		P_0.Append(", Attrs = ");
		P_0.Append(Attrs);
		P_0.Append(", Num = ");
		P_0.Append(Num.ToString());
		P_0.Append(", Raw = ");
		P_0.Append((object?)Raw);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SpiritTrainUseResult? left, SpiritTrainUseResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SpiritTrainUseResult? left, SpiritTrainUseResult? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(QMEyfIy7pTh) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Ok)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Message)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Score)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Intimacy)) * -1521134295 + EqualityComparer<IReadOnlyList<int>>.Default.GetHashCode(this.Attrs)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Num)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Raw);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SpiritTrainUseResult);
	}

	[CompilerGenerated]
	public bool Equals(SpiritTrainUseResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && QMEyfIy7pTh == other.QMEyfIy7pTh)
			{
				if (EqualityComparer<bool>.Default.Equals(this.Ok, other.Ok) && EqualityComparer<string>.Default.Equals(this.Message, other.Message) && EqualityComparer<int>.Default.Equals(this.Score, other.Score) && EqualityComparer<int>.Default.Equals(this.Intimacy, other.Intimacy) && EqualityComparer<IReadOnlyList<int>>.Default.Equals(this.Attrs, other.Attrs) && EqualityComparer<int>.Default.Equals(this.Num, other.Num))
				{
					return EqualityComparer<string>.Default.Equals(this.Raw, other.Raw);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SpiritTrainUseResult(SpiritTrainUseResult original)
	{
		this.Ok = original.Ok;
		this.Message = original.Message;
		this.Score = original.Score;
		this.Intimacy = original.Intimacy;
		this.Attrs = original.Attrs;
		this.Num = original.Num;
		this.Raw = original.Raw;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Ok, out string Message, out int Score, out int Intimacy, out IReadOnlyList<int> Attrs, out int Num, out string Raw)
	{
		Ok = this.Ok;
		Message = this.Message;
		Score = this.Score;
		Intimacy = this.Intimacy;
		Attrs = this.Attrs;
		Num = this.Num;
		Raw = this.Raw;
	}

	static SpiritTrainUseResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
