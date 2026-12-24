using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Diagnostics;
using MxClient.Core.Privacy;

namespace MxClient.Core.Server.Recovered;

internal static class GroupVerificationClient
{
	[CompilerGenerated]
	private sealed class CallbackScope16_0
	{
		public string k8q0jThaZaW;

		public uint OxA0jAOg5Og;

		static CallbackScope16_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope17_0
	{
		public string tMM0jfQN3TN;

		static CallbackScope17_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope3_0
	{
		public string PFx0jzymCG7;

		public string HBn0ZbkRE2Y;

		public Func<HttpContent?> aDW0ZylLqKl;

		public string eR50ZgdseZi;

		static CallbackScope3_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope3_1
	{
		public string eIY0Z0ssd6Y;

		public CallbackScope3_0 RZr0ZEifnkx;

		static CallbackScope3_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CheckAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool?> _003C_003Et__builder;

		public uint qq;

		public CancellationToken ct;

		public AppConfig config;

		private HttpResponseMessage _003Cresponse_003E5__2;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<JsonDocument?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			string text = null;
			int num = _003C_003E1__state;
			bool? result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_003e;
				}
				text = MimiServerConfig.LicenseBaseUrl;
				if (text != null)
				{
					goto IL_003e;
				}
				result = null;
				goto end_IL_000c;
				IL_003e:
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
							goto IL_015e;
						}
						CallbackScope17_0 CS_0024_003C_003E8__locals2 = new CallbackScope17_0();
						CS_0024_003C_003E8__locals2.tMM0jfQN3TN = text.TrimEnd('/') + "/api/verify/status?qq=" + qq + "&device=" + Uri.EscapeDataString(MimiLicense.DeviceId());
						awaiter = Govyp082KNE(() => new HttpRequestMessage(HttpMethod.Get, CS_0024_003C_003E8__locals2.tMM0jfQN3TN), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					HttpResponseMessage result2 = awaiter.GetResult();
					_003Cresponse_003E5__2 = result2;
					goto IL_015e;
					IL_015e:
					try
					{
						ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter2;
						if (num == 1)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0216;
						}
						if (_003Cresponse_003E5__2.IsSuccessStatusCode)
						{
							awaiter2 = _003Cresponse_003E5__2.Content.ReadFromJsonAsync<JsonDocument>(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0216;
						}
						result = null;
						goto end_IL_015e;
						IL_0216:
						JsonDocument result3 = awaiter2.GetResult();
						try
						{
							JsonElement? jsonElement = result3?.RootElement;
							JsonElement? jsonElement2 = jsonElement;
							int num2;
							if (jsonElement2.HasValue)
							{
								JsonElement valueOrDefault = jsonElement2.GetValueOrDefault();
								if (valueOrDefault.ValueKind == JsonValueKind.Object && valueOrDefault.TryGetProperty("verified", out var value))
								{
									num2 = ((value.ValueKind == JsonValueKind.True) ? 1 : 0);
									goto IL_02a0;
								}
							}
							num2 = 0;
							goto IL_02a0;
							IL_02a0:
							bool flag = (byte)num2 != 0;
							if (!flag)
							{
								config.AccessVerifiedUntil = null;
								config.Save();
								w8EypMfp9nQ();
							}
							result = flag;
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)result3)?.Dispose();
							}
						}
						end_IL_015e:;
					}
					finally
					{
						if (num < 0 && _003Cresponse_003E5__2 != null)
						{
							((IDisposable)_003Cresponse_003E5__2).Dispose();
						}
					}
				}
				catch
				{
					result = null;
				}
				end_IL_000c:;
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

		static CheckAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RevalidateOnStartAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public AppConfig config;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<bool?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				ConfiguredTaskAwaitable<bool?>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool?>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_00dd;
				}
				if (saiypSSHVOh(config))
				{
					uint accessVerifiedQq = config.AccessVerifiedQq;
					if (accessVerifiedQq != 0)
					{
						awaiter = LEJyp5cdKjP(config, accessVerifiedQq, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00dd;
					}
					result = true;
				}
				else
				{
					result = false;
				}
				goto end_IL_000a;
				IL_00dd:
				bool? result2 = awaiter.GetResult();
				string p_ = ((!result2.HasValue) ? "unavailable" : ((result2 == true) ? "verified" : "rejected"));
				wLgypK5kv0V("server_check", p_);
				result = !result2 != true;
				end_IL_000a:;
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

		static RevalidateOnStartAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SendWithFallbackAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public string method;

		public string pathAndQuery;

		public Func<HttpContent?> content;

		public string bearer;

		public AppConfig config;

		private CallbackScope3_0 _003C_003E8__1;

		public CancellationToken ct;

		private CallbackScope3_1 _003C_003E8__2;

		private IEnumerator<string> _003C_003E7__wrap1;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HttpResponseMessage result2;
			try
			{
				Exception ex = null;
				if (num != 0)
				{
					_003C_003E8__1 = new CallbackScope3_0();
					_003C_003E8__1.PFx0jzymCG7 = method;
					_003C_003E8__1.HBn0ZbkRE2Y = pathAndQuery;
					_003C_003E8__1.aDW0ZylLqKl = content;
					_003C_003E8__1.eR50ZgdseZi = bearer;
					ex = null;
					_003C_003E7__wrap1 = MimiServerConfig.LicenseBaseUrlCandidates(config).GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0096;
					}
					goto IL_00f4;
					IL_0096:
					if (!_003C_003E7__wrap1.MoveNext())
					{
						goto IL_0223;
					}
					_003C_003E8__2 = new CallbackScope3_1();
					_003C_003E8__2.RZr0ZEifnkx = _003C_003E8__1;
					_003C_003E8__2.eIY0Z0ssd6Y = _003C_003E7__wrap1.Current;
					goto IL_00f4;
					IL_00e9:
					_003C_003E8__2 = null;
					goto IL_0096;
					IL_00f4:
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
							SendWithFallbackAsyncStateMachine callbackState1 = this;
							awaiter = Govyp082KNE(delegate
							{
								HttpRequestMessage httpRequestMessage = new HttpRequestMessage(new HttpMethod(callbackState1._003C_003E8__2.RZr0ZEifnkx.PFx0jzymCG7), callbackState1._003C_003E8__2.eIY0Z0ssd6Y.TrimEnd('/') + callbackState1._003C_003E8__2.RZr0ZEifnkx.HBn0ZbkRE2Y);
								HttpContent httpContent = callbackState1._003C_003E8__2.RZr0ZEifnkx.aDW0ZylLqKl();
								if (httpContent == null)
								{
									if (callbackState1._003C_003E8__2.RZr0ZEifnkx.PFx0jzymCG7 == "POST")
									{
										httpRequestMessage.Content = new StringContent("");
									}
								}
								else
								{
									httpRequestMessage.Content = httpContent;
								}
								if (!string.IsNullOrWhiteSpace(callbackState1._003C_003E8__2.RZr0ZEifnkx.eR50ZgdseZi))
								{
									httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", callbackState1._003C_003E8__2.RZr0ZEifnkx.eR50ZgdseZi);
								}
								return httpRequestMessage;
							}, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						HttpResponseMessage result = awaiter.GetResult();
						F3yypuHfkKS(config, _003C_003E8__2.eIY0Z0ssd6Y);
						result2 = result;
					}
					catch (OperationCanceledException) when (ct.IsCancellationRequested)
					{
						throw;
					}
					catch (Exception ex3)
					{
						ex = ex3;
						goto IL_00e9;
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap1 != null)
					{
						_003C_003E7__wrap1.Dispose();
					}
				}
				goto end_IL_0008;
				IL_0223:
				_003C_003E7__wrap1 = null;
				object obj = ex;
				if (obj == null)
				{
					obj = new HttpRequestException("验证服务器不可达");
				}
				throw (obj as Exception) ?? ((obj == null) ? ((Exception)new NullReferenceException()) : ((Exception)new RuntimeWrappedException(obj)));
				end_IL_0008:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

		static SendWithFallbackAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SendWithRetryAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public CancellationToken ct;

		public Func<HttpRequestMessage> factory;

		private int _003Ci_003E5__2;

		private HttpRequestMessage _003Crequest_003E5__3;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HttpResponseMessage result;
			try
			{
				Exception ex;
				if (num != 0)
				{
					if (num != 1)
					{
						ex = null;
						_003Ci_003E5__2 = 0;
						goto IL_018d;
					}
					goto IL_005c;
				}
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
				num = (_003C_003E1__state = -1);
				goto IL_017f;
				IL_0167:
				_003Crequest_003E5__3 = null;
				_003Ci_003E5__2++;
				goto IL_018d;
				IL_005c:
				try
				{
					ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter2 = Db2ypDcI802.SendAsync(_003Crequest_003E5__3, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					result = awaiter2.GetResult();
				}
				catch (OperationCanceledException) when (!ct.IsCancellationRequested)
				{
					ex = new TaskCanceledException("验证服务器响应超时");
					goto IL_0167;
				}
				catch (HttpRequestException ex3)
				{
					ex = ex3;
					goto IL_0167;
				}
				finally
				{
					if (num < 0 && _003Crequest_003E5__3 != null)
					{
						((IDisposable)_003Crequest_003E5__3).Dispose();
					}
				}
				goto end_IL_0008;
				IL_0221:
				_003Crequest_003E5__3 = factory();
				goto IL_005c;
				IL_018d:
				if (_003Ci_003E5__2 < 2)
				{
					if (_003Ci_003E5__2 > 0)
					{
						awaiter = Task.Delay(800, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_017f;
					}
					goto IL_0221;
				}
				throw ex ?? new HttpRequestException("验证服务器不可达");
				IL_017f:
				awaiter.GetResult();
				goto IL_0221;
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

		static SendWithRetryAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SubmitAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(bool Ok, string Message, bool NetworkError)> _003C_003Et__builder;

		public string code;

		public uint qq;

		public AppConfig config;

		public CancellationToken ct;

		private CallbackScope16_0 _003C_003E8__1;

		private HttpResponseMessage _003Cresponse_003E5__2;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<JsonDocument?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(bool, string, bool) result = default((bool, string, bool));
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0083;
				}
				_003C_003E8__1 = new CallbackScope16_0();
				_003C_003E8__1.k8q0jThaZaW = code;
				_003C_003E8__1.OxA0jAOg5Og = qq;
				if (MimiServerConfig.LicenseBaseUrlCandidates(config).Count != 0)
				{
					goto IL_0083;
				}
				result = (false, "未配置服务器地址。", true);
				goto end_IL_0017;
				IL_0083:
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
							goto IL_0180;
						}
						string bearer = (MimiServerLicense.Current ?? MimiServerLicense.Load())?.Token;
						SubmitAsyncStateMachine callbackState2 = this;
						awaiter = LJ9ypE2gPoI(config, "/api/verify/code", () => JsonContent.Create(new
						{
							code = callbackState2._003C_003E8__1.k8q0jThaZaW.Trim(),
							qq = callbackState2._003C_003E8__1.OxA0jAOg5Og,
							device = MimiLicense.DeviceId()
						}), bearer, "POST", ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					HttpResponseMessage result2 = awaiter.GetResult();
					_003Cresponse_003E5__2 = result2;
					goto IL_0180;
					IL_0180:
					try
					{
						ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter2;
						if (num == 1)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0465;
						}
						if (_003Cresponse_003E5__2.IsSuccessStatusCode)
						{
							awaiter2 = _003Cresponse_003E5__2.Content.ReadFromJsonAsync<JsonDocument>(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0465;
						}
						result = (false, "验证服务器返回 " + (int)_003Cresponse_003E5__2.StatusCode + "，请稍后再试。", true);
						goto end_IL_0180;
						IL_0465:
						JsonDocument result3 = awaiter2.GetResult();
						try
						{
							JsonElement? jsonElement = result3?.RootElement;
							if (!jsonElement.HasValue)
							{
								goto IL_03b6;
							}
							JsonElement valueOrDefault = jsonElement.GetValueOrDefault();
							if (valueOrDefault.ValueKind != JsonValueKind.Object || !valueOrDefault.TryGetProperty("ok", out var value) || value.ValueKind != JsonValueKind.True)
							{
								goto IL_03b6;
							}
							DateTimeOffset value2 = DateTimeOffset.UtcNow.AddDays(7.0);
							if (jsonElement.Value.TryGetProperty("expiresAt", out var value3) && value3.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(value3.GetString(), out var result4))
							{
								value2 = result4;
							}
							config.AccessVerifiedQq = _003C_003E8__1.OxA0jAOg5Og;
							config.AccessVerifiedDevice = MimiLicense.DeviceId();
							config.AccessVerifiedUntil = value2;
							config.Save();
							wpVypoGTP2R(config);
							result = (true, $"验证通过，有效期到 {value2.LocalDateTime:yyyy-MM-dd HH:mm}。", false);
							goto end_IL_024f;
							IL_03b6:
							object obj;
							if (jsonElement.HasValue)
							{
								JsonElement valueOrDefault2 = jsonElement.GetValueOrDefault();
								if (valueOrDefault2.ValueKind == JsonValueKind.Object && valueOrDefault2.TryGetProperty("error", out var value4) && value4.ValueKind == JsonValueKind.String)
								{
									obj = value4.GetString();
									if (obj == null)
									{
										obj = "";
									}
									goto IL_0423;
								}
							}
							obj = "";
							goto IL_0423;
							IL_0423:
							string p_ = (string)obj;
							result = (false, d6gypLPWZ45(p_), false);
							end_IL_024f:;
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)result3)?.Dispose();
							}
						}
						end_IL_0180:;
					}
					finally
					{
						if (num < 0 && _003Cresponse_003E5__2 != null)
						{
							((IDisposable)_003Cresponse_003E5__2).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					result = (false, "连不上验证服务器：" + ex.GetType().Name + "，请稍后重试或加入 QQ 群。", true);
				}
				end_IL_0017:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

		static SubmitAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient Db2ypDcI802;

	[AsyncStateMachine(typeof(SendWithRetryAsyncStateMachine))]
	private static Task<HttpResponseMessage> Govyp082KNE(Func<HttpRequestMessage> P_0, CancellationToken P_1)
	{
		SendWithRetryAsyncStateMachine stateMachine = default(SendWithRetryAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<HttpResponseMessage>.Create();
		stateMachine.factory = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(SendWithFallbackAsyncStateMachine))]
	private static Task<HttpResponseMessage> LJ9ypE2gPoI(AppConfig P_0, string P_1, Func<HttpContent?> content, string? bearer, string P_4, CancellationToken P_5)
	{
		SendWithFallbackAsyncStateMachine stateMachine = default(SendWithFallbackAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<HttpResponseMessage>.Create();
		stateMachine.config = P_0;
		stateMachine.pathAndQuery = P_1;
		stateMachine.content = content;
		stateMachine.bearer = bearer;
		stateMachine.method = P_4;
		stateMachine.ct = P_5;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void F3yypuHfkKS(AppConfig P_0, string P_1)
	{
		if (string.Equals(P_0.PreferredLicenseBaseUrl, P_1, StringComparison.OrdinalIgnoreCase))
		{
			DateTimeOffset? preferredLicenseBaseUrlAt = P_0.PreferredLicenseBaseUrlAt;
			if (preferredLicenseBaseUrlAt.HasValue)
			{
				DateTimeOffset valueOrDefault = preferredLicenseBaseUrlAt.GetValueOrDefault();
				if (valueOrDefault > DateTimeOffset.UtcNow.AddDays(-1.0))
				{
					return;
				}
			}
		}
		P_0.PreferredLicenseBaseUrl = P_1;
		P_0.PreferredLicenseBaseUrlAt = DateTimeOffset.UtcNow;
		MimiServerConfig.RuntimePreferredBaseUrl = P_1;
		try
		{
			P_0.TrySave();
		}
		catch
		{
		}
	}

	[SpecialName]
	private static string sSuyp8c0NaK()
	{
		return Path.Combine(AppConfig.OwnDir, "verify.json");
	}

	private static void wLgypK5kv0V(string P_0, string P_1)
	{
		ExceptionDiagnostics.neggxWHy6IB("group_verify_cache", ExceptionDiagnostics.SFPgxqJyY4E(("action", P_0), ("outcome", P_1)));
	}

	private static SharedVerification? AVqypPxIen1()
	{
		try
		{
			SharedVerification sharedVerification = SharedVerification.UKhyNlAhOwQ(sSuyp8c0NaK());
			if ((object)sharedVerification == null)
			{
				wLgypK5kv0V("read", "invalid_format");
			}
			return sharedVerification;
		}
		catch (FileNotFoundException)
		{
			wLgypK5kv0V("read", "missing");
		}
		catch (DirectoryNotFoundException)
		{
			wLgypK5kv0V("read", "missing");
		}
		catch (JsonException)
		{
			wLgypK5kv0V("read", "invalid_format");
		}
		catch (IOException)
		{
			wLgypK5kv0V("read", "io_error");
		}
		catch (UnauthorizedAccessException)
		{
			wLgypK5kv0V("read", "access_denied");
		}
		return null;
	}

	public static bool uH7ypGk9F1T(AppConfig P_0)
	{
		SharedVerification sharedVerification = AVqypPxIen1();
		if ((object)sharedVerification == null)
		{
			return false;
		}
		string text = sharedVerification.ftPyNV94drV(DateTimeOffset.UtcNow, P_0.AccessVerifiedQq, MimiLicense.DeviceId());
		if (text == null)
		{
			P_0.AccessVerifiedUntil = sharedVerification.Until;
			P_0.AccessVerifiedQq = sharedVerification.Qq;
			P_0.AccessVerifiedDevice = sharedVerification.Device;
			wLgypK5kv0V("adopt", P_0.TrySave() ? "accepted" : "accepted_window_save_failed");
			return true;
		}
		wLgypK5kv0V("adopt", text);
		return false;
	}

	public static void seFyp6LmZOl(AppConfig P_0)
	{
		SharedVerification sharedVerification = AVqypPxIen1();
		if ((object)sharedVerification == null || sharedVerification.ftPyNV94drV(DateTimeOffset.UtcNow, 0u, MimiLicense.DeviceId()) != null)
		{
			wpVypoGTP2R(P_0);
		}
	}

	private static void wpVypoGTP2R(AppConfig P_0)
	{
		try
		{
			if (!saiypSSHVOh(P_0))
			{
				return;
			}
			DateTimeOffset? accessVerifiedUntil = P_0.AccessVerifiedUntil;
			if (!accessVerifiedUntil.HasValue)
			{
				return;
			}
			DateTimeOffset valueOrDefault = accessVerifiedUntil.GetValueOrDefault();
			if (P_0.AccessVerifiedQq != 0)
			{
				string accessVerifiedDevice = P_0.AccessVerifiedDevice;
				if (accessVerifiedDevice != null)
				{
					new SharedVerification(valueOrDefault, P_0.AccessVerifiedQq, accessVerifiedDevice).BqfyNIe7YJO(sSuyp8c0NaK());
					wLgypK5kv0V("write", "saved");
				}
			}
		}
		catch (IOException)
		{
			wLgypK5kv0V("write", "io_error");
		}
		catch (UnauthorizedAccessException)
		{
			wLgypK5kv0V("write", "access_denied");
		}
	}

	private static void w8EypMfp9nQ()
	{
		try
		{
			if (File.Exists(sSuyp8c0NaK()))
			{
				File.Delete(sSuyp8c0NaK());
			}
		}
		catch
		{
		}
	}

	public static bool saiypSSHVOh(AppConfig P_0)
	{
		DateTimeOffset? accessVerifiedUntil = P_0.AccessVerifiedUntil;
		if (accessVerifiedUntil.HasValue)
		{
			DateTimeOffset valueOrDefault = accessVerifiedUntil.GetValueOrDefault();
			if (valueOrDefault > DateTimeOffset.UtcNow && !string.IsNullOrWhiteSpace(P_0.AccessVerifiedDevice))
			{
				return P_0.AccessVerifiedDevice == MimiLicense.DeviceId();
			}
		}
		return false;
	}

	public static DateTimeOffset? yjMypxikKPS(AppConfig P_0)
	{
		return P_0.AccessVerifiedUntil;
	}

	[AsyncStateMachine(typeof(RevalidateOnStartAsyncStateMachine))]
	public static Task<bool> cpyypcHttDL(AppConfig P_0, CancellationToken P_1)
	{
		RevalidateOnStartAsyncStateMachine stateMachine = default(RevalidateOnStartAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.config = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(SubmitAsyncStateMachine))]
	public static Task<(bool, string, bool)> JPTypr4ZhwI(AppConfig P_0, uint P_1, string P_2, CancellationToken P_3)
	{
		SubmitAsyncStateMachine stateMachine = default(SubmitAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(bool, string, bool)>.Create();
		stateMachine.config = P_0;
		stateMachine.qq = P_1;
		stateMachine.code = P_2;
		stateMachine.ct = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CheckAsyncStateMachine))]
	public static Task<bool?> LEJyp5cdKjP(AppConfig P_0, uint P_1, CancellationToken P_2)
	{
		CheckAsyncStateMachine stateMachine = default(CheckAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool?>.Create();
		stateMachine.config = P_0;
		stateMachine.qq = P_1;
		stateMachine.ct = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string d6gypLPWZ45(string P_0)
	{
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 22:
				if (!(P_0 == "QQ_BOUND_OTHER_LICENSE"))
				{
					break;
				}
				return "这个 QQ 已经绑定了另一份奶龙卡密。如果这是你的号，请联系管理员解绑。";
			case 21:
				switch (P_0[0])
				{
				case 'Q':
					if (P_0 == "QQ_BOUND_OTHER_DEVICE")
					{
						return "这个 QQ 绑定的电脑太多了；请联系管理员清理旧设备。";
					}
					break;
				case 'L':
					if (P_0 == "LICENSE_USED_OTHER_QQ")
					{
						return "当前卡密已经绑定了另一个 QQ，不能再用它验证新 QQ。";
					}
					break;
				}
				break;
			case 12:
				switch (P_0[0])
				{
				case 'C':
					if (!(P_0 == "CODE_EXPIRED"))
					{
						break;
					}
					return "口令已过期，请到群里看最新口令。";
				case 'N':
					if (P_0 == "NOT_IN_GROUP")
					{
						return "这个 QQ 不在奶龙微端群里。";
					}
					break;
				}
				break;
			case 20:
				if (P_0 == "DEVICE_USED_OTHER_QQ")
				{
					return "这台电脑 30 天内验证过的 QQ 太多了（网吧/云电脑常见），请换一台或联系管理员。";
				}
				break;
			case 13:
				if (P_0 == "CODE_DISABLED")
				{
					return "口令已被停用。";
				}
				break;
			case 6:
				if (!(P_0 == "BANNED"))
				{
					break;
				}
				return "当前 QQ 或设备已被禁止使用。";
			case 14:
				switch (P_0[5])
				{
				case 'N':
					if (P_0 == "CODE_NOT_FOUND")
					{
						return "口令不存在，请确认群公告里的口令。";
					}
					break;
				case 'E':
					if (P_0 == "CODE_EXHAUSTED")
					{
						return "口令使用次数已用完。";
					}
					break;
				case 'I':
					if (P_0 == "INVALID_DEVICE")
					{
						return "设备标识异常，请重启程序。";
					}
					break;
				}
				break;
			case 10:
				if (P_0 == "INVALID_QQ")
				{
					return "请填写正确的 QQ 号。";
				}
				break;
			case 8:
				if (P_0 == "TOO_MANY")
				{
					return "尝试次数太多，请 10 分钟后再试。";
				}
				break;
			}
		}
		return "验证未通过，请到群里确认口令。";
	}

	static GroupVerificationClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Db2ypDcI802 = new OperatorServiceHttpClient(new HttpClientHandler
		{
			UseProxy = false
		})
		{
			Timeout = TimeSpan.FromSeconds(30.0)
		};
	}
}
