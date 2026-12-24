using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Resources;

namespace MxClient.Core.Net;

public static class GuideResourceBlocker
{
	[CompilerGenerated]
	private sealed class CallbackScope14_0
	{
		public List<string> JSd0Noi3QX1;

		static CallbackScope14_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public string Kew0NSm9oGQ;

		public GuideCacheItemState Jlr0NxbTKiI;

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PrepareAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<GuidePreparation> _003C_003Et__builder;

		public CancellationToken ct;

		public bool extremeSmooth;

		private CallbackScope14_0 _003C_003E8__1;

		private string _003Cnonce_003E5__2;

		private bool _003Cready_003E5__3;

		private CancellationTokenSource _003Cdeadline_003E5__4;

		private CancellationToken _003CprepareToken_003E5__5;

		private TaskAwaiter _003C_003Eu__1;

		private string _003Cstamp_003E5__6;

		private Dictionary<string, byte[]> _003Cconfigs_003E5__7;

		private TaskAwaiter<bool> _003C_003Eu__2;

		private int _003Ci_003E5__8;

		private string[] _003C_003E7__wrap8;

		private string _003Cpath_003E5__10;

		private TaskAwaiter<byte[]?> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GuidePreparation result;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_0802;
				}
				if ((uint)(num - 1) <= 3u)
				{
					goto IL_00db;
				}
				_003C_003E8__1 = new CallbackScope14_0();
				ct.ThrowIfCancellationRequested();
				if (extremeSmooth)
				{
					awaiter = VoMg0elCwUI.WaitAsync(ct).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0802;
				}
				result = GuidePreparation.f3kg0Pdg3LN();
				goto end_IL_000a;
				IL_0802:
				awaiter.GetResult();
				_003Cnonce_003E5__2 = Guid.NewGuid().ToString("N");
				_003C_003E8__1.JSd0Noi3QX1 = new List<string>();
				_003Cready_003E5__3 = false;
				_003Cdeadline_003E5__4 = CancellationTokenSource.CreateLinkedTokenSource(ct);
				goto IL_00db;
				IL_00db:
				try
				{
					if ((uint)(num - 1) > 3u)
					{
						_003Cdeadline_003E5__4.CancelAfter(TimeSpan.FromSeconds(8.0));
						_003CprepareToken_003E5__5 = _003Cdeadline_003E5__4.Token;
					}
					try
					{
						TaskAwaiter<bool> awaiter3;
						TaskAwaiter<byte[]> awaiter2;
						byte[] array;
						bool result2;
						PrepareAsyncStateMachine callbackState1;
						GuidePreparation guidePreparation;
						switch (num)
						{
						case 3:
							awaiter3 = _003C_003Eu__2;
							_003C_003Eu__2 = default(TaskAwaiter<bool>);
							num = (_003C_003E1__state = -1);
							goto IL_02d3;
						default:
							LastError = "";
							awaiter3 = VerConfig.EnsureAsync(_003CprepareToken_003E5__5).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_02c0;
						case 1:
							awaiter3 = _003C_003Eu__2;
							_003C_003Eu__2 = default(TaskAwaiter<bool>);
							num = (_003C_003E1__state = -1);
							goto IL_02c0;
						case 2:
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(TaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_04e5;
						case 4:
							{
								awaiter2 = _003C_003Eu__3;
								_003C_003Eu__3 = default(TaskAwaiter<byte[]>);
								num = (_003C_003E1__state = -1);
								goto IL_04d6;
							}
							IL_0401:
							if (_003Ci_003E5__8 >= _003C_003E7__wrap8.Length)
							{
								_003C_003E7__wrap8 = null;
								IReadOnlyList<string> allPaths = VerConfig.AllPaths;
								Func<string, bool> predicate = GuideResourcePolicy.IsBlocked;
								IEnumerator<string> enumerator = allPaths.Where(predicate).Concat(new string[4] { "activity/2539/ui2539.swf", "activity/2539/s2539.swf", "plugins/TopIconBar/icons/icon2539.swf", "activity/2539/icons/icon.swf" }).Distinct<string>(StringComparer.Ordinal)
									.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										string current = enumerator.Current;
										_003CprepareToken_003E5__5.ThrowIfCancellationRequested();
										if (OEyg0Lyutye(current, GuideResourcePolicy.DisabledContent(current), "swf", "application/x-shockwave-flash", _003Cstamp_003E5__6, _003Cnonce_003E5__2, _003C_003E8__1.JSd0Noi3QX1))
										{
											continue;
										}
										result = YF6g0ddsA3L(LastError);
										goto end_IL_0129;
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator?.Dispose();
									}
								}
								Dictionary<string, byte[]>.Enumerator enumerator2 = _003Cconfigs_003E5__7.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										KeyValuePair<string, byte[]> current2 = enumerator2.Current;
										_003CprepareToken_003E5__5.ThrowIfCancellationRequested();
										if (OEyg0Lyutye(current2.Key, current2.Value, "xml", "text/xml", _003Cstamp_003E5__6, _003Cnonce_003E5__2, _003C_003E8__1.JSd0Noi3QX1))
										{
											continue;
										}
										result = YF6g0ddsA3L(LastError);
										goto end_IL_061f;
									}
									goto IL_06c3;
									end_IL_061f:;
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator2).Dispose();
									}
								}
								break;
							}
							_003Cpath_003E5__10 = _003C_003E7__wrap8[_003Ci_003E5__8];
							array = upgg0D2padA(VerConfig.Url(_003Cpath_003E5__10));
							if (array == null)
							{
								awaiter2 = VerConfig.GetAsync(_003Cpath_003E5__10, _003CprepareToken_003E5__5).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 4);
									_003C_003Eu__3 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_04d6;
							}
							goto IL_0243;
							IL_02c0:
							result2 = awaiter3.GetResult();
							_003Ci_003E5__8 = 0;
							goto IL_02ed;
							IL_02d3:
							result2 = awaiter3.GetResult();
							_003Ci_003E5__8++;
							goto IL_02ed;
							IL_02ed:
							if (_003Ci_003E5__8 < 2 && !result2)
							{
								_003CprepareToken_003E5__5.ThrowIfCancellationRequested();
								awaiter = Task.Delay(300, _003CprepareToken_003E5__5).GetAwaiter();
								if (awaiter.IsCompleted)
								{
									goto IL_04e5;
								}
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							_003CprepareToken_003E5__5.ThrowIfCancellationRequested();
							if (result2)
							{
								if (!LastRepair.ScanComplete || LastRepair.Pending != 0)
								{
									LastRepair = JYVg084jwbe();
								}
								_003Cstamp_003E5__6 = VerConfig.SourceStamp;
								_003Cconfigs_003E5__7 = new Dictionary<string, byte[]>();
								_003C_003E7__wrap8 = new string[2] { "plugins/TopIconBar/TopIconBarConfig.xml", "plugins/ActiveSystem/ActiveConfig.xml" };
								_003Ci_003E5__8 = 0;
								goto IL_0401;
							}
							result = YF6g0ddsA3L("资源版本信息未就绪，本次保留原版指南");
							break;
							IL_06c3:
							callbackState1 = this;
							guidePreparation = GuidePreparation.emBg0uVhjm6(_003Cnonce_003E5__2, _003Cstamp_003E5__6, LastRepair.Warning, delegate
							{
								xUYg05uekJH(callbackState1._003C_003E8__1.JSd0Noi3QX1);
							});
							_003Cready_003E5__3 = true;
							result = guidePreparation;
							break;
							IL_0243:
							_003CprepareToken_003E5__5.ThrowIfCancellationRequested();
							if (array != null)
							{
								byte[] array2 = GuideResourcePolicy.FilterContent(_003Cpath_003E5__10, array);
								_003Cconfigs_003E5__7.Add(_003Cpath_003E5__10, extremeSmooth ? ExtremeSmoothResourcePolicy.MYugHSxBRKo(_003Cpath_003E5__10, array2) : array2);
								_003Cpath_003E5__10 = null;
								_003Ci_003E5__8++;
								goto IL_0401;
							}
							result = YF6g0ddsA3L("入口配置暂不可用，本次保留原版指南");
							break;
							IL_04e5:
							awaiter.GetResult();
							awaiter3 = VerConfig.EnsureAsync(_003CprepareToken_003E5__5).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_02d3;
							IL_04d6:
							array = awaiter2.GetResult();
							goto IL_0243;
							end_IL_0129:
							break;
						}
					}
					catch (Exception ex) when (ex is OperationCanceledException && !ct.IsCancellationRequested)
					{
						result = YF6g0ddsA3L("指南准备超时，本次保留原版指南");
					}
					catch (Exception ex2) when (!(ex2 is OperationCanceledException))
					{
						result = YF6g0ddsA3L("游玩指南屏蔽准备失败：" + ex2.GetType().Name);
					}
					finally
					{
						if (num < 0)
						{
							if (!_003Cready_003E5__3)
							{
								xUYg05uekJH(_003C_003E8__1.JSd0Noi3QX1);
							}
							VoMg0elCwUI.Release();
						}
					}
				}
				finally
				{
					if (num < 0 && _003Cdeadline_003E5__4 != null)
					{
						((IDisposable)_003Cdeadline_003E5__4).Dispose();
					}
				}
				end_IL_000a:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cnonce_003E5__2 = null;
				_003Cdeadline_003E5__4 = null;
				_003CprepareToken_003E5__5 = default(CancellationToken);
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cnonce_003E5__2 = null;
			_003Cdeadline_003E5__4 = null;
			_003CprepareToken_003E5__5 = default(CancellationToken);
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

		static PrepareAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RepairLegacyAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<GuideCacheRepairReport> _003C_003Et__builder;

		public CancellationToken ct;

		private TaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<GuideCacheRepairReport>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GuideCacheRepairReport result;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00a8;
					}
					awaiter = VoMg0elCwUI.WaitAsync(ct).GetAwaiter();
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
				goto IL_00a8;
				IL_00a8:
				try
				{
					ConfiguredTaskAwaitable<GuideCacheRepairReport>.ConfiguredTaskAwaiter awaiter2;
					if (num != 1)
					{
						awaiter2 = Task.Run((Func<GuideCacheRepairReport>)JYVg084jwbe, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<GuideCacheRepairReport>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					result = (LastRepair = awaiter2.GetResult());
				}
				finally
				{
					if (num < 0)
					{
						VoMg0elCwUI.Release();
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

		static RepairLegacyAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly SemaphoreSlim VoMg0elCwUI;

	private static readonly ConcurrentDictionary<string, byte[]> QNjg0ibpYZn;

	[CompilerGenerated]
	private static string CNLg0FtxqnP;

	[CompilerGenerated]
	private static GuideCacheRepairReport chGg07mLa9j;

	public static string LastError
	{
		[CompilerGenerated]
		get
		{
			return CNLg0FtxqnP;
		}
		[CompilerGenerated]
		private set
		{
			CNLg0FtxqnP = value;
		}
	}

	public static GuideCacheRepairReport LastRepair
	{
		[CompilerGenerated]
		get
		{
			return chGg07mLa9j;
		}
		[CompilerGenerated]
		private set
		{
			chGg07mLa9j = value;
		}
	}

	public static string LastLegacyWarning => LastRepair.Warning;

	static GuideResourceBlocker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		VoMg0elCwUI = new SemaphoreSlim(1, 1);
		QNjg0ibpYZn = new ConcurrentDictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
		CNLg0FtxqnP = "";
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			foreach (string key in QNjg0ibpYZn.Keys)
			{
				CacheInjector.Delete(key);
			}
		};
	}

	public static bool TryGetPrivateContent(string url, out byte[] body)
	{
		body = null;
		if (GuideResourcePolicy.IsPrivateUrl(url))
		{
			return QNjg0ibpYZn.TryGetValue(url, out body);
		}
		return false;
	}

	[AsyncStateMachine(typeof(PrepareAsyncStateMachine))]
	public static Task<GuidePreparation> PrepareAsync(CancellationToken ct = default(CancellationToken), bool extremeSmooth = false)
	{
		PrepareAsyncStateMachine stateMachine = default(PrepareAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<GuidePreparation>.Create();
		stateMachine.ct = ct;
		stateMachine.extremeSmooth = extremeSmooth;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(RepairLegacyAsyncStateMachine))]
	public static Task<GuideCacheRepairReport> RepairLegacyAsync(CancellationToken ct = default(CancellationToken))
	{
		RepairLegacyAsyncStateMachine stateMachine = default(RepairLegacyAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<GuideCacheRepairReport>.Create();
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void xUYg05uekJH(IEnumerable<string> P_0)
	{
		foreach (string item in P_0)
		{
			QNjg0ibpYZn.TryRemove(item, out var _);
			CacheInjector.Delete(item);
		}
	}

	private static bool OEyg0Lyutye(string P_0, byte[] P_1, string P_2, string P_3, string P_4, string P_5, List<string> P_6)
	{
		foreach (string item in GuideResourcePolicy.CacheUrls(P_0, P_4, P_5))
		{
			if (!GuideResourcePolicy.IsPrivateUrl(item))
			{
				return uQkg0JIye9G("拒绝写入非私有指南缓存");
			}
			P_6.Add(item);
			QNjg0ibpYZn[item] = P_1;
			CacheEntry p_ = CacheProbe.Query(item);
			if ((p_.ExpireFileTime <= CacheProbe.NowFileTime || !Urqg0OqIlTF(p_, P_1)) && (!CacheInjector.Commit(item, P_1, P_2, P_3, 1) || !Urqg0OqIlTF(CacheProbe.Query(item), P_1)))
			{
				return uQkg0JIye9G("屏蔽缓存写入未成功，请重试");
			}
		}
		return true;
	}

	private static GuideCacheRepairReport JYVg084jwbe()
	{
		bool complete;
		return GuideCacheRepair.Clean(CacheProbe.EnumerateChecked(100000, out complete).Select(delegate(CacheItem x)
		{
			CacheItem cacheItem = x;
			return cacheItem.Url;
		}), complete, delegate(string url)
		{
			CallbackScope18_0 CS_0024_003C_003E8__locals9 = new CallbackScope18_0();
			CS_0024_003C_003E8__locals9.Kew0NSm9oGQ = url;
			CS_0024_003C_003E8__locals9.Jlr0NxbTKiI = GuideCacheItemState.Preserved;
			CacheDeleteResult cacheDeleteResult = CacheInjector.L28ggDoRUiA(CS_0024_003C_003E8__locals9.Kew0NSm9oGQ, delegate
			{
				bool flag = false;
				if (CacheProbe.Q40ggQCanoC(CS_0024_003C_003E8__locals9.Kew0NSm9oGQ, out var P_, out var P_2))
				{
					if (!P_.Hit || P_.Size <= 0 || P_.Size > 2097152)
					{
						return (false, "");
					}
					byte[] body;
					try
					{
						body = File.ReadAllBytes(P_.LocalFile);
					}
					catch (Exception ex) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						Exception ex2 = ex;
						return ((Func<bool>)delegate
						{
							if (!(ex2 is IOException))
							{
								if (!(ex2 is UnauthorizedAccessException))
								{
									flag = false;
									goto IL_0063;
								}
							}
							flag = true;
							goto IL_0063;
							IL_0063:
							return flag;
						})();
					}).Invoke())
					{
						CS_0024_003C_003E8__locals9.Jlr0NxbTKiI = GuideCacheItemState.Unreadable;
						return (false, "指南旧缓存仍被占用");
					}
					return (GuideResourcePolicy.IsLegacyPollution(CS_0024_003C_003E8__locals9.Kew0NSm9oGQ, body), "");
				}
				CS_0024_003C_003E8__locals9.Jlr0NxbTKiI = GuideCacheItemState.QueryFailed;
				return (false, P_2);
			});
			return (!cacheDeleteResult.Removed) ? ((cacheDeleteResult.Success || CS_0024_003C_003E8__locals9.Jlr0NxbTKiI != GuideCacheItemState.Preserved) ? CS_0024_003C_003E8__locals9.Jlr0NxbTKiI : GuideCacheItemState.DeleteFailed) : GuideCacheItemState.Removed;
		});
	}

	private static bool Urqg0OqIlTF(CacheEntry P_0, byte[] P_1)
	{
		if (!P_0.Hit || P_0.Size != P_1.Length || string.IsNullOrEmpty(P_0.LocalFile))
		{
			return false;
		}
		try
		{
			return File.ReadAllBytes(P_0.LocalFile).AsSpan().SequenceEqual(P_1);
		}
		catch (IOException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	private static byte[]? upgg0D2padA(string P_0)
	{
		CacheEntry cacheEntry = CacheProbe.Query(P_0);
		if (cacheEntry.Hit && cacheEntry.Size > 0 && cacheEntry.Size <= 2097152 && !string.IsNullOrEmpty(cacheEntry.LocalFile))
		{
			try
			{
				return File.ReadAllBytes(cacheEntry.LocalFile);
			}
			catch (IOException)
			{
				return null;
			}
			catch (UnauthorizedAccessException)
			{
				return null;
			}
		}
		return null;
	}

	private static bool uQkg0JIye9G(string P_0)
	{
		LastError = P_0;
		return false;
	}

	[CompilerGenerated]
	internal static GuidePreparation YF6g0ddsA3L(string P_0)
	{
		LastError = P_0;
		return GuidePreparation.KOKg0K0A5aD(P_0);
	}
}
