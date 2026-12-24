using System;
using System.Runtime.CompilerServices;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Crypto;

public static class SecretProtector
{
	[CompilerGenerated]
	private static readonly ISecretProtector mGeexkHIEi;

	public static ISecretProtector Default
	{
		[CompilerGenerated]
		get
		{
			return mGeexkHIEi;
		}
	}

	static SecretProtector()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		ISecretProtector secretProtector2;
		if (!OperatingSystem.IsWindows())
		{
			ISecretProtector secretProtector = new UnavailableSecretProtector();
			secretProtector2 = secretProtector;
		}
		else
		{
			ISecretProtector secretProtector = new DpapiSecretProtector();
			secretProtector2 = secretProtector;
		}
		mGeexkHIEi = secretProtector2;
	}
}
