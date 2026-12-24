using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class RoutineBattleOrigin
{
	private readonly object J91HoQ9hP0n;

	private long n5sHoNfYrpm;

	private long Wf9Ho2xHoU9;

	private bool wBuHo9UC9Sd;

	private byte pfrHokQaUNe;

	private uint jNWHopEYLVt;

	private uint dABHosWsXaZ;

	public bool NativeOpeningPending
	{
		get
		{
			lock (J91HoQ9hP0n)
			{
				return wBuHo9UC9Sd;
			}
		}
	}

	public static bool IsOpening(uint cmd)
	{
		return BattlePacketPolicy.Classify(cmd) == BattlePacketPolicy.Kind.Start;
	}

	public long RoutineOpening(uint cmd, bool lease, byte type = 0, uint rival = 0u, uint account = 0u)
	{
		long result;
		lock (J91HoQ9hP0n)
		{
			if (IsOpening(cmd) && lease && !wBuHo9UC9Sd)
			{
				pfrHokQaUNe = type;
				jNWHopEYLVt = rival;
				dABHosWsXaZ = account;
				result = (Wf9Ho2xHoU9 = ++n5sHoNfYrpm);
			}
			else
			{
				result = 0L;
			}
		}
		return result;
	}

	public void NativeOpening(uint cmd)
	{
		lock (J91HoQ9hP0n)
		{
			if (IsOpening(cmd))
			{
				wBuHo9UC9Sd = true;
				Wf9Ho2xHoU9 = 0L;
			}
		}
	}

	public void Failed(long token)
	{
		lock (J91HoQ9hP0n)
		{
			if (token != 0 && Wf9Ho2xHoU9 == token)
			{
				Wf9Ho2xHoU9 = 0L;
			}
		}
	}

	public void Release()
	{
		lock (J91HoQ9hP0n)
		{
			Wf9Ho2xHoU9 = 0L;
		}
	}

	public void Clear()
	{
		lock (J91HoQ9hP0n)
		{
			Wf9Ho2xHoU9 = 0L;
			wBuHo9UC9Sd = false;
		}
	}

	public bool Consume(bool lease, byte type = 0, uint rival = 0u, uint account = 0u)
	{
		lock (J91HoQ9hP0n)
		{
			int num;
			if (lease)
			{
				if (Wf9Ho2xHoU9 <= 0)
				{
					num = 0;
				}
				else
				{
					if (wBuHo9UC9Sd || pfrHokQaUNe != type || (jNWHopEYLVt != 0 && jNWHopEYLVt != rival))
					{
						goto IL_009d;
					}
					num = ((dABHosWsXaZ == account) ? 1 : 0);
				}
				goto IL_0079;
			}
			goto IL_009d;
			IL_0079:
			Clear();
			return (byte)num != 0;
			IL_009d:
			num = 0;
			goto IL_0079;
		}
	}

	public RoutineBattleOrigin()
	{
		J91HoQ9hP0n = new object();
	}

	static RoutineBattleOrigin()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
