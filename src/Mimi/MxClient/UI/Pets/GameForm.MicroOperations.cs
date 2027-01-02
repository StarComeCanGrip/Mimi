using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Pet.Recovered;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private async Task ShowMicroOperationsAsync()
    {
        if (_microOperationDialog is { IsDisposed: false } existing)
        {
            existing.Activate();
            return;
        }
        if (_microOperationRunning) { SetStatus("压技能：请等本次执行结束。"); return; }
        var battle = _battleWatcher;
        if (battle == null) { SetStatus("战前微操：嗅探还没接上"); return; }
        var identity = (battle.MyUin, battle.Room);
        bool Current() => !IsDisposed && !Disposing && battle == _battleWatcher && identity == (battle.MyUin, battle.Room);
        if (!await EnsureIntimacyTeamReadyAsync("战前微操") || !Current() || _microOperationRunning ||
            _microOperationDialog is { IsDisposed: false }) return;

        var settings = ApplicationStartup.GetConfig().SkillPressurePreferences ??= new Dictionary<uint, JsonElement>();
        RoutinePreferences? remembered = null;
        if (identity.MyUin != 0 && settings.TryGetValue(identity.MyUin, out var stored))
        {
            try { remembered = stored.Deserialize<RoutinePreferences>(); }
            catch (JsonException) { }
        }
        IReadOnlyList<MicroOperationPet> Team() => Current() ? ReadMicroOperationTeam(battle) : Array.Empty<MicroOperationPet>();
        async Task<bool> RefreshAsync() => Current() && await RequestPetBagAsync(battle) && Current();
        async Task ExecuteAsync(MicroOperationAssistantForm selection)
        {
            if (!Current()) { SetStatus("微操助手：账号或场景连接已变化，请重新打开。"); return; }
            if (_microOperationRunning || IsRoutineRunning()) { SetStatus("压技能：请等当前例程结束。"); return; }
            _microOperationRunning = true;
            try
            {
                MicroOperationPet? target = null;
                int rounds = selection.Rounds;
                if (selection.Special == null)
                {
                    if (!await RefreshAsync() || IsRoutineRunning() || selection.IsDisposed || selection.Disposing)
                    {
                        SetStatus("压技能：未能确认当前队伍，请脱战后刷新再试。");
                        return;
                    }
                    if (selection.Preferences.Common is not { } common ||
                        (target = MicroOperationPet.FindUnique(Team(), common.Species, common.CatchTime)) == null ||
                        target.Slot != selection.Slot)
                    {
                        SetStatus("压技能：请从已刷新的队伍中重新选择宠物。");
                        return;
                    }
                    var skill = target.Skills.FirstOrDefault(s => s.Id == selection.Skill);
                    if (skill == null || skill.Pp <= 0)
                    {
                        SetStatus(skill?.Pp == 0 ? "压技能：所选技能已无 PP。" : "压技能：未能确认所选技能和 PP，请重新选择。");
                        return;
                    }
                    rounds = Math.Min(rounds, SkillHitCountPolicy.Maximum(target.Species, skill.Id, skill.Pp));
                }
                if (identity.MyUin != 0)
                {
                    settings[identity.MyUin] = JsonSerializer.SerializeToElement(selection.Preferences);
                    if (!ApplicationStartup.GetConfig().TrySave()) SetStatus("压技能：设置只记在本次打开的奶龙里。");
                }
                if (selection.Special is { } special) await SmSI8cUTLl(special);
                else if (target != null)
                    await V8X3vwUp78(target.Slot, target.Species, target.CatchTime, selection.Skill, rounds, selection.CancelBloodline);
                if (!selection.IsDisposed && !selection.Disposing) await RefreshAsync();
            }
            catch (Exception error) { if (Current()) SetStatus("压技能：" + error.Message); }
            finally { _microOperationRunning = false; }
        }

        var dialog = new MicroOperationAssistantForm(Team, RefreshAsync, remembered, ExecuteAsync);
        try
        {
            UiScaleManager.GSPyFdn57jA(dialog, n8MUvkLxHJ);
            ClientThemeManager.j9Ey0EZQ9HN(dialog);
            dialog.HandleCreated += (_, _) => ClientAppearanceSettings.xsS6Omi003(dialog, ClientThemeManager.DGayE0bpXES);
            dialog.Shown += (_, _) => o7r7VELIkU(dialog.Handle, 295, 65537, IntPtr.Zero);
            Point anchor = rQSUAayTSL.PointToScreen(fwi77cqedO(new Rectangle(340, 360, 0, 0)).Location);
            dialog.StartPosition = FormStartPosition.Manual;
            dialog.Location = new Point(Math.Max(0, anchor.X - dialog.Width / 2), Math.Max(0, anchor.Y));
            _microOperationDialog = dialog;
            dialog.FormClosed += (_, _) => { if (_microOperationDialog == dialog) _microOperationDialog = null; };
            dialog.Show(this);
        }
        catch
        {
            if (_microOperationDialog == dialog) _microOperationDialog = null;
            dialog.Dispose();
            throw;
        }
    }

    private bool HasMicroOperationTarget(BattleWatcher battle, int slot, int species, uint catchTime, ushort skill)
    {
        if (battle != _battleWatcher || catchTime == 0) return false;
        TeamPet[] matches = battle.TeamPetsSnapshot().Where(p => p.Species == species && p.CatchTime == catchTime).ToArray();
        return matches.Length == 1 && matches[0].Slot == slot && matches[0].Skills.Any(s => s.Id == skill && s.Pp > 0);
    }

    private async Task<bool> RunMicroActionStageAsync(BattleWatcher battle, int slot, int species, uint catchTime, ushort skill, int rounds)
    {
        if (battle != _battleWatcher || !battle.InBattle) return false;
        if (!HasMicroOperationTarget(battle, slot, species, catchTime, skill) ||
            !battle.Model.MySpirits.Any(pet => pet.Index == slot && pet.Id == species && pet.SkillIds.Contains(skill)))
        {
            await RunBattleActionStageAsync(slot, 0, 0);
            SetStatus("战前微操：所选宠物或技能与开战数据不一致，请刷新后重试");
            return false;
        }
        int pp = GetRoutineSkillPp(battle.Model, slot, skill);
        if (pp == 0)
        {
            await RunBattleActionStageAsync(slot, 0, 0);
            SetStatus("战前微操：所选技能已无 PP");
            return false;
        }
        int availableRounds = pp > 0 ? Math.Min(rounds, pp) : rounds;
        if (!await RunBattleActionStageAsync(slot, skill, availableRounds, stopAtZero: true))
        {
            SetStatus("战前微操：未确认所选技能出招与脱战结算，请刷新背包查看");
            return false;
        }
        int ppLeft = GetRoutineSkillPp(battle.Model, slot, skill);
        SetStatus(ppLeft >= 0 ? $"战前微操：已结算，所选技能剩余 {ppLeft} PP" : "战前微操：已结算，剩余 PP 请刷新背包查看");
        return true;
    }

    private IReadOnlyList<MicroOperationPet> ReadMicroOperationTeam(BattleWatcher battle)
    {
        var catalog = battle.Catalog;
        MicroOperationSkill Describe(ushort id, int pp)
        {
            var info = catalog?.Skill(id);
            return new MicroOperationSkill(id, info?.Name ?? $"0x{id:X}", pp, info?.PpMax ?? 0);
        }
        var team = battle.TeamPetsSnapshot();
        if (team.Length > 0)
            return team.Select(pet => new MicroOperationPet(pet.Slot, KQs3jq0Sbp(pet.Species),
                pet.Skills.Select(skill => Describe(skill.Id, skill.Pp)).ToArray(), pet.Species, pet.CatchTime)).ToArray();

        var projected = new List<MicroOperationPet>();
        foreach (var pet in battle.Model.MySpirits)
        {
            var skills = new List<MicroOperationSkill>();
            for (int slot = 0; slot < 4; slot++)
                if (pet.SkillIds[slot] != 0) skills.Add(Describe(pet.SkillIds[slot], pet.KnownPpAt(slot) is byte pp ? pp : -1));
            if (skills.Count == 0)
                foreach (ushort id in PetSkillCacheLoader.DOayoR5H2tP(pet.Id))
                    if (id != 0) skills.Add(Describe(id, -1));
            projected.Add(new MicroOperationPet(pet.Index, KQs3jq0Sbp((int)pet.Id), skills.ToArray(), (int)pet.Id));
        }
        return projected;
    }
}
