using System;
using System.Net;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;

public sealed class AdfRelayOptions
{

	public IPAddress ListenAddress { get; init; }

	public int Port { get; init; }

	public AdfRelayPolicy Policy { get; init; }

	internal Func<uint, uint, int>? GetMatchRetryGeneration { get; init; }

	internal Action<string>? MatchRetryNotice { get; init; }

	public TimeSpan PreambleTimeout { get; init; }

	public TimeSpan FirstByteTimeout { get; init; }

	public TimeSpan ConnectTimeout { get; init; }

	public TimeSpan DrainTimeout { get; init; }

	public int MaxBuffered { get; init; }

	public Func<IPEndPoint, bool>? AllowTarget { get; init; }

	public Func<IPEndPoint, IPEndPoint?>? ResolveTarget { get; init; }

	public TimeSpan ResolveTimeout { get; init; }

	public Func<Adf.Frame, int>? HoldInboundMs { get; init; }

	public Action<string>? HoldLog { get; init; }

	public AdfRelayOptions()
	{
		this.ListenAddress = IPAddress.Loopback;
		this.Policy = AdfRelayPolicy.PassThrough;
		this.PreambleTimeout = TimeSpan.FromSeconds(5.0);
		this.FirstByteTimeout = TimeSpan.FromSeconds(15.0);
		this.ConnectTimeout = TimeSpan.FromSeconds(10.0);
		this.DrainTimeout = TimeSpan.FromSeconds(10.0);
		this.MaxBuffered = 1048576;
		this.ResolveTimeout = TimeSpan.FromMilliseconds(500.0);
	}

	static AdfRelayOptions()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
