using System;
using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public static class GuideCacheRepair
{

	public static GuideCacheRepairReport Clean(IEnumerable<string> urls, bool scanComplete, Func<string, GuideCacheItemState> repair)
	{
		int num = 3;
		int num3 = default(int);
		int num5 = default(int);
		int num4 = default(int);
		int num7 = default(int);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 991:
					break;
				case 10:
				{
					int num6 = 0;
					foreach (string item in urls.Where(GuideResourcePolicy.IsSharedGuideUrl).Distinct<string>(StringComparer.Ordinal))
					{
						GuideCacheItemState guideCacheItemState;
						try
						{
							guideCacheItemState = repair(item);
						}
						catch
						{
							guideCacheItemState = GuideCacheItemState.QueryFailed;
						}
						switch (guideCacheItemState)
						{
						case GuideCacheItemState.Removed:
							num3++;
							break;
						case GuideCacheItemState.DeleteFailed:
						{
							num6++;
							break;
						}
						case GuideCacheItemState.Unreadable:
							num5++;
							break;
						case GuideCacheItemState.Preserved:
							num4++;
							break;
						default:
							num7++;
							break;
						case GuideCacheItemState.QueryFailed:
							num7++;
							break;
						}
					}
					return new GuideCacheRepairReport(num3, num4, num5, num7, num6, scanComplete);
				}
				case 3:
					num3 = 0;
					goto case 2;
				default:
					goto end_IL_0004;
				case 0:
					num5 = 0;
					goto end_IL_0004;
				case 2:
					num4 = 0;
					goto case 0;
				}
				continue;
				end_IL_0004:
				break;
			}
			num7 = 0;
			num = 10;
		}
	}

	static GuideCacheRepair()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
