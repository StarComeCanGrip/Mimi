using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Crypto;
using Mimi.Security.Diagnostics;
using Mimi.Security.Integrity;

namespace Mimi.Security.Modules;

public sealed class ModuleTrustStore
{
	private readonly ISecretProtector Unu0UOiOmB;

	private readonly string RMq0VdBtVw;

	private readonly byte[] O5U0fLVcOf;

	private readonly SecurityLog? jLB0NbR2JE;

	private readonly object i1V0WbA0lO;

	private Dictionary<string, string>? Hv70MD4v0G;

	public ModuleTrustStore(ISecretProtector protector, string path, string deviceTag, SecurityLog? log = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		i1V0WbA0lO = new object();
		Unu0UOiOmB = protector;
		RMq0VdBtVw = path;
		O5U0fLVcOf = DpapiSecretProtector.Entropy(deviceTag, "module-trust");
		jLB0NbR2JE = log;
	}

	public string? Floor(string moduleId)
	{
		return MbT07YRXHr().GetValueOrDefault(moduleId);
	}

	public bool IsAcceptable(string moduleId, string version)
	{
		int num = 2;
		Version version2 = default(Version);
		while (true)
		{
			string text = Floor(moduleId);
			while (true)
			{
				if (text == null)
				{
					num = 9;
					while (true)
					{
						switch (num)
						{
						case 990:
							break;
						case 1:
							goto end_IL_0007;
						case 9:
							return true;
						case 0:
							goto IL_003d;
						default:
							goto end_IL_0028;
						}
						continue;
						end_IL_0007:
						break;
					}
					continue;
				}
				if (ReleaseGuard.TryParse(text, out version2))
				{
					goto IL_003d;
				}
				goto IL_005b;
				IL_003d:
				if (!ReleaseGuard.TryParse(version, out Version version3))
				{
					goto IL_005b;
				}
				return version3 >= version2;
				IL_005b:
				return false;
				end_IL_0028:
				break;
			}
		}
	}

	public void Record(string moduleId, string version)
	{
		lock (i1V0WbA0lO)
		{
			Dictionary<string, string> dictionary = MbT07YRXHr();
			if (!dictionary.TryGetValue(moduleId, out var value) || !ReleaseGuard.TryParse(value, out Version version2) || !ReleaseGuard.TryParse(version, out Version version3) || !(version3 < version2))
			{
				dictionary[moduleId] = version;
				O5c0vFxZtD(dictionary);
			}
		}
	}

	private Dictionary<string, string> MbT07YRXHr()
	{
		Dictionary<string, string> result;
		lock (i1V0WbA0lO)
		{
			if (Hv70MD4v0G == null)
			{
				if (!Unu0UOiOmB.IsAvailable)
				{
					result = (Hv70MD4v0G = new Dictionary<string, string>(StringComparer.Ordinal));
				}
				else
				{
					try
					{
						byte[] plaintext;
						string error;
						if (!File.Exists(RMq0VdBtVw))
						{
							result = (Hv70MD4v0G = new Dictionary<string, string>(StringComparer.Ordinal));
						}
						else if (Unu0UOiOmB.TryUnprotect(File.ReadAllBytes(RMq0VdBtVw), O5U0fLVcOf, out plaintext, out error))
						{
							Dictionary<string, string> dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(Encoding.UTF8.GetString(plaintext));
							result = (Hv70MD4v0G = ((dictionary == null) ? new Dictionary<string, string>(StringComparer.Ordinal) : new Dictionary<string, string>(dictionary, StringComparer.OrdinalIgnoreCase)));
						}
						else
						{
							jLB0NbR2JE?.Warn("module", "TRUST_STORE_UNREADABLE", error);
							result = (Hv70MD4v0G = new Dictionary<string, string>(StringComparer.Ordinal));
						}
					}
					catch (Exception ex)
					{
						SecurityLog? securityLog = jLB0NbR2JE;
						if (securityLog == null)
						{
						}
						else
						{
							securityLog.Warn("module", "TRUST_STORE_CORRUPT", ex.Message);
						}
						result = (Hv70MD4v0G = new Dictionary<string, string>(StringComparer.Ordinal));
					}
				}
			}
			else
			{
				result = Hv70MD4v0G;
			}
		}
		return result;
	}

	private void O5c0vFxZtD(Dictionary<string, string> P_0)
	{
		if (!Unu0UOiOmB.IsAvailable)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(RMq0VdBtVw));
			string s = JsonSerializer.Serialize(P_0);
			if (!Unu0UOiOmB.TryProtect(Encoding.UTF8.GetBytes(s), O5U0fLVcOf, out byte[] blob, out string error))
			{
				jLB0NbR2JE?.Warn("module", "TRUST_STORE_WRITE_FAILED", error);
				return;
			}
			string text = RMq0VdBtVw + ".tmp";
			File.WriteAllBytes(text, blob);
			File.Move(text, RMq0VdBtVw, overwrite: true);
			Hv70MD4v0G = P_0;
		}
		catch (Exception ex)
		{
			jLB0NbR2JE?.Warn("module", "TRUST_STORE_WRITE_FAILED", ex.Message);
		}
	}

	static ModuleTrustStore()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
