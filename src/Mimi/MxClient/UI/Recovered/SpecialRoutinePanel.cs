using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Pet.Recovered;

namespace MxClient.UI.Recovered;

internal sealed class SpecialRoutinePanel : UserControl
{
    private readonly Func<IReadOnlyList<MicroOperationPet>> _team;
    private readonly Func<Task<bool>>? _refresh;
    private readonly Action<SpecialRoutineSelection> _execute;
    private readonly ComboBox _mode = new() { Name = "specialMode", DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "专用压 PP 流程" };
    private readonly ComboBox _target = new() { Name = "specialPet", DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "特殊流程目标宠物" };
    private readonly Label _description = new() { ForeColor = SystemColors.GrayText };
    private readonly Label _hint = new() { Name = "specialHint", ForeColor = SystemColors.GrayText };
    private readonly Button _run = new() { Name = "specialRun", Text = "开始执行" };
    private readonly Button _reload = new() { Text = "刷新队伍" };
    private SpecialRoutineChoice? _remembered;
    private bool _updating;

    internal SpecialRoutinePanel(Func<IReadOnlyList<MicroOperationPet>> team, Func<Task<bool>>? refresh,
        Action<SpecialRoutineSelection> execute, SpecialRoutineChoice? remembered = null)
    {
        _team = team;
        _refresh = refresh;
        _execute = execute;
        _remembered = remembered;
        Dock = DockStyle.Fill;
        AutoScroll = true;
        _mode.SetBounds(100, 57, 340, 25);
        _target.SetBounds(100, 99, 224, 25);
        _reload.SetBounds(334, 97, 106, 29);
        _description.SetBounds(20, 141, 420, 62);
        _hint.SetBounds(20, 211, 296, 52);
        _run.SetBounds(330, 218, 110, 34);
        Controls.AddRange(new Control[]
        {
            new Label { Text = "选择专用流程和目标宠物，再开始执行。", Bounds = new Rectangle(20, 15, 420, 26) },
            new Label { Text = "专用流程", Bounds = new Rectangle(20, 57, 70, 25), TextAlign = ContentAlignment.MiddleLeft },
            new Label { Text = "目标宠物", Bounds = new Rectangle(20, 99, 70, 25), TextAlign = ContentAlignment.MiddleLeft },
            _mode, _target, _reload, _description, _hint, _run
        });
        _mode.Items.AddRange(SpecialRoutineOption.All);
        _mode.SelectedIndexChanged += (_, _) => RefreshTargets();
        _target.SelectedIndexChanged += (_, _) => TargetChanged();
        _reload.Click += async (_, _) => await ReloadAsync();
        _run.Click += (_, _) => ExecuteSelected();
        _mode.SelectedItem = SpecialRoutineOption.All.FirstOrDefault(option => option.Kind == remembered?.Kind) ?? SpecialRoutineOption.All[0];
    }

    private void TargetChanged()
    {
        if (_updating) return;
        if (_mode.SelectedItem is SpecialRoutineOption option && _target.SelectedItem is MicroOperationPet pet)
            _remembered = new SpecialRoutineChoice(option.Kind, pet.CatchTime);
        UpdateHint();
    }

    private void ExecuteSelected()
    {
        if (_mode.SelectedItem is SpecialRoutineOption option && _target.SelectedItem is MicroOperationPet pet && option.ValidationError(pet) == null)
            _execute(new SpecialRoutineSelection(option, pet));
    }

    private async Task ReloadAsync()
    {
        _mode.Enabled = _target.Enabled = _reload.Enabled = _run.Enabled = false;
        _hint.Text = "正在刷新队伍…";
        try
        {
            bool refreshed = _refresh != null && await _refresh();
            if (IsDisposed || Disposing) return;
            RefreshTargets();
            if (!refreshed)
            {
                _hint.Text = "未能刷新队伍，请稍后重试。";
                _run.Enabled = false;
            }
        }
        catch (Exception error)
        {
            if (IsDisposed || Disposing) return;
            _hint.Text = "刷新失败：" + error.Message;
            _run.Enabled = false;
        }
        finally
        {
            if (!IsDisposed && !Disposing) _mode.Enabled = _target.Enabled = _reload.Enabled = true;
        }
    }

    internal void RefreshTargets()
    {
        if (_mode.SelectedItem is not SpecialRoutineOption option) return;
        var previous = _target.SelectedItem as MicroOperationPet;
        uint? catchTime = previous?.Species == option.Species ? previous.CatchTime
            : _remembered?.Kind == option.Kind ? _remembered.CatchTime : null;
        _updating = true;
        _target.BeginUpdate();
        try
        {
            _target.Items.Clear();
            foreach (var pet in _team().Where(option.Matches)) _target.Items.Add(pet);
            var match = MicroOperationPet.FindUnique(_target.Items.Cast<MicroOperationPet>(), option.Species, catchTime.GetValueOrDefault());
            _target.SelectedIndex = match != null ? _target.Items.IndexOf(match) : _target.Items.Count == 1 && !catchTime.HasValue ? 0 : -1;
        }
        finally
        {
            _target.EndUpdate();
            _updating = false;
        }
        _description.Text = option.Description;
        UpdateHint();
    }

    private void UpdateHint()
    {
        _run.Enabled = false;
        if (_mode.SelectedItem is not SpecialRoutineOption option) return;
        if (_target.SelectedItem is not MicroOperationPet pet)
        {
            _hint.Text = _target.Items.Count == 0 ? "队伍中没有对应宠物，请刷新队伍。" : "请选择要操作的那只宠物。";
            return;
        }
        string? error = option.ValidationError(pet);
        _run.Enabled = error == null;
        _hint.Text = error ?? $"当前防控 PP：{pet.Skills.First(skill => skill.Id == option.Skill).Pp}。请在对局开始前执行。";
    }
}
