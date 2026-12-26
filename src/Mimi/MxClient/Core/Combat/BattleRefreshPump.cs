using System;

namespace MxClient.Core.Combat;

public sealed class BattleRefreshPump
{
	private readonly object _gate = new();
	private readonly Action<BattleSnapshot> _apply;
	private readonly Func<long> _clock;
	private BattleSnapshot? _pending;
	private BattleSnapshot? _lastApplied;
	private long _lastFlush;
	private long _posted;
	private long _applied;
	private long _coalesced;

	public BattleRefreshPump(Action<BattleSnapshot> apply, Func<long>? clock = null, int throttleMs = 33)
	{
		_apply = apply ?? throw new ArgumentNullException(nameof(apply));
		_clock = clock ?? (() => Environment.TickCount64);
		ThrottleMs = Math.Max(0, throttleMs);
	}

	public int ThrottleMs { get; set; }
	public long Posted { get { lock (_gate) return _posted; } }
	public long Applied { get { lock (_gate) return _applied; } }
	public long Coalesced { get { lock (_gate) return _coalesced; } }
	public BattleSnapshot? Pending { get { lock (_gate) return _pending; } }
	public BattleSnapshot? LastApplied { get { lock (_gate) return _lastApplied; } }
	public bool HasPending => Pending != null;

	public void Post(BattleSnapshot snapshot)
	{
		if (snapshot == null) return;
		lock (_gate)
		{
			if (_lastApplied != null && snapshot.Version <= _lastApplied.Version) return;
			if (_pending != null && snapshot.Version <= _pending.Version) return;
			if (_pending != null) _coalesced++;
			_pending = snapshot;
			_posted++;
		}
	}

	public bool TryFlush() => Flush(force: false);

	public bool FlushNow() => Flush(force: true);

	private bool Flush(bool force)
	{
		BattleSnapshot snapshot;
		lock (_gate)
		{
			if (_pending == null) return false;
			snapshot = _pending;
			long now = _clock();
			if (!force && _lastApplied != null && now - _lastFlush < ThrottleMs) return false;
			_pending = null;
			_lastFlush = now;
			_lastApplied = snapshot;
			_applied++;
		}
		_apply(snapshot);
		return true;
	}
}
