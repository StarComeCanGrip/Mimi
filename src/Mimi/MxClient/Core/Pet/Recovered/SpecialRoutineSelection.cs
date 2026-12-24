using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Pet.Recovered;




namespace MxClient.Core.Pet.Recovered;

internal sealed class SpecialRoutineSelection : IEquatable<SpecialRoutineSelection>
{
	[CompilerGenerated]
	private  SpecialRoutineOption MuCyDtLXBlV;

	[CompilerGenerated]
	private Type lDNyDvyiXcW
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Pet.Recovered.SpecialRoutineSelection).TypeHandle);
		}
	}

	public MicroOperationPet Pet { get; init; }

	public SpecialRoutineSelection(SpecialRoutineOption P_0, MicroOperationPet P_1)
	{
		MuCyDtLXBlV = P_0;
		this.Pet = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public SpecialRoutineOption w4RyDB39V10()
	{
		return MuCyDtLXBlV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o7myDj6i2xp(SpecialRoutineOption P_0)
	{
		MuCyDtLXBlV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpecialRoutineSelection");
		stringBuilder.Append(" { ");
		if (ohtyDl9m4ws(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool ohtyDl9m4ws(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Option = ");
		P_0.Append(w4RyDB39V10());
		P_0.Append(", Pet = ");
		P_0.Append(Pet);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SpecialRoutineSelection? P_0, SpecialRoutineSelection? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(SpecialRoutineSelection? P_0, SpecialRoutineSelection? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(lDNyDvyiXcW) * -1521134295 + EqualityComparer<SpecialRoutineOption>.Default.GetHashCode(MuCyDtLXBlV)) * -1521134295 + EqualityComparer<MicroOperationPet>.Default.GetHashCode(this.Pet);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as SpecialRoutineSelection);
	}

	[CompilerGenerated]
	public bool Equals(SpecialRoutineSelection? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && lDNyDvyiXcW == P_0.lDNyDvyiXcW && EqualityComparer<SpecialRoutineOption>.Default.Equals(MuCyDtLXBlV, P_0.MuCyDtLXBlV))
			{
				return EqualityComparer<MicroOperationPet>.Default.Equals(this.Pet, P_0.Pet);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public SpecialRoutineSelection rNtyDIhMg5Z()
	{
		return new SpecialRoutineSelection(this);
	}

	[CompilerGenerated]
	private SpecialRoutineSelection(SpecialRoutineSelection P_0)
	{
		MuCyDtLXBlV = P_0.MuCyDtLXBlV;
		this.Pet = P_0.Pet;
	}

	[CompilerGenerated]
	public void D5pyDWwAgXJ(out SpecialRoutineOption P_0, out MicroOperationPet P_1)
	{
		P_0 = w4RyDB39V10();
		P_1 = Pet;
	}

	static SpecialRoutineSelection()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
