using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.Controls;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private sealed class AutoMatchRun(BattleWatcher watcher, FlashActiveXHost host) : IDisposable
    {
        internal readonly uint Account = watcher.MyUin;
        internal readonly int Room = watcher.Room;
        internal readonly int StopRevision = watcher.MatchQueueStatus.StopRevision;
        internal int TimeoutRevision = watcher.MatchQueueStatus.TimeoutRevision;
        internal readonly long LastStart = watcher.LastStartReplyAt;
        internal readonly nint Window = host.Handle;
        internal readonly AutoMatchSession Session = new();
        internal readonly Timer Scan = new() { Interval = 750 };
        internal readonly MatchButtonReader Reader = new();
        internal bool Reading;
        internal bool UnknownScreen;

        public void Dispose()
        {
            Scan.Dispose();
            Reader.Dispose();
        }
    }

    private AutoMatchRun? _autoMatch;

    private void DisposeAutoMatch()
    {
        var run = _autoMatch;
        _autoMatch = null;
        run?.Dispose();
    }

    private void ToggleAutoMatch()
    {
        if (_autoMatch != null)
        {
            StopAdviceLink("已恢复手动操作。如已排队，可在游戏内取消匹配。");
            return;
        }
        if (_battleWatcher is not { SceneReady: true, MyUin: not 0, ReplayActive: false, RoutineBattleLease: false } watcher ||
            _gameFlashHost is not { IsHandleCreated: true, IsDisposed: false } host ||
            SnapshotMode || IsRoutineRunning() || C6SUb93R86() || _changingRoom || _resourceCloseInProgress)
        {
            SetStatus("请先登录并打开游戏匹配页面，回放或自动任务期间无法挂机");
            return;
        }
        var account = watcher.MyUin;
        var room = watcher.Room;
        var stopRevision = watcher.MatchQueueStatus.StopRevision;
        if (ApplicationStartup.GetConfig() is not { UseCodexAdvice: true, ShowBattleAdvice: true })
            _aiAssistantPanel.EnableOnlineAdvice(this);
        if (!CanArmAdvice()) return;
        if (MessageBox.Show(this,
            "请先选好队伍和模式，停在匹配页。开启后会自动匹配、选招、换宠、确认结算并继续下一局，持续消耗模型额度。" + AdviceWaitText + "，超时或调用失败时使用可执行的本地推荐。\n\n局外使用 Windows 简体中文识别游戏按钮，识别不清时等待手动处理。最小化暂停点选，切出窗口仍会操作。点击「停止挂机」结束，已排队时需在游戏内取消。确认开启？",
            "AI挂机", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        var current = watcher.Snapshot;
        if (watcher != _battleWatcher || host != _gameFlashHost || !CanArmAdvice() ||
            watcher.MyUin != account || watcher.Room != room || !watcher.SceneReady || watcher.ServerBattleStuck ||
            watcher.MatchQueueStatus.StopRevision != stopRevision || !host.IsHandleCreated || !host.HasMatchWindow(host.Handle, host.ClientSize) ||
            watcher.InBattle && (!CanLinkAdvice() || current is not { InBattle: true, State.Finished: 0, State.CombatType: 17 or 21 or 23 }))
        {
            SetStatus("游戏窗口或对局状态不适合挂机，请在匹配页重试");
            return;
        }
        try
        {
            var run = new AutoMatchRun(watcher, host);
            if (_adviceLink.Enabled) StopAdviceLink("已切换为连续挂机");
            _autoMatch = run;
            ArmAdviceLink(watcher, current);
            if (_adviceLink.Linked && !run.Session.Observe(current!, _adviceLink))
            {
                StopAdviceLink("当前对局不支持挂机");
                return;
            }
            else if (watcher.MatchQueueStatus.Pending) run.Session.Waiting();
            run.Scan.Tick += ScanMatchScreen;
            run.Scan.Start();
            ReportAdviceAction("AI挂机已开启，点击「停止挂机」可随时停止");
            RefreshBattleAdvice();
        }
        catch (Exception)
        {
            DisposeAutoMatch();
            if (_adviceLink.Enabled) StopAdviceLink("AI挂机启动失败，联动停止");
            else SetStatus("AI挂机启动失败，请检查 Windows 文字识别组件");
        }
    }

    private bool CheckAutoMatch(AutoMatchRun run)
    {
        if (_autoMatch != run) return false;
        var watcher = _battleWatcher;
        if (watcher == null || watcher != _linkWatcher || !CanArmAdvice() || !watcher.SceneReady ||
            watcher.MyUin != run.Account || watcher.Room != run.Room || watcher.ServerBattleStuck ||
            _changingRoom || _resourceCloseInProgress || _gameFlashHost is not { IsHandleCreated: true } host || host.Handle != run.Window)
        {
            StopAdviceLink("游戏连接、窗口或操作模式发生变化");
            return false;
        }
        var queue = watcher.MatchQueueStatus;
        if (queue.StopRevision != run.StopRevision || watcher.LastStartReplyAt != run.LastStart && watcher.LastStartCode != 0)
        {
            StopAdviceLink("匹配取消或未成功，请检查游戏提示");
            return false;
        }
        if (run.TimeoutRevision != queue.TimeoutRevision)
        {
            run.TimeoutRevision = queue.TimeoutRevision;
            if (!queue.Pending && !watcher.InBattle && !ApplicationStartup.GetConfig().AutoContinueMatch)
            {
                run.Session.TimedOut();
                ReportAdviceAction("匹配超时，等待原匹配页面重新出现");
            }
        }
        if (queue.Pending && run.Session.NeedsScreen)
        {
            run.Session.Waiting();
            ReportAdviceAction("AI挂机正在等待匹配结果");
        }
        return true;
    }

    private bool CanScanMatch(AutoMatchRun run, FlashActiveXHost host, Size size) =>
        CheckAutoMatch(run) && run.Session.NeedsScreen && !_adviceLink.Linked &&
        _battleWatcher is { InBattle: false } && _battleRefreshPump?.HasPending != true &&
        Visible && Enabled && WindowState != FormWindowState.Minimized && host.HasMatchWindow(run.Window, size);

    // This timer only reads out-of-battle screens. Turn selection stays driven by battle snapshots.
    private async void ScanMatchScreen(object? sender, EventArgs args)
    {
        if (_autoMatch is not { } run || sender != run.Scan || run.Reading) return;
        run.Reading = true;
        try
        {
            if (!CheckAutoMatch(run) || !run.Session.NeedsScreen) return;
            var host = _gameFlashHost!;
            var size = host.ClientSize;
            var completed = run.Session.Completed;
            if (!CanScanMatch(run, host, size)) { run.Session.ResetFrame(); return; }
            var revision = run.TimeoutRevision;
            using var image = await Task.Run(() => FlashActiveXHost.CaptureMatchWindow(run.Window, size));
            if (completed != run.Session.Completed || !CanScanMatch(run, host, size)) return;
            var labels = await Task.Run(() => run.Reader.ReadAsync(image));
            if (completed != run.Session.Completed || !CanScanMatch(run, host, size) || revision != run.TimeoutRevision)
            {
                run.Session.ResetFrame();
                return;
            }
            if (run.Session.ReadScreen(labels, size) is not { } click)
            {
                if (!run.UnknownScreen)
                    ReportAdviceAction("AI挂机等待明确的匹配或结算按钮，识别不到时可手动点击");
                run.UnknownScreen = true;
                return;
            }
            run.UnknownScreen = false;
            var button = click.Button;
            using var latest = await Task.Run(() => FlashActiveXHost.CaptureMatchWindow(run.Window, size));
            if (completed != run.Session.Completed || !CanScanMatch(run, host, size) ||
                revision != run.TimeoutRevision || !MatchButtonReader.SameButton(image, latest, button)) return;
            run.Session.Commit(click);
            if (!host.ClickMatchButton(run.Window, size, new Point(button.X, button.Y)))
            {
                StopAdviceLink("游戏窗口变化或鼠标正在操作，未点击");
                return;
            }
            if (_autoMatch == run) ReportAdviceAction($"AI挂机已点「{button.Text}」，等待游戏响应");
        }
        catch (Exception error)
        {
            if (_autoMatch == run)
                StopAdviceLink(error is InvalidOperationException ? error.Message : "游戏画面识别失败，请手动接管");
        }
        finally { run.Reading = false; }
    }
}
