using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core;

public sealed class LiveOptions
{

	public string Host { get; set; }

	public int Port { get; set; }

	public string? Code { get; set; }

	public string? Uin { get; set; }

	public string? AngelKey { get; set; }

	public string? Skey { get; set; }

	public string? Pskey { get; set; }

	public string? Token { get; set; }

	public ushort Room { get; set; }

	public ushort Scene { get; set; }

	public uint Rival { get; set; }

	public bool Fight { get; set; }

	public string Routine { get; set; }

	public uint EscapeAfterRound { get; set; }

	public int Seconds { get; set; }

	public int IntervalMs { get; set; }

	public string OutDir { get; set; }

	public bool NoAutoPlay { get; set; }

	public bool Bare { get; set; }

	public string? TokenFile { get; set; }

	public string? Tap { get; set; }

	public LiveOptions()
	{
		this.Host = "";
		this.Port = 443;
		this.Room = 1;
		this.Scene = 355;
		this.Rival = 800501u;
		this.Routine = "";
		this.Seconds = 90;
		this.OutDir = "live_out";
	}

	static LiveOptions()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
