using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class SpiritInfo
{

	public int Index { get; set; }

	public uint Id { get; set; }

	public byte Level { get; set; }

	public byte Sex { get; set; }

	public ushort CurHp { get; set; }

	public ushort MaxHp { get; set; }

	public byte Closeness { get; set; }

	public byte Affiliation { get; set; }

	public List<SpiritSkillInfo> Skills { get; }

	public List<EquipInfo> Equips { get; }

	public SpiritInfo()
	{
		this.Skills = new List<SpiritSkillInfo>();
		this.Equips = new List<EquipInfo>();
	}

	static SpiritInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
