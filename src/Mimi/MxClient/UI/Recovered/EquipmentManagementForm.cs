using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MxClient.Core.Pet;
using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class EquipmentManagementForm : ClientSurfaceForm
{
    private static readonly (string Label, int Id)[] SpecialAttributes =
        [("暴击", 9), ("闪避", 8), ("命中", 7), ("抗暴", 10)];

    private readonly ComboBox target = Choice(150);
    private readonly ComboBox special = Choice(110);
    private readonly ComboBox weapon = Choice(150);
    private readonly ComboBox armor = Choice(110);
    private readonly CheckBox storage = new() { Text = "仓库宠物", AutoSize = true, Checked = true, Location = new(84, 84) };
    private readonly CheckBox reserves = new() { Text = "背包后位", AutoSize = true, Location = new(176, 84) };
    private readonly CheckBox all = new() { Text = "所有宠物", AutoSize = true, Location = new(268, 84) };
    private readonly Button wear = Command("立即穿戴", 12);
    private readonly Button removeBag = Command("背包全卸", 159);
    private readonly Button removeStorage = Command("仓库全卸", 306);
    private readonly ToolTip tips = ThemedToolTips.pIXDsYlKFw(new ToolTip());
    private readonly Label status = new()
    {
        Location = new(12, 156), Size = new(404, 56), ForeColor = Color.FromArgb(102, 102, 102),
        Text = "选好目标宠物和属性，点「立即穿戴」；战斗中不能操作。"
    };
    private IReadOnlyList<(string Name, bool Magic)> pets = [];

    public event Action<int, EquipWish>? WearRequested;
    public event Action<bool>? TakeOffRequested;

    public EquipmentManagementForm()
    {
        Text = "奶龙微端 · 装备管理";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.None;
        Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
        ClientSize = new Size(428, 222);
        AddChoice("目标宠物:", target, 12, 12);
        AddChoice("附加属性:", special, 244, 12);
        AddChoice("武器类型:", weapon, 12, 46);
        AddChoice("防具类型:", armor, 244, 46);
        foreach (var attribute in SpecialAttributes) special.Items.Add(attribute.Label);
        weapon.Items.AddRange(["物攻", "魔攻"]);
        armor.Items.AddRange(["物防", "魔防"]);
        special.SelectedIndex = 2;
        weapon.SelectedIndex = armor.SelectedIndex = 1;
        Controls.Add(new Label { Text = "允许脱卸:", AutoSize = true, Location = new(12, 86) });
        Controls.AddRange([storage, reserves, all, wear, removeBag, removeStorage, status]);
        tips.SetToolTip(weapon, "切换目标宠物时自动按宠物的物攻 / 魔攻倾向选好，也可以手动改");
        tips.SetToolTip(storage, "可以把仓库宠物身上的装备拆下来给目标穿");
        tips.SetToolTip(reserves, "可以拆背包里除首发、目标以外宠物身上的装备");
        tips.SetToolTip(all, "任何宠物身上的装备都可以拆（包括背包首发）");
        tips.SetToolTip(wear, "武器 / 防具按上面的类型挑，饰品不分类型；附加属性对上的优先，其次看基础数值");
        target.SelectedIndexChanged += (_, _) => SelectDefaults();
        wear.Click += (_, _) => RequestWear();
        removeBag.Click += (_, _) => TakeOffRequested?.Invoke(true);
        removeStorage.Click += (_, _) => TakeOffRequested?.Invoke(false);
        UiScaleManager.GSPyFdn57jA(this, UiScaleManager.j2hyFnuv4WA);
        ClientThemeManager.j9Ey0EZQ9HN(this);
    }

    private static ComboBox Choice(int width) => new() { Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
    private static Button Command(string text, int left) => new() { Text = text, Size = new(110, 30), Location = new(left, 116) };

    private void AddChoice(string label, Control box, int left, int top)
    {
        Controls.Add(new Label { Text = label, AutoSize = true, Location = new(left, top + 4) });
        box.Location = new Point(left + 64, top);
        Controls.Add(box);
    }

    public void SetPets(IReadOnlyList<(string Name, bool Magic)> choices)
    {
        int selected = target.SelectedIndex;
        pets = choices;
        target.Items.Clear();
        for (int index = 0; index < pets.Count; index++) target.Items.Add($"{index + 1}.{pets[index].Name}");
        if (pets.Count > 0) target.SelectedIndex = selected >= 0 && selected < pets.Count ? selected : 0;
    }

    private void SelectDefaults()
    {
        int index = target.SelectedIndex;
        if (index >= 0 && index < pets.Count) weapon.SelectedIndex = armor.SelectedIndex = pets[index].Magic ? 1 : 0;
    }

    private void RequestWear()
    {
        if (target.SelectedIndex < 0) { ShowResult("背包里没有宠物（先点「刷新背包」）"); return; }
        var wish = new EquipWish(weapon.SelectedIndex == 0 ? 1 : 3, armor.SelectedIndex == 0 ? 2 : 4,
            SpecialAttributes[Math.Max(0, special.SelectedIndex)].Id, storage.Checked, reserves.Checked, all.Checked);
        WearRequested?.Invoke(target.SelectedIndex, wish);
    }

    public void SetBusy(bool busy)
    {
        wear.Enabled = removeBag.Enabled = removeStorage.Enabled = !busy;
        if (busy) ShowResult("执行中，请稍候……");
    }

    public void ShowResult(string message)
    {
        status.Text = message;
        tips.SetToolTip(status, message);
    }

    protected override void OnFormClosing(FormClosingEventArgs args)
    {
        if (args.CloseReason != CloseReason.UserClosing) { base.OnFormClosing(args); return; }
        args.Cancel = true;
        Hide();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) tips.Dispose();
        base.Dispose(disposing);
    }
}
