using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;

public sealed class FlashSessionRenewalTracker
{
	private string? GlWHWRjTZUE;

	private uint KUMHWQs5PJt;

	private FlashSessionRenewal? vQHHWNtI3OU;

	private long VtuHW2TY1Wi;

	public void Reset()
	{
		GlWHWRjTZUE = null;
		KUMHWQs5PJt = 0u;
		vQHHWNtI3OU = null;
		VtuHW2TY1Wi = long.MinValue;
	}

	public void ManualSucceeded(long now)
	{
		VtuHW2TY1Wi = now;
		vQHHWNtI3OU = null;
	}

	public bool Observe(FlashSessionRenewal state, long readStartedAt, out bool newlyAccepted)
	{
		newlyAccepted = false;
		if (!(GlWHWRjTZUE != state.Epoch))
		{
		}
		else
		{
			GlWHWRjTZUE = state.Epoch;
			KUMHWQs5PJt = 0u;
			vQHHWNtI3OU = null;
		}
		if (state.Revision < KUMHWQs5PJt)
		{
			return false;
		}
		if (state.Revision > KUMHWQs5PJt)
		{
			KUMHWQs5PJt = state.Revision;
			if (readStartedAt - state.AgeMs <= VtuHW2TY1Wi)
			{
				vQHHWNtI3OU = null;
				return false;
			}
			vQHHWNtI3OU = state;
			newlyAccepted = true;
			return true;
		}
		FlashSessionRenewal? flashSessionRenewal = vQHHWNtI3OU;
		if (flashSessionRenewal.HasValue)
		{
			FlashSessionRenewal valueOrDefault = flashSessionRenewal.GetValueOrDefault();
			if (valueOrDefault.Account == state.Account)
			{
				return valueOrDefault.Key == state.Key;
			}
		}
		return false;
	}

	public FlashSessionRenewalTracker()
	{
		VtuHW2TY1Wi = long.MinValue;
	}

	static FlashSessionRenewalTracker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
