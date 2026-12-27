using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Pet.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed partial class MicroOperationAssistantForm : ClientSurfaceForm
{
    private readonly Func<IReadOnlyList<MicroOperationPet>> _team;
    private readonly Func<Task<bool>>? _refresh;
    private readonly Func<MicroOperationAssistantForm, Task> _execute;
    private readonly TabControl _tabs = new() { Bounds = new Rectangle(10, 10, 460, 300) };
    private readonly SpecialRoutinePanel _specialPanel;
    private readonly ComboBox _pets = new();
    private readonly ComboBox _skills = new();
    private readonly NumericUpDown _count = new() { Minimum = 1, Maximum = 1, TextAlign = HorizontalAlignment.Center };
    private readonly CheckBox _cancelBloodline = new();
    private readonly Label _remaining = new();
    private readonly Label _hint = new();
    private readonly Button _run = new();
    private readonly ToolTip _tips = ThemedToolTips.pIXDsYlKFw(new ToolTip());
    private OutlinedActionButton _refreshButton = null!;
    private CommonRoutineChoice? _choice;
    private bool _rebuilding;

    public RoutinePreferences Preferences { get; private set; }
    public int Slot { get; private set; } = 1;
    public int Species { get; private set; }
    public ushort Skill { get; private set; }
    public int Rounds { get; private set; } = 1;
    public bool CancelBloodline { get; private set; }
    public SpecialRoutineSelection? Special { get; private set; }

    public MicroOperationAssistantForm(Func<IReadOnlyList<MicroOperationPet>> team, Func<Task<bool>>? requestRefresh,
        RoutinePreferences? remembered, Func<MicroOperationAssistantForm, Task> execute)
    {
        _team = team;
        _refresh = requestRefresh;
        _execute = execute;
        Preferences = remembered ?? new RoutinePreferences();
        if (Preferences.Common is { Species: > 0, CatchTime: > 0, Skill: > 0 } previous) _choice = previous;
        var commonPage = new TabPage("通用技能 PP");
        BuildLayout(commonPage);
        commonPage.BackColor = BackColor;
        _pets.SelectedIndexChanged += (_, _) =>
        {
            if (_rebuilding) return;
            _choice = null;
            _count.Value = 1;
            _cancelBloodline.Checked = false;
            LoadSkills(0);
        };
        _skills.SelectedIndexChanged += (_, _) => { if (!_rebuilding) UpdateSkill(); };
        _refreshButton.Click += async (_, _) => await RefreshTeamAsync();
        _run.Click += async (_, _) => await ExecuteCommonAsync();
        var specialPage = new TabPage("特殊宠物防控 PP") { BackColor = BackColor };
        _specialPanel = new SpecialRoutinePanel(team, requestRefresh, async selection =>
        {
            Special = selection;
            Preferences = Preferences with { SpecialTab = true, Special = new SpecialRoutineChoice(selection.Option.Kind, selection.Pet.CatchTime) };
            await RunSelectionAsync();
        }, Preferences.Special);
        specialPage.Controls.Add(_specialPanel);
        _tabs.TabPages.AddRange(new[] { commonPage, specialPage });
        _tabs.SelectedIndexChanged += (_, _) =>
        {
            if (_tabs.SelectedTab == specialPage) _specialPanel.RefreshTargets();
            else LoadTeam();
        };
        UiTransitionAnimator.YXRJgdqfyY(_tabs);
        Controls.Add(_tabs);
        LoadTeam();
        if (Preferences.SpecialTab) _tabs.SelectedTab = specialPage;
    }

    private async Task RefreshTeamAsync()
    {
        _refreshButton.Enabled = _pets.Enabled = _skills.Enabled = _count.Enabled = _run.Enabled = false;
        _hint.Text = "正在刷新队伍…";
        try
        {
            bool refreshed = _refresh != null && await _refresh();
            if (IsDisposed || Disposing) return;
            LoadTeam(refreshed ? "队伍已刷新。" : "暂时无法刷新，可继续使用当前队伍。");
        }
        catch (Exception error)
        {
            if (!IsDisposed && !Disposing) DisableSkill("刷新失败：" + error.Message);
        }
        finally
        {
            if (!IsDisposed && !Disposing) _refreshButton.Enabled = _pets.Enabled = true;
        }
    }

    private void LoadTeam(string? message = null)
    {
        var previous = _pets.SelectedItem as MicroOperationPet;
        if (previous != null && _skills.SelectedItem is MicroOperationSkill skill)
            _choice = new CommonRoutineChoice(previous.Species, previous.CatchTime, skill.Id, (int)_count.Value, _cancelBloodline.Checked);
        var team = _team() ?? Array.Empty<MicroOperationPet>();
        _rebuilding = true;
        _pets.BeginUpdate();
        try
        {
            _pets.Items.Clear();
            foreach (var pet in team) _pets.Items.Add(pet);
            if (team.Count == 0)
            {
                _skills.Items.Clear();
                DisableSkill("请先点「刷新队伍」。列表仍为空时，请在游戏里打开宠物背包后再试。");
                return;
            }
            if (_choice == null) _pets.SelectedIndex = 0;
            else
            {
                var target = _choice.CatchTime == 0 && previous != null
                    ? team.FirstOrDefault(pet => pet.Slot == previous.Slot && pet.Species == previous.Species)
                    : MicroOperationPet.FindUnique(team, _choice.Species, _choice.CatchTime);
                _pets.SelectedItem = target;
                if (target == null)
                {
                    _skills.Items.Clear();
                    _cancelBloodline.Checked = false;
                    DisableSkill("上次选择的宠物不在当前队伍，请重新选择。");
                    return;
                }
            }
        }
        finally
        {
            _pets.EndUpdate();
            _rebuilding = false;
        }
        LoadSkills(_choice?.Skill ?? 0);
        if (_choice != null && _skills.SelectedItem is MicroOperationSkill)
        {
            _count.Value = Math.Clamp(_choice.Count, 1, (int)_count.Maximum);
            _cancelBloodline.Checked = _choice.CancelBloodline;
        }
        if (message != null && _run.Enabled) _hint.Text = message;
    }

    private void LoadSkills(ushort preferred)
    {
        _rebuilding = true;
        _skills.BeginUpdate();
        try
        {
            _skills.Items.Clear();
            if (_pets.SelectedItem is MicroOperationPet pet)
                foreach (var skill in pet.Skills) _skills.Items.Add(skill);
            if (_skills.Items.Count == 0)
            {
                DisableSkill("当前宠物暂无可选技能，请更换宠物或刷新队伍。");
                return;
            }
            if (preferred == 0) _skills.SelectedIndex = 0;
            else _skills.SelectedItem = _skills.Items.Cast<MicroOperationSkill>().FirstOrDefault(skill => skill.Id == preferred);
            if (_skills.SelectedIndex < 0)
            {
                DisableSkill("上次选择的技能已更换，请重新选择技能。");
                _skills.Enabled = true;
                _cancelBloodline.Checked = false;
                return;
            }
        }
        finally
        {
            _skills.EndUpdate();
            _rebuilding = false;
        }
        UpdateSkill();
    }

    private void UpdateSkill()
    {
        if (_skills.SelectedItem is not MicroOperationSkill skill) return;
        int species = (_pets.SelectedItem as MicroOperationPet)?.Species ?? 0;
        _skills.Enabled = true;
        _count.Enabled = _run.Enabled = skill.Pp != 0;
        _count.Maximum = SkillHitCountPolicy.Maximum(species, skill.Id, skill.Pp);
        _remaining.Text = skill.Pp < 0 ? "剩余 PP 未知" : skill.PpMax > 0 ? $"剩余 PP  {skill.Pp} / {skill.PpMax}" : $"剩余 PP  {skill.Pp}";
        _hint.Text = skill.Pp == 0 ? "当前技能 PP 已耗尽，请选择其他技能。"
            : SkillHitCountPolicy.IsDance(species, skill.Id) ? "妙舞凝睇可连用 3 次，按回合结算核对 PP。" : "请在对局开始前执行。";
    }

    private void DisableSkill(string message)
    {
        _skills.Enabled = _count.Enabled = _run.Enabled = false;
        _count.Maximum = 1;
        _remaining.Text = "剩余 PP  —";
        _hint.Text = message;
    }

    private async Task ExecuteCommonAsync()
    {
        if (_pets.SelectedItem is not MicroOperationPet pet || _skills.SelectedItem is not MicroOperationSkill skill || skill.Pp == 0) return;
        Special = null;
        Slot = pet.Slot;
        Species = pet.Species;
        Skill = skill.Id;
        Rounds = (int)_count.Value;
        CancelBloodline = _cancelBloodline.Checked;
        Preferences = Preferences with
        {
            SpecialTab = false,
            Common = pet.CatchTime == 0 ? null : new CommonRoutineChoice(Species, pet.CatchTime, Skill, Rounds, CancelBloodline)
        };
        await RunSelectionAsync();
    }

    private async Task RunSelectionAsync()
    {
        string title = Text;
        Text = title + " · 执行中";
        _tabs.Enabled = false;
        try { await _execute(this); }
        finally
        {
            if (!IsDisposed && !Disposing)
            {
                Text = title;
                _tabs.Enabled = true;
                LoadTeam();
                _specialPanel.RefreshTargets();
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _tips.Dispose();
        base.Dispose(disposing);
    }
}
