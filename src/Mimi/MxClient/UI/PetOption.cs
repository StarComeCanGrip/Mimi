using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.UI;

public sealed class PetOption : IEquatable<PetOption>
{

	[CompilerGenerated]
	private Type K61yuVDA8u9
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.UI.PetOption).TypeHandle);
		}
	}

	public int Id { get; init; }

	public string Name { get; init; }

	public int Slot { get; init; }

	public uint CatchTime { get; init; }

	public string SlotLabel
	{
		get
		{
			if (Slot <= 0)
			{
				return Name;
			}
			return $"{Slot}. {Name}";
		}
	}

	public PetOption(int Id, string Name, int Slot = 0, uint CatchTime = 0u)
	{
		this.Id = Id;
		this.Name = Name;
		this.Slot = Slot;
		this.CatchTime = CatchTime;
	}

	public override string ToString()
	{
		if (Id <= 0)
		{
			return Name;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Id);
		defaultInterpolatedStringHandler.AppendLiteral(". ");
		defaultInterpolatedStringHandler.AppendFormatted(Name);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[CompilerGenerated]
	private bool KYXyuagmlrE(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Slot = ");
		P_0.Append(Slot.ToString());
		P_0.Append(", CatchTime = ");
		P_0.Append(CatchTime.ToString());
		P_0.Append(", SlotLabel = ");
		P_0.Append((object?)SlotLabel);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PetOption? left, PetOption? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PetOption? left, PetOption? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(K61yuVDA8u9) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Slot)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.CatchTime);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PetOption);
	}

	[CompilerGenerated]
	public bool Equals(PetOption? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && K61yuVDA8u9 == other.K61yuVDA8u9 && EqualityComparer<int>.Default.Equals(this.Id, other.Id) && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<int>.Default.Equals(this.Slot, other.Slot))
			{
				return EqualityComparer<uint>.Default.Equals(this.CatchTime, other.CatchTime);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PetOption(PetOption original)
	{
		this.Id = original.Id;
		this.Name = original.Name;
		this.Slot = original.Slot;
		this.CatchTime = original.CatchTime;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Id, out string Name, out int Slot, out uint CatchTime)
	{
		Id = this.Id;
		Name = this.Name;
		Slot = this.Slot;
		CatchTime = this.CatchTime;
	}

	static PetOption()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
