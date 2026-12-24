using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;


public readonly record struct GuideCacheRepairReport(
    int Removed,
    int Preserved,
    int Unreadable,
    int QueryFailed,
    int DeleteFailed,
    bool ScanComplete)
{

	public int Pending => Unreadable + QueryFailed + DeleteFailed;

	public string Summary
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
			defaultInterpolatedStringHandler.AppendLiteral("旧版指南缓存：已清理");
			defaultInterpolatedStringHandler.AppendFormatted(Removed);
			defaultInterpolatedStringHandler.AppendLiteral("项，保留");
			defaultInterpolatedStringHandler.AppendFormatted(Preserved);
			defaultInterpolatedStringHandler.AppendLiteral("项，待重试");
			defaultInterpolatedStringHandler.AppendFormatted(Pending);
			defaultInterpolatedStringHandler.AppendLiteral("项");
			return defaultInterpolatedStringHandler.ToStringAndClear() + (ScanComplete ? "" : "；扫描未完成");
		}
	}

	public string Warning
	{
		get
		{
			if (Pending != 0 || !ScanComplete)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler.AppendLiteral("旧共享缓存已保留");
				defaultInterpolatedStringHandler.AppendFormatted(Pending);
				defaultInterpolatedStringHandler.AppendLiteral("项待重试");
				return defaultInterpolatedStringHandler.ToStringAndClear() + (ScanComplete ? "" : "，扫描未完成") + "（未改动其他内容）";
			}
			return "";
		}
	}

	static GuideCacheRepairReport()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

