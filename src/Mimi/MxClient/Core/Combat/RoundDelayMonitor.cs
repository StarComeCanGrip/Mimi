using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class RoundDelayMonitor
{
	private bool T3sHoD8CC4i;

	private bool gOCHoJZuts2;

	private long? QXwHodSAdIh;

	private long? QNKHoYduBLO;

	public int Count { get; private set; }

	public bool Enabled
	{
		get
		{
			return T3sHoD8CC4i;
		}
		set
		{
			if (T3sHoD8CC4i != value)
			{
				T3sHoD8CC4i = value;
				xsEHo8MsmOi();
			}
		}
	}

	public RoundDelaySnapshot Snapshot
	{
		get
		{
			return new RoundDelaySnapshot(T3sHoD8CC4i && gOCHoJZuts2, QXwHodSAdIh, QNKHoYduBLO, Count);
		}
	}

	public void Begin(bool eligible)
	{
		gOCHoJZuts2 = eligible;
		Count = 0;
		xsEHo8MsmOi();
	}

	public void Stop()
	{
		gOCHoJZuts2 = false;
		xsEHo8MsmOi();
	}

	private void xsEHo8MsmOi()
	{
		QXwHodSAdIh = (QNKHoYduBLO = null);
	}

	public void Ready(long now)
	{
		if (T3sHoD8CC4i && gOCHoJZuts2)
		{
			QXwHodSAdIh = now;
		}
	}

	public void ActionAck(long now)
	{
		if (T3sHoD8CC4i && gOCHoJZuts2)
		{
			QNKHoYduBLO = now;
		}
	}

	public bool Settle(long now)
	{
		int num2;
		if (T3sHoD8CC4i && gOCHoJZuts2)
		{
			long? qXwHodSAdIh = QXwHodSAdIh;
			if (qXwHodSAdIh.HasValue)
			{
				long valueOrDefault = qXwHodSAdIh.GetValueOrDefault();
				qXwHodSAdIh = QNKHoYduBLO;
				if (qXwHodSAdIh.HasValue)
				{
					long valueOrDefault2 = qXwHodSAdIh.GetValueOrDefault();
					if (now - valueOrDefault > 9000)
					{
						num2 = ((now - valueOrDefault2 > 1000) ? 1 : 0);
						if (num2 != 0)
						{
							Count++;
						}
						goto IL_0089;
					}
				}
			}
		}
		num2 = 0;
		goto IL_0089;
		IL_0089:
		xsEHo8MsmOi();
		return (byte)num2 != 0;
	}

	public bool MyReplacement(long now)
	{
		int num2;
		if (T3sHoD8CC4i && gOCHoJZuts2)
		{
			long? qXwHodSAdIh = QXwHodSAdIh;
			if (qXwHodSAdIh.HasValue)
			{
				long valueOrDefault = qXwHodSAdIh.GetValueOrDefault();
				if (now - valueOrDefault > 9000)
				{
					qXwHodSAdIh = QNKHoYduBLO;
					if (!qXwHodSAdIh.HasValue)
					{
						num2 = 1;
					}
					else
					{
						long valueOrDefault2 = qXwHodSAdIh.GetValueOrDefault();
						num2 = ((now - valueOrDefault2 > 1000) ? 1 : 0);
						if (num2 == 0)
						{
							goto IL_008c;
						}
					}
					Count++;
				}
				else
				{
					num2 = 0;
				}
				goto IL_008c;
			}
		}
		return false;
		IL_008c:
		QXwHodSAdIh = (QNKHoYduBLO = now);
		return (byte)num2 != 0;
	}

	public RoundDelayMonitor()
	{
	}

	static RoundDelayMonitor()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
