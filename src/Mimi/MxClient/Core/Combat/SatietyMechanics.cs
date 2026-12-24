using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class SatietyMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint MtAuDXIaWhq = P_0;

		[CompilerGenerated]
		private byte x0DuDRF2QbE = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint HrquDUd9avX()
		{
			return MtAuDXIaWhq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void B3xuDmo69wG(uint P_0)
		{
			MtAuDXIaWhq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte VasuDw3YqdL()
		{
			return x0DuDRF2QbE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YpTuDCaQ7Bp(byte P_0)
		{
			x0DuDRF2QbE = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (AbVuDjx4xci(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool AbVuDjx4xci(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(HrquDUd9avX().ToString());
			P_0.Append(", Index = ");
			P_0.Append(VasuDw3YqdL().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(MtAuDXIaWhq) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(x0DuDRF2QbE);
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
			if (EqualityComparer<uint>.Default.Equals(MtAuDXIaWhq, P_0.MtAuDXIaWhq))
			{
				return EqualityComparer<byte>.Default.Equals(x0DuDRF2QbE, P_0.x0DuDRF2QbE);
			}
			return false;
		}

		[CompilerGenerated]
		public void kB3uDZSMDj2(out uint P_0, out byte P_1)
		{
			P_0 = HrquDUd9avX();
			P_1 = VasuDw3YqdL();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Head : IEquatable<Head>
	{
		[CompilerGenerated]
		private readonly Pet QAluJb6r7qB;

		[CompilerGenerated]
		private readonly Pet Bj3uJyfCUZI;

		[CompilerGenerated]
		private readonly byte VDpuJgomC8l;

		[CompilerGenerated]
		private uint IYcuJH5ayBp;

		public Pet Source
		{
			[CompilerGenerated]
			get
			{
				return QAluJb6r7qB;
			}
			[CompilerGenerated]
			init
			{
				QAluJb6r7qB = value;
			}
		}

		public Pet Target
		{
			[CompilerGenerated]
			get
			{
				return Bj3uJyfCUZI;
			}
			[CompilerGenerated]
			init
			{
				Bj3uJyfCUZI = value;
			}
		}

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return VDpuJgomC8l;
			}
			[CompilerGenerated]
			init
			{
				VDpuJgomC8l = value;
			}
		}

		public Head(Pet P_0, Pet P_1, byte P_2, uint P_3)
		{
			QAluJb6r7qB = P_0;
			Bj3uJyfCUZI = P_1;
			VDpuJgomC8l = P_2;
			IYcuJH5ayBp = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint YnUuD1ynF0w()
		{
			return IYcuJH5ayBp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void BRxuDfmWxOg(uint P_0)
		{
			IYcuJH5ayBp = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Head");
			stringBuilder.Append(" { ");
			if (etluDNhvsvk(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool etluDNhvsvk(StringBuilder P_0)
		{
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(YnUuD1ynF0w().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Head P_0, Head P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Head P_0, Head P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Pet>.Default.GetHashCode(QAluJb6r7qB) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(Bj3uJyfCUZI)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(VDpuJgomC8l)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(IYcuJH5ayBp);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Head)
			{
				return Equals((Head)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Head P_0)
		{
			if (EqualityComparer<Pet>.Default.Equals(QAluJb6r7qB, P_0.QAluJb6r7qB) && EqualityComparer<Pet>.Default.Equals(Bj3uJyfCUZI, P_0.Bj3uJyfCUZI) && EqualityComparer<byte>.Default.Equals(VDpuJgomC8l, P_0.VDpuJgomC8l))
			{
				return EqualityComparer<uint>.Default.Equals(IYcuJH5ayBp, P_0.IYcuJH5ayBp);
			}
			return false;
		}

		[CompilerGenerated]
		public void betuD2AwWHM(out Pet P_0, out Pet P_1, out byte P_2, out uint P_3)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = Type;
			P_3 = YnUuD1ynF0w();
		}

		static Head()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SatietyCounterState
	{
		public int B0buJut4898;

		public int UhluJKFpjYP;

		public uint q3iuJP52vbE;

		public uint EbsuJGJZSxP;

		public uint VcuuJ6isetf;

		public bool SALuJoRABxr;

		public bool HvquJMpFcKL;

		public bool zUeuJS5Wpp2;

		public SatietyCounterState xlquJEggg2b()
		{
			return (SatietyCounterState)MemberwiseClone();
		}

		static SatietyCounterState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SatietyActionObservation
	{
		public readonly Head BuTuJcTBbXH;

		public bool v2nuJrAMRRj;

		public bool EGJuJ5Oe6lw;

		public bool fghuJLqJqJS;

		public ushort GcFuJ8LgQIG;

		public ushort lXNuJOF7Pwp;

		public readonly List<AttackAffect> riIuJDbVRUk;

		public readonly Dictionary<string, int> YHmuJJHpN8J;

		public SatietyActionObservation(Head P_0)
		{
			BuTuJcTBbXH = P_0;
			riIuJDbVRUk = new List<AttackAffect>();
			YHmuJJHpN8J = new Dictionary<string, int>(StringComparer.Ordinal);
		}

		static SatietyActionObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public ReplaceSpirit X7EuJZivHBc;

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope44_0
	{
		public uint sKAuJtX7a6R;

		static CallbackScope44_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope48_0
	{
		public Dictionary<Pet, uint> IcSuJC2SUiM;

		public Dictionary<uint, byte> QfquJhWETcX;

		public Dictionary<Pet, int> KvZuJXAEHFA;

		public Dictionary<Pet, SatietyCounterState> qG2uJRAJvS8;

		public SatietyMechanics bFJuJQ9xoJQ;

		public Dictionary<Pet, int> BG7uJNRNoxF;
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_1
	{
		public Pet HdpuJ9AJo1D;

		static CallbackScope48_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel QdUHSTR4JME;

	public const uint Species = 3406u;

	public const uint Gluttony = 3907u;

	public const uint Tornado = 3908u;

	public const uint Belch = 3909u;

	public const uint Moon = 1112u;

	public const string DisplayKey = "satiety/self";

	public const string MarkKey = "satiety";

	private readonly Dictionary<Pet, SatietyCounterState> YMEHSA7Mrsw;

	private readonly Dictionary<Pet, SatietyCounterState> AYKHS13aIln;

	private readonly Dictionary<Pet, int> NkuHSf5wRJC;

	private readonly Dictionary<Pet, int> MCsHSzXnqeA;

	private readonly Dictionary<uint, byte> VryHxbwmrvA;

	private readonly Dictionary<uint, byte> UHxHxyV98tr;

	private readonly Dictionary<Pet, uint> Y0oHxgRq2Gy;

	private readonly Dictionary<Pet, uint> CG0HxHHL466;

	private readonly Dictionary<(Head, int), SatietyActionObservation> iUCHx0LxcjR;

	private readonly List<object> EclHxEOQIqf;

	private readonly HashSet<string> swyHxurx9Pt;

	private readonly HashSet<string> uHVHxK9vAtx;

	private readonly HashSet<Pet> eAdHxPpsVwe;

	private readonly HashSet<(Pet, uint, uint)> uEJHxG9R9tA;

	private CombatCatalog? J3aHx6Ko4rh;

	private uint KOOHxo0qKYq;

	private uint SNmHxMexULI;

	private bool dtTHxSN4dKT;

	private bool O7SHxxWcPt9;

	public SatietyMechanics(CombatModel model)
	{
		QdUHSTR4JME = model;
		YMEHSA7Mrsw = new Dictionary<Pet, SatietyCounterState>();
		AYKHS13aIln = new Dictionary<Pet, SatietyCounterState>();
		NkuHSf5wRJC = new Dictionary<Pet, int>();
		MCsHSzXnqeA = new Dictionary<Pet, int>();
		VryHxbwmrvA = new Dictionary<uint, byte>();
		UHxHxyV98tr = new Dictionary<uint, byte>();
		Y0oHxgRq2Gy = new Dictionary<Pet, uint>();
		CG0HxHHL466 = new Dictionary<Pet, uint>();
		iUCHx0LxcjR = new Dictionary<(Head, int), SatietyActionObservation>();
		EclHxEOQIqf = new List<object>();
		swyHxurx9Pt = new HashSet<string>(StringComparer.Ordinal);
		uHVHxK9vAtx = new HashSet<string>(StringComparer.Ordinal);
		eAdHxPpsVwe = new HashSet<Pet>();
		uEJHxG9R9tA = new HashSet<(Pet, uint, uint)>();
	}

	private bool R2HHSlDVeHp(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != QdUHSTR4JME.MyUin)
			{
				return P_0 == QdUHSTR4JME.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? YmtHSIe6uJ3(Pet P_0)
	{
		if (R2HHSlDVeHp(P_0.HrquDUd9avX()))
		{
			return BattleState.Find((P_0.HrquDUd9avX() == QdUHSTR4JME.MyUin) ? QdUHSTR4JME.MySpirits : QdUHSTR4JME.RivalSpirits, P_0.VasuDw3YqdL());
		}
		return null;
	}

	private IEnumerable<(Pet, SpiritState)> UBKHSWXC3EG()
	{
		return QdUHSTR4JME.MySpirits.Select((SpiritState P_0) => (new Pet(QdUHSTR4JME.MyUin, (byte)P_0.Index), P_0: P_0)).Concat(QdUHSTR4JME.RivalSpirits.Select((SpiritState P_0) => (new Pet(QdUHSTR4JME.RivalUin, (byte)P_0.Index), P_0: P_0)));
	}

	private static bool nVlHSqKaLV8(SpiritState P_0)
	{
		if (P_0.Id != 3406)
		{
			return P_0.SkillIds.Any((ushort n) => n >= 3907 && n <= 3909);
		}
		return true;
	}

	private static bool beqHSvRmolP(AttackAffect P_0)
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

	private static bool ql4HSBilmlx(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => beqHSvRmolP(f) || f.HasAllHp || (!f.IsPp && (f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0))));
		}
		return true;
	}

	private SatietyCounterState UvTHSjj08hb(Dictionary<Pet, SatietyCounterState> P_0, Pet P_1)
	{
		if (!P_0.TryGetValue(P_1, out var value))
		{
			value = (P_0[P_1] = new SatietyCounterState
			{
				UhluJKFpjYP = ((!O7SHxxWcPt9 || !eAdHxPpsVwe.Contains(P_1)) ? 10 : 0),
				zUeuJS5Wpp2 = (!O7SHxxWcPt9 || !eAdHxPpsVwe.Contains(P_1))
			});
		}
		return value;
	}

	public void Reset()
	{
		wRCHSCAOeSH();
		YMEHSA7Mrsw.Clear();
		AYKHS13aIln.Clear();
		NkuHSf5wRJC.Clear();
		MCsHSzXnqeA.Clear();
		VryHxbwmrvA.Clear();
		UHxHxyV98tr.Clear();
		Y0oHxgRq2Gy.Clear();
		CG0HxHHL466.Clear();
		iUCHx0LxcjR.Clear();
		EclHxEOQIqf.Clear();
		swyHxurx9Pt.Clear();
		uHVHxK9vAtx.Clear();
		uEJHxG9R9tA.Clear();
		eAdHxPpsVwe.Clear();
		KOOHxo0qKYq = (SNmHxMexULI = 0u);
		dtTHxSN4dKT = (O7SHxxWcPt9 = false);
		J3aHx6Ko4rh = null;
	}

	public void Begin()
	{
		dtTHxSN4dKT = true;
		O7SHxxWcPt9 = QdUHSTR4JME.Round == 0;
		VryHxbwmrvA[QdUHSTR4JME.MyUin] = (byte)QdUHSTR4JME.MyActiveIndex;
		VryHxbwmrvA[QdUHSTR4JME.RivalUin] = (byte)QdUHSTR4JME.RivalActiveIndex;
		foreach (var (pet, spiritState) in UBKHSWXC3EG())
		{
			if (spiritState.Id != 0 && spiritState.MaxHp > 0)
			{
				eAdHxPpsVwe.Add(pet);
			}
			if (nVlHSqKaLV8(spiritState))
			{
				UvTHSjj08hb(YMEHSA7Mrsw, pet);
			}
		}
		PHNHSXEXcbX();
	}

	public void NoteRequestedUse(byte index, uint skill)
	{
		Pet pet = new Pet(QdUHSTR4JME.MyUin, index);
		SpiritState spiritState = YmtHSIe6uJ3(pet);
		if (spiritState != null && nVlHSqKaLV8(spiritState) && index >= 1 && index <= 6 && skill != 0)
		{
			uEJHxG9R9tA.Add((pet, QdUHSTR4JME.Round + 1, skill));
		}
	}

	public void OnReplace(ReplaceSpirit c)
	{
		CallbackScope42_0 CS_0024_003C_003E8__locals12 = new CallbackScope42_0();
		CS_0024_003C_003E8__locals12.X7EuJZivHBc = c;
		if (!dtTHxSN4dKT)
		{
			Begin();
		}
		bool flag = !R2HHSlDVeHp(CS_0024_003C_003E8__locals12.X7EuJZivHBc.Id);
		if (!flag)
		{
			byte newIndex = CS_0024_003C_003E8__locals12.X7EuJZivHBc.NewIndex;
			bool flag2 = ((newIndex < 1 || newIndex > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			uEJHxG9R9tA.RemoveWhere(((Pet, uint, uint) r) => r.Item1.HrquDUd9avX() == CS_0024_003C_003E8__locals12.X7EuJZivHBc.Id);
			if (KOOHxo0qKYq == 0)
			{
				InfHSZi8Nhd(YMEHSA7Mrsw, VryHxbwmrvA, Y0oHxgRq2Gy, CS_0024_003C_003E8__locals12.X7EuJZivHBc.Id, CS_0024_003C_003E8__locals12.X7EuJZivHBc.NewIndex);
			}
			else if (uHVHxK9vAtx.Add($"{CS_0024_003C_003E8__locals12.X7EuJZivHBc.Id}/{CS_0024_003C_003E8__locals12.X7EuJZivHBc.OldIndex}/{CS_0024_003C_003E8__locals12.X7EuJZivHBc.NewIndex}/{EclHxEOQIqf.Count}"))
			{
				EclHxEOQIqf.Add(new ReplaceSpirit
				{
					Id = CS_0024_003C_003E8__locals12.X7EuJZivHBc.Id,
					OldIndex = CS_0024_003C_003E8__locals12.X7EuJZivHBc.OldIndex,
					NewIndex = CS_0024_003C_003E8__locals12.X7EuJZivHBc.NewIndex
				});
				L7fHSwLqt0C();
			}
			PHNHSXEXcbX();
		}
	}

	private void InfHSZi8Nhd(Dictionary<Pet, SatietyCounterState> P_0, Dictionary<uint, byte> P_1, Dictionary<Pet, uint> P_2, uint P_3, byte P_4)
	{
		SatietyCounterState value = null;
		bool flag = !R2HHSlDVeHp(P_3);
		if (!flag)
		{
			bool flag2 = ((P_4 < 1 || P_4 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = YmtHSIe6uJ3(new Pet(P_3, P_4));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = P_1.GetValueOrDefault(P_3);
		if (valueOrDefault != P_4)
		{
			Pet key = new Pet(P_3, valueOrDefault);
			P_2[key] = KOOHxo0qKYq + 1;
			P_2.Remove(new Pet(P_3, P_4));
			if (P_0.TryGetValue(key, out value))
			{
				value.q3iuJP52vbE = (value.EbsuJGJZSxP = (value.VcuuJ6isetf = 0u));
			}
			P_1[P_3] = P_4;
		}
	}

	private void hKGHSUEBVjT(uint P_0)
	{
		CallbackScope44_0 CS_0024_003C_003E8__locals5 = new CallbackScope44_0();
		CS_0024_003C_003E8__locals5.sKAuJtX7a6R = P_0;
		if (CS_0024_003C_003E8__locals5.sKAuJtX7a6R > KOOHxo0qKYq + 1)
		{
			foreach (SatietyCounterState value in YMEHSA7Mrsw.Values)
			{
				value.UhluJKFpjYP = 10;
				value.zUeuJS5Wpp2 = true;
			}
		}
		AYKHS13aIln.Clear();
		foreach (var (key, satietyCounterState2) in YMEHSA7Mrsw)
		{
			AYKHS13aIln[key] = satietyCounterState2.xlquJEggg2b();
		}
		NkuHSf5wRJC.Clear();
		MCsHSzXnqeA.Clear();
		foreach (var (key2, spiritState) in UBKHSWXC3EG())
		{
			NkuHSf5wRJC[key2] = spiritState.Hp;
			MCsHSzXnqeA[key2] = spiritState.Shield;
		}
		UHxHxyV98tr.Clear();
		foreach (KeyValuePair<uint, byte> item in VryHxbwmrvA)
		{
			UHxHxyV98tr[item.Key] = item.Value;
		}
		CG0HxHHL466.Clear();
		foreach (KeyValuePair<Pet, uint> item2 in Y0oHxgRq2Gy.Where((KeyValuePair<Pet, uint> p) => p.Value >= CS_0024_003C_003E8__locals5.sKAuJtX7a6R))
		{
			CG0HxHHL466[item2.Key] = item2.Value;
		}
		iUCHx0LxcjR.Clear();
		EclHxEOQIqf.Clear();
		swyHxurx9Pt.Clear();
		uHVHxK9vAtx.Clear();
		KOOHxo0qKYq = CS_0024_003C_003E8__locals5.sKAuJtX7a6R;
		uEJHxG9R9tA.RemoveWhere(((Pet, uint, uint) r) => r.Item2 < CS_0024_003C_003E8__locals5.sKAuJtX7a6R);
	}

	private static AttackAffect wQiHSmjnB5G(AttackAffect P_0)
	{
		AttackAffect attackAffect = new AttackAffect();
		attackAffect.Id = P_0.Id;
		attackAffect.Index = P_0.Index;
		attackAffect.IsPp = P_0.IsPp;
		attackAffect.PpVar = (byte[])P_0.PpVar.Clone();
		attackAffect.HpVar = P_0.HpVar;
		attackAffect.ProVars = P_0.ProVars;
		attackAffect.HasAllHp = P_0.HasAllHp;
		attackAffect.RestrainType = P_0.RestrainType;
		attackAffect.AllSpiritsHp.AddRange(P_0.AllSpiritsHp);
		attackAffect.BuffVars.AddRange(P_0.BuffVars);
		attackAffect.ImmunityVars.AddRange(P_0.ImmunityVars);
		return attackAffect;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (result.Round < KOOHxo0qKYq || result.Round < QdUHSTR4JME.Round)
		{
			return;
		}
		if (!dtTHxSN4dKT)
		{
			Begin();
		}
		J3aHx6Ko4rh = cat ?? J3aHx6Ko4rh;
		if (KOOHxo0qKYq != result.Round)
		{
			hKGHSUEBVjT(result.Round);
		}
		Dictionary<Head, int> dictionary = new Dictionary<Head, int>();
		foreach (FightBlock block in result.Blocks)
		{
			if (block.Value is BuffAffect p_)
			{
				DyAHS9tSP4Z(p_);
			}
			else
			{
				if (!(block.Value is AttackResInfo attackResInfo) || !R2HHSlDVeHp(attackResInfo.OffenseId))
				{
					continue;
				}
				Head head = new Head(new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex), new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex), attackResInfo.SkillType, attackResInfo.SkillId);
				int valueOrDefault = dictionary.GetValueOrDefault(head);
				dictionary[head] = valueOrDefault + 1;
				if (!iUCHx0LxcjR.TryGetValue((head, valueOrDefault), out var value))
				{
					SatietyActionObservation satietyActionObservation = (iUCHx0LxcjR[(head, valueOrDefault)] = new SatietyActionObservation(head));
					value = satietyActionObservation;
					EclHxEOQIqf.Add(value);
				}
				if (ql4HSBilmlx(attackResInfo))
				{
					if (!value.EGJuJ5Oe6lw)
					{
						EclHxEOQIqf.Remove(value);
						EclHxEOQIqf.Add(value);
					}
					value.EGJuJ5Oe6lw = true;
					value.v2nuJrAMRRj = attackResInfo.IsMiss;
					value.fghuJLqJqJS = attackResInfo.IsHurt;
					value.GcFuJ8LgQIG = attackResInfo.MyProxy;
					value.lXNuJOF7Pwp = attackResInfo.OtherProxy;
				}
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					string key = JsonSerializer.Serialize(attackAffect);
					int num = (dictionary2[key] = dictionary2.GetValueOrDefault(key) + 1);
					if (num > value.YHmuJJHpN8J.GetValueOrDefault(key))
					{
						value.YHmuJJHpN8J[key] = num;
						value.riIuJDbVRUk.Add(wQiHSmjnB5G(attackAffect));
					}
				}
			}
		}
		L7fHSwLqt0C();
		PHNHSXEXcbX();
		trace?.Invoke($"satiety round={KOOHxo0qKYq} pets={YMEHSA7Mrsw.Count}");
	}

	private static void PFFHStddfKG(SatietyCounterState P_0, int P_1, int P_2)
	{
		P_0.B0buJut4898 = Math.Min(10, P_0.B0buJut4898 + P_1);
		P_0.UhluJKFpjYP = Math.Min(10, P_0.UhluJKFpjYP + P_2);
	}

	private void L7fHSwLqt0C()
	{
		CallbackScope48_0 P_ = new CallbackScope48_0
		{
			bFJuJQ9xoJQ = this,
			qG2uJRAJvS8 = AYKHS13aIln.ToDictionary((KeyValuePair<Pet, SatietyCounterState> x) => x.Key, (KeyValuePair<Pet, SatietyCounterState> x) => x.Value.xlquJEggg2b()),
			KvZuJXAEHFA = new Dictionary<Pet, int>(NkuHSf5wRJC),
			BG7uJNRNoxF = new Dictionary<Pet, int>(MCsHSzXnqeA),
			QfquJhWETcX = new Dictionary<uint, byte>(UHxHxyV98tr),
			IcSuJC2SUiM = new Dictionary<Pet, uint>(CG0HxHHL466)
		};
		HashSet<uint> hashSet = new HashSet<uint>();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		foreach (object item in EclHxEOQIqf)
		{
			CallbackScope48_1 CS_0024_003C_003E8__locals17 = new CallbackScope48_1();
			if (item is ReplaceSpirit replaceSpirit)
			{
				InfHSZi8Nhd(P_.qG2uJRAJvS8, P_.QfquJhWETcX, P_.IcSuJC2SUiM, replaceSpirit.Id, replaceSpirit.NewIndex);
				continue;
			}
			SatietyActionObservation satietyActionObservation;
			Head buTuJcTBbXH;
			int num;
			int num2;
			if (!(item is BuffAffect buffAffect))
			{
				satietyActionObservation = (SatietyActionObservation)item;
				buTuJcTBbXH = satietyActionObservation.BuTuJcTBbXH;
				CS_0024_003C_003E8__locals17.HdpuJ9AJo1D = buTuJcTBbXH.Source;
				if (HEkHSkYgXBX(CS_0024_003C_003E8__locals17.HdpuJ9AJo1D, ref P_) && buTuJcTBbXH.Type != 2)
				{
					continue;
				}
				byte type = buTuJcTBbXH.Type;
				if (type >= 1 && type <= 4)
				{
					if (buTuJcTBbXH.Type != 1)
					{
						num = 1;
					}
					else
					{
						num = (satietyActionObservation.EGJuJ5Oe6lw ? 1 : 0);
						if (num == 0)
						{
							goto IL_0916;
						}
					}
					if (hashSet.Add(CS_0024_003C_003E8__locals17.HdpuJ9AJo1D.HrquDUd9avX()))
					{
						num2 = ((buTuJcTBbXH.Type == 1) ? 1 : 0);
						goto IL_0808;
					}
				}
				else
				{
					num = 0;
				}
				goto IL_0916;
			}
			if (buffAffect.HpVar.HitTimes > 0 || buffAffect.HpVar.HpV != 0)
			{
				HQFHSs0a7KC(new Pet(buffAffect.Id, buffAffect.Index), buffAffect.HpVar, P_2: false, ref P_);
			}
			continue;
			IL_0808:
			bool flag = (byte)num2 != 0;
			if (num != 0)
			{
				if (!HEkHSkYgXBX(buTuJcTBbXH.Target, ref P_))
				{
					InfHSZi8Nhd(P_.qG2uJRAJvS8, P_.QfquJhWETcX, P_.IcSuJC2SUiM, buTuJcTBbXH.Target.HrquDUd9avX(), buTuJcTBbXH.Target.VasuDw3YqdL());
				}
				if (buTuJcTBbXH.Type == 2)
				{
					uint num3 = buTuJcTBbXH.YnUuD1ynF0w();
					if (num3 >= 1 && num3 <= 6)
					{
						InfHSZi8Nhd(P_.qG2uJRAJvS8, P_.QfquJhWETcX, P_.IcSuJC2SUiM, CS_0024_003C_003E8__locals17.HdpuJ9AJo1D.HrquDUd9avX(), (byte)buTuJcTBbXH.YnUuD1ynF0w());
						goto IL_02a2;
					}
				}
				InfHSZi8Nhd(P_.qG2uJRAJvS8, P_.QfquJhWETcX, P_.IcSuJC2SUiM, CS_0024_003C_003E8__locals17.HdpuJ9AJo1D.HrquDUd9avX(), CS_0024_003C_003E8__locals17.HdpuJ9AJo1D.VasuDw3YqdL());
			}
			goto IL_02a2;
			IL_0916:
			num2 = 0;
			goto IL_0808;
			IL_02a2:
			SatietyCounterState satietyCounterState = null;
			SpiritState spiritState = YmtHSIe6uJ3(CS_0024_003C_003E8__locals17.HdpuJ9AJo1D);
			bool flag2 = spiritState != null;
			if (flag2)
			{
				bool flag3 = nVlHSqKaLV8(spiritState);
				if (!flag3)
				{
					uint num4 = buTuJcTBbXH.YnUuD1ynF0w();
					bool flag4 = num4 - 3907 <= 2;
					flag3 = flag4;
				}
				flag2 = flag3;
			}
			if (flag2)
			{
				satietyCounterState = UvTHSjj08hb(P_.qG2uJRAJvS8, CS_0024_003C_003E8__locals17.HdpuJ9AJo1D);
			}
			bool flag5 = flag;
			bool flag6 = false;
			if (satietyCounterState != null && flag)
			{
				bool flag7 = uEJHxG9R9tA.Contains((CS_0024_003C_003E8__locals17.HdpuJ9AJo1D, KOOHxo0qKYq, buTuJcTBbXH.YnUuD1ynF0w()));
				if (buTuJcTBbXH.YnUuD1ynF0w() == 1112 && satietyCounterState.EbsuJGJZSxP < KOOHxo0qKYq && satietyCounterState.VcuuJ6isetf >= KOOHxo0qKYq && !flag7)
				{
					flag5 = false;
				}
				if (buTuJcTBbXH.YnUuD1ynF0w() == 3909 && !flag7 && !satietyActionObservation.riIuJDbVRUk.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals17.HdpuJ9AJo1D.HrquDUd9avX() && f.Index == CS_0024_003C_003E8__locals17.HdpuJ9AJo1D.VasuDw3YqdL() && beqHSvRmolP(f)))
				{
					flag6 = true;
				}
				if (flag5 && buTuJcTBbXH.YnUuD1ynF0w() == 1112)
				{
					satietyCounterState.EbsuJGJZSxP = KOOHxo0qKYq;
					satietyCounterState.VcuuJ6isetf = KOOHxo0qKYq + 1;
				}
				if (flag5 && buTuJcTBbXH.YnUuD1ynF0w() == 3907)
				{
					satietyCounterState.SALuJoRABxr = true;
				}
			}
			flag2 = satietyCounterState != null && satietyActionObservation.EGJuJ5Oe6lw && !satietyActionObservation.v2nuJrAMRRj && buTuJcTBbXH.YnUuD1ynF0w() == 3907;
			if (flag2)
			{
				byte type2 = buTuJcTBbXH.Type;
				bool flag8 = ((type2 == 1 || type2 == 5) ? true : false);
				flag2 = flag8;
			}
			if (flag2)
			{
				satietyCounterState.q3iuJP52vbE = KOOHxo0qKYq + 6;
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (AttackAffect item2 in satietyActionObservation.riIuJDbVRUk)
			{
				string text = JsonSerializer.Serialize(new
				{
					source = CS_0024_003C_003E8__locals17.HdpuJ9AJo1D,
					Skill = buTuJcTBbXH.YnUuD1ynF0w(),
					Id = item2.Id,
					Index = item2.Index,
					IsPp = item2.IsPp,
					HpVar = item2.HpVar,
					HasAllHp = item2.HasAllHp,
					AllSpiritsHp = item2.AllSpiritsHp
				});
				int valueOrDefault = dictionary.GetValueOrDefault(text);
				dictionary[text] = valueOrDefault + 1;
				if (!hashSet2.Add(text + "/" + valueOrDefault))
				{
					continue;
				}
				Pet p_ = new Pet(item2.Id, item2.Index);
				if (beqHSvRmolP(item2))
				{
					HQFHSs0a7KC(p_, item2.HpVar, satietyActionObservation.fghuJLqJqJS && item2.Id != CS_0024_003C_003E8__locals17.HdpuJ9AJo1D.HrquDUd9avX(), ref P_);
				}
				if (!item2.HasAllHp)
				{
					continue;
				}
				for (int num5 = 0; num5 < Math.Min(6, item2.AllSpiritsHp.Count); num5++)
				{
					Pet key = new Pet(item2.Id, (byte)(num5 + 1));
					P_.KvZuJXAEHFA[key] = item2.AllSpiritsHp[num5];
					if (P_.KvZuJXAEHFA[key] == 0 && P_.qG2uJRAJvS8.TryGetValue(key, out var value))
					{
						value.q3iuJP52vbE = (value.EbsuJGJZSxP = (value.VcuuJ6isetf = 0u));
					}
				}
			}
			if (satietyCounterState != null && flag5)
			{
				SpiritState spiritState2 = YmtHSIe6uJ3(CS_0024_003C_003E8__locals17.HdpuJ9AJo1D);
				if (spiritState2 != null && P_.KvZuJXAEHFA.GetValueOrDefault(CS_0024_003C_003E8__locals17.HdpuJ9AJo1D) > 0)
				{
					bool flag9 = spiritState2.MaxHp > 0 && P_.KvZuJXAEHFA[CS_0024_003C_003E8__locals17.HdpuJ9AJo1D] == spiritState2.MaxHp;
					bool flag10 = satietyCounterState.SALuJoRABxr || ((IEnumerable<ushort>)spiritState2.SkillIds).Contains((ushort)3907);
					bool flag11 = !flag10 && spiritState2.SkillIds.Any((ushort n) => n == 0);
					if ((flag9 || spiritState2.MaxHp == 0) && (flag10 || flag11))
					{
						PFFHStddfKG(satietyCounterState, (flag9 && flag10 && !flag6) ? 2 : 0, 2);
					}
				}
			}
			if (satietyActionObservation.EGJuJ5Oe6lw)
			{
				P_.BG7uJNRNoxF[CS_0024_003C_003E8__locals17.HdpuJ9AJo1D] = satietyActionObservation.GcFuJ8LgQIG;
				if (R2HHSlDVeHp(buTuJcTBbXH.Target.HrquDUd9avX()))
				{
					P_.BG7uJNRNoxF[buTuJcTBbXH.Target] = satietyActionObservation.lXNuJOF7Pwp;
				}
			}
		}
		YMEHSA7Mrsw.Clear();
		foreach (KeyValuePair<Pet, SatietyCounterState> item3 in P_.qG2uJRAJvS8)
		{
			YMEHSA7Mrsw[item3.Key] = item3.Value;
		}
		VryHxbwmrvA.Clear();
		foreach (KeyValuePair<uint, byte> item4 in P_.QfquJhWETcX)
		{
			VryHxbwmrvA[item4.Key] = item4.Value;
		}
		Y0oHxgRq2Gy.Clear();
		foreach (KeyValuePair<Pet, uint> item5 in P_.IcSuJC2SUiM)
		{
			Y0oHxgRq2Gy[item5.Key] = item5.Value;
		}
	}

	private void wRCHSCAOeSH()
	{
		foreach (var item in UBKHSWXC3EG())
		{
			item.Item2.TalentDisplayMarks.Remove("satiety/self");
		}
	}

	private static string vZEHShyHHAE(int P_0, int P_1)
	{
		if (P_0 != P_1)
		{
			return $"{P_0}–{P_1}";
		}
		return P_0.ToString();
	}

	private bool PHNHSXEXcbX()
	{
		string text = string.Join('|', from p in UBKHSWXC3EG()
			select p.Item2.TalentDisplayMarks.GetValueOrDefault("satiety/self")?.ToString());
		wRCHSCAOeSH();
		foreach (KeyValuePair<Pet, SatietyCounterState> item in YMEHSA7Mrsw)
		{
			item.Deconstruct(out var key, out var value);
			Pet p_ = key;
			SatietyCounterState satietyCounterState = value;
			SpiritState spiritState = YmtHSIe6uJ3(p_);
			if (spiritState == null || spiritState.Id == 0)
			{
				continue;
			}
			string value2 = vZEHShyHHAE(satietyCounterState.B0buJut4898, satietyCounterState.UhluJKFpjYP);
			string value3 = vZEHShyHHAE(2 * satietyCounterState.B0buJut4898, 2 * satietyCounterState.UhluJKFpjYP);
			string value4 = vZEHShyHHAE(5 * satietyCounterState.B0buJut4898, 5 * satietyCounterState.UhluJKFpjYP);
			string text2 = $"饱食度：{value2}/10（全局有效，换下保留）\n精力回复效果＋{value3}%\n巨口龙卷威力＋{value4}点（命中效果）\n贪吃本性期间阵亡：回复场下存活队友自身最大精力的{vZEHShyHHAE(20 + 2 * satietyCounterState.B0buJut4898, 20 + 2 * satietyCounterState.UhluJKFpjYP)}%。";
			uint num = Math.Max(KOOHxo0qKYq, SNmHxMexULI);
			if (satietyCounterState.q3iuJP52vbE > num)
			{
				text2 += $"\n贪吃限伤窗口还剩{satietyCounterState.q3iuJP52vbE - num}回合，触发限伤才获得1点。";
			}
			if (satietyCounterState.HvquJMpFcKL)
			{
				text2 += "\n200点伤害或护盾不足以唯一证明触发限伤，保留范围。";
			}
			if (satietyCounterState.zUeuJS5Wpp2)
			{
				text2 += "\n观察缺少历史回合，饱食度保留范围。";
			}
			if (!satietyCounterState.SALuJoRABxr && !((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3907))
			{
				text2 += (spiritState.SkillIds.Any((ushort n) => n == 0) ? "\n贪吃本性的携带尚未完整公开。" : "\n本局未携带贪吃本性，不推断其满血被动。");
			}
			spiritState.TalentDisplayMarks["satiety/self"] = new TalentDisplayMark("satiety", text2, null, HoverOnly: true, $"饱食度{value2}/10·巨口+{value4}威力");
		}
		string text3 = string.Join('|', from p in UBKHSWXC3EG()
			select p.Item2.TalentDisplayMarks.GetValueOrDefault("satiety/self")?.ToString());
		return text != text3;
	}

	public bool BeginDecision(uint round)
	{
		SNmHxMexULI = Math.Max(SNmHxMexULI, round);
		return PHNHSXEXcbX();
	}

	internal (int, int)? TgLHSRwLufO(uint P_0, byte P_1)
	{
		if (!YMEHSA7Mrsw.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return null;
		}
		return (value.B0buJut4898, value.UhluJKFpjYP);
	}

	internal byte TlcHSQoeGCN(uint P_0)
	{
		return VryHxbwmrvA.GetValueOrDefault(P_0);
	}

	[CompilerGenerated]
	private (Pet, SpiritState) ITQHSNo565P(SpiritState P_0)
	{
		return (new Pet(QdUHSTR4JME.MyUin, (byte)P_0.Index), P_0);
	}

	[CompilerGenerated]
	private (Pet, SpiritState) vm7HS216QtL(SpiritState P_0)
	{
		return (new Pet(QdUHSTR4JME.RivalUin, (byte)P_0.Index), P_0);
	}

	[CompilerGenerated]
	private void DyAHS9tSP4Z(BuffAffect P_0)
	{
		if (swyHxurx9Pt.Add(JsonSerializer.Serialize(new { P_0.Id, P_0.Index, P_0.BuffId, P_0.HpVar, P_0.IsRemove })))
		{
			EclHxEOQIqf.Add(new BuffAffect
			{
				Id = P_0.Id,
				Index = P_0.Index,
				BuffId = P_0.BuffId,
				HpVar = P_0.HpVar,
				IsRemove = P_0.IsRemove
			});
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			DyAHS9tSP4Z(other);
		}
	}

	[CompilerGenerated]
	private bool HEkHSkYgXBX(Pet P_0, ref CallbackScope48_0 P_1)
	{
		if (P_1.IcSuJC2SUiM.ContainsKey(P_0))
		{
			return P_1.QfquJhWETcX.GetValueOrDefault(P_0.HrquDUd9avX()) != P_0.VasuDw3YqdL();
		}
		return false;
	}

	[CompilerGenerated]
	private void jWBHSpSj0Oi(Pet P_0, HpVar P_1, bool P_2, ref CallbackScope48_0 P_3)
	{
		if (P_1.HpV > 0 || (P_1.HpV == 0 && !P_2) || P_3.KvZuJXAEHFA.GetValueOrDefault(P_0) <= 0 || P_3.QfquJhWETcX.GetValueOrDefault(P_0.HrquDUd9avX()) != P_0.VasuDw3YqdL() || !P_3.qG2uJRAJvS8.TryGetValue(P_0, out var value) || value.q3iuJP52vbE <= KOOHxo0qKYq)
		{
			return;
		}
		int num = -P_1.HpV;
		int num2 = Math.Max(1, (int)P_1.HitTimes);
		int num3 = 0;
		if (P_3.BG7uJNRNoxF.GetValueOrDefault(P_0) <= 0)
		{
			if (num2 == 1 && num == 200)
			{
				num3 = 1;
				goto IL_00fb;
			}
			if (num2 > 1)
			{
				num3 = Math.Min(num2, num / 200);
			}
		}
		else
		{
			num3 = num2;
		}
		if (num3 <= 0)
		{
			return;
		}
		goto IL_00fb;
		IL_00fb:
		PFFHStddfKG(value, 0, num3);
		value.HvquJMpFcKL = true;
	}

	[CompilerGenerated]
	private void HQFHSs0a7KC(Pet P_0, HpVar P_1, bool P_2, ref CallbackScope48_0 P_3)
	{
		jWBHSpSj0Oi(P_0, P_1, P_2, ref P_3);
		P_3.KvZuJXAEHFA[P_0] = P_1.HpLeft;
		if (P_1.HpLeft == 0 && P_3.qG2uJRAJvS8.TryGetValue(P_0, out var value))
		{
			value.q3iuJP52vbE = (value.EbsuJGJZSxP = (value.VcuuJ6isetf = 0u));
		}
	}

	static SatietyMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
