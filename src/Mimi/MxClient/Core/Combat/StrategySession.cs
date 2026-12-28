using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

// Only Observe, Reset and the posted completion touch session state, all on the UI thread.
internal sealed class StrategySession(Func<AdviceBoard, CancellationToken, Task<string?>> plan,
	Action<Action> post, Action<string>? report, int debounceMs = 250)
{
	private AdviceBoard? _last;
	private uint _requestedRound;
	private string? _deferred;
	private CancellationTokenSource? _pending;
	private int _version;
	internal string? Current { get; private set; }
	internal bool Pending => _pending != null;
	internal DateTime? BattleStart => _last?.BattleStart;

	internal void Observe(AdviceBoard board)
	{
		string? change = Change(_last, board);
		_last = board;
		if (change != null)
		{
			Invalidate();
			_deferred = change;
		}
		if (!board.HasActions || Pending || Current != null) return;
		// Drop stale plans immediately. Batch volatile PP/HP events, but never defer a roster change.
		if ((_deferred is null or PpEvent or HpEvent) && board.Round < _requestedRound + 3) return;
		change = _deferred ?? "重试";
		_deferred = null;
		_requestedRound = board.Round;
		int version = ++_version;
		var request = _pending = new CancellationTokenSource();
		var token = request.Token;
		report?.Invoke($"全局分析 v{version}（{change}），实时选招独立进行。");
		_ = Task.Run(async () =>
		{
			var timer = Stopwatch.StartNew();
			string? result = null;
			try
			{
				await Task.Delay(debounceMs, token).ConfigureAwait(false);
				token.ThrowIfCancellationRequested();
				result = await plan(board, token).WaitAsync(token).ConfigureAwait(false);
			}
			catch (Exception) { /* An unavailable planner must not fail a turn. */ }
			try
			{
				post(() =>
				{
					if (_pending != request || version != _version) return;
					_pending = null;
					Current = token.IsCancellationRequested ? null : result;
					request.Dispose();
					report?.Invoke($"全局策略 v{version}（{timer.Elapsed.TotalSeconds:F1}秒）" +
						(Current == null ? "不可用，实时端独立判断。" : "：" + Current));
				});
			}
			catch (InvalidOperationException) { }
		});
	}

	internal void Reset()
	{
		_last = null;
		_deferred = null;
		_requestedRound = 0;
		Invalidate();
	}

	private void Invalidate()
	{
		Current = null;
		var old = _pending;
		_pending = null;
		if (old == null) return;
		try { old.Cancel(); }
		finally { old.Dispose(); }
	}

	private const string PpEvent = "技能耗空或恢复";
	private const string HpEvent = "进出残血线";

	internal static string? Change(AdviceBoard? before, AdviceBoard now)
	{
		if (before == null || before.BattleStart != now.BattleStart) return "新对局";
		if (now.PanelsChanged(before)) return "背包面板更新";
		string? resource = null;
		return Team(before.Mine, now.Mine) ?? Team(before.Rival, now.Rival) ?? resource;

		string? Team(AdvicePet[] previous, AdvicePet[] team)
		{
			if (previous.Length != team.Length) return "阵容变化";
			foreach (var pet in team)
			{
				var old = Array.Find(previous, candidate => candidate.Index == pet.Index);
				if (old == null || old.Species != pet.Species) return "阵容变化";
				if ((old.Hp == 0) != (pet.Hp == 0)) return "阵亡或复活";
				if (pet.Hp == 0) continue;
				if (old.TalentId != pet.TalentId || old.TalentLevel != pet.TalentLevel ||
					!old.Moves().Select(m => m.Id).SequenceEqual(pet.Moves().Select(m => m.Id))) return "配招或血脉变化";
				if (old.CrystalExcited != pet.CrystalExcited && pet.Active) return "水晶形态变化";
				if ((old.Growth?.Contains("协奏") == true) != (pet.Growth?.Contains("协奏") == true)) return "协奏变化";
				if (!old.Moves().Select(m => m.Pp == 0).SequenceEqual(pet.Moves().Select(m => m.Pp == 0))) resource = PpEvent;
				if ((old.Hp * 4 <= old.MaxHp) != (pet.Hp * 4 <= pet.MaxHp)) resource ??= HpEvent;
			}
			return null;
		}
	}
}
