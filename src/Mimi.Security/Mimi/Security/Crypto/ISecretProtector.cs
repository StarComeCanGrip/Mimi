using System;

namespace Mimi.Security.Crypto;

public interface ISecretProtector
{
	string Scheme { get; }

	bool IsAvailable { get; }

	bool TryProtect(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> entropy, out byte[] blob, out string error);

	bool TryUnprotect(ReadOnlySpan<byte> blob, ReadOnlySpan<byte> entropy, out byte[] plaintext, out string error);
}
