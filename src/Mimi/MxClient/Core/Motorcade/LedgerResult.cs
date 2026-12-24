using Mimi.Deobfuscation;


namespace MxClient.Core.Motorcade;

public sealed class LedgerResult
{
	public bool Ok;

	public string Message;

	public long Money;

	public string Raw;

	public LedgerResult()
	{
		Message = "";
		Raw = "";
	}

	static LedgerResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
