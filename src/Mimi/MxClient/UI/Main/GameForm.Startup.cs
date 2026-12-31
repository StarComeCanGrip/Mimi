using System;
using System.Drawing;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Net;
using MxClient.Core.Resources;
using MxClient.Core.Server;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private void ConfigureWindowChrome()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer, true);
        FormBorderStyle = FormBorderStyle.None;
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.CenterScreen;
        ApplyInitialWindowScale();
        BackColor = ClientThemeManager.V4Ry03HliVo;
        Text = ClientBrand.Name;
        Icon = ClientBrand.WindowIcon;
        KeyPreview = true;
    }

    private void StartRecoveryTimer()
    {
        var config = ApplicationStartup.GetConfig();
        config.TheaterFree = false;
        config.Save();
        sA1tyA2Rs5[0] = false;
        sA1tyA2Rs5[1] = config.IsAutoRecovery;
        bg5tHJhQPx = sA1tyA2Rs5[0];
        XZAtgXb27k.Tick += (_, _) =>
        {
            Rtk3Agmquo();
            BqraiUeyiN();
        };
        Disposed += ReleaseWindowCallbacks;
        XZAtgXb27k.Start();
    }

    private void ReleaseWindowCallbacks(object? sender, EventArgs args)
    {
        TryReleaseWindowResource(XZAtgXb27k.Dispose);
        TryReleaseWindowResource(KwVtvmJTSV.Dispose);
        if (ResPrefetch.Busy == IsPrefetchBusy)
            ResPrefetch.Busy = null;
        if (MimiPresence.StateProvider == GetWindowPresence)
            MimiPresence.StateProvider = null;
        UnsubscribeFromNetworkAvailability();
    }

    private void InitializeWindowResources()
    {
        try
        {
            var (succeeded, failed, skipped, _) = ResourceReplacementManager.Y6kgunclXBd();
            if (succeeded > 0 || failed > 0 || skipped > 0)
                qtOILAAUid($"morph: ok={succeeded} fail={failed} skip={skipped}");
        }
        catch
        {
        }
        CombatCountdownPatch.InstallInBackground();
        if (!SnapshotMode && !MwcUZEOeLN)
            LegacyLadderUiCleanup.StartInBackground();

        if (ApplicationStartup.GetConfig().UseLocalProxy)
        {
            _localCacheProxy = new LocalCacheProxy();
            if (!_localCacheProxy.Start())
            {
                qtOILAAUid("proxy: " + _localCacheProxy.LastError);
                _localCacheProxy.Dispose();
                _localCacheProxy = null;
            }
        }
        ConfigurePrefetch();
    }

    private void ConfigurePrefetch()
    {
        string? setting = Environment.GetEnvironmentVariable("TIANJI_RES_PREFETCH");
        var config = ApplicationStartup.GetConfig();
        ResPrefetch.Enabled = setting == "1" || (config.ResPrefetch && setting != "0");
        ResPrefetch.Busy = IsPrefetchBusy;
        SpellForge.Enabled = config.VipImitation;
        if (ResPrefetch.Enabled)
            qtOILAAUid("res-prefetch on: " + ResPrefetch.Diag);
        _ = Task.Run(static () =>
        {
            try { qtOILAAUid("res-prefetch purge-battle=" + ResPrefetch.PurgeBattleEntries()); }
            catch { }
        });
    }

    private bool IsPrefetchBusy() => C6SUb93R86() || VLgZ0jyQ4k() ||
        _playbackResources?.bcVgHw5W4n8() == true || _battleWatcher?.InBattle == true;

    private void BindAppearanceSettings()
    {
        hkfUfgYdPt.KYv6IXFnmB(n8MUvkLxHJ);
        hkfUfgYdPt.wmM6Tx1sE4 += RefreshClientAppearance;
        hkfUfgYdPt.l486f9Wh4E += RefreshWindowScale;
        hkfUfgYdPt.Jnwoy6PPuA += VRAnEU86Ot;
        hkfUfgYdPt.UTho02u04e += KT3nK7Y3Ij;
        hkfUfgYdPt.gi7o600jPY += ShowHelp;
    }

    private void BindTeamManagement()
    {
        _teamManagementPanel.t3fyKcMnhYf(n8MUvkLxHJ);
        rQSUAayTSL.Controls.Add(_teamManagementPanel);
        _teamManagementPanel.CAXyGuwhEBW += RefreshPetListAsync;
        _teamManagementPanel.IntimacyTrainingRequested += () => ObserveUiTask(StartIntimacyAsync());
        _teamManagementPanel.IntimacyStopRequested += StopIntimacy;
        _teamManagementPanel.IntimacyForgetRequested += () => ObserveUiTask(ForgetIntimacyAsync());
        _teamManagementPanel.bNpyGDnpTx2 += RefreshPetListAsync;
        _teamManagementPanel.obxyGL7k6QB += () => ObserveUiTask(RiV3urFnsW());
        _teamManagementPanel.oUCyGYd3M6j += j3j3EnTVYn;
        _teamManagementPanel.PPXyGibfiv8 += () => SxYaAKbk4d(_battleWatcher?.TeamPetsSnapshot() ?? Array.Empty<TeamPet>());
    }

    private void InitializeWindowRuntime()
    {
        zZWV7Ygobk();
        BindTeamPlanActions();
        w2k7Gma8CA();
        gtsI16svEG();
        GZWI3kk2HF();
        VtFqB3jCWn();
        _windowRuntime = new WindowRuntime(ApplicationStartup.GetConfig(), SetStatus);
        R58WKMnm2d();
        Vj9U14bgJf.EEqMqRKGAM += V2ynot6DMR;
        _battleRefreshPump = new BattleRefreshPump(ApplyBattleSnapshot, () => _windowRuntime?.ElapsedMilliseconds ?? Environment.TickCount64);
        UpdateBattleRefreshRate();
        _battleRefreshTimer.Tick += OnBattleRefreshTick;
        if (!MwcUZEOeLN && !SnapshotMode)
            SubscribeToNetworkAvailability();
        _maintenanceTimer.Tick += OnMaintenanceTick;
        _maintenanceTimer.Start();
        fkBmojuccv.Tick += (_, _) => RB5nLFi1gf();
        Move += (_, _) => C29376tHwF();
        KwVtvmJTSV.Tick += (_, _) => zOB7hxag2g();
    }

    private void SubscribeToNetworkAvailability()
    {
        try
        {
            NetworkChange.NetworkAvailabilityChanged += jbrnUTY7N1;
            _networkEventsSubscribed = true;
            Interlocked.CompareExchange(ref iRMUmK9uF7, NetworkInterface.GetIsNetworkAvailable() ? 1 : 0, -1);
        }
        catch (Exception error) when (error is NetworkInformationException or SocketException or PlatformNotSupportedException)
        {
        }
    }

    private void UnsubscribeFromNetworkAvailability()
    {
        if (!_networkEventsSubscribed)
            return;
        NetworkChange.NetworkAvailabilityChanged -= jbrnUTY7N1;
        _networkEventsSubscribed = false;
    }

    private void InitializeBattleReader()
    {
        _battleFileReader = new BattleWatcherFileReader();
        _battleFileReader.pAvya6QNexB += dQuaGYQZJm;
        _battleFileReader.rlXynTdulGm();
    }

    private void AttachFlashHost()
    {
        _gameFlashHost = new FlashActiveXHost { Bounds = fwi77cqedO(ClientControlLayoutDefaults.khLyHYsv89Z) };
        rQSUAayTSL.Controls.Add(_gameFlashHost);
        Load += (_, _) =>
        {
            _gameFlashHost.CreateControl();
            LoadGame();
        };
    }
}
