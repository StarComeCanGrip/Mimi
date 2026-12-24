using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server.Recovered;

internal sealed class SharedDataPermit : IEquatable<SharedDataPermit>
{
	[CompilerGenerated]
	private uint cyLyAK23g4d;

	[CompilerGenerated]
	private SharedDataAccess UjmyAPOVHja;

	[CompilerGenerated]
	private CancellationToken KcKyAGSMitO;

	[CompilerGenerated]
	private Type AjlyT1fFxFD
	{
		[CompilerGenerated]
		get
		{
			return typeof(SharedDataPermit);
		}
	}

	public SharedDataPermit(uint P_0, SharedDataAccess P_1, CancellationToken P_2)
	{
		cyLyAK23g4d = P_0;
		UjmyAPOVHja = P_1;
		KcKyAGSMitO = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint CgHyTfhFr52()
	{
		return cyLyAK23g4d;
	}

	[SpecialName]
	[CompilerGenerated]
	public void psMyTzrJyEf(uint P_0)
	{
		cyLyAK23g4d = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SharedDataAccess xgmyAy1AuXt()
	{
		return UjmyAPOVHja;
	}

	[SpecialName]
	[CompilerGenerated]
	public void nWryAgyMUyP(SharedDataAccess P_0)
	{
		UjmyAPOVHja = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public CancellationToken GVvyA0fYq1G()
	{
		return KcKyAGSMitO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Bi0yAEDvGyP(CancellationToken P_0)
	{
		KcKyAGSMitO = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SharedDataPermit");
		stringBuilder.Append(" { ");
		if (qehyTpaDG3A(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool qehyTpaDG3A(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Uin = ");
		P_0.Append(CgHyTfhFr52().ToString());
		P_0.Append(", Access = ");
		P_0.Append(xgmyAy1AuXt().ToString());
		P_0.Append(", Revoked = ");
		P_0.Append(GVvyA0fYq1G().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SharedDataPermit? P_0, SharedDataPermit? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(SharedDataPermit? P_0, SharedDataPermit? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(AjlyT1fFxFD) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(cyLyAK23g4d)) * -1521134295 + EqualityComparer<SharedDataAccess>.Default.GetHashCode(UjmyAPOVHja)) * -1521134295 + EqualityComparer<CancellationToken>.Default.GetHashCode(KcKyAGSMitO);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as SharedDataPermit);
	}

	[CompilerGenerated]
	public bool Equals(SharedDataPermit? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && AjlyT1fFxFD == P_0.AjlyT1fFxFD && EqualityComparer<uint>.Default.Equals(cyLyAK23g4d, P_0.cyLyAK23g4d) && EqualityComparer<SharedDataAccess>.Default.Equals(UjmyAPOVHja, P_0.UjmyAPOVHja))
			{
				return EqualityComparer<CancellationToken>.Default.Equals(KcKyAGSMitO, P_0.KcKyAGSMitO);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public SharedDataPermit a8jyTsQMlBp()
	{
		return new SharedDataPermit(this);
	}

	[CompilerGenerated]
	private SharedDataPermit(SharedDataPermit P_0)
	{
		cyLyAK23g4d = P_0.cyLyAK23g4d;
		UjmyAPOVHja = P_0.UjmyAPOVHja;
		KcKyAGSMitO = P_0.KcKyAGSMitO;
	}

	[CompilerGenerated]
	public void jiByTT59FhN(out uint P_0, out SharedDataAccess P_1, out CancellationToken P_2)
	{
		P_0 = CgHyTfhFr52();
		P_1 = xgmyAy1AuXt();
		P_2 = GVvyA0fYq1G();
	}

	static SharedDataPermit()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
