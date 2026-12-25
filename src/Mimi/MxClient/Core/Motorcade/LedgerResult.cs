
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
}
