using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Resources;
using MxClient.UI.Recovered;

namespace MxClient.Core.Combat.Recovered;

internal sealed class BattleWatcherFileReader : IDisposable
{
	private readonly string D91yao03YDt;

	private FileSystemWatcher? WvgyaMWxtPp;

	[CompilerGenerated]
	private Action<BattleWatcherDisplayState?>? GHNyaSMGeuQ;

	public event Action<BattleWatcherDisplayState?>? pAvya6QNexB
	{
		[CompilerGenerated]
		add
		{
			Action<BattleWatcherDisplayState> action = GHNyaSMGeuQ;
			Action<BattleWatcherDisplayState> action2;
			do
			{
				action2 = action;
				Action<BattleWatcherDisplayState> value2 = (Action<BattleWatcherDisplayState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GHNyaSMGeuQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleWatcherDisplayState> action = GHNyaSMGeuQ;
			Action<BattleWatcherDisplayState> action2;
			do
			{
				action2 = action;
				Action<BattleWatcherDisplayState> value2 = (Action<BattleWatcherDisplayState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GHNyaSMGeuQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleWatcherFileReader(string? P_0 = null)
	{
		D91yao03YDt = P_0 ?? Path.Combine(AppConfig.OwnDir, "watcher.json");
	}

	public void rlXynTdulGm()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(D91yao03YDt);
			Directory.CreateDirectory(directoryName);
			WvgyaMWxtPp = new FileSystemWatcher(directoryName, Path.GetFileName(D91yao03YDt))
			{
				NotifyFilter = (NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite)
			};
			WvgyaMWxtPp.Changed += delegate
			{
				A6QynApYxn8();
			};
			WvgyaMWxtPp.Created += delegate
			{
				A6QynApYxn8();
			};
			WvgyaMWxtPp.Renamed += delegate
			{
				A6QynApYxn8();
			};
			WvgyaMWxtPp.Deleted += delegate
			{
				GHNyaSMGeuQ?.Invoke(null);
			};
			WvgyaMWxtPp.EnableRaisingEvents = true;
		}
		catch
		{
		}
		A6QynApYxn8();
	}

	public void A6QynApYxn8()
	{
		BattleWatcherDisplayState obj = null;
		try
		{
			if (File.Exists(D91yao03YDt))
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(D91yao03YDt));
				obj = O5Qyn144980(jsonDocument.RootElement);
			}
		}
		catch
		{
		}
		GHNyaSMGeuQ?.Invoke(obj);
	}

	private BattleWatcherDisplayState O5Qyn144980(JsonElement P_0)
	{
		BattleWatcherDisplayState battleWatcherDisplayState = new BattleWatcherDisplayState
		{
			JElynNJtvAa = GgBynzEXNaW(P_0, "weather"),
			eZmyn2uNOJW = GgBynzEXNaW(P_0, "crit"),
			E4pyn9Z5yli = GgBynzEXNaW(P_0, "rival")
		};
		if (P_0.TryGetProperty("cards", out var value) && value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in value.EnumerateArray())
			{
				if (battleWatcherDisplayState.rfMynkZ70xm.Count < 6)
				{
					BattlePetCardViewModel battlePetCardViewModel = new BattlePetCardViewModel
					{
						DisplayName = PE8ynfLVTm4(GgBynzEXNaW(item, "gender"), GgBynzEXNaW(item, "nature"), GgBynzEXNaW(item, "name")),
						HealthText = zIvyabwYlAK(item, "hp").ToString()
					};
					int num = zIvyabwYlAK(item, "maxHp");
					battlePetCardViewModel.HealthPercent = ((num > 0) ? ((int)Math.Round(100.0 * (double)zIvyabwYlAK(item, "hp") / (double)num)) : 0);
					List<string> list = uPmyayRla7C(item, "skills");
					List<int> list2 = xMAyag1WS5E(item, "pp");
					List<bool> list3 = p0KyaHg2u8C(item, "ppRed");
					int num2 = 0;
					do
					{
						battlePetCardViewModel.SkillNames[num2] = ((num2 < list.Count) ? list[num2] : "");
						battlePetCardViewModel.SkillPpLabels[num2] = ((num2 < list2.Count) ? list2[num2].ToString() : "");
						battlePetCardViewModel.HighlightPp[num2] = num2 < list3.Count && list3[num2];
						num2++;
					}
					while (num2 < 4);
					int num3 = zIvyabwYlAK(item, "id");
					string p_ = GameData.Current?.Spirit((uint)num3)?.IconSrc;
					battlePetCardViewModel.PortraitPath = ((num3 > 0) ? PetIconCache.mivya8iJl1c(num3, p_, A6QynApYxn8) : null);
					int num4 = zIvyabwYlAK(item, "skinNumber");
					if (num3 > 0 && num4 > 0 && num4 <= 65535)
					{
						battlePetCardViewModel.SkinIconKey = PetIconCache.FinyaLJsUI3((uint)num3, (ushort)num4, A6QynApYxn8);
					}
					battleWatcherDisplayState.rfMynkZ70xm.Add(battlePetCardViewModel);
					continue;
				}
				break;
			}
			return battleWatcherDisplayState;
		}
		return battleWatcherDisplayState;
	}

	private static string PE8ynfLVTm4(string P_0, string P_1, string P_2)
	{
		if (string.IsNullOrEmpty(P_0) && string.IsNullOrEmpty(P_1))
		{
			return P_2;
		}
		return (P_0 + "  [" + P_1 + "]  " + P_2).Trim();
	}

	private static string GgBynzEXNaW(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return "";
		}
		return value.GetString() ?? "";
	}

	private static int zIvyabwYlAK(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var value2))
		{
			return 0;
		}
		return value2;
	}

	private static List<string> uPmyayRla7C(JsonElement P_0, string P_1)
	{
		List<string> list = new List<string>();
		if (P_0.TryGetProperty(P_1, out var value) && value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in value.EnumerateArray())
			{
				list.Add((item.ValueKind == JsonValueKind.String) ? (item.GetString() ?? "") : "");
			}
		}
		return list;
	}

	private static List<int> xMAyag1WS5E(JsonElement P_0, string P_1)
	{
		List<int> list = new List<int>();
		if (P_0.TryGetProperty(P_1, out var value) && value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in value.EnumerateArray())
			{
				list.Add((item.ValueKind == JsonValueKind.Number && item.TryGetInt32(out var value2)) ? value2 : 0);
			}
		}
		return list;
	}

	private static List<bool> p0KyaHg2u8C(JsonElement P_0, string P_1)
	{
		List<bool> list = new List<bool>();
		if (P_0.TryGetProperty(P_1, out var value) && value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in value.EnumerateArray())
			{
				list.Add(item.ValueKind == JsonValueKind.True);
			}
		}
		return list;
	}

	public void Dispose()
	{
		try
		{
			WvgyaMWxtPp?.Dispose();
		}
		catch
		{
		}
		WvgyaMWxtPp = null;
	}

	[CompilerGenerated]
	private void HNqya08x9fA(object P_0, FileSystemEventArgs P_1)
	{
		A6QynApYxn8();
	}

	[CompilerGenerated]
	private void hVWyaEliccX(object P_0, FileSystemEventArgs P_1)
	{
		A6QynApYxn8();
	}

	[CompilerGenerated]
	private void y63yauPoJ7C(object P_0, RenamedEventArgs P_1)
	{
		A6QynApYxn8();
	}

	[CompilerGenerated]
	private void dIByaKDOxHF(object P_0, FileSystemEventArgs P_1)
	{
		GHNyaSMGeuQ?.Invoke(null);
	}

	static BattleWatcherFileReader()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
