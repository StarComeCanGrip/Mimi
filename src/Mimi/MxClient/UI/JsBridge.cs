#define TRACE
using System.Diagnostics;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

using MxClient.Startup;

namespace MxClient.UI;

[ComVisible(true)]
public sealed class JsBridge
{
	private readonly GameForm iA9QxGByFd;

	public JsBridge(GameForm form)
	{
		iA9QxGByFd = form;
	}

	public void MxLog(string message)
	{
		Trace.WriteLine("[js] " + message);
	}

	public void MxReady()
	{
		iA9QxGByFd.ExecScript("window.__mx_speed=window.__mx_speed||1;");
	}

	public double MxSpeed()
	{
		return (double)ApplicationStartup.GetConfig().SpeedFactor;
	}

	static JsBridge()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
