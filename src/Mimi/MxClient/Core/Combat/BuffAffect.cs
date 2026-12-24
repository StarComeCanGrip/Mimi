using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class BuffAffect
{

	public uint Id { get; set; }

	public byte Type { get; set; }

	public byte Index { get; set; }

	public byte BuffId { get; set; }

	public HpVar HpVar { get; set; }

	public SpiritProps ProVars { get; set; }

	public byte IsRemove { get; set; }

	public bool IsOtherPro { get; set; }

	public BuffAffect? Other { get; set; }

	public BuffAffect()
	{
		this.HpVar = new HpVar(0, 0, 0);
		this.ProVars = new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0);
	}

	static BuffAffect()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
