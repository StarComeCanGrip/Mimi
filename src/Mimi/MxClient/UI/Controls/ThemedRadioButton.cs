using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class ThemedRadioButton : RadioButton, IUiScalable
{
	public string FiGSSAGpFi;

	private float JjDSx1eLb5;

	public float UiScale
	{
		set
		{
			JjDSx1eLb5 = UiScaleManager.UMdyFOqwu84(value);
			Invalidate();
		}
	}

	private int B2eSMmRs2C(float P_0)
	{
		return Math.Max(1, (int)Math.Round(P_0 * JjDSx1eLb5));
	}

	public ThemedRadioButton()
	{
		FiGSSAGpFi = "";
		JjDSx1eLb5 = 1f;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		AutoSize = false;
		base.AutoCheck = false;
		base.Height = 22;
		BackColor = Color.Transparent;
		Cursor = Cursors.Hand;
	}

	protected override void OnClick(EventArgs P_0)
	{
		if (!base.Checked)
		{
			if (base.Parent != null)
			{
				foreach (Control control in base.Parent.Controls)
				{
					if (control is ThemedRadioButton themedRadioButton && themedRadioButton != this && themedRadioButton.FiGSSAGpFi == FiGSSAGpFi)
					{
						themedRadioButton.Checked = false;
					}
				}
			}
			base.Checked = true;
		}
		base.OnClick(P_0);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientThemeManager.HW2yH1waNlv(base.Parent?.BackColor ?? Color.White));
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		int num = B2eSMmRs2C(14f);
		int x = B2eSMmRs2C(1f);
		int num2 = (base.Height - num) / 2;
		using Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(Color.FromArgb(154, 154, 154)));
		using SolidBrush brush = new SolidBrush(ClientThemeManager.HW2yH1waNlv(Color.White));
		graphics.FillEllipse(brush, x, num2, num, num);
		graphics.DrawEllipse(pen, x, num2, num, num);
		if (base.Checked)
		{
			using SolidBrush brush2 = new SolidBrush(ClientThemeManager.HW2yH1waNlv(Color.FromArgb(10, 132, 255)));
			graphics.FillEllipse(brush2, x, num2, num, num);
			using SolidBrush brush3 = new SolidBrush(Color.White);
			graphics.FillEllipse(brush3, B2eSMmRs2C(5f), num2 + B2eSMmRs2C(4f), B2eSMmRs2C(6f), B2eSMmRs2C(6f));
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, Text, Font, new Rectangle(B2eSMmRs2C(20f), 0, Math.Max(1, base.Width - B2eSMmRs2C(20f)), base.Height), ClientThemeManager.vE9yHfQ4kRh(base.Enabled ? ForeColor : SystemColors.GrayText), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
	}

	static ThemedRadioButton()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
