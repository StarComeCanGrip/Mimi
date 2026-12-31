using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Pet;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private EquipmentManagementForm? _equipmentManager;
    private (int Slot, int Species, uint Catch)[] _equipmentPets = [];
    private uint _equipmentAccount;

    private void OpenEquipmentManager()
    {
        if (_equipmentManager == null || _equipmentManager.IsDisposed)
        {
            _equipmentManager = new EquipmentManagementForm();
            _equipmentManager.WearRequested += (index, wish) => ObserveUiTask(WearEquipmentAsync(index, wish));
            _equipmentManager.TakeOffRequested += fromBag => ObserveUiTask(TakeOffEquipmentAsync(fromBag));
        }
        _equipmentAccount = TeamAccount();
        _equipmentPets = EquipmentPets();
        _equipmentManager.SetPets(_equipmentPets.Select(pet =>
        {
            var stats = _battleWatcher?.Catalog?.Spirit((uint)pet.Species)?.Stats;
            return (TeamPetName(pet.Species), stats is { } values && values.Ma > values.Atk);
        }).ToList());
        if (!_equipmentManager.Visible) _equipmentManager.Show(this);
        _equipmentManager.Activate();
    }

    private (int Slot, int Species, uint Catch)[] EquipmentPets() =>
        _battleWatcher?.TeamPetsSnapshot().OrderBy(pet => pet.Slot)
            .Select(pet => (pet.Slot, pet.Species, pet.CatchTime)).ToArray() ?? [];

    private Task WearEquipmentAsync(int index, EquipWish wish) => RunEquipmentAsync("立即穿戴", (runner, bag, token) =>
    {
        if (index < 0 || index >= bag.Length) return Task.FromResult("目标宠物不在背包里了，请重新选择");
        var pet = bag[index];
        if (pet.Catch == 0) return Task.FromResult("没读到这只宠物的捕获时间，请先点「刷新背包」");
        return runner.WearBestAsync(pet.Slot - 1, pet.Species, pet.Catch, wish,
            bag.Select(item => (item.Species, item.Catch)).ToArray(), token);
    });

    private Task TakeOffEquipmentAsync(bool fromBag) => RunEquipmentAsync(fromBag ? "背包全卸" : "仓库全卸",
        (runner, bag, token) => runner.TakeOffAllAsync(bag.Select(item => (item.Species, item.Catch)).ToArray(), fromBag, token));

    private async Task RunEquipmentAsync(string operation,
        Func<EquipRunner, (int Slot, int Species, uint Catch)[], CancellationToken, Task<string>> execute)
    {
        var manager = _equipmentManager;
        var watcher = _battleWatcher;
        var bag = _equipmentPets;
        uint account = _equipmentAccount;
        if (manager == null || manager.IsDisposed || manager.Disposing) return;
        void Report(string message)
        {
            if (IsDisposed || Disposing || manager.IsDisposed || manager.Disposing || manager != _equipmentManager) return;
            SetStatus("装备管理：" + message);
            manager.ShowResult(message);
        }
        if (j32whrlev0) { Report("请等自定义例程结束后再操作"); return; }
        if (watcher == null) { Report("尚未连接游戏"); return; }
        if (watcher.InBattle) { Report(TeamCarryRunner.InBattleText); return; }
        if (_teamOperationCancellation != null || _savingTeamPlan) { Report("上一个操作还没结束"); return; }
        bool MatchesBag() => !IsDisposed && !Disposing && watcher == _battleWatcher && account != 0 &&
            watcher.MyUin == account && TeamAccount() == account && bag.SequenceEqual(EquipmentPets());
        if (!MatchesBag()) { Report("背包或账号已变化，请重新打开装备管理。"); return; }
        if (bag.Length == 0 || bag.Any(pet => pet.Catch == 0)) { Report("背包信息不完整，请先点「刷新背包」"); return; }

        using var cancellation = new CancellationTokenSource();
        _teamOperationCancellation = cancellation;
        try
        {
            manager.SetBusy(true);
            _teamManagementPanel.dChyKxQ4rfF(true);
            var runner = new EquipRunner(new BattleWatcherTeamLink(watcher), qtOILAAUid) { IsCurrentBag = MatchesBag };
            string result = await execute(runner, bag, cancellation.Token);
            Report(result);
            qtOILAAUid($"equip {operation}: {result}");
        }
        catch (OperationCanceledException) { Report(operation + "已取消"); }
        catch (Exception error) { Report($"{operation}失败（{error.Message}）"); }
        finally
        {
            if (_teamOperationCancellation == cancellation)
            {
                _teamOperationCancellation = null;
                if (!manager.IsDisposed && !manager.Disposing) manager.SetBusy(false);
                if (!IsDisposed && !Disposing && !_teamManagementPanel.IsDisposed) _teamManagementPanel.dChyKxQ4rfF(false);
            }
        }
    }
}
