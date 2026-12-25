
namespace MxClient.Core.Motorcade;

public sealed class SettleResult
{
	public bool Decided;

	public int DeltaLevel;

	public int DeltaStar;

	public string Verdict;

	public SettleResult()
	{
		Verdict = "未确认";
	}
}
