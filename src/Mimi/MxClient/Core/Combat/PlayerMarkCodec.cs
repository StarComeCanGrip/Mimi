using System.Collections.Generic;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class PlayerMarkCodec
{
	public const uint TRoleList = 196611u;

	public const uint TRoleEnter = 196621u;

	public const uint TUserDetail = 196629u;

	public static PlayerProfile? DecodeUserDetail(byte[] body)
	{
		CombatReader combatReader = new CombatReader(body);
		if (CombatCodec.ReadReturnCode(combatReader).Code != 0)
		{
			return null;
		}
		uint uin = combatReader.U32();
		string nickname = yviHKfjaNqW(combatReader, 16);
		uint birthTime = combatReader.U32();
		ushort level = combatReader.U16();
		combatReader.Skip(12);
		uint stamina = combatReader.U32();
		uint wisdom = combatReader.U32();
		uint charm = combatReader.U32();
		combatReader.Skip(4);
		combatReader.Skip(2);
		combatReader.Skip(36);
		combatReader.Skip(3);
		combatReader.Skip(12);
		combatReader.Skip(24);
		combatReader.Skip(1);
		combatReader.Skip(2);
		byte trainerLevel = combatReader.U8();
		uint trainerExp = combatReader.U32();
		byte titleId = combatReader.U8();
		byte titleLevel = combatReader.U8();
		combatReader.Skip(8);
		combatReader.Skip(4);
		uint guardianPetId = combatReader.U32();
		uint guardianPetLevel = combatReader.U32();
		combatReader.Skip(12);
		combatReader.Skip(3);
		combatReader.Skip(4);
		byte ladderLevel = combatReader.U8();
		if (combatReader.Remaining >= 8)
		{
			combatReader.Skip(8);
		}
		if (combatReader.Remaining >= 1)
		{
			combatReader.Skip(1);
			if (combatReader.Remaining >= 116)
			{
				combatReader.Skip(116);
			}
		}
		return new PlayerProfile
		{
			Uin = uin,
			Nickname = nickname,
			Level = level,
			TrainerLevel = trainerLevel,
			TrainerExp = trainerExp,
			LadderLevel = ladderLevel,
			GuardianPetId = guardianPetId,
			GuardianPetLevel = guardianPetLevel,
			Details = new PlayerRoleDetails(birthTime, stamina, wisdom, charm, titleId, titleLevel),
			Source = "0x030015",
			Bytes = combatReader.Position
		};
	}

	public static PlayerProfile? DecodeRoleData(byte[] body)
	{
		return zl2HK1WbB61(new CombatReader(body));
	}

	public static List<PlayerProfile> DecodeRoleList(byte[] body)
	{
		List<PlayerProfile> list = new List<PlayerProfile>();
		if (body.Length < 10)
		{
			return list;
		}
		CombatReader combatReader = new CombatReader(body);
		combatReader.Skip(8);
		int num2 = combatReader.U16();
		int i = 0;
		for (; i < num2; i++)
		{
			if (combatReader.Remaining < 181)
			{
				break;
			}
			PlayerProfile playerProfile = zl2HK1WbB61(combatReader);
			if (playerProfile == null)
			{
				continue;
			}
			list.Add(playerProfile);
		}
		return list;
	}

	private static PlayerProfile zl2HK1WbB61(CombatReader P_0)
	{
		uint uin = P_0.U32();
		string nickname = yviHKfjaNqW(P_0, 16);
		ushort level = P_0.U16();
		P_0.Skip(76);
		byte trainerLevel = P_0.U8();
		uint trainerExp = P_0.U32();
		P_0.Skip(2);
		P_0.Skip(8);
		uint guardianPetId = P_0.U32();
		uint guardianPetLevel = P_0.U32();
		if (P_0.Remaining >= 60)
		{
			P_0.Skip(60);
		}
		return new PlayerProfile
		{
			Uin = uin,
			Nickname = nickname,
			Level = level,
			TrainerLevel = trainerLevel,
			TrainerExp = trainerExp,
			GuardianPetId = guardianPetId,
			GuardianPetLevel = guardianPetLevel,
			Source = "0x03000D",
			Bytes = P_0.Position
		};
	}

	private static string yviHKfjaNqW(CombatReader P_0, int P_1)
	{
		return CombatText.Decode(P_0.Bytes(P_1)).TrimEnd('\0');
	}

	static PlayerMarkCodec()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
