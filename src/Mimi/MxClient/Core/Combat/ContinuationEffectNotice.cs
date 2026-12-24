using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class ContinuationEffectNotice : IEquatable<ContinuationEffectNotice>
{

	[CompilerGenerated]
	private Type s55gNTfqHy0
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.ContinuationEffectNotice).TypeHandle);
		}
	}

	public uint Round { get; init; }

	public int AfterOrder { get; set; }

	public uint OwnerUin { get; init; }

	public byte SourceIndex { get; init; }

	public uint SkillId { get; init; }

	public int Phase { get; init; }

	public bool Permanent { get; init; }

	public bool IsGuard { get; init; }

	public bool IsExpiry { get; init; }

	public bool OnDeath { get; init; }

	public BroadcastContinuationKind Kind { get; init; }

	[CompilerGenerated]
	private  bool SWvg2Fg8sVq;

	[CompilerGenerated]
	private  BuffAffect? b0Ug27UJRyG;

	[CompilerGenerated]
	private  AttackResInfo? IQcg2nIBAwu;

	[CompilerGenerated]
	private  object? dKdg2a4kBBj;

	internal (uint, byte)? iHwg260V8wQ { get; set; }

	[CompilerGenerated]
	private  bool RDqg2V9Xvux;

	[CompilerGenerated]
	private  bool LPTg2lKeWSN;

	public ContinuationEffectNotice(uint Round, int AfterOrder, uint OwnerUin, byte SourceIndex, uint SkillId, int Phase, bool Permanent = false, bool IsGuard = false, bool IsExpiry = false, bool OnDeath = false, BroadcastContinuationKind Kind = BroadcastContinuationKind.ImplicitSettlement)
	{
		this.Round = Round;
		this.AfterOrder = AfterOrder;
		this.OwnerUin = OwnerUin;
		this.SourceIndex = SourceIndex;
		this.SkillId = SkillId;
		this.Phase = Phase;
		this.Permanent = Permanent;
		this.IsGuard = IsGuard;
		this.IsExpiry = IsExpiry;
		this.OnDeath = OnDeath;
		this.Kind = Kind;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool BZigNADHmuj()
	{
		return SWvg2Fg8sVq;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void pAcgN1flHvs(bool P_0)
	{
		SWvg2Fg8sVq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal BuffAffect? jZQgNzUfc0r()
	{
		return b0Ug27UJRyG;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void XNKg2bC1RMU(BuffAffect? P_0)
	{
		b0Ug27UJRyG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal AttackResInfo? JN2g2g9u46R()
	{
		return IQcg2nIBAwu;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void Mpag2Hfmiqd(AttackResInfo? P_0)
	{
		IQcg2nIBAwu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal object? PZRg2EjGBCr()
	{
		return dKdg2a4kBBj;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void P66g2uGGp8c(object? P_0)
	{
		dKdg2a4kBBj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool AWVg2oEK9sE()
	{
		return RDqg2V9Xvux;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void s6Gg2MYUQ9c(bool P_0)
	{
		RDqg2V9Xvux = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool JwNg2xcXhhs()
	{
		return LPTg2lKeWSN;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void Bvwg2c556Tk(bool P_0)
	{
		LPTg2lKeWSN = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ContinuationEffectNotice");
		stringBuilder.Append(" { ");
		if (ggigNpHStpt(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool ggigNpHStpt(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Round = ");
		P_0.Append(Round.ToString());
		P_0.Append(", AfterOrder = ");
		P_0.Append(AfterOrder.ToString());
		P_0.Append(", OwnerUin = ");
		P_0.Append(OwnerUin.ToString());
		P_0.Append(", SourceIndex = ");
		P_0.Append(SourceIndex.ToString());
		P_0.Append(", SkillId = ");
		P_0.Append(SkillId.ToString());
		P_0.Append(", Phase = ");
		P_0.Append(Phase.ToString());
		P_0.Append(", Permanent = ");
		P_0.Append(Permanent.ToString());
		P_0.Append(", IsGuard = ");
		P_0.Append(IsGuard.ToString());
		P_0.Append(", IsExpiry = ");
		P_0.Append(IsExpiry.ToString());
		P_0.Append(", OnDeath = ");
		P_0.Append(OnDeath.ToString());
		P_0.Append(", Kind = ");
		P_0.Append(Kind.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ContinuationEffectNotice? left, ContinuationEffectNotice? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ContinuationEffectNotice? left, ContinuationEffectNotice? right)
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
		return (((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(s55gNTfqHy0) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Round)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.AfterOrder)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.OwnerUin)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.SourceIndex)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.SkillId)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Phase)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Permanent)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.IsGuard)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.IsExpiry)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.OnDeath)) * -1521134295 + EqualityComparer<BroadcastContinuationKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(SWvg2Fg8sVq)) * -1521134295 + EqualityComparer<BuffAffect>.Default.GetHashCode(b0Ug27UJRyG)) * -1521134295 + EqualityComparer<AttackResInfo>.Default.GetHashCode(IQcg2nIBAwu)) * -1521134295 + EqualityComparer<object>.Default.GetHashCode(dKdg2a4kBBj)) * -1521134295 + EqualityComparer<(uint, byte)?>.Default.GetHashCode(this.iHwg260V8wQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RDqg2V9Xvux)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LPTg2lKeWSN);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ContinuationEffectNotice);
	}

	[CompilerGenerated]
	public bool Equals(ContinuationEffectNotice? other)
	{
		int num = 9;
		while ((object)this != other)
		{
			while (true)
			{
				IL_00c9:
				int num2;
				if ((object)other != null)
				{
					if (!(s55gNTfqHy0 == other.s55gNTfqHy0))
					{
						num2 = 22;
						goto IL_0007;
					}
					if (EqualityComparer<uint>.Default.Equals(this.Round, other.Round) && EqualityComparer<int>.Default.Equals(this.AfterOrder, other.AfterOrder) && EqualityComparer<uint>.Default.Equals(this.OwnerUin, other.OwnerUin))
					{
						goto IL_012f;
					}
				}
				goto IL_0180;
				IL_0180:
				return false;
				IL_010e:
				if (!EqualityComparer<bool>.Default.Equals(SWvg2Fg8sVq, other.SWvg2Fg8sVq))
				{
					num2 = 4;
					goto IL_0007;
				}
				if (!EqualityComparer<BuffAffect>.Default.Equals(b0Ug27UJRyG, other.b0Ug27UJRyG))
				{
					goto IL_0180;
				}
				goto IL_01b8;
				IL_00d1:
				if (!EqualityComparer<(uint, byte)?>.Default.Equals(this.iHwg260V8wQ, other.iHwg260V8wQ))
				{
					goto IL_0180;
				}
				goto IL_019e;
				IL_0007:
				num = num2;
				while (true)
				{
					switch (num)
					{
					case 1003:
						break;
					case 9:
						goto end_IL_0008;
					case 0:
						goto IL_008c;
					case 8:
						goto IL_00c9;
					case 7:
						goto IL_00d1;
					case 14:
						goto IL_00f1;
					case 10:
						goto IL_010e;
					case 2:
						goto IL_012f;
					case 15:
						goto IL_0169;
					default:
						goto IL_0180;
					case 13:
						goto IL_019e;
					case 1:
						goto IL_01b8;
					case 5:
						goto IL_024c;
					case 12:
						goto IL_026c;
					case 3:
						goto IL_028b;
					}
					continue;
					end_IL_0008:
					break;
				}
				break;
				IL_0169:
				return EqualityComparer<bool>.Default.Equals(LPTg2lKeWSN, other.LPTg2lKeWSN);
				IL_012f:
				if (!EqualityComparer<byte>.Default.Equals(this.SourceIndex, other.SourceIndex))
				{
					goto IL_0180;
				}
				goto IL_028b;
				IL_028b:
				if (EqualityComparer<uint>.Default.Equals(this.SkillId, other.SkillId))
				{
					goto IL_008c;
				}
				goto IL_0180;
				IL_008c:
				if (!EqualityComparer<int>.Default.Equals(this.Phase, other.Phase) || !EqualityComparer<bool>.Default.Equals(this.Permanent, other.Permanent))
				{
					goto IL_0180;
				}
				goto IL_00f1;
				IL_019e:
				if (EqualityComparer<bool>.Default.Equals(RDqg2V9Xvux, other.RDqg2V9Xvux))
				{
					goto IL_0169;
				}
				goto IL_0180;
				IL_00f1:
				if (!EqualityComparer<bool>.Default.Equals(this.IsGuard, other.IsGuard))
				{
					goto IL_0180;
				}
				goto IL_026c;
				IL_026c:
				if (!EqualityComparer<bool>.Default.Equals(this.IsExpiry, other.IsExpiry))
				{
					goto IL_0180;
				}
				num = 5;
				goto IL_024c;
				IL_01b8:
				if (EqualityComparer<AttackResInfo>.Default.Equals(IQcg2nIBAwu, other.IQcg2nIBAwu) && EqualityComparer<object>.Default.Equals(dKdg2a4kBBj, other.dKdg2a4kBBj))
				{
					goto IL_00d1;
				}
				goto IL_0180;
				IL_024c:
				if (EqualityComparer<bool>.Default.Equals(this.OnDeath, other.OnDeath) && EqualityComparer<BroadcastContinuationKind>.Default.Equals(this.Kind, other.Kind))
				{
					goto IL_010e;
				}
				goto IL_0180;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private ContinuationEffectNotice(ContinuationEffectNotice original)
	{
		this.Round = original.Round;
		this.AfterOrder = original.AfterOrder;
		this.OwnerUin = original.OwnerUin;
		this.SourceIndex = original.SourceIndex;
		this.SkillId = original.SkillId;
		this.Phase = original.Phase;
		this.Permanent = original.Permanent;
		this.IsGuard = original.IsGuard;
		this.IsExpiry = original.IsExpiry;
		this.OnDeath = original.OnDeath;
		this.Kind = original.Kind;
		SWvg2Fg8sVq = original.SWvg2Fg8sVq;
		b0Ug27UJRyG = original.b0Ug27UJRyG;
		IQcg2nIBAwu = original.IQcg2nIBAwu;
		dKdg2a4kBBj = original.dKdg2a4kBBj;
		this.iHwg260V8wQ = original.iHwg260V8wQ;
		RDqg2V9Xvux = original.RDqg2V9Xvux;
		LPTg2lKeWSN = original.LPTg2lKeWSN;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out int AfterOrder, out uint OwnerUin, out byte SourceIndex, out uint SkillId, out int Phase, out bool Permanent, out bool IsGuard, out bool IsExpiry, out bool OnDeath, out BroadcastContinuationKind Kind)
	{
		Round = this.Round;
		AfterOrder = this.AfterOrder;
		OwnerUin = this.OwnerUin;
		SourceIndex = this.SourceIndex;
		SkillId = this.SkillId;
		Phase = this.Phase;
		Permanent = this.Permanent;
		IsGuard = this.IsGuard;
		IsExpiry = this.IsExpiry;
		OnDeath = this.OnDeath;
		Kind = this.Kind;
	}

	static ContinuationEffectNotice()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public ContinuationEffectNotice Clone() => new ContinuationEffectNotice(this);
}
