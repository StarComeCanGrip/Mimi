using System;

namespace Mimi.Security.Deobfuscation;

internal class SecurityMetadataTokenResolver
{
	internal static ModuleHandle T0H10WB0uX = typeof(SecurityMetadataTokenResolver).Assembly.GetModules()[0].ModuleHandle;

	internal static RuntimeTypeHandle d1jWwnqwZg(int token)
	{
		return T0H10WB0uX.GetRuntimeTypeHandleFromMetadataToken(token);
	}

	internal static RuntimeFieldHandle QZVW1JG6fL(int token)
	{
		return T0H10WB0uX.GetRuntimeFieldHandleFromMetadataToken(token);
	}
}
