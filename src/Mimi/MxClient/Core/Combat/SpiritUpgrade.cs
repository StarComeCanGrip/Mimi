using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class SpiritUpgrade
{

	public byte Type { get; set; }

	public uint Version { get; set; }

	public SpiritInfo Spirit { get; set; }

	public SpiritPropertysVar PropsVar { get; set; }

	public int Trailing { get; set; }

	public SpiritUpgrade()
	{
		this.Spirit = new SpiritInfo();
		this.PropsVar = new SpiritPropertysVar();
	}

	static SpiritUpgrade()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
