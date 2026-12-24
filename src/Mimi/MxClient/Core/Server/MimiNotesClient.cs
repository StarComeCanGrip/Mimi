using System;
using System.Diagnostics;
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

public static class MimiNotesClient
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GetAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<JsonElement> _003C_003Et__builder;

		public string url;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			JsonElement result;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter = COOy2r8PZ7u.GetStringAsync(url, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					JsonDocument jsonDocument = JsonDocument.Parse(awaiter.GetResult());
					try
					{
						result = jsonDocument.RootElement.Clone();
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)jsonDocument)?.Dispose();
						}
					}
				}
				catch
				{
					result = default(JsonElement);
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

		static GetAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LoadAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public string channel;

		public string clientVersion;

		public CancellationToken ct;

		private string _003CbaseUrl_003E5__2;

		private StringBuilder _003Csb_003E5__3;

		private ConfiguredTaskAwaitable<JsonElement>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			string result;
			try
			{
				ConfiguredTaskAwaitable<JsonElement>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonElement>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_0168;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonElement>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_0254;
				}
				_003CbaseUrl_003E5__2 = MimiServerConfig.UpdateBaseUrl ?? MimiServerConfig.LicenseBaseUrl;
				if (_003CbaseUrl_003E5__2 != null)
				{
					_003Csb_003E5__3 = new StringBuilder();
					_003Csb_003E5__3.AppendLine("【更新公告】");
					awaiter = H0Jy2xM4up9(_003CbaseUrl_003E5__2 + "/api/update/announcement?channel=" + Uri.EscapeDataString(channel) + "&clientVersion=" + Uri.EscapeDataString(clientVersion ?? ""), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0168;
				}
				result = "没有配置服务端地址，暂时看不到更新说明。";
				goto end_IL_0018;
				IL_0168:
				if (!awaiter.GetResult().TryGetProperty("body", out var value) || value.ValueKind != JsonValueKind.String)
				{
					_003Csb_003E5__3.AppendLine("服务端还没有发布过版本。");
				}
				else
				{
					_003Csb_003E5__3.AppendLine(value.GetString());
				}
				_003Csb_003E5__3.AppendLine();
				_003Csb_003E5__3.AppendLine("【历史版本】");
				awaiter = H0Jy2xM4up9(_003CbaseUrl_003E5__2 + "/api/update/history?channel=" + Uri.EscapeDataString(channel) + "&limit=20", ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_0254;
				IL_0254:
				if (awaiter.GetResult().TryGetProperty("items", out var value2) && value2.ValueKind == JsonValueKind.Array && value2.GetArrayLength() > 0)
				{
					JsonElement.ArrayEnumerator enumerator = value2.EnumerateArray().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							JsonElement current = enumerator.Current;
							JsonElement value4;
							string value3 = ((current.TryGetProperty("version", out value4) && value4.ValueKind == JsonValueKind.String) ? value4.GetString() : "?");
							JsonElement value5;
							string text = ((current.TryGetProperty("publishedAt", out value5) && value5.ValueKind == JsonValueKind.String) ? value5.GetString() : "");
							JsonElement value6;
							string text2 = ((current.TryGetProperty("notes", out value6) && value6.ValueKind == JsonValueKind.String) ? value6.GetString() : "");
							_003Csb_003E5__3.Append("· ").Append(value3);
							if (!string.IsNullOrWhiteSpace(text))
							{
								_003Csb_003E5__3.Append("    ").Append(rMPy2cs6a1r(text));
							}
							_003Csb_003E5__3.AppendLine();
							if (!string.IsNullOrWhiteSpace(text2))
							{
								_003Csb_003E5__3.AppendLine("    " + text2.Replace("\r\n", "\n").Replace("\n", "\n    "));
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
				else
				{
					_003Csb_003E5__3.AppendLine("（还没有发布记录）");
				}
				_003Csb_003E5__3.AppendLine();
				_003Csb_003E5__3.AppendLine("提示：数据/客户端更新都由服务端下发，重启启动器即可检查。");
				result = _003Csb_003E5__3.ToString();
				end_IL_0018:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CbaseUrl_003E5__2 = null;
				_003Csb_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CbaseUrl_003E5__2 = null;
			_003Csb_003E5__3 = null;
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

		static LoadAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient COOy2r8PZ7u;

	[AsyncStateMachine(typeof(LoadAsyncStateMachine))]
	public static Task<string> LoadAsync(string? clientVersion, string channel = "stable", CancellationToken ct = default(CancellationToken))
	{
		LoadAsyncStateMachine stateMachine = default(LoadAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine.clientVersion = clientVersion;
		stateMachine.channel = channel;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(GetAsyncStateMachine))]
	private static Task<JsonElement> H0Jy2xM4up9(string P_0, CancellationToken P_1)
	{
		GetAsyncStateMachine stateMachine = default(GetAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<JsonElement>.Create();
		stateMachine.url = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string rMPy2cs6a1r(string P_0)
	{
		if (!DateTimeOffset.TryParse(P_0, out var result))
		{
			return P_0;
		}
		return result.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
	}

	static MimiNotesClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		COOy2r8PZ7u = new OperatorServiceHttpClient(new HttpClientHandler
		{
			UseProxy = false
		})
		{
			Timeout = TimeSpan.FromSeconds(8.0)
		};
	}
}
