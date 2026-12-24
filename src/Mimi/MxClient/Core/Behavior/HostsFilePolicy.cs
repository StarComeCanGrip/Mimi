using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class HostsFilePolicy
{
	public const string Host = "res.17roco.qq.com";

	public const string LegacyLine = "127.0.0.1 res.17roco.qq.com";

	public const string OwnedLine = "127.0.0.1 res.17roco.qq.com # Tianji resource interception";

	public static HostsFileInspection Inspect(byte[] bytes)
	{
		TUNHvE9KHSg(bytes);
		int num = 0;
		List<string> list = new List<string>();
		foreach (var item in pslHvPjy4RP(bytes))
		{
			string text = m9PHvKX7VII(bytes, item.Item1, item.Item2);
			if (mDQHvHPDqQW(text))
			{
				num++;
			}
			else if (GubHv0hGbxu(text))
			{
				list.Add(text);
			}
		}
		return new HostsFileInspection(num, list.ToArray());
	}

	public static byte[] RemoveOwned(byte[] bytes)
	{
		if (Inspect(bytes).OwnedLineCount == 0)
		{
			return bytes;
		}
		using MemoryStream memoryStream = new MemoryStream(bytes.Length);
		int count = (iTCHvuubM3k(bytes) ? 3 : 0);
		memoryStream.Write(bytes, 0, count);
		foreach (var item in pslHvPjy4RP(bytes))
		{
			if (!mDQHvHPDqQW(m9PHvKX7VII(bytes, item.Item1, item.Item2)))
			{
				memoryStream.Write(bytes, item.Item1, item.Item3 - item.Item1);
			}
		}
		return memoryStream.ToArray();
	}

	public static byte[] EnsureOwned(byte[] bytes)
	{
		HostsFileInspection hostsFileInspection = Inspect(bytes);
		if (hostsFileInspection.OtherMappings.Length != 0)
		{
			throw new InvalidOperationException("存在其他资源站映射，未自动覆盖；请查看诊断。");
		}
		if (hostsFileInspection.OwnedLineCount != 0)
		{
			return bytes;
		}
		string text = y39HvGUEbDi(bytes);
		bool flag = bytes.Length > (iTCHvuubM3k(bytes) ? 3 : 0);
		bool flag2 = flag && (bytes[^1] == 13 || bytes[^1] == 10);
		byte[] bytes2 = Encoding.ASCII.GetBytes(((flag && !flag2) ? text : "") + "127.0.0.1 res.17roco.qq.com # Tianji resource interception" + text);
		using MemoryStream memoryStream = new MemoryStream(bytes.Length + bytes2.Length);
		memoryStream.Write(bytes, 0, bytes.Length);
		memoryStream.Write(bytes2, 0, bytes2.Length);
		return memoryStream.ToArray();
	}

	private static bool mDQHvHPDqQW(string P_0)
	{
		string text = P_0.Trim();
		return (text == "127.0.0.1 res.17roco.qq.com" || text == "127.0.0.1 res.17roco.qq.com # Tianji resource interception") ? true : false;
	}

	private static bool GubHv0hGbxu(string P_0)
	{
		int num = P_0.IndexOf('#');
		if (num >= 0)
		{
			P_0 = P_0.Substring(0, num);
		}
		return P_0.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Skip(1).Any((string x) => x.Equals("res.17roco.qq.com", StringComparison.OrdinalIgnoreCase));
	}

	private static void TUNHvE9KHSg(byte[] P_0)
	{
		ArgumentNullException.ThrowIfNull(P_0, "bytes");
		if ((P_0.Length < 2 || ((P_0[0] != byte.MaxValue || P_0[1] != 254) && (P_0[0] != 254 || P_0[1] != byte.MaxValue))) && Array.IndexOf(P_0, (byte)0) < 0)
		{
			return;
		}
		throw new InvalidDataException("hosts编码不受支持，未修改（UTF-16/UTF-32/含NUL）。");
	}

	private static bool iTCHvuubM3k(byte[] P_0)
	{
		if (P_0.Length >= 3 && P_0[0] == 239 && P_0[1] == 187)
		{
			return P_0[2] == 191;
		}
		return false;
	}

	private static string m9PHvKX7VII(byte[] P_0, int P_1, int P_2)
	{
		return Encoding.Latin1.GetString(P_0, P_1, P_2 - P_1);
	}

	private static IEnumerable<(int, int, int)> pslHvPjy4RP(byte[] P_0)
	{
		int num = (iTCHvuubM3k(P_0) ? 3 : 0);
		while (num < P_0.Length)
		{
			int i;
			for (i = num; i < P_0.Length && P_0[i] != 13 && P_0[i] != 10; i++)
			{
			}
			int end = i;
			if (end < P_0.Length && P_0[end] == 13)
			{
				end++;
			}
			if (end < P_0.Length && P_0[end] == 10)
			{
				end++;
			}
			yield return (num, i, end);
			num = end;
		}
	}

	private static string y39HvGUEbDi(byte[] P_0)
	{
		int num;
		if (iTCHvuubM3k(P_0))
		{
			num = 3;
		}
		else
		{
			int num2 = 0;
			num = num2;
		}
		while (true)
		{
			if (num < P_0.Length)
			{
				if (P_0[num] != 13)
				{
					if (P_0[num] == 10)
					{
						return "\n";
					}
					num++;
					continue;
				}
				break;
			}
			return "\r\n";
		}
		if (num + 1 >= P_0.Length || P_0[num + 1] != 10)
		{
			return "\r";
		}
		return "\r\n";
	}

	static HostsFilePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
