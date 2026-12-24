using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;

public sealed class AdfRelayPolicy
{
	[CompilerGenerated]
	private static readonly AdfRelayPolicy XmogbQ20OHX;

	public static AdfRelayPolicy PassThrough
	{
		[CompilerGenerated]
		get
		{
			return XmogbQ20OHX;
		}
	}

	public Func<Adf.Frame, RelayDecision?>? ClientFrame { get; init; }

	public Func<Adf.Frame, RelayDecision?>? ServerFrame { get; init; }

	public RelayDecision Decide(bool fromClient, Adf.Frame frame)
	{
		RelayDecision? relayDecision = (fromClient ? ClientFrame : ServerFrame)?.Invoke(frame);
		if (!relayDecision.HasValue)
		{
			return RelayDecision.Pass;
		}
		return relayDecision.GetValueOrDefault();
	}

	public AdfRelayPolicy()
	{
	}

	static AdfRelayPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		XmogbQ20OHX = new AdfRelayPolicy();
	}
}
