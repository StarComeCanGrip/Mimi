using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RankLookupFeedback
{

	public static RankLookupMiss FromStatus(string status)
	{
		if (!status.StartsWith("401", StringComparison.Ordinal))
		{
			while (!status.StartsWith("403", StringComparison.Ordinal))
			{
				if (status.StartsWith("204", StringComparison.Ordinal))
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 990:
							continue;
						case 0:
							goto end_IL_0003;
						case 1:
							goto IL_0025;
						}
						return RankLookupMiss.NoRecord;
						end_IL_0003:
						break;
					}
				}
				return RankLookupMiss.Unavailable;
				IL_0025:;
			}
		}
		return RankLookupMiss.Unauthorized;
	}

	public static string Missing(byte mode, bool checking, bool authorized, RankLookupMiss reason)
	{
		string text = ((mode == 21) ? "系别段位" : "天梯段位");
		if (checking)
		{
			return text + "查询中";
		}
		if (!authorized)
		{
			return text + "·未开启共享查询";
		}
		return text + reason switch
		{
			RankLookupMiss.Unavailable => "·查询失败", 
			RankLookupMiss.Unauthorized => "·共享授权失效", 
			_ => "·暂无共享记录", 
		};
	}

	static RankLookupFeedback()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
