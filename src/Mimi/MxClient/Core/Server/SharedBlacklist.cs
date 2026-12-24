using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Server.Recovered;

namespace MxClient.Core.Server;

public static class SharedBlacklist
{
	private sealed record Item
	{
		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Item);
			}
		}

		public uint Uin { get; init; }

		public string Kind { get; init; }

		public int Reports { get; init; }

		public string? Nickname { get; init; }

		public Item(uint Uin, string Kind, int Reports, string? Nickname = null)
		{
			this.Uin = Uin;
			this.Kind = Kind;
			this.Reports = Reports;
			this.Nickname = Nickname;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Item");
			stringBuilder.Append(" { ");
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append("Uin = ");
			builder.Append(Uin.ToString());
			builder.Append(", Kind = ");
			builder.Append((object?)Kind);
			builder.Append(", Reports = ");
			builder.Append(Reports.ToString());
			builder.Append(", Nickname = ");
			builder.Append((object?)Nickname);
			return true;
		}

		[CompilerGenerated]
		private Item(Item original)
		{
			Uin = original.Uin;
			Kind = original.Kind;
			Reports = original.Reports;
			Nickname = original.Nickname;
		}

		[CompilerGenerated]
		public void Deconstruct(out uint Uin, out string Kind, out int Reports, out string? Nickname)
		{
			Uin = this.Uin;
			Kind = this.Kind;
			Reports = this.Reports;
			Nickname = this.Nickname;
		}

		static Item()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed record Answer
	{
		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Answer);
			}
		}

		public Item[]? Items { get; init; }

		public Answer(Item[]? Items)
		{
			this.Items = Items;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Answer");
			stringBuilder.Append(" { ");
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private Answer(Answer original)
		{
			Items = original.Items;
		}

		[CompilerGenerated]
		public void Deconstruct(out Item[]? Items)
		{
			Items = this.Items;
		}

		static Answer()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ReportAnswer : IEquatable<ReportAnswer>
	{
		[CompilerGenerated]
		private int vfh0j6FLATo;

		[CompilerGenerated]
		private int avh0jo5Tlib;

		[CompilerGenerated]
		private Type ny10jH2fIS0
		{
			[CompilerGenerated]
			get
			{
				return typeof(ReportAnswer);
			}
		}

		public ReportAnswer(int P_0, int P_1)
		{
			vfh0j6FLATo = P_0;
			avh0jo5Tlib = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public int PPU0j0BEboU()
		{
			return vfh0j6FLATo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ISY0jEwt171(int P_0)
		{
			vfh0j6FLATo = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int j7l0jKCdBw4()
		{
			return avh0jo5Tlib;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AE40jP2FDSG(int P_0)
		{
			avh0jo5Tlib = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ReportAnswer");
			stringBuilder.Append(" { ");
			if (wYE0Bz8mtKR(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool wYE0Bz8mtKR(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Accepted = ");
			P_0.Append(PPU0j0BEboU().ToString());
			P_0.Append(", AlreadyReported = ");
			P_0.Append(j7l0jKCdBw4().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(ReportAnswer? P_0, ReportAnswer? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(ReportAnswer? P_0, ReportAnswer? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(ny10jH2fIS0) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vfh0j6FLATo)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(avh0jo5Tlib);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as ReportAnswer);
		}

		[CompilerGenerated]
		public bool Equals(ReportAnswer? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && ny10jH2fIS0 == P_0.ny10jH2fIS0 && EqualityComparer<int>.Default.Equals(vfh0j6FLATo, P_0.vfh0j6FLATo))
				{
					return EqualityComparer<int>.Default.Equals(avh0jo5Tlib, P_0.avh0jo5Tlib);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public ReportAnswer SnH0jbJhvX9()
		{
			return new ReportAnswer(this);
		}

		[CompilerGenerated]
		private ReportAnswer(ReportAnswer P_0)
		{
			vfh0j6FLATo = P_0.vfh0j6FLATo;
			avh0jo5Tlib = P_0.avh0jo5Tlib;
		}

		[CompilerGenerated]
		public void o7l0jy2okRw(out int P_0, out int P_1)
		{
			P_0 = PPU0j0BEboU();
			P_1 = j7l0jKCdBw4();
		}

		static ReportAnswer()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DownloadAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public CancellationToken ct;

		public Dictionary<uint, string> names;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable<Answer?>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			int result;
			try
			{
				if (num == 0 || (uint)(num - 1) > 1u)
				{
					try
					{
						ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
						if (num != 0)
						{
							awaiter = kA5yNe3hYgU.WaitAsync(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					}
					catch (OperationCanceledException)
					{
						result = -1;
						goto end_IL_0017;
					}
				}
				try
				{
					if ((uint)(num - 1) > 1u)
					{
						_003Crequest_003E5__2 = QueryAssistantClient.Iihy2X1WamS(HttpMethod.Get, (names == null) ? "/blacklist" : "/blacklist?names=true");
					}
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter configuredTaskAwaiter;
						if (num != 1)
						{
							if (num == 2)
							{
								goto IL_01a6;
							}
							configuredTaskAwaiter = QueryAssistantClient.VIsy2R2jyPP().SendAsync(_003Crequest_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false)
								.GetAwaiter();
							if (!configuredTaskAwaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								configuredTaskAwaiter = (_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter));
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref configuredTaskAwaiter, ref this);
								return;
							}
						}
						else
						{
							configuredTaskAwaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						HttpResponseMessage result2 = configuredTaskAwaiter.GetResult();
						_003Cresponse_003E5__3 = result2;
						goto IL_01a6;
						IL_01a6:
						try
						{
							ConfiguredTaskAwaitable<Answer>.ConfiguredTaskAwaiter awaiter2;
							if (num == 2)
							{
								awaiter2 = _003C_003Eu__3;
								_003C_003Eu__3 = default(ConfiguredTaskAwaitable<Answer>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_0259;
							}
							if (_003Cresponse_003E5__3.IsSuccessStatusCode)
							{
								awaiter2 = _003Cresponse_003E5__3.Content.ReadFromJsonAsync<Answer>(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__3 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_0259;
							}
							result = -1;
							goto end_IL_01af;
							IL_0259:
							Item[] array = awaiter2.GetResult()?.Items;
							if (array != null)
							{
								List<string> list = new List<string> { "# 奶龙共享黑名单（服务端下发，至少 2 人标记）" };
								IEnumerator<Item> enumerator = array.OrderByDescending((Item i) => i.Reports).GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										Item current = enumerator.Current;
										list.Add($"{current.Uin} {current.Kind} x{current.Reports}");
										if (names != null && current.Uin != 0 && !string.IsNullOrWhiteSpace(current.Nickname))
										{
											names[current.Uin] = current.Nickname.Trim();
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator?.Dispose();
									}
								}
								ct.ThrowIfCancellationRequested();
								HashSet<uint> zenyNiMNm6c = (from it in array
									where it.Uin != 0
									select it.Uin).ToHashSet();
								string filePath = FilePath;
								string text = $"{filePath}.{Guid.NewGuid():N}.tmp";
								try
								{
									File.WriteAllLines(text, list);
									object gkGyNYGXHcv = GkGyNYGXHcv;
									bool lockTaken = false;
									try
									{
										Monitor.Enter(gkGyNYGXHcv, ref lockTaken);
										File.Move(text, filePath, overwrite: true);
										SharedBlacklist.zenyNiMNm6c = zenyNiMNm6c;
										r3NyNFWLQWm = (from i in array
											where i.Uin != 0
											group i by i.Uin).ToDictionary((IGrouping<uint, Item> g) => g.Key, (IGrouping<uint, Item> g) => (Kind: g.First().Kind, g.Max((Item x) => x.Reports)));
										iFeyN7pY48J = File.GetLastWriteTimeUtc(filePath);
									}
									finally
									{
										if (num < 0 && lockTaken)
										{
											Monitor.Exit(gkGyNYGXHcv);
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										try
										{
											File.Delete(text);
										}
										catch
										{
										}
									}
								}
								result = array.Length;
							}
							else
							{
								result = -1;
							}
							end_IL_01af:;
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
				catch
				{
					result = -1;
				}
				finally
				{
					if (num < 0)
					{
						kA5yNe3hYgU.Release();
					}
				}
				end_IL_0017:;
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

		static DownloadAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RefreshRosterAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Dictionary<uint, string>> _003C_003Et__builder;

		public SharedDataPermit permit;

		public CancellationToken ct;

		private CancellationTokenSource _003Cscope_003E5__2;

		private Dictionary<uint, string> _003Cnames_003E5__3;

		private ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			Dictionary<uint, string> result = null;
			try
			{
				if (num == 0)
				{
					goto IL_0090;
				}
				if (permit.xgmyAy1AuXt() == SharedDataAccess.QueryLookup && !permit.GVvyA0fYq1G().IsCancellationRequested)
				{
					_003Cscope_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct, permit.GVvyA0fYq1G());
					goto IL_0090;
				}
				result = null;
				goto end_IL_000b;
				IL_0090:
				try
				{
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						_003Cnames_003E5__3 = new Dictionary<uint, string>();
						awaiter = Qd8yNJQ0xFB(_003Cscope_003E5__2.Token, _003Cnames_003E5__3).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					result = ((awaiter.GetResult() >= 0) ? _003Cnames_003E5__3 : null);
				}
				finally
				{
					if (num < 0 && _003Cscope_003E5__2 != null)
					{
						((IDisposable)_003Cscope_003E5__2).Dispose();
					}
				}
				end_IL_000b:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cscope_003E5__2 = null;
				_003Cnames_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cscope_003E5__2 = null;
			_003Cnames_003E5__3 = null;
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

		static RefreshRosterAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReportAbandonAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public uint uin;

		public uint account;

		public int readyMs;

		public int elapsedMs;

		public int rounds;

		public CancellationToken ct;

		private HttpRequestMessage _003Crequest_003E5__2;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num != 0 && (uin == 0 || account == 0))
				{
					result = false;
				}
				else
				{
					try
					{
						if (num != 0)
						{
							_003Crequest_003E5__2 = QueryAssistantClient.Iihy2X1WamS(HttpMethod.Post, "/abandon");
						}
						try
						{
							ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
							if (num != 0)
							{
								_003Crequest_003E5__2.Content = JsonContent.Create(new { uin, account, readyMs, elapsedMs, rounds });
								awaiter = QueryAssistantClient.VIsy2R2jyPP().SendAsync(_003Crequest_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false)
									.GetAwaiter();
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
							try
							{
								result = result2.IsSuccessStatusCode;
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)result2)?.Dispose();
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
					catch
					{
						result = false;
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

		static ReportAbandonAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReportAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public uint uin;

		public string kind;

		public CancellationToken ct;

		private HttpRequestMessage _003Crequest_003E5__2;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num != 0 && uin == 0)
				{
					result = false;
				}
				else
				{
					try
					{
						if (num != 0)
						{
							_003Crequest_003E5__2 = QueryAssistantClient.Iihy2X1WamS(HttpMethod.Post, "/blacklist");
						}
						try
						{
							ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
							if (num != 0)
							{
								_003Crequest_003E5__2.Content = JsonContent.Create(new
								{
									items = new[]
									{
										new { uin, kind }
									}
								});
								awaiter = QueryAssistantClient.VIsy2R2jyPP().SendAsync(_003Crequest_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false)
									.GetAwaiter();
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
							try
							{
								result = result2.IsSuccessStatusCode;
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)result2)?.Dispose();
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
					catch
					{
						result = false;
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

		static ReportAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReportDelayAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<SharedNumericEnum> _003C_003Et__builder;

		public uint uin;

		public int count;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<ReportAnswer?>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SharedNumericEnum result2;
			try
			{
				try
				{
					if ((uint)num > 1u)
					{
						_003Crequest_003E5__2 = QueryAssistantClient.Iihy2X1WamS(HttpMethod.Post, "/blacklist");
					}
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
						if (num != 0)
						{
							if (num == 1)
							{
								goto IL_0116;
							}
							_003Crequest_003E5__2.Content = JsonContent.Create(new
							{
								items = new[]
								{
									new
									{
										uin = uin,
										kind = "delay",
										delays = count
									}
								}
							});
							awaiter = QueryAssistantClient.VIsy2R2jyPP().SendAsync(_003Crequest_003E5__2).ConfigureAwait(continueOnCapturedContext: false)
								.GetAwaiter();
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
						goto IL_0116;
						IL_0116:
						try
						{
							ConfiguredTaskAwaitable<ReportAnswer>.ConfiguredTaskAwaiter awaiter2;
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredTaskAwaitable<ReportAnswer>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_01c6;
							}
							if (_003Cresponse_003E5__3.IsSuccessStatusCode)
							{
								awaiter2 = _003Cresponse_003E5__3.Content.ReadFromJsonAsync<ReportAnswer>().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_01c6;
							}
							result2 = (SharedNumericEnum)0;
							goto end_IL_0116;
							IL_01c6:
							ReportAnswer result3 = awaiter2.GetResult();
							if ((object)result3 != null && result3.PPU0j0BEboU() == 1)
							{
								RefreshAsync(CancellationToken.None);
								result2 = (SharedNumericEnum)1;
							}
							else
							{
								result2 = (((object)result3 != null && result3.j7l0jKCdBw4() == 1) ? ((SharedNumericEnum)2) : ((SharedNumericEnum)0));
							}
							end_IL_0116:;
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
				catch
				{
					result2 = (SharedNumericEnum)0;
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

		static ReportDelayAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly object GkGyNYGXHcv;

	private static readonly object q9UyN4AK45Y;

	private static readonly SemaphoreSlim kA5yNe3hYgU;

	private static HashSet<uint> zenyNiMNm6c;

	private static Dictionary<uint, (string, int)> r3NyNFWLQWm;

	private static DateTime iFeyN7pY48J;

	private static Task<int>? kVoyNn1jZ4V;

	public static string FilePath
	{
		get
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
			}
			return Path.Combine(text, "shared_blacklist.txt");
		}
	}

	public static int Count
	{
		get
		{
			bbEyNO83DBJ();
			lock (GkGyNYGXHcv)
			{
				return zenyNiMNm6c.Count;
			}
		}
	}

	private static void bbEyNO83DBJ()
	{
		try
		{
			lock (GkGyNYGXHcv)
			{
				FileInfo fileInfo = new FileInfo(FilePath);
				DateTime dateTime = (fileInfo.Exists ? fileInfo.LastWriteTimeUtc : DateTime.MinValue);
				if (iFeyN7pY48J == dateTime)
				{
					return;
				}
				HashSet<uint> hashSet = new HashSet<uint>();
				Dictionary<uint, (string, int)> dictionary = new Dictionary<uint, (string, int)>();
				if (fileInfo.Exists)
				{
					string[] array = File.ReadAllLines(fileInfo.FullName);
					for (int i = 0; i < array.Length; i++)
					{
						string text = array[i].Trim();
						if (text.Length == 0 || text[0] == '#')
						{
							continue;
						}
						string[] array2 = text.Split(new char[3] { ' ', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);
						if (uint.TryParse(array2[0], out var result) && result != 0)
						{
							hashSet.Add(result);
							string item = ((array2.Length > 1) ? array2[1] : "");
							int result2 = 0;
							if (array2.Length > 2 && array2[2].StartsWith("x", StringComparison.Ordinal))
							{
								string text2 = array2[2];
								int.TryParse(text2.Substring(1, text2.Length - 1), out result2);
							}
							dictionary[result] = (item, result2);
						}
					}
				}
				zenyNiMNm6c = hashSet;
				r3NyNFWLQWm = dictionary;
				iFeyN7pY48J = dateTime;
			}
		}
		catch
		{
		}
	}

	public static bool Contains(uint uin)
	{
		if (uin == 0)
		{
			return false;
		}
		bbEyNO83DBJ();
		lock (GkGyNYGXHcv)
		{
			return zenyNiMNm6c.Contains(uin);
		}
	}

	public static bool TryDescribe(uint uin, out string kind, out int reports)
	{
		bool result = false;
		kind = "";
		reports = 0;
		if (uin == 0)
		{
			return false;
		}
		bbEyNO83DBJ();
		lock (GkGyNYGXHcv)
		{
			if (!r3NyNFWLQWm.TryGetValue(uin, out var value))
			{
				result = zenyNiMNm6c.Contains(uin);
			}
			else
			{
				(string, int) tuple = value;
				kind = tuple.Item1;
				reports = value.Item2;
				result = true;
			}
		}
		return result;
	}

	public static Task<int> RefreshAsync(CancellationToken ct)
	{
		Task<int> task;
		lock (q9UyN4AK45Y)
		{
			task = kVoyNn1jZ4V;
			task = ((task == null || task.IsCompleted) ? (kVoyNn1jZ4V = Qd8yNJQ0xFB(ct)) : kVoyNn1jZ4V);
		}
		return task;
	}

	[AsyncStateMachine(typeof(RefreshRosterAsyncStateMachine))]
	internal static Task<Dictionary<uint, string>?> MhSyNDr0l3m(SharedDataPermit P_0, CancellationToken P_1)
	{
		RefreshRosterAsyncStateMachine stateMachine = default(RefreshRosterAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<Dictionary<uint, string>>.Create();
		stateMachine.permit = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(DownloadAsyncStateMachine))]
	private static Task<int> Qd8yNJQ0xFB(CancellationToken P_0, Dictionary<uint, string>? names = null)
	{
		DownloadAsyncStateMachine stateMachine = default(DownloadAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<int>.Create();
		stateMachine.ct = P_0;
		stateMachine.names = names;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ReportAbandonAsyncStateMachine))]
	public static Task<bool> ReportAbandonAsync(uint uin, uint account, int readyMs, int elapsedMs, int rounds, CancellationToken ct)
	{
		ReportAbandonAsyncStateMachine stateMachine = default(ReportAbandonAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.uin = uin;
		stateMachine.account = account;
		stateMachine.readyMs = readyMs;
		stateMachine.elapsedMs = elapsedMs;
		stateMachine.rounds = rounds;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ReportAsyncStateMachine))]
	public static Task<bool> ReportAsync(uint uin, string kind, CancellationToken ct)
	{
		ReportAsyncStateMachine stateMachine = default(ReportAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.uin = uin;
		stateMachine.kind = kind;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ReportDelayAsyncStateMachine))]
	internal static Task<SharedNumericEnum> X0gyNdAIh8B(uint P_0, int P_1)
	{
		ReportDelayAsyncStateMachine stateMachine = default(ReportDelayAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<SharedNumericEnum>.Create();
		stateMachine.uin = P_0;
		stateMachine.count = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	static SharedBlacklist()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		GkGyNYGXHcv = new object();
		q9UyN4AK45Y = new object();
		kA5yNe3hYgU = new SemaphoreSlim(1, 1);
		zenyNiMNm6c = new HashSet<uint>();
		r3NyNFWLQWm = new Dictionary<uint, (string, int)>();
		iFeyN7pY48J = DateTime.MinValue;
	}
}
