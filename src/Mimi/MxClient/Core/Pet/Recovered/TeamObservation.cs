using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Pet.Recovered;

internal sealed class TeamObservation : IEquatable<TeamObservation>
{
	[CompilerGenerated]
	private uint oe9yUBWUNCf;

	[CompilerGenerated]
	private long ltEyUjxfU5d;

	[CompilerGenerated]
	private DateTimeOffset F13yUZgpmXT;

	[CompilerGenerated]
	private TeamPet[] A0WyUUcKWN2;

	[CompilerGenerated]
	private Type x1ByUe3KkJE
	{
		[CompilerGenerated]
		get
		{
			return typeof(TeamObservation);
		}
	}

	public TeamObservation(uint P_0, long P_1, DateTimeOffset P_2, TeamPet[] P_3)
	{
		oe9yUBWUNCf = P_0;
		ltEyUjxfU5d = P_1;
		F13yUZgpmXT = P_2;
		A0WyUUcKWN2 = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint NqRyUikYbS1()
	{
		return oe9yUBWUNCf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void btdyUFQr2l6(uint P_0)
	{
		oe9yUBWUNCf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long MDpyUnnto3u()
	{
		return ltEyUjxfU5d;
	}

	[SpecialName]
	[CompilerGenerated]
	public void y23yUaSHLKl(long P_0)
	{
		ltEyUjxfU5d = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset arWyUVLqDnu()
	{
		return F13yUZgpmXT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void uxvyUlYkEwm(DateTimeOffset P_0)
	{
		F13yUZgpmXT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TeamPet[] ohvyUWYJm97()
	{
		return A0WyUUcKWN2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void q0ByUqs58q7(TeamPet[] P_0)
	{
		A0WyUUcKWN2 = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TeamObservation");
		stringBuilder.Append(" { ");
		if (dScyUJYLia1(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool dScyUJYLia1(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Account = ");
		P_0.Append(NqRyUikYbS1().ToString());
		P_0.Append(", Revision = ");
		P_0.Append(MDpyUnnto3u().ToString());
		P_0.Append(", ObservedAt = ");
		P_0.Append(arWyUVLqDnu().ToString());
		P_0.Append(", Pets = ");
		P_0.Append(ohvyUWYJm97());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TeamObservation? P_0, TeamObservation? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(TeamObservation? P_0, TeamObservation? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(x1ByUe3KkJE) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(oe9yUBWUNCf)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ltEyUjxfU5d)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(F13yUZgpmXT)) * -1521134295 + EqualityComparer<TeamPet[]>.Default.GetHashCode(A0WyUUcKWN2);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as TeamObservation);
	}

	[CompilerGenerated]
	public bool Equals(TeamObservation? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && x1ByUe3KkJE == P_0.x1ByUe3KkJE && EqualityComparer<uint>.Default.Equals(oe9yUBWUNCf, P_0.oe9yUBWUNCf) && EqualityComparer<long>.Default.Equals(ltEyUjxfU5d, P_0.ltEyUjxfU5d) && EqualityComparer<DateTimeOffset>.Default.Equals(F13yUZgpmXT, P_0.F13yUZgpmXT))
			{
				return EqualityComparer<TeamPet[]>.Default.Equals(A0WyUUcKWN2, P_0.A0WyUUcKWN2);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public TeamObservation CPmyUdBtwsU()
	{
		return new TeamObservation(this);
	}

	[CompilerGenerated]
	private TeamObservation(TeamObservation P_0)
	{
		oe9yUBWUNCf = P_0.oe9yUBWUNCf;
		ltEyUjxfU5d = P_0.ltEyUjxfU5d;
		F13yUZgpmXT = P_0.F13yUZgpmXT;
		A0WyUUcKWN2 = P_0.A0WyUUcKWN2;
	}

	[CompilerGenerated]
	public void lXUyUYYHhGM(out uint P_0, out long P_1, out DateTimeOffset P_2, out TeamPet[] P_3)
	{
		P_0 = NqRyUikYbS1();
		P_1 = MDpyUnnto3u();
		P_2 = arWyUVLqDnu();
		P_3 = ohvyUWYJm97();
	}

	static TeamObservation()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
