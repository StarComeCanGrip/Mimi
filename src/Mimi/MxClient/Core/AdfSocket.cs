using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core;

public sealed class AdfSocket : IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConnectAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public AdfSocket _003C_003E4__this;

		public string host;

		public int port;

		public CancellationToken ct;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AdfSocket adfSocket = _003C_003E4__this;
			try
			{
				ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
					_003C_003E1__state = -1;
				}
				else
				{
					adfSocket.ufiyI4pKoNB = new TcpClient
					{
						NoDelay = true
					};
					awaiter = adfSocket.ufiyI4pKoNB.ConnectAsync(host, port, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				awaiter.GetResult();
				adfSocket.hxLyIeILQly = adfSocket.ufiyI4pKoNB.GetStream();
				adfSocket.Endpoint = $"{host}:{port}";
				adfSocket.CioyI3AGKVm?.Invoke("connected " + adfSocket.Endpoint);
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

		static ConnectAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReadLoopAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public AdfSocket _003C_003E4__this;

		public CancellationToken ct;

		public Func<bool> keepRunning;

		private byte[] _003Cbuf_003E5__2;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AdfSocket adfSocket = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_004f;
				}
				_003Cbuf_003E5__2 = new byte[16384];
				goto IL_0217;
				IL_0217:
				if (keepRunning() && !ct.IsCancellationRequested)
				{
					goto IL_004f;
				}
				goto end_IL_0013;
				IL_004f:
				int result;
				try
				{
					ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_013e;
					}
					if (adfSocket.hxLyIeILQly != null)
					{
						awaiter = adfSocket.hxLyIeILQly.ReadAsync(_003Cbuf_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_013e;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto end_IL_008b;
					IL_013e:
					result = awaiter.GetResult();
					goto IL_01d3;
					end_IL_008b:;
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					adfSocket.CioyI3AGKVm?.Invoke("read end: " + ex2.Message);
				}
				goto end_IL_0013;
				IL_01d3:
				if (result > 0)
				{
					IEnumerator<Adf.Frame> enumerator = adfSocket.fxIyIYx5LPH.Push(_003Cbuf_003E5__2.AsSpan(0, result)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Adf.Frame current = enumerator.Current;
							adfSocket.FramesIn++;
							adfSocket.wO8yIajothB?.Invoke(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					goto IL_0217;
				}
				adfSocket.CioyI3AGKVm?.Invoke("remote closed");
				end_IL_0013:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbuf_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbuf_003E5__2 = null;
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

		static ReadLoopAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly AdfStream fxIyIYx5LPH;

	private TcpClient? ufiyI4pKoNB;

	private NetworkStream? hxLyIeILQly;

	public string Endpoint { get; private set; }

	public int FramesIn { get; private set; }

	public int FramesOut { get; private set; }

	public int Resyncs => fxIyIYx5LPH.Resyncs;

	public bool IsConnected => hxLyIeILQly != null;

	public uint Uin { get; set; }

	[CompilerGenerated]
	private Action<Adf.Frame>? wO8yIajothB;

	[CompilerGenerated]
	private Action<string>? CioyI3AGKVm;

	public event Action<Adf.Frame>? Frame
	{
		[CompilerGenerated]
		add
		{
			Action<Adf.Frame> action = wO8yIajothB;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref wO8yIajothB, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Adf.Frame> action = wO8yIajothB;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref wO8yIajothB, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? Note
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = CioyI3AGKVm;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref CioyI3AGKVm, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = CioyI3AGKVm;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref CioyI3AGKVm, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[AsyncStateMachine(typeof(ConnectAsyncStateMachine))]
	public Task ConnectAsync(string host, int port, CancellationToken ct = default(CancellationToken))
	{
		ConnectAsyncStateMachine stateMachine = default(ConnectAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.host = host;
		stateMachine.port = port;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ReadLoopAsyncStateMachine))]
	public Task ReadLoopAsync(Func<bool> keepRunning, CancellationToken ct = default(CancellationToken))
	{
		ReadLoopAsyncStateMachine stateMachine = default(ReadLoopAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.keepRunning = keepRunning;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Send(uint cmdId, ReadOnlySpan<byte> body, uint serial = 0u)
	{
		if (hxLyIeILQly == null)
		{
			return;
		}
		byte[] array = Adf.Create(cmdId, Uin, serial, body, 0).ToBytes();
		try
		{
			hxLyIeILQly.Write(array, 0, array.Length);
			hxLyIeILQly.Flush();
			FramesOut++;
			CioyI3AGKVm?.Invoke($"send cmd=0x{cmdId:X6} len={body.Length} body={Convert.ToHexString(body)}");
		}
		catch (Exception ex)
		{
			CioyI3AGKVm?.Invoke("send failed: " + ex.Message);
		}
	}

	public void Dispose()
	{
		try
		{
			hxLyIeILQly?.Dispose();
		}
		catch
		{
		}
		try
		{
			ufiyI4pKoNB?.Dispose();
		}
		catch
		{
		}
		hxLyIeILQly = null;
		ufiyI4pKoNB = null;
	}

	public AdfSocket()
	{
		fxIyIYx5LPH = new AdfStream();
		this.Endpoint = "";
	}

	static AdfSocket()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
