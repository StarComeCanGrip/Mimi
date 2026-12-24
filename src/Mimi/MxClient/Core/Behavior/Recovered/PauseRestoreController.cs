using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;


namespace MxClient.Core.Behavior.Recovered;

internal sealed class PauseRestoreController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PauseAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public PauseRestoreController _003C_003E4__this;

		public Func<CancellationToken, Task<uint?>> read;

		public CancellationToken ct;

		public Func<uint, uint, CancellationToken, Task<bool>> change;

		private TaskAwaiter<uint?> _003C_003Eu__1;

		private TaskAwaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PauseRestoreController pP0EWKHPbdjF49uZZEue2 = _003C_003E4__this;
			bool result2;
			try
			{
				TaskAwaiter<uint?> awaiter;
				TaskAwaiter<bool> awaiter2;
				uint? result;
				switch (num)
				{
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<uint?>);
					num = (_003C_003E1__state = -1);
					goto IL_01aa;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<uint?>);
					num = (_003C_003E1__state = -1);
					goto IL_0042;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(TaskAwaiter<bool>);
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				default:
					{
						if (pP0EWKHPbdjF49uZZEue2.XvPHPK05BQH())
						{
							throw new InvalidOperationException("上次临时卸血脉还未恢复");
						}
						awaiter = read(ct).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01aa;
					}
					IL_01aa:
					result = awaiter.GetResult();
					if (result.HasValue)
					{
						uint valueOrDefault = result.GetValueOrDefault();
						if (BloodGiftWire.ValidIndex(valueOrDefault))
						{
							pP0EWKHPbdjF49uZZEue2.p8rHPE1Q0QJ(valueOrDefault);
							if (valueOrDefault == 4)
							{
								result2 = true;
								break;
							}
							pP0EWKHPbdjF49uZZEue2.HruHPPOZUpI(true);
							awaiter2 = change(valueOrDefault, 4u, ct).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_014f;
						}
					}
					result2 = false;
					break;
					IL_014f:
					if (!awaiter2.GetResult())
					{
						result2 = false;
						break;
					}
					awaiter = read(ct).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0042;
					IL_0042:
					result2 = awaiter.GetResult() == 4;
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

		static PauseAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RestoreAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public PauseRestoreController _003C_003E4__this;

		public Func<CancellationToken, Task<uint?>> read;

		public Func<uint, uint, CancellationToken, Task<bool>> change;

		private uint _003Coriginal_003E5__2;

		private TaskAwaiter<uint?> _003C_003Eu__1;

		private TaskAwaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			int num2 = _003C_003E1__state;
			PauseRestoreController pP0EWKHPbdjF49uZZEue2 = _003C_003E4__this;
			bool result;
			try
			{
				TaskAwaiter<bool> awaiter2;
				TaskAwaiter<uint?> awaiter;
				uint? result2;
				switch (num2)
				{
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<uint?>);
					num2 = (_003C_003E1__state = -1);
					goto IL_0184;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(TaskAwaiter<bool>);
					num2 = (_003C_003E1__state = -1);
					goto IL_009a;
				default:
				{
					if (!pP0EWKHPbdjF49uZZEue2.XvPHPK05BQH())
					{
						result = true;
						break;
					}
					uint? num4 = pP0EWKHPbdjF49uZZEue2.NMtHP0ZATuZ();
					if (num4.HasValue)
					{
						_003Coriginal_003E5__2 = num4.GetValueOrDefault();
						awaiter = read(CancellationToken.None).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_0184;
						}
						num2 = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					result = false;
					break;
				}
				case 2:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<uint?>);
						num2 = (_003C_003E1__state = -1);
						goto IL_00c1;
					}
					IL_0184:
					result2 = awaiter.GetResult();
					if (result2 != _003Coriginal_003E5__2)
					{
						if (result2 == 4)
						{
							awaiter2 = change(4u, _003Coriginal_003E5__2, CancellationToken.None).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num2 = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_009a;
						}
						result = false;
						break;
					}
					goto IL_0169;
					IL_009a:
					awaiter2.GetResult();
					awaiter = read(CancellationToken.None).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num2 = (_003C_003E1__state = 2);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00c1;
					IL_0169:
					pP0EWKHPbdjF49uZZEue2.HruHPPOZUpI(false);
					result = true;
					break;
					IL_00c1:
					if (awaiter.GetResult() != _003Coriginal_003E5__2)
					{
						result = false;
						break;
					}
					goto IL_0169;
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

		static RestoreAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private uint? Pk4HP6cqYKh;

	[CompilerGenerated]
	private bool qLnHPoKnGlO;

	[SpecialName]
	[CompilerGenerated]
	public uint? NMtHP0ZATuZ()
	{
		return Pk4HP6cqYKh;
	}

	[SpecialName]
	[CompilerGenerated]
	private void p8rHPE1Q0QJ(uint? P_0)
	{
		Pk4HP6cqYKh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool XvPHPK05BQH()
	{
		return qLnHPoKnGlO;
	}

	[SpecialName]
	[CompilerGenerated]
	private void HruHPPOZUpI(bool P_0)
	{
		qLnHPoKnGlO = P_0;
	}

	[AsyncStateMachine(typeof(PauseAsyncStateMachine))]
	public Task<bool> LjmHPg9OI8F(Func<CancellationToken, Task<uint?>> P_0, Func<uint, uint, CancellationToken, Task<bool>> P_1, CancellationToken P_2)
	{
		PauseAsyncStateMachine stateMachine = default(PauseAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.read = P_0;
		stateMachine.change = P_1;
		stateMachine.ct = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(RestoreAsyncStateMachine))]
	public Task<bool> HVqHPHQeDXK(Func<CancellationToken, Task<uint?>> P_0, Func<uint, uint, CancellationToken, Task<bool>> P_1)
	{
		RestoreAsyncStateMachine stateMachine = default(RestoreAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.read = P_0;
		stateMachine.change = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public PauseRestoreController()
	{
	}

	static PauseRestoreController()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
