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

public sealed class EquipRunner
{
	[CompilerGenerated]
	private sealed class CallbackScope14_0
	{
		public HashSet<(int, uint)> cU60CZsda27;

		public bool Igl0CUoGjTf;

		static CallbackScope14_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope16_0
	{
		public List<EquipItem> lGG0CtavuG0;

		static CallbackScope16_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope16_1
	{
		public int yjV0CwLPUHG;

		public uint bpL0CCy76Nd;

		static CallbackScope16_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope16_2
	{
		public PlanEquip GB60CXvcjyn;

		public CallbackScope16_1 N0V0CRWv9ju;

		static CallbackScope16_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope16_3
	{
		public EquipItem S5D0CNIfw1f;

		public CallbackScope16_2 hB70C2MDpfn;

		static CallbackScope16_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope16_4
	{
		public (int, uint, int, IReadOnlyList<PlanEquip>) FLp0CpJqWBm;

		public CallbackScope16_0 tK40CsjPhru;

		static CallbackScope16_4()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope16_5
	{
		public PlanEquip vNQ0CAjb7a9;

		static CallbackScope16_5()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public int ju90hbfPxLC;

		public uint h5I0hyS0MDU;

		public EquipWish rQs0hg5t93N;

		public HashSet<(int, uint)> oPf0hHEVTlk;

		public (int, uint) dET0h0Bv25c;

		internal bool orW0C1aNNET(EquipItem e)
		{
			if (e.Worn && !e.WornBy(ju90hbfPxLC, h5I0hyS0MDU))
			{
				if (rQs0hg5t93N.FromAll)
				{
					return true;
				}
				(int, uint) tuple = (e.WearerSpecies, e.WearerCatch);
				if (rQs0hg5t93N.FromStorage && !oPf0hHEVTlk.Contains(tuple))
				{
					return true;
				}
				if (rQs0hg5t93N.FromBagBack && oPf0hHEVTlk.Contains(tuple))
				{
					(int, uint) tuple2 = tuple;
					(int, uint) tuple3 = dET0h0Bv25c;
					if (tuple2.Item1 != tuple3.Item1 || tuple2.Item2 != tuple3.Item2)
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_1
	{
		public int v6G0hPlVL6v;

		public int l6H0hGfZVk7;

		public CallbackScope18_0 WFF0h6gEG6M;

		static CallbackScope18_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ApplyPlanAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public EquipRunner _003C_003E4__this;

		public CancellationToken ct;

		public IReadOnlyList<(int Species, uint Catch, int BagIndex, IReadOnlyList<PlanEquip> Equips)> plan;

		private CallbackScope16_1 _003C_003E8__1;

		private CallbackScope16_3 _003C_003E8__2;

		private CallbackScope16_0 _003C_003E8__3;

		private List<EquipItem> _003Clist_003E5__2;

		private int _003Cchanged_003E5__3;

		private int _003Ckept_003E5__4;

		private int _003Cmissing_003E5__5;

		private int _003CnotInBag_003E5__6;

		private TaskAwaiter<List<EquipItem>?> _003C_003Eu__1;

		private IEnumerator<(int Species, uint Catch, int BagIndex, IReadOnlyList<PlanEquip> Equips)> _003C_003E7__wrap6;

		private int _003CbagIndex_003E5__8;

		private IEnumerator<PlanEquip> _003C_003E7__wrap8;

		private List<EquipItem>.Enumerator _003C_003E7__wrap9;

		private EquipItem _003Ccur_003E5__11;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EquipRunner equipRunner = _003C_003E4__this;
			string result = null;
			try
			{
				TaskAwaiter<List<EquipItem>> awaiter;
				List<EquipItem> result2;
				int num2;
				int num3;
				string text2;
				switch (num)
				{
				case 1:
				case 2:
				case 3:
					try
					{
						if ((uint)(num - 1) > 2u)
						{
							goto IL_0156;
						}
						goto IL_016f;
						IL_0156:
						while (_003C_003E7__wrap6.MoveNext())
						{
							_003C_003E8__1 = new CallbackScope16_1();
							(int, uint, int, IReadOnlyList<PlanEquip>) current = _003C_003E7__wrap6.Current;
							_003C_003E8__1.yjV0CwLPUHG = current.Item1;
							_003C_003E8__1.bpL0CCy76Nd = current.Item2;
							_003CbagIndex_003E5__8 = current.Item3;
							IReadOnlyList<PlanEquip> item = current.Item4;
							if (_003CbagIndex_003E5__8 >= 0)
							{
								_003C_003E7__wrap8 = item.GetEnumerator();
								goto IL_016f;
							}
							_003CnotInBag_003E5__6 += item.Count;
						}
						goto end_IL_00b3;
						IL_016f:
						try
						{
							TaskAwaiter awaiter2;
							switch (num)
							{
							case 3:
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(TaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_03be;
							default:
								while (_003C_003E7__wrap8.MoveNext())
								{
									CallbackScope16_2 callbackScope16_ = new CallbackScope16_2();
									callbackScope16_.N0V0CRWv9ju = _003C_003E8__1;
									callbackScope16_.GB60CXvcjyn = _003C_003E7__wrap8.Current;
									_003C_003E8__2 = new CallbackScope16_3();
									_003C_003E8__2.hB70C2MDpfn = callbackScope16_;
									string text3 = equipRunner.utRy1T3h2Sr();
									if (text3 != null)
									{
										result = text3;
										goto end_IL_0039;
									}
									ApplyPlanAsyncStateMachine callbackState9 = this;
									_003C_003E8__2.S5D0CNIfw1f = _003Clist_003E5__2.FirstOrDefault((EquipItem e) => e.ServerId == callbackState9._003C_003E8__2.hB70C2MDpfn.GB60CXvcjyn.ServerId && e.Uid == callbackState9._003C_003E8__2.hB70C2MDpfn.GB60CXvcjyn.Uid);
									if ((object)_003C_003E8__2.S5D0CNIfw1f != null)
									{
										if (!_003C_003E8__2.S5D0CNIfw1f.WornBy(_003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.yjV0CwLPUHG, _003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.bpL0CCy76Nd))
										{
											ApplyPlanAsyncStateMachine callbackState10 = this;
											_003C_003E7__wrap9 = _003Clist_003E5__2.Where((EquipItem e) => e.Type == callbackState10._003C_003E8__2.S5D0CNIfw1f.Type && e.WornBy(callbackState10._003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.yjV0CwLPUHG, callbackState10._003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.bpL0CCy76Nd)).ToList().GetEnumerator();
											goto case 1;
										}
										_003Ckept_003E5__4++;
										continue;
									}
									_003Cmissing_003E5__5++;
								}
								break;
							case 1:
								try
								{
									if (num != 1)
									{
										goto IL_0566;
									}
									awaiter2 = _003C_003Eu__2;
									_003C_003Eu__2 = default(TaskAwaiter);
									num = (_003C_003E1__state = -1);
									goto IL_0543;
									IL_0543:
									awaiter2.GetResult();
									Mark(_003Clist_003E5__2, _003Ccur_003E5__11, 0, 0u);
									_003Ccur_003E5__11 = null;
									goto IL_0566;
									IL_0566:
									if (_003C_003E7__wrap9.MoveNext())
									{
										_003Ccur_003E5__11 = _003C_003E7__wrap9.Current;
										awaiter2 = equipRunner.sC6y1AvSfIo(721030u, EquipWire.TakeOffBody(_003Ccur_003E5__11), ct).GetAwaiter();
										if (!awaiter2.IsCompleted)
										{
											num = (_003C_003E1__state = 1);
											_003C_003Eu__2 = awaiter2;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										}
										goto IL_0543;
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)_003C_003E7__wrap9).Dispose();
									}
								}
								_003C_003E7__wrap9 = default(List<EquipItem>.Enumerator);
								if (!_003C_003E8__2.S5D0CNIfw1f.Worn)
								{
									goto IL_06e4;
								}
								awaiter2 = equipRunner.sC6y1AvSfIo(721030u, EquipWire.TakeOffBody(_003C_003E8__2.S5D0CNIfw1f), ct).GetAwaiter();
								if (awaiter2.IsCompleted)
								{
									goto IL_06db;
								}
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							case 2:
								{
									awaiter2 = _003C_003Eu__2;
									_003C_003Eu__2 = default(TaskAwaiter);
									num = (_003C_003E1__state = -1);
									goto IL_06db;
								}
								IL_03be:
								awaiter2.GetResult();
								Mark(_003Clist_003E5__2, _003C_003E8__2.S5D0CNIfw1f, _003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.yjV0CwLPUHG, _003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.bpL0CCy76Nd);
								equipRunner.udKy1fjMbdo?.Invoke($"equip plan-wear {_003C_003E8__2.S5D0CNIfw1f.Name} sid=0x{_003C_003E8__2.S5D0CNIfw1f.ServerId:X} uid={_003C_003E8__2.S5D0CNIfw1f.Uid} to={_003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.yjV0CwLPUHG}#{_003CbagIndex_003E5__8 + 1}");
								_003Cchanged_003E5__3++;
								_003C_003E8__2 = null;
								goto default;
								IL_06e4:
								awaiter2 = equipRunner.sC6y1AvSfIo(721029u, EquipWire.WearBody(_003C_003E8__2.S5D0CNIfw1f, _003CbagIndex_003E5__8, _003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.yjV0CwLPUHG, _003C_003E8__2.hB70C2MDpfn.N0V0CRWv9ju.bpL0CCy76Nd), ct).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_03be;
								IL_06db:
								awaiter2.GetResult();
								goto IL_06e4;
							}
						}
						finally
						{
							if (num < 0 && _003C_003E7__wrap8 != null)
							{
								_003C_003E7__wrap8.Dispose();
							}
						}
						_003C_003E7__wrap8 = null;
						_003C_003E8__1 = null;
						goto IL_0156;
						end_IL_00b3:;
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap6 != null)
						{
							_003C_003E7__wrap6.Dispose();
						}
					}
					_003C_003E7__wrap6 = null;
					awaiter = equipRunner.ListAsync(ct).GetAwaiter();
					if (awaiter.IsCompleted)
					{
						goto IL_08b5;
					}
					_003C_003E1__state = 4;
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<List<EquipItem>>);
					num = (_003C_003E1__state = -1);
					goto IL_0b35;
				case 4:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<List<EquipItem>>);
					_003C_003E1__state = -1;
					goto IL_08b5;
				default:
					{
						_003C_003E8__3 = new CallbackScope16_0();
						string text = equipRunner.utRy1T3h2Sr();
						if (text != null)
						{
							result = text;
							break;
						}
						awaiter = equipRunner.ListAsync(ct).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_0b35;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					IL_0b35:
					result2 = awaiter.GetResult();
					_003Clist_003E5__2 = result2;
					if (_003Clist_003E5__2 != null)
					{
						_003Cchanged_003E5__3 = 0;
						_003Ckept_003E5__4 = 0;
						_003Cmissing_003E5__5 = 0;
						_003CnotInBag_003E5__6 = 0;
						_003C_003E7__wrap6 = plan.GetEnumerator();
						goto case 1;
					}
					result = "装备列表没回包或看不懂，没穿装备。";
					break;
					IL_08b5:
					result2 = awaiter.GetResult();
					_003C_003E8__3.lGG0CtavuG0 = result2;
					if (_003C_003E8__3.lGG0CtavuG0 == null)
					{
						num2 = -1;
					}
					else
					{
						ApplyPlanAsyncStateMachine callbackState8 = this;
						num2 = plan.Where(((int Species, uint Catch, int BagIndex, IReadOnlyList<PlanEquip> Equips) p) => p.BagIndex >= 0).Sum(delegate((int Species, uint Catch, int BagIndex, IReadOnlyList<PlanEquip> Equips) p)
						{
							CallbackScope16_4 CS_0024_003C_003E8__locals8 = new CallbackScope16_4();
							CS_0024_003C_003E8__locals8.tK40CsjPhru = callbackState8._003C_003E8__3;
							CS_0024_003C_003E8__locals8.FLp0CpJqWBm = p;
							return CS_0024_003C_003E8__locals8.FLp0CpJqWBm.Item4.Count(delegate(PlanEquip w)
							{
								CallbackScope16_5 CS_0024_003C_003E8__locals10 = new CallbackScope16_5();
								CS_0024_003C_003E8__locals10.vNQ0CAjb7a9 = w;
								EquipItem equipItem = CS_0024_003C_003E8__locals8.tK40CsjPhru.lGG0CtavuG0.FirstOrDefault((EquipItem x) => x.ServerId == CS_0024_003C_003E8__locals10.vNQ0CAjb7a9.ServerId && x.Uid == CS_0024_003C_003E8__locals10.vNQ0CAjb7a9.Uid);
								return (object)equipItem != null && !equipItem.WornBy(CS_0024_003C_003E8__locals8.FLp0CpJqWBm.Item1, CS_0024_003C_003E8__locals8.FLp0CpJqWBm.Item2);
							});
						});
					}
					num3 = num2;
					text2 = $"装备已按方案穿好（换了 {_003Cchanged_003E5__3} 件，原本就穿着 {_003Ckept_003E5__4} 件）";
					if (_003Cmissing_003E5__5 > 0)
					{
						text2 += $"；有 {_003Cmissing_003E5__5} 件记录的装备已经不在了";
					}
					if (_003CnotInBag_003E5__6 > 0)
					{
						text2 += $"；有宠物没带上，它的 {_003CnotInBag_003E5__6} 件装备没穿";
					}
					if (num3 > 0)
					{
						text2 += $"；还有 {num3} 件没穿上（可以再点一次「确认带宠」或用装备管理）";
					}
					if (num3 < 0)
					{
						text2 += "（复查列表没回包）";
					}
					result = text2;
					break;
					end_IL_0039:
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__3 = null;
				_003Clist_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__3 = null;
			_003Clist_003E5__2 = null;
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

		static ApplyPlanAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ListAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<List<EquipItem>> _003C_003Et__builder;

		public EquipRunner _003C_003E4__this;

		public CancellationToken ct;

		private TaskAwaiter<byte[]?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EquipRunner equipRunner = _003C_003E4__this;
			List<EquipItem> result;
			try
			{
				TaskAwaiter<byte[]> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
					_003C_003E1__state = -1;
					goto IL_00e2;
				}
				Task<byte[]> task = equipRunner.wOOy11odITD.WaitAsync(new uint[1] { 721028u }, 4000, ct);
				if (equipRunner.wOOy11odITD.Send(721028u, Array.Empty<byte>(), 1297633346u))
				{
					awaiter = task.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00e2;
				}
				result = null;
				goto end_IL_0024;
				IL_00e2:
				result = EquipWire.ParseList(awaiter.GetResult());
				end_IL_0024:;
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

		static ListAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SendAndWaitStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public EquipRunner _003C_003E4__this;

		public uint cmd;

		public CancellationToken ct;

		public byte[] body;

		private TaskAwaiter<byte[]?> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EquipRunner equipRunner = _003C_003E4__this;
			try
			{
				TaskAwaiter<byte[]> awaiter;
				TaskAwaiter awaiter2;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
					_003C_003E1__state = -1;
				}
				else
				{
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0172;
					}
					Task<byte[]> task = equipRunner.wOOy11odITD.WaitAsync(new uint[1] { cmd }, equipRunner.ReplyMs, ct);
					if (!equipRunner.wOOy11odITD.Send(cmd, body, 1297633346u))
					{
						throw new InvalidOperationException("发送失败（连接不可用）。");
					}
					awaiter = task.GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				awaiter.GetResult();
				awaiter2 = Task.Delay(equipRunner.GapMs, ct).GetAwaiter();
				if (!awaiter2.IsCompleted)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__2 = awaiter2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
				goto IL_0172;
				IL_0172:
				awaiter2.GetResult();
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

		static SendAndWaitStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct TakeOffAllAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public bool fromBag;

		public EquipRunner _003C_003E4__this;

		public CancellationToken ct;

		private CallbackScope14_0 _003C_003E8__1;

		public IReadOnlyCollection<(int Species, uint Catch)> bag;

		private List<EquipItem> _003Ctodo_003E5__2;

		private TaskAwaiter<List<EquipItem>?> _003C_003Eu__1;

		private List<EquipItem>.Enumerator _003C_003E7__wrap2;

		private EquipItem _003Ce_003E5__4;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EquipRunner equipRunner = _003C_003E4__this;
			string result;
			try
			{
				TaskAwaiter<List<EquipItem>> awaiter;
				List<EquipItem> result2;
				switch (num)
				{
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<List<EquipItem>>);
					num = (_003C_003E1__state = -1);
					goto IL_02e4;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<List<EquipItem>>);
					_003C_003E1__state = -1;
					break;
				case 1:
					try
					{
						if (num != 1)
						{
							goto IL_0187;
						}
						TaskAwaiter awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_00bc;
						IL_00bc:
						awaiter2.GetResult();
						equipRunner.udKy1fjMbdo?.Invoke($"equip takeoff {_003Ce_003E5__4.Name} sid=0x{_003Ce_003E5__4.ServerId:X} uid={_003Ce_003E5__4.Uid} from={_003Ce_003E5__4.WearerSpecies}");
						_003Ce_003E5__4 = null;
						goto IL_0187;
						IL_0187:
						if (!_003C_003E7__wrap2.MoveNext())
						{
							goto IL_039b;
						}
						_003Ce_003E5__4 = _003C_003E7__wrap2.Current;
						string text2 = equipRunner.utRy1T3h2Sr();
						if (text2 == null)
						{
							awaiter2 = equipRunner.sC6y1AvSfIo(721030u, EquipWire.TakeOffBody(_003Ce_003E5__4), ct).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_00bc;
						}
						result = text2;
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap2).Dispose();
						}
					}
					goto end_IL_0011;
				default:
					{
						_003C_003E8__1 = new CallbackScope14_0();
						_003C_003E8__1.Igl0CUoGjTf = fromBag;
						string text = equipRunner.utRy1T3h2Sr();
						if (text == null)
						{
							awaiter = equipRunner.ListAsync(ct).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_02e4;
						}
						result = text;
						goto end_IL_0011;
					}
					IL_02e4:
					result2 = awaiter.GetResult();
					if (result2 != null)
					{
						_003C_003E8__1.cU60CZsda27 = bag.ToHashSet();
						TakeOffAllAsyncStateMachine callbackState1 = this;
						_003Ctodo_003E5__2 = result2.Where((EquipItem e) => e.Worn && callbackState1._003C_003E8__1.cU60CZsda27.Contains((e.WearerSpecies, e.WearerCatch)) == callbackState1._003C_003E8__1.Igl0CUoGjTf).ToList();
						if (_003Ctodo_003E5__2.Count != 0)
						{
							_003C_003E7__wrap2 = _003Ctodo_003E5__2.GetEnumerator();
							goto case 1;
						}
						result = (_003C_003E8__1.Igl0CUoGjTf ? "背包宠物身上没有装备。" : "仓库宠物身上没有装备。");
					}
					else
					{
						result = "装备列表没回包或看不懂，已停止。";
					}
					goto end_IL_0011;
					IL_039b:
					_003C_003E7__wrap2 = default(List<EquipItem>.Enumerator);
					awaiter = equipRunner.ListAsync(ct).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 2;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
				}
				TakeOffAllAsyncStateMachine callbackState2 = this;
				int num2 = awaiter.GetResult()?.Count((EquipItem e) => e.Worn && callbackState2._003C_003E8__1.cU60CZsda27.Contains((e.WearerSpecies, e.WearerCatch)) == callbackState2._003C_003E8__1.Igl0CUoGjTf) ?? (-1);
				string value = (_003C_003E8__1.Igl0CUoGjTf ? "背包" : "仓库");
				string text3 = ((num2 < 0) ? $"{value}卸装执行完毕（{_003Ctodo_003E5__2.Count} 件，复查列表没回包）" : ((num2 != 0) ? $"{value}卸装执行完毕，还有 {num2} 件没卸下（可再点一次）" : $"已为您卸下{value}各宠物的装备（{_003Ctodo_003E5__2.Count} 件）~"));
				result = text3;
				end_IL_0011:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ctodo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ctodo_003E5__2 = null;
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

		static TakeOffAllAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct WearBestAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public int species;

		public uint catchTime;

		public EquipWish wish;

		public EquipRunner _003C_003E4__this;

		public CancellationToken ct;

		private CallbackScope18_0 _003C_003E8__1;

		public IReadOnlyList<(int Species, uint Catch)> bag;

		public int bagIndex;

		private CallbackScope18_1 _003C_003E8__2;

		private List<EquipItem> _003Clist_003E5__2;

		private int _003Cdone_003E5__3;

		private List<string> _003Cnotes_003E5__4;

		private TaskAwaiter<List<EquipItem>?> _003C_003Eu__1;

		private (int, int, string)[] _003C_003E7__wrap4;

		private int _003C_003E7__wrap5;

		private string _003Clabel_003E5__7;

		private EquipItem _003Cbest_003E5__8;

		private List<EquipItem>.Enumerator _003C_003E7__wrap8;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EquipRunner equipRunner = _003C_003E4__this;
			string result;
			try
			{
				TaskAwaiter<List<EquipItem>> awaiter2;
				TaskAwaiter awaiter;
				(int, int, string) tuple;
				string text2;
				List<EquipItem> result2;
				switch (num)
				{
				case 4:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<List<EquipItem>>);
					_003C_003E1__state = -1;
					break;
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<List<EquipItem>>);
					num = (_003C_003E1__state = -1);
					goto IL_05e4;
				case 1:
					try
					{
						if (num != 1)
						{
							goto IL_00d1;
						}
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_00c6;
						IL_00c6:
						awaiter.GetResult();
						goto IL_00d1;
						IL_00d1:
						if (_003C_003E7__wrap8.MoveNext())
						{
							EquipItem current = _003C_003E7__wrap8.Current;
							awaiter = equipRunner.sC6y1AvSfIo(721030u, EquipWire.TakeOffBody(current), ct).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00c6;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)_003C_003E7__wrap8).Dispose();
						}
					}
					_003C_003E7__wrap8 = default(List<EquipItem>.Enumerator);
					if (!_003Cbest_003E5__8.Worn)
					{
						goto IL_055a;
					}
					awaiter = equipRunner.sC6y1AvSfIo(721030u, EquipWire.TakeOffBody(_003Cbest_003E5__8), ct).GetAwaiter();
					if (awaiter.IsCompleted)
					{
						goto IL_06e0;
					}
					_003C_003E1__state = 2;
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				default:
				{
					_003C_003E8__1 = new CallbackScope18_0();
					_003C_003E8__1.ju90hbfPxLC = species;
					_003C_003E8__1.h5I0hyS0MDU = catchTime;
					_003C_003E8__1.rQs0hg5t93N = wish;
					string text = equipRunner.utRy1T3h2Sr();
					if (text == null)
					{
						awaiter2 = equipRunner.ListAsync(ct).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_05e4;
					}
					result = text;
					goto end_IL_000f;
				}
				case 3:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default(TaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_06ee;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_06e0;
					}
					IL_0300:
					if (_003C_003E7__wrap5 >= _003C_003E7__wrap4.Length)
					{
						_003C_003E7__wrap4 = null;
						awaiter2 = equipRunner.ListAsync(ct).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 4;
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						break;
					}
					_003C_003E8__2 = new CallbackScope18_1();
					_003C_003E8__2.WFF0h6gEG6M = _003C_003E8__1;
					tuple = _003C_003E7__wrap4[_003C_003E7__wrap5];
					_003C_003E8__2.v6G0hPlVL6v = tuple.Item1;
					_003C_003E8__2.l6H0hGfZVk7 = tuple.Item2;
					_003Clabel_003E5__7 = tuple.Item3;
					text2 = equipRunner.utRy1T3h2Sr();
					if (text2 == null)
					{
						WearBestAsyncStateMachine callbackState3 = this;
						_003Cbest_003E5__8 = (from e in _003Clist_003E5__2
							where e.Type == callbackState3._003C_003E8__2.v6G0hPlVL6v && (callbackState3._003C_003E8__2.l6H0hGfZVk7 == 0 || e.BaseAttr == callbackState3._003C_003E8__2.l6H0hGfZVk7) && callbackState3._003C_003E8__2.WFF0h6gEG6M.orW0C1aNNET(e)
							orderby (callbackState3._003C_003E8__2.WFF0h6gEG6M.rQs0hg5t93N.SpecialAttr == 0 || e.SpecialAttr != callbackState3._003C_003E8__2.WFF0h6gEG6M.rQs0hg5t93N.SpecialAttr) ? (-1) : e.SpecialValue descending, e.BaseValue descending, e.SpecialValue descending
							select e).FirstOrDefault();
						if ((object)_003Cbest_003E5__8 != null)
						{
							if (!_003Cbest_003E5__8.WornBy(_003C_003E8__2.WFF0h6gEG6M.ju90hbfPxLC, _003C_003E8__2.WFF0h6gEG6M.h5I0hyS0MDU))
							{
								WearBestAsyncStateMachine callbackState4 = this;
								_003C_003E7__wrap8 = _003Clist_003E5__2.Where((EquipItem e) => e.Type == callbackState4._003C_003E8__2.v6G0hPlVL6v && e.WornBy(callbackState4._003C_003E8__2.WFF0h6gEG6M.ju90hbfPxLC, callbackState4._003C_003E8__2.WFF0h6gEG6M.h5I0hyS0MDU)).ToList().GetEnumerator();
								goto case 1;
							}
							_003Cnotes_003E5__4.Add(_003Clabel_003E5__7 + "：已穿 " + _003Cbest_003E5__8.Name);
						}
						else
						{
							_003Cnotes_003E5__4.Add(_003Clabel_003E5__7 + "：装备不够，可以换个条件或放宽「允许脱卸」");
						}
						goto IL_0943;
					}
					result = text2;
					goto end_IL_000f;
					IL_055a:
					awaiter = equipRunner.sC6y1AvSfIo(721029u, EquipWire.WearBody(_003Cbest_003E5__8, bagIndex, _003C_003E8__2.WFF0h6gEG6M.ju90hbfPxLC, _003C_003E8__2.WFF0h6gEG6M.h5I0hyS0MDU), ct).GetAwaiter();
					if (awaiter.IsCompleted)
					{
						goto IL_06ee;
					}
					_003C_003E1__state = 3;
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
					IL_05e4:
					result2 = awaiter2.GetResult();
					_003Clist_003E5__2 = result2;
					if (_003Clist_003E5__2 != null)
					{
						_003C_003E8__1.oPf0hHEVTlk = bag.ToHashSet();
						_003C_003E8__1.dET0h0Bv25c = ((bag.Count > 0) ? bag[0] : default((int, uint)));
						_003Cdone_003E5__3 = 0;
						_003Cnotes_003E5__4 = new List<string>();
						_003C_003E7__wrap4 = new(int, int, string)[3]
						{
							(0, _003C_003E8__1.rQs0hg5t93N.WeaponBase, "武器"),
							(1, _003C_003E8__1.rQs0hg5t93N.ArmorBase, "防具"),
							(2, 0, "饰品")
						};
						_003C_003E7__wrap5 = 0;
						goto IL_0300;
					}
					result = "装备列表没回包或看不懂，已停止。";
					goto end_IL_000f;
					IL_0943:
					_003C_003E7__wrap5++;
					goto IL_0300;
					IL_06ee:
					awaiter.GetResult();
					equipRunner.udKy1fjMbdo?.Invoke($"equip wear {_003Cbest_003E5__8.Name} sid=0x{_003Cbest_003E5__8.ServerId:X} uid={_003Cbest_003E5__8.Uid} to={_003C_003E8__2.WFF0h6gEG6M.ju90hbfPxLC}#{bagIndex + 1} base={EquipText.AttrName(_003Cbest_003E5__8.BaseAttr)}{_003Cbest_003E5__8.BaseValue} sp={EquipText.AttrName(_003Cbest_003E5__8.SpecialAttr)}{_003Cbest_003E5__8.SpecialValue}");
					_003Cdone_003E5__3++;
					_003Cnotes_003E5__4.Add($"{_003Clabel_003E5__7}：{_003Cbest_003E5__8.Name}（{EquipText.AttrName(_003Cbest_003E5__8.BaseAttr)}{_003Cbest_003E5__8.BaseValue}" + ((_003Cbest_003E5__8.SpecialValue > 0) ? $"，{EquipText.AttrName(_003Cbest_003E5__8.SpecialAttr)}{_003Cbest_003E5__8.SpecialValue}" : "") + "）");
					_003Cbest_003E5__8 = null;
					_003C_003E8__2 = null;
					_003Clabel_003E5__7 = null;
					goto IL_0943;
					IL_06e0:
					awaiter.GetResult();
					goto IL_055a;
				}
				WearBestAsyncStateMachine callbackState5 = this;
				int num2 = awaiter2.GetResult()?.Count((EquipItem e) => e.WornBy(callbackState5._003C_003E8__1.ju90hbfPxLC, callbackState5._003C_003E8__1.h5I0hyS0MDU)) ?? (-1);
				result = $"立即穿戴完成（换了 {_003Cdone_003E5__3} 件，现在身上 {((num2 < 0) ? "?" : num2.ToString())} 件）：" + string.Join("；", _003Cnotes_003E5__4);
				end_IL_000f:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Clist_003E5__2 = null;
				_003Cnotes_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Clist_003E5__2 = null;
			_003Cnotes_003E5__4 = null;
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

		static WearBestAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct WornByAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Dictionary<(int Species, uint Catch), List<PlanEquip>>> _003C_003Et__builder;

		public EquipRunner _003C_003E4__this;

		public CancellationToken ct;

		private TaskAwaiter<List<EquipItem>?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EquipRunner equipRunner = _003C_003E4__this;
			Dictionary<(int, uint), List<PlanEquip>> result;
			try
			{
				TaskAwaiter<List<EquipItem>> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<List<EquipItem>>);
					_003C_003E1__state = -1;
					goto IL_00a5;
				}
				if (equipRunner.utRy1T3h2Sr() == null)
				{
					awaiter = equipRunner.ListAsync(ct).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00a5;
				}
				result = null;
				goto end_IL_000f;
				IL_00a5:
				result = (from e in awaiter.GetResult()?.Where((EquipItem e) => e.Worn)
					group e by (WearerSpecies: e.WearerSpecies, WearerCatch: e.WearerCatch)).ToDictionary((IGrouping<(int WearerSpecies, uint WearerCatch), EquipItem> g) => ((int, uint))g.Key, (IGrouping<(int WearerSpecies, uint WearerCatch), EquipItem> g) => g.Select((EquipItem e) => new PlanEquip(e.ServerId, e.Uid)).ToList());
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

		static WornByAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly ITeamLink wOOy11odITD;

	private readonly Action<string>? udKy1fjMbdo;

	public int ReplyMs { get; init; }

	public int GapMs { get; init; }

	public EquipRunner(ITeamLink link, Action<string>? log = null)
	{
		this.ReplyMs = 1500;
		this.GapMs = 150;
		wOOy11odITD = link;
		udKy1fjMbdo = log;
	}

	private string? utRy1T3h2Sr()
	{
		if (!wOOy11odITD.InBattle)
		{
			if (wOOy11odITD.CanSend)
			{
				return null;
			}
			return "还没进场景，暂时不能操作装备。";
		}
		return "检测到当前处于对局中，不可操作。";
	}

	[AsyncStateMachine(typeof(ListAsyncStateMachine))]
	public Task<List<EquipItem>?> ListAsync(CancellationToken ct)
	{
		ListAsyncStateMachine stateMachine = default(ListAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<List<EquipItem>>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(SendAndWaitStateMachine))]
	private Task sC6y1AvSfIo(uint P_0, byte[] P_1, CancellationToken P_2)
	{
		SendAndWaitStateMachine stateMachine = default(SendAndWaitStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cmd = P_0;
		stateMachine.body = P_1;
		stateMachine.ct = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(TakeOffAllAsyncStateMachine))]
	public Task<string> TakeOffAllAsync(IReadOnlyCollection<(int Species, uint Catch)> bag, bool fromBag, CancellationToken ct)
	{
		TakeOffAllAsyncStateMachine stateMachine = default(TakeOffAllAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.bag = bag;
		stateMachine.fromBag = fromBag;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(WornByAsyncStateMachine))]
	public Task<Dictionary<(int Species, uint Catch), List<PlanEquip>>?> WornByAsync(CancellationToken ct)
	{
		WornByAsyncStateMachine stateMachine = default(WornByAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<Dictionary<(int, uint), List<PlanEquip>>>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ApplyPlanAsyncStateMachine))]
	public Task<string> ApplyPlanAsync(IReadOnlyList<(int Species, uint Catch, int BagIndex, IReadOnlyList<PlanEquip> Equips)> plan, CancellationToken ct)
	{
		ApplyPlanAsyncStateMachine stateMachine = default(ApplyPlanAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.plan = plan;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void Mark(List<EquipItem> list, EquipItem item, int species, uint catchTime)
	{
		int num = list.IndexOf(item);
		if (num >= 0)
		{
			EquipItem equipItem = item.Clone();
			equipItem.WearerSpecies = species;
			equipItem.WearerCatch = catchTime;
			list[num] = equipItem;
		}
	}

	[AsyncStateMachine(typeof(WearBestAsyncStateMachine))]
	public Task<string> WearBestAsync(int bagIndex, int species, uint catchTime, EquipWish wish, IReadOnlyList<(int Species, uint Catch)> bag, CancellationToken ct)
	{
		WearBestAsyncStateMachine stateMachine = default(WearBestAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.bagIndex = bagIndex;
		stateMachine.species = species;
		stateMachine.catchTime = catchTime;
		stateMachine.wish = wish;
		stateMachine.bag = bag;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	static EquipRunner()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
