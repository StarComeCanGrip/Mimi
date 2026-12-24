using System.Drawing;
using System.Windows.Forms;
using MxClient.UI.Theming;


namespace MxClient.UI.Rendering;

internal static partial class ThemedBackgroundPainter
{

	public static void PaintBackground(Control control, Graphics graphics)
	{
		if (ClientSkinPalette.HasSkin && control.BackgroundImage == null && control.BackColor.A == byte.MaxValue && control.Width >= 24 && control.Height >= 18)
		{
			if (ClientSkinPalette.IsSurface(control.BackColor))
				ClientSkinPalette.DrawSurface(graphics, control.ClientRectangle, ClientThemeManager.HW2yH1waNlv(control.BackColor), ClientSkinPalette.Radius);
		}
	}
}
