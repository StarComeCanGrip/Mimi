using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Core.Pet;
using MxClient.Core.Resources;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private TeamPlanStore? _teamPlanStore;
    private uint _teamPlanAccount;
    private TeamPet[] _displayedTeam = [];
    private string? _selectedTeamPlan;
    private bool _savingTeamPlan;

    private void BindTeamPlanActions()
    {
        _teamManagementPanel.tSfyGU6DVr5 += () =>
        {
            if (GetTeamPlanStore() == null) return;
            RefreshTeamPlans();
            ObserveUiTask(RefreshTeamNowAsync());
        };
        _teamManagementPanel.Jg5yGwIgynM += PreviewTeamPlan;
        _teamManagementPanel.zYFy6yirOhs += () => ObserveUiTask(RefreshTeamNowAsync());
        _teamManagementPanel.H8NyGN0kvom += name => ObserveUiTask(SaveTeamAsync(name));
        _teamManagementPanel.LfJyGkoWds8 += RenameTeamPlan;
        _teamManagementPanel.XKgyGTYrR4J += DeleteTeamPlan;
        _teamManagementPanel.OjsyGfFjWGF += () => ObserveUiTask(RunTeamAsync("一键入库",
            async (runner, cancellation) => await runner.StoreAllAsync(cancellation) ?? "一键入库执行完毕~"));
        _teamManagementPanel.JxUyGXakm8k += name => ObserveUiTask(CarryTeamPlanAsync(name));
        _teamManagementPanel.BuNy60ThTns += OpenEquipmentManager;
        _teamManagementPanel.SbcyPA1jY5m(ApplicationStartup.GetConfig().TeamRecordEquip);
        _teamManagementPanel.sM6y669lrof += enabled =>
        {
            var config = ApplicationStartup.GetConfig();
            config.TeamRecordEquip = enabled;
            try { config.Save(); }
            catch (Exception error) { SetStatus("阵容管理：装备记录设置保存失败：" + error.Message); }
        };
        _teamManagementPanel.aHoy6KXFb05 += order => ObserveUiTask(ReorderTeamAsync(order));
    }

    private uint TeamAccount()
    {
        uint account = LiveProto.ParseUin(YxwUjXNJWl?.Uin ?? "");
        return account != 0 ? account : _battleWatcher?.Model.MyUin ?? 0;
    }

    private TeamPlanStore? GetTeamPlanStore()
    {
        uint account = TeamAccount();
        if (account == 0)
        {
            SetStatus("阵容管理：请先登录游戏账号");
            return null;
        }
        if (_teamPlanStore != null && _teamPlanAccount == account) return _teamPlanStore;
        var store = new TeamPlanStore(TeamPlanStore.PathFor(AppConfig.OwnDir, account.ToString()));
        store.Load();
        _teamPlanAccount = account;
        _teamPlanStore = store;
        _displayedTeam = [];
        _selectedTeamPlan = null;
        return store;
    }

    private string TeamPetName(int species) => _battleWatcher?.Catalog?.Spirit((uint)species)?.Name ?? species.ToString();

    private (string, string?) TeamPetIcon(int species) => (TeamPetName(species),
        PetIconCache.Shared.GetOrRequestPath(species, _battleWatcher?.Catalog?.Spirit((uint)species)?.IconSrc, RefreshTeamIcons));

    private void RefreshTeamIcons()
    {
        if (IsDisposed || Disposing || !IsHandleCreated) return;
        try
        {
            BeginInvoke(() =>
            {
                if (IsDisposed || Disposing || _teamManagementPanel.IsDisposed || _teamPlanAccount != TeamAccount()) return;
                if (_teamOperationCancellation == null)
                    _teamManagementPanel.nW5yKGT9YUd(_displayedTeam.Select(pet => TeamPetIcon(pet.Species)).ToList());
                if (_selectedTeamPlan != null) PreviewTeamPlan(_selectedTeamPlan);
            });
        }
        catch (InvalidOperationException) { }
    }

    private void RefreshTeamPlans(string? select = null)
    {
        var store = GetTeamPlanStore();
        if (store == null) return;
        _teamManagementPanel.ACcyKPr7cPW(store.Names, select);
        _selectedTeamPlan = _teamManagementPanel.kgMyPsb4ira;
        if (_selectedTeamPlan != null) PreviewTeamPlan(_selectedTeamPlan);
    }

    private void PreviewTeamPlan(string name)
    {
        var pets = GetTeamPlanStore()?.Get(name);
        _selectedTeamPlan = name;
        _teamManagementPanel.mpoyKMYIl95(pets?.Select(pet => TeamPetIcon(pet.Id)).ToList() ?? []);
    }

    private async Task RefreshTeamNowAsync()
    {
        var watcher = _battleWatcher;
        if (watcher == null)
        {
            SetStatus("阵容管理：尚未连接游戏");
            return;
        }
        uint account = TeamAccount();
        if (!watcher.InBattle && watcher.CanInject)
        {
            watcher.RequestTeam();
            await Task.Delay(600);
        }
        if (IsDisposed || Disposing || _teamManagementPanel.IsDisposed || watcher != _battleWatcher || account != TeamAccount()) return;
        var team = watcher.MlpymVZu67L(account)?.OrderBy(pet => pet.Slot).ToArray() ?? [];
        if (_teamManagementPanel.nW5yKGT9YUd(team.Select(pet => TeamPetIcon(pet.Species)).ToList()))
            _displayedTeam = team;
    }

    private bool CanSaveTeam(TeamPlanStore store, BattleWatcher watcher, uint account, IReadOnlyList<TeamPlanPet>? pets = null)
    {
        if (IsDisposed || Disposing || _teamManagementPanel.IsDisposed) return false;
        if (watcher != _battleWatcher || store != _teamPlanStore || account != TeamAccount() || watcher.MyUin != account)
            SetStatus("阵容管理：账号或连接已变化，请刷新后重试。");
        else if (watcher.InBattle) SetStatus("阵容管理：检测到当前处于对局中，不可操作。");
        else if (_teamOperationCancellation != null) SetStatus("阵容管理：上一个操作还没结束");
        else if (pets != null && !TeamPlanSnapshot.Matches(account, watcher.MyUin, pets, watcher.MlpymVZu67L(account)))
            SetStatus("阵容管理：背包已变化，请刷新后重试。");
        else return true;
        return false;
    }

    private async Task SaveTeamAsync(string name)
    {
        if (_savingTeamPlan) return;
        var store = GetTeamPlanStore();
        var watcher = _battleWatcher;
        uint account = _teamPlanAccount;
        if (store == null || watcher == null || !CanSaveTeam(store, watcher, account)) return;
        _savingTeamPlan = true;
        try
        {
            await RefreshTeamNowAsync();
            if (!CanSaveTeam(store, watcher, account)) return;
            var bag = watcher.MlpymVZu67L(account);
            if (bag == null)
            {
                SetStatus("阵容管理：未读取到当前账号的背包，请刷新后重试。");
                return;
            }
            var (pets, missing) = TeamCarryRunner.FromBag(bag);
            if (missing > 0)
            {
                SetStatus($"阵容管理：有 {missing} 只宠物没读到捕获时间，请打开一次背包后重试");
                return;
            }
            name = (name ?? "").Trim();
            if (TeamPlanStore.Validate(name, pets) is string invalid)
            {
                SetStatus("阵容管理：" + invalid);
                return;
            }
            string equipmentNote = "";
            if (_teamManagementPanel.w7DyPTBIEwO())
            {
                var runner = new EquipRunner(new BattleWatcherTeamLink(watcher), qtOILAAUid);
                var equipment = await runner.WornByAsync(CancellationToken.None);
                if (!CanSaveTeam(store, watcher, account, pets)) return;
                if (equipment != null) pets = TeamPlanSnapshot.WithEquipment(pets, equipment);
                else equipmentNote = "（装备列表没读到，这次没记录装备；可以稍后再存一次）";
            }
            bool overwrite = store.Get(name) != null;
            if (overwrite && !ConfirmTeamChange($"检测到相同名称方案“{name}”已存在，是否将其覆盖？")) return;
            if (!CanSaveTeam(store, watcher, account, pets)) return;
            string? error = store.Save(name, pets, overwrite);
            if (error != null) { SetStatus("阵容管理：" + error); return; }
            RefreshTeamPlans(name);
            int count = pets.Sum(pet => pet.Equips?.Count ?? 0);
            SetStatus($"为账号{account}储存阵容方案“{name}”成功！" + (count > 0 ? $"（记下 {count} 件装备）" : equipmentNote));
        }
        finally { _savingTeamPlan = false; }
    }

    private bool ConfirmTeamChange(string prompt) => ChoiceDialogForm.aPBFsgHXZV(this, rN8ZeMInl1(), prompt,
        ClientBrand.Name + " · 阵容管理", MessageBoxButtons.YesNo) == DialogResult.Yes;

    private void RenameTeamPlan(string from, string to)
    {
        var store = GetTeamPlanStore();
        if (store == null) return;
        string? error = store.Rename(from, to);
        if (error != null) { SetStatus("阵容管理：" + error); return; }
        RefreshTeamPlans(to.Trim());
        SetStatus($"已将阵容方案“{from}”重命名为“{to.Trim()}”。");
    }

    private void DeleteTeamPlan(string name)
    {
        var store = GetTeamPlanStore();
        if (store == null || !ConfirmTeamChange($"确定删除阵容方案“{name}”？")) return;
        if (IsDisposed || Disposing || store != _teamPlanStore || _teamPlanAccount != TeamAccount()) return;
        string? error = store.Delete(name);
        if (error != null) { SetStatus("阵容管理：" + error); return; }
        RefreshTeamPlans();
        SetStatus($"为账号{_teamPlanAccount}删除阵容方案“{name}”成功！");
    }
}
