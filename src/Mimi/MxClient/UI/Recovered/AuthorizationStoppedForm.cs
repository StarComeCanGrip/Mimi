using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI;

using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class AuthorizationStoppedForm : ClientSurfaceForm
{
	private readonly Timer JP8yYf6pDH7;

	public AuthorizationStoppedForm(string P_0)
	{
		JP8yYf6pDH7 = new Timer
		{
			Interval = 15000
		};
		Text = "授权已停止";
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.StartPosition = FormStartPosition.CenterScreen;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ShowInTaskbar = true;
		base.TopMost = true;
		base.ClientSize = new Size(430, 190);
		BackColor = Color.FromArgb(18, 21, 28);
		ForeColor = Color.FromArgb(230, 233, 240);
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9.5f);
		base.Controls.Add(new Label
		{
			Text = "该 QQ 已被禁用",
			AutoSize = true,
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 14f, FontStyle.Bold),
			ForeColor = Color.FromArgb(229, 83, 75),
			Location = new Point(24, 22)
		});
		base.Controls.Add(new Label
		{
			Text = (string.IsNullOrWhiteSpace(P_0) ? "客户端将退出。" : P_0),
			AutoSize = false,
			Size = new Size(382, 62),
			Location = new Point(24, 62),
			ForeColor = Color.FromArgb(200, 205, 216)
		});
		Button button = new Button
		{
			Text = "退出",
			DialogResult = DialogResult.OK,
			Size = new Size(96, 30),
			Location = new Point(310, 140),
			FlatStyle = FlatStyle.Flat,
			BackColor = Color.FromArgb(217, 180, 91),
			ForeColor = Color.FromArgb(22, 19, 10)
		};
		button.FlatAppearance.BorderSize = 0;
		base.Controls.Add(button);
		base.AcceptButton = button;
		base.CancelButton = button;
		JP8yYf6pDH7.Tick += delegate
		{
			JP8yYf6pDH7.Stop();
			Close();
		};
		base.Shown += delegate
		{
			JP8yYf6pDH7.Start();
		};
		base.FormClosed += delegate
		{
			JP8yYf6pDH7.Dispose();
		};
	}

	[CompilerGenerated]
	private void wykyYTNUM24(object? _, EventArgs P_1)
	{
		JP8yYf6pDH7.Stop();
		Close();
	}

	[CompilerGenerated]
	private void UGTyYAHHyvC(object? _, EventArgs P_1)
	{
		JP8yYf6pDH7.Start();
	}

	[CompilerGenerated]
	private void huWyY1hpqSn(object? _, FormClosedEventArgs P_1)
	{
		JP8yYf6pDH7.Dispose();
	}

	static AuthorizationStoppedForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
