using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet.Recovered;

internal sealed class MicroOperationSkill : IEquatable<MicroOperationSkill>
{

	[CompilerGenerated]
	private Type nfgyDc6Gm3R
	{
		[CompilerGenerated]
		get
		{
			return typeof(MicroOperationSkill);
		}
	}

	public ushort Id { get; init; }

	public string Name { get; init; }

	[CompilerGenerated]
	private int puqyDFOBikA;

	[CompilerGenerated]
	private int ofoyD76dca6;

	public MicroOperationSkill(ushort P_0, string P_1, int P_2, int P_3)
	{
		this.Id = P_0;
		this.Name = P_1;
		puqyDFOBikA = P_2;
		ofoyD76dca6 = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public int fXNyDOtkdRp()
	{
		return puqyDFOBikA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void eadyDDr1T0u(int P_0)
	{
		puqyDFOBikA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int dN5yDdSIxAQ()
	{
		return ofoyD76dca6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void wkQyDYnsrdk(int P_0)
	{
		ofoyD76dca6 = P_0;
	}

	public override string ToString()
	{
		return Name;
	}

	[CompilerGenerated]
	private bool aGEyDo4ZSkk(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Pp = ");
		P_0.Append(fXNyDOtkdRp().ToString());
		P_0.Append(", PpMax = ");
		P_0.Append(dN5yDdSIxAQ().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MicroOperationSkill? P_0, MicroOperationSkill? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(MicroOperationSkill? P_0, MicroOperationSkill? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(nfgyDc6Gm3R) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(puqyDFOBikA)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ofoyD76dca6);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as MicroOperationSkill);
	}

	[CompilerGenerated]
	public bool Equals(MicroOperationSkill? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && nfgyDc6Gm3R == P_0.nfgyDc6Gm3R && EqualityComparer<ushort>.Default.Equals(this.Id, P_0.Id) && EqualityComparer<string>.Default.Equals(this.Name, P_0.Name) && EqualityComparer<int>.Default.Equals(puqyDFOBikA, P_0.puqyDFOBikA))
			{
				return EqualityComparer<int>.Default.Equals(ofoyD76dca6, P_0.ofoyD76dca6);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public MicroOperationSkill FkOyDMpoq8a()
	{
		return new MicroOperationSkill(this);
	}

	[CompilerGenerated]
	private MicroOperationSkill(MicroOperationSkill P_0)
	{
		this.Id = P_0.Id;
		this.Name = P_0.Name;
		puqyDFOBikA = P_0.puqyDFOBikA;
		ofoyD76dca6 = P_0.ofoyD76dca6;
	}

	[CompilerGenerated]
	public void JMJyDShW660(out ushort P_0, out string P_1, out int P_2, out int P_3)
	{
		P_0 = Id;
		P_1 = Name;
		P_2 = fXNyDOtkdRp();
		P_3 = dN5yDdSIxAQ();
	}

	static MicroOperationSkill()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
