using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Net.Recovered;

namespace MxClient.Core.Net;

public sealed class AdfRelay : IDisposable, IAsyncDisposable
{
	private sealed class RelayConnection
	{
		private sealed class Handshake : IEquatable<Handshake>
		{

			[CompilerGenerated]
			private Type NEKK8X3EYx4
			{
				[CompilerGenerated]
				get
				{
					return typeof(Handshake);
				}
			}

			public RelayStreamKind Kind { get; init; }

			[CompilerGenerated]
			private byte[] tvgK8AEUEmx;

			[CompilerGenerated]
			private byte[] dcqK814IGEs;

			public Handshake(RelayStreamKind P_0, byte[] P_1, byte[] P_2)
			{
				this.Kind = P_0;
				tvgK8AEUEmx = P_1;
				dcqK814IGEs = P_2;
			}

			[SpecialName]
			[CompilerGenerated]
			public byte[] LSvK8N5pZur()
			{
				return tvgK8AEUEmx;
			}

			[SpecialName]
			[CompilerGenerated]
			public void uK7K82EwgMh(byte[] P_0)
			{
				tvgK8AEUEmx = P_0;
			}

			[SpecialName]
			[CompilerGenerated]
			public byte[] lF7K8kQq35F()
			{
				return dcqK814IGEs;
			}

			[SpecialName]
			[CompilerGenerated]
			public void ANGK8pTRkYq(byte[] P_0)
			{
				dcqK814IGEs = P_0;
			}

			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Handshake");
				stringBuilder.Append(" { ");
				if (ynCK8tW0s03(stringBuilder))
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('}');
				return stringBuilder.ToString();
			}

			[CompilerGenerated]
			private bool ynCK8tW0s03(StringBuilder P_0)
			{
				RuntimeHelpers.EnsureSufficientExecutionStack();
				P_0.Append("Kind = ");
				P_0.Append(Kind.ToString());
				P_0.Append(", ClientInitial = ");
				P_0.Append(LSvK8N5pZur());
				P_0.Append(", ServerInitial = ");
				P_0.Append(lF7K8kQq35F());
				return true;
			}

			[CompilerGenerated]
			public static bool operator !=(Handshake? P_0, Handshake? P_1)
			{
				return !(P_0 == P_1);
			}

			[CompilerGenerated]
			public static bool operator ==(Handshake? P_0, Handshake? P_1)
			{
				if ((object)P_0 != P_1)
				{
					return P_0?.Equals(P_1) ?? false;
				}
				return true;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return ((EqualityComparer<Type>.Default.GetHashCode(NEKK8X3EYx4) * -1521134295 + EqualityComparer<RelayStreamKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(tvgK8AEUEmx)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(dcqK814IGEs);
			}

			[CompilerGenerated]
			public override bool Equals(object? P_0)
			{
				return Equals(P_0 as Handshake);
			}

			[CompilerGenerated]
			public bool Equals(Handshake? P_0)
			{
				if ((object)this != P_0)
				{
					if ((object)P_0 != null && NEKK8X3EYx4 == P_0.NEKK8X3EYx4 && EqualityComparer<RelayStreamKind>.Default.Equals(this.Kind, P_0.Kind) && EqualityComparer<byte[]>.Default.Equals(tvgK8AEUEmx, P_0.tvgK8AEUEmx))
					{
						return EqualityComparer<byte[]>.Default.Equals(dcqK814IGEs, P_0.dcqK814IGEs);
					}
					return false;
				}
				return true;
			}

			[CompilerGenerated]
			public Handshake yFAK8wJSivI()
			{
				return new Handshake(this);
			}

			[CompilerGenerated]
			private Handshake(Handshake P_0)
			{
				this.Kind = P_0.Kind;
				tvgK8AEUEmx = P_0.tvgK8AEUEmx;
				dcqK814IGEs = P_0.dcqK814IGEs;
			}

			[CompilerGenerated]
			public void SPuK8CSLjGJ(out RelayStreamKind P_0, out byte[] P_1, out byte[] P_2)
			{
				P_0 = Kind;
				P_1 = LSvK8N5pZur();
				P_2 = lF7K8kQq35F();
			}

			static Handshake()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[CompilerGenerated]
		private sealed class CallbackScope20_0
		{
			public Handshake abIKObdrmy4;

			public CancellationTokenSource VkWKOyGfsxh;

			public Socket NlEKOgHupdq;

			public RelayConnection vPcKOHdM9rb;

			static CallbackScope20_0()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct AdfPumpAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public bool fromClient;

			public RelayConnection _003C_003E4__this;

			public byte[] initial;

			public CancellationToken ct;

			private Socket _003Csrc_003E5__2;

			private SerializedSocketWriter _003Cdst_003E5__3;

			private PacketByteBuffer _003Cqueue_003E5__4;

			private byte[] _003CreadBuf_003E5__5;

			private bool _003Craw_003E5__6;

			private bool _003CprefaceDone_003E5__7;

			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__3;

			private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__4;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				try
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter3;
					ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter4;
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
					ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
					bool result;
					int num2;
					Adf.Frame p_;
					byte[] p_2;
					int result2;
					byte[] array2;
					switch (num)
					{
					case 0:
						awaiter3 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_02ef;
					case 3:
						awaiter4 = _003C_003Eu__4;
						_003C_003Eu__4 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_04e1;
					case 2:
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_01c5;
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_01b7;
					case 5:
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0261;
					case 4:
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_02e1;
					default:
						{
							_003Csrc_003E5__2 = (fromClient ? relayConnection.exN0RwOf3R8 : relayConnection.vIL0RCZfcNd);
							_003Cdst_003E5__3 = (fromClient ? relayConnection.exg0RXknVhm : relayConnection.KqL0RhqeU9c);
							_003Cqueue_003E5__4 = new PacketByteBuffer(initial.Length + 4096);
							_003Cqueue_003E5__4.aWDggPCOw42(initial);
							_003CreadBuf_003E5__5 = new byte[16384];
							_003Craw_003E5__6 = false;
							_003CprefaceDone_003E5__7 = !fromClient;
							goto IL_01d3;
						}
						IL_01c5:
						awaiter.GetResult();
						goto IL_026f;
						IL_01b7:
						awaiter2.GetResult();
						goto IL_0318;
						IL_0261:
						awaiter.GetResult();
						goto IL_01d3;
						IL_01d3:
						if (_003Craw_003E5__6)
						{
							goto IL_026f;
						}
						if (!_003CprefaceDone_003E5__7)
						{
							awaiter3 = relayConnection.xsP0RdcKoMv(_003Cqueue_003E5__4, _003Cdst_003E5__3, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_02ef;
						}
						goto IL_0303;
						IL_026f:
						awaiter4 = _003Csrc_003E5__2.ReceiveAsync(_003CreadBuf_003E5__5, SocketFlags.None, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter4.IsCompleted)
						{
							_003C_003E1__state = 3;
							_003C_003Eu__4 = awaiter4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						goto IL_04e1;
						IL_02e1:
						awaiter.GetResult();
						break;
						IL_02ef:
						result = awaiter3.GetResult();
						_003CprefaceDone_003E5__7 = result;
						goto IL_0303;
						IL_0303:
						if (_003CprefaceDone_003E5__7)
						{
							goto IL_0318;
						}
						goto IL_026f;
						IL_0318:
						(num2, p_, p_2) = gi60RICJ5Nf(_003Cqueue_003E5__4);
						if (num2 != 0)
						{
							if (num2 >= 0)
							{
								_003Cqueue_003E5__4.qNfgg6tUHSs(num2);
								awaiter2 = relayConnection.fd10RnvmDk1(fromClient, p_, p_2, _003Cdst_003E5__3, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									_003C_003E1__state = 1;
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_01b7;
							}
							_003Craw_003E5__6 = true;
							Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.yH2ggbsMATe);
						}
						if (_003Craw_003E5__6 || _003Cqueue_003E5__4.oGjggojVLe3() > relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.MaxBuffered)
						{
							if (!_003Craw_003E5__6)
							{
								Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.yH2ggbsMATe);
							}
							_003Craw_003E5__6 = true;
							byte[] array = _003Cqueue_003E5__4.hC4ggGvpN3W();
							if (array.Length != 0)
							{
								awaiter = relayConnection.RpR0RlV91H3(fromClient, _003Cdst_003E5__3, array, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (awaiter.IsCompleted)
								{
									goto IL_01c5;
								}
								_003C_003E1__state = 2;
								_003C_003Eu__3 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						goto IL_026f;
						IL_04e1:
						result2 = awaiter4.GetResult();
						if (result2 != 0)
						{
							if (!_003Craw_003E5__6)
							{
								_003Cqueue_003E5__4.aWDggPCOw42(_003CreadBuf_003E5__5.AsSpan(0, result2));
								goto IL_01d3;
							}
							awaiter = relayConnection.RpR0RlV91H3(fromClient, _003Cdst_003E5__3, _003CreadBuf_003E5__5.AsSpan(0, result2).ToArray(), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_003C_003E1__state = 5;
								_003C_003Eu__3 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0261;
						}
						if (_003Craw_003E5__6 || _003Cqueue_003E5__4.oGjggojVLe3() <= 0)
						{
							break;
						}
						array2 = _003Cqueue_003E5__4.hC4ggGvpN3W();
						awaiter = relayConnection.RpR0RlV91H3(fromClient, _003Cdst_003E5__3, array2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 4;
							_003C_003Eu__3 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_02e1;
					}
					_003Cdst_003E5__3.BwK0Qyufxg7();
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Csrc_003E5__2 = null;
					_003Cdst_003E5__3 = null;
					_003Cqueue_003E5__4 = null;
					_003CreadBuf_003E5__5 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Csrc_003E5__2 = null;
				_003Cdst_003E5__3 = null;
				_003Cqueue_003E5__4 = null;
				_003CreadBuf_003E5__5 = null;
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

			static AdfPumpAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct ConnectAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public CancellationToken ct;

			public TimeSpan timeout;

			public Socket socket;

			public IPEndPoint target;

			private CancellationTokenSource _003Ccts_003E5__2;

			private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				try
				{
					if (num != 0)
					{
						_003Ccts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct);
					}
					try
					{
						if (num != 0 && timeout > TimeSpan.Zero)
						{
							_003Ccts_003E5__2.CancelAfter(timeout);
						}
						try
						{
							ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
							if (num == 0)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								awaiter = socket.ConnectAsync(target, _003Ccts_003E5__2.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						catch (OperationCanceledException) when (!ct.IsCancellationRequested)
						{
							throw new TimeoutException($"relay connect timeout after {timeout.TotalMilliseconds:0} ms");
						}
					}
					finally
					{
						if (num < 0 && _003Ccts_003E5__2 != null)
						{
							((IDisposable)_003Ccts_003E5__2).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Ccts_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Ccts_003E5__2 = null;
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
		private struct DispatchAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public RelayConnection _003C_003E4__this;

			public Adf.Frame frame;

			public bool fromClient;

			public byte[] original;

			public SerializedSocketWriter dst;

			public CancellationToken ct;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					switch (num)
					{
					case 0:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						break;
					case 2:
						try
						{
							if (num != 2)
							{
								awaiter = relayConnection.SHo0Ra8mb9N(fromClient, frame, original, dst, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							else
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							awaiter.GetResult();
						}
						finally
						{
							if (num < 0)
							{
								relayConnection.YIP0R2hLr12.Release();
							}
						}
						goto end_IL_0011;
					default:
						if (relayConnection._matchRetryPolicy != null && LadderMatchRetryPolicy.RequiresSerializedDispatch(frame.Head.CmdId))
						{
							awaiter = relayConnection.YIP0R2hLr12.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0249;
						}
						awaiter = relayConnection.SHo0Ra8mb9N(fromClient, frame, original, dst, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							break;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					case 1:
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0249;
						}
						IL_0249:
						awaiter.GetResult();
						goto case 2;
					}
					awaiter.GetResult();
					end_IL_0011:;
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

			static DispatchAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct DispatchCoreAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public bool fromClient;

			public RelayConnection _003C_003E4__this;

			public Adf.Frame frame;

			public byte[] original;

			public SerializedSocketWriter dst;

			public CancellationToken ct;

			private RelayDecision _003Cdecision_003E5__2;

			private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
					ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
					IReadOnlyList<Adf.Frame> toClient;
					int num3;
					bool flag;
					switch (num)
					{
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_04a1;
					case 2:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						break;
					default:
					{
						if (fromClient)
						{
							Interlocked.Increment(ref relayConnection.kI20Rsx9qZu);
							Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.OZ1gyscGFWN);
						}
						else
						{
							Interlocked.Increment(ref relayConnection.WhU0RTBKe2F);
							Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.vUQgyTyNSK7);
						}
						if (fromClient || relayConnection.pMs0RRGihMD == null)
						{
							goto IL_02f3;
						}
						Func<Adf.Frame, int> holdInboundMs = relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.HoldInboundMs;
						if (holdInboundMs == null)
						{
							goto IL_02f3;
						}
						int num2 = 0;
						try
						{
							num2 = holdInboundMs(frame);
						}
						catch (Exception ex)
						{
							relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.HoldLog?.Invoke("hold policy failed: " + ex.Message);
						}
						if (num2 <= 0)
						{
							relayConnection.pMs0RRGihMD.FlushEarly();
							goto IL_02f3;
						}
						if (!relayConnection.pMs0RRGihMD.Hold(original, num2))
						{
							goto IL_02f3;
						}
						relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.HoldLog?.Invoke($"hold {num2}ms cmd=0x{frame.Head.CmdId:X6} len={original.Length}");
						Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.psXgy1LyohI);
						goto end_IL_003e;
					}
					case 0:
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
							_003C_003E1__state = -1;
							goto IL_027b;
						}
						IL_027b:
						awaiter.GetResult();
						goto IL_0284;
						IL_02f3:
						try
						{
							_003Cdecision_003E5__2 = relayConnection._matchRetryPolicy?.OnFrame(fromClient, frame) ?? relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.Policy.Decide(fromClient, frame);
						}
						catch
						{
							Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.IYwgyzLKlKl);
							_003Cdecision_003E5__2 = RelayDecision.Pass;
						}
						toClient = _003Cdecision_003E5__2.ToClient;
						if (toClient == null || toClient.Count <= 0)
						{
							toClient = _003Cdecision_003E5__2.ToServer;
							num3 = ((toClient != null && toClient.Count > 0) ? 1 : 0);
						}
						else
						{
							num3 = 1;
						}
						flag = (byte)num3 != 0;
						if (!_003Cdecision_003E5__2.Forward)
						{
							if (!(!flag & fromClient))
							{
								if (!flag)
								{
									Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.psXgy1LyohI);
								}
							}
							else
							{
								Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.ae3gyAuNiAv);
							}
							goto IL_0284;
						}
						awaiter = relayConnection.RpR0RlV91H3(fromClient, dst, original, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_027b;
						IL_04a1:
						awaiter2.GetResult();
						awaiter2 = relayConnection.ybq0R3aA2cJ(_003Cdecision_003E5__2.ToServer, relayConnection.exg0RXknVhm, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 2;
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						break;
						IL_0284:
						awaiter2 = relayConnection.ybq0R3aA2cJ(_003Cdecision_003E5__2.ToClient, relayConnection.KqL0RhqeU9c, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_04a1;
					}
					awaiter2.GetResult();
					end_IL_003e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Cdecision_003E5__2 = default(RelayDecision);
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Cdecision_003E5__2 = default(RelayDecision);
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

			static DispatchCoreAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct EmitAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public IReadOnlyList<Adf.Frame> frames;

			public SerializedSocketWriter sink;

			public CancellationToken ct;

			public RelayConnection _003C_003E4__this;

			private IEnumerator<Adf.Frame> _003C_003E7__wrap1;

			private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0062;
					}
					if (frames != null && frames.Count > 0)
					{
						_003C_003E7__wrap1 = frames.GetEnumerator();
						goto IL_0062;
					}
					goto end_IL_000e;
					IL_0062:
					try
					{
						if (num != 0)
						{
							goto IL_00ab;
						}
						ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0091;
						IL_0091:
						awaiter.GetResult();
						Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.yIPgyfmBl9D);
						goto IL_00ab;
						IL_00ab:
						if (_003C_003E7__wrap1.MoveNext())
						{
							Adf.Frame current = _003C_003E7__wrap1.Current;
							awaiter = sink.UeX0QbWTkjt(current.ToBytes(), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (awaiter.IsCompleted)
							{
								goto IL_0091;
							}
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap1 != null)
						{
							_003C_003E7__wrap1.Dispose();
						}
					}
					_003C_003E7__wrap1 = null;
					end_IL_000e:;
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

			static EmitAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct GuardAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Func<Task> pump;

			public CancellationTokenSource pumps;

			public RelayConnection _003C_003E4__this;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				try
				{
					try
					{
						ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							_003C_003E1__state = -1;
						}
						else
						{
							awaiter = pump().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					catch (Exception p_)
					{
						if (!pumps.IsCancellationRequested && !hut0RBu5EJH(p_) && relayConnection.aiY0RpfXAsV == null)
						{
							relayConnection.aiY0RpfXAsV = PVd0RjI9cAt(p_);
						}
						try
						{
							pumps.Cancel();
						}
						catch
						{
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

			static GuardAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct HandshakeAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<Handshake> _003C_003Et__builder;

			public RelayConnection _003C_003E4__this;

			public CancellationToken ct;

			private byte[] _003CcBuf_003E5__2;

			private byte[] _003CsBuf_003E5__3;

			private Stopwatch _003Cclock_003E5__4;

			private ConfiguredTaskAwaitable<byte[]?>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				Handshake result2;
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
					ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter;
					byte[] result;
					byte[] result3;
					byte[] result4;
					switch (num)
					{
					case 0:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_00f2;
					case 3:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_037e;
					case 2:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_038c;
					default:
						_003CcBuf_003E5__2 = Array.Empty<byte>();
						_003CsBuf_003E5__3 = Array.Empty<byte>();
						_003Cclock_003E5__4 = Stopwatch.StartNew();
						goto IL_012d;
					case 1:
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
							_003C_003E1__state = -1;
							goto IL_0332;
						}
						IL_00f2:
						result = awaiter.GetResult();
						if (result != null)
						{
							_003CcBuf_003E5__2 = result;
							goto IL_01b6;
						}
						result2 = new Handshake(RelayStreamKind.Raw, _003CcBuf_003E5__2, _003CsBuf_003E5__3);
						goto end_IL_0011;
						IL_022c:
						if (_003CsBuf_003E5__3.Length != 0)
						{
							result2 = new Handshake(mkU0RWyHgBj(_003CsBuf_003E5__3), _003CcBuf_003E5__2, _003CsBuf_003E5__3);
						}
						else
						{
							if (jGa0ROvdZBP(relayConnection.exN0RwOf3R8) || jGa0ROvdZBP(relayConnection.vIL0RCZfcNd))
							{
								break;
							}
							if (!(_003Cclock_003E5__4.Elapsed >= relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.FirstByteTimeout))
							{
								awaiter2 = Task.Delay(2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									_003C_003E1__state = 3;
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_037e;
							}
							result2 = new Handshake(RelayStreamKind.Raw, _003CcBuf_003E5__2, _003CsBuf_003E5__3);
						}
						goto end_IL_0011;
						IL_01b6:
						if (_003CcBuf_003E5__2.Length != 0)
						{
							awaiter = relayConnection.Wae0RJRYAr4(_003CcBuf_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (awaiter.IsCompleted)
							{
								goto IL_0332;
							}
							_003C_003E1__state = 1;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_03c7;
						IL_037e:
						awaiter2.GetResult();
						goto IL_012d;
						IL_0332:
						result3 = awaiter.GetResult();
						_003CcBuf_003E5__2 = result3;
						if (_003CcBuf_003E5__2.Length == 0)
						{
							goto IL_03c7;
						}
						result2 = new Handshake(mkU0RWyHgBj(_003CcBuf_003E5__2), _003CcBuf_003E5__2, _003CsBuf_003E5__3);
						goto end_IL_0011;
						IL_012d:
						if (_003CcBuf_003E5__2.Length != 0 || relayConnection.exN0RwOf3R8.Available <= 0)
						{
							goto IL_01b6;
						}
						awaiter = hec0R8kvSen(relayConnection.exN0RwOf3R8, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_00f2;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
						IL_038c:
						result4 = awaiter.GetResult();
						if (result4 != null)
						{
							_003CsBuf_003E5__3 = result4;
							goto IL_022c;
						}
						result2 = new Handshake(RelayStreamKind.Raw, _003CcBuf_003E5__2, _003CsBuf_003E5__3);
						goto end_IL_0011;
						IL_03c7:
						if (_003CsBuf_003E5__3.Length != 0 || relayConnection.vIL0RCZfcNd.Available <= 0)
						{
							goto IL_022c;
						}
						awaiter = hec0R8kvSen(relayConnection.vIL0RCZfcNd, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 2;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_038c;
					}
					result2 = new Handshake(RelayStreamKind.Raw, _003CcBuf_003E5__2, _003CsBuf_003E5__3);
					end_IL_0011:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003CcBuf_003E5__2 = null;
					_003CsBuf_003E5__3 = null;
					_003Cclock_003E5__4 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003CcBuf_003E5__2 = null;
				_003CsBuf_003E5__3 = null;
				_003Cclock_003E5__4 = null;
				_003C_003Et__builder.SetResult(result2);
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

			static HandshakeAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct RawPumpAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public byte[] initial;

			public RelayConnection _003C_003E4__this;

			public bool fromClient;

			public SerializedSocketWriter dst;

			public CancellationToken ct;

			public Socket src;

			private byte[] _003Cbuf_003E5__2;

			private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				try
				{
					ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter2;
					ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
					int result;
					switch (num)
					{
					case 2:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_025d;
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_019d;
					default:
						if (initial.Length != 0)
						{
							awaiter = relayConnection.RpR0RlV91H3(fromClient, dst, initial, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_023b;
						}
						goto IL_0248;
					case 0:
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
							_003C_003E1__state = -1;
							goto IL_023b;
						}
						IL_012e:
						awaiter2 = src.ReceiveAsync(_003Cbuf_003E5__2, SocketFlags.None, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_019d;
						IL_019d:
						result = awaiter2.GetResult();
						if (result == 0)
						{
							dst.BwK0Qyufxg7();
							break;
						}
						awaiter = relayConnection.RpR0RlV91H3(fromClient, dst, _003Cbuf_003E5__2.AsMemory(0, result), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 2;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_025d;
						IL_023b:
						awaiter.GetResult();
						goto IL_0248;
						IL_0248:
						_003Cbuf_003E5__2 = new byte[16384];
						goto IL_012e;
						IL_025d:
						awaiter.GetResult();
						goto IL_012e;
					}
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

			static RawPumpAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct ReadAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncValueTaskMethodBuilder<int> _003C_003Et__builder;

			public CancellationToken ct;

			public TimeSpan timeout;

			public Socket socket;

			public Memory<byte> buffer;

			public string stage;

			private CancellationTokenSource _003Ccts_003E5__2;

			private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				int result;
				try
				{
					if (num != 0)
					{
						_003Ccts_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct);
					}
					try
					{
						if (num != 0 && timeout > TimeSpan.Zero)
						{
							_003Ccts_003E5__2.CancelAfter(timeout);
						}
						try
						{
							ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter;
							if (num != 0)
							{
								awaiter = socket.ReceiveAsync(buffer, SocketFlags.None, _003Ccts_003E5__2.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
								_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							result = awaiter.GetResult();
						}
						catch (OperationCanceledException) when (!ct.IsCancellationRequested)
						{
							throw new TimeoutException($"relay {stage} timeout after {timeout.TotalMilliseconds:0} ms");
						}
					}
					finally
					{
						if (num < 0 && _003Ccts_003E5__2 != null)
						{
							((IDisposable)_003Ccts_003E5__2).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Ccts_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Ccts_003E5__2 = null;
				_003C_003Et__builder.SetResult(result);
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

			static ReadAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct ReadChunkAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

			public Socket socket;

			public CancellationToken ct;

			private byte[] _003Cbuf_003E5__2;

			private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				byte[] result2;
				try
				{
					ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter;
					if (num != 0)
					{
						_003Cbuf_003E5__2 = new byte[16384];
						awaiter = socket.ReceiveAsync(_003Cbuf_003E5__2, SocketFlags.None, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
					}
					int result = awaiter.GetResult();
					result2 = ((result == 0) ? null : _003Cbuf_003E5__2[..result]);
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
				_003C_003Et__builder.SetResult(result2);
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

			static ReadChunkAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct ReadPreambleAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<IPEndPoint> _003C_003Et__builder;

			public RelayConnection _003C_003E4__this;

			public CancellationToken ct;

			private byte[] _003Cbuf_003E5__2;

			private int _003Cgot_003E5__3;

			private Stopwatch _003Cclock_003E5__4;

			private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				IPEndPoint result;
				try
				{
					ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0064;
					}
					_003Cbuf_003E5__2 = new byte[6];
					_003Cgot_003E5__3 = 0;
					_003Cclock_003E5__4 = Stopwatch.StartNew();
					goto IL_0096;
					IL_0096:
					if (_003Cgot_003E5__3 < 6)
					{
						TimeSpan timeSpan = relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.PreambleTimeout - _003Cclock_003E5__4.Elapsed;
						if (!(timeSpan <= TimeSpan.Zero))
						{
							awaiter = ASN0RqJxbhP(relayConnection.exN0RwOf3R8, _003Cbuf_003E5__2.AsMemory(_003Cgot_003E5__3), timeSpan, ct, "preamble").ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (awaiter.IsCompleted)
							{
								goto IL_0064;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						throw new TimeoutException("preamble timeout");
					}
					if (!TryParsePreamble(_003Cbuf_003E5__2, out var target))
					{
						throw new IOException("bad preamble");
					}
					result = target;
					goto end_IL_0011;
					IL_0064:
					int result2 = awaiter.GetResult();
					if (result2 == 0)
					{
						throw new IOException("client closed before preamble");
					}
					_003Cgot_003E5__3 += result2;
					goto IL_0096;
					end_IL_0011:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Cbuf_003E5__2 = null;
					_003Cclock_003E5__4 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Cbuf_003E5__2 = null;
				_003Cclock_003E5__4 = null;
				_003C_003Et__builder.SetResult(result);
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

			static ReadPreambleAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct ResolveTargetAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<IPEndPoint> _003C_003Et__builder;

			public RelayConnection _003C_003E4__this;

			public CancellationToken ct;

			private Func<IPEndPoint, IPEndPoint?> _003Cresolve_003E5__2;

			private IPEndPoint _003Cpeer_003E5__3;

			private Stopwatch _003Cclock_003E5__4;

			private ConfiguredTaskAwaitable<IPEndPoint>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				IPEndPoint result;
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					ConfiguredTaskAwaitable<IPEndPoint>.ConfiguredTaskAwaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							_003C_003E1__state = -1;
							goto IL_0134;
						}
						_003Cresolve_003E5__2 = relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.ResolveTarget;
						if (_003Cresolve_003E5__2 != null)
						{
							_003Cpeer_003E5__3 = relayConnection.exN0RwOf3R8.RemoteEndPoint as IPEndPoint;
							_003Cclock_003E5__4 = Stopwatch.StartNew();
							goto IL_013d;
						}
						awaiter2 = relayConnection.F3J0RiGFRvq(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<IPEndPoint>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
					}
					result = awaiter2.GetResult();
					goto end_IL_0024;
					IL_013d:
					IPEndPoint iPEndPoint = ((_003Cpeer_003E5__3 == null) ? null : _003Cresolve_003E5__2(_003Cpeer_003E5__3));
					if (iPEndPoint == null)
					{
						if (!(_003Cclock_003E5__4.Elapsed >= relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.ResolveTimeout))
						{
							awaiter = Task.Delay(2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0134;
						}
						throw new IOException("relay: no target registered for " + (_003Cpeer_003E5__3?.ToString() ?? "?"));
					}
					result = iPEndPoint;
					goto end_IL_0024;
					IL_0134:
					awaiter.GetResult();
					goto IL_013d;
					end_IL_0024:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Cresolve_003E5__2 = null;
					_003Cpeer_003E5__3 = null;
					_003Cclock_003E5__4 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Cresolve_003E5__2 = null;
				_003Cpeer_003E5__3 = null;
				_003Cclock_003E5__4 = null;
				_003C_003Et__builder.SetResult(result);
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

			static ResolveTargetAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct RunAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<RelaySessionInfo> _003C_003Et__builder;

			public RelayConnection _003C_003E4__this;

			public CancellationToken ct;

			private CallbackScope20_0 _003C_003E8__1;

			private Task _003Cup_003E5__2;

			private Task _003Cdown_003E5__3;

			private ConfiguredTaskAwaitable<IPEndPoint>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private ConfiguredTaskAwaitable<Handshake?>.ConfiguredTaskAwaiter _003C_003Eu__3;

			private ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter _003C_003Eu__4;

			private CancellationTokenSource _003Cdrain_003E5__4;

			private Task _003Cboth_003E5__5;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection CS_0024_003C_003E8__locals36 = _003C_003E4__this;
				RelaySessionInfo result;
				try
				{
					try
					{
						ConfiguredTaskAwaitable<Handshake>.ConfiguredTaskAwaiter awaiter3;
						ConfiguredTaskAwaitable<IPEndPoint>.ConfiguredTaskAwaiter awaiter2;
						Func<uint, uint, int> getMatchRetryGeneration;
						IPEndPoint iPEndPoint;
						Func<IPEndPoint, bool> allowTarget;
						Handshake result2;
						ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
						switch (num)
						{
						case 2:
							awaiter3 = _003C_003Eu__3;
							_003C_003Eu__3 = default(ConfiguredTaskAwaitable<Handshake>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_03c5;
						case 0:
							awaiter2 = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<IPEndPoint>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_029f;
						default:
							_003C_003E8__1 = new CallbackScope20_0();
							_003C_003E8__1.vPcKOHdM9rb = CS_0024_003C_003E8__locals36;
							awaiter2 = CS_0024_003C_003E8__locals36.U4H0RLGjntU(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_029f;
						case 1:
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_013b;
						case 3:
						case 4:
						case 5:
							break;
							IL_013b:
							awaiter.GetResult();
							CS_0024_003C_003E8__locals36.KqL0RhqeU9c = new SerializedSocketWriter(CS_0024_003C_003E8__locals36.exN0RwOf3R8);
							CS_0024_003C_003E8__locals36.exg0RXknVhm = new SerializedSocketWriter(_003C_003E8__1.NlEKOgHupdq);
							if (CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.fc8gyZDvyLn.HoldInboundMs != null)
							{
								CS_0024_003C_003E8__locals36.pMs0RRGihMD = new InboundHoldQueue(delegate(byte[] P_0)
								{
									CS_0024_003C_003E8__locals36.KqL0RhqeU9c.UeX0QbWTkjt(P_0, CancellationToken.None).AsTask().GetAwaiter()
										.GetResult();
								}, CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.fc8gyZDvyLn.HoldLog);
							}
							getMatchRetryGeneration = CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.fc8gyZDvyLn.GetMatchRetryGeneration;
							if (getMatchRetryGeneration != null)
							{
								CS_0024_003C_003E8__locals36.zKJ0RQi9alp = new InboundHoldQueue(delegate(byte[] P_0)
								{
									CS_0024_003C_003E8__locals36.KqL0RhqeU9c.UeX0QbWTkjt(P_0, CancellationToken.None).AsTask().GetAwaiter()
										.GetResult();
								});
								CS_0024_003C_003E8__locals36._matchRetryPolicy = new LadderMatchRetryPolicy(getMatchRetryGeneration, CS_0024_003C_003E8__locals36.zKJ0RQi9alp, CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.fc8gyZDvyLn.MatchRetryNotice);
							}
							awaiter3 = CS_0024_003C_003E8__locals36.sKE0RD23PkV(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_03c5;
							IL_029f:
							iPEndPoint = (CS_0024_003C_003E8__locals36.nLI0RkdIhGh = awaiter2.GetResult());
							allowTarget = CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.fc8gyZDvyLn.AllowTarget;
							if (allowTarget == null || allowTarget(iPEndPoint))
							{
								_003C_003E8__1.NlEKOgHupdq = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
								{
									NoDelay = true
								};
								CS_0024_003C_003E8__locals36.vIL0RCZfcNd = _003C_003E8__1.NlEKOgHupdq;
								awaiter = svV0RvEj3tY(_003C_003E8__1.NlEKOgHupdq, iPEndPoint, CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.fc8gyZDvyLn.ConnectTimeout, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_013b;
							}
							result = CS_0024_003C_003E8__locals36.rGS0RrrrTBw("target rejected: " + iPEndPoint);
							goto end_IL_001d;
							IL_03c5:
							result2 = awaiter3.GetResult();
							_003C_003E8__1.abIKObdrmy4 = result2;
							if ((object)_003C_003E8__1.abIKObdrmy4 != null)
							{
								CS_0024_003C_003E8__locals36.nQs0R9W60GJ = _003C_003E8__1.abIKObdrmy4.Kind;
								switch (CS_0024_003C_003E8__locals36.nQs0R9W60GJ)
								{
								case RelayStreamKind.Adf:
									Interlocked.Increment(ref CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.frqgy9jQqty);
									break;
								case RelayStreamKind.Tls:
									Interlocked.Increment(ref CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.TxvgykqRbJw);
									break;
								default:
									Interlocked.Increment(ref CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.mdygypcP1TR);
									break;
								}
								_003C_003E8__1.VkWKOyGfsxh = CancellationTokenSource.CreateLinkedTokenSource(ct);
								break;
							}
							result = CS_0024_003C_003E8__locals36.rGS0RrrrTBw(null);
							goto end_IL_001d;
						}
						try
						{
							ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter awaiter4;
							if (num == 3)
							{
								awaiter4 = _003C_003Eu__4;
								_003C_003Eu__4 = default(ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								if ((uint)(num - 4) <= 1u)
								{
									goto IL_05e2;
								}
								RunAsyncStateMachine callbackState2 = this;
								_003Cup_003E5__2 = CS_0024_003C_003E8__locals36.Tfq0RFAATCO(() => (callbackState2._003C_003E8__1.vPcKOHdM9rb.nQs0R9W60GJ != RelayStreamKind.Adf) ? callbackState2._003C_003E8__1.vPcKOHdM9rb.QGG0RVCqfxH(callbackState2._003C_003E8__1.vPcKOHdM9rb.exN0RwOf3R8, callbackState2._003C_003E8__1.vPcKOHdM9rb.exg0RXknVhm, callbackState2._003C_003E8__1.abIKObdrmy4.LSvK8N5pZur(), P_3: true, callbackState2._003C_003E8__1.VkWKOyGfsxh.Token) : callbackState2._003C_003E8__1.vPcKOHdM9rb.twf0R7UxWf0(P_0: true, callbackState2._003C_003E8__1.abIKObdrmy4.LSvK8N5pZur(), callbackState2._003C_003E8__1.VkWKOyGfsxh.Token), _003C_003E8__1.VkWKOyGfsxh);
								RunAsyncStateMachine callbackState3 = this;
								_003Cdown_003E5__3 = CS_0024_003C_003E8__locals36.Tfq0RFAATCO(() => (callbackState3._003C_003E8__1.vPcKOHdM9rb.nQs0R9W60GJ != RelayStreamKind.Adf) ? callbackState3._003C_003E8__1.vPcKOHdM9rb.QGG0RVCqfxH(callbackState3._003C_003E8__1.NlEKOgHupdq, callbackState3._003C_003E8__1.vPcKOHdM9rb.KqL0RhqeU9c, callbackState3._003C_003E8__1.abIKObdrmy4.lF7K8kQq35F(), P_3: false, callbackState3._003C_003E8__1.VkWKOyGfsxh.Token) : callbackState3._003C_003E8__1.vPcKOHdM9rb.twf0R7UxWf0(P_0: false, callbackState3._003C_003E8__1.abIKObdrmy4.lF7K8kQq35F(), callbackState3._003C_003E8__1.VkWKOyGfsxh.Token), _003C_003E8__1.VkWKOyGfsxh);
								awaiter4 = Task.WhenAny(_003Cup_003E5__2, _003Cdown_003E5__3).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter4.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__4 = awaiter4;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
									return;
								}
							}
							awaiter4.GetResult();
							_003Cdrain_003E5__4 = CancellationTokenSource.CreateLinkedTokenSource(ct);
							goto IL_05e2;
							IL_05e2:
							try
							{
								if (num != 4)
								{
									if (num == 5)
									{
										awaiter = _003C_003Eu__2;
										_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
										num = (_003C_003E1__state = -1);
										goto IL_0784;
									}
									_003Cdrain_003E5__4.CancelAfter(CS_0024_003C_003E8__locals36.CoA0RtsGQ0o.fc8gyZDvyLn.DrainTimeout);
									_003Cboth_003E5__5 = Task.WhenAll(_003Cup_003E5__2, _003Cdown_003E5__3);
									Task task = Task.Delay(-1, _003Cdrain_003E5__4.Token);
									awaiter4 = Task.WhenAny(_003Cboth_003E5__5, task).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter4.IsCompleted)
									{
										num = (_003C_003E1__state = 4);
										_003C_003Eu__4 = awaiter4;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
										return;
									}
								}
								else
								{
									awaiter4 = _003C_003Eu__4;
									_003C_003Eu__4 = default(ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter);
									num = (_003C_003E1__state = -1);
								}
								if (awaiter4.GetResult() == _003Cboth_003E5__5)
								{
									goto IL_078f;
								}
								try
								{
									_003C_003E8__1.VkWKOyGfsxh.Cancel();
								}
								catch
								{
								}
								awaiter = _003Cboth_003E5__5.ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (awaiter.IsCompleted)
								{
									goto IL_0784;
								}
								num = (_003C_003E1__state = 5);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
								IL_0784:
								awaiter.GetResult();
								goto IL_078f;
								IL_078f:
								_003Cboth_003E5__5 = null;
							}
							finally
							{
								if (num < 0 && _003Cdrain_003E5__4 != null)
								{
									((IDisposable)_003Cdrain_003E5__4).Dispose();
								}
							}
							_003Cdrain_003E5__4 = null;
							result = CS_0024_003C_003E8__locals36.rGS0RrrrTBw(CS_0024_003C_003E8__locals36.aiY0RpfXAsV);
						}
						finally
						{
							if (num < 0 && _003C_003E8__1.VkWKOyGfsxh != null)
							{
								((IDisposable)_003C_003E8__1.VkWKOyGfsxh).Dispose();
							}
						}
						end_IL_001d:;
					}
					catch (TimeoutException ex)
					{
						result = CS_0024_003C_003E8__locals36.rGS0RrrrTBw(ex.Message);
					}
					catch (Exception ex2) when (ex2 is OperationCanceledException && ct.IsCancellationRequested)
					{
						result = CS_0024_003C_003E8__locals36.rGS0RrrrTBw(null);
					}
					catch (Exception p_)
					{
						result = CS_0024_003C_003E8__locals36.rGS0RrrrTBw(PVd0RjI9cAt(p_));
					}
					finally
					{
						if (num < 0)
						{
							CS_0024_003C_003E8__locals36.evC0R5wn8mC();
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
				_003C_003Et__builder.SetResult(result);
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

			static RunAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct StripGatewayPrefaceAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

			public byte[] initial;

			public RelayConnection _003C_003E4__this;

			public CancellationToken ct;

			private byte[] _003Cexpect_003E5__2;

			private List<byte> _003Cbuf_003E5__3;

			private byte[] _003Crest_003E5__4;

			private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				byte[] result;
				try
				{
					ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
					switch (num)
					{
					case 1:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_023f;
					default:
						if (initial.Length != 0 && initial[0] == 116)
						{
							_003Cexpect_003E5__2 = Encoding.ASCII.GetBytes("tgw_l7_forward");
							_003Cbuf_003E5__3 = new List<byte>(initial.Length + 128);
							_003Cbuf_003E5__3.AddRange(initial);
							goto IL_0262;
						}
						result = initial;
						goto end_IL_0018;
					case 0:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0217;
					case 2:
						{
							byte[] array3;
							try
							{
								ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter2;
								if (num == 2)
								{
									awaiter2 = _003C_003Eu__2;
									_003C_003Eu__2 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
									num = (_003C_003E1__state = -1);
								}
								else
								{
									_003Crest_003E5__4 = new byte[16384];
									awaiter2 = ASN0RqJxbhP(relayConnection.exN0RwOf3R8, _003Crest_003E5__4, relayConnection.CoA0RtsGQ0o.fc8gyZDvyLn.FirstByteTimeout, ct, "preface").ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
								}
								int result2 = awaiter2.GetResult();
								array3 = ((result2 == 0) ? null : _003Crest_003E5__4[..result2]);
								_003Crest_003E5__4 = null;
							}
							catch (TimeoutException)
							{
								array3 = null;
							}
							if (array3 == null || array3.Length == 0)
							{
								break;
							}
							_003Cbuf_003E5__3.AddRange(array3);
							goto IL_0262;
						}
						IL_0217:
						awaiter.GetResult();
						Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.rHuggHoQQQW);
						result = _003Crest_003E5__4;
						goto end_IL_0018;
						IL_0262:
						if (sax0R449oys(_003Cbuf_003E5__3, _003Cexpect_003E5__2))
						{
							int num2 = Qic0ReZytgo(_003Cbuf_003E5__3);
							if (num2 >= 0)
							{
								byte[] array = _003Cbuf_003E5__3.GetRange(0, num2 + 4).ToArray();
								_003Crest_003E5__4 = _003Cbuf_003E5__3.GetRange(num2 + 4, _003Cbuf_003E5__3.Count - num2 - 4).ToArray();
								awaiter = relayConnection.RpR0RlV91H3(P_0: true, relayConnection.exg0RXknVhm, array, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									_003C_003E1__state = 0;
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0217;
							}
							if (_003Cbuf_003E5__3.Count > 1024)
							{
								byte[] array2 = _003Cbuf_003E5__3.ToArray();
								awaiter = relayConnection.RpR0RlV91H3(P_0: true, relayConnection.exg0RXknVhm, array2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									_003C_003E1__state = 1;
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_023f;
							}
							goto case 2;
						}
						result = _003Cbuf_003E5__3.ToArray();
						goto end_IL_0018;
						IL_023f:
						awaiter.GetResult();
						Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.rHuggHoQQQW);
						result = Array.Empty<byte>();
						goto end_IL_0018;
					}
					result = _003Cbuf_003E5__3.ToArray();
					end_IL_0018:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Cexpect_003E5__2 = null;
					_003Cbuf_003E5__3 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003Cexpect_003E5__2 = null;
				_003Cbuf_003E5__3 = null;
				_003C_003Et__builder.SetResult(result);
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

			static StripGatewayPrefaceAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct TryFlushGatewayPrefaceAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public PacketByteBuffer queue;

			public RelayConnection _003C_003E4__this;

			public SerializedSocketWriter dst;

			public CancellationToken ct;

			private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				bool result;
				try
				{
					ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0101;
					}
					int num2 = Rdf0RYpPIpI(queue);
					if (num2 >= 0)
					{
						if (num2 != 0)
						{
							byte[] array = queue.qNfgg6tUHSs(num2);
							awaiter = relayConnection.RpR0RlV91H3(P_0: true, dst, array, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0101;
						}
						result = false;
					}
					else
					{
						result = true;
					}
					goto end_IL_0011;
					IL_0101:
					awaiter.GetResult();
					Interlocked.Increment(ref relayConnection.CoA0RtsGQ0o.rHuggHoQQQW);
					result = true;
					end_IL_0011:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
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

			static TryFlushGatewayPrefaceAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct WriteCountedAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncValueTaskMethodBuilder _003C_003Et__builder;

			public SerializedSocketWriter sink;

			public ReadOnlyMemory<byte> data;

			public CancellationToken ct;

			public bool fromClient;

			public RelayConnection _003C_003E4__this;

			private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				RelayConnection relayConnection = _003C_003E4__this;
				try
				{
					ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = sink.UeX0QbWTkjt(data, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
					}
					awaiter.GetResult();
					if (!fromClient)
					{
						Interlocked.Add(ref relayConnection.yNf0R1rLjbZ, data.Length);
						Interlocked.Add(ref relayConnection.CoA0RtsGQ0o.lM2gggeeycP, data.Length);
					}
					else
					{
						Interlocked.Add(ref relayConnection.dVD0RA1JXMO, data.Length);
						Interlocked.Add(ref relayConnection.CoA0RtsGQ0o.eYeggyuFUMB, data.Length);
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

			static WriteCountedAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		private readonly AdfRelay CoA0RtsGQ0o;

		private readonly Socket exN0RwOf3R8;

		private Socket? vIL0RCZfcNd;

		private SerializedSocketWriter? KqL0RhqeU9c;

		private SerializedSocketWriter? exg0RXknVhm;

		private InboundHoldQueue? pMs0RRGihMD;

		private InboundHoldQueue? zKJ0RQi9alp;

		private LadderMatchRetryPolicy? _matchRetryPolicy;

		private readonly SemaphoreSlim YIP0R2hLr12;

		private RelayStreamKind nQs0R9W60GJ;

		private IPEndPoint? nLI0RkdIhGh;

		private string? aiY0RpfXAsV;

		private long kI20Rsx9qZu;

		private long WhU0RTBKe2F;

		private long dVD0RA1JXMO;

		private long yNf0R1rLjbZ;

		public long Id { get; }

		public RelayConnection(AdfRelay P_0, long P_1, Socket P_2)
		{
			YIP0R2hLr12 = new SemaphoreSlim(1);
			nQs0R9W60GJ = RelayStreamKind.Raw;
			CoA0RtsGQ0o = P_0;
			this.Id = P_1;
			exN0RwOf3R8 = P_2;
		}

		[AsyncStateMachine(typeof(RunAsyncStateMachine))]
		public Task<RelaySessionInfo> dmn0RcwhsDE(CancellationToken P_0)
		{
			RunAsyncStateMachine stateMachine = default(RunAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<RelaySessionInfo>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.ct = P_0;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		public RelaySessionInfo rGS0RrrrTBw(string? P_0)
		{
			return new RelaySessionInfo(Id, nQs0R9W60GJ, nLI0RkdIhGh ?? new IPEndPoint(IPAddress.Loopback, 0), Interlocked.Read(in kI20Rsx9qZu), Interlocked.Read(in WhU0RTBKe2F), Interlocked.Read(in dVD0RA1JXMO), Interlocked.Read(in yNf0R1rLjbZ), P_0);
		}

		public void evC0R5wn8mC()
		{
			try
			{
				zKJ0RQi9alp?.Dispose();
			}
			catch
			{
			}
			try
			{
				pMs0RRGihMD?.Dispose();
			}
			catch
			{
			}
			pMs0RRGihMD = null;
			try
			{
				vIL0RCZfcNd?.Dispose();
			}
			catch
			{
			}
			try
			{
				exN0RwOf3R8.Dispose();
			}
			catch
			{
			}
		}

		[AsyncStateMachine(typeof(ResolveTargetAsyncStateMachine))]
		private Task<IPEndPoint> U4H0RLGjntU(CancellationToken P_0)
		{
			ResolveTargetAsyncStateMachine stateMachine = default(ResolveTargetAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<IPEndPoint>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.ct = P_0;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(ReadChunkAsyncStateMachine))]
		private static Task<byte[]?> hec0R8kvSen(Socket P_0, CancellationToken P_1)
		{
			ReadChunkAsyncStateMachine stateMachine = default(ReadChunkAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<byte[]>.Create();
			stateMachine.socket = P_0;
			stateMachine.ct = P_1;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		private static bool jGa0ROvdZBP(Socket P_0)
		{
			try
			{
				if (P_0.Available == 0)
				{
					return P_0.Poll(0, SelectMode.SelectRead);
				}
				return false;
			}
			catch
			{
				return true;
			}
		}

		[AsyncStateMachine(typeof(HandshakeAsyncStateMachine))]
		private Task<Handshake?> sKE0RD23PkV(CancellationToken P_0)
		{
			HandshakeAsyncStateMachine stateMachine = default(HandshakeAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<Handshake>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.ct = P_0;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(StripGatewayPrefaceAsyncStateMachine))]
		private Task<byte[]> Wae0RJRYAr4(byte[] P_0, CancellationToken P_1)
		{
			StripGatewayPrefaceAsyncStateMachine stateMachine = default(StripGatewayPrefaceAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<byte[]>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.initial = P_0;
			stateMachine.ct = P_1;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(TryFlushGatewayPrefaceAsyncStateMachine))]
		private Task<bool> xsP0RdcKoMv(PacketByteBuffer P_0, SerializedSocketWriter P_1, CancellationToken P_2)
		{
			TryFlushGatewayPrefaceAsyncStateMachine stateMachine = default(TryFlushGatewayPrefaceAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.queue = P_0;
			stateMachine.dst = P_1;
			stateMachine.ct = P_2;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		private static int Rdf0RYpPIpI(PacketByteBuffer P_0)
		{
			ReadOnlySpan<byte> span = P_0.Span;
			if (span.Length == 0)
			{
				return 0;
			}
			if (span[0] != 116)
			{
				return -1;
			}
			byte[] bytes = Encoding.ASCII.GetBytes("tgw_l7_forward");
			int num = Math.Min(span.Length, bytes.Length);
			for (int i = 0; i < num; i++)
			{
				if (span[i] != bytes[i])
				{
					return -1;
				}
			}
			int num2 = 0;
			while (true)
			{
				if (num2 + 3 < span.Length)
				{
					if (span[num2] == 13 && span[num2 + 1] == 10 && span[num2 + 2] == 13 && span[num2 + 3] == 10)
					{
						break;
					}
					num2++;
					continue;
				}
				if (span.Length <= 1024)
				{
					return 0;
				}
				return -1;
			}
			return num2 + 4;
		}

		private static bool sax0R449oys(List<byte> P_0, byte[] P_1)
		{
			while (true)
			{
				int num = Math.Min(P_0.Count, P_1.Length);
				while (true)
				{
					int num2 = 0;
					while (true)
					{
						int num3;
						if (num2 >= num)
						{
							num3 = 10;
							goto IL_003b;
						}
						goto IL_008e;
						IL_003b:
						int num4 = num3;
						while (true)
						{
							switch (num4)
							{
							default:
								return false;
							case 10:
								return true;
							case 991:
								break;
							case 2:
								goto end_IL_0087;
							case 0:
								goto end_IL_00af;
							case 1:
								goto end_IL_00bc;
							}
							continue;
							end_IL_0087:
							break;
						}
						goto IL_008e;
						IL_008e:
						if (P_0[num2] == P_1[num2])
						{
							num2++;
							continue;
						}
						num3 = 3;
						goto IL_003b;
						end_IL_00af:
						break;
					}
					continue;
					end_IL_00bc:
					break;
				}
			}
		}

		private static int Qic0ReZytgo(List<byte> P_0)
		{
			int num = 0;
			while (true)
			{
				if (num + 3 >= P_0.Count)
				{
					return -1;
				}
				if (P_0[num] == 13 && P_0[num + 1] == 10 && P_0[num + 2] == 13 && P_0[num + 3] == 10)
				{
					break;
				}
				num++;
			}
			return num;
		}

		[AsyncStateMachine(typeof(ReadPreambleAsyncStateMachine))]
		private Task<IPEndPoint> F3J0RiGFRvq(CancellationToken P_0)
		{
			ReadPreambleAsyncStateMachine stateMachine = default(ReadPreambleAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<IPEndPoint>.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.ct = P_0;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(GuardAsyncStateMachine))]
		private Task Tfq0RFAATCO(Func<Task> P_0, CancellationTokenSource P_1)
		{
			GuardAsyncStateMachine stateMachine = default(GuardAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.pump = P_0;
			stateMachine.pumps = P_1;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(AdfPumpAsyncStateMachine))]
		private Task twf0R7UxWf0(bool P_0, byte[] P_1, CancellationToken P_2)
		{
			AdfPumpAsyncStateMachine stateMachine = default(AdfPumpAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.fromClient = P_0;
			stateMachine.initial = P_1;
			stateMachine.ct = P_2;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(DispatchAsyncStateMachine))]
		private Task fd10RnvmDk1(bool P_0, Adf.Frame P_1, byte[] P_2, SerializedSocketWriter P_3, CancellationToken P_4)
		{
			DispatchAsyncStateMachine stateMachine = default(DispatchAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.fromClient = P_0;
			stateMachine.frame = P_1;
			stateMachine.original = P_2;
			stateMachine.dst = P_3;
			stateMachine.ct = P_4;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(DispatchCoreAsyncStateMachine))]
		private Task SHo0Ra8mb9N(bool P_0, Adf.Frame P_1, byte[] P_2, SerializedSocketWriter P_3, CancellationToken P_4)
		{
			DispatchCoreAsyncStateMachine stateMachine = default(DispatchCoreAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.fromClient = P_0;
			stateMachine.frame = P_1;
			stateMachine.original = P_2;
			stateMachine.dst = P_3;
			stateMachine.ct = P_4;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(EmitAsyncStateMachine))]
		private Task ybq0R3aA2cJ(IReadOnlyList<Adf.Frame>? frames, SerializedSocketWriter P_1, CancellationToken P_2)
		{
			EmitAsyncStateMachine stateMachine = default(EmitAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.frames = frames;
			stateMachine.sink = P_1;
			stateMachine.ct = P_2;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(RawPumpAsyncStateMachine))]
		private Task QGG0RVCqfxH(Socket P_0, SerializedSocketWriter P_1, byte[] P_2, bool P_3, CancellationToken P_4)
		{
			RawPumpAsyncStateMachine stateMachine = default(RawPumpAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.src = P_0;
			stateMachine.dst = P_1;
			stateMachine.initial = P_2;
			stateMachine.fromClient = P_3;
			stateMachine.ct = P_4;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(WriteCountedAsyncStateMachine))]
		private ValueTask RpR0RlV91H3(bool P_0, SerializedSocketWriter sink, ReadOnlyMemory<byte> P_2, CancellationToken P_3)
		{
			WriteCountedAsyncStateMachine stateMachine = default(WriteCountedAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncValueTaskMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.fromClient = P_0;
			stateMachine.sink = sink;
			stateMachine.data = P_2;
			stateMachine.ct = P_3;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		private static (int, Adf.Frame, byte[]) gi60RICJ5Nf(PacketByteBuffer P_0)
		{
			ReadOnlySpan<byte> span = P_0.Span;
			Adf.Frame frame;
			int num = Adf.TryRead(span, out frame);
			byte[] item = ((num > 0) ? span.Slice(0, num).ToArray() : Array.Empty<byte>());
			return (num, frame, item);
		}

		private static RelayStreamKind mkU0RWyHgBj(ReadOnlySpan<byte> P_0)
		{
			if (P_0.Length == 0)
			{
				return RelayStreamKind.Raw;
			}
			if (P_0[0] == 22)
			{
				return RelayStreamKind.Tls;
			}
			if (P_0[0] == 149 && (P_0.Length == 1 || P_0[1] == 39))
			{
				return RelayStreamKind.Adf;
			}
			return RelayStreamKind.Raw;
		}

		[AsyncStateMachine(typeof(ReadAsyncStateMachine))]
		private static ValueTask<int> ASN0RqJxbhP(Socket socket, Memory<byte> P_1, TimeSpan P_2, CancellationToken P_3, string stage)
		{
			ReadAsyncStateMachine stateMachine = default(ReadAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncValueTaskMethodBuilder<int>.Create();
			stateMachine.socket = socket;
			stateMachine.buffer = P_1;
			stateMachine.timeout = P_2;
			stateMachine.ct = P_3;
			stateMachine.stage = stage;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(ConnectAsyncStateMachine))]
		private static Task svV0RvEj3tY(Socket P_0, IPEndPoint P_1, TimeSpan P_2, CancellationToken P_3)
		{
			ConnectAsyncStateMachine stateMachine = default(ConnectAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.socket = P_0;
			stateMachine.target = P_1;
			stateMachine.timeout = P_2;
			stateMachine.ct = P_3;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		private static bool hut0RBu5EJH(Exception P_0)
		{
			bool flag;
			bool result;
			if (!(P_0 is OperationCanceledException))
			{
				if (!(P_0 is ObjectDisposedException))
				{
					if (P_0 is SocketException { SocketErrorCode: var socketErrorCode })
					{
						if (socketErrorCode > SocketError.ConnectionReset)
						{
							if ((uint)(socketErrorCode - 10057) <= 1u || socketErrorCode == SocketError.Disconnecting)
							{
								goto IL_00a2;
							}
						}
						else if (socketErrorCode == SocketError.OperationAborted || (uint)(socketErrorCode - 10052) <= 2u)
						{
							goto IL_00a2;
						}
						flag = false;
						goto IL_00da;
					}
					result = P_0 is IOException;
				}
				else
				{
					result = true;
				}
			}
			else
			{
				result = true;
			}
			goto IL_00df;
			IL_00da:
			result = flag;
			goto IL_00df;
			IL_00a2:
			flag = true;
			goto IL_00da;
			IL_00df:
			return result;
		}

		private static string PVd0RjI9cAt(Exception P_0)
		{
			if (P_0 is SocketException ex)
			{
				return $"socket {ex.SocketErrorCode}";
			}
			if (!(P_0 is IOException ex2))
			{
				return P_0.GetType().Name + ": " + P_0.Message;
			}
			return "io: " + ex2.Message;
		}

		[CompilerGenerated]
		private void tC60RZvM97a(byte[] P_0)
		{
			KqL0RhqeU9c.UeX0QbWTkjt(P_0, CancellationToken.None).AsTask().GetAwaiter()
				.GetResult();
		}

		[CompilerGenerated]
		private void OEJ0RUKOFSS(byte[] P_0)
		{
			KqL0RhqeU9c.UeX0QbWTkjt(P_0, CancellationToken.None).AsTask().GetAwaiter()
				.GetResult();
		}

		static RelayConnection()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SerializedSocketWriter
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct WriteAsyncStateMachine : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncValueTaskMethodBuilder _003C_003Et__builder;

			public SerializedSocketWriter _003C_003E4__this;

			public CancellationToken ct;

			public ReadOnlyMemory<byte> data;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
				int num = _003C_003E1__state;
				SerializedSocketWriter serializedSocketWriter = _003C_003E4__this;
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_00c6;
						}
						awaiter = serializedSocketWriter.ks00QHUmgao.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					goto IL_00c6;
					IL_00c6:
					try
					{
						if (num != 1)
						{
							goto IL_0141;
						}
						ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_00f8;
						IL_00f8:
						int result = awaiter2.GetResult();
						if (result <= 0)
						{
							throw new IOException("socket send returned 0");
						}
						ref ReadOnlyMemory<byte> reference = ref data;
						int num2 = result;
						data = reference.Slice(num2, reference.Length - num2);
						goto IL_0141;
						IL_0141:
						if (!data.IsEmpty)
						{
							awaiter2 = serializedSocketWriter.eyE0Qgwlm7A.SendAsync(data, SocketFlags.None, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (awaiter2.IsCompleted)
							{
								goto IL_00f8;
							}
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					finally
					{
						if (num < 0)
						{
							serializedSocketWriter.ks00QHUmgao.Release();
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

			static WriteAsyncStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		private readonly Socket eyE0Qgwlm7A;

		private readonly SemaphoreSlim ks00QHUmgao;

		public SerializedSocketWriter(Socket P_0)
		{
			ks00QHUmgao = new SemaphoreSlim(1, 1);
			eyE0Qgwlm7A = P_0;
		}

		[AsyncStateMachine(typeof(WriteAsyncStateMachine))]
		public ValueTask UeX0QbWTkjt(ReadOnlyMemory<byte> P_0, CancellationToken P_1)
		{
			WriteAsyncStateMachine stateMachine = default(WriteAsyncStateMachine);
			stateMachine._003C_003Et__builder = AsyncValueTaskMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine.data = P_0;
			stateMachine.ct = P_1;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}

		public void BwK0Qyufxg7()
		{
			if (!ks00QHUmgao.Wait(TimeSpan.FromSeconds(1.0)))
			{
				return;
			}
			try
			{
				eyE0Qgwlm7A.Shutdown(SocketShutdown.Send);
			}
			catch
			{
			}
			finally
			{
				ks00QHUmgao.Release();
			}
		}

		static SerializedSocketWriter()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope41_0
	{
		public RelayConnection fBd0QEBf1VR;

		public AdfRelay UbB0QudGFyW;

		static CallbackScope41_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct AcceptLoopAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public AdfRelay _003C_003E4__this;

		private CallbackScope41_0 _003C_003E8__1;

		private Socket _003Cclient_003E5__2;

		private int _003C_003E7__wrap2;

		private ConfiguredValueTaskAwaitable<Socket>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AdfRelay adfRelay = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_006d;
				}
				if (num != 1)
				{
					goto IL_0030;
				}
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter = _003C_003Eu__2;
				_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
				num = (_003C_003E1__state = -1);
				goto IL_02f4;
				IL_02f4:
				awaiter.GetResult();
				goto IL_0030;
				IL_006d:
				try
				{
					ConfiguredValueTaskAwaitable<Socket>.ConfiguredValueTaskAwaiter awaiter2;
					if (num == 0)
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable<Socket>.ConfiguredValueTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter2 = adfRelay.wcWgyUfuTTT.AcceptAsync(adfRelay.LC8gymqpqqN.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					Socket result = awaiter2.GetResult();
					_003Cclient_003E5__2 = result;
				}
				catch (OperationCanceledException)
				{
					goto end_IL_000e;
				}
				catch (ObjectDisposedException)
				{
					goto end_IL_000e;
				}
				catch (SocketException) when (adfRelay.LC8gymqpqqN.IsCancellationRequested)
				{
					goto end_IL_000e;
				}
				catch (SocketException)
				{
					_003C_003E7__wrap2 = 1;
				}
				int num2 = _003C_003E7__wrap2;
				if (num2 == 1)
				{
					awaiter = Task.Delay(20).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 1;
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_02f4;
				}
				try
				{
					_003Cclient_003E5__2.NoDelay = true;
				}
				catch
				{
				}
				_003C_003E8__1.fBd0QEBf1VR = new RelayConnection(adfRelay, Interlocked.Increment(ref adfRelay.D5bgyXS1kqT), _003Cclient_003E5__2);
				adfRelay.H8Mgytjd4LD[_003C_003E8__1.fBd0QEBf1VR.Id] = _003C_003E8__1.fBd0QEBf1VR;
				Interlocked.Increment(ref adfRelay.diwgyRTIjUQ);
				Interlocked.Increment(ref adfRelay.SbpgyQCbsG2);
				AcceptLoopAsyncStateMachine callbackState1 = this;
				Task.Run(() => callbackState1._003C_003E8__1.UbB0QudGFyW.Ej8gyjUwmk1(callbackState1._003C_003E8__1.fBd0QEBf1VR));
				_003C_003E8__1 = null;
				_003Cclient_003E5__2 = null;
				goto IL_0030;
				IL_0030:
				if (!adfRelay.LC8gymqpqqN.IsCancellationRequested)
				{
					_003C_003E8__1 = new CallbackScope41_0();
					_003C_003E8__1.UbB0QudGFyW = adfRelay;
					_003C_003E7__wrap2 = 0;
					goto IL_006d;
				}
				end_IL_000e:;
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

		static AcceptLoopAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DisposeAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder _003C_003Et__builder;

		public AdfRelay _003C_003E4__this;

		private bool _003Cidle_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			Task task = null;
			RelayConnection[] array = null;
			int num = _003C_003E1__state;
			AdfRelay adfRelay = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_01b4;
				}
				if (num == 1)
				{
					goto IL_01bc;
				}
				object tYZgyC5frms = adfRelay.tYZgyC5frms;
				bool lockTaken = false;
				try
				{
					Monitor.Enter(tYZgyC5frms, ref lockTaken);
					if (!adfRelay.wQVgyh9MuB8)
					{
						adfRelay.wQVgyh9MuB8 = true;
						task = adfRelay.L2WgywQnb1V;
						array = adfRelay.H8Mgytjd4LD.Values.ToArray();
						try
						{
							adfRelay.LC8gymqpqqN.Cancel();
						}
						catch (ObjectDisposedException)
						{
						}
						goto IL_00ce;
					}
				}
				finally
				{
					if (num < 0 && lockTaken)
					{
						Monitor.Exit(tYZgyC5frms);
					}
				}
				goto end_IL_0030;
				IL_01b4:
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = task.ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
				}
				catch
				{
				}
				_003Cidle_003E5__2 = false;
				goto IL_01bc;
				IL_01bc:
				try
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
					}
					else
					{
						awaiter2 = adfRelay.WaitForIdleAsync(TimeSpan.FromSeconds(3.0)).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					lockTaken = awaiter2.GetResult();
					_003Cidle_003E5__2 = lockTaken;
				}
				catch
				{
				}
				if (_003Cidle_003E5__2)
				{
					try
					{
						adfRelay.LC8gymqpqqN.Dispose();
					}
					catch
					{
					}
				}
				goto end_IL_0030;
				IL_00ce:
				try
				{
					adfRelay.wcWgyUfuTTT.Dispose();
				}
				catch
				{
				}
				RelayConnection[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].evC0R5wn8mC();
				}
				goto IL_01b4;
				end_IL_0030:;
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

		static DisposeAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RunSessionAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public RelayConnection session;

		public AdfRelay _003C_003E4__this;

		private ConfiguredTaskAwaitable<RelaySessionInfo>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AdfRelay adfRelay = _003C_003E4__this;
			try
			{
				RelaySessionInfo obj;
				try
				{
					ConfiguredTaskAwaitable<RelaySessionInfo>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = session.dmn0RcwhsDE(adfRelay.LC8gymqpqqN.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<RelaySessionInfo>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					obj = awaiter.GetResult();
				}
				catch (Exception ex)
				{
					obj = session.rGS0RrrrTBw(ex.GetType().Name + ": " + ex.Message);
				}
				finally
				{
					if (num < 0)
					{
						adfRelay.H8Mgytjd4LD.TryRemove(session.Id, out var _);
					}
				}
				if (obj.Error != null)
				{
					Interlocked.Increment(ref adfRelay.AJYgy2gCAlL);
				}
				else
				{
					Interlocked.Increment(ref adfRelay.OyPgyNUWtMl);
				}
				Interlocked.Decrement(ref adfRelay.SbpgyQCbsG2);
				try
				{
					adfRelay.BwbggEhSERk?.Invoke(obj);
				}
				catch
				{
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

		static RunSessionAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct WaitForIdleAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public AdfRelay _003C_003E4__this;

		public TimeSpan timeout;

		public CancellationToken ct;

		private Stopwatch _003Cclock_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AdfRelay adfRelay = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					_003Cclock_003E5__2 = Stopwatch.StartNew();
					goto IL_0050;
				}
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
				_003C_003E1__state = -1;
				goto IL_00f7;
				IL_00f7:
				awaiter.GetResult();
				goto IL_0050;
				IL_0050:
				if (Interlocked.Read(in adfRelay.SbpgyQCbsG2) != 0)
				{
					if (!(_003Cclock_003E5__2.Elapsed >= timeout))
					{
						awaiter = Task.Delay(10, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00f7;
					}
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cclock_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cclock_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

		static WaitForIdleAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const int PreambleLength = 6;

	private readonly AdfRelayOptions fc8gyZDvyLn;

	private readonly Socket wcWgyUfuTTT;

	private readonly CancellationTokenSource LC8gymqpqqN;

	private readonly ConcurrentDictionary<long, RelayConnection> H8Mgytjd4LD;

	private readonly Task L2WgywQnb1V;

	private readonly object tYZgyC5frms;

	private bool wQVgyh9MuB8;

	private long D5bgyXS1kqT;

	private long diwgyRTIjUQ;

	private long SbpgyQCbsG2;

	private long OyPgyNUWtMl;

	private long AJYgy2gCAlL;

	private long frqgy9jQqty;

	private long TxvgykqRbJw;

	private long mdygypcP1TR;

	private long OZ1gyscGFWN;

	private long vUQgyTyNSK7;

	private long ae3gyAuNiAv;

	private long psXgy1LyohI;

	private long yIPgyfmBl9D;

	private long IYwgyzLKlKl;

	private long yH2ggbsMATe;

	private long eYeggyuFUMB;

	private long lM2gggeeycP;

	private long rHuggHoQQQW;

	public int Port { get; }

	[CompilerGenerated]
	private Action<RelaySessionInfo>? BwbggEhSERk;

	public bool Running
	{
		get
		{
			if (!wQVgyh9MuB8)
			{
				return !LC8gymqpqqN.IsCancellationRequested;
			}
			return false;
		}
	}

	public AdfRelayStats Stats => new AdfRelayStats(Interlocked.Read(in diwgyRTIjUQ), Interlocked.Read(in SbpgyQCbsG2), Interlocked.Read(in OyPgyNUWtMl), Interlocked.Read(in AJYgy2gCAlL), Interlocked.Read(in frqgy9jQqty), Interlocked.Read(in TxvgykqRbJw), Interlocked.Read(in mdygypcP1TR), Interlocked.Read(in OZ1gyscGFWN), Interlocked.Read(in vUQgyTyNSK7), Interlocked.Read(in ae3gyAuNiAv), Interlocked.Read(in psXgy1LyohI), Interlocked.Read(in yIPgyfmBl9D), Interlocked.Read(in IYwgyzLKlKl), Interlocked.Read(in yH2ggbsMATe), Interlocked.Read(in eYeggyuFUMB), Interlocked.Read(in lM2gggeeycP), Interlocked.Read(in rHuggHoQQQW));

	public event Action<RelaySessionInfo>? SessionCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<RelaySessionInfo> action = BwbggEhSERk;
			Action<RelaySessionInfo> action2;
			do
			{
				action2 = action;
				Action<RelaySessionInfo> value2 = (Action<RelaySessionInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref BwbggEhSERk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RelaySessionInfo> action = BwbggEhSERk;
			Action<RelaySessionInfo> action2;
			do
			{
				action2 = action;
				Action<RelaySessionInfo> value2 = (Action<RelaySessionInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref BwbggEhSERk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public AdfRelay(AdfRelayOptions? options = null)
	{
		LC8gymqpqqN = new CancellationTokenSource();
		H8Mgytjd4LD = new ConcurrentDictionary<long, RelayConnection>();
		tYZgyC5frms = new object();
		fc8gyZDvyLn = options ?? new AdfRelayOptions();
		wcWgyUfuTTT = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
		try
		{
			wcWgyUfuTTT.Bind(new IPEndPoint(fc8gyZDvyLn.ListenAddress, fc8gyZDvyLn.Port));
			wcWgyUfuTTT.Listen(64);
		}
		catch
		{
			wcWgyUfuTTT.Dispose();
			throw;
		}
		this.Port = ((IPEndPoint)wcWgyUfuTTT.LocalEndPoint).Port;
		L2WgywQnb1V = Task.Run((Func<Task?>)Q6WgyBJ76rH);
	}

	[AsyncStateMachine(typeof(WaitForIdleAsyncStateMachine))]
	public Task<bool> WaitForIdleAsync(TimeSpan timeout, CancellationToken ct = default(CancellationToken))
	{
		WaitForIdleAsyncStateMachine stateMachine = default(WaitForIdleAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.timeout = timeout;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static byte[] BuildPreamble(IPAddress ip, int port)
	{
		ArgumentNullException.ThrowIfNull(ip, "ip");
		if (ip.AddressFamily != AddressFamily.InterNetwork)
		{
			throw new ArgumentException("relay preamble 只接受 IPv4", "ip");
		}
		if ((port < 1 || port > 65535) ? true : false)
		{
			throw new ArgumentOutOfRangeException("port");
		}
		byte[] array = new byte[6];
		ip.GetAddressBytes().CopyTo(array, 0);
		BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(4), (ushort)port);
		return array;
	}

	public static bool TryParsePreamble(ReadOnlySpan<byte> data, out IPEndPoint target)
	{
		target = null;
		if (data.Length >= 6)
		{
			ushort num = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(4, data.Length - 4));
			if (num != 0)
			{
				target = new IPEndPoint(new IPAddress(data.Slice(0, 4)), num);
				return true;
			}
			return false;
		}
		return false;
	}

	[AsyncStateMachine(typeof(AcceptLoopAsyncStateMachine))]
	private Task Q6WgyBJ76rH()
	{
		AcceptLoopAsyncStateMachine stateMachine = default(AcceptLoopAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(RunSessionAsyncStateMachine))]
	private Task Ej8gyjUwmk1(RelayConnection P_0)
	{
		RunSessionAsyncStateMachine stateMachine = default(RunSessionAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.session = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(DisposeAsyncStateMachine))]
	public ValueTask DisposeAsync()
	{
		DisposeAsyncStateMachine stateMachine = default(DisposeAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncValueTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Dispose()
	{
		DisposeAsync().AsTask().GetAwaiter().GetResult();
	}

	static AdfRelay()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
