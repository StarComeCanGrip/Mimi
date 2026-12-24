using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class TalentInfo : IEquatable<TalentInfo>
{

	[CompilerGenerated]
	private Type EnlgV2u8CuT
	{
		[CompilerGenerated]
		get
		{
			return System.Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.TalentInfo).TypeHandle);
		}
	}

	public ushort Type { get; init; }

	public ushort Level { get; init; }

	public TalentInfo(ushort Type, ushort Level)
	{
		this.Type = Type;
		this.Level = Level;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TalentInfo");
		stringBuilder.Append(" { ");
		if (l0bgVQIJUXR(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool l0bgVQIJUXR(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Type = ");
		P_0.Append(Type.ToString());
		while (true)
		{
			P_0.Append(", Level = ");
			while (true)
			{
				IL_0052:
				P_0.Append(Level.ToString());
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 989:
						break;
					default:
						goto end_IL_0003;
					case 0:
						goto IL_0052;
					case 9:
						return true;
					}
					continue;
					end_IL_0003:
					break;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public static bool operator !=(TalentInfo? left, TalentInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TalentInfo? left, TalentInfo? right)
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
		return (EqualityComparer<System.Type>.Default.GetHashCode(EnlgV2u8CuT) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.Type)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.Level);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TalentInfo);
	}

	[CompilerGenerated]
	public bool Equals(TalentInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EnlgV2u8CuT == other.EnlgV2u8CuT && EqualityComparer<ushort>.Default.Equals(this.Type, other.Type))
			{
				return EqualityComparer<ushort>.Default.Equals(this.Level, other.Level);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private TalentInfo(TalentInfo original)
	{
		this.Type = original.Type;
		this.Level = original.Level;
	}

	[CompilerGenerated]
	public void Deconstruct(out ushort Type, out ushort Level)
	{
		Type = this.Type;
		Level = this.Level;
	}

	static TalentInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
