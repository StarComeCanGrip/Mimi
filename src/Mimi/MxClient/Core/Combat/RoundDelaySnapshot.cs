using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public readonly record struct RoundDelaySnapshot(
    bool Active,
    long? ReadyAt,
    long? AckAt,
    int Count)
{

	public string Status(long now)
	{
		if (Active && ReadyAt.HasValue)
		{
			long? ackAt = AckAt;
			if (ackAt.HasValue)
			{
				long valueOrDefault = ackAt.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
				defaultInterpolatedStringHandler.AppendLiteral("等待结算 ");
				defaultInterpolatedStringHandler.AppendFormatted(Math.Max(0L, now - valueOrDefault) / 60000, "00");
				defaultInterpolatedStringHandler.AppendLiteral(":");
				defaultInterpolatedStringHandler.AppendFormatted(Math.Max(0L, now - valueOrDefault) / 1000 % 60, "00");
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		return "";
	}

	static RoundDelaySnapshot()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

