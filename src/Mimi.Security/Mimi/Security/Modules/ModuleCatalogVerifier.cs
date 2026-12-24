using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Crypto;

namespace Mimi.Security.Modules;

public static class ModuleCatalogVerifier
{

	public static bool TryVerify(string json, string? publicKeyB64, string expectedEdition, long nowUnix, out ModuleCatalog? catalog, out string error)
	{
		catalog = null;
		error = "";
		if (string.IsNullOrWhiteSpace(publicKeyB64))
		{
			error = "没有内置模块目录公钥";
			return false;
		}
		bool result = default(bool);
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement rootElement = jsonDocument.RootElement;
			if (!string.Equals(JtJXHEblLt(rootElement, "alg"), "ES256", StringComparison.Ordinal))
			{
				goto IL_00f5;
			}
			string text = JtJXHEblLt(rootElement, "edition") ?? "";
			long issuedAt = RqvXkhB1Oq(rootElement, "issuedAt");
			List<ModuleEntry>.Enumerator enumerator = default(List<ModuleEntry>.Enumerator);
			JsonElement.ArrayEnumerator arrayEnumerator = default(JsonElement.ArrayEnumerator);
			JsonElement.ArrayEnumerator enumerator2 = default(JsonElement.ArrayEnumerator);
			while (true)
			{
				long num2 = RqvXkhB1Oq(rootElement, "expiresAt");
				while (true)
				{
					IL_0291:
					object obj = JtJXHEblLt(rootElement, "signature");
					if (obj == null)
					{
						goto IL_0447;
					}
					goto IL_044c;
					IL_044c:
					string text2 = (string)obj;
					List<ModuleEntry> list = new List<ModuleEntry>();
					if (rootElement.TryGetProperty("modules", out var value))
					{
						goto IL_02d5;
					}
					goto IL_034b;
					IL_02d5:
					if (value.ValueKind == JsonValueKind.Array)
					{
						goto IL_02e6;
					}
					goto IL_034b;
					IL_034b:
					while (true)
					{
						IL_034b_2:
						string s = ModuleCatalogCanonical.Build(text, issuedAt, num2, list);
						while (true)
						{
							IL_012a:
							if (!Es256.Verify(publicKeyB64, Encoding.UTF8.GetBytes(s), text2))
							{
								goto IL_041b;
							}
							while (true)
							{
								IL_02c8:
								if (string.Equals(text, expectedEdition, StringComparison.OrdinalIgnoreCase))
								{
									goto IL_02b2;
								}
								goto IL_032f;
								IL_032f:
								error = "目录 edition 是 " + text + "，本机是 " + expectedEdition;
								int num3 = 13;
								goto IL_0055;
								IL_0055:
								int num4 = num3;
								while (true)
								{
									switch (num4)
									{
									case 1010:
										break;
									case 5:
										goto end_IL_0057;
									case 30:
										result = true;
										return result;
									case 0:
										goto end_IL_00d6;
									case 4:
										goto IL_00f5;
									case 21:
										goto IL_012a;
									case 18:
										goto IL_014d;
									case 20:
										goto IL_0291;
									case 16:
										goto IL_02a8;
									case 22:
										goto IL_02b2;
									case 12:
										goto IL_02ba;
									case 2:
										goto IL_02c8;
									case 15:
										goto IL_02d5;
									case 3:
										goto IL_02e6;
									case 13:
										result = false;
										return result;
									case 8:
										goto IL_031c;
									case 19:
										goto IL_032f;
									case 7:
										goto IL_034b_2;
									case 1:
										goto IL_035e;
									case 17:
										goto IL_0408;
									case 10:
										goto IL_041b;
									default:
										goto IL_0447;
									case 9:
										goto IL_0453;
									case 11:
									case 14:
										goto end_IL_0049;
									}
									continue;
									end_IL_0057:
									break;
								}
								break;
								IL_0453:
								catalog = new ModuleCatalog(1, text, issuedAt, num2, list, "ES256", JtJXHEblLt(rootElement, "keyId") ?? "", text2);
								num3 = 30;
								goto IL_0055;
								IL_02b2:
								if (num2 <= 0)
								{
									goto IL_02ba;
								}
								goto IL_031c;
								IL_031c:
								if (nowUnix > num2)
								{
									goto IL_02a8;
								}
								goto IL_02ba;
								IL_02ba:
								enumerator = list.GetEnumerator();
								goto IL_014d;
								IL_02a8:
								error = "模块目录已过期";
								result = false;
								return result;
								IL_014d:
								try
								{
									while (enumerator.MoveNext())
									{
										ModuleEntry current = enumerator.Current;
										if (!ModuleCatalogCanonical.IdPattern.IsMatch(current.Id))
										{
											error = "非法模块 id：" + current.Id;
											result = false;
											return result;
										}
										if (!ModuleCatalogCanonical.VersionPattern.IsMatch(current.Version))
										{
											error = "非法版本号：" + current.Version;
											result = false;
											return result;
										}
										if (current.Sha256.Length != 64 || !current.Sha256.All(YTkXpjLsir))
										{
											error = "非法 sha256：" + current.Sha256;
											result = false;
											return result;
										}
										if (current.Size <= 0)
										{
											error = "非法大小：" + current.Id;
											result = false;
											return result;
										}
									}
								}
								finally
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
								goto IL_0453;
							}
							break;
							IL_041b:
							error = "模块目录签名不匹配";
							result = false;
							return result;
						}
						break;
					}
					break;
					IL_0447:
					obj = "";
					goto IL_044c;
					IL_02e6:
					arrayEnumerator = value.EnumerateArray();
					goto IL_0408;
					IL_0408:
					enumerator2 = arrayEnumerator.GetEnumerator();
					goto IL_035e;
					IL_035e:
					try
					{
						while (enumerator2.MoveNext())
						{
							JsonElement current2 = enumerator2.Current;
							list.Add(new ModuleEntry(JtJXHEblLt(current2, "id") ?? "", JtJXHEblLt(current2, "version") ?? "", (JtJXHEblLt(current2, "sha256") ?? "").ToLowerInvariant(), RqvXkhB1Oq(current2, "size"), JtJXHEblLt(current2, "minClient") ?? ""));
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					goto IL_034b;
				}
				continue;
				end_IL_00d6:
				break;
			}
			goto IL_00f0;
			IL_00f5:
			error = "目录 alg 只允许 ES256";
			goto IL_00f0;
			IL_00f0:
			result = false;
			return result;
			end_IL_0049:;
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name + ": " + ex.Message;
			return false;
		}
		return result;
	}

	private static bool YTkXpjLsir(char P_0)
	{
		int num = 1;
		bool result = default(bool);
		while (true)
		{
			IL_0043:
			if (P_0 >= 'a')
			{
				goto IL_004e;
			}
			while (P_0 >= '0' && P_0 <= '9')
			{
				num = 12;
				while (true)
				{
					switch (num)
					{
					case 993:
						break;
					case 5:
						goto end_IL_0007;
					case 3:
						return result;
					case 1:
						goto IL_0043;
					case 4:
					case 12:
						goto end_IL_0043;
					default:
						goto IL_004e;
					case 2:
						goto IL_0055;
					}
					continue;
					end_IL_0007:
					break;
				}
				break;
				IL_0055:;
			}
			goto IL_0034;
			IL_0034:
			return false;
			IL_004e:
			if (P_0 <= 'f')
			{
				break;
			}
			goto IL_0034;
			end_IL_0043:
			break;
		}
		return true;
	}

	private static string? JtJXHEblLt(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static long RqvXkhB1Oq(JsonElement P_0, string P_1)
	{
		if (P_0.TryGetProperty(P_1, out var value))
		{
			JsonValueKind valueKind = value.ValueKind;
			long result;
			if (valueKind != JsonValueKind.String)
			{
				if (valueKind == JsonValueKind.Number && value.TryGetInt64(out var value2))
				{
					return value2;
				}
			}
			else if (long.TryParse(value.GetString(), out result))
			{
				return result;
			}
			return 0L;
		}
		return 0L;
	}

	static ModuleCatalogVerifier()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
