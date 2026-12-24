using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class SpiritPropertysVar
{

	public byte Index { get; set; }

	public uint Exp { get; set; }

	public byte DLevel { get; set; }

	public byte CLevel { get; set; }

	public uint NextExp { get; set; }

	public ushort Deffort { get; set; }

	public ushort Pa { get; set; }

	public ushort Dpa { get; set; }

	public ushort Pd { get; set; }

	public ushort Dpd { get; set; }

	public ushort Ma { get; set; }

	public ushort Dma { get; set; }

	public ushort Md { get; set; }

	public ushort Dmd { get; set; }

	public ushort Ve { get; set; }

	public ushort Dve { get; set; }

	public ushort Sp { get; set; }

	public ushort Dsp { get; set; }

	public ushort Dp { get; set; }

	public ushort Ddp { get; set; }

	public List<SpiritSkillInfo> CurrentSkills { get; }

	public List<SpiritSkillInfo> NewSkills { get; }

	public ushort EvolveSpiritId { get; set; }

	public SpiritPropertysVar()
	{
		this.CurrentSkills = new List<SpiritSkillInfo>();
		this.NewSkills = new List<SpiritSkillInfo>();
	}

	static SpiritPropertysVar()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
