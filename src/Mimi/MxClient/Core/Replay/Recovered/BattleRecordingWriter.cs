using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;


namespace MxClient.Core.Replay.Recovered;

internal sealed class BattleRecordingWriter<TMNUFlHjuW0Nv5Fh5gnI>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CompleteWithinAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleRecordingWriter<TMNUFlHjuW0Nv5Fh5gnI> _003C_003E4__this;

		public TimeSpan timeout;

		private ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num2 = _003C_003E1__state;
			BattleRecordingWriter<TMNUFlHjuW0Nv5Fh5gnI> lSf7TWHjEfxx4pMy1vTo = _003C_003E4__this;
			bool result;
			try
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter;
				ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter awaiter2;
				if (num2 != 0)
				{
					if (num2 == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						num2 = (_003C_003E1__state = -1);
						goto IL_0143;
					}
					lSf7TWHjEfxx4pMy1vTo.eFbHjoD87IP();
					awaiter2 = Task.WhenAny(lSf7TWHjEfxx4pMy1vTo.pG3HjLWdhoK(), Task.Delay(timeout)).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num2 = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter);
					num2 = (_003C_003E1__state = -1);
				}
				bool flag = awaiter2.GetResult() == lSf7TWHjEfxx4pMy1vTo.pG3HjLWdhoK();
				if (!flag)
				{
					goto IL_0031;
				}
				awaiter = lSf7TWHjEfxx4pMy1vTo.pG3HjLWdhoK().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num2 = (_003C_003E1__state = 1);
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_0143;
				IL_0143:
				flag = awaiter.GetResult();
				goto IL_0031;
				IL_0031:
				result = flag;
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

		static CompleteWithinAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}

		internal static bool bwnNF0GX3gug8q8VrGHj()
		{
			return true;
		}

		internal static object AEH5MEGXVroTXCY0SMhl()
		{
			return null;
		}
	}

	private readonly BlockingCollection<TMNUFlHjuW0Nv5Fh5gnI> ghCHjOYpcE5;

	private readonly Func<TextWriter> qo1HjDkpjxk;

	private readonly Func<string> lowHjJPHkm1;

	private readonly Func<TMNUFlHjuW0Nv5Fh5gnI, string> W2vHjdCiUKo;

	private readonly Action<BattleRecordingWriter<TMNUFlHjuW0Nv5Fh5gnI>>? VdgHjY6S2ou;

	private readonly TaskCompletionSource<bool> k4WHj4c7fN3;

	private int zaMHjeSdjPv;

	private int wn0HjitRywT;

	private int geKHjFiOlbV;

	private long b9uHj7hYlvV;

	internal long Dropped => Interlocked.Read(in b9uHj7hYlvV);

	internal BattleRecordingWriter(int P_0, Func<TextWriter> P_1, Func<string> P_2, Func<TMNUFlHjuW0Nv5Fh5gnI, string> P_3, Action<BattleRecordingWriter<TMNUFlHjuW0Nv5Fh5gnI>>? ended = null)
	{
		k4WHj4c7fN3 = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		wn0HjitRywT = 1;
		ghCHjOYpcE5 = new BlockingCollection<TMNUFlHjuW0Nv5Fh5gnI>(P_0);
		qo1HjDkpjxk = P_1;
		lowHjJPHkm1 = P_2;
		W2vHjdCiUKo = P_3;
		VdgHjY6S2ou = ended;
	}

	[SpecialName]
	internal bool nHSHjcp7C1P()
	{
		return Volatile.Read(in wn0HjitRywT) != 0;
	}

	[SpecialName]
	internal Task<bool> pG3HjLWdhoK()
	{
		return k4WHj4c7fN3.Task;
	}

	internal bool iNOHjPUdRsb()
	{
		if (Interlocked.Exchange(ref zaMHjeSdjPv, 1) == 0)
		{
			try
			{
				Thread thread = new Thread(sITHjSjMErj);
				thread.IsBackground = true;
				thread.Name = "battle-recorder";
				thread.Start();
				return true;
			}
			catch
			{
				Volatile.Write(ref wn0HjitRywT, 0);
				g20HjxhclrT(false);
				return false;
			}
		}
		return false;
	}

	internal bool SjNHjGAvQak(TMNUFlHjuW0Nv5Fh5gnI hdZTv6Hj6CKQtPEDCfUW)
	{
		if (!nHSHjcp7C1P())
		{
			return false;
		}
		try
		{
			if (ghCHjOYpcE5.TryAdd(hdZTv6Hj6CKQtPEDCfUW))
			{
				return true;
			}
			if (nHSHjcp7C1P())
			{
				Interlocked.Increment(ref b9uHj7hYlvV);
			}
		}
		catch (InvalidOperationException)
		{
		}
		return false;
	}

	internal void eFbHjoD87IP()
	{
		if (Interlocked.Exchange(ref wn0HjitRywT, 0) == 0)
		{
			return;
		}
		try
		{
			ghCHjOYpcE5.CompleteAdding();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	[AsyncStateMachine(typeof(BattleRecordingWriter<>.CompleteWithinAsyncStateMachine))]
	internal Task<bool> iJgHjM7MqYj(TimeSpan P_0)
	{
		CompleteWithinAsyncStateMachine stateMachine = default(CompleteWithinAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.timeout = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void sITHjSjMErj()
	{
		TextWriter textWriter = null;
		bool flag = true;
		try
		{
			textWriter = qo1HjDkpjxk();
			textWriter.WriteLine(lowHjJPHkm1());
			foreach (TMNUFlHjuW0Nv5Fh5gnI item in ghCHjOYpcE5.GetConsumingEnumerable())
			{
				try
				{
					textWriter.WriteLine(W2vHjdCiUKo(item));
					if (ghCHjOYpcE5.Count == 0)
					{
						textWriter.Flush();
					}
				}
				catch
				{
					flag = false;
				}
			}
			textWriter.Flush();
		}
		catch
		{
			flag = false;
		}
		finally
		{
			Volatile.Write(ref wn0HjitRywT, 0);
			try
			{
				textWriter?.Dispose();
			}
			catch
			{
				flag = false;
			}
			g20HjxhclrT(flag && Dropped == 0);
		}
	}

	private void g20HjxhclrT(bool P_0)
	{
		if (Interlocked.Exchange(ref geKHjFiOlbV, 1) != 0)
		{
			return;
		}
		ghCHjOYpcE5.Dispose();
		k4WHj4c7fN3.TrySetResult(P_0);
		try
		{
			VdgHjY6S2ou?.Invoke(this);
		}
		catch
		{
		}
	}

	static BattleRecordingWriter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
