using System.Drawing;
using System.Windows.Forms;
using MxClient.UI.Controls;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed partial class MicroOperationAssistantForm
{
	private Label CreateLabel(string text, int left, int top, int width, int height) => new()
	{
		Text = text, Bounds = new Rectangle(left, top, width, height), TextAlign = ContentAlignment.MiddleLeft,
		ForeColor = Color.FromArgb(51, 51, 51), Font = Font
	};

	private void BuildLayout(TabPage page)
	{
		Text = "微操助手";
		FormBorderStyle = FormBorderStyle.FixedDialog;
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = false;
		MinimizeBox = false;
		ShowInTaskbar = false;
		ClientSize = new Size(480, 320);
		BackColor = Color.FromArgb(249, 249, 249);
		AutoScaleMode = AutoScaleMode.None;
		Font = ClientFontManager.B4KyiA3rHH5("Microsoft YaHei UI", 9f, 15f);
		KeyPreview = true;
		KeyDown += (_, args) => { if (args.KeyCode == Keys.Escape) Close(); };
		Label heading = CreateLabel("通用技能 PP", 20, 12, 240, 26);
		heading.Font = ClientFontManager.B4KyiA3rHH5("Microsoft YaHei UI", 13f, 22f, FontStyle.Bold);
		Label instructions = CreateLabel("选定出战宠物与技能，再设定施放次数。", 20, 41, 420, 20);
		instructions.ForeColor = Color.FromArgb(102, 102, 102);
		BufferedPanel bufferedPanel = new BufferedPanel
		{
			Bounds = new Rectangle(20, 73, 420, 130),
			BackColor = Color.FromArgb(238, 238, 238)
		};
		_pets.SetBounds(88, 13, 206, 25);
		_pets.Font = Font;
		_pets.AccessibleName = "出战宠物";
		_pets.DropDownStyle = ComboBoxStyle.DropDownList;
		_pets.DropDownWidth = 320;
		_refreshButton = new OutlinedActionButton
		{
			Text = "刷新队伍",
			Bounds = new Rectangle(306, 11, 98, 29),
			Cursor = Cursors.Hand,
			Font = Font
		};
		_skills.SetBounds(88, 52, 206, 25);
		_skills.Font = Font;
		_skills.AccessibleName = "施放技能";
		_skills.DropDownStyle = ComboBoxStyle.DropDownList;
		_skills.DropDownWidth = 320;
		_cancelBloodline.SetBounds(306, 52, 98, 25);
		_cancelBloodline.Text = "取消血脉";
		_cancelBloodline.Font = Font;
		_cancelBloodline.ForeColor = Color.FromArgb(51, 51, 51);
		_tips.SetToolTip(_cancelBloodline, "仅对本次微操生效。");
		_count.SetBounds(88, 91, 80, 25);
		_count.Font = Font;
		_count.AccessibleName = "施放次数";
		_remaining.SetBounds(182, 91, 220, 25);
		_remaining.Font = Font;
		_remaining.TextAlign = ContentAlignment.MiddleLeft;
		_remaining.ForeColor = Color.FromArgb(102, 102, 102);
		_run.Text = "开始执行";
		_run.SetBounds(330, 218, 110, 34);
		_run.Cursor = Cursors.Hand;
		_run.Font = Font;
		_run.FlatStyle = FlatStyle.Flat;
		_run.FlatAppearance.BorderColor = Color.FromArgb(178, 139, 69);
		_run.BackColor = (ClientThemeManager.DGayE0bpXES ? Color.FromArgb(79, 61, 36) : Color.FromArgb(216, 179, 106));
		_run.ForeColor = (ClientThemeManager.DGayE0bpXES ? Color.FromArgb(243, 220, 174) : Color.FromArgb(48, 36, 19));
		_run.UseVisualStyleBackColor = false;
		_hint.SetBounds(20, 212, 296, 46);
		_hint.TextAlign = ContentAlignment.MiddleLeft;
		_hint.ForeColor = Color.FromArgb(102, 102, 102);
		_hint.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);
		bufferedPanel.Controls.AddRange(new Control[9]
		{
			CreateLabel("出战宠物", 14, 13, 70, 25),
			_pets,
			_refreshButton,
			CreateLabel("施放技能", 14, 52, 70, 25),
			_skills,
			_cancelBloodline,
			CreateLabel("施放次数", 14, 91, 70, 25),
			_count,
			_remaining
		});
		page.Controls.AddRange(new Control[5] { heading, instructions, bufferedPanel, _hint, _run });
	}
}
