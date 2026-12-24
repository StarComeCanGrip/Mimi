using System;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Crypto;

public sealed class UnavailableSecretProtector : ISecretProtector
{

	public string Scheme => "unavailable";

	public bool IsAvailable => false;

	public bool TryProtect(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> entropy, out byte[] blob, out string error)
	{
		blob = Array.Empty<byte>();
		error = "当前平台没有可用的本地加密（拒绝明文落盘）；请改用受支持的平台或显式关闭授权缓存";
		return false;
	}

	public bool TryUnprotect(ReadOnlySpan<byte> blob, ReadOnlySpan<byte> entropy, out byte[] plaintext, out string error)
	{
		plaintext = Array.Empty<byte>();
		error = "当前平台没有可用的本地解密";
		return false;
	}

	public UnavailableSecretProtector()
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
	}

	static UnavailableSecretProtector()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
