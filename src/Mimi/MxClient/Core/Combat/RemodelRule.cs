using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class RemodelRule
{

	public uint From { get; set; }

	public uint To { get; set; }

	public string Note { get; set; }

	public RemodelRule()
	{
		this.Note = "";
	}

	static RemodelRule()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
