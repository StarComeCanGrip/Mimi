using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class AttackAffect
{

	public uint Id { get; set; }

	public byte Type { get; set; }

	public byte Index { get; set; }

	public bool IsPp { get; set; }

	public byte[] PpVar { get; set; }

	public HpVar HpVar { get; set; }

	public SpiritProps ProVars { get; set; }

	public bool HasAllHp { get; set; }

	public List<ushort> AllSpiritsHp { get; }

	public sbyte RestrainType { get; set; }

	public ushort ImmunityNum { get; set; }

	public List<ImmunityInfo> ImmunityVars { get; }

	public ushort BuffNum { get; set; }

	public List<BuffInfo> BuffVars { get; }

	public AttackAffect()
	{
		this.PpVar = new byte[4];
		this.HpVar = new HpVar(0, 0, 0);
		this.ProVars = new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0);
		this.AllSpiritsHp = new List<ushort>();
		this.ImmunityVars = new List<ImmunityInfo>();
		this.BuffVars = new List<BuffInfo>();
	}

	static AttackAffect()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
