using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.UI;

using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class TargetHealthInputForm : ClientSurfaceForm
{
	private readonly TextBox gm5yYJ9TJGy;

	private readonly Label cFayYd1pGrM;

	private readonly int VGryYYA1d6y;

	[CompilerGenerated]
	private int yWWyY4Pd2HC;

	[SpecialName]
	[CompilerGenerated]
	public int F7jyY8W1no8()
	{
		return yWWyY4Pd2HC;
	}

	[SpecialName]
	[CompilerGenerated]
	private void ML1yYOay40O(int P_0)
	{
		yWWyY4Pd2HC = P_0;
	}

	public TargetHealthInputForm(string P_0, string P_1, int P_2, int P_3, string P_4)
	{
		yWWyY4Pd2HC = -1;
		VGryYYA1d6y = P_3;
		Text = P_0;
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(392, 188);
		Font = ClientThemeManager.xkcyEbAWtZs;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = Color.FromArgb(42, 42, 42);
		base.Controls.Add(new Label
		{
			Bounds = new Rectangle(18, 14, 356, 22),
			Text = P_1
		});
		base.Controls.Add(new Label
		{
			Bounds = new Rectangle(18, 42, 356, 20),
			Text = P_4,
			ForeColor = Color.FromArgb(120, 120, 120)
		});
		gm5yYJ9TJGy = new TextBox
		{
			Bounds = new Rectangle(18, 72, 160, 25),
			Font = ClientThemeManager.xkcyEbAWtZs,
			Text = P_2.ToString()
		};
		base.Controls.Add(gm5yYJ9TJGy);
		base.Controls.Add(new Label
		{
			Bounds = new Rectangle(186, 75, 190, 20),
			Text = "填数字或百分比，例如 120 / 30%",
			ForeColor = Color.FromArgb(147, 147, 147)
		});
		cFayYd1pGrM = new Label
		{
			Bounds = new Rectangle(18, 104, 356, 20),
			ForeColor = Color.FromArgb(169, 61, 50),
			Text = ""
		};
		base.Controls.Add(cFayYd1pGrM);
		Button button = new Button
		{
			Text = "开始",
			Bounds = new Rectangle(190, 140, 90, 30),
			Font = ClientThemeManager.xkcyEbAWtZs,
			DialogResult = DialogResult.OK
		};
		Button button2 = new Button
		{
			Text = "取消",
			Bounds = new Rectangle(286, 140, 90, 30),
			Font = ClientThemeManager.xkcyEbAWtZs,
			DialogResult = DialogResult.Cancel
		};
		button.Click += delegate
		{
			int num2 = TargetSpec.Parse(gm5yYJ9TJGy.Text, VGryYYA1d6y);
			if (num2 < 0)
			{
				cFayYd1pGrM.Text = ((VGryYYA1d6y > 0) ? "只认数字或百分比，例如 120 或 30%" : "这只宠读不到上限，只能填具体数值");
				base.DialogResult = DialogResult.None;
			}
			else
			{
				ML1yYOay40O(num2);
			}
		};
		base.Controls.Add(button);
		base.Controls.Add(button2);
		base.AcceptButton = button;
		base.CancelButton = button2;
	}

	[CompilerGenerated]
	private void oixyYL7VcwE(object? _, EventArgs P_1)
	{
		int num = TargetSpec.Parse(gm5yYJ9TJGy.Text, VGryYYA1d6y);
		if (num < 0)
		{
			cFayYd1pGrM.Text = ((VGryYYA1d6y > 0) ? "只认数字或百分比，例如 120 或 30%" : "这只宠读不到上限，只能填具体数值");
			base.DialogResult = DialogResult.None;
		}
		else
		{
			ML1yYOay40O(num);
		}
	}

	static TargetHealthInputForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
