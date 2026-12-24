using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Crypto;

namespace Mimi.Security.Licensing;

public static class RevocationList
{

	public static bool TryVerify(string json, string publicKeyB64, out VerifiedRevocationList? list, out string error)
	{
		list = null;
		error = "";
		bool result;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement rootElement = jsonDocument.RootElement;
			if (string.Equals(B0Oyxaog3S(rootElement, "alg"), "ES256", StringComparison.Ordinal))
			{
				string issuer = B0Oyxaog3S(rootElement, "iss") ?? "";
				long issuedAt = itqyevrSfj(rootElement, "issuedAt");
				long nextUpdate = itqyevrSfj(rootElement, "nextUpdate");
				string signatureBase64Url = B0Oyxaog3S(rootElement, "signature") ?? "";
				List<RevocationEntry> list2 = new List<RevocationEntry>();
				if (rootElement.TryGetProperty("entries", out var value) && value.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement item in value.EnumerateArray())
					{
						list2.Add(new RevocationEntry
						{
							Sub = (B0Oyxaog3S(item, "sub") ?? ""),
							Epoch = (int)itqyevrSfj(item, "epoch"),
							Reason = (B0Oyxaog3S(item, "reason") ?? ""),
							At = itqyevrSfj(item, "at")
						});
					}
				}
				string s = RevocationCanonical.Build(issuer, issuedAt, nextUpdate, list2);
				if (Es256.Verify(publicKeyB64, Encoding.UTF8.GetBytes(s), signatureBase64Url))
				{
					list = new VerifiedRevocationList(issuer, issuedAt, nextUpdate, list2);
					result = true;
				}
				else
				{
					error = "吊销列表签名不匹配";
					result = false;
				}
			}
			else
			{
				error = "alg 只允许 ES256";
				result = false;
			}
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name + ": " + ex.Message;
			result = false;
		}
		return result;
	}

	private static string? B0Oyxaog3S(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static long itqyevrSfj(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value))
		{
			return 0L;
		}
		JsonValueKind valueKind = value.ValueKind;
		long result;
		if (valueKind != JsonValueKind.String)
		{
			if (valueKind != JsonValueKind.Number || !value.TryGetInt64(out var value2))
			{
				goto IL_001e;
			}
			result = value2;
		}
		else
		{
			if (!long.TryParse(value.GetString(), out var result2))
			{
				goto IL_001e;
			}
			result = result2;
		}
		goto IL_003e;
		IL_001e:
		result = 0L;
		goto IL_003e;
		IL_003e:
		return result;
	}

	static RevocationList()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
