using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class BattleChallengeBlacklist
{
	[CompilerGenerated]
	private sealed class CallbackScope11_0
	{
		public uint kyWEENVHMel;

		public CallbackScope11_0()
		{
		}

		static CallbackScope11_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly object o4ngYxBSvNI;

	private static Dictionary<uint, (string, DateTime)>? H7vgYcXxvs1;

	public static string FilePath
	{
		get
		{
			int num = 1;
			string text = default(string);
			while (true)
			{
				switch (num)
				{
				case 989:
					continue;
				case 0:
					break;
				default:
					text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");
					break;
				}
				break;
			}
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
			}
			return Path.Combine(text, "battle_blacklist.txt");
		}
	}

	public static int Count => zlpgYSZgSUI().Count;

	private static Dictionary<uint, (string, DateTime)> zlpgYSZgSUI()
	{
		if (H7vgYcXxvs1 != null)
		{
			return H7vgYcXxvs1;
		}
		Dictionary<uint, (string, DateTime)> dictionary = new Dictionary<uint, (string, DateTime)>();
		try
		{
			if (File.Exists(FilePath))
			{
				string[] array = File.ReadAllLines(FilePath);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (text.Length == 0 || text[0] == '#')
					{
						continue;
					}
					int num3 = text.IndexOfAny(new char[3] { ' ', '\t', '#' });
					if (uint.TryParse((num3 < 0) ? text : text.Substring(0, num3), out var result) && result != 0)
					{
						uint key = result;
						object item;
						if (num3 >= 0)
						{
							string text2 = text;
							int num4 = num3 + 1;
							item = text2.Substring(num4, text2.Length - num4).Trim().TrimStart('#')
								.Trim();
						}
						else
						{
							item = "";
						}
						dictionary[key] = ((string)item, DateTime.Now);
					}
				}
			}
		}
		catch
		{
		}
		return H7vgYcXxvs1 = dictionary;
	}

	public static bool Contains(uint uin)
	{
		if (uin != 0)
		{
			return zlpgYSZgSUI().ContainsKey(uin);
		}
		return false;
	}

	public static void Add(uint uin, string reason)
	{
		if (uin == 0)
		{
			return;
		}
		lock (o4ngYxBSvNI)
		{
			Dictionary<uint, (string, DateTime)> dictionary = zlpgYSZgSUI();
			dictionary[uin] = (reason, DateTime.Now);
			try
			{
				List<string> list = new List<string> { "# 卡加载黑名单：uin 原因（奶龙自动维护，可手动删行）" };
				foreach (KeyValuePair<uint, (string, DateTime)> item in dictionary.OrderByDescending<KeyValuePair<uint, (string, DateTime)>, DateTime>((KeyValuePair<uint, (string Reason, DateTime At)> k) => k.Value.At))
				{
					list.Add($"{item.Key} {item.Value.Item2:yyyy-MM-dd HH:mm} {item.Value.Item1}");
				}
				File.WriteAllLines(FilePath, list);
			}
			catch
			{
			}
		}
	}

	public static (uint Uin, string Reason, DateTime At)[] List()
	{
		return (from kv in zlpgYSZgSUI()
			orderby kv.Value.Item2 descending
			select (kv.Key, kv.Value.Item1, kv.Value.Item2)).ToArray();
	}

	public static bool Save(IEnumerable<(uint Uin, string Reason, DateTime At)> rows)
	{
		try
		{
			lock (o4ngYxBSvNI)
			{
				List<string> list = new List<string> { "# 卡加载黑名单：uin 原因（奶龙自动维护，可手动删行）" };
				foreach (var (value, value2, value3) in rows.Where<(uint, string, DateTime)>(((uint Uin, string Reason, DateTime At) r) => r.Uin != 0))
				{
					list.Add($"{value} {value3:yyyy-MM-dd HH:mm} {value2}");
				}
				File.WriteAllLines(FilePath, list);
				H7vgYcXxvs1 = null;
				return true;
			}
		}
		catch
		{
			return false;
		}
	}

	public static void Remove(uint uin)
	{
		CallbackScope11_0 CS_0024_003C_003E8__locals2 = new CallbackScope11_0();
		CS_0024_003C_003E8__locals2.kyWEENVHMel = uin;
		Save((from r in List()
			where r.Uin != CS_0024_003C_003E8__locals2.kyWEENVHMel
			select r).ToArray());
	}

	public static string[] Snapshot()
	{
		return (from k in zlpgYSZgSUI()
			orderby k.Value.Item2 descending
			select k).Select<KeyValuePair<uint, (string, DateTime)>, string>(delegate(KeyValuePair<uint, (string Reason, DateTime At)> kv)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(kv.Key);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted(kv.Value.At, "MM-dd HH:mm");
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted(kv.Value.Reason);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}).ToArray();
	}

	static BattleChallengeBlacklist()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		o4ngYxBSvNI = new object();
	}
}
