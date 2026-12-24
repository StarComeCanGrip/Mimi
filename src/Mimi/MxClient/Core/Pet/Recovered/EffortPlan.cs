using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet.Recovered;

internal sealed class EffortPlan : IEquatable<EffortPlan>
{
	[CompilerGenerated]
	private bool OfUy18Fgeoy;

	[CompilerGenerated]
	private int glCy1OA4VU8;

	[CompilerGenerated]
	private int[] hwAy1Dpu4ph;

	[CompilerGenerated]
	private EffortFruit[] bbIy1JsFlTT;

	[CompilerGenerated]
	private Type A9ky1ugIHyT
	{
		[CompilerGenerated]
		get
		{
			return typeof(EffortPlan);
		}
	}

	public EffortPlan(bool P_0, int P_1, int[] P_2, EffortFruit[] P_3)
	{
		OfUy18Fgeoy = P_0;
		glCy1OA4VU8 = P_1;
		hwAy1Dpu4ph = P_2;
		bbIy1JsFlTT = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool qf3y1KNCPbF()
	{
		return OfUy18Fgeoy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void yHHy1PralFq(bool P_0)
	{
		OfUy18Fgeoy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int ERmy16bOBg6()
	{
		return glCy1OA4VU8;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Gxvy1oWRyRL(int P_0)
	{
		glCy1OA4VU8 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int[] gtPy1SyTVdi()
	{
		return hwAy1Dpu4ph;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vgDy1xW3EmB(int[] P_0)
	{
		hwAy1Dpu4ph = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public EffortFruit[] BZvy1rxar8C()
	{
		return bbIy1JsFlTT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void lmuy15gS5g3(EffortFruit[] P_0)
	{
		bbIy1JsFlTT = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EffortPlan");
		stringBuilder.Append(" { ");
		if (J8Dy1gLhVae(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool J8Dy1gLhVae(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Reset = ");
		P_0.Append(qf3y1KNCPbF().ToString());
		P_0.Append(", ResetLoss = ");
		P_0.Append(ERmy16bOBg6().ToString());
		P_0.Append(", FromSurplus = ");
		P_0.Append(gtPy1SyTVdi());
		P_0.Append(", Fruits = ");
		P_0.Append(BZvy1rxar8C());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EffortPlan? P_0, EffortPlan? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EffortPlan? P_0, EffortPlan? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(A9ky1ugIHyT) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(OfUy18Fgeoy)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(glCy1OA4VU8)) * -1521134295 + EqualityComparer<int[]>.Default.GetHashCode(hwAy1Dpu4ph)) * -1521134295 + EqualityComparer<EffortFruit[]>.Default.GetHashCode(bbIy1JsFlTT);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as EffortPlan);
	}

	[CompilerGenerated]
	public bool Equals(EffortPlan? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && A9ky1ugIHyT == P_0.A9ky1ugIHyT && EqualityComparer<bool>.Default.Equals(OfUy18Fgeoy, P_0.OfUy18Fgeoy) && EqualityComparer<int>.Default.Equals(glCy1OA4VU8, P_0.glCy1OA4VU8) && EqualityComparer<int[]>.Default.Equals(hwAy1Dpu4ph, P_0.hwAy1Dpu4ph))
			{
				return EqualityComparer<EffortFruit[]>.Default.Equals(bbIy1JsFlTT, P_0.bbIy1JsFlTT);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public EffortPlan nY6y1Hd67j8()
	{
		return new EffortPlan(this);
	}

	[CompilerGenerated]
	private EffortPlan(EffortPlan P_0)
	{
		OfUy18Fgeoy = P_0.OfUy18Fgeoy;
		glCy1OA4VU8 = P_0.glCy1OA4VU8;
		hwAy1Dpu4ph = P_0.hwAy1Dpu4ph;
		bbIy1JsFlTT = P_0.bbIy1JsFlTT;
	}

	[CompilerGenerated]
	public void l5ry10nNpje(out bool P_0, out int P_1, out int[] P_2, out EffortFruit[] P_3)
	{
		P_0 = qf3y1KNCPbF();
		P_1 = ERmy16bOBg6();
		P_2 = gtPy1SyTVdi();
		P_3 = BZvy1rxar8C();
	}

	static EffortPlan()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
