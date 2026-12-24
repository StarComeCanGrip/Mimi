using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class BattleDisplayOptionSelection
{
	[CompilerGenerated]
	private sealed class CallbackScope1_0
	{
		public AppConfig CUmKGeiY2hZ;

		static CallbackScope1_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static bool tbQHVjKSe9Q(BattleDisplayOption P_0)
	{
		BattleDisplayCategory battleDisplayCategory = P_0.Category;
		bool flag = ((battleDisplayCategory == BattleDisplayCategory.Broadcast || battleDisplayCategory == BattleDisplayCategory.Bloodline) ? true : false);
		return !flag;
	}

	internal static bool QH7HVZKuTst(AppConfig P_0, BattleDisplayOption P_1)
	{
		CallbackScope1_0 CS_0024_003C_003E8__locals3 = new CallbackScope1_0();
		CS_0024_003C_003E8__locals3.CUmKGeiY2hZ = P_0;
		if (P_1.Read(CS_0024_003C_003E8__locals3.CUmKGeiY2hZ))
		{
			if (tbQHVjKSe9Q(P_1))
			{
				return P_1.Keys.All((string key) => BattleMarkGroupCatalog.IsMarkGroupVisible(key, CS_0024_003C_003E8__locals3.CUmKGeiY2hZ.MarkGroupVisibility));
			}
			return true;
		}
		return false;
	}

	internal static Dictionary<string, bool>? IKlHVUjpjte(BattleDisplayOption P_0, IReadOnlyDictionary<string, bool>? previous)
	{
		if (tbQHVjKSe9Q(P_0))
		{
			string[] array = (from text in P_0.Keys
				where !string.IsNullOrEmpty(text) && !BattleMarkCatalog.IsBloodlineKey(text)
				select text).Select(BattleMarkGroupCatalog.GetGroupKey).Distinct<string>(StringComparer.Ordinal).ToArray();
			if (array.Length != 0)
			{
				Dictionary<string, bool> dictionary = BattleMarkGroupCatalog.CopyGroupVisibility(previous);
				string[] array2 = array;
				foreach (string key in array2)
				{
					dictionary[key] = true;
				}
				return dictionary;
			}
			return null;
		}
		return null;
	}

	static BattleDisplayOptionSelection()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
