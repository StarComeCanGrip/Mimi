using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Hardening;

public sealed class WebViewPolicy
{
	private readonly HashSet<string> T8uxs4TSFa;

	private readonly HashSet<string> jITxAPJWRF;

	private readonly bool vwmx2oEAjZ;

	public WebViewPolicy(IEnumerable<string> allowedHosts, bool allowSubdomains = false, IEnumerable<string>? allowedSchemes = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		T8uxs4TSFa = new HashSet<string>(allowedHosts.Select((string h) => h.Trim().ToLowerInvariant()), StringComparer.Ordinal);
		jITxAPJWRF = new HashSet<string>((allowedSchemes ?? new string[1] { "https" }).Select((string s) => s.ToLowerInvariant()), StringComparer.Ordinal);
		vwmx2oEAjZ = allowSubdomains;
	}

	public NavigationVerdict Check(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return new NavigationVerdict(Allow: false, "空 URL");
		}
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result))
		{
			return new NavigationVerdict(Allow: false, "URL 不可解析");
		}
		return Check(result);
	}

	public NavigationVerdict Check(Uri? uri)
	{
		if ((object)uri == null)
		{
			return new NavigationVerdict(Allow: false, "空 URI");
		}
		string text = uri.Scheme.ToLowerInvariant();
		if (!jITxAPJWRF.Contains(text))
		{
			return new NavigationVerdict(Allow: false, "禁用的协议: " + text);
		}
		string text2 = uri.Host.ToLowerInvariant();
		if (text2.Length == 0)
		{
			return new NavigationVerdict(Allow: false, "没有主机名");
		}
		NavigationVerdict result;
		foreach (string item in T8uxs4TSFa)
		{
			if (text2 == item)
			{
				result = new NavigationVerdict(Allow: true, "");
			}
			else
			{
				if (!vwmx2oEAjZ || !text2.EndsWith("." + item, StringComparison.Ordinal))
				{
					continue;
				}
				result = new NavigationVerdict(Allow: true, "");
			}
			goto IL_0018;
		}
		return new NavigationVerdict(Allow: false, "非白名单域名: " + text2);
		IL_0018:
		return result;
	}

	public static string BuildBridgeMac(byte[] key, string code, string nonce, long tsUnix)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(code + "|" + nonce + "|" + tsUnix);
		return Convert.ToBase64String(HMACSHA256.HashData(key, bytes)).TrimEnd('=').Replace('+', '-')
			.Replace('/', '_');
	}

	public static bool VerifyBridgeCode(byte[] key, string? code, string? nonce, long tsUnix, string? mac, DateTimeOffset now, TimeSpan window, out string error)
	{
		int num = 9;
		long num2 = default(long);
		byte[] bytes = default(byte[]);
		byte[] bytes2 = default(byte[]);
		string s = default(string);
		while (true)
		{
			error = "";
			while (true)
			{
				IL_012e:
				if (!string.IsNullOrWhiteSpace(code))
				{
					if (code.Length > 128)
					{
						error = "code 过长";
						return false;
					}
					if (!code.All(delegate(char ch)
					{
						bool flag = char.IsLetterOrDigit(ch);
						if (!flag)
						{
							while (true)
							{
								IL_004e:
								bool flag2;
								if (ch != '-' && ch != '.')
								{
									while (ch == '_')
									{
										int num3 = 3;
										while (true)
										{
											switch (num3)
											{
											case 992:
												break;
											case 2:
											case 12:
												goto end_IL_0003;
											default:
												goto end_IL_0042;
											case 4:
												goto IL_0042;
											case 1:
												goto IL_004e;
											case 3:
												goto IL_005d;
											}
											continue;
											end_IL_0003:
											break;
										}
										goto end_IL_004e;
										end_IL_0042:
										break;
										IL_0042:;
									}
									flag2 = false;
									goto IL_004a;
								}
								goto IL_005d;
								IL_004a:
								flag = flag2;
								break;
								IL_005d:
								flag2 = true;
								goto IL_004a;
								end_IL_004e:
								break;
							}
						}
						else
						{
						}
						return flag;
					}))
					{
						error = "code 含非法字符";
						num = 19;
						while (true)
						{
							switch (num)
							{
							case 1000:
								break;
							case 0:
								goto end_IL_000b;
							case 11:
								goto IL_0084;
							case 6:
								goto IL_0091;
							case 9:
								goto end_IL_012e;
							case 3:
								goto IL_00c1;
							case 4:
								goto IL_00d6;
							case 19:
								return false;
							case 7:
							case 10:
								goto IL_00f4;
							case 1:
								goto IL_0119;
							default:
								goto IL_011d;
							case 8:
								goto IL_012e;
							case 12:
								goto IL_0138;
							case 5:
								goto IL_0186;
							}
							continue;
							end_IL_000b:
							break;
						}
					}
					else if (string.IsNullOrWhiteSpace(nonce))
					{
						goto IL_00f4;
					}
					if (nonce.Length >= 8)
					{
						num2 = Math.Abs(now.ToUnixTimeSeconds() - tsUnix);
						goto IL_0091;
					}
					goto IL_00f4;
				}
				error = "code 为空";
				goto IL_011d;
				IL_0186:
				bytes = Encoding.ASCII.GetBytes(mac ?? "");
				goto IL_00c1;
				IL_00c1:
				if (bytes2.Length != bytes.Length || !CryptographicOperations.FixedTimeEquals(bytes2, bytes))
				{
					goto IL_0084;
				}
				return true;
				IL_00f4:
				error = "nonce 非法";
				return false;
				IL_0084:
				error = "HMAC 不匹配";
				goto IL_0119;
				IL_0138:
				error = "时间窗已过 " + num2 + "s";
				return false;
				IL_0091:
				if (num2 > (long)window.TotalSeconds)
				{
					goto IL_0138;
				}
				s = BuildBridgeMac(key, code, nonce, tsUnix);
				goto IL_00d6;
				IL_00d6:
				bytes2 = Encoding.ASCII.GetBytes(s);
				goto IL_0186;
				IL_0119:
				return false;
				IL_011d:
				return false;
				end_IL_012e:
				break;
			}
		}
	}

	static WebViewPolicy()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
