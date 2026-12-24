using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Pet;

public sealed class TeamCarryRunner
{
	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public int HCf0RPEyVxq;

		public (int, uint)[] mbP0RG5yadA;

		internal bool Ns30RKTF1N8(byte[]? response)
		{
			if (response != null)
			{
				return (from p in TeamSnapshotCodec.Parse(response)
					select (Species: p.Species, CatchTime: p.CatchTime)).SequenceEqual(mbP0RG5yadA);
			}
			return false;
		}

		static CallbackScope21_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope26_0
	{
		public HashSet<(int, uint)> wHC0R6F6KEP;

		static CallbackScope26_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope26_1
	{
		public int YBK0RMYnE27;

		public CallbackScope26_0 Xfv0RSZk6Fu;

		static CallbackScope26_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BagCountAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public TeamCarryRunner _003C_003E4__this;

		public CancellationToken ct;

		private TaskAwaiter<byte[]?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TeamCarryRunner teamCarryRunner = _003C_003E4__this;
			int result;
			try
			{
				TaskAwaiter<byte[]> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
					_003C_003E1__state = -1;
					goto IL_00d3;
				}
				Task<byte[]> task = teamCarryRunner.a1rgbVEDQYp.WaitAsync(new uint[1] { 722458u }, teamCarryRunner.TimeoutMs, ct);
				if (teamCarryRunner.a1rgbVEDQYp.Send(722458u, TeamWire.BagBody(), 1297633346u))
				{
					awaiter = task.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00d3;
				}
				result = -1;
				goto end_IL_000f;
				IL_00d3:
				result = TeamWire.BagCount(awaiter.GetResult());
				end_IL_000f:;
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

		static BagCountAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CarryAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(int Carried, string? Error)> _003C_003Et__builder;

		public IReadOnlyList<TeamPlanPet> plan;

		public TeamCarryRunner _003C_003E4__this;

		public CancellationToken ct;

		private int _003Ccarried_003E5__2;

		private int _003Cexpect_003E5__3;

		private List<int> _003Cmissing_003E5__4;

		private TaskAwaiter<string?> _003C_003Eu__1;

		private IEnumerator<TeamPlanPet> _003C_003E7__wrap4;

		private TeamPlanPet _003Cp_003E5__6;

		private byte[] _003Ca_003E5__7;

		private TaskAwaiter<byte[]?> _003C_003Eu__2;

		private TaskAwaiter<int> _003C_003Eu__3;

		private TaskAwaiter _003C_003Eu__4;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TeamCarryRunner teamCarryRunner = _003C_003E4__this;
			(int, string) result;
			try
			{
				TaskAwaiter<string> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<string>);
					num = (_003C_003E1__state = -1);
					goto IL_0554;
				}
				if ((uint)(num - 1) <= 2u)
				{
					goto IL_017b;
				}
				if (plan != null && plan.Count != 0)
				{
					awaiter = teamCarryRunner.StoreAllAsync(ct).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0554;
				}
				result = (0, "方案里没有宠物。");
				goto end_IL_000f;
				IL_00e3:
				_003C_003E7__wrap4 = null;
				teamCarryRunner.a1rgbVEDQYp.Send(722513u, Array.Empty<byte>(), 1297633346u);
				result = (_003Ccarried_003E5__2, (_003Cmissing_003E5__4.Count == 0) ? null : ($"有 {_003Cmissing_003E5__4.Count} 只没带上（可能已放生/交易，或不在仓库）：" + string.Join(",", _003Cmissing_003E5__4)));
				goto end_IL_000f;
				IL_017b:
				try
				{
					TaskAwaiter awaiter4;
					TaskAwaiter<int> awaiter3;
					TaskAwaiter<byte[]> awaiter2;
					int result2;
					byte[] result3;
					switch (num)
					{
					case 3:
						awaiter4 = _003C_003Eu__4;
						_003C_003Eu__4 = default(TaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_032a;
					case 2:
						awaiter3 = _003C_003Eu__3;
						_003C_003Eu__3 = default(TaskAwaiter<int>);
						num = (_003C_003E1__state = -1);
						goto IL_034b;
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter<byte[]>);
						num = (_003C_003E1__state = -1);
						goto IL_04c0;
					default:
						{
							if (!_003C_003E7__wrap4.MoveNext())
							{
								break;
							}
							_003Cp_003E5__6 = _003C_003E7__wrap4.Current;
							string text = teamCarryRunner.TCsgba2hpKd();
							if (text != null)
							{
								result = (_003Ccarried_003E5__2, text);
							}
							else
							{
								Task<byte[]> task = teamCarryRunner.a1rgbVEDQYp.WaitAsync(new uint[2] { 722195u, 720915u }, teamCarryRunner.TimeoutMs, ct);
								if (teamCarryRunner.a1rgbVEDQYp.Send(720915u, TeamWire.CarryBody(_003Cp_003E5__6.Id, _003Cp_003E5__6.CatchTime), 1297633346u))
								{
									awaiter2 = task.GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_04c0;
								}
								result = (_003Ccarried_003E5__2, "发送失败（连接不可用）。");
							}
							goto end_IL_017b;
						}
						IL_032a:
						awaiter4.GetResult();
						_003Ca_003E5__7 = null;
						_003Cp_003E5__6 = default(TeamPlanPet);
						goto default;
						IL_034b:
						result2 = awaiter3.GetResult();
						teamCarryRunner.QTegblKF72x?.Invoke($"team carry id={_003Cp_003E5__6.Id} ct={_003Cp_003E5__6.CatchTime} ack={((_003Ca_003E5__7 == null) ? "none" : _003Ca_003E5__7.Length.ToString())} bag={result2}");
						if (result2 <= _003Cexpect_003E5__3)
						{
							_003Cmissing_003E5__4.Add(_003Cp_003E5__6.Id);
						}
						else
						{
							_003Cexpect_003E5__3 = result2;
							_003Ccarried_003E5__2++;
							teamCarryRunner.Carried?.Invoke(_003Cp_003E5__6);
						}
						awaiter4 = Task.Delay(teamCarryRunner.GapMs, ct).GetAwaiter();
						if (!awaiter4.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__4 = awaiter4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						goto IL_032a;
						IL_04c0:
						result3 = awaiter2.GetResult();
						_003Ca_003E5__7 = result3;
						awaiter3 = teamCarryRunner.BagCountAsync(ct).GetAwaiter();
						if (awaiter3.IsCompleted)
						{
							goto IL_034b;
						}
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = awaiter3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
					goto IL_00e3;
					end_IL_017b:;
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap4 != null)
					{
						_003C_003E7__wrap4.Dispose();
					}
				}
				goto end_IL_000f;
				IL_0554:
				string result4 = awaiter.GetResult();
				if (result4 == null)
				{
					_003Ccarried_003E5__2 = 0;
					_003Cexpect_003E5__3 = 0;
					_003Cmissing_003E5__4 = new List<int>();
					_003C_003E7__wrap4 = plan.Take(6).GetEnumerator();
					goto IL_017b;
				}
				result = (0, result4);
				end_IL_000f:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmissing_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmissing_003E5__4 = null;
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

		static CarryAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CarrySpeciesAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(int Carried, string? Error)> _003C_003Et__builder;

		public IReadOnlyList<int> species;

		public TeamCarryRunner _003C_003E4__this;

		public CancellationToken ct;

		private CallbackScope26_0 _003C_003E8__1;

		private CallbackScope26_1 _003C_003E8__2;

		private List<WarehousePet> _003Clist_003E5__2;

		private int _003Ccarried_003E5__3;

		private int _003Cexpect_003E5__4;

		private List<int> _003Cmissing_003E5__5;

		private TaskAwaiter<string?> _003C_003Eu__1;

		private TaskAwaiter<byte[]?> _003C_003Eu__2;

		private IEnumerator<int> _003C_003E7__wrap5;

		private WarehousePet _003Cpet_003E5__7;

		private bool _003Cok_003E5__8;

		private uint[] _003C_003E7__wrap8;

		private int _003C_003E7__wrap9;

		private uint _003Ct_003E5__11;

		private TaskAwaiter<int> _003C_003Eu__3;

		private TaskAwaiter _003C_003Eu__4;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TeamCarryRunner teamCarryRunner = _003C_003E4__this;
			(int, string) result;
			try
			{
				TaskAwaiter<string> awaiter;
				TaskAwaiter<byte[]> awaiter2;
				string result3;
				string text2;
				Task<byte[]> task2;
				byte[] result4;
				switch (num)
				{
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(TaskAwaiter<byte[]>);
					num = (_003C_003E1__state = -1);
					goto IL_07ff;
				default:
					_003C_003E8__1 = new CallbackScope26_0();
					if (species == null || species.Count == 0)
					{
						result = (0, "没有要带的宠物。");
						break;
					}
					awaiter = teamCarryRunner.StoreAllAsync(ct).GetAwaiter();
					if (awaiter.IsCompleted)
					{
						goto IL_08bf;
					}
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				case 2:
				case 3:
				case 4:
				case 5:
					try
					{
						TaskAwaiter awaiter4;
						TaskAwaiter<int> awaiter3;
						Task<byte[]> task;
						int result2;
						switch (num)
						{
						case 5:
							awaiter4 = _003C_003Eu__4;
							_003C_003Eu__4 = default(TaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_039b;
						case 4:
							awaiter4 = _003C_003Eu__4;
							_003C_003Eu__4 = default(TaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0695;
						default:
							while (_003C_003E7__wrap5.MoveNext())
							{
								_003C_003E8__2 = new CallbackScope26_1();
								_003C_003E8__2.Xfv0RSZk6Fu = _003C_003E8__1;
								_003C_003E8__2.YBK0RMYnE27 = _003C_003E7__wrap5.Current;
								string text = teamCarryRunner.TCsgba2hpKd();
								if (text != null)
								{
									result = (_003Ccarried_003E5__3, text);
									goto end_IL_001e;
								}
								CarrySpeciesAsyncStateMachine callbackState3 = this;
								_003Cpet_003E5__7 = (from w in _003Clist_003E5__2
									where w.Species == callbackState3._003C_003E8__2.YBK0RMYnE27 && !callbackState3._003C_003E8__2.Xfv0RSZk6Fu.wHC0R6F6KEP.Contains((w.Species, w.Time1))
									orderby w.Level descending
									select w).FirstOrDefault();
								if ((object)_003Cpet_003E5__7 != null)
								{
									_003C_003E8__2.Xfv0RSZk6Fu.wHC0R6F6KEP.Add((_003Cpet_003E5__7.Species, _003Cpet_003E5__7.Time1));
									_003Cok_003E5__8 = false;
									_003C_003E7__wrap8 = ((_003Cpet_003E5__7.Time2 != _003Cpet_003E5__7.Time1) ? new uint[2] { _003Cpet_003E5__7.Time1, _003Cpet_003E5__7.Time2 } : new uint[1] { _003Cpet_003E5__7.Time1 });
									_003C_003E7__wrap9 = 0;
									goto IL_03b7;
								}
								_003Cmissing_003E5__5.Add(_003C_003E8__2.YBK0RMYnE27);
								teamCarryRunner.QTegblKF72x?.Invoke($"team carry-species {_003C_003E8__2.YBK0RMYnE27}: 仓库里没有");
							}
							break;
						case 3:
							awaiter3 = _003C_003Eu__3;
							_003C_003Eu__3 = default(TaskAwaiter<int>);
							num = (_003C_003E1__state = -1);
							goto IL_0537;
						case 2:
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(TaskAwaiter<byte[]>);
								num = (_003C_003E1__state = -1);
								goto IL_06b1;
							}
							IL_039b:
							awaiter4.GetResult();
							_003Cpet_003E5__7 = null;
							_003C_003E8__2 = null;
							goto default;
							IL_03b7:
							if (_003C_003E7__wrap9 >= _003C_003E7__wrap8.Length)
							{
								goto IL_04b0;
							}
							_003Ct_003E5__11 = _003C_003E7__wrap8[_003C_003E7__wrap9];
							task = teamCarryRunner.a1rgbVEDQYp.WaitAsync(new uint[2] { 722195u, 720915u }, teamCarryRunner.TimeoutMs, ct);
							if (!teamCarryRunner.a1rgbVEDQYp.Send(720915u, TeamWire.CarryBody(_003C_003E8__2.YBK0RMYnE27, _003Ct_003E5__11), 1297633346u))
							{
								result = (_003Ccarried_003E5__3, "发送失败（连接不可用）。");
								goto end_IL_001e;
							}
							awaiter2 = task.GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_06b1;
							IL_06b1:
							awaiter2.GetResult();
							awaiter3 = teamCarryRunner.BagCountAsync(ct).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__3 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_0537;
							IL_0695:
							awaiter4.GetResult();
							_003C_003E7__wrap9++;
							goto IL_03b7;
							IL_0537:
							result2 = awaiter3.GetResult();
							teamCarryRunner.QTegblKF72x?.Invoke($"team carry-species id={_003C_003E8__2.YBK0RMYnE27} lv={_003Cpet_003E5__7.Level} t=0x{_003Ct_003E5__11:X8} bag={result2}");
							if (result2 <= _003Cexpect_003E5__4)
							{
								awaiter4 = Task.Delay(teamCarryRunner.GapMs, ct).GetAwaiter();
								if (!awaiter4.IsCompleted)
								{
									num = (_003C_003E1__state = 4);
									_003C_003Eu__4 = awaiter4;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
									return;
								}
								goto IL_0695;
							}
							_003Cexpect_003E5__4 = result2;
							_003Ccarried_003E5__3++;
							_003Cok_003E5__8 = true;
							teamCarryRunner.Carried?.Invoke(new TeamPlanPet(_003C_003E8__2.YBK0RMYnE27, _003Ct_003E5__11));
							goto IL_04b0;
							IL_04b0:
							_003C_003E7__wrap8 = null;
							if (!_003Cok_003E5__8)
							{
								_003Cmissing_003E5__5.Add(_003C_003E8__2.YBK0RMYnE27);
							}
							awaiter4 = Task.Delay(teamCarryRunner.GapMs, ct).GetAwaiter();
							if (!awaiter4.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__4 = awaiter4;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								return;
							}
							goto IL_039b;
						}
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap5 != null)
						{
							_003C_003E7__wrap5.Dispose();
						}
					}
					_003C_003E7__wrap5 = null;
					teamCarryRunner.a1rgbVEDQYp.Send(722513u, Array.Empty<byte>(), 1297633346u);
					result = (_003Ccarried_003E5__3, (_003Cmissing_003E5__5.Count == 0) ? null : ($"有 {_003Cmissing_003E5__5.Count} 只没带上（仓库里没有这种宠物，或带出失败）：" + string.Join(",", _003Cmissing_003E5__5)));
					break;
				case 0:
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<string>);
						num = (_003C_003E1__state = -1);
						goto IL_08bf;
					}
					IL_08bf:
					result3 = awaiter.GetResult();
					if (result3 != null)
					{
						result = (0, result3);
						break;
					}
					text2 = teamCarryRunner.TCsgba2hpKd();
					if (text2 != null)
					{
						result = (0, text2);
						break;
					}
					task2 = teamCarryRunner.a1rgbVEDQYp.WaitAsync(new uint[1] { 720999u }, teamCarryRunner.TimeoutMs, ct);
					if (!teamCarryRunner.a1rgbVEDQYp.Send(720999u, new byte[4], 0u))
					{
						result = (0, "发送失败（连接不可用）。");
						break;
					}
					awaiter2 = task2.GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						_003C_003E1__state = 1;
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_07ff;
					IL_07ff:
					result4 = awaiter2.GetResult();
					_003Clist_003E5__2 = WarehouseList.Parse(result4);
					if (_003Clist_003E5__2 == null)
					{
						result = (0, "仓库列表没回包或看不懂，已停止（宠物都在仓库里，可手动带）。");
						break;
					}
					teamCarryRunner.QTegblKF72x?.Invoke($"team warehouse count={_003Clist_003E5__2.Count}");
					_003Ccarried_003E5__3 = 0;
					_003Cexpect_003E5__4 = 0;
					_003C_003E8__1.wHC0R6F6KEP = new HashSet<(int, uint)>();
					_003Cmissing_003E5__5 = new List<int>();
					_003C_003E7__wrap5 = species.Take(6).GetEnumerator();
					goto case 2;
					end_IL_001e:
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Clist_003E5__2 = null;
				_003Cmissing_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Clist_003E5__2 = null;
			_003Cmissing_003E5__5 = null;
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

		static CarrySpeciesAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ExchangeAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public CancellationToken ct;

		public TeamCarryRunner _003C_003E4__this;

		public uint cmd;

		public byte[] body;

		private CancellationTokenSource _003Cpending_003E5__2;

		private TaskAwaiter<byte[]?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TeamCarryRunner teamCarryRunner = _003C_003E4__this;
			byte[] result;
			try
			{
				if (num != 0)
				{
					ct.ThrowIfCancellationRequested();
					_003Cpending_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct);
				}
				try
				{
					Task<byte[]> task = null;
					if (num != 0)
					{
						task = teamCarryRunner.a1rgbVEDQYp.WaitAsync(new uint[1] { cmd }, teamCarryRunner.TimeoutMs, _003Cpending_003E5__2.Token);
					}
					try
					{
						byte[] array;
						TaskAwaiter<byte[]> awaiter;
						if (num != 0)
						{
							if (teamCarryRunner.TCsgba2hpKd() != null || !teamCarryRunner.a1rgbVEDQYp.Send(cmd, body, 0u))
							{
								array = null;
								goto IL_0133;
							}
							awaiter = task.GetAwaiter();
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
							_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
							num = (_003C_003E1__state = -1);
						}
						array = awaiter.GetResult();
						goto IL_0133;
						IL_0133:
						result = array;
					}
					finally
					{
						if (num < 0)
						{
							_003Cpending_003E5__2.Cancel();
						}
					}
				}
				finally
				{
					if (num < 0 && _003Cpending_003E5__2 != null)
					{
						((IDisposable)_003Cpending_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpending_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpending_003E5__2 = null;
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

		static ExchangeAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReorderAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public TeamCarryRunner _003C_003E4__this;

		public IReadOnlyList<TeamPet> displayed;

		public IReadOnlyList<int> order;

		public CancellationToken ct;

		private CallbackScope21_0 _003C_003E8__1;

		private (int Species, uint CatchTime)[] _003Ctarget_003E5__2;

		private TaskAwaiter<byte[]?> _003C_003Eu__1;

		private int _003Cslot_003E5__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TeamCarryRunner teamCarryRunner = _003C_003E4__this;
			string result;
			try
			{
				TaskAwaiter<byte[]> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
					_003C_003E1__state = -1;
					goto IL_04a7;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
					_003C_003E1__state = -1;
					goto IL_0475;
				}
				_003C_003E8__1 = new CallbackScope21_0();
				string text = teamCarryRunner.TCsgba2hpKd();
				if (text == null)
				{
					_003C_003E8__1.HCf0RPEyVxq = displayed.Count;
					bool flag = ((_003C_003E8__1.HCf0RPEyVxq < 2 || _003C_003E8__1.HCf0RPEyVxq > 6) ? true : false);
					ReorderAsyncStateMachine callbackState1 = this;
					if (!flag && order.Count == _003C_003E8__1.HCf0RPEyVxq && order.Distinct().Count() == _003C_003E8__1.HCf0RPEyVxq && !order.Any((int index) => index < 0 || index >= callbackState1._003C_003E8__1.HCf0RPEyVxq))
					{
						_003C_003E8__1.mbP0RG5yadA = displayed.Select((TeamPet p) => (Species: p.Species, CatchTime: p.CatchTime)).ToArray();
						if (!_003C_003E8__1.mbP0RG5yadA.Any(((int Species, uint CatchTime) p) => p.CatchTime == 0) && _003C_003E8__1.mbP0RG5yadA.Distinct().Count() == _003C_003E8__1.HCf0RPEyVxq)
						{
							ReorderAsyncStateMachine callbackState2 = this;
							_003Ctarget_003E5__2 = order.Select((int index) => callbackState2._003C_003E8__1.mbP0RG5yadA[index]).ToArray();
							if (!_003C_003E8__1.mbP0RG5yadA.SequenceEqual<(int, uint)>(_003Ctarget_003E5__2))
							{
								awaiter = teamCarryRunner.erMgb3fQPOd(722458u, TeamWire.BagBody(), ct).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									_003C_003E1__state = 0;
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_04a7;
							}
							result = null;
						}
						else
						{
							result = "暂时无法确认每只宠物，请刷新背包后重试。";
						}
					}
					else
					{
						result = "背包已变化，请刷新后重试。";
					}
				}
				else
				{
					result = text;
				}
				goto end_IL_0014;
				IL_04a7:
				byte[] result2 = awaiter.GetResult();
				if (_003C_003E8__1.Ns30RKTF1N8(result2))
				{
					_003Cslot_003E5__3 = 0;
					goto IL_02bf;
				}
				result = teamCarryRunner.TCsgba2hpKd() ?? "背包状态有变化或未能确认，请刷新后重试。";
				goto end_IL_0014;
				IL_0461:
				_003Cslot_003E5__3++;
				goto IL_02bf;
				IL_02bf:
				if (_003Cslot_003E5__3 < _003C_003E8__1.HCf0RPEyVxq)
				{
					(int, uint) tuple = _003C_003E8__1.mbP0RG5yadA[_003Cslot_003E5__3];
					(int, uint) tuple2 = _003Ctarget_003E5__2[_003Cslot_003E5__3];
					if (tuple.Item1 == tuple2.Item1 && tuple.Item2 == tuple2.Item2)
					{
						goto IL_0461;
					}
					string text2 = teamCarryRunner.TCsgba2hpKd();
					if (text2 == null)
					{
						int num2 = Array.IndexOf<(int, uint)>(_003C_003E8__1.mbP0RG5yadA, _003Ctarget_003E5__2[_003Cslot_003E5__3], _003Cslot_003E5__3 + 1);
						ref(int, uint) reference = ref _003C_003E8__1.mbP0RG5yadA[_003Cslot_003E5__3];
						ref(int, uint) reference2 = ref _003C_003E8__1.mbP0RG5yadA[num2];
						tuple2 = _003C_003E8__1.mbP0RG5yadA[num2];
						tuple = _003C_003E8__1.mbP0RG5yadA[_003Cslot_003E5__3];
						reference = tuple2;
						reference2 = tuple;
						byte[] p_ = CombatCodec.EncodeSwapSpirits((byte)num2, (byte)_003Cslot_003E5__3);
						awaiter = teamCarryRunner.erMgb3fQPOd(720908u, p_, ct).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_0475;
						}
						_003C_003E1__state = 1;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					result = text2;
				}
				else
				{
					result = null;
				}
				goto end_IL_0014;
				IL_0475:
				byte[] result3 = awaiter.GetResult();
				if (_003C_003E8__1.Ns30RKTF1N8(result3))
				{
					goto IL_0461;
				}
				result = teamCarryRunner.TCsgba2hpKd() ?? "出战顺序未能确认，已停止调整。";
				end_IL_0014:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ctarget_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ctarget_003E5__2 = null;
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

		static ReorderAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct StoreAllAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public TeamCarryRunner _003C_003E4__this;

		public CancellationToken ct;

		private int _003Cleft_003E5__2;

		private TaskAwaiter<int> _003C_003Eu__1;

		private int _003Ci_003E5__3;

		private TaskAwaiter<byte[]?> _003C_003Eu__2;

		private TaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TeamCarryRunner teamCarryRunner = _003C_003E4__this;
			string result;
			try
			{
				TaskAwaiter awaiter3;
				TaskAwaiter<int> awaiter2;
				TaskAwaiter<byte[]> awaiter;
				int result2;
				string text3;
				Task<byte[]> task;
				int num2;
				switch (num)
				{
				case 2:
					awaiter3 = _003C_003Eu__3;
					_003C_003Eu__3 = default(TaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_0249;
				default:
				{
					string text = teamCarryRunner.TCsgba2hpKd();
					if (text == null)
					{
						awaiter2 = teamCarryRunner.BagCountAsync(ct).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0262;
					}
					result = text;
					break;
				}
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<int>);
					_003C_003E1__state = -1;
					goto IL_0262;
				case 1:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter<byte[]>);
						_003C_003E1__state = -1;
						goto IL_0115;
					}
					IL_0249:
					awaiter3.GetResult();
					_003Ci_003E5__3++;
					goto IL_029b;
					IL_0262:
					result2 = awaiter2.GetResult();
					_003Cleft_003E5__2 = result2;
					if (_003Cleft_003E5__2 >= 0)
					{
						_003Ci_003E5__3 = 0;
						goto IL_029b;
					}
					result = "背包数据没回包，请稍后重试。";
					break;
					IL_029b:
					if (_003Ci_003E5__3 >= 6 || _003Cleft_003E5__2 <= 0)
					{
						string text2 = ((_003Cleft_003E5__2 == 0) ? null : "背包没有清空。");
						result = text2;
						break;
					}
					text3 = teamCarryRunner.TCsgba2hpKd();
					if (text3 != null)
					{
						result = text3;
						break;
					}
					task = teamCarryRunner.a1rgbVEDQYp.WaitAsync(new uint[1] { 720916u }, teamCarryRunner.TimeoutMs, ct);
					if (teamCarryRunner.a1rgbVEDQYp.Send(720916u, TeamWire.StoreBody(1), 1297630810u))
					{
						awaiter = task.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0115;
					}
					result = "发送失败（连接不可用）。";
					break;
					IL_0115:
					num2 = TeamWire.BagCount(awaiter.GetResult());
					teamCarryRunner.QTegblKF72x?.Invoke($"team store#{_003Ci_003E5__3 + 1} left={num2}");
					if (num2 < 0)
					{
						result = "入库没回包，已停止。";
						break;
					}
					if (num2 < _003Cleft_003E5__2)
					{
						for (int i = num2; i < _003Cleft_003E5__2; i++)
						{
							teamCarryRunner.Stored?.Invoke(num2);
						}
						_003Cleft_003E5__2 = num2;
						awaiter3 = Task.Delay(teamCarryRunner.GapMs, ct).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							_003C_003E1__state = 2;
							_003C_003Eu__3 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_0249;
					}
					result = "仓库可能已满，入库没有生效。";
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

		static StoreAllAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly ITeamLink a1rgbVEDQYp;

	private readonly Action<string>? QTegblKF72x;

	public int TimeoutMs { get; init; }

	public int GapMs { get; init; }

	public Action<int>? Stored { get; init; }

	public Action<TeamPlanPet>? Carried { get; init; }

	public const string InBattleText = "检测到当前处于对局中，不可操作。";

	public TeamCarryRunner(ITeamLink link, Action<string>? log = null)
	{
		this.TimeoutMs = 4000;
		this.GapMs = 250;
		a1rgbVEDQYp = link;
		QTegblKF72x = log;
	}

	private string? TCsgba2hpKd()
	{
		if (!a1rgbVEDQYp.InBattle)
		{
			if (a1rgbVEDQYp.CanSend)
			{
				return null;
			}
			return "还没进场景，暂时不能操作背包。";
		}
		return "检测到当前处于对局中，不可操作。";
	}

	[AsyncStateMachine(typeof(ReorderAsyncStateMachine))]
	public Task<string?> ReorderAsync(IReadOnlyList<TeamPet> displayed, IReadOnlyList<int> order, CancellationToken ct)
	{
		ReorderAsyncStateMachine stateMachine = default(ReorderAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.displayed = displayed;
		stateMachine.order = order;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ExchangeAsyncStateMachine))]
	private Task<byte[]?> erMgb3fQPOd(uint P_0, byte[] P_1, CancellationToken P_2)
	{
		ExchangeAsyncStateMachine stateMachine = default(ExchangeAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<byte[]>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cmd = P_0;
		stateMachine.body = P_1;
		stateMachine.ct = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(BagCountAsyncStateMachine))]
	public Task<int> BagCountAsync(CancellationToken ct)
	{
		BagCountAsyncStateMachine stateMachine = default(BagCountAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<int>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(StoreAllAsyncStateMachine))]
	public Task<string?> StoreAllAsync(CancellationToken ct)
	{
		StoreAllAsyncStateMachine stateMachine = default(StoreAllAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CarryAsyncStateMachine))]
	public Task<(int Carried, string? Error)> CarryAsync(IReadOnlyList<TeamPlanPet> plan, CancellationToken ct)
	{
		CarryAsyncStateMachine stateMachine = default(CarryAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(int, string)>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.plan = plan;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CarrySpeciesAsyncStateMachine))]
	public Task<(int Carried, string? Error)> CarrySpeciesAsync(IReadOnlyList<int> species, CancellationToken ct)
	{
		CarrySpeciesAsyncStateMachine stateMachine = default(CarrySpeciesAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(int, string)>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.species = species;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static (List<TeamPlanPet> Pets, int MissingCatch) FromBag(IEnumerable<TeamPet> bag)
	{
		List<TeamPlanPet> list = new List<TeamPlanPet>();
		int num = 0;
		foreach (TeamPet item in bag.OrderBy((TeamPet t) => t.Slot))
		{
			if (item.CatchTime == 0)
			{
				num++;
			}
			else
			{
				list.Add(new TeamPlanPet(item.Species, item.CatchTime));
			}
		}
		return (Pets: list, MissingCatch: num);
	}

	static TeamCarryRunner()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
