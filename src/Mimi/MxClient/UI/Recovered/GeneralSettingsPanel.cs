using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Net;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class GeneralSettingsPanel : UserControl
{
    internal Func<Task>? UpdateDatabase { get; set; }
	[CompilerGenerated]
	private sealed class CallbackScope44_0
	{
		public Action lMjHCZJ2GcE;

		public GeneralSettingsPanel FrIHCU47vhv;

		public Action<int> EQAHCmYuCt7;

		static CallbackScope44_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int iGLKM06BhMk;

			public AsyncVoidMethodBuilder R2jKMEel7wA;

			public CallbackScope45_0 n0dKMuO73HP;

			private TaskAwaiter bQTKMKro4TM;

			private void MoveNext()
			{
				int num = iGLKM06BhMk;
				CallbackScope45_0 callbackScope45_ = n0dKMuO73HP;
				try
				{
					if (num == 0)
					{
						goto IL_0051;
					}
					if (callbackScope45_.FHgHhSbwbPL.OLkMQJrQx2 != null)
					{
						callbackScope45_.p5iHh5u6Aih.Enabled = false;
						goto IL_0051;
					}
					goto end_IL_000e;
					IL_0051:
					try
					{
						TaskAwaiter awaiter;
						if (num == 0)
						{
							awaiter = bQTKMKro4TM;
							bQTKMKro4TM = default(TaskAwaiter);
							num = (iGLKM06BhMk = -1);
						}
						else
						{
							awaiter = callbackScope45_.FHgHhSbwbPL.OLkMQJrQx2().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (iGLKM06BhMk = 0);
								bQTKMKro4TM = awaiter;
								R2jKMEel7wA.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						awaiter.GetResult();
					}
					finally
					{
						if (num < 0 && !callbackScope45_.p5iHh5u6Aih.IsDisposed)
						{
							callbackScope45_.p5iHh5u6Aih.Enabled = true;
						}
					}
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					iGLKM06BhMk = -2;
					R2jKMEel7wA.SetException(exception);
					return;
				}
				iGLKM06BhMk = -2;
				R2jKMEel7wA.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				R2jKMEel7wA.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine2 : IAsyncStateMachine
		{
			public int aGQKMGpL6uc;

			public AsyncVoidMethodBuilder qe7KM6Aw9OH;

			public CallbackScope45_0 VKDKMoWnCWg;

			private TaskAwaiter eImKMMfytt7;

			private void MoveNext()
			{
				int num = aGQKMGpL6uc;
				CallbackScope45_0 callbackScope45_ = VKDKMoWnCWg;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						IWin32Window win32Window = callbackScope45_.FHgHhSbwbPL.FindForm();
						awaiter = DiagnosticExportDialog.AlLde3mvIH(win32Window ?? callbackScope45_.FHgHhSbwbPL).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							aGQKMGpL6uc = 0;
							eImKMMfytt7 = awaiter;
							qe7KM6Aw9OH.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = eImKMMfytt7;
						eImKMMfytt7 = default(TaskAwaiter);
						aGQKMGpL6uc = -1;
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					aGQKMGpL6uc = -2;
					qe7KM6Aw9OH.SetException(exception);
					return;
				}
				aGQKMGpL6uc = -2;
				qe7KM6Aw9OH.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				qe7KM6Aw9OH.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine2()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public GeneralSettingsPanel FHgHhSbwbPL;

		public ThemedNumericInput K3CHhxWV51u;

		public SegmentedChoiceControl HTnHhc4lcjf;

		public ToolTip s4JHhrwmCE7;

		public OutlinedActionButton p5iHh5u6Aih;

		static CallbackScope45_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public Action<bool> NFqHh8Rxkms;

		public ThemedCheckBox XDSHhO2Pe9h;

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public ThemedRadioButton kGAHhJtfKiG;

		public Action nsDHhd2Y3fd;

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_0
	{
		public Action<decimal> RsUHh4vRATD;

		public ThemedNumericInput fOvHhe33xNp;

		static CallbackScope56_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly string[] PS6MZeUeeh;

	private static readonly string[] yF8MUWecxt;

	private static readonly Rectangle[] fJgMmlJNOr;

	internal static readonly Color d2lMtNa4FV;

	private static readonly string[] dYQMwAe9O9;

	private readonly AppConfig jneMCcSVvf;

	private float rbRMhbDYlf;

	private readonly Action<string>? b8DMXf1aeX;

	private readonly Action<decimal>? mcxMRZ1Wpv;

	private readonly Func<Task>? OLkMQJrQx2;

	private ThemedNumericInput zYnMNiekKi;

	private SegmentedChoiceControl TOgM2S4MkN;

	private OutlinedActionButton Dt9M9Yc0OG;

	private bool QgwMkVx4EG;

	private bool Sm4MpArRbi;

	private bool QUvMs3npIM;

	[CompilerGenerated]
	private Action? F0kMTkNdaP;

	[CompilerGenerated]
	private Action? B2wMAc4Ppi;

	private readonly Font Ri4M1g4lSD;

	private readonly Font xl6MfsE2jR;

	private readonly Font p2iMzwJ867;

	private readonly Font Y7SSbiwLaS;

	private static readonly Color mXMSyHnKoe;

	private static readonly Color cVrSg9Y4E7;

	private static readonly Color JHvSHZwoSx;

	private static readonly Color eoMS0E5tk1;

	private ThemedCheckBox? fSKSEFgclD;

	public event Action? EEqMqRKGAM
	{
		[CompilerGenerated]
		add
		{
			Action action = F0kMTkNdaP;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref F0kMTkNdaP, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = F0kMTkNdaP;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref F0kMTkNdaP, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? TpVMjVQVKo
	{
		[CompilerGenerated]
		add
		{
			Action action = B2wMAc4Ppi;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref B2wMAc4Ppi, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = B2wMAc4Ppi;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref B2wMAc4Ppi, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	internal static int m0GMaLgDhT()
	{
		return ClientThemeManager.jxQy0F2LrfL();
	}

	[SpecialName]
	internal static int NbwMVxZGAl()
	{
		return ClientThemeManager.BXGy0nmx8wB();
	}

	internal static void X7PMoiSkSv(Graphics P_0, Rectangle P_1, int P_2, Color P_3, Color? P_4 = null)
	{
		SmoothingMode smoothingMode = P_0.SmoothingMode;
		P_0.SmoothingMode = SmoothingMode.AntiAlias;
		using (GraphicsPath path = ClientThemeManager.VCJy0O4OWI7(P_1, P_2))
		{
			if (P_4.HasValue)
			{
				Color valueOrDefault = P_4.GetValueOrDefault();
				if (ClientSkinPalette.HasSkin)
				{
					ClientSkinPalette.DrawSurface(P_0, P_1, ClientThemeManager.HW2yH1waNlv(valueOrDefault), P_2);
				}
				else
				{
					using SolidBrush brush = new SolidBrush(ClientThemeManager.HW2yH1waNlv(valueOrDefault));
					P_0.FillPath(brush, path);
				}
			}
			using Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(P_3));
			P_0.DrawPath(pen, path);
		}
		P_0.SmoothingMode = smoothingMode;
	}

	public void MrwMMfT3x0(float P_0)
	{
		rbRMhbDYlf = UiScaleManager.UMdyFOqwu84(P_0);
		UiScaleManager.mX9yFJiLYjF(this, rbRMhbDYlf);
		Invalidate();
	}

	public GeneralSettingsPanel(Action<string>? status = null, Action<decimal>? P_1 = null, Action<int>? P_2 = null, Action? P_3 = null, Func<Task>? repairGuide = null)
	{
		rbRMhbDYlf = 1f;
		Ri4M1g4lSD = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		xl6MfsE2jR = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f, FontStyle.Bold);
		p2iMzwJ867 = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);
		Y7SSbiwLaS = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f);
		CallbackScope44_0 CS_0024_003C_003E8__locals9 = new CallbackScope44_0();
		CS_0024_003C_003E8__locals9.lMjHCZJ2GcE = P_3;
		CS_0024_003C_003E8__locals9.EQAHCmYuCt7 = P_2;
		CS_0024_003C_003E8__locals9.FrIHCU47vhv = this;
		b8DMXf1aeX = status;
		mcxMRZ1Wpv = P_1;
		OLkMQJrQx2 = repairGuide;
		jneMCcSVvf = ApplicationStartup.GetConfig();
		GameData.EnsureInitialized();
		GameData.Changed += q8fMFEpjlf;
		base.AutoScaleMode = AutoScaleMode.None;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = Color.FromArgb(51, 51, 51);
		Font = Ri4M1g4lSD;
		Build();
		TOgM2S4MkN.Enabled = CS_0024_003C_003E8__locals9.EQAHCmYuCt7 != null;
		Dt9M9Yc0OG.Enabled = CS_0024_003C_003E8__locals9.lMjHCZJ2GcE != null;
		Dt9M9Yc0OG.Click += delegate
		{
			CS_0024_003C_003E8__locals9.lMjHCZJ2GcE?.Invoke();
		};
		TOgM2S4MkN.vbwxG0FwjO += delegate
		{
			if (!CS_0024_003C_003E8__locals9.FrIHCU47vhv.QgwMkVx4EG)
			{
				CS_0024_003C_003E8__locals9.EQAHCmYuCt7?.Invoke(CS_0024_003C_003E8__locals9.FrIHCU47vhv.TOgM2S4MkN.p7kx0U7AgR() switch
				{
					2 => 60, 
					1 => 48, 
					_ => 24, 
				});
			}
		};
	}

	private void Build()
	{
		var updateDatabase = zYnMYMUZO9("更新数据库", 214, 2, 92, P_4: false);
		updateDatabase.Name = "UpdateDatabaseButton";
		updateDatabase.AccessibleDescription = "下载官方最新数据库到程序旁的 data 文件夹，并备份旧数据。";
		updateDatabase.Click += async (_, _) =>
		{
			if (UpdateDatabase == null) return;
			updateDatabase.Enabled = false;
			updateDatabase.Text = "更新中…";
			try { await UpdateDatabase(); }
			finally
			{
				if (!updateDatabase.IsDisposed)
				{
					updateDatabase.Enabled = true;
					updateDatabase.Text = "更新数据库";
				}
			}
		};
		CallbackScope45_0 CS_0024_003C_003E8__locals76 = new CallbackScope45_0();
		CS_0024_003C_003E8__locals76.FHgHhSbwbPL = this;
		rdbML9inSb("自动优化", 74, 30, 80, jneMCcSVvf.IsAutoManagement, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.IsAutoManagement = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		p6oMJCtLND(158, 30, 68, 0m, 4096m, 100m, jneMCcSVvf.IdealWorkingSize, 0, ">", "MB", P_10: false, delegate(decimal v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.IdealWorkingSize = (int)v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		p6oMJCtLND(240, 30, 62, 0m, 3599m, 1m, Math.Clamp(jneMCcSVvf.OptimizationCycle / 1000, 0, 3599), 0, "", "", P_10: true, delegate(decimal v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.OptimizationCycle = (int)v * 1000;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		rdbML9inSb("快速提示", 74, 65, 80, jneMCcSVvf.IsQuickTooltip, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.IsQuickTooltip = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CdBM8CH3q7("默认", "theater", 74, 100, 46, jneMCcSVvf.TheaterMode == 0, delegate
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.TheaterMode = 0;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CdBM8CH3q7("就地", "theater", 122, 100, 46, jneMCcSVvf.TheaterMode == 1, delegate
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.TheaterMode = 1;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CdBM8CH3q7("自选", "theater", 170, 100, 46, jneMCcSVvf.TheaterMode == 2, delegate
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.TheaterMode = 2;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CS_0024_003C_003E8__locals76.K3CHhxWV51u = p6oMJCtLND(240, 100, 62, 0m, 9999m, 1m, Math.Floor((decimal)jneMCcSVvf.TheaterScene), 0, "", M4CMOUnYov(), P_10: false, delegate(decimal v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.TheaterScene = (double)v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CS_0024_003C_003E8__locals76.K3CHhxWV51u.cIbSXhjaCr += delegate
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.WtkMDhYoaa(CS_0024_003C_003E8__locals76.K3CHhxWV51u);
		};
		zYnMNiekKi = p6oMJCtLND(396, 24, 72, 1m, 4m, 0.10m, jneMCcSVvf.SpeedFactor, 2, "", "x", P_10: false, delegate(decimal v)
		{
			if (!CS_0024_003C_003E8__locals76.FHgHhSbwbPL.Sm4MpArRbi)
			{
				CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.SpeedFactor = v;
				CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
				CS_0024_003C_003E8__locals76.FHgHhSbwbPL.mcxMRZ1Wpv?.Invoke(v);
			}
		});
		zYnMNiekKi.AccessibleName = "游戏变速";
		rdbML9inSb("仅回放时", 375, 1, 77, jneMCcSVvf.ReplayOnly, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.ReplayOnly = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CS_0024_003C_003E8__locals76.HTnHhc4lcjf = DFxMdx7Noy(396, 50, 72, new string[3] { "低品质", "中品质", "高品质" }, dGnMxEBT6o());
		CS_0024_003C_003E8__locals76.HTnHhc4lcjf.vbwxG0FwjO += delegate
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.DefaultQuality = TheaterPolicy.QualityValue(CS_0024_003C_003E8__locals76.HTnHhc4lcjf.p7kx0U7AgR());
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		};
		rdbML9inSb("战斗降质", 470, 50, 70, jneMCcSVvf.BattleLowerQuality, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.BattleLowerQuality = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CdBM8CH3q7("标准", "render", 386, 76, 50, jneMCcSVvf.FrameRateMode == 0, delegate
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.FrameRateMode = 0;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CdBM8CH3q7("丝滑", "render", 440, 76, 50, jneMCcSVvf.FrameRateMode == 1, delegate
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.FrameRateMode = 1;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		CdBM8CH3q7("极限", "render", 492, 76, 48, jneMCcSVvf.FrameRateMode == 2, delegate
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.FrameRateMode = 2;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		TOgM2S4MkN = DFxMdx7Noy(326, 102, 108, PS6MZeUeeh, 0);
		TOgM2S4MkN.AccessibleName = "目标帧率";
		Dt9M9Yc0OG = zYnMYMUZO9("画面设置…", 444, 102, 90, P_4: false);
		rdbML9inSb("对战模式", 560, 30, 76, jneMCcSVvf.IsCombatMode, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.IsCombatMode = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		rdbML9inSb("简洁模式", 560, 65, 76, jneMCcSVvf.ConciseState != 0, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.ConciseState = (v ? 1 : 0);
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		ThemedCheckBox themedCheckBox = rdbML9inSb("极限流畅", 560, 100, 76, jneMCcSVvf.ExtremeSmooth, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.ExtremeSmooth = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		themedCheckBox.AccessibleDescription = "默认驻留大剧院，使用163背景和原版游戏图标；保留乐园，切换在对局和战前操作结束后生效。";
		CS_0024_003C_003E8__locals76.s4JHhrwmCE7 = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		CS_0024_003C_003E8__locals76.s4JHhrwmCE7.SetToolTip(themedCheckBox, "默认驻留大剧院，使用163背景和原版图标；保留乐园培养，空闲时重载生效。");
		base.Disposed += delegate
		{
			CS_0024_003C_003E8__locals76.s4JHhrwmCE7.Dispose();
		};
		rdbML9inSb("奶龙聊天", 659, 100, 72, jneMCcSVvf.MimiChatEnabled, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.MimiChatEnabled = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.B2wMAc4Ppi?.Invoke();
		});
		fSKSEFgclD = rdbML9inSb("平行视界", 659, 30, 72, jneMCcSVvf.ParallelView, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.ParallelView = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		rdbML9inSb("误点保护", 737, 30, 72, jneMCcSVvf.MisclickGuard, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.MisclickGuard = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		rdbML9inSb("屏蔽报错", 659, 65, 72, jneMCcSVvf.SuppressErrors, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.SuppressErrors = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		rdbML9inSb("进图加速", 737, 65, 72, jneMCcSVvf.ResPrefetch, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.ResPrefetch = v;
			ResPrefetch.Enabled = v && Environment.GetEnvironmentVariable("TIANJI_RES_PREFETCH") != "0";
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.b8DMXf1aeX?.Invoke(v ? "进图加速：已开启（进图/切图时把资源缓存改成不过期）" : "进图加速：已关闭（已写入的缓存条目可点「删除资源」清掉）");
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		rdbML9inSb("缩放兼容", 737, 100, 82, jneMCcSVvf.UiAutoScale, delegate(bool v)
		{
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.UiAutoScale = v;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.jneMCcSVvf.UiScale = 0.0;
			CS_0024_003C_003E8__locals76.FHgHhSbwbPL.ECJM59AuPe();
		});
		zYnMYMUZO9("常见问题", 840, 22, 100, P_4: false).Click += delegate
		{
			ThemedMessageBox.KxVDa71I1h(CS_0024_003C_003E8__locals76.FHgHhSbwbPL, "常见问题：\n· 卡密在启动器输入，验证后进入登录页。\n· 计数助手需要先进入战斗，再右键切换对方/我方。\n· 字发糊：勾选「缩放兼容」后重启；勾选后若显示异常，取消勾选再重启即恢复原样。", "奶龙微端 · 常见问题", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		};
		CS_0024_003C_003E8__locals76.p5iHh5u6Aih = zYnMYMUZO9("一键修复", 840, 48, 100, P_4: false);
		CS_0024_003C_003E8__locals76.p5iHh5u6Aih.AccessibleName = "一键修复旧版指南缓存";
		CS_0024_003C_003E8__locals76.p5iHh5u6Aih.AccessibleDescription = "无需登录，定向清理已知旧版指南坏缓存；未知或占用内容保留，不清账号、其他辅助目录或设置。仅确认当前游戏空闲时重新载入。";
		CS_0024_003C_003E8__locals76.p5iHh5u6Aih.Enabled = OLkMQJrQx2 != null;
		CS_0024_003C_003E8__locals76.p5iHh5u6Aih.Click += [AsyncStateMachine(typeof(CallbackScope45_0.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope45_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope45_0.AsyncCallbackStateMachine);
			stateMachine.R2jKMEel7wA = AsyncVoidMethodBuilder.Create();
			stateMachine.n0dKMuO73HP = CS_0024_003C_003E8__locals76;
			stateMachine.iGLKM06BhMk = -1;
			stateMachine.R2jKMEel7wA.Start(ref stateMachine);
		};
		zYnMYMUZO9("导出诊断", 840, 74, 100, P_4: false).Click += [AsyncStateMachine(typeof(CallbackScope45_0.AsyncCallbackStateMachine2))] (object? _, EventArgs _) =>
		{
			CallbackScope45_0.AsyncCallbackStateMachine2 stateMachine = default(CallbackScope45_0.AsyncCallbackStateMachine2);
			stateMachine.qe7KM6Aw9OH = AsyncVoidMethodBuilder.Create();
			stateMachine.VKDKMoWnCWg = CS_0024_003C_003E8__locals76;
			stateMachine.aGQKMGpL6uc = -1;
			stateMachine.qe7KM6Aw9OH.Start(ref stateMachine);
		};
		zYnMYMUZO9("删除资源", 840, 100, 100, P_4: false).Click += delegate
		{
			if (ThemedMessageBox.KxVDa71I1h(CS_0024_003C_003E8__locals76.FHgHhSbwbPL, "删除本地缓存资源？\n（不会删除账号与卡密）", "奶龙微端 · 删除资源", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
			{
				CleanReport r = AssetCleaner.CleanDefault();
				int num = ResPrefetch.ClearInjected();
				CS_0024_003C_003E8__locals76.FHgHhSbwbPL.b8DMXf1aeX?.Invoke(CleanPolicy.Describe(r) + ((num > 0) ? (" · 缓存条目 " + num + " 条") : ""));
			}
		};
	}

	public void mvEMSPlHYs(bool P_0)
	{
		if (fSKSEFgclD != null && fSKSEFgclD.Checked != P_0)
		{
			fSKSEFgclD.Checked = P_0;
		}
	}

	private int dGnMxEBT6o()
	{
		return TheaterPolicy.QualityIndex(jneMCcSVvf.DefaultQuality);
	}

	public void exPMcIjSgA(bool P_0)
	{
		int num = PlaybackPolicy.EffectivePresentationRate(jneMCcSVvf.GamePresentationRate, P_0);
		QgwMkVx4EG = true;
		TOgM2S4MkN.ESDxghVBLH(P_0 ? yF8MUWecxt : PS6MZeUeeh);
		SegmentedChoiceControl tOgM2S4MkN = TOgM2S4MkN;
		tOgM2S4MkN.mLcxEkJ8QI(num switch
		{
			60 => 2, 
			48 => 1, 
			_ => 0, 
		});
		QgwMkVx4EG = false;
		TOgM2S4MkN.Invalidate();
	}

	public void r1TMrcO819(bool P_0, bool P_1 = false)
	{
		bool flag = !P_0 || P_1;
		if (QUvMs3npIM != P_0 || zYnMNiekKi.Enabled != flag || !(zYnMNiekKi.QHySjGwhs1() == jneMCcSVvf.SpeedFactor))
		{
			QUvMs3npIM = P_0;
			Sm4MpArRbi = true;
			try
			{
				zYnMNiekKi.onWSZcta77(jneMCcSVvf.SpeedFactor);
			}
			finally
			{
				Sm4MpArRbi = false;
			}
			zYnMNiekKi.Enabled = flag;
			zYnMNiekKi.Visible = flag;
			Invalidate();
		}
	}

	private void ECJM59AuPe()
	{
		jneMCcSVvf.Save();
		F0kMTkNdaP?.Invoke();
	}

	private ThemedCheckBox rdbML9inSb(string P_0, int P_1, int P_2, int P_3, bool P_4, Action<bool> P_5)
	{
		CallbackScope52_0 CS_0024_003C_003E8__locals7 = new CallbackScope52_0();
		CS_0024_003C_003E8__locals7.NFqHh8Rxkms = P_5;
		CS_0024_003C_003E8__locals7.XDSHhO2Pe9h = new ThemedCheckBox
		{
			Text = P_0,
			Left = P_1,
			Top = P_2,
			Width = P_3,
			Height = 22,
			Checked = P_4,
			Font = Ri4M1g4lSD
		};
		CS_0024_003C_003E8__locals7.XDSHhO2Pe9h.CheckedChanged += delegate
		{
			CS_0024_003C_003E8__locals7.NFqHh8Rxkms(CS_0024_003C_003E8__locals7.XDSHhO2Pe9h.Checked);
		};
		base.Controls.Add(CS_0024_003C_003E8__locals7.XDSHhO2Pe9h);
		return CS_0024_003C_003E8__locals7.XDSHhO2Pe9h;
	}

	private ThemedRadioButton CdBM8CH3q7(string P_0, string P_1, int P_2, int P_3, int P_4, bool P_5, Action P_6)
	{
		CallbackScope53_0 CS_0024_003C_003E8__locals7 = new CallbackScope53_0();
		CS_0024_003C_003E8__locals7.nsDHhd2Y3fd = P_6;
		CS_0024_003C_003E8__locals7.kGAHhJtfKiG = new ThemedRadioButton
		{
			Text = P_0,
			FiGSSAGpFi = P_1,
			Left = P_2,
			Top = P_3,
			Width = P_4,
			Height = 22,
			Checked = P_5,
			Font = Ri4M1g4lSD
		};
		CS_0024_003C_003E8__locals7.kGAHhJtfKiG.CheckedChanged += delegate
		{
			if (CS_0024_003C_003E8__locals7.kGAHhJtfKiG.Checked)
			{
				CS_0024_003C_003E8__locals7.nsDHhd2Y3fd();
			}
		};
		base.Controls.Add(CS_0024_003C_003E8__locals7.kGAHhJtfKiG);
		return CS_0024_003C_003E8__locals7.kGAHhJtfKiG;
	}

	private string M4CMOUnYov()
	{
		if (jneMCcSVvf.TheaterSceneVer <= 0)
		{
			return "";
		}
		return " v" + jneMCcSVvf.TheaterSceneVer;
	}

	private void WtkMDhYoaa(ThemedNumericInput P_0)
	{
		using TheaterBackgroundForm theaterBackgroundForm = new TheaterBackgroundForm((int)Math.Floor(jneMCcSVvf.TheaterScene), jneMCcSVvf.TheaterSceneVer);
		UiScaleManager.GSPyFdn57jA(theaterBackgroundForm, rbRMhbDYlf);
		if (theaterBackgroundForm.ShowDialog(FindForm()) == DialogResult.OK)
		{
			jneMCcSVvf.TheaterScene = theaterBackgroundForm.v3GxLdW9QS();
			jneMCcSVvf.TheaterSceneVer = theaterBackgroundForm.lCbxDk40rL();
			ECJM59AuPe();
			P_0.mWoSIOJAef(M4CMOUnYov());
			P_0.onWSZcta77(theaterBackgroundForm.v3GxLdW9QS());
			P_0.Invalidate();
			int num = ((theaterBackgroundForm.lCbxDk40rL() > 0) ? theaterBackgroundForm.lCbxDk40rL() : SceneCatalog.VerOf(theaterBackgroundForm.v3GxLdW9QS()));
			b8DMXf1aeX?.Invoke($"剧院背景：{theaterBackgroundForm.v3GxLdW9QS()} {SceneCatalog.NameOf(theaterBackgroundForm.v3GxLdW9QS(), num)}（" + ((num > 1) ? $"/res/scene/{theaterBackgroundForm.v3GxLdW9QS()}.{num}/" : $"/res/scene/{theaterBackgroundForm.v3GxLdW9QS()}/") + "）");
		}
	}

	private ThemedNumericInput p6oMJCtLND(int P_0, int P_1, int P_2, decimal P_3, decimal P_4, decimal P_5, decimal P_6, int P_7, string P_8, string P_9, bool P_10, Action<decimal> P_11)
	{
		CallbackScope56_0 CS_0024_003C_003E8__locals8 = new CallbackScope56_0();
		CS_0024_003C_003E8__locals8.RsUHh4vRATD = P_11;
		ThemedNumericInput themedNumericInput = new ThemedNumericInput();
		themedNumericInput.Left = P_0;
		themedNumericInput.Top = P_1;
		themedNumericInput.Width = P_2;
		themedNumericInput.Height = 22;
		themedNumericInput.Font = Ri4M1g4lSD;
		themedNumericInput.VCkSOcY7aV(P_3);
		themedNumericInput.ROJSdpQQ44(P_4);
		themedNumericInput.zKBSe7hT3S(P_5);
		themedNumericInput.PYhS7L8pZl(P_7);
		themedNumericInput.ygCS3OA3jK(P_8);
		themedNumericInput.mWoSIOJAef(P_9);
		themedNumericInput.BsKSvAjW9H(P_10);
		CS_0024_003C_003E8__locals8.fOvHhe33xNp = themedNumericInput;
		CS_0024_003C_003E8__locals8.fOvHhe33xNp.onWSZcta77(Math.Clamp(P_6, P_3, P_4));
		CS_0024_003C_003E8__locals8.fOvHhe33xNp.rcRSwSAfut += delegate
		{
			CS_0024_003C_003E8__locals8.RsUHh4vRATD(CS_0024_003C_003E8__locals8.fOvHhe33xNp.QHySjGwhs1());
		};
		base.Controls.Add(CS_0024_003C_003E8__locals8.fOvHhe33xNp);
		return CS_0024_003C_003E8__locals8.fOvHhe33xNp;
	}

	private SegmentedChoiceControl DFxMdx7Noy(int P_0, int P_1, int P_2, string[] P_3, int P_4)
	{
		SegmentedChoiceControl segmentedChoiceControl = new SegmentedChoiceControl();
		segmentedChoiceControl.Left = P_0;
		segmentedChoiceControl.Top = P_1;
		segmentedChoiceControl.Width = P_2;
		segmentedChoiceControl.Height = 22;
		segmentedChoiceControl.Font = Ri4M1g4lSD;
		segmentedChoiceControl.ESDxghVBLH(P_3);
		SegmentedChoiceControl segmentedChoiceControl2 = segmentedChoiceControl;
		segmentedChoiceControl2.mLcxEkJ8QI(Math.Clamp(P_4, 0, P_3.Length - 1));
		base.Controls.Add(segmentedChoiceControl2);
		return segmentedChoiceControl2;
	}

	private OutlinedActionButton zYnMYMUZO9(string P_0, int P_1, int P_2, int P_3, bool P_4)
	{
		OutlinedActionButton outlinedActionButton = new OutlinedActionButton
		{
			Text = P_0,
			Left = P_1,
			Top = P_2,
			Width = P_3,
			Height = 22,
			Font = Ri4M1g4lSD,
			Enabled = !P_4,
			Cursor = (P_4 ? Cursors.Default : Cursors.Hand)
		};
		base.Controls.Add(outlinedActionButton);
		return outlinedActionButton;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		GraphicsState gstate = graphics.Save();
		if (Math.Abs(rbRMhbDYlf - 1f) >= 0.001f)
		{
			graphics.ScaleTransform(rbRMhbDYlf, rbRMhbDYlf);
		}
		try
		{
			graphics.Clear(ClientThemeManager.HW2yH1waNlv(BackColor));
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawBackground(graphics, new Rectangle(0, 0, (int)Math.Ceiling((float)base.ClientSize.Width / rbRMhbDYlf), (int)Math.Ceiling((float)base.ClientSize.Height / rbRMhbDYlf)));
			}
			graphics.SmoothingMode = SmoothingMode.None;
			for (int i = 0; i < fJgMmlJNOr.Length; i++)
			{
				Rectangle rectangle = fJgMmlJNOr[i];
				if (ClientSkinPalette.HasSkin)
				{
					ClientSkinPalette.DrawSurface(graphics, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height), ClientSkinPalette.Panel, m0GMaLgDhT());
				}
				X7PMoiSkSv(graphics, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height), m0GMaLgDhT(), d2lMtNa4FV);
				vcgM4tbqQ7(graphics, dYQMwAe9O9[i], xl6MfsE2jR, new Rectangle(rectangle.X + 4, rectangle.Y + 2, rectangle.Width - 8, 18), Color.FromArgb(51, 51, 51));
			}
			Qp5M7Omvfj(graphics, "内存管理:", 13, 33);
			Qp5M7Omvfj(graphics, "游戏数据:", 13, 68);
			Qp5M7Omvfj(graphics, "剧院背景:", 13, 103);
			Qp5M7Omvfj(graphics, "游戏变速:", 326, 27);
			if (QUvMs3npIM)
			{
				if (!zYnMNiekKi.Enabled)
				{
					Qp5M7Omvfj(graphics, "未接通", 396, 27);
				}
				Qp5M7Omvfj(graphics, "战斗中", 476, 27);
			}
			Qp5M7Omvfj(graphics, "默认画质:", 326, 53);
			Qp5M7Omvfj(graphics, "渲染策略:", 326, 79);
			jGNMe8r5pU(graphics);
		}
		finally
		{
			graphics.Restore(gstate);
		}
	}

	private void vcgM4tbqQ7(Graphics P_0, string P_1, Font P_2, Rectangle P_3, Color P_4)
	{
		if (Math.Abs(rbRMhbDYlf - 1f) < 0.001f)
		{
			DpiTextMetrics.erUyMgry6Mk(P_0, P_1, P_2, P_3, ClientThemeManager.vE9yHfQ4kRh(P_4), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
			return;
		}
		using Font p_ = new Font(P_2.FontFamily, P_2.Size * rbRMhbDYlf, P_2.Style, P_2.Unit);
		Rectangle p_2 = new Rectangle((int)Math.Round((float)P_3.X * rbRMhbDYlf), (int)Math.Round((float)P_3.Y * rbRMhbDYlf), (int)Math.Round((float)P_3.Width * rbRMhbDYlf), (int)Math.Round((float)P_3.Height * rbRMhbDYlf));
		DpiTextMetrics.erUyMgry6Mk(P_0, P_1, p_, p_2, ClientThemeManager.vE9yHfQ4kRh(P_4), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
	}

	private void jGNMe8r5pU(Graphics P_0)
	{
		vcgM4tbqQ7(P_0, GameData.BaseShort, p2iMzwJ867, new Rectangle(158, 67, 150, 18), GameData.Ready ? mXMSyHnKoe : cVrSg9Y4E7);
		string updateNote = GameData.UpdateNote;
		if (!string.IsNullOrWhiteSpace(updateNote))
		{
			var (p_, p_2) = UqbMi7Fh8f(updateNote);
			vcgM4tbqQ7(P_0, p_, Y7SSbiwLaS, new Rectangle(158, 86, 150, 15), p_2);
		}
	}

	private static (string, Color) UqbMi7Fh8f(string P_0)
	{
		bool flag = bncMnfnOFp(P_0, "数据待重启");
		bool flag2 = bncMnfnOFp(P_0, "离线");
		bool flag3 = bncMnfnOFp(P_0, "更新失败");
		if (!bncMnfnOFp(P_0, "请更新奶龙"))
		{
			if (!flag || !(flag2 || flag3))
			{
				if (flag)
				{
					return ("新数据已下载 · 重启后生效", JHvSHZwoSx);
				}
				if (flag3)
				{
					return ("更新失败 · 沿用旧数据", eoMS0E5tk1);
				}
				if (flag2)
				{
					return ("离线 · 沿用旧数据", eoMS0E5tk1);
				}
				return (P_0, eoMS0E5tk1);
			}
			return ((flag3 ? "更新失败" : "离线") + " · 新数据待重启", eoMS0E5tk1);
		}
		return ("数据版本不兼容 · 请更新奶龙", cVrSg9Y4E7);
	}

	private void q8fMFEpjlf()
	{
		if (base.IsDisposed || base.Disposing)
		{
			return;
		}
		if (base.IsHandleCreated && base.InvokeRequired)
		{
			try
			{
				BeginInvoke(q8fMFEpjlf);
				return;
			}
			catch (InvalidOperationException)
			{
				return;
			}
		}
		Invalidate(new Rectangle(0, 65, fJgMmlJNOr[0].Width, 35));
	}

	private void Qp5M7Omvfj(Graphics P_0, string P_1, int P_2, int P_3)
	{
		vcgM4tbqQ7(P_0, P_1, Ri4M1g4lSD, new Rectangle(P_2, P_3, 120, 18), Color.FromArgb(51, 51, 51));
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			GameData.Changed -= q8fMFEpjlf;
			Ri4M1g4lSD.Dispose();
			xl6MfsE2jR.Dispose();
			p2iMzwJ867.Dispose();
			Y7SSbiwLaS.Dispose();
		}
		base.Dispose(P_0);
	}

	static GeneralSettingsPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		PS6MZeUeeh = new string[1] { "24 帧 · 原画" };
		yF8MUWecxt = new string[3] { "24 帧 · 原画", "48 帧", "60 帧" };
		fJgMmlJNOr = new Rectangle[5]
		{
			new Rectangle(6, 0, 305, 127),
			new Rectangle(317, 0, 228, 127),
			new Rectangle(551, 0, 93, 127),
			new Rectangle(650, 0, 171, 127),
			new Rectangle(827, 0, 126, 127)
		};
		d2lMtNa4FV = Color.FromArgb(220, 220, 220);
		dYQMwAe9O9 = new string[5] { "游戏选项", "播放控制", "模式选择", "微端设置", "其它操作" };
		mXMSyHnKoe = Color.FromArgb(46, 158, 79);
		cVrSg9Y4E7 = Color.FromArgb(192, 57, 43);
		JHvSHZwoSx = Color.FromArgb(10, 132, 255);
		eoMS0E5tk1 = Color.FromArgb(178, 106, 0);
	}

	[CompilerGenerated]
	internal static bool bncMnfnOFp(string P_0, string P_1)
	{
		return P_0.Contains(P_1, StringComparison.Ordinal);
	}
}
