using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;

using MxClient.UI.Recovered;
using MxClient.Core.Diagnostics;

namespace MxClient.UI.Recovered;

internal static class DiagnosticExportDialog
{
	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public string EuuH2tA1vu0;

		public CallbackScope5_0()
		{
		}

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ShowAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public IWin32Window owner;

		private CallbackScope5_0 _003C_003E8__1;

		private SaveFileDialog _003Cpicker_003E5__2;

		private TaskAwaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_0030;
				}
				if (!kFVdnRhOIY)
				{
					kFVdnRhOIY = true;
					goto IL_0030;
				}
				goto end_IL_0024;
				IL_0030:
				try
				{
					if (num != 0)
					{
						_003C_003E8__1 = new CallbackScope5_0();
						Delegate[] array = RQtdapWd3C?.GetInvocationList() ?? Array.Empty<Delegate>();
						int num2 = 0;
						while (num2 < array.Length)
						{
							Delegate obj = array[num2];
							try
							{
								((Action)obj)();
							}
							catch
							{
							}
							num2++;
						}
						_003Cpicker_003E5__2 = new SaveFileDialog
						{
							Title = "保存奶龙诊断包",
							Filter = "诊断压缩包 (*.zip)|*.zip",
							DefaultExt = "zip",
							AddExtension = true,
							FileName = $"奶龙诊断-{DateTime.Now:yyyyMMdd-HHmmss}.zip"
						};
					}
					try
					{
						TaskAwaiter<int> awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(TaskAwaiter<int>);
							num = (_003C_003E1__state = -1);
							goto IL_00e3;
						}
						if (_003Cpicker_003E5__2.ShowDialog(owner) == DialogResult.OK)
						{
							_003C_003E8__1.EuuH2tA1vu0 = _003Cpicker_003E5__2.FileName;
							ExceptionDiagnostics.neggxWHy6IB("export-requested", ExceptionDiagnostics.SFPgxqJyY4E());
							var callbackState1 = this;
awaiter = Task.Run(() => ExceptionDiagnostics.q4TgxB6kIeB(callbackState1._003C_003E8__1.EuuH2tA1vu0)).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00e3;
						}
						goto end_IL_0097;
						IL_00e3:
						int result = awaiter.GetResult();
						ThemedMessageBox.KxVDa71I1h(owner, (result == 0) ? "暂时没有可导出的诊断记录。" : ("诊断包已保存。你可以先查看，再把 ZIP 文件发给维护者。\n\n" + _003C_003E8__1.EuuH2tA1vu0), "奶龙微端 · 导出诊断", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						goto IL_0036;
						end_IL_0097:;
					}
					finally
					{
						if (num < 0 && _003Cpicker_003E5__2 != null)
						{
							((IDisposable)_003Cpicker_003E5__2).Dispose();
						}
					}
					goto end_IL_0030;
					IL_0036:
					_003C_003E8__1 = null;
					_003Cpicker_003E5__2 = null;
					end_IL_0030:;
				}
				catch (Exception ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					bool flag = default(bool);
					if (!(ex is IOException) && !(ex is UnauthorizedAccessException))
					{
						if (!(ex is ArgumentException))
						{
							flag = false;
							goto IL_02c7;
						}
					}
					flag = true;
					goto IL_02c7;
					IL_02c7:
					return flag;
				}).Invoke())
				{
					ThemedMessageBox.KxVDa71I1h(owner, "无法保存诊断包，请换一个可写入的目录再试。", "奶龙微端 · 导出诊断", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				finally
				{
					if (num < 0)
					{
						kFVdnRhOIY = false;
					}
				}
				end_IL_0024:;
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
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		static ShowAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static bool kFVdnRhOIY;

	[CompilerGenerated]
	private static Action? RQtdapWd3C;

	[SpecialName]
	[CompilerGenerated]
	internal static void hNXdi9myah(Action? P_0)
	{
		Action action = RQtdapWd3C;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref RQtdapWd3C, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void IeidFG4RMW(Action? P_0)
	{
		Action action = RQtdapWd3C;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref RQtdapWd3C, value, action2);
		}
		while ((object)action != action2);
	}

	[AsyncStateMachine(typeof(ShowAsyncStateMachine))]
	public static Task AlLde3mvIH(IWin32Window P_0)
	{
		ShowAsyncStateMachine stateMachine = default(ShowAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.owner = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	static DiagnosticExportDialog()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
