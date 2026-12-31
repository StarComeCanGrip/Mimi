using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using MxClient.Core;
using MxClient.Core.Pet;
using MxClient.Core.Sniff;
using MxClient.Startup;

namespace MxClient.UI;

public sealed partial class GameForm
{
    internal static void LogIntimacy(string message) => qtOILAAUid("[spirit] " + message);

    private void StopIntimacy()
    {
        if (_intimacyCancellation is { IsCancellationRequested: false } cancellation)
        {
            SetStatus("宠物助手：正在停止当前操作…");
            cancellation.Cancel();
        }
    }

    private bool IsCurrentAccountOnMap() =>
        !i2PUUPwuH8 && !_changingRoom && _gameLoadCount == 0 &&
        _battleWatcher is { SceneReady: true, MyUin: > 0 } watcher &&
        uint.TryParse(YxwUjXNJWl?.AngelUin, out uint account) && account == watcher.MyUin;

    private string? IntimacyBusyReason(BattleWatcher watcher)
    {
        if (watcher.InBattle) return "请等当前对局结束";
        if (_replayCancellation != null || watcher.ReplayActive) return "请先结束回放";
        if (IsRoutineRunning() || watcher.RoutineBattleLease) return "请等当前例程结束";
        if (_teamOperationCancellation != null) return "请等当前队伍操作结束";
        if (watcher.IsMatchingForIntimacy) return "正在等待匹配，请结束匹配后再试";
        return null;
    }

    private bool CanStartIntimacy(string action)
    {
        string? reason;
        if (_intimacyCancellation != null || _refreshingIntimacyBag)
            reason = "上一次宠物操作尚未结束";
        else if (!IsCurrentAccountOnMap())
            reason = "请等本窗口的账号进入地图后再试";
        else
            reason = IntimacyBusyReason(_battleWatcher!);

        if (reason == null)
            return true;
        SetStatus($"{action}：{reason}");
        return false;
    }

    private bool VerifyIntimacyPet(PetOption pet, string action)
    {
        var watcher = _battleWatcher;
        var pets = watcher?.MlpymVZu67L(watcher.MyUin);
        if (pets?.Count(candidate => candidate.Species == pet.Id &&
            (pet.CatchTime == 0 || pet.CatchTime == candidate.CatchTime)) == 1)
            return true;
        SetStatus($"{action}：请刷新当前账号的背包，重新选择宠物");
        return false;
    }

    private async Task StartIntimacyAsync()
    {
        const string action = "亲密培养";
        if (!CanStartIntimacy(action))
            return;

        var panel = _teamManagementPanel;
        var pet = panel.SelectedIntimacyPet;
        if (pet == null || pet.Id <= 0)
        {
            SetStatus("亲密培养：请先获取并选择宠物");
            return;
        }
        if (!VerifyIntimacyPet(pet, action))
            return;

        int? allocation = AddTypeTable.Lookup(panel.GetIntimacyAttack(), panel.GetIntimacyMagicAttack(),
            panel.GetIntimacyHp(), panel.GetIntimacyDefense(), panel.GetIntimacyMagicDefense());
        if (!allocation.HasValue)
        {
            SetStatus("亲密培养：五项加点合计必须为 50");
            return;
        }

        var watcher = _battleWatcher!;
        uint account = watcher.MyUin;
        long scene = watcher.SceneRevision;
        var login = YxwUjXNJWl;
        int target = SpiritRelation.FromUiIndex(panel.GetIntimacyTargetIndex());
        bool forget = panel.IsAutoForgetEnabled();
        var options = new SpiritTrainOptions(panel.IsAutoBuyEnabled(), forget, allocation.Value, target,
            forget ? null : 1, pet.CatchTime);
        SpiritTrainPlanSlot[] slots = [
            new("食物", panel.IntimacyFoodName, 0, panel.GetFoodIndex(), panel.GetFoodItemId(), panel.GetFoodCount()),
            new("健康", panel.IntimacyHealthItemName, 1, panel.GetHealthItemIndex(), panel.GetHealthItemId(), panel.GetHealthItemCount()),
            new("活力", panel.IntimacyActivityItemName, 2, panel.GetActivityItemIndex(), panel.GetActivityItemId(), panel.GetActivityItemCount())
        ];
        using var cancellation = new CancellationTokenSource();
        bool changed = false;
        _intimacyCancellation = cancellation;
        try
        {
            panel.SetIntimacyRunning(true);
            var client = CreatePetTrainingClient(LogIntimacy, account, observeFirstQuery: true);
            if (client == null)
            {
                SetStatus("亲密培养：当前游戏登录会话不可用，请重新登录游戏后再试");
                return;
            }
            LogIntimacy($"开始 宠物={pet.Id}/{pet.Name} 目标={SpiritRelation.NameOf(target)} 加点={allocation} 自动购买={options.AutoBuy} 自动遗忘={forget}");
            foreach (var slot in slots)
                LogIntimacy($"{slot.Slot}：{slot.ItemName} ×{slot.Count}");
            SetStatus($"亲密培养：正在处理 {pet.Name}，可点「停止培养」");
            var result = await SpiritTrainRunner.RunAsync(client, pet.Id, slots, options, LogIntimacy,
                cancellation.Token, SetStatus, () => changed = true, () => RenewTrainingLoginAsync(client));
            SetStatus(result.Summary);
        }
        catch (OperationCanceledException)
        {
            SetStatus(cancellation.IsCancellationRequested ? "亲密培养：已停止" : "亲密培养：游戏接口响应超时，请稍后再试");
        }
        catch (Exception ex)
        {
            LogIntimacy("异常 " + ex);
            SetStatus("亲密培养失败：" + ex.Message);
        }
        finally
        {
            if (changed && ReferenceEquals(login, YxwUjXNJWl))
                _intimacyBagToRefresh = login;
            await FinishIntimacyAsync();
        }

        bool IsSameSession() =>
            !IsDisposed && !Disposing && !cancellation.IsCancellationRequested && ReferenceEquals(login, YxwUjXNJWl)
            && watcher == _battleWatcher && watcher.MyUin == account && watcher.SceneRevision == scene
            && IsCurrentAccountOnMap() && IntimacyBusyReason(watcher) == null && VerifyIntimacyPet(pet, action);

        async Task<SpiritTrainClient?> RenewTrainingLoginAsync(SpiritTrainClient previous)
        {
            if (pet.CatchTime == 0 || login == null || !IsSameSession())
                return null;
            SetStatus("亲密培养：本窗口登录已超时，正在续签后重新查询宠物");
            gcdqrBQwEn(true);
            login = YxwUjXNJWl;
            if (login == null || !IsSameSession())
                return null;
            var refreshed = CreatePetTrainingClient(LogIntimacy, account);
            if (refreshed != null && !previous.HasSameCredentials(refreshed))
                return refreshed;

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation.Token);
            timeout.CancelAfter(TimeSpan.FromSeconds(4));
            LoginTicket? renewed;
            try
            {
                renewed = await ApplicationStartup.GetGameApi().RenewRoomTicketAsync(login, timeout.Token);
            }
            catch (Exception ex) when (!cancellation.IsCancellationRequested &&
                ex is HttpRequestException or OperationCanceledException or IOException or InvalidDataException or XmlException)
            {
                LogIntimacy("培养登录续签未完成：" + ex.GetType().Name);
                return null;
            }
            if (renewed == null || !IsSameSession() || !uint.TryParse(renewed.AngelUin, out uint id) || id != account)
                return null;
            E51RiwAfih.ManualSucceeded(Environment.TickCount64);
            login = YxwUjXNJWl = renewed;
            return CreatePetTrainingClient(LogIntimacy, account);
        }
    }

    private async Task ForgetIntimacyAsync()
    {
        const string action = "遗忘";
        if (!CanStartIntimacy(action))
            return;
        var pet = _teamManagementPanel.SelectedIntimacyPet;
        if (pet == null || pet.Id <= 0)
        {
            SetStatus("遗忘：请先获取并选择宠物");
            return;
        }
        if (!VerifyIntimacyPet(pet, action))
            return;
        var watcher = _battleWatcher!;
        var login = YxwUjXNJWl;
        var client = CreatePetTrainingClient(LogIntimacy, watcher.MyUin);
        if (client == null)
        {
            SetStatus("遗忘：当前游戏登录会话不可用，请重新登录游戏后再试");
            return;
        }

        using var cancellation = new CancellationTokenSource();
        var token = cancellation.Token;
        _intimacyCancellation = cancellation;
        try
        {
            _teamManagementPanel.SetIntimacyRunning(true);
            SetStatus("遗忘：正在读取宠物培养状态…");
            var before = await client.QueryAsync(pet.Id, 0, token, pet.CatchTime);
            if (!before.Ok)
            {
                SetStatus("遗忘：读取宠物失败：" + before.Message);
                return;
            }
            if (before.PetId != pet.Id || before.CatchTime <= 0 || (pet.CatchTime > 0 && before.CatchTime != pet.CatchTime))
            {
                SetStatus("遗忘：无法确认所选宠物，请重新获取背包");
                return;
            }
            token.ThrowIfCancellationRequested();
            if (!ReferenceEquals(login, YxwUjXNJWl) || watcher != _battleWatcher || !IsCurrentAccountOnMap())
            {
                SetStatus("遗忘：账号或地图已切换，请重新选择宠物");
                return;
            }
            if (IntimacyBusyReason(watcher) is string reason)
            {
                SetStatus("遗忘：" + reason);
                return;
            }
            _intimacyBagToRefresh = login;
            var reset = await client.ResetAsync(pet.Id, before.CatchTime, token);
            if (!reset.Ok)
            {
                SetStatus("遗忘失败：" + reset.Message);
                return;
            }
            var after = await client.QueryAsync(pet.Id, 0, token, before.CatchTime);
            SetStatus(after.Ok && after.PetId == pet.Id && after.CatchTime == before.CatchTime && after.Type == SpiritRelation.None
                ? "遗忘完成" : "游戏尚未确认遗忘结果");
        }
        catch (OperationCanceledException)
        {
            SetStatus(token.IsCancellationRequested ? "遗忘：已停止" : "遗忘：游戏接口响应超时，请稍后再试");
        }
        catch (Exception ex)
        {
            LogIntimacy("遗忘异常 " + ex);
            SetStatus("遗忘失败：" + ex.Message);
        }
        finally
        {
            await FinishIntimacyAsync();
        }
    }

    private async Task<bool> RefreshIntimacyBagAsync()
    {
        var login = _intimacyBagToRefresh;
        if (login == null || !ReferenceEquals(login, YxwUjXNJWl))
            return true;
        if (_refreshingIntimacyBag || _battleWatcher is not { } watcher)
            return false;
        _refreshingIntimacyBag = true;
        try
        {
            if (!await RequestPetBagAsync(watcher, forIntimacy: true) ||
                !ReferenceEquals(login, YxwUjXNJWl) || watcher != _battleWatcher)
                return false;
            _intimacyBagToRefresh = null;
            UpdatePetOptions(watcher.TeamPetsSnapshot(), watcher.Catalog);
            return true;
        }
        catch (Exception ex)
        {
            LogIntimacy("刷新背包失败 " + ex.Message);
            return false;
        }
        finally
        {
            _refreshingIntimacyBag = false;
        }
    }
}
