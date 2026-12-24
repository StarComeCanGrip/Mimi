using System;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;


namespace MxClient.UI;

[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
public sealed class FlashEventSink : StandardOleMarshalObject, IFlashEvents
{
	private readonly Action<string> Vaw49XJIrg;

	internal FlashEventSink(Action<string> receive)
	{
		Vaw49XJIrg = receive;
	}

	public void OnReadyStateChange(int newState)
	{
	}

	public void OnProgress(int percentDone)
	{
	}

	public void FSCommand(string command, string args)
	{
	}

	public void FlashCall(string request)
	{
		Vaw49XJIrg(request);
	}

	static FlashEventSink()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
