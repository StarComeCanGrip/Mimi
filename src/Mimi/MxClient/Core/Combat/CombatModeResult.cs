using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class CombatModeResult : IEquatable<CombatModeResult>
{

	[CompilerGenerated]
	private Type YfQgqZ2LYDl
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.CombatModeResult).TypeHandle);
		}
	}

	public CombatModeDecision Decision { get; init; }

	public byte[]? Replacement { get; init; }

	[CompilerGenerated]
	private readonly IReadOnlyList<(uint, byte[])> kL7gqtswBm9;

	public IReadOnlyList<(uint CmdId, byte[] Body)> FollowUps
	{
		[CompilerGenerated]
		get
		{
			return kL7gqtswBm9;
		}
		[CompilerGenerated]
		init
		{
			kL7gqtswBm9 = value;
		}
	}

	public string? Notice { get; init; }

	public static readonly CombatModeResult Pass;

	public CombatModeResult(CombatModeDecision Decision, byte[]? Replacement, IReadOnlyList<(uint CmdId, byte[] Body)> FollowUps, string? Notice)
	{
		this.Decision = Decision;
		this.Replacement = Replacement;
		kL7gqtswBm9 = FollowUps;
		this.Notice = Notice;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CombatModeResult");
		stringBuilder.Append(" { ");
		if (dNygqBGwEum(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool dNygqBGwEum(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Decision = ");
		P_0.Append(Decision.ToString());
		P_0.Append(", Replacement = ");
		P_0.Append(Replacement);
		P_0.Append(", FollowUps = ");
		P_0.Append(FollowUps);
		P_0.Append(", Notice = ");
		P_0.Append((object?)Notice);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CombatModeResult? left, CombatModeResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CombatModeResult? left, CombatModeResult? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(YfQgqZ2LYDl) * -1521134295 + EqualityComparer<CombatModeDecision>.Default.GetHashCode(this.Decision)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Replacement)) * -1521134295 + EqualityComparer<IReadOnlyList<(uint, byte[])>>.Default.GetHashCode(kL7gqtswBm9)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Notice);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CombatModeResult);
	}

	[CompilerGenerated]
	public bool Equals(CombatModeResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && YfQgqZ2LYDl == other.YfQgqZ2LYDl && EqualityComparer<CombatModeDecision>.Default.Equals(this.Decision, other.Decision))
			{
				if (EqualityComparer<byte[]>.Default.Equals(this.Replacement, other.Replacement) && EqualityComparer<IReadOnlyList<(uint, byte[])>>.Default.Equals(kL7gqtswBm9, other.kL7gqtswBm9))
				{
					return EqualityComparer<string>.Default.Equals(this.Notice, other.Notice);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CombatModeResult(CombatModeResult original)
	{
		this.Decision = original.Decision;
		this.Replacement = original.Replacement;
		kL7gqtswBm9 = original.kL7gqtswBm9;
		this.Notice = original.Notice;
	}

	[CompilerGenerated]
	public void Deconstruct(out CombatModeDecision Decision, out byte[]? Replacement, out IReadOnlyList<(uint CmdId, byte[] Body)> FollowUps, out string? Notice)
	{
		Decision = this.Decision;
		Replacement = this.Replacement;
		FollowUps = this.FollowUps;
		Notice = this.Notice;
	}

	static CombatModeResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Pass = new CombatModeResult(CombatModeDecision.Pass, null, Array.Empty<(uint, byte[])>(), null);
	}
}
