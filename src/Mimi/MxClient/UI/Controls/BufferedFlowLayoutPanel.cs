using System.Windows.Forms;

using MxClient.UI.Rendering;

namespace MxClient.UI.Controls;

internal class BufferedFlowLayoutPanel : FlowLayoutPanel
{

	protected override void OnPaintBackground(PaintEventArgs P_0)
	{
		base.OnPaintBackground(P_0);
		ThemedBackgroundPainter.SOODhvkxfn(this, P_0.Graphics);
	}

	public BufferedFlowLayoutPanel()
	{
	}
}
