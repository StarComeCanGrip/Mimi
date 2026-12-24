using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public static class NewsBlocker
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ApplyAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		public bool block;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00a7;
					}
					awaiter = y0NgPgGe1Ya.WaitAsync(ct).GetAwaiter();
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
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				goto IL_00a7;
				IL_00a7:
				try
				{
					TaskAwaiter<bool> awaiter2;
					if (num != 1)
					{
						awaiter2 = VerConfig.EnsureAsync(ct).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter<bool>);
						num = (_003C_003E1__state = -1);
					}
					if (awaiter2.GetResult())
					{
						string text = VerConfig.Url("activity/1824/ui1824.swf");
						if (block)
						{
							byte[] array = K6ugPblvCIp();
							bool value = CacheInjector.Commit(text, array, ".swf", "application/x-shockwave-flash");
							UGBgPy13RXN($"block={value} {array.Length}B {text}");
						}
						else
						{
							CacheInjector.Delete(text);
							UGBgPy13RXN("off " + text);
						}
					}
					else
					{
						UGBgPy13RXN("跳过：ver.config 不可用");
					}
				}
				catch (Exception ex)
				{
					UGBgPy13RXN("ex " + ex.Message);
				}
				finally
				{
					if (num < 0)
					{
						y0NgPgGe1Ya.Release();
					}
				}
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

		static ApplyAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly SemaphoreSlim y0NgPgGe1Ya;

	private static byte[] K6ugPblvCIp()
	{
		byte[] array = new byte[15]
		{
			70, 87, 83, 6, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0
		};
		BitConverter.GetBytes(15).CopyTo(array, 4);
		array[8] = 0;
		array[9] = 0;
		array[10] = 12;
		array[11] = 1;
		array[12] = 0;
		array[13] = 0;
		array[14] = 0;
		return array;
	}

	[AsyncStateMachine(typeof(ApplyAsyncStateMachine))]
	public static Task ApplyAsync(bool block, CancellationToken ct = default(CancellationToken))
	{
		ApplyAsyncStateMachine stateMachine = default(ApplyAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.block = block;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void UGBgPy13RXN(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_cache.log"), $"{DateTime.Now:HH:mm:ss.fff} news: {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	static NewsBlocker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		y0NgPgGe1Ya = new SemaphoreSlim(1, 1);
	}
}
