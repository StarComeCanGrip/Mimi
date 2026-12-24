using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public sealed class LocalCacheProxy : IDisposable
{
	[CompilerGenerated]
	private sealed class CallbackScope26_0
	{
		public HttpListenerContext DR20Nh3SMPb;

		public LocalCacheProxy i0I0NXw9x1d;

		static CallbackScope26_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BootstrapAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LocalCacheProxy _003C_003E4__this;

		private TaskAwaiter<byte[]> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LocalCacheProxy localCacheProxy = _003C_003E4__this;
			try
			{
				try
				{
					TaskAwaiter<byte[]> awaiter;
					if (num != 0)
					{
						awaiter = E6igEV9eMA2.GetByteArrayAsync("https://res.17roco.qq.com/Global.xml").GetAwaiter();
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
						_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
						_003C_003E1__state = -1;
					}
					byte[] result = awaiter.GetResult();
					string text = Encoding.UTF8.GetString(result);
					text = text.Replace("https://res.17roco.qq.com/res/scene/", localCacheProxy.BaseUrl + "/res/scene/");
					localCacheProxy.GlobalXml = Encoding.UTF8.GetBytes(text);
				}
				catch (Exception ex)
				{
					localCacheProxy.LastError = "Global.xml: " + ex.Message;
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

		static BootstrapAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HandleAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public HttpListenerContext ctx;

		public LocalCacheProxy _003C_003E4__this;

		private HttpResponseMessage _003Cresp_003E5__2;

		private Stream _003Cstream_003E5__3;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__2;

		private TaskAwaiter<Stream> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LocalCacheProxy localCacheProxy = _003C_003E4__this;
			try
			{
				try
				{
					TaskAwaiter<HttpResponseMessage> awaiter2;
					TaskAwaiter awaiter;
					HttpResponseMessage result;
					switch (num)
					{
					case 4:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter<HttpResponseMessage>);
						num = (_003C_003E1__state = -1);
						goto IL_05ef;
					case 2:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_060e;
					case 0:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter);
						_003C_003E1__state = -1;
						break;
					case 5:
					case 6:
						try
						{
							TaskAwaiter<Stream> awaiter3;
							if (num == 5)
							{
								awaiter3 = _003C_003Eu__3;
								_003C_003Eu__3 = default(TaskAwaiter<Stream>);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								if (num == 6)
								{
									goto IL_0156;
								}
								awaiter3 = _003Cresp_003E5__2.Content.ReadAsStreamAsync().GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (_003C_003E1__state = 5);
									_003C_003Eu__3 = awaiter3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
							}
							Stream result2 = awaiter3.GetResult();
							_003Cstream_003E5__3 = result2;
							goto IL_0156;
							IL_0156:
							try
							{
								if (num != 6)
								{
									ctx.Response.StatusCode = (int)_003Cresp_003E5__2.StatusCode;
									MediaTypeHeaderValue contentType = _003Cresp_003E5__2.Content.Headers.ContentType;
									if (contentType != null)
									{
										ctx.Response.ContentType = contentType.ToString();
									}
									awaiter = _003Cstream_003E5__3.CopyToAsync(ctx.Response.OutputStream).GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (_003C_003E1__state = 6);
										_003C_003Eu__1 = awaiter;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
								}
								else
								{
									awaiter = _003C_003Eu__1;
									_003C_003Eu__1 = default(TaskAwaiter);
									num = (_003C_003E1__state = -1);
								}
								awaiter.GetResult();
								ctx.Response.Close();
							}
							finally
							{
								if (num < 0 && _003Cstream_003E5__3 != null)
								{
									((IDisposable)_003Cstream_003E5__3).Dispose();
								}
							}
						}
						finally
						{
							if (num < 0 && _003Cresp_003E5__2 != null)
							{
								((IDisposable)_003Cresp_003E5__2).Dispose();
							}
						}
						_003Cresp_003E5__2 = null;
						_003Cstream_003E5__3 = null;
						goto end_IL_0016;
					case 1:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_05e6;
					case 3:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0605;
					default:
						{
							string text = ctx.Request.Url?.AbsolutePath ?? "/";
							string text2 = ctx.Request.Url?.Query ?? "";
							string text3 = "https://res.17roco.qq.com" + text + text2;
							if (!GuideResourcePolicy.IsPrivateUrl(text3))
							{
								if (!text.Equals("/crossdomain.xml", StringComparison.OrdinalIgnoreCase))
								{
									if (text.Equals("/Global.xml", StringComparison.OrdinalIgnoreCase))
									{
										byte[] globalXml = localCacheProxy.GlobalXml;
										if (globalXml != null)
										{
											awaiter = X7sgE7KLmCp(ctx, globalXml, "text/xml").GetAwaiter();
											if (!awaiter.IsCompleted)
											{
												_003C_003E1__state = 2;
												_003C_003Eu__1 = awaiter;
												_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
												return;
											}
											goto IL_060e;
										}
									}
									if (text.Equals("/res/scene/144/scene.swf", StringComparison.OrdinalIgnoreCase))
									{
										byte[] scene = localCacheProxy.Scene144;
										if (scene != null)
										{
											awaiter = X7sgE7KLmCp(ctx, scene, "application/x-shockwave-flash").GetAwaiter();
											if (!awaiter.IsCompleted)
											{
												_003C_003E1__state = 3;
												_003C_003Eu__1 = awaiter;
												_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
												return;
											}
											goto IL_0605;
										}
									}
									awaiter2 = E6igEV9eMA2.GetAsync(text3, HttpCompletionOption.ResponseHeadersRead).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										_003C_003E1__state = 4;
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_05ef;
								}
								awaiter = X7sgE7KLmCp(ctx, Encoding.UTF8.GetBytes("<?xml version=\"1.0\"?><cross-domain-policy><allow-access-from domain=\"*\"/></cross-domain-policy>"), "text/x-cross-domain-policy").GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									_003C_003E1__state = 1;
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_05e6;
							}
							if (GuideResourceBlocker.TryGetPrivateContent(text3, out var body))
							{
								awaiter = X7sgE7KLmCp(ctx, body, GuideResourcePolicy.IsConfiguration(text3) ? "text/xml" : "application/x-shockwave-flash").GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									_003C_003E1__state = 0;
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								break;
							}
							ctx.Response.StatusCode = 404;
							ctx.Response.ContentLength64 = 0L;
							ctx.Response.Close();
							goto end_IL_0016;
						}
						IL_05e6:
						awaiter.GetResult();
						goto end_IL_0016;
						IL_060e:
						awaiter.GetResult();
						goto end_IL_0016;
						IL_05ef:
						result = awaiter2.GetResult();
						_003Cresp_003E5__2 = result;
						goto case 5;
						IL_0605:
						awaiter.GetResult();
						goto end_IL_0016;
					}
					awaiter.GetResult();
					end_IL_0016:;
				}
				catch
				{
					try
					{
						ctx.Response.StatusCode = 502;
						ctx.Response.Close();
					}
					catch
					{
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

		static HandleAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LoopAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LocalCacheProxy _003C_003E4__this;

		private CallbackScope26_0 _003C_003E8__1;

		public CancellationToken ct;

		private TaskAwaiter<HttpListenerContext> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LocalCacheProxy localCacheProxy = _003C_003E4__this;
			try
			{
				int num2;
				if (num == 0)
				{
					num2 = 4;
					goto IL_004f;
				}
				goto IL_01a6;
				IL_0024:
				HttpListener httpListener = null;
				if (httpListener != null && httpListener.IsListening)
				{
					_003C_003E8__1 = new CallbackScope26_0();
					goto IL_01d3;
				}
				goto end_IL_000f;
				IL_004f:
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 6:
						break;
					case 15:
						try
						{
							TaskAwaiter<HttpListenerContext> awaiter;
							if (num == 0)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter<HttpListenerContext>);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								awaiter = localCacheProxy.ii9gEl8b9jT.GetContextAsync().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									_003C_003E1__state = 0;
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							HttpListenerContext result = awaiter.GetResult();
							_003C_003E8__1.DR20Nh3SMPb = result;
						}
						catch
						{
							goto end_IL_000f;
						}
						goto case 2;
					case 1:
						_003C_003E8__1 = null;
						goto IL_01a6;
					case 2:
					{
						LoopAsyncStateMachine callbackState1 = this;
						Task.Run(() => callbackState1._003C_003E8__1.i0I0NXw9x1d.fgygEFZGuqX(callbackState1._003C_003E8__1.DR20Nh3SMPb), CancellationToken.None);
						goto case 1;
					}
					case 5:
						goto end_IL_000f;
					case 995:
						continue;
					case 0:
						goto IL_01a6;
					default:
						goto IL_01ca;
					case 7:
						goto IL_01d3;
					}
					break;
				}
				goto IL_0024;
				IL_01a6:
				if (!ct.IsCancellationRequested)
				{
					_ = localCacheProxy.ii9gEl8b9jT;
					goto IL_0024;
				}
				goto end_IL_000f;
				IL_01ca:
				num2 = 15;
				goto IL_004f;
				IL_01d3:
				_003C_003E8__1.i0I0NXw9x1d = localCacheProxy;
				goto IL_01ca;
				end_IL_000f:;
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

		static LoopAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct WriteAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public HttpListenerContext ctx;

		public string type;

		public byte[] bytes;

		private ValueTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				ValueTaskAwaiter awaiter;
				if (num != 0)
				{
					ctx.Response.StatusCode = 200;
					ctx.Response.ContentType = type;
					ctx.Response.ContentLength64 = bytes.Length;
					awaiter = ctx.Response.OutputStream.WriteAsync(bytes).GetAwaiter();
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
					_003C_003Eu__1 = default(ValueTaskAwaiter);
					_003C_003E1__state = -1;
				}
				awaiter.GetResult();
				ctx.Response.Close();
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

		static WriteAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient E6igEV9eMA2;

	private HttpListener? ii9gEl8b9jT;

	private CancellationTokenSource? HvMgEI9s2mA;

	public int Port { get; private set; }

	public bool Running => ii9gEl8b9jT?.IsListening ?? false;

	public string BaseUrl => $"http://127.0.0.1:{Port}";

	public string LastError { get; private set; }

	public byte[]? GlobalXml { get; set; }

	public byte[]? Scene144 { get; set; }

	public bool Start(int port = 18788)
	{
		if (Running)
		{
			return true;
		}
		try
		{
			ii9gEl8b9jT = new HttpListener();
			ii9gEl8b9jT.Prefixes.Add($"http://127.0.0.1:{port}/");
			ii9gEl8b9jT.Start();
			Port = port;
			HvMgEI9s2mA = new CancellationTokenSource();
			Task.Run(() => y9OgEifHp5L(HvMgEI9s2mA.Token));
			try
			{
				w9wgEeHyxgQ().Wait(TimeSpan.FromSeconds(8.0));
			}
			catch
			{
			}
			return true;
		}
		catch (Exception ex)
		{
			LastError = ex.Message;
			try
			{
				ii9gEl8b9jT?.Close();
			}
			catch
			{
			}
			ii9gEl8b9jT = null;
			return false;
		}
	}

	[AsyncStateMachine(typeof(BootstrapAsyncStateMachine))]
	private Task w9wgEeHyxgQ()
	{
		BootstrapAsyncStateMachine stateMachine = default(BootstrapAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(LoopAsyncStateMachine))]
	private Task y9OgEifHp5L(CancellationToken P_0)
	{
		LoopAsyncStateMachine stateMachine = default(LoopAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ct = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(HandleAsyncStateMachine))]
	private Task fgygEFZGuqX(HttpListenerContext P_0)
	{
		HandleAsyncStateMachine stateMachine = default(HandleAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ctx = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(WriteAsyncStateMachine))]
	private static Task X7sgE7KLmCp(HttpListenerContext P_0, byte[] P_1, string P_2)
	{
		WriteAsyncStateMachine stateMachine = default(WriteAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.ctx = P_0;
		stateMachine.bytes = P_1;
		stateMachine.type = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Dispose()
	{
		try
		{
			HvMgEI9s2mA?.Cancel();
		}
		catch
		{
		}
		try
		{
			ii9gEl8b9jT?.Stop();
			ii9gEl8b9jT?.Close();
		}
		catch
		{
		}
	}

	public LocalCacheProxy()
	{
		this.LastError = "";
	}

	static LocalCacheProxy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		E6igEV9eMA2 = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = DecompressionMethods.All,
			AllowAutoRedirect = true
		})
		{
			Timeout = TimeSpan.FromSeconds(25.0)
		};
	}

	[CompilerGenerated]
	private Task? rMigEnxT3oW()
	{
		return y9OgEifHp5L(HvMgEI9s2mA.Token);
	}
}
