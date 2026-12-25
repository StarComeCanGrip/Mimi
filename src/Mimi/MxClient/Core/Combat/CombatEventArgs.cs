using System;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;


namespace MxClient.Core.Combat;

public abstract class CombatEventArgs : EventArgs
{

	public uint CmdId { get; init; }

	public abstract string NativeName { get; }

	public abstract JsonObject ToNativeJson();

	protected CombatEventArgs()
	{
	}
}
