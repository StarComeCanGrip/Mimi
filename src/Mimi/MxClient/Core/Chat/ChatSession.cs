using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Server;
using MxClient.Core.Server.Recovered;

namespace MxClient.Core.Chat;

internal sealed class ChatSession : IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PollOnceAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public ChatSession _003C_003E4__this;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<ChatPollReply>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			long num = 0L;
			bool result = false;
			int num2 = _003C_003E1__state;
			ChatSession chatSession = _003C_003E4__this;
			try
			{
				if (num2 == 0)
				{
					goto IL_00a7;
				}
				object fuoHaKXRMDJ = chatSession.fuoHaKXRMDJ;
				bool lockTaken = false;
				try
				{
					Monitor.Enter(fuoHaKXRMDJ, ref lockTaken);
					num = chatSession.hiJHaMiSEks;
				}
				finally
				{
					if (num2 < 0 && lockTaken)
					{
						Monitor.Exit(fuoHaKXRMDJ);
					}
				}
				if (num > 0)
				{
					goto IL_00a7;
				}
				result = false;
				goto end_IL_0034;
				IL_00a7:
				try
				{
					ConfiguredTaskAwaitable<ChatPollReply>.ConfiguredTaskAwaiter awaiter;
					if (num2 != 0)
					{
						long p_ = Interlocked.Read(in chatSession.GMkHaobFtpf);
						awaiter = ChatApiClient.lSEyNfoqdWw(num, chatSession.wAbHaH65Eq4, p_, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ChatPollReply>.ConfiguredTaskAwaiter);
						num2 = (_003C_003E1__state = -1);
					}
					ChatPollReply result2 = awaiter.GetResult();
					if (result2.Messages.Length != 0)
					{
						fuoHaKXRMDJ = chatSession.fuoHaKXRMDJ;
						lockTaken = false;
						try
						{
							Monitor.Enter(fuoHaKXRMDJ, ref lockTaken);
							ChatWireLine[] messages = result2.Messages;
							ChatWireLine[] array = messages;
							foreach (ChatWireLine chatWireLine in array)
							{
								if (chatWireLine.Id > chatSession.GMkHaobFtpf)
								{
									chatSession.GMkHaobFtpf = Math.Max(chatSession.GMkHaobFtpf, chatWireLine.Id);
									chatSession.Gc6HaPQVhjS.Add(new ChatLine(chatWireLine.Id, chatWireLine.Mine, chatWireLine.Body, chatWireLine.At));
								}
							}
						}
						finally
						{
							if (num2 < 0 && lockTaken)
							{
								Monitor.Exit(fuoHaKXRMDJ);
							}
						}
						chatSession.qIkHnXG5puS();
					}
					if (result2.Closed)
					{
						fuoHaKXRMDJ = chatSession.fuoHaKXRMDJ;
						lockTaken = false;
						try
						{
							Monitor.Enter(fuoHaKXRMDJ, ref lockTaken);
							if (result2.Messages.Length == 0)
							{
								chatSession.hiJHaMiSEks = 0L;
								chatSession.AXJHaxdCKtl = false;
								chatSession.DZJHaSPy6Oa = "对局已结束，聊天关闭";
								goto IL_0168;
							}
							if (!chatSession.xmfHarea4Vs && chatSession.KxPHa6Wl8py.CurrentCount == 0)
							{
								chatSession.KxPHa6Wl8py.Release();
							}
							result = true;
						}
						finally
						{
							if (num2 < 0 && lockTaken)
							{
								Monitor.Exit(fuoHaKXRMDJ);
							}
						}
					}
					else
					{
						result = true;
					}
					goto end_IL_00a7;
					IL_0168:
					chatSession.qIkHnXG5puS();
					result = true;
					end_IL_00a7:;
				}
				catch (OperationCanceledException) when (ct.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception)
				{
					result = false;
				}
				end_IL_0034:;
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

		static PollOnceAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PumpAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ChatSession _003C_003E4__this;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ChatSession chatSession = _003C_003E4__this;
			try
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter;
				object fuoHaKXRMDJ;
				bool flag;
				switch (num)
				{
				default:
					if (!ct.IsCancellationRequested && chatSession.I8XHnTu6xuu())
					{
						goto case 0;
					}
					break;
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				case 2:
					try
					{
						ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
						if (num == 2)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						else
						{
							awaiter2 = Task.Delay(1000, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								_003C_003E1__state = 2;
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						awaiter2.GetResult();
					}
					catch (OperationCanceledException)
					{
						break;
					}
					flag = !chatSession.NFlHaOZshrk;
					if (flag)
					{
						goto IL_01d9;
					}
					awaiter = chatSession.VY0HnCXAusT(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (awaiter.IsCompleted)
					{
						goto IL_01ce;
					}
					_003C_003E1__state = 3;
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				case 3:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_01ce;
				case 0:
					{
						try
						{
							if (num != 0)
							{
								awaiter = chatSession.KxPHa6Wl8py.WaitAsync(4000, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
								_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							awaiter.GetResult();
						}
						catch (OperationCanceledException)
						{
							break;
						}
						if (!chatSession.NFlHaOZshrk)
						{
							goto default;
						}
						awaiter = chatSession.VY0HnCXAusT(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_009e;
						}
						_003C_003E1__state = 1;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					IL_009e:
					if (!awaiter.GetResult())
					{
						goto case 2;
					}
					goto default;
					IL_01d9:
					if (flag)
					{
						goto default;
					}
					fuoHaKXRMDJ = chatSession.fuoHaKXRMDJ;
					flag = false;
					try
					{
						Monitor.Enter(fuoHaKXRMDJ, ref flag);
						chatSession.DZJHaSPy6Oa = "网络断了，聊天已停止（不影响对局）";
						chatSession.hj1HacJNGGb = true;
						chatSession.AXJHaxdCKtl = false;
					}
					finally
					{
						if (num < 0 && flag)
						{
							Monitor.Exit(fuoHaKXRMDJ);
						}
					}
					chatSession.qIkHnXG5puS();
					break;
					IL_01ce:
					flag = awaiter.GetResult();
					goto IL_01d9;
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

		static PumpAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SendAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public string text;

		public ChatSession _003C_003E4__this;

		private ConfiguredTaskAwaitable<long>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			long num = 0L;
			string text = null;
			int num2 = _003C_003E1__state;
			ChatSession chatSession = _003C_003E4__this;
			string result;
			try
			{
				if (num2 == 0)
				{
					goto IL_0125;
				}
				text = ChatPrivacyPolicy.hXeHnPchgg2(this.text);
				num = 0L;
				if (text == null)
				{
					result = "不能发送空白消息";
				}
				else if (ChatProfanityFilter.ymlPcRmggJ(text))
				{
					result = "消息含有辱骂或违禁词，请修改后再发送";
				}
				else
				{
					object fuoHaKXRMDJ = chatSession.fuoHaKXRMDJ;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(fuoHaKXRMDJ, ref lockTaken);
						if (!chatSession.hj1HacJNGGb)
						{
							num = chatSession.hiJHaMiSEks;
							goto IL_00cd;
						}
						result = chatSession.DZJHaSPy6Oa;
					}
					finally
					{
						if (num2 < 0 && lockTaken)
						{
							Monitor.Exit(fuoHaKXRMDJ);
						}
					}
				}
				goto end_IL_0017;
				IL_0125:
				try
				{
					ConfiguredTaskAwaitable<long>.ConfiguredTaskAwaiter awaiter;
					if (num2 != 0)
					{
						awaiter = ChatApiClient.MRyyN1QJSBv(num, chatSession.wAbHaH65Eq4, text, chatSession.iliHau4vc4e.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<long>.ConfiguredTaskAwaiter);
						num2 = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					object fuoHaKXRMDJ2 = chatSession.fuoHaKXRMDJ;
					bool lockTaken2 = false;
					try
					{
						Monitor.Enter(fuoHaKXRMDJ2, ref lockTaken2);
						if (!chatSession.xmfHarea4Vs && chatSession.KxPHa6Wl8py.CurrentCount == 0)
						{
							chatSession.KxPHa6Wl8py.Release();
						}
					}
					finally
					{
						if (num2 < 0 && lockTaken2)
						{
							Monitor.Exit(fuoHaKXRMDJ2);
						}
					}
					result = null;
				}
				catch (ChatApiException ex)
				{
					result = ex.FLLyN2MwwMa() switch
					{
						"RATE_LIMITED" => "服务端限速：每分钟最多 " + 10 + " 条", 
						"BLOCKED_TEXT" => "消息含有辱骂或违禁词，请修改后再发送", 
						"ROOM_CLOSED" => "房间已关闭", 
						_ => "发送失败（" + ex.FLLyN2MwwMa() + "）", 
					};
				}
				catch (OperationCanceledException)
				{
					result = "已离开对局，消息没发出去";
				}
				catch (Exception)
				{
					result = "发送失败（网络）";
				}
				goto end_IL_0017;
				IL_00cd:
				if (num > 0)
				{
					if (chatSession.K5vHaGhoRhs.UbJHnMUa9uj(Environment.TickCount64))
					{
						goto IL_0125;
					}
					result = "每分钟最多 " + 10 + " 条，稍等一下";
				}
				else
				{
					result = "聊天还没连上";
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

		static SendAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct StartAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public ChatSession _003C_003E4__this;

		private ConfiguredTaskAwaitable<ChatJoinReply>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ChatSession chatSession = _003C_003E4__this;
			bool result = false;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<ChatJoinReply>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ChatJoinReply>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter = ChatApiClient.N5DyNAe6goK(chatSession.wAbHaH65Eq4, chatSession.gtqHa09Aqg5, chatSession.BQ4HaEAUQpc, chatSession.iliHau4vc4e.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					ChatJoinReply result2 = awaiter.GetResult();
					object fuoHaKXRMDJ = chatSession.fuoHaKXRMDJ;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(fuoHaKXRMDJ, ref lockTaken);
						if (!chatSession.xmfHarea4Vs)
						{
							chatSession.hiJHaMiSEks = result2.RoomId;
							chatSession.AXJHaxdCKtl = result2.PeerOnline;
							chatSession.DZJHaSPy6Oa = (result2.PeerOnline ? "已连接 · 对方在线" : "已连接 · 对方不在线");
							if (!string.IsNullOrWhiteSpace(result2.PeerNickname))
							{
								chatSession.lx3Hn2fpTpg(result2.PeerNickname.Trim());
							}
							if (!string.IsNullOrWhiteSpace(result2.MaskedQq))
							{
								chatSession.bSMHnpe2X1T(result2.MaskedQq);
							}
							goto end_IL_00be;
						}
						ChatApiClient.TWdyNzVsiBa(result2.RoomId, chatSession.wAbHaH65Eq4, CancellationToken.None);
						result = false;
						goto end_IL_0012;
						end_IL_00be:;
					}
					finally
					{
						if (num < 0 && lockTaken)
						{
							Monitor.Exit(fuoHaKXRMDJ);
						}
					}
					chatSession.qIkHnXG5puS();
					chatSession.KpGHnwvTqlu(chatSession.iliHau4vc4e.Token);
					result = true;
					end_IL_0012:;
				}
				catch (Exception ex) when (ex is OperationCanceledException && chatSession.iliHau4vc4e.IsCancellationRequested)
				{
					result = false;
				}
				catch (Exception p_)
				{
					object fuoHaKXRMDJ2 = chatSession.fuoHaKXRMDJ;
					bool lockTaken2 = false;
					try
					{
						Monitor.Enter(fuoHaKXRMDJ2, ref lockTaken2);
						chatSession.DZJHaSPy6Oa = yAdHnhehUQ6(p_);
					}
					finally
					{
						if (num < 0 && lockTaken2)
						{
							Monitor.Exit(fuoHaKXRMDJ2);
						}
					}
					chatSession.qIkHnXG5puS();
					result = false;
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

		static StartAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly uint wAbHaH65Eq4;

	private readonly uint gtqHa09Aqg5;

	private readonly long BQ4HaEAUQpc;

	private readonly CancellationTokenSource iliHau4vc4e;

	private readonly object fuoHaKXRMDJ;

	private readonly List<ChatLine> Gc6HaPQVhjS;

	private readonly ChatSendRateLimiter K5vHaGhoRhs;

	private readonly SemaphoreSlim KxPHa6Wl8py;

	private long GMkHaobFtpf;

	private long hiJHaMiSEks;

	private string DZJHaSPy6Oa;

	private bool AXJHaxdCKtl;

	private bool hj1HacJNGGb;

	private bool xmfHarea4Vs;

	[CompilerGenerated]
	private string EQOHa5Rceog;

	[CompilerGenerated]
	private string O6YHaLAsIGG;

	[CompilerGenerated]
	private Action? ENZHa8yRJXR;

	public volatile bool NFlHaOZshrk;

	public string Status
	{
		get
		{
			lock (fuoHaKXRMDJ)
			{
				return DZJHaSPy6Oa;
			}
		}
	}

	public event Action? OyYHagMw2qU
	{
		[CompilerGenerated]
		add
		{
			Action action = ENZHa8yRJXR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ENZHa8yRJXR, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = ENZHa8yRJXR;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ENZHa8yRJXR, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ChatSession(uint P_0, uint P_1, string P_2, string P_3, long P_4)
	{
		iliHau4vc4e = new CancellationTokenSource();
		fuoHaKXRMDJ = new object();
		Gc6HaPQVhjS = new List<ChatLine>();
		K5vHaGhoRhs = new ChatSendRateLimiter(10, 60000L);
		KxPHa6Wl8py = new SemaphoreSlim(0, 1);
		DZJHaSPy6Oa = "正在连接…";
		NFlHaOZshrk = true;
		wAbHaH65Eq4 = P_0;
		gtqHa09Aqg5 = P_1;
		BQ4HaEAUQpc = P_4;
		lx3Hn2fpTpg(string.IsNullOrWhiteSpace(P_2) ? "奶龙用户" : P_2.Trim());
		bSMHnpe2X1T(P_3);
	}

	[SpecialName]
	public uint R4WHnRaaa0Z()
	{
		return gtqHa09Aqg5;
	}

	[SpecialName]
	[CompilerGenerated]
	public string GhBHnNYBsD1()
	{
		return EQOHa5Rceog;
	}

	[SpecialName]
	[CompilerGenerated]
	private void lx3Hn2fpTpg(string P_0)
	{
		EQOHa5Rceog = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string eibHnkx9w9j()
	{
		return O6YHaLAsIGG;
	}

	[SpecialName]
	[CompilerGenerated]
	private void bSMHnpe2X1T(string P_0)
	{
		O6YHaLAsIGG = P_0;
	}

	[SpecialName]
	public bool I8XHnTu6xuu()
	{
		lock (fuoHaKXRMDJ)
		{
			return hiJHaMiSEks > 0;
		}
	}

	[SpecialName]
	public bool xhFHnfjpTIc()
	{
		lock (fuoHaKXRMDJ)
		{
			return AXJHaxdCKtl;
		}
	}

	public IReadOnlyList<ChatLine> tHGHnZNMYqg(int P_0)
	{
		lock (fuoHaKXRMDJ)
		{
			if (P_0 >= Gc6HaPQVhjS.Count)
			{
				return Array.Empty<ChatLine>();
			}
			return Gc6HaPQVhjS.GetRange(P_0, Gc6HaPQVhjS.Count - P_0);
		}
	}

	internal void ckQHnUG7EH0(string P_0, IReadOnlyList<(bool, string)> lines)
	{
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			lx3Hn2fpTpg(P_0.Trim());
		}
		lock (fuoHaKXRMDJ)
		{
			foreach (var (p_, p_2) in lines)
			{
				Gc6HaPQVhjS.Add(new ChatLine(0L, p_, p_2, DateTimeOffset.UtcNow.ToUnixTimeSeconds()));
			}
			DZJHaSPy6Oa = "已连接 · 对方在线（预览）";
		}
	}

	[AsyncStateMachine(typeof(StartAsyncStateMachine))]
	public Task<bool> VeOHnmhKbUD()
	{
		StartAsyncStateMachine stateMachine = default(StartAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(SendAsyncStateMachine))]
	public Task<string?> SoHHntAt9D8(string P_0)
	{
		SendAsyncStateMachine stateMachine = default(SendAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.text = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(PumpAsyncStateMachine))]
	private Task KpGHnwvTqlu(CancellationToken P_0)
	{
		PumpAsyncStateMachine stateMachine = default(PumpAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ct = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(PollOnceAsyncStateMachine))]
	private Task<bool> VY0HnCXAusT(CancellationToken P_0)
	{
		PollOnceAsyncStateMachine stateMachine = default(PollOnceAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.ct = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string yAdHnhehUQ6(Exception P_0)
	{
		if (!(P_0 is ChatApiException ex))
		{
			return "聊天暂时不可用（网络）";
		}
		switch (ex.FLLyN2MwwMa())
		{
		case "IDENTITY_MISMATCH":
			return "当前授权和游戏账号对不上，聊天不可用";
		case "PEER_NOT_TIANJI":
			return "对方不是奶龙用户";
		case "NO_SERVER":
		case "NO_LICENSE":
		case "HTTPS_REQUIRED":
			return ex.Message;
		default:
		{
			ChatApiException ex2 = ex;
			return "聊天暂时不可用（" + ex2.FLLyN2MwwMa() + "）";
		}
		case "RATE_LIMITED":
			return "请求太频繁，稍后再试";
		}
	}

	private void qIkHnXG5puS()
	{
		try
		{
			ENZHa8yRJXR?.Invoke();
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		long num = 0L;
		lock (fuoHaKXRMDJ)
		{
			if (xmfHarea4Vs)
			{
				return;
			}
			xmfHarea4Vs = true;
			num = hiJHaMiSEks;
			hiJHaMiSEks = 0L;
			DZJHaSPy6Oa = "已离开对局，聊天关闭";
		}
		iliHau4vc4e.Cancel();
		if (num > 0)
		{
			ChatApiClient.TWdyNzVsiBa(num, wAbHaH65Eq4, CancellationToken.None);
		}
	}

	static ChatSession()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
