using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Diag;

namespace MxClient.Core.Net;

public sealed class SceneReplyForge
{
	private sealed class CachedReply : IEquatable<CachedReply>
	{
		[CompilerGenerated]
		private byte[] Aio09eUIp1M;

		[CompilerGenerated]
		private ushort VyN09ilUulT;

		[CompilerGenerated]
		private Type aXd095UhqEI
		{
			[CompilerGenerated]
			get
			{
				return typeof(CachedReply);
			}
		}

		public ushort Version { get; init; }

		public CachedReply(byte[] P_0, ushort P_1, ushort P_2)
		{
			Aio09eUIp1M = P_0;
			VyN09ilUulT = P_1;
			this.Version = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte[] bps09LbWmqP()
		{
			return Aio09eUIp1M;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Pkl098qlxrZ(byte[] P_0)
		{
			Aio09eUIp1M = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort jrJ09D1B0ue()
		{
			return VyN09ilUulT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void eKh09Jukn9L(ushort P_0)
		{
			VyN09ilUulT = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CachedReply");
			stringBuilder.Append(" { ");
			if (y7N09SeVSE6(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool y7N09SeVSE6(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Body = ");
			P_0.Append(bps09LbWmqP());
			P_0.Append(", Scene = ");
			P_0.Append(jrJ09D1B0ue().ToString());
			P_0.Append(", Version = ");
			P_0.Append(Version.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(CachedReply? P_0, CachedReply? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(CachedReply? P_0, CachedReply? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(aXd095UhqEI) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Aio09eUIp1M)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(VyN09ilUulT)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.Version);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as CachedReply);
		}

		[CompilerGenerated]
		public bool Equals(CachedReply? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && aXd095UhqEI == P_0.aXd095UhqEI && EqualityComparer<byte[]>.Default.Equals(Aio09eUIp1M, P_0.Aio09eUIp1M) && EqualityComparer<ushort>.Default.Equals(VyN09ilUulT, P_0.VyN09ilUulT))
				{
					return EqualityComparer<ushort>.Default.Equals(this.Version, P_0.Version);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public CachedReply kxO09x6T9km()
		{
			return new CachedReply(this);
		}

		[CompilerGenerated]
		private CachedReply(CachedReply P_0)
		{
			Aio09eUIp1M = P_0.Aio09eUIp1M;
			VyN09ilUulT = P_0.VyN09ilUulT;
			this.Version = P_0.Version;
		}

		[CompilerGenerated]
		public void xaI09cKdUrE(out byte[] P_0, out ushort P_1, out ushort P_2)
		{
			P_0 = bps09LbWmqP();
			P_1 = jrJ09D1B0ue();
			P_2 = Version;
		}

		static CachedReply()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Pending : IEquatable<Pending>
	{
		[CompilerGenerated]
		private uint Sdv09thwfKe;

		[CompilerGenerated]
		private ushort anf09wJ9ri7;

		[CompilerGenerated]
		private long QpS09CyuRkM;

		[CompilerGenerated]
		private Type dhJ09lQTTD9
		{
			[CompilerGenerated]
			get
			{
				return typeof(Pending);
			}
		}

		public Pending(uint P_0, ushort P_1, long P_2)
		{
			Sdv09thwfKe = P_0;
			anf09wJ9ri7 = P_1;
			QpS09CyuRkM = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint Yoj09IeKul3()
		{
			return Sdv09thwfKe;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ymv09WJ0WkE(uint P_0)
		{
			Sdv09thwfKe = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort hk009v0sXye()
		{
			return anf09wJ9ri7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ddY09B4DJOV(ushort P_0)
		{
			anf09wJ9ri7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long vr709ZQFXM1()
		{
			return QpS09CyuRkM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void j7e09UcOD6R(long P_0)
		{
			QpS09CyuRkM = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pending");
			stringBuilder.Append(" { ");
			if (XYS09nacj0g(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool XYS09nacj0g(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Serial = ");
			P_0.Append(Yoj09IeKul3().ToString());
			P_0.Append(", Scene = ");
			P_0.Append(hk009v0sXye().ToString());
			P_0.Append(", ExpireAt = ");
			P_0.Append(vr709ZQFXM1().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pending? P_0, Pending? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pending? P_0, Pending? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(dhJ09lQTTD9) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Sdv09thwfKe)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(anf09wJ9ri7)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(QpS09CyuRkM);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Pending);
		}

		[CompilerGenerated]
		public bool Equals(Pending? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && dhJ09lQTTD9 == P_0.dhJ09lQTTD9 && EqualityComparer<uint>.Default.Equals(Sdv09thwfKe, P_0.Sdv09thwfKe) && EqualityComparer<ushort>.Default.Equals(anf09wJ9ri7, P_0.anf09wJ9ri7))
				{
					return EqualityComparer<long>.Default.Equals(QpS09CyuRkM, P_0.QpS09CyuRkM);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Pending gtq09aYUqqY()
		{
			return new Pending(this);
		}

		[CompilerGenerated]
		private Pending(Pending P_0)
		{
			Sdv09thwfKe = P_0.Sdv09thwfKe;
			anf09wJ9ri7 = P_0.anf09wJ9ri7;
			QpS09CyuRkM = P_0.QpS09CyuRkM;
		}

		[CompilerGenerated]
		public void vt1093XjH70(out uint P_0, out ushort P_1, out long P_2)
		{
			P_0 = Yoj09IeKul3();
			P_1 = hk009v0sXye();
			P_2 = vr709ZQFXM1();
		}

		static Pending()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope57_0
	{
		public Adf.Frame rRD099tpq18;

		static CallbackScope57_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope57_1
	{
		public long HBl09pMnd9U;

		static CallbackScope57_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint CmdChangeScene = 196612u;

	public const int ReplyBodyLen = 191;

	public const int RoleDataOffset = 10;

	public const ushort TheaterScene = 144;

	public const int SwallowTtlMs = 5000;

	private readonly object zJ6gPf84ekq;

	private readonly Dictionary<ushort, CachedReply> NZ2gPziUH7c;

	private CachedReply? Ox6gGb9hOKe;

	private readonly List<Pending> IU5gGy93LMo;

	private readonly string? gVigGgtlI89;

	private ushort CusgGH7upkn;

	private bool Qm7gG0PGYuJ;

	private long IMigGErV9q5;

	private ushort pAvgGuXD5kC;

	public bool Enabled { get; set; }

	public ushort TargetScene { get; set; }

	public Func<bool>? InBattle { get; set; }

	private long bnIgG6hKFQ8;

	private long SA0gGolpvnb;

	private long Lh5gGMqPkvf;

	private long pV4gGSXNxuq;

	private readonly Dictionary<ushort, (bool, long)> QQZgGxWSvRh;

	public const int AcceptedTtlMs = 1800000;

	public const int RefusedTtlMs = 600000;

	private ushort jkGgGclvXUf;

	private long JsYgGr0QHcY;

	public Action<ushort, uint>? Refused;

	public long Forged => Interlocked.Read(in bnIgG6hKFQ8);

	public long Swallowed => Interlocked.Read(in SA0gGolpvnb);

	public long Rejected => Interlocked.Read(in Lh5gGMqPkvf);

	public long Skipped => Interlocked.Read(in pV4gGSXNxuq);

	public string LastNote { get; private set; }

	public bool HasTemplate
	{
		get
		{
			lock (zJ6gPf84ekq)
			{
				return (object)Ox6gGb9hOKe != null || NZ2gPziUH7c.Count > 0;
			}
		}
	}

	public string Diag
	{
		get
		{
			lock (zJ6gPf84ekq)
			{
				return $"forge={(Enabled ? 1 : 0)} tpl={NZ2gPziUH7c.Count} ok={QQZgGxWSvRh.Count<KeyValuePair<ushort, (bool, long)>>((KeyValuePair<ushort, (bool Ok, long At)> kv) => kv.Value.Ok)} no={QQZgGxWSvRh.Count<KeyValuePair<ushort, (bool, long)>>((KeyValuePair<ushort, (bool Ok, long At)> kv) => !kv.Value.Ok)} forged={Forged} swallow={Swallowed} rej={Rejected} skip={Skipped}";
			}
		}
	}

	public SceneReplyForge(string? persistPath = null)
	{
		zJ6gPf84ekq = new object();
		NZ2gPziUH7c = new Dictionary<ushort, CachedReply>();
		IU5gGy93LMo = new List<Pending>();
		this.TargetScene = 144;
		QQZgGxWSvRh = new Dictionary<ushort, (bool, long)>();
		this.LastNote = "";
		gVigGgtlI89 = persistPath;
		if (!string.IsNullOrEmpty(persistPath))
		{
			o1UgPTWFLWq(persistPath);
		}
	}

	public bool HasTemplateFor(ushort scene)
	{
		lock (zJ6gPf84ekq)
		{
			return NZ2gPziUH7c.ContainsKey(scene);
		}
	}

	public RelayDecision? OnClientFrame(Adf.Frame f)
	{
		if (f.Head.CmdId == 196612)
		{
			if (!peKgPAtipRU(f, out var P_, out var P_2))
			{
				return null;
			}
			int num = ((TargetScene != 0 && P_2 == TargetScene) ? 1 : 0);
			bool flag = (byte)num != 0;
			if (flag)
			{
				lock (zJ6gPf84ekq)
				{
					jkGgGclvXUf = P_;
					JsYgGr0QHcY = Environment.TickCount64;
				}
			}
			string P_3 = null;
			Adf.Frame? P_4 = null;
			if (!Enabled || TargetScene == 0)
			{
				P_3 = "off";
			}
			else if (flag)
			{
				Func<bool> inBattle = InBattle;
				if (inBattle != null && inBattle())
				{
					P_3 = "in-battle";
				}
				else if (MFQgPNAqOH6(P_, out P_3))
				{
					B9kgP9yjW7O(f, P_2, out P_4, out P_3);
				}
			}
			else
			{
				P_3 = "not-theater";
			}
			if (P_3 == null && P_4.HasValue)
			{
				lock (zJ6gPf84ekq)
				{
					IU5gGy93LMo.Add(new Pending(f.Head.Serial, P_2, Environment.TickCount64 + 5000));
					IMigGErV9q5 = Environment.TickCount64;
					pAvgGuXD5kC = P_2;
				}
				Interlocked.Increment(ref bnIgG6hKFQ8);
				LastNote = "forged";
				TheaterTrace.Request(P_, P_2, f.Head.Serial, forged: true, "relay");
				return RelayDecision.ForwardWithClient(P_4.Value);
			}
			Interlocked.Increment(ref pV4gGSXNxuq);
			LastNote = P_3 ?? "no-template";
			TheaterTrace.Request(P_, P_2, f.Head.Serial, forged: false, "relay:" + LastNote);
			return null;
		}
		return null;
	}

	public RelayDecision? OnServerFrame(Adf.Frame f)
	{
		CallbackScope57_0 CS_0024_003C_003E8__locals10 = new CallbackScope57_0();
		CS_0024_003C_003E8__locals10.rRD099tpq18 = f;
		if (CS_0024_003C_003E8__locals10.rRD099tpq18.Head.CmdId != 196612)
		{
			return null;
		}
		byte[] body = CS_0024_003C_003E8__locals10.rRD099tpq18.Body;
		if (body.Length < 10)
		{
			return null;
		}
		uint num = BinaryPrimitives.ReadUInt32BigEndian(body);
		ushort num2 = BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(6));
		ushort p_ = BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(8));
		if (num == 0 && body.Length == 191)
		{
			itBgPp8JyOV(CS_0024_003C_003E8__locals10.rRD099tpq18, num2, p_);
		}
		if (num == 0 && num2 != 0)
		{
			CusgGH7upkn = num2;
		}
		iV4gP29afJx(num);
		Pending pending = null;
		lock (zJ6gPf84ekq)
		{
			CallbackScope57_1 CS_0024_003C_003E8__locals11 = new CallbackScope57_1();
			CS_0024_003C_003E8__locals11.HBl09pMnd9U = Environment.TickCount64;
			IU5gGy93LMo.RemoveAll((Pending p) => p.vr709ZQFXM1() < CS_0024_003C_003E8__locals11.HBl09pMnd9U);
			int num3 = ((CS_0024_003C_003E8__locals10.rRD099tpq18.Head.Serial != 0) ? IU5gGy93LMo.FindIndex((Pending p) => p.Yoj09IeKul3() == CS_0024_003C_003E8__locals10.rRD099tpq18.Head.Serial) : (-1));
			if (num3 < 0 && IU5gGy93LMo.Count > 0)
			{
				num3 = 0;
			}
			if (num3 >= 0)
			{
				pending = IU5gGy93LMo[num3];
				IU5gGy93LMo.RemoveAt(num3);
			}
		}
		if ((object)pending == null)
		{
			return null;
		}
		Interlocked.Increment(ref SA0gGolpvnb);
		if (num != 0)
		{
			Interlocked.Increment(ref Lh5gGMqPkvf);
			TheaterTrace.Swallow(num2, num, "rejected");
			LastNote = $"server-rejected code={num}";
			Adf.Frame? frame = m3KgPkvB0kR(CS_0024_003C_003E8__locals10.rRD099tpq18.Head, pending.Yoj09IeKul3());
			return (!frame.HasValue) ? RelayDecision.Drop : RelayDecision.Replace(frame.Value);
		}
		TheaterTrace.Swallow(num2, num, "ok");
		return RelayDecision.Drop;
	}

	public bool IsRecentForge(ushort scene)
	{
		lock (zJ6gPf84ekq)
		{
			if (pAvgGuXD5kC == scene)
			{
				return Environment.TickCount64 - IMigGErV9q5 < 2000;
			}
			return false;
		}
	}

	private bool MFQgPNAqOH6(ushort P_0, out string? P_1)
	{
		lock (zJ6gPf84ekq)
		{
			if (QQZgGxWSvRh.TryGetValue(P_0, out var value))
			{
				long num = Environment.TickCount64 - value.Item2;
				if (value.Item1 && num < 1800000)
				{
					P_1 = null;
					return true;
				}
				if (!value.Item1 && num < 600000)
				{
					P_1 = "server-refused-before";
					return false;
				}
				QQZgGxWSvRh.Remove(P_0);
			}
		}
		P_1 = "not-verified-yet";
		return false;
	}

	private void iV4gP29afJx(uint P_0)
	{
		ushort num = 0;
		lock (zJ6gPf84ekq)
		{
			num = jkGgGclvXUf;
			if (num == 0 || Environment.TickCount64 - JsYgGr0QHcY > 5000)
			{
				return;
			}
			jkGgGclvXUf = 0;
		}
		bool flag = P_0 == 0;
		lock (zJ6gPf84ekq)
		{
			QQZgGxWSvRh[num] = (flag, Environment.TickCount64);
		}
		if (!flag)
		{
			LastNote = $"server-refused from={num} code={P_0}";
			try
			{
				Refused?.Invoke(num, P_0);
			}
			catch
			{
			}
		}
	}

	public int VerdictOf(ushort from)
	{
		lock (zJ6gPf84ekq)
		{
			if (QQZgGxWSvRh.TryGetValue(from, out var value))
			{
				long num = Environment.TickCount64 - value.Item2;
				if (value.Item1)
				{
					return (num < 1800000) ? 1 : 0;
				}
				return (num < 600000) ? 2 : 0;
			}
			return 0;
		}
	}

	public void Disarm()
	{
		Enabled = false;
		lock (zJ6gPf84ekq)
		{
			IU5gGy93LMo.Clear();
		}
	}

	private bool B9kgP9yjW7O(Adf.Frame P_0, ushort P_1, out Adf.Frame? P_2, out string? P_3)
	{
		P_2 = null;
		CachedReply value;
		lock (zJ6gPf84ekq)
		{
			if (!NZ2gPziUH7c.TryGetValue(P_1, out value))
			{
				value = Ox6gGb9hOKe;
			}
		}
		if ((object)value != null)
		{
			uint uin = ((P_0.Head.Uin != 0) ? P_0.Head.Uin : BinaryPrimitives.ReadUInt32BigEndian(value.bps09LbWmqP().AsSpan(10)));
			byte[] array = BuildReplyBody(value.bps09LbWmqP(), value.jrJ09D1B0ue(), P_1, (ushort)SceneCatalog.VerOf(P_1), uin);
			P_2 = Adf.Create(196612u, uin, P_0.Head.Serial, array, value.Version);
			P_3 = null;
			return true;
		}
		P_3 = "no-template";
		return false;
	}

	public static byte[] BuildReplyBody(byte[] template, ushort templateScene, ushort scene, ushort ver, uint uin)
	{
		byte[] array = (byte[])template.Clone();
		if (array.Length < 10)
		{
			return array;
		}
		BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(6), scene);
		if (scene != templateScene && array.Length >= 10)
		{
			BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(8), ver);
		}
		if (array.Length >= 14)
		{
			BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(10), uin);
		}
		return array;
	}

	private Adf.Frame? m3KgPkvB0kR(Adf.Head P_0, uint P_1)
	{
		ushort cusgGH7upkn = CusgGH7upkn;
		if (cusgGH7upkn != 0 && cusgGH7upkn != TargetScene)
		{
			CachedReply value;
			lock (zJ6gPf84ekq)
			{
				if (!NZ2gPziUH7c.TryGetValue(cusgGH7upkn, out value))
				{
					value = Ox6gGb9hOKe;
				}
			}
			if ((object)value == null)
			{
				return null;
			}
			byte[] array = BuildReplyBody(value.bps09LbWmqP(), value.jrJ09D1B0ue(), cusgGH7upkn, (ushort)SceneCatalog.VerOf(cusgGH7upkn), P_0.Uin);
			return Adf.Create(196612u, P_0.Uin, P_1, array, value.Version);
		}
		return null;
	}

	private void itBgPp8JyOV(Adf.Frame P_0, ushort P_1, ushort P_2)
	{
		if (P_1 != 0)
		{
			byte[] p_ = (byte[])P_0.Body.Clone();
			CachedReply cachedReply = new CachedReply(p_, P_1, P_0.Head.Version);
			lock (zJ6gPf84ekq)
			{
				NZ2gPziUH7c[P_1] = cachedReply;
				Ox6gGb9hOKe = cachedReply;
			}
			if (P_1 == 144)
			{
				VG1gPsjMjAN(p_, P_0.Head.Version);
			}
		}
	}

	private void VG1gPsjMjAN(byte[] P_0, ushort P_1)
	{
		if (string.IsNullOrEmpty(gVigGgtlI89))
		{
			return;
		}
		try
		{
			string directoryName = Path.GetDirectoryName(gVigGgtlI89);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			byte[] array = new byte[2 + P_0.Length];
			BinaryPrimitives.WriteUInt16BigEndian(array, P_1);
			P_0.CopyTo(array, 2);
			File.WriteAllBytes(gVigGgtlI89, array);
		}
		catch
		{
		}
	}

	private void o1UgPTWFLWq(string P_0)
	{
		if (Qm7gG0PGYuJ)
		{
			return;
		}
		Qm7gG0PGYuJ = true;
		try
		{
			if (!File.Exists(P_0))
			{
				return;
			}
			byte[] array = File.ReadAllBytes(P_0);
			if (array.Length != 193)
			{
				return;
			}
			byte[] subArray = array[2..];
			if (BinaryPrimitives.ReadUInt32BigEndian(subArray) != 0)
			{
				return;
			}
			ushort num = BinaryPrimitives.ReadUInt16BigEndian(subArray.AsSpan(6));
			CachedReply cachedReply = new CachedReply(subArray, num, BinaryPrimitives.ReadUInt16BigEndian(array));
			lock (zJ6gPf84ekq)
			{
				NZ2gPziUH7c[num] = cachedReply;
				Ox6gGb9hOKe = cachedReply;
			}
		}
		catch
		{
		}
	}

	private static bool peKgPAtipRU(Adf.Frame P_0, out ushort P_1, out ushort P_2)
	{
		P_1 = (P_2 = 0);
		if (P_0.Body.Length < 4)
		{
			return false;
		}
		P_1 = BinaryPrimitives.ReadUInt16BigEndian(P_0.Body);
		P_2 = BinaryPrimitives.ReadUInt16BigEndian(P_0.Body.AsSpan(2));
		return true;
	}

	static SceneReplyForge()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
