using System;
using System.Windows.Forms;
using MxClient.Core.Net;
using MxClient.Core.Net.Recovered;
using MxClient.Startup;

namespace MxClient.UI;

public sealed partial class GameForm
{
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        TryReleaseWindowResource(DisposeAutoMatch);
        TryReleaseWindowResource(StopAdviceClock);
        _linkWatcher = null;
        _adviceLink.Stop();
        _adviceGate.CancelReservation();
        _queuedAdviceClick = null;
        TryReleaseWindowResource(() => _adviceSession?.Dispose());
        TryReleaseWindowResource(() => _adviceConsole?.Dispose());
        TryReleaseWindowResource(() => _frostSwordSkillOverlay?.Dispose());
        _fastVideoCancellation?.Cancel();
        _databaseUpdateCancellation?.Cancel();
        UnsubscribeFromNetworkAvailability();

        StopMusic();
        CloseChatSession("form-closed");
        RBmIIHUWlN();
        cOu7ZsqKh7(false);
        grUIDDpuTy();
        _intimacyCancellation?.Cancel();
        P3cWx51CpP();
        StopFrameRateMonitoring();

        // Preserve cleanup order and the original per-resource exception boundaries.
        TryReleaseWindowResource(() => _tooltipController.Dispose());
        TryReleaseWindowResource(() =>
        {
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
        });
        TryReleaseWindowResource(() => { _battleRefreshTimer.Stop(); _battleRefreshTimer.Dispose(); });
        TryReleaseWindowResource(() =>
        {
            _maintenanceTimer.Stop();
            _maintenanceTimer.Dispose();
        });
        TryReleaseWindowResource(() => { fkBmojuccv.Stop(); fkBmojuccv.Dispose(); });
        TryReleaseWindowResource(() => { _screenshotOverlay?.Close(); _screenshotOverlay?.Dispose(); });
        TryReleaseWindowResource(() => _screenshotBitmap?.Dispose());
        TryReleaseWindowResource(() => _windowRuntime?.Dispose());
        TryReleaseWindowResource(() => { _teamOverviewWindow?.Close(); _teamOverviewWindow?.Dispose(); });
        TryReleaseWindowResource(() => _battleReportWindow?.Dispose());
        TryReleaseWindowResource(() => _mergedSidebar?.Dispose());
        TryReleaseWindowResource(() => _gameFlashHost?.Dispose());
        TryReleaseWindowResource(() => _playbackResources?.Dispose());

        _pendingPlaybackCleanup.GetAwaiter().GetResult();
        DeleteInjectedReplayCache();
        ReleaseSharedDataSession();
        GQxCiNQGNm?.Cancel();
        GQxCiNQGNm?.Dispose();
        cyRCIyU5o9?.Close();
        _battleWatcher?.GetQueryObservations().j6XyQe1Kx5o();

        TryReleaseWindowResource(() => _battleWatcher?.Dispose());
        TryReleaseWindowResource(() => _battleFileReader?.Dispose());
        TryReleaseWindowResource(() => _localCacheProxy?.Dispose());
        TryReleaseWindowResource(() => _httpsProxy?.Dispose());
        TryReleaseWindowResource(() => ResourceProxyController.pAlguk56I1k());
        TryReleaseWindowResource(() => HostsPatch.Remove());

        base.OnFormClosed(e);
        if (ApplicationStartup.MainWindowStarted)
            Application.Exit();
    }

    private static void TryReleaseWindowResource(Action release)
    {
        try
        {
            release();
        }
        catch
        {
            // One failed optional cleanup must not skip the remaining resources.
        }
    }
}
