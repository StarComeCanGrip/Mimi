using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Net;
using MxClient.Startup;
using MxClient.UI.Controls;

namespace MxClient.UI.Recovered;

internal sealed class CommonActionsPanel : ScalableFeaturePanel
{
	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public bool f1IH2cPtqgs;

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_1
	{
		public bool JSQH25n44k4;

		static CallbackScope18_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_2
	{
		public bool v17H284Nysk;

		static CallbackScope18_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_3
	{
		public bool P0CH2DtAV2D;

		static CallbackScope18_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_4
	{
		public bool a4BH2dVCsEN;

		static CallbackScope18_4()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_5
	{
		public bool r33H24pm8at;

		static CallbackScope18_5()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_6
	{
		public bool n9rH2iT8x6C;

		static CallbackScope18_6()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_7
	{
		public bool AkjH27iO3nJ;

		static CallbackScope18_7()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Action<string> ysPJUfsS2R;

	private readonly Action jo7JmBAdCg;

	private bool KimJtLIJr9;

	private readonly ThemedCheckBox bAWJwIbCBZ;

	private readonly ThemedCheckBox OARJhh2pL9;

	private readonly ThemedCheckBox jtdJXlDbGL;

	private readonly ThemedCheckBox J2CJRhxcYC;

	private readonly ThemedCheckBox j1wJQ14aWJ;

	private readonly ThemedCheckBox GUxJNambbF;

	private readonly ThemedCheckBox RYYJ22i2Im;

	private readonly ThemedCheckBox K2xJ9oCqPH;

	private readonly ThemedCheckBox qRrJkQpQc2;

	private readonly ThemedCheckBox bMUJp5TXKq;

	private readonly ThemedNumericInput Y4sJsQJmME;

	private readonly SegmentedChoiceControl M0fJTDJoO3;

	[SpecialName]
	private static AppConfig wg5Jj2OKNN()
	{
		return ApplicationStartup.GetConfig();
	}

	public CommonActionsPanel(Action<string>? status, Action<string> P_1, Action P_2)
		: base(status)
	{
		ysPJUfsS2R = P_1;
		jo7JmBAdCg = P_2;
		gmvyHqreSFH(6, 176, "常用操作");
		qx8yHZetLKV("优化内存", 14, 30, 78, delegate
		{
			ysPJUfsS2R("优化内存");
		});
		qx8yHZetLKV("清理缓存", 96, 30, 78, delegate
		{
			ysPJUfsS2R("清理缓存");
		});
		qx8yHZetLKV("修复白屏", 14, 65, 78, delegate
		{
			ysPJUfsS2R("修复白屏");
		}, "Flash 白屏 / 黑屏时重建游戏画面并原地重进");
		qx8yHZetLKV("清除卡圈", 96, 65, 78, delegate
		{
			ysPJUfsS2R("清除卡圈");
		}, "清除本地小加载圈和遮罩");
		if (ClientFeaturePolicy.ModelReplacementEnabled)
		{
			qx8yHZetLKV("自定义改模", 14, 100, 78, delegate
			{
				ysPJUfsS2R("页:改模助手");
			});
		}
		qx8yHZetLKV("经典界面", 96, 100, 78, delegate
		{
			ysPJUfsS2R("经典界面");
		});
		gmvyHqreSFH(188, 116, "免时地图");
		Y4sJsQJmME = HK3yHmowJhh(196, 30, 100, 0m, 9999m, (decimal)Math.Floor(wg5Jj2OKNN().TheaterScene), "", delegate(decimal num3)
		{
			if (!KimJtLIJr9)
			{
				wg5Jj2OKNN().TheaterScene = (double)num3;
				U39J80cDBF();
			}
		});
		bMUJp5TXKq = NkMyHBaHgte("用这张图", 196, 65, 100, wg5Jj2OKNN().TheaterMode == 2, delegate(bool flag)
		{
			if (!KimJtLIJr9)
			{
				wg5Jj2OKNN().TheaterMode = (flag ? 2 : 0);
				U39J80cDBF();
			}
		}, "勾上 = 剧院免时时背景用上面这张地图（基础设置「自选」）；不勾 = 默认纯黑");
		gmvyHqreSFH(310, 300, "开关");
		bAWJwIbCBZ = NkMyHBaHgte("对战模式", 318, 30, 94, wg5Jj2OKNN().IsCombatMode, delegate(bool f1IH2cPtqgs)
		{
			CallbackScope18_0 CS_0024_003C_003E8__locals22 = new CallbackScope18_0();
			CS_0024_003C_003E8__locals22.f1IH2cPtqgs = f1IH2cPtqgs;
			cu9JLxrvLj(delegate
			{
				wg5Jj2OKNN().IsCombatMode = CS_0024_003C_003E8__locals22.f1IH2cPtqgs;
			});
		});
		OARJhh2pL9 = NkMyHBaHgte("自动回血", 510, 30, 94, wg5Jj2OKNN().IsAutoRecovery, delegate(bool flag)
		{
			if (!KimJtLIJr9)
			{
				ysPJUfsS2R(flag ? "自动回血:on" : "自动回血:off");
			}
		}, "天梯 / 自由对战打完自动回血（压防控 / 压精力 / 战前微操不回）");
		jtdJXlDbGL = NkMyHBaHgte("模仿会员", 318, 65, 94, wg5Jj2OKNN().VipImitation, delegate(bool jSQH25n44k)
		{
			CallbackScope18_1 CS_0024_003C_003E8__locals23 = new CallbackScope18_1();
			CS_0024_003C_003E8__locals23.JSQH25n44k4 = jSQH25n44k;
			cu9JLxrvLj(delegate
			{
				wg5Jj2OKNN().VipImitation = CS_0024_003C_003E8__locals23.JSQH25n44k4;
			});
		});
		J2CJRhxcYC = NkMyHBaHgte("战斗降质", 414, 65, 94, wg5Jj2OKNN().BattleLowerQuality, delegate(bool v17H284Nysk)
		{
			CallbackScope18_2 CS_0024_003C_003E8__locals24 = new CallbackScope18_2();
			CS_0024_003C_003E8__locals24.v17H284Nysk = v17H284Nysk;
			cu9JLxrvLj(delegate
			{
				wg5Jj2OKNN().BattleLowerQuality = CS_0024_003C_003E8__locals24.v17H284Nysk;
			});
		}, "战斗中高画质降到中画质，出战斗恢复（为了稳定 24 帧）");
		j1wJQ14aWJ = NkMyHBaHgte("自动优化内存", 510, 65, 96, wg5Jj2OKNN().IsAutoManagement, delegate(bool p0CH2DtAV2D)
		{
			CallbackScope18_3 CS_0024_003C_003E8__locals25 = new CallbackScope18_3();
			CS_0024_003C_003E8__locals25.P0CH2DtAV2D = p0CH2DtAV2D;
			cu9JLxrvLj(delegate
			{
				wg5Jj2OKNN().IsAutoManagement = CS_0024_003C_003E8__locals25.P0CH2DtAV2D;
			});
		});
		GUxJNambbF = NkMyHBaHgte("屏蔽报错", 318, 100, 94, wg5Jj2OKNN().SuppressErrors, delegate(bool a4BH2dVCsEN)
		{
			CallbackScope18_4 CS_0024_003C_003E8__locals26 = new CallbackScope18_4();
			CS_0024_003C_003E8__locals26.a4BH2dVCsEN = a4BH2dVCsEN;
			cu9JLxrvLj(delegate
			{
				wg5Jj2OKNN().SuppressErrors = CS_0024_003C_003E8__locals26.a4BH2dVCsEN;
			});
		});
		RYYJ22i2Im = NkMyHBaHgte("误点保护", 414, 100, 94, wg5Jj2OKNN().MisclickGuard, delegate(bool r33H24pm8at)
		{
			CallbackScope18_5 CS_0024_003C_003E8__locals27 = new CallbackScope18_5();
			CS_0024_003C_003E8__locals27.r33H24pm8at = r33H24pm8at;
			cu9JLxrvLj(delegate
			{
				wg5Jj2OKNN().MisclickGuard = CS_0024_003C_003E8__locals27.r33H24pm8at;
			});
		});
		K2xJ9oCqPH = NkMyHBaHgte("窗口贴边", 510, 100, 94, wg5Jj2OKNN().WindowSnap, delegate(bool n9rH2iT8x6C)
		{
			CallbackScope18_6 CS_0024_003C_003E8__locals28 = new CallbackScope18_6();
			CS_0024_003C_003E8__locals28.n9rH2iT8x6C = n9rH2iT8x6C;
			cu9JLxrvLj(delegate
			{
				wg5Jj2OKNN().WindowSnap = CS_0024_003C_003E8__locals28.n9rH2iT8x6C;
			});
		});
		gmvyHqreSFH(616, 124, "画质");
		SegmentedChoiceControl segmentedChoiceControl = new SegmentedChoiceControl();
		segmentedChoiceControl.ESDxghVBLH(new string[3] { "低品质", "中品质", "高品质" });
		segmentedChoiceControl.Left = 624;
		segmentedChoiceControl.Top = 30;
		segmentedChoiceControl.Width = 108;
		segmentedChoiceControl.Height = 22;
		segmentedChoiceControl.Font = EbmyHh4DZWA;
		M0fJTDJoO3 = segmentedChoiceControl;
		M0fJTDJoO3.mLcxEkJ8QI(TheaterPolicy.QualityIndex(wg5Jj2OKNN().DefaultQuality));
		M0fJTDJoO3.vbwxG0FwjO += delegate
		{
			if (!KimJtLIJr9)
			{
				wg5Jj2OKNN().DefaultQuality = TheaterPolicy.QualityValue(M0fJTDJoO3.p7kx0U7AgR());
				U39J80cDBF();
			}
		};
		base.Controls.Add(M0fJTDJoO3);
		qRrJkQpQc2 = NkMyHBaHgte("进图加速", 624, 65, 108, wg5Jj2OKNN().ResPrefetch, delegate(bool akjH27iO3nJ)
		{
			CallbackScope18_7 CS_0024_003C_003E8__locals30 = new CallbackScope18_7();
			CS_0024_003C_003E8__locals30.AkjH27iO3nJ = akjH27iO3nJ;
			cu9JLxrvLj(delegate
			{
				wg5Jj2OKNN().ResPrefetch = CS_0024_003C_003E8__locals30.AkjH27iO3nJ;
				ResPrefetch.Enabled = CS_0024_003C_003E8__locals30.AkjH27iO3nJ && Environment.GetEnvironmentVariable("TIANJI_RES_PREFETCH") != "0";
			});
		});
		gmvyHqreSFH(746, 207, "完整页面");
		string[] pages = ["基础设置", "对战助手", "娱乐助手", "回放助手"];
		for (int index = 0; index < pages.Length; index++)
		{
			string page = pages[index];
			qx8yHZetLKV(page, 754 + index % 2 * 98, 30 + index / 2 * 35, 94, () => ysPJUfsS2R("页:" + page));
		}
	}

	private void cu9JLxrvLj(Action P_0)
	{
		if (!KimJtLIJr9)
		{
			P_0();
			U39J80cDBF();
		}
	}

	private void U39J80cDBF()
	{
		try
		{
			wg5Jj2OKNN().Save();
		}
		catch
		{
		}
		jo7JmBAdCg();
	}

	public void RefreshSettings()
	{
		KimJtLIJr9 = true;
		try
		{
			bAWJwIbCBZ.Checked = wg5Jj2OKNN().IsCombatMode;
			OARJhh2pL9.Checked = wg5Jj2OKNN().IsAutoRecovery;
			jtdJXlDbGL.Checked = wg5Jj2OKNN().VipImitation;
			J2CJRhxcYC.Checked = wg5Jj2OKNN().BattleLowerQuality;
			j1wJQ14aWJ.Checked = wg5Jj2OKNN().IsAutoManagement;
			GUxJNambbF.Checked = wg5Jj2OKNN().SuppressErrors;
			RYYJ22i2Im.Checked = wg5Jj2OKNN().MisclickGuard;
			K2xJ9oCqPH.Checked = wg5Jj2OKNN().WindowSnap;
			qRrJkQpQc2.Checked = wg5Jj2OKNN().ResPrefetch;
			bMUJp5TXKq.Checked = wg5Jj2OKNN().TheaterMode == 2;
			Y4sJsQJmME.onWSZcta77(Math.Clamp((decimal)Math.Floor(wg5Jj2OKNN().TheaterScene), Y4sJsQJmME.vkDS8te5EP(), Y4sJsQJmME.q0PSJ1Xx67()));
			M0fJTDJoO3.mLcxEkJ8QI(TheaterPolicy.QualityIndex(wg5Jj2OKNN().DefaultQuality));
		}
		finally
		{
			KimJtLIJr9 = false;
		}
	}

	[CompilerGenerated]
	private void s15JDcU4BR()
	{
		ysPJUfsS2R("优化内存");
	}

	[CompilerGenerated]
	private void hdEJJiKUKC()
	{
		ysPJUfsS2R("清理缓存");
	}

	[CompilerGenerated]
	private void c0wJdf7UGH()
	{
		ysPJUfsS2R("修复白屏");
	}

	[CompilerGenerated]
	private void HEkJYQx8X2()
	{
		ysPJUfsS2R("清除卡圈");
	}

	[CompilerGenerated]
	private void jqdJ4fPM0X()
	{
		ysPJUfsS2R("页:改模助手");
	}

	[CompilerGenerated]
	private void p5yJeVW5si()
	{
		ysPJUfsS2R("经典界面");
	}

	[CompilerGenerated]
	private void ubgJiFFNC9(decimal P_0)
	{
		if (!KimJtLIJr9)
		{
			wg5Jj2OKNN().TheaterScene = (double)P_0;
			U39J80cDBF();
		}
	}

	[CompilerGenerated]
	private void vt0JFIccRQ(bool P_0)
	{
		if (!KimJtLIJr9)
		{
			wg5Jj2OKNN().TheaterMode = (P_0 ? 2 : 0);
			U39J80cDBF();
		}
	}

	[CompilerGenerated]
	private void UeiJ7hS4u1(bool P_0)
	{
		CallbackScope18_0 CS_0024_003C_003E8__locals2 = new CallbackScope18_0();
		CS_0024_003C_003E8__locals2.f1IH2cPtqgs = P_0;
		cu9JLxrvLj(delegate
		{
			wg5Jj2OKNN().IsCombatMode = CS_0024_003C_003E8__locals2.f1IH2cPtqgs;
		});
	}

	[CompilerGenerated]
	private void LmYJnlGPr0(bool P_0)
	{
		if (!KimJtLIJr9)
		{
			ysPJUfsS2R(P_0 ? "静音:on" : "静音:off");
		}
	}

	[CompilerGenerated]
	private void CfJJaOC8pL(bool P_0)
	{
		if (!KimJtLIJr9)
		{
			ysPJUfsS2R(P_0 ? "自动回血:on" : "自动回血:off");
		}
	}

	[CompilerGenerated]
	private void OsZJ3RbYyR(bool P_0)
	{
		CallbackScope18_1 CS_0024_003C_003E8__locals2 = new CallbackScope18_1();
		CS_0024_003C_003E8__locals2.JSQH25n44k4 = P_0;
		cu9JLxrvLj(delegate
		{
			wg5Jj2OKNN().VipImitation = CS_0024_003C_003E8__locals2.JSQH25n44k4;
		});
	}

	[CompilerGenerated]
	private void lY5JVjo22A(bool P_0)
	{
		CallbackScope18_2 CS_0024_003C_003E8__locals2 = new CallbackScope18_2();
		CS_0024_003C_003E8__locals2.v17H284Nysk = P_0;
		cu9JLxrvLj(delegate
		{
			wg5Jj2OKNN().BattleLowerQuality = CS_0024_003C_003E8__locals2.v17H284Nysk;
		});
	}

	[CompilerGenerated]
	private void nXZJlTAxx1(bool P_0)
	{
		CallbackScope18_3 CS_0024_003C_003E8__locals2 = new CallbackScope18_3();
		CS_0024_003C_003E8__locals2.P0CH2DtAV2D = P_0;
		cu9JLxrvLj(delegate
		{
			wg5Jj2OKNN().IsAutoManagement = CS_0024_003C_003E8__locals2.P0CH2DtAV2D;
		});
	}

	[CompilerGenerated]
	private void tHiJIckysD(bool P_0)
	{
		CallbackScope18_4 CS_0024_003C_003E8__locals2 = new CallbackScope18_4();
		CS_0024_003C_003E8__locals2.a4BH2dVCsEN = P_0;
		cu9JLxrvLj(delegate
		{
			wg5Jj2OKNN().SuppressErrors = CS_0024_003C_003E8__locals2.a4BH2dVCsEN;
		});
	}

	[CompilerGenerated]
	private void UJtJWbr1n8(bool P_0)
	{
		CallbackScope18_5 CS_0024_003C_003E8__locals2 = new CallbackScope18_5();
		CS_0024_003C_003E8__locals2.r33H24pm8at = P_0;
		cu9JLxrvLj(delegate
		{
			wg5Jj2OKNN().MisclickGuard = CS_0024_003C_003E8__locals2.r33H24pm8at;
		});
	}

	[CompilerGenerated]
	private void x5rJqYeQuG(bool P_0)
	{
		CallbackScope18_6 CS_0024_003C_003E8__locals2 = new CallbackScope18_6();
		CS_0024_003C_003E8__locals2.n9rH2iT8x6C = P_0;
		cu9JLxrvLj(delegate
		{
			wg5Jj2OKNN().WindowSnap = CS_0024_003C_003E8__locals2.n9rH2iT8x6C;
		});
	}

	[CompilerGenerated]
	private void GkGJvMCJNi(object? _, EventArgs P_1)
	{
		if (!KimJtLIJr9)
		{
			wg5Jj2OKNN().DefaultQuality = TheaterPolicy.QualityValue(M0fJTDJoO3.p7kx0U7AgR());
			U39J80cDBF();
		}
	}

	[CompilerGenerated]
	private void RvHJBTCfYv(bool P_0)
	{
		CallbackScope18_7 CS_0024_003C_003E8__locals3 = new CallbackScope18_7();
		CS_0024_003C_003E8__locals3.AkjH27iO3nJ = P_0;
		cu9JLxrvLj(delegate
		{
			wg5Jj2OKNN().ResPrefetch = CS_0024_003C_003E8__locals3.AkjH27iO3nJ;
			ResPrefetch.Enabled = CS_0024_003C_003E8__locals3.AkjH27iO3nJ && Environment.GetEnvironmentVariable("TIANJI_RES_PREFETCH") != "0";
		});
	}

	static CommonActionsPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
