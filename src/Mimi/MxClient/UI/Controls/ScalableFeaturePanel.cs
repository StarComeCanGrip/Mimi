using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal abstract class ScalableFeaturePanel : UserControl
{
	[CompilerGenerated]
	private sealed class CallbackScope17_0
	{
		public Action<bool> bqp08qcAm1e;

		public ThemedCheckBox lom08vTcg2N;

		static CallbackScope17_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public ThemedRadioButton cqa08jSvwgf;

		public Action TQG08Z7PWRJ;

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope19_0
	{
		public Action YQH08m9BmTV;

		static CallbackScope19_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public Action<decimal> FNb08w9UR63;

		public ThemedNumericInput deY08CsXKnf;

		static CallbackScope21_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	protected float kjuyHwuYGCL;

	protected readonly Action<string>? WBCyHCkk3E1;

	protected readonly Font EbmyHh4DZWA;

	protected readonly Font BAUyHXZCZnn;

	protected readonly Font q3SyHR9l8vm;

	protected readonly ToolTip oX4yHQyw1ki;

	private readonly List<(Rectangle, string)> zodyHNQVHrv;

	private readonly List<(Rectangle, string, Color, Font)> PJnyH26sQf0;

	protected ScalableFeaturePanel(Action<string>? status)
	{
		kjuyHwuYGCL = 1f;
		EbmyHh4DZWA = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		BAUyHXZCZnn = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f, FontStyle.Bold);
		q3SyHR9l8vm = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);
		oX4yHQyw1ki = ThemedToolTips.pIXDsYlKFw(new ToolTip
		{
			InitialDelay = 200,
			AutoPopDelay = 15000
		});
		zodyHNQVHrv = new List<(Rectangle, string)>();
		PJnyH26sQf0 = new List<(Rectangle, string, Color, Font)>();
		WBCyHCkk3E1 = status;
		base.AutoScaleMode = AutoScaleMode.None;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = Color.FromArgb(51, 51, 51);
		Font = EbmyHh4DZWA;
		Rectangle hCbyHesKAi = ClientControlLayoutDefaults.hCbyHesKAi1;
		hCbyHesKAi.X = 0;
		hCbyHesKAi.Y = 0;
		base.Bounds = hCbyHesKAi;
	}

	public void eqqyHWCtRNs(float P_0)
	{
		kjuyHwuYGCL = UiScaleManager.UMdyFOqwu84(P_0);
		UiScaleManager.mX9yFJiLYjF(this, kjuyHwuYGCL);
		Invalidate();
	}

	protected Rectangle gmvyHqreSFH(int P_0, int P_1, string P_2)
	{
		Rectangle rectangle = new Rectangle(P_0, 0, P_1, 127);
		zodyHNQVHrv.Add((rectangle, P_2));
		return rectangle;
	}

	protected void BnCyHvJeOAn(string P_0, int P_1, int P_2, int P_3, Color? P_4 = null, Font? font = null)
	{
		PJnyH26sQf0.Add((new Rectangle(P_1, P_2, P_3, 22), P_0, P_4 ?? Color.FromArgb(51, 51, 51), font ?? EbmyHh4DZWA));
	}

	protected ThemedCheckBox NkMyHBaHgte(string P_0, int P_1, int P_2, int P_3, bool P_4, Action<bool>? set, string? tip = null)
	{
		CallbackScope17_0 CS_0024_003C_003E8__locals10 = new CallbackScope17_0();
		CS_0024_003C_003E8__locals10.bqp08qcAm1e = set;
		CS_0024_003C_003E8__locals10.lom08vTcg2N = new ThemedCheckBox
		{
			Text = P_0,
			Left = P_1,
			Top = P_2,
			Width = P_3,
			Height = 22,
			Checked = P_4,
			Font = EbmyHh4DZWA
		};
		if (CS_0024_003C_003E8__locals10.bqp08qcAm1e == null)
		{
			CS_0024_003C_003E8__locals10.lom08vTcg2N.Enabled = false;
			if (tip == null)
			{
				tip = "还没复刻：需要先抓明曦这个功能的包（见 docs/TO_DSH_20261101_抓包清单.md），拿到证据再做";
			}
		}
		else
		{
			CS_0024_003C_003E8__locals10.lom08vTcg2N.CheckedChanged += delegate
			{
				CS_0024_003C_003E8__locals10.bqp08qcAm1e(CS_0024_003C_003E8__locals10.lom08vTcg2N.Checked);
			};
		}
		if (tip != null)
		{
			oX4yHQyw1ki.SetToolTip(CS_0024_003C_003E8__locals10.lom08vTcg2N, tip);
		}
		base.Controls.Add(CS_0024_003C_003E8__locals10.lom08vTcg2N);
		return CS_0024_003C_003E8__locals10.lom08vTcg2N;
	}

	protected ThemedRadioButton JPTyHjyWmat(string P_0, string P_1, int P_2, int P_3, int P_4, bool P_5, Action? set, string? tip = null)
	{
		CallbackScope18_0 CS_0024_003C_003E8__locals10 = new CallbackScope18_0();
		CS_0024_003C_003E8__locals10.TQG08Z7PWRJ = set;
		CS_0024_003C_003E8__locals10.cqa08jSvwgf = new ThemedRadioButton
		{
			Text = P_0,
			FiGSSAGpFi = P_1,
			Left = P_2,
			Top = P_3,
			Width = P_4,
			Height = 22,
			Checked = P_5,
			Font = EbmyHh4DZWA
		};
		if (CS_0024_003C_003E8__locals10.TQG08Z7PWRJ != null)
		{
			CS_0024_003C_003E8__locals10.cqa08jSvwgf.CheckedChanged += delegate
			{
				if (CS_0024_003C_003E8__locals10.cqa08jSvwgf.Checked)
				{
					CS_0024_003C_003E8__locals10.TQG08Z7PWRJ();
				}
			};
		}
		else
		{
			CS_0024_003C_003E8__locals10.cqa08jSvwgf.Enabled = false;
			if (tip == null)
			{
				tip = "还没复刻：需要先抓明曦这个功能的包（见 docs/TO_DSH_20261101_抓包清单.md），拿到证据再做";
			}
		}
		if (tip != null)
		{
			oX4yHQyw1ki.SetToolTip(CS_0024_003C_003E8__locals10.cqa08jSvwgf, tip);
		}
		base.Controls.Add(CS_0024_003C_003E8__locals10.cqa08jSvwgf);
		return CS_0024_003C_003E8__locals10.cqa08jSvwgf;
	}

	protected OutlinedActionButton qx8yHZetLKV(string P_0, int P_1, int P_2, int P_3, Action? click, string? tip = null)
	{
		CallbackScope19_0 CS_0024_003C_003E8__locals5 = new CallbackScope19_0();
		CS_0024_003C_003E8__locals5.YQH08m9BmTV = click;
		OutlinedActionButton outlinedActionButton = new OutlinedActionButton
		{
			Text = P_0,
			Left = P_1,
			Top = P_2,
			Width = P_3,
			Height = 22,
			Font = EbmyHh4DZWA,
			Enabled = (CS_0024_003C_003E8__locals5.YQH08m9BmTV != null),
			Cursor = ((CS_0024_003C_003E8__locals5.YQH08m9BmTV == null) ? Cursors.Default : Cursors.Hand)
		};
		if (CS_0024_003C_003E8__locals5.YQH08m9BmTV != null)
		{
			outlinedActionButton.Click += delegate
			{
				CS_0024_003C_003E8__locals5.YQH08m9BmTV();
			};
		}
		else if (tip == null)
		{
			tip = "还没复刻：需要先抓明曦这个功能的包（见 docs/TO_DSH_20261101_抓包清单.md），拿到证据再做";
		}
		if (tip != null)
		{
			oX4yHQyw1ki.SetToolTip(outlinedActionButton, tip);
		}
		base.Controls.Add(outlinedActionButton);
		return outlinedActionButton;
	}

	protected OutlinedActionButton uc1yHUavaqV(int P_0, int P_1, int P_2)
	{
		return qx8yHZetLKV("敬请期待", P_0, P_1, P_2, null, "敬请期待");
	}

	protected ThemedNumericInput HK3yHmowJhh(int P_0, int P_1, int P_2, decimal P_3, decimal P_4, decimal P_5, string P_6, Action<decimal>? set)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals11 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals11.FNb08w9UR63 = set;
		ThemedNumericInput themedNumericInput = new ThemedNumericInput();
		themedNumericInput.Left = P_0;
		themedNumericInput.Top = P_1;
		themedNumericInput.Width = P_2;
		themedNumericInput.Height = 22;
		themedNumericInput.Font = EbmyHh4DZWA;
		themedNumericInput.VCkSOcY7aV(P_3);
		themedNumericInput.ROJSdpQQ44(P_4);
		themedNumericInput.zKBSe7hT3S(1m);
		themedNumericInput.ygCS3OA3jK(P_6);
		CS_0024_003C_003E8__locals11.deY08CsXKnf = themedNumericInput;
		CS_0024_003C_003E8__locals11.deY08CsXKnf.onWSZcta77(Math.Clamp(P_5, P_3, P_4));
		if (CS_0024_003C_003E8__locals11.FNb08w9UR63 == null)
		{
			CS_0024_003C_003E8__locals11.deY08CsXKnf.Enabled = false;
			oX4yHQyw1ki.SetToolTip(CS_0024_003C_003E8__locals11.deY08CsXKnf, "还没复刻：需要先抓明曦这个功能的包（见 docs/TO_DSH_20261101_抓包清单.md），拿到证据再做");
		}
		else
		{
			CS_0024_003C_003E8__locals11.deY08CsXKnf.rcRSwSAfut += delegate
			{
				CS_0024_003C_003E8__locals11.FNb08w9UR63(CS_0024_003C_003E8__locals11.deY08CsXKnf.QHySjGwhs1());
			};
		}
		base.Controls.Add(CS_0024_003C_003E8__locals11.deY08CsXKnf);
		return CS_0024_003C_003E8__locals11.deY08CsXKnf;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		GraphicsState gstate = graphics.Save();
		if (Math.Abs(kjuyHwuYGCL - 1f) >= 0.001f)
		{
			graphics.ScaleTransform(kjuyHwuYGCL, kjuyHwuYGCL);
		}
		try
		{
			graphics.Clear(ClientThemeManager.HW2yH1waNlv(BackColor));
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawBackground(graphics, new Rectangle(0, 0, (int)Math.Ceiling((float)base.ClientSize.Width / kjuyHwuYGCL), (int)Math.Ceiling((float)base.ClientSize.Height / kjuyHwuYGCL)));
			}
			graphics.SmoothingMode = SmoothingMode.None;
			foreach (var (p_, p_2) in zodyHNQVHrv)
			{
				if (ClientSkinPalette.HasSkin)
				{
					ClientSkinPalette.DrawSurface(graphics, p_, ClientSkinPalette.Panel, ClientThemeManager.jxQy0F2LrfL());
				}
				GeneralSettingsPanel.X7PMoiSkSv(graphics, p_, GeneralSettingsPanel.m0GMaLgDhT(), GeneralSettingsPanel.d2lMtNa4FV);
				iX1yHtT1JFt(graphics, p_2, BAUyHXZCZnn, new Rectangle(p_.X + 4, p_.Y + 2, p_.Width - 8, 18), Color.FromArgb(51, 51, 51));
			}
			foreach (var (p_3, p_4, p_5, p_6) in PJnyH26sQf0)
			{
				iX1yHtT1JFt(graphics, p_4, p_6, p_3, p_5);
			}
			E0QKdzXMtCm(graphics);
		}
		finally
		{
			graphics.Restore(gstate);
		}
	}

	protected virtual void E0QKdzXMtCm(Graphics P_0)
	{
	}

	protected void iX1yHtT1JFt(Graphics P_0, string P_1, Font P_2, Rectangle P_3, Color P_4, TextFormatFlags P_5 = TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter)
	{
		TextFormatFlags p_ = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | P_5;
		if (!(Math.Abs(kjuyHwuYGCL - 1f) < 0.001f))
		{
			GraphicsState gstate = P_0.Save();
			P_0.ResetTransform();
			using Font p_2 = new Font(P_2.FontFamily, P_2.Size * kjuyHwuYGCL, P_2.Style, P_2.Unit);
			Rectangle p_3 = new Rectangle((int)Math.Round((float)P_3.X * kjuyHwuYGCL), (int)Math.Round((float)P_3.Y * kjuyHwuYGCL), (int)Math.Round((float)P_3.Width * kjuyHwuYGCL), (int)Math.Round((float)P_3.Height * kjuyHwuYGCL));
			DpiTextMetrics.erUyMgry6Mk(P_0, P_1, p_2, p_3, ClientThemeManager.vE9yHfQ4kRh(P_4), p_);
			P_0.Restore(gstate);
			return;
		}
		DpiTextMetrics.erUyMgry6Mk(P_0, P_1, P_2, P_3, ClientThemeManager.vE9yHfQ4kRh(P_4), p_);
	}

	static ScalableFeaturePanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
