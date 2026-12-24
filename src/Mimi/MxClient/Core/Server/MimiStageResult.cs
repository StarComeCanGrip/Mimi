using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server;

public sealed class MimiStageResult : IEquatable<MimiStageResult>
{

	[CompilerGenerated]
	private Type LMrykUX0QjW
	{
		[CompilerGenerated]
		get
		{
			return typeof(MimiStageResult);
		}
	}

	public bool Ok { get; init; }

	public string Message { get; init; }

	public string Root { get; init; }

	public int Files { get; init; }

	public long Bytes { get; init; }

	public MimiStageResult(bool Ok, string Message, string Root, int Files, long Bytes)
	{
		this.Ok = Ok;
		this.Message = Message;
		this.Root = Root;
		this.Files = Files;
		this.Bytes = Bytes;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TianjiStageResult");
		stringBuilder.Append(" { ");
		if (ffAykj2vUG2(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool ffAykj2vUG2(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Ok = ");
		P_0.Append(Ok.ToString());
		P_0.Append(", Message = ");
		P_0.Append((object?)Message);
		P_0.Append(", Root = ");
		P_0.Append((object?)Root);
		P_0.Append(", Files = ");
		P_0.Append(Files.ToString());
		P_0.Append(", Bytes = ");
		P_0.Append(Bytes.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MimiStageResult? left, MimiStageResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MimiStageResult? left, MimiStageResult? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(LMrykUX0QjW) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Ok)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Message)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Root)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Files)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Bytes);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MimiStageResult);
	}

	[CompilerGenerated]
	public bool Equals(MimiStageResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && LMrykUX0QjW == other.LMrykUX0QjW && EqualityComparer<bool>.Default.Equals(this.Ok, other.Ok) && EqualityComparer<string>.Default.Equals(this.Message, other.Message) && EqualityComparer<string>.Default.Equals(this.Root, other.Root) && EqualityComparer<int>.Default.Equals(this.Files, other.Files))
			{
				return EqualityComparer<long>.Default.Equals(this.Bytes, other.Bytes);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MimiStageResult(MimiStageResult original)
	{
		this.Ok = original.Ok;
		this.Message = original.Message;
		this.Root = original.Root;
		this.Files = original.Files;
		this.Bytes = original.Bytes;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Ok, out string Message, out string Root, out int Files, out long Bytes)
	{
		Ok = this.Ok;
		Message = this.Message;
		Root = this.Root;
		Files = this.Files;
		Bytes = this.Bytes;
	}

	static MimiStageResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
