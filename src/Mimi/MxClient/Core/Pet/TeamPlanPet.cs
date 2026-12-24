using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Pet;

public  struct TeamPlanPet : IEquatable<TeamPlanPet>
{
	[CompilerGenerated]
	private readonly int IgTgbJ8dqmp;

	[CompilerGenerated]
	private readonly uint K2fgbdNFTF3;

	[CompilerGenerated]
	private  IReadOnlyList<PlanEquip>? DbjgbYnwxlH;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return IgTgbJ8dqmp;
		}
		[CompilerGenerated]
		init
		{
			IgTgbJ8dqmp = value;
		}
	}

	public uint CatchTime
	{
		[CompilerGenerated]
		get
		{
			return K2fgbdNFTF3;
		}
		[CompilerGenerated]
		init
		{
			K2fgbdNFTF3 = value;
		}
	}

	public IReadOnlyList<PlanEquip>? Equips
	{
		[CompilerGenerated]
		get
		{
			return DbjgbYnwxlH;
		}
		[CompilerGenerated]
		set
		{
			DbjgbYnwxlH = value;
		}
	}

	public TeamPlanPet(int Id, uint CatchTime, IReadOnlyList<PlanEquip>? Equips = null)
	{
		IgTgbJ8dqmp = Id;
		K2fgbdNFTF3 = CatchTime;
		DbjgbYnwxlH = Equips;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TeamPlanPet");
		stringBuilder.Append(" { ");
		if (WjDgbDcikuU(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool WjDgbDcikuU(StringBuilder P_0)
	{
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", CatchTime = ");
		P_0.Append(CatchTime.ToString());
		P_0.Append(", Equips = ");
		P_0.Append(Equips);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TeamPlanPet left, TeamPlanPet right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TeamPlanPet left, TeamPlanPet right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<int>.Default.GetHashCode(IgTgbJ8dqmp) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(K2fgbdNFTF3)) * -1521134295 + EqualityComparer<IReadOnlyList<PlanEquip>>.Default.GetHashCode(DbjgbYnwxlH);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is TeamPlanPet)
		{
			return Equals((TeamPlanPet)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(TeamPlanPet other)
	{
		if (EqualityComparer<int>.Default.Equals(IgTgbJ8dqmp, other.IgTgbJ8dqmp) && EqualityComparer<uint>.Default.Equals(K2fgbdNFTF3, other.K2fgbdNFTF3))
		{
			return EqualityComparer<IReadOnlyList<PlanEquip>>.Default.Equals(DbjgbYnwxlH, other.DbjgbYnwxlH);
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Id, out uint CatchTime, out IReadOnlyList<PlanEquip>? Equips)
	{
		Id = this.Id;
		CatchTime = this.CatchTime;
		Equips = this.Equips;
	}

	static TeamPlanPet()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
