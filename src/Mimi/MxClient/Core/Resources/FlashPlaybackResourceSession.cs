using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Net;

namespace MxClient.Core.Resources;

internal sealed class FlashPlaybackResourceSession : IDisposable
{
	[CompilerGenerated]
	private sealed class CallbackScope26_0
	{
		public byte[] QQo0NbpNrpd;

		static CallbackScope26_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CheckCurrentMovieAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = qkkgH22xFHr.GetByteArrayAsync("https://res.17roco.qq.com/main.swf").ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
					}
					result = Convert.ToHexString(SHA256.HashData(awaiter.GetResult())) == "9E2BE5C5EE956F379995F269C347EE45AE4CE42AD170EA1BE8F15CCEA1EB0A56";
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

		static CheckCurrentMovieAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct TryPrepareAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<FlashPlaybackResourceSession> _003C_003Et__builder;

		public GuidePreparation guide;

		public bool extremeSmooth;

		private CallbackScope26_0 _003C_003E8__1;

		public bool combatNavigation;

		public bool playbackEnabled;

		private ExtremeSmoothResourceSession _003Cextreme_003E5__2;

		private NavigationIconResourceSession _003Cnavigation_003E5__3;

		private Stream _003Cswf_003E5__4;

		private MemoryStream _003Cbytes_003E5__5;

		private string _003CpreparedSha256_003E5__6;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private TaskAwaiter<ExtremeSmoothResourceSession> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			FlashPlaybackResourceSession result = null;
			try
			{
				if ((uint)num > 2u)
				{
					_003Cextreme_003E5__2 = null;
					_003Cnavigation_003E5__3 = null;
				}
				try
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0448;
					}
					if ((uint)(num - 1) <= 1u)
					{
						goto IL_0052;
					}
					_003C_003E8__1 = new CallbackScope26_0();
					mfhgHX9lClS("");
					if (guide.Enabled)
					{
						if (!extremeSmooth || guide.Isolated)
						{
							awaiter = GSPgH9QDLfL.Value.ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0448;
						}
						mfhgHX9lClS("极限模式缺少本次独立配置");
						result = null;
					}
					else
					{
						mfhgHX9lClS("本次指南准备不可用，不能启用本地主桥");
						result = null;
					}
					goto end_IL_002b;
					IL_005b:
					_003C_003E8__1 = null;
					_003Cswf_003E5__4 = null;
					_003Cbytes_003E5__5 = null;
					_003CpreparedSha256_003E5__6 = null;
					goto IL_0531;
					IL_0448:
					if (awaiter.GetResult())
					{
						_003Cswf_003E5__4 = typeof(FlashPlaybackResourceSession).Assembly.GetManifestResourceStream("Tianji.FlashPlayback.Main");
						goto IL_0052;
					}
					mfhgHX9lClS("官方主资源版本未能确认");
					result = null;
					goto end_IL_002b;
					IL_0052:
					try
					{
						if ((uint)(num - 1) <= 1u)
						{
							goto IL_00c8;
						}
						if (_003Cswf_003E5__4 != null)
						{
							_003Cbytes_003E5__5 = new MemoryStream();
							goto IL_00c8;
						}
						mfhgHX9lClS("缺少本机主资源");
						result = null;
						goto end_IL_0086;
						IL_00c8:
						try
						{
							ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter2;
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_021f;
							}
							TaskAwaiter<ExtremeSmoothResourceSession> awaiter3;
							if (num == 2)
							{
								awaiter3 = _003C_003Eu__3;
								_003C_003Eu__3 = default(TaskAwaiter<ExtremeSmoothResourceSession>);
								num = (_003C_003E1__state = -1);
								goto IL_0209;
							}
							_003Cswf_003E5__4.CopyTo(_003Cbytes_003E5__5);
							_003C_003E8__1.QQo0NbpNrpd = _003Cbytes_003E5__5.ToArray();
							if (iWDgHWuIe1G(_003C_003E8__1.QQo0NbpNrpd, extremeSmooth, extremeSmooth | combatNavigation, !guide.Isolated))
							{
								TryPrepareAsyncStateMachine callbackState1 = this;
								awaiter2 = Task.Run(() => Convert.ToHexString(SHA256.HashData(callbackState1._003C_003E8__1.QQo0NbpNrpd))).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (awaiter2.IsCompleted)
								{
									goto IL_021f;
								}
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							mfhgHX9lClS("需更新带官方指南、导航健康V4与静态背景V2接口的主资源");
							result = null;
							goto end_IL_00c8;
							IL_02bc:
							string text = "https://res.17roco.qq.com/main.swf?tianjiPlayback=" + Guid.NewGuid().ToString("N");
							if (!CacheInjector.Commit(text, _003C_003E8__1.QQo0NbpNrpd, "swf", "application/x-shockwave-flash", 1))
							{
								mfhgHX9lClS("本机主资源缓存未就绪");
								CacheInjector.Delete(text);
								goto IL_005b;
							}
							result = new FlashPlaybackResourceSession(text, _003CpreparedSha256_003E5__6, playbackEnabled, _003Cextreme_003E5__2, _003Cnavigation_003E5__3, guide);
							goto end_IL_00c8;
							IL_021f:
							string result2 = awaiter2.GetResult();
							_003CpreparedSha256_003E5__6 = result2;
							if (extremeSmooth | combatNavigation)
							{
								_003Cnavigation_003E5__3 = NavigationIconResourceSession.nRugKkLhDxJ(extremeSmooth);
							}
							if (!extremeSmooth)
							{
								goto IL_02bc;
							}
							awaiter3 = ExtremeSmoothResourceSession.xSRgHLTIvMy(guide.VersionStamp).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_0209;
							IL_0209:
							ExtremeSmoothResourceSession result3 = awaiter3.GetResult();
							_003Cextreme_003E5__2 = result3;
							goto IL_02bc;
							end_IL_00c8:;
						}
						finally
						{
							if (num < 0 && _003Cbytes_003E5__5 != null)
							{
								((IDisposable)_003Cbytes_003E5__5).Dispose();
							}
						}
						end_IL_0086:;
					}
					finally
					{
						if (num < 0 && _003Cswf_003E5__4 != null)
						{
							((IDisposable)_003Cswf_003E5__4).Dispose();
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					string p_ = ((ex is IOException || ex is InvalidDataException) ? ex.Message : ex.GetType().Name);
					mfhgHX9lClS(p_);
					goto IL_0531;
				}
				goto end_IL_0013;
				IL_0531:
				_003Cextreme_003E5__2?.Dispose();
				_003Cnavigation_003E5__3?.Dispose();
				result = null;
				end_IL_0013:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cextreme_003E5__2 = null;
				_003Cnavigation_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cextreme_003E5__2 = null;
			_003Cnavigation_003E5__3 = null;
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

		static TryPrepareAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient qkkgH22xFHr;

	private static readonly Lazy<Task<bool>> GSPgH9QDLfL;

	[CompilerGenerated]
	private readonly string Ik3gHkZsSp1;

	[CompilerGenerated]
	private readonly string ViFgHpkIH4H;

	[CompilerGenerated]
	private readonly bool lJvgHsBgitX;

	private readonly ExtremeSmoothResourceSession? GPNgHTIhX9H;

	private readonly NavigationIconResourceSession? VxygHAs5ITF;

	private readonly GuidePreparation B2KgH1tb2GO;

	[CompilerGenerated]
	private static string VT8gHftGy1L;

	[SpecialName]
	[CompilerGenerated]
	public string id0gHBgPcix()
	{
		return Ik3gHkZsSp1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Ce4gHZo6QQu()
	{
		return ViFgHpkIH4H;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool ROGgHmRlpN6()
	{
		return lJvgHsBgitX;
	}

	[SpecialName]
	public bool bcVgHw5W4n8()
	{
		return GPNgHTIhX9H != null;
	}

	[SpecialName]
	[CompilerGenerated]
	public static string wBogHhvWjZR()
	{
		return VT8gHftGy1L;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void mfhgHX9lClS(string P_0)
	{
		VT8gHftGy1L = P_0;
	}

	internal string lATgHl65XQV(byte[] P_0)
	{
		if (bcVgHw5W4n8())
		{
			NavigationIconResourceSession vxygHAs5ITF = VxygHAs5ITF;
			if (vxygHAs5ITF != null)
			{
				return vxygHAs5ITF.vGOgKp9JRt0(P_0);
			}
		}
		throw new InvalidOperationException("请在极限流畅模式使用静态背景");
	}

	[SpecialName]
	public string EFFgHQL6L4f()
	{
		return B2KgH1tb2GO.FlashVars + "&tianjiPlaybackEnabled=" + (ROGgHmRlpN6() ? "1" : "0") + "&tianjiExtremeSmooth=" + (bcVgHw5W4n8() ? "1" : "0") + ((VxygHAs5ITF == null) ? "" : ("&tianjiNativeRoot=" + Uri.EscapeDataString(VxygHAs5ITF.wvagKs1ispe()))) + ((GPNgHTIhX9H == null) ? "" : ("&tianjiExtremeRoot=" + Uri.EscapeDataString(GPNgHTIhX9H.FDMgH492EVZ())));
	}

	private FlashPlaybackResourceSession(string P_0, string P_1, bool P_2, ExtremeSmoothResourceSession? extreme, NavigationIconResourceSession? navigation, GuidePreparation P_5)
	{
		Ik3gHkZsSp1 = P_0;
		ViFgHpkIH4H = P_1;
		lJvgHsBgitX = P_2;
		GPNgHTIhX9H = extreme;
		VxygHAs5ITF = navigation;
		B2KgH1tb2GO = P_5;
	}

	[AsyncStateMachine(typeof(TryPrepareAsyncStateMachine))]
	public static Task<FlashPlaybackResourceSession?> iV0gHI4o42K(GuidePreparation P_0, bool P_1 = true, bool P_2 = false, bool P_3 = false)
	{
		TryPrepareAsyncStateMachine stateMachine = default(TryPrepareAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<FlashPlaybackResourceSession>.Create();
		stateMachine.guide = P_0;
		stateMachine.playbackEnabled = P_1;
		stateMachine.extremeSmooth = P_2;
		stateMachine.combatNavigation = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool iWDgHWuIe1G(byte[] P_0, bool P_1, bool P_2, bool P_3)
	{
		byte[] array = null;
		if (P_0.Length >= 8 && P_0.Length <= 16777216)
		{
			if (P_0[0] == 67 && P_0[1] == 87 && P_0[2] == 83)
			{
				using MemoryStream stream = new MemoryStream(P_0, 8, P_0.Length - 8);
				using ZLibStream zLibStream = new ZLibStream(stream, CompressionMode.Decompress);
				using MemoryStream memoryStream = new MemoryStream();
				byte[] array2 = new byte[8192];
				int num;
				while ((num = zLibStream.Read(array2)) > 0)
				{
					if (memoryStream.Length + num <= 16777216)
					{
						memoryStream.Write(array2, 0, num);
						continue;
					}
					return false;
				}
				array = memoryStream.ToArray();
			}
			else
			{
				if (P_0[0] != 70 || P_0[1] != 87 || P_0[2] != 83)
				{
					return false;
				}
				array = P_0;
			}
			if (array.AsSpan().IndexOf("tianjiCombatStallReviewV1"u8) < 0)
			{
				if (array.AsSpan().IndexOf(Encoding.ASCII.GetBytes("tianjiPrepareGuideVersion")) < 0 || (P_3 && array.AsSpan().IndexOf(Encoding.ASCII.GetBytes("tianjiGuideOfficialV1")) < 0) || (P_1 && array.AsSpan().IndexOf(Encoding.ASCII.GetBytes("tianjiExtremeHttpsResourcesV2")) < 0) || (P_2 && array.AsSpan().IndexOf(Encoding.ASCII.GetBytes("tianjiNativeNavigationV3")) < 0) || (P_2 && array.AsSpan().IndexOf(Encoding.ASCII.GetBytes("tianjiNativeNavigationV4")) < 0) || (P_1 && array.AsSpan().IndexOf(Encoding.ASCII.GetBytes("tianjiNativeSettingsV4")) < 0))
				{
					return false;
				}
				if (P_1)
				{
					return array.AsSpan().IndexOf(Encoding.ASCII.GetBytes("tianjiStaticBackgroundV2")) >= 0;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	[AsyncStateMachine(typeof(CheckCurrentMovieAsyncStateMachine))]
	private static Task<bool> iF6gHqRYplR()
	{
		CheckCurrentMovieAsyncStateMachine stateMachine = default(CheckCurrentMovieAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	internal Task VYUgHvcOcRJ()
	{
		Action action = GPNgHTIhX9H?.WNlgHD69Y63();
		Dispose();
		if (action != null)
		{
			return Task.Run(action);
		}
		return Task.CompletedTask;
	}

	public void Dispose()
	{
		GPNgHTIhX9H?.Dispose();
		VxygHAs5ITF?.Dispose();
		CacheInjector.Delete(id0gHBgPcix());
		B2KgH1tb2GO.Dispose();
	}

	static FlashPlaybackResourceSession()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		qkkgH22xFHr = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(3.0),
			MaxResponseContentBufferSize = 131072L
		};
		GSPgH9QDLfL = new Lazy<Task<bool>>(iF6gHqRYplR);
		VT8gHftGy1L = "";
	}
}
