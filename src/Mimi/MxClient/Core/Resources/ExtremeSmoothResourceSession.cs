using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Net;

namespace MxClient.Core.Resources;

internal sealed class ExtremeSmoothResourceSession : IDisposable
{
	[CompilerGenerated]
	private sealed class CallbackScope10_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int BQmKO6sThmO;

			public AsyncValueTaskMethodBuilder fXqKOo2oQxN;

			public CallbackScope10_0 TEGKOMqWGYp;

			public string iaeKOSa7AGa;

			public CancellationToken YrYKOxruIKZ;

			private ConcurrentDictionary<string, byte[]> d1SKOc75Pna;

			private string qUTKOr4PFRx;

			private TaskAwaiter<byte[]?> mDSKO5FNIg3;

			private void MoveNext()
			{
				int num = BQmKO6sThmO;
				CallbackScope10_0 callbackScope10_ = TEGKOMqWGYp;
				try
				{
					TaskAwaiter<byte[]> awaiter;
					byte[] array;
					if (num == 0)
					{
						awaiter = mDSKO5FNIg3;
						mDSKO5FNIg3 = default(TaskAwaiter<byte[]>);
						BQmKO6sThmO = -1;
					}
					else
					{
						d1SKOc75Pna = callbackScope10_.g2a0QfFy4iH;
						qUTKOr4PFRx = iaeKOSa7AGa;
						array = P3VgHOtbEsc(VerConfig.Url(iaeKOSa7AGa));
						if (array != null)
						{
							goto IL_00e7;
						}
						awaiter = VerConfig.GetAsync(iaeKOSa7AGa, YrYKOxruIKZ).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							BQmKO6sThmO = 0;
							mDSKO5FNIg3 = awaiter;
							fXqKOo2oQxN.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					array = awaiter.GetResult() ?? throw new IOException("必要功能场景资源未就绪");
					goto IL_00e7;
					IL_00e7:
					d1SKOc75Pna[qUTKOr4PFRx] = array;
					d1SKOc75Pna = null;
					qUTKOr4PFRx = null;
				}
				catch (Exception exception)
				{
					BQmKO6sThmO = -2;
					fXqKOo2oQxN.SetException(exception);
					return;
				}
				BQmKO6sThmO = -2;
				fXqKOo2oQxN.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				fXqKOo2oQxN.SetStateMachine(P_0);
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

		public ConcurrentDictionary<string, byte[]> g2a0QfFy4iH;

		static CallbackScope10_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CreateAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ExtremeSmoothResourceSession> _003C_003Et__builder;

		public string stamp;

		private CallbackScope10_0 _003C_003E8__1;

		private ExtremeSmoothResourceSession _003Csession_003E5__2;

		private List<(string Url, ExtremeSmoothResourcePolicy.SceneRoute Route)> _003Cplan_003E5__3;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ExtremeSmoothResourceSession result;
			try
			{
				if (num != 0)
				{
					_003Csession_003E5__2 = new ExtremeSmoothResourceSession();
				}
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						_003C_003E8__1 = new CallbackScope10_0();
						XElement[] array = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "assets", "scene_conf.xml")).Root?.Elements("SceneDes").ToArray() ?? Array.Empty<XElement>();
						if (array.Length == 0 || array.Length > 4096)
						{
							throw new InvalidDataException("场景配置不兼容");
						}
						_003Cplan_003E5__3 = new List<(string, ExtremeSmoothResourcePolicy.SceneRoute)>(array.Length * 2);
						XElement[] array2 = array;
						XElement[] array3 = array2;
						foreach (XElement xElement in array3)
						{
							string text = ((string?)xElement.Attribute("id")) ?? "";
							string text2 = ((string?)xElement.Attribute("sceneVer")) ?? "1";
							if (!Regex.IsMatch(text, "\\A[0-9]{1,5}\\z") || !Regex.IsMatch(text2, "\\A[0-9]{1,3}\\z"))
							{
								throw new InvalidDataException("场景编号不兼容");
							}
							string text3 = text + ((text2 == "1") ? "" : ("." + text2));
							if (!Regex.IsMatch(((string?)xElement.Attribute("ver")) ?? "", "\\A[0-9.]{0,30}\\z"))
							{
								throw new InvalidDataException("场景资源版本不兼容");
							}
							string[] array4 = new string[2] { "scene.swf", "npc.xml" };
							string[] array5 = array4;
							foreach (string text4 in array5)
							{
								string text5 = "scene/" + text3 + "/" + text4;
								_003Cplan_003E5__3.Add((ExtremeSmoothResourcePolicy.C8xgHM9l0U6(_003Csession_003E5__2.FDMgH492EVZ() + text5, stamp), ExtremeSmoothResourcePolicy.PlagHolY1mu(text5)));
							}
						}
						IEnumerable<string> source = (from p in _003Cplan_003E5__3
							where p.Route.Original
							select p.Route.Resource).Append("res/scene/163/scene.swf").Distinct<string>(StringComparer.Ordinal);
						_003C_003E8__1.g2a0QfFy4iH = new ConcurrentDictionary<string, byte[]>(StringComparer.Ordinal);
						CreateAsyncStateMachine callbackState1 = this;
						awaiter = Parallel.ForEachAsync(source, new ParallelOptions
						{
							MaxDegreeOfParallelism = 4
						}, [AsyncStateMachine(typeof(CallbackScope10_0.AsyncCallbackStateMachine))] (string resource, CancellationToken ct) =>
						{
							CallbackScope10_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope10_0.AsyncCallbackStateMachine);
							stateMachine.fXqKOo2oQxN = AsyncValueTaskMethodBuilder.Create();
							stateMachine.TEGKOMqWGYp = callbackState1._003C_003E8__1;
							stateMachine.iaeKOSa7AGa = resource;
							stateMachine.YrYKOxruIKZ = ct;
							stateMachine.BQmKO6sThmO = -1;
							stateMachine.fXqKOo2oQxN.Start(ref stateMachine);
							return stateMachine.fXqKOo2oQxN.Task;
						}).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					byte[] array6 = _003C_003E8__1.g2a0QfFy4iH["res/scene/163/scene.swf"];
					bool flag = array6.Length <= 8 || array6.Length > 2097152;
					if (!flag)
					{
						byte b = array6[0];
						bool flag2 = ((b == 67 || b == 70 || b == 90) ? true : false);
						flag = !flag2;
					}
					if (flag || array6[1] != 87 || array6[2] != 83)
					{
						throw new InvalidDataException("163地图资源暂不可用");
					}
					byte[] array7 = "<NpcList/>"u8.ToArray();
					List<(string, ExtremeSmoothResourcePolicy.SceneRoute)>.Enumerator enumerator = _003Cplan_003E5__3.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(string, ExtremeSmoothResourcePolicy.SceneRoute) current = enumerator.Current;
							string item = current.Item1;
							ExtremeSmoothResourcePolicy.SceneRoute item2 = current.Item2;
							object obj = (item2.Original ? _003C_003E8__1.g2a0QfFy4iH[item2.Resource] : ((!item2.bD70QwwLeMk()) ? array7 : array6));
							byte[] p_ = (byte[])obj;
							_003Csession_003E5__2.nQWgH8TABbm(item, p_, item2.bD70QwwLeMk() ? "swf" : "xml", item2.bD70QwwLeMk() ? "application/x-shockwave-flash" : "text/xml");
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator).Dispose();
						}
					}
					Interlocked.Increment(ref qQtgHFtTykS);
					_003Csession_003E5__2.sVagHnD7GmG = true;
					result = _003Csession_003E5__2;
				}
				catch
				{
					_003Csession_003E5__2.Dispose();
					throw;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csession_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csession_003E5__2 = null;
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

		static CreateAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly HashSet<string> OKfgHimbGK0;

	private static int qQtgHFtTykS;

	private int KJsgH7iP4g8;

	private bool sVagHnD7GmG;

	[CompilerGenerated]
	private readonly string we3gHaG98yQ;

	[SpecialName]
	internal static bool Y4ZgHde7040()
	{
		return Volatile.Read(in qQtgHFtTykS) > 0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string FDMgH492EVZ()
	{
		return we3gHaG98yQ;
	}

	[AsyncStateMachine(typeof(CreateAsyncStateMachine))]
	public static Task<ExtremeSmoothResourceSession> xSRgHLTIvMy(string P_0)
	{
		CreateAsyncStateMachine stateMachine = default(CreateAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ExtremeSmoothResourceSession>.Create();
		stateMachine.stamp = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void nQWgH8TABbm(string P_0, byte[] P_1, string P_2, string P_3)
	{
		if (P_0.StartsWith(FDMgH492EVZ(), StringComparison.Ordinal))
		{
			if (OKfgHimbGK0.Add(P_0))
			{
				if (!CacheInjector.Commit(P_0, P_1, P_2, P_3, 1))
				{
					throw new IOException("极限流畅资源准备失败");
				}
				CacheEntry cacheEntry = CacheProbe.Query(P_0);
				if (!cacheEntry.Hit || cacheEntry.Size != P_1.Length || !File.ReadAllBytes(cacheEntry.LocalFile).AsSpan().SequenceEqual(P_1))
				{
					throw new IOException("极限流畅资源未能读回");
				}
			}
			return;
		}
		throw new InvalidDataException("拒绝写原版共享资源地址");
	}

	private static byte[]? P3VgHOtbEsc(string P_0)
	{
		CacheEntry cacheEntry = CacheProbe.Query(P_0);
		if (!cacheEntry.Hit || cacheEntry.Size <= 0 || cacheEntry.Size > 2097152)
		{
			return null;
		}
		try
		{
			return File.ReadAllBytes(cacheEntry.LocalFile);
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception ex2 = ex;
			return ((Func<bool>)(() => (ex2 is IOException || ex2 is UnauthorizedAccessException) ? true : false))();
		}).Invoke())
		{
			return null;
		}
	}

	internal Action? WNlgHD69Y63()
	{
		if (Interlocked.Exchange(ref KJsgH7iP4g8, 1) != 0)
		{
			return null;
		}
		if (sVagHnD7GmG)
		{
			Interlocked.Decrement(ref qQtgHFtTykS);
		}
		return delegate
		{
			foreach (string item in OKfgHimbGK0)
			{
				CacheInjector.Delete(item);
			}
		};
	}

	public void Dispose()
	{
		WNlgHD69Y63()?.Invoke();
	}

	public ExtremeSmoothResourceSession()
	{
		OKfgHimbGK0 = new HashSet<string>(StringComparer.Ordinal);
		we3gHaG98yQ = "https://res.17roco.qq.com/tianji-extreme/" + Guid.NewGuid().ToString("N") + "/";
	}

	[CompilerGenerated]
	private void O0ugHJ7rJbw()
	{
		foreach (string item in OKfgHimbGK0)
		{
			CacheInjector.Delete(item);
		}
	}

	static ExtremeSmoothResourceSession()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
