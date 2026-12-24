using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RecruitWire
{
	public const uint CmdChatUp = 205913u;

	public const uint CmdChatDown = 205914u;

	public const string Tag = "[Tianji]BP-";

	public static byte[] ChatBody(uint toQq, string text)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(text);
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.WriteByte(8);
		J1oHGOypWS3(memoryStream, toQq);
		memoryStream.WriteByte(18);
		J1oHGOypWS3(memoryStream, (ulong)bytes.Length);
		memoryStream.Write(bytes);
		return memoryStream.ToArray();
	}

	public static bool TryParseChat(byte[] body, out uint fromQq, out string nick, out string text)
	{
		fromQq = 0u;
		nick = "";
		text = "";
		List<(int, ulong, byte[])> list = k36HGLTSvnx(body);
		if (list != null)
		{
			foreach (var (num2, num3, array) in list)
			{
				if (num2 != 1 || array != null)
				{
					if (num2 == 2)
					{
						if (array != null)
						{
							nick = fCLHGDowf1b(array);
							continue;
						}
					}
					if (num2 == 4 && array != null)
					{
						text = Encoding.ASCII.GetString(array);
					}
				}
				else
				{
					fromQq = (uint)num3;
				}
			}
			if (fromQq != 0)
			{
				return text.Length > 0;
			}
			return false;
		}
		return false;
	}

	public static bool TryParseAck(byte[] body, out bool ok, out string reason)
	{
		ok = false;
		reason = "";
		List<(int, ulong, byte[])> list = k36HGLTSvnx(body);
		if (list == null)
		{
			return false;
		}
		bool flag = false;
		long num2 = 0L;
		foreach (var (num3, num4, array) in list)
		{
			if (num3 == 2)
			{
			}
			if (num3 != 1 || array == null)
			{
				continue;
			}
			List<(int, ulong, byte[])> list2 = k36HGLTSvnx(array);
			if (list2 == null)
			{
				return false;
			}
			flag = true;
			foreach (var (num6, num7, array2) in list2)
			{
				if (num6 == 1 && array2 == null)
				{
					num2 = (long)num7;
				}
				else
				{
					if (num6 != 2)
					{
						continue;
					}
					if (array2 != null)
					{
						if (array2.Length > 0)
						{
							reason = fCLHGDowf1b(array2);
						}
						else
						{
						}
					}
				}
			}
		}
		if (flag)
		{
			ok = num2 == 0;
			return true;
		}
		return false;
	}

	public static bool IsOurs(string text)
	{
		return text.StartsWith("[Tianji]BP-", StringComparison.Ordinal);
	}

	public static bool BodyHasTag(byte[] body)
	{
		byte[] bytes = Encoding.ASCII.GetBytes("[Tianji]BP-");
		return body.AsSpan().IndexOf(bytes) >= 0;
	}

	private static List<(int, ulong, byte[]?)>? k36HGLTSvnx(byte[] P_0)
	{
		List<(int, ulong, byte[])> list = new List<(int, ulong, byte[])>();
		int num = 0;
		while (num < P_0.Length)
		{
			if (!e5BHG86GyUE(P_0, ref num, out var num3))
			{
				return null;
			}
			int item = (int)(num3 >> 3);
			switch ((int)(num3 & 7))
			{
			case 2:
			{
				if (!e5BHG86GyUE(P_0, ref num, out var num4) || num4 > (ulong)(P_0.Length - num))
				{
					return null;
				}
				list.Add((item, 0uL, P_0.AsSpan(num, (int)num4).ToArray()));
				num += (int)num4;
				break;
			}
			case 0:
			{
				if (!e5BHG86GyUE(P_0, ref num, out var item2))
				{
					return null;
				}
				list.Add((item, item2, null));
				break;
			}
			default:
				return null;
			}
		}
		return list;
	}

	private static bool e5BHG86GyUE(byte[] P_0, ref int P_1, out ulong P_2)
	{
		int num = 5;
		int num3 = default(int);
		byte b = default(byte);
		while (true)
		{
			P_2 = 0uL;
			int num2 = 4;
			while (true)
			{
				num = num2;
				while (true)
				{
					switch (num)
					{
					case 993:
						break;
					case 5:
						goto end_IL_0007;
					case 4:
						num3 = 0;
						goto IL_0034;
					case 0:
						if (P_1 >= P_0.Length)
						{
							goto IL_006c;
						}
						b = P_0[P_1++];
						P_2 |= (ulong)((long)(b & 0x7F) << num3);
						goto default;
					case 3:
						return true;
					default:
						if ((b & 0x80) != 0)
						{
							num3 += 7;
							goto IL_0034;
						}
						goto IL_0081;
					case 1:
					case 12:
						{
							return false;
						}
						IL_0034:
						if (num3 < 64)
						{
							goto case 0;
						}
						goto case 1;
					}
					continue;
					end_IL_0007:
					break;
				}
				break;
				IL_0081:
				num2 = 3;
				continue;
				IL_006c:
				num2 = 12;
			}
		}
	}

	private static void J1oHGOypWS3(Stream P_0, ulong P_1)
	{
		while (P_1 >= 128)
		{
			P_0.WriteByte((byte)(P_1 | 0x80));
			P_1 >>= 7;
		}
		P_0.WriteByte((byte)P_1);
	}

	private static string fCLHGDowf1b(byte[] P_0)
	{
		try
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
			return Encoding.GetEncoding(936).GetString(P_0);
		}
		catch
		{
			return Encoding.UTF8.GetString(P_0);
		}
	}

	static RecruitWire()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
