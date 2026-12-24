using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class FightBlock : IEquatable<FightBlock>
{

	[CompilerGenerated]
	private Type UsYgWsKh61x
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.FightBlock).TypeHandle);
		}
	}

	public byte Tag { get; init; }

	public FightBlockKind Kind { get; init; }

	public object Value { get; init; }

	public FightBlock(byte Tag, FightBlockKind Kind, object Value)
	{
		this.Tag = Tag;
		this.Kind = Kind;
		this.Value = Value;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FightBlock");
		stringBuilder.Append(" { ");
		if (!uCTgWkpKIjg(stringBuilder))
		{
		}
		else
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool uCTgWkpKIjg(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Tag = ");
		P_0.Append(Tag.ToString());
		P_0.Append(", Kind = ");
		P_0.Append(Kind.ToString());
		P_0.Append(", Value = ");
		P_0.Append(Value);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(FightBlock? left, FightBlock? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(FightBlock? left, FightBlock? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(UsYgWsKh61x) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.Tag)) * -1521134295 + EqualityComparer<FightBlockKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<object>.Default.GetHashCode(this.Value);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as FightBlock);
	}

	[CompilerGenerated]
	public bool Equals(FightBlock? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && UsYgWsKh61x == other.UsYgWsKh61x)
			{
				if (EqualityComparer<byte>.Default.Equals(this.Tag, other.Tag) && EqualityComparer<FightBlockKind>.Default.Equals(this.Kind, other.Kind))
				{
					return EqualityComparer<object>.Default.Equals(this.Value, other.Value);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private FightBlock(FightBlock original)
	{
		this.Tag = original.Tag;
		this.Kind = original.Kind;
		this.Value = original.Value;
	}

	[CompilerGenerated]
	public void Deconstruct(out byte Tag, out FightBlockKind Kind, out object Value)
	{
		Tag = this.Tag;
		Kind = this.Kind;
		Value = this.Value;
	}

	static FightBlock()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
