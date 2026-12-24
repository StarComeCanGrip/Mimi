using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class CombatAction : IEquatable<CombatAction>
{

	[CompilerGenerated]
	private Type HkJgDr4gkQW
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.CombatAction).TypeHandle);
		}
	}

	public byte SkillType { get; init; }

	public byte SpiritIndex { get; init; }

	public uint SkillId { get; init; }

	public string Reason { get; init; }

	public CombatAction(byte SkillType, byte SpiritIndex, uint SkillId, string Reason)
	{
		this.SkillType = SkillType;
		this.SpiritIndex = SpiritIndex;
		this.SkillId = SkillId;
		this.Reason = Reason;
	}

	public byte[] Encode()
	{
		return CombatCodec.EncodeReqFight(SkillType, SpiritIndex, SkillId);
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 4);
		defaultInterpolatedStringHandler.AppendLiteral("type=");
		defaultInterpolatedStringHandler.AppendFormatted(SkillType);
		defaultInterpolatedStringHandler.AppendLiteral(" index=");
		defaultInterpolatedStringHandler.AppendFormatted(SpiritIndex);
		defaultInterpolatedStringHandler.AppendLiteral(" id=");
		defaultInterpolatedStringHandler.AppendFormatted(SkillId);
		defaultInterpolatedStringHandler.AppendLiteral(" (");
		defaultInterpolatedStringHandler.AppendFormatted(Reason);
		defaultInterpolatedStringHandler.AppendLiteral(")");
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[CompilerGenerated]
	private bool Wx3gDxhZ9Ux(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("SkillType = ");
		P_0.Append(SkillType.ToString());
		P_0.Append(", SpiritIndex = ");
		P_0.Append(SpiritIndex.ToString());
		P_0.Append(", SkillId = ");
		P_0.Append(SkillId.ToString());
		P_0.Append(", Reason = ");
		P_0.Append((object?)Reason);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CombatAction? left, CombatAction? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CombatAction? left, CombatAction? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(HkJgDr4gkQW) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.SkillType)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.SpiritIndex)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.SkillId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Reason);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CombatAction);
	}

	[CompilerGenerated]
	public bool Equals(CombatAction? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && HkJgDr4gkQW == other.HkJgDr4gkQW && EqualityComparer<byte>.Default.Equals(this.SkillType, other.SkillType) && EqualityComparer<byte>.Default.Equals(this.SpiritIndex, other.SpiritIndex) && EqualityComparer<uint>.Default.Equals(this.SkillId, other.SkillId))
			{
				return EqualityComparer<string>.Default.Equals(this.Reason, other.Reason);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CombatAction(CombatAction original)
	{
		this.SkillType = original.SkillType;
		this.SpiritIndex = original.SpiritIndex;
		this.SkillId = original.SkillId;
		this.Reason = original.Reason;
	}

	[CompilerGenerated]
	public void Deconstruct(out byte SkillType, out byte SpiritIndex, out uint SkillId, out string Reason)
	{
		SkillType = this.SkillType;
		SpiritIndex = this.SpiritIndex;
		SkillId = this.SkillId;
		Reason = this.Reason;
	}

	static CombatAction()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
