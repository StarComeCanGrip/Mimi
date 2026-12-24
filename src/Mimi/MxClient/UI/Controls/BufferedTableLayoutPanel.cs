using System.Windows.Forms;
using Mimi.Deobfuscation;

using MxClient.UI.Rendering;

namespace MxClient.UI.Controls;

internal class BufferedTableLayoutPanel : TableLayoutPanel
{

	protected override void OnPaintBackground(PaintEventArgs P_0)
	{
		base.OnPaintBackground(P_0);
		ThemedBackgroundPainter.SOODhvkxfn(this, P_0.Graphics);
	}

	public BufferedTableLayoutPanel()
	{
	}

	static BufferedTableLayoutPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
