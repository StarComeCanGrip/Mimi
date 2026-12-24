using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;

public sealed class InboundHoldQueue : IDisposable
{
	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int N6kKO8HBXZE;

			public AsyncTaskMethodBuilder G7dKOOESUQP;

			public CallbackScope21_0 BI1KODR9YX0;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter IS8KOJkT6jx;

			private void MoveNext()
			{
				int num2 = N6kKO8HBXZE;
				CallbackScope21_0 _003C_003Ec__DisplayClass21_1 = BI1KODR9YX0;
				try
				{
					try
					{
						ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
						if (num2 == 0)
						{
							awaiter = IS8KOJkT6jx;
							IS8KOJkT6jx = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							num2 = (N6kKO8HBXZE = -1);
						}
						else
						{
							ConfiguredTaskAwaitable configuredTaskAwaitable = Task.Delay(Math.Max(0, _003C_003Ec__DisplayClass21_1.WmZ0NqCB8LC), _003C_003Ec__DisplayClass21_1.LMK0NvR5ZIE.Token).ConfigureAwait(continueOnCapturedContext: false);
							awaiter = configuredTaskAwaitable.GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = (N6kKO8HBXZE = 0);
								IS8KOJkT6jx = awaiter;
								G7dKOOESUQP.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						awaiter.GetResult();
					}
					catch (OperationCanceledException)
					{
						goto end_IL_0009;
					}
					catch (ObjectDisposedException)
					{
						goto end_IL_0009;
					}
					_003C_003Ec__DisplayClass21_1.o1l0NBmHPxB.dWDgE6mI5CJ(_003C_003Ec__DisplayClass21_1.LMK0NvR5ZIE);
					end_IL_0009:;
				}
				catch (Exception exception)
				{
					N6kKO8HBXZE = -2;
					G7dKOOESUQP.SetException(exception);
					return;
				}
				N6kKO8HBXZE = -2;
				G7dKOOESUQP.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				G7dKOOESUQP.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public int WmZ0NqCB8LC;

		public CancellationTokenSource LMK0NvR5ZIE;

		public InboundHoldQueue o1l0NBmHPxB;

		public CallbackScope21_0()
		{
		}

		static CallbackScope21_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Action<byte[]> dH6gESF7eUR;

	private readonly Action<string>? ERQgExdxPiV;

	private readonly object Q6hgEcyVduE;

	private byte[]? IZOgErGSeUi;

	private CancellationTokenSource? f7SgE5y2Xip;

	private bool JJagELb1eZd;

	private long oPEgE8LWopL;

	private long ujwgEOQF5Mv;

	private long VxmgED5Nici;

	private long oN6gEJRfSXi;

	public long Held => Interlocked.Read(in oPEgE8LWopL);

	public long Delivered => Interlocked.Read(in ujwgEOQF5Mv);

	public long FlushedEarly => Interlocked.Read(in VxmgED5Nici);

	public long Dropped => Interlocked.Read(in oN6gEJRfSXi);

	public bool HasPending
	{
		get
		{
			lock (Q6hgEcyVduE)
			{
				return IZOgErGSeUi != null;
			}
		}
	}

	public InboundHoldQueue(Action<byte[]> deliver, Action<string>? log = null)
	{
		Q6hgEcyVduE = new object();
		if (deliver == null)
		{
			throw new ArgumentNullException("deliver");
		}
		dH6gESF7eUR = deliver;
		ERQgExdxPiV = log;
	}

	public bool Hold(byte[] frame, int delayMs)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals4 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals4.WmZ0NqCB8LC = delayMs;
		CS_0024_003C_003E8__locals4.o1l0NBmHPxB = this;
		ArgumentNullException.ThrowIfNull(frame, "frame");
		byte[] array = null;
		lock (Q6hgEcyVduE)
		{
			if (JJagELb1eZd)
			{
				return false;
			}
			if (IZOgErGSeUi != null)
			{
				array = IZOgErGSeUi;
				IZOgErGSeUi = null;
				brsgEMAWpRe();
			}
			IZOgErGSeUi = frame;
			f7SgE5y2Xip = (CS_0024_003C_003E8__locals4.LMK0NvR5ZIE = new CancellationTokenSource());
		}
		Interlocked.Increment(ref oPEgE8LWopL);
		if (array != null)
		{
			Interlocked.Increment(ref VxmgED5Nici);
			Action<string>? eRQgExdxPiV = ERQgExdxPiV;
			if (eRQgExdxPiV != null)
			{
				eRQgExdxPiV($"hold flush-early {array.Length}B");
			}
			S0GgEoIDo8a(array);
		}
		Task.Run([AsyncStateMachine(typeof(CallbackScope21_0.AsyncCallbackStateMachine))] () =>
		{
			CallbackScope21_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope21_0.AsyncCallbackStateMachine);
			stateMachine.G7dKOOESUQP = AsyncTaskMethodBuilder.Create();
			stateMachine.BI1KODR9YX0 = CS_0024_003C_003E8__locals4;
			stateMachine.N6kKO8HBXZE = -1;
			stateMachine.G7dKOOESUQP.Start(ref stateMachine);
			return stateMachine.G7dKOOESUQP.Task;
		});
		return true;
	}

	public void FlushEarly()
	{
		byte[] iZOgErGSeUi;
		lock (Q6hgEcyVduE)
		{
			iZOgErGSeUi = IZOgErGSeUi;
			IZOgErGSeUi = null;
			brsgEMAWpRe();
		}
		if (iZOgErGSeUi != null)
		{
			Interlocked.Increment(ref VxmgED5Nici);
			Action<string>? eRQgExdxPiV = ERQgExdxPiV;
			if (eRQgExdxPiV == null)
			{
			}
			else
			{
				eRQgExdxPiV($"hold flush-early {iZOgErGSeUi.Length}B");
			}
			S0GgEoIDo8a(iZOgErGSeUi);
		}
	}

	internal bool DiscardPending()
	{
		bool result;
		lock (Q6hgEcyVduE)
		{
			if (IZOgErGSeUi != null)
			{
				IZOgErGSeUi = null;
				brsgEMAWpRe();
				Interlocked.Increment(ref oN6gEJRfSXi);
				result = true;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	private void dWDgE6mI5CJ(CancellationTokenSource P_0)
	{
		byte[] iZOgErGSeUi;
		lock (Q6hgEcyVduE)
		{
			if (JJagELb1eZd || IZOgErGSeUi == null)
			{
				return;
			}
			if (f7SgE5y2Xip != P_0)
			{
				return;
			}
			iZOgErGSeUi = IZOgErGSeUi;
			IZOgErGSeUi = null;
			brsgEMAWpRe();
		}
		S0GgEoIDo8a(iZOgErGSeUi);
	}

	private void S0GgEoIDo8a(byte[] P_0)
	{
		try
		{
			dH6gESF7eUR(P_0);
			Interlocked.Increment(ref ujwgEOQF5Mv);
		}
		catch (Exception ex)
		{
			ERQgExdxPiV?.Invoke("hold deliver failed: " + ex.Message);
		}
	}

	private void brsgEMAWpRe()
	{
		try
		{
			f7SgE5y2Xip?.Cancel();
		}
		catch
		{
		}
		try
		{
			f7SgE5y2Xip?.Dispose();
		}
		catch
		{
		}
		f7SgE5y2Xip = null;
	}

	public void Dispose()
	{
		lock (Q6hgEcyVduE)
		{
			if (!JJagELb1eZd)
			{
				JJagELb1eZd = true;
				if (IZOgErGSeUi != null)
				{
					IZOgErGSeUi = null;
					Interlocked.Increment(ref oN6gEJRfSXi);
				}
				else
				{
				}
				brsgEMAWpRe();
			}
		}
	}

	static InboundHoldQueue()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
