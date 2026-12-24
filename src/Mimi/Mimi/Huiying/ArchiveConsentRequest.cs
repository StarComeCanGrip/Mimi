using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveConsentRequest
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveConsentRequest).TypeHandle);
		}
	}

	public uint Account { get; init; }

	public bool Enabled { get; init; }

	public ArchiveConsentRequest(uint Account, bool Enabled)
	{
		this.Account = Account;
		this.Enabled = Enabled;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveConsentRequest");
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
		builder.Append("Account = ");
		builder.Append(Account.ToString());
		builder.Append(", Enabled = ");
		builder.Append(Enabled.ToString());
		return true;
	}

	[CompilerGenerated]
	private ArchiveConsentRequest(ArchiveConsentRequest original)
	{
		Account = original.Account;
		Enabled = original.Enabled;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Account, out bool Enabled)
	{
		Account = this.Account;
		Enabled = this.Enabled;
	}

	static ArchiveConsentRequest()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
