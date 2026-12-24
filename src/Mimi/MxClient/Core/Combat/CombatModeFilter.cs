using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class CombatModeFilter
{
	public const uint QueryActivities = 205134u;

	public const uint QueryTaskList = 917505u;

	public const uint TaskListData = 917514u;

	public const uint ActivitiesFollowUp1 = 722197u;

	public const uint ActivitiesFollowUp2 = 722513u;

	public const uint ChineseProtection = 196644u;

	public const uint MagicGrowupInfo = 917516u;

	public const uint ActivityQuery228D = 205453u;

	public const uint Query181000 = 1576960u;

	public const uint NewsQuery = 206575u;

	public static readonly byte[] NewsBlockedBody;

	public bool Enabled { get; set; }

	public bool PreserveOfficialGuide { get; set; }

	public int TaskQueryCount { get; private set; }

	public static readonly byte[] ExtremeActivitiesProbeBody;

	public static readonly byte[] ActivitiesProbeBody;

	public static readonly byte[] TaskProbeBody;

	public byte[] ActivityBody
	{
		get
		{
			if (!PreserveOfficialGuide)
			{
				return ExtremeActivitiesProbeBody;
			}
			return ActivitiesProbeBody;
		}
	}

	public bool ShouldForward(uint cmdId)
	{
		bool flag = Enabled;
		bool flag2;
		if (flag)
		{
			if (cmdId <= 205453)
			{
				if (cmdId == 196644 || cmdId == 205453)
				{
					goto IL_0051;
				}
			}
			else if (cmdId == 917516 || cmdId == 1576960)
			{
				goto IL_0051;
			}
			flag2 = false;
			goto IL_0085;
		}
		goto IL_0087;
		IL_0085:
		flag = flag2;
		goto IL_0087;
		IL_0051:
		flag2 = true;
		goto IL_0085;
		IL_0087:
		return !flag;
	}

	public CombatModeResult Intercept(uint cmdId)
	{
		if (!Enabled)
		{
			return CombatModeResult.Pass;
		}
		switch (cmdId)
		{
		default:
			return CombatModeResult.Pass;
		case 205134u:
		{
			(uint, byte[])[] followUps = new(uint, byte[])[2]
			{
				(722197u, Array.Empty<byte>()),
				(722513u, Array.Empty<byte>())
			};
			return new CombatModeResult(CombatModeDecision.Replace, ActivityBody, followUps, "对战模式生效中，已屏蔽活动组件以显著优化对战流畅度。");
		}
		case 917505u:
		{
			TaskQueryCount++;
			string notice = ((TaskQueryCount > 2) ? "对战模式屏蔽任务档案，请关闭并重进游戏后再试。" : null);
			return new CombatModeResult(CombatModeDecision.Replace, TaskProbeBody, Array.Empty<(uint, byte[])>(), notice);
		}
		}
	}

	public CombatModeFilter()
	{
		this.Enabled = true;
		this.PreserveOfficialGuide = true;
	}

	static CombatModeFilter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		NewsBlockedBody = new byte[46]
		{
			10, 44, 8, 255, 255, 255, 255, 15, 18, 36,
			182, 212, 213, 189, 196, 163, 202, 189, 198, 193,
			177, 206, 187, 238, 182, 175, 208, 194, 206, 197,
			163, 172, 199, 235, 185, 216, 177, 213, 186, 243,
			212, 217, 202, 212, 163, 161
		};
		ExtremeActivitiesProbeBody = new byte[12]
		{
			8, 139, 15, 8, 180, 18, 8, 157, 24, 8,
			216, 8
		};
		ActivitiesProbeBody = new byte[15]
		{
			8, 139, 15, 8, 180, 18, 8, 157, 24, 8,
			216, 8, 8, 235, 19
		};
		TaskProbeBody = new byte[6] { 255, 255, 255, 255, 0, 0 };
	}
}
