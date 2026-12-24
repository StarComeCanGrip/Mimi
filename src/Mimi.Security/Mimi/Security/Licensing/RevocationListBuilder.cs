using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Crypto;

namespace Mimi.Security.Licensing;

public static class RevocationListBuilder
{

	public static string Sign(ECDsa key, string issuer, long issuedAt, long nextUpdate, IEnumerable<RevocationEntry> entries, string keyId = "")
	{
		List<RevocationEntry> list = entries.OrderBy<RevocationEntry, string>((RevocationEntry e) => e.Sub, StringComparer.Ordinal).ToList();
		string s = RevocationCanonical.Build(issuer, issuedAt, nextUpdate, list);
		string signature = Es256.Sign(key, Encoding.UTF8.GetBytes(s));
		return JsonSerializer.Serialize(new
		{
			v = 1,
			iss = issuer,
			issuedAt = issuedAt,
			nextUpdate = nextUpdate,
			entries = list.Select((RevocationEntry e) => new
			{
				sub = e.Sub,
				epoch = e.Epoch,
				reason = e.Reason,
				at = e.At
			}).ToList(),
			alg = "ES256",
			keyId = keyId,
			signature = signature
		}, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		});
	}

	static RevocationListBuilder()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
