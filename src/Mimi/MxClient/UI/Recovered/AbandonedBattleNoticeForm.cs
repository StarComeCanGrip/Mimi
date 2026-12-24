using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI;


namespace MxClient.UI.Recovered;

internal sealed class AbandonedBattleNoticeForm : ClientSurfaceForm
{
	private readonly Label ckrLeC7XCG;

	private readonly Button maJLiucVXe;

	private readonly Timer wiMLFNw6ah;

	private int jcJL782aSe;

	public AbandonedBattleNoticeForm(uint P_0, int P_1 = 60)
	{
		ckrLeC7XCG = new Label();
		maJLiucVXe = new Button();
		wiMLFNw6ah = new Timer
		{
			Interval = 1000
		};
		jcJL782aSe = Math.Max(1, P_1);
		Text = "本局已放弃 · 奶龙微端";
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(420, 190);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ShowInTaskbar = false;
		base.TopMost = true;
		base.AutoScaleMode = AutoScaleMode.None;
		Font = new Font("Microsoft YaHei UI", 9f);
		Label label = new Label
		{
			Text = "对面是屏蔽名单里的玩家",
			Left = 20,
			Top = 18,
			Width = 380,
			Height = 26,
			Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold)
		};
		Label label2 = new Label
		{
			Text = $"QQ {P_0}",
			Left = 20,
			Top = 48,
			Width = 380,
			Height = 22,
			ForeColor = Color.FromArgb(200, 60, 60)
		};
		Label label3 = new Label
		{
			Text = "本局已放弃：请不要出招，也不要关闭游戏。\n服务端大约 1 分钟后会把这一局作废——\n这样你不扣次数、不扣分。",
			Left = 20,
			Top = 72,
			Width = 380,
			Height = 60
		};
		ckrLeC7XCG.Left = 20;
		ckrLeC7XCG.Top = 134;
		ckrLeC7XCG.Width = 240;
		ckrLeC7XCG.Height = 24;
		ckrLeC7XCG.ForeColor = Color.FromArgb(0, 120, 200);
		maJLiucVXe.Text = "确定";
		maJLiucVXe.Left = 300;
		maJLiucVXe.Top = 130;
		maJLiucVXe.Width = 96;
		maJLiucVXe.Height = 30;
		maJLiucVXe.Enabled = false;
		maJLiucVXe.Click += delegate
		{
			Close();
		};
		base.Controls.AddRange(new Control[5] { label, label2, label3, ckrLeC7XCG, maJLiucVXe });
		wiMLFNw6ah.Tick += delegate
		{
			jcJL782aSe--;
			if (jcJL782aSe > 0)
			{
				wkVLdcTWUY();
			}
			else
			{
				wiMLFNw6ah.Stop();
				ckrLeC7XCG.Text = "可以了，点「确定」关闭。";
				maJLiucVXe.Enabled = true;
				maJLiucVXe.Focus();
			}
		};
		wkVLdcTWUY();
		wiMLFNw6ah.Start();
	}

	private void wkVLdcTWUY()
	{
		ckrLeC7XCG.Text = $"请耐心等待，还剩 {jcJL782aSe} 秒…";
	}

	protected override void OnFormClosed(FormClosedEventArgs P_0)
	{
		wiMLFNw6ah.Dispose();
		base.OnFormClosed(P_0);
	}

	[CompilerGenerated]
	private void J9SLY3EGZi(object? _, EventArgs P_1)
	{
		Close();
	}

	[CompilerGenerated]
	private void yhtL41u134(object? _, EventArgs P_1)
	{
		jcJL782aSe--;
		if (jcJL782aSe > 0)
		{
			wkVLdcTWUY();
			return;
		}
		wiMLFNw6ah.Stop();
		ckrLeC7XCG.Text = "可以了，点「确定」关闭。";
		maJLiucVXe.Enabled = true;
		maJLiucVXe.Focus();
	}

	static AbandonedBattleNoticeForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
