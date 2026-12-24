using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class CombatCodec
{
	[CompilerGenerated]
	private sealed class CallbackScope27_0
	{
		public byte[] vVpEK167PJc;

		public byte[] KjJEKfSGNYn;

		static CallbackScope27_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope29_0
	{
		public CombatReader DgjEKzvQEZd;
	}

	public const uint TReqStart = 720897u;

	public const uint TResLoad = 720898u;

	public const uint TReqFight = 720899u;

	public const uint TResFight = 720900u;

	public const uint TReqCsskill = 720901u;

	public const uint TReqMvend = 720902u;

	public const uint TResCs = 720903u;

	public const uint TReqAllMvend = 720904u;

	public const uint TSpiritUpgrade = 720927u;

	public const uint TSwapSpirits = 720908u;

	public const uint TSpiritUseItem = 720911u;

	public static ReturnCode ReadReturnCode(CombatReader r)
	{
		return new ReturnCode(r.I32(), r.Str());
	}

	public static SpiritSkillInfo ReadSkill(CombatReader r)
	{
		return new SpiritSkillInfo(r.U16(), r.U8(), r.U8());
	}

	public static SpiritInfo ReadSpiritInfo(CombatReader r, int index, bool withEquip)
	{
		SpiritInfo spiritInfo = new SpiritInfo
		{
			Index = index + 1,
			Id = r.U32(),
			Level = r.U8(),
			Sex = r.U8(),
			CurHp = r.U16(),
			MaxHp = r.U16()
		};
		ushort num = r.U16();
		spiritInfo.Closeness = (byte)(num & 0x7F);
		spiritInfo.Affiliation = (byte)((num >> 7) & 7);
		ushort num2 = r.U16();
		for (int i = 0; i < num2; i++)
		{
			spiritInfo.Skills.Add(ReadSkill(r));
		}
		if (withEquip)
		{
			uint[] array = new uint[3];
			int num3 = 0;
			do
			{
				array[num3] = r.U32();
				num3++;
			}
			while (num3 < 3);
			int num4 = 0;
			do
			{
				uint num5 = r.U32();
				spiritInfo.Equips.Add(new EquipInfo(array[num4], (byte)(num5 & 0xFF), (byte)((num5 >> 8) & 0xFF), (byte)((num5 >> 16) & 0xFF), (byte)(num5 >> 24)));
				num4++;
			}
			while (num4 < 3);
		}
		return spiritInfo;
	}

	public static ObjCombatInfo ReadObjCombatInfo(CombatReader r)
	{
		ObjCombatInfo objCombatInfo = new ObjCombatInfo
		{
			Type = r.U8(),
			Id = r.U32(),
			NickName = r.Str(),
			ModeData = r.U8()
		};
		objCombatInfo.CIndex = objCombatInfo.ModeData & 7;
		objCombatInfo.CombatSpType = ((objCombatInfo.ModeData >> 3) & 3) + 1;
		objCombatInfo.CombatEfType = ((objCombatInfo.ModeData >> 5) & 3) + 1;
		objCombatInfo.CombatSpMsgType = ((objCombatInfo.ModeData >> 7) & 1) + 1;
		ushort num = r.U16();
		for (int i = 0; i < num; i++)
		{
			objCombatInfo.Spirits.Add(ReadSpiritInfo(r, i, withEquip: true));
		}
		objCombatInfo.Guardian = new GuardianPetStats(r.U16(), r.U16(), r.U16(), r.U16(), r.U16());
		return objCombatInfo;
	}

	public static HpVar ReadHpVar(CombatReader r)
	{
		return new HpVar(r.U8(), r.I16(), r.U16());
	}

	public static SpiritProps ReadProps16(CombatReader r)
	{
		return new SpiritProps(r.I16(), r.I16(), r.I16(), r.I16(), r.I16(), r.I16(), r.I16(), r.I16());
	}

	public static SpiritProps8 ReadProps8(CombatReader r)
	{
		return new SpiritProps8(r.I8(), r.I8(), r.I8(), r.I8(), r.I8(), r.I8(), r.I8(), r.I8());
	}

	public static BuffInfo ReadBuff(CombatReader r)
	{
		return new BuffInfo(r.U8(), r.U8(), r.U8());
	}

	public static AttackAffect ReadAttackAffect(CombatReader r)
	{
		AttackAffect attackAffect = new AttackAffect
		{
			Id = r.U32(),
			Type = r.U8(),
			Index = r.U8(),
			IsPp = (r.U8() == 1)
		};
		attackAffect.PpVar = r.Bytes(4);
		attackAffect.HpVar = ReadHpVar(r);
		attackAffect.ProVars = ReadProps16(r);
		attackAffect.HasAllHp = r.U8() == 1;
		for (int i = 0; i < 6; i++)
		{
			ushort item = r.U16();
			if (attackAffect.HasAllHp)
			{
				attackAffect.AllSpiritsHp.Add(item);
			}
		}
		attackAffect.RestrainType = r.I8();
		attackAffect.ImmunityNum = r.U16();
		for (int j = 0; j < attackAffect.ImmunityNum; j++)
		{
			attackAffect.ImmunityVars.Add(new ImmunityInfo(r.U8(), r.U8(), r.U16()));
		}
		attackAffect.BuffNum = r.U16();
		for (int k = 0; k < attackAffect.BuffNum; k++)
		{
			attackAffect.BuffVars.Add(ReadBuff(r));
		}
		return attackAffect;
	}

	public static AttackResInfo ReadAttackResInfo(CombatReader r)
	{
		return JuCg31gUC7B(r, null);
	}

	private static AttackResInfo JuCg31gUC7B(CombatReader P_0, Action<int>? affectOffset)
	{
		AttackResInfo attackResInfo = new AttackResInfo
		{
			OffenseId = P_0.U32(),
			OffenseType = P_0.U8(),
			OffenseIndex = P_0.U8(),
			DefenseId = P_0.U32(),
			DefenseType = P_0.U8(),
			DefenseIndex = P_0.U8(),
			SkillType = P_0.U8(),
			SkillId = P_0.U32(),
			SuperformType = P_0.U8(),
			Weather = P_0.U8(),
			SkillBgFlag = P_0.U8(),
			IsHurt = (P_0.U8() == 1),
			IsShaut = (P_0.U8() == 1),
			IsMiss = (P_0.U8() == 1)
		};
		uint num = P_0.U32();
		attackResInfo.MyProxy = (ushort)(num & 0xFFFF);
		attackResInfo.OtherProxy = (ushort)((num >> 16) & 0xFFFF);
		ushort num2 = P_0.U16();
		attackResInfo.MyDetreat = (byte)(num2 & 0xFF);
		attackResInfo.OtherDetreat = (byte)(num2 >> 8);
		ushort num3 = P_0.U16();
		attackResInfo.MyIntensify = (byte)(num3 & 0xFF);
		attackResInfo.OtherIntensify = (byte)(num3 >> 8);
		uint num4 = P_0.U32();
		attackResInfo.MyImbuff = (ushort)(num4 & 0xFFFF);
		attackResInfo.OtherImbuff = (ushort)((num4 >> 16) & 0xFFFF);
		uint num5 = (attackResInfo.FlagsRaw = P_0.U32());
		uint num7 = num5;
		attackResInfo.MyImdebuff = (byte)(num7 & 1);
		attackResInfo.OtherImdebuff = (byte)((num7 >> 16) & 1);
		attackResInfo.MyUsePp = (byte)((num7 >> 1) & 1);
		attackResInfo.OtherUsePp = (byte)((num7 >> 17) & 1);
		attackResInfo.MyImexpel = (byte)((num7 >> 2) & 1);
		attackResInfo.OtherImexpel = (byte)((num7 >> 18) & 1);
		byte[] array = new byte[6];
		byte[] array2 = new byte[6];
		for (int i = 0; i < 6; i++)
		{
			array[i] = (byte)((num7 >> 3 + i * 2) & 3);
			array2[i] = (byte)((num7 >> 19 + i * 2) & 3);
		}
		attackResInfo.MySpState = array;
		attackResInfo.OtherSpState = array2;
		ushort num8 = P_0.U16();
		for (int j = 0; j < num8; j++)
		{
			int position = P_0.Position;
			attackResInfo.AttackAffects.Add(ReadAttackAffect(P_0));
			affectOffset?.Invoke(position);
		}
		return attackResInfo;
	}

	public static BuffAffect ReadBuffAffect(CombatReader r)
	{
		BuffAffect buffAffect = new BuffAffect
		{
			Id = r.U32(),
			Type = r.U8(),
			Index = r.U8(),
			BuffId = r.U8()
		};
		buffAffect.HpVar = ReadHpVar(r);
		buffAffect.ProVars = ReadProps16(r);
		buffAffect.IsRemove = r.U8();
		buffAffect.IsOtherPro = r.U8() == 1;
		if (buffAffect.IsOtherPro)
		{
			BuffAffect buffAffect2 = new BuffAffect
			{
				Id = r.U32(),
				Type = r.U8(),
				Index = r.U8(),
				BuffId = r.U8()
			};
			buffAffect2.HpVar = ReadHpVar(r);
			buffAffect2.ProVars = ReadProps16(r);
			buffAffect.Other = buffAffect2;
		}
		return buffAffect;
	}

	public static SpiritPropertysVar ReadSpiritPropsVar(CombatReader r)
	{
		SpiritPropertysVar spiritPropertysVar = new SpiritPropertysVar
		{
			Index = r.U8(),
			Exp = r.U32(),
			DLevel = r.U8(),
			CLevel = r.U8(),
			NextExp = r.U32(),
			Deffort = r.U16(),
			Pa = r.U16(),
			Dpa = r.U16(),
			Pd = r.U16(),
			Dpd = r.U16(),
			Ma = r.U16(),
			Dma = r.U16(),
			Md = r.U16(),
			Dmd = r.U16(),
			Ve = r.U16(),
			Dve = r.U16(),
			Sp = r.U16(),
			Dsp = r.U16(),
			Dp = r.U16(),
			Ddp = r.U16()
		};
		for (int i = 0; i < 4; i++)
		{
			spiritPropertysVar.CurrentSkills.Add(ReadSkill(r));
		}
		ushort num = r.U16();
		for (int j = 0; j < num; j++)
		{
			spiritPropertysVar.NewSkills.Add(ReadSkill(r));
		}
		spiritPropertysVar.EvolveSpiritId = r.U16();
		return spiritPropertysVar;
	}

	private static CombatResultInfo aQmg3flXwgl(CombatReader P_0, FightResult P_1)
	{
		CombatResultInfo combatResultInfo = new CombatResultInfo
		{
			CanCombat = P_0.U8(),
			Finished = P_0.U8(),
			Version = P_0.U32()
		};
		ushort num = P_0.U16();
		for (int i = 0; i < num; i++)
		{
			combatResultInfo.SpiritPropsVar.Add(ReadSpiritPropsVar(P_0));
		}
		num = P_0.U16();
		for (int j = 0; j < num; j++)
		{
			combatResultInfo.ObtainItems.Add(new ObtainItem(P_0.U32(), P_0.U16()));
		}
		num = P_0.U16();
		for (int k = 0; k < num; k++)
		{
			uint id = P_0.U32();
			byte level = P_0.U8();
			byte disposition = P_0.U8();
			ushort[] array = new ushort[6];
			ushort[] array2 = new ushort[6];
			for (int l = 0; l < 6; l++)
			{
				array[l] = P_0.U16();
			}
			int num2 = 0;
			do
			{
				array2[num2] = P_0.U16();
				num2++;
			}
			while (num2 < 6);
			combatResultInfo.SpiritInfos.Add(new CapturedSpirit(id, level, disposition, array, array2));
		}
		combatResultInfo.TrainerExp = P_0.U32();
		combatResultInfo.HonourPoint = P_0.U32();
		combatResultInfo.NextLevelTrainerExp = P_0.U32();
		combatResultInfo.MeetCondition = P_0.U8();
		combatResultInfo.ExpAddBits = P_0.U8();
		P_1.Spirit0Uid = P_0.U32();
		P_1.Spirit0Base = ReadProps8(P_0);
		P_1.Spirit0CaptureRatio = P_0.U32();
		P_1.Spirit1Uid = P_0.U32();
		P_1.Spirit1Base = ReadProps8(P_0);
		P_1.Spirit1CaptureRatio = P_0.U32();
		return combatResultInfo;
	}

	internal static byte DecodeSettlement(byte[] body) => DecodeFightResult(body).CombatResInfo?.Finished ?? 0;

	public static FightResult DecodeFightResult(byte[] body)
	{
		return F0Ag3z14YSN(body, null);
	}

	internal static FightResult F0Ag3z14YSN(byte[] P_0, Action<FightBlockKind, int>? blockOffset, Action<int>? affectOffset = null)
	{
		CombatReader combatReader = new CombatReader(P_0);
		FightResult fightResult = new FightResult
		{
			Round = combatReader.U32()
		};
		while (combatReader.Remaining > 0)
		{
			byte b = combatReader.U8();
			switch (b)
			{
			case 1:
			{
				int position = combatReader.Position;
				AttackResInfo value2 = JuCg31gUC7B(combatReader, affectOffset);
				blockOffset?.Invoke(FightBlockKind.Attack, position);
				fightResult.Blocks.Add(new FightBlock(b, FightBlockKind.Attack, value2));
				continue;
			}
			case 2:
			{
				BuffAffect value = ReadBuffAffect(combatReader);
				fightResult.Blocks.Add(new FightBlock(b, FightBlockKind.Buff, value));
				continue;
			}
			case 3:
				break;
			default:
				throw new CombatDecodeException($"unknown fight tag {b} at {combatReader.Position - 1}");
			}
			int position2 = combatReader.Position;
			CombatResultInfo combatResultInfo = aQmg3flXwgl(combatReader, fightResult);
			blockOffset?.Invoke(FightBlockKind.Result, position2);
			fightResult.CombatResInfo = combatResultInfo;
			fightResult.Blocks.Add(new FightBlock(b, FightBlockKind.Result, combatResultInfo));
			break;
		}
		fightResult.Trailing = combatReader.Remaining;
		return fightResult;
	}

	internal static byte[] lIPgVbGbjt2(byte[] P_0, bool P_1, bool P_2)
	{
		CallbackScope27_0 CS_0024_003C_003E8__locals14 = new CallbackScope27_0();
		CS_0024_003C_003E8__locals14.vVpEK167PJc = P_0;
		CS_0024_003C_003E8__locals14.KjJEKfSGNYn = null;
		try
		{
			F0Ag3z14YSN(CS_0024_003C_003E8__locals14.vVpEK167PJc, P_1 ? ((Action<FightBlockKind, int>)delegate(FightBlockKind kind, int offset)
			{
				if (kind == FightBlockKind.Attack && CS_0024_003C_003E8__locals14.vVpEK167PJc[offset + 21] == 1)
				{
					(CS_0024_003C_003E8__locals14.KjJEKfSGNYn ?? (CS_0024_003C_003E8__locals14.KjJEKfSGNYn = (byte[])CS_0024_003C_003E8__locals14.vVpEK167PJc.Clone()))[offset + 21] = 0;
				}
			}) : null, P_2 ? ((Action<int>)delegate(int offset)
			{
				if (CS_0024_003C_003E8__locals14.vVpEK167PJc.AsSpan(offset + 16, 16).IndexOfAnyExcept<byte>(0) >= 0)
				{
					(CS_0024_003C_003E8__locals14.KjJEKfSGNYn ?? (CS_0024_003C_003E8__locals14.KjJEKfSGNYn = (byte[])CS_0024_003C_003E8__locals14.vVpEK167PJc.Clone())).AsSpan(offset + 16, 16).Clear();
				}
			}) : null);
			return CS_0024_003C_003E8__locals14.KjJEKfSGNYn ?? CS_0024_003C_003E8__locals14.vVpEK167PJc;
		}
		catch (CombatDecodeException)
		{
			return CS_0024_003C_003E8__locals14.vVpEK167PJc;
		}
	}

	public static bool TrySetCanCombat(byte[] body, byte value)
	{
		try
		{
			CombatReader combatReader = new CombatReader(body);
			if (ReadReturnCode(combatReader).Code == 0)
			{
				combatReader.U8();
				if (combatReader.Remaining >= 1)
				{
					body[combatReader.Position] = value;
					return true;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static StartResponse DecodeStartResponse(byte[] body)
	{
		CallbackScope29_0 P_ = new CallbackScope29_0
		{
			DgjEKzvQEZd = new CombatReader(body)
		};
		StartResponse startResponse = new StartResponse
		{
			Code = ReadReturnCode(P_.DgjEKzvQEZd)
		};
		if (startResponse.Code.Code == 0)
		{
			startResponse.CombatType = P_.DgjEKzvQEZd.U8();
			startResponse.CanCombat = P_.DgjEKzvQEZd.U8();
			startResponse.MyInfo = ReadObjCombatInfo(P_.DgjEKzvQEZd);
			startResponse.RivalInfo = ReadObjCombatInfo(P_.DgjEKzvQEZd);
			bool flag;
			switch (startResponse.RivalInfo.Type)
			{
			default:
				flag = false;
				break;
			case 3:
			case 9:
			case 17:
			case 21:
				flag = true;
				break;
			}
			if (flag)
			{
				startResponse.RivalInfo.Id ^= startResponse.MyInfo.Id;
			}
			putgVyi7llS(startResponse.MyInfo, ref P_);
			putgVyi7llS(startResponse.RivalInfo, ref P_);
			xUUgVg7nNss(startResponse.MyInfo, ref P_);
			xUUgVg7nNss(startResponse.RivalInfo, ref P_);
			for (int i = 0; i < 4; i++)
			{
				int p_ = i switch
				{
					0 => 0, 
					1 => 1, 
					2 => 1, 
					3 => 2, 
					_ => 0, 
				};
				OJagVHZkb3n(startResponse.MyInfo, p_, 10002 + i, ref P_);
				OJagVHZkb3n(startResponse.RivalInfo, p_, 10002 + i, ref P_);
			}
			startResponse.MyCurSpirit = R5ogV0JobDf(startResponse.MyInfo);
			startResponse.RivalCurSpirit = R5ogV0JobDf(startResponse.RivalInfo);
			startResponse.Trailing = P_.DgjEKzvQEZd.Remaining;
			return startResponse;
		}
		startResponse.Trailing = P_.DgjEKzvQEZd.Remaining;
		return startResponse;
	}

	public static FightAck DecodeFightAck(byte[] body)
	{
		CombatReader combatReader = new CombatReader(body);
		return new FightAck
		{
			Code = ReadReturnCode(combatReader),
			ReqType = combatReader.U8(),
			SpiritIndex = combatReader.U8(),
			SkillIndex = combatReader.U8(),
			PpLeft = combatReader.U8(),
			Trailing = combatReader.Remaining
		};
	}

	public static ResLoadedAck DecodeResLoadedAck(byte[] body)
	{
		CombatReader combatReader = new CombatReader(body);
		return new ResLoadedAck
		{
			Code = ReadReturnCode(combatReader),
			Trailing = combatReader.Remaining
		};
	}

	public static ReplaceSpirit DecodeReplaceSpirit(byte[] body)
	{
		CombatReader combatReader = new CombatReader(body);
		ReplaceSpirit replaceSpirit = new ReplaceSpirit
		{
			Id = combatReader.U32(),
			Type = combatReader.U8(),
			CanCombat = combatReader.U8(),
			OldIndex = combatReader.U8(),
			NewIndex = combatReader.U8(),
			BuffNum = combatReader.U16()
		};
		for (int i = 0; i < replaceSpirit.BuffNum; i++)
		{
			replaceSpirit.BuffVars.Add(ReadBuff(combatReader));
		}
		replaceSpirit.Trailing = combatReader.Remaining;
		return replaceSpirit;
	}

	public static ReplaceSkillAck DecodeReplaceSkill(byte[] body)
	{
		CombatReader combatReader = new CombatReader(body);
		ReplaceSkillAck replaceSkillAck = new ReplaceSkillAck
		{
			Code = ReadReturnCode(combatReader)
		};
		if (replaceSkillAck.Code.Code != 0)
		{
			replaceSkillAck.Trailing = combatReader.Remaining;
			return replaceSkillAck;
		}
		replaceSkillAck.SpiritIndex = combatReader.U8();
		replaceSkillAck.NewSkill = combatReader.U16();
		replaceSkillAck.Trailing = combatReader.Remaining;
		return replaceSkillAck;
	}

	public static SpiritUpgrade DecodeSpiritUpgrade(byte[] body)
	{
		CombatReader combatReader = new CombatReader(body);
		SpiritUpgrade spiritUpgrade = new SpiritUpgrade
		{
			Type = combatReader.U8(),
			Version = combatReader.U32()
		};
		spiritUpgrade.Spirit = ReadSpiritInfo(combatReader, 1, withEquip: false);
		spiritUpgrade.PropsVar = ReadSpiritPropsVar(combatReader);
		spiritUpgrade.Spirit.Index = spiritUpgrade.PropsVar.Index;
		spiritUpgrade.Trailing = combatReader.Remaining;
		return spiritUpgrade;
	}

	public static byte[] EncodeReqStart(byte combatType, uint rivalId, uint catchTime = 0u)
	{
		return new CombatWriter().U8(combatType).U32(rivalId).U32(catchTime)
			.ToArray();
	}

	public static byte[] EncodeReqFight(byte skillType, byte spiritIndex, uint skillId)
	{
		return new CombatWriter().U8(skillType).U8(spiritIndex).U32(skillId)
			.ToArray();
	}

	public static byte[] EncodeReqCSkill(byte spiritIndex, short oldSkill, short newSkill, uint version)
	{
		return new CombatWriter().U8(spiritIndex).I16(oldSkill).I16(newSkill)
			.U32(version)
			.ToArray();
	}

	public static byte[] EncodeUInt(uint value)
	{
		return new CombatWriter().U32(value).ToArray();
	}

	public static byte[] EncodeResLoad(bool ok)
	{
		return EncodeUInt((!ok) ? 1u : 0u);
	}

	public static byte[] EncodeMovieEnd(uint flag = 0u)
	{
		return EncodeUInt(flag);
	}

	public static byte[] EncodeSwapSpirits(byte fromIndex, byte toIndex)
	{
		return new CombatWriter().U8((byte)(fromIndex + 1)).U8((byte)(toIndex + 1)).ToArray();
	}

	public static byte[] EncodeSpiritUseItem(uint speciesId, byte petIndex, uint itemId)
	{
		return new CombatWriter().U32(speciesId).U8((byte)(petIndex + 1)).U8(1)
			.U32(itemId)
			.U16(1)
			.ToArray();
	}

	[CompilerGenerated]
	internal static void putgVyi7llS(ObjCombatInfo P_0, ref CallbackScope29_0 P_1)
	{
		for (int i = 0; i < 6; i++)
		{
			P_0.Talents.Add(new TalentInfo(P_1.DgjEKzvQEZd.U16(), P_1.DgjEKzvQEZd.U16()));
		}
	}

	[CompilerGenerated]
	internal static void xUUgVg7nNss(ObjCombatInfo P_0, ref CallbackScope29_0 P_1)
	{
		for (int i = 0; i < 6; i++)
		{
			P_0.Skins.Add(P_1.DgjEKzvQEZd.U16());
		}
	}

	[CompilerGenerated]
	internal static void OJagVHZkb3n(ObjCombatInfo P_0, int P_1, int P_2, ref CallbackScope29_0 P_3)
	{
		int num = 0;
		do
		{
			P_0.EquipSlots.Add(new EquipSlotRef(P_1, P_3.DgjEKzvQEZd.U16(), P_2));
			num++;
		}
		while (num < 6);
	}

	[CompilerGenerated]
	internal static SpiritInfo? R5ogV0JobDf(ObjCombatInfo P_0)
	{
		int num = P_0.CIndex - 1;
		if (num < 0 || num >= P_0.Spirits.Count)
		{
			return null;
		}
		return P_0.Spirits[num];
	}

	static CombatCodec()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
