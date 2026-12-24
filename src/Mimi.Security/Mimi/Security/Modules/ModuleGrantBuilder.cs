using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Crypto;

namespace Mimi.Security.Modules;

public static class ModuleGrantBuilder
{

	public static string Sign(ECDsa key, string keyId, string module, string version, string sha256, string edition, string plan, string license, string device, long notBefore, long notAfter, string? jti = null)
	{
		if (jti == null)
		{
			Guid guid = Guid.NewGuid();
			jti = guid.ToString("N");
		}
		string s = ModuleGrantCanonical.Build(module, version, sha256, edition, plan, license, device, notBefore, notAfter, jti);
		string signature = Es256.Sign(key, Encoding.UTF8.GetBytes(s));
		return JsonSerializer.Serialize(new
		{
			v = 1,
			module = module,
			version = version,
			sha256 = sha256.ToLowerInvariant(),
			edition = edition,
			plan = plan,
			license = license,
			device = device,
			notBefore = notBefore,
			notAfter = notAfter,
			jti = jti,
			alg = "ES256",
			keyId = keyId,
			signature = signature
		}, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		});
	}

	static ModuleGrantBuilder()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
