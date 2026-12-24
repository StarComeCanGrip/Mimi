using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.UI;

using MxClient.UI.Rendering;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;

using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class BattleMarkOrderForm : ClientSurfaceForm
{
	internal List<string> MarkOrder { get; private set; } = [];
	internal List<string> GroupOrder { get; private set; } = [];
	internal List<string> CounterOrder { get; private set; } = [];
	internal List<string> SummaryOrder { get; private set; } = [];
	internal Dictionary<string, bool> SummaryVisibility { get; private set; } = new(StringComparer.Ordinal);
	internal Dictionary<string, bool>? GroupVisibility { get; private set; } = null;

	internal BattleMarkOrderForm(AppConfig config, Func<TeamPet[]?>? readTeam = null)
	{
		Text = "奶龙微端 · 标记显示顺序";
		base.AutoScaleMode = AutoScaleMode.None;
		base.ClientSize = new Size(520, 480);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = (base.MinimizeBox = false);
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.CenterParent;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		var icons = new BattleMarkOrderPanel(config, true, null, config.MarkGroupVisibility)
		{
			Dock = DockStyle.Fill
		};
		var counters = new BattleMarkOrderPanel(config, false, readTeam)
		{
			Dock = DockStyle.Fill
		};
		var summary = new BattleSummarySettingsPanel(config.BattleSummaryOrder, config.BattleSummaryVisibility);
		TabControl tabControl = new TabControl
		{
			Bounds = new Rectangle(8, 8, 504, 424)
		};
		TabPage tabPage = new TabPage("图标类型排序")
		{
			BackColor = BackColor
		};
		TabPage tabPage2 = new TabPage("奶龙计数排序")
		{
			BackColor = BackColor
		};
		TabPage tabPage3 = new TabPage("摘要设置")
		{
			BackColor = BackColor
		};
		tabPage.Controls.Add(icons);
		tabPage2.Controls.Add(counters);
		tabPage3.Controls.Add(summary);
		tabControl.TabPages.AddRange(new TabPage[3] { tabPage, tabPage2, tabPage3 });
		UiTransitionAnimator.YXRJgdqfyY(tabControl);
		Button button = new Button
		{
			Text = "应用",
			Bounds = new Rectangle(318, 442, 90, 28)
		};
		Button button2 = new Button
		{
			Text = "取消",
			Bounds = new Rectangle(418, 442, 90, 28),
			DialogResult = DialogResult.Cancel
		};
		button.Click += delegate
		{
			GroupOrder = icons.GetGroupOrder();
			CounterOrder = counters.GetCounterOrder();
			MarkOrder = icons.BuildCombinedOrder(CounterOrder);
			GroupVisibility = icons.GetGroupVisibility();
			SummaryOrder = summary.GetSummaryOrder();
			SummaryVisibility = summary.GetSummaryVisibility();
			DialogResult = DialogResult.OK;
		};
		base.Controls.AddRange(new Control[3] { tabControl, button, button2 });
		base.AcceptButton = button;
		base.CancelButton = button2;
		Rectangle workingArea = Screen.FromControl(Form.ActiveForm ?? this).WorkingArea;
		float val = Math.Min(((float)workingArea.Width - 40f) / (float)base.ClientSize.Width, ((float)workingArea.Height - 70f) / (float)base.ClientSize.Height);
		UiScaleManager.GSPyFdn57jA(this, Math.Min(UiScaleManager.j2hyFnuv4WA, Math.Max(0.5f, val)));
		ClientThemeManager.RmGy0ym2V0k(this);
	}

}
