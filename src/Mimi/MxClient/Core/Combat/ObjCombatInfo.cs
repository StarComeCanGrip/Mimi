using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class ObjCombatInfo
{

	public byte Type { get; set; }

	public uint Id { get; set; }

	public string NickName { get; set; }

	public byte ModeData { get; set; }

	public int CIndex { get; set; }

	public int CombatSpType { get; set; }

	public int CombatEfType { get; set; }

	public int CombatSpMsgType { get; set; }

	public List<SpiritInfo> Spirits { get; }

	public GuardianPetStats Guardian { get; set; }

	public List<TalentInfo> Talents { get; }

	public List<ushort> Skins { get; }

	public List<EquipSlotRef> EquipSlots { get; }

	public ObjCombatInfo()
	{
		this.NickName = "";
		this.Spirits = new List<SpiritInfo>();
		this.Guardian = new GuardianPetStats(0, 0, 0, 0, 0);
		this.Talents = new List<TalentInfo>();
		this.Skins = new List<ushort>();
		this.EquipSlots = new List<EquipSlotRef>();
	}

	static ObjCombatInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
