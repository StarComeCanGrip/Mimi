using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using Mimi.Huiying;
using MxClient.Core.Privacy;
using MxClient.Core.Replay;

namespace MxClient.Core.Server.Recovered;

internal static class HuiyingApiClient
{
	[CompilerGenerated]
	private sealed class CallbackScope12_0
	{
		public ArchiveSnapshot VRu0Cyjh8sp;

		internal byte[] XyX0Cbrog7J()
		{
			return JsonSerializer.SerializeToUtf8Bytes(VRu0Cyjh8sp, pg1yAwaqxnc);
		}

		static CallbackScope12_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope20_0
	{
		public string byP0CH1K4GT;

		public uint v6B0C063bfp;

		static CallbackScope20_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public string i2H0CuMj98P;

		public HuiyingRestoreProgress C8T0CKxFP1A;

		static CallbackScope21_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope22_0
	{
		public HashSet<string> pBF0CGMyiAe;

		public string BTy0C6mrJdg;

		static CallbackScope22_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConsentStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ArchiveRetentionPolicy> _003C_003Et__builder;

		public uint account;

		public bool enabled;

		public CancellationToken token;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<ArchiveRetentionPolicy?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ArchiveRetentionPolicy result3;
			try
			{
				if ((uint)num > 1u)
				{
					_003Crequest_003E5__2 = Request(HttpMethod.Put, "/consent");
				}
				try
				{
					ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						if (num == 1)
						{
							goto IL_0108;
						}
						_003Crequest_003E5__2.Content = JsonContent.Create(new ArchiveConsentRequest(account, enabled));
						awaiter = dQTyAeiPCN2(_003Crequest_003E5__2, token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					HttpResponseMessage result = awaiter.GetResult();
					_003Cresponse_003E5__3 = result;
					goto IL_0108;
					IL_0108:
					try
					{
						ConfiguredTaskAwaitable<ArchiveRetentionPolicy>.ConfiguredTaskAwaiter awaiter2;
						if (num != 1)
						{
							awaiter2 = _003Cresponse_003E5__3.Content.ReadFromJsonAsync<ArchiveRetentionPolicy>(token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<ArchiveRetentionPolicy>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						ArchiveRetentionPolicy result2 = awaiter2.GetResult();
						object obj;
						if ((object)result2 != null)
						{
							int retentionDays = result2.RetentionDays;
							if (retentionDays >= 1 && retentionDays <= 3650 && result2.SupportsRestore)
							{
								obj = result2;
								goto IL_01ff;
							}
						}
						obj = null;
						goto IL_01ff;
						IL_01ff:
						result3 = (ArchiveRetentionPolicy)obj;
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
					if (num < 0 && _003Crequest_003E5__2 != null)
					{
						((IDisposable)_003Crequest_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003Cresponse_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
			_003Cresponse_003E5__3 = null;
			_003C_003Et__builder.SetResult(result3);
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

		static ConsentStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PairStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ArchivePairing> _003C_003Et__builder;

		public uint account;

		public CancellationToken token;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<ArchivePairing?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ArchivePairing result2;
			try
			{
				if ((uint)num > 1u)
				{
					_003Crequest_003E5__2 = Request(HttpMethod.Post, "/pairings");
				}
				try
				{
					ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_0108;
						}
						_003Crequest_003E5__2.Content = JsonContent.Create(new ArchiveAccountRequest(account));
						awaiter = dQTyAeiPCN2(_003Crequest_003E5__2, token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					HttpResponseMessage result = awaiter.GetResult();
					_003Cresponse_003E5__3 = result;
					goto IL_0108;
					IL_0108:
					try
					{
						ConfiguredTaskAwaitable<ArchivePairing>.ConfiguredTaskAwaiter awaiter2;
						if (num == 1)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<ArchivePairing>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						else
						{
							awaiter2 = _003Cresponse_003E5__3.Content.ReadFromJsonAsync<ArchivePairing>(token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						result2 = awaiter2.GetResult() ?? throw new InvalidOperationException("配对码暂不可用。");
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
					if (num < 0 && _003Crequest_003E5__2 != null)
					{
						((IDisposable)_003Crequest_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003Cresponse_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
			_003Cresponse_003E5__3 = null;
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

		static PairStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RevokeStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public uint account;

		public CancellationToken token;

		private HttpRequestMessage _003Crequest_003E5__2;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					_003Crequest_003E5__2 = Request(HttpMethod.Delete, "/pairings/" + account);
				}
				try
				{
					ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = dQTyAeiPCN2(_003Crequest_003E5__2, token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					HttpResponseMessage result = awaiter.GetResult();
					try
					{
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)result)?.Dispose();
						}
					}
				}
				finally
				{
					if (num < 0 && _003Crequest_003E5__2 != null)
					{
						((IDisposable)_003Crequest_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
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

		static RevokeStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SendStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public HttpRequestMessage request;

		public CancellationToken token;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HttpResponseMessage result2;
			try
			{
				ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = NZ1yAtEMCMC.SendAsync(request, token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
				}
				HttpResponseMessage result = awaiter.GetResult();
				if (!result.IsSuccessStatusCode)
				{
					int statusCode = (int)result.StatusCode;
					result.Dispose();
					string message;
					switch (statusCode)
					{
					case 404:
						message = "服务端尚未启用奶龙回影，请等待服务端更新。";
						break;
					case 429:
						message = "同步请求较多，请稍后再试。";
						break;
					default:
						message = $"同步暂未完成（HTTP {statusCode}）。";
						break;
					case 401:
					case 403:
						message = "奶龙授权或个人档案授权已失效，请重新登录并确认协议。";
						break;
					}
					throw new InvalidOperationException(message);
				}
				result2 = result;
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

		static SendStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct UploadStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ArchiveUploadReceipt> _003C_003Et__builder;

		public ArchiveSnapshot snapshot;

		public bool restore;

		public CancellationToken token;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable<ArchiveUploadReceipt?>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ArchiveUploadReceipt result3;
			try
			{
				CallbackScope12_0 callbackScope12_ = null;
				if ((uint)num > 2u)
				{
					callbackScope12_ = new CallbackScope12_0();
					callbackScope12_.VRu0Cyjh8sp = snapshot;
					_003Crequest_003E5__2 = Request(HttpMethod.Post, "/snapshots");
				}
				try
				{
					ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter2;
					ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
					HttpResponseMessage result;
					byte[] result2;
					switch (num)
					{
					case 0:
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_01cc;
					default:
						if (callbackScope12_.VRu0Cyjh8sp.Kind == "profile")
						{
							_003Crequest_003E5__2.Headers.Add("X-Tianji-Huiying-Profile-Agreement", "1");
						}
						if ((object)callbackScope12_.VRu0Cyjh8sp.Battle?.FlashReplay != null)
						{
							_003Crequest_003E5__2.Headers.Add("X-Tianji-Huiying-Flash-Agreement", "1");
						}
						if (restore)
						{
							_003Crequest_003E5__2.Headers.Add("X-Tianji-Huiying-Restore", "1");
						}
						awaiter2 = Task.Run((Func<byte[]>)callbackScope12_.XyX0Cbrog7J, token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter2.IsCompleted)
						{
							goto IL_01cc;
						}
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					case 1:
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_01b5;
					case 2:
						break;
						IL_01b5:
						result = awaiter.GetResult();
						_003Cresponse_003E5__3 = result;
						break;
						IL_01cc:
						result2 = awaiter2.GetResult();
						token.ThrowIfCancellationRequested();
						if (result2.Length > 16777216)
						{
							throw new InvalidOperationException("这份战绩超过16MB完整档案限制，未开始上传；本机原录制仍保留。");
						}
						_003Crequest_003E5__2.Content = new ByteArrayContent(result2);
						_003Crequest_003E5__2.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
						awaiter = dQTyAeiPCN2(_003Crequest_003E5__2, token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_01b5;
						}
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					try
					{
						ConfiguredTaskAwaitable<ArchiveUploadReceipt>.ConfiguredTaskAwaiter awaiter3;
						if (num == 2)
						{
							awaiter3 = _003C_003Eu__3;
							_003C_003Eu__3 = default(ConfiguredTaskAwaitable<ArchiveUploadReceipt>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						else
						{
							awaiter3 = _003Cresponse_003E5__3.Content.ReadFromJsonAsync<ArchiveUploadReceipt>(token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
						}
						result3 = awaiter3.GetResult() ?? throw new InvalidOperationException("服务端未确认档案处理结果。");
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
					if (num < 0 && _003Crequest_003E5__2 != null)
					{
						((IDisposable)_003Crequest_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003Cresponse_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
			_003Cresponse_003E5__3 = null;
			_003C_003Et__builder.SetResult(result3);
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

		static UploadStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient NZ1yAtEMCMC;

	private static readonly JsonSerializerOptions pg1yAwaqxnc;

	internal static string? qT9yAmTqdih
	{
		get
		{
			string licenseBaseUrl = MimiServerConfig.LicenseBaseUrl;
			if (licenseBaseUrl == null)
			{
				return null;
			}
			return licenseBaseUrl.TrimEnd('/') + "/huiying/";
		}
	}

	internal static string FHtyA4lE7RW(uint P_0)
	{
		ServerLicenseState serverLicenseState = MimiServerLicense.Current ?? MimiServerLicense.Load();
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(MimiServerConfig.LicenseBaseUrl + "|" + serverLicenseState?.LicenseId + "|" + serverLicenseState?.Epoch + "|" + P_0))).Substring(0, 24);
	}

	private static HttpRequestMessage Request(HttpMethod method, string path)
	{
		ServerLicenseState serverLicenseState = MimiServerLicense.Current ?? MimiServerLicense.Load();
		string licenseBaseUrl = MimiServerConfig.LicenseBaseUrl;
		if (licenseBaseUrl == null || string.IsNullOrWhiteSpace(serverLicenseState?.Token))
		{
			throw new InvalidOperationException("请先完成奶龙授权登录。");
		}
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, licenseBaseUrl + "/api/huiying" + path);
		httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", serverLicenseState.Token);
		httpRequestMessage.Headers.Add("X-Query-Device", MimiLicense.DeviceId());
		httpRequestMessage.Headers.Add("X-Tianji-Huiying-Agreement", 1.ToString(CultureInfo.InvariantCulture));
		return httpRequestMessage;
	}

	[AsyncStateMachine(typeof(SendStateMachine))]
	private static Task<HttpResponseMessage> dQTyAeiPCN2(HttpRequestMessage P_0, CancellationToken P_1)
	{
		SendStateMachine stateMachine = default(SendStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<HttpResponseMessage>.Create();
		stateMachine.request = P_0;
		stateMachine.token = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ConsentStateMachine))]
	internal static Task<ArchiveRetentionPolicy?> DNSyAiJ4R9R(uint P_0, bool P_1, CancellationToken P_2)
	{
		ConsentStateMachine stateMachine = default(ConsentStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ArchiveRetentionPolicy>.Create();
		stateMachine.account = P_0;
		stateMachine.enabled = P_1;
		stateMachine.token = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(PairStateMachine))]
	internal static Task<ArchivePairing> nw3yAFPHKQW(uint P_0, CancellationToken P_1)
	{
		PairStateMachine stateMachine = default(PairStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ArchivePairing>.Create();
		stateMachine.account = P_0;
		stateMachine.token = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(RevokeStateMachine))]
	internal static Task QITyA7y4oT8(uint P_0, CancellationToken P_1)
	{
		RevokeStateMachine stateMachine = default(RevokeStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.account = P_0;
		stateMachine.token = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(UploadStateMachine))]
	internal static Task<ArchiveUploadReceipt> tcryAnRC048(ArchiveSnapshot P_0, CancellationToken P_1, bool P_2 = false)
	{
		UploadStateMachine stateMachine = default(UploadStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ArchiveUploadReceipt>.Create();
		stateMachine.snapshot = P_0;
		stateMachine.token = P_1;
		stateMachine.restore = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	internal static string MBZyAaiEDUl(ArchiveSnapshot P_0)
	{
		ArchiveBattle battle = P_0.Battle;
		if ((object)battle == null)
		{
			return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(P_0, pg1yAwaqxnc)));
		}
		return OUTyA3cCNMr(battle.Id, battle.TimelineVersion, battle.FlashReplay?.Version ?? 0);
	}

	internal static string OUTyA3cCNMr(string P_0, int P_1 = 2, int P_2 = 1)
	{
		return "battle-timeline" + P_1 + ((P_2 > 0) ? ("-flash" + P_2) : "") + "-" + P_0;
	}

	internal static string HAtyAVxLIXx(uint P_0)
	{
		ServerLicenseState serverLicenseState = MimiServerLicense.Current;
		if (serverLicenseState == null)
		{
			serverLicenseState = MimiServerLicense.Load();
		}
		string text = serverLicenseState?.LicenseId ?? "";
		string text2 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(MimiServerConfig.LicenseBaseUrl + "|" + text))).Substring(0, 20);
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tianji", "Huiying", P_0.ToString(CultureInfo.InvariantCulture), text2 + ".json");
	}

	internal static HashSet<string> pieyAlw7Lxa(string P_0)
	{
		try
		{
			return JsonSerializer.Deserialize<HashSet<string>>(File.ReadAllText(P_0)) ?? new HashSet<string>();
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex;
			return ((Func<bool>)delegate
			{
				Exception ex2 = obj;
				int value = default(int);
				Unsafe.SkipInit<int>(out value);
				if (ex2 == null)
				{
					value = 0;
				}
				else
				{
					Exception ex3 = ex2;
					value = ((ex3 is IOException || ex3 is UnauthorizedAccessException || ex3 is JsonException) ? 1 : 0);
				}
				return (byte)value != 0;
			})();
		}).Invoke())
		{
			return new HashSet<string>();
		}
	}

	internal static string tpgyAIcXB6j(uint P_0)
	{
		return Path.ChangeExtension(HAtyAVxLIXx(P_0), null) + "-local";
	}

	internal static string NFOyAWlsDkd(uint P_0)
	{
		return Path.ChangeExtension(HAtyAVxLIXx(P_0), ".restore.json");
	}

	internal static HuiyingRestoreProgress? eA2yAqmPL9a(string P_0, uint P_1)
	{
		if (!File.Exists(P_0))
		{
			return null;
		}
		if (new FileInfo(P_0).Length > 16777216)
		{
			throw new IOException("本机重新上传任务过大，请保留文件后检查。");
		}
		HuiyingRestoreProgress huiyingRestoreProgress = JsonSerializer.Deserialize<HuiyingRestoreProgress>(File.ReadAllBytes(P_0), pg1yAwaqxnc);
		if ((object)huiyingRestoreProgress != null && huiyingRestoreProgress.Active && huiyingRestoreProgress.Completed != null && huiyingRestoreProgress.Account == P_1)
		{
			return huiyingRestoreProgress;
		}
		return null;
	}

	internal static void jOFyAvx8TfP(string P_0, uint P_1)
	{
		CallbackScope20_0 CS_0024_003C_003E8__locals7 = new CallbackScope20_0();
		CS_0024_003C_003E8__locals7.byP0CH1K4GT = P_0;
		CS_0024_003C_003E8__locals7.v6B0C063bfp = P_1;
		Eg8yAZL4unk(CS_0024_003C_003E8__locals7.byP0CH1K4GT, delegate
		{
			if ((object)eA2yAqmPL9a(CS_0024_003C_003E8__locals7.byP0CH1K4GT, CS_0024_003C_003E8__locals7.v6B0C063bfp) == null)
			{
				nbQyABuLomk(CS_0024_003C_003E8__locals7.byP0CH1K4GT, new HuiyingRestoreProgress(CS_0024_003C_003E8__locals7.v6B0C063bfp, Active: true, DateTimeOffset.UtcNow, new HashSet<string>()));
			}
		});
	}

	internal static void nbQyABuLomk(string P_0, HuiyingRestoreProgress P_1)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals17 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals17.i2H0CuMj98P = P_0;
		CS_0024_003C_003E8__locals17.C8T0CKxFP1A = P_1;
		Eg8yAZL4unk(CS_0024_003C_003E8__locals17.i2H0CuMj98P, delegate
		{
			if (File.Exists(CS_0024_003C_003E8__locals17.i2H0CuMj98P))
			{
				if (new FileInfo(CS_0024_003C_003E8__locals17.i2H0CuMj98P).Length > 16777216)
				{
					throw new IOException("本机恢复进度过大，未覆盖原文件。");
				}
				HuiyingRestoreProgress huiyingRestoreProgress = JsonSerializer.Deserialize<HuiyingRestoreProgress>(File.ReadAllBytes(CS_0024_003C_003E8__locals17.i2H0CuMj98P), pg1yAwaqxnc);
				if ((object)huiyingRestoreProgress != null && huiyingRestoreProgress.Account == CS_0024_003C_003E8__locals17.C8T0CKxFP1A.Account)
				{
					if (huiyingRestoreProgress.StartedAt > CS_0024_003C_003E8__locals17.C8T0CKxFP1A.StartedAt)
					{
						throw new IOException("恢复任务已由另一个窗口更新，请稍后继续。");
					}
					if (huiyingRestoreProgress.StartedAt == CS_0024_003C_003E8__locals17.C8T0CKxFP1A.StartedAt)
					{
						CS_0024_003C_003E8__locals17.C8T0CKxFP1A.Completed.UnionWith(huiyingRestoreProgress.Completed ?? new HashSet<string>());
						CS_0024_003C_003E8__locals17.C8T0CKxFP1A = CS_0024_003C_003E8__locals17.C8T0CKxFP1A with
						{
							Active = (huiyingRestoreProgress.Active && CS_0024_003C_003E8__locals17.C8T0CKxFP1A.Active)
						};
					}
				}
			}
			Directory.CreateDirectory(Path.GetDirectoryName(CS_0024_003C_003E8__locals17.i2H0CuMj98P));
			string text = CS_0024_003C_003E8__locals17.i2H0CuMj98P + "." + Guid.NewGuid().ToString("N") + ".tmp";
			try
			{
				File.WriteAllBytes(text, JsonSerializer.SerializeToUtf8Bytes(CS_0024_003C_003E8__locals17.C8T0CKxFP1A, pg1yAwaqxnc));
				File.Move(text, CS_0024_003C_003E8__locals17.i2H0CuMj98P, overwrite: true);
			}
			finally
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
		});
	}

	internal static void urNyAjIrkOi(string P_0, HashSet<string> P_1)
	{
		CallbackScope22_0 CS_0024_003C_003E8__locals9 = new CallbackScope22_0();
		CS_0024_003C_003E8__locals9.pBF0CGMyiAe = P_1;
		CS_0024_003C_003E8__locals9.BTy0C6mrJdg = P_0;
		Eg8yAZL4unk(CS_0024_003C_003E8__locals9.BTy0C6mrJdg, delegate
		{
			CS_0024_003C_003E8__locals9.pBF0CGMyiAe.UnionWith(pieyAlw7Lxa(CS_0024_003C_003E8__locals9.BTy0C6mrJdg));
			Directory.CreateDirectory(Path.GetDirectoryName(CS_0024_003C_003E8__locals9.BTy0C6mrJdg));
			string text = CS_0024_003C_003E8__locals9.BTy0C6mrJdg + "." + Guid.NewGuid().ToString("N") + ".tmp";
			try
			{
				File.WriteAllText(text, JsonSerializer.Serialize(CS_0024_003C_003E8__locals9.pBF0CGMyiAe));
				File.Move(text, CS_0024_003C_003E8__locals9.BTy0C6mrJdg, overwrite: true);
			}
			finally
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
		});
	}

	private static void Eg8yAZL4unk(string P_0, Action P_1)
	{
		string name = "TianjiHuiyingFile-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Path.GetFullPath(P_0)))).Substring(0, 24);
		using Mutex mutex = new Mutex(initiallyOwned: false, name);
		bool flag;
		try
		{
			flag = mutex.WaitOne(TimeSpan.FromSeconds(5.0));
		}
		catch (AbandonedMutexException)
		{
			flag = true;
		}
		if (!flag)
		{
			throw new IOException("另一个奶龙窗口正在保存进度，请稍后重试。");
		}
		try
		{
			P_1();
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}

	static HuiyingApiClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		NZ1yAtEMCMC = new OperatorServiceHttpClient(new HttpClientHandler
		{
			UseProxy = false
		})
		{
			Timeout = TimeSpan.FromSeconds(25.0)
		};
		pg1yAwaqxnc = new JsonSerializerOptions(JsonSerializerDefaults.Web);
	}
}
