using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class ContinuationRefund : IEquatable<ContinuationRefund>
{
	[CompilerGenerated]
	private ContinuationRefundScope TSYgmeihBft;

	[CompilerGenerated]
	private int Y9lgmiJMeFC;

	[CompilerGenerated]
	private int P7ogmFmr8TF;

	[CompilerGenerated]
	private uint ojsgm7bkxRZ;

	[CompilerGenerated]
	private bool LTvgmncnKeD;

	[CompilerGenerated]
	private Type geQgm6YT0tN
	{
		[CompilerGenerated]
		get
		{
			return typeof(ContinuationRefund);
		}
	}

	public ContinuationRefund(ContinuationRefundScope P_0, int P_1, int P_2 = 0, uint P_3 = 0u, bool P_4 = false)
	{
		TSYgmeihBft = P_0;
		Y9lgmiJMeFC = P_1;
		P7ogmFmr8TF = P_2;
		ojsgm7bkxRZ = P_3;
		LTvgmncnKeD = P_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public ContinuationRefundScope H22gmofafPs()
	{
		return TSYgmeihBft;
	}

	[SpecialName]
	[CompilerGenerated]
	public void iangmMKEstr(ContinuationRefundScope P_0)
	{
		TSYgmeihBft = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int ePVgmxeYF2b()
	{
		return Y9lgmiJMeFC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void QikgmcieFye(int P_0)
	{
		Y9lgmiJMeFC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int D5wgm5jvvHW()
	{
		return P7ogmFmr8TF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Ad3gmLmnQXS(int P_0)
	{
		P7ogmFmr8TF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint T7AgmO5mldj()
	{
		return ojsgm7bkxRZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void YEngmDdI2Qf(uint P_0)
	{
		ojsgm7bkxRZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool FNogmdhUdGI()
	{
		return LTvgmncnKeD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void OrRgmYHMyTJ(bool P_0)
	{
		LTvgmncnKeD = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ContinuationRefund");
		stringBuilder.Append(" { ");
		if (Jkegmu3nd3y(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Jkegmu3nd3y(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Scope = ");
		P_0.Append(H22gmofafPs().ToString());
		P_0.Append(", FirstPhase = ");
		P_0.Append(ePVgmxeYF2b().ToString());
		P_0.Append(", LastPhase = ");
		P_0.Append(D5wgm5jvvHW().ToString());
		P_0.Append(", TargetSkill = ");
		P_0.Append(T7AgmO5mldj().ToString());
		P_0.Append(", EndsCycle = ");
		P_0.Append(FNogmdhUdGI().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ContinuationRefund? P_0, ContinuationRefund? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ContinuationRefund? P_0, ContinuationRefund? P_1)
	{
		if ((object)P_0 == P_1)
		{
			return true;
		}
		return P_0?.Equals(P_1) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(geQgm6YT0tN) * -1521134295 + EqualityComparer<ContinuationRefundScope>.Default.GetHashCode(TSYgmeihBft)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Y9lgmiJMeFC)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(P7ogmFmr8TF)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(ojsgm7bkxRZ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LTvgmncnKeD);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as ContinuationRefund);
	}

	[CompilerGenerated]
	public bool Equals(ContinuationRefund? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && geQgm6YT0tN == P_0.geQgm6YT0tN && EqualityComparer<ContinuationRefundScope>.Default.Equals(TSYgmeihBft, P_0.TSYgmeihBft) && EqualityComparer<int>.Default.Equals(Y9lgmiJMeFC, P_0.Y9lgmiJMeFC) && EqualityComparer<int>.Default.Equals(P7ogmFmr8TF, P_0.P7ogmFmr8TF) && EqualityComparer<uint>.Default.Equals(ojsgm7bkxRZ, P_0.ojsgm7bkxRZ))
			{
				return EqualityComparer<bool>.Default.Equals(LTvgmncnKeD, P_0.LTvgmncnKeD);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public ContinuationRefund DuVgmKQvGBC()
	{
		return new ContinuationRefund(this);
	}

	[CompilerGenerated]
	private ContinuationRefund(ContinuationRefund P_0)
	{
		TSYgmeihBft = P_0.TSYgmeihBft;
		Y9lgmiJMeFC = P_0.Y9lgmiJMeFC;
		P7ogmFmr8TF = P_0.P7ogmFmr8TF;
		ojsgm7bkxRZ = P_0.ojsgm7bkxRZ;
		LTvgmncnKeD = P_0.LTvgmncnKeD;
	}

	[CompilerGenerated]
	public void CM6gmPu4NTd(out ContinuationRefundScope P_0, out int P_1, out int P_2, out uint P_3, out bool P_4)
	{
		P_0 = H22gmofafPs();
		P_1 = ePVgmxeYF2b();
		P_2 = D5wgm5jvvHW();
		P_3 = T7AgmO5mldj();
		P_4 = FNogmdhUdGI();
	}

	static ContinuationRefund()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
