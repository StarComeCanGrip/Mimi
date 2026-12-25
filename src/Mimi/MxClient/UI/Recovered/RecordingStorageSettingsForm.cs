using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.Core.Replay;
using MxClient.Core.Replay.Recovered;
using MxClient.Startup;

namespace MxClient.UI.Recovered;

internal sealed class RecordingStorageSettingsForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public RecordingStorageSettingsForm Dra0YUGcYBp;

		public RecordingStorage HkJ0YmWmtdf;

		internal RecordingStorage THk0YBW4XpA()
		{
			return new RecordingStorage(Dra0YUGcYBp.wdLyxRM8hto.Text, Dra0YUGcYBp.Jl3yxQtKQdv.Text, Dra0YUGcYBp.FfXyxNda1JI.Value);
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_1
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int zoVKLVQcKwW;

			public AsyncVoidMethodBuilder S56KLlij0Eu;

			public CallbackScope7_1 PN7KLIcXP6H;

			private CallbackScope7_2 VhPKLWSxc3V;

			private EventHandler yaYKLqPwABX;

			private TaskAwaiter<RecordingStorageMigrator.MigrationResult> X9nKLvknx71;

			private void MoveNext()
			{
				int num = zoVKLVQcKwW;
				CallbackScope7_1 callbackScope7_ = PN7KLIcXP6H;
				try
				{
					if (num != 0)
					{
						VhPKLWSxc3V = new CallbackScope7_2();
						VhPKLWSxc3V.aKw04HT1Tyr = callbackScope7_;
						VhPKLWSxc3V.Sla04yWLXCG = callbackScope7_.rML0YAY2Qvl.THk0YBW4XpA();
						VhPKLWSxc3V.kab04bY8lTV = new CancellationTokenSource();
					}
					try
					{
						if (num != 0)
						{
							callbackScope7_.EbH0Y2khOnv = VhPKLWSxc3V.kab04bY8lTV;
							IEnumerator enumerator = callbackScope7_.iFK0Y9c5AO4.Controls.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									Control control = (Control)enumerator.Current;
									if (control != callbackScope7_.DDb0YkjJeT3 && control != callbackScope7_.D8C0YNJFF2u)
									{
										control.Enabled = false;
									}
								}
							}
							finally
							{
								if (num < 0 && enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
							}
							Button button = callbackScope7_.iwC0YQQ9SqE;
							Button button2 = callbackScope7_.Qol0YpMfIRX;
							bool flag = (callbackScope7_.lUI0Ysx9HbH.Enabled = false);
							bool flag3 = flag;
							flag = (button2.Enabled = flag3);
							bool enabled = flag;
							button.Enabled = enabled;
							callbackScope7_.S5a0YTpuEhG.Text = "停止迁移";
							callbackScope7_.S5a0YTpuEhG.DialogResult = DialogResult.None;
							AsyncCallbackStateMachine callbackState1 = this;
							yaYKLqPwABX = delegate
							{
								callbackState1.VhPKLWSxc3V.kab04bY8lTV.Cancel();
								callbackState1.VhPKLWSxc3V.aKw04HT1Tyr.D8C0YNJFF2u.Text = "正在停止迁移…";
							};
							callbackScope7_.S5a0YTpuEhG.Click += yaYKLqPwABX;
							callbackScope7_.D8C0YNJFF2u.Text = "正在检查旧文件…";
							AsyncCallbackStateMachine callbackState2 = this;
							VhPKLWSxc3V.x7M04ga8bue = new Progress<string>(delegate(string message)
							{
								if (!callbackState2.VhPKLWSxc3V.aKw04HT1Tyr.rML0YAY2Qvl.Dra0YUGcYBp.IsDisposed && callbackState2.VhPKLWSxc3V.aKw04HT1Tyr.EbH0Y2khOnv == callbackState2.VhPKLWSxc3V.kab04bY8lTV && !callbackState2.VhPKLWSxc3V.kab04bY8lTV.IsCancellationRequested)
								{
									callbackState2.VhPKLWSxc3V.aKw04HT1Tyr.D8C0YNJFF2u.Text = message;
								}
							});
						}
						Exception ex2 = default(Exception);
						try
						{
							TaskAwaiter<RecordingStorageMigrator.MigrationResult> awaiter;
							if (num != 0)
							{
								AsyncCallbackStateMachine callbackState3 = this;
								awaiter = Task.Run(() => RecordingStorageMigrator.SaveAndMove(callbackState3.VhPKLWSxc3V.aKw04HT1Tyr.rML0YAY2Qvl.HkJ0YmWmtdf, callbackState3.VhPKLWSxc3V.Sla04yWLXCG, callbackState3.VhPKLWSxc3V.x7M04ga8bue, callbackState3.VhPKLWSxc3V.kab04bY8lTV.Token)).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (zoVKLVQcKwW = 0);
									X9nKLvknx71 = awaiter;
									S56KLlij0Eu.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							else
							{
								awaiter = X9nKLvknx71;
								X9nKLvknx71 = default(TaskAwaiter<RecordingStorageMigrator.MigrationResult>);
								num = (zoVKLVQcKwW = -1);
							}
							RecordingStorageMigrator.MigrationResult result = awaiter.GetResult();
							callbackScope7_.rML0YAY2Qvl.Dra0YUGcYBp.jAjyxX5NBBa = result;
							callbackScope7_.EbH0Y2khOnv = null;
							MessageBox.Show(callbackScope7_.rML0YAY2Qvl.Dra0YUGcYBp, callbackScope7_.rML0YAY2Qvl.Dra0YUGcYBp.jAjyxX5NBBa.Summary(), "旧文件迁移", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							callbackScope7_.rML0YAY2Qvl.Dra0YUGcYBp.DialogResult = DialogResult.OK;
						}
						catch (Exception ex) when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							ex2 = ex;
							return ((Func<bool>)(() => (ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is ArgumentException || ex2 is JsonException) ? true : false))();
						}).Invoke())
						{
							MessageBox.Show(callbackScope7_.rML0YAY2Qvl.Dra0YUGcYBp, ex2.Message, "迁移未完成", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						finally
						{
							if (num < 0)
							{
								callbackScope7_.EbH0Y2khOnv = null;
								callbackScope7_.S5a0YTpuEhG.Click -= yaYKLqPwABX;
								callbackScope7_.S5a0YTpuEhG.DialogResult = DialogResult.Cancel;
								callbackScope7_.S5a0YTpuEhG.Text = "取消";
								IEnumerator enumerator2 = callbackScope7_.iFK0Y9c5AO4.Controls.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										((Control)enumerator2.Current).Enabled = true;
									}
								}
								finally
								{
									if (num < 0 && enumerator2 is IDisposable disposable2)
									{
										disposable2.Dispose();
									}
								}
								Button button3 = callbackScope7_.Qol0YpMfIRX;
								bool flag = (callbackScope7_.lUI0Ysx9HbH.Enabled = true);
								bool enabled2 = flag;
								button3.Enabled = enabled2;
								callbackScope7_.yOE0YtI5w7R();
							}
						}
					}
					finally
					{
						if (num < 0 && VhPKLWSxc3V.kab04bY8lTV != null)
						{
							((IDisposable)VhPKLWSxc3V.kab04bY8lTV).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					zoVKLVQcKwW = -2;
					VhPKLWSxc3V = null;
					yaYKLqPwABX = null;
					S56KLlij0Eu.SetException(exception);
					return;
				}
				zoVKLVQcKwW = -2;
				VhPKLWSxc3V = null;
				yaYKLqPwABX = null;
				S56KLlij0Eu.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				S56KLlij0Eu.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}
		}

		public Button iwC0YQQ9SqE;

		public Label D8C0YNJFF2u;

		public CancellationTokenSource EbH0Y2khOnv;

		public TableLayoutPanel iFK0Y9c5AO4;

		public FlowLayoutPanel DDb0YkjJeT3;

		public Button Qol0YpMfIRX;

		public Button lUI0Ysx9HbH;

		public Button S5a0YTpuEhG;

		public CallbackScope7_0 rML0YAY2Qvl;

		internal void yOE0YtI5w7R()
		{
			(string, string) tuple = RecordingStorageMigrator.GetSourceFolders(rML0YAY2Qvl.HkJ0YmWmtdf, rML0YAY2Qvl.THk0YBW4XpA());
			List<string> list = new List<string>();
			if (!RecordingStorage.SameFolder(tuple.Item1, rML0YAY2Qvl.Dra0YUGcYBp.wdLyxRM8hto.Text))
			{
				list.Add("原录屏：" + tuple.Item1);
			}
			if (!RecordingStorage.SameFolder(tuple.Item2, rML0YAY2Qvl.Dra0YUGcYBp.Jl3yxQtKQdv.Text))
			{
				list.Add("原回放：" + tuple.Item2);
			}
			iwC0YQQ9SqE.Enabled = list.Count != 0;
			D8C0YNJFF2u.Text = string.Join("\n", list);
		}

		internal void zcK0YRe5KIJ(string caption, TextBox field, string value, int row, bool video)
		{
			CallbackScope7_3 CS_0024_003C_003E8__locals10 = new CallbackScope7_3();
			CS_0024_003C_003E8__locals10.dqV04KHK40e = this;
			CS_0024_003C_003E8__locals10.z3a04EWjVIQ = video;
			CS_0024_003C_003E8__locals10.EVK04ugH6XU = field;
			CS_0024_003C_003E8__locals10.EVK04ugH6XU.Text = value;
			iFK0Y9c5AO4.Controls.Add(Y9GyxwxRY6X(caption), 0, row);
			iFK0Y9c5AO4.Controls.Add(CS_0024_003C_003E8__locals10.EVK04ugH6XU, 1, row);
			Button button = new Button
			{
				Text = "选择位置",
				AutoSize = true,
				AccessibleName = "选择" + caption + "位置"
			};
			button.Click += delegate
			{
				using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
				{
					UseDescriptionForTitle = true,
					Description = (CS_0024_003C_003E8__locals10.z3a04EWjVIQ ? "选择存放位置，奶龙会使用其中的录屏文件夹" : "选择存放位置，奶龙会使用其中的回放文件夹"),
					SelectedPath = CS_0024_003C_003E8__locals10.EVK04ugH6XU.Text
				};
				if (folderBrowserDialog.ShowDialog(CS_0024_003C_003E8__locals10.dqV04KHK40e.rML0YAY2Qvl.Dra0YUGcYBp) == DialogResult.OK)
				{
					CS_0024_003C_003E8__locals10.EVK04ugH6XU.Text = RecordingStorage.PickFolder(folderBrowserDialog.SelectedPath, CS_0024_003C_003E8__locals10.z3a04EWjVIQ);
				}
			};
			iFK0Y9c5AO4.Controls.Add(button, 2, row);
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_2
	{
		public CancellationTokenSource kab04bY8lTV;

		public RecordingStorage Sla04yWLXCG;

		public Progress<string> x7M04ga8bue;

		public CallbackScope7_1 aKw04HT1Tyr;
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_3
	{
		public bool z3a04EWjVIQ;

		public TextBox EVK04ugH6XU;

		public CallbackScope7_1 dqV04KHK40e;
	}

	private readonly TextBox wdLyxRM8hto;

	private readonly TextBox Jl3yxQtKQdv;

	private readonly NumericUpDown FfXyxNda1JI;

	internal RecordingStorageMigrator.MigrationResult? jAjyxX5NBBa { get; private set; }

	internal RecordingStorageSettingsForm(RecordingStorage P_0)
	{
		wdLyxRM8hto = new TextBox
		{
			ReadOnly = true,
			Dock = DockStyle.Fill,
			AccessibleName = "录屏保存位置"
		};
		Jl3yxQtKQdv = new TextBox
		{
			ReadOnly = true,
			Dock = DockStyle.Fill,
			AccessibleName = "游戏回放保存位置"
		};
		FfXyxNda1JI = new NumericUpDown
		{
			DecimalPlaces = 1,
			Increment = 0.1m,
			Minimum = 0.1m,
			Maximum = 1000000m,
			Width = 110,
			AccessibleName = "录屏上限（GB）"
		};
		CallbackScope7_0 callbackScope7_ = new CallbackScope7_0();
		callbackScope7_.HkJ0YmWmtdf = P_0;
		callbackScope7_.Dra0YUGcYBp = this;
		CallbackScope7_1 CS_0024_003C_003E8__locals56 = new CallbackScope7_1();
		CS_0024_003C_003E8__locals56.rML0YAY2Qvl = callbackScope7_;
		Text = "录屏、游戏回放和对局经验的存储设置";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = (base.MinimizeBox = false);
		base.ShowInTaskbar = false;
		base.AutoScaleMode = AutoScaleMode.Font;
		AutoSize = true;
		base.AutoSizeMode = AutoSizeMode.GrowAndShrink;
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4 = new TableLayoutPanel
		{
			AutoSize = true,
			Dock = DockStyle.Fill,
			Padding = new Padding(12),
			ColumnCount = 3
		};
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300f));
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		base.Controls.Add(CS_0024_003C_003E8__locals56.iFK0Y9c5AO4);
		CS_0024_003C_003E8__locals56.zcK0YRe5KIJ("录屏视频", wdLyxRM8hto, CS_0024_003C_003E8__locals56.rML0YAY2Qvl.HkJ0YmWmtdf.VideoDirectory, 0, video: true);
		CS_0024_003C_003E8__locals56.zcK0YRe5KIJ("游戏回放", Jl3yxQtKQdv, CS_0024_003C_003E8__locals56.rML0YAY2Qvl.HkJ0YmWmtdf.ReplayDirectory, 1, video: false);
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.Controls.Add(Y9GyxwxRY6X("录屏上限（GB）"), 0, 2);
		FfXyxNda1JI.Value = CS_0024_003C_003E8__locals56.rML0YAY2Qvl.HkJ0YmWmtdf.VideoLimitGb;
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.Controls.Add(FfXyxNda1JI, 1, 2);
		Label control = Y9GyxwxRY6X("「保存」只改新对局的位置。「一键迁移」也搬旧文件，核对成功后清理原件。\n迁移放不下的录屏留在旧盘。平时录屏超限会先清理最旧的自动录屏。");
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.Controls.Add(control, 0, 3);
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.SetColumnSpan(control, 3);
		CS_0024_003C_003E8__locals56.DDb0YkjJeT3 = new FlowLayoutPanel
		{
			AutoSize = true,
			Dock = DockStyle.Fill,
			FlowDirection = FlowDirection.RightToLeft
		};
		CS_0024_003C_003E8__locals56.S5a0YTpuEhG = new Button
		{
			Text = "取消",
			AutoSize = true,
			DialogResult = DialogResult.Cancel
		};
		CS_0024_003C_003E8__locals56.Qol0YpMfIRX = new Button
		{
			Text = "保存",
			AutoSize = true
		};
		CS_0024_003C_003E8__locals56.lUI0Ysx9HbH = new Button
		{
			Text = "恢复默认位置",
			AutoSize = true
		};
		CS_0024_003C_003E8__locals56.iwC0YQQ9SqE = new Button
		{
			Text = "一键迁移",
			AutoSize = true
		};
		CS_0024_003C_003E8__locals56.D8C0YNJFF2u = Y9GyxwxRY6X("");
		CS_0024_003C_003E8__locals56.D8C0YNJFF2u.MaximumSize = new Size(480, 0);
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.Controls.Add(CS_0024_003C_003E8__locals56.D8C0YNJFF2u, 0, 4);
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.SetColumnSpan(CS_0024_003C_003E8__locals56.D8C0YNJFF2u, 3);
		CS_0024_003C_003E8__locals56.EbH0Y2khOnv = null;
		wdLyxRM8hto.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals56.yOE0YtI5w7R();
		};
		Jl3yxQtKQdv.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals56.yOE0YtI5w7R();
		};
		CS_0024_003C_003E8__locals56.yOE0YtI5w7R();
		base.FormClosing += delegate(object? _, FormClosingEventArgs e)
		{
			if (CS_0024_003C_003E8__locals56.EbH0Y2khOnv != null)
			{
				e.Cancel = true;
				CS_0024_003C_003E8__locals56.EbH0Y2khOnv.Cancel();
				CS_0024_003C_003E8__locals56.D8C0YNJFF2u.Text = "正在停止，已搬好的文件保留在新位置。";
			}
		};
		CS_0024_003C_003E8__locals56.iwC0YQQ9SqE.Click += [AsyncStateMachine(typeof(CallbackScope7_1.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope7_1.AsyncCallbackStateMachine stateMachine = default(CallbackScope7_1.AsyncCallbackStateMachine);
			stateMachine.S56KLlij0Eu = AsyncVoidMethodBuilder.Create();
			stateMachine.PN7KLIcXP6H = CS_0024_003C_003E8__locals56;
			stateMachine.zoVKLVQcKwW = -1;
			stateMachine.S56KLlij0Eu.Start(ref stateMachine);
		};
		CS_0024_003C_003E8__locals56.lUI0Ysx9HbH.Click += delegate
		{
			CS_0024_003C_003E8__locals56.rML0YAY2Qvl.Dra0YUGcYBp.wdLyxRM8hto.Text = RecordingStorage.Default.VideoDirectory;
			CS_0024_003C_003E8__locals56.rML0YAY2Qvl.Dra0YUGcYBp.Jl3yxQtKQdv.Text = RecordingStorage.Default.ReplayDirectory;
		};
		CS_0024_003C_003E8__locals56.Qol0YpMfIRX.Click += delegate
		{
			Exception ex2 = default(Exception);
			try
			{
				RecordingStorage.Save(CS_0024_003C_003E8__locals56.rML0YAY2Qvl.HkJ0YmWmtdf, new RecordingStorage(CS_0024_003C_003E8__locals56.rML0YAY2Qvl.Dra0YUGcYBp.wdLyxRM8hto.Text, CS_0024_003C_003E8__locals56.rML0YAY2Qvl.Dra0YUGcYBp.Jl3yxQtKQdv.Text, CS_0024_003C_003E8__locals56.rML0YAY2Qvl.Dra0YUGcYBp.FfXyxNda1JI.Value));
				CS_0024_003C_003E8__locals56.rML0YAY2Qvl.Dra0YUGcYBp.DialogResult = DialogResult.OK;
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				ex2 = ex;
				return ((Func<bool>)(() => (ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is ArgumentException || ex2 is JsonException) ? true : false))();
			}).Invoke())
			{
				MessageBox.Show(CS_0024_003C_003E8__locals56.rML0YAY2Qvl.Dra0YUGcYBp, ex2.Message, "存储设置未保存", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		};
		CS_0024_003C_003E8__locals56.DDb0YkjJeT3.Controls.AddRange(new Control[4] { CS_0024_003C_003E8__locals56.S5a0YTpuEhG, CS_0024_003C_003E8__locals56.Qol0YpMfIRX, CS_0024_003C_003E8__locals56.iwC0YQQ9SqE, CS_0024_003C_003E8__locals56.lUI0Ysx9HbH });
		var layout = CS_0024_003C_003E8__locals56.iFK0Y9c5AO4;
		var config = ApplicationStartup.GetConfig();
		var experience = new CheckBox
		{
			Text = "每场玩家对战结束后自动提取双方操作（仅本机）",
			AutoSize = true, Anchor = AnchorStyles.Left, Checked = config.AutoExtractBattleExperience
		};
		var openLibrary = new Button { Text = "打开经验库", AutoSize = true };
		openLibrary.Click += delegate
		{
			try
			{
				string folder = BattleExperienceStore.Root;
				Directory.CreateDirectory(folder);
				Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true });
			}
			catch (Exception error) { MessageBox.Show(this, error.Message, "无法打开经验库"); }
		};
		layout.Controls.Add(experience, 0, 5);
		layout.SetColumnSpan(experience, 2);
		layout.Controls.Add(openLibrary, 2, 5);
		FormClosed += delegate
		{
			if (DialogResult != DialogResult.OK || config.AutoExtractBattleExperience == experience.Checked) return;
			config.AutoExtractBattleExperience = experience.Checked;
			config.Save();
		};
		layout.Controls.Add(CS_0024_003C_003E8__locals56.DDb0YkjJeT3, 0, 6);
		CS_0024_003C_003E8__locals56.iFK0Y9c5AO4.SetColumnSpan(CS_0024_003C_003E8__locals56.DDb0YkjJeT3, 3);
		base.AcceptButton = CS_0024_003C_003E8__locals56.Qol0YpMfIRX;
		base.CancelButton = CS_0024_003C_003E8__locals56.S5a0YTpuEhG;
	}

	private static Label Y9GyxwxRY6X(string P_0)
	{
		return new Label
		{
			Text = P_0,
			AutoSize = true,
			Anchor = AnchorStyles.Left,
			Margin = new Padding(3, 6, 8, 6)
		};
	}
}
