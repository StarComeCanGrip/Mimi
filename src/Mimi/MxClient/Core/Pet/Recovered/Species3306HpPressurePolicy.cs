using Mimi.Deobfuscation;

namespace MxClient.Core.Pet.Recovered;

internal static class Species3306HpPressurePolicy
{

	internal static bool mDKgNlDktrx(int P_0)
	{
		return P_0 == 3306;
	}

	internal static bool s8FgNIvmIwh(int? P_0, int? P_1)
	{
		if (P_0.HasValue && P_0.GetValueOrDefault() >= 0 && P_1.HasValue && P_1.GetValueOrDefault() > 0)
		{
			int? num = P_0;
			return num <= P_1;
		}
		return false;
	}

	internal static bool yOxgNWojZvg(int? P_0, int P_1)
	{
		if (P_0.HasValue && P_1 > 0)
		{
			return P_1 >= P_0.Value;
		}
		return false;
	}

	static Species3306HpPressurePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
