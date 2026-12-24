using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class ReplaceSpirit
{

	public uint Id { get; set; }

	public byte Type { get; set; }

	public byte CanCombat { get; set; }

	public byte OldIndex { get; set; }

	public byte NewIndex { get; set; }

	public ushort BuffNum { get; set; }

	public List<BuffInfo> BuffVars { get; }

	public int Trailing { get; set; }

	public ReplaceSpirit()
	{
		this.BuffVars = new List<BuffInfo>();
	}

	static ReplaceSpirit()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
