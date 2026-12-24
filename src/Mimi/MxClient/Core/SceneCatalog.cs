using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;


namespace MxClient.Core;

public static class SceneCatalog
{
	[CompilerGenerated]
	private sealed class CallbackScope15_0
	{
		public int P6A0VG4b9ls;

		public CallbackScope15_0()
		{
		}

		static CallbackScope15_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public int ASg0VoR5V07;

		public CallbackScope7_0()
		{
		}

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Dictionary<int, (int, string)> SEQyj26mkTy;

	private static readonly Dictionary<int, List<(int, string)>> SjPyj9QZWi2;

	private static readonly Dictionary<(int, int), string> QcYyjkaTUH8;

	[CompilerGenerated]
	private static bool sNvyjpKpLxV;

	public static bool Loaded
	{
		[CompilerGenerated]
		get
		{
			return sNvyjpKpLxV;
		}
		[CompilerGenerated]
		private set
		{
			sNvyjpKpLxV = value;
		}
	}

	public static void Load(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return;
			}
			foreach (Match item in Regex.Matches(File.ReadAllText(path), "<SceneDes\\b[^>]*>"))
			{
				CallbackScope7_0 CS_0024_003C_003E8__locals6 = new CallbackScope7_0();
				string value = item.Value;
				string text = TCOyjQ6TDnO(value, "id");
				string text2 = TCOyjQ6TDnO(value, "sceneVer");
				string text3 = TCOyjQ6TDnO(value, "name");
				if (text != null && text2 != null && int.TryParse(text, out var result) && int.TryParse(text2, out CS_0024_003C_003E8__locals6.ASg0VoR5V07))
				{
					if (!SEQyj26mkTy.TryGetValue(result, out (int, string) value2) || CS_0024_003C_003E8__locals6.ASg0VoR5V07 > value2.Item1)
					{
						SEQyj26mkTy[result] = (CS_0024_003C_003E8__locals6.ASg0VoR5V07, text3 ?? "");
					}
					if (!SjPyj9QZWi2.TryGetValue(result, out List<(int, string)> value3))
					{
						value3 = new List<(int, string)>();
						SjPyj9QZWi2[result] = value3;
					}
					if (!value3.Exists(((int Ver, string Name) x) => x.Ver == CS_0024_003C_003E8__locals6.ASg0VoR5V07))
					{
						value3.Add((CS_0024_003C_003E8__locals6.ASg0VoR5V07, text3 ?? ""));
					}
					value3.Sort(((int Ver, string Name) a, (int Ver, string Name) b) => a.Ver.CompareTo(b.Ver));
					string text4 = TCOyjQ6TDnO(value, "bgMusic");
					if (text4 != null && text4.Length > 0)
					{
						QcYyjkaTUH8[(result, CS_0024_003C_003E8__locals6.ASg0VoR5V07)] = text4;
					}
				}
			}
			Loaded = SEQyj26mkTy.Count > 0;
		}
		catch
		{
		}
	}

	private static string? TCOyjQ6TDnO(string P_0, string P_1)
	{
		Match match = Regex.Match(P_0, P_1 + "=\"([^\"]*)\"");
		if (!match.Success)
		{
			return null;
		}
		return match.Groups[1].Value;
	}

	public static IReadOnlyList<(int Id, int Ver, string Name)> All()
	{
		List<(int, int, string)> list = new List<(int, int, string)>();
		foreach (KeyValuePair<int, (int, string)> item in SEQyj26mkTy)
		{
			list.Add((item.Key, item.Value.Item1, item.Value.Item2));
		}
		list.Sort(((int, int, string) a, (int, int, string) b) => (a.Item1 != b.Item1) ? a.Item1.CompareTo(b.Item1) : a.Item2.CompareTo(b.Item2));
		return list;
	}

	public static void EnsureLoaded()
	{
		if (!Loaded)
		{
			try
			{
				Load(Path.Combine(AppContext.BaseDirectory, "assets", "scene_conf.xml"));
			}
			catch
			{
			}
		}
	}

	public static int VerOf(int sceneId)
	{
		EnsureLoaded();
		if (!SEQyj26mkTy.TryGetValue(sceneId, out (int, string) value))
		{
			return 1;
		}
		return value.Item1;
	}

	public static string NameOf(int sceneId)
	{
		EnsureLoaded();
		if (!SEQyj26mkTy.TryGetValue(sceneId, out (int, string) value))
		{
			return "";
		}
		return value.Item2;
	}

	public static IReadOnlyList<(int Ver, string Name)> VersionsOf(int sceneId)
	{
		EnsureLoaded();
		if (SjPyj9QZWi2.TryGetValue(sceneId, out List<(int, string)> value))
		{
			IReadOnlyList<(int, string)> result = value;
			return result;
		}
		return Array.Empty<(int, string)>();
	}

	public static string? MusicOf(int sceneId, int ver)
	{
		EnsureLoaded();
		if (QcYyjkaTUH8.TryGetValue((sceneId, ver), out string value) && value.Length > 0)
		{
			return value;
		}
		if (SEQyj26mkTy.TryGetValue(sceneId, out (int, string) value2) && QcYyjkaTUH8.TryGetValue((sceneId, value2.Item1), out string value3))
		{
			if (value3.Length > 0)
			{
				return value3;
			}
		}
		return null;
	}

	public static string NameOf(int sceneId, int ver)
	{
		CallbackScope15_0 CS_0024_003C_003E8__locals2 = new CallbackScope15_0();
		CS_0024_003C_003E8__locals2.P6A0VG4b9ls = ver;
		(int, string) tuple = VersionsOf(sceneId).FirstOrDefault<(int, string)>(((int Ver, string Name) x) => x.Ver == CS_0024_003C_003E8__locals2.P6A0VG4b9ls);
		if (!string.IsNullOrEmpty(tuple.Item2))
		{
			return tuple.Item2;
		}
		return NameOf(sceneId);
	}

	static SceneCatalog()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		SEQyj26mkTy = new Dictionary<int, (int, string)>();
		SjPyj9QZWi2 = new Dictionary<int, List<(int, string)>>();
		QcYyjkaTUH8 = new Dictionary<(int, int), string>();
	}
}
