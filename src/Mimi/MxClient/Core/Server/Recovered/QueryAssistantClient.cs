using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Privacy;

namespace MxClient.Core.Server.Recovered;

internal static class QueryAssistantClient
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CollectAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public SharedDataPermit permit;

		public CancellationToken ct;

		public QueryCollection batch;

		public Action<string> observe;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private string _003Cstatus_003E5__4;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<RankWriteReceipt?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			bool result = false;
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_00c4;
				}
				if (permit.xgmyAy1AuXt() == SharedDataAccess.QueryUpload && !permit.GVvyA0fYq1G().IsCancellationRequested)
				{
					ct.ThrowIfCancellationRequested();
					_003Crequest_003E5__2 = Request(HttpMethod.Post, "/collect");
					goto IL_00c4;
				}
				result = false;
				goto end_IL_0039;
				IL_00c4:
				try
				{
					ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_03c0;
						}
						_003Crequest_003E5__2.Content = JsonContent.Create(batch);
						awaiter = wPry2NTMZ7w.SendAsync(_003Crequest_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					HttpResponseMessage result2 = awaiter.GetResult();
					_003Cresponse_003E5__3 = result2;
					goto IL_03c0;
					IL_03c0:
					try
					{
						if (num != 1)
						{
							_003Cstatus_003E5__4 = $"HTTP {(int)_003Cresponse_003E5__3.StatusCode}";
							if (observe == null || !_003Cresponse_003E5__3.IsSuccessStatusCode || (batch.Ranks.Length == 0 && batch.Ladder.Length == 0))
							{
								goto IL_033f;
							}
						}
						try
						{
							ConfiguredTaskAwaitable<RankWriteReceipt>.ConfiguredTaskAwaiter awaiter2;
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredTaskAwaitable<RankWriteReceipt>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								awaiter2 = _003Cresponse_003E5__3.Content.ReadFromJsonAsync<RankWriteReceipt>(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
							}
							RankWriteReceipt result3 = awaiter2.GetResult();
							if ((object)result3 != null)
							{
								int? ladderWritten = result3.LadderWritten;
								if (ladderWritten.HasValue)
								{
									int valueOrDefault = ladderWritten.GetValueOrDefault();
									int? elementWritten = result3.ElementWritten;
									if (elementWritten.HasValue)
									{
										int valueOrDefault2 = elementWritten.GetValueOrDefault();
										_003Cstatus_003E5__4 += $"，天梯写入 {valueOrDefault} 条，系别写入 {valueOrDefault2} 条";
									}
								}
							}
						}
						catch (JsonException)
						{
						}
						goto IL_033f;
						IL_033f:
						observe?.Invoke(_003Cstatus_003E5__4);
						result = _003Cresponse_003E5__3.IsSuccessStatusCode || _003Cresponse_003E5__3.StatusCode == HttpStatusCode.BadRequest;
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
				end_IL_0039:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequest_003E5__2 = null;
				_003Cresponse_003E5__3 = null;
				_003Cstatus_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequest_003E5__2 = null;
			_003Cresponse_003E5__3 = null;
			_003Cstatus_003E5__4 = null;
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

		static CollectAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FreshAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HashSet<uint>> _003C_003Et__builder;

		public IReadOnlyList<uint> uins;

		public CancellationToken ct;

		private HashSet<uint> _003Cresult_003E5__2;

		private HttpRequestMessage _003Crequest_003E5__3;

		private HttpResponseMessage _003Cresponse_003E5__4;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<JsonDocument?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HashSet<uint> result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_005a;
				}
				_003Cresult_003E5__2 = new HashSet<uint>();
				if (uins.Count != 0)
				{
					goto IL_005a;
				}
				result = _003Cresult_003E5__2;
				goto end_IL_000a;
				IL_005a:
				try
				{
					if ((uint)num > 1u)
					{
						_003Crequest_003E5__3 = Request(HttpMethod.Post, "/fresh");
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
								goto IL_016a;
							}
							_003Crequest_003E5__3.Content = JsonContent.Create(new
							{
								uins = uins.Take(64).ToArray(),
								minutes = 60
							});
							awaiter = wPry2NTMZ7w.SendAsync(_003Crequest_003E5__3, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						HttpResponseMessage result2 = awaiter.GetResult();
						_003Cresponse_003E5__4 = result2;
						goto IL_016a;
						IL_016a:
						try
						{
							ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter2;
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_0224;
							}
							if (_003Cresponse_003E5__4.IsSuccessStatusCode)
							{
								awaiter2 = _003Cresponse_003E5__4.Content.ReadFromJsonAsync<JsonDocument>(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_0224;
							}
							result = _003Cresult_003E5__2;
							goto end_IL_016a;
							IL_0224:
							JsonDocument result3 = awaiter2.GetResult();
							try
							{
								JsonElement? jsonElement = result3?.RootElement;
								if (jsonElement.HasValue)
								{
									JsonElement valueOrDefault = jsonElement.GetValueOrDefault();
									if (valueOrDefault.ValueKind == JsonValueKind.Object && valueOrDefault.TryGetProperty("fresh", out var value) && value.ValueKind == JsonValueKind.Array)
									{
										JsonElement.ArrayEnumerator enumerator = value.EnumerateArray().GetEnumerator();
										try
										{
											while (enumerator.MoveNext())
											{
												if (enumerator.Current.TryGetUInt32(out var value2))
												{
													_003Cresult_003E5__2.Add(value2);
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
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)result3)?.Dispose();
								}
							}
							goto IL_037d;
							end_IL_016a:;
						}
						finally
						{
							if (num < 0 && _003Cresponse_003E5__4 != null)
							{
								((IDisposable)_003Cresponse_003E5__4).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Crequest_003E5__3 != null)
						{
							((IDisposable)_003Crequest_003E5__3).Dispose();
						}
					}
					goto end_IL_005a;
					IL_037d:
					_003Crequest_003E5__3 = null;
					_003Cresponse_003E5__4 = null;
					goto IL_004c;
					end_IL_005a:;
				}
				catch
				{
					goto IL_004c;
				}
				goto end_IL_000a;
				IL_004c:
				result = _003Cresult_003E5__2;
				end_IL_000a:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresult_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = null;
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

		static FreshAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LookupAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<QueryAnswer> _003C_003Et__builder;

		public SharedDataPermit permit;

		public CancellationToken ct;

		public string kind;

		public uint target;

		private CancellationTokenSource _003CrequestScope_003E5__2;

		private HttpRequestMessage _003Crequest_003E5__3;

		private HttpResponseMessage _003Cresponse_003E5__4;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<JsonDocument?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable<QueryAnswer?>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			QueryAnswer result = null;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_00a7;
				}
				if (permit.xgmyAy1AuXt() == SharedDataAccess.QueryLookup && !permit.GVvyA0fYq1G().IsCancellationRequested)
				{
					_003CrequestScope_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct, permit.GVvyA0fYq1G());
					goto IL_00a7;
				}
				result = new QueryAnswer("同意当前数据协议后可使用共享查询。", null, false);
				goto end_IL_000d;
				IL_00a7:
				try
				{
					if ((uint)num > 2u)
					{
						ct = _003CrequestScope_003E5__2.Token;
						ct.ThrowIfCancellationRequested();
						_003Crequest_003E5__3 = Request(HttpMethod.Get, $"/{kind}/{target}");
					}
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
						if (num != 0)
						{
							if ((uint)(num - 1) <= 1u)
							{
								goto IL_01d6;
							}
							awaiter = wPry2NTMZ7w.SendAsync(_003Crequest_003E5__3, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						HttpResponseMessage result2 = awaiter.GetResult();
						_003Cresponse_003E5__4 = result2;
						goto IL_01d6;
						IL_01d6:
						try
						{
							if (num == 1)
							{
								goto IL_0385;
							}
							ConfiguredTaskAwaitable<QueryAnswer>.ConfiguredTaskAwaiter awaiter2;
							if (num == 2)
							{
								awaiter2 = _003C_003Eu__3;
								_003C_003Eu__3 = default(ConfiguredTaskAwaitable<QueryAnswer>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_0350;
							}
							if (_003Cresponse_003E5__4.StatusCode != HttpStatusCode.NotFound)
							{
								if (_003Cresponse_003E5__4.StatusCode != HttpStatusCode.TooManyRequests)
								{
									if (_003Cresponse_003E5__4.StatusCode == HttpStatusCode.Forbidden)
									{
										goto IL_0385;
									}
									goto IL_0536;
								}
								result = new QueryAnswer("查询过于频繁，请稍后再试。", null, false);
							}
							else
							{
								result = new QueryAnswer("奶龙线上服务还未接入查询助手接口。", null, false);
							}
							goto end_IL_01d6;
							IL_0350:
							QueryAnswer queryAnswer = awaiter2.GetResult();
							if ((object)queryAnswer == null)
							{
								queryAnswer = new QueryAnswer("查询服务没有返回数据。", null);
							}
							result = queryAnswer;
							goto end_IL_01d6;
							IL_0536:
							_ = _003Cresponse_003E5__4.StatusCode;
							if (0 == 0)
							{
								_003Cresponse_003E5__4.EnsureSuccessStatusCode();
								_003Cresponse_003E5__4.Content.ReadFromJsonAsync<QueryAnswer>(ct).ConfigureAwait(continueOnCapturedContext: false);
								awaiter2 = default(ConfiguredTaskAwaitable<QueryAnswer>).GetAwaiter();
								if (awaiter2.IsCompleted)
								{
									goto IL_0350;
								}
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							IL_0385:
							try
							{
								ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter3;
								if (num == 1)
								{
									awaiter3 = _003C_003Eu__2;
									_003C_003Eu__2 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
									num = (_003C_003E1__state = -1);
								}
								else
								{
									awaiter3 = _003Cresponse_003E5__4.Content.ReadFromJsonAsync<JsonDocument>(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter3.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter3;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
										return;
									}
								}
								JsonDocument result3 = awaiter3.GetResult();
								try
								{
									JsonElement? jsonElement = result3?.RootElement;
									JsonElement? jsonElement2 = jsonElement;
									if (!jsonElement2.HasValue)
									{
										goto end_IL_041e;
									}
									JsonElement valueOrDefault = jsonElement2.GetValueOrDefault();
									if (valueOrDefault.ValueKind != JsonValueKind.Object || !valueOrDefault.TryGetProperty("error", out var value) || value.ValueKind != JsonValueKind.String)
									{
										goto end_IL_041e;
									}
									if (!(value.GetString() == "FORBIDDEN_VIA_TUNNEL"))
									{
										if (!(value.GetString() == "DATA_AGREEMENT_REQUIRED"))
										{
											goto end_IL_041e;
										}
										result = new QueryAnswer("奶龙共享查询需要当前版本的数据协议，请更新客户端。", null, false);
									}
									else
									{
										result = new QueryAnswer("奶龙线上服务还未开放查询助手接口。", null, false);
									}
									goto end_IL_01d6;
									end_IL_041e:;
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)result3)?.Dispose();
									}
								}
							}
							catch (JsonException)
							{
							}
							goto IL_0536;
							end_IL_01d6:;
						}
						finally
						{
							if (num < 0 && _003Cresponse_003E5__4 != null)
							{
								((IDisposable)_003Cresponse_003E5__4).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Crequest_003E5__3 != null)
						{
							((IDisposable)_003Crequest_003E5__3).Dispose();
						}
					}
				}
				finally
				{
					if (num < 0 && _003CrequestScope_003E5__2 != null)
					{
						((IDisposable)_003CrequestScope_003E5__2).Dispose();
					}
				}
				end_IL_000d:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrequestScope_003E5__2 = null;
				_003Crequest_003E5__3 = null;
				_003Cresponse_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrequestScope_003E5__2 = null;
			_003Crequest_003E5__3 = null;
			_003Cresponse_003E5__4 = null;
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

		static LookupAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LookupBattleRankAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<BattleRankAnswer> _003C_003Et__builder;

		public SharedDataPermit permit;

		public Action<string> observe;

		public CancellationToken ct;

		public uint target;

		private CancellationTokenSource _003CrequestScope_003E5__2;

		private HttpRequestMessage _003Crequest_003E5__3;

		private HttpResponseMessage _003Cresponse_003E5__4;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private string _003Cdetail_003E5__5;

		private ConfiguredTaskAwaitable<JsonDocument?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable<BattleRankAnswer?>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleRankAnswer result;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0091;
				}
				if (permit.xgmyAy1AuXt() == SharedDataAccess.QueryLookup && !permit.GVvyA0fYq1G().IsCancellationRequested)
				{
					_003CrequestScope_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct, permit.GVvyA0fYq1G());
					goto IL_0091;
				}
				observe?.Invoke("跳过：未同意数据协议或已撤回");
				result = null;
				goto end_IL_000a;
				IL_0091:
				try
				{
					if ((uint)num > 2u)
					{
						ct = _003CrequestScope_003E5__2.Token;
						ct.ThrowIfCancellationRequested();
						_003Crequest_003E5__3 = Request(HttpMethod.Get, "/battle-rank/" + target.ToString(CultureInfo.InvariantCulture));
					}
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
						if (num != 0)
						{
							if ((uint)(num - 1) <= 1u)
							{
								goto IL_01aa;
							}
							awaiter = wPry2NTMZ7w.SendAsync(_003Crequest_003E5__3, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						HttpResponseMessage result2 = awaiter.GetResult();
						_003Cresponse_003E5__4 = result2;
						goto IL_01aa;
						IL_01aa:
						try
						{
							if (num == 1)
							{
								goto IL_02b6;
							}
							ConfiguredTaskAwaitable<BattleRankAnswer>.ConfiguredTaskAwaiter awaiter2;
							if (num == 2)
							{
								awaiter2 = _003C_003Eu__3;
								_003C_003Eu__3 = default(ConfiguredTaskAwaitable<BattleRankAnswer>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								if (_003Cresponse_003E5__4.StatusCode != HttpStatusCode.OK)
								{
									_003Cdetail_003E5__5 = "";
									goto IL_02b6;
								}
								awaiter2 = _003Cresponse_003E5__4.Content.ReadFromJsonAsync<BattleRankAnswer>(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__3 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
							}
							BattleRankAnswer result3 = awaiter2.GetResult();
							result = (((object)result3 != null && result3.Uin == target && result3.IsRecent(DateTimeOffset.UtcNow)) ? result3 : null);
							goto end_IL_01aa;
							IL_02b6:
							try
							{
								ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter3;
								if (num != 1)
								{
									awaiter3 = _003Cresponse_003E5__4.Content.ReadFromJsonAsync<JsonDocument>(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter3.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter3;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
										return;
									}
								}
								else
								{
									awaiter3 = _003C_003Eu__2;
									_003C_003Eu__2 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
									num = (_003C_003E1__state = -1);
								}
								JsonDocument result4 = awaiter3.GetResult();
								try
								{
									JsonElement? jsonElement = result4?.RootElement;
									if (jsonElement.HasValue)
									{
										JsonElement valueOrDefault = jsonElement.GetValueOrDefault();
										if (valueOrDefault.ValueKind == JsonValueKind.Object && valueOrDefault.TryGetProperty("error", out var value) && value.ValueKind == JsonValueKind.String)
										{
											_003Cdetail_003E5__5 = " " + value.GetString();
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)result4)?.Dispose();
									}
								}
							}
							catch (JsonException)
							{
							}
							observe?.Invoke($"{(int)_003Cresponse_003E5__4.StatusCode} {_003Cresponse_003E5__4.StatusCode}{_003Cdetail_003E5__5}".TrimEnd());
							result = null;
							end_IL_01aa:;
						}
						finally
						{
							if (num < 0 && _003Cresponse_003E5__4 != null)
							{
								((IDisposable)_003Cresponse_003E5__4).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Crequest_003E5__3 != null)
						{
							((IDisposable)_003Crequest_003E5__3).Dispose();
						}
					}
				}
				finally
				{
					if (num < 0 && _003CrequestScope_003E5__2 != null)
					{
						((IDisposable)_003CrequestScope_003E5__2).Dispose();
					}
				}
				end_IL_000a:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrequestScope_003E5__2 = null;
				_003Crequest_003E5__3 = null;
				_003Cresponse_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrequestScope_003E5__2 = null;
			_003Crequest_003E5__3 = null;
			_003Cresponse_003E5__4 = null;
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

		static LookupBattleRankAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient wPry2NTMZ7w;

	[AsyncStateMachine(typeof(LookupAsyncStateMachine))]
	public static Task<QueryAnswer> ixky2tUX7BI(string P_0, uint P_1, SharedDataPermit P_2, CancellationToken P_3)
	{
		LookupAsyncStateMachine stateMachine = default(LookupAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<QueryAnswer>.Create();
		stateMachine.kind = P_0;
		stateMachine.target = P_1;
		stateMachine.permit = P_2;
		stateMachine.ct = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(LookupBattleRankAsyncStateMachine))]
	public static Task<BattleRankAnswer?> Jn4y2woUCyO(uint P_0, SharedDataPermit P_1, CancellationToken P_2, Action<string>? observe = null)
	{
		LookupBattleRankAsyncStateMachine stateMachine = default(LookupBattleRankAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<BattleRankAnswer>.Create();
		stateMachine.target = P_0;
		stateMachine.permit = P_1;
		stateMachine.ct = P_2;
		stateMachine.observe = observe;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CollectAsyncStateMachine))]
	public static Task<bool> QMvy2CSO8xQ(QueryCollection P_0, SharedDataPermit P_1, CancellationToken P_2, Action<string>? observe = null)
	{
		CollectAsyncStateMachine stateMachine = default(CollectAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.batch = P_0;
		stateMachine.permit = P_1;
		stateMachine.ct = P_2;
		stateMachine.observe = observe;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(FreshAsyncStateMachine))]
	public static Task<HashSet<uint>> bMcy2hyB4mf(IReadOnlyList<uint> P_0, CancellationToken P_1)
	{
		FreshAsyncStateMachine stateMachine = default(FreshAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<HashSet<uint>>.Create();
		stateMachine.uins = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	internal static HttpRequestMessage Iihy2X1WamS(HttpMethod P_0, string P_1)
	{
		return Request(P_0, P_1);
	}

	[SpecialName]
	internal static HttpClient VIsy2R2jyPP()
	{
		return wPry2NTMZ7w;
	}

	private static HttpRequestMessage Request(HttpMethod method, string path)
	{
		string licenseBaseUrl = MimiServerConfig.LicenseBaseUrl;
		string text = (MimiServerLicense.Current ?? MimiServerLicense.Load())?.Token;
		if (licenseBaseUrl == null || string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("请先登录奶龙以使用查询服务。");
		}
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(method, licenseBaseUrl + "/api/query-assistant" + path);
		httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", text);
		httpRequestMessage.Headers.Add("X-Query-Device", MimiLicense.DeviceId());
		httpRequestMessage.Headers.Add("X-Tianji-Data-Agreement", 2.ToString(CultureInfo.InvariantCulture));
		return httpRequestMessage;
	}

	static QueryAssistantClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		wPry2NTMZ7w = new OperatorServiceHttpClient(new HttpClientHandler
		{
			UseProxy = false
		})
		{
			Timeout = TimeSpan.FromSeconds(8.0)
		};
	}
}
