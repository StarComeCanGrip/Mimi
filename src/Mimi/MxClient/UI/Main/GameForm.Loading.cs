using System.IO;
using System.Net.Http;
using System.Threading;
using System.Xml;
using MxClient.Core.Diag;
using MxClient.Core.Diagnostics;
using MxClient.Core.Resources;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Net;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private async Task ChangeRoomAsync()
    {
        if (_changingRoom)
            return;
        if (_intimacyCancellation != null || _teamOperationCancellation != null)
        {
            SetStatus("换服：请等当前宠物操作结束");
            return;
        }
        _changingRoom = true;
        try
        {
            await LoadGameAsync(false, true);
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                qtOILAAUid("room change failed: " + ex.GetType().Name);
                SetStatus("换服：服务器列表加载失败，请重试");
            }
        }
        finally
        {
            _changingRoom = false;
        }
    }

    private async Task LoadGameAsync(bool withScene, bool renewForRoomChange = false, bool safeModeChange = false, bool guideRepair = false)
    {
        _gameLoadCount++;
        try
        {
            await LoadGameCoreAsync(withScene, renewForRoomChange, safeModeChange, guideRepair);
        }
        finally
        {
            _gameLoadCount--;
        }
    }

    private async Task<string> ClearBrowserRecordsAsync()
    {
        var parts = new List<string>();
        CoreWebView2 browser = _loginBrowser?.CoreWebView2;
        if (browser != null)
        {
            try
            {
                await browser.Profile.ClearBrowsingDataAsync(
                    CoreWebView2BrowsingDataKinds.DiskCache | CoreWebView2BrowsingDataKinds.BrowsingHistory);
                parts.Add("浏览器缓存已清理（登录状态保留）");
            }
            catch
            {
                parts.Add("浏览器缓存清理失败（下次启动再试）");
            }
        }
        else
        {
            string cachePath = AppConfig.BrowserDirectory;
            int cleared = await Task.Run(() => BrowserCache.Clear(cachePath, s => qtOILAAUid("browser-cache " + s)));
            parts.Add(cleared > 0 ? $"浏览器缓存已清理 {cleared} 项（登录状态保留）" : "没有可清理的浏览器缓存");
        }
        parts.Add(await Task.Run(() =>
        {
            string summary = CleanPolicy.Describe(AssetCleaner.CleanDefault());
            int cleared = ResPrefetch.ClearInjected();
            return cleared <= 0 ? summary : summary + "（缓存条目 " + cleared + " 条）";
        }));
        return string.Join(" · ", parts);
    }

    private async Task RepairGuideCacheAsync()
    {
        if (_repairingGuideCache || IsDisposed || Disposing || SnapshotMode || _resourceCloseInProgress || _resourceCloseApproved)
            return;
        var watcher = _battleWatcher;
        var host = _gameFlashHost;
        var ticket = YxwUjXNJWl;
        uint playerId = watcher?.MyUin ?? 0;
        long sceneRevision = watcher?.SceneRevision ?? 0;
        long battleStartedAt = watcher?.BattleStartedAt ?? 0;
        int loadRevision = _gameLoadRevision;

        bool IsSameGameSession() =>
            !IsDisposed && !Disposing
            && _battleWatcher == watcher && _gameFlashHost == host
            && ReferenceEquals(YxwUjXNJWl, ticket) && _gameLoadRevision == loadRevision
            && MatchesGuideRepairScene(watcher, playerId, sceneRevision, battleStartedAt);

        _repairingGuideCache = true;
        try
        {
            SetStatus("一键修复：正在清理已知旧版指南坏缓存，未知或占用内容保留…");
            GuideCacheRepairReport report = await GuideResourceBlocker.RepairLegacyAsync();
            if (IsDisposed || Disposing)
                return;
            string summary = report.Summary;
            qtOILAAUid("guide legacy repair: " + summary);
            if (IsSameGameSession() && CanReloadAfterGuideRepair())
            {
                SetStatus(summary + "；正在安全重新载入游戏");
                await LoadGameAsync(true, false, false, true);
            }
            else
            {
                SetStatus(summary + "；本次未重载游戏，可在登录并空闲后刷新");
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
                SetStatus("一键修复未完成：" + ex.GetType().Name + "；当前游戏保留，请稍后重试");
        }
        finally
        {
            _repairingGuideCache = false;
        }
    }

    private static bool MatchesGuideRepairScene(BattleWatcher? watcher, uint playerId, long sceneRevision, long battleStartedAt)
    {
        return watcher != null && watcher.MyUin == playerId
            && watcher.SceneRevision == sceneRevision && watcher.BattleStartedAt == battleStartedAt;
    }

    private async Task LoadGameCoreAsync(bool withScene, bool renewForRoomChange, bool safeModeChange, bool guideRepair)
    {
        long loadStartedAt = Environment.TickCount64;
        bool renewedInGame = gcdqrBQwEn(true);
        FlashActiveXHost host = _gameFlashHost;
        if (host == null)
            return;
        LoginTicket ticket = YxwUjXNJWl;
        if ((object)ticket == null || _resourceCloseInProgress || _resourceCloseApproved)
            return;
        int revision = ++_gameLoadRevision;
        BattleWatcher repairWatcher = guideRepair ? _battleWatcher : null;
        uint repairPlayerId = repairWatcher?.MyUin ?? 0;
        long repairSceneRevision = repairWatcher?.SceneRevision ?? 0;
        long repairBattleStartedAt = repairWatcher?.BattleStartedAt ?? 0;
        BattleWatcher watcher = _battleWatcher;
        long initialBattleStartedAt = watcher != null && watcher.InBattle ? watcher.BattleStartedAt : 0;

        bool IsCurrentLoad() => !IsDisposed && !Disposing && !_resourceCloseInProgress
            && !_resourceCloseApproved && revision == _gameLoadRevision && _gameFlashHost == host
            && (object)YxwUjXNJWl == ticket;

        bool TryUseInGameRenewal()
        {
            if (!IsCurrentLoad())
                return false;
            bool renewed = gcdqrBQwEn(true);
            if (revision == _gameLoadRevision && _gameFlashHost == host)
            {
                LoginTicket currentTicket = YxwUjXNJWl;
                if ((object)currentTicket != null)
                    ticket = currentTicket;
            }
            return renewed && IsCurrentLoad();
        }

        bool CanContinueLoad()
        {
            if (guideRepair && (!CanReloadAfterGuideRepair(allowLoadInProgress: true)
                || _battleWatcher != repairWatcher
                || !MatchesGuideRepairScene(repairWatcher, repairPlayerId, repairSceneRevision, repairBattleStartedAt)))
            {
                SetStatus("修复指南已停止：请在对局、匹配、回放和战前操作结束后重试");
                return false;
            }
            if (safeModeChange && !dIF3hfOfHq(false))
            {
                YIpwj7fI0P = true;
                SetStatus("极限流畅：等待对局、匹配和战前操作结束后生效");
                return false;
            }
            if (renewForRoomChange)
            {
                BattleWatcher currentWatcher = _battleWatcher;
                if (currentWatcher != null && currentWatcher.InBattle
                    && currentWatcher.BattleStartedAt != initialBattleStartedAt)
                {
                    SetStatus("换服已取消：等待期间开启了新对局");
                    return false;
                }
            }
            return true;
        }

        if (!CanContinueLoad())
            return;
        if (!guideRepair && !await RepairStaleResourceHostsAsync())
            return;
        if (!IsCurrentLoad() || !CanContinueLoad())
            return;
        if (renewForRoomChange)
        {
            renewedInGame = TryUseInGameRenewal();
            if (!IsCurrentLoad() || !CanContinueLoad())
                return;
        }
        if (renewForRoomChange && !renewedInGame)
        {
            if (!uint.TryParse(ticket.AngelUin, out uint playerId) || playerId == 0)
            {
                SetStatus("换服：当前账号凭证不可用，请刷新重登");
                return;
            }
            SetStatus("换服：正在续签登录凭证…");
            ExceptionDiagnostics.neggxWHy6IB("room_change", new { stage = "renew_started" });
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4));
            LoginTicket renewedTicket;
            try
            {
                renewedTicket = await ApplicationStartup.GetGameApi().RenewRoomTicketAsync(ticket, timeout.Token);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException
                || ex is IOException || ex is InvalidDataException || ex is XmlException)
            {
                qtOILAAUid("room ticket renewal unavailable: " + ex.GetType().Name);
                ExceptionDiagnostics.neggxWHy6IB("room_change", new { stage = "renew_unavailable", error = ex.GetType().Name });
                if (!TryUseInGameRenewal())
                {
                    if (IsCurrentLoad())
                        SetStatus("换服暂未完成，游戏已保留；后台会继续自动续签。");
                    return;
                }
                renewedInGame = true;
                renewedTicket = ticket;
            }
            if (!IsCurrentLoad())
                return;
            if ((object)renewedTicket == null && TryUseInGameRenewal())
            {
                renewedInGame = true;
                renewedTicket = ticket;
            }
            if (!IsCurrentLoad())
                return;
            ExceptionDiagnostics.neggxWHy6IB("room_change", new
            {
                stage = (object)renewedTicket == null ? "renew_not_accepted" : "renew_succeeded",
                rotated = (object)renewedTicket != null && renewedTicket.AngelKey != ticket.AngelKey
            });
            if ((object)renewedTicket != null)
            {
                if ((object)renewedTicket != ticket)
                    E51RiwAfih.ManualSucceeded(Environment.TickCount64);
                YxwUjXNJWl = ticket = renewedTicket;
            }
            if (!CanContinueLoad())
                return;
            if ((object)renewedTicket == null)
            {
                qtOILAAUid("room ticket renewal did not return a key; keeping current game");
                SetStatus("换服：凭证尚未更新，游戏已保留；后台将继续续签，也可点刷新重登重新授权。");
                return;
            }
            qtOILAAUid("room ticket renewed");
        }

        bool extremeSmooth = ApplicationStartup.GetConfig().ExtremeSmooth;
        long guideStartedAt = Environment.TickCount64;
        GuidePreparation guide = extremeSmooth | guideRepair
            ? await Task.Run(() => GuideResourceBlocker.PrepareAsync(default(CancellationToken), extremeSmooth))
            : await GuideResourceBlocker.PrepareAsync(default(CancellationToken), extremeSmooth);
        FlashPlaybackResourceSession movie = null;
        long movieStartedAt = Environment.TickCount64;
        try
        {
            if (!IsCurrentLoad() || !CanContinueLoad())
                return;
            bool playbackBridge = false;
            if (!LOUmXFeaPK)
            {
                LocalCacheProxy cacheProxy = _localCacheProxy;
                if (cacheProxy == null || !cacheProxy.Running)
                    playbackBridge = Environment.GetEnvironmentVariable("TIANJI_PLAYBACK_BRIDGE") != "0";
            }
            if (guide.Enabled)
            {
                bool combatMode = ApplicationStartup.GetConfig().IsCombatMode;
                movie = extremeSmooth
                    ? await Task.Run(() => FlashPlaybackResourceSession.iV0gHI4o42K(guide, playbackBridge, extremeSmooth, combatMode))
                    : await FlashPlaybackResourceSession.iV0gHI4o42K(guide, playbackBridge, extremeSmooth, combatMode);
            }
            if (extremeSmooth)
            {
                ExceptionDiagnostics.neggxWHy6IB("extreme_load_prepare", new
                {
                    roomChange = renewForRoomChange,
                    beforeGuideMs = guideStartedAt - loadStartedAt,
                    guideMs = movieStartedAt - guideStartedAt,
                    movieMs = Environment.TickCount64 - movieStartedAt,
                    ready = movie != null
                });
            }
            if (!IsCurrentLoad() || !CanContinueLoad()
                || (safeModeChange && extremeSmooth != ApplicationStartup.GetConfig().ExtremeSmooth))
            {
                if (safeModeChange)
                    YIpwj7fI0P = true;
                return;
            }
            bool fallback = movie == null;
            string fallbackReason = guide.Enabled ? FlashPlaybackResourceSession.wBogHhvWjZR() : guide.Error;
            if (renewForRoomChange)
            {
                ExceptionDiagnostics.neggxWHy6IB("room_change", ExceptionDiagnostics.SFPgxqJyY4E(
                    ("stage", "reload"), ("load", revision), ("login", fS2h0Bd9ZM),
                    ("fromRoom", _battleWatcher?.Room), ("usedGameRenewal", renewedInGame)));
                KwVtvmJTSV.Stop();
                JBqadLIojp(true);
            }
            WhR7w0n4Ey(withScene, movie, guideRepair ? () => IsCurrentLoad() && CanContinueLoad() : null,
                guideRepair, revision, fallback, fallbackReason);
            if (guideRepair && IsCurrentLoad() && movie != null && _playbackResources == movie)
            {
                SetStatus((guide.Isolated ? "一键修复：独立配置已核对，游戏重新载入中" : "一键修复：已恢复官方指南模式，游戏重新载入中")
                    + (guide.LegacyWarning.Length == 0 ? "" : "；" + guide.LegacyWarning));
            }
            YIpwj7fI0P = !fallback && extremeSmooth != ApplicationStartup.GetConfig().ExtremeSmooth;
        }
        finally
        {
            if (movie == null || _playbackResources != movie)
            {
                movie?.Dispose();
                guide.Dispose();
            }
        }
    }
}
