using System;
using System.Buffers.Binary;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Diagnostics;

namespace MxClient.Core.Diagnostics;

internal static class BattleActionRequestDiagnostics
{
	private static long cR4gMUAUKUs;

	private static bool nC2gMBBA1cZ(uint P_0)
	{
		if (P_0 <= 720902)
		{
			if (P_0 - 720897 > 2 && P_0 != 720902)
			{
				goto IL_0006;
			}
		}
		else if (P_0 != 722201)
		{
			if (P_0 != 722514 && P_0 != 722542)
			{
				goto IL_0006;
			}
		}
		return true;
		IL_0006:
		return false;
	}

	internal static void oZGgMjYYeEX(Adf.Frame P_0)
	{
		if (!ExceptionDiagnostics.XdngxwFs8pH())
		{
			return;
		}
		Adf.Head head = P_0.Head;
		if (!nC2gMBBA1cZ(head.CmdId))
		{
			return;
		}
		try
		{
			bool flag = P_0.Head.CmdId == 720899 && P_0.Body.Length >= 6;
			ExceptionDiagnostics.neggxWHy6IB("battle_action_request", ExceptionDiagnostics.SFPgxqJyY4E(("operation", Interlocked.Increment(ref cR4gMUAUKUs)), ("origin", "flash_iat"), ("phase", "before_native_send"), ("command", P_0.Head.CmdId), ("serial", P_0.Head.Serial), ("type", flag ? new int?(P_0.Body[0]) : ((int?)null)), ("index", flag ? new int?(P_0.Body[1]) : ((int?)null)), ("value", flag ? new uint?(BinaryPrimitives.ReadUInt32BigEndian(P_0.Body.AsSpan(2))) : ((uint?)null))));
		}
		catch
		{
		}
	}

	internal static void Hg4gMZpdYEV(byte[] P_0, int P_1, string P_2)
	{
		if (!ExceptionDiagnostics.XdngxwFs8pH())
		{
			return;
		}
		try
		{
			long num2 = Interlocked.Increment(ref cR4gMUAUKUs);
			int num3 = 0;
			int num4 = 0;
			while (num3 + 20 <= P_0.Length)
			{
				Span<byte> span = P_0.AsSpan(num3);
				if (span[0] != 149 || span[1] != 39)
				{
					break;
				}
				ref Span<byte> reference = ref span;
				int num6 = 20 + BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(18, reference.Length - 18));
				if (num6 > span.Length)
				{
					break;
				}
				reference = ref span;
				uint num7 = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(4, reference.Length - 4));
				if (nC2gMBBA1cZ(num7))
				{
					bool flag = num7 == 720899 && num6 >= 26;
					int num8 = Math.Clamp(P_1 - num3, 0, num6);
					(string, object)[] obj = new(string, object)[11]
					{
						("operation", num2),
						("origin", P_2),
						("ordinal", num4),
						("command", num7),
						default((string, object)),
						default((string, object)),
						default((string, object)),
						default((string, object)),
						default((string, object)),
						default((string, object)),
						default((string, object))
					};
					reference = ref span;
					obj[4] = ("serial", BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(12, reference.Length - 12)));
					obj[5] = ("requestedBytes", num6);
					obj[6] = ("writtenBytes", num8);
					obj[7] = ("complete", num8 == num6);
					obj[8] = ("type", flag ? new int?(span[20]) : ((int?)null));
					obj[9] = ("index", flag ? new int?(span[21]) : ((int?)null));
					uint? num9;
					if (!flag)
					{
						num9 = null;
					}
					else
					{
						reference = ref span;
						num9 = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(22, reference.Length - 22));
					}
					obj[10] = ("value", num9);
					ExceptionDiagnostics.neggxWHy6IB("battle_action_write", ExceptionDiagnostics.SFPgxqJyY4E(obj));
				}
				num3 += num6;
				num4++;
			}
		}
		catch
		{
		}
	}

	static BattleActionRequestDiagnostics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
