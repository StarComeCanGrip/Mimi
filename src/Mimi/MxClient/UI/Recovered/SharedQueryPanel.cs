using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Controls;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class SharedQueryPanel : ScalableFeaturePanel
{
	[CompilerGenerated]
	private sealed class CallbackScope15_0
	{
		public SharedQueryPanel dEX0YliuTu7;

		public Action<bool> SjB0YIMdbXy;

		static CallbackScope15_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public TextBox YEM0YqtTuIc;

		public string eAK0YvYRYXq;

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RunStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public SharedQueryPanel _003C_003E4__this;

		public SharedNumericEnum kind;

		private CancellationTokenSource _003Ctimeout_003E5__2;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			uint arg = 0u;
			int num = _003C_003E1__state;
			SharedQueryPanel sharedQueryPanel = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00f1;
				}
				if (!sharedQueryPanel.NGCyxvhg5fU)
				{
					sharedQueryPanel.NGCyxvhg5fU = true;
					goto IL_00f1;
				}
				sharedQueryPanel.WBCyHCkk3E1?.Invoke("查询助手：上一项仍在查询，请稍候");
				goto end_IL_0012;
				IL_0057:
				string text = null;
				if (!sharedQueryPanel.IsDisposed)
				{
					if (kind != 0)
					{
						sharedQueryPanel.FsMyxVZHdEG.Text = text.Replace("\r\n", "\n").Replace("\n", "\r\n");
					}
					else
					{
						ThemedMessageBox.KxVDa71I1h(sharedQueryPanel, text, "查询房间", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					sharedQueryPanel.WBCyHCkk3E1?.Invoke("查询助手：" + text.Split('\n')[0].TrimEnd('\r'));
				}
				goto end_IL_0012;
				IL_00f1:
				try
				{
					if (num == 0)
					{
						goto IL_01a3;
					}
					if (sharedQueryPanel.W1ryxnKNMtR())
					{
						arg = sharedQueryPanel.Target(kind);
						if (kind != 0)
						{
							sharedQueryPanel.FsMyxVZHdEG.Text = "正在查询…";
						}
						sharedQueryPanel.WBCyHCkk3E1?.Invoke("查询助手：正在查询…");
						_003Ctimeout_003E5__2 = new CancellationTokenSource(TimeSpan.FromSeconds(30.0));
						goto IL_01a3;
					}
					goto end_IL_00f1;
					IL_01a3:
					try
					{
						TaskAwaiter<string> awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(TaskAwaiter<string>);
							num = (_003C_003E1__state = -1);
						}
						else
						{
							awaiter = sharedQueryPanel.hrPyxF6e7le(kind, arg, _003Ctimeout_003E5__2.Token).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						awaiter.GetResult();
					}
					finally
					{
						if (num < 0 && _003Ctimeout_003E5__2 != null)
						{
							((IDisposable)_003Ctimeout_003E5__2).Dispose();
						}
					}
					_003Ctimeout_003E5__2 = null;
					goto IL_0057;
					end_IL_00f1:;
				}
				catch (OperationCanceledException)
				{
					goto IL_0057;
				}
				catch (Exception ex2)
				{
					_ = "查询出错：" + ex2.Message;
					goto IL_0057;
				}
				finally
				{
					if (num < 0)
					{
						sharedQueryPanel.NGCyxvhg5fU = false;
					}
				}
				end_IL_0012:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static RunStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Func<SharedNumericEnum, uint, CancellationToken, Task<string>> hrPyxF6e7le;

	private readonly Func<SharedNumericEnum, uint> W49yx7A2r0P;

	private readonly Func<bool> W1ryxnKNMtR;

	private readonly TextBox hsXyxayvoxS;

	private readonly TextBox Kn2yx3r4WSa;

	private readonly TextBox FsMyxVZHdEG;

	private readonly ThemedCheckBox pfXyxlYd79m;

	private bool XxfyxIo41aq;

	private bool HycyxWQ4WaG;

	private bool mxXyxqpb5ep;

	private bool NGCyxvhg5fU;

	private readonly Control[] gaXyxBIWkYZ;

	private readonly HuiyingSettingsPanel I2WyxjryPdo;

	private readonly OutlinedActionButton McRyxZdpUFc;

	private readonly OutlinedActionButton hf4yxUCPAdi;

	public SharedQueryPanel(Action<string>? status, Func<SharedNumericEnum, uint, CancellationToken, Task<string>> P_1, Func<SharedNumericEnum, uint> P_2, Action<bool> P_3, Action P_4, Func<bool> P_5, Action P_6, HuiyingSettingsPanel P_7)
		: base(status)
	{
		hsXyxayvoxS = pg0yx4I0Ke4("战绩默认本人", DpiTextMetrics.NGQyMGsQ7fy());
		Kn2yx3r4WSa = pg0yx4I0Ke4("排名反查用", DpiTextMetrics.NGQyMGsQ7fy());
		FsMyxVZHdEG = new TextBox();
		HycyxWQ4WaG = true;
		mxXyxqpb5ep = true;
		CallbackScope15_0 CS_0024_003C_003E8__locals19 = new CallbackScope15_0();
		CS_0024_003C_003E8__locals19.SjB0YIMdbXy = P_3;
		CS_0024_003C_003E8__locals19.dEX0YliuTu7 = this;
		hrPyxF6e7le = P_1;
		W49yx7A2r0P = P_2;
		W1ryxnKNMtR = P_5;
		gmvyHqreSFH(6, 80, "");
		pfXyxlYd79m = NkMyHBaHgte("共享数据", 10, 65, 72, P_4: false, delegate(bool on)
		{
			if (!CS_0024_003C_003E8__locals19.dEX0YliuTu7.XxfyxIo41aq)
			{
				CS_0024_003C_003E8__locals19.SjB0YIMdbXy(on);
			}
		}, "同意数据协议并开启后，向奶龙服务提交游戏资料和本人对局摘要。");
		qx8yHZetLKV("使用协议", 10, 100, 72, P_4);
		gmvyHqreSFH(92, 214, "信息查询");
		BnCyHvJeOAn("我的:", 100, 30, 36);
		if (Environment.GetEnvironmentVariable("TIANJI_MOTORCADE_UI") == "1")
		{
			qx8yHZetLKV("车队管理", 138, 30, 78, P_6, "查看本机窗口、队伍名单和对局考勤");
		}
		else
		{
			qx8yHZetLKV("查询积分", 138, 30, 78, null, "奶龙查询目前无需积分");
		}
		qx8yHZetLKV("天梯排行榜", 222, 30, 78, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.aP5yxeVlafv((SharedNumericEnum)3);
		}, "列出本机已缓存的官方天梯榜：前 20 名 + 我附近的名次段");
		BnCyHvJeOAn("通用:", 100, 65, 36);
		qx8yHZetLKV("查询房间", 138, 65, 78, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.aP5yxeVlafv((SharedNumericEnum)0);
		}, "查询官方房间目录和在线人数");
		qx8yHZetLKV("查询昵称", 222, 65, 78, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.aP5yxeVlafv((SharedNumericEnum)1);
		}, "按右边填写的 QQ 查询昵称");
		BnCyHvJeOAn("天梯:", 100, 100, 36);
		qx8yHZetLKV("排名反查", 138, 100, 78, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.aP5yxeVlafv((SharedNumericEnum)2);
		}, "按右边填写的名次查询天梯榜");
		qx8yHZetLKV("最近阵容", 222, 100, 78, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.aP5yxeVlafv((SharedNumericEnum)4);
		}, "按 QQ 查最近一次收录的出战阵容");
		gmvyHqreSFH(312, 104, "段位查询");
		JPTyHjyWmat("天梯当前", "rank", 320, 30, 90, P_5: true, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.mxXyxqpb5ep = true;
		});
		JPTyHjyWmat("系别最高", "rank", 320, 65, 90, P_5: false, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.mxXyxqpb5ep = false;
		});
		qx8yHZetLKV("立即查询", 320, 100, 88, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.aP5yxeVlafv(CS_0024_003C_003E8__locals19.dEX0YliuTu7.mxXyxqpb5ep ? ((SharedNumericEnum)5) : ((SharedNumericEnum)6));
		}, "按 QQ 查询天梯当前段位或系别最高段位");
		gmvyHqreSFH(422, 104, "战绩查询");
		JPTyHjyWmat("天梯总览", "record", 430, 30, 90, P_5: true, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.HycyxWQ4WaG = true;
		});
		JPTyHjyWmat("系别总览", "record", 430, 65, 90, P_5: false, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.HycyxWQ4WaG = false;
		});
		qx8yHZetLKV("立即查询", 430, 100, 88, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.aP5yxeVlafv(CS_0024_003C_003E8__locals19.dEX0YliuTu7.HycyxWQ4WaG ? ((SharedNumericEnum)7) : ((SharedNumericEnum)8));
		}, "按 QQ 查询奶龙收录的对局胜负、换宠和卡秒统计");
		gmvyHqreSFH(532, 421, "查询结果");
		BnCyHvJeOAn("QQ:", 640, 2, 26);
		hsXyxayvoxS.SetBounds(668, 3, 120, 20);
		hsXyxayvoxS.Font = q3SyHR9l8vm;
		hsXyxayvoxS.BorderStyle = BorderStyle.FixedSingle;
		hsXyxayvoxS.MaxLength = 10;
		base.Controls.Add(hsXyxayvoxS);
		BnCyHvJeOAn("名次", 800, 2, 38);
		Kn2yx3r4WSa.SetBounds(840, 3, 105, 20);
		Kn2yx3r4WSa.Font = q3SyHR9l8vm;
		Kn2yx3r4WSa.BorderStyle = BorderStyle.FixedSingle;
		Kn2yx3r4WSa.MaxLength = 5;
		base.Controls.Add(Kn2yx3r4WSa);
		FsMyxVZHdEG.SetBounds(540, 26, 405, 94);
		FsMyxVZHdEG.Multiline = true;
		FsMyxVZHdEG.ReadOnly = true;
		FsMyxVZHdEG.ScrollBars = ScrollBars.Vertical;
		FsMyxVZHdEG.BorderStyle = BorderStyle.None;
		FsMyxVZHdEG.BackColor = ClientThemeManager.XH1y0BxwOkV;
		FsMyxVZHdEG.Font = q3SyHR9l8vm;
		FsMyxVZHdEG.Text = "同意数据协议后可使用查询助手。\r\n开启「共享数据」才向奶龙提交游戏资料和本人对局摘要。";
		base.Controls.Add(FsMyxVZHdEG);
		gaXyxBIWkYZ = base.Controls.Cast<Control>().ToArray();
		McRyxZdpUFc = qx8yHZetLKV("★奶龙服务", 10, 6, 72, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.AtRyxipvefi(P_0: false);
		});
		hf4yxUCPAdi = qx8yHZetLKV("☆奶龙回影", 10, 35, 72, delegate
		{
			CS_0024_003C_003E8__locals19.dEX0YliuTu7.AtRyxipvefi(P_0: true);
		});
		McRyxZdpUFc.Font = (hf4yxUCPAdi.Font = q3SyHR9l8vm);
		I2WyxjryPdo = P_7;
		I2WyxjryPdo.Bounds = new Rectangle(92, 0, 861, 132);
		I2WyxjryPdo.Visible = false;
		base.Controls.Add(I2WyxjryPdo);
	}

	public void HOXyxdlSfMg(bool P_0, bool P_1, bool P_2)
	{
		XxfyxIo41aq = true;
		pfXyxlYd79m.Checked = P_0;
		XxfyxIo41aq = false;
		if (!P_1 || P_2)
		{
			FsMyxVZHdEG.Text = (P_1 ? "请选择要查询的项目。" : "请打开「使用协议」，同意后使用查询助手。");
		}
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW", ExactSpelling = true)]
	private static extern nint KjhyxYlArGq(nint P_0, uint P_1, nint P_2, string P_3);

	private static TextBox pg0yx4I0Ke4(string P_0, bool P_1)
	{
		CallbackScope18_0 CS_0024_003C_003E8__locals11 = new CallbackScope18_0();
		CS_0024_003C_003E8__locals11.eAK0YvYRYXq = P_0;
		CS_0024_003C_003E8__locals11.YEM0YqtTuIc = new TextBox
		{
			PlaceholderText = CS_0024_003C_003E8__locals11.eAK0YvYRYXq
		};
		if (P_1)
		{
			CS_0024_003C_003E8__locals11.YEM0YqtTuIc.AccessibleDescription = CS_0024_003C_003E8__locals11.eAK0YvYRYXq;
			CS_0024_003C_003E8__locals11.YEM0YqtTuIc.HandleCreated += delegate
			{
				CS_0024_003C_003E8__locals11.YEM0YqtTuIc.PlaceholderText = ((KjhyxYlArGq(CS_0024_003C_003E8__locals11.YEM0YqtTuIc.Handle, 5377u, 0, CS_0024_003C_003E8__locals11.eAK0YvYRYXq) != 0) ? string.Empty : CS_0024_003C_003E8__locals11.eAK0YvYRYXq);
			};
		}
		return CS_0024_003C_003E8__locals11.YEM0YqtTuIc;
	}

	private uint Target(SharedNumericEnum kind)
	{
		if ((kind == (SharedNumericEnum)0 || kind == (SharedNumericEnum)3) ? true : false)
		{
			return 0u;
		}
		string text = ((kind == (SharedNumericEnum)2) ? Kn2yx3r4WSa : hsXyxayvoxS).Text.Trim();
		if (text.Length == 0 && kind != (SharedNumericEnum)2)
		{
			return W49yx7A2r0P(kind);
		}
		if (uint.TryParse(text, out var result) && result != 0)
		{
			return result;
		}
		throw new InvalidOperationException((kind == (SharedNumericEnum)2) ? "请输入有效名次。" : "请输入有效 QQ 号。");
	}

	[AsyncStateMachine(typeof(RunStateMachine))]
	private void aP5yxeVlafv(SharedNumericEnum P_0)
	{
		RunStateMachine stateMachine = default(RunStateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.kind = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	internal void AtRyxipvefi(bool P_0)
	{
		Control[] array = gaXyxBIWkYZ;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Visible = !P_0;
		}
		I2WyxjryPdo.Visible = P_0;
		McRyxZdpUFc.Text = (P_0 ? "☆奶龙服务" : "★奶龙服务");
		hf4yxUCPAdi.Text = (P_0 ? "★奶龙回影" : "☆奶龙回影");
		if (P_0)
		{
			I2WyxjryPdo.BringToFront();
		}
		Invalidate();
	}

	static SharedQueryPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
