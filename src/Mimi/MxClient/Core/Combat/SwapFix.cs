using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class SwapFix
{
	public const uint CmdAction = 720899u;

	public static bool MatchesConnection(SwapFixView? view, uint account, long connection, bool replay)
	{
		if (!replay && (object)view != null && view.Account != 0 && view.BattleStartedAt > 0 && view.Generation > 0 && account == view.Account && connection != 0L && connection != -1)
		{
			return connection == view.Connection;
		}
		return false;
	}

	public static bool MatchesRoster(SwapFixView? view, IReadOnlyList<SpiritState> spirits, uint account, long connection, long startedAt, int generation)
	{
		if ((object)view != null && MatchesConnection(view, account, connection, replay: false) && view.BattleStartedAt == startedAt && view.Generation == generation)
		{
			foreach (SpiritState spirit in spirits)
			{
				if (spirit.Index > 0 && spirit.Index < view.Skills.Length && spirit.SkillIds.AsSpan().SequenceEqual(view.Skills[spirit.Index]))
				{
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool TryPatch(Span<byte> data, SwapFixView? view, long now, out SwapFixHit hit, Action<SwapFixHit>? observe = null)
	{
		SwapFixHit hit2 = default(SwapFixHit);
		hit = default(SwapFixHit);
		bool flag = (object)view == null;
		if (!flag)
		{
			int active = view.Active;
			bool flag2 = ((active < 1 || active > 6) ? true : false);
			flag = flag2;
		}
		if (flag || view.Account == 0)
		{
			return false;
		}
		int num;
		for (int i = 0; i < data.Length; i += num)
		{
			if (data.Length - i >= 20 && data[i] == 149 && data[i + 1] == 39)
			{
				ref Span<byte> reference = ref data;
				int active = i + 18;
				num = 20 + BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(active, reference.Length - active));
				if (num > data.Length - i)
				{
					return false;
				}
				continue;
			}
			return false;
		}
		bool result = false;
		int num2;
		for (int j = 0; j + 20 <= data.Length; j += 20 + num2)
		{
			ref Span<byte> reference = ref data;
			int active = j + 18;
			num2 = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(active, reference.Length - active));
			if (j + 20 + num2 > data.Length)
			{
				break;
			}
			reference = ref data;
			active = j + 4;
			if (BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(active, reference.Length - active)) != 720899 || num2 != 6)
			{
				continue;
			}
			reference = ref data;
			active = j + 8;
			if (BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(active, reference.Length - active)) == view.Account && PatchBody(data.Slice(j + 20, num2), view, out hit2))
			{
				hit = hit2;
				result = true;
				try
				{
					observe?.Invoke(hit2);
				}
				catch
				{
				}
			}
		}
		return result;
	}

	public static bool PatchBody(Span<byte> body, SwapFixView view, out SwapFixHit hit)
	{
		hit = default(SwapFixHit);
		bool flag = body.Length != 6;
		if (!flag)
		{
			int active = view.Active;
			bool flag2 = ((active < 1 || active > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			int num = body[0];
			int num2 = body[1];
			if ((num2 >= 1 && num2 <= 6) || 1 == 0)
			{
				if (num2 != view.Active)
				{
					uint num3 = BinaryPrimitives.ReadUInt32BigEndian(body.Slice(2, body.Length - 2));
					switch (num)
					{
					default:
						return false;
					case 2:
						flag = ((num3 < 1 || num3 > 6) ? true : false);
						if (!flag && num3 != (uint)view.Active)
						{
							goto IL_01ad;
						}
						return false;
					case 1:
						{
							ushort[] array = lTZH8zIf2gi(view, view.Active);
							if (array != null && num3 <= 65535 && array.Contains((ushort)num3))
							{
								goto IL_01ad;
							}
							break;
						}
						IL_01ad:
						body[1] = (byte)view.Active;
						hit = new SwapFixHit(num, num2, view.Active, num3, num3);
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static ushort[]? lTZH8zIf2gi(SwapFixView P_0, int P_1)
	{
		if (P_1 > 0 && P_1 < P_0.Skills.Length)
		{
			ushort[] array = P_0.Skills[P_1];
			if (array != null && array.Length != 0)
			{
				return array;
			}
		}
		return null;
	}

	static SwapFix()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
