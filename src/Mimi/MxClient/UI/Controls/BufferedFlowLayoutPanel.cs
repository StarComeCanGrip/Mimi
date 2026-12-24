using System.Windows.Forms;
using Mimi.Deobfuscation;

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

	static BufferedFlowLayoutPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
