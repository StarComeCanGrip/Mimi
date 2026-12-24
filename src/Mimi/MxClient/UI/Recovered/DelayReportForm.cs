using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Diag;
using MxClient.UI.Controls;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class DelayReportForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope0_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int tobKLzemAX9;

			public AsyncVoidMethodBuilder KChK8b6xA8P;

			public CallbackScope0_0 hS4K8yyQJZk;

			private TaskAwaiter xUSK8gZqryU;

			private void MoveNext()
			{
				int num = tobKLzemAX9;
				CallbackScope0_0 callbackScope0_ = hS4K8yyQJZk;
				try
				{
					TaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = xUSK8gZqryU;
						xUSK8gZqryU = default(TaskAwaiter);
						tobKLzemAX9 = -1;
					}
					else
					{
						awaiter = DiagnosticExportDialog.AlLde3mvIH(callbackScope0_.A7s0FdJN8Aa).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							tobKLzemAX9 = 0;
							xUSK8gZqryU = awaiter;
							KChK8b6xA8P.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					tobKLzemAX9 = -2;
					KChK8b6xA8P.SetException(exception);
					return;
				}
				tobKLzemAX9 = -2;
				KChK8b6xA8P.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				KChK8b6xA8P.SetStateMachine(P_0);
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

		public DelayReportForm A7s0FdJN8Aa;

		public DelayReport[] EbL0FYp42nC;

		public Func<DelayReport, Task<SharedNumericEnum>> qmw0F4419a1;

		static CallbackScope0_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope0_1
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int PguK80Pb7VN;

			public AsyncVoidMethodBuilder sbcK8E4g4U8;

			public CallbackScope0_1 RNeK8uxk1Lh;

			private DelayReport lDPK8KYXYgQ;

			private TaskAwaiter<SharedNumericEnum> Bt7K8PM2yvO;

			private void MoveNext()
			{
				int num = PguK80Pb7VN;
				CallbackScope0_1 callbackScope0_ = RNeK8uxk1Lh;
				try
				{
					TaskAwaiter<SharedNumericEnum> awaiter;
					if (num == 0)
					{
						awaiter = Bt7K8PM2yvO;
						Bt7K8PM2yvO = default(TaskAwaiter<SharedNumericEnum>);
						PguK80Pb7VN = -1;
						goto IL_01a9;
					}
					if (callbackScope0_.uM60FVkQ16U.SelectedIndex >= 0 && callbackScope0_.uM60FVkQ16U.SelectedIndex < callbackScope0_.gGj0FWhYUpo.EbL0FYp42nC.Length)
					{
						lDPK8KYXYgQ = callbackScope0_.gGj0FWhYUpo.EbL0FYp42nC[callbackScope0_.uM60FVkQ16U.SelectedIndex];
						string p_ = $"将对手 QQ {lDPK8KYXYgQ.ULlgrXDy1pB()} 和本局检测到的 {lDPK8KYXYgQ.ODVgr9Ci6Io()} 次卡秒提交给奶龙，确认举报？";
						if (ThemedMessageBox.KxVDa71I1h(callbackScope0_.gGj0FWhYUpo.A7s0FdJN8Aa, p_, "举报卡秒", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
						{
							callbackScope0_.YGP0F3p10jn.Enabled = false;
							callbackScope0_.uM60FVkQ16U.Enabled = false;
							callbackScope0_.L0x0Fn2Ubs0.Text = "正在提交举报…";
							awaiter = callbackScope0_.gGj0FWhYUpo.qmw0F4419a1(lDPK8KYXYgQ).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								PguK80Pb7VN = 0;
								Bt7K8PM2yvO = awaiter;
								sbcK8E4g4U8.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_01a9;
						}
					}
					goto end_IL_0016;
					IL_01a9:
					SharedNumericEnum result = awaiter.GetResult();
					if (!callbackScope0_.gGj0FWhYUpo.A7s0FdJN8Aa.IsDisposed)
					{
						callbackScope0_.uM60FVkQ16U.Enabled = true;
						if (result != 0)
						{
							callbackScope0_.qGc0Flj5EJO.Add(lDPK8KYXYgQ.ULlgrXDy1pB());
						}
						callbackScope0_.YGP0F3p10jn.Enabled = result == (SharedNumericEnum)0;
						Label label = callbackScope0_.L0x0Fn2Ubs0;
						label.Text = result switch
						{
							(SharedNumericEnum)2 => "你已举报过该玩家，本次没有重复计票。", 
							(SharedNumericEnum)1 => "举报已提交。", 
							_ => "举报提交失败，请稍后再试。", 
						};
					}
					end_IL_0016:;
				}
				catch (Exception exception)
				{
					PguK80Pb7VN = -2;
					lDPK8KYXYgQ = null;
					sbcK8E4g4U8.SetException(exception);
					return;
				}
				PguK80Pb7VN = -2;
				lDPK8KYXYgQ = null;
				sbcK8E4g4U8.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				sbcK8E4g4U8.SetStateMachine(P_0);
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

		public TextBox wIX0F7ZmhQv;

		public Label L0x0Fn2Ubs0;

		public Button K4r0Faaj09u;

		public Button YGP0F3p10jn;

		public ComboBox uM60FVkQ16U;

		public HashSet<uint> qGc0Flj5EJO;

		public string[] BFL0FInEmrm;

		public CallbackScope0_0 gGj0FWhYUpo;

		static CallbackScope0_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public DelayReportForm(DelayReport[] P_0, Func<DelayReport, Task<SharedNumericEnum>> P_1)
	{
		CallbackScope0_0 callbackScope0_ = new CallbackScope0_0();
		callbackScope0_.EbL0FYp42nC = P_0;
		callbackScope0_.qmw0F4419a1 = P_1;
		callbackScope0_.A7s0FdJN8Aa = this;
		CallbackScope0_1 CS_0024_003C_003E8__locals47 = new CallbackScope0_1();
		CS_0024_003C_003E8__locals47.gGj0FWhYUpo = callbackScope0_;
		Text = "举报反馈";
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(540, 370);
		MinimumSize = new Size(420, 300);
		base.AutoScaleMode = AutoScaleMode.Font;
		Font = ClientThemeManager.xkcyEbAWtZs;
		base.ShowInTaskbar = false;
		BufferedTableLayoutPanel bufferedTableLayoutPanel = new BufferedTableLayoutPanel
		{
			Dock = DockStyle.Fill,
			ColumnCount = 1,
			RowCount = 5,
			Padding = new Padding(12)
		};
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		Label control = new Label
		{
			AutoSize = true,
			MaximumSize = new Size(480, 0),
			Text = "单局检测到超过 10 次卡秒，结算后可举报。两位不同举报者提交后，对手会进入共享屏蔽名单。"
		};
		CS_0024_003C_003E8__locals47.uM60FVkQ16U = new ComboBox
		{
			Dock = DockStyle.Top,
			DropDownStyle = ComboBoxStyle.DropDownList,
			AccessibleName = "选择举报记录"
		};
		CS_0024_003C_003E8__locals47.wIX0F7ZmhQv = new TextBox
		{
			Dock = DockStyle.Fill,
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			AccessibleName = "举报内容"
		};
		CS_0024_003C_003E8__locals47.L0x0Fn2Ubs0 = new Label
		{
			AutoSize = true,
			ForeColor = SystemColors.GrayText
		};
		BufferedFlowLayoutPanel bufferedFlowLayoutPanel = new BufferedFlowLayoutPanel
		{
			AutoSize = true,
			Dock = DockStyle.Top,
			WrapContents = false
		};
		CS_0024_003C_003E8__locals47.K4r0Faaj09u = new Button
		{
			Text = "复制举报内容",
			AutoSize = true,
			Enabled = false
		};
		CS_0024_003C_003E8__locals47.YGP0F3p10jn = new Button
		{
			Text = "举报卡秒",
			AutoSize = true,
			Enabled = false
		};
		CS_0024_003C_003E8__locals47.qGc0Flj5EJO = new HashSet<uint>();
		Button button = new Button
		{
			Text = "证据文件夹",
			AutoSize = true
		};
		Button button2 = new Button
		{
			Text = "关闭",
			AutoSize = true,
			DialogResult = DialogResult.Cancel
		};
		button.Click += delegate
		{
			StallReport.OpenDirectory();
		};
		CS_0024_003C_003E8__locals47.K4r0Faaj09u.Click += delegate
		{
			try
			{
				Clipboard.SetText(CS_0024_003C_003E8__locals47.wIX0F7ZmhQv.Text);
				CS_0024_003C_003E8__locals47.L0x0Fn2Ubs0.Text = "已复制，请到举报或反馈入口粘贴。";
			}
			catch (ExternalException)
			{
				CS_0024_003C_003E8__locals47.L0x0Fn2Ubs0.Text = "剪贴板暂不可用，可以选中正文手动复制。";
			}
		};
		CS_0024_003C_003E8__locals47.BFL0FInEmrm = StallReport.Recent();
		bool flag = CS_0024_003C_003E8__locals47.gGj0FWhYUpo.EbL0FYp42nC.Length + CS_0024_003C_003E8__locals47.BFL0FInEmrm.Length > 0;
		Button button3 = new Button
		{
			Text = "导出诊断…",
			AutoSize = true,
			Visible = !flag
		};
		button3.Click += [AsyncStateMachine(typeof(CallbackScope0_0.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope0_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope0_0.AsyncCallbackStateMachine);
			stateMachine.KChK8b6xA8P = AsyncVoidMethodBuilder.Create();
			stateMachine.hS4K8yyQJZk = CS_0024_003C_003E8__locals47.gGj0FWhYUpo;
			stateMachine.tobKLzemAX9 = -1;
			stateMachine.KChK8b6xA8P.Start(ref stateMachine);
		};
		CS_0024_003C_003E8__locals47.K4r0Faaj09u.Visible = flag;
		ComboBox.ObjectCollection items = CS_0024_003C_003E8__locals47.uM60FVkQ16U.Items;
		object[] array = CS_0024_003C_003E8__locals47.gGj0FWhYUpo.EbL0FYp42nC.Select((DelayReport r) => $"卡秒 · {r.ytCgrsbDIQZ():HH:mm:ss} · {r.ULlgrXDy1pB()} · {r.ODVgr9Ci6Io()} 次").ToArray();
		object[] items2 = array;
		items.AddRange(items2);
		ComboBox.ObjectCollection items3 = CS_0024_003C_003E8__locals47.uM60FVkQ16U.Items;
		array = CS_0024_003C_003E8__locals47.BFL0FInEmrm.Select(ReportTitle).ToArray();
		items2 = array;
		items3.AddRange(items2);
		CS_0024_003C_003E8__locals47.uM60FVkQ16U.SelectedIndexChanged += delegate
		{
			CS_0024_003C_003E8__locals47.K4r0Faaj09u.Enabled = false;
			CS_0024_003C_003E8__locals47.YGP0F3p10jn.Enabled = false;
			CS_0024_003C_003E8__locals47.L0x0Fn2Ubs0.Text = "";
			int selectedIndex = CS_0024_003C_003E8__locals47.uM60FVkQ16U.SelectedIndex;
			if (selectedIndex >= 0)
			{
				if (selectedIndex >= CS_0024_003C_003E8__locals47.gGj0FWhYUpo.EbL0FYp42nC.Length)
				{
					try
					{
						CS_0024_003C_003E8__locals47.wIX0F7ZmhQv.Text = File.ReadAllText(CS_0024_003C_003E8__locals47.BFL0FInEmrm[selectedIndex - CS_0024_003C_003E8__locals47.gGj0FWhYUpo.EbL0FYp42nC.Length]).Trim();
						CS_0024_003C_003E8__locals47.K4r0Faaj09u.Enabled = CS_0024_003C_003E8__locals47.wIX0F7ZmhQv.TextLength > 0;
						return;
					}
					catch (Exception ex) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						Exception obj = ex;
						return ((Func<bool>)delegate
						{
							Exception ex2 = obj;
							int value = default(int);
							Unsafe.SkipInit<int>(out value);
							if (ex2 == null)
							{
								value = 0;
							}
							else
							{
								Exception ex3 = ex2;
								value = ((ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0);
							}
							return (byte)value != 0;
						})();
					}).Invoke())
					{
						CS_0024_003C_003E8__locals47.wIX0F7ZmhQv.Text = "这份证据无法读取，请选择其他记录或查看证据文件夹。";
						return;
					}
				}
				DelayReport delayReport = CS_0024_003C_003E8__locals47.gGj0FWhYUpo.EbL0FYp42nC[selectedIndex];
				CS_0024_003C_003E8__locals47.wIX0F7ZmhQv.Text = $"时间：{delayReport.ytCgrsbDIQZ():yyyy-MM-dd HH:mm:ss}\r\n对手 QQ：{delayReport.ULlgrXDy1pB()}\r\n对手昵称：{delayReport.Name}\r\n本局检测到的卡秒次数：{delayReport.ODVgr9Ci6Io()}";
				CS_0024_003C_003E8__locals47.K4r0Faaj09u.Enabled = true;
				CS_0024_003C_003E8__locals47.YGP0F3p10jn.Enabled = !CS_0024_003C_003E8__locals47.qGc0Flj5EJO.Contains(delayReport.ULlgrXDy1pB());
			}
		};
		CS_0024_003C_003E8__locals47.YGP0F3p10jn.Click += [AsyncStateMachine(typeof(CallbackScope0_1.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope0_1.AsyncCallbackStateMachine stateMachine = default(CallbackScope0_1.AsyncCallbackStateMachine);
			stateMachine.sbcK8E4g4U8 = AsyncVoidMethodBuilder.Create();
			stateMachine.RNeK8uxk1Lh = CS_0024_003C_003E8__locals47;
			stateMachine.PguK80Pb7VN = -1;
			stateMachine.sbcK8E4g4U8.Start(ref stateMachine);
		};
		if (!flag)
		{
			CS_0024_003C_003E8__locals47.uM60FVkQ16U.Enabled = false;
			CS_0024_003C_003E8__locals47.wIX0F7ZmhQv.Text = "暂无符合条件的卡秒对局或卡加载记录。可以导出诊断，附上发生时间和截图后反馈。";
		}
		else
		{
			CS_0024_003C_003E8__locals47.uM60FVkQ16U.SelectedIndex = 0;
		}
		bufferedFlowLayoutPanel.Controls.AddRange(new Control[5] { CS_0024_003C_003E8__locals47.YGP0F3p10jn, CS_0024_003C_003E8__locals47.K4r0Faaj09u, button3, button, button2 });
		bufferedTableLayoutPanel.Controls.Add(control, 0, 0);
		bufferedTableLayoutPanel.Controls.Add(CS_0024_003C_003E8__locals47.uM60FVkQ16U, 0, 1);
		bufferedTableLayoutPanel.Controls.Add(CS_0024_003C_003E8__locals47.wIX0F7ZmhQv, 0, 2);
		bufferedTableLayoutPanel.Controls.Add(CS_0024_003C_003E8__locals47.L0x0Fn2Ubs0, 0, 3);
		bufferedTableLayoutPanel.Controls.Add(bufferedFlowLayoutPanel, 0, 4);
		base.Controls.Add(bufferedTableLayoutPanel);
		base.CancelButton = button2;
	}

	private static string ReportTitle(string path)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		string[] array = fileNameWithoutExtension.Split('_');
		if (array.Length != 3 || !DateTime.TryParseExact(array[2], "yyyyMMdd-HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return fileNameWithoutExtension;
		}
		return $"{result:yyyy-MM-dd HH:mm:ss}   对手 {array[1]}";
	}

	static DelayReportForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
