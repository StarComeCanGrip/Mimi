using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet;

public sealed class SpiritTrainResult : IEquatable<SpiritTrainResult>
{

	[CompilerGenerated]
	private Type wusyf4HCPK2
	{
		[CompilerGenerated]
		get
		{
			return typeof(SpiritTrainResult);
		}
	}

	public bool Ok { get; init; }

	public string Message { get; init; }

	public string Raw { get; init; }

	public int? RelationType { get; set; }

	public SpiritTrainResult(bool Ok, string Message, string Raw = "")
	{
		this.Ok = Ok;
		this.Message = Message;
		this.Raw = Raw;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpiritTrainResult");
		stringBuilder.Append(" { ");
		if (bnAyfdh8xpF(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool bnAyfdh8xpF(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Ok = ");
		P_0.Append(Ok.ToString());
		P_0.Append(", Message = ");
		P_0.Append((object?)Message);
		P_0.Append(", Raw = ");
		P_0.Append((object?)Raw);
		P_0.Append(", RelationType = ");
		P_0.Append(RelationType.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SpiritTrainResult? left, SpiritTrainResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SpiritTrainResult? left, SpiritTrainResult? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(wusyf4HCPK2) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Ok)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Message)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Raw)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(this.RelationType);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SpiritTrainResult);
	}

	[CompilerGenerated]
	public bool Equals(SpiritTrainResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && wusyf4HCPK2 == other.wusyf4HCPK2 && EqualityComparer<bool>.Default.Equals(this.Ok, other.Ok) && EqualityComparer<string>.Default.Equals(this.Message, other.Message) && EqualityComparer<string>.Default.Equals(this.Raw, other.Raw))
			{
				return EqualityComparer<int?>.Default.Equals(this.RelationType, other.RelationType);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SpiritTrainResult(SpiritTrainResult original)
	{
		this.Ok = original.Ok;
		this.Message = original.Message;
		this.Raw = original.Raw;
		this.RelationType = original.RelationType;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Ok, out string Message, out string Raw)
	{
		Ok = this.Ok;
		Message = this.Message;
		Raw = this.Raw;
	}

	static SpiritTrainResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public SpiritTrainResult Clone()
	{
		return new SpiritTrainResult(this);
	}
}
