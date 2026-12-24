using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class BagSkillWire
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public byte[] TKOEbK47rVw;

		public uint Ra5EbPK9xJO;

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public PlanOp WJcEbo6m0CS;

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Command = 720910u;

	public static bool MatchesBefore(PlanOp op, TeamPet pet)
	{
		if (op.Action == PlanAction.BagSkill)
		{
			int slot = op.Slot;
			if (slot >= 1 && slot <= 6)
			{
				uint value = op.Value;
				if (value != 0 && value <= 65535)
				{
					value = op.Extra;
					if (value != 0 && value <= 65535 && op.Value != op.Extra && op.CatchTime != 0 && pet.CatchTime == op.CatchTime && pet.Species == op.Species && pet.Slot == op.Slot)
					{
						byte skillSlot = op.SkillSlot;
						if (skillSlot >= 1 && skillSlot <= 4 && op.SkillSlot <= pet.Skills.Count)
						{
							return pet.Skills[op.SkillSlot - 1].Id == op.Extra;
						}
					}
				}
			}
		}
		return false;
	}

	public static PlanOp? ReadRequest(byte[] body, IReadOnlyList<TeamPet> team)
	{
		CallbackScope2_0 CS_0024_003C_003E8__locals8 = new CallbackScope2_0();
		CS_0024_003C_003E8__locals8.TKOEbK47rVw = body;
		if (CS_0024_003C_003E8__locals8.TKOEbK47rVw.Length != 8)
		{
			return null;
		}
		CS_0024_003C_003E8__locals8.Ra5EbPK9xJO = BinaryPrimitives.ReadUInt32BigEndian(CS_0024_003C_003E8__locals8.TKOEbK47rVw);
		TeamPet teamPet = team.FirstOrDefault((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals8.TKOEbK47rVw[4] && p.Species == CS_0024_003C_003E8__locals8.Ra5EbPK9xJO);
		byte b = CS_0024_003C_003E8__locals8.TKOEbK47rVw[5];
		bool flag = (object)teamPet == null;
		if (!flag)
		{
			flag = ((b < 1 || b > 4) ? true : false);
		}
		if (flag || b > teamPet.Skills.Count)
		{
			return null;
		}
		PlanOp planOp = new PlanOp(PlanAction.BagSkill, teamPet.Slot, teamPet.Species, BinaryPrimitives.ReadUInt16BigEndian(CS_0024_003C_003E8__locals8.TKOEbK47rVw.AsSpan(6)), teamPet.Skills[b - 1].Id, teamPet.CatchTime, 1, 0u, b, 0);
		if (!MatchesBefore(planOp, teamPet))
		{
			return null;
		}
		return planOp;
	}

	public static byte[] Encode(PlanOp op)
	{
		bool flag = op.Species <= 0;
		if (!flag)
		{
			int slot = op.Slot;
			bool flag2 = ((slot < 1 || slot > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			_ = op.SkillSlot;
		}
		bool flag3 = false;
		if (!flag3)
		{
			if (op.Value > 65535)
			{
			}
			bool flag2 = true;
			flag3 = flag2;
		}
		if (flag3)
		{
			throw new ArgumentException("换技能参数有误");
		}
		byte[] array = new byte[8];
		BinaryPrimitives.WriteUInt32BigEndian(array, (uint)op.Species);
		array[4] = (byte)op.Slot;
		array[5] = op.SkillSlot;
		BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(6), (ushort)op.Value);
		return array;
	}

	public static bool ConfirmsReply(PlanOp op, byte[]? body)
	{
		if (body == null)
		{
			return false;
		}
		try
		{
			CombatReader combatReader = new CombatReader(body);
			int num = ((CombatCodec.ReadReturnCode(combatReader).Code == 0 && combatReader.Remaining == 8 && combatReader.U32() == op.Species && combatReader.U8() == op.Slot && combatReader.U8() == op.SkillSlot && combatReader.U16() == op.Value) ? 1 : 0);
			return (byte)num != 0;
		}
		catch (CombatDecodeException)
		{
			return false;
		}
	}

	public static bool MatchesAfter(PlanOp op, IReadOnlyList<TeamPet> team)
	{
		CallbackScope5_0 CS_0024_003C_003E8__locals12 = new CallbackScope5_0();
		CS_0024_003C_003E8__locals12.WJcEbo6m0CS = op;
		TeamPet teamPet = team.FirstOrDefault((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals12.WJcEbo6m0CS.Slot && p.Species == CS_0024_003C_003E8__locals12.WJcEbo6m0CS.Species && CS_0024_003C_003E8__locals12.WJcEbo6m0CS.CatchTime != 0 && p.CatchTime == CS_0024_003C_003E8__locals12.WJcEbo6m0CS.CatchTime);
		if ((object)teamPet != null)
		{
			byte skillSlot = CS_0024_003C_003E8__locals12.WJcEbo6m0CS.SkillSlot;
			if (skillSlot >= 1 && skillSlot <= 4 && CS_0024_003C_003E8__locals12.WJcEbo6m0CS.SkillSlot <= teamPet.Skills.Count && teamPet.Skills[CS_0024_003C_003E8__locals12.WJcEbo6m0CS.SkillSlot - 1].Id == CS_0024_003C_003E8__locals12.WJcEbo6m0CS.Value)
			{
				if (CS_0024_003C_003E8__locals12.WJcEbo6m0CS.ExpectedSkill != 0)
				{
					return teamPet.Skills.Any((TeamSkill s) => s.Id == CS_0024_003C_003E8__locals12.WJcEbo6m0CS.ExpectedSkill && s.Pp == CS_0024_003C_003E8__locals12.WJcEbo6m0CS.ExpectedPp);
				}
				return true;
			}
		}
		return false;
	}

	static BagSkillWire()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
