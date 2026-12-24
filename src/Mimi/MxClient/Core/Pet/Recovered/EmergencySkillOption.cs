using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Pet.Recovered;

internal sealed class EmergencySkillOption : IEquatable<EmergencySkillOption>
{

	[CompilerGenerated]
	private Type t1ex3QvqPy
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Pet.Recovered.EmergencySkillOption).TypeHandle);
		}
	}

	public ushort Id { get; init; }

	public string Name { get; init; }

	public EmergencySkillOption(ushort P_0, string P_1)
	{
		this.Id = P_0;
		this.Name = P_1;
	}

	public override string ToString()
	{
		if (Name.Length <= 0)
		{
			return $"0x{Id:X}";
		}
		return Name;
	}

	[CompilerGenerated]
	private bool bDVxFHeIJD(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EmergencySkillOption? P_0, EmergencySkillOption? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EmergencySkillOption? P_0, EmergencySkillOption? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(t1ex3QvqPy) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as EmergencySkillOption);
	}

	[CompilerGenerated]
	public bool Equals(EmergencySkillOption? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && t1ex3QvqPy == P_0.t1ex3QvqPy && EqualityComparer<ushort>.Default.Equals(this.Id, P_0.Id))
			{
				return EqualityComparer<string>.Default.Equals(this.Name, P_0.Name);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public EmergencySkillOption vISx7lCbg8()
	{
		return new EmergencySkillOption(this);
	}

	[CompilerGenerated]
	private EmergencySkillOption(EmergencySkillOption P_0)
	{
		this.Id = P_0.Id;
		this.Name = P_0.Name;
	}

	[CompilerGenerated]
	public void m9rxninbql(out ushort P_0, out string P_1)
	{
		P_0 = Id;
		P_1 = Name;
	}

	static EmergencySkillOption()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
