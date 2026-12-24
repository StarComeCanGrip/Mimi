using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class ThemedCheckBox : CheckBox, IUiScalable
{
	private float Aa0SGokQSR;

	public float UiScale
	{
		set
		{
			Aa0SGokQSR = UiScaleManager.UMdyFOqwu84(value);
			Invalidate();
		}
	}

	private int R50SPDpI1T(float P_0)
	{
		return Math.Max(1, (int)Math.Round(P_0 * Aa0SGokQSR));
	}

	public ThemedCheckBox()
	{
		Aa0SGokQSR = 1f;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		AutoSize = false;
		base.Height = 22;
		BackColor = Color.Transparent;
		Cursor = Cursors.Hand;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientThemeManager.HW2yH1waNlv(base.Parent?.BackColor ?? Color.White));
		graphics.SmoothingMode = SmoothingMode.None;
		int num = R50SPDpI1T(14f);
		int x = R50SPDpI1T(1f);
		int num2 = (base.Height - num) / 2;
		using Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(Color.FromArgb(154, 154, 154)));
		if (base.Checked)
		{
			using SolidBrush brush = new SolidBrush(ClientThemeManager.HW2yH1waNlv(Color.FromArgb(10, 132, 255)));
			graphics.FillRectangle(brush, x, num2, num, num);
		}
		else
		{
			using SolidBrush brush2 = new SolidBrush(ClientThemeManager.HW2yH1waNlv(Color.White));
			graphics.FillRectangle(brush2, x, num2, num, num);
		}
		graphics.DrawRectangle(pen, x, num2, num, num);
		if (base.Checked)
		{
			using Pen pen2 = new Pen(Color.White, Math.Max(1f, 2f * Aa0SGokQSR));
			graphics.DrawLines(pen2, new PointF[3]
			{
				new PointF(R50SPDpI1T(4f), num2 + R50SPDpI1T(7f)),
				new PointF(R50SPDpI1T(7f), num2 + R50SPDpI1T(10f)),
				new PointF(R50SPDpI1T(12f), num2 + R50SPDpI1T(4f))
			});
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, Text, Font, new Rectangle(R50SPDpI1T(20f), 0, Math.Max(1, base.Width - R50SPDpI1T(20f)), base.Height), ClientThemeManager.vE9yHfQ4kRh(base.Enabled ? ForeColor : SystemColors.GrayText), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
	}

	static ThemedCheckBox()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
