using System.Runtime.CompilerServices;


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
}
