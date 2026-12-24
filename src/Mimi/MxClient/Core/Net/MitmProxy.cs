using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Resources;

namespace MxClient.Core.Net;

public sealed class MitmProxy : IDisposable
{
	[CompilerGenerated]
	private sealed class CallbackScope41_0
	{
		public TcpClient QkS0Npkb11v;

		public MitmProxy AbB0Nso0mt3;

		static CallbackScope41_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public bool? J3H0NAPW6us;

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public bool? IZB0NfkKcgC;

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct AcceptLoopStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken ct;

		public MitmProxy _003C_003E4__this;

		private CallbackScope41_0 _003C_003E8__1;

		private ValueTaskAwaiter<TcpClient> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MitmProxy mitmProxy = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					goto IL_0161;
				}
				goto IL_0022;
				IL_0161:
				TcpListener sf9gurMCmeQ;
				if (!ct.IsCancellationRequested)
				{
					sf9gurMCmeQ = mitmProxy.sf9gurMCmeQ;
					if (sf9gurMCmeQ != null)
					{
						_003C_003E8__1 = new CallbackScope41_0();
						_003C_003E8__1.AbB0Nso0mt3 = mitmProxy;
						goto IL_0022;
					}
				}
				goto end_IL_000f;
				IL_0022:
				sf9gurMCmeQ = null;
				try
				{
					ValueTaskAwaiter<TcpClient> awaiter;
					if (num != 0)
					{
						awaiter = sf9gurMCmeQ.AcceptTcpClientAsync(ct).GetAwaiter();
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
						_003C_003Eu__1 = default(ValueTaskAwaiter<TcpClient>);
						num = (_003C_003E1__state = -1);
					}
					TcpClient result = awaiter.GetResult();
					_003C_003E8__1.QkS0Npkb11v = result;
				}
				catch
				{
					goto end_IL_000f;
				}
				mitmProxy.lcVguMFW1mv.TryAdd(_003C_003E8__1.QkS0Npkb11v, 0);
				if (!ct.IsCancellationRequested)
				{
					AcceptLoopStateMachine callbackState1 = this;
					Task.Run(() => callbackState1._003C_003E8__1.AbB0Nso0mt3.Slrgub9qYQo(callbackState1._003C_003E8__1.QkS0Npkb11v), CancellationToken.None);
					_003C_003E8__1 = null;
					goto IL_0161;
				}
				mitmProxy.lcVguMFW1mv.TryRemove(_003C_003E8__1.QkS0Npkb11v, out var _);
				_003C_003E8__1.QkS0Npkb11v.Dispose();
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

		static AcceptLoopStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HandleStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public TcpClient client;

		public MitmProxy _003C_003E4__this;

		private TcpClient _003C__003E5__2;

		private SslStream _003Cssl_003E5__3;

		private string _003Cpath_003E5__4;

		private string _003Curl_003E5__5;

		private MorphRule _003Cmorph_003E5__6;

		private HttpResponseMessage _003Cresp_003E5__7;

		private TaskAwaiter _003C_003Eu__1;

		private TaskAwaiter<(string Method, string Path, string Query)?> _003C_003Eu__2;

		private HttpResponseMessage _003Cr2_003E5__8;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__3;

		private TaskAwaiter<byte[]> _003C_003Eu__4;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MitmProxy mitmProxy = _003C_003E4__this;
			try
			{
				if ((uint)num > 15u)
				{
					_003C__003E5__2 = client;
				}
				try
				{
					try
					{
						if ((uint)num > 15u)
						{
							_003Cssl_003E5__3 = new SslStream(client.GetStream(), leaveInnerStreamOpen: false);
						}
						try
						{
							TaskAwaiter<(string, string, string)?> awaiter3;
							TaskAwaiter awaiter2;
							TaskAwaiter<HttpResponseMessage> awaiter;
							(string, string, string)? result;
							string text;
							byte[] body;
							HttpResponseMessage result2;
							switch (num)
							{
							case 8:
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_0e25;
							case 12:
								try
								{
									if (num != 12)
									{
										zZAguupklCx("morph redirect " + _003Cpath_003E5__4 + " -> " + _003Cmorph_003E5__6.RemoteUrl);
										awaiter2 = vKWgugGQZZX(_003Cssl_003E5__3, _003Cmorph_003E5__6.RemoteUrl).GetAwaiter();
										if (!awaiter2.IsCompleted)
										{
											num = (_003C_003E1__state = 12);
											_003C_003Eu__1 = awaiter2;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										}
									}
									else
									{
										awaiter2 = _003C_003Eu__1;
										_003C_003Eu__1 = default(TaskAwaiter);
										num = (_003C_003E1__state = -1);
									}
									awaiter2.GetResult();
									Interlocked.Increment(ref mitmProxy.Served);
								}
								catch
								{
									goto IL_08dc;
								}
								break;
							case 5:
								awaiter = _003C_003Eu__3;
								_003C_003Eu__3 = default(TaskAwaiter<HttpResponseMessage>);
								num = (_003C_003E1__state = -1);
								goto IL_0bb0;
							case 2:
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_094e;
							default:
								awaiter2 = _003Cssl_003E5__3.AuthenticateAsServerAsync(mitmProxy.SY6guLCOuLA, clientCertificateRequired: false, SslProtocols.None, checkCertificateRevocation: false).GetAwaiter();
								if (awaiter2.IsCompleted)
								{
									goto IL_042f;
								}
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							case 0:
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_042f;
							case 10:
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_050d;
							case 3:
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_07e9;
							case 1:
								awaiter3 = _003C_003Eu__2;
								_003C_003Eu__2 = default(TaskAwaiter<(string, string, string)?>);
								num = (_003C_003E1__state = -1);
								goto IL_048b;
							case 4:
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_0a18;
							case 9:
								awaiter2 = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_0e91;
							case 14:
							case 15:
								try
								{
									TaskAwaiter<byte[]> awaiter5;
									if (num != 14)
									{
										if (num == 15)
										{
											awaiter2 = _003C_003Eu__1;
											_003C_003Eu__1 = default(TaskAwaiter);
											num = (_003C_003E1__state = -1);
											goto IL_0795;
										}
										awaiter5 = _003Cresp_003E5__7.Content.ReadAsByteArrayAsync().GetAwaiter();
										if (!awaiter5.IsCompleted)
										{
											num = (_003C_003E1__state = 14);
											_003C_003Eu__4 = awaiter5;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
											return;
										}
									}
									else
									{
										awaiter5 = _003C_003Eu__4;
										_003C_003Eu__4 = default(TaskAwaiter<byte[]>);
										num = (_003C_003E1__state = -1);
									}
									byte[] result4 = awaiter5.GetResult();
									string p_2 = _003Cresp_003E5__7.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
									awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, (int)_003Cresp_003E5__7.StatusCode, _003Cresp_003E5__7.ReasonPhrase ?? "OK", result4, p_2).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 15);
										_003C_003Eu__1 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_0795;
									IL_0795:
									awaiter2.GetResult();
									Interlocked.Increment(ref mitmProxy.Proxied);
								}
								finally
								{
									if (num < 0 && _003Cresp_003E5__7 != null)
									{
										((IDisposable)_003Cresp_003E5__7).Dispose();
									}
								}
								goto IL_10c9;
							case 11:
								try
								{
									if (num == 11)
									{
										awaiter2 = _003C_003Eu__1;
										_003C_003Eu__1 = default(TaskAwaiter);
										num = (_003C_003E1__state = -1);
									}
									else
									{
										byte[] p_ = File.ReadAllBytes(_003Cmorph_003E5__6.LocalPath);
										zZAguupklCx("morph local " + _003Cpath_003E5__4);
										awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, 200, "OK", p_, MorphRuleSet.MimeOfPath(_003Cmorph_003E5__6.LocalPath)).GetAwaiter();
										if (!awaiter2.IsCompleted)
										{
											num = (_003C_003E1__state = 11);
											_003C_003Eu__1 = awaiter2;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										}
									}
									awaiter2.GetResult();
									Interlocked.Increment(ref mitmProxy.Served);
								}
								catch
								{
									goto IL_091b;
								}
								break;
							case 6:
							case 7:
								try
								{
									TaskAwaiter<byte[]> awaiter4;
									if (num == 6)
									{
										awaiter4 = _003C_003Eu__4;
										_003C_003Eu__4 = default(TaskAwaiter<byte[]>);
										num = (_003C_003E1__state = -1);
									}
									else
									{
										if (num == 7)
										{
											awaiter2 = _003C_003Eu__1;
											_003C_003Eu__1 = default(TaskAwaiter);
											num = (_003C_003E1__state = -1);
											goto IL_0d1f;
										}
										awaiter4 = _003Cr2_003E5__8.Content.ReadAsByteArrayAsync().GetAwaiter();
										if (!awaiter4.IsCompleted)
										{
											num = (_003C_003E1__state = 6);
											_003C_003Eu__4 = awaiter4;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
											return;
										}
									}
									byte[] result3 = awaiter4.GetResult();
									awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, (int)_003Cr2_003E5__8.StatusCode, _003Cr2_003E5__8.ReasonPhrase ?? "OK", result3, _003Cr2_003E5__8.Content.Headers.ContentType?.ToString() ?? "application/octet-stream").GetAwaiter();
									if (awaiter2.IsCompleted)
									{
										goto IL_0d1f;
									}
									num = (_003C_003E1__state = 7);
									_003C_003Eu__1 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
									IL_0d1f:
									awaiter2.GetResult();
									Interlocked.Increment(ref mitmProxy.Proxied);
								}
								finally
								{
									if (num < 0 && _003Cr2_003E5__8 != null)
									{
										((IDisposable)_003Cr2_003E5__8).Dispose();
									}
								}
								break;
							case 13:
								{
									awaiter = _003C_003Eu__3;
									_003C_003Eu__3 = default(TaskAwaiter<HttpResponseMessage>);
									num = (_003C_003E1__state = -1);
									goto IL_0996;
								}
								IL_042f:
								awaiter2.GetResult();
								awaiter3 = viXguyyH8BD(_003Cssl_003E5__3).GetAwaiter();
								if (awaiter3.IsCompleted)
								{
									goto IL_048b;
								}
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
								IL_048b:
								result = awaiter3.GetResult();
								if (!result.HasValue)
								{
									break;
								}
								Interlocked.Increment(ref mitmProxy.Hits);
								_003Cpath_003E5__4 = result.Value.Item2;
								zZAguupklCx("req " + result.Value.Item1 + " " + _003Cpath_003E5__4 + result.Value.Item3);
								VerConfig.LearnStamp(result.Value.Item3);
								text = "https://res.17roco.qq.com" + _003Cpath_003E5__4 + result.Value.Item3;
								if (!GuideResourcePolicy.IsPrivateUrl(text))
								{
									if (mitmProxy.BlockNews && _003Cpath_003E5__4.StartsWith("/activity/1824/", StringComparison.OrdinalIgnoreCase))
									{
										zZAguupklCx("block news " + _003Cpath_003E5__4);
										awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, 404, "Not Found", Array.Empty<byte>(), "text/plain").GetAwaiter();
										if (awaiter2.IsCompleted)
										{
											goto IL_0a18;
										}
										num = (_003C_003E1__state = 4);
										_003C_003Eu__1 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									if (mitmProxy.SourceScene != 0 && _003Cpath_003E5__4.StartsWith("/res/scene/144/", StringComparison.OrdinalIgnoreCase))
									{
										string text2 = ((mitmProxy.SourceVer <= 1) ? mitmProxy.SourceScene.ToString() : (mitmProxy.SourceScene + "." + mitmProxy.SourceVer));
										string text3 = text2;
										string text4 = text3;
										string text5 = _003Cpath_003E5__4;
										int length = "/res/scene/144/".Length;
										string text6 = "/res/scene/" + text4 + "/" + text5.Substring(length, text5.Length - length);
										zZAguupklCx("144 -> " + mitmProxy.SourceScene + "  " + text6);
										string requestUri = "https://res.17roco.qq.com" + text6 + result.Value.Item3;
										awaiter = XVIguxGdn90.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead).GetAwaiter();
										if (awaiter.IsCompleted)
										{
											goto IL_0bb0;
										}
										num = (_003C_003E1__state = 5);
										_003C_003Eu__3 = awaiter;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									if (_003Cpath_003E5__4.StartsWith("/res/scene/144/scene.swf", StringComparison.OrdinalIgnoreCase))
									{
										byte[] scene = mitmProxy.Scene144;
										if (scene != null)
										{
											awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, 200, "OK", scene, "application/x-shockwave-flash").GetAwaiter();
											if (!awaiter2.IsCompleted)
											{
												num = (_003C_003E1__state = 8);
												_003C_003Eu__1 = awaiter2;
												_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
												return;
											}
											goto IL_0e25;
										}
										awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, 404, "Not Found", Array.Empty<byte>(), "text/plain").GetAwaiter();
										if (awaiter2.IsCompleted)
										{
											goto IL_0e91;
										}
										num = (_003C_003E1__state = 9);
										_003C_003Eu__1 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									_003Curl_003E5__5 = "https://res.17roco.qq.com" + _003Cpath_003E5__4 + result.Value.Item3;
									if (!GuideResourcePolicy.IsSharedGuideUrl(_003Curl_003E5__5))
									{
										_003Cmorph_003E5__6 = MorphRuleSet.Current.Match(_003Curl_003E5__5);
										if (_003Cmorph_003E5__6 != null)
										{
											try
											{
												ResourceReplacementManager.Mm1gujPMhfm($"mitm hit {_003Cpath_003E5__4}{result.Value.Item3} mode={_003Cmorph_003E5__6.Mode}");
											}
											catch
											{
											}
											if (_003Cmorph_003E5__6.Mode == "block")
											{
												zZAguupklCx("morph block " + _003Cpath_003E5__4);
												awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, 404, "Not Found", Array.Empty<byte>(), "text/plain").GetAwaiter();
												if (!awaiter2.IsCompleted)
												{
													num = (_003C_003E1__state = 10);
													_003C_003Eu__1 = awaiter2;
													_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
													return;
												}
												goto IL_050d;
											}
											if (!(_003Cmorph_003E5__6.Mode == "local"))
											{
												goto IL_091b;
											}
											goto case 11;
										}
									}
									goto IL_08dc;
								}
								if (GuideResourceBlocker.TryGetPrivateContent(text, out body))
								{
									awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, 200, "OK", body, GuideResourcePolicy.IsConfiguration(_003Cpath_003E5__4) ? "text/xml" : MorphRuleSet.MimeOfPath(_003Cpath_003E5__4)).GetAwaiter();
									if (awaiter2.IsCompleted)
									{
										goto IL_094e;
									}
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								awaiter2 = eR7guHNBFZh(_003Cssl_003E5__3, 404, "Not Found", Array.Empty<byte>(), "text/plain").GetAwaiter();
								if (awaiter2.IsCompleted)
								{
									goto IL_07e9;
								}
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
								IL_094e:
								awaiter2.GetResult();
								goto IL_0957;
								IL_050d:
								awaiter2.GetResult();
								Interlocked.Increment(ref mitmProxy.Served);
								break;
								IL_0bb0:
								result2 = awaiter.GetResult();
								_003Cr2_003E5__8 = result2;
								goto case 6;
								IL_0957:
								Interlocked.Increment(ref mitmProxy.Served);
								break;
								IL_0a18:
								awaiter2.GetResult();
								Interlocked.Increment(ref mitmProxy.Served);
								break;
								IL_07e9:
								awaiter2.GetResult();
								goto IL_0957;
								IL_091b:
								if (_003Cmorph_003E5__6.Mode == "remote")
								{
									goto case 12;
								}
								goto IL_08dc;
								IL_08dc:
								awaiter = XVIguxGdn90.GetAsync(_003Curl_003E5__5, HttpCompletionOption.ResponseHeadersRead).GetAwaiter();
								if (awaiter.IsCompleted)
								{
									goto IL_0996;
								}
								num = (_003C_003E1__state = 13);
								_003C_003Eu__3 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
								IL_0e91:
								awaiter2.GetResult();
								Interlocked.Increment(ref mitmProxy.Served);
								break;
								IL_0996:
								result2 = awaiter.GetResult();
								_003Cresp_003E5__7 = result2;
								goto case 14;
								IL_0e25:
								awaiter2.GetResult();
								Interlocked.Increment(ref mitmProxy.Served);
								break;
							}
						}
						finally
						{
							if (num < 0 && _003Cssl_003E5__3 != null)
							{
								((IDisposable)_003Cssl_003E5__3).Dispose();
							}
						}
						goto end_IL_0070;
						IL_10c9:
						_003Cssl_003E5__3 = null;
						_003Cpath_003E5__4 = null;
						_003Curl_003E5__5 = null;
						_003Cmorph_003E5__6 = null;
						_003Cresp_003E5__7 = null;
						end_IL_0070:;
					}
					catch (Exception ex)
					{
						Interlocked.Increment(ref mitmProxy.Failed);
						if (mitmProxy.Failed < 5)
						{
							zZAguupklCx("handle: " + ex.Message);
						}
					}
					finally
					{
						if (num < 0)
						{
							mitmProxy.lcVguMFW1mv.TryRemove(client, out var _);
						}
					}
				}
				finally
				{
					if (num < 0 && _003C__003E5__2 != null)
					{
						((IDisposable)_003C__003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C__003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C__003E5__2 = null;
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

		static HandleStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReadRequestAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(string Method, string Path, string Query)?> _003C_003Et__builder;

		public Stream s;

		private List<byte> _003Cbuf_003E5__2;

		private byte[] _003Cone_003E5__3;

		private TaskAwaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(string, string, string)? result;
			try
			{
				TaskAwaiter<int> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<int>);
					_003C_003E1__state = -1;
					goto IL_0057;
				}
				_003Cbuf_003E5__2 = new List<byte>(1024);
				_003Cone_003E5__3 = new byte[1];
				goto IL_01c1;
				IL_01c1:
				if (_003Cbuf_003E5__2.Count < 16384)
				{
					awaiter = s.ReadAsync(_003Cone_003E5__3, 0, 1).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0057;
				}
				goto IL_0100;
				IL_0100:
				string[] array = Encoding.ASCII.GetString(_003Cbuf_003E5__2.ToArray()).Split("\r\n")[0].Split(' ');
				if (array.Length < 2)
				{
					result = null;
				}
				else
				{
					string text = array[1];
					int num2 = text.IndexOf('?');
					(string, string, string) value;
					if (num2 >= 0)
					{
						string item = array[0];
						string item2 = text.Substring(0, num2);
						string text2 = text;
						int num3 = num2;
						value = (item, item2, text2.Substring(num3, text2.Length - num3));
					}
					else
					{
						value = (array[0], text, "");
					}
					result = value;
				}
				goto end_IL_0008;
				IL_0057:
				if (awaiter.GetResult() > 0)
				{
					_003Cbuf_003E5__2.Add(_003Cone_003E5__3[0]);
					int count = _003Cbuf_003E5__2.Count;
					if (count >= 4 && _003Cbuf_003E5__2[count - 4] == 13 && _003Cbuf_003E5__2[count - 3] == 10 && _003Cbuf_003E5__2[count - 2] == 13 && _003Cbuf_003E5__2[count - 1] == 10)
					{
						goto IL_0100;
					}
					goto IL_01c1;
				}
				result = null;
				end_IL_0008:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbuf_003E5__2 = null;
				_003Cone_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbuf_003E5__2 = null;
			_003Cone_003E5__3 = null;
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

		static ReadRequestAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ResolveAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IPAddress> _003C_003Et__builder;

		public string host;

		public CancellationToken ct;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			IPAddress result;
			try
			{
				TaskAwaiter<string> awaiter;
				if (num != 0)
				{
					Dictionary<string, (IPAddress, long)> mnQgucpEbrh = MitmProxy.mnQgucpEbrh;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(mnQgucpEbrh, ref lockTaken);
						if (!MitmProxy.mnQgucpEbrh.TryGetValue(host, out var value) || value.Item2 <= Environment.TickCount64)
						{
							goto end_IL_0057;
						}
						(result, _) = value;
						goto end_IL_0009;
						end_IL_0057:;
					}
					finally
					{
						if (num < 0 && lockTaken)
						{
							Monitor.Exit(mnQgucpEbrh);
						}
					}
					awaiter = s9IguSiNTgq.GetStringAsync("https://223.5.5.5/resolve?name=" + Uri.EscapeDataString(host) + "&type=A", ct).GetAwaiter();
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
					_003C_003Eu__1 = default(TaskAwaiter<string>);
					num = (_003C_003E1__state = -1);
				}
				JsonDocument.Parse(awaiter.GetResult());
				JsonDocument jsonDocument = null;
				try
				{
					if (jsonDocument.RootElement.TryGetProperty("Answer", out var value2))
					{
						JsonElement.ArrayEnumerator enumerator = value2.EnumerateArray().GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								if (!IPAddress.TryParse(enumerator.Current.GetProperty("data").GetString(), out IPAddress address) || address.AddressFamily != AddressFamily.InterNetwork)
								{
									continue;
								}
								Dictionary<string, (IPAddress, long)> mnQgucpEbrh2 = MitmProxy.mnQgucpEbrh;
								bool lockTaken2 = false;
								try
								{
									Monitor.Enter(mnQgucpEbrh2, ref lockTaken2);
									MitmProxy.mnQgucpEbrh[host] = (address, Environment.TickCount64 + 60000);
								}
								finally
								{
									if (num < 0 && lockTaken2)
									{
										Monitor.Exit(mnQgucpEbrh2);
									}
								}
								result = address;
								goto end_IL_0138;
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
					throw new IOException("DoH 解析失败: " + host);
					end_IL_0138:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)jsonDocument)?.Dispose();
					}
				}
				end_IL_0009:;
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

		static ResolveAsyncStateMachine()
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

		public int code;

		public string reason;

		public string type;

		public byte[] body;

		public Stream s;

		private ValueTaskAwaiter _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				ValueTaskAwaiter awaiter2;
				TaskAwaiter awaiter;
				switch (num)
				{
				default:
				{
					string text = $"HTTP/1.1 {code} {reason}\r\nContent-Type: {type}\r\nContent-Length: {body.Length}\r\n" + "Cache-Control: no-store, no-cache, must-revalidate\r\nPragma: no-cache\r\nExpires: 0\r\nConnection: close\r\n\r\n";
					byte[] bytes = Encoding.ASCII.GetBytes(text);
					awaiter2 = s.WriteAsync(bytes).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_01a4;
				}
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(ValueTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_01a4;
				case 1:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(ValueTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_0273;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter);
						_003C_003E1__state = -1;
						break;
					}
					IL_0225:
					awaiter = s.FlushAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 2;
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
					IL_01a4:
					awaiter2.GetResult();
					if (body.Length == 0)
					{
						goto IL_0225;
					}
					awaiter2 = s.WriteAsync(body).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						_003C_003E1__state = 1;
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0273;
					IL_0273:
					awaiter2.GetResult();
					goto IL_0225;
				}
				awaiter.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct WriteRedirectAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string location;

		public Stream s;

		private ValueTaskAwaiter _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				TaskAwaiter awaiter;
				ValueTaskAwaiter awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0153;
					}
					string text = "HTTP/1.1 302 Found\r\nLocation: " + location + "\r\nContent-Length: 0\r\nCache-Control: no-store, no-cache, must-revalidate\r\nConnection: close\r\n\r\n";
					byte[] bytes = Encoding.ASCII.GetBytes(text);
					awaiter2 = s.WriteAsync(bytes).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default(ValueTaskAwaiter);
					_003C_003E1__state = -1;
				}
				awaiter2.GetResult();
				awaiter = s.FlushAsync().GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_0153;
				IL_0153:
				awaiter.GetResult();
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

		static WriteRedirectAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct ConnectSocketAsyncStateMachine : IAsyncStateMachine
	{
		public int dNdKOYPjjpg;

		public AsyncValueTaskMethodBuilder<Stream> r4mKO4EKW1h;

		public SocketsHttpConnectionContext abkKOepuA1V;

		public CancellationToken xFRKOiDpcTc;

		private Socket zyOKOF7Gw5R;

		private TaskAwaiter<IPAddress> m6jKO70CQo1;

		private ValueTaskAwaiter FyJKOnQAfaB;

		private void MoveNext()
		{
			int num = dNdKOYPjjpg;
			Stream result2;
			try
			{
				ValueTaskAwaiter awaiter;
				TaskAwaiter<IPAddress> awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = FyJKOnQAfaB;
						FyJKOnQAfaB = default(ValueTaskAwaiter);
						dNdKOYPjjpg = -1;
						goto IL_012f;
					}
					awaiter2 = E4kguEL4T3o(abkKOepuA1V.DnsEndPoint.Host, xFRKOiDpcTc).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						dNdKOYPjjpg = 0;
						m6jKO70CQo1 = awaiter2;
						r4mKO4EKW1h.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = m6jKO70CQo1;
					m6jKO70CQo1 = default(TaskAwaiter<IPAddress>);
					dNdKOYPjjpg = -1;
				}
				IPAddress result = awaiter2.GetResult();
				zyOKOF7Gw5R = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				awaiter = zyOKOF7Gw5R.ConnectAsync(new IPEndPoint(result, abkKOepuA1V.DnsEndPoint.Port), xFRKOiDpcTc).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					dNdKOYPjjpg = 1;
					FyJKOnQAfaB = awaiter;
					r4mKO4EKW1h.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_012f;
				IL_012f:
				awaiter.GetResult();
				result2 = new NetworkStream(zyOKOF7Gw5R, ownsSocket: true);
			}
			catch (Exception exception)
			{
				dNdKOYPjjpg = -2;
				zyOKOF7Gw5R = null;
				r4mKO4EKW1h.SetException(exception);
				return;
			}
			dNdKOYPjjpg = -2;
			zyOKOF7Gw5R = null;
			r4mKO4EKW1h.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine P_0)
		{
			r4mKO4EKW1h.SetStateMachine(P_0);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
		{
			SetStateMachine(P_0);
		}

		static ConnectSocketAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly object j0lgu6XxJ0j;

	private static readonly Dictionary<MitmProxy, bool> AlWguoKup1O;

	private readonly ConcurrentDictionary<TcpClient, byte> lcVguMFW1mv;

	private static readonly HttpClient s9IguSiNTgq;

	private static readonly HttpClient XVIguxGdn90;

	private static readonly Dictionary<string, (IPAddress, long)> mnQgucpEbrh;

	private TcpListener? sf9gurMCmeQ;

	private CancellationTokenSource? SApgu59n9QU;

	private X509Certificate2? SY6guLCOuLA;

	public int Port { get; private set; }

	public bool Running => sf9gurMCmeQ != null;

	public string LastError { get; private set; }

	public long Hits;

	public long Proxied;

	public long Served;

	public long Failed;

	public byte[]? Scene144 { get; set; }

	public bool BlockNews { get; set; }

	public ushort SourceScene { get; set; }

	public int SourceVer { get; set; }

	public bool Start(string pfxPath, string password, int port = 443, bool compatibility = false)
	{
		bool result;
		try
		{
			SY6guLCOuLA = new X509Certificate2(pfxPath, password);
			sf9gurMCmeQ = new TcpListener(IPAddress.Loopback, port);
			sf9gurMCmeQ.Start();
			Port = port;
			SApgu59n9QU = new CancellationTokenSource();
			lock (j0lgu6XxJ0j)
			{
				AlWguoKup1O[this] = compatibility;
			}
			Task.Run(() => X2agEzmwZeH(SApgu59n9QU.Token));
			zZAguupklCx("listen 127.0.0.1:" + port);
			result = true;
		}
		catch (Exception ex)
		{
			LastError = ex.Message;
			zZAguupklCx("start fail: " + ex.Message);
			try
			{
				sf9gurMCmeQ?.Stop();
			}
			catch
			{
			}
			sf9gurMCmeQ = null;
			result = false;
		}
		return result;
	}

	[AsyncStateMachine(typeof(AcceptLoopStateMachine))]
	private Task X2agEzmwZeH(CancellationToken P_0)
	{
		AcceptLoopStateMachine stateMachine = default(AcceptLoopStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ct = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(HandleStateMachine))]
	private Task Slrgub9qYQo(TcpClient P_0)
	{
		HandleStateMachine stateMachine = default(HandleStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.client = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ReadRequestAsyncStateMachine))]
	private static Task<(string, string, string)?> viXguyyH8BD(Stream P_0)
	{
		ReadRequestAsyncStateMachine stateMachine = default(ReadRequestAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(string, string, string)?>.Create();
		stateMachine.s = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(WriteRedirectAsyncStateMachine))]
	private static Task vKWgugGQZZX(Stream P_0, string P_1)
	{
		WriteRedirectAsyncStateMachine stateMachine = default(WriteRedirectAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.s = P_0;
		stateMachine.location = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(WriteAsyncStateMachine))]
	private static Task eR7guHNBFZh(Stream P_0, int P_1, string P_2, byte[] P_3, string P_4)
	{
		WriteAsyncStateMachine stateMachine = default(WriteAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.s = P_0;
		stateMachine.code = P_1;
		stateMachine.reason = P_2;
		stateMachine.body = P_3;
		stateMachine.type = P_4;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static HttpClient VlXgu0ZIUAt()
	{
		return new HttpClient(new SocketsHttpHandler
		{
			ConnectCallback = [AsyncStateMachine(typeof(ConnectSocketAsyncStateMachine))] (SocketsHttpConnectionContext ctx, CancellationToken ct) =>
			{
				ConnectSocketAsyncStateMachine stateMachine = default(ConnectSocketAsyncStateMachine);
				stateMachine.r4mKO4EKW1h = AsyncValueTaskMethodBuilder<Stream>.Create();
				stateMachine.abkKOepuA1V = ctx;
				stateMachine.xFRKOiDpcTc = ct;
				stateMachine.dNdKOYPjjpg = -1;
				stateMachine.r4mKO4EKW1h.Start(ref stateMachine);
				return stateMachine.r4mKO4EKW1h.Task;
			}
		})
		{
			Timeout = TimeSpan.FromSeconds(25.0)
		};
	}

	[AsyncStateMachine(typeof(ResolveAsyncStateMachine))]
	private static Task<IPAddress> E4kguEL4T3o(string P_0, CancellationToken P_1)
	{
		ResolveAsyncStateMachine stateMachine = default(ResolveAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<IPAddress>.Create();
		stateMachine.host = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static void zZAguupklCx(string P_0)
	{
		try
		{
			string text = Path.Combine(Path.GetTempPath(), "mx_mitm.log");
			FileInfo fileInfo = new FileInfo(text);
			if (!fileInfo.Exists || fileInfo.Length <= 2097152)
			{
				File.AppendAllText(text, DateTime.Now.ToString("HH:mm:ss.fff ") + P_0 + Environment.NewLine);
			}
		}
		catch
		{
		}
	}

	public static void Note(string line)
	{
		zZAguupklCx(line);
	}

	public void Dispose()
	{
		try
		{
			SApgu59n9QU?.Cancel();
		}
		catch
		{
		}
		try
		{
			sf9gurMCmeQ?.Stop();
		}
		catch
		{
		}
		sf9gurMCmeQ = null;
		foreach (TcpClient key in lcVguMFW1mv.Keys)
		{
			try
			{
				key.Dispose();
			}
			catch
			{
			}
		}
		lock (j0lgu6XxJ0j)
		{
			AlWguoKup1O.Remove(this);
		}
	}

	public static int OwnedRunningCount(bool? compatibility = null)
	{
		CallbackScope51_0 CS_0024_003C_003E8__locals3 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals3.J3H0NAPW6us = compatibility;
		lock (j0lgu6XxJ0j)
		{
			return AlWguoKup1O.Count((KeyValuePair<MitmProxy, bool> x) => x.Key.Running && (!CS_0024_003C_003E8__locals3.J3H0NAPW6us.HasValue || x.Value == CS_0024_003C_003E8__locals3.J3H0NAPW6us.Value));
		}
	}

	public static void StopAllOwned(bool? compatibility = null)
	{
		CallbackScope52_0 CS_0024_003C_003E8__locals3 = new CallbackScope52_0();
		CS_0024_003C_003E8__locals3.IZB0NfkKcgC = compatibility;
		MitmProxy[] array;
		lock (j0lgu6XxJ0j)
		{
			array = AlWguoKup1O.Where((KeyValuePair<MitmProxy, bool> x) => !CS_0024_003C_003E8__locals3.IZB0NfkKcgC.HasValue || x.Value == CS_0024_003C_003E8__locals3.IZB0NfkKcgC.Value).Select(delegate(KeyValuePair<MitmProxy, bool> x)
			{
				KeyValuePair<MitmProxy, bool> keyValuePair = x;
				return keyValuePair.Key;
			}).ToArray();
		}
		MitmProxy[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].Dispose();
		}
	}

	public MitmProxy()
	{
		lcVguMFW1mv = new ConcurrentDictionary<TcpClient, byte>();
		this.LastError = "";
		this.SourceVer = 1;
	}

	static MitmProxy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		j0lgu6XxJ0j = new object();
		AlWguoKup1O = new Dictionary<MitmProxy, bool>();
		s9IguSiNTgq = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(6.0)
		};
		XVIguxGdn90 = VlXgu0ZIUAt();
		mnQgucpEbrh = new Dictionary<string, (IPAddress, long)>();
	}

	[CompilerGenerated]
	private Task? oYkguKOAIAw()
	{
		return X2agEzmwZeH(SApgu59n9QU.Token);
	}
}
