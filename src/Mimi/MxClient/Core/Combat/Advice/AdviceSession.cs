using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

internal sealed class AdviceSession(Func<AdviceBoard, CancellationToken, Task<BattleAdvice?>> decide,
	Action<Action> post, Action refresh, Action? failed = null,
	Action<AdviceNotice>? report = null, Func<AdviceBoard, CancellationToken, Task<string?>>? plan = null,
	int debounceMs = 250) : IDisposable
{
	private readonly StrategySession? _strategy = plan == null ? null : new(plan, post, report, debounceMs);
	internal bool Planning => _strategy?.Pending == true;
	private readonly SemaphoreSlim _gate = new(1, 1);
	private CancellationTokenSource? _pending;
	private AdviceBoard? _current;
	private volatile AdviceBoard? _latest;
	private BattleAdvice? _answer;
	private bool _rechecked;
	internal enum Fallback { Failed, Invalidated, Timeout }
	internal Fallback? FallbackReason { get; private set; }
	internal BattleAdvice? Local => _latest?.Local;
	private bool _preview;
	private bool _disposed;
	internal bool WaitingForModel => _pending != null;

	// 开栏前的动画不消耗联动时间。沿用首次 Ready 的时间，面板刷新或重算不能延长等待。
	internal const int LinkedWaitMs = 8000;
	internal const int CudaLinkedWaitMs = BattleSearch.TimeBudgetMs + 1500;
	// 补位有单独的倒计时。预选从动画开始，开栏后不再等完整的多回合搜索预算。
	internal int CurrentLinkedWaitMs => _current?.Mine[0] is { Hp: 0, MaxHp: > 0 }
		? LinkedWaitMs : _current?.Simulation == null ? LinkedWaitMs : CudaLinkedWaitMs;

	internal bool TryExpireLinkedRequest(BattleSnapshot snapshot, long now)
	{
		if (_pending == null || _preview || snapshot.Phase != DecisionPhase.Ready ||
			snapshot.DecisionOpenedAtMs is not long opened || now - opened < CurrentLinkedWaitMs ||
			_latest is not { Local: { } local } board || !board.StillLegal(board, local.Slot) ||
			!BattleAdvisor.CanChoose(snapshot) || snapshot.State.MyActive is not { } actor ||
			board.BattleStart != snapshot.State.StartedAt || board.Round != snapshot.State.Round ||
			board.Mine[0].Index != actor.Index || board.Mine[0].Species != actor.Id ||
			(board.Mine[0].Hp == 0) != actor.Died || AdviceActionGate.Resolve(snapshot.State, local.Slot) == null)
			return false;

		// 保留当前局面，刷新时不重发请求。Complete 会忽略已取消请求的迟到结果。
		CancelRequest();
		FallbackReason = Fallback.Timeout;
		return true;
	}

	internal void SuspendPresentation() => _latest = null;

	// Even when the overlay is hidden, a settled or submitted turn no longer owns a live request.
	internal void ObserveState(BattleSnapshot snapshot)
	{
		var state = snapshot.State;
		if (!snapshot.InBattle || state.Finished != 0 ||
			(_current?.BattleStart ?? _strategy?.BattleStart) is DateTime start && start != state.StartedAt)
		{
			Update(null);
			return;
		}
		if (snapshot.HasSubmittedSkill || snapshot.Delay is { Active: true, AckAt: not null } ||
			snapshot.Phase == DecisionPhase.Resolving || _current is { } board &&
			(board.Round != state.Round || Changed(board.Mine[0], state.MyActive) || Changed(board.Rival[0], state.RivalActive)))
			Pause();

		static bool Changed(AdvicePet previous, SpiritState? active) => active is { Id: > 0 } &&
			(active.Index != previous.Index || active.Id != previous.Species ||
			active.MaxHp > 0 && active.Died != (previous.Hp == 0 && previous.MaxHp > 0));
	}

	internal void Pause()
	{
		_latest = _current = null;
		_preview = false;
		_answer = null;
		FallbackReason = null;
		CancelRequest();
	}

	// 联动时只发布能实际点选的结果。等待期间本地建议仅供超时检查使用。
	internal BattleAdvice? UpdateForDisplay(AdviceBoard board, bool preview, bool linked)
	{
		var answer = Update(board, preview);
		if (_disposed || preview || answer != null) return answer;
		if (!linked) return board.Local;
		if (WaitingForModel || !board.HasActions) return null;
		if (FallbackReason == Fallback.Invalidated && !_rechecked)
		{
			_rechecked = true;
			report?.Invoke(new(AdviceKind.Warning, $"第 {board.Round + 1} 回合  ·  原选招失效，按最新局面重选"));
			StartRequest(board);
			return null;
		}
		return FallbackReason != null && board.Local is { } local && board.StillLegal(board, local.Slot) ? local : null;
	}

	internal BattleAdvice? Update(AdviceBoard? board, bool preview = false)
	{
		if (_disposed) return null;
		if (board == null)
		{
			Pause();
			_strategy?.Reset();
			return null;
		}
		_strategy?.Observe(board);
		bool openingWindow = _preview && !preview;
		_preview = preview;
		_latest = board;
		if (_current?.SameTurn(board) == true && !board.PanelsChanged(_current) &&
            (board.Simulation == null || board.SamePosition(_current) &&
             board.Simulation.State.SimHistory == _current.Simulation?.State.SimHistory) &&
			_current.Mine[0].CrystalExcited == board.Mine[0].CrystalExcited && _current.Rival[0].CrystalExcited == board.Rival[0].CrystalExcited &&
			(_current.HasActions || !board.HasActions))
		{
			bool lostPlan = (_pending != null || _answer != null) && _current.OpeningPlan != null && _strategy?.Current == null;
			bool staleAnswer = _answer != null && !board.StillLegal(_current, _answer);
			bool stalePreview = openingWindow && _pending != null && !_current.SameBattleState(board);
			if (lostPlan || staleAnswer || stalePreview)
			{
				CancelRequest();
				_answer = null;
				FallbackReason = Fallback.Invalidated;
			}
			if (preview) return null;
			if (openingWindow && _current.HasActions)
			{
				if (_answer != null)
				{
					report?.Invoke(new(AdviceKind.Suggestion, $"{AdviceSummary.ActionName(board, _answer)}  ·  已开栏，预选通过复核"));
				}
				else if (_pending != null)
				{
					report?.Invoke(new(AdviceKind.Waiting, "已开栏，等待 AI 返回"));
				}
			}
			return _answer;
		}
		CancelRequest();
		if (_current?.SameTurn(board) != true) _rechecked = false;
		FallbackReason = null;
		_current = board;
		_answer = null;
		if (board.HasActions) StartRequest(board);
		else report?.Invoke(AdviceSummary.Turn(board, preview));
		return null;
	}

	private void CancelRequest()
	{
		var previous = _pending;
		_pending = null;
		if (previous == null) return;
		try { previous.Cancel(); }
		finally { previous.Dispose(); }
	}

	private void StartRequest(AdviceBoard board)
	{
		FallbackReason = null;
		var input = board with { OpeningPlan = _strategy?.Current };
		_current = input;
		var request = new CancellationTokenSource();
		_pending = request;
		var token = request.Token;
		_ = Task.Run(() => RunAsync(input, request, token));
	}

	private async Task RunAsync(AdviceBoard board, CancellationTokenSource request, CancellationToken token)
	{
		BattleAdvice? answer = null;
		string? failure = null;
		var elapsed = Stopwatch.StartNew();
		try
		{
			await _gate.WaitAsync(token).ConfigureAwait(false);
			try
			{
				token.ThrowIfCancellationRequested();
				if (_latest is { HasActions: true } latest && board.SameTurn(latest))
					board = latest with { OpeningPlan = board.OpeningPlan };
				if (report != null) post(() => ReportRequest(request, board));
				answer = await decide(board, token).WaitAsync(token).ConfigureAwait(false);
			}
			finally { _gate.Release(); }
		}
		catch (OperationCanceledException) { failure = "请求已中止"; }
		catch (AdviceFailure error) { failure = error.Message; }
		catch (Exception) { failure = "本机调用失败"; }
		try { post(() => Complete(request, board, answer, failure, elapsed.Elapsed)); }
		catch (InvalidOperationException) { }
	}

	private void ReportRequest(CancellationTokenSource request, AdviceBoard board)
	{
		if (report == null || !ReferenceEquals(_pending, request) || _latest == null) return;
		report(AdviceSummary.Turn(board, _preview));
	}

	private void Complete(CancellationTokenSource request, AdviceBoard board, BattleAdvice? answer, string? failure, TimeSpan elapsed)
	{
		if (!ReferenceEquals(_pending, request)) return;
		_pending = null;
		request.Dispose();
		_current = board;
		var current = _latest ?? board;
		if (failure != null)
		{
			FallbackReason = Fallback.Failed;
			if (_latest == null) return;
			string label = board.Simulation == null ? "AI 调用失败" : "本地推演不可用";
			report?.Invoke(new(AdviceKind.Warning, $"{label}  ·  {failure}  ·  {elapsed.TotalSeconds:F2} 秒"));
			if (!_preview) (failed ?? refresh)();
			return;
		}
		if (answer == null || !current.StillLegal(board, answer))
		{
			FallbackReason = Fallback.Invalidated;
			if (_latest == null) return;
			report?.Invoke(new(AdviceKind.Warning, answer == null ? "AI 未返回有效建议" : "AI 选招未通过安全复核，已丢弃"));
			if (!_preview) refresh();
			return;
		}
		string? target = answer.Slot < 0 ? Array.Find(board.Mine, pet => pet.Index == -answer.Slot)?.SpeciesName : null;
		_answer = answer with { FromCodex = !answer.LocalFallback, SwitchName = target };
		if (_latest == null) return;
		report?.Invoke(AdviceSummary.Decision(current, _answer, _preview, elapsed));
		if (!_preview) refresh();
	}

	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		_strategy?.Reset();
		_latest = _current = null;
		_answer = null;
		CancelRequest();
	}
}
