using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data;

public sealed class CodexTalentRow
{

	public int Id { get; init; }

	public string Name { get; init; }

	public string Des { get; init; }

	public CodexTalentRow()
	{
		this.Name = "";
		this.Des = "";
	}

	static CodexTalentRow()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
