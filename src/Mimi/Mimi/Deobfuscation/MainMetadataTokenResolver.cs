using System;

namespace Mimi.Deobfuscation;

internal class MainMetadataTokenResolver
{
	internal static ModuleHandle RQJKJiqkO9H = typeof(MainMetadataTokenResolver).Assembly.GetModules()[0].ModuleHandle;

	internal static RuntimeTypeHandle Ue5GAXZW2Kx(int token)
	{
		return RQJKJiqkO9H.GetRuntimeTypeHandleFromMetadataToken(token);
	}

	internal static RuntimeFieldHandle cESGARxQCva(int token)
	{
		return RQJKJiqkO9H.GetRuntimeFieldHandleFromMetadataToken(token);
	}
}
