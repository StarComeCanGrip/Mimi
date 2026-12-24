using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Data.Update;
using MxClient.Startup;

namespace MxClient.Core.Net;

public static class CombatCountdownPatch
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FetchOriginalAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public string path;

		public CancellationToken ct;

		private SocketsHttpHandler _003Chandler_003E5__2;

		private HttpClient _003Chttp_003E5__3;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			byte[] result2;
			try
			{
				try
				{
					if (num != 0)
					{
						_003Chandler_003E5__2 = AngelUpdateClient.USWgL1Z3IfV();
					}
					try
					{
						if (num != 0)
						{
							_003Chttp_003E5__3 = new HttpClient(_003Chandler_003E5__2)
							{
								Timeout = TimeSpan.FromSeconds(20.0)
							};
						}
						try
						{
							ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter;
							if (num == 0)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								string requestUri = "https://res.17roco.qq.com" + path + "?fileVersion=" + VerConfig.Stamp;
								awaiter = _003Chttp_003E5__3.GetByteArrayAsync(requestUri, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							byte[] result = awaiter.GetResult();
							result2 = ((result.Length > 4096) ? result : null);
						}
						finally
						{
							if (num < 0 && _003Chttp_003E5__3 != null)
							{
								((IDisposable)_003Chttp_003E5__3).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Chandler_003E5__2 != null)
						{
							((IDisposable)_003Chandler_003E5__2).Dispose();
						}
					}
				}
				catch
				{
					result2 = null;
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

		static FetchOriginalAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct InstallAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		private byte[] _003Cpatched_003E5__2;

		private Stream _003Cstream_003E5__3;

		private MemoryStream _003Cmemory_003E5__4;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable<byte[]?>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			bool result = false;
			int num = _003C_003E1__state;
			try
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter2;
				ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter;
				switch (num)
				{
				default:
					if (Interlocked.Exchange(ref gpQggTW0Xga, 1) == 0)
					{
						if (!g4QggAMQh6A)
						{
							goto case 0;
						}
						result = false;
					}
					else
					{
						result = true;
					}
					goto end_IL_0032;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_02e6;
				case 2:
					awaiter = _003C_003Eu__3;
					_003C_003Eu__3 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					break;
				case 0:
					{
						try
						{
							if (num != 0)
							{
								_003Cstream_003E5__3 = Assembly.GetExecutingAssembly().GetManifestResourceStream("Tianji.Patches.CombatCountdown");
							}
							try
							{
								if (num == 0)
								{
									goto IL_013f;
								}
								if (_003Cstream_003E5__3 != null)
								{
									_003Cmemory_003E5__4 = new MemoryStream();
									goto IL_013f;
								}
								EN7ggkn5wej("缺少内置补丁资源");
								result = false;
								goto end_IL_0102;
								IL_013f:
								try
								{
									ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter3;
									if (num == 0)
									{
										awaiter3 = _003C_003Eu__1;
										_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
										num = (_003C_003E1__state = -1);
									}
									else
									{
										awaiter3 = _003Cstream_003E5__3.CopyToAsync(_003Cmemory_003E5__4).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
										if (!awaiter3.IsCompleted)
										{
											num = (_003C_003E1__state = 0);
											_003C_003Eu__1 = awaiter3;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
											return;
										}
									}
									awaiter3.GetResult();
									_003Cpatched_003E5__2 = _003Cmemory_003E5__4.ToArray();
								}
								finally
								{
									if (num < 0 && _003Cmemory_003E5__4 != null)
									{
										((IDisposable)_003Cmemory_003E5__4).Dispose();
									}
								}
								goto IL_022d;
								end_IL_0102:;
							}
							finally
							{
								if (num < 0 && _003Cstream_003E5__3 != null)
								{
									((IDisposable)_003Cstream_003E5__3).Dispose();
								}
							}
							goto end_IL_00c9;
							IL_022d:
							_003Cstream_003E5__3 = null;
							_003Cmemory_003E5__4 = null;
							goto IL_025c;
							end_IL_00c9:;
						}
						catch (Exception ex)
						{
							EN7ggkn5wej("读取内置补丁失败: " + ex.Message);
							result = false;
						}
						goto end_IL_0032;
					}
					IL_025c:
					if (!(QoUgg94uWcX(_003Cpatched_003E5__2) != "F5311BCA2572CBF2C71AC2388EA11B1D4C9943AEE4072A1C1782E908946BAD08"))
					{
						awaiter2 = VerConfig.EnsureAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_02e6;
					}
					EN7ggkn5wej("内置补丁哈希不符");
					result = false;
					goto end_IL_0032;
					IL_02e6:
					if (awaiter2.GetResult())
					{
						awaiter = q2ugg2Zf0tc(wu4ggsPV1B9[0]).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							break;
						}
						_003C_003E1__state = 2;
						_003C_003Eu__3 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					EN7ggkn5wej("ver.config 未就绪");
					result = false;
					goto end_IL_0032;
				}
				byte[] result2 = awaiter.GetResult();
				if (result2 != null)
				{
					string text = QoUgg94uWcX(result2);
					if (!(text != "9848031A1E0C61B8F51441CD1DBE763BC909F64BB79814FD972024502EF3569B"))
					{
						int num2 = 0;
						string[] wu4ggsPV1B = wu4ggsPV1B9;
						for (int i = 0; i < wu4ggsPV1B.Length; i++)
						{
							if (CacheInjector.Commit(VerConfig.Url(wu4ggsPV1B[i]), _003Cpatched_003E5__2, "swf", "application/x-shockwave-flash", 30))
							{
								num2++;
							}
						}
						TYJggpRZeb1($"countdown patch installed: urls={num2}/{wu4ggsPV1B9.Length} bytes={_003Cpatched_003E5__2.Length}");
						result = num2 > 0;
					}
					else
					{
						EN7ggkn5wej("官方插件版本已变（" + text.Substring(0, 12) + "），按规则跳过补丁");
						result = false;
					}
				}
				else
				{
					EN7ggkn5wej("下载官方插件失败（可能处于离线）");
					result = false;
				}
				end_IL_0032:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpatched_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpatched_003E5__2 = null;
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

		static InstallAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct DelayedInstallAsyncStateMachine : IAsyncStateMachine
	{
		public int u6TKOENLmo5;

		public AsyncTaskMethodBuilder YvNKOujKgdq;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter AmHKOKNgD9T;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter WIvKOPuT9Sy;

		private void MoveNext()
		{
			int num = u6TKOENLmo5;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter;
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = WIvKOPuT9Sy;
							WIvKOPuT9Sy = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
							u6TKOENLmo5 = -1;
							goto IL_0147;
						}
						awaiter2 = Task.Delay(1500).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							u6TKOENLmo5 = 0;
							AmHKOKNgD9T = awaiter2;
							YvNKOujKgdq.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = AmHKOKNgD9T;
						AmHKOKNgD9T = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						u6TKOENLmo5 = -1;
					}
					awaiter2.GetResult();
					awaiter = fulggN1CaLC().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						u6TKOENLmo5 = 1;
						WIvKOPuT9Sy = awaiter;
						YvNKOujKgdq.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0147;
					IL_0147:
					awaiter.GetResult();
				}
				catch (Exception ex)
				{
					TYJggpRZeb1("countdown install exception: " + ex.Message);
				}
			}
			catch (Exception exception)
			{
				u6TKOENLmo5 = -2;
				YvNKOujKgdq.SetException(exception);
				return;
			}
			u6TKOENLmo5 = -2;
			YvNKOujKgdq.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine P_0)
		{
			YvNKOujKgdq.SetStateMachine(P_0);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
		{
			SetStateMachine(P_0);
		}

		static DelayedInstallAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string OriginalSha256 = "9848031A1E0C61B8F51441CD1DBE763BC909F64BB79814FD972024502EF3569B";

	public const string PatchedSha256 = "F5311BCA2572CBF2C71AC2388EA11B1D4C9943AEE4072A1C1782E908946BAD08";

	private static readonly string[] wu4ggsPV1B9;

	private static int gpQggTW0Xga;

	private static bool g4QggAMQh6A;

	public static string LogPath => Path.Combine(Path.GetTempPath(), "mx_flash_playback.log");

	public static void InstallInBackground()
	{
		if (!OperatingSystem.IsWindows())
		{
			return;
		}
		try
		{
			if (!ApplicationStartup.GetConfig().CombatCountdownFix)
			{
				return;
			}
		}
		catch
		{
		}
		Task.Run([AsyncStateMachine(typeof(DelayedInstallAsyncStateMachine))] () =>
		{
			DelayedInstallAsyncStateMachine stateMachine = default(DelayedInstallAsyncStateMachine);
			stateMachine.YvNKOujKgdq = AsyncTaskMethodBuilder.Create();
			stateMachine.u6TKOENLmo5 = -1;
			stateMachine.YvNKOujKgdq.Start(ref stateMachine);
			return stateMachine.YvNKOujKgdq.Task;
		});
	}

	[AsyncStateMachine(typeof(InstallAsyncStateMachine))]
	private static Task<bool> fulggN1CaLC()
	{
		InstallAsyncStateMachine stateMachine = default(InstallAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static int Remove()
	{
		int num = 0;
		try
		{
			if (!VerConfig.Ready)
			{
				return 0;
			}
			string[] array = wu4ggsPV1B9;
			for (int i = 0; i < array.Length; i++)
			{
				CacheInjector.Delete(VerConfig.Url(array[i]));
				num++;
			}
			TYJggpRZeb1("countdown patch removed: " + num);
		}
		catch
		{
		}
		return num;
	}

	[AsyncStateMachine(typeof(FetchOriginalAsyncStateMachine))]
	private static Task<byte[]?> q2ugg2Zf0tc(string P_0, CancellationToken P_1 = default(CancellationToken))
	{
		FetchOriginalAsyncStateMachine stateMachine = default(FetchOriginalAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<byte[]>.Create();
		stateMachine.path = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string QoUgg94uWcX(byte[] P_0)
	{
		return Convert.ToHexString(SHA256.HashData(P_0));
	}

	private static void EN7ggkn5wej(string P_0)
	{
		g4QggAMQh6A = true;
		TYJggpRZeb1("countdown patch skipped: " + P_0);
	}

	private static void TYJggpRZeb1(string P_0)
	{
		try
		{
			File.AppendAllText(LogPath, DateTime.Now.ToString("HH:mm:ss.fff") + " [countdown] " + P_0 + Environment.NewLine);
		}
		catch
		{
		}
	}

	static CombatCountdownPatch()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		wu4ggsPV1B9 = new string[2] { "/plugins/Combat/CombatPluginLib.swf", "/plugins/Combat/CombatPluginLib.60430.swf" };
	}
}
