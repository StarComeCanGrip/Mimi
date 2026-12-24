using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveSkill
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveSkill).TypeHandle);
		}
	}

	public uint Id { get; init; }

	public string Name { get; init; }

	public int? Pp { get; init; }

	public ArchiveSkill(uint Id, string Name, int? Pp)
	{
		this.Id = Id;
		this.Name = Name;
		this.Pp = Pp;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveSkill");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Id = ");
		builder.Append(Id.ToString());
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Pp = ");
		builder.Append(Pp.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveSkill(ArchiveSkill original)
	{
		Id = original.Id;
		Name = original.Name;
		Pp = original.Pp;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Id, out string Name, out int? Pp)
	{
		Id = this.Id;
		Name = this.Name;
		Pp = this.Pp;
	}

	static ArchiveSkill()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
