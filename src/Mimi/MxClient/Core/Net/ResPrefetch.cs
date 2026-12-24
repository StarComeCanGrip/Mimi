using System;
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

public static class ResPrefetch
{
	[CompilerGenerated]
	private sealed class CallbackScope101_0
	{
		public List<string> Ryu09H4SwYA;

		static CallbackScope101_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope95_0
	{
		public ushort iPF09EWfnMx;

		static CallbackScope95_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope96_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int xTWKOWeuuA6;

			public AsyncTaskMethodBuilder rODKOqOaiP0;

			public CallbackScope96_0 BAwKOvmmm9g;

			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter FX3KOBc4hXr;

			private void MoveNext()
			{
				int num = xTWKOWeuuA6;
				CallbackScope96_0 callbackScope96_ = BAwKOvmmm9g;
				try
				{
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = FX3KOBc4hXr;
						FX3KOBc4hXr = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
						xTWKOWeuuA6 = -1;
					}
					else
					{
						fLEgP5YLZFR($"request {callbackScope96_.FBi09KCEJ4c}->{callbackScope96_.Edw09PJYsxD}");
						awaiter = PrefetchSceneAsync(callbackScope96_.Edw09PJYsxD, downloadMissing: false).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							xTWKOWeuuA6 = 0;
							FX3KOBc4hXr = awaiter;
							rODKOqOaiP0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					xTWKOWeuuA6 = -2;
					rODKOqOaiP0.SetException(exception);
					return;
				}
				xTWKOWeuuA6 = -2;
				rODKOqOaiP0.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				rODKOqOaiP0.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public ushort FBi09KCEJ4c;

		public ushort Edw09PJYsxD;

		static CallbackScope96_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope97_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int tmZKOZVDlwj;

			public AsyncTaskMethodBuilder RaFKOULiwQi;

			public CallbackScope97_0 OxNKOmR5cyh;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter pbUKOt0PlVM;

			private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter aXlKOwjlJg3;

			private void MoveNext()
			{
				int num = tmZKOZVDlwj;
				CallbackScope97_0 callbackScope97_ = OxNKOmR5cyh;
				try
				{
					try
					{
						ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
						ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter awaiter2;
						switch (num)
						{
						case 4:
							awaiter = pbUKOt0PlVM;
							pbUKOt0PlVM = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							tmZKOZVDlwj = -1;
							goto IL_0332;
						default:
							BDRgPcLmgjh();
							awaiter = Task.Delay(1500).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								tmZKOZVDlwj = 0;
								pbUKOt0PlVM = awaiter;
								RaFKOULiwQi.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0173;
						case 2:
							awaiter2 = aXlKOwjlJg3;
							aXlKOwjlJg3 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
							tmZKOZVDlwj = -1;
							goto IL_02b2;
						case 5:
							awaiter2 = aXlKOwjlJg3;
							aXlKOwjlJg3 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
							tmZKOZVDlwj = -1;
							break;
						case 3:
							awaiter = pbUKOt0PlVM;
							pbUKOt0PlVM = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							tmZKOZVDlwj = -1;
							goto IL_01dd;
						case 1:
							awaiter2 = aXlKOwjlJg3;
							aXlKOwjlJg3 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
							tmZKOZVDlwj = -1;
							goto IL_01e8;
						case 0:
							{
								awaiter = pbUKOt0PlVM;
								pbUKOt0PlVM = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
								tmZKOZVDlwj = -1;
								goto IL_0173;
							}
							IL_0173:
							awaiter.GetResult();
							awaiter2 = PrefetchSceneAsync(callbackScope97_.F3X096WxRbW, downloadMissing: false).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								tmZKOZVDlwj = 1;
								aXlKOwjlJg3 = awaiter2;
								RaFKOULiwQi.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_01e8;
							IL_01dd:
							awaiter.GetResult();
							goto IL_0255;
							IL_01e8:
							awaiter2.GetResult();
							awaiter2 = UpgradeRecentAsync(25000, 200).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								tmZKOZVDlwj = 2;
								aXlKOwjlJg3 = awaiter2;
								RaFKOULiwQi.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_02b2;
							IL_0255:
							awaiter = Task.Delay(3000).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								tmZKOZVDlwj = 4;
								pbUKOt0PlVM = awaiter;
								RaFKOULiwQi.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0332;
							IL_02b2:
							awaiter2.GetResult();
							if (callbackScope97_.OHI09ofd9DK)
							{
								awaiter = WarmAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									tmZKOZVDlwj = 3;
									pbUKOt0PlVM = awaiter;
									RaFKOULiwQi.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_01dd;
							}
							goto IL_0255;
							IL_0332:
							awaiter.GetResult();
							awaiter2 = UpgradeRecentAsync(15000).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								tmZKOZVDlwj = 5;
								aXlKOwjlJg3 = awaiter2;
								RaFKOULiwQi.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							break;
						}
						awaiter2.GetResult();
					}
					catch
					{
					}
				}
				catch (Exception exception)
				{
					tmZKOZVDlwj = -2;
					RaFKOULiwQi.SetException(exception);
					return;
				}
				tmZKOZVDlwj = -2;
				RaFKOULiwQi.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				RaFKOULiwQi.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public ushort F3X096WxRbW;

		public bool OHI09ofd9DK;

		static CallbackScope97_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PrefetchAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public string path;

		public bool downloadMissing;

		public CancellationToken ct;

		private string _003Curl_003E5__2;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private Stopwatch _003Csw_003E5__3;

		private ConfiguredTaskAwaitable<byte[]?>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				TaskAwaiter<bool> awaiter2;
				bool flag;
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
				switch (num)
				{
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<bool>);
					num = (_003C_003E1__state = -1);
					goto IL_03b6;
				default:
					if (Enabled)
					{
						Func<bool> busy = Busy;
						if (busy == null || !busy())
						{
							path = ResPaths.Normalize(path);
							if (path.Length == 0)
							{
								result = false;
							}
							else if (!GuideResourcePolicy.IsBlocked(path) && !ResPaths.fNGgPPlF3Vr(ResPaths.UrlPath(path)))
							{
								if (!LegacyLadderUiCleanup.ShouldSkipPrefetch(VerConfig.Url(path)))
								{
									flag = !VerConfig.Ready & downloadMissing;
									if (!flag)
									{
										goto IL_01e1;
									}
									awaiter2 = DOagPGjSVQT(ct).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										_003C_003E1__state = 0;
										_003C_003Eu__1 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_03b6;
								}
								Interlocked.Increment(ref cdhgPhTdA1l);
								result = false;
							}
							else
							{
								Interlocked.Increment(ref cdhgPhTdA1l);
								result = false;
							}
						}
						else
						{
							Interlocked.Increment(ref cdhgPhTdA1l);
							fLEgP5YLZFR("busy");
							result = false;
						}
					}
					else
					{
						result = false;
					}
					goto end_IL_000a;
				case 1:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_01d3;
				case 2:
					break;
					IL_01e1:
					if (!flag)
					{
						_003Curl_003E5__2 = VerConfig.Url(path);
						long nowFileTime = CacheProbe.NowFileTime;
						CacheEntry entry = Probe(_003Curl_003E5__2);
						if (!CacheProbe.IsFresh(entry, nowFileTime))
						{
							if (!entry.Hit || entry.Size <= 0 || string.IsNullOrEmpty(entry.LocalFile))
							{
								goto IL_03c8;
							}
							byte[] array = null;
							try
							{
								array = ReadCached(entry.LocalFile);
							}
							catch
							{
							}
							if (array == null || array.Length == 0 || array.Length > MaxBytesPerResource || !ResPaths.LooksLike(path, array))
							{
								goto IL_03c8;
							}
							string arg = ResPaths.ExtOf(path);
							if (!Inject(_003Curl_003E5__2, array, arg))
							{
								Interlocked.Increment(ref rVpgPCartqt);
								fLEgP5YLZFR("upgrade-fail " + path);
								result = false;
							}
							else
							{
								Interlocked.Increment(ref q4KgPm7X3hr);
								Interlocked.Add(ref QxkgPX1qvbp, array.Length);
								GH7gPMBWa31(_003Curl_003E5__2);
								fLEgP5YLZFR($"upgrade {array.Length}B {path}");
								result = true;
							}
						}
						else
						{
							Interlocked.Increment(ref k7qgPwFojKw);
							fLEgP5YLZFR("fresh " + path);
							result = true;
						}
					}
					else
					{
						result = false;
					}
					goto end_IL_000a;
					IL_03b6:
					flag = !awaiter2.GetResult();
					goto IL_01e1;
					IL_01d3:
					awaiter.GetResult();
					break;
					IL_03c8:
					if (downloadMissing)
					{
						awaiter = sJfgPWYn8C0.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01d3;
					}
					Interlocked.Increment(ref cdhgPhTdA1l);
					fLEgP5YLZFR("missing " + path);
					result = false;
					goto end_IL_000a;
				}
				try
				{
					ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter3;
					if (num != 2)
					{
						_003Csw_003E5__3 = Stopwatch.StartNew();
						awaiter3 = Download(path, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
					}
					else
					{
						awaiter3 = _003C_003Eu__3;
						_003C_003Eu__3 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					byte[] result2 = awaiter3.GetResult();
					_003Csw_003E5__3.Stop();
					if (result2 != null && result2.Length != 0)
					{
						if (result2.Length <= MaxBytesPerResource && ResPaths.LooksLike(path, result2))
						{
							if (!Inject(_003Curl_003E5__2, result2, ResPaths.ExtOf(path)))
							{
								Interlocked.Increment(ref rVpgPCartqt);
								fLEgP5YLZFR("inject-fail " + path);
								result = false;
							}
							else
							{
								Interlocked.Increment(ref dhagPtMEhmn);
								Interlocked.Add(ref QxkgPX1qvbp, result2.Length);
								GH7gPMBWa31(_003Curl_003E5__2);
								fLEgP5YLZFR($"download {result2.Length}B {_003Csw_003E5__3.ElapsedMilliseconds}ms {path}");
								result = true;
							}
						}
						else
						{
							Interlocked.Increment(ref rVpgPCartqt);
							fLEgP5YLZFR($"bad {result2.Length}B " + path);
							result = false;
						}
					}
					else
					{
						Interlocked.Increment(ref rVpgPCartqt);
						fLEgP5YLZFR("get-fail " + path);
						result = false;
					}
				}
				catch (Exception ex)
				{
					Interlocked.Increment(ref rVpgPCartqt);
					fLEgP5YLZFR("ex " + ex.Message + " " + path);
					result = false;
				}
				finally
				{
					if (num < 0)
					{
						sJfgPWYn8C0.Release();
					}
				}
				end_IL_000a:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Curl_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Curl_003E5__2 = null;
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

		static PrefetchAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PrefetchSceneAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public ushort scene;

		public bool downloadMissing;

		public CancellationToken ct;

		private CallbackScope95_0 _003C_003E8__1;

		private IReadOnlyList<int> _003CversionList_003E5__2;

		private IReadOnlyList<string> _003Cplan_003E5__3;

		private int _003Cok_003E5__4;

		private IEnumerator<string> _003C_003E7__wrap4;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			int result;
			try
			{
				if (num == 0)
				{
					goto IL_003e;
				}
				_003C_003E8__1 = new CallbackScope95_0();
				_003C_003E8__1.iPF09EWfnMx = scene;
				if (Enabled && _003C_003E8__1.iPF09EWfnMx != 0)
				{
					IReadOnlyList<(int, string)> readOnlyList = SceneCatalog.VersionsOf(_003C_003E8__1.iPF09EWfnMx);
					IReadOnlyList<int> readOnlyList3;
					if (readOnlyList.Count <= 0)
					{
						IReadOnlyList<int> readOnlyList2 = new int[1] { SceneCatalog.VerOf(_003C_003E8__1.iPF09EWfnMx) };
						readOnlyList3 = readOnlyList2;
					}
					else
					{
						IReadOnlyList<int> readOnlyList2 = readOnlyList.Select<(int, string), int>(((int Ver, string Name) v) => v.Ver).ToArray();
						readOnlyList3 = readOnlyList2;
					}
					_003CversionList_003E5__2 = readOnlyList3;
					PrefetchSceneAsyncStateMachine callbackState1 = this;
					_003Cplan_003E5__3 = PlanForVersions(_003C_003E8__1.iPF09EWfnMx, _003CversionList_003E5__2, (int v) => SceneCatalog.MusicOf(callbackState1._003C_003E8__1.iPF09EWfnMx, v));
					_003Cok_003E5__4 = 0;
					_003C_003E7__wrap4 = _003Cplan_003E5__3.GetEnumerator();
					goto IL_003e;
				}
				result = 0;
				goto end_IL_0009;
				IL_003e:
				try
				{
					if (num != 0)
					{
						goto IL_0097;
					}
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_007a;
					IL_007a:
					if (awaiter.GetResult())
					{
						_003Cok_003E5__4++;
					}
					goto IL_0097;
					IL_0097:
					if (_003C_003E7__wrap4.MoveNext())
					{
						string current = _003C_003E7__wrap4.Current;
						if (Enabled)
						{
							awaiter = PrefetchAsync(current, downloadMissing, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_007a;
						}
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap4 != null)
					{
						_003C_003E7__wrap4.Dispose();
					}
				}
				_003C_003E7__wrap4 = null;
				fLEgP5YLZFR($"scene={_003C_003E8__1.iPF09EWfnMx} ver=[{string.Join(",", _003CversionList_003E5__2)}] {_003Cok_003E5__4}/{_003Cplan_003E5__3.Count} {(downloadMissing ? "warm" : "upgrade")}");
				result = _003Cok_003E5__4;
				end_IL_0009:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CversionList_003E5__2 = null;
				_003Cplan_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CversionList_003E5__2 = null;
			_003Cplan_003E5__3 = null;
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

		static PrefetchSceneAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SafeEnsureAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
					}
					else
					{
						awaiter = EnsureConfig(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					result = awaiter.GetResult();
				}
				catch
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

		static SafeEnsureAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct UpgradeRecentAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public int windowMs;

		public int max;

		public CancellationToken ct;

		private IReadOnlyList<CacheItem> _003Cpicks_003E5__2;

		private int _003Cn_003E5__3;

		private long _003Cwritten_003E5__4;

		private IEnumerator<CacheItem> _003C_003E7__wrap4;

		private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			int result;
			try
			{
				if (num == 0)
				{
					goto IL_015e;
				}
				if (Enabled)
				{
					Func<bool> busy = Busy;
					if (busy == null || !busy())
					{
						IReadOnlyList<CacheItem> items;
						try
						{
							items = Enumerate(6000);
						}
						catch
						{
							result = 0;
							goto end_IL_0013;
						}
						_003Cpicks_003E5__2 = SelectUpgradeCandidates(items, CacheProbe.NowFileTime, (long)windowMs * 10000L, max, 10000000L);
						_003Cn_003E5__3 = 0;
						_003Cwritten_003E5__4 = 0L;
						_003C_003E7__wrap4 = _003Cpicks_003E5__2.GetEnumerator();
						goto IL_015e;
					}
					result = 0;
				}
				else
				{
					result = 0;
				}
				goto end_IL_0013;
				IL_015e:
				try
				{
					if (num != 0)
					{
						goto IL_037d;
					}
					YieldAwaitable.YieldAwaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(YieldAwaitable.YieldAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_0393;
					IL_0393:
					awaiter.GetResult();
					goto IL_037d;
					IL_037d:
					while (_003C_003E7__wrap4.MoveNext())
					{
						CacheItem current = _003C_003E7__wrap4.Current;
						if (Enabled)
						{
							Func<bool> busy2 = Busy;
							if ((busy2 == null || !busy2()) && !ct.IsCancellationRequested && _003Cwritten_003E5__4 <= MaxBytesPerPass)
							{
								if (GuideResourcePolicy.IsBlocked(current.Url) || LegacyLadderUiCleanup.ShouldSkipPrefetch(current.Url))
								{
									Interlocked.Increment(ref cdhgPhTdA1l);
									continue;
								}
								byte[] array = null;
								try
								{
									array = ReadCached(current.LocalFile);
								}
								catch
								{
								}
								if (array == null || array.Length == 0 || array.Length > MaxBytesPerResource)
								{
									continue;
								}
								string path = ResPaths.UrlPath(current.Url);
								if (!ResPaths.LooksLike(path, array))
								{
									continue;
								}
								string text = ResPaths.ExtOf(path);
								if (text == ".bin")
								{
									text = ResPaths.SniffExt(array) ?? text;
								}
								if (!Inject(current.Url, array, text))
								{
									continue;
								}
								_003Cn_003E5__3++;
								_003Cwritten_003E5__4 += array.Length;
								Interlocked.Increment(ref q4KgPm7X3hr);
								Interlocked.Add(ref QxkgPX1qvbp, array.Length);
								GH7gPMBWa31(current.Url);
								if ((_003Cn_003E5__3 & 0xF) != 0)
								{
									continue;
								}
								awaiter = Task.Yield().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_0393;
							}
							break;
						}
						break;
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap4 != null)
					{
						_003C_003E7__wrap4.Dispose();
					}
				}
				_003C_003E7__wrap4 = null;
				new DefaultInterpolatedStringHandler(34, 3).AppendLiteral("recent window=");
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
				defaultInterpolatedStringHandler.AppendFormatted(windowMs);
				defaultInterpolatedStringHandler.AppendLiteral("ms picked=");
				defaultInterpolatedStringHandler.AppendFormatted(_003Cpicks_003E5__2.Count);
				defaultInterpolatedStringHandler.AppendLiteral(" upgraded=");
				defaultInterpolatedStringHandler.AppendFormatted(_003Cn_003E5__3);
				fLEgP5YLZFR(defaultInterpolatedStringHandler.ToStringAndClear());
				result = _003Cn_003E5__3;
				end_IL_0013:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpicks_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpicks_003E5__2 = null;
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

		static UpgradeRecentAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct WarmAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ushort[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private IEnumerator<string> _003C_003E7__wrap3;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter awaiter;
				ushort scene;
				switch (num)
				{
				case 2:
					try
					{
						if (num != 2)
						{
							goto IL_0066;
						}
						ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter3 = _003C_003Eu__3;
						_003C_003Eu__3 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_005b;
						IL_005b:
						awaiter3.GetResult();
						goto IL_0066;
						IL_0066:
						if (_003C_003E7__wrap3.MoveNext())
						{
							string current = _003C_003E7__wrap3.Current;
							if (Enabled)
							{
								Func<bool> busy2 = Busy;
								if (busy2 == null || !busy2())
								{
									awaiter3 = PrefetchAsync(current, downloadMissing: true, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter3.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__3 = awaiter3;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
										return;
									}
									goto IL_005b;
								}
								break;
							}
							break;
						}
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap3 != null)
						{
							_003C_003E7__wrap3.Dispose();
						}
					}
					_003C_003E7__wrap3 = null;
					fLEgP5YLZFR("warm " + Diag);
					break;
				case 0:
					try
					{
						ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
						if (num != 0)
						{
							awaiter2 = Task.Delay(3000, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						awaiter2.GetResult();
					}
					catch
					{
						break;
					}
					_003C_003E7__wrap1 = RecentScenes(6);
					_003C_003E7__wrap2 = 0;
					goto IL_027c;
				default:
					if (!Enabled)
					{
						break;
					}
					goto case 0;
				case 1:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0263;
					}
					IL_0263:
					awaiter.GetResult();
					_003C_003E7__wrap2++;
					goto IL_027c;
					IL_027c:
					if (_003C_003E7__wrap2 >= _003C_003E7__wrap1.Length)
					{
						_003C_003E7__wrap1 = null;
						_003C_003E7__wrap3 = Apps.GetEnumerator();
						goto case 2;
					}
					scene = _003C_003E7__wrap1[_003C_003E7__wrap2];
					if (Enabled)
					{
						Func<bool> busy = Busy;
						if (busy != null && busy())
						{
							break;
						}
						awaiter = PrefetchSceneAsync(scene, downloadMissing: true, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0263;
					}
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

		static WarmAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const int DefaultMaxConcurrent = 2;

	[CompilerGenerated]
	private static long DtSgPd5BWDe;

	[CompilerGenerated]
	private static long hpugPY8GJh2;

	public const int MaxRecentScenes = 12;

	[CompilerGenerated]
	private static IReadOnlyList<string> GLvgP4v9MRj;

	[CompilerGenerated]
	private static bool djTgPeqRx1w;

	[CompilerGenerated]
	private static bool DSGgPi9pjAM;

	[CompilerGenerated]
	private static Func<bool>? sA9gPFArAvM;

	[CompilerGenerated]
	private static Func<string, CacheEntry> lA0gP7FOfDp;

	[CompilerGenerated]
	private static Func<string, byte[]?> aVpgPnOM8DN;

	[CompilerGenerated]
	private static Func<string, CancellationToken, Task<byte[]?>> R7tgPax0cP8;

	[CompilerGenerated]
	private static Func<string, byte[], string, bool> ziXgP3PcsJ4;

	[CompilerGenerated]
	private static Func<CancellationToken, Task<bool>> SWhgPV7sgl6;

	[CompilerGenerated]
	private static Func<int, IReadOnlyList<CacheItem>> tVCgPlPSVlF;

	[CompilerGenerated]
	private static Action<string> K2SgPI5Io4Z;

	private static readonly SemaphoreSlim sJfgPWYn8C0;

	private static readonly object oUfgPqA3wRG;

	private static readonly List<ushort> SudgPvldtVN;

	private static readonly List<string> fZggPB9qiLx;

	private static bool X8HgPjsHC6w;

	private static bool yj6gPZ03bss;

	private static bool u8UgPUAdqWT;

	private static long q4KgPm7X3hr;

	private static long dhagPtMEhmn;

	private static long k7qgPwFojKw;

	private static long rVpgPCartqt;

	private static long cdhgPhTdA1l;

	private static long QxkgPX1qvbp;

	[CompilerGenerated]
	private static string B4TgPRqHDQ5;

	[CompilerGenerated]
	private static string NbfgPQi7Y98;

	public static long MaxBytesPerResource
	{
		[CompilerGenerated]
		get
		{
			return DtSgPd5BWDe;
		}
		[CompilerGenerated]
		set
		{
			DtSgPd5BWDe = value;
		}
	}

	public static long MaxBytesPerPass
	{
		[CompilerGenerated]
		get
		{
			return hpugPY8GJh2;
		}
		[CompilerGenerated]
		set
		{
			hpugPY8GJh2 = value;
		}
	}

	public static IReadOnlyList<string> Apps
	{
		[CompilerGenerated]
		get
		{
			return GLvgP4v9MRj;
		}
		[CompilerGenerated]
		set
		{
			GLvgP4v9MRj = value;
		}
	}

	public static bool Enabled
	{
		[CompilerGenerated]
		get
		{
			return djTgPeqRx1w;
		}
		[CompilerGenerated]
		set
		{
			djTgPeqRx1w = value;
		}
	}

	public static bool Logging
	{
		[CompilerGenerated]
		get
		{
			return DSGgPi9pjAM;
		}
		[CompilerGenerated]
		set
		{
			DSGgPi9pjAM = value;
		}
	}

	public static Func<bool>? Busy
	{
		[CompilerGenerated]
		get
		{
			return sA9gPFArAvM;
		}
		[CompilerGenerated]
		set
		{
			sA9gPFArAvM = value;
		}
	}

	public static Func<string, CacheEntry> Probe
	{
		[CompilerGenerated]
		get
		{
			return lA0gP7FOfDp;
		}
		[CompilerGenerated]
		set
		{
			lA0gP7FOfDp = value;
		}
	}

	public static Func<string, byte[]?> ReadCached
	{
		[CompilerGenerated]
		get
		{
			return aVpgPnOM8DN;
		}
		[CompilerGenerated]
		set
		{
			aVpgPnOM8DN = value;
		}
	}

	public static Func<string, CancellationToken, Task<byte[]?>> Download
	{
		[CompilerGenerated]
		get
		{
			return R7tgPax0cP8;
		}
		[CompilerGenerated]
		set
		{
			R7tgPax0cP8 = value;
		}
	}

	public static Func<string, byte[], string, bool> Inject
	{
		[CompilerGenerated]
		get
		{
			return ziXgP3PcsJ4;
		}
		[CompilerGenerated]
		set
		{
			ziXgP3PcsJ4 = value;
		}
	}

	public static Func<CancellationToken, Task<bool>> EnsureConfig
	{
		[CompilerGenerated]
		get
		{
			return SWhgPV7sgl6;
		}
		[CompilerGenerated]
		set
		{
			SWhgPV7sgl6 = value;
		}
	}

	public static Func<int, IReadOnlyList<CacheItem>> Enumerate
	{
		[CompilerGenerated]
		get
		{
			return tVCgPlPSVlF;
		}
		[CompilerGenerated]
		set
		{
			tVCgPlPSVlF = value;
		}
	}

	public static Action<string> DeleteEntry
	{
		[CompilerGenerated]
		get
		{
			return K2SgPI5Io4Z;
		}
		[CompilerGenerated]
		set
		{
			K2SgPI5Io4Z = value;
		}
	}

	public static long Upgraded => Interlocked.Read(in q4KgPm7X3hr);

	public static long Downloaded => Interlocked.Read(in dhagPtMEhmn);

	public static long AlreadyFresh => Interlocked.Read(in k7qgPwFojKw);

	public static long Failed => Interlocked.Read(in rVpgPCartqt);

	public static long Skipped => Interlocked.Read(in cdhgPhTdA1l);

	public static long Bytes => Interlocked.Read(in QxkgPX1qvbp);

	public static string LastNote
	{
		[CompilerGenerated]
		get
		{
			return B4TgPRqHDQ5;
		}
		[CompilerGenerated]
		private set
		{
			B4TgPRqHDQ5 = value;
		}
	}

	public static string Diag
	{
		get
		{
			lock (oUfgPqA3wRG)
			{
				return $"on={(Enabled ? 1 : 0)} up={Upgraded} dl={Downloaded} fresh={AlreadyFresh} fail={Failed} skip={Skipped} bytes={Bytes / 1024}KB recent={SudgPvldtVN.Count} idx={fZggPB9qiLx.Count} note={LastNote}";
			}
		}
	}

	public static string IndexDir
	{
		[CompilerGenerated]
		get
		{
			return NbfgPQi7Y98;
		}
		[CompilerGenerated]
		set
		{
			NbfgPQi7Y98 = value;
		}
	}

	[AsyncStateMachine(typeof(PrefetchAsyncStateMachine))]
	public static Task<bool> PrefetchAsync(string path, bool downloadMissing = true, CancellationToken ct = default(CancellationToken))
	{
		PrefetchAsyncStateMachine stateMachine = default(PrefetchAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.path = path;
		stateMachine.downloadMissing = downloadMissing;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static bool IsUpgradableUrl(string? url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		if (GuideResourcePolicy.IsBlocked(url))
		{
			return false;
		}
		int num = url.IndexOf("://", StringComparison.Ordinal);
		if (num >= 0)
		{
			int num2 = url.IndexOf('/', num + 3);
			if (num2 < 0)
			{
				return false;
			}
			int num3 = num + 3;
			string text = url.Substring(num3, num2 - num3).ToLowerInvariant();
			string text2 = ResPaths.UrlPath(url).ToLowerInvariant();
			if (ResPaths.fNGgPPlF3Vr(text2))
			{
				return false;
			}
			if (text2.Contains("cgi-bin", StringComparison.Ordinal))
			{
				return false;
			}
			if (IsBattleResource(text2))
			{
				return false;
			}
			if (text.EndsWith(".17roco.qq.com", StringComparison.Ordinal))
			{
				if (!text2.StartsWith("/res/", StringComparison.Ordinal) && !text2.StartsWith("/apps/", StringComparison.Ordinal) && !text2.StartsWith("/activity/", StringComparison.Ordinal) && !text2.StartsWith("/plugins/", StringComparison.Ordinal) && !text2.StartsWith("/swf/", StringComparison.Ordinal) && !text2.StartsWith("/images/", StringComparison.Ordinal) && !text2.StartsWith("/libs/", StringComparison.Ordinal))
				{
					return text2.StartsWith("/conf/", StringComparison.Ordinal);
				}
				return true;
			}
			if (text.EndsWith(".gfp.tencent-cloud.com", StringComparison.Ordinal))
			{
				return text2.StartsWith("/avatar/", StringComparison.Ordinal);
			}
			return false;
		}
		return false;
	}

	public static IReadOnlyList<CacheItem> SelectUpgradeCandidates(IEnumerable<CacheItem> items, long nowFileTime, long windowTicks, int max, long settleTicks = 0L)
	{
		List<CacheItem> list = new List<CacheItem>();
		foreach (CacheItem item in items)
		{
			if (item.Size <= 0 || item.Size > MaxBytesPerResource || string.IsNullOrEmpty(item.LocalFile) || !IsUpgradableUrl(item.Url))
			{
				continue;
			}
			long lastAccessFileTime = item.LastAccessFileTime;
			if (lastAccessFileTime > 0 && lastAccessFileTime <= CacheProbe.NeverSentinel)
			{
				long num = nowFileTime - lastAccessFileTime;
				if (num <= windowTicks && (settleTicks <= 0 || num >= settleTicks) && !CacheProbe.IsFreshExpire(item.ExpireFileTime, nowFileTime))
				{
					list.Add(item);
				}
			}
		}
		list.Sort((CacheItem a, CacheItem b) => b.LastAccessFileTime.CompareTo(a.LastAccessFileTime));
		if (list.Count > max)
		{
			return list.GetRange(0, max);
		}
		return list;
	}

	[AsyncStateMachine(typeof(UpgradeRecentAsyncStateMachine))]
	public static Task<int> UpgradeRecentAsync(int windowMs = 20000, int max = 150, CancellationToken ct = default(CancellationToken))
	{
		UpgradeRecentAsyncStateMachine stateMachine = default(UpgradeRecentAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<int>.Create();
		stateMachine.windowMs = windowMs;
		stateMachine.max = max;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static IReadOnlyList<string> PlanForVersions(ushort scene, IReadOnlyList<int> versions, Func<int, string?> musicOf)
	{
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (int version in versions)
		{
			foreach (string item in PlanForScene(scene, version, musicOf(version)))
			{
				if (hashSet.Add(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static IReadOnlyList<string> PlanForScene(ushort scene, int ver, string? bgMusic)
	{
		List<string> list = new List<string>(3)
		{
			ResPaths.SceneSwf(scene, ver),
			ResPaths.SceneNpc(scene, ver)
		};
		string text = ResPaths.SceneMusic(bgMusic);
		if (text != null)
		{
			list.Add(text);
		}
		return list;
	}

	[AsyncStateMachine(typeof(PrefetchSceneAsyncStateMachine))]
	public static Task<int> PrefetchSceneAsync(ushort scene, bool downloadMissing = true, CancellationToken ct = default(CancellationToken))
	{
		PrefetchSceneAsyncStateMachine stateMachine = default(PrefetchSceneAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<int>.Create();
		stateMachine.scene = scene;
		stateMachine.downloadMissing = downloadMissing;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void OnSceneRequested(ushort from, ushort to)
	{
		CallbackScope96_0 CS_0024_003C_003E8__locals4 = new CallbackScope96_0();
		CS_0024_003C_003E8__locals4.FBi09KCEJ4c = from;
		CS_0024_003C_003E8__locals4.Edw09PJYsxD = to;
		if (Enabled && CS_0024_003C_003E8__locals4.Edw09PJYsxD != 0)
		{
			Task.Run([AsyncStateMachine(typeof(CallbackScope96_0.AsyncCallbackStateMachine))] () =>
			{
				CallbackScope96_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope96_0.AsyncCallbackStateMachine);
				stateMachine.rODKOqOaiP0 = AsyncTaskMethodBuilder.Create();
				stateMachine.BAwKOvmmm9g = CS_0024_003C_003E8__locals4;
				stateMachine.xTWKOWeuuA6 = -1;
				stateMachine.rODKOqOaiP0.Start(ref stateMachine);
				return stateMachine.rODKOqOaiP0.Task;
			});
		}
	}

	public static void OnSceneArrived(ushort scene)
	{
		CallbackScope97_0 CS_0024_003C_003E8__locals6 = new CallbackScope97_0();
		CS_0024_003C_003E8__locals6.F3X096WxRbW = scene;
		if (!Enabled || CS_0024_003C_003E8__locals6.F3X096WxRbW == 0)
		{
			return;
		}
		SF0gPxvKpJA(CS_0024_003C_003E8__locals6.F3X096WxRbW);
		CS_0024_003C_003E8__locals6.OHI09ofd9DK = false;
		lock (oUfgPqA3wRG)
		{
			if (!u8UgPUAdqWT)
			{
				u8UgPUAdqWT = true;
				CS_0024_003C_003E8__locals6.OHI09ofd9DK = true;
			}
		}
		Task.Run([AsyncStateMachine(typeof(CallbackScope97_0.AsyncCallbackStateMachine))] () =>
		{
			CallbackScope97_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope97_0.AsyncCallbackStateMachine);
			stateMachine.RaFKOULiwQi = AsyncTaskMethodBuilder.Create();
			stateMachine.OxNKOmR5cyh = CS_0024_003C_003E8__locals6;
			stateMachine.tmZKOZVDlwj = -1;
			stateMachine.RaFKOULiwQi.Start(ref stateMachine);
			return stateMachine.RaFKOULiwQi.Task;
		});
	}

	[AsyncStateMachine(typeof(WarmAsyncStateMachine))]
	public static Task WarmAsync(CancellationToken ct = default(CancellationToken))
	{
		WarmAsyncStateMachine stateMachine = default(WarmAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static ushort[] RecentScenes(int max = 12)
	{
		lock (oUfgPqA3wRG)
		{
			nRlgPrTIYCI();
			return SudgPvldtVN.Take(max).ToArray();
		}
	}

	public static bool IsBattleResource(string lowerPath)
	{
		if (!lowerPath.StartsWith("/res/combat/", StringComparison.Ordinal))
		{
			return lowerPath.StartsWith("/res/guardianpet/", StringComparison.Ordinal);
		}
		return true;
	}

	public static int PurgeBattleEntries()
	{
		CallbackScope101_0 CS_0024_003C_003E8__locals4 = new CallbackScope101_0();
		lock (oUfgPqA3wRG)
		{
			FFCgPShayqk();
			CS_0024_003C_003E8__locals4.Ryu09H4SwYA = fZggPB9qiLx.Where((string u) => IsBattleResource(ResPaths.UrlPath(u).ToLowerInvariant())).ToList();
			if (CS_0024_003C_003E8__locals4.Ryu09H4SwYA.Count == 0)
			{
				return 0;
			}
			fZggPB9qiLx.RemoveAll((string u) => CS_0024_003C_003E8__locals4.Ryu09H4SwYA.Contains(u));
			try
			{
				Directory.CreateDirectory(IndexDir);
				File.WriteAllLines(GqxgP8E6Anl(), fZggPB9qiLx);
			}
			catch
			{
			}
		}
		int num = 0;
		foreach (string item in CS_0024_003C_003E8__locals4.Ryu09H4SwYA)
		{
			try
			{
				DeleteEntry(item);
				num++;
			}
			catch
			{
			}
		}
		fLEgP5YLZFR($"purge-battle {num}");
		return num;
	}

	public static int ClearInjected()
	{
		List<string> list;
		lock (oUfgPqA3wRG)
		{
			FFCgPShayqk();
			list = new List<string>(fZggPB9qiLx);
			fZggPB9qiLx.Clear();
		}
		int num = 0;
		foreach (string item in list)
		{
			try
			{
				DeleteEntry(item);
				num++;
			}
			catch
			{
			}
		}
		try
		{
			if (File.Exists(GqxgP8E6Anl()))
			{
				File.Delete(GqxgP8E6Anl());
			}
		}
		catch
		{
		}
		fLEgP5YLZFR($"clear {num}");
		return num;
	}

	[AsyncStateMachine(typeof(SafeEnsureAsyncStateMachine))]
	private static Task<bool> DOagPGjSVQT(CancellationToken P_0)
	{
		SafeEnsureAsyncStateMachine stateMachine = default(SafeEnsureAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.ct = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static byte[]? jHKgP67DQwI(string P_0)
	{
		byte[] result;
		try
		{
			result = ((string.IsNullOrEmpty(P_0) || !File.Exists(P_0)) ? null : File.ReadAllBytes(P_0));
		}
		catch
		{
			result = null;
		}
		return result;
	}

	private static bool q3pgPoLmeZf(string P_0, byte[] P_1, string P_2)
	{
		return ResourceReplacementManager.q9RguW8RDir(P_0, P_1, P_2);
	}

	[SpecialName]
	private static string GqxgP8E6Anl()
	{
		return Path.Combine(IndexDir, "injected.txt");
	}

	[SpecialName]
	private static string xxogPDwXClq()
	{
		return Path.Combine(IndexDir, "recent.txt");
	}

	private static void GH7gPMBWa31(string P_0)
	{
		lock (oUfgPqA3wRG)
		{
			FFCgPShayqk();
			if (fZggPB9qiLx.Contains<string>(P_0, StringComparer.OrdinalIgnoreCase))
			{
				return;
			}
			fZggPB9qiLx.Add(P_0);
			try
			{
				Directory.CreateDirectory(IndexDir);
				if (fZggPB9qiLx.Count > 4000)
				{
					fZggPB9qiLx.RemoveRange(0, fZggPB9qiLx.Count - 2000);
					File.WriteAllLines(GqxgP8E6Anl(), fZggPB9qiLx);
				}
				else
				{
					File.AppendAllText(GqxgP8E6Anl(), P_0 + Environment.NewLine);
				}
			}
			catch
			{
			}
		}
	}

	private static void FFCgPShayqk()
	{
		if (yj6gPZ03bss)
		{
			return;
		}
		yj6gPZ03bss = true;
		try
		{
			if (!File.Exists(GqxgP8E6Anl()))
			{
				return;
			}
			string[] array = File.ReadAllLines(GqxgP8E6Anl());
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length > 0)
				{
					fZggPB9qiLx.Add(text);
				}
			}
		}
		catch
		{
		}
	}

	private static void SF0gPxvKpJA(ushort P_0)
	{
		lock (oUfgPqA3wRG)
		{
			nRlgPrTIYCI();
			SudgPvldtVN.Remove(P_0);
			SudgPvldtVN.Insert(0, P_0);
			if (SudgPvldtVN.Count > 12)
			{
				SudgPvldtVN.RemoveRange(12, SudgPvldtVN.Count - 12);
			}
		}
	}

	private static void BDRgPcLmgjh()
	{
		try
		{
			string[] contents;
			lock (oUfgPqA3wRG)
			{
				nRlgPrTIYCI();
				contents = SudgPvldtVN.Select((ushort s) => s.ToString()).ToArray();
			}
			Directory.CreateDirectory(IndexDir);
			File.WriteAllLines(xxogPDwXClq(), contents);
		}
		catch
		{
		}
	}

	private static void nRlgPrTIYCI()
	{
		if (X8HgPjsHC6w)
		{
			return;
		}
		X8HgPjsHC6w = true;
		try
		{
			if (!File.Exists(xxogPDwXClq()))
			{
				return;
			}
			string[] array = File.ReadAllLines(xxogPDwXClq());
			for (int i = 0; i < array.Length; i++)
			{
				if (ushort.TryParse(array[i].Trim(), out var result) && result != 0 && !SudgPvldtVN.Contains(result))
				{
					SudgPvldtVN.Add(result);
				}
				if (SudgPvldtVN.Count >= 12)
				{
					break;
				}
			}
		}
		catch
		{
		}
	}

	private static void fLEgP5YLZFR(string P_0)
	{
		LastNote = P_0;
		if (!Logging)
		{
			return;
		}
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_cache.log"), $"{DateTime.Now:HH:mm:ss.fff} res: {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	static ResPrefetch()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		DtSgPd5BWDe = 8388608L;
		hpugPY8GJh2 = 67108864L;
		GLvgP4v9MRj = new string[7] { "apps/SpiritStorageApp.swf", "apps/spiritStorageBg/Skin.xml", "apps/spiritStorageBg/0_big.jpg", "apps/spiritStorageBg/spiritListBG/0_big.png", "apps/spiritStorageBg/spiritCellBG/0_big.png", "apps/spiritStorageBg/spiritMsgBg/0_big.png", "apps/MediaPlayer.swf" };
		DSGgPi9pjAM = true;
		lA0gP7FOfDp = CacheProbe.Query;
		aVpgPnOM8DN = jHKgP67DQwI;
		R7tgPax0cP8 = (string path, CancellationToken ct) => VerConfig.GetAsync(path, ct);
		ziXgP3PcsJ4 = q3pgPoLmeZf;
		SWhgPV7sgl6 = (CancellationToken ct) => VerConfig.EnsureAsync(ct);
		tVCgPlPSVlF = (int max) => CacheProbe.Enumerate(max);
		K2SgPI5Io4Z = CacheInjector.Delete;
		sJfgPWYn8C0 = new SemaphoreSlim(2, 2);
		oUfgPqA3wRG = new object();
		SudgPvldtVN = new List<ushort>();
		fZggPB9qiLx = new List<string>();
		B4TgPRqHDQ5 = "";
		NbfgPQi7Y98 = Path.Combine(AppConfig.OwnDir, "cache", "prefetch");
	}
}
