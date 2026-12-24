using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Mimi.Deobfuscation;

using MxClient.UI.Recovered;
using MxClient.UI.Theming;


namespace MxClient.UI.Controls;

internal sealed class SeparatorPanel : Panel
{

	public SeparatorPanel()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientThemeManager.HW2yH1waNlv(base.Parent?.BackColor ?? ClientThemeManager.XH1y0BxwOkV));
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		GeneralSettingsPanel.X7PMoiSkSv(graphics, new Rectangle(0, 0, base.Width - 1, base.Height - 1), 8, CardColorPalette.he1ybvfMGQD(), CardColorPalette.Card);
	}

	static SeparatorPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
