using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class TeamPet : IEquatable<TeamPet>
{

	[CompilerGenerated]
	private Type VBuHOiP99qP
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.TeamPet).TypeHandle);
		}
	}

	public int Slot { get; set; }

	public int Species { get; init; }

	public int Level { get; init; }

	public IReadOnlyList<TeamSkill> Skills { get; set; }

	public uint CatchTime { get; init; }

	public IReadOnlyList<ushort> Talents { get; set; }

	public IReadOnlyList<byte> Efforts { get; init; }

	public ushort? EffortAvailable { get; init; }

	public byte? NatureId { get; init; }

	public ushort? BagHp { get; init; }

	public ushort? BagMaxHp { get; init; }

	public ushort? PanelAttack { get; set; }

	public ushort? PanelDefense { get; set; }

	public ushort? PanelMagic { get; set; }

	public ushort? PanelMagicDefense { get; set; }

	public ushort? PanelSpeed { get; set; }

	public TeamPet(int Slot, int Species, int Level, IReadOnlyList<TeamSkill> Skills, uint CatchTime = 0u)
	{
		this.Slot = Slot;
		this.Species = Species;
		this.Level = Level;
		this.Skills = Skills;
		this.CatchTime = CatchTime;
		this.Talents = Array.Empty<ushort>();
		this.Efforts = Array.Empty<byte>();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TeamPet");
		stringBuilder.Append(" { ");
		if (iGCHO4G8bTH(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool iGCHO4G8bTH(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Slot = ");
		P_0.Append(Slot.ToString());
		P_0.Append(", Species = ");
		P_0.Append(Species.ToString());
		P_0.Append(", Level = ");
		P_0.Append(Level.ToString());
		P_0.Append(", Skills = ");
		P_0.Append(Skills);
		P_0.Append(", CatchTime = ");
		P_0.Append(CatchTime.ToString());
		P_0.Append(", Talents = ");
		P_0.Append(Talents);
		P_0.Append(", Efforts = ");
		P_0.Append(Efforts);
		P_0.Append(", EffortAvailable = ");
		P_0.Append(EffortAvailable.ToString());
		P_0.Append(", NatureId = ");
		P_0.Append(NatureId.ToString());
		P_0.Append(", BagHp = ");
		P_0.Append(BagHp.ToString());
		P_0.Append(", BagMaxHp = ");
		P_0.Append(BagMaxHp.ToString());
		P_0.Append(", PanelAttack = ");
		P_0.Append(PanelAttack.ToString());
		P_0.Append(", PanelDefense = ");
		P_0.Append(PanelDefense.ToString());
		P_0.Append(", PanelMagic = ");
		P_0.Append(PanelMagic.ToString());
		P_0.Append(", PanelMagicDefense = ");
		P_0.Append(PanelMagicDefense.ToString());
		P_0.Append(", PanelSpeed = ");
		P_0.Append(PanelSpeed.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TeamPet? left, TeamPet? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TeamPet? left, TeamPet? right)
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
		return (((((((((((((((EqualityComparer<Type>.Default.GetHashCode(VBuHOiP99qP) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Slot)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Species)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Level)) * -1521134295 + EqualityComparer<IReadOnlyList<TeamSkill>>.Default.GetHashCode(this.Skills)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.CatchTime)) * -1521134295 + EqualityComparer<IReadOnlyList<ushort>>.Default.GetHashCode(this.Talents)) * -1521134295 + EqualityComparer<IReadOnlyList<byte>>.Default.GetHashCode(this.Efforts)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.EffortAvailable)) * -1521134295 + EqualityComparer<byte?>.Default.GetHashCode(this.NatureId)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.BagHp)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.BagMaxHp)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.PanelAttack)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.PanelDefense)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.PanelMagic)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.PanelMagicDefense)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(this.PanelSpeed);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TeamPet);
	}

	[CompilerGenerated]
	public bool Equals(TeamPet? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && VBuHOiP99qP == other.VBuHOiP99qP && EqualityComparer<int>.Default.Equals(this.Slot, other.Slot) && EqualityComparer<int>.Default.Equals(this.Species, other.Species) && EqualityComparer<int>.Default.Equals(this.Level, other.Level) && EqualityComparer<IReadOnlyList<TeamSkill>>.Default.Equals(this.Skills, other.Skills) && EqualityComparer<uint>.Default.Equals(this.CatchTime, other.CatchTime) && EqualityComparer<IReadOnlyList<ushort>>.Default.Equals(this.Talents, other.Talents) && EqualityComparer<IReadOnlyList<byte>>.Default.Equals(this.Efforts, other.Efforts) && EqualityComparer<ushort?>.Default.Equals(this.EffortAvailable, other.EffortAvailable) && EqualityComparer<byte?>.Default.Equals(this.NatureId, other.NatureId) && EqualityComparer<ushort?>.Default.Equals(this.BagHp, other.BagHp) && EqualityComparer<ushort?>.Default.Equals(this.BagMaxHp, other.BagMaxHp) && EqualityComparer<ushort?>.Default.Equals(this.PanelAttack, other.PanelAttack) && EqualityComparer<ushort?>.Default.Equals(this.PanelDefense, other.PanelDefense))
			{
				if (EqualityComparer<ushort?>.Default.Equals(this.PanelMagic, other.PanelMagic) && EqualityComparer<ushort?>.Default.Equals(this.PanelMagicDefense, other.PanelMagicDefense))
				{
					return EqualityComparer<ushort?>.Default.Equals(this.PanelSpeed, other.PanelSpeed);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private TeamPet(TeamPet original)
	{
		this.Slot = original.Slot;
		this.Species = original.Species;
		this.Level = original.Level;
		this.Skills = original.Skills;
		this.CatchTime = original.CatchTime;
		this.Talents = original.Talents;
		this.Efforts = original.Efforts;
		this.EffortAvailable = original.EffortAvailable;
		this.NatureId = original.NatureId;
		this.BagHp = original.BagHp;
		this.BagMaxHp = original.BagMaxHp;
		this.PanelAttack = original.PanelAttack;
		this.PanelDefense = original.PanelDefense;
		this.PanelMagic = original.PanelMagic;
		this.PanelMagicDefense = original.PanelMagicDefense;
		this.PanelSpeed = original.PanelSpeed;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Slot, out int Species, out int Level, out IReadOnlyList<TeamSkill> Skills, out uint CatchTime)
	{
		Slot = this.Slot;
		Species = this.Species;
		Level = this.Level;
		Skills = this.Skills;
		CatchTime = this.CatchTime;
	}

	static TeamPet()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public TeamPet Clone() => new TeamPet(this);
}
