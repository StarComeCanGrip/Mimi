using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Crypto;
using Mimi.Security.Licensing;

namespace Mimi.Security.Integrity;

public static class IntegrityCanonical
{

	public static string Build(string product, string version, string createdAt, IEnumerable<IntegrityFile> files)
	{
		int num = 4;
		StringBuilder stringBuilder = default(StringBuilder);
		while (true)
		{
			switch (num)
			{
			case 994:
				continue;
			case 6:
				stringBuilder.Append("\"createdAt\":").Append(RevocationCanonical.Quote(createdAt)).Append(',');
				goto case 0;
			case 5:
				break;
			case 4:
				stringBuilder = new StringBuilder(512);
				goto default;
			case 13:
				stringBuilder.Append("\"product\":").Append(RevocationCanonical.Quote(product)).Append(',');
				stringBuilder.Append("\"version\":").Append(RevocationCanonical.Quote(version)).Append(',');
				goto case 6;
			default:
				stringBuilder.Append('{');
				stringBuilder.Append("\"v\":1,");
				num = 13;
				goto case 13;
			case 2:
			{
				bool flag = true;
				using (IEnumerator<IntegrityFile> enumerator = files.OrderBy<IntegrityFile, string>((IntegrityFile f) => f.Path, StringComparer.Ordinal).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IntegrityFile current = enumerator.Current;
						if (!flag)
						{
							stringBuilder.Append(',');
						}
						flag = false;
						stringBuilder.Append('{');
						stringBuilder.Append("\"path\":").Append(RevocationCanonical.Quote(current.Path)).Append(',');
						stringBuilder.Append("\"sha256\":").Append(RevocationCanonical.Quote(current.Sha256.ToLowerInvariant())).Append(',');
						stringBuilder.Append("\"size\":").Append(current.Size.ToString(CultureInfo.InvariantCulture)).Append(',');
						stringBuilder.Append("\"critical\":").Append(current.Critical ? "true" : "false");
						stringBuilder.Append('}');
					}
				}
				goto case 1;
			}
			case 0:
				stringBuilder.Append("\"files\":[");
				goto case 2;
			case 1:
				stringBuilder.Append("]}");
				break;
			}
			break;
		}
		return stringBuilder.ToString();
	}

	public static string Sha256File(string path)
	{
		using FileStream source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536);
		return Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant();
	}

	public static IntegrityManifest BuildManifest(string root, string product, string version, IEnumerable<string> relativePaths, string createdAt)
	{
		List<IntegrityFile> list = new List<IntegrityFile>();
		foreach (string relativePath in relativePaths)
		{
			string text = relativePath.Replace('\\', '/');
			string text2 = Path.Combine(root, text.Replace('/', Path.DirectorySeparatorChar));
			if (File.Exists(text2))
			{
				list.Add(new IntegrityFile(text, Sha256File(text2), new FileInfo(text2).Length, IsCritical(text)));
			}
		}
		return new IntegrityManifest(1, product, version, createdAt, "ES256", "", list, "");
	}

	public static bool IsCritical(string relativePath)
	{
		string text = relativePath.ToLowerInvariant();
		if (!text.EndsWith(".dll", StringComparison.Ordinal))
		{
			if (!text.EndsWith(".exe", StringComparison.Ordinal))
			{
				if (!text.StartsWith("data/wpe/", StringComparison.Ordinal))
				{
					if (text.EndsWith(".config", StringComparison.Ordinal))
					{
						return true;
					}
					return false;
				}
				return true;
			}
		}
		return true;
	}

	public static IntegrityManifest Sign(IntegrityManifest manifest, ECDsa key, string keyId)
	{
		string s = Build(manifest.Product, manifest.Version, manifest.CreatedAt, manifest.Files);
		string signature = Es256.Sign(key, Encoding.UTF8.GetBytes(s));
		IntegrityManifest integrityManifest = new IntegrityManifest(manifest.V, manifest.Product, manifest.Version, manifest.CreatedAt, manifest.Alg, keyId, manifest.Files, signature);
		return integrityManifest;
	}

	public static string ToJson(IntegrityManifest manifest)
	{
		return JsonSerializer.Serialize(new
		{
			v = manifest.V,
			product = manifest.Product,
			version = manifest.Version,
			createdAt = manifest.CreatedAt,
			alg = manifest.Alg,
			keyId = manifest.KeyId,
			files = (from f in manifest.Files.OrderBy<IntegrityFile, string>((IntegrityFile f) => f.Path, StringComparer.Ordinal)
				select new
				{
					path = f.Path,
					sha256 = f.Sha256,
					size = f.Size,
					critical = f.Critical
				}).ToList(),
			signature = manifest.Signature
		}, new JsonSerializerOptions
		{
			WriteIndented = true
		});
	}

	public static IntegrityManifest? Parse(string json)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement rootElement = jsonDocument.RootElement;
			List<IntegrityFile> list = new List<IntegrityFile>();
			if (rootElement.TryGetProperty("files", out var value) && value.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item in value.EnumerateArray())
				{
					list.Add(new IntegrityFile(mwy8Grrb15(item, "path") ?? "", mwy8Grrb15(item, "sha256") ?? "", S0j8ycIHar(item, "size", 0L), item.TryGetProperty("critical", out var value2) && value2.ValueKind == JsonValueKind.True));
				}
			}
			return new IntegrityManifest((int)S0j8ycIHar(rootElement, "v", 1L), mwy8Grrb15(rootElement, "product") ?? "", mwy8Grrb15(rootElement, "version") ?? "", mwy8Grrb15(rootElement, "createdAt") ?? "", mwy8Grrb15(rootElement, "alg") ?? "", mwy8Grrb15(rootElement, "keyId") ?? "", list, mwy8Grrb15(rootElement, "signature") ?? "");
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static string? mwy8Grrb15(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static long S0j8ycIHar(JsonElement P_0, string P_1, long P_2 = 0L)
	{
		if (!P_0.TryGetProperty(P_1, out var value))
		{
			return P_2;
		}
		if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var value2))
		{
			return P_2;
		}
		return value2;
	}

	static IntegrityCanonical()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
