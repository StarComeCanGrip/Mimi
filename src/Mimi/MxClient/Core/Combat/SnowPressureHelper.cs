using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class SnowPressureHelper : IEquatable<SnowPressureHelper>
{

	[CompilerGenerated]
	private Type QkxH5Xe8Kn4
	{
		[CompilerGenerated]
		get
		{
			return typeof(SnowPressureHelper);
		}
	}

	public TeamPet Pet { get; init; }

	public SnowPressureRoute Route { get; init; }

	public SnowPressureHelper(TeamPet Pet, SnowPressureRoute Route)
	{
		this.Pet = Pet;
		this.Route = Route;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SnowPressureHelper");
		stringBuilder.Append(" { ");
		if (xoAH5CIaT3X(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool xoAH5CIaT3X(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Pet = ");
		P_0.Append(Pet);
		P_0.Append(", Route = ");
		P_0.Append(Route);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SnowPressureHelper? left, SnowPressureHelper? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SnowPressureHelper? left, SnowPressureHelper? right)
	{
		if ((object)left == right)
		{
			return true;
		}
		return left?.Equals(right) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type>.Default.GetHashCode(QkxH5Xe8Kn4) * -1521134295 + EqualityComparer<TeamPet>.Default.GetHashCode(this.Pet)) * -1521134295 + EqualityComparer<SnowPressureRoute>.Default.GetHashCode(this.Route);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SnowPressureHelper);
	}

	[CompilerGenerated]
	public bool Equals(SnowPressureHelper? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && QkxH5Xe8Kn4 == other.QkxH5Xe8Kn4 && EqualityComparer<TeamPet>.Default.Equals(this.Pet, other.Pet))
			{
				return EqualityComparer<SnowPressureRoute>.Default.Equals(this.Route, other.Route);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SnowPressureHelper(SnowPressureHelper original)
	{
		this.Pet = original.Pet;
		this.Route = original.Route;
	}

	[CompilerGenerated]
	public void Deconstruct(out TeamPet Pet, out SnowPressureRoute Route)
	{
		Pet = this.Pet;
		Route = this.Route;
	}

	static SnowPressureHelper()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
