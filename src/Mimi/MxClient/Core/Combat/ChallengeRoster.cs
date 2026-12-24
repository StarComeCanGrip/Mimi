using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class ChallengeRoster
{
	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public Dictionary<uint, string> s5AEKJvMqsA;

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope19_0
	{
		public List<string> ixJEKdy0hpC;
	}

	private static readonly object XL6g3H8haKZ;

	private static HashSet<uint> K1mg30QBWAn;

	private static HashSet<uint> kwlg3EYEGfs;

	private static HashSet<uint> Ijvg3uWB2i0;

	private static DateTime FPHg3KAVRB2;

	public static readonly string[] Sections;

	public static string FilePath
	{
		get
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
			}
			return Path.Combine(text, "challenge_roster.ini");
		}
	}

	public static bool Enabled
	{
		get
		{
			wvyg3bMlwVJ();
			if (K1mg30QBWAn.Count + Ijvg3uWB2i0.Count <= 0)
			{
				return kwlg3EYEGfs.Count > 0;
			}
			return true;
		}
	}

	public static int SelfCount
	{
		get
		{
			wvyg3bMlwVJ();
			return K1mg30QBWAn.Count;
		}
	}

	public static int MoleCount
	{
		get
		{
			wvyg3bMlwVJ();
			return kwlg3EYEGfs.Count;
		}
	}

	public static int AlternateCount
	{
		get
		{
			wvyg3bMlwVJ();
			return Ijvg3uWB2i0.Count;
		}
	}

	private static void wvyg3bMlwVJ()
	{
		try
		{
			FileInfo fileInfo = new FileInfo(FilePath);
			DateTime dateTime = (fileInfo.Exists ? fileInfo.LastWriteTimeUtc : DateTime.MinValue);
			lock (XL6g3H8haKZ)
			{
				if (FPHg3KAVRB2 == dateTime)
				{
					return;
				}
				FPHg3KAVRB2 = dateTime;
				HashSet<uint> hashSet = new HashSet<uint>();
				HashSet<uint> hashSet2 = new HashSet<uint>();
				HashSet<uint> hashSet3 = new HashSet<uint>();
				if (!fileInfo.Exists)
				{
					try
					{
						File.WriteAllLines(FilePath, new string[9] { "# 挑战判定名单：决定自由对战要不要接这个人的邀请", "# [self]      自己人（必接）", "# [alternate] 替补（必接）", "# [mole]      内鬼（必拒）", "# 其余一律按「路人」处理（拒）。三段全空 = 不启用判定。", "# 每行一个 uin，空格后可以写备注；也可以在「挑战名单」窗口里改", "[self]", "[alternate]", "[mole]" });
					}
					catch
					{
					}
				}
				if (fileInfo.Exists)
				{
					HashSet<uint> hashSet4 = hashSet;
					string[] array = File.ReadAllLines(FilePath);
					for (int i = 0; i < array.Length; i++)
					{
						string text = array[i].Trim();
						if (text.Length == 0)
						{
							continue;
						}
						if (text[0] != '[')
						{
							if (text[0] != '#' && text[0] != ';')
							{
								int num = text.IndexOfAny(new char[4] { ' ', '\t', '#', ',' });
								if (uint.TryParse((num < 0) ? text : text.Substring(0, num), out var result) && result != 0)
								{
									hashSet4.Add(result);
								}
							}
							continue;
						}
						HashSet<uint> hashSet5;
						switch (text.Trim('[', ']', ' ').ToLowerInvariant())
						{
						default:
							hashSet5 = hashSet;
							break;
						case "mole":
						case "内鬼":
							hashSet5 = hashSet2;
							break;
						case "alternate":
						case "替补":
							hashSet5 = hashSet3;
							break;
						}
						hashSet4 = hashSet5;
					}
				}
				K1mg30QBWAn = hashSet;
				kwlg3EYEGfs = hashSet2;
				Ijvg3uWB2i0 = hashSet3;
			}
		}
		catch
		{
		}
	}

	private static string uNgg3y1IID7(string P_0)
	{
		switch (P_0?.Trim().ToLowerInvariant())
		{
		default:
			return "self";
		case "mole":
		case "内鬼":
			return "mole";
		case "alternate":
		case "替补":
			return "alternate";
		}
	}

	public static (uint Uin, string Note)[] List(string section)
	{
		CallbackScope18_0 CS_0024_003C_003E8__locals3 = new CallbackScope18_0();
		wvyg3bMlwVJ();
		string text = uNgg3y1IID7(section);
		HashSet<uint> source = ((text == "mole") ? kwlg3EYEGfs : ((text == "alternate") ? Ijvg3uWB2i0 : K1mg30QBWAn));
		CS_0024_003C_003E8__locals3.s5AEKJvMqsA = new Dictionary<uint, string>();
		try
		{
			if (File.Exists(FilePath))
			{
				string[] array = File.ReadAllLines(FilePath);
				for (int i = 0; i < array.Length; i++)
				{
					string text2 = array[i].Trim();
					bool flag = text2.Length == 0;
					if (!flag)
					{
						char c = text2[0];
						bool flag2 = ((c == '#' || c == ';' || c == '[') ? true : false);
						flag = flag2;
					}
					if (!flag)
					{
						int num = text2.IndexOfAny(new char[4] { ' ', '\t', ',', '#' });
						if (num >= 0 && uint.TryParse(text2.Substring(0, num), out var result))
						{
							Dictionary<uint, string> dictionary = CS_0024_003C_003E8__locals3.s5AEKJvMqsA;
							uint key = result;
							string text3 = text2;
							int num2 = num + 1;
							dictionary[key] = text3.Substring(num2, text3.Length - num2).Trim().TrimStart('#')
								.Trim();
						}
					}
				}
			}
		}
		catch
		{
		}
		return (from u in source
			orderby u
			select (u: u, CS_0024_003C_003E8__locals3.s5AEKJvMqsA.TryGetValue(u, out var value) ? value : "")).ToArray();
	}

	public static bool Save((uint Uin, string Note)[] self, (uint Uin, string Note)[] alternate, (uint Uin, string Note)[] mole)
	{
		try
		{
			CallbackScope19_0 P_ = new CallbackScope19_0
			{
				ixJEKdy0hpC = new List<string> { "# 挑战判定名单：决定自由对战要不要接这个人的邀请", "# [self]      自己人（必接）", "# [alternate] 替补（必接）", "# [mole]      内鬼（必拒）", "# 其余一律按「路人」处理（拒）。三段全空 = 不启用判定。", "# 每行一个 uin，空格后可以写备注" }
			};
			rRvg3gtPo5h("[self]", self, ref P_);
			rRvg3gtPo5h("[alternate]", alternate, ref P_);
			rRvg3gtPo5h("[mole]", mole, ref P_);
			File.WriteAllLines(FilePath, P_.ixJEKdy0hpC);
			FPHg3KAVRB2 = DateTime.MinValue;
			wvyg3bMlwVJ();
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static string Verdict(uint uin)
	{
		wvyg3bMlwVJ();
		if (!Enabled)
		{
			return "disabled";
		}
		if (kwlg3EYEGfs.Contains(uin))
		{
			return "mole";
		}
		if (!K1mg30QBWAn.Contains(uin) && !Ijvg3uWB2i0.Contains(uin))
		{
			return "passerby";
		}
		return "self";
	}

	static ChallengeRoster()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		XL6g3H8haKZ = new object();
		K1mg30QBWAn = new HashSet<uint>();
		kwlg3EYEGfs = new HashSet<uint>();
		Ijvg3uWB2i0 = new HashSet<uint>();
		FPHg3KAVRB2 = DateTime.MinValue;
		Sections = new string[3] { "self", "alternate", "mole" };
	}

	[CompilerGenerated]
	internal static void rRvg3gtPo5h(string P_0, (uint, string)[] rows, ref CallbackScope19_0 P_2)
	{
		P_2.ixJEKdy0hpC.Add("");
		P_2.ixJEKdy0hpC.Add(P_0);
		foreach (var (value, value2) in from r in rows
			where r.Item1 != 0
			orderby r.Item1
			select r)
		{
			P_2.ixJEKdy0hpC.Add(string.IsNullOrWhiteSpace(value2) ? value.ToString() : $"{value} {value2}");
		}
	}
}
