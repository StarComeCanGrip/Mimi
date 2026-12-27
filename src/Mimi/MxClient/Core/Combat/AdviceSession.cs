using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

internal sealed class AdviceSession(Func<AdviceBoard, CancellationToken, Task<BattleAdvice?>> decide,
	Action<Action> post, Action refresh, Action? failed = null, int timeoutMs = 15000,
	Action<string>? report = null, Func<AdviceBoard, CancellationToken, Task<string?>>? plan = null,
	int strategyTimeoutMs = 35000, int debounceMs = 250) : IDisposable
{
	private readonly StrategySession? _strategy = plan == null ? null : new(plan, post, report, strategyTimeoutMs, debounceMs);
	internal bool Planning => _strategy?.Pending == true;
	private const int PreviewTimeoutMs = 45000;
	private readonly SemaphoreSlim _gate = new(1, 1);
	private CancellationTokenSource? _pending;
	private AdviceBoard? _current;
	private volatile AdviceBoard? _latest;
	private BattleAdvice? _answer;
	private bool _preview;
	private bool _disposed;
	internal bool WaitingForModel => _pending != null;

	internal void SuspendPresentation() => _latest = null;
	internal void Pause()
	{
		_latest = _current = null;
		_preview = false;
		_answer = null;
		CancelRequest();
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
		if (_current?.SameTurn(board) == true && (_current.HasActions || !board.HasActions))
		{
			if (_current.OpeningPlan != null && _strategy?.Current == null)
			{
				CancelRequest();
				_answer = null;
			}
			if (_answer != null && !board.StillLegal(_current, _answer.Slot)) _answer = null;
			if (preview) return null;
			if (openingWindow && _current.HasActions)
			{
				if (_pending != null && (_pending.IsCancellationRequested || !_current.SameBattleState(board))) CancelRequest();
				if (_answer != null)
				{
					report?.Invoke($"第 {board.Round + 1} 回合已开放，直接使用预选：{AdviceSummary.Choice(board, _answer)}");
				}
				else if (_pending != null)
				{
					_pending.CancelAfter(timeoutMs);
					report?.Invoke($"第 {board.Round + 1} 回合已开放，继续等待原请求，不重发。");
				}
				else report?.Invoke($"第 {board.Round + 1} 回合预选无效或不可用，直接转本地，不重发。");
			}
			return _answer;
		}
		CancelRequest();
		_current = board;
		_answer = null;
		if (board.HasActions) StartRequest(board);
		else report?.Invoke(AdviceSummary.Describe(board));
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
		var input = board with { OpeningPlan = _strategy?.Current };
		_current = input;
		var request = new CancellationTokenSource();
		_pending = request;
		var token = request.Token;
		request.CancelAfter(_preview ? PreviewTimeoutMs : timeoutMs);
		_ = Task.Run(() => RunAsync(input, request, token));
	}

	private async Task RunAsync(AdviceBoard board, CancellationTokenSource request, CancellationToken token)
	{
		BattleAdvice? answer = null;
		string failure = "未返回有效建议";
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
		catch (OperationCanceledException) { }
		catch (AdviceFailure error) { failure = error.Message; }
		catch (Exception) { failure = "本机调用失败"; }
		try { post(() => Complete(request, board, answer, failure, elapsed.Elapsed)); }
		catch (InvalidOperationException) { }
	}

	private void ReportRequest(CancellationTokenSource request, AdviceBoard board)
	{
		if (report == null || !ReferenceEquals(_pending, request) || _latest == null) return;
		report(AdviceSummary.Describe(board));
		if (_preview) report(board.Round == 0 ? "已收到双方阵容，加载期间提前推理首招和本局策略。" :
			"战报已结算，动画期间提前推理下一回合。");
		if (board.OpeningPlan == null) report($"实时选招 Skill：{CodexBattleAdvisor.SkillName}（微端内置）");
		report($"正在请求 AI 决定第 {board.Round + 1} 回合行动…");
	}

	private void Complete(CancellationTokenSource request, AdviceBoard board, BattleAdvice? answer, string failure, TimeSpan elapsed)
	{
		if (!ReferenceEquals(_pending, request)) return;
		_pending = null;
		bool timedOut = request.IsCancellationRequested;
		request.Dispose();
		_current = board;
		var current = _latest ?? board;
		if (timedOut || answer == null || !board.Allows(answer.Slot))
		{
			if (_latest == null) return;
			report?.Invoke($"AI {(timedOut ? "请求超时" : failure)}（{elapsed.TotalSeconds:F1}秒），保留本地判断");
			if (!_preview) failed?.Invoke();
			return;
		}
		if (!current.StillLegal(board, answer.Slot))
		{
			if (_latest == null) return;
			report?.Invoke("当前PP、防控或保宠条件不支持该建议，采用本地判断");
			if (!_preview) refresh();
			return;
		}
		string? target = answer.Slot < 0 ? Array.Find(board.Mine, pet => pet.Index == -answer.Slot)?.SpeciesName : null;
		_answer = answer with { FromCodex = true, SwitchName = target };
		if (_preview)
		{
			if (_latest != null) report?.Invoke($"第 {board.Round + 1} 回合已预选（{elapsed.TotalSeconds:F1}秒）：{AdviceSummary.Choice(current, _answer)}。等待游戏允许点选。");
			return;
		}
		if (_latest == null) return;
		report?.Invoke($"AI 建议（{elapsed.TotalSeconds:F1}秒）：{AdviceSummary.Choice(current, _answer)}");
		refresh();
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
