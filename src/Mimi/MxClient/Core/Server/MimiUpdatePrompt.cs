using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Privacy;

namespace MxClient.Core.Server;

public static class MimiUpdatePrompt
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GetAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<JsonElement?> _003C_003Et__builder;

		public string url;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			JsonElement? result;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = ScSypyhVacy.GetStringAsync(url, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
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
					result = null;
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
	private struct TryBuildAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(string Title, string Text)?> _003C_003Et__builder;

		public string channel;

		public CancellationToken ct;

		public string localVersion;

		private string _003CbaseUrl_003E5__2;

		private IEnumerator<string> _003C_003E7__wrap2;

		private string _003Ccandidate_003E5__4;

		private ConfiguredTaskAwaitable<JsonElement?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(string, string)? result;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<JsonElement?>.ConfiguredTaskAwaiter awaiter;
					JsonElement? result2;
					JsonElement? result3;
					switch (num)
					{
					case 2:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonElement?>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0327;
					default:
					{
						IReadOnlyList<string> readOnlyList = MimiServerConfig.UpdateBaseUrls();
						if (readOnlyList.Count == 0)
						{
							result = null;
							break;
						}
						_003CbaseUrl_003E5__2 = null;
						_003C_003E7__wrap2 = readOnlyList.GetEnumerator();
						goto case 0;
					}
					case 0:
						try
						{
							if (num != 0)
							{
								goto IL_0217;
							}
							goto IL_009e;
							IL_0217:
							if (_003C_003E7__wrap2.MoveNext())
							{
								_003Ccandidate_003E5__4 = _003C_003E7__wrap2.Current;
								goto IL_009e;
							}
							goto end_IL_0086;
							IL_009e:
							;
							bool flag = false;
							TryBuildAsyncStateMachine callbackState1 = this;
							try
							{
								if (num == 0)
								{
									awaiter = _003C_003Eu__1;
									_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonElement?>.ConfiguredTaskAwaiter);
									num = (_003C_003E1__state = -1);
								}
								else
								{
									awaiter = w6eykAOpxVv(_003Ccandidate_003E5__4 + "/api/update/latest?channel=" + Uri.EscapeDataString(channel), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = awaiter;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
								}
								if (!awaiter.GetResult().HasValue)
								{
									goto end_IL_00e8;
								}
								_003CbaseUrl_003E5__2 = _003Ccandidate_003E5__4;
								goto end_IL_0086;
								end_IL_00e8:;
							}
							catch (Exception ex) when (((Func<bool>)delegate
							{
								// Could not convert BlockContainer to single expression
								Exception ex2 = ex;
								return ((Func<bool>)delegate
								{
									if (!(ex2 is HttpRequestException))
									{
										if (!(ex2 is TaskCanceledException))
										{
											flag = false;
											goto IL_0066;
										}
									}
									flag = true;
									goto IL_0066;
									IL_0066:
									return flag && !callbackState1.ct.IsCancellationRequested;
								})();
							}).Invoke())
							{
							}
							_003Ccandidate_003E5__4 = null;
							goto IL_0217;
							end_IL_0086:;
						}
						finally
						{
							if (num < 0 && _003C_003E7__wrap2 != null)
							{
								_003C_003E7__wrap2.Dispose();
							}
						}
						_003C_003E7__wrap2 = null;
						if (_003CbaseUrl_003E5__2 == null)
						{
							result = null;
							break;
						}
						MimiServerConfig.RuntimePreferredUpdateBaseUrl = _003CbaseUrl_003E5__2;
						awaiter = w6eykAOpxVv(_003CbaseUrl_003E5__2 + "/api/update/latest?channel=" + Uri.EscapeDataString(channel), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_055d;
					case 1:
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<JsonElement?>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_055d;
						}
						IL_055d:
						result2 = awaiter.GetResult();
						if (result2.HasValue)
						{
							JsonElement valueOrDefault = result2.GetValueOrDefault();
							if (valueOrDefault.ValueKind == JsonValueKind.Object)
							{
								string text = qvGyksDuOdy(valueOrDefault, "version");
								string notes = qvGyksDuOdy(valueOrDefault, "notes");
								if (!string.IsNullOrWhiteSpace(text) && bVGykk3FoWE(text, localVersion))
								{
									string p_ = "v:" + text;
									if (CjUyk1irY7V(p_))
									{
										result = null;
										break;
									}
									UvLykfE9odS(p_);
									result = ("奶龙微端 · 更新内容", y2Kyk950Xwc(text, notes));
									break;
								}
							}
						}
						awaiter = w6eykAOpxVv(_003CbaseUrl_003E5__2 + "/api/notices?channel=" + Uri.EscapeDataString(channel) + "&clientVersion=" + Uri.EscapeDataString(localVersion ?? ""), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_0327;
						}
						_003C_003E1__state = 2;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
						IL_0327:
						result3 = awaiter.GetResult();
						if (result3.HasValue)
						{
							JsonElement valueOrDefault2 = result3.GetValueOrDefault();
							if (valueOrDefault2.ValueKind == JsonValueKind.Object)
							{
								if (valueOrDefault2.TryGetProperty("items", out var value) && value.ValueKind == JsonValueKind.Array && value.GetArrayLength() != 0)
								{
									StringBuilder stringBuilder = new StringBuilder();
									StringBuilder stringBuilder2 = new StringBuilder();
									JsonElement.ArrayEnumerator enumerator = value.EnumerateArray().GetEnumerator();
									try
									{
										while (enumerator.MoveNext())
										{
											JsonElement current = enumerator.Current;
											string text2 = qvGyksDuOdy(current, "title");
											string text3 = qvGyksDuOdy(current, "body");
											stringBuilder2.Append(qvGyksDuOdy(current, "id")).Append('|').Append(qvGyksDuOdy(current, "createdAt"))
												.Append('|')
												.Append(text2)
												.Append('|')
												.Append(text3)
												.Append(';');
											if (stringBuilder.Length > 0)
											{
												stringBuilder.AppendLine();
											}
											if (!string.IsNullOrWhiteSpace(text2))
											{
												stringBuilder.AppendLine("【" + text2 + "】");
											}
											if (!string.IsNullOrWhiteSpace(text3))
											{
												stringBuilder.AppendLine(text3.Trim());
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
									if (stringBuilder.Length == 0)
									{
										result = null;
										break;
									}
									string p_2 = "n:" + odKykTKYVRP(stringBuilder2.ToString());
									if (CjUyk1irY7V(p_2))
									{
										result = null;
										break;
									}
									UvLykfE9odS(p_2);
									result = ("奶龙微端 · 公告", stringBuilder.ToString().TrimEnd());
								}
								else
								{
									result = null;
								}
								break;
							}
						}
						result = null;
						break;
					}
				}
				catch
				{
					result = null;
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

		static TryBuildAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}


	private static readonly HttpClient ScSypyhVacy;

	[SpecialName]
	private static string HYEykzerQJf()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji", "update-prompt.txt");
	}

	[AsyncStateMachine(typeof(TryBuildAsyncStateMachine))]
	public static Task<(string Title, string Text)?> TryBuildAsync(string localVersion, string channel = "stable", CancellationToken ct = default(CancellationToken))
	{
		TryBuildAsyncStateMachine stateMachine = default(TryBuildAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(string, string)?>.Create();
		stateMachine.localVersion = localVersion;
		stateMachine.channel = channel;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	internal static string y2Kyk950Xwc(string P_0, string? notes)
	{
		string text = (notes ?? string.Empty).Replace("\r\n", "\n").Trim();
		if (text.Length == 0)
		{
			text = "本次更新没有单独写说明。";
		}
		return "版本 " + P_0 + "\n\n" + text;
	}

	internal static bool bVGykk3FoWE(string P_0, string P_1)
	{
		if (!Version.TryParse(ODeykp5jRTj(P_0), out Version result))
		{
			return false;
		}
		if (!Version.TryParse(ODeykp5jRTj(P_1), out Version result2))
		{
			return false;
		}
		return result > result2;
	}

	private static string ODeykp5jRTj(string P_0)
	{
		string text = P_0.Trim();
		if (text.StartsWith("v", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text;
			text = text2.Substring(1, text2.Length - 1);
		}
		int num = text.IndexOfAny(new char[2] { '-', '+' });
		if (num > 0)
		{
			text = text.Substring(0, num);
		}
		return text;
	}

	private static string? qvGyksDuOdy(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static string odKykTKYVRP(string P_0)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(P_0))).Substring(0, 16);
	}

	[AsyncStateMachine(typeof(GetAsyncStateMachine))]
	private static Task<JsonElement?> w6eykAOpxVv(string P_0, CancellationToken P_1)
	{
		GetAsyncStateMachine stateMachine = default(GetAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<JsonElement?>.Create();
		stateMachine.url = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool CjUyk1irY7V(string P_0)
	{
		try
		{
			if (!File.Exists(HYEykzerQJf()))
			{
				return false;
			}
			return File.ReadAllText(HYEykzerQJf()).Trim() == P_0;
		}
		catch
		{
			return false;
		}
	}

	private static void UvLykfE9odS(string P_0)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(HYEykzerQJf());
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(HYEykzerQJf(), P_0);
		}
		catch
		{
		}
	}

	static MimiUpdatePrompt()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		ScSypyhVacy = new OperatorServiceHttpClient(new HttpClientHandler
		{
			UseProxy = false
		})
		{
			Timeout = TimeSpan.FromSeconds(8.0)
		};
	}
}
