using System.Collections.Generic;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class PpImmunity
{
	private static readonly HashSet<ushort> UHpHKzKeUJH;

	public static IReadOnlyCollection<ushort> All => UHpHKzKeUJH;

	public static bool Contains(uint skill)
	{
		if (skill <= 65535)
		{
			return UHpHKzKeUJH.Contains((ushort)skill);
		}
		return false;
	}

	static PpImmunity()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		UHpHKzKeUJH = new HashSet<ushort>
		{
			1116, 1163, 1172, 1184, 1185, 1200, 1219, 1222, 1225, 1241,
			1244, 1265, 1280, 1296, 1317, 1327, 1338, 1356, 1385, 1391,
			1413, 1434, 1446, 1454, 1509, 1558, 1568, 1576, 1604, 1760,
			1838, 1839, 1887, 1894, 1941, 2039, 2070, 2096, 2104, 2123,
			2137, 2203, 2217, 2245, 2254, 2331, 2352, 2358, 2373, 2393,
			2394, 2419, 2434, 2509, 2513, 2514, 2558, 2612, 2635, 2647,
			2656, 2668, 2682, 2687, 2690, 2793, 2891, 2897, 2920, 2947,
			3023, 3117, 3118, 3145, 3147, 3183, 3199, 3206, 3240, 3250,
			3251, 3328, 3383, 3387, 3402, 3426, 3435, 3615, 3642, 3659,
			3685, 3714, 3741, 3748, 3771, 3774, 3807, 3867, 3887, 3931,
			3934
		};
	}
}
