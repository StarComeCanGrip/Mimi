using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Diag;
using MxClient.Core.Diagnostics;
using MxClient.Core.Net;
using MxClient.Core.Replay;
using MxClient.Core.Server;
using MxClient.Interop;
using MxClient.Startup;

namespace MxClient.Core.Sniff;

public sealed class SocketTap : IDisposable
{
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate int WsaReceiveCallback(nint s, nint lpBuffers, uint dwBufferCount, out uint lpNumberOfBytesRecvd, ref uint lpFlags, nint lpOverlapped, nint lpCompletionRoutine);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate int SocketReceiveCallback(nint s, nint buf, int len, int flags);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate int SocketSendCallback(nint s, nint buf, int len, int flags);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate int WsaSendCallback(nint s, nint buffers, uint count, out uint bytesSent, uint flags, nint overlapped, nint completion);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate int SocketConnectCallback(nint s, nint name, int namelen);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate int WsaConnectCallback(nint s, nint name, int namelen, nint callerData, nint calleeData);

	private struct WsaBuffer
	{
		public int Length;

		public nint Buffer;
	}

	private sealed class RoomConnection : IEquatable<RoomConnection>
	{
		[CompilerGenerated]
		private nint R730qt61CkD;

		[CompilerGenerated]
		private int PRw0qwD410l;

		public volatile bool AbB0qCnIfb0;

		[CompilerGenerated]
		private Type l2y0qqoagDV
		{
			[CompilerGenerated]
			get
			{
				return typeof(RoomConnection);
			}
		}

		public RoomConnection(nint P_0, int P_1)
		{
			R730qt61CkD = P_0;
			PRw0qwD410l = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public nint kxA0qvGbEq8()
		{
			return R730qt61CkD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xM20qB5kpUH(nint P_0)
		{
			R730qt61CkD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int K0Z0qZ81fZP()
		{
			return PRw0qwD410l;
		}

		[SpecialName]
		[CompilerGenerated]
		public void x400qUPyCBX(int P_0)
		{
			PRw0qwD410l = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("RoomConnection");
			stringBuilder.Append(" { ");
			if (Ew90qVM8AYT(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Ew90qVM8AYT(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Socket = ");
			P_0.Append(((object)kxA0qvGbEq8()).ToString());
			P_0.Append(", Port = ");
			P_0.Append(K0Z0qZ81fZP().ToString());
			P_0.Append(", Closed = ");
			P_0.Append(AbB0qCnIfb0.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(RoomConnection? P_0, RoomConnection? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(RoomConnection? P_0, RoomConnection? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(l2y0qqoagDV) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(R730qt61CkD)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(PRw0qwD410l)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(AbB0qCnIfb0);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as RoomConnection);
		}

		[CompilerGenerated]
		public bool Equals(RoomConnection? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && l2y0qqoagDV == P_0.l2y0qqoagDV && EqualityComparer<nint>.Default.Equals(R730qt61CkD, P_0.R730qt61CkD) && EqualityComparer<int>.Default.Equals(PRw0qwD410l, P_0.PRw0qwD410l))
				{
					return EqualityComparer<bool>.Default.Equals(AbB0qCnIfb0, P_0.AbB0qCnIfb0);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public RoomConnection NZR0qlKE3IU()
		{
			return new RoomConnection(this);
		}

		[CompilerGenerated]
		private RoomConnection(RoomConnection P_0)
		{
			R730qt61CkD = P_0.R730qt61CkD;
			PRw0qwD410l = P_0.PRw0qwD410l;
			AbB0qCnIfb0 = P_0.AbB0qCnIfb0;
		}

		[CompilerGenerated]
		public void nEb0qImiPOK(out nint P_0, out int P_1)
		{
			P_0 = kxA0qvGbEq8();
			P_1 = K0Z0qZ81fZP();
		}

		static RoomConnection()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PendingChallenge : IEquatable<PendingChallenge>
	{
		[CompilerGenerated]
		private uint LYG0q10p0A9;

		[CompilerGenerated]
		private bool EbG0qfpRtAv;

		[CompilerGenerated]
		private Type hS20q2VoQP0
		{
			[CompilerGenerated]
			get
			{
				return typeof(PendingChallenge);
			}
		}

		public PendingChallenge(uint P_0, bool P_1)
		{
			LYG0q10p0A9 = P_0;
			EbG0qfpRtAv = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint snk0q9dxMi4()
		{
			return LYG0q10p0A9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Nbl0qkeV0e1(uint P_0)
		{
			LYG0q10p0A9 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool X4B0qsN40pj()
		{
			return EbG0qfpRtAv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sfZ0qT2dlxk(bool P_0)
		{
			EbG0qfpRtAv = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PendingChallenge");
			stringBuilder.Append(" { ");
			if (IhV0qXaH7e8(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool IhV0qXaH7e8(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Uin = ");
			P_0.Append(snk0q9dxMi4().ToString());
			P_0.Append(", Notified = ");
			P_0.Append(X4B0qsN40pj().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(PendingChallenge? P_0, PendingChallenge? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(PendingChallenge? P_0, PendingChallenge? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(hS20q2VoQP0) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(LYG0q10p0A9)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(EbG0qfpRtAv);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as PendingChallenge);
		}

		[CompilerGenerated]
		public bool Equals(PendingChallenge? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && hS20q2VoQP0 == P_0.hS20q2VoQP0 && EqualityComparer<uint>.Default.Equals(LYG0q10p0A9, P_0.LYG0q10p0A9))
				{
					return EqualityComparer<bool>.Default.Equals(EbG0qfpRtAv, P_0.EbG0qfpRtAv);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public PendingChallenge NnD0qRW3hix()
		{
			return new PendingChallenge(this);
		}

		[CompilerGenerated]
		private PendingChallenge(PendingChallenge P_0)
		{
			LYG0q10p0A9 = P_0.LYG0q10p0A9;
			EbG0qfpRtAv = P_0.EbG0qfpRtAv;
		}

		[CompilerGenerated]
		public void i9b0qQKA2R6(out uint P_0, out bool P_1)
		{
			P_0 = snk0q9dxMi4();
			P_1 = X4B0qsN40pj();
		}

		static PendingChallenge()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class LocalChallengeDecline : IEquatable<LocalChallengeDecline>
	{
		[CompilerGenerated]
		private nint aGr0vxNVscM;

		[CompilerGenerated]
		private byte[] bqE0vcuKe98;

		[CompilerGenerated]
		private long CwW0vrtE4fU;

		[CompilerGenerated]
		private Type O4r0v0C8mD9
		{
			[CompilerGenerated]
			get
			{
				return typeof(LocalChallengeDecline);
			}
		}

		public LocalChallengeDecline(nint P_0, byte[] P_1, long P_2)
		{
			aGr0vxNVscM = P_0;
			bqE0vcuKe98 = P_1;
			CwW0vrtE4fU = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public nint DyZ0vEYnr0K()
		{
			return aGr0vxNVscM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ajX0vugJia0(nint P_0)
		{
			aGr0vxNVscM = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte[] SA60vPZmtaA()
		{
			return bqE0vcuKe98;
		}

		[SpecialName]
		[CompilerGenerated]
		public void JRp0vGBm2qr(byte[] P_0)
		{
			bqE0vcuKe98 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long HSQ0voLVMAU()
		{
			return CwW0vrtE4fU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bZu0vMkuimB(long P_0)
		{
			CwW0vrtE4fU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LocalChallengeDecline");
			stringBuilder.Append(" { ");
			if (BCL0vbrGQZX(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool BCL0vbrGQZX(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Socket = ");
			P_0.Append(((object)DyZ0vEYnr0K()).ToString());
			P_0.Append(", Reply = ");
			P_0.Append(SA60vPZmtaA());
			P_0.Append(", At = ");
			P_0.Append(HSQ0voLVMAU().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(LocalChallengeDecline? P_0, LocalChallengeDecline? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(LocalChallengeDecline? P_0, LocalChallengeDecline? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(O4r0v0C8mD9) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(aGr0vxNVscM)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(bqE0vcuKe98)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(CwW0vrtE4fU);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as LocalChallengeDecline);
		}

		[CompilerGenerated]
		public bool Equals(LocalChallengeDecline? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && O4r0v0C8mD9 == P_0.O4r0v0C8mD9 && EqualityComparer<nint>.Default.Equals(aGr0vxNVscM, P_0.aGr0vxNVscM) && EqualityComparer<byte[]>.Default.Equals(bqE0vcuKe98, P_0.bqE0vcuKe98))
				{
					return EqualityComparer<long>.Default.Equals(CwW0vrtE4fU, P_0.CwW0vrtE4fU);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public LocalChallengeDecline loL0vyLPMg3()
		{
			return new LocalChallengeDecline(this);
		}

		[CompilerGenerated]
		private LocalChallengeDecline(LocalChallengeDecline P_0)
		{
			aGr0vxNVscM = P_0.aGr0vxNVscM;
			bqE0vcuKe98 = P_0.bqE0vcuKe98;
			CwW0vrtE4fU = P_0.CwW0vrtE4fU;
		}

		[CompilerGenerated]
		public void MaY0vgaK4G9(out nint P_0, out byte[] P_1, out long P_2)
		{
			P_0 = DyZ0vEYnr0K();
			P_1 = SA60vPZmtaA();
			P_2 = HSQ0voLVMAU();
		}

		static LocalChallengeDecline()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private static class CachedMethodGroupDelegates
	{

		static CachedMethodGroupDelegates()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope65_0
	{
		public SceneReplyForge nrg0vjxBkIi;

		public SocketTap vy10vZipt6Y;

		static CallbackScope65_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static WsaReceiveCallback? dejyXfGcAGN;

	private static SocketReceiveCallback? cv4yXzYosnA;

	private static SocketSendCallback? sTUyRb2w3NK;

	private static WsaSendCallback? W5tyRyyNDhR;

	private static SocketConnectCallback? x6tyRgv6Qy6;

	private static WsaConnectCallback? SLuyRHSKM5n;

	private static nint r0JyR0sgF97;

	private static nint sS7yREJC9jO;

	private static nint YryyRugOK6q;

	private static nint originalWsaSend;

	private static nint zdmyRPc5EYq;

	private static nint uJ9yRGC5gG2;

	private static SocketTap? u8LyR6a5chr;

	private readonly Dictionary<nint, AdfStream> d2dyRoZw4Ns;

	private AdfRelay? qSkyRM4UQoC;

	public int RelayPort { get; private set; }

	private static readonly HashSet<int> AelyRxqMGZ8;

	private int BkLyRcyKQj4;

	private bool olPyRr5QM03;

	private int _matchRetryGeneration;

	private volatile bool _autoContinueMatch;

	private volatile bool iwZyR841EN9;

	private volatile bool nBVyRO3AxUw;

	private volatile bool NG9yRDODpig;

	[CompilerGenerated]
	private Func<uint, bool>? _canRetryMatch;

	[CompilerGenerated]
	private Action<bool>? ao8yRd8yptg;

	public bool GameRelayActive
	{
		get
		{
			if (qSkyRM4UQoC != null && RelayPort != 0)
			{
				return !olPyRr5QM03;
			}
			return false;
		}
	}

	public bool VirtualMovementEnabled
	{
		get
		{
			return NG9yRDODpig;
		}
		set
		{
			NG9yRDODpig = value;
		}
	}

	public SceneReplyForge? SceneForge { get; private set; }

	private ResistSwapRefreshGate? wJ2yR4OHVA4;

	private static readonly object kxDyRejArIM;

	private long nfmyRillfyL;

	private long HoDyRFDTvty;

	private static long IhWyR7WtpMc;

	private static long GwgyRnGQaBQ;

	private static long Fy9yRabnQJP;

	[CompilerGenerated]
	private Action<Adf.Frame>? cCryR3ntFpc;

	[CompilerGenerated]
	private Action<nint, Adf.Frame>? RRayRVfpZTv;

	[CompilerGenerated]
	private Action<Adf.Frame>? jZUyRly3mZx;

	public bool ResistSwapRefreshEnabled
	{
		get
		{
			return wJ2yR4OHVA4?.Enabled ?? false;
		}
		set
		{
			if (value)
			{
				ResistSwapRefreshGate resistSwapRefreshGate = wJ2yR4OHVA4;
				int num = ((resistSwapRefreshGate != null && resistSwapRefreshGate.Enabled && qSkyRM4UQoC != null) ? 1 : 0);
				if (wJ2yR4OHVA4 == null)
				{
					wJ2yR4OHVA4 = new ResistSwapRefreshGate();
				}
				wJ2yR4OHVA4.Enabled = true;
				if (qSkyRM4UQoC == null)
				{
					X5CyhlGWi76();
				}
				if (num == 0)
				{
					buByhvnjOiM((qSkyRM4UQoC == null) ? "toggle on: relay start failed" : $"toggle on relay={RelayPort}");
				}
			}
			else
			{
				wJ2yR4OHVA4?.Reset();
				if (wJ2yR4OHVA4 != null)
				{
					wJ2yR4OHVA4.Enabled = false;
				}
				buByhvnjOiM("toggle off");
			}
		}
	}

	public bool RelayRunning
	{
		get
		{
			if (qSkyRM4UQoC != null)
			{
				return RelayPort != 0;
			}
			return false;
		}
	}

	public CombatModeFilter? Filter { get; set; }

	public bool CombatUpstream { get; set; }

	public Action<string>? Notice;

	public long Rewritten;

	public long HijackedFrames;

	public long OutFrames;

	public long DroppedSceneFrames;

	public long OutScene;

	public long HijackTries;

	public long DroppedFrames;

	public long RewriteErrors;

	private nint oRTyRqogUSi;

	private nint IPKyRvQd79f;

	private nint JF6yRBhYSWp;

	private ushort BonyRjsCoqP;

	private byte[]? XoxyRZnCmPM;

	private uint Ci6yRUc4Qui;

	private long WvdyRmjRo96;

	private long hCSyRtXqCSg;

	private long ixAyRwxKLNg;

	public bool SendHooked => YryyRugOK6q != IntPtr.Zero;

	public bool WsaSendHooked => originalWsaSend != IntPtr.Zero;

	public bool HasSocket => oRTyRqogUSi != IntPtr.Zero;

	public string Diag => $"hooked={Hooked} send={SendHooked} wsasend={WsaSendHooked} sock={HasSocket} bat=0x{JF6yRBhYSWp:X} inj=0x{IPKyRvQd79f:X} in={Frames} out={OutFrames} scn={OutScene} try={HijackTries} hit={HijackedFrames} drop={DroppedSceneFrames}";

	public uint LastUin { get; private set; }

	public bool CanInject => IPKyRvQd79f != IntPtr.Zero;

	public long IdleMs
	{
		get
		{
			long num = Math.Max(Interlocked.Read(in WvdyRmjRo96), Interlocked.Read(in hCSyRtXqCSg));
			if (num != 0)
			{
				return Environment.TickCount64 - num;
			}
			return long.MaxValue;
		}
	}

	public ushort WireVersion => BonyRjsCoqP;

	public ushort SceneHijackTarget { get; set; }

	[CompilerGenerated]
	private Func<uint, uint>? vNdyRXY4DCy;

	public byte[]? ActivityPushStub { get; set; }

	public byte[]? ActivityStub { get; set; }

	public byte[]? TaskStub { get; set; }

	public byte[]? NewsStub { get; set; }

	public RemodelConfig? Remodel { get; set; }

	public byte[]? TaskListStub { get; set; }

	public byte? ForceCanCombat { get; set; }

	public ushort SuppressScene { get; private set; }

	private long C9LyRTQ7eWj;

	public long RoutineMuteUntil;

	public int RoutineMutedFrames;

	public const int AnimBlockExperience = 1;

	public const int AnimBlockTalent = 2;

	public const int AnimBlockInteract = 4;

	public const int AnimBlockCritical = 8;

	public const int AnimBlockChange = 16;

	public volatile int AnimBlock;

	public int PendingChatAcks;

	public long LastChatInjectAt;

	private volatile RoomConnection? bPayRAROQev;

	private nint cf9yR1Y7Rdp;

	public const uint SceneSerial = 1297630810u;

	public bool VipImitation { get; set; }

	public bool SwapFixEnabled { get; set; }

	public SwapFixView? SwapFixState;

	public long SwapFixHits;

	private bool CejyQb7VPhA;

	private readonly ConcurrentQueue<string> ThbyQyiL7UW;

	public bool VipHealFix { get; set; }

	public long VipHealFakedAt;

	public long PendingFakeVipHealAt;

	private readonly ConcurrentQueue<(byte[], long)> wyQyQHhIpbX;

	private readonly ConcurrentQueue<byte[]> gXlyQ07gg7r;

	public volatile bool ReplayActive;

	public int ReplayPings;

	public int PendingInboundCount => wyQyQHhIpbX.Count;

	public int ReplayPending => gXlyQ07gg7r.Count;

	public int RealIsVip { get; private set; }

	[CompilerGenerated]
	private Action<int>? l6GyQunXk62;

	public const uint InjSerial = 1297630810u;

	public bool Hooked { get; private set; }

	public string LastError { get; private set; }

	public string ModuleName { get; private set; }

	public long OverlappedSkipped;

	private static readonly bool vH4yQ6kPThX;

	private static readonly bool tQIyQoIUR1w;

	[CompilerGenerated]
	private bool Ml7yQMXuF3K;

	[CompilerGenerated]
	private bool y4UyQSjVfJ5;

	[CompilerGenerated]
	private Action<uint, bool>? lmByQxxFueI;

	private PendingChallenge? W7myQcBeZhf;

	private LocalChallengeDecline? ENtyQrWPa4M;

	public long Bytes => Interlocked.Read(in nfmyRillfyL);

	public long Frames => Interlocked.Read(in HoDyRFDTvty);

	public event Action<Adf.Frame>? Frame
	{
		[CompilerGenerated]
		add
		{
			Action<Adf.Frame> action = cCryR3ntFpc;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref cCryR3ntFpc, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Adf.Frame> action = cCryR3ntFpc;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref cCryR3ntFpc, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<nint, Adf.Frame>? FrameFrom
	{
		[CompilerGenerated]
		add
		{
			Action<nint, Adf.Frame> action = RRayRVfpZTv;
			Action<nint, Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<nint, Adf.Frame> value2 = (Action<nint, Adf.Frame>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref RRayRVfpZTv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<nint, Adf.Frame> action = RRayRVfpZTv;
			Action<nint, Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<nint, Adf.Frame> value2 = (Action<nint, Adf.Frame>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref RRayRVfpZTv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Adf.Frame>? FrameSent
	{
		[CompilerGenerated]
		add
		{
			Action<Adf.Frame> action = jZUyRly3mZx;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref jZUyRly3mZx, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Adf.Frame> action = jZUyRly3mZx;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref jZUyRly3mZx, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int>? RealVipKnown
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = l6GyQunXk62;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref l6GyQunXk62, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = l6GyQunXk62;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref l6GyQunXk62, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[DllImport("ws2_32.dll", SetLastError = true)]
	private static extern int send(nint s, nint buf, int len, int flags);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "LoadLibrary")]
	private static extern nint iMbyheGjaAf(string P_0);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern nint GetProcAddress(nint module, string name);

	internal Func<uint, bool>? CanRetryMatch
	{
		get => _canRetryMatch;
		set => _canRetryMatch = value;
	}

	[SpecialName]
	internal bool zVayX32KjZo()
	{
		return nBVyRO3AxUw;
	}

	[SpecialName]
	internal bool Re0yXlEH9m6()
	{
		if (GameRelayActive && IPKyRvQd79f != IntPtr.Zero)
		{
			return eYJyhweCSCy(IPKyRvQd79f) == $"127.0.0.1:{RelayPort}";
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void fuRyXkERg26(Action<bool>? value)
	{
		Action<bool> action = ao8yRd8yptg;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref ao8yRd8yptg, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	internal void fL6yXpFQS8s(Action<bool>? value)
	{
		Action<bool> action = ao8yRd8yptg;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref ao8yRd8yptg, value2, action2);
		}
		while ((object)action != action2);
	}

	internal void SetAutoContinueMatch(bool enabled)
	{
		if (_autoContinueMatch != enabled)
		{
			Interlocked.Increment(ref _matchRetryGeneration);
		}
		_autoContinueMatch = enabled;
		if (enabled)
		{
			X5CyhlGWi76();
		}
	}

	internal void wm2yhFJPckU(bool P_0, bool P_1)
	{
		iwZyR841EN9 = P_0;
		mXfyhaZ6rXZ(P_1);
		if (P_0 || P_1)
		{
			X5CyhlGWi76();
		}
	}

	internal void tZdyh7SpwA6(nint P_0, Adf.Frame P_1)
	{
		if (iwZyR841EN9 && !ReplayActive && P_0 == IPKyRvQd79f && LastUin != 0 && P_1.Head.Uin == LastUin && P_1.Head.CmdId == 722513 && LadderMatchRetryPolicy.TryReadElementTeamComplete(P_1.Body, out var P_2))
		{
			mXfyhaZ6rXZ(P_2);
		}
	}

	internal void sSIyhnKMiJj()
	{
		if (iwZyR841EN9)
		{
			mXfyhaZ6rXZ(P_0: false);
		}
	}

	private void mXfyhaZ6rXZ(bool P_0)
	{
		if (nBVyRO3AxUw != P_0)
		{
			nBVyRO3AxUw = P_0;
			Interlocked.Increment(ref _matchRetryGeneration);
			ao8yRd8yptg?.Invoke(P_0);
		}
	}

	private RelayDecision? IFcyh3BWckm(Adf.Frame P_0)
	{
		if (!nBVyRO3AxUw || ReplayActive || P_0.Head.CmdId != 722201 || LastUin == 0 || P_0.Head.Uin != LastUin)
		{
			return null;
		}
		ThbyQyiL7UW.Enqueue("您正处于系别赛模式，天梯匹配为锁定状态。");
		return RelayDecision.Replace(LadderMatchRetryPolicy.CreateLadderLockedReply(P_0));
	}

	private void ilWyhVHY7Ux(RelaySessionInfo P_0)
	{
		Q2jyXH52PbB($"relay #{P_0.Id} {P_0.Kind} {P_0.Target} up={P_0.UpFrames} down={P_0.DownFrames} err={P_0.Error}");
		if (P_0.Error == null)
		{
			Interlocked.Exchange(ref BkLyRcyKQj4, 0);
		}
		else if (Interlocked.Increment(ref BkLyRcyKQj4) >= 5 && !olPyRr5QM03)
		{
			olPyRr5QM03 = true;
			RelayPort = 0;
			Q2jyXH52PbB("game relay auto-disabled after 5 consecutive failures (new connects go direct)");
		}
	}

	public SocketTap()
	{
		d2dyRoZw4Ns = new Dictionary<nint, AdfStream>();
		ixAyRwxKLNg = 1073741824L;
		this.SwapFixEnabled = true;
		ThbyQyiL7UW = new ConcurrentQueue<string>();
		wyQyQHhIpbX = new ConcurrentQueue<(byte[], long)>();
		gXlyQ07gg7r = new ConcurrentQueue<byte[]>();
		this.RealIsVip = -1;
		this.LastError = "";
		this.ModuleName = "";
		bool flag = Environment.GetEnvironmentVariable("TIANJI_GAME_RELAY") == "1";
		bool flag2 = false;
		try
		{
			flag2 = ApplicationStartup.GetConfig().GameRelay;
			_autoContinueMatch = ApplicationStartup.GetConfig().AutoContinueMatch;
			if (_autoContinueMatch)
			{
				_matchRetryGeneration = 1;
			}
			iwZyR841EN9 = ApplicationStartup.GetConfig().ElementAutoManagement;
			nBVyRO3AxUw = !iwZyR841EN9 && ApplicationStartup.GetConfig().LockLadderInElementMode;
		}
		catch
		{
		}
		bool flag3 = false;
		try
		{
			flag3 = ApplicationStartup.GetConfig().ResistSwapRefresh;
		}
		catch
		{
		}
		string environmentVariable = Environment.GetEnvironmentVariable("TIANJI_RESIST");
		if (environmentVariable == "0")
		{
			flag3 = false;
		}
		else if (environmentVariable == "1")
		{
			flag3 = true;
		}
		if (flag3)
		{
			wJ2yR4OHVA4 = new ResistSwapRefreshGate
			{
				Enabled = true
			};
		}
		if (!(Environment.GetEnvironmentVariable("TIANJI_RELAY_OFF") == "1"))
		{
			if (flag || flag2 || flag3 || _autoContinueMatch || iwZyR841EN9 || nBVyRO3AxUw || Environment.GetEnvironmentVariable("TIANJI_RELAY") == "1")
			{
				X5CyhlGWi76();
			}
		}
		else
		{
			RelayPort = 0;
			Q2jyXH52PbB("relay disabled by TIANJI_RELAY_OFF=1");
		}
	}

	private void X5CyhlGWi76()
	{
		if (qSkyRM4UQoC != null)
		{
			return;
		}
		try
		{
			CallbackScope65_0 CS_0024_003C_003E8__locals7 = new CallbackScope65_0();
			CS_0024_003C_003E8__locals7.vy10vZipt6Y = this;
			CS_0024_003C_003E8__locals7.nrg0vjxBkIi = new SceneReplyForge(AppConfig.OwnPath("theater_reply.bin"));
			qSkyRM4UQoC = new AdfRelay(new AdfRelayOptions
			{
				Port = 0,
				Policy = new AdfRelayPolicy
				{
					ClientFrame = (Adf.Frame f) => CS_0024_003C_003E8__locals7.vy10vZipt6Y.IFcyh3BWckm(f) ?? CS_0024_003C_003E8__locals7.nrg0vjxBkIi.OnClientFrame(f),
					ServerFrame = (Adf.Frame f) => CS_0024_003C_003E8__locals7.vy10vZipt6Y.evXyhIgAmvm(f) ?? CS_0024_003C_003E8__locals7.nrg0vjxBkIi.OnServerFrame(f)
				},
				ResolveTarget = (IPEndPoint ep) => RelayTargetRegistry.Resolve(ep),
				GetMatchRetryGeneration = GetMatchRetryGeneration,
				MatchRetryNotice = ThbyQyiL7UW.Enqueue,
				HoldInboundMs = mFmyhWEMnJx,
				HoldLog = buByhvnjOiM
			});
			SceneForge = CS_0024_003C_003E8__locals7.nrg0vjxBkIi;
			RelayPort = qSkyRM4UQoC.Port;
			qSkyRM4UQoC.SessionCompleted += ilWyhVHY7Ux;
			Q2jyXH52PbB($"game relay listen 127.0.0.1:{RelayPort} ports={string.Join(",", AelyRxqMGZ8)}");
		}
		catch (Exception ex)
		{
			LastError = "relay: " + ex.Message;
			Q2jyXH52PbB(LastError);
		}
	}

	private RelayDecision? evXyhIgAmvm(Adf.Frame P_0)
	{
		ResistSwapRefreshGate resistSwapRefreshGate = wJ2yR4OHVA4;
		if (resistSwapRefreshGate == null)
		{
			return null;
		}
		if (!resistSwapRefreshGate.TryInterceptRound0(in P_0, out var message))
		{
			return null;
		}
		byte[] array;
		try
		{
			array = new CombatWriter().I32(-1).Str(message).ToArray();
		}
		catch (Exception ex)
		{
			buByhvnjOiM("round0 build failed: " + ex.Message);
			return null;
		}
		Adf.Frame toClient = Adf.Create(720897u, P_0.Head.Uin, 0u, array, 19167);
		buByhvnjOiM($"round0 intercepted uin={P_0.Head.Uin} reply={20 + array.Length}B");
		ThbyQyiL7UW.Enqueue("检测到对方恶意卡匹配（0 回合判负），已为您拦截");
		return RelayDecision.Replace(toClient);
	}

	private int mFmyhWEMnJx(Adf.Frame P_0)
	{
		ResistSwapRefreshGate resistSwapRefreshGate = wJ2yR4OHVA4;
		if (resistSwapRefreshGate == null)
		{
			return 0;
		}
		long tickCount = Environment.TickCount64;
		int num = resistSwapRefreshGate.Decide(in P_0, tickCount);
		if (P_0.Head.CmdId == 720897)
		{
			buByhvnjOiM($"start type={(resistSwapRefreshGate.Protected ? "17/21" : "other")} protected={(resistSwapRefreshGate.Protected ? 1 : 0)} my={resistSwapRefreshGate.MyActive} rival={resistSwapRefreshGate.RivalActive}");
			return 0;
		}
		if (P_0.Head.CmdId == 720903 && resistSwapRefreshGate.Protected)
		{
			buByhvnjOiM("swap-refresh");
		}
		if (num <= 0)
		{
			if (P_0.Head.CmdId == 720900 && resistSwapRefreshGate.Protected)
			{
				buByhvnjOiM($"round -> no hold (my={resistSwapRefreshGate.MyActive} rival={resistSwapRefreshGate.RivalActive})");
			}
		}
		else
		{
			buByhvnjOiM($"round-end hold {num}ms len={20 + P_0.Body.Length} my={resistSwapRefreshGate.MyActive} rival={resistSwapRefreshGate.RivalActive}");
			if (resistSwapRefreshGate.TakeNotice())
			{
				string text = (string.IsNullOrEmpty(resistSwapRefreshGate.RivalName) ? "对方" : ("对方「" + resistSwapRefreshGate.RivalName + "」"));
				ThbyQyiL7UW.Enqueue("检测到" + text + "试图卡「换宠刷新」，已为您抵御（回合结束帧延后交付）");
			}
		}
		return num;
	}

	internal long WPJyhqy5fih()
	{
		return wJ2yR4OHVA4?.TakeLastHoldMs(Environment.TickCount64) ?? 0;
	}

	internal static void buByhvnjOiM(string P_0)
	{
		try
		{
			string text = Path.Combine(Path.GetTempPath(), "mx_resist.log");
			lock (kxDyRejArIM)
			{
				FileInfo fileInfo = new FileInfo(text);
				if (fileInfo.Exists && fileInfo.Length > 262144)
				{
					rdvyX0EaS8a(text);
				}
				File.AppendAllText(text, $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
			}
		}
		catch
		{
		}
	}

	[DllImport("ws2_32.dll", EntryPoint = "getpeername", SetLastError = true)]
	private static extern int AHqyhBV1SPh(nint P_0, byte[] P_1, ref int P_2);

	[DllImport("ws2_32.dll", EntryPoint = "getsockname", SetLastError = true)]
	private static extern int wJiyhjaswGv(nint P_0, byte[] P_1, ref int P_2);

	[DllImport("ws2_32.dll", EntryPoint = "WSAIoctl", SetLastError = true)]
	private static extern int bwRyhZJB5rD(nint P_0, uint P_1, ref uint P_2, uint P_3, [Out] byte[] P_4, uint P_5, out uint P_6, nint P_7, nint P_8);

	[DllImport("ws2_32.dll", EntryPoint = "shutdown")]
	private static extern int xrRyhUTDsjs(nint P_0, int P_1);

	[DllImport("ws2_32.dll", EntryPoint = "WSAGetLastError")]
	private static extern int vesyhmVll6s();

	[DllImport("ws2_32.dll", EntryPoint = "WSASetLastError")]
	private static extern void NQ2yhtarSrJ(int P_0);

	private static string eYJyhweCSCy(nint P_0)
	{
		try
		{
			byte[] array = new byte[28];
			int P_1 = array.Length;
			if (AHqyhBV1SPh(P_0, array, ref P_1) == 0 && P_1 >= 8)
			{
				int value = (array[2] << 8) | array[3];
				return $"{array[4]}.{array[5]}.{array[6]}.{array[7]}:{value}";
			}
			return "?";
		}
		catch
		{
			return "?";
		}
	}

	private static bool SUQyhCf0U8w(nint P_0, int P_1)
	{
		if (P_1 >= 2 && P_0 != IntPtr.Zero && Marshal.ReadByte(P_0) == 149)
		{
			return Marshal.ReadByte(P_0, 1) == 39;
		}
		return false;
	}

	private static string poEyhh5lSAu(nint P_0, int P_1)
	{
		try
		{
			int num = Math.Min(8, P_1);
			StringBuilder stringBuilder = new StringBuilder(num * 2);
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append(Marshal.ReadByte(P_0, i).ToString("X2"));
			}
			return stringBuilder.ToString();
		}
		catch
		{
			return "?";
		}
	}

	[SpecialName]
	internal long uuMyXvoawtn()
	{
		nint jF6yRBhYSWp = JF6yRBhYSWp;
		return ((IntPtr)jF6yRBhYSWp).ToInt64();
	}

	[SpecialName]
	[CompilerGenerated]
	internal Func<uint, uint>? NlWyXjGsPWO()
	{
		return vNdyRXY4DCy;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void OipyXZKwGQg(Func<uint, uint>? P_0)
	{
		vNdyRXY4DCy = P_0;
	}

	public void SuppressSceneArrival(ushort scene, int ms)
	{
		SuppressScene = scene;
		C9LyRTQ7eWj = Environment.TickCount64 + ms;
	}

	public void RememberSceneSocket(nint s)
	{
		if (s == IntPtr.Zero)
		{
			return;
		}
		IPKyRvQd79f = s;
		if (ReplayActive)
		{
			return;
		}
		int p_ = vesyhmVll6s();
		try
		{
			int num = QIiyXYa0vG2(s);
			RoomConnection roomConnection = bPayRAROQev;
			if (num != 0 && ((object)roomConnection == null || roomConnection.kxA0qvGbEq8() != s || roomConnection.K0Z0qZ81fZP() != num || roomConnection.AbB0qCnIfb0))
			{
				bPayRAROQev = new RoomConnection(s, num);
			}
		}
		finally
		{
			NQ2yhtarSrJ(p_);
		}
	}

	public void ClearSceneSocket()
	{
		bPayRAROQev = null;
		IPKyRvQd79f = IntPtr.Zero;
		JF6yRBhYSWp = IntPtr.Zero;
	}

	internal bool mjPyhXUoxrj()
	{
		RoomConnection roomConnection = bPayRAROQev;
		if ((object)roomConnection == null)
		{
			return false;
		}
		if (!roomConnection.AbB0qCnIfb0)
		{
			uint P_ = 0u;
			byte[] array = new byte[128];
			uint P_2;
			int num = bwRyhZJB5rD(roomConnection.kxA0qvGbEq8(), 3623878695u, ref P_, 4u, array, (uint)array.Length, out P_2, IntPtr.Zero, IntPtr.Zero);
			bool flag2;
			if (num == 0 && P_2 >= 4)
			{
				bool flag;
				switch (BitConverter.ToUInt32(array, 0))
				{
				default:
					flag = false;
					break;
				case 0u:
				case 5u:
				case 6u:
				case 7u:
				case 8u:
				case 9u:
				case 10u:
					flag = true;
					break;
				}
				flag2 = flag;
			}
			else if (num == 0 || !YugyhRVvZ5W(Marshal.GetLastWin32Error()))
			{
				byte[] array2 = new byte[28];
				int P_3 = array2.Length;
				flag2 = AHqyhBV1SPh(roomConnection.kxA0qvGbEq8(), array2, ref P_3) != 0 && YugyhRVvZ5W(Marshal.GetLastWin32Error());
			}
			else
			{
				flag2 = true;
			}
			int num2 = QIiyXYa0vG2(roomConnection.kxA0qvGbEq8());
			if (flag2 || (num2 != 0 && num2 != roomConnection.K0Z0qZ81fZP()))
			{
				roomConnection.AbB0qCnIfb0 = true;
			}
		}
		if ((object)roomConnection == bPayRAROQev)
		{
			return roomConnection.AbB0qCnIfb0;
		}
		return false;
	}

	private static bool YugyhRVvZ5W(int P_0)
	{
		return (P_0 == 10038 || (uint)(P_0 - 10053) <= 1u || P_0 == 10057) ? true : false;
	}

	internal bool A0cyhQmNbFB()
	{
		nint iPKyRvQd79f = IPKyRvQd79f;
		if (iPKyRvQd79f != IntPtr.Zero && eYJyhweCSCy(iPKyRvQd79f) != "?")
		{
			return xrRyhUTDsjs(iPKyRvQd79f, 2) == 0;
		}
		return false;
	}

	public void RememberBattleSocket(nint s)
	{
		if (s != IntPtr.Zero)
		{
			JF6yRBhYSWp = s;
		}
	}

	private void lG4yhNhsOUx(nint P_0, uint P_1)
	{
		oRTyRqogUSi = P_0;
		if (GameRelayActive && P_0 != IntPtr.Zero && P_0 != cf9yR1Y7Rdp)
		{
			cf9yR1Y7Rdp = P_0;
			string text = eYJyhweCSCy(P_0);
			if (!text.StartsWith("127.", StringComparison.Ordinal))
			{
				Q2jyXH52PbB("game socket " + text + " NOT relayed (connect hook missed?)");
			}
		}
		if (P_1 != 0)
		{
			if (LastUin != 0 && P_1 != LastUin)
			{
				RealIsVip = -1;
			}
			LastUin = P_1;
			MimiIdentity.SetQq(P_1);
			MimiIdentity.SetGameUin(P_1);
		}
	}

	public bool Inject(uint cmdId, byte[] body)
	{
		return Inject(cmdId, body, (uint)Interlocked.Increment(ref ixAyRwxKLNg));
	}

	public bool InjectHealPet(int species, int idx, byte type = 2, uint item = 0u)
	{
		bool result = false;
		nint num = ((IPKyRvQd79f == IntPtr.Zero) ? oRTyRqogUSi : IPKyRvQd79f);
		nint num2 = num;
		if (num2 != IntPtr.Zero && LastUin != 0)
		{
			byte[] array = new byte[12];
			BinaryPrimitives.WriteUInt32BigEndian(array, (uint)species);
			array[4] = (byte)(idx + 1);
			array[5] = type;
			BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(6), item);
			BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(10), 1);
			byte[] array2 = Adf.Create(720911u, LastUin, 1297630810u, array, 0).ToBytes();
			GCHandle gCHandle = GCHandle.Alloc(array2, GCHandleType.Pinned);
			try
			{
				int num3 = 0;
				while (true)
				{
					if (num3 >= array2.Length)
					{
						result = true;
						break;
					}
					int num4 = send(num2, gCHandle.AddrOfPinnedObject() + num3, array2.Length - num3, 0);
					if (num4 <= 0)
					{
						result = false;
						break;
					}
					num3 += num4;
				}
			}
			finally
			{
				gCHandle.Free();
			}
			return result;
		}
		return false;
	}

	public bool InjectAllRecover()
	{
		nint num = ((IPKyRvQd79f != IntPtr.Zero) ? IPKyRvQd79f : oRTyRqogUSi);
		if (num != IntPtr.Zero && LastUin != 0)
		{
			byte[] array = Adf.Create(720920u, LastUin, 1297630810u, new byte[4], 0).ToBytes();
			GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			bool result;
			try
			{
				int num2 = 0;
				while (true)
				{
					if (num2 >= array.Length)
					{
						result = true;
						break;
					}
					int num3 = send(num, gCHandle.AddrOfPinnedObject() + num2, array.Length - num2, 0);
					if (num3 > 0)
					{
						num2 += num3;
						continue;
					}
					result = false;
					break;
				}
			}
			finally
			{
				gCHandle.Free();
			}
			return result;
		}
		return false;
	}

	public bool InjectUseItem(int species, int idx, uint itemId)
	{
		nint num = ((IPKyRvQd79f != IntPtr.Zero) ? IPKyRvQd79f : oRTyRqogUSi);
		if (num != IntPtr.Zero)
		{
			bool result = false;
			if (LastUin != 0)
			{
				byte[] array = new byte[12];
				BinaryPrimitives.WriteUInt32BigEndian(array, (uint)species);
				array[4] = (byte)(idx + 1);
				array[5] = 1;
				BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(6), itemId);
				BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(10), 1);
				byte[] array2 = Adf.Create(720911u, LastUin, 1297630810u, array, 0).ToBytes();
				GCHandle gCHandle = GCHandle.Alloc(array2, GCHandleType.Pinned);
				try
				{
					int num2 = 0;
					while (true)
					{
						if (num2 >= array2.Length)
						{
							result = true;
							break;
						}
						int num3 = send(num, gCHandle.AddrOfPinnedObject() + num2, array2.Length - num2, 0);
						if (num3 <= 0)
						{
							result = false;
							break;
						}
						num2 += num3;
					}
				}
				finally
				{
					gCHandle.Free();
				}
				return result;
			}
		}
		return false;
	}

	public bool InjectBatch(IReadOnlyList<(uint Cmd, byte[] Body, uint Serial)> frames)
	{
		nint num = ((IPKyRvQd79f == IntPtr.Zero) ? oRTyRqogUSi : IPKyRvQd79f);
		if (num != IntPtr.Zero && LastUin != 0 && frames.Count != 0)
		{
			int num2 = 0;
			List<byte[]> list = new List<byte[]>(frames.Count);
			foreach (var frame in frames)
			{
				byte[] array = Adf.Create(frame.Cmd, LastUin, frame.Serial, frame.Body, 0).ToBytes();
				list.Add(array);
				num2 += array.Length;
			}
			byte[] array2 = new byte[num2];
			int num3 = 0;
			foreach (byte[] item in list)
			{
				item.CopyTo(array2, num3);
				num3 += item.Length;
			}
			return TrySendSceneFrame(array2, "batch");
		}
		return false;
	}

	public void ResetSwapFixNotice()
	{
		CejyQb7VPhA = false;
	}

	public bool TryTakeThreadNotice(out string notice)
	{
		return ThbyQyiL7UW.TryDequeue(out notice);
	}

	private bool zamyh2mBPPU(nint P_0, byte[] P_1)
	{
		if (SwapFixEnabled && !ReplayActive)
		{
			SwapFixView view = Volatile.Read(in SwapFixState);
			if (P_0 == JF6yRBhYSWp)
			{
				uint lastUin = LastUin;
				nint num = P_0;
				if (SwapFix.MatchesConnection(view, lastUin, ((IntPtr)num).ToInt64(), ReplayActive))
				{
					if (SwapFix.TryPatch(P_1, view, Environment.TickCount64, out var hit, delegate(SwapFixHit h)
					{
						ExceptionDiagnostics.neggxWHy6IB("battle_action_index_correction", ExceptionDiagnostics.SFPgxqJyY4E(("type", h.Type), ("fromIndex", h.FlashIdx), ("toIndex", h.RealIdx), ("requestedValue", h.OldValue), ("sentValue", h.NewValue)));
					}))
					{
						Interlocked.Increment(ref SwapFixHits);
						Q2jyXH52PbB($"swap-fix type={hit.Type} idx {hit.FlashIdx}->{hit.RealIdx} value {hit.OldValue}->{hit.NewValue}");
						if (!CejyQb7VPhA)
						{
							CejyQb7VPhA = true;
							try
							{
								Notice?.Invoke("检测到卡模状态，已校正出战位；保留所选技能和换宠目标");
							}
							catch
							{
							}
						}
						return true;
					}
					return false;
				}
			}
			return false;
		}
		return false;
	}

	public void QueueInbound(byte[] frame)
	{
		if (frame != null && frame.Length > 20)
		{
			wyQyQHhIpbX.Enqueue((frame, Environment.TickCount64));
		}
	}

	public void ReplayEnqueue(byte[] frame)
	{
		gXlyQ07gg7r.Enqueue(frame);
	}

	public void ReplayClear()
	{
		byte[] result;
		while (gXlyQ07gg7r.TryDequeue(out result))
		{
		}
		Interlocked.Exchange(ref ReplayPings, 0);
	}

	public bool ReplayPing()
	{
		if (LastUin != 0 && IPKyRvQd79f != IntPtr.Zero)
		{
			byte[] p_ = Adf.Create(196741u, LastUin, 0u, Array.Empty<byte>(), 0).ToBytes();
			if (TrySendSceneFrame(p_))
			{
				Interlocked.Increment(ref ReplayPings);
				return true;
			}
			return false;
		}
		return false;
	}

	public bool InjectFrameBytes(byte[] frame, string origin = "frame")
	{
		if (CanInject && frame != null && frame.Length >= 20)
		{
			try
			{
				byte[] array = (byte[])frame.Clone();
				if (LastUin != 0)
				{
					BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(8), LastUin);
				}
				BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(2), 0);
				uint value = ((BinaryPrimitives.ReadUInt32BigEndian(array.AsSpan(4)) != 720897) ? 1297630810u : 0u);
				BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(12), value);
				nint num = ((JF6yRBhYSWp != IntPtr.Zero) ? JF6yRBhYSWp : IPKyRvQd79f);
				if (num == IntPtr.Zero)
				{
					return false;
				}
				bool flag = TrySendFrame(num, array, origin);
				if (flag)
				{
					Interlocked.Increment(ref OutFrames);
				}
				return flag;
			}
			catch
			{
				Interlocked.Increment(ref RewriteErrors);
				return false;
			}
		}
		return false;
	}

	public bool InjectSceneChange(ushort from, ushort to, ushort? sceneVersion = null)
	{
		if (IPKyRvQd79f != IntPtr.Zero && LastUin != 0)
		{
			if (SceneForge == null)
			{
				TheaterTrace.Request(from, to, 1297630810u, forged: false, "inject");
			}
			try
			{
				File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_scene.log"), $"{DateTime.Now:HH:mm:ss.fff} inject from={from} to={to} relay={(GameRelayActive ? 1 : 0)}\n");
			}
			catch
			{
			}
			byte[] xoxyRZnCmPM = XoxyRZnCmPM;
			if (xoxyRZnCmPM == null || xoxyRZnCmPM.Length < 24 || (sceneVersion.HasValue && xoxyRZnCmPM.Length != 30))
			{
				byte[] array = LiveProto.BuildChangeScene(from, to, sceneVersion ?? 1);
				byte[] p_ = Adf.Create(196612u, LastUin, 1297630810u, array, 0).ToBytes();
				return TrySendSceneFrame(p_);
			}
			byte[] array2 = (byte[])xoxyRZnCmPM.Clone();
			Span<byte> destination = array2.AsSpan(20);
			if (!sceneVersion.HasValue)
			{
				BinaryPrimitives.WriteUInt16BigEndian(destination, from);
				BinaryPrimitives.WriteUInt16BigEndian(destination.Slice(2, destination.Length - 2), to);
			}
			else
			{
				ushort valueOrDefault = sceneVersion.GetValueOrDefault();
				LiveProto.BuildChangeScene(from, to, valueOrDefault).CopyTo(destination);
			}
			BinaryPrimitives.WriteUInt32BigEndian(array2.AsSpan(8), LastUin);
			return TrySendSceneFrame(array2);
		}
		return false;
	}

	public bool RequestRoleList(ushort scene)
	{
		if (scene != 0 && LastUin != 0 && IPKyRvQd79f != IntPtr.Zero)
		{
			byte[] array = new byte[2];
			BinaryPrimitives.WriteUInt16BigEndian(array, scene);
			byte[] p_ = Adf.Create(196611u, LastUin, 0u, array, 0).ToBytes();
			return TrySendSceneFrame(p_);
		}
		return false;
	}

	private bool TrySendSceneFrame(byte[] frame, string origin = "raw_buffer")
	{
		return TrySendFrame(IPKyRvQd79f, frame, origin, retryWouldBlock: true);
	}

	private static bool TrySendFrame(nint socket, byte[] frame, string origin, bool retryWouldBlock = false)
	{
		GCHandle pinnedFrame = GCHandle.Alloc(frame, GCHandleType.Pinned);
		int bytesSent = 0;
		try
		{
			long deadline = Environment.TickCount64 + 300;
			while (bytesSent < frame.Length)
			{
				int written = send(socket, pinnedFrame.AddrOfPinnedObject() + bytesSent, frame.Length - bytesSent, 0);
				if (written > 0)
				{
					bytesSent += written;
					continue;
				}
				if (!retryWouldBlock || Marshal.GetLastWin32Error() != 10035 || Environment.TickCount64 >= deadline)
				{
					return false;
				}
				Thread.Sleep(1);
			}
			return true;
		}
		finally
		{
			pinnedFrame.Free();
			BattleActionRequestDiagnostics.Hg4gMZpdYEV(frame, bytesSent, origin);
		}
	}
	public bool StartWildBattle(uint rivalId)
	{
		if (LastUin == 0 || JF6yRBhYSWp != IntPtr.Zero)
		{
			return false;
		}
		byte[] array = new byte[9] { 1, 0, 0, 0, 0, 0, 0, 0, 0 };
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(1), rivalId);
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(5), 0u);
		return Inject(720897u, array, 0u);
	}

	public bool SendBattleReady()
	{
		return Inject(720898u, new byte[4], 1297630810u);
	}

	public bool Inject(uint cmdId, byte[] body, uint serial, bool sceneOnly = false, string origin = "direct_inject")
	{
		if (!CanInject || LastUin == 0)
		{
			return false;
		}

		nint socket = !sceneOnly && JF6yRBhYSWp != IntPtr.Zero ? JF6yRBhYSWp : IPKyRvQd79f;
		if (socket == IntPtr.Zero)
		{
			return false;
		}

		try
		{
			ushort version = cmdId >> 8 == 2822 ? BonyRjsCoqP : (ushort)0;
			byte[] frame = Adf.Create(cmdId, LastUin, serial, body, version).ToBytes();
			return TrySendFrame(socket, frame, origin);
		}
		catch
		{
			Interlocked.Increment(ref RewriteErrors);
			return false;
		}
	}
	public bool TryHook()
	{
		if (Hooked)
		{
			return true;
		}
		string P_;
		nint num = ImportAddressTableHook.Dgyyh4JIlFq(out P_);
		if (num != IntPtr.Zero)
		{
			ModuleName = P_;
			u8LyR6a5chr = this;
			if (dejyXfGcAGN == null)
			{
				dejyXfGcAGN = HA6yhp4bOge;
			}
			if (cv4yXzYosnA == null)
			{
				cv4yXzYosnA = xCfyhshTTGd;
			}
			if (x6tyRgv6Qy6 == null)
			{
				SocketConnectCallback socketConnectCallback = Gq6yXDqyA2e;
				x6tyRgv6Qy6 = socketConnectCallback;
			}
			if (SLuyRHSKM5n == null)
			{
				SLuyRHSKM5n = FBqyXJWK66k;
			}
			if (sTUyRb2w3NK == null)
			{
				sTUyRb2w3NK = KKayXP29RrY;
			}
			if (W5tyRyyNDhR == null)
			{
				W5tyRyyNDhR = ANIyXSdK6RE;
			}
			nint module = iMbyheGjaAf("ws2_32.dll");
			nint procAddress = GetProcAddress(module, "recv");
			nint procAddress2 = GetProcAddress(module, "WSARecv");
			nint procAddress3 = GetProcAddress(module, "send");
			nint procAddress4 = GetProcAddress(module, "WSASend");
			nint procAddress5 = GetProcAddress(module, "connect");
			nint procAddress6 = GetProcAddress(module, "WSAConnect");
			bool flag = false;
			if (procAddress != IntPtr.Zero)
			{
				flag |= ImportAddressTableHook.WCuyhDuCn2n(num, "WS2_32.dll", procAddress, cv4yXzYosnA, out sS7yREJC9jO);
			}
			if (procAddress2 != IntPtr.Zero)
			{
				flag |= ImportAddressTableHook.WCuyhDuCn2n(num, "WS2_32.dll", procAddress2, dejyXfGcAGN, out r0JyR0sgF97);
			}
			if (procAddress3 != IntPtr.Zero)
			{
				ImportAddressTableHook.WCuyhDuCn2n(num, "WS2_32.dll", procAddress3, sTUyRb2w3NK, out YryyRugOK6q);
			}
			if (procAddress4 != IntPtr.Zero)
			{
				ImportAddressTableHook.WCuyhDuCn2n(num, "WS2_32.dll", procAddress4, W5tyRyyNDhR, out originalWsaSend);
			}
			if (procAddress5 != IntPtr.Zero)
			{
				ImportAddressTableHook.WCuyhDuCn2n(num, "WS2_32.dll", procAddress5, x6tyRgv6Qy6, out zdmyRPc5EYq);
			}
			if (procAddress6 != IntPtr.Zero)
			{
				ImportAddressTableHook.WCuyhDuCn2n(num, "WS2_32.dll", procAddress6, SLuyRHSKM5n, out uJ9yRGC5gG2);
			}
			if (!flag)
			{
				flag = ImportAddressTableHook.mZ0yhJEn1nk(num, "WS2_32.dll", 16, cv4yXzYosnA, out sS7yREJC9jO);
			}
			Hooked = flag;
			if (!flag)
			{
				LastError = "WSARecv/recv 导入项没找到";
			}
			Q2jyXH52PbB($"hook ok={flag} module={P_} err={LastError}");
			return flag;
		}
		LastError = "Flash OCX 未加载";
		return false;
	}

	private static int HA6yhp4bOge(nint P_0, nint P_1, uint P_2, out uint P_3, ref uint P_4, nint P_5, nint P_6)
	{
		int num = Marshal.GetDelegateForFunctionPointer<WsaReceiveCallback>(r0JyR0sgF97)(P_0, P_1, P_2, out P_3, ref P_4, P_5, P_6);
		SocketTap socketTap = u8LyR6a5chr;
		if (Interlocked.Increment(ref IhWyR7WtpMc) <= 240)
		{
			Q2jyXH52PbB($"wsa rc={num} bytes={P_3} ovl={((P_5 != IntPtr.Zero) ? 1 : 0)} count={P_2} peer={eYJyhweCSCy(P_0)}");
		}
		try
		{
			if (num == 0 && P_3 != 0)
			{
				if (P_5 != IntPtr.Zero)
				{
					Interlocked.Increment(ref u8LyR6a5chr.OverlappedSkipped);
				}
				else
				{
					socketTap?.m0wyXLNOkG4(P_0, P_1, P_2, P_3);
					if (P_2 == 1 && P_1 != IntPtr.Zero)
					{
						nint num2 = Marshal.ReadIntPtr(P_1 + 8);
						int num3 = Marshal.ReadInt32(P_1);
						if (num2 != IntPtr.Zero && P_3 <= (uint)num3)
						{
							P_3 = (uint)ulOyXgLPQ6h(num2, (int)P_3, "wsa");
							P_3 = (uint)prEyXbhom7U(num2, (int)P_3, num3);
							P_3 = (uint)qslyXyY7IVj(P_0, num2, (int)P_3, num3);
							P_3 = (uint)cunyhTnkeDc(num2, (int)P_3, num3);
						}
					}
				}
			}
		}
		catch
		{
			JrwyXGLlIeI(socketTap);
		}
		return num;
	}

	private static int xCfyhshTTGd(nint P_0, nint P_1, int P_2, int P_3)
	{
		int num = Marshal.GetDelegateForFunctionPointer<SocketReceiveCallback>(sS7yREJC9jO)(P_0, P_1, P_2, P_3);
		if (u8LyR6a5chr != null)
		{
			Interlocked.Exchange(ref u8LyR6a5chr.hCSyRtXqCSg, Environment.TickCount64);
		}
		SocketTap socketTap = u8LyR6a5chr;
		if (Interlocked.Increment(ref IhWyR7WtpMc) <= 240)
		{
			Q2jyXH52PbB($"recv rc={num} peer={eYJyhweCSCy(P_0)} head={((num > 0 && P_1 != IntPtr.Zero) ? poEyhh5lSAu(P_1, num) : "-")}");
		}
		try
		{
			if (num > 0 && P_1 != IntPtr.Zero)
			{
				if (socketTap != null && num >= 20 && SUQyhCf0U8w(P_1, num))
				{
					socketTap.lG4yhNhsOUx(P_0, 0u);
				}
				socketTap?.QmoyX8wsRoB(P_0, P_1, num);
				num = ulOyXgLPQ6h(P_1, num, "recv");
				num = prEyXbhom7U(P_1, num, P_2);
				num = qslyXyY7IVj(P_0, P_1, num, P_2);
				num = cunyhTnkeDc(P_1, num, P_2);
			}
		}
		catch
		{
			JrwyXGLlIeI(socketTap);
		}
		return num;
	}

	private static int cunyhTnkeDc(nint P_0, int P_1, int P_2)
	{
		SocketTap socketTap = u8LyR6a5chr;
		if (socketTap == null || !socketTap.ReplayActive || P_0 == IntPtr.Zero)
		{
			return P_1;
		}
		if (P_1 < 20 || !SUQyhCf0U8w(P_0, P_1))
		{
			return P_1;
		}
		if (!socketTap.gXlyQ07gg7r.IsEmpty || Volatile.Read(in socketTap.ReplayPings) > 0)
		{
			byte[] array = new byte[P_1];
			Marshal.Copy(P_0, array, 0, P_1);
			if (!CombatModeWire.TryParseAll(array, out var frames))
			{
				return P_1;
			}
			List<byte[]> list = new List<byte[]>(frames.Count + 4);
			int num = 0;
			int num2 = 0;
			ushort num3 = (ushort)((frames.Count > 0) ? frames[0].Head.Version : 0);
			foreach (Adf.Frame item in frames)
			{
				if (item.Head.CmdId == 196741 && Volatile.Read(in socketTap.ReplayPings) > 0)
				{
					Interlocked.Decrement(ref socketTap.ReplayPings);
					num2++;
				}
				else
				{
					byte[] array2 = item.ToBytes();
					list.Add(array2);
					num += array2.Length;
				}
			}
			int num4 = 0;
			byte[] result;
			while (socketTap.gXlyQ07gg7r.TryPeek(out result) && num + result.Length <= P_2)
			{
				socketTap.gXlyQ07gg7r.TryDequeue(out var _);
				if (num3 != 0 && result.Length >= 4)
				{
					BinaryPrimitives.WriteUInt16BigEndian(result.AsSpan(2), num3);
				}
				list.Add(result);
				num += result.Length;
				num4++;
			}
			if (num != 0)
			{
				if (num2 != 0 || num4 != 0)
				{
					int num5 = 0;
					foreach (byte[] item2 in list)
					{
						Marshal.Copy(item2, 0, P_0 + num5, item2.Length);
						num5 += item2.Length;
					}
					if (num4 > 0)
					{
						Q2jyXH52PbB($"replay delivered={num4} swallowedPing={num2} rc={P_1}->{num} left={socketTap.gXlyQ07gg7r.Count} ver=0x{num3:X4} heads={string.Join(",", list.Select((byte[] x) => (x.Length < 8) ? "?" : Convert.ToHexString(x, 0, 8)))}");
					}
					return num;
				}
				return P_1;
			}
			return P_1;
		}
		return P_1;
	}

	private static bool OKmyhAHnVDk(byte[] P_0, out byte[] P_1, out int P_2)
	{
		List<Adf.Frame> frames = null;
		P_1 = P_0;
		P_2 = 0;
		int i;
		for (i = 0; i + 1 < P_0.Length && (P_0[i] != 149 || P_0[i + 1] != 39); i++)
		{
		}
		if (i + 20 > P_0.Length)
		{
			return false;
		}
		if (CombatModeWire.TryParseAll(P_0.AsSpan(i), out frames))
		{
			List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
			foreach (Adf.Frame item in frames)
			{
				uint cmdId = item.Head.CmdId;
				if (cmdId >= 720897 && cmdId <= 720904)
				{
					P_2++;
				}
				else
				{
					list.Add(item);
				}
			}
			if (P_2 != 0)
			{
				MemoryStream memoryStream = new MemoryStream();
				memoryStream.Write(P_0, 0, i);
				foreach (Adf.Frame item2 in list)
				{
					byte[] array = item2.ToBytes();
					memoryStream.Write(array, 0, array.Length);
				}
				P_1 = memoryStream.ToArray();
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool adOyh1HpgMx(SocketTap P_0, byte[] P_1, out byte[] P_2)
	{
		P_2 = P_1;
		int i;
		for (i = 0; i + 1 < P_1.Length && (P_1[i] != 149 || P_1[i + 1] != 39); i++)
		{
		}
		if (i + 20 > P_1.Length)
		{
			return false;
		}
		if (CombatModeWire.TryParseAll(P_1.AsSpan(i), out var frames))
		{
			if (frames.Exists(delegate(Adf.Frame f)
			{
				uint cmdId = f.Head.CmdId;
				return cmdId - 205913 <= 1;
			}))
			{
				bool flag = false;
				MemoryStream memoryStream = new MemoryStream();
				memoryStream.Write(P_1, 0, i);
				foreach (Adf.Frame item in frames)
				{
					bool flag2 = false;
					if (item.Head.CmdId == 205914 && RecruitWire.BodyHasTag(item.Body))
					{
						flag2 = true;
					}
					else if (item.Head.CmdId == 205913 && Volatile.Read(in P_0.PendingChatAcks) > 0)
					{
						if (Environment.TickCount64 - Interlocked.Read(in P_0.LastChatInjectAt) >= 5000)
						{
							Interlocked.Exchange(ref P_0.PendingChatAcks, 0);
						}
						else
						{
							flag2 = true;
						}
						if (flag2)
						{
							Interlocked.Decrement(ref P_0.PendingChatAcks);
						}
					}
					if (flag2)
					{
						flag = true;
						object obj = ((item.Head.CmdId == 205914) ? "chat" : "ack");
						string text = (string)obj;
						string text2 = "";
						bool ok;
						string reason;
						if (text == "chat" && RecruitWire.TryParseChat(item.Body, out var fromQq, out var _, out var text3))
						{
							text2 = $" from={fromQq} text={text3}";
						}
						else if (text == "ack" && RecruitWire.TryParseAck(item.Body, out ok, out reason))
						{
							text2 = $" ok={ok} {reason}";
						}
						Q2jyXH52PbB("recruit-chat hidden " + text + text2);
					}
					else
					{
						byte[] array = item.ToBytes();
						memoryStream.Write(array, 0, array.Length);
					}
				}
				if (flag)
				{
					P_2 = memoryStream.ToArray();
					Q2jyXH52PbB($"recruit-chat hidden rc={P_1.Length}->{P_2.Length}");
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	internal static bool VrIyhfFvwKF(byte[] P_0, int P_1, uint P_2, out byte[] P_3)
	{
		P_3 = P_0;
		int i;
		for (i = 0; i + 1 < P_0.Length && (P_0[i] != 149 || P_0[i + 1] != 39); i++)
		{
		}
		if (i + 20 <= P_0.Length)
		{
			if (CombatModeWire.TryParseAll(P_0.AsSpan(i), out var frames))
			{
				bool flag = false;
				MemoryStream memoryStream = new MemoryStream();
				memoryStream.Write(P_0, 0, i);
				foreach (Adf.Frame item in frames)
				{
					uint cmdId = item.Head.CmdId;
					byte[] array = item.ToBytes();
					if ((P_1 & 1) == 0 || cmdId != 720927)
					{
						if ((P_1 & 2) == 0 || cmdId != 720994)
						{
							if (cmdId != 720900 || (P_1 & 0x18) == 0)
							{
								if ((P_1 & 4) != 0)
								{
									bool flag2;
									switch (cmdId)
									{
									case 196614u:
									case 196618u:
									case 196620u:
									case 196621u:
									case 196622u:
										flag2 = true;
										break;
									default:
										flag2 = false;
										break;
									}
									if (flag2)
									{
										array = null;
									}
									else if (cmdId != 196623 || item.Body.Length < 4 || P_2 == 0 || BinaryPrimitives.ReadUInt32BigEndian(item.Body) == P_2)
									{
										if (cmdId == 196611 && P_2 != 0)
										{
											byte[] array2 = dydyhzIyMIH(item, P_2);
											if (array2 != null)
											{
												array = array2;
											}
										}
									}
									else
									{
										array = null;
									}
								}
							}
							else
							{
								byte[] array3 = CombatCodec.lIPgVbGbjt2(item.Body, (P_1 & 8) != 0, (P_1 & 0x10) != 0);
								if (item.Body != array3)
								{
									Adf.Frame frame = item;
									frame.Body = array3;
									array = frame.ToBytes();
									flag = true;
								}
							}
						}
						else
						{
							array = null;
						}
					}
					else
					{
						array = null;
					}
					if (array == null || array.Length != 20 + item.Body.Length)
					{
						flag = true;
					}
					if (array != null)
					{
						memoryStream.Write(array, 0, array.Length);
					}
				}
				if (flag && memoryStream.Length != 0)
				{
					P_3 = memoryStream.ToArray();
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static byte[]? dydyhzIyMIH(Adf.Frame P_0, uint P_1)
	{
		byte[] body = P_0.Body;
		if (body.Length < 10)
		{
			return null;
		}
		int num = (body[8] << 8) | body[9];
		if (num <= 1 || 10 + num * 181 != body.Length)
		{
			return null;
		}
		int num2 = -1;
		for (int i = 0; i < num; i++)
		{
			if (BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(10 + i * 181)) == P_1)
			{
				num2 = i;
				break;
			}
		}
		byte[] array = new byte[10 + ((num2 >= 0) ? 181 : 0)];
		Array.Copy(body, array, 10);
		array[8] = 0;
		array[9] = ((num2 >= 0) ? ((byte)1) : ((byte)0));
		if (num2 >= 0)
		{
			Array.Copy(body, 10 + num2 * 181, array, 10, 181);
		}
		return new Adf.Frame(new Adf.Head(P_0.Head.Version, P_0.Head.CmdId, P_0.Head.Uin, P_0.Head.Serial, 0, (ushort)array.Length), array).ToBytes();
	}

	private static int prEyXbhom7U(nint P_0, int P_1, int P_2)
	{
		SocketTap socketTap = u8LyR6a5chr;
		if (socketTap == null || P_0 == IntPtr.Zero)
		{
			return P_1;
		}
		long num = Interlocked.Read(in socketTap.PendingFakeVipHealAt);
		if (num == 0)
		{
			return P_1;
		}
		if (Environment.TickCount64 - num > 15000)
		{
			Interlocked.Exchange(ref socketTap.PendingFakeVipHealAt, 0L);
			Q2jyXH52PbB("vip-heal fake reply expired");
			return P_1;
		}
		if (P_1 < 20 || !SUQyhCf0U8w(P_0, P_1) || socketTap.LastUin == 0)
		{
			return P_1;
		}
		byte[] array = new byte[P_1];
		Marshal.Copy(P_0, array, 0, P_1);
		if (CombatModeWire.TryParseAll(array, out var frames) && frames.Exists((Adf.Frame f) => f.Head.CmdId == 720920))
		{
			Interlocked.Exchange(ref socketTap.PendingFakeVipHealAt, 0L);
			Q2jyXH52PbB("vip-heal fake reply cancelled: server replied");
			return P_1;
		}
		if (socketTap.RealIsVip != 0 && Environment.TickCount64 - num < 1200)
		{
			return P_1;
		}
		byte[] array2 = Adf.Create(720920u, socketTap.LastUin, 0u, new byte[6], 0).ToBytes();
		array2[2] = Marshal.ReadByte(P_0, 2);
		array2[3] = Marshal.ReadByte(P_0, 3);
		if (P_1 + array2.Length > P_2)
		{
			return P_1;
		}
		byte[] array3 = new byte[P_1];
		Marshal.Copy(P_0, array3, 0, P_1);
		if (!CombatModeWire.TryParseAll(array3, out var _))
		{
			return P_1;
		}
		Marshal.Copy(array2, 0, P_0 + P_1, array2.Length);
		Interlocked.Exchange(ref socketTap.PendingFakeVipHealAt, 0L);
		Q2jyXH52PbB($"vip-heal fake reply appended rc={P_1}->{P_1 + array2.Length}");
		return P_1 + array2.Length;
	}

	private static int qslyXyY7IVj(nint P_0, nint P_1, int P_2, int P_3)
	{
		SocketTap socketTap = u8LyR6a5chr;
		if (socketTap == null || P_1 == IntPtr.Zero)
		{
			return P_2;
		}
		LocalChallengeDecline localChallengeDecline = Volatile.Read(in socketTap.ENtyQrWPa4M);
		if (socketTap.wyQyQHhIpbX.IsEmpty && ((object)localChallengeDecline == null || localChallengeDecline.DyZ0vEYnr0K() != P_0))
		{
			return P_2;
		}
		if (P_2 < 20 || !SUQyhCf0U8w(P_1, P_2) || socketTap.LastUin == 0)
		{
			Q2jyXH52PbB($"inbound-queued skip: not-adf rc={P_2} uin={socketTap.LastUin}");
			return P_2;
		}
		byte[] array = new byte[P_2];
		Marshal.Copy(P_1, array, 0, P_2);
		if (CombatModeWire.TryParseAll(array, out var frames))
		{
			byte b = Marshal.ReadByte(P_1, 2);
			byte b2 = Marshal.ReadByte(P_1, 3);
			int num = P_2;
			int num2 = 0;
			if ((object)localChallengeDecline != null && localChallengeDecline.DyZ0vEYnr0K() == P_0)
			{
				bool flag = Environment.TickCount64 - localChallengeDecline.HSQ0voLVMAU() > 4000 || frames.Exists((Adf.Frame frame) => frame.Head.CmdId == 720897);
				if ((flag || localChallengeDecline.SA60vPZmtaA().Length <= P_3 - num) && (object)Interlocked.CompareExchange(ref socketTap.ENtyQrWPa4M, null, localChallengeDecline) == localChallengeDecline && !flag)
				{
					localChallengeDecline.SA60vPZmtaA()[2] = b;
					localChallengeDecline.SA60vPZmtaA()[3] = b2;
					Marshal.Copy(localChallengeDecline.SA60vPZmtaA(), 0, P_1 + num, localChallengeDecline.SA60vPZmtaA().Length);
					num += localChallengeDecline.SA60vPZmtaA().Length;
					num2++;
				}
			}
			(byte[], long) result;
			while (socketTap.wyQyQHhIpbX.TryDequeue(out result))
			{
				if (Environment.TickCount64 - result.Item2 <= 15000)
				{
					var (array2, _) = result;
					if (num + array2.Length > P_3)
					{
						Q2jyXH52PbB($"inbound-queued skip: cap rc={P_2} frame={array2.Length} cap={P_3}");
						socketTap.wyQyQHhIpbX.Enqueue(result);
						break;
					}
					if (array2.Length > 4)
					{
						array2[2] = b;
						array2[3] = b2;
					}
					Marshal.Copy(array2, 0, P_1 + num, array2.Length);
					num += array2.Length;
					num2++;
				}
			}
			if (num2 > 0)
			{
				Q2jyXH52PbB($"inbound-queued appended={num2} rc={P_2}->{num} left={socketTap.wyQyQHhIpbX.Count}");
			}
			return num;
		}
		Q2jyXH52PbB($"inbound-queued skip: partial rc={P_2}");
		return P_2;
	}

	private static int ulOyXgLPQ6h(nint P_0, int P_1, string P_2)
	{
		SocketTap socketTap = u8LyR6a5chr;
		if (socketTap == null || P_0 == IntPtr.Zero || P_1 < 20)
		{
			return P_1;
		}
		if (!SUQyhCf0U8w(P_0, P_1))
		{
			return P_1;
		}
		if (vH4yQ6kPThX)
		{
			return P_1;
		}
		int value = P_1;
		int num = BinaryPrimitives.ReverseEndianness(Marshal.ReadInt32(P_0 + 4));
		if (num >> 8 == 2821)
		{
			Q2jyXH52PbB($"inbound passthrough cmd=0x{num:X6} rc={P_1}");
			return P_1;
		}
		if (num == 196612 && P_1 >= 28)
		{
			byte[] array = new byte[Math.Min((Marshal.ReadByte(P_0, 18) << 8) | Marshal.ReadByte(P_0, 19), P_1 - 20)];
			Marshal.Copy(P_0 + 20, array, 0, array.Length);
			ushort num2 = LiveProto.SceneOf(array);
			if (num2 == 0)
			{
				if (array.Length >= 4)
				{
					TheaterTrace.Note($"reply rejected/invalid code={BinaryPrimitives.ReadInt32BigEndian(array)}");
				}
			}
			else
			{
				TheaterTrace.Reply(num2, socketTap.SceneForge?.IsRecentForge(num2) ?? false);
			}
		}
		if (num == 721155 && P_1 >= 25 && Marshal.ReadByte(P_0, 18) == 0 && Marshal.ReadByte(P_0, 19) == 5)
		{
			uint num3 = BinaryPrimitives.ReverseEndianness((uint)Marshal.ReadInt32(P_0, 20));
			bool flag = SharedBlacklist.Contains(num3);
			bool flag2 = flag && socketTap.b6MyXXbTa9U() && !socketTap.ReplayActive;
			Volatile.Write(ref socketTap.W7myQcBeZhf, new PendingChallenge(num3, flag2));
			AJ8yXEtJhUM($"invite from={num3} type={Marshal.ReadByte(P_0, 24)} shared={flag}");
			if (flag2)
			{
				socketTap.lmByQxxFueI?.Invoke(num3, arg2: false);
			}
		}
		if (P_1 > 20 && (tQIyQoIUR1w || Interlocked.Read(in GwgyRnGQaBQ) <= 1200))
		{
			int num4 = Math.Min(P_1, 900);
			byte[] array2 = new byte[num4];
			Marshal.Copy(P_0, array2, 0, num4);
			object obj = (tQIyQoIUR1w ? $"R cmd=0x{num:X6} len={P_1} hex={Convert.ToHexString(array2)}" : $"cmd=0x{num:X6} len={P_1} hex={Convert.ToHexString(array2)}");
			tjiyXuQPijr((string)obj);
		}
		if (socketTap.SuppressScene != 0 && Environment.TickCount64 < socketTap.C9LyRTQ7eWj && P_1 > 20)
		{
			byte[] array3 = new byte[P_1];
			Marshal.Copy(P_0, array3, 0, P_1);
			if (CombatModeWire.TryDropScene(array3, socketTap.SuppressScene, out var output) && output.Length <= P_1)
			{
				Marshal.Copy(output, 0, P_0, output.Length);
				P_1 = output.Length;
				Interlocked.Increment(ref socketTap.DroppedSceneFrames);
			}
		}
		if (P_1 > 20 && Environment.TickCount64 < Interlocked.Read(in socketTap.RoutineMuteUntil))
		{
			byte[] array4 = new byte[P_1];
			Marshal.Copy(P_0, array4, 0, P_1);
			if (OKmyhAHnVDk(array4, out var P_3, out var P_4) && P_3.Length <= P_1)
			{
				Marshal.Copy(P_3, 0, P_0, P_3.Length);
				P_1 = P_3.Length;
				Interlocked.Add(ref socketTap.RoutineMutedFrames, P_4);
				Q2jyXH52PbB($"routine-mute dropped={P_4} rc->{P_1}");
			}
		}
		if (P_1 > 20)
		{
			byte[] array5 = new byte[P_1];
			Marshal.Copy(P_0, array5, 0, P_1);
			if (adOyh1HpgMx(socketTap, array5, out var P_5) && P_5.Length <= P_1)
			{
				Marshal.Copy(P_5, 0, P_0, P_5.Length);
				P_1 = P_5.Length;
			}
		}
		int animBlock = socketTap.AnimBlock;
		if (animBlock != 0 && P_1 > 20)
		{
			byte[] array6 = new byte[P_1];
			Marshal.Copy(P_0, array6, 0, P_1);
			if (VrIyhfFvwKF(array6, animBlock, socketTap.LastUin, out var P_6) && P_6.Length <= P_1)
			{
				Marshal.Copy(P_6, 0, P_0, P_6.Length);
				P_1 = P_6.Length;
			}
		}
		byte? forceCanCombat = socketTap.ForceCanCombat;
		if (forceCanCombat.HasValue)
		{
			byte valueOrDefault = forceCanCombat.GetValueOrDefault();
			if (P_1 > 20)
			{
				byte[] array7 = new byte[P_1];
				Marshal.Copy(P_0, array7, 0, P_1);
				if (CombatModeWire.TryRewriteCanCombat(array7, valueOrDefault, out var output2) && output2.Length <= P_1)
				{
					Marshal.Copy(output2, 0, P_0, output2.Length);
					P_1 = output2.Length;
				}
			}
		}
		if (P_1 > 20 && socketTap.LastUin != 0 && (((num == 196611 || num == 196612 || num == 196629) && socketTap.VipImitation) || socketTap.RealIsVip < 0))
		{
			byte[] array8 = new byte[P_1];
			Marshal.Copy(P_0, array8, 0, P_1);
			if (socketTap.RealIsVip < 0 && CombatModeWire.TryReadSelfVip(array8, socketTap.LastUin, out var isVip))
			{
				socketTap.RealIsVip = (isVip ? 1 : 0);
				socketTap.l6GyQunXk62?.Invoke(socketTap.RealIsVip);
			}
			if (socketTap.VipImitation && CombatModeWire.TryImitateVip(array8, socketTap.LastUin, out var output3) && output3.Length <= P_1)
			{
				Marshal.Copy(output3, 0, P_0, output3.Length);
				P_1 = output3.Length;
			}
		}
		if (P_1 > 20 && socketTap.VipImitation && num == 196616)
		{
			byte[] array9 = new byte[P_1];
			Marshal.Copy(P_0, array9, 0, P_1);
			if (SpellForge.TryBoostMagicUse(array9, out var output4) && output4.Length <= P_1)
			{
				Marshal.Copy(output4, 0, P_0, output4.Length);
				P_1 = output4.Length;
				Q2jyXH52PbB($"magic-list boosted rc={P_1} note={SpellForge.LastNote}");
			}
		}
		byte[] activityPushStub = socketTap.ActivityPushStub;
		if (activityPushStub != null && P_1 >= 20)
		{
			byte[] array10 = new byte[P_1];
			Marshal.Copy(P_0, array10, 0, P_1);
			if (CombatModeWire.TryReplaceBody(array10, 205134u, activityPushStub, out var output5) && output5.Length <= P_1)
			{
				Marshal.Copy(output5, 0, P_0, output5.Length);
				P_1 = output5.Length;
			}
		}
		byte[] activityStub = socketTap.ActivityStub;
		if (activityStub != null && P_1 > 20)
		{
			byte[] array11 = new byte[P_1];
			Marshal.Copy(P_0, array11, 0, P_1);
			if (CombatModeWire.TryReplaceActivity(array11, activityStub, out var output6) && output6.Length <= P_1)
			{
				Marshal.Copy(output6, 0, P_0, output6.Length);
				P_1 = output6.Length;
			}
		}
		byte[] taskStub = socketTap.TaskStub;
		if (taskStub != null && P_1 > 20)
		{
			byte[] array12 = new byte[P_1];
			Marshal.Copy(P_0, array12, 0, P_1);
			if (CombatModeWire.TryReplaceTask(array12, taskStub, out var output7) && output7.Length <= P_1)
			{
				Marshal.Copy(output7, 0, P_0, output7.Length);
				P_1 = output7.Length;
			}
		}
		byte[] newsStub = socketTap.NewsStub;
		if (newsStub != null && P_1 > 20)
		{
			byte[] array13 = new byte[P_1];
			Marshal.Copy(P_0, array13, 0, P_1);
			if (CombatModeWire.TryReplaceBody(array13, 206575u, newsStub, out var output8) && output8.Length <= P_1)
			{
				Marshal.Copy(output8, 0, P_0, output8.Length);
				P_1 = output8.Length;
			}
		}
		if (socketTap.VipHealFix && P_1 > 20)
		{
			byte[] array14 = new byte[P_1];
			Marshal.Copy(P_0, array14, 0, P_1);
			if (CombatModeWire.TryFixVipHeal(array14, out var output9) && output9.Length <= P_1)
			{
				Marshal.Copy(output9, 0, P_0, output9.Length);
				P_1 = output9.Length;
				Interlocked.Exchange(ref socketTap.VipHealFakedAt, Environment.TickCount64);
			}
		}
		byte[] taskListStub = socketTap.TaskListStub;
		if (taskListStub != null && P_1 > 20)
		{
			byte[] array15 = new byte[P_1];
			Marshal.Copy(P_0, array15, 0, P_1);
			if (CombatModeWire.TryReplaceBody(array15, 917514u, taskListStub, out var output10) && output10.Length <= P_1)
			{
				Marshal.Copy(output10, 0, P_0, output10.Length);
				P_1 = output10.Length;
			}
		}
		CombatModeFilter filter = socketTap.Filter;
		if (filter != null && filter.Enabled)
		{
			byte[] array16 = new byte[P_1];
			Marshal.Copy(P_0, array16, 0, P_1);
			if (CombatModeWire.TryFilterIncoming(array16, filter, out var output11, out var dropped) && output11.Length <= P_1)
			{
				Marshal.Copy(output11, 0, P_0, output11.Length);
				Interlocked.Add(ref socketTap.DroppedFrames, dropped);
				P_1 = output11.Length;
			}
		}
		RemodelConfig remodel = socketTap.Remodel;
		if (remodel != null && remodel.Active && P_1 > 20)
		{
			byte[] array17 = new byte[P_1];
			Marshal.Copy(P_0, array17, 0, P_1);
			int num5 = RemodelWire.RewriteBuffer(array17, remodel);
			List<Adf.Frame> frames;
			if (num5 > 0)
			{
				Marshal.Copy(array17, 0, P_0, P_1);
				Q2jyXH52PbB($"remodel rewrote={num5} cmd=0x{num:X6} len={P_1}");
			}
			else if (!CombatModeWire.TryParseAll(array17, out frames) && RemodelWire.MentionsStart(array17))
			{
				Q2jyXH52PbB($"remodel skip: start frame split across recv len={P_1}");
			}
		}
		if (Interlocked.Increment(ref GwgyRnGQaBQ) <= 600)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 8);
			defaultInterpolatedStringHandler.AppendLiteral("apply src=");
			defaultInterpolatedStringHandler.AppendFormatted(P_2);
			defaultInterpolatedStringHandler.AppendLiteral(" cmd=0x");
			defaultInterpolatedStringHandler.AppendFormatted(num, "X6");
			defaultInterpolatedStringHandler.AppendLiteral(" in=");
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(" out=");
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendLiteral("push=");
			defaultInterpolatedStringHandler.AppendFormatted((socketTap.ActivityPushStub != null) ? 1 : 0);
			defaultInterpolatedStringHandler.AppendLiteral(" act=");
			defaultInterpolatedStringHandler.AppendFormatted((socketTap.ActivityStub != null) ? 1 : 0);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendLiteral("task=");
			defaultInterpolatedStringHandler.AppendFormatted((socketTap.TaskStub != null) ? 1 : 0);
			defaultInterpolatedStringHandler.AppendLiteral(" filter=");
			CombatModeFilter? filter2 = socketTap.Filter;
			defaultInterpolatedStringHandler.AppendFormatted((filter2 != null && filter2.Enabled) ? 1 : 0);
			Q2jyXH52PbB(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return P_1;
	}

	private static void Q2jyXH52PbB(string P_0)
	{
		try
		{
			string text = Path.Combine(Path.GetTempPath(), "tianji_combat.log");
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists && fileInfo.Length > 262144)
			{
				rdvyX0EaS8a(text);
			}
			File.AppendAllText(text, $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	internal static void rdvyX0EaS8a(string P_0)
	{
		try
		{
			string text = P_0 + ".1";
			try
			{
				File.Delete(text);
			}
			catch
			{
			}
			try
			{
				File.Move(P_0, text);
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool b6MyXXbTa9U()
	{
		return Ml7yQMXuF3K;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void fW4yXRuu5XY(bool P_0)
	{
		Ml7yQMXuF3K = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool JdryXNNhvga()
	{
		return y4UyQSjVfJ5;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void tXQyX2ABgMF(bool P_0)
	{
		y4UyQSjVfJ5 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void PeYyXTYtHPg(Action<uint, bool>? value)
	{
		Action<uint, bool> action = lmByQxxFueI;
		Action<uint, bool> action2;
		do
		{
			action2 = action;
			Action<uint, bool> value2 = (Action<uint, bool>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref lmByQxxFueI, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	internal void sGbyXAVbVXf(Action<uint, bool>? value)
	{
		Action<uint, bool> action = lmByQxxFueI;
		Action<uint, bool> action2;
		do
		{
			action2 = action;
			Action<uint, bool> value2 = (Action<uint, bool>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref lmByQxxFueI, value2, action2);
		}
		while ((object)action != action2);
	}

	private static void AJ8yXEtJhUM(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_challenge.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void tjiyXuQPijr(string P_0)
	{
		try
		{
			string text = Path.Combine(Path.GetTempPath(), "tianji_frames.log");
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists && fileInfo.Length > 8388608)
			{
				rdvyX0EaS8a(text);
			}
			File.AppendAllText(text, $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private bool pGOyXKu2OyW(nint P_0, ReadOnlySpan<byte> P_1)
	{
		if (!ReplayActive && P_0 != IntPtr.Zero && P_0 == IPKyRvQd79f)
		{
			return VirtualMovementPolicy.ShouldSuppress(P_1, NG9yRDODpig, LastUin);
		}
		return false;
	}

	private static int KKayXP29RrY(nint P_0, nint P_1, int P_2, int P_3)
	{
		if (YryyRugOK6q == IntPtr.Zero)
		{
			return -1;
		}
		Interlocked.Exchange(ref u8LyR6a5chr.WvdyRmjRo96, Environment.TickCount64);
		if (Interlocked.Increment(ref Fy9yRabnQJP) <= 160)
		{
			Q2jyXH52PbB($"send len={P_2} peer={eYJyhweCSCy(P_0)} head={((P_2 > 0 && P_1 != IntPtr.Zero) ? poEyhh5lSAu(P_1, P_2) : "-")}");
		}
		SocketSendCallback delegateForFunctionPointer = Marshal.GetDelegateForFunctionPointer<SocketSendCallback>(YryyRugOK6q);
		SocketTap socketTap = u8LyR6a5chr;
		int result;
		if (socketTap != null && socketTap.VirtualMovementEnabled && !socketTap.ReplayActive && P_3 == 0 && P_2 >= 20 && P_2 <= 65555 && SUQyhCf0U8w(P_1, P_2))
		{
			try
			{
				if (P_0 == socketTap.IPKyRvQd79f && BinaryPrimitives.ReverseEndianness((uint)Marshal.ReadInt32(P_1, 4)) == 196613)
				{
					byte[] array = new byte[P_2];
					Marshal.Copy(P_1, array, 0, P_2);
					if (socketTap.pGOyXKu2OyW(P_0, array))
					{
						result = P_2;
						goto IL_0d7c;
					}
				}
			}
			catch
			{
				JrwyXGLlIeI(socketTap);
			}
		}
		if (socketTap != null && socketTap.NlWyXjGsPWO() != null && P_1 != IntPtr.Zero && P_2 == 29)
		{
			try
			{
				byte[] array2 = new byte[P_2];
				Marshal.Copy(P_1, array2, 0, P_2);
				if (socketTap.c4ByXcRPsjG(P_0, array2))
				{
					Marshal.Copy(array2, 0, P_1, P_2);
				}
			}
			catch
			{
				JrwyXGLlIeI(socketTap);
			}
		}
		if (socketTap != null && socketTap.SwapFixEnabled && (object)socketTap.SwapFixState != null && P_2 >= 20 && P_1 != IntPtr.Zero && SUQyhCf0U8w(P_1, P_2))
		{
			try
			{
				byte[] array3 = new byte[P_2];
				Marshal.Copy(P_1, array3, 0, P_2);
				if (socketTap.zamyh2mBPPU(P_0, array3))
				{
					Marshal.Copy(array3, 0, P_1, P_2);
				}
			}
			catch
			{
			}
		}
		if (socketTap == null || P_2 < 20 || P_1 == IntPtr.Zero || !SUQyhCf0U8w(P_1, P_2))
		{
			goto IL_0afe;
		}
		try
		{
			uint num = BinaryPrimitives.ReverseEndianness((uint)Marshal.ReadInt32(P_1, 4));
			if (num != 720897 || P_2 != 29)
			{
				goto IL_02c2;
			}
			byte[] array4 = new byte[P_2];
			Marshal.Copy(P_1, array4, 0, P_2);
			if (!socketTap.fbAyXxZ5NEX(P_0, array4))
			{
				goto IL_02c2;
			}
			result = P_2;
			goto end_IL_0278;
			IL_054c:
			Adf.Frame frame;
			OPfyXrVDijO(frame);
			if (frame.Head.CmdId == 196612)
			{
				Interlocked.Increment(ref socketTap.OutScene);
				if (socketTap.SceneForge == null && frame.Body.Length >= 4)
				{
					TheaterTrace.Request((ushort)((frame.Body[0] << 8) | frame.Body[1]), (ushort)((frame.Body[2] << 8) | frame.Body[3]), frame.Head.Serial, forged: false, "tap");
				}
				try
				{
					File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_scene.log"), $"{DateTime.Now:HH:mm:ss.fff} send 0x030004 body={frame.Head.Length} buf={P_2} hij={socketTap.SceneHijackTarget}\n");
				}
				catch
				{
				}
			}
			goto IL_0afe;
			IL_02c2:
			if (num == 721156 && !socketTap.ReplayActive && P_2 >= 24 && Marshal.ReadByte(P_1, 18) == 0 && Marshal.ReadByte(P_1, 19) == 4)
			{
				PendingChallenge pendingChallenge = Interlocked.Exchange(ref socketTap.W7myQcBeZhf, null);
				uint num2 = pendingChallenge?.snk0q9dxMi4() ?? 0;
				if (socketTap.b6MyXXbTa9U() && BinaryPrimitives.ReverseEndianness(Marshal.ReadInt32(P_1, 20)) == 1)
				{
					bool flag = SharedBlacklist.Contains(num2);
					if (flag)
					{
						Marshal.WriteByte(P_1, 23, 2);
						if ((object)pendingChallenge != null && !pendingChallenge.X4B0qsN40pj())
						{
							socketTap.lmByQxxFueI?.Invoke(num2, arg2: false);
						}
					}
					AJ8yXEtJhUM($"invite from={num2} shared={flag} -> {(flag ? "拒绝" : "接受")}");
				}
			}
			if (tQIyQoIUR1w)
			{
				int num3 = Math.Min(P_2, 900);
				byte[] array5 = new byte[num3];
				Marshal.Copy(P_1, array5, 0, num3);
				tjiyXuQPijr($"S cmd=0x{num:X6} len={P_2} hex={Convert.ToHexString(array5)}");
			}
			bool flag2 = ((num == 196609 || num == 458753) ? true : false);
			int num4 = (flag2 ? 72 : 64);
			int num5 = Math.Min(P_2, 20 + num4);
			byte[] array6 = new byte[num5];
			Marshal.Copy(P_1, array6, 0, num5);
			if (Adf.TryRead(array6, out frame) <= 0)
			{
				goto IL_0afe;
			}
			if (frame.Head.CmdId != 720898 || !socketTap.JdryXNNhvga())
			{
				socketTap.lG4yhNhsOUx(P_0, frame.Head.Uin);
				socketTap.BonyRjsCoqP = frame.Head.Version;
				if (frame.Head.CmdId == 196612)
				{
					socketTap.Ci6yRUc4Qui = frame.Head.Serial;
					int i;
					for (i = 0; i + 1 < P_2 && (array6[i] != 149 || array6[i + 1] != 39); i++)
					{
					}
					int num6 = 20 + frame.Head.Length;
					if (i + num6 <= array6.Length)
					{
						byte[] array7 = new byte[num6];
						Array.Copy(array6, i, array7, 0, num6);
						socketTap.XoxyRZnCmPM = array7;
					}
				}
				Interlocked.Increment(ref socketTap.OutFrames);
				try
				{
					socketTap.jZUyRly3mZx?.Invoke(frame);
				}
				catch
				{
				}
				if (frame.Head.CmdId == 720911 || (frame.Head.CmdId == 720899 && frame.Body.Length >= 1 && frame.Body[0] == 3))
				{
					try
					{
						File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_battle.log"), $"{DateTime.Now:HH:mm:ss.fff} item-sent cmd=0x{frame.Head.CmdId:X6} body={Convert.ToHexString(frame.Body)}{Environment.NewLine}");
					}
					catch
					{
					}
				}
				if (frame.Head.CmdId != 720901 || frame.Body.Length < 3)
				{
					goto IL_054c;
				}
				int num7 = (frame.Body[1] << 8) | frame.Body[2];
				if (!ApplicationStartup.GetConfig().IsNonDeletableBlock || !NonDeletableStore.Contains(num7))
				{
					goto IL_054c;
				}
				socketTap.Notice?.Invoke($"免删库：已拦截换技能 0x{num7:X}");
				result = P_2;
			}
			else
			{
				AJ8yXEtJhUM("suppress 0x0B0002（天梯避开屏蔽名单）");
				result = P_2;
			}
			end_IL_0278:;
		}
		catch
		{
			goto IL_0afe;
		}
		goto IL_0d7c;
		IL_0afe:
		if (socketTap != null && socketTap.ReplayActive && P_2 >= 20 && P_1 != IntPtr.Zero && SUQyhCf0U8w(P_1, P_2))
		{
			try
			{
				byte[] array8 = new byte[P_2];
				Marshal.Copy(P_1, array8, 0, P_2);
				byte[] rest;
				int num8 = CombatModeWire.TryDropOutgoing(array8, InGameReplay.DropOutgoing, out rest);
				if (num8 > 0)
				{
					Q2jyXH52PbB($"replay drop-out n={num8} len={P_2}->{rest.Length}");
					if (rest.Length == 0)
					{
						result = P_2;
					}
					else
					{
						int num9 = xx5yXMsAD7h(delegateForFunctionPointer, P_0, rest, P_3);
						result = ((num9 > 0) ? P_2 : num9);
					}
					goto IL_0d7c;
				}
			}
			catch
			{
				JrwyXGLlIeI(socketTap);
			}
		}
		if (socketTap != null && socketTap.SceneHijackTarget != 0 && P_2 > 0 && P_1 != IntPtr.Zero)
		{
			try
			{
				byte[] array9 = new byte[P_2];
				Marshal.Copy(P_1, array9, 0, P_2);
				if (SceneHijack.TryRewrite(array9, socketTap.SceneHijackTarget, out var output))
				{
					Interlocked.Increment(ref socketTap.Rewritten);
					result = xx5yXMsAD7h(delegateForFunctionPointer, P_0, output, P_3);
					goto IL_0d7c;
				}
			}
			catch
			{
				JrwyXGLlIeI(socketTap);
			}
		}
		if (socketTap != null && socketTap.CombatUpstream)
		{
			CombatModeFilter filter = socketTap.Filter;
			if (filter != null && filter.Enabled && P_2 > 0 && P_1 != IntPtr.Zero)
			{
				try
				{
					byte[] array10 = new byte[P_2];
					Marshal.Copy(P_1, array10, 0, P_2);
					OutgoingRewrite outgoingRewrite = CombatModeWire.RewriteOutgoing(array10, filter);
					if (outgoingRewrite.Changed)
					{
						Interlocked.Increment(ref socketTap.Rewritten);
						if (outgoingRewrite.Notice != null)
						{
							socketTap.Notice?.Invoke(outgoingRewrite.Notice);
						}
						result = xx5yXMsAD7h(delegateForFunctionPointer, P_0, outgoingRewrite.Bytes, P_3);
						goto IL_0d7c;
					}
				}
				catch
				{
					JrwyXGLlIeI(socketTap);
				}
			}
		}
		return delegateForFunctionPointer(P_0, P_1, P_2, P_3);
		IL_0d7c:
		return result;
	}

	private static void JrwyXGLlIeI(SocketTap? P_0)
	{
		if (P_0 != null && Interlocked.Increment(ref P_0.RewriteErrors) == 20)
		{
			CombatModeFilter filter = P_0.Filter;
			if (filter != null && filter.Enabled)
			{
				P_0.Filter.Enabled = false;
				P_0.Notice?.Invoke("对战模式：包改写异常，已自动关闭");
			}
		}
	}

	private static bool TrySendWsaFrame(nint socket, byte[] frame, out uint bytesSent)
	{
		bytesSent = 0;
		if (originalWsaSend == IntPtr.Zero)
		{
			return false;
		}

		var send = Marshal.GetDelegateForFunctionPointer<WsaSendCallback>(originalWsaSend);
		GCHandle pinnedFrame = GCHandle.Alloc(frame, GCHandleType.Pinned);
		nint nativeBuffer = IntPtr.Zero;
		try
		{
			nativeBuffer = Marshal.AllocHGlobal(Marshal.SizeOf<WsaBuffer>());
			Marshal.StructureToPtr(new WsaBuffer
			{
				Length = frame.Length,
				Buffer = pinnedFrame.AddrOfPinnedObject()
			}, nativeBuffer, fDeleteOld: false);
			// No overlapped operation: both buffers only need to live until WSASend returns.
			return send(socket, nativeBuffer, 1u, out bytesSent, 0u, IntPtr.Zero, IntPtr.Zero) == 0;
		}
		finally
		{
			Marshal.FreeHGlobal(nativeBuffer);
			pinnedFrame.Free();
		}
	}

	private bool TrySendWsaFrameToServer(byte[] frame)
	{
		return TrySendWsaFrame(oRTyRqogUSi, frame, out _);
	}

	private static int xx5yXMsAD7h(SocketSendCallback P_0, nint P_1, byte[] P_2, int P_3)
	{
		GCHandle gCHandle = GCHandle.Alloc(P_2, GCHandleType.Pinned);
		int result;
		try
		{
			int num = 0;
			while (true)
			{
				if (num < P_2.Length)
				{
					int num2 = P_0(P_1, gCHandle.AddrOfPinnedObject() + num, P_2.Length - num, P_3);
					if (num2 > 0)
					{
						num += num2;
						continue;
					}
					result = ((num > 0) ? num : num2);
					break;
				}
				result = num;
				break;
			}
		}
		finally
		{
			gCHandle.Free();
		}
		return result;
	}

	private static int ANIyXSdK6RE(nint P_0, nint P_1, uint P_2, out uint P_3, uint P_4, nint P_5, nint P_6)
	{
		if (originalWsaSend == IntPtr.Zero)
		{
			P_3 = 0u;
			return -1;
		}
		WsaSendCallback delegateForFunctionPointer = Marshal.GetDelegateForFunctionPointer<WsaSendCallback>(originalWsaSend);
		SocketTap socketTap = u8LyR6a5chr;
		int result = 0;
		if (socketTap != null && P_5 == IntPtr.Zero && P_2 >= 1 && P_1 != IntPtr.Zero)
		{
			try
			{
				int num = 0;
				bool flag = P_4 == 0 && P_6 == IntPtr.Zero;
				int num2 = 0;
				int num3 = 0;
				uint num4 = 0u;
				OutgoingRewrite outgoingRewrite = default(OutgoingRewrite);
				CombatModeFilter combatModeFilter = null;
				byte[] output = null;
				GCHandle gCHandle = default(GCHandle);
				nint num5 = 0;
				uint P_7 = 0u;
				int num6 = 0;
				byte[] rest = null;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
				nint num7 = 0;
				int num8 = 0;
				nint num9 = 0;
				int num10 = 0;
				while (true)
				{
					IL_00c5:
					uint num11 = 0u;
					while (true)
					{
						IL_00cf:
						if (num11 >= P_2)
						{
							while (num > 0)
							{
								while (true)
								{
									IL_00ee:
									byte[] array = new byte[num];
									while (true)
									{
										IL_00fe:
										int num12 = 0;
										while (true)
										{
											IL_0108:
											uint num13 = 0u;
											while (true)
											{
												if (num13 >= P_2)
												{
													while (true)
													{
														IL_012a:
														if (!flag)
														{
															goto IL_013e;
														}
														goto IL_07b0;
														IL_07b0:
														if (!socketTap.pGOyXKu2OyW(P_0, array))
														{
															goto IL_013e;
														}
														goto IL_07d0;
														IL_013e:
														if (!socketTap.fbAyXxZ5NEX(P_0, array))
														{
															while (true)
															{
																IL_0160:
																if (!socketTap.c4ByXcRPsjG(P_0, array))
																{
																	if ((object)socketTap.SwapFixState != null)
																	{
																		goto IL_0717;
																	}
																	goto IL_01c1;
																}
																goto IL_019a;
																IL_018d:
																num2 += num3;
																goto IL_077f;
																IL_019a:
																num2 = 0;
																goto IL_01a0;
																IL_01a0:
																num4 = 0u;
																goto IL_01a6;
																IL_01a6:
																if (num4 < P_2)
																{
																	goto IL_0735;
																}
																goto IL_01c1;
																IL_01c1:
																while (true)
																{
																	IL_01c1_2:
																	RuqyX5O7I7T(socketTap, array);
																	if (!socketTap.ReplayActive)
																	{
																		goto IL_01e4;
																	}
																	goto IL_0586;
																	IL_0586:
																	num6 = CombatModeWire.TryDropOutgoing(array, InGameReplay.DropOutgoing, out rest);
																	if (num6 <= 0)
																	{
																		goto IL_01e4;
																	}
																	defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 3);
																	goto IL_0629;
																	IL_05f3:
																	if (outgoingRewrite.Notice == null)
																	{
																		goto IL_05d2;
																	}
																	goto IL_060d;
																	IL_0577:
																	Interlocked.Increment(ref socketTap.Rewritten);
																	goto IL_05f3;
																	IL_060d:
																	socketTap.Notice?.Invoke(outgoingRewrite.Notice);
																	goto IL_05d2;
																	IL_0629:
																	defaultInterpolatedStringHandler.AppendLiteral("replay drop-out(wsa) n=");
																	goto IL_0639;
																	IL_0639:
																	defaultInterpolatedStringHandler.AppendFormatted(num6);
																	goto IL_0646;
																	IL_0646:
																	defaultInterpolatedStringHandler.AppendLiteral(" len=");
																	goto IL_0656;
																	IL_0656:
																	defaultInterpolatedStringHandler.AppendFormatted(num);
																	defaultInterpolatedStringHandler.AppendLiteral("->");
																	defaultInterpolatedStringHandler.AppendFormatted(rest.Length);
																	goto IL_067c;
																	IL_067c:
																	Q2jyXH52PbB(defaultInterpolatedStringHandler.ToStringAndClear());
																	goto IL_068c;
																	IL_068c:
																	if (rest.Length != 0)
																	{
																		goto IL_06ac;
																	}
																	goto IL_069e;
																	IL_069e:
																	P_3 = (uint)num;
																	int num14 = 31;
																	goto IL_02f2;
																	IL_02f2:
																	int num15 = num14;
																	while (true)
																	{
																		switch (num15)
																		{
																		case 26:
																			break;
																		case 16:
																			goto IL_00cf;
																		case 43:
																			goto IL_00ee;
																		case 13:
																			goto IL_00fe;
																		case 27:
																			goto IL_0108;
																		default:
																			goto IL_012a;
																		case 56:
																			goto IL_0160;
																		case 8:
																			goto IL_018d;
																		case 45:
																			goto IL_019a;
																		case 39:
																			goto IL_01a0;
																		case 19:
																			goto IL_01a6;
																		case 48:
																			goto IL_01c1_2;
																		case 62:
																			goto IL_01e4;
																		case 18:
																			goto IL_0200;
																		case 14:
																			goto IL_0230;
																		case 38:
																			goto IL_026c;
																		case 47:
																			goto IL_02cb;
																		case 50:
																			goto IL_02e7;
																		case 57:
																			result = 0;
																			goto IL_095d;
																		case 31:
																			result = 0;
																			goto IL_095d;
																		case 30:
																			goto end_IL_08d2;
																		case 1050:
																			continue;
																		case 10:
																			goto IL_0577;
																		case 61:
																			goto IL_0586;
																		case 33:
																			goto IL_05d2;
																		case 58:
																			goto IL_05f3;
																		case 37:
																			goto IL_060d;
																		case 28:
																			goto IL_0629;
																		case 3:
																			goto IL_0639;
																		case 60:
																			goto IL_0646;
																		case 2:
																			goto IL_0656;
																		case 24:
																			goto IL_067c;
																		case 4:
																			goto IL_068c;
																		case 21:
																			goto IL_069e;
																		case 22:
																			goto IL_06ac;
																		case 41:
																			goto IL_06c5;
																		case 15:
																			goto IL_06cc;
																		case 17:
																			goto IL_06f1;
																		case 54:
																			goto IL_0717;
																		case 40:
																			goto IL_0735;
																		case 25:
																			goto IL_077f;
																		case 7:
																			goto IL_078b;
																		case 6:
																			goto IL_07ab;
																		case 20:
																			goto IL_07b0;
																		case 35:
																			goto IL_07d0;
																		case 53:
																			goto IL_07d9;
																		case 23:
																			goto IL_07ef;
																		case 11:
																			goto IL_07fb;
																		case 1:
																			goto IL_0825;
																		case 29:
																			goto IL_0839;
																		case 0:
																			goto IL_0851;
																		case 36:
																		case 46:
																			goto IL_0857;
																		case 32:
																			goto IL_086b;
																		case 59:
																			goto IL_0883;
																		case 9:
																			goto IL_0894;
																		case 55:
																			goto IL_08d2;
																		case 52:
																			goto IL_08e4;
																		case 42:
																		case 49:
																			goto IL_08fa;
																		case 44:
																			goto IL_090c;
																		case 5:
																			goto IL_0920;
																		case 12:
																		case 51:
																		case 70:
																			goto IL_095d;
																		}
																		break;
																	}
																	break;
																	IL_026c:
																	try
																	{
																		Marshal.StructureToPtr(new WsaBuffer
																		{
																			Length = outgoingRewrite.Bytes.Length,
																			Buffer = gCHandle.AddrOfPinnedObject()
																		}, num5, fDeleteOld: false);
																		result = delegateForFunctionPointer(P_0, num5, 1u, out P_3, P_4, P_5, P_6);
																	}
																	finally
																	{
																		Marshal.FreeHGlobal(num5);
																		gCHandle.Free();
																	}
																	goto IL_095d;
																	IL_06ac:
																	if (TrySendWsaFrame(P_0, rest, out var _))
																	{
																		goto IL_06c5;
																	}
																	goto IL_01e4;
																	IL_06c5:
																	P_3 = (uint)num;
																	goto IL_06cc;
																	IL_06cc:
																	result = 0;
																	goto IL_095d;
																	IL_01e4:
																	if (socketTap.SceneHijackTarget == 0)
																	{
																		goto IL_06d5;
																	}
																	goto IL_0230;
																	IL_0230:
																	Interlocked.Increment(ref socketTap.HijackTries);
																	if (SceneHijack.TryRewrite(array, socketTap.SceneHijackTarget, out output))
																	{
																		Interlocked.Increment(ref socketTap.HijackedFrames);
																		goto IL_02cb;
																	}
																	goto IL_06d5;
																	IL_05d2:
																	gCHandle = GCHandle.Alloc(outgoingRewrite.Bytes, GCHandleType.Pinned);
																	num5 = Marshal.AllocHGlobal(Marshal.SizeOf<WsaBuffer>());
																	goto IL_026c;
																	IL_02cb:
																	if (!TrySendWsaFrame(P_0, output, out P_7))
																	{
																		goto IL_06d5;
																	}
																	goto IL_02e7;
																	IL_02e7:
																	P_3 = P_7;
																	num14 = 57;
																	goto IL_02f2;
																	IL_06d5:
																	combatModeFilter = socketTap.Filter;
																	if (combatModeFilter != null)
																	{
																		goto IL_06f1;
																	}
																	goto end_IL_08d2;
																	IL_06f1:
																	if (combatModeFilter.Enabled)
																	{
																		goto IL_0200;
																	}
																	goto end_IL_08d2;
																	IL_0200:
																	outgoingRewrite = CombatModeWire.RewriteOutgoing(array, combatModeFilter);
																	if (!outgoingRewrite.Changed)
																	{
																		goto end_IL_08d2;
																	}
																	goto IL_0577;
																}
																break;
																IL_0735:
																num3 = Math.Max(0, Marshal.ReadInt32(P_1 + (int)(num4 * 16)));
																num7 = Marshal.ReadIntPtr(P_1 + (int)(num4 * 16) + 8);
																if (num3 > 0 && num7 != IntPtr.Zero)
																{
																	goto IL_078b;
																}
																goto IL_018d;
																IL_077f:
																num4++;
																goto IL_01a6;
																IL_078b:
																Marshal.Copy(array, num2, num7, num3);
																goto IL_018d;
																IL_0717:
																if (!socketTap.zamyh2mBPPU(P_0, array))
																{
																	goto IL_01c1;
																}
																goto IL_019a;
															}
															break;
														}
														goto IL_07d9;
														IL_07d0:
														P_3 = (uint)num;
														result = 0;
														goto IL_095d;
														IL_07d9:
														P_3 = (uint)num;
														goto IL_07ab;
														IL_07ab:
														result = 0;
														goto IL_095d;
													}
													break;
												}
												goto IL_07fb;
												IL_07ef:
												num13++;
												continue;
												IL_07fb:
												num8 = Math.Max(0, Marshal.ReadInt32(P_1 + (int)(num13 * 16)));
												num9 = Marshal.ReadIntPtr(P_1 + (int)(num13 * 16) + 8);
												goto IL_0825;
												IL_0825:
												if (num8 <= 0)
												{
													goto IL_0857;
												}
												goto IL_0839;
												IL_0839:
												if (num9 != IntPtr.Zero)
												{
													goto IL_0857;
												}
												goto IL_0851;
												IL_0851:
												flag = false;
												goto IL_0857;
												IL_0857:
												if (num8 <= 0)
												{
													goto IL_0894;
												}
												goto IL_086b;
												IL_086b:
												if (num9 != IntPtr.Zero)
												{
													goto IL_0883;
												}
												goto IL_0894;
												IL_0883:
												Marshal.Copy(num9, array, num12, num8);
												goto IL_0894;
												IL_0894:
												num12 += num8;
												goto IL_07ef;
											}
											break;
										}
										break;
									}
									break;
								}
								goto IL_00c5;
								end_IL_08d2:
								break;
								IL_08d2:;
							}
							break;
						}
						goto IL_08fa;
						IL_08e4:
						num += Math.Max(0, num10);
						num11++;
						continue;
						IL_08fa:
						num10 = Marshal.ReadInt32(P_1 + (int)(num11 * 16));
						goto IL_090c;
						IL_090c:
						if (num10 >= 0)
						{
							goto IL_08e4;
						}
						goto IL_0920;
						IL_0920:
						flag = false;
						goto IL_08e4;
					}
					break;
				}
			}
			catch
			{
				JrwyXGLlIeI(socketTap);
			}
		}
		return delegateForFunctionPointer(P_0, P_1, P_2, out P_3, P_4, P_5, P_6);
		IL_095d:
		return result;
	}

	private bool fbAyXxZ5NEX(nint P_0, ReadOnlySpan<byte> P_1)
	{
		if (P_1.Length == 29 && Adf.TryRead(P_1, out var frame) == P_1.Length && frame.Head.CmdId == 720897 && frame.Body.Length == 9)
		{
			LocalChallengeDecline localChallengeDecline = Volatile.Read(in ENtyQrWPa4M);
			if ((object)localChallengeDecline != null && localChallengeDecline.DyZ0vEYnr0K() == P_0)
			{
				Interlocked.CompareExchange(ref ENtyQrWPa4M, null, localChallengeDecline);
			}
			if (!b6MyXXbTa9U() || ReplayActive || frame.Body[0] != 3 || BinaryPrimitives.ReadUInt32BigEndian(frame.Body.AsSpan(5)) != 0)
			{
				return false;
			}
			uint num = BinaryPrimitives.ReadUInt32BigEndian(frame.Body.AsSpan(1));
			if (num == frame.Head.Uin || !SharedBlacklist.Contains(num))
			{
				return false;
			}
			byte[] array = new CombatWriter().I32(-1).Str("对方在奶龙屏蔽名单内，邀请已取消。").ToArray();
			Adf.Frame frame2 = Adf.Create(720897u, frame.Head.Uin, frame.Head.Serial, array, 19167);
			Volatile.Write(ref ENtyQrWPa4M, new LocalChallengeDecline(P_0, frame2.ToBytes(), Environment.TickCount64));
			AJ8yXEtJhUM($"outgoing invite to={num} shared=True -> 本机拦截");
			try
			{
				lmByQxxFueI?.Invoke(num, arg2: true);
			}
			catch
			{
			}
			return true;
		}
		return false;
	}

	private bool c4ByXcRPsjG(nint P_0, byte[] P_1)
	{
		Func<uint, uint> func = NlWyXjGsPWO();
		if (func != null && !ReplayActive && P_0 == IPKyRvQd79f && P_1.Length == 29 && Adf.TryRead(P_1, out var frame) == P_1.Length && frame.Head.CmdId == 720897 && frame.Head.CheckSum == 0 && CustomPlanWire.IsSkyDragonStart(frame.Body))
		{
			uint num = func(frame.Head.Uin);
			if (num == 0 || num == 117000)
			{
				return false;
			}
			BinaryPrimitives.WriteUInt32BigEndian(P_1.AsSpan(21, 4), num);
			return true;
		}
		return false;
	}

	private static void OPfyXrVDijO(Adf.Frame P_0)
	{
		if (P_0.Head.CmdId == 196611 && P_0.Body.Length >= 2)
		{
			TheaterTrace.RoleList((ushort)((P_0.Body[0] << 8) | P_0.Body[1]));
		}
	}

	private static void RuqyX5O7I7T(SocketTap P_0, byte[] P_1)
	{
		foreach (Adf.Frame item in Adf.SplitFrames(P_1))
		{
			Interlocked.Increment(ref P_0.OutFrames);
			OPfyXrVDijO(item);
			try
			{
				P_0.jZUyRly3mZx?.Invoke(item);
			}
			catch
			{
			}
		}
	}

	private void m0wyXLNOkG4(nint P_0, nint P_1, uint P_2, uint P_3)
	{
		uint num = P_3;
		for (uint num2 = 0u; num2 < P_2; num2++)
		{
			if (num == 0)
			{
				break;
			}
			uint num3 = (uint)Marshal.ReadInt32(P_1 + (int)(num2 * 16));
			nint num4 = Marshal.ReadIntPtr(P_1 + (int)(num2 * 16) + 8);
			if (num3 != 0 && num4 != IntPtr.Zero)
			{
				uint num5 = Math.Min(num3, num);
				kBWyXOm2NIg(P_0, num4, (int)num5);
				num -= num5;
			}
		}
	}

	private void QmoyX8wsRoB(nint P_0, nint P_1, int P_2)
	{
		kBWyXOm2NIg(P_0, P_1, P_2);
	}

	private void kBWyXOm2NIg(nint P_0, nint P_1, int P_2)
	{
		byte[] array = new byte[P_2];
		Marshal.Copy(P_1, array, 0, P_2);
		Interlocked.Add(ref nfmyRillfyL, P_2);
		if (!d2dyRoZw4Ns.TryGetValue(P_0, out var value))
		{
			value = new AdfStream();
			d2dyRoZw4Ns[P_0] = value;
		}
		IReadOnlyList<Adf.Frame> readOnlyList = value.Push(array);
		if (readOnlyList.Count > 0)
		{
			lG4yhNhsOUx(P_0, readOnlyList[0].Head.Uin);
		}
		foreach (Adf.Frame item in readOnlyList)
		{
			Interlocked.Increment(ref HoDyRFDTvty);
			cCryR3ntFpc?.Invoke(item);
			try
			{
				RRayRVfpZTv?.Invoke(P_0, item);
			}
			catch
			{
			}
		}
	}

	private static int Gq6yXDqyA2e(nint P_0, nint P_1, int P_2)
	{
		if (zdmyRPc5EYq == IntPtr.Zero)
		{
			return -1;
		}
		return WBNyXdMEXTT(P_0, P_1, P_2, P_3: false);
	}

	private static int FBqyXJWK66k(nint P_0, nint P_1, int P_2, nint P_3, nint P_4)
	{
		if (uJ9yRGC5gG2 == IntPtr.Zero)
		{
			return -1;
		}
		return WBNyXdMEXTT(P_0, P_1, P_2, P_3: true);
	}

	private static int WBNyXdMEXTT(nint P_0, nint P_1, int P_2, bool P_3)
	{
		SocketTap socketTap = u8LyR6a5chr;
		if (socketTap != null && socketTap.RelayPort != 0 && P_1 != IntPtr.Zero && P_2 >= 16)
		{
			byte[] array = new byte[P_2];
			Marshal.Copy(P_1, array, 0, P_2);
			if (array[0] == 2 && array[1] == 0)
			{
				int num = (array[2] << 8) | array[3];
				if (!AelyRxqMGZ8.Contains(num) || array[4] == 127)
				{
					return U5FyXe1E7Xw(P_0, P_1, P_2, P_3);
				}
				IPAddress iPAddress = new IPAddress(new byte[4]
				{
					array[4],
					array[5],
					array[6],
					array[7]
				});
				byte[] p_ = (byte[])array.Clone();
				array[2] = (byte)(socketTap.RelayPort >> 8);
				array[3] = (byte)socketTap.RelayPort;
				array[4] = 127;
				array[5] = 0;
				array[6] = 0;
				array[7] = 1;
				int num2 = NbgyX4gPQ5p(P_0, array, P_2, P_3);
				int num3 = ((num2 != 0) ? vesyhmVll6s() : 0);
				if (num2 != 0 && num3 != 10035)
				{
					Q2jyXH52PbB($"relay redirect failed {iPAddress}:{num} rc={num2} err={num3}");
					return NbgyX4gPQ5p(P_0, p_, P_2, P_3);
				}
				int num4 = QIiyXYa0vG2(P_0);
				if (num4 != 0)
				{
					RelayTargetRegistry.Register(num4, new IPEndPoint(iPAddress, num));
				}
				else
				{
					Q2jyXH52PbB($"relay redirect: getsockname failed {iPAddress}:{num}");
				}
				Q2jyXH52PbB($"relay redirect {iPAddress}:{num} local={num4} rc={num2} -> 127.0.0.1:{socketTap.RelayPort}");
				if (num3 == 10035)
				{
					NQ2yhtarSrJ(num3);
				}
				return num2;
			}
			return U5FyXe1E7Xw(P_0, P_1, P_2, P_3);
		}
		return U5FyXe1E7Xw(P_0, P_1, P_2, P_3);
	}

	private static int QIiyXYa0vG2(nint P_0)
	{
		try
		{
			byte[] array = new byte[28];
			int P_1 = array.Length;
			if (wJiyhjaswGv(P_0, array, ref P_1) != 0 || P_1 < 8 || array[0] != 2)
			{
				return 0;
			}
			return (array[2] << 8) | array[3];
		}
		catch
		{
			return 0;
		}
	}

	private static int NbgyX4gPQ5p(nint P_0, byte[] P_1, int P_2, bool P_3)
	{
		GCHandle gCHandle = GCHandle.Alloc(P_1, GCHandleType.Pinned);
		try
		{
			nint name = gCHandle.AddrOfPinnedObject();
			return P_3 ? Marshal.GetDelegateForFunctionPointer<WsaConnectCallback>(uJ9yRGC5gG2)(P_0, name, P_2, IntPtr.Zero, IntPtr.Zero) : Marshal.GetDelegateForFunctionPointer<SocketConnectCallback>(zdmyRPc5EYq)(P_0, name, P_2);
		}
		finally
		{
			gCHandle.Free();
		}
	}

	private static int U5FyXe1E7Xw(nint P_0, nint P_1, int P_2, bool P_3)
	{
		if (!P_3)
		{
			return Marshal.GetDelegateForFunctionPointer<SocketConnectCallback>(zdmyRPc5EYq)(P_0, P_1, P_2);
		}
		return Marshal.GetDelegateForFunctionPointer<WsaConnectCallback>(uJ9yRGC5gG2)(P_0, P_1, P_2, IntPtr.Zero, IntPtr.Zero);
	}

	public void Dispose()
	{
		u8LyR6a5chr = null;
		try
		{
			qSkyRM4UQoC?.Dispose();
		}
		catch
		{
		}
		qSkyRM4UQoC = null;
		RelayPort = 0;
	}

	static SocketTap()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		AelyRxqMGZ8 = new HashSet<int> { 443, 8443 };
		kxDyRejArIM = new object();
		vH4yQ6kPThX = Environment.GetEnvironmentVariable("TIANJI_TAP_PASSIVE") == "1";
		tQIyQoIUR1w = Environment.GetEnvironmentVariable("TIANJI_WIRE_TRACE") == "1";
	}

	private int GetMatchRetryGeneration(uint account, uint command)
	{
		if (!_autoContinueMatch || ReplayActive || (command == 722201 && nBVyRO3AxUw))
			return 0;

		return CanRetryMatch?.Invoke(account) == true ? Volatile.Read(in _matchRetryGeneration) : 0;
	}
}


