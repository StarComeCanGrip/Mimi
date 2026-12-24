using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior.Recovered;

internal sealed class AdaptiveFlashQualityController
{
	private long UtSHWjiik1E;

	private int vOCHWZoNhRQ;

	private int fl3HWUB1cnx;

	internal bool UWWHWIVeVbn(long P_0)
	{
		if (UtSHWjiik1E == P_0)
		{
			return false;
		}
		bool result = fl3HWUB1cnx < 2;
		UtSHWjiik1E = P_0;
		vOCHWZoNhRQ = 0;
		fl3HWUB1cnx = 2;
		return result;
	}

	internal void t28HWWS0kXY()
	{
		vOCHWZoNhRQ = 0;
	}

	internal string b8YHWqjKBQq(string P_0)
	{
		if (KHSHWBhr9hV(P_0) < 0 || KHSHWBhr9hV(P_0) <= fl3HWUB1cnx)
		{
			return P_0;
		}
		return Quality(fl3HWUB1cnx);
	}

	internal string? TX5HWvI05FI(long P_0, bool P_1, FlashPlaybackState? P_2, FlashPerformanceSample? P_3, string? P_4)
	{
		UWWHWIVeVbn(P_0);
		if (P_1 && P_0 > 0 && P_2.HasValue)
		{
			FlashPlaybackState valueOrDefault = P_2.GetValueOrDefault();
			if (valueOrDefault.BattleState == 1)
			{
				decimal stageRate = valueOrDefault.StageRate;
				if (stageRate >= 24m && stageRate <= 240m && valueOrDefault.LadderPhase != 1 && P_3.HasValue)
				{
					FlashPerformanceSample valueOrDefault2 = P_3.GetValueOrDefault();
					long elapsedMs = valueOrDefault2.ElapsedMs;
					if (elapsedMs >= 4000 && elapsedMs <= 10000 && !((decimal)valueOrDefault2.Frames * 1000m >= valueOrDefault.StageRate * 0.85m * (decimal)valueOrDefault2.ElapsedMs) && KHSHWBhr9hV(P_4) >= 0)
					{
						if (++vOCHWZoNhRQ < 2)
						{
							return null;
						}
						t28HWWS0kXY();
						int num = KHSHWBhr9hV(P_4);
						if (num > 0)
						{
							fl3HWUB1cnx = Math.Max(0, Math.Min(fl3HWUB1cnx, num) - 1);
							return Quality(fl3HWUB1cnx);
						}
						return null;
					}
				}
			}
		}
		t28HWWS0kXY();
		return null;
	}

	private static int KHSHWBhr9hV(string? P_0)
	{
		object obj = P_0?.Trim().ToLowerInvariant();
		string text = (string)obj;
		switch (text)
		{
		case "medium":
			return 1;
		default:
			if (text == "best")
			{
				goto case "high";
			}
			return -1;
		case "high":
			return 2;
		case "low":
			return 0;
		}
	}

	private static string Quality(int rank)
	{
		return rank switch
		{
			1 => "medium", 
			0 => "low", 
			_ => "high", 
		};
	}

	public AdaptiveFlashQualityController()
	{
		fl3HWUB1cnx = 2;
	}

	static AdaptiveFlashQualityController()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
