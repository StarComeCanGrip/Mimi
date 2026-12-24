using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

using MxClient.Core.Pet.Recovered;


namespace MxClient.Core.Pet.Recovered;

internal sealed class EmergencyPetOption : IEquatable<EmergencyPetOption>
{
	[CompilerGenerated]
	private  int AHRxkqAwt6;

	[CompilerGenerated]
	private Type BJ5xwUtKOV
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Pet.Recovered.EmergencyPetOption).TypeHandle);
		}
	}

	public string Name { get; init; }

	[CompilerGenerated]
	private  IReadOnlyList<EmergencySkillOption> EILxsq6hrD;

	public EmergencyPetOption(int P_0, string P_1, IReadOnlyList<EmergencySkillOption> P_2)
	{
		AHRxkqAwt6 = P_0;
		this.Name = P_1;
		EILxsq6hrD = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public int qWvxCORXH4()
	{
		return AHRxkqAwt6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void LmyxhnVhH3(int P_0)
	{
		AHRxkqAwt6 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<EmergencySkillOption> QH4xNibRQg()
	{
		return EILxsq6hrD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void VfCx2r8s0X(IReadOnlyList<EmergencySkillOption> P_0)
	{
		EILxsq6hrD = P_0;
	}

	public override string ToString()
	{
		return $"{qWvxCORXH4()}. {Name}";
	}

	[CompilerGenerated]
	private bool iFNxZS6LeS(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Index = ");
		P_0.Append(qWvxCORXH4().ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Skills = ");
		P_0.Append(QH4xNibRQg());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EmergencyPetOption? P_0, EmergencyPetOption? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EmergencyPetOption? P_0, EmergencyPetOption? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(BJ5xwUtKOV) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(AHRxkqAwt6)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<IReadOnlyList<EmergencySkillOption>>.Default.GetHashCode(EILxsq6hrD);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as EmergencyPetOption);
	}

	[CompilerGenerated]
	public bool Equals(EmergencyPetOption? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && BJ5xwUtKOV == P_0.BJ5xwUtKOV && EqualityComparer<int>.Default.Equals(AHRxkqAwt6, P_0.AHRxkqAwt6) && EqualityComparer<string>.Default.Equals(this.Name, P_0.Name))
			{
				return EqualityComparer<IReadOnlyList<EmergencySkillOption>>.Default.Equals(EILxsq6hrD, P_0.EILxsq6hrD);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public EmergencyPetOption c3JxU15M1x()
	{
		return new EmergencyPetOption(this);
	}

	[CompilerGenerated]
	private EmergencyPetOption(EmergencyPetOption P_0)
	{
		AHRxkqAwt6 = P_0.AHRxkqAwt6;
		this.Name = P_0.Name;
		EILxsq6hrD = P_0.EILxsq6hrD;
	}

	[CompilerGenerated]
	public void rJ3xmNQRPX(out int P_0, out string P_1, out IReadOnlyList<EmergencySkillOption> P_2)
	{
		P_0 = qWvxCORXH4();
		P_1 = Name;
		P_2 = QH4xNibRQg();
	}

	static EmergencyPetOption()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
