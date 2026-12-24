using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data;

public sealed class CodexSkillRow
{

	public uint Id { get; init; }

	public string Name { get; init; }

	public string Description { get; init; }

	public string Description2 { get; init; }

	public CodexSkillRow()
	{
		this.Name = "";
		this.Description = "";
		this.Description2 = "";
	}

	static CodexSkillRow()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
