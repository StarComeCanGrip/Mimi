using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class SectionHeaderPanel : Panel
{

	public string Title { get; set; }

	[CompilerGenerated]
	private string AUBybfSxIfX;

	[SpecialName]
	[CompilerGenerated]
	public string yJFybsTycix()
	{
		return AUBybfSxIfX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void gG0ybTloPek(string P_0)
	{
		AUBybfSxIfX = P_0;
	}

	public SectionHeaderPanel()
	{
		this.Title = "";
		AUBybfSxIfX = "";
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientThemeManager.HW2yH1waNlv(ClientThemeManager.XH1y0BxwOkV));
		if (ClientSkinPalette.HasSkin)
		{
			ClientSkinPalette.DrawSurface(graphics, base.ClientRectangle, ClientSkinPalette.Panel, ClientSkinPalette.Radius);
		}
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using (SolidBrush brush = new SolidBrush(CardColorPalette.qGoybjVc78X()))
		{
			graphics.FillRectangle(brush, 18, 20, 3, 34);
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, Title, ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 13f, FontStyle.Bold), new Rectangle(30, 16, base.Width - 60, 30), CardColorPalette.WmrybVUOOT4(), TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter);
		DpiTextMetrics.erUyMgry6Mk(graphics, yJFybsTycix(), ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f), new Rectangle(31, 46, base.Width - 60, 20), CardColorPalette.FJBybIxeD3I(), TextFormatFlags.NoPrefix);
		using Pen pen = new Pen(CardColorPalette.he1ybvfMGQD());
		graphics.DrawLine(pen, 16, base.Height - 8, base.Width - 16, base.Height - 8);
	}

	static SectionHeaderPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
