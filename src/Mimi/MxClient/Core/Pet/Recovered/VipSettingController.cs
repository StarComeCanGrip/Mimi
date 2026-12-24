using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Pet.Recovered;

internal sealed class VipSettingController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PauseAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public Func<uint, Task<VipSettingReply>> read;

		public VipSettingController _003C_003E4__this;

		private TaskAwaiter<bool?> _003C_003Eu__1;

		private TaskAwaiter<VipSettingReply> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			VipSettingController vipSettingController = _003C_003E4__this;
			string result2;
			try
			{
				TaskAwaiter<VipSettingReply> awaiter2;
				TaskAwaiter<bool?> awaiter;
				bool flag;
				bool? result;
				VipSettingReply result3;
				bool flag2;
				switch (num)
				{
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<bool?>);
					_003C_003E1__state = -1;
					goto IL_0237;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(TaskAwaiter<VipSettingReply>);
					_003C_003E1__state = -1;
					goto IL_0192;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<bool?>);
					_003C_003E1__state = -1;
					goto IL_00f4;
				default:
					{
						awaiter = J6GHepT0xF3(read).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00f4;
					}
					IL_0237:
					flag = awaiter.GetResult() == false;
					goto IL_025b;
					IL_00f4:
					result = awaiter.GetResult();
					if (result == false)
					{
						result2 = null;
					}
					else
					{
						if (result.HasValue)
						{
							awaiter2 = read(206837u).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0192;
						}
						result2 = "未能确认 VIP 自动恢复设置，请刷新背包后重试。";
					}
					goto end_IL_0011;
					IL_0192:
					result3 = awaiter2.GetResult();
					vipSettingController.P0iHe1roIAX = result3.ICJHewU55f4();
					flag2 = result3.ICJHewU55f4();
					if (!flag2)
					{
						break;
					}
					flag = result3.bFCHeXGthLu() == false;
					if (!flag)
					{
						awaiter = J6GHepT0xF3(read).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 2;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0237;
					}
					goto IL_025b;
					IL_025b:
					flag2 = flag;
					break;
				}
				result2 = ((!flag2) ? "未能暂停 VIP 自动恢复，已停止例程。" : null);
				end_IL_0011:;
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

		static PauseAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReadStateAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool?> _003C_003Et__builder;

		public Func<uint, Task<VipSettingReply>> read;

		private TaskAwaiter<VipSettingReply> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool? result2;
			try
			{
				TaskAwaiter<VipSettingReply> awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<VipSettingReply>);
						_003C_003E1__state = -1;
						goto IL_014c;
					}
					awaiter = read(206836u).GetAwaiter();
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
					_003C_003Eu__1 = default(TaskAwaiter<VipSettingReply>);
					_003C_003E1__state = -1;
				}
				VipSettingReply result = awaiter.GetResult();
				if (result.ICJHewU55f4() && !result.bFCHeXGthLu().HasValue)
				{
					awaiter = read(206836u).GetAwaiter();
					if (awaiter.IsCompleted)
					{
						goto IL_014c;
					}
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				bool? flag = result.bFCHeXGthLu();
				goto IL_0146;
				IL_0146:
				result2 = flag;
				goto end_IL_0008;
				IL_014c:
				flag = awaiter.GetResult().bFCHeXGthLu();
				goto IL_0146;
				end_IL_0008:;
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

		static ReadStateAsyncStateMachine()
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

		public VipSettingController _003C_003E4__this;

		public Func<uint, Task<VipSettingReply>> read;

		private TaskAwaiter<bool?> _003C_003Eu__1;

		private TaskAwaiter<VipSettingReply> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			VipSettingController vipSettingController = _003C_003E4__this;
			bool result;
			try
			{
				TaskAwaiter<VipSettingReply> awaiter2;
				TaskAwaiter<bool?> awaiter;
				bool flag;
				bool? result2;
				switch (num)
				{
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(TaskAwaiter<VipSettingReply>);
					_003C_003E1__state = -1;
					goto IL_01e6;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<bool?>);
					_003C_003E1__state = -1;
					goto IL_0145;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<bool?>);
					_003C_003E1__state = -1;
					goto IL_0107;
				default:
					{
						if (!vipSettingController.P0iHe1roIAX)
						{
							result = true;
							break;
						}
						awaiter = J6GHepT0xF3(read).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0145;
					}
					IL_0136:
					vipSettingController.P0iHe1roIAX = false;
					result = true;
					break;
					IL_0107:
					flag = awaiter.GetResult() != true;
					goto IL_011f;
					IL_0145:
					result2 = awaiter.GetResult();
					if (!result2.HasValue)
					{
						result = false;
						break;
					}
					if (result2 != false)
					{
						goto IL_0136;
					}
					awaiter2 = read(206837u).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						_003C_003E1__state = 1;
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_01e6;
					IL_01e6:
					flag = awaiter2.GetResult().bFCHeXGthLu() != true;
					if (flag)
					{
						awaiter = J6GHepT0xF3(read).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 2;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0107;
					}
					goto IL_011f;
					IL_011f:
					if (flag)
					{
						result = false;
						break;
					}
					goto IL_0136;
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

		static RestoreAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private bool P0iHe1roIAX;

	[AsyncStateMachine(typeof(ReadStateAsyncStateMachine))]
	private static Task<bool?> J6GHepT0xF3(Func<uint, Task<VipSettingReply>> P_0)
	{
		ReadStateAsyncStateMachine stateMachine = default(ReadStateAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool?>.Create();
		stateMachine.read = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(PauseAsyncStateMachine))]
	public Task<string?> fffHes57lbs(Func<uint, Task<VipSettingReply>> P_0)
	{
		PauseAsyncStateMachine stateMachine = default(PauseAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.read = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(RestoreAsyncStateMachine))]
	public Task<bool> hURHeTyCWJr(Func<uint, Task<VipSettingReply>> P_0)
	{
		RestoreAsyncStateMachine stateMachine = default(RestoreAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.read = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static bool? CvhHeAgwnar(ReadOnlySpan<byte> P_0)
	{
		if (!LadderMatchRetryPolicy.TryReadMatchResult(P_0, out var P_1, out var _) || P_1 != 0 || !LadderMatchRetryPolicy.TryReadProtoField(ref P_0, out var _, out var _, out var P_5))
		{
			return null;
		}
		bool? result = null;
		while (true)
		{
			if (P_0.IsEmpty)
			{
				return result;
			}
			if (!LadderMatchRetryPolicy.TryReadProtoField(ref P_0, out var P_6, out var P_7, out P_5))
			{
				break;
			}
			if (P_6 >> 3 == 2)
			{
				if (P_6 != 16 || P_7 > 1 || result.HasValue)
				{
					return null;
				}
				result = P_7 == 1;
			}
		}
		return null;
	}

	static VipSettingController()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
