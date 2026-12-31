using System;
using MxClient.Core.Combat;

namespace MxClient.UI.BattleAssistant;

// 只在控制台进程中保留最近一次局面和后台策略，切换视图不触发模型请求。
internal sealed class AdviceConsoleView(bool color)
{
	private AdviceNotice? _turn;
	private AdviceNotice? _strategy;
	internal bool Expanded { get; private set; }

	internal string Toggle()
	{
		Expanded = !Expanded;
		return Expanded ? "\r\n  ── 详细模式  ·  估伤仅供参考  ·  F2 收起 ──\r\n" + Details() :
			"\r\n  ── 精简模式  ·  F2 查看当前局面详情 ──\r\n";
	}

	internal string Render(AdviceNotice notice)
	{
		switch (notice.Kind)
		{
			case AdviceKind.Turn:
				_turn = notice;
				return "\r\n" + Row(notice, "当前对阵", 97) + (Expanded ? Details() : "");
			case AdviceKind.Strategy:
				_strategy = notice;
				return Expanded ? Row(notice, "全局策略", 90) : "";
			case AdviceKind.End:
				_turn = _strategy = null;
				return Row(notice, "对局结束", 97);
			case AdviceKind.Preview: return Row(notice, "AI  预选", 96);
			case AdviceKind.Suggestion: return Row(notice, "AI  建议", 96);
			case AdviceKind.Waiting: return Row(notice, "等待中  ", 93);
			case AdviceKind.Warning: return Row(notice, "请留意  ", 93);
			case AdviceKind.Clicked: return Row(notice, "已点选  ", 92);
			default: return Row(notice, "运行状态", 37);
		}
	}

	private string Details()
	{
		string result = _turn?.Details is { } text ? Row(_turn with { Text = text }, "局面详情", 37) : "";
		return _strategy == null ? result : result + Row(_strategy, "全局策略", 90);
	}

	private string Row(AdviceNotice notice, string label, int tone)
	{
		string Paint(string value, int code) => color ? $"\u001b[{code}m{value}\u001b[0m" : value;
		string text = notice.Text.Replace("\u001b", "").Replace("\r", "").Replace("\n", "\r\n                      ");
		if (notice.Kind == AdviceKind.Clicked) text = Paint(text, tone);
		return $"  {Paint(notice.Time, 90)}  {Paint(label, tone)}  {text}\r\n";
	}
}
