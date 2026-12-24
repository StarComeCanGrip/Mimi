using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Diag;
using MxClient.Core.Replay.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class LocalBattleHistoryForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback11_1StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public LocalBattleHistoryForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LocalBattleHistoryForm localBattleHistoryForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = localBattleHistoryForm.pLC2t3TGeh().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
				}
				awaiter.GetResult();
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

		static ConstructorCallback11_1StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback11_2StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public LocalBattleHistoryForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LocalBattleHistoryForm localBattleHistoryForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
				}
				else
				{
					awaiter = localBattleHistoryForm.pLC2t3TGeh().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				awaiter.GetResult();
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

		static ConstructorCallback11_2StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback11_3StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public LocalBattleHistoryForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LocalBattleHistoryForm localBattleHistoryForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
				}
				else
				{
					awaiter = localBattleHistoryForm.I0t2waBDhp().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				awaiter.GetResult();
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

		static ConstructorCallback11_3StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope13_0
	{
		public LocalBattleHistoryForm hc40cAWWZYL;

		public CancellationToken kXy0c1quFNP;

		public string fiY0cf4SWSb;

		public string y4Y0czSFWN3;

		static CallbackScope13_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope14_0
	{
		public BattleRecordingReader.Match C4C0ry1MWLb;

		public CancellationToken LCW0rgUwk2e;

		public LocalBattleHistoryForm e4f0rHoUuck;

		static CallbackScope14_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public int S2s0rEbKypE;

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LoadSelectionAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LocalBattleHistoryForm _003C_003E4__this;

		private CallbackScope14_0 _003C_003E8__1;

		private CancellationTokenSource _003Cload_003E5__2;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			Exception obj2 = default(Exception);
			Unsafe.SkipInit<Exception>(out obj2);
			Exception ex2 = null;
			int num6 = 0;
			bool flag = false;
			int result2 = default(int);
			Unsafe.SkipInit<int>(out result2);
			int num7 = _003C_003E1__state;
			LocalBattleHistoryForm localBattleHistoryForm = _003C_003E4__this;
			try
			{
				if (num7 == 0)
				{
					goto IL_0181;
				}
				_003C_003E8__1 = new CallbackScope14_0();
				_003C_003E8__1.e4f0rHoUuck = _003C_003E4__this;
				localBattleHistoryForm.BGk9HeliuX?.Cancel();
				if (!localBattleHistoryForm.F4P9gkYy5Z.IsCancellationRequested)
				{
					if (localBattleHistoryForm.LpU90K3GsX.SelectedItems.Count != 0)
					{
						object tag = localBattleHistoryForm.LpU90K3GsX.SelectedItems[0].Tag;
						_003C_003E8__1.C4C0ry1MWLb = tag as BattleRecordingReader.Match;
						if ((object)_003C_003E8__1.C4C0ry1MWLb != null)
						{
							_003Cload_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(localBattleHistoryForm.F4P9gkYy5Z.Token);
							goto IL_0181;
						}
					}
					localBattleHistoryForm.qMQ9ECHhsN.Text = "选择一局查看双方阵容与出招。";
				}
				goto end_IL_005f;
				IL_0181:
				try
				{
					if (num7 != 0)
					{
						localBattleHistoryForm.BGk9HeliuX = _003Cload_003E5__2;
						_003C_003E8__1.LCW0rgUwk2e = _003Cload_003E5__2.Token;
						localBattleHistoryForm.qMQ9ECHhsN.Text = "正在读取这局的记录…";
					}
					try
					{
						TaskAwaiter<string> awaiter;
						if (num7 == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(TaskAwaiter<string>);
							num7 = (_003C_003E1__state = -1);
						}
						else
						{
							LoadSelectionAsyncStateMachine callbackState1 = this;
							awaiter = Task.Run(delegate
							{
								BattleRecordingReader.Detail detail = BattleRecordingReader.ReadDetail(callbackState1._003C_003E8__1.C4C0ry1MWLb, callbackState1._003C_003E8__1.LCW0rgUwk2e);
								return ((object)detail == null) ? "这局的录制已变化，请刷新列表。" : callbackState1._003C_003E8__1.e4f0rHoUuck.kVB2hW5XjI(callbackState1._003C_003E8__1.C4C0ry1MWLb, detail);
							}, _003C_003E8__1.LCW0rgUwk2e).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num7 = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						string result3 = awaiter.GetResult();
						if (localBattleHistoryForm.dJs2ChOLkD(_003C_003E8__1.LCW0rgUwk2e))
						{
							localBattleHistoryForm.qMQ9ECHhsN.Text = result3;
						}
					}
					catch (OperationCanceledException) when (_003C_003E8__1.LCW0rgUwk2e.IsCancellationRequested)
					{
					}
					catch (Exception ex4) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						Exception obj3 = ex4;
						return ((Func<bool>)delegate
						{
							obj2 = obj3;
							if (obj2 != null)
							{
								ex2 = obj2;
								if (!(ex2 is IOException))
								{
									if (!(ex2 is UnauthorizedAccessException))
									{
										goto IL_00e2;
									}
									num6 = 11;
									while (true)
									{
										switch (num6)
										{
										case 991:
											break;
										case 3:
										case 11:
											goto end_IL_00ce;
										case 2:
											goto IL_00e2;
										case 1:
											goto IL_00f1;
										default:
											goto IL_0110;
										}
										continue;
										end_IL_00ce:
										break;
									}
								}
								flag = true;
								goto IL_00f1;
							}
							goto IL_0110;
							IL_00e2:
							flag = false;
							goto IL_00f1;
							IL_00f1:
							result2 = (flag ? 1 : 0);
							goto IL_011f;
							IL_011f:
							return (byte)result2 != 0;
							IL_0110:
							result2 = 0;
							goto IL_011f;
						})();
					}).Invoke())
					{
						if (localBattleHistoryForm.dJs2ChOLkD(_003C_003E8__1.LCW0rgUwk2e))
						{
							localBattleHistoryForm.qMQ9ECHhsN.Text = "这局的录制暂不可读，可能已删除。请刷新列表。";
						}
					}
					finally
					{
						if (num7 < 0 && localBattleHistoryForm.BGk9HeliuX == _003Cload_003E5__2)
						{
							localBattleHistoryForm.BGk9HeliuX = null;
						}
					}
				}
				finally
				{
					if (num7 < 0 && _003Cload_003E5__2 != null)
					{
						((IDisposable)_003Cload_003E5__2).Dispose();
					}
				}
				end_IL_005f:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cload_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cload_003E5__2 = null;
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

		static LoadSelectionAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReloadAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LocalBattleHistoryForm _003C_003E4__this;

		private CallbackScope13_0 _003C_003E8__1;

		private TaskAwaiter<IReadOnlyList<BattleRecordingReader.Match>> _003C_003Eu__1;

		private void MoveNext()
		{
			Exception obj3 = default(Exception);
			Unsafe.SkipInit<Exception>(out obj3);
			int num5 = default(int);
			Unsafe.SkipInit<int>(out num5);
			Exception ex = null;
			int result2 = default(int);
			Unsafe.SkipInit<int>(out result2);
			bool flag = false;
			int num6 = 0;
			int num7 = _003C_003E1__state;
			LocalBattleHistoryForm localBattleHistoryForm = _003C_003E4__this;
			try
			{
				if (num7 == 0)
				{
					goto IL_0121;
				}
				_003C_003E8__1 = new CallbackScope13_0();
				_003C_003E8__1.hc40cAWWZYL = _003C_003E4__this;
				if (localBattleHistoryForm.s689ycxni6())
				{
					_003C_003E8__1.kXy0c1quFNP = localBattleHistoryForm.F4P9gkYy5Z.Token;
					localBattleHistoryForm.JXU9K9BFS7.Enabled = false;
					localBattleHistoryForm.yQN9uk01d8.Text = "正在读取本机天梯录制…";
					localBattleHistoryForm.BGk9HeliuX?.Cancel();
					localBattleHistoryForm.LpU90K3GsX.Items.Clear();
					localBattleHistoryForm.qMQ9ECHhsN.Text = "选择一局查看双方阵容与出招。";
					goto IL_0121;
				}
				localBattleHistoryForm.Close();
				goto end_IL_006e;
				IL_0121:
				try
				{
					TaskAwaiter<IReadOnlyList<BattleRecordingReader.Match>> awaiter;
					if (num7 == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<IReadOnlyList<BattleRecordingReader.Match>>);
						num7 = (_003C_003E1__state = -1);
					}
					else
					{
						_003C_003E8__1.fiY0cf4SWSb = BattleRecorder.RootDir;
						_003C_003E8__1.y4Y0czSFWN3 = BattleRecorder.CurrentPath;
						ReloadAsyncStateMachine callbackState2 = this;
						awaiter = Task.Run(() => BattleRecordingReader.ReadMatches(callbackState2._003C_003E8__1.fiY0cf4SWSb, callbackState2._003C_003E8__1.y4Y0czSFWN3, callbackState2._003C_003E8__1.hc40cAWWZYL.sbI2ftLnwc(), callbackState2._003C_003E8__1.kXy0c1quFNP), _003C_003E8__1.kXy0c1quFNP).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num7 = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					IReadOnlyList<BattleRecordingReader.Match> result3 = awaiter.GetResult();
					if (localBattleHistoryForm.dJs2ChOLkD(_003C_003E8__1.kXy0c1quFNP))
					{
						localBattleHistoryForm.LpU90K3GsX.BeginUpdate();
						try
						{
							IEnumerator<BattleRecordingReader.Match> enumerator = result3.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									BattleRecordingReader.Match current = enumerator.Current;
									localBattleHistoryForm.LpU90K3GsX.Items.Add(new ListViewItem(new string[3]
									{
										GJo29Tld4b(current),
										dbO22KQno4(current.OpponentName),
										current.Opponent.ToString()
									})
									{
										Tag = current
									});
								}
							}
							finally
							{
								if (num7 < 0)
								{
									enumerator?.Dispose();
								}
							}
						}
						finally
						{
							if (num7 < 0)
							{
								localBattleHistoryForm.LpU90K3GsX.EndUpdate();
							}
						}
						localBattleHistoryForm.yQN9uk01d8.Text = ((result3.Count == 0) ? "暂无本机天梯战绩。回放助手开启录制和天梯范围后，新对局会保存。" : $"本机录制 · {result3.Count} 场天梯 · 选择一局查看详情");
					}
				}
				catch (Exception ex2) when (ex2 is OperationCanceledException && _003C_003E8__1.kXy0c1quFNP.IsCancellationRequested)
				{
				}
				catch (Exception ex3) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					Exception obj4 = ex3;
					return ((Func<bool>)delegate
					{
						obj3 = obj4;
						if (obj3 == null)
						{
							num5 = 3;
							goto IL_0089;
						}
						ex = obj3;
						num6 = 11;
						goto IL_0107;
						IL_0157:
						result2 = 0;
						goto IL_00f3;
						IL_007a:
						flag = true;
						goto IL_005b;
						IL_0089:
						num6 = num5;
						while (true)
						{
							switch (num6)
							{
							case 0:
								break;
							case 2:
								goto IL_007a;
							case 991:
								continue;
							case 11:
								goto IL_0107;
							default:
								goto IL_0157;
							case 1:
								goto IL_0166;
							}
							break;
						}
						goto IL_005b;
						IL_00f3:
						return (byte)result2 != 0;
						IL_0107:
						if (ex is IOException)
						{
							num5 = 2;
							goto IL_0089;
						}
						if (ex is UnauthorizedAccessException)
						{
							goto IL_007a;
						}
						goto IL_0166;
						IL_005b:
						result2 = (flag ? 1 : 0);
						goto IL_00f3;
						IL_0166:
						flag = false;
						goto IL_005b;
					})();
				}).Invoke())
				{
					if (localBattleHistoryForm.dJs2ChOLkD(_003C_003E8__1.kXy0c1quFNP))
					{
						localBattleHistoryForm.yQN9uk01d8.Text = "本机录制目录暂不可读，请重试。";
					}
				}
				finally
				{
					if (num7 < 0 && !localBattleHistoryForm.IsDisposed)
					{
						localBattleHistoryForm.JXU9K9BFS7.Enabled = true;
					}
				}
				end_IL_006e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

		static ReloadAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly CombatCatalog? wiu9bhSZPV;

	private readonly Func<bool> s689ycxni6;

	private readonly CancellationTokenSource F4P9gkYy5Z;

	private CancellationTokenSource? BGk9HeliuX;

	private readonly ListView LpU90K3GsX;

	private readonly TextBox qMQ9ECHhsN;

	private readonly Label yQN9uk01d8;

	private readonly Button JXU9K9BFS7;

	[CompilerGenerated]
	private readonly uint zQg9P0KaRw;

	[SpecialName]
	[CompilerGenerated]
	internal uint sbI2ftLnwc()
	{
		return zQg9P0KaRw;
	}

	internal LocalBattleHistoryForm(uint P_0, CombatCatalog? catalog, Func<bool> P_2)
	{
		F4P9gkYy5Z = new CancellationTokenSource();
		LpU90K3GsX = new ListView
		{
			Dock = DockStyle.Fill,
			View = View.Details,
			MultiSelect = false,
			FullRowSelect = true,
			HideSelection = false,
			HeaderStyle = ColumnHeaderStyle.Nonclickable
		};
		qMQ9ECHhsN = new TextBox
		{
			Dock = DockStyle.Fill,
			Multiline = true,
			ReadOnly = true,
			MaxLength = 0,
			ScrollBars = ScrollBars.Vertical,
			BackColor = SystemColors.Window
		};
		yQN9uk01d8 = new Label
		{
			Dock = DockStyle.Fill,
			TextAlign = ContentAlignment.MiddleLeft
		};
		JXU9K9BFS7 = new Button
		{
			Text = "刷新",
			AutoSize = true
		};
		zQg9P0KaRw = P_0;
		wiu9bhSZPV = catalog;
		s689ycxni6 = P_2;
		Text = "奶龙回影 · 本机天梯战绩";
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		base.AutoScaleMode = AutoScaleMode.Dpi;
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(920, 560);
		MinimumSize = new Size(700, 380);
		base.ShowInTaskbar = false;
		base.MinimizeBox = false;
		BufferedTableLayoutPanel bufferedTableLayoutPanel = new BufferedTableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(12),
			ColumnCount = 2,
			RowCount = 2
		};
		bufferedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
		bufferedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		base.Controls.Add(bufferedTableLayoutPanel);
		BufferedTableLayoutPanel bufferedTableLayoutPanel2 = new BufferedTableLayoutPanel
		{
			Dock = DockStyle.Fill,
			AutoSize = true,
			ColumnCount = 2
		};
		bufferedTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		bufferedTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		bufferedTableLayoutPanel2.Controls.Add(yQN9uk01d8, 0, 0);
		bufferedTableLayoutPanel2.Controls.Add(JXU9K9BFS7, 1, 0);
		bufferedTableLayoutPanel.Controls.Add(bufferedTableLayoutPanel2, 0, 0);
		bufferedTableLayoutPanel.SetColumnSpan(bufferedTableLayoutPanel2, 2);
		LpU90K3GsX.Columns.Add("开战时间");
		LpU90K3GsX.Columns.Add("对手昵称");
		LpU90K3GsX.Columns.Add("对手账号");
		LpU90K3GsX.SizeChanged += delegate
		{
			x5m2mlCTlZ();
		};
		bufferedTableLayoutPanel.Controls.Add(LpU90K3GsX, 0, 1);
		bufferedTableLayoutPanel.Controls.Add(qMQ9ECHhsN, 1, 1);
		x5m2mlCTlZ();
		base.Shown += [AsyncStateMachine(typeof(ConstructorCallback11_1StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback11_1StateMachine stateMachine = default(ConstructorCallback11_1StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		JXU9K9BFS7.Click += [AsyncStateMachine(typeof(ConstructorCallback11_2StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback11_2StateMachine stateMachine = default(ConstructorCallback11_2StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		LpU90K3GsX.SelectedIndexChanged += [AsyncStateMachine(typeof(ConstructorCallback11_3StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback11_3StateMachine stateMachine = default(ConstructorCallback11_3StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		ClientThemeManager.j9Ey0EZQ9HN(this);
		base.HandleCreated += delegate
		{
			ClientAppearanceSettings.xsS6Omi003(this, ClientThemeManager.DGayE0bpXES);
		};
	}

	private void x5m2mlCTlZ()
	{
		int num = Math.Max(0, LpU90K3GsX.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4);
		LpU90K3GsX.Columns[0].Width = num * 43 / 100;
		LpU90K3GsX.Columns[2].Width = num * 23 / 100;
		LpU90K3GsX.Columns[1].Width = num - LpU90K3GsX.Columns[0].Width - LpU90K3GsX.Columns[2].Width;
	}

	[AsyncStateMachine(typeof(ReloadAsyncStateMachine))]
	private Task pLC2t3TGeh()
	{
		ReloadAsyncStateMachine stateMachine = default(ReloadAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(LoadSelectionAsyncStateMachine))]
	private Task I0t2waBDhp()
	{
		LoadSelectionAsyncStateMachine stateMachine = default(LoadSelectionAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private bool dJs2ChOLkD(CancellationToken P_0)
	{
		if (!P_0.IsCancellationRequested && !base.IsDisposed && !base.Disposing)
		{
			if (!s689ycxni6())
			{
				Close();
				return false;
			}
			return true;
		}
		return false;
	}

	private string kVB2hW5XjI(BattleRecordingReader.Match P_0, BattleRecordingReader.Detail P_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = P_1.Result switch
		{
			2 => "胜", 
			1 => "负", 
			3 => "逃跑", 
			null => "未记录结算", 
			_ => "已结束，结果未识别", 
		};
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
		handler.AppendLiteral("开战  ");
		handler.AppendFormatted(GJo29Tld4b(P_0));
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
		handler.AppendLiteral("结果  ");
		handler.AppendFormatted(value);
		stringBuilder4.Append(ref handler);
		uint? num = P_1.LastRound;
		if (num.HasValue)
		{
			uint valueOrDefault = num.GetValueOrDefault();
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
			handler.AppendLiteral("\u3000已记录至第 ");
			handler.AppendFormatted(valueOrDefault);
			handler.AppendLiteral(" 回合");
			stringBuilder5.Append(ref handler);
		}
		stringBuilder.AppendLine().AppendLine().AppendLine("开战阵容");
		Ccd2XUaawe(stringBuilder, "我方", P_1.Opening.MyInfo);
		Ccd2XUaawe(stringBuilder, "对方", P_1.Opening.RivalInfo);
		stringBuilder.AppendLine("逐回合动作（来自本机录制的结算记录）");
		uint? num2 = null;
		foreach (BattleRecordingReader.Move item in P_1.Moves)
		{
			bool flag = item.Player == P_0.Account;
			ObjCombatInfo p_ = (flag ? P_1.Opening.MyInfo : P_1.Opening.RivalInfo);
			string text;
			switch (item.Kind)
			{
			case 2:
				text = "换上 " + bJ92ROM0UI(p_, (int)item.Value);
				break;
			default:
				text = null;
				break;
			case 4:
				text = "逃跑";
				break;
			case 1:
			case 5:
				if (item.Value == 0)
				{
					goto default;
				}
				text = "使用 " + gPv2NEFBg9(item.Value) + (item.Miss ? "（未命中）" : (item.Critical ? "（暴击）" : ""));
				break;
			case 3:
				text = "使用道具 " + (wiu9bhSZPV?.Item(item.Value)?.Name ?? $"#{item.Value}");
				break;
			}
			string text2 = text;
			if (text2 != null)
			{
				if (num2 != item.Round)
				{
					stringBuilder2 = stringBuilder.AppendLine();
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(5, 1, stringBuilder2);
					handler.AppendLiteral("第 ");
					handler.AppendFormatted(item.Round);
					handler.AppendLiteral(" 回合");
					stringBuilder6.AppendLine(ref handler);
					num2 = item.Round;
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
				handler.AppendLiteral("  ");
				handler.AppendFormatted(flag ? "我方" : "对方");
				handler.AppendLiteral(" ");
				handler.AppendFormatted(bJ92ROM0UI(p_, item.Slot));
				handler.AppendLiteral(" · ");
				handler.AppendFormatted(text2);
				stringBuilder7.AppendLine(ref handler);
			}
		}
		if (!num2.HasValue)
		{
			stringBuilder.AppendLine("没有可显示的动作。");
		}
		return stringBuilder.ToString();
	}

	private void Ccd2XUaawe(StringBuilder P_0, string P_1, ObjCombatInfo P_2)
	{
		StringBuilder stringBuilder = P_0;
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(12, 4, stringBuilder);
		handler.AppendFormatted(P_1);
		handler.AppendLiteral("  ");
		handler.AppendFormatted(dbO22KQno4(P_2.NickName));
		handler.AppendLiteral("（");
		handler.AppendFormatted(P_2.Id);
		handler.AppendLiteral("）\u3000守护兽精力 +");
		handler.AppendFormatted(P_2.Guardian.Energy);
		stringBuilder2.AppendLine(ref handler);
		foreach (SpiritInfo spirit in P_2.Spirits)
		{
			stringBuilder = P_0;
			StringBuilder stringBuilder3 = stringBuilder;
			handler = new StringBuilder.AppendInterpolatedStringHandler(13, 5, stringBuilder);
			handler.AppendLiteral("  ");
			handler.AppendFormatted(spirit.Index);
			handler.AppendLiteral(". ");
			handler.AppendFormatted(EkG2QauDiQ(spirit.Id));
			handler.AppendLiteral("\u3000Lv.");
			handler.AppendFormatted(spirit.Level);
			handler.AppendLiteral("\u3000HP ");
			handler.AppendFormatted(spirit.CurHp);
			handler.AppendLiteral("/");
			handler.AppendFormatted(spirit.MaxHp);
			stringBuilder3.AppendLine(ref handler);
			if (spirit.Skills.Count > 0)
			{
				P_0.AppendLine("     " + string.Join(" / ", spirit.Skills.Select((SpiritSkillInfo spiritSkillInfo) => $"{gPv2NEFBg9(spiritSkillInfo.Id)}（PP {spiritSkillInfo.PpLeft}）")));
			}
		}
		P_0.AppendLine();
	}

	private string bJ92ROM0UI(ObjCombatInfo P_0, int P_1)
	{
		CallbackScope18_0 CS_0024_003C_003E8__locals5 = new CallbackScope18_0();
		CS_0024_003C_003E8__locals5.S2s0rEbKypE = P_1;
		SpiritInfo spiritInfo = P_0.Spirits.FirstOrDefault((SpiritInfo pet) => pet.Index == CS_0024_003C_003E8__locals5.S2s0rEbKypE);
		if (spiritInfo != null)
		{
			return $"{CS_0024_003C_003E8__locals5.S2s0rEbKypE}号 {EkG2QauDiQ(spiritInfo.Id)}";
		}
		if (CS_0024_003C_003E8__locals5.S2s0rEbKypE <= 0)
		{
			return "";
		}
		return $"{CS_0024_003C_003E8__locals5.S2s0rEbKypE}号位";
	}

	private string EkG2QauDiQ(uint P_0)
	{
		object obj = wiu9bhSZPV?.Spirit(P_0)?.Name;
		if (obj == null)
		{
			obj = $"#{P_0}";
		}
		return (string)obj;
	}

	private string gPv2NEFBg9(uint P_0)
	{
		object obj = wiu9bhSZPV?.Skill(P_0)?.Name;
		if (obj == null)
		{
			obj = $"#{P_0}";
		}
		return (string)obj;
	}

	private static string dbO22KQno4(string P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			return P_0.ReplaceLineEndings(" ");
		}
		return "昵称未记录";
	}

	private static string GJo29Tld4b(BattleRecordingReader.Match P_0)
	{
		object obj = P_0.OpenedAt?.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
		if (obj == null)
		{
			obj = "时间未记录";
		}
		return (string)obj;
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0 && !base.IsDisposed)
		{
			F4P9gkYy5Z.Cancel();
			F4P9gkYy5Z.Dispose();
		}
		base.Dispose(P_0);
	}

	[CompilerGenerated]
	private void smE2kaOFvG(object? _, EventArgs P_1)
	{
		x5m2mlCTlZ();
	}

	[CompilerGenerated]
	[AsyncStateMachine(typeof(ConstructorCallback11_1StateMachine))]
	private void M252pmA7iE(object? _, EventArgs P_1)
	{
		ConstructorCallback11_1StateMachine stateMachine = default(ConstructorCallback11_1StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	[AsyncStateMachine(typeof(ConstructorCallback11_2StateMachine))]
	private void m9Q2sFNgN4(object? _, EventArgs P_1)
	{
		ConstructorCallback11_2StateMachine stateMachine = default(ConstructorCallback11_2StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	[AsyncStateMachine(typeof(ConstructorCallback11_3StateMachine))]
	private void qJM2TaWuYo(object? _, EventArgs P_1)
	{
		ConstructorCallback11_3StateMachine stateMachine = default(ConstructorCallback11_3StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void Ntl2AIJYxy(object? _, EventArgs P_1)
	{
		ClientAppearanceSettings.xsS6Omi003(this, ClientThemeManager.DGayE0bpXES);
	}

	[CompilerGenerated]
	private string dyB21xpjBk(SpiritSkillInfo P_0)
	{
		return $"{gPv2NEFBg9(P_0.Id)}（PP {P_0.PpLeft}）";
	}

	static LocalBattleHistoryForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
