using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

public static class MimiPresence
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BeatAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num <= 1u || Interlocked.Exchange(ref QHmy2vMfKqB, 1) != 1)
				{
					try
					{
						ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						else
						{
							if (num == 1)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_0090;
							}
							ServerLicenseState serverLicenseState = MimiServerLicense.Current ?? MimiServerLicense.Load();
							if (serverLicenseState != null && !string.IsNullOrWhiteSpace(serverLicenseState.Token))
							{
								goto IL_0264;
							}
							awaiter = MimiServerLicense.EnsureOpenAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						ServerLicenseResult result = awaiter.GetResult();
						if (result.Valid)
						{
							goto IL_0264;
						}
						LastError = result.Reason;
						goto end_IL_003f;
						IL_0090:
						ServerLicenseResult result2 = awaiter.GetResult();
						if (!result2.Valid)
						{
							LastError = result2.Reason;
							string reason = result2.Reason;
							bool flag;
							switch (reason)
							{
							default:
								flag = false;
								break;
							case "KEY_REVOKED":
							case "KEY_EXPIRED":
							case "DEVICE_MISMATCH":
							case "TOKEN_EPOCH_STALE":
								flag = true;
								break;
							}
							if (flag)
							{
								Stop();
							}
						}
						else if (!result2.Terminate && !result2.Blacklisted)
						{
							LastError = "";
							IReadOnlyList<ServerNotice> readOnlyList = MimiServerLicense.TakeNewNotices();
							if (readOnlyList.Count > 0)
							{
								try
								{
									Pdly2BLHIMf?.Invoke(readOnlyList);
								}
								catch
								{
								}
							}
						}
						else
						{
							LastError = "BLACKLISTED";
							i0Fy24Hinw9((result2.Message.Length > 0) ? result2.Message : "该 QQ 已被禁用");
						}
						goto end_IL_003f;
						IL_0264:
						awaiter = MimiServerLicense.HeartbeatAsync(Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.MimiPresence).TypeHandle).Assembly.GetName().Version?.ToString()).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0090;
						end_IL_003f:;
					}
					catch (Exception ex)
					{
						LastError = ex.Message;
					}
					finally
					{
						if (num < 0)
						{
							Interlocked.Exchange(ref QHmy2vMfKqB, 0);
						}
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
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		static BeatAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FetchPublicIpv4AsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private HttpClient _003Cclient_003E5__2;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num2 = _003C_003E1__state;
			try
			{
				try
				{
					if (num2 != 0)
					{
						_003Cclient_003E5__2 = new MxClient.Core.Privacy.OperatorServiceHttpClient(new HttpClientHandler
						{
							UseProxy = false
						})
						{
							Timeout = TimeSpan.FromSeconds(3.0)
						};
					}
					try
					{
						ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter;
						if (num2 == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
							num2 = (_003C_003E1__state = -1);
						}
						else
						{
							awaiter = _003Cclient_003E5__2.GetStringAsync("https://ipv4.icanhazip.com").ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num2 = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						byte[] addressBytes;
						if (IPAddress.TryParse(awaiter.GetResult().Trim(), out IPAddress address) && address.AddressFamily == AddressFamily.InterNetwork)
						{
							addressBytes = address.GetAddressBytes();
							byte b = addressBytes[0];
							if ((b < 224 && b != 0 && b != 10 && b != 127) || 1 == 0)
							{
								if (addressBytes[0] != 100)
								{
									goto IL_00eb;
								}
								byte b2 = addressBytes[1];
								if (b2 < 64 || b2 > 127)
								{
									goto IL_00eb;
								}
							}
						}
						goto end_IL_006a;
						IL_00eb:
						if (addressBytes[0] != 169 || addressBytes[1] != 254)
						{
							if (addressBytes[0] != 172)
							{
								goto IL_01e4;
							}
							byte b2 = addressBytes[1];
							if (b2 < 16 || b2 > 31)
							{
								goto IL_01e4;
							}
						}
						goto end_IL_006a;
						IL_01e4:
						if (addressBytes[0] != 192 || addressBytes[1] != 168)
						{
							Volatile.Write(ref sd9y2lsLy15, address.ToString());
							goto IL_0031;
						}
						end_IL_006a:;
					}
					finally
					{
						if (num2 < 0 && _003Cclient_003E5__2 != null)
						{
							((IDisposable)_003Cclient_003E5__2).Dispose();
						}
					}
					goto end_IL_0029;
					IL_0031:
					_003Cclient_003E5__2 = null;
					end_IL_0029:;
				}
				catch (Exception)
				{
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
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		static FetchPublicIpv4AsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly DateTime zHiy23LO6lj;

	private static readonly Lazy<Task> O3ky2VIIR7s;

	private static string sd9y2lsLy15;

	[CompilerGenerated]
	private static Func<PresenceSnapshot?>? Pvjy2I1AVjJ;

	private static readonly object HEgy2WxM9Pk;

	private static Timer? U7ey2q2f3bH;

	private static int QHmy2vMfKqB;

	[CompilerGenerated]
	private static Action<IReadOnlyList<ServerNotice>>? Pdly2BLHIMf;

	[CompilerGenerated]
	private static Action<string>? GNoy2jDxAxv;

	[CompilerGenerated]
	private static string WbJy2ZB8vsT;

	public static Func<PresenceSnapshot?>? StateProvider
	{
		[CompilerGenerated]
		get
		{
			return Pvjy2I1AVjJ;
		}
		[CompilerGenerated]
		set
		{
			Pvjy2I1AVjJ = value;
		}
	}

	public static bool Running
	{
		get
		{
			lock (HEgy2WxM9Pk)
			{
				return U7ey2q2f3bH != null;
			}
		}
	}

	public static string LastError
	{
		[CompilerGenerated]
		get
		{
			return WbJy2ZB8vsT;
		}
		[CompilerGenerated]
		private set
		{
			WbJy2ZB8vsT = value;
		}
	}

	public static event Action<IReadOnlyList<ServerNotice>>? NoticesReceived
	{
		[CompilerGenerated]
		add
		{
			Action<IReadOnlyList<ServerNotice>> action = Pdly2BLHIMf;
			Action<IReadOnlyList<ServerNotice>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyList<ServerNotice>> value2 = (Action<IReadOnlyList<ServerNotice>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Pdly2BLHIMf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IReadOnlyList<ServerNotice>> action = Pdly2BLHIMf;
			Action<IReadOnlyList<ServerNotice>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyList<ServerNotice>> value2 = (Action<IReadOnlyList<ServerNotice>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Pdly2BLHIMf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string>? TerminateRequested
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = GNoy2jDxAxv;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GNoy2jDxAxv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = GNoy2jDxAxv;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GNoy2jDxAxv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	internal static string bhcy2iCfBgH()
	{
		if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled)
		{
			return "";
		}
		_ = O3ky2VIIR7s.Value;
		return Volatile.Read(in sd9y2lsLy15);
	}

	[AsyncStateMachine(typeof(FetchPublicIpv4AsyncStateMachine))]
	private static Task Jwwy2dEUWLd()
	{
		if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Task.CompletedTask;
		}
		FetchPublicIpv4AsyncStateMachine stateMachine = default(FetchPublicIpv4AsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static PresenceSnapshot Snapshot()
	{
		PresenceSnapshot? presenceSnapshot = null;
		try
		{
			presenceSnapshot = StateProvider?.Invoke();
		}
		catch
		{
		}
		PresenceSnapshot? presenceSnapshot2 = presenceSnapshot;
		PresenceSnapshot obj2 = presenceSnapshot2 ?? new PresenceSnapshot(0, "", InGame: false, InBattle: false);
		int uptimeSec = (int)Math.Max(0.0, (DateTime.UtcNow - zHiy23LO6lj).TotalSeconds);
		PresenceSnapshot result = obj2;
		result.UptimeSec = uptimeSec;
		return result;
	}

	public static void BeatNow()
	{
		if (MimiServerLicense.Enabled)
		{
			Task.Run((Func<Task?>)iZ5y2eEcwJg);
		}
	}

	public static void Start()
	{
		if (!MimiServerLicense.Enabled)
		{
			return;
		}
		lock (HEgy2WxM9Pk)
		{
			if (U7ey2q2f3bH == null)
			{
				_ = O3ky2VIIR7s.Value;
				int num2 = zSpy2nn6f6o();
				U7ey2q2f3bH = new Timer(delegate(object? _)
				{
					_ = Task.Run((Func<Task?>)iZ5y2eEcwJg);
				}, null, TimeSpan.Zero, TimeSpan.FromSeconds(num2));
				MimiIdentity.QqChanged -= fsOy2YQZ0Uh;
				MimiIdentity.QqChanged += fsOy2YQZ0Uh;
				LastError = "";
			}
		}
	}

	public static void Stop()
	{
		lock (HEgy2WxM9Pk)
		{
			Timer? u7ey2q2f3bH = U7ey2q2f3bH;
			if (u7ey2q2f3bH == null)
			{
			}
			else
			{
				u7ey2q2f3bH.Dispose();
			}
			U7ey2q2f3bH = null;
			MimiIdentity.QqChanged -= fsOy2YQZ0Uh;
		}
	}

	private static void fsOy2YQZ0Uh(string P_0)
	{
		BeatNow();
	}

	[SpecialName]
	private static int zSpy2nn6f6o()
	{
		if (!int.TryParse(Environment.GetEnvironmentVariable("TIANJI_HEARTBEAT_SEC"), out var result))
		{
			return 60;
		}
		return Math.Clamp(result, 15, 600);
	}

	private static void i0Fy24Hinw9(string P_0)
	{
		if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled)
		{
			return;
		}
		try
		{
			Action<string> gNoy2jDxAxv = GNoy2jDxAxv;
			if (gNoy2jDxAxv != null)
			{
				gNoy2jDxAxv(P_0);
				return;
			}
		}
		catch
		{
		}
		Environment.Exit(0);
	}

	[AsyncStateMachine(typeof(BeatAsyncStateMachine))]
	private static Task iZ5y2eEcwJg()
	{
		if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Task.CompletedTask;
		}
		BeatAsyncStateMachine stateMachine = default(BeatAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	static MimiPresence()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		zHiy23LO6lj = DateTime.UtcNow;
		O3ky2VIIR7s = new Lazy<Task>(Jwwy2dEUWLd);
		sd9y2lsLy15 = "";
		HEgy2WxM9Pk = new object();
		WbJy2ZB8vsT = "";
	}
}
