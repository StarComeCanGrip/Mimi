using System.Globalization;
using System.Text;
using Mimi.Security.Deobfuscation;
using Mimi.Security.Licensing;

namespace Mimi.Security.Modules;

public static class ModuleGrantCanonical
{

	public static string Build(string module, string version, string sha256, string edition, string plan, string license, string device, long notBefore, long notAfter, string jti)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append('{');
		stringBuilder.Append("\"v\":1,");
		stringBuilder.Append("\"module\":").Append(JYEXAF9yIO(module)).Append(',');
		stringBuilder.Append("\"version\":").Append(JYEXAF9yIO(version)).Append(',');
		stringBuilder.Append("\"sha256\":").Append(JYEXAF9yIO(sha256.ToLowerInvariant())).Append(',');
		stringBuilder.Append("\"edition\":").Append(JYEXAF9yIO(edition)).Append(',');
		stringBuilder.Append("\"plan\":").Append(JYEXAF9yIO(plan)).Append(',');
		stringBuilder.Append("\"license\":").Append(JYEXAF9yIO(license)).Append(',');
		stringBuilder.Append("\"device\":").Append(JYEXAF9yIO(device)).Append(',');
		stringBuilder.Append("\"notBefore\":").Append(notBefore.ToString(CultureInfo.InvariantCulture)).Append(',');
		stringBuilder.Append("\"notAfter\":").Append(notAfter.ToString(CultureInfo.InvariantCulture)).Append(',');
		stringBuilder.Append("\"jti\":").Append(JYEXAF9yIO(jti));
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	private static string JYEXAF9yIO(string P_0)
	{
		return RevocationCanonical.Quote(P_0 ?? "");
	}

	static ModuleGrantCanonical()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
