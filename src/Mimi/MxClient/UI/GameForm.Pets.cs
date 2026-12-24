using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Core.Motorcade;
using MxClient.Core.Pet.Recovered;
using MxClient.Core.Sniff;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private async Task WarmTalentCacheAsync()
    {
        using var cancellation = new CancellationTokenSource();
        void CancelOnFormClosed(object? sender, FormClosedEventArgs args) => cancellation.Cancel();
        FormClosed += CancelOnFormClosed;
        try
        {
            if (await PetTalentCache.MFryYuEhXHO(cancellation.Token) && !IsDisposed && !Disposing)
            {
                BattleWatcher watcher = _battleWatcher;
                if (watcher != null && watcher.InBattle)
                    watcher.Republish();
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
        }
        finally
        {
            FormClosed -= CancelOnFormClosed;
        }
    }

    private async Task FinishIntimacyAsync()
    {
        try
        {
            await RefreshIntimacyBagAsync();
        }
        finally
        {
            _intimacyCancellation = null;
            if (!IsDisposed && !Disposing)
                _teamManagementPanel.SetIntimacyRunning(false);
        }
    }

    private async Task RefreshEffortBagAsync(BattleWatcher watcher)
    {
        _effortBagRefreshPending = false;
        _refreshingEffortBag = true;
        _teamManagementPanel.J0EyKyxU0GP("正在读取背包…", true);
        LoginTicket login = YxwUjXNJWl;
        uint playerId = watcher.MyUin;
        int room = watcher.Room;
        long sceneRevision = watcher.SceneRevision;
        bool received = false;
        try
        {
            received = await RequestPetBagAsync(watcher, 63);
        }
        catch (Exception ex)
        {
            qtOILAAUid("[effort] 读取背包失败 " + ex.Message);
        }
        finally
        {
            _refreshingEffortBag = false;
            if (!IsDisposed && !Disposing)
            {
                if (IsCurrentAccountOnMap() && watcher == _battleWatcher && (object)login == YxwUjXNJWl
                    && playerId == watcher.MyUin && room == watcher.Room && sceneRevision == watcher.SceneRevision)
                {
                    xrEwsPN0Kn = watcher.TeamSnapshotRevision;
                    TeamPet[] pets = watcher.MlpymVZu67L(playerId) ?? Array.Empty<TeamPet>();
                    UpdatePetOptions(pets, watcher.Catalog);
                    _teamManagementPanel.J0EyKyxU0GP(!received ? "未收到背包数据，点「刷新背包」重试"
                        : pets.Length == 0 ? "背包没有宠物" : "选中的宠物缺少努力值数据，请刷新背包");
                }
                else
                {
                    _effortBagRefreshPending = true;
                    _teamManagementPanel.J0EyKyxU0GP("登录并进入地图后自动读取背包");
                }
            }
        }
    }

    internal async Task<string> ClaimMagicLedgerAsync(CancellationToken cancellationToken = default(CancellationToken))
    {
        LoginTicket login = YxwUjXNJWl;
        if ((object)login == null || string.IsNullOrEmpty(login.AngelKey))
            return "请先在游戏里登录，再领奖。";
        if (WIShSCpioM == null)
            WIShSCpioM = new MagicLedger(null, (code, message) => SetStatus("账本：" + message));
        LedgerResult result = await WIShSCpioM.ClaimAsync(login.AngelUin, login.AngelKey,
            login.Skey, cancellationToken).ConfigureAwait(false);
        return result.Ok ? "领奖成功" + (result.Money > 0 ? "，获得 " + result.Money : "")
            : "领奖失败：" + (string.IsNullOrEmpty(result.Message) ? "无返回" : result.Message);
    }
}
