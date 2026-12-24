using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Mimi.Security.Deobfuscation;

namespace Mimi.Security.Licensing;

public static class RevocationCanonical
{

	public static string Build(string issuer, long issuedAt, long nextUpdate, IEnumerable<RevocationEntry> entries)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append('{');
		stringBuilder.Append("\"v\":1,");
		stringBuilder.Append("\"iss\":").Append(Quote(issuer)).Append(',');
		stringBuilder.Append("\"issuedAt\":").Append(issuedAt.ToString(CultureInfo.InvariantCulture)).Append(',');
		stringBuilder.Append("\"nextUpdate\":").Append(nextUpdate.ToString(CultureInfo.InvariantCulture)).Append(',');
		stringBuilder.Append("\"entries\":[");
		bool flag = true;
		using (IEnumerator<RevocationEntry> enumerator = entries.OrderBy<RevocationEntry, string>((RevocationEntry e) => e.Sub, StringComparer.Ordinal).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				while (true)
				{
					RevocationEntry current = enumerator.Current;
					int num2;
					if (flag)
					{
						num2 = 6;
						while (true)
						{
							switch (num2)
							{
							case 994:
								break;
							case 5:
								goto end_IL_0043;
							case 4:
								goto IL_00b4;
							case 3:
								goto IL_00bf;
							default:
								goto IL_00e5;
							case 0:
								goto end_IL_00aa;
							case 2:
								goto IL_010a;
							case 14:
								goto IL_013c;
							}
							continue;
							end_IL_0043:
							break;
						}
						continue;
					}
					stringBuilder.Append(',');
					goto IL_00e5;
					IL_00bf:
					stringBuilder.Append("\"sub\":").Append(Quote(current.Sub)).Append(',');
					goto IL_010a;
					IL_013c:
					stringBuilder.Append("\"reason\":").Append(Quote(current.Reason ?? "")).Append(',');
					stringBuilder.Append("\"at\":").Append(current.At.ToString(CultureInfo.InvariantCulture));
					break;
					IL_010a:
					stringBuilder.Append("\"epoch\":").Append(current.Epoch.ToString(CultureInfo.InvariantCulture)).Append(',');
					num2 = 14;
					goto IL_013c;
					IL_00e5:
					flag = false;
					goto IL_00b4;
					IL_00b4:
					stringBuilder.Append('{');
					goto IL_00bf;
					end_IL_00aa:
					break;
				}
				stringBuilder.Append('}');
			}
		}
		stringBuilder.Append("]}");
		return stringBuilder.ToString();
	}

	public static string Quote(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(value.Length + 2);
		stringBuilder.Append('"');
		foreach (char c in value)
		{
			switch (c)
			{
			case '\\':
				stringBuilder.Append("\\\\");
				continue;
			case '\t':
				stringBuilder.Append("\\t");
				continue;
			case '\n':
				stringBuilder.Append("\\n");
				continue;
			case '\r':
				stringBuilder.Append("\\r");
				continue;
			case '"':
				stringBuilder.Append("\\\"");
				continue;
			}
			if (c < ' ')
			{
				StringBuilder stringBuilder2 = stringBuilder.Append("\\u");
				int num2 = c;
				stringBuilder2.Append(num2.ToString("x4", CultureInfo.InvariantCulture));
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		stringBuilder.Append('"');
		return stringBuilder.ToString();
	}

	static RevocationCanonical()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
