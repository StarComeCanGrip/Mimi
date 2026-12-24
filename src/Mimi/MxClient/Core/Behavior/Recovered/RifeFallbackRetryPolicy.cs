using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;


namespace MxClient.Core.Behavior.Recovered;

internal sealed class RifeFallbackRetryPolicy
{
	private int MGFHjjPTKHX;

	private long pHuHjZ3savE;

	private long aSNHjUFGLnV;

	private int nENHjmtUw67;

	private int dFKHjtvOEuB;

	[SpecialName]
	public bool HjvHjviHLfQ()
	{
		return pHuHjZ3savE != 0;
	}

	public void yu4Hj3ZOkWi()
	{
		MGFHjjPTKHX = 24;
		pHuHjZ3savE = 0L;
		OmfHjW9cZC8();
	}

	public void kRJHjVf0NC0()
	{
		MGFHjjPTKHX = 60;
		pHuHjZ3savE = 0L;
		aSNHjUFGLnV = 0L;
		nENHjmtUw67 = 0;
		OmfHjW9cZC8();
	}

	public int P1oHjlNjCwo(int P_0, RifeLoadProfile P_1, long P_2)
	{
		if (pHuHjZ3savE != 0L && P_2 >= pHuHjZ3savE)
		{
			pHuHjZ3savE = 0L;
			MGFHjjPTKHX = 48;
		}
		return Math.Min(P_0, Math.Min(MGFHjjPTKHX, (P_1 == RifeLoadProfile.Economy) ? 48 : 60));
	}

	public string sodHjInADI5(int P_0, long P_1)
	{
		OmfHjW9cZC8();
		MGFHjjPTKHX = 24;
		if (P_0 == 60)
		{
			pHuHjZ3savE = P_1 + 1200;
			return "暂用原画，稍后尝试 48 帧档";
		}
		nENHjmtUw67 = ((nENHjmtUw67 == 0 || P_1 - aSNHjUFGLnV > 30000) ? 2000 : Math.Min(16000, nENHjmtUw67 * 2));
		aSNHjUFGLnV = P_1;
		pHuHjZ3savE = P_1 + nENHjmtUw67;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
		defaultInterpolatedStringHandler.AppendLiteral("暂用原画，");
		defaultInterpolatedStringHandler.AppendFormatted(nENHjmtUw67 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(" 秒后自动重试 48 帧档");
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public void OmfHjW9cZC8()
	{
		dFKHjtvOEuB = 0;
	}

	public bool yEcHjqXKaud(double P_0, double P_1)
	{
		if (MGFHjjPTKHX == 60)
		{
			if (!(P_1 < 18.0) && !(P_0 >= 44.0))
			{
				if (++dFKHjtvOEuB < 3)
				{
					return false;
				}
				OmfHjW9cZC8();
				MGFHjjPTKHX = 48;
				return true;
			}
		}
		OmfHjW9cZC8();
		return false;
	}

	public RifeFallbackRetryPolicy()
	{
		MGFHjjPTKHX = 60;
	}

	static RifeFallbackRetryPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
