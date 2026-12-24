using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class NonDeletableStore
{
	public static readonly HashSet<ushort> Skills;

	private static readonly HashSet<ushort> yNAHgTnP7hX;

	private static readonly HashSet<ushort> qm5HgAUxbVG;

	[CompilerGenerated]
	private static int LfQHg1LtAhJ;

	[CompilerGenerated]
	private static bool PFSHgfY07GV;

	[CompilerGenerated]
	private static bool rquHgzHorlI;

	public static int Uin
	{
		[CompilerGenerated]
		get
		{
			return LfQHg1LtAhJ;
		}
		[CompilerGenerated]
		private set
		{
			LfQHg1LtAhJ = value;
		}
	}

	public static bool Loaded
	{
		[CompilerGenerated]
		get
		{
			return PFSHgfY07GV;
		}
		[CompilerGenerated]
		private set
		{
			PFSHgfY07GV = value;
		}
	}

	public static bool NeedsMigration
	{
		[CompilerGenerated]
		get
		{
			return rquHgzHorlI;
		}
		[CompilerGenerated]
		private set
		{
			rquHgzHorlI = value;
		}
	}

	public static IReadOnlyCollection<ushort> All => Skills;

	public static bool Contains(int skill)
	{
		if (Loaded && skill > 0 && skill <= 65535)
		{
			return Skills.Contains((ushort)skill);
		}
		return false;
	}

	public static bool Add(int skill)
	{
		if (skill <= 0 || skill > 65535)
		{
			return false;
		}
		bool num = Skills.Add((ushort)skill);
		if (num)
		{
			qm5HgAUxbVG.Remove((ushort)skill);
			if (!PpImmunity.Contains((uint)skill))
			{
				yNAHgTnP7hX.Add((ushort)skill);
			}
		}
		Loaded = Skills.Count > 0;
		return num;
	}

	public static bool Remove(int skill)
	{
		if (skill <= 0 || skill > 65535)
		{
			return false;
		}
		bool num = Skills.Remove((ushort)skill);
		if (num)
		{
			yNAHgTnP7hX.Remove((ushort)skill);
			qm5HgAUxbVG.Add((ushort)skill);
		}
		Loaded = Skills.Count > 0;
		return num;
	}

	public static void SaveJson(string path)
	{
		int[] skills = ((IEnumerable<ushort>)Skills.OrderBy((ushort x) => x)).Select((Func<ushort, int>)((ushort x) => x)).ToArray();
		string contents = JsonSerializer.Serialize(new
		{
			schemaVersion = 2,
			uin = Uin,
			skills = skills,
			manualSkills = yNAHgTnP7hX.OrderBy((ushort x) => x).ToArray(),
			excludedSkills = qm5HgAUxbVG.OrderBy((ushort x) => x).ToArray()
		});
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		string text = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			File.WriteAllText(text, contents, Encoding.UTF8);
			File.Move(text, path, overwrite: true);
			NeedsMigration = false;
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	public static int LoadFromCatalog(CombatCatalog? catalog)
	{
		Skills.Clear();
		yNAHgTnP7hX.Clear();
		qm5HgAUxbVG.Clear();
		NeedsMigration = false;
		Skills.UnionWith(PpImmunity.All);
		Loaded = Skills.Count > 0;
		return Skills.Count;
	}

	private static void J77Hg2IafmW(JsonElement P_0, string P_1, HashSet<ushort> P_2)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return;
		}
		foreach (JsonElement item in value.EnumerateArray())
		{
			if (item.TryGetInt32(out var value2) && value2 > 0 && value2 <= 65535)
			{
				P_2.Add((ushort)value2);
			}
		}
	}

	private static bool FmaHg9eoNAp(JsonElement P_0, out string P_1)
	{
		int value = 0;
		HashSet<ushort> hashSet = new HashSet<ushort>();
		J77Hg2IafmW(P_0, "skills", hashSet);
		if (P_0.TryGetProperty("skills", out var value2) && value2.ValueKind == JsonValueKind.Array)
		{
			yNAHgTnP7hX.Clear();
			qm5HgAUxbVG.Clear();
			int num;
			if (P_0.TryGetProperty("schemaVersion", out var value3) && value3.TryGetInt32(out value))
			{
				num = ((value == 2) ? 1 : 0);
				if (num != 0)
				{
					J77Hg2IafmW(P_0, "manualSkills", yNAHgTnP7hX);
					J77Hg2IafmW(P_0, "excludedSkills", qm5HgAUxbVG);
				}
			}
			else
			{
				num = 0;
			}
			Skills.Clear();
			Skills.UnionWith(PpImmunity.All);
			Skills.ExceptWith(qm5HgAUxbVG);
			Skills.UnionWith(yNAHgTnP7hX);
			if (P_0.TryGetProperty("uin", out var value4) && value4.TryGetInt32(out var value5))
			{
				Uin = value5;
			}
			Loaded = Skills.Count > 0;
			NeedsMigration = num == 0;
			int num2 = hashSet.Count((ushort id) => !PpImmunity.Contains(id) && !yNAHgTnP7hX.Contains(id));
			P_1 = $"已载入 {Skills.Count} 条" + ((num2 > 0) ? $"，已排除 {num2} 条未经核定的旧记录" : "");
			return true;
		}
		P_1 = "没有 skills 数组";
		return false;
	}

	public static bool LoadJson(string path, out string message)
	{
		message = "";
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(path, Encoding.UTF8));
			return FmaHg9eoNAp(jsonDocument.RootElement, out message);
		}
		catch (Exception ex)
		{
			message = "载入失败：" + ex.Message;
			return false;
		}
	}

	public static bool LoadKey(string path, out string message)
	{
		message = "";
		try
		{
			byte[] array = File.ReadAllBytes(path);
			if (!Path.GetExtension(path).Equals(".json", StringComparison.OrdinalIgnoreCase))
			{
				byte[] array2;
				if (array.Length <= 8 || array[0] != 0 || array[1] != 0)
				{
					using ZLibStream zLibStream = new ZLibStream(new MemoryStream(array), CompressionMode.Decompress);
					using MemoryStream memoryStream = new MemoryStream();
					zLibStream.CopyTo(memoryStream);
					array2 = memoryStream.ToArray();
				}
				else
				{
					int num = (array[0] << 24) | (array[1] << 16) | (array[2] << 8) | array[3];
					using ZLibStream zLibStream2 = new ZLibStream(new MemoryStream(array, 4, array.Length - 4), CompressionMode.Decompress);
					using MemoryStream memoryStream2 = new MemoryStream();
					zLibStream2.CopyTo(memoryStream2);
					array2 = memoryStream2.ToArray();
					if (num > 0 && array2.Length != num)
					{
						message = $"长度头 {num}，实际 {array2.Length}";
					}
				}
				using JsonDocument jsonDocument = JsonDocument.Parse(array2);
				return FmaHg9eoNAp(jsonDocument.RootElement, out message);
			}
			return LoadJson(path, out message);
		}
		catch (Exception ex)
		{
			message = "载入失败：" + ex.Message;
			return false;
		}
	}

	static NonDeletableStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Skills = new HashSet<ushort>();
		yNAHgTnP7hX = new HashSet<ushort>();
		qm5HgAUxbVG = new HashSet<ushort>();
	}
}
