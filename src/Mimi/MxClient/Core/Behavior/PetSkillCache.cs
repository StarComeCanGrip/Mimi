using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed class PetSkillCache : IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BackOffAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public PetSkillCache _003C_003E4__this;

		public int failures;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PetSkillCache petSkillCache = _003C_003E4__this;
			bool result;
			try
			{
				int millisecondsDelay = 0;
				if (num != 0)
				{
					millisecondsDelay = (int)Math.Min(petSkillCache.kL9HB4PZ2kp, (long)petSkillCache.V61HBYdyR7G << Math.Min(failures, 10));
				}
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
						awaiter = Task.Delay(millisecondsDelay, petSkillCache.LZOHBDMAb0Q.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					awaiter.GetResult();
					result = true;
				}
				catch (OperationCanceledException)
				{
					result = false;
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

		static BackOffAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct WorkAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public PetSkillCache _003C_003E4__this;

		private int _003Cfailures_003E5__2;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PetSkillCache petSkillCache = _003C_003E4__this;
			try
			{
				if ((uint)num > 3u)
				{
					_003Cfailures_003E5__2 = 0;
				}
				try
				{
					bool flag = false;
					bool flag2 = false;
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter;
					Dictionary<uint, ushort[]> obj;
					long ibRHBi6Ep9g;
					int num2;
					object gyXHBrjw14C;
					bool lockTaken;
					switch (num)
					{
					case 2:
						try
						{
							ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
							if (num == 2)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								awaiter2 = Task.Delay(petSkillCache.XLKHBdlivNF, petSkillCache.LZOHBDMAb0Q.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
							}
							awaiter2.GetResult();
						}
						catch (OperationCanceledException)
						{
						}
						goto IL_024f;
					case 0:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_050f;
					case 3:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_02a9;
					default:
					{
						gyXHBrjw14C = petSkillCache.gyXHBrjw14C;
						lockTaken = false;
						try
						{
							Monitor.Enter(gyXHBrjw14C, ref lockTaken);
							flag = petSkillCache.MUeHB74UxD2;
							flag2 = petSkillCache.zokHBnuWKil;
						}
						finally
						{
							if (num < 0 && lockTaken)
							{
								Monitor.Exit(gyXHBrjw14C);
							}
						}
						if (!flag)
						{
							if (flag2)
							{
								break;
							}
							num2 = 0;
							try
							{
								Dictionary<uint, ushort[]> dictionary = XAwHBcQCLiI(petSkillCache.qAPHBL2DXo8());
								gyXHBrjw14C = petSkillCache.gyXHBrjw14C;
								lockTaken = false;
								try
								{
									Monitor.Enter(gyXHBrjw14C, ref lockTaken);
									Dictionary<uint, ushort[]>.Enumerator enumerator = dictionary.GetEnumerator();
									try
									{
										while (enumerator.MoveNext())
										{
											KeyValuePair<uint, ushort[]> current = enumerator.Current;
											petSkillCache.E9IHB5CaDnh.TryAdd(current.Key, current.Value);
										}
									}
									finally
									{
										if (num < 0)
										{
											((IDisposable)enumerator).Dispose();
										}
									}
									petSkillCache.MUeHB74UxD2 = true;
								}
								finally
								{
									if (num < 0 && lockTaken)
									{
										Monitor.Exit(gyXHBrjw14C);
									}
								}
								petSkillCache.XWEHBJ0bUeD.TrySetResult(result: true);
								_003Cfailures_003E5__2 = 0;
							}
							catch (Exception)
							{
								num2 = 1;
							}
							if (num2 == 1)
							{
								awaiter = petSkillCache.mOJHBxn3GBj(_003Cfailures_003E5__2).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (awaiter.IsCompleted)
								{
									goto IL_050f;
								}
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						gyXHBrjw14C = petSkillCache.gyXHBrjw14C;
						lockTaken = false;
						bool flag3;
						try
						{
							Monitor.Enter(gyXHBrjw14C, ref lockTaken);
							flag3 = petSkillCache.ibRHBi6Ep9g != petSkillCache.gOTHBFvIsFK;
							flag2 = petSkillCache.zokHBnuWKil;
						}
						finally
						{
							if (num < 0 && lockTaken)
							{
								Monitor.Exit(gyXHBrjw14C);
							}
						}
						if (flag3)
						{
							if (flag2 || petSkillCache.XLKHBdlivNF <= 0)
							{
								goto IL_024f;
							}
							goto case 2;
						}
						if (!flag2)
						{
							goto case 1;
						}
						break;
					}
					case 1:
						{
							try
							{
								ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter3;
								if (num == 1)
								{
									awaiter3 = _003C_003Eu__2;
									_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
									num = (_003C_003E1__state = -1);
								}
								else
								{
									awaiter3 = petSkillCache.TmoHBOOdhV6.WaitAsync(petSkillCache.LZOHBDMAb0Q.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter3.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter3;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
										return;
									}
								}
								awaiter3.GetResult();
							}
							catch (OperationCanceledException)
							{
							}
							goto default;
						}
						IL_024f:
						gyXHBrjw14C = petSkillCache.gyXHBrjw14C;
						lockTaken = false;
						try
						{
							Monitor.Enter(gyXHBrjw14C, ref lockTaken);
							obj = new Dictionary<uint, ushort[]>(petSkillCache.E9IHB5CaDnh);
							ibRHBi6Ep9g = petSkillCache.ibRHBi6Ep9g;
						}
						finally
						{
							if (num < 0 && lockTaken)
							{
								Monitor.Exit(gyXHBrjw14C);
							}
						}
						num2 = 0;
						try
						{
							petSkillCache.KF3HB867wMK(obj);
							gyXHBrjw14C = petSkillCache.gyXHBrjw14C;
							lockTaken = false;
							try
							{
								Monitor.Enter(gyXHBrjw14C, ref lockTaken);
								petSkillCache.gOTHBFvIsFK = ibRHBi6Ep9g;
							}
							finally
							{
								if (num < 0 && lockTaken)
								{
									Monitor.Exit(gyXHBrjw14C);
								}
							}
							_003Cfailures_003E5__2 = 0;
						}
						catch (Exception)
						{
							num2 = 1;
						}
						if (num2 != 1)
						{
							goto default;
						}
						awaiter = petSkillCache.mOJHBxn3GBj(_003Cfailures_003E5__2).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_02a9;
						}
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
						IL_050f:
						if (!awaiter.GetResult())
						{
							break;
						}
						_003Cfailures_003E5__2 = Math.Min(_003Cfailures_003E5__2 + 1, 10);
						goto default;
						IL_02a9:
						if (!awaiter.GetResult())
						{
							break;
						}
						_003Cfailures_003E5__2 = Math.Min(_003Cfailures_003E5__2 + 1, 10);
						goto default;
					}
				}
				finally
				{
					if (num < 0)
					{
						petSkillCache.XWEHBJ0bUeD.TrySetResult(result: false);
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

		static WorkAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly object gyXHBrjw14C;

	private readonly Dictionary<uint, ushort[]> E9IHB5CaDnh;

	private readonly Func<Dictionary<uint, ushort[]>> qAPHBL2DXo8;

	private readonly Action<IReadOnlyDictionary<uint, ushort[]>> KF3HB867wMK;

	private readonly SemaphoreSlim TmoHBOOdhV6;

	private readonly CancellationTokenSource LZOHBDMAb0Q;

	private readonly TaskCompletionSource<bool> XWEHBJ0bUeD;

	private readonly int XLKHBdlivNF;

	private readonly int V61HBYdyR7G;

	private readonly int kL9HB4PZ2kp;

	private Task? eYUHBec7msd;

	private long ibRHBi6Ep9g;

	private long gOTHBFvIsFK;

	private bool MUeHB74UxD2;

	private bool zokHBnuWKil;

	public PetSkillCache(Func<Dictionary<uint, ushort[]>> load, Action<IReadOnlyDictionary<uint, ushort[]>> save, int coalesceMilliseconds = 200, int retryMilliseconds = 250, int maxRetryMilliseconds = 30000)
	{
		gyXHBrjw14C = new object();
		E9IHB5CaDnh = new Dictionary<uint, ushort[]>();
		TmoHBOOdhV6 = new SemaphoreSlim(0, 1);
		LZOHBDMAb0Q = new CancellationTokenSource();
		XWEHBJ0bUeD = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		qAPHBL2DXo8 = load ?? throw new ArgumentNullException("load");
		if (save != null)
		{
			KF3HB867wMK = save;
			XLKHBdlivNF = Math.Clamp(coalesceMilliseconds, 0, 1000);
			V61HBYdyR7G = Math.Clamp(retryMilliseconds, 1, 30000);
			kL9HB4PZ2kp = Math.Clamp(maxRetryMilliseconds, V61HBYdyR7G, 30000);
			return;
		}
		throw new ArgumentNullException("save");
	}

	public void Warm()
	{
		lock (gyXHBrjw14C)
		{
			BrVHBoADtOx();
		}
	}

	public Task<bool> EnsureLoadedAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		Warm();
		if (!cancellationToken.CanBeCanceled)
		{
			return XWEHBJ0bUeD.Task;
		}
		return XWEHBJ0bUeD.Task.WaitAsync(cancellationToken);
	}

	public void Learn(uint species, ushort[]? skillIds)
	{
		znyHBGaFcVV(species, skillIds);
	}

	internal void FrJHBPsTZ6f(uint P_0, ushort P_1)
	{
		Span<ushort> span = stackalloc ushort[1];
		span[0] = P_1;
		znyHBGaFcVV(P_0, span);
	}

	private void znyHBGaFcVV(uint P_0, ReadOnlySpan<ushort> P_1)
	{
		if (P_0 == 0 || P_1.IsEmpty)
		{
			return;
		}
		int num = Math.Min(4, P_1.Length);
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			flag |= P_1[i] != 0;
		}
		if (!flag)
		{
			return;
		}
		lock (gyXHBrjw14C)
		{
			if (zokHBnuWKil)
			{
				return;
			}
			if (E9IHB5CaDnh.TryGetValue(P_0, out var value) && value.Length == num)
			{
				bool flag2 = true;
				for (int j = 0; j < num; j++)
				{
					flag2 &= value[j] == P_1[j];
				}
				if (flag2)
				{
					return;
				}
			}
			ushort[] array = new ushort[num];
			P_1.Slice(0, num).CopyTo(array);
			E9IHB5CaDnh[P_0] = array;
			ibRHBi6Ep9g++;
			BrVHBoADtOx();
			ygSHBMoDRVQ();
		}
	}

	public ushort[] Known(uint species)
	{
		lock (gyXHBrjw14C)
		{
			ushort[] value;
			return E9IHB5CaDnh.TryGetValue(species, out value) ? ((ushort[])value.Clone()) : Array.Empty<ushort>();
		}
	}

	internal ushort UABHB6BrNKG(uint P_0)
	{
		lock (gyXHBrjw14C)
		{
			if (!E9IHB5CaDnh.TryGetValue(P_0, out var value))
			{
				return 0;
			}
			return value[0];
		}
	}

	public bool Shutdown(int timeoutMilliseconds = 200)
	{
		Task task = null;
		lock (gyXHBrjw14C)
		{
			zokHBnuWKil = true;
			task = eYUHBec7msd;
			XWEHBJ0bUeD.TrySetResult(MUeHB74UxD2);
		}
		LZOHBDMAb0Q.Cancel();
		bool result;
		if (task != null)
		{
			try
			{
				if (!task.Wait(Math.Clamp(timeoutMilliseconds, 0, 1000)))
				{
					result = false;
					goto IL_00d6;
				}
			}
			catch (AggregateException)
			{
				result = false;
				goto IL_00d6;
			}
		}
		lock (gyXHBrjw14C)
		{
			result = ibRHBi6Ep9g == gOTHBFvIsFK;
		}
		goto IL_00d6;
		IL_00d6:
		return result;
	}

	public void Dispose()
	{
		Shutdown();
	}

	private void BrVHBoADtOx()
	{
		if (!zokHBnuWKil && eYUHBec7msd == null)
		{
			eYUHBec7msd = Task.Run((Func<Task?>)QAMHBSVSd2V);
		}
	}

	private void ygSHBMoDRVQ()
	{
		if (TmoHBOOdhV6.CurrentCount == 0)
		{
			TmoHBOOdhV6.Release();
		}
	}

	[AsyncStateMachine(typeof(WorkAsyncStateMachine))]
	private Task QAMHBSVSd2V()
	{
		WorkAsyncStateMachine stateMachine = default(WorkAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(BackOffAsyncStateMachine))]
	private Task<bool> mOJHBxn3GBj(int P_0)
	{
		BackOffAsyncStateMachine stateMachine = default(BackOffAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.failures = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static Dictionary<uint, ushort[]> XAwHBcQCLiI(Dictionary<uint, ushort[]> P_0)
	{
		if (P_0 == null)
		{
			throw new InvalidDataException("技能缓存读取没有返回内容。");
		}
		Dictionary<uint, ushort[]> dictionary = new Dictionary<uint, ushort[]>();
		foreach (KeyValuePair<uint, ushort[]> item in P_0)
		{
			ushort[] value = item.Value;
			if (item.Key != 0 && value != null && value.Length != 0)
			{
				int num = Math.Min(4, value.Length);
				bool flag = false;
				for (int i = 0; i < num; i++)
				{
					flag |= value[i] != 0;
				}
				if (flag)
				{
					ushort[] array = new ushort[num];
					Array.Copy(value, array, num);
					dictionary[item.Key] = array;
				}
			}
		}
		return dictionary;
	}

	static PetSkillCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
