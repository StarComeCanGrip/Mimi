using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatResultInfo
{

	public byte CanCombat { get; set; }

	public byte Finished { get; set; }

	public uint Version { get; set; }

	public List<SpiritPropertysVar> SpiritPropsVar { get; }

	public List<ObtainItem> ObtainItems { get; }

	public List<CapturedSpirit> SpiritInfos { get; }

	public uint TrainerExp { get; set; }

	public uint HonourPoint { get; set; }

	public uint NextLevelTrainerExp { get; set; }

	public byte MeetCondition { get; set; }

	public byte ExpAddBits { get; set; }

	public CombatResultInfo()
	{
		this.SpiritPropsVar = new List<SpiritPropertysVar>();
		this.ObtainItems = new List<ObtainItem>();
		this.SpiritInfos = new List<CapturedSpirit>();
	}

	static CombatResultInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
