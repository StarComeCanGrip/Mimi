using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class PermanentTargetMarkMechanics
{
	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint ADTu6pSegIl;

		[CompilerGenerated]
		private  byte LdJu6stxltO;

		public Pet(uint P_0, byte P_1)
		{
			ADTu6pSegIl = P_0;
			LdJu6stxltO = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint daMu6RKcYVy()
		{
			return ADTu6pSegIl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xRfu6Qgxpwv(uint P_0)
		{
			ADTu6pSegIl = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte fNBu62eB2ZQ()
		{
			return LdJu6stxltO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void yC2u69MewYu(byte P_0)
		{
			LdJu6stxltO = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (SwXu6hbOZnC(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool SwXu6hbOZnC(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(daMu6RKcYVy().ToString());
			P_0.Append(", Index = ");
			P_0.Append(fNBu62eB2ZQ().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(ADTu6pSegIl) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(LdJu6stxltO);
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
			if (EqualityComparer<uint>.Default.Equals(ADTu6pSegIl, P_0.ADTu6pSegIl))
			{
				return EqualityComparer<byte>.Default.Equals(LdJu6stxltO, P_0.LdJu6stxltO);
			}
			return false;
		}

		[CompilerGenerated]
		public void nfnu6XfggAZ(out uint P_0, out byte P_1)
		{
			P_0 = daMu6RKcYVy();
			P_1 = fNBu62eB2ZQ();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Mark : IEquatable<Mark>
	{
		[CompilerGenerated]
		private  bool AWDuoKqmdaT;

		[CompilerGenerated]
		private  uint o9BuoPLX89R;

		[CompilerGenerated]
		private Type SkZuobBOvhX
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.PermanentTargetMarkMechanics.Mark).TypeHandle);
			}
		}

		public Mark(bool P_0, uint P_1)
		{
			AWDuoKqmdaT = P_0;
			o9BuoPLX89R = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Ap4uoyF6UEF()
		{
			return AWDuoKqmdaT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vOquogBOh7H(bool P_0)
		{
			AWDuoKqmdaT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint zXbuo0nEOC4()
		{
			return o9BuoPLX89R;
		}

		[SpecialName]
		[CompilerGenerated]
		public void D8HuoEjoctI(uint P_0)
		{
			o9BuoPLX89R = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Mark");
			stringBuilder.Append(" { ");
			if (Ci2u6AHEZZ9(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Ci2u6AHEZZ9(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Certain = ");
			P_0.Append(Ap4uoyF6UEF().ToString());
			P_0.Append(", Round = ");
			P_0.Append(zXbuo0nEOC4().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Mark? P_0, Mark? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Mark? P_0, Mark? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(SkZuobBOvhX) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(AWDuoKqmdaT)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(o9BuoPLX89R);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Mark);
		}

		[CompilerGenerated]
		public bool Equals(Mark? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && SkZuobBOvhX == P_0.SkZuobBOvhX && EqualityComparer<bool>.Default.Equals(AWDuoKqmdaT, P_0.AWDuoKqmdaT))
				{
					return EqualityComparer<uint>.Default.Equals(o9BuoPLX89R, P_0.o9BuoPLX89R);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Mark eMBu61wyyIM()
		{
			return new Mark(this);
		}

		[CompilerGenerated]
		private Mark(Mark P_0)
		{
			AWDuoKqmdaT = P_0.AWDuoKqmdaT;
			o9BuoPLX89R = P_0.o9BuoPLX89R;
		}

		[CompilerGenerated]
		public void SjWu6fvCjCF(out bool P_0, out uint P_1)
		{
			P_0 = Ap4uoyF6UEF();
			P_1 = zXbuo0nEOC4();
		}

		static Mark()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Reduction : IEquatable<Reduction>
	{

		[CompilerGenerated]
		private Type DGtuoxKl0PK
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.PermanentTargetMarkMechanics.Reduction).TypeHandle);
			}
		}

		public Pet Source { get; init; }

		[CompilerGenerated]
		private  uint GeDuoYhVEpT;

		[CompilerGenerated]
		private  bool atfuo4slynM;

		public Reduction(Pet P_0, uint P_1, bool P_2 = true)
		{
			this.Source = P_0;
			GeDuoYhVEpT = P_1;
			atfuo4slynM = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint fWmuo5NNAGC()
		{
			return GeDuoYhVEpT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UcZuoLihVF4(uint P_0)
		{
			GeDuoYhVEpT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool jqquoOdxqRi()
		{
			return atfuo4slynM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qFcuoDd9DMY(bool P_0)
		{
			atfuo4slynM = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Reduction");
			stringBuilder.Append(" { ");
			if (Td3uo6Yr8d6(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Td3uo6Yr8d6(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", End = ");
			P_0.Append(fWmuo5NNAGC().ToString());
			P_0.Append(", Certain = ");
			P_0.Append(jqquoOdxqRi().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Reduction? P_0, Reduction? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Reduction? P_0, Reduction? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(DGtuoxKl0PK) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(GeDuoYhVEpT)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(atfuo4slynM);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Reduction);
		}

		[CompilerGenerated]
		public bool Equals(Reduction? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && DGtuoxKl0PK == P_0.DGtuoxKl0PK && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<uint>.Default.Equals(GeDuoYhVEpT, P_0.GeDuoYhVEpT))
				{
					return EqualityComparer<bool>.Default.Equals(atfuo4slynM, P_0.atfuo4slynM);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Reduction TvluooK59nd()
		{
			return new Reduction(this);
		}

		[CompilerGenerated]
		private Reduction(Reduction P_0)
		{
			this.Source = P_0.Source;
			GeDuoYhVEpT = P_0.GeDuoYhVEpT;
			atfuo4slynM = P_0.atfuo4slynM;
		}

		[CompilerGenerated]
		public void C84uoMttue1(out Pet P_0, out uint P_1, out bool P_2)
		{
			P_0 = Source;
			P_1 = fWmuo5NNAGC();
			P_2 = jqquoOdxqRi();
		}

		static Reduction()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_0
	{
		public Pet z53uoAVm8xE;

		public CallbackScope28_0()
		{
		}

		static CallbackScope28_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope37_0
	{
		public Pet R9guofLIC74;

		public CallbackScope37_0()
		{
		}

		static CallbackScope37_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope38_0
	{
		public Pet CyauMb9Odes;

		public CallbackScope38_0()
		{
		}

		static CallbackScope38_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_0
	{
		public Pet jrouMgxtvbj;

		public CallbackScope39_0()
		{
		}

		static CallbackScope39_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel M6RHug5ug9j;

	public const uint LockSkill = 2435u;

	public const uint EarthSkill = 2436u;

	public const uint ColorSkill = 2437u;

	public const uint RhythmSkill = 2970u;

	public const ushort HunterTalent = 45;

	public const string Prefix = "permanent-target/";

	public const string LockIcon = "ileana_lock";

	public const string ShadowIcon = "slaughter_shadow";

	private readonly Dictionary<(Pet, Pet), Mark> fMEHuHjGKpw;

	private readonly Dictionary<(Pet, Pet), Mark> B7CHu0bUiqF;

	private readonly Dictionary<Pet, HashSet<Pet>> P2XHuEXPDGB;

	private readonly Dictionary<Pet, Reduction> scIHuu3Y98n;

	private readonly Dictionary<uint, byte> WpkHuK1UW5L;

	private readonly Dictionary<Pet, uint> yRpHuPgxr2t;

	private readonly Dictionary<Pet, int> gQsHuGuw5sG;

	private readonly HashSet<string> lyjHu6eWEYN;

	private readonly HashSet<uint> yZSHuo0YpmE;

	private readonly Dictionary<Pet, uint> vCrHuMJ520L;

	private uint YPZHuS0FkLj;

	private uint zypHuxbPcoP;

	private CombatCatalog? VosHucFkewV;

	public PermanentTargetMarkMechanics(CombatModel model)
	{
		M6RHug5ug9j = model;
		fMEHuHjGKpw = new Dictionary<(Pet, Pet), Mark>();
		B7CHu0bUiqF = new Dictionary<(Pet, Pet), Mark>();
		P2XHuEXPDGB = new Dictionary<Pet, HashSet<Pet>>();
		scIHuu3Y98n = new Dictionary<Pet, Reduction>();
		WpkHuK1UW5L = new Dictionary<uint, byte>();
		yRpHuPgxr2t = new Dictionary<Pet, uint>();
		gQsHuGuw5sG = new Dictionary<Pet, int>();
		lyjHu6eWEYN = new HashSet<string>(StringComparer.Ordinal);
		yZSHuo0YpmE = new HashSet<uint>();
		vCrHuMJ520L = new Dictionary<Pet, uint>();
	}

	private bool l77HEC1IUUT(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != M6RHug5ug9j.MyUin)
			{
				return P_0 == M6RHug5ug9j.RivalUin;
			}
			return true;
		}
		return false;
	}

	private IEnumerable<SpiritState> eXZHEhiHJLM(uint P_0)
	{
		if (P_0 != M6RHug5ug9j.MyUin)
		{
			if (P_0 == M6RHug5ug9j.RivalUin)
			{
				return M6RHug5ug9j.RivalSpirits;
			}
			IEnumerable<SpiritState> result = Array.Empty<SpiritState>();
			return result;
		}
		return M6RHug5ug9j.MySpirits;
	}

	private SpiritState? XmeHEXaKxCQ(Pet P_0)
	{
		CallbackScope28_0 CS_0024_003C_003E8__locals3 = new CallbackScope28_0();
		CS_0024_003C_003E8__locals3.z53uoAVm8xE = P_0;
		return eXZHEhiHJLM(CS_0024_003C_003E8__locals3.z53uoAVm8xE.daMu6RKcYVy()).FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals3.z53uoAVm8xE.fNBu62eB2ZQ());
	}

	private bool ntWHERscRus(Pet P_0)
	{
		if (yRpHuPgxr2t.TryGetValue(P_0, out var value) && value >= YPZHuS0FkLj)
		{
			return WpkHuK1UW5L.GetValueOrDefault(P_0.daMu6RKcYVy()) != P_0.fNBu62eB2ZQ();
		}
		return false;
	}

	private static bool TeSHEQD8U3B(AttackAffect P_0)
	{
		if (P_0.HpVar.HitTimes <= 0)
		{
			if (!P_0.IsPp)
			{
				return P_0.HpVar.HpV != 0;
			}
			return false;
		}
		return true;
	}

	private static bool PolHENubiED(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => TeSHEQD8U3B(f) || f.HasAllHp || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
		}
		return true;
	}

	public void Reset()
	{
		aOsHEAZbaTY();
		fMEHuHjGKpw.Clear();
		B7CHu0bUiqF.Clear();
		P2XHuEXPDGB.Clear();
		scIHuu3Y98n.Clear();
		WpkHuK1UW5L.Clear();
		yRpHuPgxr2t.Clear();
		gQsHuGuw5sG.Clear();
		lyjHu6eWEYN.Clear();
		yZSHuo0YpmE.Clear();
		vCrHuMJ520L.Clear();
		YPZHuS0FkLj = (zypHuxbPcoP = 0u);
		VosHucFkewV = null;
	}

	public void Begin()
	{
		WpkHuK1UW5L[M6RHug5ug9j.MyUin] = (byte)M6RHug5ug9j.MyActiveIndex;
		WpkHuK1UW5L[M6RHug5ug9j.RivalUin] = (byte)M6RHug5ug9j.RivalActiveIndex;
		uint[] array = new uint[2] { M6RHug5ug9j.MyUin, M6RHug5ug9j.RivalUin };
		foreach (uint num2 in array)
		{
			foreach (SpiritState item in eXZHEhiHJLM(num2))
			{
				gQsHuGuw5sG[new Pet(num2, (byte)item.Index)] = item.Hp;
			}
		}
	}

	private void PPwHE2bwTfV(uint P_0, byte P_1, bool P_2 = false)
	{
		if (!l77HEC1IUUT(P_0))
		{
			return;
		}
		SpiritState spiritState = XmeHEXaKxCQ(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = WpkHuK1UW5L.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		Pet u7hSHAu6CgBaikPCip7C2 = new Pet(P_0, valueOrDefault);
		yRpHuPgxr2t[u7hSHAu6CgBaikPCip7C2] = Math.Max(YPZHuS0FkLj, M6RHug5ug9j.Round) + 1;
		if (P_2)
		{
			yRpHuPgxr2t.Remove(new Pet(P_0, P_1));
		}
		WpkHuK1UW5L[P_0] = P_1;
		P2XHuEXPDGB.Remove(u7hSHAu6CgBaikPCip7C2);
		Pet[] array = scIHuu3Y98n.Keys.ToArray();
		foreach (Pet u7hSHAu6CgBaikPCip7C3 in array)
		{
			if (u7hSHAu6CgBaikPCip7C3 == u7hSHAu6CgBaikPCip7C2 || scIHuu3Y98n[u7hSHAu6CgBaikPCip7C3].Source == u7hSHAu6CgBaikPCip7C2)
			{
				Dictionary<Pet, Reduction> dictionary = scIHuu3Y98n;
				Reduction gBfEeguoGbxXXZ6YWknU = scIHuu3Y98n[u7hSHAu6CgBaikPCip7C3].TvluooK59nd();
				gBfEeguoGbxXXZ6YWknU.qFcuoDd9DMY(false);
				dictionary[u7hSHAu6CgBaikPCip7C3] = gBfEeguoGbxXXZ6YWknU;
			}
		}
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (WpkHuK1UW5L.Count == 0)
		{
			Begin();
		}
		PPwHE2bwTfV(c.Id, c.NewIndex, true);
		XD0HE12nNw0();
	}

	public bool BeginDecision(uint round)
	{
		zypHuxbPcoP = Math.Max(zypHuxbPcoP, round);
		return XD0HE12nNw0();
	}

	private void Lock(Pet source, Pet target, AttackResInfo a)
	{
		CallbackScope37_0 CS_0024_003C_003E8__locals4 = new CallbackScope37_0();
		CS_0024_003C_003E8__locals4.R9guofLIC74 = target;
		AttackAffect[] source2 = a.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals4.R9guofLIC74.daMu6RKcYVy() && f.Index == CS_0024_003C_003E8__locals4.R9guofLIC74.fNBu62eB2ZQ()).ToArray();
		(Pet, Pet) key = (source, CS_0024_003C_003E8__locals4.R9guofLIC74);
		if (source2.Any((AttackAffect f) => f.BuffVars.Any((BuffInfo b) => b.Id == 13 && b.BuffType == 1)))
		{
			if (fMEHuHjGKpw.TryGetValue(key, out Mark value) && !value.Ap4uoyF6UEF() && value.zXbuo0nEOC4() == YPZHuS0FkLj)
			{
				fMEHuHjGKpw.Remove(key);
			}
			return;
		}
		bool flag = source2.Any((AttackAffect f) => f.ImmunityVars.Any((ImmunityInfo i) => i.ImmunityType == 2 && i.TypeId == 13)) || (a.OtherImbuff & 0x9000) != 0;
		if (!fMEHuHjGKpw.TryGetValue(key, out Mark value2) || !value2.Ap4uoyF6UEF())
		{
			fMEHuHjGKpw[key] = new Mark(flag, YPZHuS0FkLj);
		}
	}

	private bool clQHE9uKghg(Pet P_0)
	{
		CallbackScope38_0 CS_0024_003C_003E8__locals2 = new CallbackScope38_0();
		CS_0024_003C_003E8__locals2.CyauMb9Odes = P_0;
		return fMEHuHjGKpw.Any<KeyValuePair<(Pet, Pet), Mark>>((KeyValuePair<(Pet Source, Pet Target), Mark> p) => p.Key.Target == CS_0024_003C_003E8__locals2.CyauMb9Odes && p.Value.Ap4uoyF6UEF());
	}

	private int apTHEkD4WBH(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope39_0 CS_0024_003C_003E8__locals6 = new CallbackScope39_0();
		CS_0024_003C_003E8__locals6.jrouMgxtvbj = P_0;
		int result = gQsHuGuw5sG.GetValueOrDefault(CS_0024_003C_003E8__locals6.jrouMgxtvbj);
		foreach (AttackAffect item in P_1.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals6.jrouMgxtvbj.daMu6RKcYVy()))
		{
			if (item.Index == CS_0024_003C_003E8__locals6.jrouMgxtvbj.fNBu62eB2ZQ() && TeSHEQD8U3B(item))
			{
				result = item.HpVar.HpLeft;
			}
			if (item.HasAllHp && item.AllSpiritsHp.Count >= CS_0024_003C_003E8__locals6.jrouMgxtvbj.fNBu62eB2ZQ())
			{
				result = item.AllSpiritsHp[CS_0024_003C_003E8__locals6.jrouMgxtvbj.fNBu62eB2ZQ() - 1];
			}
		}
		return result;
	}

	public void ObserveRound(FightResult frame, CombatCatalog? cat, Action<string>? trace = null, Func<AttackResInfo, int, bool>? observedImplicit = null)
	{
global::MxClient.Core.Combat.AttackResInfo attackResInfo = default;
		if (frame.Round < YPZHuS0FkLj || frame.Round < M6RHug5ug9j.Round)
		{
			return;
		}
		if (fMEHuHjGKpw.Count != 0 || B7CHu0bUiqF.Count != 0 || M6RHug5ug9j.MySpirits.Concat(M6RHug5ug9j.RivalSpirits).Any(delegate(SpiritState s)
		{
			uint id = s.Id;
			bool result;
			if (id != 2810 && id != 3019)
			{
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}))
		{
			goto IL_07ef;
		}
		goto IL_0843;
		IL_0843:
		if (!frame.Blocks.Any(delegate(FightBlock b)
		{
			bool result;
			if (b.Value is AttackResInfo { SkillId: var skillId2 })
			{
				if (skillId2 - 2435 <= 1 || skillId2 == 2970)
				{
					result = true;
					goto IL_0014;
				}
			}
			result = false;
			goto IL_0014;
			IL_0014:
			return result;
		}))
		{
			return;
		}
		goto IL_07ef;
		IL_07ef:
		IEnumerator<SpiritState> enumerator = default(IEnumerator<SpiritState>);
		uint num4 = default(uint);
		int num3 = default(int);
		uint[] array = default(uint[]);
		Pet u7hSHAu6CgBaikPCip7C2 = default(Pet);
		Pet[] array2 = default(Pet[]);
		while (true)
		{
			IL_07ef_2:
			if (WpkHuK1UW5L.Count == 0)
			{
				goto IL_07cc;
			}
			goto IL_0874;
			IL_07cc:
			Begin();
			int num = 32;
			goto IL_0874;
			IL_0874:
			while (true)
			{
				IL_0874_2:
				VosHucFkewV = cat ?? VosHucFkewV;
				while (true)
				{
					IL_0284:
					if (frame.Round != YPZHuS0FkLj)
					{
						while (true)
						{
							IL_00f2:
							YPZHuS0FkLj = frame.Round;
							while (true)
							{
								IL_01a1:
								lyjHu6eWEYN.Clear();
								yZSHuo0YpmE.Clear();
								int num2 = 24;
								while (true)
								{
									num = num2;
									while (true)
									{
										switch (num)
										{
										case 1012:
											break;
										case 1:
											goto end_IL_0006;
										case 19:
											try
											{
												while (enumerator.MoveNext())
												{
													SpiritState current = enumerator.Current;
													gQsHuGuw5sG[new Pet(num4, (byte)current.Index)] = current.Hp;
												}
											}
											finally
											{
												enumerator?.Dispose();
											}
											num3++;
											goto case 7;
										case 18:
											goto IL_00ed;
										default:
											goto IL_00f2;
										case 7:
											if (num3 >= array.Length)
											{
												goto IL_00ed;
											}
											goto case 0;
										case 2:
											goto IL_010e;
										case 12:
											num3 = 0;
											goto case 7;
										case 23:
											goto IL_01a1;
										case 5:
										case 17:
											goto IL_01c5;
										case 0:
											num4 = array[num3];
											num = 16;
											goto case 16;
										case 14:
											goto IL_021a;
										case 11:
											goto IL_023f;
										case 8:
											goto IL_024b;
										case 16:
											enumerator = eXZHEhiHJLM(num4).GetEnumerator();
											goto case 19;
										case 6:
											goto IL_0279;
										case 15:
											goto IL_0284;
										case 4:
											goto IL_029a;
										case 24:
											goto IL_07a2;
										case 3:
											goto end_IL_0284;
										case 13:
										case 21:
											return;
										case 20:
											goto IL_07ef_2;
										case 9:
											goto end_IL_07ef;
										case 22:
										case 32:
											goto IL_0874_2;
										}
										continue;
										end_IL_0006:
										break;
									}
									break;
									IL_07a2:
									array = new uint[2] { M6RHug5ug9j.MyUin, M6RHug5ug9j.RivalUin };
									num2 = 12;
								}
								break;
							}
							break;
						}
						goto IL_0088;
					}
					goto IL_00ed;
					IL_024b:
					if (gQsHuGuw5sG.GetValueOrDefault(u7hSHAu6CgBaikPCip7C2) > 0)
					{
						goto IL_021a;
					}
					goto IL_029a;
					IL_00ed:
					int num5 = 0;
					foreach (FightBlock block in frame.Blocks)
					{
						Pet u7hSHAu6CgBaikPCip7C3;
						Pet u7hSHAu6CgBaikPCip7C4;
						bool flag;
						int num7;
						if (!(block.Value is BuffAffect buffAffect))
						{
							if (!(((attackResInfo = block.Value as global::MxClient.Core.Combat.AttackResInfo) != null)))
							{
								continue;
							}
							num5++;
							if (!l77HEC1IUUT(attackResInfo.OffenseId) || !lyjHu6eWEYN.Add(JsonSerializer.Serialize(attackResInfo)))
							{
								continue;
							}
							u7hSHAu6CgBaikPCip7C3 = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
							u7hSHAu6CgBaikPCip7C4 = new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
							if (attackResInfo.SkillType == 2)
							{
								uint skillId = attackResInfo.SkillId;
								if (skillId >= 1 && skillId <= 6)
								{
									yZSHuo0YpmE.Add(u7hSHAu6CgBaikPCip7C3.daMu6RKcYVy());
									PPwHE2bwTfV(u7hSHAu6CgBaikPCip7C3.daMu6RKcYVy(), (byte)attackResInfo.SkillId, true);
									IKTHEpYQ3Bn(attackResInfo);
									continue;
								}
							}
							if (ntWHERscRus(u7hSHAu6CgBaikPCip7C3))
							{
								continue;
							}
							flag = PolHENubiED(attackResInfo) || (observedImplicit?.Invoke(attackResInfo, num5) ?? false);
							byte skillType = attackResInfo.SkillType;
							if (skillType >= 1 && skillType <= 4)
							{
								num7 = ((attackResInfo.SkillType != 1 || flag) ? 1 : 0);
								if (num7 != 0)
								{
									goto IL_06fd;
								}
							}
							else
							{
								num7 = 0;
							}
							if (attackResInfo.SkillId == 2436 && attackResInfo.SkillType == 5)
							{
								goto IL_06fd;
							}
							goto IL_0710;
						}
						iEaHEs8ltwZ(buffAffect);
						continue;
						IL_077f:
						int num8;
						bool flag2 = (byte)((uint)num8 & (flag ? 1u : 0u)) != 0;
						if (flag2)
						{
							byte skillType = attackResInfo.SkillType;
							bool flag3 = ((skillType == 1 || skillType == 5) ? true : false);
							flag2 = flag3;
						}
						bool flag4;
						if (flag2)
						{
							if (gQsHuGuw5sG.GetValueOrDefault(u7hSHAu6CgBaikPCip7C3) > 0)
							{
								if (attackResInfo.SkillId == 2435)
								{
									Lock(u7hSHAu6CgBaikPCip7C3, u7hSHAu6CgBaikPCip7C4, attackResInfo);
								}
								if (attackResInfo.SkillId == 2970 && flag4 && gQsHuGuw5sG.GetValueOrDefault(u7hSHAu6CgBaikPCip7C4) > 0)
								{
									if (!P2XHuEXPDGB.TryGetValue(u7hSHAu6CgBaikPCip7C3, out HashSet<Pet> value))
									{
										value = (P2XHuEXPDGB[u7hSHAu6CgBaikPCip7C3] = new HashSet<Pet>());
									}
									if (value.Add(u7hSHAu6CgBaikPCip7C4))
									{
										B7CHu0bUiqF.TryAdd((u7hSHAu6CgBaikPCip7C3, u7hSHAu6CgBaikPCip7C4), new Mark(true, YPZHuS0FkLj));
									}
								}
								if (attackResInfo.SkillId == 2436 && flag4 && !attackResInfo.IsMiss && (clQHE9uKghg(u7hSHAu6CgBaikPCip7C4) || attackResInfo.OtherDetreat == 65) && apTHEkD4WBH(u7hSHAu6CgBaikPCip7C4, attackResInfo) > 0)
								{
									scIHuu3Y98n[u7hSHAu6CgBaikPCip7C4] = new Reduction(u7hSHAu6CgBaikPCip7C3, YPZHuS0FkLj + 4);
								}
							}
						}
						else
						{
						}
						IKTHEpYQ3Bn(attackResInfo);
						continue;
						IL_0710:
						if (num7 != 0)
						{
							PPwHE2bwTfV(u7hSHAu6CgBaikPCip7C3.daMu6RKcYVy(), u7hSHAu6CgBaikPCip7C3.fNBu62eB2ZQ());
							if (l77HEC1IUUT(u7hSHAu6CgBaikPCip7C4.daMu6RKcYVy()) && u7hSHAu6CgBaikPCip7C4.daMu6RKcYVy() != u7hSHAu6CgBaikPCip7C3.daMu6RKcYVy() && !ntWHERscRus(u7hSHAu6CgBaikPCip7C4))
							{
								PPwHE2bwTfV(u7hSHAu6CgBaikPCip7C4.daMu6RKcYVy(), u7hSHAu6CgBaikPCip7C4.fNBu62eB2ZQ());
							}
						}
						flag4 = num7 != 0 && yZSHuo0YpmE.Add(u7hSHAu6CgBaikPCip7C3.daMu6RKcYVy()) && attackResInfo.SkillType == 1;
						if (l77HEC1IUUT(u7hSHAu6CgBaikPCip7C4.daMu6RKcYVy()))
						{
							if (u7hSHAu6CgBaikPCip7C4.daMu6RKcYVy() != u7hSHAu6CgBaikPCip7C3.daMu6RKcYVy())
							{
								SpiritState spiritState = XmeHEXaKxCQ(u7hSHAu6CgBaikPCip7C4);
								if (spiritState != null && spiritState.Id != 0)
								{
									num8 = ((!ntWHERscRus(u7hSHAu6CgBaikPCip7C4)) ? 1 : 0);
									goto IL_077f;
								}
							}
						}
						num8 = 0;
						goto IL_077f;
						IL_06fd:
						vCrHuMJ520L[u7hSHAu6CgBaikPCip7C3] = YPZHuS0FkLj;
						goto IL_0710;
					}
					array2 = scIHuu3Y98n.Keys.ToArray();
					goto IL_0088;
					IL_021a:
					if (gQsHuGuw5sG.GetValueOrDefault(scIHuu3Y98n[u7hSHAu6CgBaikPCip7C2].Source) > 0)
					{
						goto IL_010e;
					}
					goto IL_029a;
					IL_0088:
					num3 = 0;
					goto IL_01c5;
					IL_01c5:
					if (num3 < array2.Length)
					{
						goto IL_023f;
					}
					XD0HE12nNw0();
					goto IL_0279;
					IL_029a:
					Dictionary<Pet, Reduction> dictionary = scIHuu3Y98n;
					Pet key = u7hSHAu6CgBaikPCip7C2;
					Reduction gBfEeguoGbxXXZ6YWknU = scIHuu3Y98n[u7hSHAu6CgBaikPCip7C2].TvluooK59nd();
					gBfEeguoGbxXXZ6YWknU.qFcuoDd9DMY(false);
					dictionary[key] = gBfEeguoGbxXXZ6YWknU;
					goto IL_010e;
					IL_0279:
					trace?.Invoke($"permanent-target round={YPZHuS0FkLj} lock={fMEHuHjGKpw.Count} shadow={B7CHu0bUiqF.Count}");
					return;
					IL_010e:
					num3++;
					goto IL_01c5;
					IL_023f:
					u7hSHAu6CgBaikPCip7C2 = array2[num3];
					goto IL_024b;
					end_IL_0284:
					break;
				}
				break;
			}
			goto IL_07cc;
			end_IL_07ef:
			break;
		}
		goto IL_0843;
	}

	private void IKTHEpYQ3Bn(AttackResInfo P_0)
	{
		using List<AttackAffect>.Enumerator enumerator = P_0.AttackAffects.GetEnumerator();
		int num3 = default(int);
		while (enumerator.MoveNext())
		{
			while (true)
			{
				IL_00b8:
				AttackAffect current = enumerator.Current;
				while (true)
				{
					if (!TeSHEQD8U3B(current))
					{
						goto IL_004d;
					}
					goto IL_00c2;
					IL_00c2:
					gQsHuGuw5sG[new Pet(current.Id, current.Index)] = current.HpVar.HpLeft;
					goto IL_004d;
					IL_004d:
					if (!current.HasAllHp)
					{
						break;
					}
					int num2 = 14;
					while (true)
					{
						switch (num2)
						{
						default:
							return;
						case 994:
							break;
						case 14:
							num3 = 0;
							num2 = 2;
							goto case 2;
						case 5:
							num3++;
							goto case 2;
						case 4:
							gQsHuGuw5sG[new Pet(current.Id, (byte)(num3 + 1))] = current.AllSpiritsHp[num3];
							goto case 5;
						case 1:
							goto end_IL_0019;
						case 2:
							if (num3 >= Math.Min(6, current.AllSpiritsHp.Count))
							{
								goto end_IL_0098;
							}
							goto case 4;
						case 0:
							goto IL_00b8;
						case 6:
							goto IL_00c2;
						}
						continue;
						end_IL_0019:
						break;
					}
					continue;
					end_IL_0098:
					break;
				}
				break;
			}
		}
	}

	private void iEaHEs8ltwZ(BuffAffect P_0)
	{
		if (P_0.HpVar.HitTimes <= 0)
		{
			if (P_0.HpVar.HpV == 0)
			{
				goto IL_0023;
			}
		}
		gQsHuGuw5sG[new Pet(P_0.Id, P_0.Index)] = P_0.HpVar.HpLeft;
		goto IL_0023;
		IL_0023:
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			iEaHEs8ltwZ(other);
		}
	}

	private string Name(Pet p)
	{
		return ((p.daMu6RKcYVy() == M6RHug5ug9j.MyUin) ? "我方" : "对方") + "#" + p.fNBu62eB2ZQ() + " " + (VosHucFkewV?.Spirit(XmeHEXaKxCQ(p)?.Id ?? 0)?.Name ?? "宠物");
	}

	private string NhaHETWJfWe(Pet P_0)
	{
		SpiritState spiritState = XmeHEXaKxCQ(P_0);
		if (BloodRules.HasAwakenedTalent(spiritState, 45))
		{
			return Name(P_0) + "：戮影猎手已觉醒；物攻<1级按隐藏1级，物攻≥1级保留原等级，不再额外加1级。";
		}
		return Name(P_0) + ((spiritState != null && spiritState.TalentId == 0) ? "：觉醒未确认；以下血脉收益仅在已觉醒时成立。" : "：本局未觉醒戮影猎手，标记仍保留，隐藏物攻等血脉收益不启用。");
	}

	private void aOsHEAZbaTY()
	{
		using IEnumerator<SpiritState> enumerator = M6RHug5ug9j.MySpirits.Concat(M6RHug5ug9j.RivalSpirits).GetEnumerator();
		int num3 = default(int);
		string key = default(string);
		while (enumerator.MoveNext())
		{
			while (true)
			{
				SpiritState current = enumerator.Current;
				while (true)
				{
					IL_007a:
					string[] array = current.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("permanent-target/", StringComparison.Ordinal)).ToArray();
					int num2 = 12;
					while (true)
					{
						switch (num2)
						{
						case 992:
							break;
						case 12:
							num3 = 0;
							goto case 3;
						default:
							current.TalentDisplayMarks.Remove(key);
							num3++;
							goto case 3;
						case 3:
							if (num3 >= array.Length)
							{
								goto end_IL_0061;
							}
							goto case 1;
						case 4:
							goto end_IL_000d;
						case 1:
							key = array[num3];
							goto default;
						case 0:
							goto IL_007a;
						}
						continue;
						end_IL_000d:
						break;
					}
					break;
				}
				continue;
				end_IL_0061:
				break;
			}
		}
	}

	private bool XD0HE12nNw0()
	{
		string text = b9RHEfoTeEi();
		aOsHEAZbaTY();
		uint num = Math.Max(YPZHuS0FkLj, zypHuxbPcoP);
		Pet[] array = (from p in scIHuu3Y98n
			where p.Value.fWmuo5NNAGC() <= vCrHuMJ520L.GetValueOrDefault(p.Value.Source)
			select p.Key).ToArray();
		foreach (Pet key in array)
		{
			scIHuu3Y98n.Remove(key);
		}
		foreach (IGrouping<Pet, KeyValuePair<(Pet, Pet), Mark>> item in from p in fMEHuHjGKpw
			where p.Value.Ap4uoyF6UEF()
			group p by p.Key.Item2)
		{
			SpiritState spiritState = XmeHEXaKxCQ(item.Key);
			if (spiritState != null)
			{
				string text2 = "锁定（烬灭响绝）\n本局永久；双方换下、阵亡均不抹去身份，新局清除。\n来源：" + string.Join("、", item.Select((KeyValuePair<(Pet, Pet), Mark> P_0) => Name(P_0.Key.Item1)).Distinct());
				text2 += "\n沉彩飞光攻击该目标时按隐藏1级物攻；与先手条件叠加时按2级，不改面板强化。";
				text2 += "\n天动地坼命中该目标：35%持续减疗4回合；主动miss不触发，后手也能生效。";
				if (scIHuu3Y98n.TryGetValue(item.Key, out Reduction value) && !value.jqquoOdxqRi())
				{
					text2 += "\n天动减疗退场后的实际存续未确认。";
				}
				spiritState.TalentDisplayMarks["permanent-target/lock"] = new TalentDisplayMark("ileana_lock", text2, null, HoverOnly: false, "锁定");
			}
		}
		using (IEnumerator<IGrouping<Pet, KeyValuePair<(Pet, Pet), Mark>>> enumerator = (from p in B7CHu0bUiqF
			group p by p.Key.Item2).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IGrouping<Pet, KeyValuePair<(Pet, Pet), Mark>> current2 = enumerator.Current;
				SpiritState spiritState2 = XmeHEXaKxCQ(current2.Key);
				if (spiritState2 != null)
				{
					string text3 = "戮影（杀戮律动）\n本局永久；双方换下、阵亡均不抹去身份，新局清除。\n" + string.Join("\n", current2.Select((KeyValuePair<(Pet, Pet), Mark> P_0) => NhaHETWJfWe(P_0.Key.Item1)));
					text3 += "\n已觉醒戮影猎手：威力技能主动/带出造成伤害时，物攻低于1级按隐藏1级；回复自身25精力。";
					text3 += "\n威力伤害提升随目标已损精力变化（上限40%）；目标≤半血时，主动威力技能必中。";
					spiritState2.TalentDisplayMarks["permanent-target/shadow"] = new TalentDisplayMark("slaughter_shadow", text3, null, HoverOnly: false, "戮影");
				}
			}
		}
		foreach (var (u7hSHAu6CgBaikPCip7C3, gBfEeguoGbxXXZ6YWknU2) in scIHuu3Y98n)
		{
			if (!gBfEeguoGbxXXZ6YWknU2.jqquoOdxqRi())
			{
				continue;
			}
			if (gQsHuGuw5sG.GetValueOrDefault(u7hSHAu6CgBaikPCip7C3) > 0)
			{
				SpiritState spiritState3 = XmeHEXaKxCQ(u7hSHAu6CgBaikPCip7C3);
				if (spiritState3 != null)
				{
					int num7 = Math.Max(1, (int)(gBfEeguoGbxXXZ6YWknU2.fWmuo5NNAGC() - num));
					spiritState3.TalentDisplayMarks["permanent-target/earth-healing"] = new TalentDisplayMark("healing_down", "天动地坼：回复效果降低35%\n剩余" + num7 + "回合" + ((gBfEeguoGbxXXZ6YWknU2.fWmuo5NNAGC() <= num) ? "（到施放方实际结算结束）" : "（含施放当回合）") + "\n隐式结算不刷新4回合起点\n来源：" + Name(gBfEeguoGbxXXZ6YWknU2.Source), num7.ToString(), HoverOnly: false, "天动减疗" + num7 + "回合");
				}
			}
		}
		return text != b9RHEfoTeEi();
	}

	[CompilerGenerated]
	private string b9RHEfoTeEi()
	{
		return string.Join('|', from p in M6RHug5ug9j.MySpirits.Concat(M6RHug5ug9j.RivalSpirits).SelectMany((SpiritState s) => s.TalentDisplayMarks.Where<KeyValuePair<string, TalentDisplayMark>>((KeyValuePair<string, TalentDisplayMark> p) => p.Key.StartsWith("permanent-target/", StringComparison.Ordinal)))
			select p.Value.ToString());
	}

	[CompilerGenerated]
	private bool KWcHEzWkjoQ(KeyValuePair<Pet, Reduction> P_0)
	{
		return P_0.Value.fWmuo5NNAGC() <= vCrHuMJ520L.GetValueOrDefault(P_0.Value.Source);
	}

	[CompilerGenerated]
	private string XKMHubp2wFU(KeyValuePair<(Pet, Pet), Mark> P_0)
	{
		return Name(P_0.Key.Item1);
	}

	[CompilerGenerated]
	private string alVHuyvD5Yk(KeyValuePair<(Pet, Pet), Mark> P_0)
	{
		return NhaHETWJfWe(P_0.Key.Item1);
	}

	static PermanentTargetMarkMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
