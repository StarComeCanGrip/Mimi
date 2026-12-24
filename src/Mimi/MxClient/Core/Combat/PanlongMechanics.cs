using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

using MxClient.Core.Combat.Recovered;


namespace MxClient.Core.Combat;

public sealed class PanlongMechanics
{
	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint PDPuKYTTPL2;

		[CompilerGenerated]
		private  byte rkauK4JpO7E;

		public Pet(uint P_0, byte P_1)
		{
			PDPuKYTTPL2 = P_0;
			rkauK4JpO7E = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint nLZuKLIJRQf()
		{
			return PDPuKYTTPL2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YaOuK8QqNBN(uint P_0)
		{
			PDPuKYTTPL2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte Ic2uKDoWrcP()
		{
			return rkauK4JpO7E;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dQ0uKJS9u61(byte P_0)
		{
			rkauK4JpO7E = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (OahuKrJ0ChC(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool OahuKrJ0ChC(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(nLZuKLIJRQf().ToString());
			P_0.Append(", Index = ");
			P_0.Append(Ic2uKDoWrcP().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pet P_0, Pet P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pet P_0, Pet P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(PDPuKYTTPL2) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(rkauK4JpO7E);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Pet)
			{
				return Equals((Pet)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Pet P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(PDPuKYTTPL2, P_0.PDPuKYTTPL2))
			{
				return EqualityComparer<byte>.Default.Equals(rkauK4JpO7E, P_0.rkauK4JpO7E);
			}
			return false;
		}

		[CompilerGenerated]
		public void y5IuK58j5ib(out uint P_0, out byte P_1)
		{
			P_0 = nLZuKLIJRQf();
			P_1 = Ic2uKDoWrcP();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PanlongObservationState
	{
		public int WyguKi3ax85;

		public int i70uKFiaEWa;

		public int usluK7JwQ3m;

		public int WgZuKn8Oety;

		public PanlongObservationState()
		{
		}

		static PanlongObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Cycle : IEquatable<Cycle>
	{

		[CompilerGenerated]
		private Type egOuKW8ZejA
		{
			[CompilerGenerated]
			get
			{
				return System.Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.PanlongMechanics.Cycle).TypeHandle);
			}
		}

		public Pet Source { get; init; }

		public byte Type { get; init; }

		public Pet Target { get; init; }

		[CompilerGenerated]
		private  uint S4DuKpOyj8N;

		[CompilerGenerated]
		private  uint T2BuKsMKb6F;

		[CompilerGenerated]
		private  int oaGuKTWDxUJ;

		public Cycle(Pet P_0, byte P_1, Pet P_2, uint P_3, uint P_4, int P_5)
		{
			this.Source = P_0;
			this.Type = P_1;
			this.Target = P_2;
			S4DuKpOyj8N = P_3;
			T2BuKsMKb6F = P_4;
			oaGuKTWDxUJ = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint HvtuKm74t7u()
		{
			return S4DuKpOyj8N;
		}

		[SpecialName]
		[CompilerGenerated]
		public void arOuKtsQVr7(uint P_0)
		{
			S4DuKpOyj8N = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint kM6uKCjYnej()
		{
			return T2BuKsMKb6F;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UFeuKhlOAGL(uint P_0)
		{
			T2BuKsMKb6F = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int KALuKRMFB87()
		{
			return oaGuKTWDxUJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Pe5uKQESxJC(int P_0)
		{
			oaGuKTWDxUJ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Cycle");
			stringBuilder.Append(" { ");
			if (RZguK3ULrb4(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool RZguK3ULrb4(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(HvtuKm74t7u().ToString());
			P_0.Append(", Start = ");
			P_0.Append(kM6uKCjYnej().ToString());
			P_0.Append(", Length = ");
			P_0.Append(KALuKRMFB87().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Cycle? P_0, Cycle? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Cycle? P_0, Cycle? P_1)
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
			return (((((EqualityComparer<System.Type>.Default.GetHashCode(egOuKW8ZejA) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.Type)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(S4DuKpOyj8N)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(T2BuKsMKb6F)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(oaGuKTWDxUJ);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Cycle);
		}

		[CompilerGenerated]
		public bool Equals(Cycle? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && egOuKW8ZejA == P_0.egOuKW8ZejA && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<byte>.Default.Equals(this.Type, P_0.Type) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(S4DuKpOyj8N, P_0.S4DuKpOyj8N))
				{
					if (EqualityComparer<uint>.Default.Equals(T2BuKsMKb6F, P_0.T2BuKsMKb6F))
					{
						return EqualityComparer<int>.Default.Equals(oaGuKTWDxUJ, P_0.oaGuKTWDxUJ);
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Cycle Q7GuKVX0EPB()
		{
			return new Cycle(this);
		}

		[CompilerGenerated]
		private Cycle(Cycle P_0)
		{
			this.Source = P_0.Source;
			this.Type = P_0.Type;
			this.Target = P_0.Target;
			S4DuKpOyj8N = P_0.S4DuKpOyj8N;
			T2BuKsMKb6F = P_0.T2BuKsMKb6F;
			oaGuKTWDxUJ = P_0.oaGuKTWDxUJ;
		}

		[CompilerGenerated]
		public void b3cuKl9VnO4(out Pet P_0, out byte P_1, out Pet P_2, out uint P_3, out uint P_4, out int P_5)
		{
			P_0 = Source;
			P_1 = Type;
			P_2 = Target;
			P_3 = HvtuKm74t7u();
			P_4 = kM6uKCjYnej();
			P_5 = KALuKRMFB87();
		}

		static Cycle()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public sealed class Readout : IEquatable<Readout>
	{

		[CompilerGenerated]
		private Type G7DuKfbGYDp
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.PanlongMechanics.Readout).TypeHandle);
			}
		}

		public int AttackMin { get; init; }

		public int AttackMax { get; init; }

		public int DefenseMin { get; init; }

		public int DefenseMax { get; init; }

		public int AttackStageMin { get; init; }

		public int AttackStageMax { get; init; }

		public int NextPowerMin => Math.Min(80, 30 * AttackMin);

		public int NextPowerMax => Math.Min(80, 30 * AttackMax);

		public int DefenseRateMin => Math.Min(80, 30 * DefenseMin);

		public int DefenseRateMax => Math.Min(80, 30 * DefenseMax);

		public Readout(int AttackMin, int AttackMax, int DefenseMin, int DefenseMax, int AttackStageMin, int AttackStageMax)
		{
			this.AttackMin = AttackMin;
			this.AttackMax = AttackMax;
			this.DefenseMin = DefenseMin;
			this.DefenseMax = DefenseMax;
			this.AttackStageMin = AttackStageMin;
			this.AttackStageMax = AttackStageMax;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Readout");
			stringBuilder.Append(" { ");
			if (z7EuKA34yO1(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool z7EuKA34yO1(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("AttackMin = ");
			P_0.Append(AttackMin.ToString());
			P_0.Append(", AttackMax = ");
			P_0.Append(AttackMax.ToString());
			P_0.Append(", DefenseMin = ");
			P_0.Append(DefenseMin.ToString());
			P_0.Append(", DefenseMax = ");
			P_0.Append(DefenseMax.ToString());
			P_0.Append(", AttackStageMin = ");
			P_0.Append(AttackStageMin.ToString());
			P_0.Append(", AttackStageMax = ");
			P_0.Append(AttackStageMax.ToString());
			P_0.Append(", NextPowerMin = ");
			P_0.Append(NextPowerMin.ToString());
			P_0.Append(", NextPowerMax = ");
			P_0.Append(NextPowerMax.ToString());
			P_0.Append(", DefenseRateMin = ");
			P_0.Append(DefenseRateMin.ToString());
			P_0.Append(", DefenseRateMax = ");
			P_0.Append(DefenseRateMax.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Readout? left, Readout? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Readout? left, Readout? right)
		{
			if ((object)left == right)
			{
				return true;
			}
			return left?.Equals(right) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<Type>.Default.GetHashCode(G7DuKfbGYDp) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.AttackMin)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.AttackMax)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.DefenseMin)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.DefenseMax)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.AttackStageMin)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.AttackStageMax);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Readout);
		}

		[CompilerGenerated]
		public bool Equals(Readout? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && G7DuKfbGYDp == other.G7DuKfbGYDp && EqualityComparer<int>.Default.Equals(this.AttackMin, other.AttackMin) && EqualityComparer<int>.Default.Equals(this.AttackMax, other.AttackMax) && EqualityComparer<int>.Default.Equals(this.DefenseMin, other.DefenseMin) && EqualityComparer<int>.Default.Equals(this.DefenseMax, other.DefenseMax))
				{
					if (EqualityComparer<int>.Default.Equals(this.AttackStageMin, other.AttackStageMin))
					{
						return EqualityComparer<int>.Default.Equals(this.AttackStageMax, other.AttackStageMax);
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Readout(Readout original)
		{
			this.AttackMin = original.AttackMin;
			this.AttackMax = original.AttackMax;
			this.DefenseMin = original.DefenseMin;
			this.DefenseMax = original.DefenseMax;
			this.AttackStageMin = original.AttackStageMin;
			this.AttackStageMax = original.AttackStageMax;
		}

		[CompilerGenerated]
		public void Deconstruct(out int AttackMin, out int AttackMax, out int DefenseMin, out int DefenseMax, out int AttackStageMin, out int AttackStageMax)
		{
			AttackMin = this.AttackMin;
			AttackMax = this.AttackMax;
			DefenseMin = this.DefenseMin;
			DefenseMax = this.DefenseMax;
			AttackStageMin = this.AttackStageMin;
			AttackStageMax = this.AttackStageMax;
		}

		static Readout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope44_0
	{
		public Pet mHduPdLiVIq;

		public CallbackScope44_0()
		{
		}

		static CallbackScope44_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public Pet cxeuPFrpRE2;

		public AttackResInfo YR1uP7wnAVU;

		public int L8VuPnueZSs;

		public byte[] MnRuPaOgD33;

		public CallbackScope47_0()
		{
		}

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public uint SmPuPVnAlET;

		public CallbackScope53_0()
		{
		}

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel mK2H02uunnq;

	public const string Key = "panlong/resource";

	private readonly Dictionary<Pet, PanlongObservationState> lFLH09Btwbw;

	private readonly Dictionary<(Pet, uint), Cycle> aPpH0krepO7;

	private readonly Dictionary<uint, byte> p01H0piWky3;

	private readonly Dictionary<Pet, uint> q3eH0s2mkhg;

	private readonly Dictionary<Pet, int> bn9H0TTciP9;

	private readonly Dictionary<Pet, int> WRrH0Ate6It;

	private readonly Dictionary<Pet, byte[]> jnOH01L3rcF;

	private readonly Dictionary<Pet, bool?> ySmH0fKOtm8;

	private readonly HashSet<Pet> fpIH0zrTqvc;

	private readonly HashSet<Pet> VPZHEbwwsxY;

	private readonly Dictionary<Pet, HashSet<byte>> SvsHEypQAY0;

	private readonly HashSet<string> XyBHEg680rJ;

	private readonly Dictionary<(uint, byte, byte), uint> AmnHEHOGj2J;

	private readonly HashSet<(Pet, uint)> b8CHE0O4Gvy;

	private readonly HashSet<(int, Pet, uint)> GLgHEEoRTFS;

	private readonly HashSet<(int, Pet, uint)> NgkHEupDXoL;

	private readonly Dictionary<(int, Pet, uint), int> r82HEKPGbqa;

	private readonly Dictionary<(Pet, uint), (int, int)> WJvHEPtaHtP;

	private readonly List<SkillCastEvent> wBiHEGqvbIr;

	private readonly List<SkillCastEvent> ek7HE6JYYvc;

	private readonly HashSet<(Pet, Pet)> iBVHEop263G;

	private readonly HashSet<(Pet, Pet)> srIHEMNOm3d;

	private readonly HashSet<(Pet, Pet)> uEkHESJASJl;

	private uint CEVHEx3NtLQ;

	private bool NM7HEcwoLbl;

	private bool UJoHErwbOIs;

	private bool IgsHE5Zg3IF;

	public PanlongMechanics(CombatModel model)
	{
		mK2H02uunnq = model;
		lFLH09Btwbw = new Dictionary<Pet, PanlongObservationState>();
		aPpH0krepO7 = new Dictionary<(Pet, uint), Cycle>();
		p01H0piWky3 = new Dictionary<uint, byte>();
		q3eH0s2mkhg = new Dictionary<Pet, uint>();
		bn9H0TTciP9 = new Dictionary<Pet, int>();
		WRrH0Ate6It = new Dictionary<Pet, int>();
		jnOH01L3rcF = new Dictionary<Pet, byte[]>();
		ySmH0fKOtm8 = new Dictionary<Pet, bool?>();
		fpIH0zrTqvc = new HashSet<Pet>();
		VPZHEbwwsxY = new HashSet<Pet>();
		SvsHEypQAY0 = new Dictionary<Pet, HashSet<byte>>();
		XyBHEg680rJ = new HashSet<string>(StringComparer.Ordinal);
		AmnHEHOGj2J = new Dictionary<(uint, byte, byte), uint>();
		b8CHE0O4Gvy = new HashSet<(Pet, uint)>();
		GLgHEEoRTFS = new HashSet<(int, Pet, uint)>();
		NgkHEupDXoL = new HashSet<(int, Pet, uint)>();
		r82HEKPGbqa = new Dictionary<(int, Pet, uint), int>();
		WJvHEPtaHtP = new Dictionary<(Pet, uint), (int, int)>();
		wBiHEGqvbIr = new List<SkillCastEvent>();
		ek7HE6JYYvc = new List<SkillCastEvent>();
		iBVHEop263G = new HashSet<(Pet, Pet)>();
		srIHEMNOm3d = new HashSet<(Pet, Pet)>();
		uEkHESJASJl = new HashSet<(Pet, Pet)>();
	}

	private bool Y5MH0l89rrF(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != mK2H02uunnq.MyUin)
			{
				return P_0 == mK2H02uunnq.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? q8xH0IyHJkb(Pet P_0)
	{
		if (Y5MH0l89rrF(P_0.nLZuKLIJRQf()))
		{
			return BattleState.Find((P_0.nLZuKLIJRQf() == mK2H02uunnq.MyUin) ? mK2H02uunnq.MySpirits : mK2H02uunnq.RivalSpirits, P_0.Ic2uKDoWrcP());
		}
		return null;
	}

	private bool CucH0WiNqQ6(Pet P_0)
	{
		SpiritState spiritState = q8xH0IyHJkb(P_0);
		if (spiritState != null && spiritState.Id == 2768 && spiritState.TalentId == 23)
		{
			return spiritState.TalentLevel > 0;
		}
		return false;
	}

	private bool m0bH0q5Gtaw(Pet P_0)
	{
		return p01H0piWky3.GetValueOrDefault(P_0.nLZuKLIJRQf()) == P_0.Ic2uKDoWrcP();
	}

	private bool NHfH0vskBuE(Pet P_0)
	{
		return bn9H0TTciP9.GetValueOrDefault(P_0, q8xH0IyHJkb(P_0)?.Hp ?? 0) > 0;
	}

	private bool M7DH0B0g9hW(Pet P_0)
	{
		if (q3eH0s2mkhg.ContainsKey(P_0))
		{
			return !m0bH0q5Gtaw(P_0);
		}
		return false;
	}

	private static bool xPHH0jItKTf(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.HpVar.HitTimes <= 0)
				{
					if (!f.IsPp)
					{
						if (f.HpVar.HpV != 0)
						{
							goto IL_0075;
						}
					}
					if (!f.HasAllHp && f.BuffVars.Count <= 0 && f.ImmunityVars.Count <= 0)
					{
						return f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				goto IL_0075;
				IL_0075:
				return true;
			});
		}
		return true;
	}

	public void Reset()
	{
		foreach (SpiritState item in mK2H02uunnq.MySpirits.Concat(mK2H02uunnq.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("panlong/resource");
			item.TalentDisplayMarks.Remove("panlong/seal");
		}
		WRrH0Ate6It.Clear();
		jnOH01L3rcF.Clear();
		ySmH0fKOtm8.Clear();
		lFLH09Btwbw.Clear();
		aPpH0krepO7.Clear();
		p01H0piWky3.Clear();
		q3eH0s2mkhg.Clear();
		bn9H0TTciP9.Clear();
		fpIH0zrTqvc.Clear();
		VPZHEbwwsxY.Clear();
		SvsHEypQAY0.Clear();
		XyBHEg680rJ.Clear();
		AmnHEHOGj2J.Clear();
		b8CHE0O4Gvy.Clear();
		GLgHEEoRTFS.Clear();
		NgkHEupDXoL.Clear();
		r82HEKPGbqa.Clear();
		WJvHEPtaHtP.Clear();
		wBiHEGqvbIr.Clear();
		ek7HE6JYYvc.Clear();
		iBVHEop263G.Clear();
		srIHEMNOm3d.Clear();
		uEkHESJASJl.Clear();
		CEVHEx3NtLQ = 0u;
		UJoHErwbOIs = (IgsHE5Zg3IF = (NM7HEcwoLbl = false));
	}

	public void Begin()
	{
		int num = 3;
		int num2 = default(int);
		while (true)
		{
			UJoHErwbOIs = true;
			num = 2;
			while (true)
			{
				p01H0piWky3[mK2H02uunnq.MyUin] = (byte)mK2H02uunnq.MyActiveIndex;
				while (true)
				{
					p01H0piWky3[mK2H02uunnq.RivalUin] = (byte)mK2H02uunnq.RivalActiveIndex;
					while (true)
					{
						IL_0069:
						(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
						{
							(mK2H02uunnq.MyUin, mK2H02uunnq.MySpirits),
							(mK2H02uunnq.RivalUin, mK2H02uunnq.RivalSpirits)
						};
						num = 14;
						while (true)
						{
							switch (num)
							{
							case 995:
								break;
							case 4:
								goto end_IL_000a;
							case 7:
								goto IL_0069;
							case 5:
							{
								(uint, List<SpiritState>) tuple = array[num2];
								var (num3, _) = tuple;
								using (List<SpiritState>.Enumerator enumerator = tuple.Item2.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										SpiritState current = enumerator.Current;
										Pet tqkdYsuKchLttTw4YBjY = new Pet(num3, (byte)current.Index);
										bn9H0TTciP9[tqkdYsuKchLttTw4YBjY] = current.Hp;
										WRrH0Ate6It[tqkdYsuKchLttTw4YBjY] = current.Shield;
										if (current.PpKnown)
										{
											jnOH01L3rcF[tqkdYsuKchLttTw4YBjY] = (byte[])current.Pps.Clone();
										}
										if (current.Id == 2768)
										{
											ySmH0fKOtm8[tqkdYsuKchLttTw4YBjY] = ((mK2H02uunnq.Round == 0) ? new bool?(false) : ((bool?)null));
										}
										if (CucH0WiNqQ6(tqkdYsuKchLttTw4YBjY))
										{
											lFLH09Btwbw[tqkdYsuKchLttTw4YBjY] = new PanlongObservationState
											{
												i70uKFiaEWa = ((mK2H02uunnq.Round != 0 && m0bH0q5Gtaw(tqkdYsuKchLttTw4YBjY)) ? 3 : 0),
												WgZuKn8Oety = ((mK2H02uunnq.Round != 0 && m0bH0q5Gtaw(tqkdYsuKchLttTw4YBjY)) ? 3 : 0)
											};
										}
									}
								}
								goto case 6;
							}
							case 2:
								goto end_IL_0045;
							case 14:
								num2 = 0;
								goto case 1;
							case 0:
								Refresh();
								return;
							case 6:
								num2++;
								goto case 1;
							case 1:
								if (num2 < array.Length)
								{
									goto case 5;
								}
								goto case 0;
							default:
								goto end_IL_00d8;
							}
							continue;
							end_IL_000a:
							break;
						}
						break;
					}
					continue;
					end_IL_0045:
					break;
				}
				continue;
				end_IL_00d8:
				break;
			}
		}
	}

	private void cOrH0ZO7BSG(Pet P_0)
	{
		if (lFLH09Btwbw.TryGetValue(P_0, out PanlongObservationState value))
		{
			value.WyguKi3ax85 = (value.i70uKFiaEWa = (value.usluK7JwQ3m = (value.WgZuKn8Oety = 0)));
		}
		bvdH0UMmlBF(P_0);
	}

	private void bvdH0UMmlBF(Pet P_0)
	{
		CallbackScope44_0 CS_0024_003C_003E8__locals3 = new CallbackScope44_0();
		CS_0024_003C_003E8__locals3.mHduPdLiVIq = P_0;
		(Pet, uint)[] array = (from x in aPpH0krepO7
			where x.Value.Source == CS_0024_003C_003E8__locals3.mHduPdLiVIq || (x.Value.HvtuKm74t7u() == 2415 && x.Value.Target == CS_0024_003C_003E8__locals3.mHduPdLiVIq)
			select ((Pet, uint))x.Key).ToArray();
		foreach ((Pet, uint) key in array)
		{
			aPpH0krepO7.Remove(key);
		}
	}

	private void vw5H0mq6SEH(uint P_0, byte P_1, bool P_2 = false)
	{
		Pet tqkdYsuKchLttTw4YBjY = new Pet(P_0, P_1);
		SpiritState spiritState = q8xH0IyHJkb(tqkdYsuKchLttTw4YBjY);
		bool flag = spiritState == null || spiritState.Id == 0;
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		byte valueOrDefault = p01H0piWky3.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			if (valueOrDefault > 0)
			{
				Pet tqkdYsuKchLttTw4YBjY2 = new Pet(P_0, valueOrDefault);
				cOrH0ZO7BSG(tqkdYsuKchLttTw4YBjY2);
				q3eH0s2mkhg[tqkdYsuKchLttTw4YBjY2] = CEVHEx3NtLQ;
			}
			p01H0piWky3[P_0] = P_1;
			if (P_2)
			{
				q3eH0s2mkhg.Remove(tqkdYsuKchLttTw4YBjY);
			}
			if (CucH0WiNqQ6(tqkdYsuKchLttTw4YBjY))
			{
				lFLH09Btwbw[tqkdYsuKchLttTw4YBjY] = new PanlongObservationState();
			}
		}
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (!UJoHErwbOIs)
		{
			Begin();
		}
		AmnHEHOGj2J[(change.Id, change.OldIndex, change.NewIndex)] = Math.Max(CEVHEx3NtLQ, mK2H02uunnq.Round) + 1;
		vw5H0mq6SEH(change.Id, change.NewIndex, true);
		Refresh();
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (result.Round < CEVHEx3NtLQ || result.Round < mK2H02uunnq.Round)
		{
			return;
		}
		(uint, byte, byte) key = default((uint, byte, byte));
		bool flag2 = default(bool);
		int num9 = default(int);
		Pet[] array = default(Pet[]);
		Pet tqkdYsuKchLttTw4YBjY3 = default(Pet);
		KeyValuePair<(Pet, uint), Cycle>[] array2 = default(KeyValuePair<(Pet, uint), Cycle>[]);
		Cycle bU17VkuKaMBOVyBnRD2u2 = default(Cycle);
		(Pet, uint) tuple = default((Pet, uint));
		List<SpiritState>.Enumerator enumerator5 = default(List<SpiritState>.Enumerator);
		uint item2 = default(uint);
		Dictionary<Pet, PanlongObservationState>.Enumerator enumerator6 = default(Dictionary<Pet, PanlongObservationState>.Enumerator);
		KeyValuePair<(Pet, uint), Cycle> keyValuePair = default(KeyValuePair<(Pet, uint), Cycle>);
		Pet key6 = default(Pet);
		bool? flag14 = default(bool?);
		(uint, List<SpiritState>)[] array3 = default((uint, List<SpiritState>)[]);
		(uint, byte, byte)[] array4 = default((uint, byte, byte)[]);
		while (!IgsHE5Zg3IF)
		{
			if (!UJoHErwbOIs)
			{
				goto IL_03f7;
			}
			goto IL_1cf9;
			IL_1cf9:
			wBiHEGqvbIr.Clear();
			int num = 59;
			while (true)
			{
				IL_1d72:
				GLgHEEoRTFS.Clear();
				while (true)
				{
					IL_1aca:
					NgkHEupDXoL.Clear();
					r82HEKPGbqa.Clear();
					while (true)
					{
						IL_1c93:
						if (result.Round != CEVHEx3NtLQ)
						{
							if (!NM7HEcwoLbl)
							{
								goto IL_018a;
							}
							goto IL_02e6;
						}
						goto IL_1e71;
						IL_023f:
						AmnHEHOGj2J.Remove(key);
						goto IL_1d59;
						IL_1e71:
						while (true)
						{
							IL_1e71_2:
							NM7HEcwoLbl = result.wi2gqyHa9Yj?.ghFgUQqgkFF() ?? false;
							while (true)
							{
								IL_1ddc:
								int num2 = 0;
								while (true)
								{
									IL_1ca9:
									List<FightBlock>.Enumerator enumerator = result.Blocks.GetEnumerator();
									while (true)
									{
										IL_07f1:
										try
										{
											while (enumerator.MoveNext())
											{
												FightBlock current = enumerator.Current;
												CallbackScope47_0 CS_0024_003C_003E8__locals125 = new CallbackScope47_0();
												Pet tqkdYsuKchLttTw4YBjY;
												bool flag;
												if (!(current.Value is BuffAffect buffAffect))
												{
													object value = current.Value;
													CS_0024_003C_003E8__locals125.YR1uP7wnAVU = value as AttackResInfo;
													if (CS_0024_003C_003E8__locals125.YR1uP7wnAVU == null)
													{
														continue;
													}
													num2++;
													FightSettlementContext? bqmDTygUaOsB0QZxvpyC = result.wi2gqyHa9Yj;
													if (bqmDTygUaOsB0QZxvpyC != null && bqmDTygUaOsB0QZxvpyC.B8VgUVEvgv7(num2))
													{
														continue;
													}
													CS_0024_003C_003E8__locals125.cxeuPFrpRE2 = new Pet(CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OffenseId, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OffenseIndex);
													tqkdYsuKchLttTw4YBjY = new Pet(CS_0024_003C_003E8__locals125.YR1uP7wnAVU.DefenseId, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.DefenseIndex);
													if (!Y5MH0l89rrF(CS_0024_003C_003E8__locals125.cxeuPFrpRE2.nLZuKLIJRQf()))
													{
														continue;
													}
													byte skillType = CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType;
													flag = skillType >= 1 && skillType <= 4 && !CombatModel.t4ggvr3bS3v(CS_0024_003C_003E8__locals125.YR1uP7wnAVU);
													if (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType == 2)
													{
														uint skillId = CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId;
														if (skillId >= 1 && skillId <= 6)
														{
															(uint, byte, byte) key2 = (CS_0024_003C_003E8__locals125.cxeuPFrpRE2.nLZuKLIJRQf(), CS_0024_003C_003E8__locals125.cxeuPFrpRE2.Ic2uKDoWrcP(), (byte)CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId);
															if (AmnHEHOGj2J.TryGetValue(key2, out var value2) && value2 >= CEVHEx3NtLQ)
															{
																continue;
															}
															AmnHEHOGj2J[key2] = CEVHEx3NtLQ;
															vw5H0mq6SEH(CS_0024_003C_003E8__locals125.cxeuPFrpRE2.nLZuKLIJRQf(), (byte)CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId, true);
															goto IL_178e;
														}
													}
													if (M7DH0B0g9hW(CS_0024_003C_003E8__locals125.cxeuPFrpRE2))
													{
														continue;
													}
													if (flag)
													{
														vw5H0mq6SEH(CS_0024_003C_003E8__locals125.cxeuPFrpRE2.nLZuKLIJRQf(), CS_0024_003C_003E8__locals125.cxeuPFrpRE2.Ic2uKDoWrcP());
													}
													goto IL_178e;
												}
												hwEH0hp0Aky(buffAffect);
												continue;
												IL_1733:
												PanlongObservationState value3;
												int? num4;
												if (flag2)
												{
													value3.WyguKi3ax85 = Math.Min(3, value3.WyguKi3ax85 + 1);
													value3.i70uKFiaEWa = Math.Min(3, value3.i70uKFiaEWa + 1);
												}
												else if (num4 == 3)
												{
													value3.usluK7JwQ3m = Math.Min(3, value3.usluK7JwQ3m + 1);
													value3.WgZuKn8Oety = Math.Min(3, value3.WgZuKn8Oety + 1);
												}
												goto IL_138f;
												IL_0b13:
												bool flag3;
												bool flag4;
												bool flag5;
												if (flag || flag3 || flag4 || flag5)
												{
													if (m0bH0q5Gtaw(CS_0024_003C_003E8__locals125.cxeuPFrpRE2))
													{
														WRrH0Ate6It[CS_0024_003C_003E8__locals125.cxeuPFrpRE2] = CS_0024_003C_003E8__locals125.YR1uP7wnAVU.MyProxy;
													}
													if (Y5MH0l89rrF(tqkdYsuKchLttTw4YBjY.nLZuKLIJRQf()) && m0bH0q5Gtaw(tqkdYsuKchLttTw4YBjY))
													{
														WRrH0Ate6It[tqkdYsuKchLttTw4YBjY] = CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OtherProxy;
													}
												}
												if (!flag || CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType != 1 || CS_0024_003C_003E8__locals125.YR1uP7wnAVU.MyUsePp != 1)
												{
													if (flag && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.MyUsePp == 0)
													{
														iBVHEop263G.Remove((CS_0024_003C_003E8__locals125.cxeuPFrpRE2, tqkdYsuKchLttTw4YBjY));
														srIHEMNOm3d.Remove((CS_0024_003C_003E8__locals125.cxeuPFrpRE2, tqkdYsuKchLttTw4YBjY));
													}
												}
												else
												{
													iBVHEop263G.Add((CS_0024_003C_003E8__locals125.cxeuPFrpRE2, tqkdYsuKchLttTw4YBjY));
												}
												Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
												foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals125.YR1uP7wnAVU.AttackAffects)
												{
													string text = JsonSerializer.Serialize(new
													{
														CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OffenseId,
														CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OffenseIndex,
														CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId,
														attackAffect.Id,
														attackAffect.Index,
														attackAffect.HpVar,
														attackAffect.BuffVars,
														attackAffect.ImmunityVars,
														attackAffect.ProVars,
														attackAffect.HasAllHp,
														attackAffect.AllSpiritsHp
													});
													int valueOrDefault = dictionary.GetValueOrDefault(text);
													dictionary[text] = valueOrDefault + 1;
													if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4)
													{
														jnOH01L3rcF[new Pet(attackAffect.Id, attackAffect.Index)] = (byte[])attackAffect.PpVar.Clone();
													}
													if (!XyBHEg680rJ.Add(text + "/" + valueOrDefault))
													{
														continue;
													}
													if (!attackAffect.IsPp || attackAffect.HpVar.HitTimes > 0)
													{
														HWiH0wTplhV(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.HpVar);
													}
													foreach (BuffInfo buffVar in attackAffect.BuffVars)
													{
														YbiH0C2VNdi(new Pet(attackAffect.Id, attackAffect.Index), buffVar.Id, buffVar.BuffType == 2);
													}
													if (attackAffect.HasAllHp)
													{
														for (int i = 0; i < Math.Min(6, attackAffect.AllSpiritsHp.Count); i++)
														{
															NRfH0tgKRuJ(new Pet(attackAffect.Id, (byte)(i + 1)), attackAffect.AllSpiritsHp[i]);
														}
													}
												}
												continue;
												IL_138f:
												(Pet, uint) key3;
												int num6;
												if (aPpH0krepO7.TryGetValue(key3, out Cycle value4))
												{
													if ((CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId != 2415 || value4.Target == tqkdYsuKchLttTw4YBjY) && m0bH0q5Gtaw(CS_0024_003C_003E8__locals125.cxeuPFrpRE2) && NHfH0vskBuE(CS_0024_003C_003E8__locals125.cxeuPFrpRE2) && m0bH0q5Gtaw(tqkdYsuKchLttTw4YBjY))
													{
														num6 = (NHfH0vskBuE(tqkdYsuKchLttTw4YBjY) ? 1 : 0);
														goto IL_1a5e;
													}
												}
												num6 = 0;
												goto IL_1a5e;
												IL_1a5e:
												bool flag6 = (byte)num6 != 0;
												if (flag6)
												{
													if (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId == 2412)
													{
														if (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.MyProxy > 0 && WRrH0Ate6It.TryGetValue(CS_0024_003C_003E8__locals125.cxeuPFrpRE2, out var value5))
														{
															flag4 = CS_0024_003C_003E8__locals125.YR1uP7wnAVU.MyProxy != value5;
															goto IL_0f0e;
														}
													}
												}
												flag4 = false;
												goto IL_0f0e;
												IL_0f0e:
												flag5 = flag6 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId == 2415 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OtherUsePp == 1;
												bool flag7;
												if (flag6 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId == 2415 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType == 5 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OtherUsePp == 0 && CEVHEx3NtLQ == value4.kM6uKCjYnej() + value4.KALuKRMFB87() && !uEkHESJASJl.Contains((tqkdYsuKchLttTw4YBjY, CS_0024_003C_003E8__locals125.cxeuPFrpRE2)))
												{
													flag7 = iBVHEop263G.Contains((tqkdYsuKchLttTw4YBjY, CS_0024_003C_003E8__locals125.cxeuPFrpRE2)) || srIHEMNOm3d.Contains((tqkdYsuKchLttTw4YBjY, CS_0024_003C_003E8__locals125.cxeuPFrpRE2));
												}
												else
												{
													flag7 = false;
												}
												if (!flag6 || CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType != 5 || CS_0024_003C_003E8__locals125.YR1uP7wnAVU.AttackAffects.Count != 0 || CS_0024_003C_003E8__locals125.YR1uP7wnAVU.IsMiss || CEVHEx3NtLQ < value4.kM6uKCjYnej() + value4.KALuKRMFB87() || (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId == 2415 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OtherUsePp != 0))
												{
													flag2 = flag6 && (flag3 || flag4 || flag5);
													if (flag2)
													{
														byte skillType = CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType;
														bool flag8 = ((skillType == 1 || skillType == 5) ? true : false);
														flag2 = flag8;
													}
													if (flag2 && (object)value4 != null && CEVHEx3NtLQ >= value4.kM6uKCjYnej())
													{
														if (CEVHEx3NtLQ - value4.kM6uKCjYnej() < value4.KALuKRMFB87())
														{
															goto IL_0ada;
														}
														if (flag5 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType == 5)
														{
															if (CEVHEx3NtLQ - value4.kM6uKCjYnej() == value4.KALuKRMFB87())
															{
																goto IL_0ada;
															}
														}
													}
												}
												else
												{
													if (flag7 && !b8CHE0O4Gvy.Contains((CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId)))
													{
														r82HEKPGbqa[(num2, CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId)] = value4.KALuKRMFB87() + 1;
														NgkHEupDXoL.Add((num2, CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId));
														b8CHE0O4Gvy.Add((CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId));
													}
													else if (!r82HEKPGbqa.ContainsKey((num2, CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId)))
													{
														GLgHEEoRTFS.Add((num2, CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId));
													}
													if (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId == 2415)
													{
														uEkHESJASJl.Add((tqkdYsuKchLttTw4YBjY, CS_0024_003C_003E8__locals125.cxeuPFrpRE2));
													}
												}
												goto IL_0b13;
												IL_178e:
												if (flag && Y5MH0l89rrF(tqkdYsuKchLttTw4YBjY.nLZuKLIJRQf()) && !M7DH0B0g9hW(tqkdYsuKchLttTw4YBjY))
												{
													vw5H0mq6SEH(tqkdYsuKchLttTw4YBjY.nLZuKLIJRQf(), tqkdYsuKchLttTw4YBjY.Ic2uKDoWrcP());
												}
												flag3 = xPHH0jItKTf(CS_0024_003C_003E8__locals125.YR1uP7wnAVU);
												key3 = (CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId);
												bool num7 = aPpH0krepO7.TryGetValue(key3, out value4) && CEVHEx3NtLQ > value4.kM6uKCjYnej() && CEVHEx3NtLQ - value4.kM6uKCjYnej() < value4.KALuKRMFB87();
												bool flag9 = flag && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType == 1 && CS_0024_003C_003E8__locals125.cxeuPFrpRE2.nLZuKLIJRQf() == mK2H02uunnq.MyUin && mK2H02uunnq.GetActionRequestTracker().HasMatchingAck(CEVHEx3NtLQ, CS_0024_003C_003E8__locals125.cxeuPFrpRE2.Ic2uKDoWrcP(), CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId) && result.Blocks.Count(delegate(FightBlock b)
												{
													AttackResInfo attackResInfo = b.Value as AttackResInfo;
													return attackResInfo != null && attackResInfo.SkillType == 1 && attackResInfo.OffenseId == CS_0024_003C_003E8__locals125.cxeuPFrpRE2.nLZuKLIJRQf() && attackResInfo.OffenseIndex == CS_0024_003C_003E8__locals125.cxeuPFrpRE2.Ic2uKDoWrcP() && attackResInfo.SkillId == CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId;
												}) == 1;
												SpiritState spiritState = q8xH0IyHJkb(CS_0024_003C_003E8__locals125.cxeuPFrpRE2);
												CS_0024_003C_003E8__locals125.L8VuPnueZSs = ((spiritState != null) ? Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId) : (-1));
												bool flag10 = CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType == 1 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.MyUsePp == 0 && CS_0024_003C_003E8__locals125.L8VuPnueZSs >= 0 && jnOH01L3rcF.TryGetValue(CS_0024_003C_003E8__locals125.cxeuPFrpRE2, out CS_0024_003C_003E8__locals125.MnRuPaOgD33) && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals125.cxeuPFrpRE2.nLZuKLIJRQf() && f.Index == CS_0024_003C_003E8__locals125.cxeuPFrpRE2.Ic2uKDoWrcP() && f.IsPp && CS_0024_003C_003E8__locals125.L8VuPnueZSs < f.PpVar.Length && f.PpVar[CS_0024_003C_003E8__locals125.L8VuPnueZSs] < CS_0024_003C_003E8__locals125.MnRuPaOgD33[CS_0024_003C_003E8__locals125.L8VuPnueZSs]);
												bool flag11 = num7 && !flag10 && !flag9;
												if (flag && !flag11)
												{
													VPZHEbwwsxY.Add(CS_0024_003C_003E8__locals125.cxeuPFrpRE2);
												}
												if (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillType == 1 && flag3 && !flag11 && m0bH0q5Gtaw(CS_0024_003C_003E8__locals125.cxeuPFrpRE2) && NHfH0vskBuE(CS_0024_003C_003E8__locals125.cxeuPFrpRE2) && fpIH0zrTqvc.Add(CS_0024_003C_003E8__locals125.cxeuPFrpRE2))
												{
													SpiritState? spiritState2 = q8xH0IyHJkb(CS_0024_003C_003E8__locals125.cxeuPFrpRE2);
													if (spiritState2 != null && spiritState2.Id == 2768)
													{
														if (flag9 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId != 2415 && CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OtherUsePp == 1)
														{
															srIHEMNOm3d.Add((tqkdYsuKchLttTw4YBjY, CS_0024_003C_003E8__locals125.cxeuPFrpRE2));
														}
														uint skillId = CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId;
														flag2 = ((skillId == 2412 || skillId - 2414 <= 1) ? true : false);
														if (flag2 && ((CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId == 2415) ? (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OtherUsePp == 1) : (!CS_0024_003C_003E8__locals125.YR1uP7wnAVU.IsMiss)))
														{
															aPpH0krepO7[key3] = new Cycle(CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.OffenseType, tqkdYsuKchLttTw4YBjY, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId, CEVHEx3NtLQ, (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId == 2412) ? 6 : 3);
														}
														if (CucH0WiNqQ6(CS_0024_003C_003E8__locals125.cxeuPFrpRE2))
														{
															if (!lFLH09Btwbw.TryGetValue(CS_0024_003C_003E8__locals125.cxeuPFrpRE2, out value3))
															{
																Dictionary<Pet, PanlongObservationState> dictionary2 = lFLH09Btwbw;
																Pet key4 = CS_0024_003C_003E8__locals125.cxeuPFrpRE2;
																PanlongObservationState obj = new PanlongObservationState
																{
																	i70uKFiaEWa = 3,
																	WgZuKn8Oety = 3
																};
																value3 = obj;
																dictionary2[key4] = obj;
															}
															WJvHEPtaHtP[(CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId)] = (Math.Min(80, 30 * value3.WyguKi3ax85), Math.Min(80, 30 * value3.i70uKFiaEWa));
															int? obj2;
															if (cat != null)
															{
																obj2 = cat.Skill(CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId)?.DamageType;
															}
															else
															{
																int? num8 = null;
																obj2 = num8;
															}
															num4 = obj2;
															if (num4.HasValue)
															{
																num9 = num4.GetValueOrDefault();
																if ((uint)(num9 - 1) <= 1u)
																{
																	flag2 = true;
																	goto IL_1733;
																}
															}
															flag2 = false;
															goto IL_1733;
														}
													}
												}
												goto IL_138f;
												IL_0ada:
												r82HEKPGbqa[(num2, CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId)] = (int)(CEVHEx3NtLQ - value4.kM6uKCjYnej() + 1);
												b8CHE0O4Gvy.Add((CS_0024_003C_003E8__locals125.cxeuPFrpRE2, CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId));
												if (CS_0024_003C_003E8__locals125.YR1uP7wnAVU.SkillId == 2412 && !CS_0024_003C_003E8__locals125.YR1uP7wnAVU.IsMiss)
												{
													ySmH0fKOtm8[CS_0024_003C_003E8__locals125.cxeuPFrpRE2] = true;
												}
												goto IL_0b13;
											}
										}
										finally
										{
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										}
										while (true)
										{
											IL_1cca:
											if (NM7HEcwoLbl)
											{
												goto IL_03da;
											}
											goto IL_03e7;
											IL_03e7:
											CombatResultInfo combatResInfo;
											if (!NM7HEcwoLbl)
											{
												while (true)
												{
													IL_07cf:
													combatResInfo = result.CombatResInfo;
													while (combatResInfo != null && combatResInfo.Finished == 0)
													{
														while (true)
														{
															IL_1d62:
															ek7HE6JYYvc.Clear();
															while (true)
															{
																IL_0722:
																Dictionary<(Pet, uint), Cycle>.ValueCollection.Enumerator enumerator4 = aPpH0krepO7.Values.GetEnumerator();
																num = 29;
																while (true)
																{
																	switch (num)
																	{
																	case 1058:
																		break;
																	case 67:
																		goto end_IL_0007;
																	case 13:
																		goto IL_0183;
																	case 56:
																		goto IL_018a;
																	case 45:
																		goto IL_019a;
																	case 47:
																		goto IL_023f;
																	case 78:
																		goto IL_0252;
																	default:
																		goto IL_02ca;
																	case 54:
																		goto IL_02d7;
																	case 32:
																		goto IL_02e6;
																	case 60:
																		goto IL_02fe;
																	case 8:
																		goto IL_031f;
																	case 37:
																		goto IL_0328;
																	case 70:
																		goto IL_033b;
																	case 12:
																		goto IL_03b9;
																	case 58:
																		goto IL_03da;
																	case 5:
																		goto end_IL_1c93;
																	case 21:
																		goto IL_0402;
																	case 2:
																	case 4:
																		goto IL_0411;
																	case 57:
																		goto IL_0420;
																	case 26:
																		goto IL_0430;
																	case 23:
																		goto IL_043b;
																	case 29:
																		try
																		{
																			while (enumerator4.MoveNext())
																			{
																				Cycle current4 = enumerator4.Current;
																				Pet tqkdYsuKchLttTw4YBjY2 = ((current4.HvtuKm74t7u() == 2415) ? current4.Target : new Pet(current4.Target.nLZuKLIJRQf(), p01H0piWky3.GetValueOrDefault(current4.Target.nLZuKLIJRQf())));
																				if (CEVHEx3NtLQ <= current4.kM6uKCjYnej() || CEVHEx3NtLQ - current4.kM6uKCjYnej() >= current4.KALuKRMFB87())
																				{
																					continue;
																				}
																				if (!m0bH0q5Gtaw(current4.Source) || !NHfH0vskBuE(current4.Source) || !m0bH0q5Gtaw(tqkdYsuKchLttTw4YBjY2) || !NHfH0vskBuE(tqkdYsuKchLttTw4YBjY2))
																				{
																					continue;
																				}
																				HashSet<byte>? valueOrDefault2 = SvsHEypQAY0.GetValueOrDefault(current4.Source);
																				bool flag12 = valueOrDefault2 != null && valueOrDefault2.Count > 0 && !VPZHEbwwsxY.Contains(current4.Source);
																				bool flag13 = current4.HvtuKm74t7u() == 2415 && iBVHEop263G.Contains((tqkdYsuKchLttTw4YBjY2, current4.Source));
																				if (((current4.HvtuKm74t7u() == 2415) ? flag13 : flag12) && !b8CHE0O4Gvy.Contains((current4.Source, current4.HvtuKm74t7u())))
																				{
																					SkillCastEvent item = new SkillCastEvent(CEVHEx3NtLQ, num2, current4.Source.nLZuKLIJRQf(), current4.Type, current4.Source.Ic2uKDoWrcP(), current4.HvtuKm74t7u(), 5, tqkdYsuKchLttTw4YBjY2.nLZuKLIJRQf(), tqkdYsuKchLttTw4YBjY2.Ic2uKDoWrcP(), IsMiss: false, IsShaut: false, IsHurt: false, 0, 0, 0)
																					{
																						ImplicitPhase = (int)(CEVHEx3NtLQ - current4.kM6uKCjYnej() + 1),
																						ImplicitContinuation = true,
																						ContinuationSpeed = (flag12 ? new int?(8) : ((int?)null))
																					};
																					if (!flag12)
																					{
																						b8CHE0O4Gvy.Add((current4.Source, current4.HvtuKm74t7u()));
																						wBiHEGqvbIr.Add(item);
																					}
																					else
																					{
																						ek7HE6JYYvc.Add(item);
																					}
																				}
																			}
																		}
																		finally
																		{
																			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																		}
																		goto end_IL_1b71;
																	case 36:
																		goto IL_0722;
																	case 25:
																	case 27:
																		goto IL_077d;
																	case 31:
																		goto IL_078c;
																	case 17:
																		goto IL_0793;
																	case 15:
																		goto IL_07a1;
																	case 53:
																		goto IL_07cf;
																	case 52:
																		goto IL_07dc;
																	case 68:
																		goto IL_07f1;
																	case 11:
																		goto IL_1aca;
																	case 61:
																		goto IL_1aea;
																	case 3:
																		goto IL_1af9;
																	case 0:
																		goto IL_1b09;
																	case 41:
																		goto IL_1b22;
																	case 6:
																		goto IL_1b2f;
																	case 16:
																	case 48:
																		goto IL_1b41;
																	case 38:
																		goto IL_1b50;
																	case 46:
																		goto IL_1b5d;
																	case 44:
																		goto IL_1b61;
																	case 49:
																		goto IL_1b71;
																	case 65:
																		goto IL_1b7d;
																	case 18:
																		goto IL_1b94;
																	case 35:
																		goto IL_1b9b;
																	case 19:
																	case 20:
																	case 22:
																		goto IL_1c0b;
																	case 42:
																		goto IL_1c14;
																	case 9:
																		goto IL_1c30;
																	case 39:
																		goto IL_1c57;
																	case 30:
																		goto IL_1c73;
																	case 51:
																		goto IL_1c83;
																	case 43:
																		goto IL_1c93;
																	case 10:
																		goto IL_1ca9;
																	case 69:
																		goto IL_1cca;
																	case 14:
																		goto IL_1ce9;
																	case 66:
																		goto IL_1d0a;
																	case 1:
																		goto IL_1d47;
																	case 55:
																		goto IL_1d59;
																	case 63:
																		goto IL_1d62;
																	case 59:
																		goto IL_1d72;
																	case 34:
																		goto IL_1d82;
																	case 40:
																		goto IL_1d8f;
																	case 7:
																		goto IL_1dae;
																	case 24:
																		goto IL_1dbe;
																	case 50:
																		goto IL_1dca;
																	case 28:
																		goto IL_1ddc;
																	case 64:
																		goto IL_1e71_2;
																	case 62:
																		goto end_IL_1b71;
																	}
																	continue;
																	end_IL_0007:
																	break;
																}
																break;
															}
															break;
														}
														goto end_IL_1cca;
														end_IL_1b71:
														break;
														IL_1b71:;
													}
													break;
												}
											}
											array = (from x in bn9H0TTciP9
												where x.Value <= 0
												select x.Key).ToArray();
											goto IL_1b5d;
											IL_1c73:
											IgsHE5Zg3IF = true;
											num = 66;
											goto IL_1d0a;
											IL_03da:
											ek7HE6JYYvc.Clear();
											goto IL_03e7;
											IL_1b2f:
											if (combatResInfo.Finished == 0)
											{
												goto IL_07dc;
											}
											goto IL_1c73;
											IL_1ce9:
											ek7HE6JYYvc.Clear();
											goto IL_07dc;
											IL_1d0a:
											aPpH0krepO7.Clear();
											wBiHEGqvbIr.Clear();
											goto IL_1ce9;
											IL_0430:
											trace?.Invoke($"panlong round={CEVHEx3NtLQ} resources={lFLH09Btwbw.Count}");
											return;
											IL_07dc:
											Refresh();
											goto IL_0430;
											IL_1b5d:
											num9 = 0;
											goto IL_1b41;
											IL_1b41:
											if (num9 >= array.Length)
											{
												goto IL_02ca;
											}
											goto IL_077d;
											IL_077d:
											tqkdYsuKchLttTw4YBjY3 = array[num9];
											goto IL_1b22;
											IL_1b22:
											bvdH0UMmlBF(tqkdYsuKchLttTw4YBjY3);
											num9++;
											goto IL_1b41;
											IL_02ca:
											combatResInfo = result.CombatResInfo;
											goto IL_1c14;
											IL_1c14:
											if (combatResInfo == null)
											{
												goto IL_07dc;
											}
											goto IL_1b2f;
											end_IL_1cca:
											break;
										}
										break;
									}
									break;
								}
								break;
							}
							break;
						}
						goto IL_0162;
						IL_02e6:
						if (result.Round != CEVHEx3NtLQ + 1)
						{
							goto IL_018a;
						}
						goto IL_0793;
						IL_0793:
						array2 = aPpH0krepO7.ToArray();
						num9 = 0;
						goto IL_1dca;
						IL_0162:
						if (CEVHEx3NtLQ - bU17VkuKaMBOVyBnRD2u2.kM6uKCjYnej() > bU17VkuKaMBOVyBnRD2u2.KALuKRMFB87())
						{
							goto IL_1c0b;
						}
						goto IL_1c30;
						IL_1c30:
						if (!b8CHE0O4Gvy.Contains(tuple))
						{
							num = 78;
							goto IL_0252;
						}
						goto IL_1c0b;
						IL_019a:
						try
						{
							while (enumerator5.MoveNext())
							{
								SpiritState current5 = enumerator5.Current;
								SvsHEypQAY0[new Pet(item2, (byte)current5.Index)] = (from b in current5.Buffs
									where BuffNames.IsControl(b.Id)
									select b.Id).ToHashSet();
							}
						}
						finally
						{
							((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
						}
						goto IL_031f;
						IL_0252:
						Dictionary<(Pet, uint), Cycle> dictionary3 = aPpH0krepO7;
						(Pet, uint) key5 = tuple;
						Cycle obj3 = bU17VkuKaMBOVyBnRD2u2.Q7GuKVX0EPB();
						obj3.UFeuKhlOAGL(bU17VkuKaMBOVyBnRD2u2.kM6uKCjYnej() + 1);
						dictionary3[key5] = obj3;
						goto IL_1c0b;
						IL_1c0b:
						num9++;
						goto IL_1dca;
						IL_1dca:
						if (num9 >= array2.Length)
						{
							num = 56;
							goto IL_018a;
						}
						goto IL_1d47;
						IL_1d59:
						num9++;
						goto IL_0402;
						IL_018a:
						if (CEVHEx3NtLQ == 0)
						{
							goto IL_03b9;
						}
						goto IL_043b;
						IL_043b:
						if (result.Round > CEVHEx3NtLQ + 1)
						{
							enumerator6 = lFLH09Btwbw.GetEnumerator();
							goto IL_033b;
						}
						goto IL_03b9;
						IL_1d47:
						keyValuePair = array2[num9];
						num = 51;
						goto IL_1c83;
						IL_033b:
						try
						{
							while (enumerator6.MoveNext())
							{
								KeyValuePair<Pet, PanlongObservationState> current6 = enumerator6.Current;
								var (tqkdYsuKchLttTw4YBjY5, rendNjuKeZcerdwRAXwJ3) = (KeyValuePair<Pet, PanlongObservationState>)(current6);
								if (m0bH0q5Gtaw(tqkdYsuKchLttTw4YBjY5))
								{
									rendNjuKeZcerdwRAXwJ3.WyguKi3ax85 = (rendNjuKeZcerdwRAXwJ3.usluK7JwQ3m = 0);
									rendNjuKeZcerdwRAXwJ3.i70uKFiaEWa = (rendNjuKeZcerdwRAXwJ3.WgZuKn8Oety = 3);
								}
							}
						}
						finally
						{
							((IDisposable)enumerator6/*cast due to constrained. prefix*/).Dispose();
						}
						goto IL_1b7d;
						IL_1b7d:
						array = ySmH0fKOtm8.Keys.ToArray();
						goto IL_0183;
						IL_0183:
						num9 = 0;
						goto IL_0411;
						IL_0411:
						if (num9 >= array.Length)
						{
							aPpH0krepO7.Clear();
							goto IL_03b9;
						}
						goto IL_07a1;
						IL_031f:
						num9++;
						goto IL_1dbe;
						IL_07a1:
						key6 = array[num9];
						goto IL_1b09;
						IL_1b09:
						flag14 = ySmH0fKOtm8[key6];
						goto IL_1aea;
						IL_1aea:
						flag2 = false;
						goto IL_02fe;
						IL_02fe:
						if (flag14 == flag2)
						{
							num = 39;
							goto IL_1c57;
						}
						goto IL_1d8f;
						IL_1c83:
						(tuple, bU17VkuKaMBOVyBnRD2u2) = (KeyValuePair<(Pet, uint), Cycle>)(keyValuePair);
						if (bU17VkuKaMBOVyBnRD2u2.kM6uKCjYnej() < CEVHEx3NtLQ)
						{
							goto IL_0162;
						}
						goto IL_1c0b;
						IL_1c57:
						flag14 = (ySmH0fKOtm8[key6] = null);
						goto IL_1d8f;
						IL_1d8f:
						num9++;
						goto IL_0411;
						IL_03b9:
						CEVHEx3NtLQ = result.Round;
						fpIH0zrTqvc.Clear();
						goto IL_0420;
						IL_0420:
						VPZHEbwwsxY.Clear();
						goto IL_1d82;
						IL_1d82:
						b8CHE0O4Gvy.Clear();
						WJvHEPtaHtP.Clear();
						SvsHEypQAY0.Clear();
						goto IL_1af9;
						IL_1af9:
						iBVHEop263G.Clear();
						srIHEMNOm3d.Clear();
						goto IL_1b50;
						IL_1b50:
						uEkHESJASJl.Clear();
						goto IL_1b9b;
						IL_1b9b:
						XyBHEg680rJ.Clear();
						goto IL_1b61;
						IL_1b61:
						ek7HE6JYYvc.Clear();
						array3 = new(uint, List<SpiritState>)[2]
						{
							(mK2H02uunnq.MyUin, mK2H02uunnq.MySpirits),
							(mK2H02uunnq.RivalUin, mK2H02uunnq.RivalSpirits)
						};
						num9 = 0;
						goto IL_1dbe;
						IL_1dbe:
						if (num9 < array3.Length)
						{
							(uint, List<SpiritState>) tuple3 = array3[num9];
							item2 = tuple3.Item1;
							enumerator5 = tuple3.Item2.GetEnumerator();
							goto IL_019a;
						}
						array4 = (from x in AmnHEHOGj2J
							where x.Value < CEVHEx3NtLQ
							select ((uint, byte, byte))x.Key).ToArray();
						goto IL_1b94;
						IL_078c:
						num9 = 0;
						goto IL_1cda;
						IL_1cda:
						if (num9 < array.Length)
						{
							goto IL_02d7;
						}
						goto IL_1e71;
						IL_02d7:
						Pet key7 = array[num9];
						q3eH0s2mkhg.Remove(key7);
						num9++;
						goto IL_1cda;
						IL_1b94:
						num9 = 0;
						goto IL_0402;
						IL_0402:
						if (num9 < array4.Length)
						{
							goto IL_0328;
						}
						array = (from x in q3eH0s2mkhg
							where x.Value + 1 < CEVHEx3NtLQ
							select x.Key).ToArray();
						goto IL_078c;
						IL_0328:
						key = array4[num9];
						num = 47;
						goto IL_023f;
						end_IL_1c93:
						break;
					}
					break;
				}
				break;
			}
			goto IL_03f7;
			IL_03f7:
			Begin();
			goto IL_1cf9;
			IL_1dae:;
		}
	}

	private void NRfH0tgKRuJ(Pet P_0, int P_1)
	{
		bn9H0TTciP9[P_0] = P_1;
	}

	private void HWiH0wTplhV(Pet P_0, HpVar P_1)
	{
		if (P_1.HitTimes > 0 || P_1.HpV != 0)
		{
			NRfH0tgKRuJ(P_0, P_1.HpLeft);
		}
	}

	private void YbiH0C2VNdi(Pet P_0, byte P_1, bool P_2)
	{
		if (BuffNames.IsControl(P_1))
		{
			if (!SvsHEypQAY0.TryGetValue(P_0, out HashSet<byte> value))
			{
				value = (SvsHEypQAY0[P_0] = new HashSet<byte>());
			}
			if (P_2)
			{
				value.Remove(P_1);
			}
			else
			{
				value.Add(P_1);
			}
		}
	}

	private void hwEH0hp0Aky(BuffAffect P_0)
	{
		if (XyBHEg680rJ.Add("buff/" + JsonSerializer.Serialize(P_0)))
		{
			Pet tqkdYsuKchLttTw4YBjY = new Pet(P_0.Id, P_0.Index);
			HWiH0wTplhV(tqkdYsuKchLttTw4YBjY, P_0.HpVar);
			YbiH0C2VNdi(tqkdYsuKchLttTw4YBjY, P_0.BuffId, P_0.IsRemove != 0);
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			hwEH0hp0Aky(other);
		}
	}

	public SkillCastEvent WithReadout(SkillCastEvent c)
	{
		(int, Pet, uint) tuple = (c.Order, new Pet(c.CasterUin, c.CasterIndex), c.SkillId);
		if (c.Round != CEVHEx3NtLQ)
		{
			return c;
		}
		if (GLgHEEoRTFS.Contains(tuple))
		{
			return c with
			{
				IsImplicitExpiry = true
			};
		}
		if (!r82HEKPGbqa.TryGetValue(tuple, out var value))
		{
			return c;
		}
		return c with
		{
			ImplicitPhase = value,
			ImplicitContinuation = (value > 1 || c.SkillType == 5),
			IsShaut = (c.IsShaut && !NgkHEupDXoL.Contains(tuple))
		};
	}

	public IEnumerable<SkillCastEvent> FoldedSettlements(uint round)
	{
		CallbackScope53_0 CS_0024_003C_003E8__locals2 = new CallbackScope53_0();
		CS_0024_003C_003E8__locals2.SmPuPVnAlET = round;
		return wBiHEGqvbIr.Where((SkillCastEvent c) => c.Round == CS_0024_003C_003E8__locals2.SmPuPVnAlET);
	}

	public IReadOnlyList<SkillCastEvent> ConfirmContinuations()
	{
		SkillCastEvent[] result = ek7HE6JYYvc.Where(delegate(SkillCastEvent P_0)
		{
			if (m0bH0q5Gtaw(new Pet(P_0.CasterUin, P_0.CasterIndex)) && NHfH0vskBuE(new Pet(P_0.CasterUin, P_0.CasterIndex)) && m0bH0q5Gtaw(new Pet(P_0.TargetUin, P_0.TargetIndex)) && NHfH0vskBuE(new Pet(P_0.TargetUin, P_0.TargetIndex)) && !VPZHEbwwsxY.Contains(new Pet(P_0.CasterUin, P_0.CasterIndex)))
			{
				HashSet<byte>? valueOrDefault = SvsHEypQAY0.GetValueOrDefault(new Pet(P_0.CasterUin, P_0.CasterIndex));
				if (valueOrDefault != null && valueOrDefault.Count > 0 && aPpH0krepO7.TryGetValue((new Pet(P_0.CasterUin, P_0.CasterIndex), P_0.SkillId), out Cycle value))
				{
					if (P_0.Round >= value.kM6uKCjYnej() && P_0.Round - value.kM6uKCjYnej() < value.KALuKRMFB87() && P_0.ImplicitPhase == (int?)(P_0.Round - value.kM6uKCjYnej() + 1))
					{
						return b8CHE0O4Gvy.Add((new Pet(P_0.CasterUin, P_0.CasterIndex), P_0.SkillId));
					}
				}
			}
			return false;
		}).ToArray();
		ek7HE6JYYvc.Clear();
		return result;
	}

	public (int Min, int Max)? BeforePower(uint round, uint uid, byte index, uint skill)
	{
		if (round != CEVHEx3NtLQ || !WJvHEPtaHtP.TryGetValue((new Pet(uid, index), skill), out var value))
		{
			return null;
		}
		return value;
	}

	public bool? HasSeal(uint uid, byte index)
	{
		return ySmH0fKOtm8.GetValueOrDefault(new Pet(uid, index));
	}

	public Readout? Read(uint uid, byte index)
	{
		int num = 3;
		SpiritState spiritState = default(SpiritState);
		int num5 = default(int);
		int num4 = default(int);
		uint[] array = default(uint[]);
		while (true)
		{
			Pet tqkdYsuKchLttTw4YBjY = new Pet(uid, index);
			while (true)
			{
				IL_007e:
				if (CucH0WiNqQ6(tqkdYsuKchLttTw4YBjY))
				{
					PanlongObservationState value;
					while (lFLH09Btwbw.TryGetValue(tqkdYsuKchLttTw4YBjY, out value))
					{
						int num2 = 0;
						int num3 = 0;
						num = 14;
						while (true)
						{
							switch (num)
							{
							case 1008:
								break;
							case 2:
								goto end_IL_000c;
							case 7:
								goto end_IL_00ff;
							case 10:
								if (spiritState.Pps[num5] != 0)
								{
									goto case 0;
								}
								goto case 15;
							case 4:
							case 8:
								if (num4 < array.Length)
								{
									goto case 17;
								}
								goto case 16;
							case 17:
							{
								uint num6 = array[num4];
								spiritState = q8xH0IyHJkb(new Pet(num6, p01H0piWky3.GetValueOrDefault(num6)));
								if (spiritState != null)
								{
									goto case 1;
								}
								num3 += 4;
								goto IL_011c;
							}
							case 18:
								goto IL_00ff;
							case 9:
								num4 = 0;
								goto case 4;
							case 11:
								if (spiritState.PpKnown)
								{
									if (num5 < spiritState.Pps.Length)
									{
										goto case 10;
									}
									num = 27;
								}
								goto case 19;
							case 0:
							case 13:
							case 20:
								num5++;
								goto case 6;
							case 6:
								if (num5 >= spiritState.SkillIds.Length)
								{
									goto IL_011c;
								}
								goto case 5;
							default:
								array = new uint[2] { mK2H02uunnq.MyUin, mK2H02uunnq.RivalUin };
								goto case 9;
							case 5:
								if (spiritState.SkillIds[num5] != 0)
								{
									goto case 11;
								}
								goto case 19;
							case 19:
							case 27:
								num3++;
								goto case 0;
							case 16:
								return new Readout(value.WyguKi3ax85, value.i70uKFiaEWa, value.usluK7JwQ3m, value.WgZuKn8Oety, Math.Min(3, 1 + num2), Math.Min(3, 1 + num3));
							case 15:
								num2++;
								num3++;
								goto case 0;
							case 3:
								goto end_IL_007e;
							case 1:
							case 12:
								{
									num5 = 0;
									goto case 6;
								}
								IL_011c:
								num4++;
								goto case 4;
							}
							continue;
							end_IL_000c:
							break;
						}
						goto IL_007e;
						end_IL_00ff:
						break;
						IL_00ff:;
					}
				}
				return null;
				end_IL_007e:
				break;
			}
		}
	}

	private static string KBTH0XkKjIW(int P_0, int P_1)
	{
		if (P_0 != P_1)
		{
			return $"{P_0}～{P_1}";
		}
		return P_0.ToString();
	}

	public bool Refresh()
	{
		int num = 2;
		bool flag2 = default(bool);
		List<SpiritState>.Enumerator enumerator = default(List<SpiritState>.Enumerator);
		uint item = default(uint);
		TalentDisplayMark talentDisplayMark2 = default(TalentDisplayMark);
		Readout readout = default(Readout);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
		string text = default(string);
		int num4 = default(int);
		(uint, List<SpiritState>)[] array = default((uint, List<SpiritState>)[]);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 992:
					break;
				default:
					flag2 = false;
					goto case 1;
				case 11:
					try
					{
						while (enumerator.MoveNext())
						{
							while (true)
							{
								SpiritState current = enumerator.Current;
								while (true)
								{
									int num3;
									if (current.Id == 2768)
									{
										while (true)
										{
											IL_022f:
											bool? flag = HasSeal(item, (byte)current.Index);
											while (true)
											{
												IL_02c7:
												TalentDisplayMark talentDisplayMark = new TalentDisplayMark("panlong-seal", (flag == true) ? "封印标记：已有。戕钺后续改为刷新护盾；全局有效，换下保留。" : ((flag == false) ? "封印标记：无。戕钺无封印分支反弹威力伤害1回合并获得封印。" : "封印标记：历史未确认；不能据此推断仍可反弹。"), null, HoverOnly: true, (flag == true) ? "封印√" : ((flag == false) ? "封印×" : "封印?"));
												if (current.TalentDisplayMarks.TryGetValue("panlong/seal", out TalentDisplayMark value))
												{
													goto IL_00d3;
												}
												goto IL_0245;
												IL_00d3:
												if (!(value != talentDisplayMark))
												{
													goto IL_014c;
												}
												goto IL_0245;
												IL_0245:
												while (true)
												{
													IL_0245_2:
													current.TalentDisplayMarks["panlong/seal"] = talentDisplayMark;
													num3 = 24;
													while (true)
													{
														switch (num3)
														{
														case 1004:
															break;
														case 15:
															goto end_IL_003b;
														case 10:
															goto IL_00b3;
														case 16:
															goto IL_00c8;
														case 8:
															goto IL_00d3;
														case 6:
															goto IL_00e3;
														case 7:
															goto end_IL_009d;
														case 9:
															goto IL_0108;
														case 24:
															goto IL_0121;
														case 2:
															goto IL_0138;
														case 12:
															goto IL_0162;
														case 5:
														case 13:
															goto end_IL_00fd;
														case 11:
															goto IL_022f;
														case 3:
															goto IL_0245_2;
														case 0:
															goto IL_025f;
														case 14:
															goto IL_0293;
														default:
															goto IL_02ab;
														case 1:
															goto IL_02c7;
														}
														continue;
														end_IL_003b:
														break;
													}
													break;
												}
												break;
												IL_0121:
												flag2 = true;
												goto IL_014c;
											}
											break;
										}
										continue;
									}
									goto IL_014c;
									IL_0293:
									current.TalentDisplayMarks["panlong/resource"] = talentDisplayMark2;
									flag2 = true;
									goto end_IL_00fd;
									IL_014c:
									readout = Read(item, (byte)current.Index);
									if ((object)readout != null)
									{
										goto IL_00c8;
									}
									goto IL_0108;
									IL_0108:
									flag2 |= current.TalentDisplayMarks.Remove("panlong/resource");
									goto end_IL_00fd;
									IL_00c8:
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
									goto IL_0138;
									IL_0138:
									defaultInterpolatedStringHandler.AppendLiteral("攻");
									num3 = 4;
									goto IL_02ab;
									IL_02ab:
									defaultInterpolatedStringHandler.AppendFormatted(KBTH0XkKjIW(readout.AttackMin, readout.AttackMax));
									goto IL_025f;
									IL_025f:
									defaultInterpolatedStringHandler.AppendLiteral("/3·防");
									defaultInterpolatedStringHandler.AppendFormatted(KBTH0XkKjIW(readout.DefenseMin, readout.DefenseMax));
									defaultInterpolatedStringHandler.AppendLiteral("/3");
									goto IL_00b3;
									IL_00b3:
									text = defaultInterpolatedStringHandler.ToStringAndClear();
									goto IL_0162;
									IL_0162:
									talentDisplayMark2 = new TalentDisplayMark("panlong", text + "\n下次主动威力+" + KBTH0XkKjIW(readout.NextPowerMin, readout.NextPowerMax) + "；本招先读层数后加层。\n当前空PP对应物攻等级：" + KBTH0XkKjIW(readout.AttackStageMin, readout.AttackStageMax) + "；非本招中途删/回PP之前的读数。\n双防及任意伤害分别降低" + KBTH0XkKjIW(readout.DefenseRateMin, readout.DefenseRateMax) + "%；原始伤害相关反伤/波及不能抵消省略。\n攻防增益换下清零；带出不加主动层数。", null, HoverOnly: true, text)
									{
										Panlong = readout
									};
									goto IL_00e3;
									IL_00e3:
									if (current.TalentDisplayMarks.TryGetValue("panlong/resource", out TalentDisplayMark value2) && !(value2 != talentDisplayMark2))
									{
										goto end_IL_00fd;
									}
									goto IL_0293;
									end_IL_009d:
									break;
								}
								continue;
								end_IL_00fd:
								break;
							}
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					goto case 0;
				case 4:
					if (num4 >= array.Length)
					{
						return flag2;
					}
					goto end_IL_0004;
				case 3:
					goto end_IL_0004;
				case 1:
					array = new(uint, List<SpiritState>)[2]
					{
						(mK2H02uunnq.MyUin, mK2H02uunnq.MySpirits),
						(mK2H02uunnq.RivalUin, mK2H02uunnq.RivalSpirits)
					};
					num4 = 0;
					goto case 4;
				case 0:
					num4++;
					goto case 4;
				}
				continue;
				end_IL_0004:
				break;
			}
			(uint, List<SpiritState>) tuple = array[num4];
			item = tuple.Item1;
			enumerator = tuple.Item2.GetEnumerator();
			num = 11;
		}
	}

	[CompilerGenerated]
	private bool zrJH0Rm3A6K(KeyValuePair<(uint, byte, byte), uint> P_0)
	{
		return P_0.Value < CEVHEx3NtLQ;
	}

	[CompilerGenerated]
	private bool ARqH0QgDuHG(KeyValuePair<Pet, uint> P_0)
	{
		return P_0.Value + 1 < CEVHEx3NtLQ;
	}

	[CompilerGenerated]
	private bool LtYH0NidiqE(SkillCastEvent P_0)
	{
		if (m0bH0q5Gtaw(new Pet(P_0.CasterUin, P_0.CasterIndex)) && NHfH0vskBuE(new Pet(P_0.CasterUin, P_0.CasterIndex)) && m0bH0q5Gtaw(new Pet(P_0.TargetUin, P_0.TargetIndex)) && NHfH0vskBuE(new Pet(P_0.TargetUin, P_0.TargetIndex)) && !VPZHEbwwsxY.Contains(new Pet(P_0.CasterUin, P_0.CasterIndex)))
		{
			HashSet<byte>? valueOrDefault = SvsHEypQAY0.GetValueOrDefault(new Pet(P_0.CasterUin, P_0.CasterIndex));
			if (valueOrDefault != null && valueOrDefault.Count > 0 && aPpH0krepO7.TryGetValue((new Pet(P_0.CasterUin, P_0.CasterIndex), P_0.SkillId), out Cycle value))
			{
				if (P_0.Round >= value.kM6uKCjYnej() && P_0.Round - value.kM6uKCjYnej() < value.KALuKRMFB87() && P_0.ImplicitPhase == (int?)(P_0.Round - value.kM6uKCjYnej() + 1))
				{
					return b8CHE0O4Gvy.Add((new Pet(P_0.CasterUin, P_0.CasterIndex), P_0.SkillId));
				}
			}
		}
		return false;
	}

	static PanlongMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
