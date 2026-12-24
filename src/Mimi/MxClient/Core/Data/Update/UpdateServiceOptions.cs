using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data.Update;

public sealed class UpdateServiceOptions
{

	public bool Force { get; set; }

	public bool Disabled { get; set; }

	public string DisabledReason { get; set; }

	public TimeSpan CheckInterval { get; set; }

	public TimeSpan RetryBase { get; set; }

	public TimeSpan RetryMax { get; set; }

	public int RequiredDocuments { get; set; }

	public int RequiredWeatherRows { get; set; }

	public string? ExpectedAngelSha256 { get; set; }

	public static UpdateServiceOptions FromEnvironment()
	{
		UpdateServiceOptions updateServiceOptions = new UpdateServiceOptions();
		if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("TIANJI_DATA_DIR")))
		{
			updateServiceOptions.Disabled = true;
			updateServiceOptions.DisabledReason = "开发数据目录，自动更新关闭";
		}
		if (COogOHJAw74(Environment.GetEnvironmentVariable("TIANJI_NO_UPDATE")))
		{
			updateServiceOptions.Disabled = true;
			updateServiceOptions.DisabledReason = "自动更新已关闭";
		}
		if (COogOHJAw74(Environment.GetEnvironmentVariable("TIANJI_FORCE_UPDATE")))
		{
			updateServiceOptions.Force = true;
		}
		return updateServiceOptions;
	}

	private static bool COogOHJAw74(string? P_0)
	{
		if (P_0 == null)
		{
			return false;
		}
		if (!P_0.Equals("1", StringComparison.OrdinalIgnoreCase) && !P_0.Equals("true", StringComparison.OrdinalIgnoreCase))
		{
			return P_0.Equals("yes", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public UpdateServiceOptions()
	{
		this.DisabledReason = "自动更新已关闭";
		this.CheckInterval = TimeSpan.FromHours(24.0);
		this.RetryBase = TimeSpan.FromMinutes(30.0);
		this.RetryMax = TimeSpan.FromHours(6.0);
		this.RequiredDocuments = 26;
		this.RequiredWeatherRows = 26;
	}

	static UpdateServiceOptions()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
