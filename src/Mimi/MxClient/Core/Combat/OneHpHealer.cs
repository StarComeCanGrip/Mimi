using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class OneHpHealer : IEquatable<OneHpHealer>
{

	[CompilerGenerated]
	private Type cdYHPxfjDX1
	{
		[CompilerGenerated]
		get
		{
			return typeof(OneHpHealer);
		}
	}

	public TeamPet Pet { get; init; }

	public ushort Skill { get; init; }

	public OneHpHealKind Kind { get; init; }

	public OneHpHealer(TeamPet Pet, ushort Skill, OneHpHealKind Kind)
	{
		this.Pet = Pet;
		this.Skill = Skill;
		this.Kind = Kind;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OneHpHealer");
		stringBuilder.Append(" { ");
		if (xRRHPMN48Xo(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool xRRHPMN48Xo(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Pet = ");
		P_0.Append(Pet);
		P_0.Append(", Skill = ");
		P_0.Append(Skill.ToString());
		P_0.Append(", Kind = ");
		P_0.Append(Kind.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(OneHpHealer? left, OneHpHealer? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(OneHpHealer? left, OneHpHealer? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(cdYHPxfjDX1) * -1521134295 + EqualityComparer<TeamPet>.Default.GetHashCode(this.Pet)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.Skill)) * -1521134295 + EqualityComparer<OneHpHealKind>.Default.GetHashCode(this.Kind);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as OneHpHealer);
	}

	[CompilerGenerated]
	public bool Equals(OneHpHealer? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && cdYHPxfjDX1 == other.cdYHPxfjDX1 && EqualityComparer<TeamPet>.Default.Equals(this.Pet, other.Pet) && EqualityComparer<ushort>.Default.Equals(this.Skill, other.Skill))
			{
				return EqualityComparer<OneHpHealKind>.Default.Equals(this.Kind, other.Kind);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private OneHpHealer(OneHpHealer original)
	{
		this.Pet = original.Pet;
		this.Skill = original.Skill;
		this.Kind = original.Kind;
	}

	[CompilerGenerated]
	public void Deconstruct(out TeamPet Pet, out ushort Skill, out OneHpHealKind Kind)
	{
		Pet = this.Pet;
		Skill = this.Skill;
		Kind = this.Kind;
	}

	static OneHpHealer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
