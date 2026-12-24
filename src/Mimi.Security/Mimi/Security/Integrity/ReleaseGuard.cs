using System;
using Mimi.Security.Deobfuscation;

namespace Mimi.Security.Integrity;

public static class ReleaseGuard
{

	public static ReleaseDecision Check(string currentVersion, string targetVersion, string? minClient, int manifestSchema, int supportedSchema, bool allowDowngrade = false)
	{
		if (!TryParse(currentVersion, out Version version))
		{
			return new ReleaseDecision(ReleaseVerdict.Invalid, "当前版本不可解析：" + currentVersion);
		}
		if (!TryParse(targetVersion, out Version version2))
		{
			return new ReleaseDecision(ReleaseVerdict.Invalid, "目标版本不可解析：" + targetVersion);
		}
		Version version3 = default(Version);
		while (true)
		{
			IL_00c2:
			if (manifestSchema <= supportedSchema)
			{
				if (!string.IsNullOrWhiteSpace(minClient) && TryParse(minClient, out version3) && version < version3)
				{
					goto IL_00ce;
				}
				if (!(version > version2))
				{
					break;
				}
			}
			else
			{
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 992:
						break;
					case 12:
						return new ReleaseDecision(ReleaseVerdict.SchemaUnsupported, "清单 schema " + manifestSchema + " 高于客户端支持的 " + supportedSchema);
					case 1:
						goto end_IL_0003;
					case 4:
						goto IL_00c2;
					case 3:
						goto IL_00ce;
					default:
						goto IL_010e;
					case 2:
						goto end_IL_00c2;
					}
					continue;
					end_IL_0003:
					break;
				}
			}
			if (allowDowngrade)
			{
				break;
			}
			goto IL_010e;
			IL_010e:
			return new ReleaseDecision(ReleaseVerdict.DowngradeBlocked, "拒绝降级：" + version?.ToString() + " -> " + version2);
			IL_00ce:
			return new ReleaseDecision(ReleaseVerdict.ClientTooOld, "客户端 " + version?.ToString() + " 低于最低要求 " + version3);
			end_IL_00c2:
			break;
		}
		return new ReleaseDecision(ReleaseVerdict.Ok, "");
	}

	public static bool TryParse(string? value, out Version version)
	{
		version = new Version(0, 0);
		if (!string.IsNullOrWhiteSpace(value))
		{
			string text = value.Trim().TrimStart('v', 'V');
			int num2 = text.IndexOfAny(new char[2] { '-', '+' });
			if (num2 > 0)
			{
				text = text.Substring(0, num2);
			}
			if (!Version.TryParse(text, out Version result))
			{
				return false;
			}
			version = result;
			return true;
		}
		return false;
	}

	static ReleaseGuard()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
