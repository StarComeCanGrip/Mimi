using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Rendering;


using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class OutlinedActionButton : Button
{

	public OutlinedActionButton()
	{
		HoverAnimationPainter.Attach(this);
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
	}

	protected override void OnMouseEnter(EventArgs P_0)
	{
		base.OnMouseEnter(P_0);
		Invalidate();
	}

	protected override void OnMouseLeave(EventArgs P_0)
	{
		base.OnMouseLeave(P_0);
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientThemeManager.HW2yH1waNlv(base.Parent?.BackColor ?? Color.White));
		bool flag = base.Enabled && base.ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position));
		GeneralSettingsPanel.X7PMoiSkSv(graphics, new Rectangle(0, 0, base.Width, base.Height), GeneralSettingsPanel.NbwMVxZGAl(), flag ? Color.FromArgb(10, 132, 255) : GeneralSettingsPanel.d2lMtNa4FV, flag ? Color.FromArgb(242, 248, 255) : Color.FromArgb(253, 253, 253));
		graphics.SmoothingMode = SmoothingMode.None;
		DpiTextMetrics.erUyMgry6Mk(graphics, Text, Font, new Rectangle(0, 0, base.Width, base.Height), ClientThemeManager.vE9yHfQ4kRh(base.Enabled ? Color.FromArgb(51, 51, 51) : Color.FromArgb(160, 160, 160)), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		HoverAnimationPainter.Paint(this, graphics);
	}

	static OutlinedActionButton()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
