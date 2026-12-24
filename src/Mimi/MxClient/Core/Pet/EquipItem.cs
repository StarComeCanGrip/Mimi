using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;



namespace MxClient.Core.Pet;

public sealed class EquipItem : IEquatable<EquipItem>
{

	[CompilerGenerated]
	private Type IBwy1la9MIF
	{
		[CompilerGenerated]
		get
		{
			return System.Type.GetTypeFromHandle(typeof(global::MxClient.Core.Pet.EquipItem).TypeHandle);
		}
	}

	public uint ServerId { get; init; }

	public uint Uid { get; init; }

	public int BaseAttr { get; init; }

	public int BaseValue { get; init; }

	public int SpecialAttr { get; init; }

	public int SpecialValue { get; init; }

	public int WearerSpecies { get; set; }

	public uint WearerCatch { get; set; }

	public int Type => EquipText.TypeOf(ServerId);

	public bool Worn => WearerSpecies != 0;

	public string Name
	{
		get
		{
			string text = EquipText.NameOf(ServerId);
			if (text == null || text.Length <= 0)
			{
				return "装备#" + EquipText.IdOf(ServerId);
			}
			return text;
		}
	}

	public EquipItem(uint ServerId, uint Uid, int BaseAttr, int BaseValue, int SpecialAttr, int SpecialValue, int WearerSpecies, uint WearerCatch)
	{
		this.ServerId = ServerId;
		this.Uid = Uid;
		this.BaseAttr = BaseAttr;
		this.BaseValue = BaseValue;
		this.SpecialAttr = SpecialAttr;
		this.SpecialValue = SpecialValue;
		this.WearerSpecies = WearerSpecies;
		this.WearerCatch = WearerCatch;
	}

	public bool WornBy(int species, uint catchTime)
	{
		if (WearerSpecies == species)
		{
			return WearerCatch == catchTime;
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EquipItem");
		stringBuilder.Append(" { ");
		if (FCpy13v8XkH(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool FCpy13v8XkH(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("ServerId = ");
		P_0.Append(ServerId.ToString());
		P_0.Append(", Uid = ");
		P_0.Append(Uid.ToString());
		P_0.Append(", BaseAttr = ");
		P_0.Append(BaseAttr.ToString());
		P_0.Append(", BaseValue = ");
		P_0.Append(BaseValue.ToString());
		P_0.Append(", SpecialAttr = ");
		P_0.Append(SpecialAttr.ToString());
		P_0.Append(", SpecialValue = ");
		P_0.Append(SpecialValue.ToString());
		P_0.Append(", WearerSpecies = ");
		P_0.Append(WearerSpecies.ToString());
		P_0.Append(", WearerCatch = ");
		P_0.Append(WearerCatch.ToString());
		P_0.Append(", Type = ");
		P_0.Append(Type.ToString());
		P_0.Append(", Worn = ");
		P_0.Append(Worn.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EquipItem? left, EquipItem? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(EquipItem? left, EquipItem? right)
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
		return (((((((EqualityComparer<System.Type>.Default.GetHashCode(IBwy1la9MIF) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.ServerId)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Uid)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.BaseAttr)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.BaseValue)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.SpecialAttr)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.SpecialValue)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.WearerSpecies)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.WearerCatch);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as EquipItem);
	}

	[CompilerGenerated]
	public bool Equals(EquipItem? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && IBwy1la9MIF == other.IBwy1la9MIF && EqualityComparer<uint>.Default.Equals(this.ServerId, other.ServerId) && EqualityComparer<uint>.Default.Equals(this.Uid, other.Uid) && EqualityComparer<int>.Default.Equals(this.BaseAttr, other.BaseAttr) && EqualityComparer<int>.Default.Equals(this.BaseValue, other.BaseValue) && EqualityComparer<int>.Default.Equals(this.SpecialAttr, other.SpecialAttr))
			{
				if (EqualityComparer<int>.Default.Equals(this.SpecialValue, other.SpecialValue) && EqualityComparer<int>.Default.Equals(this.WearerSpecies, other.WearerSpecies))
				{
					return EqualityComparer<uint>.Default.Equals(this.WearerCatch, other.WearerCatch);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private EquipItem(EquipItem original)
	{
		this.ServerId = original.ServerId;
		this.Uid = original.Uid;
		this.BaseAttr = original.BaseAttr;
		this.BaseValue = original.BaseValue;
		this.SpecialAttr = original.SpecialAttr;
		this.SpecialValue = original.SpecialValue;
		this.WearerSpecies = original.WearerSpecies;
		this.WearerCatch = original.WearerCatch;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint ServerId, out uint Uid, out int BaseAttr, out int BaseValue, out int SpecialAttr, out int SpecialValue, out int WearerSpecies, out uint WearerCatch)
	{
		ServerId = this.ServerId;
		Uid = this.Uid;
		BaseAttr = this.BaseAttr;
		BaseValue = this.BaseValue;
		SpecialAttr = this.SpecialAttr;
		SpecialValue = this.SpecialValue;
		WearerSpecies = this.WearerSpecies;
		WearerCatch = this.WearerCatch;
	}

	static EquipItem()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public EquipItem Clone() => new EquipItem(this);
}
