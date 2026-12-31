using System;
using System.Drawing;
using System.Linq;

namespace MxClient.Core.Combat;

internal readonly record struct MatchLabel(string Text, int X, int Y);
internal readonly record struct MatchClick(MatchLabel Button, string? Mode, bool Dismiss);
internal enum MatchPhase { Lobby, Waiting, Playing, Results }

// UI thread only. A screen can request a click, but only battle state can authorize settlement.
internal sealed class AutoMatchSession
{
    internal MatchPhase Phase { get; private set; }
    internal int Completed { get; private set; }
    internal bool NeedsScreen => Phase is MatchPhase.Lobby or MatchPhase.Results;
    private byte? _combatType;
    private string? _mode;
    private MatchLabel? _start;
    private MatchLabel? _previous;
    private string? _previousMode;
    private Size _size;
    private string? _dismissed;

    internal void Waiting()
    {
        if (Phase == MatchPhase.Playing) return;
        Phase = MatchPhase.Waiting;
        ResetFrame();
    }

    internal void TimedOut()
    {
        if (Phase == MatchPhase.Waiting) Phase = MatchPhase.Lobby;
        ResetFrame();
    }

    internal bool Observe(BattleSnapshot snapshot, AdviceLinkSession link)
    {
        if (snapshot.State.Finished != 0 || !snapshot.InBattle)
        {
            if (Phase != MatchPhase.Playing) return true;
            if (snapshot.State.Finished == 0 || !link.SameBattle(snapshot)) return false;
            Phase = MatchPhase.Results;
            Completed++;
            _dismissed = null;
            link.Arm();
            return true;
        }
        byte type = snapshot.State.CombatType;
        if (type is not (17 or 21 or 23) || _combatType.HasValue && _combatType != type ||
            _mode != null && !MatchesMode(type, _mode) ||
            Phase == MatchPhase.Playing && !link.Matches(snapshot) ||
            Phase == MatchPhase.Results) return false;
        _combatType = type;
        Phase = MatchPhase.Playing;
        ResetFrame();
        return true;
    }

    internal void ResetFrame() => _previous = null;

    private static bool MatchesMode(byte type, string mode) => (type == 21) == (mode == "系别");

    private static bool Near(MatchLabel a, MatchLabel b) =>
        a.Text == b.Text && Math.Abs(a.X - b.X) <= 8 && Math.Abs(a.Y - b.Y) <= 8;

    private static readonly string[] Modes = ["天梯", "系别", "巅峰", "回忆"];
    private static readonly string[] Blockers = ["购买", "充值", "支付", "花费", "消耗", "确认退出", "是否", "取消", "匹配中", "正在匹配", "断开连接", "重新登录", "验证码", "防沉迷"];
    private static readonly string[] Results = ["战斗胜利", "战斗失败", "战斗结束", "对战胜利", "对战失败", "比赛结束", "对战结算", "比赛结算", "战斗结算", "获得积分", "本局积分", "本场积分"];

    internal MatchClick? ReadScreen(MatchLabel[] labels, Size size)
    {
        var previous = _previous;
        ResetFrame();
        if (!NeedsScreen || labels.Length == 0) return null;
        var lines = labels.Select(l => l with { Text = string.Concat(l.Text.Where(c => !char.IsWhiteSpace(c))) }).ToArray();
        bool Contains(string phrase) => lines.Any(l => l.Text.Contains(phrase, StringComparison.Ordinal));
        if (Blockers.Any(Contains)) return null;
        var modes = Modes.Where(Contains).ToArray();
        if (modes.Length > 1 || modes.Length == 1 && (_mode != null && _mode != modes[0] ||
            _combatType is { } known && !MatchesMode(known, modes[0]))) return null;
        var buttons = lines.Where(l => l.X > 0 && l.X < size.Width && l.Y > size.Height / 3 && l.Y < size.Height).ToArray();
        var rematch = buttons.Where(l => l.Text is "再来一局" or "再次匹配" or "继续匹配" or "重新匹配").ToArray();
        bool result = rematch.Length > 0 || Results.Any(Contains) || lines.Any(l => l.Text is "胜利" or "失败" or "平局" or "结算");
        bool dismiss = false;
        string? mode = null;
        MatchLabel[] candidates;
        if (result)
        {
            if (Phase != MatchPhase.Results) return null;
            candidates = rematch;
            if (candidates.Length == 0)
            {
                dismiss = true;
                candidates = buttons.Where(l => l.Text is "确定" or "确认" or "继续" or "返回大厅" or "完成" or "返回" or "点击继续").ToArray();
            }
        }
        else
        {
            if (modes.Length != 1) return null;
            mode = modes[0];
            candidates = buttons.Where(l => l.Text is "开始匹配" or "匹配对战" or "匹配战斗" or "寻找对手" or "匹配" or "开始战斗" or "立即匹配"
                or "匹配对手" or "开始对战" or "开始比赛" or "进入匹配" or "单人匹配").ToArray();
        }
        if (candidates.Length != 1) return null;
        var target = candidates[0];
        if (dismiss && target.Text == _dismissed || !result && _start is { } start && !Near(start, target)) return null;
        if (previous == null || _previousMode != mode || _size != size || !Near(previous.Value, target))
        {
            _previous = target;
            _previousMode = mode;
            _size = size;
            return null;
        }
        return new MatchClick(target, mode, dismiss);
    }

    internal void Commit(MatchClick click)
    {
        if (click.Dismiss) _dismissed = click.Button.Text;
        else
        {
            if (click.Mode != null) { _mode = click.Mode; _start = click.Button; }
            Waiting();
        }
    }
}
