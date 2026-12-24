using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Chat;
using MxClient.Core.Privacy;

namespace MxClient.Core.Server.Recovered;

internal static class ChatApiClient
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct JoinAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ChatJoinReply> _003C_003Et__builder;

		public uint me;

		public uint peer;

		public long battleAt;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ChatJoinReply result2;
			try
			{
				ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				else
				{
					awaiter = K9Uy2bvqSsX("/join", new { me, peer, battleAt }, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				JsonDocument result = awaiter.GetResult();
				try
				{
					JsonElement rootElement = result.RootElement;
					long num2 = iYWy2EWT9q5(rootElement, "roomId");
					if (num2 <= 0)
					{
						throw new ChatApiException("INVALID_ROOM", "服务端没有返回房间号");
					}
					result2 = new ChatJoinReply(num2, o0wy20V6pYZ(rootElement, "peerNickname"), Vdsy2ukY1CP(rootElement, "peerOnline"), iYWy2EWT9q5(rootElement, "expiresAt"), (int)iYWy2EWT9q5(rootElement, "maxChars"), (int)iYWy2EWT9q5(rootElement, "perMinute"), o0wy20V6pYZ(rootElement, "maskedQq") ?? Xvby2Hi7t1F(peer));
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)result)?.Dispose();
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

		static JoinAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LeaveAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public long roomId;

		public uint me;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = K9Uy2bvqSsX("/leave", new { roomId, me }, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					JsonDocument result = awaiter.GetResult();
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
				catch (ChatApiException)
				{
				}
				catch (OperationCanceledException)
				{
				}
				catch (HttpRequestException)
				{
				}
				catch (IOException)
				{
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

		static LeaveAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PeerAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ChatPeerReply> _003C_003Et__builder;

		public uint me;

		public uint peer;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ChatPeerReply result2;
			try
			{
				ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = K9Uy2bvqSsX("/peer", new { me, peer }, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				JsonDocument result = awaiter.GetResult();
				try
				{
					JsonElement rootElement = result.RootElement;
					result2 = new ChatPeerReply(Vdsy2ukY1CP(rootElement, "found"), Vdsy2ukY1CP(rootElement, "online"), o0wy20V6pYZ(rootElement, "nickname"), o0wy20V6pYZ(rootElement, "maskedQq") ?? Xvby2Hi7t1F(peer));
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)result)?.Dispose();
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

		static PeerAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PollAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ChatPollReply> _003C_003Et__builder;

		public long roomId;

		public uint me;

		public long after;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ChatPollReply result2;
			try
			{
				ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = K9Uy2bvqSsX("/poll", new { roomId, me, after }, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				JsonDocument result = awaiter.GetResult();
				try
				{
					JsonElement rootElement = result.RootElement;
					List<ChatWireLine> list = new List<ChatWireLine>();
					if (rootElement.TryGetProperty("messages", out var value) && value.ValueKind == JsonValueKind.Array)
					{
						JsonElement.ArrayEnumerator enumerator = value.EnumerateArray().GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								JsonElement current = enumerator.Current;
								if (current.ValueKind == JsonValueKind.Object)
								{
									list.Add(new ChatWireLine(iYWy2EWT9q5(current, "id"), Vdsy2ukY1CP(current, "mine"), o0wy20V6pYZ(current, "body") ?? "", iYWy2EWT9q5(current, "at")));
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator).Dispose();
							}
						}
					}
					result2 = new ChatPollReply(list.ToArray(), Vdsy2ukY1CP(rootElement, "closed"));
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)result)?.Dispose();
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

		static PollAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PostAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<JsonDocument> _003C_003Et__builder;

		public CancellationToken ct;

		public string path;

		public object body;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			JsonDocument result3;
			try
			{
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					if ((uint)(num - 1) <= 1u)
					{
						goto IL_00c8;
					}
					if (SynchronizationContext.Current == null)
					{
						goto IL_0381;
					}
					awaiter = Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding).GetAwaiter();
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
				goto IL_0381;
				IL_00c8:
				string parameter = null;
				try
				{
					ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter2;
					if (num != 1)
					{
						if (num == 2)
						{
							goto IL_01f5;
						}
						_003Crequest_003E5__2.Headers.Authorization = new AuthenticationHeaderValue("Bearer", parameter);
						_003Crequest_003E5__2.Headers.Add("X-Query-Device", MimiLicense.DeviceId());
						_003Crequest_003E5__2.Content = new StringContent(JsonSerializer.Serialize(body, GOWy2PI5GMW), Encoding.UTF8, "application/json");
						awaiter2 = wZUy2KOjYUf.SendAsync(_003Crequest_003E5__2, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					HttpResponseMessage result = awaiter2.GetResult();
					_003Cresponse_003E5__3 = result;
					goto IL_01f5;
					IL_01f5:
					try
					{
						ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter3;
						if (num == 2)
						{
							awaiter3 = _003C_003Eu__3;
							_003C_003Eu__3 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						else
						{
							awaiter3 = _003Cresponse_003E5__3.Content.ReadAsStringAsync(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
						}
						string result2 = awaiter3.GetResult();
						if (_003Cresponse_003E5__3.StatusCode == HttpStatusCode.TooManyRequests)
						{
							throw new ChatApiException("RATE_LIMITED", "发送太频繁");
						}
						if (!_003Cresponse_003E5__3.IsSuccessStatusCode)
						{
							string text = vaiy2gcOpwA(result2, _003Cresponse_003E5__3);
							throw new ChatApiException(text, text);
						}
						try
						{
							result3 = JsonDocument.Parse(string.IsNullOrWhiteSpace(result2) ? "{}" : result2);
						}
						catch (JsonException ex)
						{
							throw new ChatApiException("BAD_RESPONSE", ex.Message);
						}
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
				goto end_IL_0008;
				IL_0381:
				ct.ThrowIfCancellationRequested();
				Uri requestUri = h9Fy2y7nyeO(path);
				parameter = (MimiServerLicense.Current ?? MimiServerLicense.Load())?.Token;
				if (string.IsNullOrWhiteSpace(parameter))
				{
					throw new ChatApiException("NO_LICENSE", "请先登录奶龙");
				}
				_003Crequest_003E5__2 = new HttpRequestMessage(HttpMethod.Post, requestUri);
				goto IL_00c8;
				end_IL_0008:;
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

		static PostAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SendAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<long> _003C_003Et__builder;

		public long roomId;

		public uint me;

		public string text;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			long result2;
			try
			{
				ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = K9Uy2bvqSsX("/send", new { roomId, me, text }, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				JsonDocument result = awaiter.GetResult();
				try
				{
					result2 = iYWy2EWT9q5(result.RootElement, "id");
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)result)?.Dispose();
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

		static SendAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient wZUy2KOjYUf;

	private static readonly JsonSerializerOptions GOWy2PI5GMW;

	[AsyncStateMachine(typeof(PeerAsyncStateMachine))]
	public static Task<ChatPeerReply> rB4yNTIjjhn(uint P_0, uint P_1, CancellationToken P_2)
	{
		PeerAsyncStateMachine stateMachine = default(PeerAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ChatPeerReply>.Create();
		stateMachine.me = P_0;
		stateMachine.peer = P_1;
		stateMachine.ct = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(JoinAsyncStateMachine))]
	public static Task<ChatJoinReply> N5DyNAe6goK(uint P_0, uint P_1, long P_2, CancellationToken P_3)
	{
		JoinAsyncStateMachine stateMachine = default(JoinAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ChatJoinReply>.Create();
		stateMachine.me = P_0;
		stateMachine.peer = P_1;
		stateMachine.battleAt = P_2;
		stateMachine.ct = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(SendAsyncStateMachine))]
	public static Task<long> MRyyN1QJSBv(long P_0, uint P_1, string P_2, CancellationToken P_3)
	{
		SendAsyncStateMachine stateMachine = default(SendAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<long>.Create();
		stateMachine.roomId = P_0;
		stateMachine.me = P_1;
		stateMachine.text = P_2;
		stateMachine.ct = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(PollAsyncStateMachine))]
	public static Task<ChatPollReply> lSEyNfoqdWw(long P_0, uint P_1, long P_2, CancellationToken P_3)
	{
		PollAsyncStateMachine stateMachine = default(PollAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ChatPollReply>.Create();
		stateMachine.roomId = P_0;
		stateMachine.me = P_1;
		stateMachine.after = P_2;
		stateMachine.ct = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(LeaveAsyncStateMachine))]
	public static Task TWdyNzVsiBa(long P_0, uint P_1, CancellationToken P_2)
	{
		LeaveAsyncStateMachine stateMachine = default(LeaveAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.roomId = P_0;
		stateMachine.me = P_1;
		stateMachine.ct = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(PostAsyncStateMachine))]
	private static Task<JsonDocument> K9Uy2bvqSsX(string P_0, object P_1, CancellationToken P_2)
	{
		PostAsyncStateMachine stateMachine = default(PostAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<JsonDocument>.Create();
		stateMachine.path = P_0;
		stateMachine.body = P_1;
		stateMachine.ct = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static Uri h9Fy2y7nyeO(string P_0)
	{
		string licenseBaseUrl = MimiServerConfig.LicenseBaseUrl;
		if (licenseBaseUrl != null)
		{
			Uri uri = new Uri(licenseBaseUrl.TrimEnd('/') + "/api/chat" + P_0, UriKind.Absolute);
			if (uri.Scheme != Uri.UriSchemeHttps && !uri.IsLoopback)
			{
				throw new ChatApiException("HTTPS_REQUIRED", "聊天只走 HTTPS");
			}
			return uri;
		}
		throw new ChatApiException("NO_SERVER", "尚未接入奶龙线上服务");
	}

	private static string vaiy2gcOpwA(string P_0, HttpResponseMessage P_1)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			string text = o0wy20V6pYZ(jsonDocument.RootElement, "error");
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		catch (JsonException)
		{
		}
		return "HTTP " + (int)P_1.StatusCode;
	}

	private static string Xvby2Hi7t1F(uint P_0)
	{
		string text = P_0.ToString(CultureInfo.InvariantCulture);
		if (text.Length <= 4)
		{
			return "***";
		}
		int num;
		int length;
		if (text.Length > 6)
		{
			string text2 = text.Substring(0, 3);
			length = text.Length;
			num = length - 3;
			return text2 + "****" + text.Substring(num, length - num);
		}
		string text3 = text.Substring(0, 1);
		num = text.Length;
		length = num - 1;
		return text3 + "***" + text.Substring(length, num - length);
	}

	private static string? o0wy20V6pYZ(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static long iYWy2EWT9q5(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var value2))
		{
			return value2;
		}
		return 0L;
	}

	private static bool Vdsy2ukY1CP(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind == JsonValueKind.Object && P_0.TryGetProperty(P_1, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}

	static ChatApiClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		wZUy2KOjYUf = new OperatorServiceHttpClient(new HttpClientHandler
		{
			UseProxy = false
		})
		{
			Timeout = TimeSpan.FromSeconds(8.0)
		};
		GOWy2PI5GMW = new JsonSerializerOptions(JsonSerializerDefaults.Web);
	}
}
