using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class BattleRefreshPump
{
	private readonly object gpSg4fTJxTE;

	private readonly Action<BattleSnapshot> HyTg4zF7MsP;

	private readonly Func<long> OxigebmXQvu;

	private BattleSnapshot? CIbgeyDc2EU;

	private long IjBgegRrn7S;

	private bool LG1geH8TCsH;

	public int ThrottleMs { get; set; }

	private long GGwgeEIDuRM;

	private long PX6geuAPjac;

	private long V1ggeK9GLII;

	public long Posted
	{
		get
		{
			lock (gpSg4fTJxTE)
			{
				return GGwgeEIDuRM;
			}
		}
	}

	public long Applied
	{
		get
		{
			lock (gpSg4fTJxTE)
			{
				return PX6geuAPjac;
			}
		}
	}

	public long Coalesced
	{
		get
		{
			lock (gpSg4fTJxTE)
			{
				return V1ggeK9GLII;
			}
		}
	}

	public BattleSnapshot? Pending
	{
		get
		{
			lock (gpSg4fTJxTE)
			{
				return CIbgeyDc2EU;
			}
		}
	}

	public BattleSnapshot? LastApplied { get; private set; }

	public bool HasPending
	{
		get
		{
			lock (gpSg4fTJxTE)
			{
				return CIbgeyDc2EU != null;
			}
		}
	}

	public BattleRefreshPump(Action<BattleSnapshot> apply, Func<long>? clock = null, int throttleMs = 33)
	{
		gpSg4fTJxTE = new object();
		if (apply == null)
		{
			throw new ArgumentNullException("apply");
		}
		HyTg4zF7MsP = apply;
		OxigebmXQvu = clock ?? ((Func<long>)(() => Environment.TickCount64));
		ThrottleMs = Math.Max(0, throttleMs);
	}

	public void Post(BattleSnapshot snapshot)
	{
		if (snapshot == null)
		{
			return;
		}
		lock (gpSg4fTJxTE)
		{
			BattleSnapshot lastApplied = LastApplied;
			if ((lastApplied == null || snapshot.Version > lastApplied.Version) && (CIbgeyDc2EU == null || snapshot.Version > CIbgeyDc2EU.Version))
			{
				if (CIbgeyDc2EU != null)
				{
					V1ggeK9GLII++;
				}
				CIbgeyDc2EU = snapshot;
				GGwgeEIDuRM++;
			}
		}
	}

	public bool TryFlush()
	{
		return SlHg4AfDQQ8(P_0: false);
	}

	public bool FlushNow()
	{
		return SlHg4AfDQQ8(P_0: true);
	}

	private bool SlHg4AfDQQ8(bool P_0)
	{
		BattleSnapshot cIbgeyDc2EU;
		lock (gpSg4fTJxTE)
		{
			cIbgeyDc2EU = CIbgeyDc2EU;
			if (cIbgeyDc2EU == null)
			{
				return false;
			}
			long num = OxigebmXQvu();
			if (!P_0 && LG1geH8TCsH && num - IjBgegRrn7S < ThrottleMs)
			{
				return false;
			}
			CIbgeyDc2EU = null;
			IjBgegRrn7S = num;
			LG1geH8TCsH = true;
			PX6geuAPjac++;
			LastApplied = cIbgeyDc2EU;
		}
		HyTg4zF7MsP(cIbgeyDc2EU);
		return true;
	}

	static BattleRefreshPump()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
