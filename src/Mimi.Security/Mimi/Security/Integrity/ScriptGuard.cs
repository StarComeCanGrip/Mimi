using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Crypto;
using Mimi.Security.Diagnostics;

namespace Mimi.Security.Integrity;

public sealed class ScriptGuard
{
	private readonly byte[] Nwj820H3qQ;

	private readonly ScriptIndex PE88uQ6NnP;

	private readonly string x328PQOAEM;

	private readonly SecurityLog? avm8rLYpAo;

	private readonly Dictionary<string, ScriptEntry> d8C8cIQma5;

	public ScriptGuard(byte[] key, ScriptIndex index, string root, SecurityLog? log = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		if (key.Length < 16)
		{
			throw new ArgumentException("HMAC 密钥至少 16 字节", "key");
		}
		Nwj820H3qQ = key;
		PE88uQ6NnP = index;
		x328PQOAEM = Path.GetFullPath(root);
		avm8rLYpAo = log;
		d8C8cIQma5 = index.Entries.ToDictionary<ScriptEntry, string>((ScriptEntry e) => hbf8sUUMnU(e.Path), StringComparer.OrdinalIgnoreCase);
	}

	public static byte[] KeyFromBase64(string? value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return Convert.FromBase64String(value);
		}
		return Array.Empty<byte>();
	}

	public static string ComputeHmac(byte[] key, string path, long size, string sha256Hex)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(hbf8sUUMnU(path) + "|" + size + "|" + sha256Hex.ToLowerInvariant());
		return Convert.ToHexString(HMACSHA256.HashData(key, bytes)).ToLowerInvariant();
	}

	public static ScriptIndex BuildIndex(string root, IEnumerable<string> relativePaths, byte[] key, string createdAt)
	{
		List<ScriptEntry> list = new List<ScriptEntry>();
		foreach (string relativePath in relativePaths)
		{
			string text = Path.Combine(root, hbf8sUUMnU(relativePath).Replace('/', Path.DirectorySeparatorChar));
			if (File.Exists(text))
			{
				long length = new FileInfo(text).Length;
				string sha256Hex = IntegrityCanonical.Sha256File(text);
				list.Add(new ScriptEntry(hbf8sUUMnU(relativePath), ComputeHmac(key, relativePath, length, sha256Hex), length));
			}
		}
		return new ScriptIndex(1, createdAt, list.OrderBy<ScriptEntry, string>((ScriptEntry e) => e.Path, StringComparer.Ordinal).ToList());
	}

	public string ToJson()
	{
		return SerializeIndex(PE88uQ6NnP);
	}

	public static string SerializeIndex(ScriptIndex index)
	{
		return JsonSerializer.Serialize(index, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = true
		});
	}

	public static ScriptIndex? ParseIndex(string json)
	{
		try
		{
			return JsonSerializer.Deserialize<ScriptIndex>(json, new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
				PropertyNameCaseInsensitive = true
			});
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public ScriptVerdict Verify(string relativePath)
	{
		int num = 7;
		while (true)
		{
			string text = hbf8sUUMnU(relativePath);
			while (true)
			{
				if (d8C8cIQma5.TryGetValue(text, out ScriptEntry value))
				{
					string text2 = Path.Combine(x328PQOAEM, text.Replace('/', Path.DirectorySeparatorChar));
					while (true)
					{
						IL_011b:
						if (!File.Exists(text2))
						{
							return new ScriptVerdict(ScriptStatus.Missing, text, "脚本不存在");
						}
						long length = new FileInfo(text2).Length;
						while (true)
						{
							IL_0125:
							if (length == value.Size)
							{
								string sha256Hex = IntegrityCanonical.Sha256File(text2);
								if (Es256.FixedTimeEqualsHex(ComputeHmac(Nwj820H3qQ, text, length, sha256Hex), value.Hmac))
								{
									return new ScriptVerdict(ScriptStatus.Ok, text, "");
								}
								avm8rLYpAo?.Warn("script", "SCRIPT_HMAC_MISMATCH", text);
								goto IL_00b5;
							}
							while (true)
							{
								IL_0133:
								SecurityLog? securityLog = avm8rLYpAo;
								if (securityLog == null)
								{
									num = 15;
									while (true)
									{
										switch (num)
										{
										case 996:
											break;
										case 5:
										case 15:
											goto end_IL_000c;
										case 6:
											goto end_IL_0133;
										case 0:
										case 2:
											goto IL_00b5;
										default:
											goto end_IL_00a3;
										case 3:
											goto IL_00f3;
										case 4:
											goto IL_011b;
										case 8:
											goto IL_0125;
										case 1:
											goto IL_0133;
										}
										continue;
										end_IL_000c:
										break;
									}
								}
								else
								{
									securityLog.Warn("script", "SCRIPT_SIZE_CHANGED", text);
								}
								return new ScriptVerdict(ScriptStatus.Tampered, text, "大小不一致 " + length + " != " + value.Size);
								end_IL_0133:
								break;
							}
							break;
							IL_00b5:
							return new ScriptVerdict(ScriptStatus.Tampered, text, "HMAC 不匹配");
						}
						break;
					}
					continue;
				}
				goto IL_00f3;
				IL_00f3:
				return new ScriptVerdict(ScriptStatus.NotIndexed, text, "清单里没有这个脚本（可能是注入的）");
				end_IL_00a3:
				break;
			}
		}
	}

	public bool TryRead(string relativePath, out string content, out ScriptVerdict verdict, ProtectionLevel level)
	{
		verdict = Verify(relativePath);
		content = "";
		if (verdict.Status == ScriptStatus.Ok)
		{
			content = File.ReadAllText(Path.Combine(x328PQOAEM, hbf8sUUMnU(relativePath).Replace('/', Path.DirectorySeparatorChar)));
			return true;
		}
		avm8rLYpAo?.Warn("script", "SCRIPT_REJECTED", relativePath + ": " + verdict.Detail);
		bool flag = level == ProtectionLevel.Report;
		if (flag)
		{
			ScriptStatus status = verdict.Status;
			bool flag2;
			if ((uint)(status - 1) <= 1u)
			{
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			flag = flag2;
		}
		return flag;
	}

	public IReadOnlyList<ScriptVerdict> VerifyAll()
	{
		return PE88uQ6NnP.Entries.Select((ScriptEntry P_0) => Verify(P_0.Path)).ToList();
	}

	private static string hbf8sUUMnU(string P_0)
	{
		return P_0.Replace('\\', '/').TrimStart('/');
	}

	[CompilerGenerated]
	private ScriptVerdict kFV8AxuJoG(ScriptEntry P_0)
	{
		return Verify(P_0.Path);
	}

	static ScriptGuard()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
