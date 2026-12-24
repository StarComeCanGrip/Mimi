using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class DpiPolicy
{

	public static DpiChoice Resolve(bool uiAutoScale, string? envOverride)
	{
		string text = envOverride?.Trim().ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 3:
				if (!(text == "gdi"))
				{
					break;
				}
				goto IL_00e2;
			case 6:
				if (!(text == "system"))
				{
					break;
				}
				return DpiChoice.System;
			case 7:
				if (!(text == "unaware"))
				{
					break;
				}
				return DpiChoice.Unaware;
			case 9:
				if (!(text == "gdiscaled"))
				{
					break;
				}
				goto IL_00e2;
			case 2:
				if (!(text == "pm"))
				{
					break;
				}
				goto IL_00e6;
			case 12:
				if (!(text == "permonitorv2"))
				{
					break;
				}
				goto IL_00e6;
			case 10:
				if (!(text == "permonitor"))
				{
					break;
				}
				goto IL_00e6;
			default:
				break;
			case 4:
			case 5:
			case 8:
			case 11:
				break;
				IL_00e6:
				return DpiChoice.PerMonitor;
				IL_00e2:
				return DpiChoice.UnawareGdiScaled;
			}
		}
		if (!uiAutoScale)
		{
			return DpiChoice.UnawareGdiScaled;
		}
		return DpiChoice.System;
	}

	static DpiPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
