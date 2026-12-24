using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public abstract class CombatEventArgs : EventArgs
{

	public uint CmdId { get; init; }

	public abstract string NativeName { get; }

	public abstract JsonObject ToNativeJson();

	protected CombatEventArgs()
	{
	}

	static CombatEventArgs()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
