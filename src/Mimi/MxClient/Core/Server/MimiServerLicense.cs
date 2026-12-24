using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Privacy;

namespace MxClient.Core.Server;

public static class MimiServerLicense
{
	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public List<string> ch90jQ1nfaw;

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ActivateAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ServerLicenseResult> _003C_003Et__builder;

		public string key;

		public string clientVersion;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ServerLicenseResult result;
			try
			{
				ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_0158;
				}
				if (Enabled)
				{
					if (MimiLicense.IsWellFormed(key))
					{
						string device = MimiLicense.DeviceId();
						object p_ = new
						{
							key = MimiLicense.Format(key),
							device = device,
							clientVersion = (clientVersion ?? ""),
							qq = MimiIdentity.Qq,
							kickEpoch = (Current?.KickEpoch ?? 0)
						};
						awaiter = zAGy92ZkkyA("/api/license/activate", p_, MimiLicense.Format(key), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_0158;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					result = new ServerLicenseResult(Valid: false, "INVALID_KEY_FORMAT", "卡密应为 16 位字母或数字", Current);
				}
				else
				{
					result = new ServerLicenseResult(Valid: false, "DISABLED", "未配置 TIANJI_LICENSE_URL", null);
				}
				goto end_IL_001f;
				IL_0158:
				result = awaiter.GetResult();
				end_IL_001f:;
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

		static ActivateAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EnsureOpenAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ServerLicenseResult> _003C_003Et__builder;

		public string clientVersion;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ServerLicenseResult result;
			try
			{
				if (num == 0)
				{
					goto IL_00a0;
				}
				if (Enabled)
				{
					ServerLicenseState serverLicenseState = Current ?? Load();
					if (serverLicenseState != null && !string.IsNullOrWhiteSpace(serverLicenseState.Token) && !serverLicenseState.Revoked)
					{
						result = new ServerLicenseResult(Valid: true, "OK", "", serverLicenseState);
					}
					else if (!string.IsNullOrWhiteSpace(MimiIdentity.Qq))
					{
						if (Interlocked.Exchange(ref tRbyk8eLc3P, 1) != 1)
						{
							goto IL_00a0;
						}
						result = new ServerLicenseResult(Valid: false, "OPENING", "正在自动登记", serverLicenseState);
					}
					else
					{
						result = new ServerLicenseResult(Valid: false, "INVALID_QQ", "还没有识别到游戏 QQ", serverLicenseState);
					}
				}
				else
				{
					result = new ServerLicenseResult(Valid: false, "DISABLED", "服务端未配置", Current);
				}
				goto end_IL_0008;
				IL_00a0:
				try
				{
					ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter = OpenAsync(clientVersion, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					result = awaiter.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						Interlocked.Exchange(ref tRbyk8eLc3P, 0);
					}
				}
				end_IL_0008:;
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

		static EnsureOpenAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HeartbeatAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ServerLicenseResult> _003C_003Et__builder;

		public string clientVersion;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ServerLicenseResult result;
			try
			{
				ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_020f;
				}
				if (Enabled)
				{
					ServerLicenseState serverLicenseState = Current;
					if (serverLicenseState == null)
					{
						serverLicenseState = Load();
					}
					ServerLicenseState serverLicenseState2 = serverLicenseState;
					PresenceSnapshot presenceSnapshot = MimiPresence.Snapshot();
					object obj = serverLicenseState2?.Token;
					if (obj == null)
					{
						obj = "";
					}
					var p_ = new
					{
						token = (string)obj,
						key = (string.IsNullOrWhiteSpace(serverLicenseState2?.Key) ? "" : MimiLicense.Format(serverLicenseState2.Key)),
						device = MimiLicense.DeviceId(),
						clientVersion = (clientVersion ?? ""),
						ipv4 = MimiPresence.bhcy2iCfBgH(),
						qq = MimiIdentity.Qq,
						gameUin = MimiIdentity.GameUin,
						kickEpoch = (serverLicenseState2?.KickEpoch ?? 0),
						scene = presenceSnapshot.Scene,
						sceneName = presenceSnapshot.SceneName,
						inGame = presenceSnapshot.InGame,
						inBattle = presenceSnapshot.InBattle,
						uptimeSec = presenceSnapshot.UptimeSec
					};
					awaiter = zAGy92ZkkyA("/api/license/heartbeat", p_, serverLicenseState2?.Key ?? "", ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_020f;
				}
				result = new ServerLicenseResult(Valid: false, "DISABLED", "未配置 TIANJI_LICENSE_URL", null);
				goto end_IL_000b;
				IL_020f:
				result = awaiter.GetResult();
				end_IL_000b:;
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

		static HeartbeatAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct OpenAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ServerLicenseResult> _003C_003Et__builder;

		public string clientVersion;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ServerLicenseResult result;
			try
			{
				ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_0169;
				}
				if (Enabled)
				{
					string qq = MimiIdentity.Qq;
					if (!string.IsNullOrWhiteSpace(qq))
					{
						object p_ = new
						{
							qq = qq,
							device = MimiLicense.DeviceId(),
							clientVersion = (clientVersion ?? ""),
							kickEpoch = (Current?.KickEpoch ?? 0)
						};
						awaiter = zAGy92ZkkyA("/api/license/open", p_, "", ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_0169;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					result = new ServerLicenseResult(Valid: false, "INVALID_QQ", "请先填 QQ 号", Current);
				}
				else
				{
					result = new ServerLicenseResult(Valid: false, "DISABLED", "服务端未配置", null);
				}
				goto end_IL_000b;
				IL_0169:
				result = awaiter.GetResult();
				end_IL_000b:;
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

		static OpenAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PostAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ServerLicenseResult> _003C_003Et__builder;

		public object body;

		public string path;

		public CancellationToken ct;

		public string key;

		private StringContent _003Ccontent_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			string text = null;
			int num = _003C_003E1__state;
			ServerLicenseResult result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_005b;
				}
				text = MimiServerConfig.LicenseBaseUrl;
				if (text != null)
				{
					goto IL_005b;
				}
				result = new ServerLicenseResult(Valid: false, "DISABLED", "未配置服务端地址", Current);
				goto end_IL_0016;
				IL_005b:
				Exception ex3 = default(Exception);
				try
				{
					HttpClient httpClient = null;
					if ((uint)num > 1u)
					{
						httpClient = GSdykb3vUkT();
						_003Ccontent_003E5__2 = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
					}
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter configuredTaskAwaiter;
						if (num != 0)
						{
							if (num == 1)
							{
								goto IL_0239;
							}
							configuredTaskAwaiter = httpClient.PostAsync(text + path, _003Ccontent_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!configuredTaskAwaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								configuredTaskAwaiter = (_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter));
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref configuredTaskAwaiter, ref this);
								return;
							}
						}
						else
						{
							configuredTaskAwaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						HttpResponseMessage result2 = configuredTaskAwaiter.GetResult();
						_003Cresponse_003E5__3 = result2;
						goto IL_0239;
						IL_0239:
						try
						{
							ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter;
							if (num != 1)
							{
								awaiter = _003Cresponse_003E5__3.Content.ReadAsStringAsync(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							else
							{
								awaiter = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							ServerLicenseResult serverLicenseResult = k5By99YNDsL(awaiter.GetResult(), (int)_003Cresponse_003E5__3.StatusCode, key);
							LastError = (serverLicenseResult.Valid ? "" : serverLicenseResult.Reason);
							result = serverLicenseResult;
						}
						finally
						{
							if (num < 0 && _003Cresponse_003E5__3 != null)
							{
								((IDisposable)_003Cresponse_003E5__3).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Ccontent_003E5__2 != null)
						{
							((IDisposable)_003Ccontent_003E5__2).Dispose();
						}
					}
				}
				catch (Exception ex) when (ex is OperationCanceledException && ct.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception ex2) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					ex3 = ex2;
					return ((Func<bool>)(() => (ex3 is HttpRequestException || ex3 is TaskCanceledException || ex3 is IOException) ? true : false))();
				}).Invoke())
				{
					LastError = ex3.Message;
					ServerLicenseState serverLicenseState = Current ?? Load();
					result = ((serverLicenseState == null || !IsUsableOffline(serverLicenseState, DateTime.Now, out var _)) ? new ServerLicenseResult(Valid: false, "OFFLINE", "服务端不可达：" + ex3.Message, serverLicenseState) : new ServerLicenseResult(Valid: true, "OFFLINE_GRACE", "服务端不可达，沿用离线宽限（剩余到 " + serverLicenseState.GraceUntil.LocalDateTime.ToString("yyyy-MM-dd HH:mm") + "）", serverLicenseState));
				}
				end_IL_0016:;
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

		static PostAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct VerifyAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ServerLicenseResult> _003C_003Et__builder;

		public string clientVersion;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ServerLicenseResult result;
			try
			{
				ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_013f;
				}
				if (Enabled)
				{
					ServerLicenseState serverLicenseState = Current ?? Load();
					if (serverLicenseState != null && !string.IsNullOrWhiteSpace(serverLicenseState.Token))
					{
						var p_ = new
						{
							token = serverLicenseState.Token,
							device = MimiLicense.DeviceId(),
							clientVersion = (clientVersion ?? ""),
							qq = MimiIdentity.Qq,
							kickEpoch = serverLicenseState.KickEpoch
						};
						awaiter = zAGy92ZkkyA("/api/license/verify", p_, serverLicenseState.Key, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_013f;
					}
					result = new ServerLicenseResult(Valid: false, "NO_CACHE", "本机没有服务端授权缓存，请先激活", null);
				}
				else
				{
					result = new ServerLicenseResult(Valid: false, "DISABLED", "未配置 TIANJI_LICENSE_URL", null);
				}
				goto end_IL_0008;
				IL_013f:
				result = awaiter.GetResult();
				end_IL_0008:;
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

		static VerifyAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly object P9AykGv83uW;

	private static readonly JsonSerializerOptions Wdcyk6yCUrd;

	private static HttpClient? FrkykoYvsR5;

	[CompilerGenerated]
	private static ServerLicenseState? fBfykMKsaCC;

	[CompilerGenerated]
	private static string ARZykS4Q8hQ;

	[CompilerGenerated]
	private static IReadOnlyList<ServerNotice> Q2gykxAkAes;

	[CompilerGenerated]
	private static string? mC4ykcTjifW;

	[CompilerGenerated]
	private static string? eV8ykrX41DD;

	[CompilerGenerated]
	private static string? eHRyk5OLwPs;

	[CompilerGenerated]
	private static bool d1uykLTQgHw;

	private static int tRbyk8eLc3P;

	public static ServerLicenseState? Current
	{
		[CompilerGenerated]
		get
		{
			return LocalTestPrivacy.OperatorServicesDisabled ? null : fBfykMKsaCC;
		}
		[CompilerGenerated]
		private set
		{
			fBfykMKsaCC = value;
		}
	}

	public static string LastError
	{
		[CompilerGenerated]
		get
		{
			return ARZykS4Q8hQ;
		}
		[CompilerGenerated]
		private set
		{
			ARZykS4Q8hQ = value;
		}
	}

	public static IReadOnlyList<ServerNotice> LastNotices
	{
		[CompilerGenerated]
		get
		{
			return Q2gykxAkAes;
		}
		[CompilerGenerated]
		private set
		{
			Q2gykxAkAes = value;
		}
	}

	public static string? MinClientVersion
	{
		[CompilerGenerated]
		get
		{
			return mC4ykcTjifW;
		}
		[CompilerGenerated]
		private set
		{
			mC4ykcTjifW = value;
		}
	}

	public static string? DownloadHint
	{
		[CompilerGenerated]
		get
		{
			return eV8ykrX41DD;
		}
		[CompilerGenerated]
		private set
		{
			eV8ykrX41DD = value;
		}
	}

	public static string? PolicyMessage
	{
		[CompilerGenerated]
		get
		{
			return eHRyk5OLwPs;
		}
		[CompilerGenerated]
		private set
		{
			eHRyk5OLwPs = value;
		}
	}

	public static bool PolicyEnforced
	{
		[CompilerGenerated]
		get
		{
			return d1uykLTQgHw;
		}
		[CompilerGenerated]
		private set
		{
			d1uykLTQgHw = value;
		}
	}

	public static string UpdatePrompt
	{
		get
		{
			object obj = MinClientVersion;
			if (obj == null)
			{
				obj = Load()?.MinClientVersion;
			}
			string text = (string)obj;
			string text2 = DownloadHint ?? Load()?.DownloadHint;
			if (string.IsNullOrWhiteSpace(text))
			{
				return "客户端版本过低，请更新后再登录";
			}
			if (!string.IsNullOrWhiteSpace(text2))
			{
				return "请更新到 " + text + "：" + text2;
			}
			return "请更新到 " + text + " 后再登录";
		}
	}

	public static bool Enabled
	{
		get
		{
			if (MimiServerConfig.LicenseEnabled)
			{
				return MimiServerConfig.LicensePublicKey != null;
			}
			return false;
		}
	}

	public static bool HasFeature(string feature)
	{
		List<string> list = Current?.Features ?? Load()?.Features;
		if (list != null && list.Count > 0)
		{
			return list.Contains<string>(feature, StringComparer.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool IsClientSupported(string? currentVersion)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return true;
		}
		ServerLicenseState serverLicenseState = Current;
		if (serverLicenseState == null)
		{
			serverLicenseState = Load();
		}
		ServerLicenseState serverLicenseState2 = serverLicenseState;
		bool flag = PolicyEnforced || (serverLicenseState2?.PolicyEnforced ?? false);
		string p_ = MinClientVersion ?? serverLicenseState2?.MinClientVersion;
		if (flag)
		{
			return !A76y9A9p3WT(currentVersion, p_);
		}
		return true;
	}

	public static ServerLicenseState? Load()
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return null;
		}
		ServerLicenseState result;
		try
		{
			string licenseCachePath = MimiServerConfig.LicenseCachePath;
			if (!File.Exists(licenseCachePath))
			{
				result = null;
			}
			else
			{
				ServerLicenseState serverLicenseState = JsonSerializer.Deserialize<ServerLicenseState>(File.ReadAllText(licenseCachePath), Wdcyk6yCUrd);
				if (serverLicenseState != null && !string.IsNullOrWhiteSpace(serverLicenseState.Token))
				{
					lock (P9AykGv83uW)
					{
						Current = serverLicenseState;
					}
					result = serverLicenseState;
				}
				else
				{
					result = null;
				}
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	public static void Save(ServerLicenseState state)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return;
		}
		lock (P9AykGv83uW)
		{
			Current = state;
			try
			{
				string licenseCachePath = MimiServerConfig.LicenseCachePath;
				Directory.CreateDirectory(Path.GetDirectoryName(licenseCachePath));
				string text = licenseCachePath + ".tmp";
				File.WriteAllText(text, JsonSerializer.Serialize(state, Wdcyk6yCUrd), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				File.Move(text, licenseCachePath, overwrite: true);
			}
			catch
			{
			}
		}
	}

	public static bool TryApplyCached(MimiLicense license, string? currentVersion = null)
	{
		ArgumentNullException.ThrowIfNull(license, "license");
		ServerLicenseState serverLicenseState = Current ?? Load();
		if (serverLicenseState == null)
		{
			return false;
		}
		if (!IsUsableOffline(serverLicenseState, DateTime.Now, out var _, currentVersion))
		{
			return false;
		}
		license.Key = MimiLicense.Format(serverLicenseState.Key);
		license.Expires = serverLicenseState.LicenseExpiresAt.LocalDateTime;
		license.Device = serverLicenseState.Device;
		if (license.Activated == default(DateTime))
		{
			license.Activated = serverLicenseState.LastVerifiedAt.LocalDateTime;
		}
		return true;
	}

	public static bool IsUsableOffline(ServerLicenseState? state, DateTime now, out string reason, string? currentVersion = null)
	{
		reason = "";
		if (state == null)
		{
			reason = "NO_CACHE";
			return false;
		}
		int num = (PolicyEnforced ? 1 : (state.PolicyEnforced ? 1 : 0));
		string text = MinClientVersion ?? state.MinClientVersion;
		if (num != 0 && !string.IsNullOrWhiteSpace(text) && A76y9A9p3WT(currentVersion, text))
		{
			reason = "CLIENT_TOO_OLD";
			return false;
		}
		if (state.Revoked)
		{
			reason = (string.IsNullOrWhiteSpace(state.LastReason) ? "REVOKED" : state.LastReason);
			return false;
		}
		if (TryReadToken(state.Token, out var claims, out var error))
		{
			if (string.Equals(claims.Device, MimiLicense.DeviceId(), StringComparison.Ordinal))
			{
				DateTime dateTime = now.ToUniversalTime();
				if (!(dateTime > state.GraceUntil.UtcDateTime))
				{
					if (!(dateTime > state.LicenseExpiresAt.UtcDateTime))
					{
						return true;
					}
					reason = "KEY_EXPIRED";
					return false;
				}
				reason = "OFFLINE_GRACE_EXPIRED";
				return false;
			}
			reason = "DEVICE_MISMATCH";
			return false;
		}
		reason = "TOKEN_INVALID" + (string.IsNullOrEmpty(error) ? "" : (":" + error));
		return false;
	}

	public static bool TryReadToken(string? token, out MimiTokenClaims claims, out string error)
	{
		bool result = false;
		claims = null;
		error = "";
		if (!string.IsNullOrWhiteSpace(token))
		{
			string[] array = token.Split('.');
			if (array.Length == 3)
			{
				string licensePublicKey = MimiServerConfig.LicensePublicKey;
				if (licensePublicKey == null)
				{
					error = "no-pubkey";
					return false;
				}
				try
				{
					byte[] bytes = Encoding.ASCII.GetBytes(array[0] + "." + array[1]);
					if (!MimiCrypto.Verify(licensePublicKey, bytes, array[2]))
					{
						error = "signature";
						result = false;
					}
					else
					{
						using JsonDocument jsonDocument = JsonDocument.Parse(MimiCrypto.DecodeBase64Url(array[0]));
						if (!jsonDocument.RootElement.TryGetProperty("alg", out var value) || string.Equals(value.GetString(), "ES256", StringComparison.Ordinal))
						{
							using JsonDocument jsonDocument2 = JsonDocument.Parse(MimiCrypto.DecodeBase64Url(array[1]));
							JsonElement rootElement = jsonDocument2.RootElement;
							long @int = rootElement.GetProperty("exp").GetInt64();
							string? keyId = rootElement.GetProperty("sub").GetString() ?? "";
							string? device = rootElement.GetProperty("dev").GetString() ?? "";
							JsonElement value2;
							string plan = (rootElement.TryGetProperty("plan", out value2) ? (value2.GetString() ?? "") : "");
							JsonElement value3;
							long licenseExpiresAt = (rootElement.TryGetProperty("lexp", out value3) ? value3.GetInt64() : @int);
							JsonElement value4;
							int epoch = (rootElement.TryGetProperty("epoch", out value4) ? value4.GetInt32() : 0);
							JsonElement value5;
							int graceSeconds = (rootElement.TryGetProperty("grace", out value5) ? value5.GetInt32() : 0);
							bool expired = @int <= DateTimeOffset.UtcNow.ToUnixTimeSeconds();
							IReadOnlyList<string> features;
							if (!rootElement.TryGetProperty("feat", out var value6) || value6.ValueKind != JsonValueKind.Array)
							{
								IReadOnlyList<string> readOnlyList = Array.Empty<string>();
								features = readOnlyList;
							}
							else
							{
								IReadOnlyList<string> readOnlyList = value6.EnumerateArray().Where(delegate(JsonElement x)
								{
									JsonElement jsonElement = x;
									return jsonElement.ValueKind == JsonValueKind.String;
								}).Select(delegate(JsonElement x)
								{
									JsonElement jsonElement = x;
									return jsonElement.GetString();
								})
									.ToArray();
								features = readOnlyList;
							}
							claims = new MimiTokenClaims(keyId, device, plan, @int, licenseExpiresAt, epoch, graceSeconds, expired, features);
							result = true;
						}
						else
						{
							error = "alg";
							result = false;
						}
					}
				}
				catch (Exception ex)
				{
					error = ex.Message;
					result = false;
				}
				return result;
			}
			error = "segments";
			return false;
		}
		error = "empty";
		return false;
	}

	[AsyncStateMachine(typeof(ActivateAsyncStateMachine))]
	public static Task<ServerLicenseResult> ActivateAsync(string? key, string? clientVersion = null, CancellationToken ct = default(CancellationToken))
	{
		ActivateAsyncStateMachine stateMachine = default(ActivateAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ServerLicenseResult>.Create();
		stateMachine.key = key;
		stateMachine.clientVersion = clientVersion;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(OpenAsyncStateMachine))]
	public static Task<ServerLicenseResult> OpenAsync(string? clientVersion = null, CancellationToken ct = default(CancellationToken))
	{
		OpenAsyncStateMachine stateMachine = default(OpenAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ServerLicenseResult>.Create();
		stateMachine.clientVersion = clientVersion;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(EnsureOpenAsyncStateMachine))]
	public static Task<ServerLicenseResult> EnsureOpenAsync(string? clientVersion = null, CancellationToken ct = default(CancellationToken))
	{
		EnsureOpenAsyncStateMachine stateMachine = default(EnsureOpenAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ServerLicenseResult>.Create();
		stateMachine.clientVersion = clientVersion;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(VerifyAsyncStateMachine))]
	public static Task<ServerLicenseResult> VerifyAsync(string? clientVersion = null, CancellationToken ct = default(CancellationToken))
	{
		VerifyAsyncStateMachine stateMachine = default(VerifyAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ServerLicenseResult>.Create();
		stateMachine.clientVersion = clientVersion;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(HeartbeatAsyncStateMachine))]
	public static Task<ServerLicenseResult> HeartbeatAsync(string? clientVersion = null, CancellationToken ct = default(CancellationToken))
	{
		HeartbeatAsyncStateMachine stateMachine = default(HeartbeatAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ServerLicenseResult>.Create();
		stateMachine.clientVersion = clientVersion;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(PostAsyncStateMachine))]
	private static Task<ServerLicenseResult> zAGy92ZkkyA(string P_0, object P_1, string P_2, CancellationToken P_3)
	{
		PostAsyncStateMachine stateMachine = default(PostAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ServerLicenseResult>.Create();
		stateMachine.path = P_0;
		stateMachine.body = P_1;
		stateMachine.key = P_2;
		stateMachine.ct = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static ServerLicenseResult Adopt(string json)
	{
		ServerLicenseResult serverLicenseResult = k5By99YNDsL(json, 200, "");
		LastError = (serverLicenseResult.Valid ? "" : serverLicenseResult.Reason);
		return serverLicenseResult;
	}

	private static ServerLicenseResult k5By99YNDsL(string P_0, int P_1, string P_2)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(string.IsNullOrWhiteSpace(P_0) ? "{}" : P_0);
			JsonElement rootElement = jsonDocument.RootElement;
			sC9y9plaHYj(rootElement);
			JsonElement value;
			bool flag = rootElement.TryGetProperty("terminate", out value) && value.ValueKind == JsonValueKind.True;
			JsonElement value2;
			int num = ((rootElement.TryGetProperty("kickEpoch", out value2) && value2.ValueKind == JsonValueKind.Number) ? value2.GetInt32() : (Current?.KickEpoch ?? 0));
			ALHy9sktnFJ(num);
			JsonElement value3;
			bool flag2 = rootElement.TryGetProperty("valid", out value3) && value3.ValueKind == JsonValueKind.True;
			string text = Bdiy9zi0XcR(rootElement, "reason") ?? Bdiy9zi0XcR(rootElement, "error") ?? "";
			string text2 = Bdiy9zi0XcR(rootElement, "message") ?? "";
			if (!flag2)
			{
				if (text.Length == 0)
				{
					object obj = ((P_1 >= 400) ? ("HTTP_" + P_1) : "INVALID");
					text = (string)obj;
				}
				JIiy9k3X7cS(text);
				return new ServerLicenseResult(Valid: false, text, (text2.Length == 0) ? text : text2, Current, flag || text == "BLACKLISTED", text == "BLACKLISTED", num);
			}
			JsonElement value4;
			ServerLicenseState serverLicenseState = new ServerLicenseState
			{
				Token = (Bdiy9zi0XcR(rootElement, "token") ?? ""),
				Key = MimiLicense.Format(P_2),
				Device = (Bdiy9zi0XcR(rootElement, "device") ?? MimiLicense.DeviceId()),
				Plan = (Bdiy9zi0XcR(rootElement, "plan") ?? ""),
				LicenseId = (Bdiy9zi0XcR(rootElement, "licenseId") ?? ""),
				KeyHint = (Bdiy9zi0XcR(rootElement, "keyHint") ?? ""),
				LicenseExpiresAt = weBy9f8v2s1(rootElement, "expiresAt"),
				TokenExpiresAt = weBy9f8v2s1(rootElement, "tokenExpiresAt"),
				GraceUntil = weBy9f8v2s1(rootElement, "graceUntil"),
				LastVerifiedAt = DateTimeOffset.UtcNow,
				Epoch = (rootElement.TryGetProperty("epoch", out value4) ? value4.GetInt32() : 0),
				LastReason = "OK",
				MinClientVersion = MinClientVersion,
				DownloadHint = DownloadHint,
				PolicyMessage = PolicyMessage,
				PolicyEnforced = PolicyEnforced,
				KickEpoch = num
			};
			if (!string.IsNullOrWhiteSpace(serverLicenseState.Token))
			{
				if (!TryReadToken(serverLicenseState.Token, out var claims, out var error))
				{
					return new ServerLicenseResult(Valid: false, "TOKEN_INVALID", "返回的 token 验签失败：" + error, Current);
				}
				serverLicenseState.Device = claims.Device;
				serverLicenseState.Features = claims.Features.ToList();
				LastNotices = jYxy9TKM69m(rootElement);
				Save(serverLicenseState);
				return new ServerLicenseResult(Valid: true, "OK", "", serverLicenseState, flag, Blacklisted: false, num);
			}
			return new ServerLicenseResult(Valid: false, "TOKEN_MISSING", "服务端没有返回 token", Current);
		}
		catch (JsonException ex)
		{
			return new ServerLicenseResult(Valid: false, "BAD_RESPONSE", "服务端响应不是 JSON：" + ex.Message, Current);
		}
	}

	private static void JIiy9k3X7cS(string P_0)
	{
		bool flag;
		switch (P_0)
		{
		case "KEY_REVOKED":
		case "KEY_EXPIRED":
		case "KEY_NOT_FOUND":
		case "TOKEN_EPOCH_STALE":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			ServerLicenseState serverLicenseState = Current;
			if (serverLicenseState == null)
			{
				serverLicenseState = Load();
			}
			ServerLicenseState serverLicenseState2 = serverLicenseState;
			if (serverLicenseState2 != null)
			{
				serverLicenseState2.Revoked = true;
				serverLicenseState2.LastReason = P_0;
				serverLicenseState2.GraceUntil = DateTimeOffset.UnixEpoch;
				Save(serverLicenseState2);
			}
		}
	}

	private static void sC9y9plaHYj(JsonElement P_0)
	{
		bool flag = false;
		if (P_0.TryGetProperty("minClient", out var value) && value.ValueKind == JsonValueKind.String)
		{
			MinClientVersion = value.GetString();
			flag = true;
		}
		if (P_0.TryGetProperty("downloadHint", out var value2) && value2.ValueKind == JsonValueKind.String)
		{
			DownloadHint = value2.GetString();
			flag = true;
		}
		if (P_0.TryGetProperty("policyMessage", out var value3) && value3.ValueKind == JsonValueKind.String)
		{
			PolicyMessage = value3.GetString();
			flag = true;
		}
		if (P_0.TryGetProperty("enforceMinClient", out var value4))
		{
			PolicyEnforced = value4.ValueKind == JsonValueKind.True;
			flag = true;
		}
		if (flag)
		{
			ServerLicenseState serverLicenseState = Current ?? Load();
			if (serverLicenseState != null)
			{
				serverLicenseState.MinClientVersion = MinClientVersion;
				serverLicenseState.DownloadHint = DownloadHint;
				serverLicenseState.PolicyMessage = PolicyMessage;
				serverLicenseState.PolicyEnforced = PolicyEnforced;
				Save(serverLicenseState);
			}
		}
	}

	public static IReadOnlyList<ServerNotice> TakeNewNotices()
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Array.Empty<ServerNotice>();
		}
		CallbackScope53_0 CS_0024_003C_003E8__locals6 = new CallbackScope53_0();
		if (LastNotices.Count == 0)
		{
			return Array.Empty<ServerNotice>();
		}
		ServerLicenseState serverLicenseState = Current ?? Load();
		if (serverLicenseState == null)
		{
			return LastNotices;
		}
		ServerLicenseState serverLicenseState2 = serverLicenseState;
		CS_0024_003C_003E8__locals6.ch90jQ1nfaw = serverLicenseState2.SeenNoticeIds ?? (serverLicenseState2.SeenNoticeIds = new List<string>());
		List<ServerNotice> list2 = LastNotices.Where((ServerNotice n) => !string.IsNullOrEmpty(n.Id) && !CS_0024_003C_003E8__locals6.ch90jQ1nfaw.Contains(n.Id)).ToList();
		if (list2.Count == 0)
		{
			return Array.Empty<ServerNotice>();
		}
		foreach (ServerNotice item in list2)
		{
			CS_0024_003C_003E8__locals6.ch90jQ1nfaw.Add(item.Id);
		}
		if (CS_0024_003C_003E8__locals6.ch90jQ1nfaw.Count > 100)
		{
			CS_0024_003C_003E8__locals6.ch90jQ1nfaw.RemoveRange(0, CS_0024_003C_003E8__locals6.ch90jQ1nfaw.Count - 100);
		}
		Save(serverLicenseState);
		return list2;
	}

	private static void ALHy9sktnFJ(int P_0)
	{
		ServerLicenseState serverLicenseState = Current ?? Load();
		if (serverLicenseState != null && serverLicenseState.KickEpoch < P_0)
		{
			serverLicenseState.KickEpoch = P_0;
			Save(serverLicenseState);
		}
	}

	private static IReadOnlyList<ServerNotice> jYxy9TKM69m(JsonElement P_0)
	{
		if (P_0.TryGetProperty("notices", out var value) && value.ValueKind == JsonValueKind.Array)
		{
			List<ServerNotice> list = new List<ServerNotice>();
			foreach (JsonElement item in value.EnumerateArray())
			{
				if (item.ValueKind == JsonValueKind.Object)
				{
					list.Add(new ServerNotice(Bdiy9zi0XcR(item, "id") ?? "", Bdiy9zi0XcR(item, "kind") ?? "notice", Bdiy9zi0XcR(item, "title") ?? "", Bdiy9zi0XcR(item, "body") ?? "", Bdiy9zi0XcR(item, "severity") ?? "info", Bdiy9zi0XcR(item, "version"), item.TryGetProperty("mandatory", out var value2) && value2.ValueKind == JsonValueKind.True, X4iy91hjZmq(item, "createdAt"), X4iy91hjZmq(item, "endsAt")));
				}
			}
			return list;
		}
		return Array.Empty<ServerNotice>();
	}

	private static bool A76y9A9p3WT(string? P_0, string? P_1)
	{
		if (string.IsNullOrWhiteSpace(P_0) || string.IsNullOrWhiteSpace(P_1))
		{
			return false;
		}
		Version version = EIZyky86tSj(P_0);
		Version version2 = EIZyky86tSj(P_1);
		if ((object)version != null && (object)version2 != null)
		{
			return version < version2;
		}
		return false;
	}

	private static DateTimeOffset? X4iy91hjZmq(JsonElement P_0, string P_1)
	{
		if (!DateTimeOffset.TryParse(Bdiy9zi0XcR(P_0, P_1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return null;
		}
		return result.ToUniversalTime();
	}

	private static DateTimeOffset weBy9f8v2s1(JsonElement P_0, string P_1)
	{
		if (!DateTimeOffset.TryParse(Bdiy9zi0XcR(P_0, P_1), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return DateTimeOffset.UtcNow;
		}
		return result.ToUniversalTime();
	}

	private static string? Bdiy9zi0XcR(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static HttpClient GSdykb3vUkT()
	{
		HttpClient frkykoYvsR = FrkykoYvsR5;
		if (frkykoYvsR != null)
		{
			return frkykoYvsR;
		}
		lock (P9AykGv83uW)
		{
			HttpClientHandler httpClientHandler = new HttpClientHandler
			{
				UseProxy = false
			};
			string environmentVariable = Environment.GetEnvironmentVariable("TIANJI_HTTP_PROXY");
			if (!string.IsNullOrWhiteSpace(environmentVariable) && Uri.TryCreate(environmentVariable.Trim(), UriKind.Absolute, out Uri result))
			{
				httpClientHandler.UseProxy = true;
				httpClientHandler.Proxy = new WebProxy(result);
			}
			object obj = FrkykoYvsR5;
			if (obj == null)
			{
				obj = new OperatorServiceHttpClient(httpClientHandler)
				{
					Timeout = MimiServerConfig.HttpTimeout
				};
				FrkykoYvsR5 = (HttpClient)obj;
			}
			return (HttpClient)obj;
		}
	}

	static MimiServerLicense()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		P9AykGv83uW = new object();
		Wdcyk6yCUrd = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = true
		};
		ARZykS4Q8hQ = "";
		Q2gykxAkAes = Array.Empty<ServerNotice>();
	}

	[CompilerGenerated]
	internal static Version? EIZyky86tSj(string P_0)
	{
		string text = P_0.Trim();
		if (text.StartsWith('v') || text.StartsWith('V'))
		{
			string text2 = text;
			text = text2.Substring(1, text2.Length - 1);
		}
		if (!Version.TryParse(text, out Version result))
		{
			return null;
		}
		return result;
	}
}
