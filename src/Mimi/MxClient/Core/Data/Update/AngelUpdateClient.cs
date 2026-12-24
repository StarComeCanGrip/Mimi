using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core.Data.Update;

public sealed class AngelUpdateClient : IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CheckAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<UpdateCheck> _003C_003Et__builder;

		public AngelUpdateClient _003C_003E4__this;

		public RemoteValidators known;

		public CancellationToken ct;

		private HttpRequestMessage _003Chead_003E5__2;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<UpdateCheck>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AngelUpdateClient angelUpdateClient = _003C_003E4__this;
			UpdateCheck result2;
			try
			{
				ConfiguredTaskAwaitable<UpdateCheck>.ConfiguredTaskAwaiter awaiter;
				if (num != 0 && num == 1)
				{
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default(ConfiguredTaskAwaitable<UpdateCheck>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_024d;
				}
				try
				{
					if (num != 0)
					{
						_003Chead_003E5__2 = CreateRequest(HttpMethod.Head, angelUpdateClient.AngelUrl, known);
					}
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter2;
						if (num != 0)
						{
							awaiter2 = angelUpdateClient.httpClient.SendAsync(_003Chead_003E5__2, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						HttpResponseMessage result = awaiter2.GetResult();
						try
						{
							if (result.StatusCode != HttpStatusCode.NotModified)
							{
								if (result.StatusCode != HttpStatusCode.OK)
								{
									goto IL_01d5;
								}
								result2 = new UpdateCheck(CheckOutcome.Changed, FW5gLpc7Du7(result, known), null, (int)result.StatusCode);
							}
							else
							{
								result2 = new UpdateCheck(CheckOutcome.Unchanged, FW5gLpc7Du7(result, known), null, 304);
							}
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
						if (num < 0 && _003Chead_003E5__2 != null)
						{
							((IDisposable)_003Chead_003E5__2).Dispose();
						}
					}
					goto end_IL_004a;
					IL_01d5:
					_003Chead_003E5__2 = null;
					goto IL_01e9;
					end_IL_004a:;
				}
				catch (HttpRequestException)
				{
					goto IL_01e9;
				}
				goto end_IL_0011;
				IL_024d:
				result2 = awaiter.GetResult();
				goto end_IL_0011;
				IL_01e9:
				awaiter = angelUpdateClient.nZhgL2YxmCa(known, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_024d;
				end_IL_0011:;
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

		static CheckAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConditionalGetAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<UpdateCheck> _003C_003Et__builder;

		public AngelUpdateClient _003C_003E4__this;

		public RemoteValidators known;

		public CancellationToken ct;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			UpdateCheck result = null;
			int num = _003C_003E1__state;
			AngelUpdateClient angelUpdateClient = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					_003Crequest_003E5__2 = CreateRequest(HttpMethod.Get, angelUpdateClient.AngelUrl, known);
				}
				try
				{
					ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							goto IL_013c;
						}
						awaiter = angelUpdateClient.httpClient.SendAsync(_003Crequest_003E5__2, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					goto IL_013c;
					IL_013c:
					try
					{
						ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter2;
						if (num == 1)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_02b5;
						}
						if (_003Cresponse_003E5__3.StatusCode != HttpStatusCode.NotModified)
						{
							if (_003Cresponse_003E5__3.StatusCode == HttpStatusCode.OK)
							{
								awaiter2 = ReadResponseBodyAsync(_003Cresponse_003E5__3, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_02b5;
							}
							throw new HttpRequestException($"HTTP {(int)_003Cresponse_003E5__3.StatusCode} {_003Cresponse_003E5__3.ReasonPhrase}", null, _003Cresponse_003E5__3.StatusCode);
						}
						result = new UpdateCheck(CheckOutcome.Unchanged, FW5gLpc7Du7(_003Cresponse_003E5__3, known), null, 304);
						goto end_IL_013c;
						IL_02b5:
						byte[] result3 = awaiter2.GetResult();
						result = new UpdateCheck(CheckOutcome.Changed, FW5gLpc7Du7(_003Cresponse_003E5__3, known), result3, (int)_003Cresponse_003E5__3.StatusCode);
						end_IL_013c:;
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

		static ConditionalGetAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConnectDirectAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncValueTaskMethodBuilder<Stream> _003C_003Et__builder;

		public SocketsHttpConnectionContext context;

		public CancellationToken ct;

		private string _003Chost_003E5__2;

		private Socket _003Csocket_003E5__3;

		private ConfiguredTaskAwaitable<IPAddress?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<IPAddress[]>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			Stream result;
			try
			{
				IPAddress iPAddress = null;
				ConfiguredTaskAwaitable<IPAddress>.ConfiguredTaskAwaiter awaiter;
				ConfiguredTaskAwaitable<IPAddress[]>.ConfiguredTaskAwaiter awaiter2;
				IPAddress iPAddress2;
				switch (num)
				{
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<IPAddress>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_01d9;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(ConfiguredTaskAwaitable<IPAddress[]>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_0135;
				default:
				{
					_003Chost_003E5__2 = context.DnsEndPoint.Host;
					if (IPAddress.TryParse(_003Chost_003E5__2, out IPAddress address))
					{
						iPAddress = address;
						goto IL_0113;
					}
					awaiter = bcEgLzsP6QI(_003Chost_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01d9;
				}
				case 2:
					break;
					IL_0113:
					_003Csocket_003E5__3 = new Socket(iPAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp)
					{
						NoDelay = true
					};
					break;
					IL_017f:
					iPAddress = iPAddress2;
					if (IPAddress.IsLoopback(iPAddress) && (_003Chost_003E5__2.Equals("17roco.qq.com", StringComparison.OrdinalIgnoreCase) || _003Chost_003E5__2.EndsWith(".17roco.qq.com", StringComparison.OrdinalIgnoreCase)))
					{
						throw new HttpRequestException(_003Chost_003E5__2 + " 被 hosts 指向本机，自动更新拒绝走本地代理");
					}
					goto IL_0113;
					IL_0135:
					iPAddress2 = awaiter2.GetResult().FirstOrDefault((IPAddress a) => a.AddressFamily == AddressFamily.InterNetwork) ?? throw new HttpRequestException("无法解析 " + _003Chost_003E5__2);
					goto IL_017f;
					IL_01d9:
					iPAddress2 = awaiter.GetResult();
					if (iPAddress2 != null)
					{
						goto IL_017f;
					}
					awaiter2 = Dns.GetHostAddressesAsync(_003Chost_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						_003C_003E1__state = 1;
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0135;
				}
				try
				{
					ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter3;
					if (num != 2)
					{
						awaiter3 = _003Csocket_003E5__3.ConnectAsync(new IPEndPoint(iPAddress, context.DnsEndPoint.Port), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							_003C_003E1__state = 2;
							_003C_003Eu__3 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
					}
					else
					{
						awaiter3 = _003C_003Eu__3;
						_003C_003Eu__3 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
					}
					awaiter3.GetResult();
					result = new NetworkStream(_003Csocket_003E5__3, ownsSocket: true);
				}
				catch
				{
					_003Csocket_003E5__3.Dispose();
					throw;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Chost_003E5__2 = null;
				_003Csocket_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Chost_003E5__2 = null;
			_003Csocket_003E5__3 = null;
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

		static ConnectDirectAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}


	[CompilerGenerated]
	private sealed class ProbeRootsIterator : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private HashSet<string> _003Cseen_003E5__2;

		private List<string>.Enumerator _003C_003E7__wrap2;

		private DirectoryInfo _003Cdir_003E5__4;

		private int _003Ci_003E5__5;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public ProbeRootsIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num != -3 && num != 1)
			{
				return;
			}
			try
			{
			}
			finally
			{
				_003C_003Em__Finally1();
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				if (num != 0)
				{
					if (num == 1)
					{
						_003C_003E1__state = -3;
						goto IL_00e7;
					}
					return false;
				}
				_003C_003E1__state = -1;
				_003Cseen_003E5__2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				List<string> list = new List<string>
				{
					AppContext.BaseDirectory,
					Directory.GetCurrentDirectory()
				};
				_003C_003E7__wrap2 = list.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_010f;
				IL_00e7:
				_003Ci_003E5__5++;
				_003Cdir_003E5__4 = _003Cdir_003E5__4.Parent;
				goto IL_0082;
				IL_0082:
				if (_003Ci_003E5__5 >= 8 || _003Cdir_003E5__4 == null)
				{
					_003Cdir_003E5__4 = null;
					goto IL_010f;
				}
				if (_003Cseen_003E5__2.Add(_003Cdir_003E5__4.FullName))
				{
					_003C_003E2__current = _003Cdir_003E5__4.FullName;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00e7;
				IL_010f:
				if (!_003C_003E7__wrap2.MoveNext())
				{
					_003C_003Em__Finally1();
					_003C_003E7__wrap2 = default(List<string>.Enumerator);
					return false;
				}
				string current = _003C_003E7__wrap2.Current;
				_003Cdir_003E5__4 = new DirectoryInfo(current);
				_003Ci_003E5__5 = 0;
				goto IL_0082;
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			ProbeRootsIterator result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new ProbeRootsIterator(0);
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}

		static ProbeRootsIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ResolveViaDohAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IPAddress> _003C_003Et__builder;

		public string host;

		public CancellationToken ct;

		private HttpRequestMessage _003Crequest_003E5__2;

		private HttpResponseMessage _003Cresponse_003E5__3;

		private Stream _003Cstream_003E5__4;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private object _003C_003E7__wrap4;

		private int _003C_003E7__wrap5;

		private IPAddress _003C_003E7__wrap6;

		private ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private ValueTaskAwaiter _003C_003Eu__4;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			IPAddress result;
			try
			{
				if ((uint)num > 3u)
				{
					Dictionary<string, (IPAddress, long)> ihmg8Hs40wr = Ihmg8Hs40wr;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(ihmg8Hs40wr, ref lockTaken);
						if (!Ihmg8Hs40wr.TryGetValue(host, out var value) || value.Item2 <= Environment.TickCount64)
						{
							goto end_IL_05e1;
						}
						(result, _) = value;
						goto end_IL_000d;
						end_IL_05e1:;
					}
					finally
					{
						if (num < 0 && lockTaken)
						{
							Monitor.Exit(ihmg8Hs40wr);
						}
					}
				}
				try
				{
					if ((uint)num > 3u)
					{
						string requestUri = "https://223.5.5.5/resolve?name=" + Uri.EscapeDataString(host) + "&type=A";
						_003Crequest_003E5__2 = new HttpRequestMessage(HttpMethod.Get, requestUri);
					}
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
						if (num != 0)
						{
							if ((uint)(num - 1) <= 2u)
							{
								goto IL_0171;
							}
							_003Crequest_003E5__2.Headers.TryAddWithoutValidation("Accept", "application/dns-json");
							awaiter = mejg8gX5fJY.SendAsync(_003Crequest_003E5__2, HttpCompletionOption.ResponseContentRead, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						goto IL_0171;
						IL_0171:
						try
						{
							ValueTaskAwaiter awaiter3;
							ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter awaiter2;
							Stream result4;
							switch (num)
							{
							case 2:
								try
								{
									ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter awaiter4;
									if (num == 2)
									{
										awaiter4 = _003C_003Eu__3;
										_003C_003Eu__3 = default(ConfiguredTaskAwaitable<JsonDocument>.ConfiguredTaskAwaiter);
										num = (_003C_003E1__state = -1);
									}
									else
									{
										Stream utf8Json = _003Cstream_003E5__4;
										CancellationToken cancellationToken = ct;
										awaiter4 = JsonDocument.ParseAsync(utf8Json, default(JsonDocumentOptions), cancellationToken).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
										if (!awaiter4.IsCompleted)
										{
											num = (_003C_003E1__state = 2);
											_003C_003Eu__3 = awaiter4;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
											return;
										}
									}
									JsonDocument result3 = awaiter4.GetResult();
									try
									{
										if (!result3.RootElement.TryGetProperty("Answer", out var value2))
										{
											_003C_003E7__wrap6 = null;
											goto IL_035e;
										}
										JsonElement.ArrayEnumerator enumerator = value2.EnumerateArray().GetEnumerator();
										try
										{
											while (enumerator.MoveNext())
											{
												if (!enumerator.Current.TryGetProperty("data", out var value3) || !IPAddress.TryParse(value3.GetString(), out IPAddress address) || address.AddressFamily != AddressFamily.InterNetwork)
												{
													continue;
												}
												Dictionary<string, (IPAddress, long)> ihmg8Hs40wr = Ihmg8Hs40wr;
												bool lockTaken = false;
												try
												{
													Monitor.Enter(ihmg8Hs40wr, ref lockTaken);
													Ihmg8Hs40wr[host] = (address, Environment.TickCount64 + 60000);
												}
												finally
												{
													if (num < 0 && lockTaken)
													{
														Monitor.Exit(ihmg8Hs40wr);
													}
												}
												_003C_003E7__wrap6 = address;
												goto IL_035e;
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
									finally
									{
										if (num < 0)
										{
											((IDisposable)result3)?.Dispose();
										}
									}
									goto end_IL_0192;
									IL_035e:
									_003C_003E7__wrap5 = 1;
									end_IL_0192:;
								}
								catch (Exception ex)
								{
									_003C_003E7__wrap4 = ex;
								}
								if (_003Cstream_003E5__4 == null)
								{
									break;
								}
								awaiter3 = _003Cstream_003E5__4.DisposeAsync().GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__4 = awaiter3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
								goto IL_049a;
							default:
								if (_003Cresponse_003E5__3.IsSuccessStatusCode)
								{
									awaiter2 = _003Cresponse_003E5__3.Content.ReadAsStreamAsync(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_04a3;
								}
								result = null;
								goto end_IL_0171;
							case 3:
								awaiter3 = _003C_003Eu__4;
								_003C_003Eu__4 = default(ValueTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_049a;
							case 1:
								{
									awaiter2 = _003C_003Eu__2;
									_003C_003Eu__2 = default(ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter);
									num = (_003C_003E1__state = -1);
									goto IL_04a3;
								}
								IL_049a:
								awaiter3.GetResult();
								break;
								IL_04a3:
								result4 = awaiter2.GetResult();
								_003Cstream_003E5__4 = result4;
								_003C_003E7__wrap4 = null;
								_003C_003E7__wrap5 = 0;
								goto case 2;
							}
							object obj = _003C_003E7__wrap4;
							if (obj != null)
							{
								ExceptionDispatchInfo.Capture((obj as Exception) ?? throw (obj as Exception) ?? ((obj == null) ? ((Exception)new NullReferenceException()) : ((Exception)new RuntimeWrappedException(obj)))).Throw();
							}
							int num2 = _003C_003E7__wrap5;
							if (num2 != 1)
							{
								_003C_003E7__wrap4 = null;
								_003C_003E7__wrap6 = null;
								goto IL_05a1;
							}
							result = _003C_003E7__wrap6;
							end_IL_0171:;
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
					goto end_IL_0051;
					IL_05a1:
					_003Crequest_003E5__2 = null;
					_003Cresponse_003E5__3 = null;
					_003Cstream_003E5__4 = null;
					goto IL_0049;
					end_IL_0051:;
				}
				catch
				{
					goto IL_0049;
				}
				goto end_IL_000d;
				IL_0049:
				result = null;
				end_IL_000d:;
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

		static ResolveViaDohAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string DefaultAngelUrl = "https://res.17roco.qq.com/conf/Angel.config?60450";

	public const string DefaultWeatherUrl = "https://res.17roco.qq.com/plugins/Combat/CombatConfig.xml";

	public const string DefaultUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36";

	private static readonly Regex pGjg8yirPs0;

	private static readonly HttpClient mejg8gX5fJY;

	private static readonly Dictionary<string, (IPAddress, long)> Ihmg8Hs40wr;

	private readonly HttpClient httpClient;

	public string AngelUrl { get; }

	public string WeatherUrl { get; }

	public int MaxAttempts { get; set; }

	public AngelUpdateClient(HttpMessageHandler? handler = null, string? angelUrl = null, string? weatherUrl = null, TimeSpan? timeout = null, string? userAgent = null)
	{
		this.MaxAttempts = 1;
		bool disposeHandler = handler == null;
		if (handler == null)
		{
			handler = USWgL1Z3IfV();
		}
		httpClient = new HttpClient(handler, disposeHandler)
		{
			Timeout = (timeout ?? TimeSpan.FromSeconds(60.0))
		};
		httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", userAgent ?? "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36");
		httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "*/*");
		this.AngelUrl = (string.IsNullOrWhiteSpace(angelUrl) ? ResolveAngelUrl() : angelUrl);
		this.WeatherUrl = (string.IsNullOrWhiteSpace(weatherUrl) ? ResolveWeatherUrl() : weatherUrl);
	}

	[AsyncStateMachine(typeof(CheckAsyncStateMachine))]
	public Task<UpdateCheck> CheckAsync(RemoteValidators? known, CancellationToken ct = default(CancellationToken))
	{
		CheckAsyncStateMachine stateMachine = default(CheckAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<UpdateCheck>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.known = known;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ConditionalGetAsyncStateMachine))]
	private Task<UpdateCheck> nZhgL2YxmCa(RemoteValidators? known, CancellationToken P_1)
	{
		ConditionalGetAsyncStateMachine stateMachine = default(ConditionalGetAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<UpdateCheck>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.known = known;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async Task<DownloadedAsset> DownloadAsync(string url, CancellationToken ct = default(CancellationToken))
	{
		Exception? last = null;
		int attempts = Math.Max(1, MaxAttempts);
		for (int attempt = 0; attempt < attempts; attempt++)
		{
			try
			{
				using HttpRequestMessage request = CreateRequest(HttpMethod.Get, url, null);
				using HttpResponseMessage response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
				if (response.StatusCode == HttpStatusCode.NotModified)
				{
					throw new InvalidDataException("下载请求收到 304，缺少正文");
				}
				if (response.StatusCode != HttpStatusCode.OK)
				{
					throw new HttpRequestException($"HTTP {(int)response.StatusCode} {response.ReasonPhrase}", null, response.StatusCode);
				}
				byte[] body = await ReadResponseBodyAsync(response, ct).ConfigureAwait(false);
				HttpContent content = response.Content;
				long? declaredLength = content == null || content.Headers.ContentEncoding.Count > 0 ? null : content.Headers.ContentLength;
				return new DownloadedAsset(body, response.Headers.ETag?.ToString(), content?.Headers.LastModified?.ToString("R"), declaredLength);
			}
			catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException) && !ct.IsCancellationRequested)
			{
				last = ex;
				if (attempt + 1 < attempts)
				{
					await Task.Delay(500, ct).ConfigureAwait(false);
				}
			}
		}
		throw last ?? new HttpRequestException("下载失败");
	}

    private static async Task<byte[]> ReadResponseBodyAsync(HttpResponseMessage response, CancellationToken cancellation)
    {
        if (response.Content == null) return Array.Empty<byte>();
        byte[] bytes = await response.Content.ReadAsByteArrayAsync(cancellation).ConfigureAwait(false);
        foreach (string encoding in response.Content.Headers.ContentEncoding.Reverse())
            bytes = encoding.Trim().ToLowerInvariant() switch
            {
                "" or "identity" => bytes,
                "gzip" or "x-gzip" => Decompress(bytes, stream => new GZipStream(stream, CompressionMode.Decompress)),
                "deflate" => Decompress(bytes, stream => new ZLibStream(stream, CompressionMode.Decompress)),
                "br" => Decompress(bytes, stream => new BrotliStream(stream, CompressionMode.Decompress)),
                var unknown => throw new InvalidDataException("不支持的 Content-Encoding: " + unknown)
            };
        return bytes;
    }

	private static byte[] Decompress(byte[] bytes, Func<Stream, Stream> createDecompressor)
	{
		using MemoryStream arg = new MemoryStream(bytes, writable: false);
		using Stream stream = createDecompressor(arg);
		using MemoryStream memoryStream = new MemoryStream(bytes.Length * 4);
		stream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	private static RemoteValidators FW5gLpc7Du7(HttpResponseMessage P_0, RemoteValidators? known)
	{
		object obj = P_0.Headers.ETag?.ToString();
		string text = (string)obj;
		if (string.IsNullOrWhiteSpace(text))
		{
			text = known?.ETag;
		}
		HttpContent content = P_0.Content;
		object obj2 = content?.Headers.LastModified?.ToString("R");
		string text2 = (string)obj2;
		if (string.IsNullOrWhiteSpace(text2))
		{
			text2 = known?.LastModified;
		}
		long? contentLength = ((content != null && content.Headers.ContentEncoding.Count == 0) ? content.Headers.ContentLength : ((long?)null));
		return new RemoteValidators(text, text2, contentLength);
	}

	private static HttpRequestMessage CreateRequest(HttpMethod P_0, string P_1, RemoteValidators? known)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(P_0, P_1);
		httpRequestMessage.Headers.TryAddWithoutValidation("Accept", "*/*");
		httpRequestMessage.Headers.TryAddWithoutValidation("Accept-Encoding", "identity");
		if (!string.IsNullOrWhiteSpace(known?.ETag))
		{
			httpRequestMessage.Headers.TryAddWithoutValidation("If-None-Match", known.ETag);
		}
		object obj = known?.LastModified;
		if (!string.IsNullOrWhiteSpace((string)obj))
		{
			httpRequestMessage.Headers.TryAddWithoutValidation("If-Modified-Since", known.LastModified);
		}
		return httpRequestMessage;
	}

	public static string ResolveAngelUrl()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("TIANJI_ANGEL_URL");
		if (!jbwgLTJF8ZZ(environmentVariable))
		{
			foreach (string item in yo2gLAaBy7M())
			{
				string path = Path.Combine(item, "game_swf", "Global.xml");
				if (!File.Exists(path))
				{
					continue;
				}
				try
				{
					Match match = pGjg8yirPs0.Match(File.ReadAllText(path));
					if (match.Success)
					{
						string text = WebUtility.HtmlDecode(match.Groups[1].Value).Trim();
						if (jbwgLTJF8ZZ(text))
						{
							return text;
						}
					}
				}
				catch
				{
				}
			}
			return "https://res.17roco.qq.com/conf/Angel.config?60450";
		}
		return environmentVariable.Trim();
	}

	public static string ResolveWeatherUrl()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("TIANJI_WEATHER_URL");
		if (!jbwgLTJF8ZZ(environmentVariable))
		{
			return "https://res.17roco.qq.com/plugins/Combat/CombatConfig.xml";
		}
		return environmentVariable.Trim();
	}

	public static string VersionFromUrl(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result))
		{
			return "";
		}
		string text = result.Query.TrimStart('?');
		if (text.Length == 0)
		{
			return "";
		}
		if (text.All(char.IsDigit))
		{
			return text;
		}
		string text2 = text.Split('&', 2)[0];
		if (text2.Length > 0 && text2.All(char.IsDigit))
		{
			return text2;
		}
		string[] array = text.Split('&', StringSplitOptions.RemoveEmptyEntries);
		int num = 0;
		string text3;
		while (true)
		{
			if (num < array.Length)
			{
				string[] array2 = array[num].Split('=', 2);
				if (array2.Length == 2)
				{
					text3 = Uri.UnescapeDataString(array2[1]).Trim();
					if (text3.Length > 0 && text3.All(char.IsDigit))
					{
						break;
					}
				}
				num++;
				continue;
			}
			return "";
		}
		return text3;
	}

	private static bool jbwgLTJF8ZZ(string? P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0) && Uri.TryCreate(P_0, UriKind.Absolute, out Uri result))
		{
			if (!(result.Scheme == Uri.UriSchemeHttp))
			{
				return result.Scheme == Uri.UriSchemeHttps;
			}
			return true;
		}
		return false;
	}

	[IteratorStateMachine(typeof(ProbeRootsIterator))]
	private static IEnumerable<string> yo2gLAaBy7M()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new ProbeRootsIterator(-2);
	}

	internal static SocketsHttpHandler USWgL1Z3IfV()
	{
		SocketsHttpHandler socketsHttpHandler = new SocketsHttpHandler();
		socketsHttpHandler.AutomaticDecompression = DecompressionMethods.None;
		socketsHttpHandler.AllowAutoRedirect = true;
		socketsHttpHandler.ConnectTimeout = TimeSpan.FromSeconds(10.0);
		socketsHttpHandler.UseProxy = false;
		socketsHttpHandler.ConnectCallback = EHUgLfbpmmJ;
		return socketsHttpHandler;
	}

	[AsyncStateMachine(typeof(ConnectDirectAsyncStateMachine))]
	private static ValueTask<Stream> EHUgLfbpmmJ(SocketsHttpConnectionContext P_0, CancellationToken P_1)
	{
		ConnectDirectAsyncStateMachine stateMachine = default(ConnectDirectAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncValueTaskMethodBuilder<Stream>.Create();
		stateMachine.context = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ResolveViaDohAsyncStateMachine))]
	private static Task<IPAddress?> bcEgLzsP6QI(string P_0, CancellationToken P_1)
	{
		ResolveViaDohAsyncStateMachine stateMachine = default(ResolveViaDohAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<IPAddress>.Create();
		stateMachine.host = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static HttpClient wGRg8bnS8bZ()
	{
		return new HttpClient(new SocketsHttpHandler
		{
			UseProxy = false,
			ConnectTimeout = TimeSpan.FromSeconds(5.0),
			AutomaticDecompression = DecompressionMethods.None
		})
		{
			Timeout = TimeSpan.FromSeconds(5.0)
		};
	}

	public void Dispose()
	{
		httpClient.Dispose();
	}

	static AngelUpdateClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		pGjg8yirPs0 = new Regex("<Conf\\b(?=[^>]*\\bname\\s*=\\s*\"config\")(?=[^>]*\\bsrc\\s*=\\s*\"([^\"]+)\")[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
		mejg8gX5fJY = wGRg8bnS8bZ();
		Ihmg8Hs40wr = new Dictionary<string, (IPAddress, long)>(StringComparer.OrdinalIgnoreCase);
	}
}
