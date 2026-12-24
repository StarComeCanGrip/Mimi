using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public struct HealPlan : IEquatable<HealPlan>
{
	[CompilerGenerated]
	private readonly HealScope Mf0HqeoXZcS;

	[CompilerGenerated]
	private readonly HealPick MfEHqiVK3Fs;

	[CompilerGenerated]
	private readonly bool a7eHqFkdUHD;

	[CompilerGenerated]
	private readonly int PsdHq7wLweQ;

	public static readonly HealPlan None;

	[CompilerGenerated]
	private bool vpkHqn6WyB3;

	[CompilerGenerated]
	private int? EDQHqau0gur;

	public HealScope Scope
	{
		[CompilerGenerated]
		get
		{
			return Mf0HqeoXZcS;
		}
		[CompilerGenerated]
		init
		{
			Mf0HqeoXZcS = value;
		}
	}

	public HealPick Pick
	{
		[CompilerGenerated]
		get
		{
			return MfEHqiVK3Fs;
		}
		[CompilerGenerated]
		init
		{
			MfEHqiVK3Fs = value;
		}
	}

	public bool BenchOnly
	{
		[CompilerGenerated]
		get
		{
			return a7eHqFkdUHD;
		}
		[CompilerGenerated]
		init
		{
			a7eHqFkdUHD = value;
		}
	}

	public int PreHealPercent
	{
		[CompilerGenerated]
		get
		{
			return PsdHq7wLweQ;
		}
		[CompilerGenerated]
		init
		{
			PsdHq7wLweQ = value;
		}
	}

	public bool HealsMates
	{
		get
		{
			HealScope scope = Scope;
			if ((uint)(scope - 2) > 1u)
			{
				return false;
			}
			return true;
		}
	}

	public bool Specific => Pick != HealPick.Static;

	public HealPlan(HealScope Scope, HealPick Pick, bool BenchOnly, int PreHealPercent = 0)
	{
		vpkHqn6WyB3 = false;
		EDQHqau0gur = null;
		Mf0HqeoXZcS = Scope;
		MfEHqiVK3Fs = Pick;
		a7eHqFkdUHD = BenchOnly;
		PsdHq7wLweQ = PreHealPercent;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool nShHqOMPMG3()
	{
		return vpkHqn6WyB3;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void n9pHqDgrPB0(bool P_0)
	{
		vpkHqn6WyB3 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal int? IK6HqdN1CJQ()
	{
		return EDQHqau0gur;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void SYHHqY459Kn(int? P_0)
	{
		EDQHqau0gur = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HealPlan");
		stringBuilder.Append(" { ");
		if (U3uHq83xUrM(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool U3uHq83xUrM(StringBuilder P_0)
	{
		P_0.Append("Scope = ");
		P_0.Append(Scope.ToString());
		P_0.Append(", Pick = ");
		P_0.Append(Pick.ToString());
		P_0.Append(", BenchOnly = ");
		P_0.Append(BenchOnly.ToString());
		P_0.Append(", PreHealPercent = ");
		P_0.Append(PreHealPercent.ToString());
		P_0.Append(", HealsMates = ");
		P_0.Append(HealsMates.ToString());
		P_0.Append(", Specific = ");
		P_0.Append(Specific.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HealPlan left, HealPlan right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HealPlan left, HealPlan right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<HealScope>.Default.GetHashCode(Mf0HqeoXZcS) * -1521134295 + EqualityComparer<HealPick>.Default.GetHashCode(MfEHqiVK3Fs)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a7eHqFkdUHD)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(PsdHq7wLweQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vpkHqn6WyB3)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(EDQHqau0gur);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is HealPlan)
		{
			return Equals((HealPlan)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(HealPlan other)
	{
		if (EqualityComparer<HealScope>.Default.Equals(Mf0HqeoXZcS, other.Mf0HqeoXZcS) && EqualityComparer<HealPick>.Default.Equals(MfEHqiVK3Fs, other.MfEHqiVK3Fs) && EqualityComparer<bool>.Default.Equals(a7eHqFkdUHD, other.a7eHqFkdUHD) && EqualityComparer<int>.Default.Equals(PsdHq7wLweQ, other.PsdHq7wLweQ) && EqualityComparer<bool>.Default.Equals(vpkHqn6WyB3, other.vpkHqn6WyB3))
		{
			return EqualityComparer<int?>.Default.Equals(EDQHqau0gur, other.EDQHqau0gur);
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out HealScope Scope, out HealPick Pick, out bool BenchOnly, out int PreHealPercent)
	{
		Scope = this.Scope;
		Pick = this.Pick;
		BenchOnly = this.BenchOnly;
		PreHealPercent = this.PreHealPercent;
	}

	static HealPlan()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		None = new HealPlan(HealScope.None, HealPick.Static, BenchOnly: false);
	}
}
