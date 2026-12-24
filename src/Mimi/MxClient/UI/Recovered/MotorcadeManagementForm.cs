using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Diag;
using MxClient.Core.Motorcade;
using MxClient.UI.Controls;

namespace MxClient.UI.Recovered;

internal sealed class MotorcadeManagementForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback26_2StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public MotorcadeManagementForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MotorcadeManagementForm motorcadeManagementForm = _003C_003E4__this;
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
					awaiter = motorcadeManagementForm.s3byyvaAkqJ().GetAwaiter();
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

		static ConstructorCallback26_2StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback26_3StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public MotorcadeManagementForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MotorcadeManagementForm motorcadeManagementForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = motorcadeManagementForm.s3byyvaAkqJ().GetAwaiter();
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

		static ConstructorCallback26_3StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback26_8StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public MotorcadeManagementForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MotorcadeManagementForm motorcadeManagementForm = _003C_003E4__this;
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
					awaiter = motorcadeManagementForm.THvyy3YaT0S().GetAwaiter();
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

		static ConstructorCallback26_8StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope26_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int Q7OKLKlch3e;

			public AsyncVoidMethodBuilder RqXKLP3kMu7;

			public CallbackScope26_0 fjoKLGtJ41R;

			private TaskAwaiter UdSKL6Vq2wB;

			private void MoveNext()
			{
				int num = Q7OKLKlch3e;
				CallbackScope26_0 callbackScope26_ = fjoKLGtJ41R;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						callbackScope26_.QY908JuaUHj.SplitterDistance = callbackScope26_.QY908JuaUHj.Height * 3 / 5;
						callbackScope26_.QUx08d92i6v.clpygPJ9yJn.Text = "正在读取本机窗口…";
						callbackScope26_.QUx08d92i6v.zcwyg6QHFaw.Start();
						awaiter = Task.WhenAll(callbackScope26_.QUx08d92i6v.THvyy3YaT0S(), callbackScope26_.QUx08d92i6v.s3byyvaAkqJ()).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							Q7OKLKlch3e = 0;
							UdSKL6Vq2wB = awaiter;
							RqXKLP3kMu7.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = UdSKL6Vq2wB;
						UdSKL6Vq2wB = default(TaskAwaiter);
						Q7OKLKlch3e = -1;
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					Q7OKLKlch3e = -2;
					RqXKLP3kMu7.SetException(exception);
					return;
				}
				Q7OKLKlch3e = -2;
				RqXKLP3kMu7.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				RqXKLP3kMu7.SetStateMachine(P_0);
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

		public SplitContainer QY908JuaUHj;

		public MotorcadeManagementForm QUx08d92i6v;

		static CallbackScope26_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_0
	{
		public MotorcadeWindow BTF084E2kW2;

		static CallbackScope28_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_1
	{
		public MotorcadeWindow OuB08i8ejP2;

		static CallbackScope28_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public MotorcadeManagementForm E150876iyEw;

		public (int, uint) zUV08ngXH3q;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope34_0
	{
		public DateTime YoG083rAQ4n;

		public CancellationTokenSource U6908Vbb63y;

		static CallbackScope34_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public Action wsx08IebTj3;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LoadAttendanceAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public MotorcadeManagementForm _003C_003E4__this;

		private CallbackScope34_0 _003C_003E8__1;

		private int _003CrosterVersion_003E5__2;

		private TaskAwaiter<(Dictionary<uint, MotorcadeAttendanceStore.Totals> Totals, Dictionary<uint, string> Members)> _003C_003Eu__1;

		private void MoveNext()
		{
			bool flag = false;
			int num7 = _003C_003E1__state;
			MotorcadeManagementForm motorcadeManagementForm = _003C_003E4__this;
			try
			{
				if (num7 == 0)
				{
					goto IL_00c1;
				}
				_003C_003E8__1 = new CallbackScope34_0();
				if (!motorcadeManagementForm.AkOygYswYHF)
				{
					motorcadeManagementForm.tKgyg5RrPxD?.Cancel();
					_003C_003E8__1.U6908Vbb63y = new CancellationTokenSource();
					goto IL_00c1;
				}
				goto end_IL_0059;
				IL_00c1:
				try
				{
					if (num7 != 0)
					{
						motorcadeManagementForm.tKgyg5RrPxD = _003C_003E8__1.U6908Vbb63y;
						_003C_003E8__1.YoG083rAQ4n = motorcadeManagementForm.xNlyg0i2AIK.Value.Date;
						_003CrosterVersion_003E5__2 = motorcadeManagementForm.IpIygDhCkWT;
						motorcadeManagementForm.TshygJPk5ug = false;
						motorcadeManagementForm.AneygrMiEUQ = Array.Empty<string[]>();
						motorcadeManagementForm.Ae1ygyjpKXH.Rows.Clear();
						motorcadeManagementForm.GtuygGHUFBF.Enabled = false;
						motorcadeManagementForm.RNDygKZcaac.Text = "正在读取本机对局录制…";
					}
					try
					{
						TaskAwaiter<(Dictionary<uint, MotorcadeAttendanceStore.Totals>, Dictionary<uint, string>)> awaiter;
						if (num7 == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(TaskAwaiter<(Dictionary<uint, MotorcadeAttendanceStore.Totals>, Dictionary<uint, string>)>);
							num7 = (_003C_003E1__state = -1);
						}
						else
						{
							LoadAttendanceAsyncStateMachine callbackState1 = this;
							awaiter = Task.Run(() => (MotorcadeAttendanceStore.J2rgcDnYLr4(callbackState1._003C_003E8__1.YoG083rAQ4n, callbackState1._003C_003E8__1.U6908Vbb63y.Token), MotorcadeAttendanceStore.YpugcLl42Of()), _003C_003E8__1.U6908Vbb63y.Token).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num7 = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						(Dictionary<uint, MotorcadeAttendanceStore.Totals>, Dictionary<uint, string>) result = awaiter.GetResult();
						if (!motorcadeManagementForm.AkOygYswYHF && !_003C_003E8__1.U6908Vbb63y.IsCancellationRequested)
						{
							if (_003CrosterVersion_003E5__2 == motorcadeManagementForm.IpIygDhCkWT)
							{
								motorcadeManagementForm.mnGygSGZgL9 = result.Item2;
							}
							(motorcadeManagementForm.S29ygxv95x6, _) = result;
							motorcadeManagementForm.QkRyyZM8aQg();
							motorcadeManagementForm.LlMyyVRJs2L();
							motorcadeManagementForm.TshygJPk5ug = true;
							motorcadeManagementForm.btByyBYSCTZ();
						}
					}
					catch (OperationCanceledException)
					{
					}
					catch (Exception ex2) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						Exception ex3 = ex2;
						return ((Func<bool>)delegate
						{
							if (!(ex3 is IOException))
							{
								if (!(ex3 is UnauthorizedAccessException))
								{
									flag = false;
									goto IL_0057;
								}
							}
							flag = true;
							goto IL_0057;
							IL_0057:
							return flag;
						})();
					}).Invoke())
					{
						if (!motorcadeManagementForm.AkOygYswYHF && !_003C_003E8__1.U6908Vbb63y.IsCancellationRequested)
						{
							motorcadeManagementForm.RNDygKZcaac.Text = "读取失败，请重试。";
						}
					}
					finally
					{
						if (num7 < 0 && motorcadeManagementForm.tKgyg5RrPxD == _003C_003E8__1.U6908Vbb63y)
						{
							motorcadeManagementForm.tKgyg5RrPxD = null;
						}
					}
				}
				finally
				{
					if (num7 < 0 && _003C_003E8__1.U6908Vbb63y != null)
					{
						((IDisposable)_003C_003E8__1.U6908Vbb63y).Dispose();
					}
				}
				end_IL_0059:;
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

		static LoadAttendanceAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OnClaimLedgerClickedStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public MotorcadeManagementForm _003C_003E4__this;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MotorcadeManagementForm motorcadeManagementForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0049;
				}
				if (motorcadeManagementForm.ebZygOLZtM3 != null)
				{
					motorcadeManagementForm.ieZyyQ6CJcb("魔法账本：请求中…");
					goto IL_0049;
				}
				motorcadeManagementForm.ieZyyQ6CJcb("当前实例没有接入魔法账本。");
				goto end_IL_000f;
				IL_0049:
				try
				{
					TaskAwaiter<string> awaiter;
					if (num != 0)
					{
						awaiter = motorcadeManagementForm.ebZygOLZtM3().GetAwaiter();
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
						_003C_003Eu__1 = default(TaskAwaiter<string>);
						_003C_003E1__state = -1;
					}
					string result = awaiter.GetResult();
					motorcadeManagementForm.ieZyyQ6CJcb("魔法账本：" + result);
				}
				catch (Exception ex)
				{
					motorcadeManagementForm.ieZyyQ6CJcb("魔法账本出错：" + ex.GetType().Name);
				}
				end_IL_000f:;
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

		static OnClaimLedgerClickedStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReadWindowsAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public MotorcadeManagementForm _003C_003E4__this;

		private TaskAwaiter<MotorcadeWindow[]> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MotorcadeManagementForm motorcadeManagementForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0047;
				}
				if (!motorcadeManagementForm.r2rygdm2099 && !motorcadeManagementForm.AkOygYswYHF)
				{
					motorcadeManagementForm.r2rygdm2099 = true;
					goto IL_0047;
				}
				goto end_IL_000f;
				IL_0047:
				try
				{
					TaskAwaiter<MotorcadeWindow[]> awaiter;
					if (num != 0)
					{
						awaiter = MotorcadeWindowStatusPublisher.QZVgcuQJcCH().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<MotorcadeWindow[]>);
						num = (_003C_003E1__state = -1);
					}
					MotorcadeWindow[] result = awaiter.GetResult();
					if (!motorcadeManagementForm.AkOygYswYHF)
					{
						motorcadeManagementForm.clpygPJ9yJn.Text = $"本机窗口 {result.Length} 个 · 双击一行打开状态日志";
						if (!motorcadeManagementForm.R2qygcksdjK.SequenceEqual(result))
						{
							MotorcadeWindow[] r2qygcksdjK = motorcadeManagementForm.R2qygcksdjK;
							for (int i = 0; i < r2qygcksdjK.Length; i++)
							{
								CallbackScope28_0 CS_0024_003C_003E8__locals12 = new CallbackScope28_0();
								CS_0024_003C_003E8__locals12.BTF084E2kW2 = r2qygcksdjK[i];
								if (!result.Any((MotorcadeWindow row) => row.Slot == CS_0024_003C_003E8__locals12.BTF084E2kW2.Slot && row.Account == CS_0024_003C_003E8__locals12.BTF084E2kW2.Account))
								{
									motorcadeManagementForm.Wi4yyleQqy7(CS_0024_003C_003E8__locals12.BTF084E2kW2, "窗口已离开");
								}
							}
							r2qygcksdjK = result;
							for (int num2 = 0; num2 < r2qygcksdjK.Length; num2++)
							{
								CallbackScope28_1 CS_0024_003C_003E8__locals14 = new CallbackScope28_1();
								CS_0024_003C_003E8__locals14.OuB08i8ejP2 = r2qygcksdjK[num2];
								MotorcadeWindow motorcadeWindow = motorcadeManagementForm.R2qygcksdjK.FirstOrDefault((MotorcadeWindow p) => p.Slot == CS_0024_003C_003E8__locals14.OuB08i8ejP2.Slot && p.Account == CS_0024_003C_003E8__locals14.OuB08i8ejP2.Account);
								if (motorcadeWindow?.Status != CS_0024_003C_003E8__locals14.OuB08i8ejP2.Status)
								{
									motorcadeManagementForm.Wi4yyleQqy7(CS_0024_003C_003E8__locals14.OuB08i8ejP2, CS_0024_003C_003E8__locals14.OuB08i8ejP2.Status);
								}
								if (motorcadeWindow?.Lineup != CS_0024_003C_003E8__locals14.OuB08i8ejP2.Lineup)
								{
									motorcadeManagementForm.Wi4yyleQqy7(CS_0024_003C_003E8__locals14.OuB08i8ejP2, CS_0024_003C_003E8__locals14.OuB08i8ejP2.Lineup);
								}
							}
							motorcadeManagementForm.R2qygcksdjK = result;
							motorcadeManagementForm.LlMyyVRJs2L();
							motorcadeManagementForm.btByyBYSCTZ();
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						motorcadeManagementForm.r2rygdm2099 = false;
					}
				}
				end_IL_000f:;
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

		static ReadWindowsAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly string[] oYfyyzOU5nK;

	private readonly DataGridView Sibygb8m8t9;

	private readonly DataGridView Ae1ygyjpKXH;

	private readonly DataGridView NNAyggmckPi;

	private readonly RichTextBox hNFygHPVllu;

	private readonly DateTimePicker xNlyg0i2AIK;

	private readonly TextBox EeuygEHZxfV;

	private readonly TextBox cLEyguQSkZ0;

	private readonly Label RNDygKZcaac;

	private readonly Label clpygPJ9yJn;

	private readonly Button GtuygGHUFBF;

	private readonly System.Windows.Forms.Timer zcwyg6QHFaw;

	private readonly List<(int, uint, string, Color)> xs0ygoHi1a6;

	private readonly Dictionary<(int, uint), (Form, RichTextBox)> ocxygMQU9ex;

	private Dictionary<uint, string> mnGygSGZgL9;

	private Dictionary<uint, MotorcadeAttendanceStore.Totals> S29ygxv95x6;

	private MotorcadeWindow[] R2qygcksdjK;

	private string[][] AneygrMiEUQ;

	private CancellationTokenSource? tKgyg5RrPxD;

	private readonly Action<MotorcadeAuto.Options>? j92ygLDK9Pt;

	private readonly Func<bool>? UgWyg8D4iuT;

	private readonly Func<Task<string>>? ebZygOLZtM3;

	private int IpIygDhCkWT;

	private bool TshygJPk5ug;

	private bool r2rygdm2099;

	private bool AkOygYswYHF;

	public MotorcadeManagementForm(Action<MotorcadeAuto.Options>? startMotorcade = null, Func<bool>? P_1 = null, Func<Task<string>>? claimLedger = null)
	{
		Sibygb8m8t9 = dhfyytmQKZH("窗口", "账号", "QQ", "状态", "阵容检查");
		Ae1ygyjpKXH = dhfyytmQKZH(oYfyyzOU5nK);
		NNAyggmckPi = dhfyytmQKZH("账号", "QQ");
		hNFygHPVllu = wRAyywG8XNq();
		xNlyg0i2AIK = new DateTimePicker
		{
			Format = DateTimePickerFormat.Short,
			Width = 116
		};
		EeuygEHZxfV = new TextBox
		{
			PlaceholderText = "QQ 号码",
			MaxLength = 10,
			Width = 125
		};
		cLEyguQSkZ0 = new TextBox
		{
			PlaceholderText = "本地备注",
			MaxLength = 48,
			Width = 160
		};
		RNDygKZcaac = new Label
		{
			AutoSize = true,
			Margin = new Padding(10, 9, 0, 0)
		};
		clpygPJ9yJn = new Label
		{
			AutoSize = true,
			Margin = new Padding(4, 9, 0, 0)
		};
		GtuygGHUFBF = new Button
		{
			Text = "导出 CSV",
			AutoSize = true,
			Enabled = false
		};
		zcwyg6QHFaw = new System.Windows.Forms.Timer
		{
			Interval = 2000
		};
		xs0ygoHi1a6 = new List<(int, uint, string, Color)>();
		ocxygMQU9ex = new Dictionary<(int, uint), (Form, RichTextBox)>();
		mnGygSGZgL9 = new Dictionary<uint, string>();
		S29ygxv95x6 = new Dictionary<uint, MotorcadeAttendanceStore.Totals>();
		R2qygcksdjK = Array.Empty<MotorcadeWindow>();
		AneygrMiEUQ = Array.Empty<string[]>();
		CallbackScope26_0 CS_0024_003C_003E8__locals6 = new CallbackScope26_0();
		CS_0024_003C_003E8__locals6.QUx08d92i6v = this;
		j92ygLDK9Pt = startMotorcade;
		UgWyg8D4iuT = P_1;
		ebZygOLZtM3 = claimLedger;
		Text = "车队管理 · 奶龙微端";
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(1160, 535);
		MinimumSize = new Size(760, 405);
		base.ShowInTaskbar = false;
		base.AutoScaleMode = AutoScaleMode.None;
		BufferedPanel bufferedPanel = new BufferedPanel
		{
			Dock = DockStyle.Fill
		};
		BufferedFlowLayoutPanel bufferedFlowLayoutPanel = new BufferedFlowLayoutPanel
		{
			Dock = DockStyle.Left,
			Width = 112,
			FlowDirection = FlowDirection.TopDown,
			WrapContents = false,
			Padding = new Padding(8)
		};
		BufferedPanel bufferedPanel2 = new BufferedPanel
		{
			Dock = DockStyle.Fill
		};
		BufferedPanel bufferedPanel3 = new BufferedPanel
		{
			Dock = DockStyle.Fill
		};
		BufferedPanel bufferedPanel4 = new BufferedPanel
		{
			Dock = DockStyle.Fill
		};
		bufferedPanel.Controls.AddRange(new Control[3] { bufferedPanel2, bufferedPanel3, bufferedPanel4 });
		bufferedFlowLayoutPanel.Controls.AddRange(new Control[3]
		{
			U8fyyNPCUmi("窗口状态", bufferedPanel2.BringToFront),
			U8fyyNPCUmi("考勤表", bufferedPanel3.BringToFront),
			U8fyyNPCUmi("队伍名单", bufferedPanel4.BringToFront)
		});
		base.Controls.Add(bufferedPanel);
		base.Controls.Add(bufferedFlowLayoutPanel);
		bufferedPanel2.BringToFront();
		CS_0024_003C_003E8__locals6.QY908JuaUHj = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Horizontal
		};
		CS_0024_003C_003E8__locals6.QY908JuaUHj.Panel1.Controls.Add(Sibygb8m8t9);
		CS_0024_003C_003E8__locals6.QY908JuaUHj.Panel2.Controls.Add(hNFygHPVllu);
		bufferedPanel2.Controls.Add(CS_0024_003C_003E8__locals6.QY908JuaUHj);
		bufferedPanel2.Controls.Add(Ni6yyCBWQno(clpygPJ9yJn, U8fyyNPCUmi("浮窗日志", JTEyyqBQt18), U8fyyNPCUmi("开始车队", FAnyyh1eVSu), U8fyyNPCUmi("农场一轮", KWXyyXSSLOi), U8fyyNPCUmi("魔法账本", ixUyyRobXQL)));
		Sibygb8m8t9.SelectionChanged += delegate
		{
			insyyI4hDkT();
		};
		Sibygb8m8t9.CellDoubleClick += delegate(object? _, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				JTEyyqBQt18();
			}
		};
		bufferedPanel3.Controls.Add(Ae1ygyjpKXH);
		bufferedPanel3.Controls.Add(Ni6yyCBWQno(xNlyg0i2AIK, U8fyyNPCUmi("刷新考勤", [AsyncStateMachine(typeof(ConstructorCallback26_2StateMachine))] () =>
		{
			ConstructorCallback26_2StateMachine stateMachine = default(ConstructorCallback26_2StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		}), GtuygGHUFBF, RNDygKZcaac));
		xNlyg0i2AIK.ValueChanged += [AsyncStateMachine(typeof(ConstructorCallback26_3StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback26_3StateMachine stateMachine = default(ConstructorCallback26_3StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		GtuygGHUFBF.Click += delegate
		{
			GOsyymwELKp();
		};
		bufferedPanel4.Controls.Add(NNAyggmckPi);
		bufferedPanel4.Controls.Add(Ni6yyCBWQno(EeuygEHZxfV, cLEyguQSkZ0, U8fyyNPCUmi("保存成员", delegate
		{
			HslyyUH8pAj(P_0: false);
		}), U8fyyNPCUmi("移除成员", delegate
		{
			HslyyUH8pAj(P_0: true);
		})));
		NNAyggmckPi.CellClick += delegate(object? _, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0 && NNAyggmckPi.Rows[e.RowIndex].Tag is uint key)
			{
				EeuygEHZxfV.Text = key.ToString(CultureInfo.InvariantCulture);
				cLEyguQSkZ0.Text = mnGygSGZgL9[key];
			}
		};
		zcwyg6QHFaw.Tick += [AsyncStateMachine(typeof(ConstructorCallback26_8StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback26_8StateMachine stateMachine = default(ConstructorCallback26_8StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		base.Shown += [AsyncStateMachine(typeof(CallbackScope26_0.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope26_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope26_0.AsyncCallbackStateMachine);
			stateMachine.RqXKLP3kMu7 = AsyncVoidMethodBuilder.Create();
			stateMachine.fjoKLGtJ41R = CS_0024_003C_003E8__locals6;
			stateMachine.Q7OKLKlch3e = -1;
			stateMachine.RqXKLP3kMu7.Start(ref stateMachine);
		};
	}

	protected override void OnFormClosed(FormClosedEventArgs P_0)
	{
		AkOygYswYHF = true;
		zcwyg6QHFaw.Dispose();
		tKgyg5RrPxD?.Cancel();
		base.OnFormClosed(P_0);
	}

	[AsyncStateMachine(typeof(ReadWindowsAsyncStateMachine))]
	private Task THvyy3YaT0S()
	{
		ReadWindowsAsyncStateMachine stateMachine = default(ReadWindowsAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void LlMyyVRJs2L()
	{
		MotorcadeWindow motorcadeWindow = Sibygb8m8t9.CurrentRow?.Tag as MotorcadeWindow;
		Sibygb8m8t9.Rows.Clear();
		MotorcadeWindow[] r2qygcksdjK = R2qygcksdjK;
		MotorcadeWindow[] array = r2qygcksdjK;
		foreach (MotorcadeWindow motorcadeWindow2 in array)
		{
			int index = Sibygb8m8t9.Rows.Add($"窗口 {motorcadeWindow2.Slot}", lawyyjyeFA3(motorcadeWindow2.Account, motorcadeWindow2), (motorcadeWindow2.Account == 0) ? "—" : motorcadeWindow2.Account.ToString(CultureInfo.InvariantCulture), motorcadeWindow2.Status, motorcadeWindow2.Lineup);
			Sibygb8m8t9.Rows[index].Tag = motorcadeWindow2;
			if (motorcadeWindow2.Slot == motorcadeWindow?.Slot)
			{
				Sibygb8m8t9.CurrentCell = Sibygb8m8t9.Rows[index].Cells[0];
			}
		}
		insyyI4hDkT();
	}

	private void Wi4yyleQqy7(MotorcadeWindow P_0, string P_1)
	{
		Color color;
		switch (P_1)
		{
		case "战斗中":
		case "已结束":
			color = Color.LightGreen;
			break;
		case "窗口已离开":
		case "匹配中":
			color = Color.Khaki;
			break;
		default:
			color = Color.Gainsboro;
			break;
		}
		Color item = color;
		xs0ygoHi1a6.Add((P_0.Slot, P_0.Account, $"[{DateTime.Now:HH:mm:ss}] {P_1}", item));
		if (xs0ygoHi1a6.Count > 240)
		{
			xs0ygoHi1a6.RemoveAt(0);
		}
		if (ocxygMQU9ex.TryGetValue((P_0.Slot, P_0.Account), out var value))
		{
			q33yyWZOiIM(value.Item2, P_0.Slot, P_0.Account);
		}
	}

	private void insyyI4hDkT()
	{
		if (Sibygb8m8t9.CurrentRow?.Tag is MotorcadeWindow motorcadeWindow)
		{
			q33yyWZOiIM(hNFygHPVllu, motorcadeWindow.Slot, motorcadeWindow.Account);
		}
		else
		{
			hNFygHPVllu.Text = "选择一个窗口查看本次打开车队页后的状态记录。";
		}
	}

	private void q33yyWZOiIM(RichTextBox P_0, int P_1, uint P_2)
	{
		P_0.Clear();
		foreach (var item in xs0ygoHi1a6)
		{
			if (item.Item1 == P_1 && item.Item2 == P_2)
			{
				P_0.SelectionColor = item.Item4;
				P_0.AppendText(item.Item3 + Environment.NewLine);
			}
		}
		P_0.SelectionStart = P_0.TextLength;
		P_0.ScrollToCaret();
	}

	private void JTEyyqBQt18()
	{
		CallbackScope33_0 CS_0024_003C_003E8__locals6 = new CallbackScope33_0();
		CS_0024_003C_003E8__locals6.E150876iyEw = this;
		if (!(Sibygb8m8t9.CurrentRow?.Tag is MotorcadeWindow motorcadeWindow))
		{
			return;
		}
		CS_0024_003C_003E8__locals6.zUV08ngXH3q = (motorcadeWindow.Slot, motorcadeWindow.Account);
		if (!ocxygMQU9ex.TryGetValue(CS_0024_003C_003E8__locals6.zUV08ngXH3q, out var value))
		{
			ClientSurfaceForm clientSurfaceForm = new ClientSurfaceForm
			{
				Text = $"窗口 {motorcadeWindow.Slot} · {lawyyjyeFA3(motorcadeWindow.Account, motorcadeWindow)}",
				ClientSize = new Size(400, 230),
				ShowInTaskbar = false,
				StartPosition = FormStartPosition.CenterParent
			};
			RichTextBox richTextBox = wRAyywG8XNq();
			clientSurfaceForm.Controls.Add(richTextBox);
			clientSurfaceForm.FormClosed += delegate
			{
				CS_0024_003C_003E8__locals6.E150876iyEw.ocxygMQU9ex.Remove(CS_0024_003C_003E8__locals6.zUV08ngXH3q);
			};
			ocxygMQU9ex.Add(CS_0024_003C_003E8__locals6.zUV08ngXH3q, (clientSurfaceForm, richTextBox));
			q33yyWZOiIM(richTextBox, motorcadeWindow.Slot, motorcadeWindow.Account);
			clientSurfaceForm.Show(this);
		}
		else
		{
			value.Item1.Activate();
		}
	}

	[AsyncStateMachine(typeof(LoadAttendanceAsyncStateMachine))]
	private Task s3byyvaAkqJ()
	{
		LoadAttendanceAsyncStateMachine stateMachine = default(LoadAttendanceAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void btByyBYSCTZ()
	{
		if (TshygJPk5ug)
		{
			Dictionary<uint, MotorcadeWindow> dictionary = (from row in R2qygcksdjK
				where row.Account != 0
				group row by row.Account).ToDictionary((IGrouping<uint, MotorcadeWindow> group) => group.Key, (IGrouping<uint, MotorcadeWindow> group) => group.First());
			uint[] array = mnGygSGZgL9.Keys.Union(S29ygxv95x6.Keys).Union(dictionary.Keys).Order()
				.ToArray();
			AneygrMiEUQ = new string[array.Length][];
			Ae1ygyjpKXH.Rows.Clear();
			for (int num = 0; num < array.Length; num++)
			{
				uint num2 = array[num];
				MotorcadeWindow valueOrDefault = dictionary.GetValueOrDefault(num2);
				MotorcadeAttendanceStore.Totals valueOrDefault2 = S29ygxv95x6.GetValueOrDefault(num2);
				AneygrMiEUQ[num] = new string[9]
				{
					(num + 1).ToString(),
					lawyyjyeFA3(num2, valueOrDefault),
					num2.ToString(CultureInfo.InvariantCulture),
					string.IsNullOrEmpty(valueOrDefault?.Rank) ? "—" : valueOrDefault.Rank,
					string.IsNullOrEmpty(valueOrDefault?.PeakRank) ? "—" : valueOrDefault.PeakRank,
					$"{valueOrDefault2.igw0TICiM3t()}/{valueOrDefault2.f7r0TtFqv4x()}",
					valueOrDefault2.bhp0TvkAivc().ToString(),
					valueOrDefault2.yn80TZT5qi6().ToString(),
					valueOrDefault?.Status ?? "未连接"
				};
				DataGridViewRowCollection rows = Ae1ygyjpKXH.Rows;
				object[] array2 = AneygrMiEUQ[num];
				object[] values = array2;
				rows.Add(values);
			}
			RNDygKZcaac.Text = $"共 {AneygrMiEUQ.Length} 个账号 · 仅统计本机录制的完整结算";
			GtuygGHUFBF.Enabled = AneygrMiEUQ.Length != 0;
		}
	}

	private string lawyyjyeFA3(uint P_0, MotorcadeWindow? row)
	{
		if (mnGygSGZgL9.TryGetValue(P_0, out var value) && value.Length > 0)
		{
			return value;
		}
		if (!string.IsNullOrWhiteSpace(row?.Name))
		{
			return row.Name;
		}
		return "—";
	}

	private void QkRyyZM8aQg()
	{
		NNAyggmckPi.Rows.Clear();
		foreach (KeyValuePair<uint, string> item in mnGygSGZgL9.OrderBy((KeyValuePair<uint, string> pair) => pair.Key))
		{
			int index = NNAyggmckPi.Rows.Add(lawyyjyeFA3(item.Key, null), item.Key.ToString(CultureInfo.InvariantCulture));
			NNAyggmckPi.Rows[index].Tag = item.Key;
		}
	}

	private void HslyyUH8pAj(bool P_0)
	{
		if (uint.TryParse(EeuygEHZxfV.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result != 0)
		{
			try
			{
				MotorcadeAttendanceStore.PcOgc8iBajT(result, P_0 ? null : cLEyguQSkZ0.Text.Trim());
				IpIygDhCkWT++;
				mnGygSGZgL9 = MotorcadeAttendanceStore.YpugcLl42Of();
				if (P_0)
				{
					EeuygEHZxfV.Clear();
					cLEyguQSkZ0.Clear();
				}
				QkRyyZM8aQg();
				LlMyyVRJs2L();
				btByyBYSCTZ();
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
				ThemedMessageBox.KxVDa71I1h(this, "队伍名单保存失败，请重试。", Text);
				return;
			}
		}
		ThemedMessageBox.KxVDa71I1h(this, "请输入有效的 QQ 号码。", Text);
	}

	private void GOsyymwELKp()
	{
		if (!TshygJPk5ug || AneygrMiEUQ.Length == 0)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(MotorcadeAttendanceStore.rR4gceuFyu8());
			using SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "导出本机考勤",
				Filter = "CSV 文件 (*.csv)|*.csv",
				DefaultExt = "csv",
				FileName = xNlyg0i2AIK.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv",
				InitialDirectory = MotorcadeAttendanceStore.rR4gceuFyu8()
			};
			string[][] aneygrMiEUQ = AneygrMiEUQ;
			if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
			{
				MotorcadeAttendanceStore.ST4gcJjkBXl(saveFileDialog.FileName, oYfyyzOU5nK, aneygrMiEUQ);
			}
		}
		catch (EncoderFallbackException)
		{
			ThemedMessageBox.KxVDa71I1h(this, "某些账号名称含 GBK 无法表示的字符。可以在队伍名单中设置备注后重试。", Text);
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception ex3 = ex2;
			return ((Func<bool>)(() => (ex3 is IOException || ex3 is UnauthorizedAccessException) ? true : false))();
		}).Invoke())
		{
			ThemedMessageBox.KxVDa71I1h(this, "考勤导出失败，请检查目标文件是否正在使用。", Text);
		}
	}

	private static DataGridView dhfyytmQKZH(params string[] columns)
	{
		DataGridView dataGridView = new DataGridView
		{
			Dock = DockStyle.Fill,
			ReadOnly = true,
			RowHeadersVisible = false,
			MultiSelect = false,
			AllowUserToAddRows = false,
			AllowUserToDeleteRows = false,
			AllowUserToResizeRows = false,
			SelectionMode = DataGridViewSelectionMode.FullRowSelect,
			AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
		};
		foreach (string headerText in columns)
		{
			dataGridView.Columns.Add(new DataGridViewTextBoxColumn
			{
				HeaderText = headerText,
				SortMode = DataGridViewColumnSortMode.NotSortable
			});
		}
		return dataGridView;
	}

	private static RichTextBox wRAyywG8XNq()
	{
		return new RichTextBox
		{
			Dock = DockStyle.Fill,
			ReadOnly = true,
			ScrollBars = RichTextBoxScrollBars.Vertical,
			BackColor = Color.FromArgb(34, 34, 34),
			ForeColor = Color.Gainsboro,
			DetectUrls = false
		};
	}

	private static FlowLayoutPanel Ni6yyCBWQno(params Control[] controls)
	{
		BufferedFlowLayoutPanel bufferedFlowLayoutPanel = new BufferedFlowLayoutPanel();
		bufferedFlowLayoutPanel.Dock = DockStyle.Top;
		bufferedFlowLayoutPanel.Height = 38;
		bufferedFlowLayoutPanel.Padding = new Padding(4);
		bufferedFlowLayoutPanel.WrapContents = false;
		bufferedFlowLayoutPanel.Controls.AddRange(controls);
		return bufferedFlowLayoutPanel;
	}

	private void FAnyyh1eVSu()
	{
		if (j92ygLDK9Pt == null)
		{
			ThemedMessageBox.KxVDa71I1h(this, "当前实例没有接入车队自动化。", Text);
			return;
		}
		j92ygLDK9Pt(new MotorcadeAuto.Options
		{
			KeyValue = 0u,
			Deadline = DateTime.Now,
			AllMembers = new HashSet<uint>(),
			MoleMembers = new HashSet<uint>()
		});
		ieZyyQ6CJcb("已点「开始车队」，看状态栏与 %TEMP%\\mx_battle.log");
	}

	private void KWXyyXSSLOi()
	{
		if (UgWyg8D4iuT == null)
		{
			ieZyyQ6CJcb("当前实例没有接入农场。");
		}
		else
		{
			ieZyyQ6CJcb(UgWyg8D4iuT() ? "农场已开始，脱战状态下才会发" : "没法开始：正在战斗/匹配，或上一轮还没跑完");
		}
	}

	[AsyncStateMachine(typeof(OnClaimLedgerClickedStateMachine))]
	private void ixUyyRobXQL()
	{
		OnClaimLedgerClickedStateMachine stateMachine = default(OnClaimLedgerClickedStateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	private void ieZyyQ6CJcb(string P_0)
	{
		hNFygHPVllu.SelectionStart = hNFygHPVllu.TextLength;
		hNFygHPVllu.AppendText($"{DateTime.Now:HH:mm:ss} {P_0}{Environment.NewLine}");
		hNFygHPVllu.SelectionStart = hNFygHPVllu.TextLength;
		hNFygHPVllu.ScrollToCaret();
	}

	private static Button U8fyyNPCUmi(string P_0, Action P_1)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals2 = new CallbackScope47_0();
		CS_0024_003C_003E8__locals2.wsx08IebTj3 = P_1;
		Button button = new Button();
		button.Text = P_0;
		button.AutoSize = true;
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals2.wsx08IebTj3();
		};
		return button;
	}

	static MotorcadeManagementForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		oYfyyzOU5nK = new string[9] { "序号", "账号", "QQ", "当前段位", "最高段位", "胜场/总场", "负场", "其他结算", "状态" };
	}

	[CompilerGenerated]
	private void LJfyy2OoBhB(object? _, EventArgs P_1)
	{
		insyyI4hDkT();
	}

	[CompilerGenerated]
	private void RWiyy9E3JcZ(object? _, DataGridViewCellEventArgs P_1)
	{
		if (P_1.RowIndex >= 0)
		{
			JTEyyqBQt18();
		}
	}

	[AsyncStateMachine(typeof(ConstructorCallback26_2StateMachine))]
	[CompilerGenerated]
	private void uJlyykPgUkB()
	{
		ConstructorCallback26_2StateMachine stateMachine = default(ConstructorCallback26_2StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	[AsyncStateMachine(typeof(ConstructorCallback26_3StateMachine))]
	private void aFnyypRr0BL(object? _, EventArgs P_1)
	{
		ConstructorCallback26_3StateMachine stateMachine = default(ConstructorCallback26_3StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void qkWyysToOuG(object? _, EventArgs P_1)
	{
		GOsyymwELKp();
	}

	[CompilerGenerated]
	private void elJyyTeAQWW()
	{
		HslyyUH8pAj(P_0: false);
	}

	[CompilerGenerated]
	private void UAhyyAxaHpp()
	{
		HslyyUH8pAj(P_0: true);
	}

	[CompilerGenerated]
	private void Otoyy1lSZ6v(object? _, DataGridViewCellEventArgs P_1)
	{
		if (P_1.RowIndex >= 0 && NNAyggmckPi.Rows[P_1.RowIndex].Tag is uint key)
		{
			EeuygEHZxfV.Text = key.ToString(CultureInfo.InvariantCulture);
			cLEyguQSkZ0.Text = mnGygSGZgL9[key];
		}
	}

	[CompilerGenerated]
	[AsyncStateMachine(typeof(ConstructorCallback26_8StateMachine))]
	private void yDcyyfwDHCa(object? _, EventArgs P_1)
	{
		ConstructorCallback26_8StateMachine stateMachine = default(ConstructorCallback26_8StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}
}
