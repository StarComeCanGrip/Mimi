using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

internal sealed class AdviceSession(Func<AdviceBoard, CancellationToken, Task<BattleAdvice?>> decide,
	Action<Action> post, Action refresh, Action? failed = null, int debounceMs = 180, int timeoutMs = 18000,
	Action<string>? report = null) : IDisposable
{
	private readonly SemaphoreSlim _gate = new(1, 1);
	private CancellationTokenSource? _pending;
	private AdviceBoard? _current;
	private volatile AdviceBoard? _latest;
	private BattleAdvice? _answer;
	private DateTime? _battleStart;
	private string? _openingPlan;
	private bool _disposed;
	internal bool WaitingForModel => _pending != null;

	internal void Pause() => _latest = null;

	internal BattleAdvice? Update(AdviceBoard? board)
	{
		if (_disposed) return null;
		_latest = board;
		if (board != null && _current?.SameTurn(board) == true && (_current.HasActions || !board.HasActions))
			return _answer != null && board.StillLegal(_current, _answer.Slot) ? _answer : null;
		_pending?.Cancel();
		_pending?.Dispose();
		_pending = null;
		_current = board;
		_answer = null;
		if (board is { HasActions: true })
		{
			if (_battleStart != board.BattleStart)
			{
				_battleStart = board.BattleStart;
				_openingPlan = null;
			}
			var input = board with { OpeningPlan = _openingPlan };
			var request = new CancellationTokenSource();
			_pending = request;
			var token = request.Token;
			_ = Task.Run(() => RunAsync(input, request, token));
		}
		else if (board != null) report?.Invoke(AdviceSummary.Describe(board));
		return null;
	}

	private async Task RunAsync(AdviceBoard board, CancellationTokenSource request, CancellationToken token)
	{
		BattleAdvice? answer = null;
		string failure = "未返回有效建议";
		var elapsed = Stopwatch.StartNew();
		try
		{
			await Task.Delay(debounceMs, token).ConfigureAwait(false);
			await _gate.WaitAsync(token).ConfigureAwait(false);
			try
			{
				token.ThrowIfCancellationRequested();
				request.CancelAfter(timeoutMs);
				elapsed.Restart();
				if (_latest is { HasActions: true } latest && board.SameTurn(latest))
					board = latest with { OpeningPlan = board.OpeningPlan };
				if (report != null) post(() =>
				{
					if (!ReferenceEquals(_pending, request) || _latest == null) return;
					report(AdviceSummary.Describe(board));
					report(board.OpeningPlan == null ? "正在请求 Codex 评估双方阵容、制定本局策略…" : "正在请求 Codex 根据最新局面调整选招…");
				});
				answer = await decide(board, token).ConfigureAwait(false);
			}
			finally { _gate.Release(); }
		}
		catch (OperationCanceledException) { }
		catch (AdviceFailure error) { failure = error.Message; }
		catch (Exception) { failure = "本机调用失败"; }
		try { post(Complete); }
		catch (InvalidOperationException) { }

		void Complete()
		{
			if (!ReferenceEquals(_pending, request)) return;
			_pending = null;
			request.Dispose();
			_current = board;
			if (token.IsCancellationRequested || answer == null || !board.Allows(answer.Slot))
			{
				if (_latest == null) return;
				report?.Invoke($"Codex {(token.IsCancellationRequested ? "请求超时" : failure)}（{elapsed.Elapsed.TotalSeconds:F1}秒），保留本地判断");
				failed?.Invoke();
				return;
			}
			if (_openingPlan == null && answer.Plan != null)
			{
				_openingPlan = answer.Plan;
				report?.Invoke("本局策略：" + _openingPlan);
			}
			string? target = answer.Slot < 0 ? Array.Find(board.Mine, pet => pet.Index == -answer.Slot)?.SpeciesName : null;
			_answer = answer with { FromCodex = true, SwitchName = target };
			if (_latest is not { } current) return;
			if (!current.StillLegal(board, answer.Slot))
			{
				report?.Invoke("原建议已不适用，采用当前本地判断");
				return;
			}
			report?.Invoke($"Codex 建议（{elapsed.Elapsed.TotalSeconds:F1}秒）：{AdviceSummary.Choice(current, _answer)}");
			refresh();
		}
	}

	public void Dispose()
	{
		Update(null);
		_disposed = true;
	}
}
