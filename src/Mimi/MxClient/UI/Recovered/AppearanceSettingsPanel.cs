using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class AppearanceSettingsPanel : UserControl
{
	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public AppearanceSettingsPanel T2gHC6hnXFK;

		public OutlinedActionButton M4HHCosfLhP;

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_1
	{
		public string pkDHCStYSiu;

		public CallbackScope49_0 r2dHCxiP5eI;

		static CallbackScope49_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public Func<Color> YCiHCrH68Kn;

		public AppearanceSettingsPanel Ih6HC5yetNq;

		public Action<Color> zIKHCLlicfl;

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope60_0
	{
		public AppearanceSettingsPanel rZcHCOgQYaq;

		public Action<bool> hSjHCDiNvei;

		public ThemedCheckBox f6pHCJtvSOR;

		static CallbackScope60_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope61_0
	{
		public AppearanceSettingsPanel yhfHCYNumug;

		public Action<decimal> rONHC4pVNyh;

		public ThemedNumericInput j2CHCemNSIp;

		static CallbackScope61_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Rectangle[] wt4ooqPFca;

	private static readonly string[] XkwoMRR3ym;

	private readonly AppConfig HWxoSEyAb9;

	private readonly Action<string>? EQjoxLbNEI;

	private float SJQocyb8Kw;

	private readonly Font EZ5orVsx8g;

	private readonly Font KA4o5eXiSc;

	private SegmentedChoiceControl sQGoLKVegJ;

	private ThemedNumericInput aLBo8HP6ij;

	private readonly Dictionary<string, ThemedCheckBox> WgWoOqLayv;

	private ThemedNumericInput vq1oDxx6wt;

	private ThemedNumericInput P2ToJ7LFmG;

	private ThemedCheckBox b3YodUVcE4;

	private ThemedCheckBox pkboYuTeNY;

	private ThemedCheckBox Ksco4exrU1;

	private readonly ContextMenuStrip SZIoeTDHwI;

	private string[] gX8oiZTOnP;

	[CompilerGenerated]
	private Action? aA6oFWh24y;

	[CompilerGenerated]
	private Action? wRpo78CELa;

	[CompilerGenerated]
	private Action<bool>? tmTonWB351;

	[CompilerGenerated]
	private Action<bool>? pICoaAVNBU;

	[CompilerGenerated]
	private Action<bool>? lQPo3ZrdQg;

	[CompilerGenerated]
	private Action? FMToVLVOYD;

	public Func<bool>? GUe6kCsDNT { get; init; }

	private ThemedCheckBox? QlkoIvWgUE;

	private bool nPYoWpuTEY;

	private readonly Dictionary<string, Rectangle> cALoqsvJ77;

	private bool o2BovId0HK;

	public event Action? wmM6Tx1sE4
	{
		[CompilerGenerated]
		add
		{
			Action action = aA6oFWh24y;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref aA6oFWh24y, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = aA6oFWh24y;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref aA6oFWh24y, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? l486f9Wh4E
	{
		[CompilerGenerated]
		add
		{
			Action action = wRpo78CELa;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref wRpo78CELa, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = wRpo78CELa;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref wRpo78CELa, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool>? Jnwoy6PPuA
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = tmTonWB351;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref tmTonWB351, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = tmTonWB351;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref tmTonWB351, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool>? UTho02u04e
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = pICoaAVNBU;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref pICoaAVNBU, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = pICoaAVNBU;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref pICoaAVNBU, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool>? vAsoK4AioZ
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = lQPo3ZrdQg;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref lQPo3ZrdQg, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = lQPo3ZrdQg;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref lQPo3ZrdQg, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? gi7o600jPY
	{
		[CompilerGenerated]
		add
		{
			Action action = FMToVLVOYD;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref FMToVLVOYD, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = FMToVLVOYD;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref FMToVLVOYD, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void Eke6l1qjl0(bool P_0)
	{
		if (QlkoIvWgUE == null || QlkoIvWgUE.Checked == P_0)
		{
			return;
		}
		nPYoWpuTEY = true;
		try
		{
			QlkoIvWgUE.Checked = P_0;
		}
		finally
		{
			nPYoWpuTEY = false;
		}
	}

	public AppearanceSettingsPanel(Action<string>? status = null)
	{
		HWxoSEyAb9 = ApplicationStartup.GetConfig();
		SJQocyb8Kw = 1f;
		EZ5orVsx8g = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		KA4o5eXiSc = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f, FontStyle.Bold);
		WgWoOqLayv = new Dictionary<string, ThemedCheckBox>();
		SZIoeTDHwI = new AnimatedContextMenu
		{
			ShowImageMargin = false
		};
		gX8oiZTOnP = Array.Empty<string>();
		cALoqsvJ77 = new Dictionary<string, Rectangle>();
		EQjoxLbNEI = status;
		base.AutoScaleMode = AutoScaleMode.None;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = Color.FromArgb(51, 51, 51);
		Font = EZ5orVsx8g;
		Build();
	}

	public void KYv6IXFnmB(float P_0)
	{
		SJQocyb8Kw = UiScaleManager.UMdyFOqwu84(P_0);
		UiScaleManager.mX9yFJiLYjF(this, SJQocyb8Kw);
		Invalidate();
	}

	private bool OOE6WgVDts(bool P_0 = true)
	{
		bool result = HWxoSEyAb9.TrySave();
		if (P_0)
		{
			Action action = aA6oFWh24y;
			if (action == null)
			{
				return result;
			}
			action();
		}
		return result;
	}

	private static string[] Ugm6q3QWG2()
	{
		List<string> list = new List<string>();
		try
		{
			using InstalledFontCollection installedFontCollection = new InstalledFontCollection();
			FontFamily[] families = installedFontCollection.Families;
			for (int i = 0; i < families.Length; i++)
			{
				string name = families[i].Name;
				if (!name.StartsWith('@') && (name.Any((char ch) => ch >= '⺀') || name.Contains("YaHei") || name.Contains("JhengHei") || name.StartsWith("Sim") || name.StartsWith("NSim") || name.Contains("DengXian") || name.Contains("KaiTi") || name.Contains("FangSong") || name.Contains("Source Han") || name.Contains("Noto Sans SC") || name.Contains("Noto Sans CJK") || name.Contains("HarmonyOS") || name.Contains("MiSans")))
				{
					list.Add(name);
				}
			}
		}
		catch
		{
		}
		if (!list.Contains("Microsoft YaHei UI"))
		{
			list.Insert(0, "Microsoft YaHei UI");
		}
		list.Sort(StringComparer.CurrentCulture);
		list.Remove("Microsoft YaHei UI");
		list.Insert(0, "Microsoft YaHei UI");
		return list.Take(60).ToArray();
	}

	private void Build()
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals63 = new CallbackScope49_0();
		CS_0024_003C_003E8__locals63.T2gHC6hnXFK = this;
		gX8oiZTOnP = Ugm6q3QWG2();
		string value = (string.IsNullOrWhiteSpace(HWxoSEyAb9.UiFontFamily) ? "Microsoft YaHei UI" : HWxoSEyAb9.UiFontFamily);
		int num = Array.IndexOf(gX8oiZTOnP, value);
		if (num < 0 && !string.IsNullOrWhiteSpace(HWxoSEyAb9.UiFontFamily))
		{
			gX8oiZTOnP = new string[1] { HWxoSEyAb9.UiFontFamily }.Concat(gX8oiZTOnP).ToArray();
			num = 0;
		}
		sQGoLKVegJ = qPD6Xhlkcg(52, 30, 236, gX8oiZTOnP, Math.Max(0, num));
		aLBo8HP6ij = iIL6hTcHHL(52, 65, 60, 6m, 16m, 1m, (decimal)((HWxoSEyAb9.UiFontSize <= 0f) ? 9f : HWxoSEyAb9.UiFontSize), 0, "", "", delegate
		{
		});
		Khm6RHBpLU("设置", 120, 65, 80).Click += delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontFamily = ((CS_0024_003C_003E8__locals63.T2gHC6hnXFK.sQGoLKVegJ.p7kx0U7AgR() == 0) ? "" : CS_0024_003C_003E8__locals63.T2gHC6hnXFK.gX8oiZTOnP[CS_0024_003C_003E8__locals63.T2gHC6hnXFK.sQGoLKVegJ.p7kx0U7AgR()]);
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontFile = "";
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontSize = (float)CS_0024_003C_003E8__locals63.T2gHC6hnXFK.aLBo8HP6ij.QHySjGwhs1();
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.OOE6WgVDts(P_0: false);
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.EQjoxLbNEI?.Invoke($"外观助手：字体已设为「{((CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontFamily.Length == 0) ? "Microsoft YaHei UI" : CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontFamily)}」{CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontSize:0} 号，重启奶龙后生效");
		};
		Khm6RHBpLU("还原", 208, 65, 80).Click += delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontFamily = "";
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontFile = "";
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiFontSize = 9f;
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.sQGoLKVegJ.mLcxEkJ8QI(0);
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.aLBo8HP6ij.onWSZcta77(9m);
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.OOE6WgVDts(P_0: false);
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.EQjoxLbNEI?.Invoke("外观助手：字体已还原为 Microsoft YaHei UI 9 号，重启奶龙后生效");
		};
		Khm6RHBpLU("高级选项", 13, 100, 134).Click += delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.tuX6BJIq5p();
		};
		Khm6RHBpLU("本地载入", 154, 100, 134).Click += delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.naf6jKUpko();
		};
		pOD6v8P50q("宠物信息", 30, () => ClientThemeManager.oluy0jZkiRd, delegate(Color c)
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.ColorCard = ClientAppearanceSettings.v036SWNPHa(c);
		});
		pOD6v8P50q("当前宠物", 65, () => ClientThemeManager.eqEy0mk9blk, delegate(Color c)
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.ColorCardActive = ClientAppearanceSettings.v036SWNPHa(c);
		});
		pOD6v8P50q("高亮名称", 100, () => ClientThemeManager.XtOy0wdB8lV, delegate(Color c)
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.ColorMilkName = ClientAppearanceSettings.v036SWNPHa(c);
		});
		string[] array = new string[7] { "刷新重登", "更换房间", "修复白屏", "清除卡圈", "清理缓存", "优化内存", "音乐开关" };
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			CallbackScope49_1 CS_0024_003C_003E8__locals64 = new CallbackScope49_1();
			CS_0024_003C_003E8__locals64.r2dHCxiP5eI = CS_0024_003C_003E8__locals63;
			CS_0024_003C_003E8__locals64.pkDHCStYSiu = array[num2];
			int p_ = ((num2 % 2 == 0) ? 482 : 566);
			int p_2 = 24 + num2 / 2 * 25;
			WgWoOqLayv[CS_0024_003C_003E8__locals64.pkDHCStYSiu] = THm6ChPyZO(CS_0024_003C_003E8__locals64.pkDHCStYSiu, p_, p_2, 80, ClientAppearanceSettings.elK6rieEgR(HWxoSEyAb9, CS_0024_003C_003E8__locals64.pkDHCStYSiu), delegate(bool v)
			{
				ClientAppearanceSettings.bdo6LxYXET(CS_0024_003C_003E8__locals64.r2dHCxiP5eI.T2gHC6hnXFK.HWxoSEyAb9, CS_0024_003C_003E8__locals64.pkDHCStYSiu, v);
				CS_0024_003C_003E8__locals64.r2dHCxiP5eI.T2gHC6hnXFK.OOE6WgVDts();
			});
		}
		Khm6RHBpLU("使用说明", 856, 3, 90).Click += delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.FMToVLVOYD?.Invoke();
		};
		vq1oDxx6wt = iIL6hTcHHL(700, 30, 58, -6m, 6m, 1m, HWxoSEyAb9.UiTextOffset, 0, "", "", delegate(decimal v)
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.UiTextOffset = (int)v;
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.OOE6WgVDts();
		});
		P2ToJ7LFmG = iIL6hTcHHL(700, 65, 58, 75m, 200m, 25m, HWxoSEyAb9.WindowScalePercent, 0, "", "%", delegate(decimal v)
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.WindowScalePercent = (int)v;
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.wRpo78CELa?.Invoke();
			bool flag = CS_0024_003C_003E8__locals63.T2gHC6hnXFK.OOE6WgVDts(P_0: false);
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.EQjoxLbNEI?.Invoke($"整窗比例 {(int)v}% · 点数字或 Ctrl+0 恢复 100%" + (flag ? "" : "（本次生效，保存失败）"));
		});
		P2ToJ7LFmG.AccessibleName = "整窗比例，点击数字恢复旧版窗口大小（100%）";
		P2ToJ7LFmG.cIbSXhjaCr += delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.Gu66txU3fi();
		};
		QlkoIvWgUE = THm6ChPyZO("紧凑界面", 663, 100, 96, HWxoSEyAb9.CompactUi, delegate(bool v)
		{
			if (!CS_0024_003C_003E8__locals63.T2gHC6hnXFK.nPYoWpuTEY)
			{
				CS_0024_003C_003E8__locals63.T2gHC6hnXFK.lQPo3ZrdQg?.Invoke(v);
			}
		});
		b3YodUVcE4 = THm6ChPyZO("国风底蕴", 768, 30, 82, HWxoSEyAb9.ThemeGuofeng, delegate(bool v)
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.ThemeGuofeng = v;
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.OOE6WgVDts();
		});
		pkboYuTeNY = THm6ChPyZO("深色适配", 768, 65, 82, HWxoSEyAb9.ThemeDark, delegate(bool v)
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.pkboYuTeNY.Refresh();
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.tmTonWB351?.Invoke(v);
		});
		Ksco4exrU1 = THm6ChPyZO("托盘图标", 768, 100, 82, HWxoSEyAb9.TrayIcon, delegate(bool v)
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.HWxoSEyAb9.TrayIcon = v;
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.OOE6WgVDts(P_0: false);
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.pICoaAVNBU?.Invoke(v);
		});
		CS_0024_003C_003E8__locals63.M4HHCosfLhP = Khm6RHBpLU("皮肤包 ▾", 856, 30, 90);
		CS_0024_003C_003E8__locals63.M4HHCosfLhP.AccessibleName = "皮肤包：导入、导出和一键还原";
		SZIoeTDHwI.Items.Add("导入皮肤包…", null, delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.zn06UPXEE6();
		});
		SZIoeTDHwI.Items.Add("导出皮肤包…", null, delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.A8r6ZtPoc8();
		});
		SZIoeTDHwI.Items.Add("一键还原", null, delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.rvx6mSdN5x();
		});
		CS_0024_003C_003E8__locals63.M4HHCosfLhP.Click += delegate
		{
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.SZIoeTDHwI.Font = CS_0024_003C_003E8__locals63.M4HHCosfLhP.Font;
			CS_0024_003C_003E8__locals63.T2gHC6hnXFK.SZIoeTDHwI.Show(CS_0024_003C_003E8__locals63.M4HHCosfLhP, new Point(CS_0024_003C_003E8__locals63.M4HHCosfLhP.Width, 0), ToolStripDropDownDirection.AboveLeft);
		};
	}

	private void pOD6v8P50q(string P_0, int P_1, Func<Color> P_2, Action<Color> P_3)
	{
		CallbackScope51_0 CS_0024_003C_003E8__locals9 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals9.YCiHCrH68Kn = P_2;
		CS_0024_003C_003E8__locals9.Ih6HC5yetNq = this;
		CS_0024_003C_003E8__locals9.zIKHCLlicfl = P_3;
		cALoqsvJ77[P_0] = new Rectangle(374, P_1 + 1, 30, 20);
		Khm6RHBpLU("更改", 410, P_1, 52).Click += delegate
		{
			using ColorDialog colorDialog = new ColorDialog
			{
				Color = CS_0024_003C_003E8__locals9.YCiHCrH68Kn(),
				FullOpen = true,
				AnyColor = true
			};
			if (colorDialog.ShowDialog(CS_0024_003C_003E8__locals9.Ih6HC5yetNq.FindForm()) == DialogResult.OK)
			{
				CS_0024_003C_003E8__locals9.zIKHCLlicfl(colorDialog.Color);
				ClientAppearanceSettings.Apply(CS_0024_003C_003E8__locals9.Ih6HC5yetNq.HWxoSEyAb9);
				CS_0024_003C_003E8__locals9.Ih6HC5yetNq.OOE6WgVDts();
				CS_0024_003C_003E8__locals9.Ih6HC5yetNq.Invalidate();
			}
		};
	}

	private void tuX6BJIq5p()
	{
		try
		{
			using Font font = new Font(ClientFontManager.ePYyifRLVn8(), Math.Clamp((HWxoSEyAb9.UiFontSize <= 0f) ? 9f : HWxoSEyAb9.UiFontSize, 6f, 16f));
			using FontDialog fontDialog = new FontDialog
			{
				Font = font,
				ShowEffects = false,
				AllowVerticalFonts = false,
				MinSize = 6,
				MaxSize = 16,
				FontMustExist = true
			};
			if (fontDialog.ShowDialog(FindForm()) == DialogResult.OK)
			{
				HWxoSEyAb9.UiFontFamily = ((fontDialog.Font.Name == "Microsoft YaHei UI") ? "" : fontDialog.Font.Name);
				HWxoSEyAb9.UiFontFile = "";
				HWxoSEyAb9.UiFontSize = (float)Math.Round(fontDialog.Font.SizeInPoints);
				OOE6WgVDts(P_0: false);
				aLBo8HP6ij.onWSZcta77((decimal)Math.Clamp(HWxoSEyAb9.UiFontSize, 6f, 16f));
				EQjoxLbNEI?.Invoke($"外观助手：字体已设为「{fontDialog.Font.Name}」{HWxoSEyAb9.UiFontSize:0} 号，重启奶龙后生效");
			}
		}
		catch (Exception ex)
		{
			EQjoxLbNEI?.Invoke("外观助手：字体设置失败（" + ex.Message + "）");
		}
	}

	private void naf6jKUpko()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "选择字体文件",
			Filter = "字体文件 (*.ttf;*.otf;*.ttc)|*.ttf;*.otf;*.ttc|所有文件 (*.*)|*.*"
		};
		if (openFileDialog.ShowDialog(FindForm()) != DialogResult.OK)
		{
			return;
		}
		try
		{
			using (PrivateFontCollection privateFontCollection = new PrivateFontCollection())
			{
				privateFontCollection.AddFontFile(openFileDialog.FileName);
				if (privateFontCollection.Families.Length == 0)
				{
					throw new InvalidDataException("文件里没有可用字体");
				}
			}
			string text = Path.Combine(AppConfig.OwnDir, "fonts");
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, Path.GetFileName(openFileDialog.FileName));
			if (!string.Equals(Path.GetFullPath(text2), Path.GetFullPath(openFileDialog.FileName), StringComparison.OrdinalIgnoreCase))
			{
				File.Copy(openFileDialog.FileName, text2, overwrite: true);
			}
			HWxoSEyAb9.UiFontFile = text2;
			OOE6WgVDts(P_0: false);
			EQjoxLbNEI?.Invoke("外观助手：已载入本地字体「" + Path.GetFileName(text2) + "」，重启奶龙后生效（还原可改回）");
		}
		catch (Exception ex)
		{
			EQjoxLbNEI?.Invoke("外观助手：字体文件载入失败（" + ex.Message + "）");
		}
	}

	private void A8r6ZtPoc8()
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "导出皮肤包",
			Filter = "奶龙皮肤包 (*.tjskin)|*.tjskin",
			FileName = "奶龙外观.tjskin"
		};
		if (saveFileDialog.ShowDialog(FindForm()) != DialogResult.OK)
		{
			return;
		}
		try
		{
			File.WriteAllText(saveFileDialog.FileName, ClientAppearanceSettings.JIO6JJyfjo(HWxoSEyAb9));
			EQjoxLbNEI?.Invoke("外观助手：皮肤包已导出到 " + saveFileDialog.FileName);
		}
		catch (Exception ex)
		{
			EQjoxLbNEI?.Invoke("外观助手：导出失败（" + ex.Message + "）");
		}
	}

	private void zn06UPXEE6()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "导入皮肤包",
			Filter = "奶龙皮肤包 (*.tjskin)|*.tjskin|所有文件 (*.*)|*.*"
		};
		if (openFileDialog.ShowDialog(FindForm()) != DialogResult.OK)
		{
			return;
		}
		try
		{
			if (new FileInfo(openFileDialog.FileName).Length <= 3000000 && ClientAppearanceSettings.MWq6dZl2aD(HWxoSEyAb9, File.ReadAllText(openFileDialog.FileName)))
			{
				ycn6wdHETf();
				ClientAppearanceSettings.Apply(HWxoSEyAb9);
				ClientAppearanceSettings.KvF6DDGY96(HWxoSEyAb9.ThemeDark);
				bool flag = OOE6WgVDts();
				ClientUiSkin clientUiTheme = HWxoSEyAb9.ClientUiTheme;
				object obj;
				if ((object)clientUiTheme == null)
				{
					if (!string.IsNullOrEmpty(HWxoSEyAb9.ThemeArtworkId))
					{
						string text = ((HWxoSEyAb9.ThemeChromeStyle == "frost-scroll") ? "霜华卷" : "冬季皮肤");
						Func<bool> gUe6kCsDNT = GUe6kCsDNT;
						obj = text + "已应用" + ((gUe6kCsDNT != null && !gUe6kCsDNT()) ? "，当前游戏未接入战斗背景" : "，战斗背景在对局中加载");
					}
					else
					{
						obj = "皮肤包已应用，字体重启后生效";
					}
				}
				else
				{
					obj = "界面皮肤「" + clientUiTheme.Name + "」已应用";
				}
				string text2 = (string)obj;
				EQjoxLbNEI?.Invoke("外观助手：" + text2 + (flag ? "" : "（设置写入失败，本次运行有效）"));
			}
			else
			{
				EQjoxLbNEI?.Invoke("外观助手：这个文件不是奶龙皮肤包");
			}
		}
		catch (Exception ex)
		{
			EQjoxLbNEI?.Invoke("外观助手：加载失败（" + ex.Message + "）");
		}
	}

	private void rvx6mSdN5x()
	{
		bool flag = (object)HWxoSEyAb9.ClientUiTheme != null;
		if (ThemedMessageBox.KxVDa71I1h(FindForm(), ((object)HWxoSEyAb9.ClientUiTheme != null) ? "移除当前界面皮肤，恢复原有外观？" : "把字体、色彩、工具栏项、国风/深色全部恢复默认？", "奶龙微端 · 重置外观", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			ClientAppearanceSettings.WM46YuG4sj(HWxoSEyAb9);
			ycn6wdHETf();
			ClientAppearanceSettings.Apply(HWxoSEyAb9);
			ClientAppearanceSettings.KvF6DDGY96(HWxoSEyAb9.ThemeDark);
			OOE6WgVDts();
			EQjoxLbNEI?.Invoke(flag ? "外观助手：已恢复原有界面外观" : "外观助手：已重置（字体重启后恢复默认）");
		}
	}

	internal void Gu66txU3fi()
	{
		P2ToJ7LFmG.onWSZcta77(100m);
	}

	private void ycn6wdHETf()
	{
		o2BovId0HK = true;
		try
		{
			int val = Array.IndexOf(gX8oiZTOnP, string.IsNullOrEmpty(HWxoSEyAb9.UiFontFamily) ? "Microsoft YaHei UI" : HWxoSEyAb9.UiFontFamily);
			sQGoLKVegJ.mLcxEkJ8QI(Math.Max(0, val));
			aLBo8HP6ij.onWSZcta77((decimal)Math.Clamp((HWxoSEyAb9.UiFontSize <= 0f) ? 9f : HWxoSEyAb9.UiFontSize, 6f, 16f));
			vq1oDxx6wt.onWSZcta77(Math.Clamp(HWxoSEyAb9.UiTextOffset, -6, 6));
			P2ToJ7LFmG.onWSZcta77(HWxoSEyAb9.WindowScalePercent);
			P2ToJ7LFmG.Invalidate();
			b3YodUVcE4.Checked = HWxoSEyAb9.ThemeGuofeng;
			pkboYuTeNY.Checked = HWxoSEyAb9.ThemeDark;
			foreach (KeyValuePair<string, ThemedCheckBox> item in WgWoOqLayv)
			{
				item.Deconstruct(out var key, out var value);
				string p_ = key;
				value.Checked = ClientAppearanceSettings.elK6rieEgR(HWxoSEyAb9, p_);
			}
		}
		finally
		{
			o2BovId0HK = false;
		}
		Invalidate();
	}

	private ThemedCheckBox THm6ChPyZO(string P_0, int P_1, int P_2, int P_3, bool P_4, Action<bool> P_5)
	{
		CallbackScope60_0 CS_0024_003C_003E8__locals9 = new CallbackScope60_0();
		CS_0024_003C_003E8__locals9.rZcHCOgQYaq = this;
		CS_0024_003C_003E8__locals9.hSjHCDiNvei = P_5;
		CS_0024_003C_003E8__locals9.f6pHCJtvSOR = new ThemedCheckBox
		{
			Text = P_0,
			Left = P_1,
			Top = P_2,
			Width = P_3,
			Height = 22,
			Checked = P_4,
			Font = EZ5orVsx8g
		};
		CS_0024_003C_003E8__locals9.f6pHCJtvSOR.CheckedChanged += delegate
		{
			if (!CS_0024_003C_003E8__locals9.rZcHCOgQYaq.o2BovId0HK)
			{
				CS_0024_003C_003E8__locals9.hSjHCDiNvei(CS_0024_003C_003E8__locals9.f6pHCJtvSOR.Checked);
			}
		};
		base.Controls.Add(CS_0024_003C_003E8__locals9.f6pHCJtvSOR);
		return CS_0024_003C_003E8__locals9.f6pHCJtvSOR;
	}

	private ThemedNumericInput iIL6hTcHHL(int P_0, int P_1, int P_2, decimal P_3, decimal P_4, decimal P_5, decimal P_6, int P_7, string P_8, string P_9, Action<decimal> P_10)
	{
		CallbackScope61_0 CS_0024_003C_003E8__locals10 = new CallbackScope61_0();
		CS_0024_003C_003E8__locals10.yhfHCYNumug = this;
		CS_0024_003C_003E8__locals10.rONHC4pVNyh = P_10;
		ThemedNumericInput themedNumericInput = new ThemedNumericInput();
		themedNumericInput.Left = P_0;
		themedNumericInput.Top = P_1;
		themedNumericInput.Width = P_2;
		themedNumericInput.Height = 22;
		themedNumericInput.Font = EZ5orVsx8g;
		themedNumericInput.VCkSOcY7aV(P_3);
		themedNumericInput.ROJSdpQQ44(P_4);
		themedNumericInput.zKBSe7hT3S(P_5);
		themedNumericInput.PYhS7L8pZl(P_7);
		themedNumericInput.ygCS3OA3jK(P_8);
		themedNumericInput.mWoSIOJAef(P_9);
		CS_0024_003C_003E8__locals10.j2CHCemNSIp = themedNumericInput;
		CS_0024_003C_003E8__locals10.j2CHCemNSIp.onWSZcta77(Math.Clamp(P_6, P_3, P_4));
		CS_0024_003C_003E8__locals10.j2CHCemNSIp.rcRSwSAfut += delegate
		{
			if (!CS_0024_003C_003E8__locals10.yhfHCYNumug.o2BovId0HK)
			{
				CS_0024_003C_003E8__locals10.rONHC4pVNyh(CS_0024_003C_003E8__locals10.j2CHCemNSIp.QHySjGwhs1());
			}
		};
		base.Controls.Add(CS_0024_003C_003E8__locals10.j2CHCemNSIp);
		return CS_0024_003C_003E8__locals10.j2CHCemNSIp;
	}

	private SegmentedChoiceControl qPD6Xhlkcg(int P_0, int P_1, int P_2, string[] P_3, int P_4)
	{
		SegmentedChoiceControl segmentedChoiceControl = new SegmentedChoiceControl();
		segmentedChoiceControl.Left = P_0;
		segmentedChoiceControl.Top = P_1;
		segmentedChoiceControl.Width = P_2;
		segmentedChoiceControl.Height = 22;
		segmentedChoiceControl.Font = EZ5orVsx8g;
		segmentedChoiceControl.ESDxghVBLH(P_3);
		SegmentedChoiceControl segmentedChoiceControl2 = segmentedChoiceControl;
		segmentedChoiceControl2.mLcxEkJ8QI(Math.Clamp(P_4, 0, Math.Max(0, P_3.Length - 1)));
		base.Controls.Add(segmentedChoiceControl2);
		return segmentedChoiceControl2;
	}

	private OutlinedActionButton Khm6RHBpLU(string P_0, int P_1, int P_2, int P_3)
	{
		OutlinedActionButton outlinedActionButton = new OutlinedActionButton
		{
			Text = P_0,
			Left = P_1,
			Top = P_2,
			Width = P_3,
			Height = 22,
			Font = EZ5orVsx8g,
			Cursor = Cursors.Hand
		};
		base.Controls.Add(outlinedActionButton);
		return outlinedActionButton;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		GraphicsState gstate = graphics.Save();
		while (true)
		{
			if (Math.Abs(SJQocyb8Kw - 1f) >= 0.001f)
			{
				goto IL_033c;
			}
			goto IL_0040;
			IL_0040:
			int num = 1;
			goto IL_0045;
			IL_0045:
			int num2 = num;
			int num4;
			while (true)
			{
				int num3 = num2;
				num4 = num3;
				if (num4 <= 2)
				{
					break;
				}
				if (num4 != 10)
				{
					if (num4 != 990)
					{
						goto end_IL_0358;
					}
					continue;
				}
				goto IL_0040;
			}
			if (num4 != 0)
			{
				if (num4 != 2)
				{
					break;
				}
				continue;
			}
			goto IL_033c;
			IL_033c:
			graphics.ScaleTransform(SJQocyb8Kw, SJQocyb8Kw);
			num = 10;
			goto IL_0045;
			end_IL_0358:
			break;
		}
		try
		{
			graphics.Clear(ClientThemeManager.HW2yH1waNlv(BackColor));
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawBackground(graphics, new Rectangle(0, 0, (int)Math.Ceiling((float)base.ClientSize.Width / SJQocyb8Kw), (int)Math.Ceiling((float)base.ClientSize.Height / SJQocyb8Kw)));
			}
			graphics.SmoothingMode = SmoothingMode.None;
			for (int i = 0; i < wt4ooqPFca.Length; i++)
			{
				Rectangle p_ = wt4ooqPFca[i];
				if (ClientSkinPalette.HasSkin)
				{
					ClientSkinPalette.DrawSurface(graphics, p_, ClientSkinPalette.Panel, ClientThemeManager.jxQy0F2LrfL());
				}
				GeneralSettingsPanel.X7PMoiSkSv(graphics, p_, GeneralSettingsPanel.m0GMaLgDhT(), GeneralSettingsPanel.d2lMtNa4FV);
				fiu6NivoRX(graphics, XkwoMRR3ym[i], KA4o5eXiSc, new Rectangle(p_.X + 4, p_.Y + 2, p_.Width - 8, 18));
			}
			fiu6NivoRX(graphics, "字体:", EZ5orVsx8g, new Rectangle(13, 33, 40, 18));
			fiu6NivoRX(graphics, "字号:", EZ5orVsx8g, new Rectangle(13, 68, 40, 18));
			fiu6NivoRX(graphics, "宠物信息:", EZ5orVsx8g, new Rectangle(309, 33, 64, 18));
			fiu6NivoRX(graphics, "当前宠物:", EZ5orVsx8g, new Rectangle(309, 68, 64, 18));
			fiu6NivoRX(graphics, "高亮名称:", EZ5orVsx8g, new Rectangle(309, 103, 64, 18));
			fiu6NivoRX(graphics, "高差:", EZ5orVsx8g, new Rectangle(663, 33, 36, 18));
			fiu6NivoRX(graphics, "比例:", EZ5orVsx8g, new Rectangle(663, 68, 36, 18));
			d7L6QCCq2F(graphics, "宠物信息", ClientThemeManager.oluy0jZkiRd);
			d7L6QCCq2F(graphics, "当前宠物", ClientThemeManager.eqEy0mk9blk);
			d7L6QCCq2F(graphics, "高亮名称", ClientThemeManager.XtOy0wdB8lV);
		}
		finally
		{
			graphics.Restore(gstate);
		}
	}

	private void d7L6QCCq2F(Graphics P_0, string P_1, Color P_2)
	{
		if (cALoqsvJ77.TryGetValue(P_1, out var value))
		{
			if (P_1 == "当前宠物")
			{
				ClientThemeManager.QaAy05P3mxZ(P_0, P_2, value, GeneralSettingsPanel.NbwMVxZGAl(), P_4: false);
				ClientThemeManager.oyPy0LG1BpL(P_0, Color.FromArgb(51, 51, 51), value, GeneralSettingsPanel.NbwMVxZGAl());
			}
			else
			{
				GeneralSettingsPanel.X7PMoiSkSv(P_0, value, GeneralSettingsPanel.NbwMVxZGAl(), Color.FromArgb(51, 51, 51), P_2);
			}
		}
	}

	private void fiu6NivoRX(Graphics P_0, string P_1, Font P_2, Rectangle P_3, Color? P_4 = null)
	{
		Color color = P_4 ?? Color.FromArgb(51, 51, 51);
		Color p_ = color;
		if (!(Math.Abs(SJQocyb8Kw - 1f) < 0.001f))
		{
			new Font(P_2.FontFamily, P_2.Size * SJQocyb8Kw, P_2.Style, P_2.Unit);
			Font font = null;
			p_ = default(Color);
			try
			{
				Rectangle p_2 = new Rectangle((int)Math.Round((float)P_3.X * SJQocyb8Kw), (int)Math.Round((float)P_3.Y * SJQocyb8Kw), (int)Math.Round((float)P_3.Width * SJQocyb8Kw), (int)Math.Round((float)P_3.Height * SJQocyb8Kw));
				DpiTextMetrics.erUyMgry6Mk(P_0, P_1, font, p_2, ClientThemeManager.vE9yHfQ4kRh(p_), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
				return;
			}
			finally
			{
				((IDisposable)font)?.Dispose();
			}
		}
		DpiTextMetrics.erUyMgry6Mk(P_0, P_1, P_2, P_3, ClientThemeManager.vE9yHfQ4kRh(p_), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			SZIoeTDHwI.Dispose();
			EZ5orVsx8g.Dispose();
			KA4o5eXiSc.Dispose();
		}
		base.Dispose(P_0);
	}

	static AppearanceSettingsPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		wt4ooqPFca = new Rectangle[4]
		{
			new Rectangle(6, 0, 290, 127),
			new Rectangle(302, 0, 166, 127),
			new Rectangle(474, 0, 176, 127),
			new Rectangle(656, 0, 297, 127)
		};
		XkwoMRR3ym = new string[4] { "应用字体", "控件色彩", "工具栏项", "全局设置" };
	}
}
