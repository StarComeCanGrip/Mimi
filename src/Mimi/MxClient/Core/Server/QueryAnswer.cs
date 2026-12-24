using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

internal sealed record QueryAnswer
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.QueryAnswer).TypeHandle);
		}
	}

	public string Text { get; init; }

	public ushort[]? Team { get; init; }

	public bool? Found { get; init; }

	public QueryAnswer(string Text, ushort[]? Team, bool? Found = null)
	{
		this.Text = Text;
		this.Team = Team;
		this.Found = Found;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Text = ");
		builder.Append((object?)Text);
		builder.Append(", Team = ");
		builder.Append(Team);
		builder.Append(", Found = ");
		builder.Append(Found.ToString());
		return true;
	}

	[CompilerGenerated]
	private QueryAnswer(QueryAnswer original)
	{
		Text = original.Text;
		Team = original.Team;
		Found = original.Found;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Text, out ushort[]? Team, out bool? Found)
	{
		Text = this.Text;
		Team = this.Team;
		Found = this.Found;
	}

	static QueryAnswer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
