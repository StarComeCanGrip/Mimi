using System;
using System.Collections.Generic;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class TeamSnapshotCodec
{
	public const int EntrySize = 96;

	public const int SkillOffset = 72;

	public const int SkillSize = 4;

	public const int SpeciesOffset = 23;

	public const int LevelOffset = 25;

	public const int SkillCountOffset = 71;

	public const int CatchTimeOffset = 32;

	private static uint ndQHOhZtURl(byte[] P_0, int P_1)
	{
		if (P_1 >= 0 && P_1 + 4 <= P_0.Length)
		{
			uint num = (uint)((P_0[P_1] << 24) | (P_0[P_1 + 1] << 16) | (P_0[P_1 + 2] << 8) | P_0[P_1 + 3]);
			if (num >= 1104537600 && num <= 4102444800u)
			{
				return num;
			}
			return 0u;
		}
		return 0u;
	}

	public static List<TeamPet> Parse(byte[] body)
	{
		if (V1NHONjQOdJ(body, out var P_, out var P_2) && P_ != 0)
		{
			List<TeamPet> list = new List<TeamPet>(P_);
			int num = 0;
			while (true)
			{
				if (num < P_)
				{
					int P_3;
					TeamPet teamPet = RP3HOXwbZZd(body, P_2, num + 1, out P_3);
					if ((object)teamPet == null)
					{
						break;
					}
					list.Add(teamPet);
					P_2 += P_3;
					num++;
					continue;
				}
				return list;
			}
			return new List<TeamPet>();
		}
		return new List<TeamPet>();
	}

	internal static TeamPet? RP3HOXwbZZd(byte[] P_0, int P_1, int P_2, out int P_3)
	{
		P_3 = 0;
		if (P_1 < 0 || P_0.Length - P_1 < 80)
		{
			return null;
		}
		int num = cO2HORKC2yw(P_0, P_1 + 23);
		int num2 = P_0[P_1 + 25];
		int num3 = cO2HORKC2yw(P_0, P_1 + 71 - 1);
		P_3 = 80 + num3 * 4;
		bool flag = num == 0;
		if (!flag)
		{
			bool flag2 = ((num2 < 1 || num2 > 100) ? true : false);
			flag = flag2;
		}
		if (!flag && num3 <= 4 && P_0.Length - P_1 >= P_3)
		{
			List<TeamSkill> list = new List<TeamSkill>(num3);
			for (int i = 0; i < num3; i++)
			{
				int num4 = P_1 + 72 + i * 4;
				ushort num5 = cO2HORKC2yw(P_0, num4);
				if (num5 > 0)
				{
					list.Add(new TeamSkill(num5, P_0[num4 + 2]));
				}
			}
			Span<byte> span = P_0.AsSpan(P_1 + 58, 6);
			ushort[] array = Array.Empty<ushort>();
			if (span.IndexOfAnyExceptInRange<byte>(0, 31) < 0)
			{
				array = new ushort[6];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = span[j];
				}
			}
			ushort num6 = cO2HORKC2yw(P_0, P_1 + 44);
			byte b = P_0[P_1 + 30];
			return new TeamPet(P_2, num, num2, list, ndQHOhZtURl(P_0, P_1 + 32))
			{
				Talents = array,
				EffortAvailable = cO2HORKC2yw(P_0, P_1),
				Efforts = P_0.AsSpan(P_1 + 64, 6).ToArray(),
				NatureId = ((b >= 1 && b <= 25) ? new byte?(b) : ((byte?)null)),
				BagHp = ((num6 > 0) ? new ushort?(cO2HORKC2yw(P_0, P_1 + 56)) : ((ushort?)null)),
				BagMaxHp = ((num6 > 0) ? new ushort?(num6) : ((ushort?)null)),
				PanelAttack = ((num6 > 0) ? DfUHOQIqdap(P_0, P_1 + 46) : ((ushort?)null)),
				PanelDefense = ((num6 > 0) ? DfUHOQIqdap(P_0, P_1 + 46 + 2) : ((ushort?)null)),
				PanelMagic = ((num6 > 0) ? DfUHOQIqdap(P_0, P_1 + 46 + 4) : ((ushort?)null)),
				PanelMagicDefense = ((num6 > 0) ? DfUHOQIqdap(P_0, P_1 + 46 + 6) : ((ushort?)null)),
				PanelSpeed = ((num6 > 0) ? DfUHOQIqdap(P_0, P_1 + 46 + 8) : ((ushort?)null))
			};
		}
		return null;
	}

	public static bool IsEmptySnapshot(byte[] body)
	{
		if (V1NHONjQOdJ(body, out var P_, out var _))
		{
			return P_ == 0;
		}
		return false;
	}

	private static ushort cO2HORKC2yw(byte[] P_0, int P_1)
	{
		return (ushort)((P_0[P_1] << 8) | P_0[P_1 + 1]);
	}

	private static ushort? DfUHOQIqdap(byte[] P_0, int P_1)
	{
		ushort num = cO2HORKC2yw(P_0, P_1);
		if (num <= 0)
		{
			return null;
		}
		return num;
	}

	private static bool V1NHONjQOdJ(byte[]? P_0, out int P_1, out int P_2)
	{
		P_1 = (P_2 = 0);
		if (P_0 != null && P_0.Length >= 9)
		{
			try
			{
				CombatReader combatReader = new CombatReader(P_0);
				if (CombatCodec.ReadReturnCode(combatReader).Code == 0)
				{
					combatReader.U8();
					P_1 = combatReader.U16();
					P_2 = combatReader.Position;
					return P_1 <= 6;
				}
				return false;
			}
			catch (CombatDecodeException)
			{
				return false;
			}
		}
		return false;
	}

	static TeamSnapshotCodec()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
