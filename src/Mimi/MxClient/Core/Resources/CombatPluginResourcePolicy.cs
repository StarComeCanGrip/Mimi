using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Resources;

internal static class CombatPluginResourcePolicy
{

	internal static bool OEQHBZb7oOX(string? P_0)
	{
		Uri result;
		bool flag = Uri.TryCreate(P_0, UriKind.Absolute, out result);
		if (flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == "http" || scheme == "https") ? true : false);
			flag = flag2;
		}
		if (flag && result.IsDefaultPort && result.UserInfo.Length == 0 && result.Host.Equals("res.17roco.qq.com", StringComparison.OrdinalIgnoreCase))
		{
			if (!result.AbsolutePath.Equals("/plugins/Combat/CombatPluginLib.swf", StringComparison.OrdinalIgnoreCase))
			{
				return result.AbsolutePath.Equals("/plugins/Combat/CombatPluginLib.60430.swf", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	internal static bool rWEHBUs3HnK(string? P_0)
	{
		if (P_0 != null)
		{
			if (!P_0.Equals("CF6EFC3AA2CAF9AB983EDA9EDDAA70D2EF56D5662C89A27BA35D3493D5D1BF56", StringComparison.OrdinalIgnoreCase) && !P_0.Equals("C79F12BA8AC207104B20B2563527EC1A34D701E8BB602867E8EF4A27C5AC867A", StringComparison.OrdinalIgnoreCase))
			{
				return P_0.Equals("98994F15ADE1338DED00D7293BD914C2DB3F0221AF1864F5145721A204069DE2", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	static CombatPluginResourcePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
