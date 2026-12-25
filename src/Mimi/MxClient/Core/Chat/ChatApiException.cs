using System;
using System.Runtime.CompilerServices;


namespace MxClient.Core.Chat;

internal sealed class ChatApiException : Exception
{
	[CompilerGenerated]
	private readonly string MVxyNkhwXUR;

	public ChatApiException(string P_0, string P_1) : base(P_1)
	{
		
		MVxyNkhwXUR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string FLLyN2MwwMa()
	{
		return MVxyNkhwXUR;
	}
}
