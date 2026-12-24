using System;
using System.Collections.Generic;
using Mimi.Deobfuscation;


namespace MxClient.Core.Chat;

internal sealed class ChatSendRateLimiter
{
	private readonly long EhrHnx1JG0W;

	private readonly int yFtHncysycg;

	private readonly Queue<long> e6ZHnr9B9Bq;

	public ChatSendRateLimiter(int P_0 = 10, long P_1 = 60000L)
	{
		e6ZHnr9B9Bq = new Queue<long>();
		yFtHncysycg = Math.Max(1, P_0);
		EhrHnx1JG0W = Math.Max(1000L, P_1);
	}

	public bool UbJHnMUa9uj(long P_0)
	{
		lock (e6ZHnr9B9Bq)
		{
			while (e6ZHnr9B9Bq.Count > 0)
			{
				if (P_0 - e6ZHnr9B9Bq.Peek() >= EhrHnx1JG0W)
				{
					e6ZHnr9B9Bq.Dequeue();
					continue;
				}
				break;
			}
			if (e6ZHnr9B9Bq.Count >= yFtHncysycg)
			{
				return false;
			}
			e6ZHnr9B9Bq.Enqueue(P_0);
			return true;
		}
	}

	public long GV1HnSTu3Wt(long P_0)
	{
		long result;
		lock (e6ZHnr9B9Bq)
		{
			while (e6ZHnr9B9Bq.Count > 0 && P_0 - e6ZHnr9B9Bq.Peek() >= EhrHnx1JG0W)
			{
				e6ZHnr9B9Bq.Dequeue();
			}
			if (e6ZHnr9B9Bq.Count >= yFtHncysycg)
			{
				result = Math.Max(0L, EhrHnx1JG0W - (P_0 - e6ZHnr9B9Bq.Peek()));
			}
			else
			{
				result = 0L;
			}
		}
		return result;
	}

	static ChatSendRateLimiter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
