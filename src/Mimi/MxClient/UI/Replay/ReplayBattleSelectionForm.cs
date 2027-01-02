using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Collections.Generic;
using MxClient.Core.Replay;
using MxClient.UI.Theming;

namespace MxClient.UI;

internal sealed class ReplayBattleSelectionForm : Form
{
	private readonly ListBox _battles = new() { Dock = DockStyle.Fill, AccessibleName = "录像中的对局", HorizontalScrollbar = true };
	internal ReplayRecording.Battle? SelectedBattle { get; private set; }

	internal ReplayBattleSelectionForm(IReadOnlyList<ReplayRecording.Battle> battles)
	{
		Text = "选择录像中的对局";
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		StartPosition = FormStartPosition.CenterParent;
		AutoScaleMode = AutoScaleMode.Dpi;
		ClientSize = new Size(620, 300);
		MinimumSize = new Size(420, 220);
		ShowInTaskbar = false;
		MinimizeBox = false;
		MaximizeBox = false;

		var content = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 2 };
		content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
		content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		Controls.Add(content);
		var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
		var confirm = new Button { Text = "确定", Enabled = false, AutoSize = true };
		var cancel = new Button { Text = "取消", DialogResult = DialogResult.Cancel, AutoSize = true };
		actions.Controls.Add(cancel);
		actions.Controls.Add(confirm);
		content.Controls.Add(_battles, 0, 0);
		content.Controls.Add(actions, 0, 1);

		foreach (var battle in battles)
		{
			string time = battle.OpenedAt?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? "时间未记录";
			string opponent = string.IsNullOrWhiteSpace(battle.OpponentName) ? $"#{battle.Opponent}" : battle.OpponentName.ReplaceLineEndings(" ").Trim();
			string mode = battle.Mode switch { 1 or 2 => "野怪", 3 => "自由", 17 => "天梯", _ => "系别" };
			_battles.Items.Add($"第 {battle.Number} 场   {time}   [{mode}]   {opponent}");
		}
		_battles.SelectedIndexChanged += (_, _) => confirm.Enabled = _battles.SelectedIndex >= 0;
		_battles.DoubleClick += (_, _) => confirm.PerformClick();
		confirm.Click += (_, _) =>
		{
			if (_battles.SelectedIndex < 0)
				return;
			SelectedBattle = battles[_battles.SelectedIndex];
			DialogResult = DialogResult.OK;
		};
		AcceptButton = confirm;
		CancelButton = cancel;
		ClientThemeManager.j9Ey0EZQ9HN(this);
	}
}
