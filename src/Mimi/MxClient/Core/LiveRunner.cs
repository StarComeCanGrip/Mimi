using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core;

public static class LiveRunner
{
	[CompilerGenerated]
	private sealed class CallbackScope1_0
	{
		public StreamWriter oMR03xRCafu;

		public AdfSocket hBk03c1TyNA;

		public StreamWriter au003rUOVn4;

		public ushort rSx035uEeU1;

		public LiveOptions cq803L0Y9gv;

		public bool vvD038XiRlj;

		public CombatRuntime oTj03O4YZR8;

		public RoutineSpec S4U03D8DkuM;

		public DateTime VNV03JmJFPY;

		internal void Sug03KBoJ3D(string s)
		{
			string value = $"{DateTime.Now:HH:mm:ss.fff} {s}";
			oMR03xRCafu.WriteLine(value);
			try
			{
				Console.WriteLine(value);
			}
			catch
			{
			}
		}

		static CallbackScope1_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope1_1
	{
		public bool gAp03YTDJEA;

		public CallbackScope1_0 c0u0344Htk3;

		static CallbackScope1_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ProbeTokenAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public string host;

		public int port;

		public CancellationToken ct;

		public uint uin;

		public ushort room;

		public string token;

		public int ms;

		private TcpClient _003Ctcp_003E5__2;

		private NetworkStream _003Cns_003E5__3;

		private CancellationTokenSource _003Ccts_003E5__4;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			byte[] array = null;
			bool result = false;
			byte[] array2 = null;
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num > 2u)
				{
					_003Ctcp_003E5__2 = new TcpClient
					{
						NoDelay = true
					};
				}
				try
				{
					int num2 = num;
					int num3 = num2;
					if (num3 != 1)
					{
						if (num3 == 2)
						{
							goto IL_0261;
						}
						try
						{
							ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
							if (num != 0)
							{
								awaiter = _003Ctcp_003E5__2.ConnectAsync(host, port, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
								_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							awaiter.GetResult();
						}
						catch
						{
							result = false;
							goto end_IL_0046;
						}
						_003Cns_003E5__3 = _003Ctcp_003E5__2.GetStream();
						array = Adf.Create(196609u, uin, 0u, LiveProto.BuildLoginRoom(room, token), 0).ToBytes();
					}
					try
					{
						ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter2;
						if (num != 1)
						{
							awaiter2 = _003Cns_003E5__3.WriteAsync(array, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						awaiter2.GetResult();
					}
					catch
					{
						result = false;
						goto end_IL_0046;
					}
					array2 = new byte[4096];
					_003Ccts_003E5__4 = CancellationTokenSource.CreateLinkedTokenSource(ct);
					goto IL_0261;
					IL_0261:
					try
					{
						if (num != 2)
						{
							_003Ccts_003E5__4.CancelAfter(ms);
						}
						try
						{
							ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter3;
							if (num != 2)
							{
								awaiter3 = _003Cns_003E5__3.ReadAsync(array2, _003Ccts_003E5__4.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = awaiter3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
							}
							else
							{
								awaiter3 = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							result = awaiter3.GetResult() > 0;
						}
						catch
						{
							result = false;
						}
					}
					finally
					{
						if (num < 0 && _003Ccts_003E5__4 != null)
						{
							((IDisposable)_003Ccts_003E5__4).Dispose();
						}
					}
					end_IL_0046:;
				}
				finally
				{
					if (num < 0 && _003Ctcp_003E5__2 != null)
					{
						((IDisposable)_003Ctcp_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctcp_003E5__2 = null;
				_003Cns_003E5__3 = null;
				_003Ccts_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctcp_003E5__2 = null;
			_003Cns_003E5__3 = null;
			_003Ccts_003E5__4 = null;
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

		static ProbeTokenAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RunAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public LiveOptions o;

		public CancellationToken ct;

		private CallbackScope1_0 _003C_003E8__1;

		private string _003ClogPath_003E5__2;

		private string _003Ctoken_003E5__3;

		private CancellationTokenSource _003CrunCts_003E5__4;

		private ConfiguredTaskAwaitable<LoginTicket?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private List<string>.Enumerator _003C_003E7__wrap4;

		private string _003Cc_003E5__6;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int result = 0;
			RoutineSpec? routineSpec = null;
			Task task = null;
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num > 3u)
				{
					_003C_003E8__1 = new CallbackScope1_0();
					_003C_003E8__1.cq803L0Y9gv = o;
					Directory.CreateDirectory(_003C_003E8__1.cq803L0Y9gv.OutDir);
					_003ClogPath_003E5__2 = Path.Combine(_003C_003E8__1.cq803L0Y9gv.OutDir, $"live_{DateTime.Now:yyyyMMdd_HHmmss}.log");
					_003C_003E8__1.oMR03xRCafu = new StreamWriter(_003ClogPath_003E5__2, append: true, Encoding.UTF8)
					{
						AutoFlush = true
					};
				}
				try
				{
					ConfiguredTaskAwaitable<LoginTicket>.ConfiguredTaskAwaiter awaiter;
					LoginTicket result2;
					List<string> list;
					switch (num)
					{
					case 1:
						try
						{
							if (num != 1)
							{
								goto IL_022a;
							}
							ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_01d1;
							IL_01d1:
							bool result3 = awaiter2.GetResult();
							_003C_003E8__1.Sug03KBoJ3D((result3 ? "  OK  " : "  bad ") + " " + _003Cc_003E5__6);
							if (!result3)
							{
								_003Cc_003E5__6 = null;
								goto IL_022a;
							}
							_003Ctoken_003E5__3 = _003Cc_003E5__6;
							goto end_IL_0197;
							IL_022a:
							if (_003C_003E7__wrap4.MoveNext())
							{
								_003Cc_003E5__6 = _003C_003E7__wrap4.Current;
								awaiter2 = ProbeTokenAsync(_003C_003E8__1.cq803L0Y9gv.Host, _003C_003E8__1.cq803L0Y9gv.Port, _003Cc_003E5__6, LiveProto.ParseUin(_003C_003E8__1.cq803L0Y9gv.Uin), _003C_003E8__1.cq803L0Y9gv.Room, 1500, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_01d1;
							}
							end_IL_0197:;
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)_003C_003E7__wrap4).Dispose();
							}
						}
						_003C_003E7__wrap4 = default(List<string>.Enumerator);
						if (!string.IsNullOrWhiteSpace(_003Ctoken_003E5__3))
						{
							goto IL_0a66;
						}
						_003C_003E8__1.Sug03KBoJ3D("!! 候选里没有有效 token");
						result = 6;
						goto end_IL_014c;
					case 0:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<LoginTicket>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_05e2;
					default:
						_003C_003E8__1.Sug03KBoJ3D($"== mimi live == host={_003C_003E8__1.cq803L0Y9gv.Host}:{_003C_003E8__1.cq803L0Y9gv.Port} scene={_003C_003E8__1.cq803L0Y9gv.Scene} rival=0x{_003C_003E8__1.cq803L0Y9gv.Rival:X} fight={_003C_003E8__1.cq803L0Y9gv.Fight} seconds={_003C_003E8__1.cq803L0Y9gv.Seconds} uin=0x{LiveProto.ParseUin(_003C_003E8__1.cq803L0Y9gv.Uin):X}");
						if (!string.IsNullOrWhiteSpace(_003C_003E8__1.cq803L0Y9gv.Host))
						{
							_003Ctoken_003E5__3 = _003C_003E8__1.cq803L0Y9gv.Token;
							if (string.IsNullOrWhiteSpace(_003C_003E8__1.cq803L0Y9gv.Code))
							{
								goto IL_087b;
							}
							RocoApi rocoApi = new RocoApi(AppConfig.Load());
							string text = LiveProto.NormalizeCode(_003C_003E8__1.cq803L0Y9gv.Code);
							_003C_003E8__1.Sug03KBoJ3D("code=" + text);
							awaiter = rocoApi.ExchangeAsync(text, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (awaiter.IsCompleted)
							{
								goto IL_05e2;
							}
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						_003C_003E8__1.Sug03KBoJ3D("!! 缺 --host（游戏服 IP）；可用 --detect 从正在运行的奶龙/明曦连接里取");
						result = 2;
						goto end_IL_014c;
					case 2:
					case 3:
						break;
						IL_05e2:
						result2 = awaiter.GetResult();
						if ((object)result2 != null)
						{
							LiveOptions liveOptions = _003C_003E8__1.cq803L0Y9gv;
							if (liveOptions.Uin == null)
							{
								liveOptions.Uin = result2.AngelUin;
							}
							liveOptions = _003C_003E8__1.cq803L0Y9gv;
							if (liveOptions.AngelKey == null)
							{
								liveOptions.AngelKey = result2.AngelKey;
							}
							liveOptions = _003C_003E8__1.cq803L0Y9gv;
							if (liveOptions.Skey == null)
							{
								liveOptions.Skey = result2.Skey;
							}
							liveOptions = _003C_003E8__1.cq803L0Y9gv;
							if (liveOptions.Pskey == null)
							{
								liveOptions.Pskey = result2.Pskey;
							}
							if (_003Ctoken_003E5__3 == null)
							{
								_003Ctoken_003E5__3 = LiveProto.FindToken(result2.Raw);
							}
							_003C_003E8__1.Sug03KBoJ3D("login3 ok uin=" + result2.AngelUin + " token=" + ((_003Ctoken_003E5__3 == null) ? "?" : _003Ctoken_003E5__3));
							goto IL_087b;
						}
						_003C_003E8__1.Sug03KBoJ3D("!! login3 换票失败（code 过期/无效）");
						result = 3;
						goto end_IL_014c;
						IL_0a66:
						if (string.IsNullOrWhiteSpace(_003Ctoken_003E5__3) && !_003C_003E8__1.cq803L0Y9gv.Bare)
						{
							_003C_003E8__1.Sug03KBoJ3D("!! 缺 0x030001 token：加 --token=<64hex>（capture7 实测 64 位），或确认 login3 回包里带 64 位十六进制");
							result = 4;
						}
						else
						{
							routineSpec = RoutineSpec.Parse(_003C_003E8__1.cq803L0Y9gv.Routine);
							if (routineSpec.HasValue)
							{
								RoutineSpec valueOrDefault = routineSpec.GetValueOrDefault();
								_003C_003E8__1.cq803L0Y9gv.Rival = valueOrDefault.Rival;
								_003C_003E8__1.cq803L0Y9gv.Fight = true;
								_003C_003E8__1.Sug03KBoJ3D($"routine={valueOrDefault.Name} rival=0x{valueOrDefault.Rival:X} skill=0x{valueOrDefault.Skill:X} rounds={valueOrDefault.Rounds} — {valueOrDefault.Note}");
							}
							if (GameData.Initialize() && GameData.Current != null)
							{
								CombatCatalog current = GameData.Current;
								_003C_003E8__1.oTj03O4YZR8 = new CombatRuntime(current, new CombatSessionOptions(), new AutoBattlePolicy
								{
									Catalog = current,
									EscapeAfterRound = _003C_003E8__1.cq803L0Y9gv.EscapeAfterRound
								});
								_003C_003E8__1.oTj03O4YZR8.AutoPlay = !_003C_003E8__1.cq803L0Y9gv.NoAutoPlay && !routineSpec.HasValue;
								_003C_003E8__1.oTj03O4YZR8.MinActionIntervalMs = _003C_003E8__1.cq803L0Y9gv.IntervalMs;
								_003C_003E8__1.hBk03c1TyNA = new AdfSocket();
								break;
							}
							_003C_003E8__1.Sug03KBoJ3D("!! " + GameData.StatusText);
							result = 8;
						}
						goto end_IL_014c;
						IL_087b:
						if (string.IsNullOrWhiteSpace(_003C_003E8__1.cq803L0Y9gv.TokenFile) || !File.Exists(_003C_003E8__1.cq803L0Y9gv.TokenFile))
						{
							goto IL_0a66;
						}
						list = (from x in File.ReadAllLines(_003C_003E8__1.cq803L0Y9gv.TokenFile)
							select x.Trim().ToUpperInvariant() into x
							where x.Length == 64
							select x).Distinct().ToList();
						_003C_003E8__1.Sug03KBoJ3D($"token 候选 {list.Count} 个，逐个试…");
						_003C_003E7__wrap4 = list.GetEnumerator();
						goto case 1;
					}
					try
					{
						if ((uint)(num - 2) > 1u)
						{
							if (!string.IsNullOrWhiteSpace(_003C_003E8__1.cq803L0Y9gv.Tap))
							{
								Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_003C_003E8__1.cq803L0Y9gv.Tap)));
								_003C_003E8__1.Sug03KBoJ3D("tap -> " + _003C_003E8__1.cq803L0Y9gv.Tap);
							}
							_003C_003E8__1.au003rUOVn4 = (string.IsNullOrWhiteSpace(_003C_003E8__1.cq803L0Y9gv.Tap) ? null : new StreamWriter(_003C_003E8__1.cq803L0Y9gv.Tap, append: false, Encoding.UTF8)
							{
								AutoFlush = true
							});
						}
						try
						{
							if (num != 2)
							{
								if (num == 3)
								{
									goto IL_0f17;
								}
								RunAsyncStateMachine callbackState1 = this;
								_003C_003E8__1.hBk03c1TyNA.Note += delegate(string s)
								{
									string value = $"{DateTime.Now:HH:mm:ss.fff} {s}";
									callbackState1._003C_003E8__1.oMR03xRCafu.WriteLine(value);
									try
									{
										Console.WriteLine(value);
									}
									catch
									{
									}
								};
								_003C_003E8__1.hBk03c1TyNA.Uin = LiveProto.ParseUin(_003C_003E8__1.cq803L0Y9gv.Uin);
								RunAsyncStateMachine callbackState2 = this;
								_003C_003E8__1.oTj03O4YZR8.Session.Sender = delegate(uint cmdId, byte[] body)
								{
									callbackState2._003C_003E8__1.hBk03c1TyNA.Send(cmdId, body);
								};
								_003C_003E8__1.vvD038XiRlj = false;
								_003C_003E8__1.rSx035uEeU1 = 0;
								_003C_003E8__1.VNV03JmJFPY = DateTime.UtcNow.AddSeconds(_003C_003E8__1.cq803L0Y9gv.Seconds);
								RunAsyncStateMachine callbackState3 = this;
								_003C_003E8__1.hBk03c1TyNA.Frame += delegate(Adf.Frame f)
								{
									uint cmdId = f.Head.CmdId;
									try
									{
										callbackState3._003C_003E8__1.au003rUOVn4?.WriteLine($"{{\"dir\":\"s2c\",\"cmdId\":{cmdId},\"bodyHex\":\"{Convert.ToHexString(f.Body)}\"}}");
									}
									catch
									{
									}
									callbackState3._003C_003E8__1.Sug03KBoJ3D($"recv cmd=0x{cmdId:X6} len={f.Body.Length} body={Convert.ToHexString(f.Body.AsSpan(0, Math.Min(f.Body.Length, 64)))}");
									try
									{
										switch (cmdId)
										{
										case 196612u:
										{
											ushort num2 = LiveProto.SceneOf(f.Body);
											callbackState3._003C_003E8__1.Sug03KBoJ3D($"  scene now {num2}");
											if (callbackState3._003C_003E8__1.cq803L0Y9gv.Fight && !callbackState3._003C_003E8__1.vvD038XiRlj && num2 == callbackState3._003C_003E8__1.cq803L0Y9gv.Scene)
											{
												callbackState3._003C_003E8__1.vvD038XiRlj = true;
												callbackState3._003C_003E8__1.oTj03O4YZR8.Session.RequestStart(2, callbackState3._003C_003E8__1.cq803L0Y9gv.Rival);
												callbackState3._003C_003E8__1.Sug03KBoJ3D($"  -> T_REQ_START combatType=2 rival=0x{callbackState3._003C_003E8__1.cq803L0Y9gv.Rival:X6}");
											}
											break;
										}
										case 196609u:
											callbackState3._003C_003E8__1.rSx035uEeU1 = LiveProto.LoginRoomScene(f.Body);
											callbackState3._003C_003E8__1.Sug03KBoJ3D($"  login room ok: room={LiveProto.LoginRoomRoom(f.Body)} scene={callbackState3._003C_003E8__1.rSx035uEeU1}");
											callbackState3._003C_003E8__1.hBk03c1TyNA.Send(196611u, LiveProto.BuildRoleList(callbackState3._003C_003E8__1.rSx035uEeU1));
											callbackState3._003C_003E8__1.hBk03c1TyNA.Send(196612u, LiveProto.BuildChangeScene(callbackState3._003C_003E8__1.rSx035uEeU1, callbackState3._003C_003E8__1.cq803L0Y9gv.Scene, 1));
											callbackState3._003C_003E8__1.Sug03KBoJ3D($"  -> rolelist({callbackState3._003C_003E8__1.rSx035uEeU1}) + changescene({callbackState3._003C_003E8__1.rSx035uEeU1}->{callbackState3._003C_003E8__1.cq803L0Y9gv.Scene})");
											break;
										}
										callbackState3._003C_003E8__1.oTj03O4YZR8.Feed(cmdId, f.Body);
									}
									catch (Exception ex3)
									{
										callbackState3._003C_003E8__1.Sug03KBoJ3D("  !! frame handling: " + ex3.Message);
									}
								};
								RunAsyncStateMachine callbackState4 = this;
								_003C_003E8__1.oTj03O4YZR8.Session.Started += delegate(object? _, CombatStartedEvent e)
								{
									callbackState4._003C_003E8__1.Sug03KBoJ3D($"  event combatStarted rival={e.Start.RivalInfo?.NickName} id=0x{e.Start.RivalInfo?.Id:X}" + oPQyjrxSgoq(callbackState4._003C_003E8__1.oTj03O4YZR8));
								};
								RunAsyncStateMachine callbackState5 = this;
								_003C_003E8__1.oTj03O4YZR8.Session.RoundSettled += delegate(object? _, CombatRoundSettledEvent e)
								{
									callbackState5._003C_003E8__1.Sug03KBoJ3D($"  event roundSettled round={e.Result.Round} finished={e.Result.CombatResInfo?.Finished}" + oPQyjrxSgoq(callbackState5._003C_003E8__1.oTj03O4YZR8));
								};
								RunAsyncStateMachine callbackState6 = this;
								_003C_003E8__1.oTj03O4YZR8.Session.AllMovieEnded += delegate
								{
									callbackState6._003C_003E8__1.Sug03KBoJ3D("  event allMovieEnded");
								};
								if (routineSpec.HasValue)
								{
									_003C_003E8__1.S4U03D8DkuM = routineSpec.GetValueOrDefault();
									CallbackScope1_1 CS_0024_003C_003E8__locals17 = new CallbackScope1_1();
									CS_0024_003C_003E8__locals17.c0u0344Htk3 = _003C_003E8__1;
									CS_0024_003C_003E8__locals17.gAp03YTDJEA = false;
									CS_0024_003C_003E8__locals17.c0u0344Htk3.oTj03O4YZR8.Session.RoundSettled += delegate(object? _, CombatRoundSettledEvent e)
									{
										uint round = e.Result.Round;
										byte b = e.Result.CombatResInfo?.Finished ?? 0;
										if (b != 0)
										{
											CS_0024_003C_003E8__locals17.c0u0344Htk3.Sug03KBoJ3D($"  routine done: battle finished={b}");
										}
										else
										{
											byte spiritIndex = (byte)Math.Max(1, CS_0024_003C_003E8__locals17.c0u0344Htk3.oTj03O4YZR8.Session.Model.MyActiveIndex);
											if (round < (uint)CS_0024_003C_003E8__locals17.c0u0344Htk3.S4U03D8DkuM.Rounds)
											{
												CS_0024_003C_003E8__locals17.c0u0344Htk3.oTj03O4YZR8.Session.SelectAction(1, spiritIndex, CS_0024_003C_003E8__locals17.c0u0344Htk3.S4U03D8DkuM.Skill);
												CS_0024_003C_003E8__locals17.c0u0344Htk3.Sug03KBoJ3D($"  routine {CS_0024_003C_003E8__locals17.c0u0344Htk3.S4U03D8DkuM.Name}: 第 {round + 1} 次出招 0x{CS_0024_003C_003E8__locals17.c0u0344Htk3.S4U03D8DkuM.Skill:X}");
											}
											else if (!CS_0024_003C_003E8__locals17.gAp03YTDJEA)
											{
												CS_0024_003C_003E8__locals17.gAp03YTDJEA = true;
												CS_0024_003C_003E8__locals17.c0u0344Htk3.oTj03O4YZR8.Session.SelectAction(4, spiritIndex, 0u);
												CS_0024_003C_003E8__locals17.c0u0344Htk3.Sug03KBoJ3D($"  routine {CS_0024_003C_003E8__locals17.c0u0344Htk3.S4U03D8DkuM.Name}: {CS_0024_003C_003E8__locals17.c0u0344Htk3.S4U03D8DkuM.Rounds} 次出招完成 → 逃跑，回到场景即「可开天梯」状态");
											}
										}
									};
								}
							}
							try
							{
								ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter3;
								if (num == 2)
								{
									awaiter3 = _003C_003Eu__3;
									_003C_003Eu__3 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
									num = (_003C_003E1__state = -1);
								}
								else
								{
									awaiter3 = _003C_003E8__1.hBk03c1TyNA.ConnectAsync(_003C_003E8__1.cq803L0Y9gv.Host, _003C_003E8__1.cq803L0Y9gv.Port, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter3.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__3 = awaiter3;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
										return;
									}
								}
								awaiter3.GetResult();
							}
							catch (Exception ex)
							{
								_003C_003E8__1.Sug03KBoJ3D("!! connect failed: " + ex.Message);
								result = 5;
								goto end_IL_0b54;
							}
							if (_003C_003E8__1.cq803L0Y9gv.Bare)
							{
								_003C_003E8__1.Sug03KBoJ3D("bare mode: connected, waiting for server bytes (no send)");
							}
							else
							{
								_003C_003E8__1.hBk03c1TyNA.Send(196609u, LiveProto.BuildLoginRoom(_003C_003E8__1.cq803L0Y9gv.Room, _003Ctoken_003E5__3));
								_003C_003E8__1.Sug03KBoJ3D($"-> T_LoginRoom({_003C_003E8__1.cq803L0Y9gv.Room}, token)");
							}
							_003CrunCts_003E5__4 = CancellationTokenSource.CreateLinkedTokenSource(ct);
							goto IL_0f17;
							IL_0f17:
							try
							{
								if (num != 3)
								{
									TimeSpan timeSpan = _003C_003E8__1.VNV03JmJFPY - DateTime.UtcNow;
									if (timeSpan > TimeSpan.Zero)
									{
										_003CrunCts_003E5__4.CancelAfter(timeSpan);
									}
									RunAsyncStateMachine callbackState7 = this;
									task = _003C_003E8__1.hBk03c1TyNA.ReadLoopAsync(() => DateTime.UtcNow < callbackState7._003C_003E8__1.VNV03JmJFPY, _003CrunCts_003E5__4.Token);
								}
								try
								{
									ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter4;
									if (num == 3)
									{
										awaiter4 = _003C_003Eu__3;
										_003C_003Eu__3 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
										num = (_003C_003E1__state = -1);
									}
									else
									{
										awaiter4 = task.ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
										if (!awaiter4.IsCompleted)
										{
											num = (_003C_003E1__state = 3);
											_003C_003Eu__3 = awaiter4;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
											return;
										}
									}
									awaiter4.GetResult();
								}
								catch (Exception ex2)
								{
									_003C_003E8__1.Sug03KBoJ3D("read loop: " + ex2.Message);
								}
								_003C_003E8__1.Sug03KBoJ3D($"done: in={_003C_003E8__1.hBk03c1TyNA.FramesIn} out={_003C_003E8__1.hBk03c1TyNA.FramesOut} resync={_003C_003E8__1.hBk03c1TyNA.Resyncs} log={_003ClogPath_003E5__2}");
								result = 0;
							}
							finally
							{
								if (num < 0 && _003CrunCts_003E5__4 != null)
								{
									((IDisposable)_003CrunCts_003E5__4).Dispose();
								}
							}
							end_IL_0b54:;
						}
						finally
						{
							if (num < 0 && _003C_003E8__1.au003rUOVn4 != null)
							{
								((IDisposable)_003C_003E8__1.au003rUOVn4).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003C_003E8__1.hBk03c1TyNA != null)
						{
							((IDisposable)_003C_003E8__1.hBk03c1TyNA).Dispose();
						}
					}
					end_IL_014c:;
				}
				finally
				{
					if (num < 0 && _003C_003E8__1.oMR03xRCafu != null)
					{
						((IDisposable)_003C_003E8__1.oMR03xRCafu).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003ClogPath_003E5__2 = null;
				_003Ctoken_003E5__3 = null;
				_003CrunCts_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003ClogPath_003E5__2 = null;
			_003Ctoken_003E5__3 = null;
			_003CrunCts_003E5__4 = null;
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

		static RunAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[AsyncStateMachine(typeof(ProbeTokenAsyncStateMachine))]
	public static Task<bool> ProbeTokenAsync(string host, int port, string token, uint uin, ushort room, int ms, CancellationToken ct = default(CancellationToken))
	{
		ProbeTokenAsyncStateMachine stateMachine = default(ProbeTokenAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.host = host;
		stateMachine.port = port;
		stateMachine.token = token;
		stateMachine.uin = uin;
		stateMachine.room = room;
		stateMachine.ms = ms;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(RunAsyncStateMachine))]
	public static Task<int> RunAsync(LiveOptions o, CancellationToken ct = default(CancellationToken))
	{
		RunAsyncStateMachine stateMachine = default(RunAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<int>.Create();
		stateMachine.o = o;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string oPQyjrxSgoq(CombatRuntime P_0)
	{
		CombatModel model = P_0.Session.Model;
		return " hp my=" + zgayj5Z6RmN(model.MyActive) + " rival=" + zgayj5Z6RmN(model.RivalActive);
	}

	public static string ResolveDataDir()
	{
		return GameData.DefaultDataDirectory;
	}

	public static string? DetectHost()
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo("netstat", "-ano")
			{
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true
			});
			string text = process.StandardOutput.ReadToEnd();
			process.WaitForExit(5000);
			string[] array = text.Split('\n');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (!text2.Contains("ESTABLISHED") || !text2.Contains(":443"))
				{
					continue;
				}
				string[] array3 = text2.Split(' ', StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length < 5)
				{
					continue;
				}
				string text3 = array3[2];
				string s = array3[4];
				try
				{
					string processName = Process.GetProcessById(int.Parse(s)).ProcessName;
					if (!processName.Contains("明曦") && !processName.Contains("Mx") && !processName.Contains("Tianji") && !processName.Contains("天机") && !processName.Contains("米米微端") && !processName.Contains("奶龙微端"))
					{
						continue;
					}
					return text3.Substring(0, text3.LastIndexOf(':'));
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return null;
	}

	[CompilerGenerated]
	internal static string zgayj5Z6RmN(SpiritState? s)
	{
		if (s == null)
		{
			return "?";
		}
		return $"{s.Hp}/{s.MaxHp}";
	}

	static LiveRunner()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
