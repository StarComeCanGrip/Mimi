using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Pet;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private CancellationTokenSource? _teamOperationCancellation;

    private async Task ReorderTeamAsync(int[] order)
    {
        var watcher = _battleWatcher;
        if (watcher == null || watcher.InBattle || _teamOperationCancellation != null)
        {
            SetStatus(watcher == null ? "阵容管理：尚未连接游戏" : watcher.InBattle
                ? "阵容管理：检测到当前处于对局中，不可操作。" : "阵容管理：上一个操作还没结束");
            await RefreshTeamNowAsync();
            return;
        }
        var displayed = _displayedTeam;
        await RunTeamAsync("调整顺序", async (runner, cancellation) =>
        {
            SetStatus("正在调整出战顺序，请稍候……");
            return await runner.ReorderAsync(displayed, order, cancellation) ?? "出战顺序已调整";
        }, animate: false);
    }

    private Task CarryTeamPlanAsync(string name)
    {
        var plan = GetTeamPlanStore()?.Get(name);
        if (plan == null)
        {
            SetStatus("阵容管理：没有这个方案");
            return Task.CompletedTask;
        }
        uint account = _teamPlanAccount;
        var watcher = _battleWatcher;
        if (watcher == null || watcher.MyUin != account)
        {
            SetStatus("阵容管理：请确认当前游戏账号后重试。");
            return Task.CompletedTask;
        }
        return RunTeamAsync("确认带宠", async (runner, cancellation) =>
        {
            SetStatus("正在为您执行带宠，请稍候……");
            var (carried, error) = await runner.CarryAsync(plan, cancellation);
            string result = error == null ? $"自动带宠执行完毕~（{carried} 只）" : $"带上 {carried} 只；{error}";
            if (carried <= 0 || !plan.Any(pet => pet.Equips is { Count: > 0 })) return result;
            cancellation.ThrowIfCancellationRequested();
            if (IsDisposed || Disposing || watcher != _battleWatcher || watcher.InBattle || watcher.MyUin != account || TeamAccount() != account)
                return result + "；当前状态已变化，未穿戴装备";
            var bag = watcher.MlpymVZu67L(account);
            if (bag == null) return result + "；未读取到当前账号的背包，未穿戴装备";
            var equipment = plan.Where(pet => pet.Equips is { Count: > 0 }).Select(pet =>
            {
                var match = bag.FirstOrDefault(item => item.Species == pet.Id && item.CatchTime == pet.CatchTime);
                return (pet.Id, pet.CatchTime, (match?.Slot ?? 0) - 1, pet.Equips!);
            }).ToList();
            SetStatus("宠物已带好，正在按方案穿装备……");
            var equipRunner = new EquipRunner(new BattleWatcherTeamLink(watcher), qtOILAAUid);
            return result + "；" + await equipRunner.ApplyPlanAsync(equipment, cancellation);
        });
    }

    private async Task RunTeamAsync(string operation, Func<TeamCarryRunner, CancellationToken, Task<string>> execute, bool animate = true)
    {
        var watcher = _battleWatcher;
        if (j32whrlev0) { SetStatus("阵容管理：请等自定义例程归位后再操作"); return; }
        if (watcher == null) { SetStatus("阵容管理：尚未连接游戏"); return; }
        if (watcher.InBattle) { SetStatus("阵容管理：检测到当前处于对局中，不可操作。"); return; }
        if (_teamOperationCancellation != null || _savingTeamPlan) { SetStatus("阵容管理：上一个操作还没结束"); return; }

        using var cancellation = new CancellationTokenSource();
        _teamOperationCancellation = cancellation;
        bool CanUpdatePanel() => !IsDisposed && !Disposing && !_teamManagementPanel.IsDisposed && _battleWatcher == watcher;
        try
        {
            _teamManagementPanel.dChyKxQ4rfF(true);
            var runner = new TeamCarryRunner(new BattleWatcherTeamLink(watcher), qtOILAAUid)
            {
                Stored = animate ? _ => { if (CanUpdatePanel()) _teamManagementPanel.GSuyK6oW8WD(); } : null,
                Carried = animate ? pet =>
                {
                    if (!CanUpdatePanel()) return;
                    var (name, icon) = TeamPetIcon(pet.Id);
                    _teamManagementPanel.xMVyKobUyy7(name, icon);
                } : null
            };
            string result = await execute(runner, cancellation.Token);
            if (CanUpdatePanel()) SetStatus(result);
            qtOILAAUid($"team {operation}: {result}");
        }
        catch (OperationCanceledException)
        {
            if (CanUpdatePanel()) SetStatus($"阵容管理：{operation}已取消");
        }
        catch (Exception error)
        {
            if (CanUpdatePanel()) SetStatus($"阵容管理：{operation}失败（{error.Message}）");
        }
        finally
        {
            try { if (CanUpdatePanel()) await RefreshTeamNowAsync(); }
            finally
            {
                if (_teamOperationCancellation == cancellation)
                {
                    _teamOperationCancellation = null;
                    if (!IsDisposed && !Disposing && !_teamManagementPanel.IsDisposed)
                        _teamManagementPanel.dChyKxQ4rfF(false);
                }
            }
        }
    }
}
