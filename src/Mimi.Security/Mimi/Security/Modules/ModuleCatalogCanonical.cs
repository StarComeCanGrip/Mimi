using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Licensing;

namespace Mimi.Security.Modules;

public static class ModuleCatalogCanonical
{
	public static readonly Regex IdPattern;

	public static readonly Regex VersionPattern;

	public static string Build(string edition, long issuedAt, long expiresAt, IEnumerable<ModuleEntry> modules)
	{
		int num = 1;
		StringBuilder stringBuilder = default(StringBuilder);
		bool flag = default(bool);
		IEnumerator<ModuleEntry> enumerator = default(IEnumerator<ModuleEntry>);
		while (true)
		{
			switch (num)
			{
			case 994:
				continue;
			case 4:
				stringBuilder.Append("\"v\":1,");
				goto case 2;
			case 13:
				stringBuilder.Append("\"expiresAt\":").Append(expiresAt.ToString(CultureInfo.InvariantCulture)).Append(',');
				stringBuilder.Append("\"modules\":[");
				flag = true;
				goto case 6;
			case 1:
				stringBuilder = new StringBuilder(256);
				goto case 0;
			case 0:
				stringBuilder.Append('{');
				goto case 4;
			case 3:
				try
				{
					while (enumerator.MoveNext())
					{
						while (true)
						{
							ModuleEntry current = enumerator.Current;
							while (true)
							{
								IL_01c0:
								int num2;
								if (!flag)
								{
									stringBuilder.Append(',');
									num2 = 14;
									while (true)
									{
										switch (num2)
										{
										case 994:
											break;
										case 14:
											goto end_IL_00e6;
										default:
											goto IL_0150;
										case 4:
											goto end_IL_01c0;
										case 3:
											goto end_IL_0182;
										case 0:
											goto IL_01c0;
										case 1:
											goto IL_01d6;
										case 2:
											goto IL_01e2;
										case 5:
											goto end_IL_01b5;
										}
										continue;
										end_IL_00e6:
										break;
									}
								}
								flag = false;
								goto IL_0150;
								IL_01e2:
								stringBuilder.Append("\"sha256\":").Append(a0CXoK8GUn(current.Sha256.ToLowerInvariant())).Append(',');
								stringBuilder.Append("\"size\":").Append(current.Size.ToString(CultureInfo.InvariantCulture)).Append(',');
								stringBuilder.Append("\"minClient\":").Append(a0CXoK8GUn(current.MinClient));
								goto IL_01d6;
								IL_01d6:
								stringBuilder.Append('}');
								goto end_IL_0182;
								IL_0150:
								stringBuilder.Append('{');
								stringBuilder.Append("\"id\":").Append(a0CXoK8GUn(current.Id)).Append(',');
								stringBuilder.Append("\"version\":").Append(a0CXoK8GUn(current.Version)).Append(',');
								num2 = 2;
								goto IL_01e2;
								end_IL_01c0:
								break;
							}
							continue;
							end_IL_0182:
							break;
						}
						continue;
						end_IL_01b5:
						break;
					}
				}
				finally
				{
					enumerator?.Dispose();
				}
				stringBuilder.Append("]}");
				break;
			case 2:
				stringBuilder.Append("\"edition\":").Append(a0CXoK8GUn(edition)).Append(',');
				stringBuilder.Append("\"issuedAt\":").Append(issuedAt.ToString(CultureInfo.InvariantCulture)).Append(',');
				num = 13;
				goto case 13;
			case 6:
				enumerator = modules.OrderBy<ModuleEntry, string>((ModuleEntry m) => m.Id, StringComparer.Ordinal).GetEnumerator();
				goto case 3;
			}
			break;
		}
		return stringBuilder.ToString();
	}

	private static string a0CXoK8GUn(string P_0)
	{
		return RevocationCanonical.Quote(P_0 ?? "");
	}

	static ModuleCatalogCanonical()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		IdPattern = new Regex("^[a-z0-9][a-z0-9._-]{1,63}$", RegexOptions.Compiled);
		VersionPattern = new Regex("^[0-9A-Za-z._-]{1,32}$", RegexOptions.Compiled);
	}
}
