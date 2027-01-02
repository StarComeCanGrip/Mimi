using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;


namespace MxClient.Core.Combat;

public sealed class AttackResInfo
{

	internal (int, int)? D75gIrxWbTl { get; set; }

	[CompilerGenerated]
	private bool? abOgIejOnwC;

	internal (BuffInfo[]?, BuffInfo[]?) GvdgIJFTjRo { get; set; }

	public uint OffenseId { get; set; }

	public byte OffenseType { get; set; }

	public byte OffenseIndex { get; set; }

	public uint DefenseId { get; set; }

	public byte DefenseType { get; set; }

	public byte DefenseIndex { get; set; }

	public byte SkillType { get; set; }

	public uint SkillId { get; set; }

	public byte SuperformType { get; set; }

	public byte Weather { get; set; }

	public byte SkillBgFlag { get; set; }

	public bool IsHurt { get; set; }

	// Keep the per-cast indicator for replay diagnostics, even if a future
	// report uses a value other than 0 or 1. Gameplay still requires 1.
	internal byte? CriticalFlag { get; set; }
	public bool IsShaut
	{
		get => CriticalFlag == 1;
		set => CriticalFlag = value ? (byte)1 : (byte)0;
	}

	public bool IsMiss { get; set; }

	public ushort MyProxy { get; set; }

	public ushort OtherProxy { get; set; }

	public byte MyDetreat { get; set; }

	public byte OtherDetreat { get; set; }

	public byte MyIntensify { get; set; }

	public byte OtherIntensify { get; set; }

	public ushort MyImbuff { get; set; }

	public ushort OtherImbuff { get; set; }

	public uint FlagsRaw { get; set; }

	public byte MyImdebuff { get; set; }

	public byte OtherImdebuff { get; set; }

	public byte MyUsePp { get; set; }

	public byte OtherUsePp { get; set; }

	public byte MyImexpel { get; set; }

	public byte OtherImexpel { get; set; }

	public byte[] MySpState { get; set; }

	public byte[] OtherSpState { get; set; }

	public List<AttackAffect> AttackAffects { get; }

	[SpecialName]
	[CompilerGenerated]
	internal bool? ymmgI5f0ZHu()
	{
		return abOgIejOnwC;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void B70gILX4n1M(bool? P_0)
	{
		abOgIejOnwC = P_0;
	}

	[SpecialName]
	internal byte? prJgId3AQo6()
	{
		byte skillType = SkillType;
		if ((skillType == 1 || skillType == 5) ? true : false)
		{
			uint skillId = SkillId;
			if (skillId >= 2622 && skillId <= 2625 && MyIntensify == 251)
			{
				if (OtherIntensify == byte.MaxValue)
				{
					return null;
				}
			}
		}
		return OtherIntensify;
	}

	internal IEnumerable<BuffInfo> NccgISR4gRZ()
	{
		if (SkillType == 2)
		{
			uint skillId = SkillId;
			if (skillId >= 1 && skillId <= 6)
			{
				AttackAffect attackAffect = AttackAffects.LastOrDefault();
				if (attackAffect != null && attackAffect.Id == 0 && attackAffect.Type == 0 && attackAffect.Index == 0)
				{
					return attackAffect.BuffVars.Where((BuffInfo b) => b.BuffType == 1 && BuffNames.Status(b.Id).Length > 0);
				}
			}
		}
		return Enumerable.Empty<BuffInfo>();
	}

	public AttackResInfo()
	{
		this.MySpState = new byte[6];
		this.OtherSpState = new byte[6];
		this.AttackAffects = new List<AttackAffect>();
	}
}
