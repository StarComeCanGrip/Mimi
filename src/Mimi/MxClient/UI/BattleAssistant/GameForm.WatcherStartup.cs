using System;
using System.IO;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Net;
using MxClient.Core.Server;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private void InitializeBattleWatcher()
    {
        var callbacks = new CallbackScope239_0 { d3r00k5qmsb = this };
        _battleWatcher = new BattleWatcher();
        MPqlw9vZtN(_battleWatcher);
        _battleWatcher.GetQueryObservations().vVFyQtH5cyy = qtOILAAUid;
        _battleWatcher.Tap.fW4yXRuu5XY(ApplicationStartup.GetConfig().RejectStallChallenges);
        cOu7ZsqKh7(ApplicationStartup.GetConfig().RejectStallChallenges);
        Disposed += (_, _) => cOu7ZsqKh7(false);
        callbacks.eUM002UpnRb = _battleWatcher;
        _battleWatcher.Tap.CanRetryMatch = callbacks.CanRetryMatchViaRelay;
        _battleWatcher.Tap.fuRyXkERg26(callbacks.hmC00wCdqHt);
        _battleWatcher.BlacklistedLadderSkipped += callbacks.cUX00h1blfQ;
        _battleWatcher.BlacklistQuotaExhausted += OnBlacklistQuotaExhausted;
        _battleWatcher.Tap.PeYyXTYtHPg(callbacks.oAo00XGApMl);
        wTUlDiFeW2();
        ConfigureBattleWatcher(_battleWatcher);
        LoadNonDeletableData();
        BindBattleWatcherEvents(_battleWatcher, callbacks);
        bool started = _battleWatcher.Start();
        qtOILAAUid("sniffer start=" + started + " err=" + _battleWatcher.LastError);
        StartWatcherDiagnostics(callbacks);
    }

    private void ConfigureBattleWatcher(BattleWatcher watcher)
    {
        var config = ApplicationStartup.GetConfig();
        watcher.SetDelayDetection(config.IsStuckMonitor);
        watcher.RecordFrames = config.RecordBattles;
        watcher.RecordFilter = static (battleType, rival) =>
        {
            var options = ApplicationStartup.GetConfig();
            return RecordPolicy.ShouldRecord(battleType, rival, options.RecordLadder, options.RecordElement, options.RecordFree, options.RecordWild);
        };
        watcher.Broadcast.ShowExtras = true;
        watcher.Remodel = RemodelConfig.FromJson(HpAWnmeFlV().ToJson());
        rSQl0xUNnK();
        vGOWOWhjHZ();
        watcher.SetVipImitation(config.VipImitation);
        watcher.SetAnimBlock(config.AnimBlock);
        TbSw7yLQjI = config.VipImitation;
        watcher.VipStatusKnown += status =>
        {
            if (status == 0)
                PostWatcherCallback(BqraiUeyiN);
        };
        watcher.CardProbeEnabled = config.IsCardModelProbe;
        watcher.SwapFixEnabled = config.IsSwapFix;
        watcher.SetResistSwapRefresh(config.ResistSwapRefresh);
        watcher.SetDeathDedup(config.IsDedupDeath);
    }

    private static void LoadNonDeletableData()
    {
        if (NonDeletableStore.All.Count == 0)
        {
            int loaded = NonDeletableStore.LoadFromCatalog(GameData.Current);
            if (loaded > 0)
                qtOILAAUid("non-deletable scan=" + loaded);
        }
        try
        {
            string path = AppConfig.OwnPath("non_deletable.json", seedFromMingxi: true);
            if (!File.Exists(path) || !NonDeletableStore.LoadJson(path, out _) || !NonDeletableStore.NeedsMigration)
                return;
            string backup = path + ".before-v2.bak";
            if (!File.Exists(backup))
                File.Copy(path, backup);
            NonDeletableStore.SaveJson(path);
        }
        catch
        {
        }
    }

    private void BindBattleWatcherEvents(BattleWatcher watcher, CallbackScope239_0 callbacks)
    {
        watcher.EmergencyDetected += message => PostWatcherCallback(() => OnEmergencyDetected(message));
        watcher.Log += WriteWatcherLog;
        watcher.Notice += SetStatus;
        watcher.Filter.Enabled = ApplicationStartup.GetConfig().IsCombatMode || VLgZ0jyQ4k();
        watcher.SetCombatMode(ApplicationStartup.GetConfig().IsCombatMode || VLgZ0jyQ4k(), !VLgZ0jyQ4k());
        watcher.QqMismatch += (account, message) => PostWatcherCallback(() => bpnnzkHUkh(account, message));
        watcher.VipHealRejected += callbacks.cv800RIrEY9;
        watcher.SnapshotChanged += QueueBattleRefresh;
        MimiPresence.StateProvider = GetWindowPresence;
        watcher.SceneChanged += OnWatcherSceneChanged;
        watcher.SceneRequested += (source, target) =>
        {
            seiqvDrI90(target);
            ResPrefetch.OnSceneRequested(source, target);
        };
    }

    private void PostWatcherCallback(Action callback)
    {
        if (IsDisposed || Disposing || !IsHandleCreated)
            return;
        try
        {
            BeginInvoke(() =>
            {
                if (!IsDisposed && !Disposing)
                    callback();
            });
        }
        catch (InvalidOperationException)
        {
        }
    }

    private void OnBlacklistQuotaExhausted(uint account, string category, int count)
    {
        PostWatcherCallback(() =>
        {
            string reason = category switch
            {
                "stall" => "卡加载 / 不进场",
                "fleet" => "天梯车队",
                "delay" => "故意拖延",
                _ => "被多位奶龙用户标记"
            };
            string detail = count > 0 ? $"（{count} 人标记）" : "";
            SetStatus($"本局对手 {account} 在共享黑名单：{reason}{detail}，今日避让已用完，本局正常进行");
            ThemedMessageBox.KxVDa71I1h(this, $"本局对手 QQ {account} 在共享黑名单。\r\n\r\n原因：{reason}{detail}\r\n\r\n今天的避让次数已用完（每天 2 次，避免被洛克判成卡人），本局正常进行。",
                ClientBrand.Name + " · 黑名单提醒", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        });
    }

    private static void WriteWatcherLog(string message)
    {
        bool trace = message.StartsWith("card-probe", StringComparison.Ordinal) || message.StartsWith("action-sent", StringComparison.Ordinal) ||
            message.StartsWith("wire-sent", StringComparison.Ordinal) || message.StartsWith("pp-trace", StringComparison.Ordinal) ||
            message.StartsWith("stage-trace", StringComparison.Ordinal) || message.StartsWith("hp-trace", StringComparison.Ordinal);
        if (TraceBattleUpdates || !trace)
            qtOILAAUid(message);
        if (TraceBattleUpdates && (trace || message.StartsWith("swap-", StringComparison.Ordinal)))
            cl5atN1WIo(message);
    }

    private PresenceSnapshot? GetWindowPresence()
    {
        var watcher = _battleWatcher;
        if (watcher == null)
            return null;
        var scene = watcher.Scene;
        return new PresenceSnapshot(scene, scene == 0 ? "" : SceneCatalog.NameOf(scene), scene != 0, watcher.InBattle);
    }

    private void OnWatcherSceneChanged(ushort scene)
    {
        PVZtuAGWYF = 0;
        fZitVTVmI5 = false;
        if (HpiUMc0B8j())
            Hysqqyyf9H();
        Rtk3Agmquo();
        ObserveUiTask(WarmTheaterCacheAsync());
        ResPrefetch.OnSceneArrived(scene);
        ObserveUiTask(AutoSpellFlyAsync(scene));
        MimiPresence.BeatNow();
        try { EuM3ThJ78O(scene); } catch { }
    }

    private void StartWatcherDiagnostics(CallbackScope239_0 callbacks)
    {
        callbacks.pfF009ytXIa = new Timer { Interval = 30000 };
        callbacks.pfF009ytXIa.Tick += (_, _) =>
        {
            if (!IsDisposed && _battleWatcher is { } watcher)
                qtOILAAUid($"sniff tap={watcher.TapHooked} bytes/pkts={watcher.Packets} frames={watcher.Frames} inBattle={watcher.InBattle} relay={RelayTargetRegistry.Diag} forge={watcher.SceneForgeDiag}");
        };
        Disposed += callbacks.AWv00NX2rao;
        callbacks.pfF009ytXIa.Start();
    }
}
