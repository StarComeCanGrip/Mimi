using System.Runtime.CompilerServices;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class ResistSwapRefresh
{
	public const int WindowMs = 3000;

	public const int EndFrameBytes = 83;

	private long DiQH6Q7W1y3;

	private long c9jH6NnUN6p;

	private long UdkH62vRZpb;

	private int aFeH69kYKZg;

	private int X27H6kNEH2p;

	public bool Enabled { get; set; }

	public bool Protected => Volatile.Read(in aFeH69kYKZg) != 0;

	public long LastRefreshMs => Interlocked.Read(in DiQH6Q7W1y3);

	public static bool IsProtectedType(int type)
	{
		return (type == 17 || type == 21) ? true : false;
	}

	public void OnStart(int combatType)
	{
		Volatile.Write(ref aFeH69kYKZg, IsProtectedType(combatType) ? 1 : 0);
		Interlocked.Exchange(ref DiQH6Q7W1y3, 0L);
		Interlocked.Exchange(ref X27H6kNEH2p, 0);
	}

	public void OnSwapNotify(long nowMs)
	{
		if (Enabled && Protected)
		{
			Interlocked.Exchange(ref DiQH6Q7W1y3, nowMs);
		}
	}

	public int OnRoundFrame(long nowMs, int frameBytes, bool finished, bool hadSwitch, bool predicate = true)
	{
		if (Enabled && Protected)
		{
			if (predicate)
			{
				if (hadSwitch)
				{
					Interlocked.Exchange(ref DiQH6Q7W1y3, nowMs);
					return 0;
				}
				return 0;
			}
			return OnRoundEnd(nowMs, frameBytes);
		}
		return 0;
	}

	public int OnRoundEnd(long nowMs, int frameBytes)
	{
		long num = Interlocked.Exchange(ref DiQH6Q7W1y3, 0L);
		if (Enabled && Protected && num > 0 && frameBytes == 83)
		{
			long num2 = nowMs - num;
			if (num2 < 0 || num2 >= 3000)
			{
				return 0;
			}
			int num3 = (int)(3000 - num2);
			Interlocked.Exchange(ref c9jH6NnUN6p, num3);
			Interlocked.Exchange(ref UdkH62vRZpb, nowMs);
			Interlocked.Exchange(ref X27H6kNEH2p, 1);
			return num3;
		}
		return 0;
	}

	public bool TakeNotice()
	{
		return Interlocked.Exchange(ref X27H6kNEH2p, 0) == 1;
	}

	public int TakeLastHoldMs(long nowMs)
	{
		long num = Interlocked.Exchange(ref c9jH6NnUN6p, 0L);
		long num2 = Interlocked.Exchange(ref UdkH62vRZpb, 0L);
		if (num <= 0 || num2 <= 0)
		{
			return 0;
		}
		long num3 = nowMs - num2;
		if (num3 < 0 || num3 > 15000)
		{
			return 0;
		}
		return (int)num;
	}

	public void Reset()
	{
		Volatile.Write(ref aFeH69kYKZg, 0);
		Interlocked.Exchange(ref DiQH6Q7W1y3, 0L);
	}

	public static bool TryReadStartType(byte[] body, out int combatType)
	{
		combatType = 0;
		try
		{
			CombatReader combatReader = new CombatReader(body);
			if (CombatCodec.ReadReturnCode(combatReader).Code == 0)
			{
				combatType = combatReader.U8();
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	static ResistSwapRefresh()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
