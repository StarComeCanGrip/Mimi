using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Replay;

public sealed record SharedDataAcceptance
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Replay.SharedDataAcceptance).TypeHandle);
		}
	}

	public int Version { get; init; }

	public DateTimeOffset AcceptedAt { get; init; }

	public bool ShareQueryData { get; init; }

	public bool UploadReplays { get; init; }

	public bool TestDefault { get; init; }

	public bool ProductDefault { get; init; }

	public SharedDataAcceptance(int Version, DateTimeOffset AcceptedAt, bool ShareQueryData = false, bool UploadReplays = false, bool TestDefault = false, bool ProductDefault = false)
	{
		this.Version = Version;
		this.AcceptedAt = AcceptedAt;
		this.ShareQueryData = ShareQueryData;
		this.UploadReplays = UploadReplays;
		this.TestDefault = TestDefault;
		this.ProductDefault = ProductDefault;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SharedDataAcceptance");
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
		builder.Append("Version = ");
		builder.Append(Version.ToString());
		builder.Append(", AcceptedAt = ");
		builder.Append(AcceptedAt.ToString());
		builder.Append(", ShareQueryData = ");
		builder.Append(ShareQueryData.ToString());
		builder.Append(", UploadReplays = ");
		builder.Append(UploadReplays.ToString());
		builder.Append(", TestDefault = ");
		builder.Append(TestDefault.ToString());
		builder.Append(", ProductDefault = ");
		builder.Append(ProductDefault.ToString());
		return true;
	}

	[CompilerGenerated]
	private SharedDataAcceptance(SharedDataAcceptance original)
	{
		Version = original.Version;
		AcceptedAt = original.AcceptedAt;
		ShareQueryData = original.ShareQueryData;
		UploadReplays = original.UploadReplays;
		TestDefault = original.TestDefault;
		ProductDefault = original.ProductDefault;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Version, out DateTimeOffset AcceptedAt, out bool ShareQueryData, out bool UploadReplays, out bool TestDefault, out bool ProductDefault)
	{
		Version = this.Version;
		AcceptedAt = this.AcceptedAt;
		ShareQueryData = this.ShareQueryData;
		UploadReplays = this.UploadReplays;
		TestDefault = this.TestDefault;
		ProductDefault = this.ProductDefault;
	}

	static SharedDataAcceptance()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
