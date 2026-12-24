using System;
using System.Linq;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Crypto;

namespace Mimi.Security.Licensing;

public static class TokenVerifier
{

	public static TokenVerdict Verify(string? token, string publicKeyB64, TokenVerifyOptions? options = null, long? nowUnix = null)
	{
		if ((object)options == null)
		{
			options = new TokenVerifyOptions();
		}
		if (string.IsNullOrWhiteSpace(token))
		{
			return new TokenVerdict(TokenStatus.BadFormat, null, "token 为空");
		}
		if (string.IsNullOrWhiteSpace(publicKeyB64))
		{
			return new TokenVerdict(TokenStatus.BadFormat, null, "没有内置公钥");
		}
		string[] array = token.Split('.');
		object a;
		if (array.Length == 3)
		{
			JsonElement jsonElement;
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(Base64Url.Decode(array[0]));
				jsonElement = jsonDocument.RootElement.Clone();
			}
			catch (Exception ex)
			{
				return new TokenVerdict(TokenStatus.BadFormat, null, "header 解析失败: " + ex.Message);
			}
			JsonElement value;
			string text = ((jsonElement.TryGetProperty("alg", out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null);
			if (!string.Equals(text, "ES256", StringComparison.Ordinal))
			{
				return new TokenVerdict(TokenStatus.AlgNotAllowed, null, "alg 只允许 ES256，实际 " + (text ?? "<none>"));
			}
			if (string.IsNullOrEmpty(options.ExpectedKeyId))
			{
				goto IL_009a;
			}
			if (jsonElement.TryGetProperty("kid", out var value2))
			{
				if (value2.ValueKind == JsonValueKind.String)
				{
					a = value2.GetString();
					goto IL_0451;
				}
			}
			a = null;
			goto IL_0451;
		}
		return new TokenVerdict(TokenStatus.BadFormat, null, "token 段数不是 3");
		IL_0451:
		if (!string.Equals((string?)a, options.ExpectedKeyId, StringComparison.Ordinal))
		{
			return new TokenVerdict(TokenStatus.KidMismatch, null, "kid 不是当前签发密钥");
		}
		goto IL_009a;
		IL_009a:
		byte[] bytes = Encoding.ASCII.GetBytes(array[0] + "." + array[1]);
		if (Es256.Verify(publicKeyB64, bytes, array[2]))
		{
			TokenClaims tokenClaims;
			try
			{
				using JsonDocument jsonDocument2 = JsonDocument.Parse(Base64Url.Decode(array[1]));
				JsonElement rootElement = jsonDocument2.RootElement;
				long num2 = DA7y4NiRAr(rootElement, "exp", 0L);
				long num3 = DA7y4NiRAr(rootElement, "iat", num2);
				long notBefore = DA7y4NiRAr(rootElement, "nbf", num3);
				tokenClaims = new TokenClaims(iB4ytpXe3q(rootElement, "sub"), iB4ytpXe3q(rootElement, "dev"), iB4ytpXe3q(rootElement, "plan"), iB4ytpXe3q(rootElement, "iss"), num3, notBefore, num2, DA7y4NiRAr(rootElement, "lexp", num2), (int)DA7y4NiRAr(rootElement, "epoch", 0L), (int)DA7y4NiRAr(rootElement, "grace", 0L), iB4ytpXe3q(rootElement, "jti"), SUiyRyo6ss(rootElement, "feat"), iB4ytpXe3q(rootElement, "edition"), iB4ytpXe3q(rootElement, "ver"));
			}
			catch (Exception ex2)
			{
				return new TokenVerdict(TokenStatus.MalformedClaims, null, "claims 解析失败: " + ex2.Message);
			}
			if (!string.IsNullOrEmpty(options.ExpectedIssuer))
			{
				if (!string.Equals(tokenClaims.Issuer, options.ExpectedIssuer, StringComparison.Ordinal))
				{
					return new TokenVerdict(TokenStatus.IssuerMismatch, tokenClaims, "iss 不匹配: " + tokenClaims.Issuer);
				}
			}
			if (!string.IsNullOrEmpty(options.ExpectedDevice) && !string.Equals(tokenClaims.Device, options.ExpectedDevice, StringComparison.Ordinal))
			{
				return new TokenVerdict(TokenStatus.MalformedClaims, tokenClaims, "dev 与本机不一致");
			}
			long nowUnix2 = nowUnix ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			if (tokenClaims.IsNotYetValidAt(nowUnix2))
			{
				return new TokenVerdict(TokenStatus.NotYetValid, tokenClaims, "token 还没生效");
			}
			if (tokenClaims.IsExpiredAt(nowUnix2))
			{
				return new TokenVerdict(TokenStatus.Expired, tokenClaims, "token 已过期");
			}
			return new TokenVerdict(TokenStatus.Ok, tokenClaims, "");
		}
		return new TokenVerdict(TokenStatus.BadSignature, null, "签名不匹配");
	}

	private static string iB4ytpXe3q(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return "";
		}
		return value.GetString() ?? "";
	}

	private static string[] SUiyRyo6ss(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.Array)
		{
			return Array.Empty<string>();
		}
		return (from item in value.EnumerateArray()
			where item.ValueKind == JsonValueKind.String
			select item.GetString() ?? "" into text
			where text.Length > 0
			select text).ToArray();
	}

	private static long DA7y4NiRAr(JsonElement P_0, string P_1, long P_2 = 0L)
	{
		if (!P_0.TryGetProperty(P_1, out var value))
		{
			return P_2;
		}
		switch (value.ValueKind)
		{
		case JsonValueKind.Number:
		{
			if (value.TryGetInt64(out var value2))
			{
				return value2;
			}
			break;
		}
		case JsonValueKind.String:
		{
			if (long.TryParse(value.GetString(), out var result))
			{
				return result;
			}
			break;
		}
		}
		return P_2;
	}

	static TokenVerifier()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
