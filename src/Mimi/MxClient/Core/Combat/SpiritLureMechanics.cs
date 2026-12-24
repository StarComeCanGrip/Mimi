using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class SpiritLureMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint I1tuqnj71F2 = P_0;

		[CompilerGenerated]
		private byte MCguqaag6Kv = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint NaluqYGhMq4()
		{
			return I1tuqnj71F2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void y5Uuq4gNK7L(uint P_0)
		{
			I1tuqnj71F2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte rhMuqiaEr5y()
		{
			return MCguqaag6Kv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QjXuqFj4d4W(byte P_0)
		{
			MCguqaag6Kv = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (p40uqJGi5Vm(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool p40uqJGi5Vm(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(NaluqYGhMq4().ToString());
			P_0.Append(", Index = ");
			P_0.Append(rhMuqiaEr5y().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(I1tuqnj71F2) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(MCguqaag6Kv);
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
			if (EqualityComparer<uint>.Default.Equals(I1tuqnj71F2, P_0.I1tuqnj71F2))
			{
				return EqualityComparer<byte>.Default.Equals(MCguqaag6Kv, P_0.MCguqaag6Kv);
			}
			return false;
		}

		[CompilerGenerated]
		public void SM7uqdm0Ijb(out uint P_0, out byte P_1)
		{
			P_0 = NaluqYGhMq4();
			P_1 = rhMuqiaEr5y();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class LureObservationState
	{
		public int or8uqVqcpKA;

		public int esNuqlRyykj;

		public bool cjJuqIigcUp;

		public bool o1SuqWf8asM;

		public int[] CwTuqqy0fiY;

		public byte[]? NiQuqvgoNUx;

		public LureObservationState()
		{
			CwTuqqy0fiY = new int[8];
		}

		static LureObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Allocation(int P_0, int P_1) : IEquatable<Allocation>
	{
		[CompilerGenerated]
		private int JW2uq2UgZpD = P_0;

		[CompilerGenerated]
		private int seDuq9rfXbp = P_1;

		[SpecialName]
		[CompilerGenerated]
		public int WcxuqCipIo3()
		{
			return JW2uq2UgZpD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YSRuqhi1Fiw(int P_0)
		{
			JW2uq2UgZpD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int L8RuqRnsqQh()
		{
			return seDuq9rfXbp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void wVHuqQxVmxO(int P_0)
		{
			seDuq9rfXbp = P_0;
		}

		internal int Ql7uqjflY7Z(byte P_0)
		{
			return (WcxuqCipIo3() >> 3 * (P_0 - 1)) & 7;
		}

		internal Allocation ubnuqZdgfgX(byte P_0, int P_1)
		{
			int num = 3 * (P_0 - 1);
			return new Allocation((WcxuqCipIo3() & ~(7 << num)) | (P_1 << num), L8RuqRnsqQh() - Ql7uqjflY7Z(P_0) + P_1);
		}

		internal Allocation tYXuqU1QlIG(byte P_0, int P_1)
		{
			return ubnuqZdgfgX(P_0, Ql7uqjflY7Z(P_0) + Math.Min(P_1, 6 - L8RuqRnsqQh()));
		}

		internal Allocation E9ouqmmKtkm(byte P_0)
		{
			return default(Allocation).ubnuqZdgfgX(P_0, L8RuqRnsqQh());
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Allocation");
			stringBuilder.Append(" { ");
			if (YMiuqtZlxlQ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool YMiuqtZlxlQ(StringBuilder P_0)
		{
			P_0.Append("Slots = ");
			P_0.Append(WcxuqCipIo3().ToString());
			P_0.Append(", Total = ");
			P_0.Append(L8RuqRnsqQh().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Allocation P_0, Allocation P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Allocation P_0, Allocation P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(JW2uq2UgZpD) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(seDuq9rfXbp);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Allocation)
			{
				return Equals((Allocation)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Allocation P_0)
		{
			if (EqualityComparer<int>.Default.Equals(JW2uq2UgZpD, P_0.JW2uq2UgZpD))
			{
				return EqualityComparer<int>.Default.Equals(seDuq9rfXbp, P_0.seDuq9rfXbp);
			}
			return false;
		}

		[CompilerGenerated]
		public void O8huqwWjrbl(out int P_0, out int P_1)
		{
			P_0 = WcxuqCipIo3();
			P_1 = L8RuqRnsqQh();
		}

		static Allocation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct UseRequest : IEquatable<UseRequest>
	{
		[CompilerGenerated]
		private readonly Pet dlVuvP5mCLm;

		[CompilerGenerated]
		private uint gymuvGy1SKI;

		[CompilerGenerated]
		private uint Fxfuv68GWNN;

		[CompilerGenerated]
		private uint xbjuvo3opY4;

		[CompilerGenerated]
		private readonly int wZGuvMp9dFk;

		public Pet Pet
		{
			[CompilerGenerated]
			get
			{
				return dlVuvP5mCLm;
			}
			[CompilerGenerated]
			init
			{
				dlVuvP5mCLm = value;
			}
		}

		public int Entry
		{
			[CompilerGenerated]
			get
			{
				return wZGuvMp9dFk;
			}
			[CompilerGenerated]
			init
			{
				wZGuvMp9dFk = value;
			}
		}

		public UseRequest(Pet P_0, uint P_1, uint P_2, uint P_3, int P_4)
		{
			dlVuvP5mCLm = P_0;
			gymuvGy1SKI = P_1;
			Fxfuv68GWNN = P_2;
			xbjuvo3opY4 = P_3;
			wZGuvMp9dFk = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint tNpuq1X0JYS()
		{
			return gymuvGy1SKI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PqhuqfTgEHi(uint P_0)
		{
			gymuvGy1SKI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint tjluvbqCi4Z()
		{
			return Fxfuv68GWNN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void owIuvyXXc0G(uint P_0)
		{
			Fxfuv68GWNN = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint TeEuvHwIFyC()
		{
			return xbjuvo3opY4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Tn8uv06DodS(uint P_0)
		{
			xbjuvo3opY4 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("UseRequest");
			stringBuilder.Append(" { ");
			if (uxkuqpbdMjy(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool uxkuqpbdMjy(StringBuilder P_0)
		{
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Species = ");
			P_0.Append(tNpuq1X0JYS().ToString());
			P_0.Append(", Round = ");
			P_0.Append(tjluvbqCi4Z().ToString());
			P_0.Append(", Skill = ");
			P_0.Append(TeEuvHwIFyC().ToString());
			P_0.Append(", Entry = ");
			P_0.Append(Entry.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(UseRequest P_0, UseRequest P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(UseRequest P_0, UseRequest P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Pet>.Default.GetHashCode(dlVuvP5mCLm) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(gymuvGy1SKI)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Fxfuv68GWNN)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(xbjuvo3opY4)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(wZGuvMp9dFk);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is UseRequest)
			{
				return Equals((UseRequest)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(UseRequest P_0)
		{
			if (EqualityComparer<Pet>.Default.Equals(dlVuvP5mCLm, P_0.dlVuvP5mCLm) && EqualityComparer<uint>.Default.Equals(gymuvGy1SKI, P_0.gymuvGy1SKI) && EqualityComparer<uint>.Default.Equals(Fxfuv68GWNN, P_0.Fxfuv68GWNN) && EqualityComparer<uint>.Default.Equals(xbjuvo3opY4, P_0.xbjuvo3opY4))
			{
				return EqualityComparer<int>.Default.Equals(wZGuvMp9dFk, P_0.wZGuvMp9dFk);
			}
			return false;
		}

		[CompilerGenerated]
		public void MyHuqs2MPCg(out Pet P_0, out uint P_1, out uint P_2, out uint P_3, out int P_4)
		{
			P_0 = Pet;
			P_1 = tNpuq1X0JYS();
			P_2 = tjluvbqCi4Z();
			P_3 = TeEuvHwIFyC();
			P_4 = Entry;
		}

		static UseRequest()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_0
	{
		public Pet cSjuvqtQqlr;

		public uint ljkuvvF0AuV;

		public SpiritLureMechanics xjkuvBhui8k;

		static CallbackScope56_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope60_0
	{
		public uint si7uvZvoj9T;

		public byte zicuvUmyvHa;

		static CallbackScope60_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope63_0
	{
		public FightResult P69uvw9XBwl;

		static CallbackScope63_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public Pet mqOuvXBcTAx;

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope65_0
	{
		public Pet f4muvQqCHYV;

		static CallbackScope65_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_0
	{
		public byte Qhfuv9bvoj0;

		public int qIkuvkM6cCv;

		static CallbackScope68_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope69_0
	{
		public Pet VXpuvAov69W;

		public Pet Q77uv1mJPJ3;

		public AttackAffect A2iuvfQ6eDU;

		static CallbackScope69_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope71_0
	{
		public Pet BgsuBbNK8hg;

		static CallbackScope71_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope72_0
	{
		public Pet tLAuBKuqgjp;

		public SpiritLureMechanics QYhuBPWAi5C;

		public AttackResInfo emxuBGEe6jh;

		public Dictionary<Pet, int> D13uB6d5HRJ;

		public Pet CdduBoHwocx;

		static CallbackScope72_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 3277u;

	public const uint Night = 3598u;

	public const uint Ruin = 3599u;

	public const uint Wither = 3600u;

	public const uint Dragon = 3601u;

	public const uint Snake = 3602u;

	public const ushort Talent = 101;

	private readonly CombatModel LvRH8StCXDu;

	private static readonly HashSet<Allocation> r4LH8xXF2wF;

	private readonly Dictionary<uint, HashSet<Allocation>> Y9qH8c9DWlM;

	private readonly Dictionary<Pet, LureObservationState> uspH8rDi1ob;

	private readonly Dictionary<uint, byte> iBbH85nxWca;

	private readonly Dictionary<Pet, uint> XnuH8L4XSEg;

	private readonly Dictionary<Pet, (uint, uint)> faJH88n0fty;

	private readonly Dictionary<Pet, uint> MXEH8O98kBZ;

	private readonly Dictionary<Pet, (uint, uint)> TWmH8DaCKqH;

	private readonly Dictionary<Pet, uint> eT8H8JkBk8M;

	private readonly Dictionary<(Pet, uint), (uint, uint)> W2TH8dIUHYG;

	private readonly Dictionary<uint, AttackResInfo> TWBH8YR4Mfv;

	private readonly HashSet<uint> ihBH84sFMC0;

	private readonly HashSet<(Pet, uint, Pet)> HEiH8eZRIBE;

	private readonly HashSet<(Pet, uint, Pet)> d4cH8ipUemQ;

	private readonly HashSet<string> RVuH8F5NUYZ;

	private readonly HashSet<string> BudH87fHtrY;

	private readonly HashSet<string> zlQH8nqX5PD;

	private readonly HashSet<Pet> JMyH8acHGoJ;

	private readonly Dictionary<Pet, int> kCpH836ubVK;

	private readonly HashSet<(Pet, uint, Pet)> a0aH8Vk1FiN;

	private readonly List<UseRequest> HiBH8lfKNxy;

	private readonly HashSet<UseRequest> BrOH8IaSxGN;

	private readonly HashSet<UseRequest> UBpH8W7CILs;

	private readonly HashSet<(Pet, byte, uint, byte)> oZwH8qmdx7b;

	private readonly HashSet<(Pet, uint)> DhnH8vyITkw;

	private readonly Dictionary<Pet, int> bL6H8Bw3mib;

	private DateTime HAwH8jmxt2N;

	private uint ykOH8Z96ywx;

	private bool lhyH8UkA6a0;

	private uint IJ1H8mXQTLF;

	public SpiritLureMechanics(CombatModel model)
	{
		Y9qH8c9DWlM = new Dictionary<uint, HashSet<Allocation>>();
		uspH8rDi1ob = new Dictionary<Pet, LureObservationState>();
		iBbH85nxWca = new Dictionary<uint, byte>();
		XnuH8L4XSEg = new Dictionary<Pet, uint>();
		faJH88n0fty = new Dictionary<Pet, (uint, uint)>();
		MXEH8O98kBZ = new Dictionary<Pet, uint>();
		TWmH8DaCKqH = new Dictionary<Pet, (uint, uint)>();
		eT8H8JkBk8M = new Dictionary<Pet, uint>();
		W2TH8dIUHYG = new Dictionary<(Pet, uint), (uint, uint)>();
		TWBH8YR4Mfv = new Dictionary<uint, AttackResInfo>();
		ihBH84sFMC0 = new HashSet<uint>();
		HEiH8eZRIBE = new HashSet<(Pet, uint, Pet)>();
		d4cH8ipUemQ = new HashSet<(Pet, uint, Pet)>();
		RVuH8F5NUYZ = new HashSet<string>(StringComparer.Ordinal);
		BudH87fHtrY = new HashSet<string>(StringComparer.Ordinal);
		zlQH8nqX5PD = new HashSet<string>(StringComparer.Ordinal);
		JMyH8acHGoJ = new HashSet<Pet>();
		kCpH836ubVK = new Dictionary<Pet, int>();
		a0aH8Vk1FiN = new HashSet<(Pet, uint, Pet)>();
		HiBH8lfKNxy = new List<UseRequest>();
		BrOH8IaSxGN = new HashSet<UseRequest>();
		UBpH8W7CILs = new HashSet<UseRequest>();
		oZwH8qmdx7b = new HashSet<(Pet, byte, uint, byte)>();
		DhnH8vyITkw = new HashSet<(Pet, uint)>();
		bL6H8Bw3mib = new Dictionary<Pet, int>();
		LvRH8StCXDu = model;
	}

	private bool u1kHLRa0gIv(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != LvRH8StCXDu.MyUin)
			{
				return P_0 == LvRH8StCXDu.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint ADTHLQTkYGV(uint P_0)
	{
		if (P_0 != LvRH8StCXDu.MyUin)
		{
			return LvRH8StCXDu.MyUin;
		}
		return LvRH8StCXDu.RivalUin;
	}

	private SpiritState? o2eHLNOqpiL(Pet P_0)
	{
		if (P_0.NaluqYGhMq4() != LvRH8StCXDu.MyUin)
		{
			if (P_0.NaluqYGhMq4() != LvRH8StCXDu.RivalUin)
			{
				return null;
			}
			return BattleState.Find(LvRH8StCXDu.RivalSpirits, P_0.rhMuqiaEr5y());
		}
		return BattleState.Find(LvRH8StCXDu.MySpirits, P_0.rhMuqiaEr5y());
	}

	private int zhpHL2buFPA(Pet P_0)
	{
		SpiritState spiritState = o2eHLNOqpiL(P_0);
		if (spiritState == null || !BloodRules.HasAwakenedTalent(spiritState, 101))
		{
			if (P_0.NaluqYGhMq4() == LvRH8StCXDu.RivalUin)
			{
				SpiritState spiritState2 = o2eHLNOqpiL(P_0);
				if (spiritState2 != null && spiritState2.Id == 3277 && spiritState2.TalentId == 0)
				{
					return 1;
				}
			}
			return 0;
		}
		return 2;
	}

	private HashSet<Allocation> Y3NHL9HIM6w(uint P_0)
	{
		return Y9qH8c9DWlM.GetValueOrDefault(P_0, r4LH8xXF2wF);
	}

	private bool Pending(Pet p, uint skill)
	{
		if (W2TH8dIUHYG.TryGetValue((p, skill), out var value) && value.Item1 < IJ1H8mXQTLF)
		{
			return value.Item2 >= IJ1H8mXQTLF;
		}
		return false;
	}

	private bool yPgHLka3Y7G(AttackResInfo P_0)
	{
		if (P_0.SkillType != 2 && XnuH8L4XSEg.ContainsKey(new Pet(P_0.OffenseId, P_0.OffenseIndex)))
		{
			return iBbH85nxWca.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex;
		}
		return false;
	}

	private static bool TuvHLpejla9(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				if (!af.HasAllHp && af.HpVar.HitTimes <= 0)
				{
					if (af.IsPp)
					{
						return false;
					}
					if (af.HpVar.HpV != 0 || af.BuffVars.Count > 0)
					{
						return true;
					}
					return af.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0);
				}
				return true;
			});
		}
		return true;
	}

	public void Reset()
	{
		foreach (SpiritState item in LvRH8StCXDu.MySpirits.Concat(LvRH8StCXDu.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("spirit_lure", StringComparison.Ordinal)).ToArray();
			foreach (string key in array)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
		kCpH836ubVK.Clear();
		Y9qH8c9DWlM.Clear();
		uspH8rDi1ob.Clear();
		iBbH85nxWca.Clear();
		XnuH8L4XSEg.Clear();
		faJH88n0fty.Clear();
		MXEH8O98kBZ.Clear();
		TWmH8DaCKqH.Clear();
		eT8H8JkBk8M.Clear();
		W2TH8dIUHYG.Clear();
		TWBH8YR4Mfv.Clear();
		ihBH84sFMC0.Clear();
		HEiH8eZRIBE.Clear();
		d4cH8ipUemQ.Clear();
		RVuH8F5NUYZ.Clear();
		BudH87fHtrY.Clear();
		zlQH8nqX5PD.Clear();
		JMyH8acHGoJ.Clear();
		a0aH8Vk1FiN.Clear();
		IJ1H8mXQTLF = 0u;
		NSoHLsCHWmu();
		bL6H8Bw3mib.Clear();
		DhnH8vyITkw.Clear();
	}

	private void NSoHLsCHWmu()
	{
		HiBH8lfKNxy.Clear();
		BrOH8IaSxGN.Clear();
		UBpH8W7CILs.Clear();
		oZwH8qmdx7b.Clear();
		HAwH8jmxt2N = LvRH8StCXDu.StartedAt;
		ykOH8Z96ywx = LvRH8StCXDu.MyUin;
		lhyH8UkA6a0 = false;
	}

	private void GEVHLTWifrS()
	{
		if (HAwH8jmxt2N != LvRH8StCXDu.StartedAt || ykOH8Z96ywx != LvRH8StCXDu.MyUin)
		{
			NSoHLsCHWmu();
		}
	}

	public void NoteRequestedUse(byte index, uint skill)
	{
		GEVHLTWifrS();
		Pet pet = new Pet(LvRH8StCXDu.MyUin, index);
		bool flag = lhyH8UkA6a0 || HAwH8jmxt2N == default(DateTime);
		if (!flag)
		{
			bool flag2 = skill - 3599 <= 1;
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = o2eHLNOqpiL(pet);
		if (spiritState == null || spiritState.Id != 3277 || !spiritState.SkillIds.Contains((ushort)skill))
		{
			return;
		}
		UseRequest item = new UseRequest(pet, spiritState.Id, LvRH8StCXDu.Round + 1, skill, bL6H8Bw3mib.GetValueOrDefault(pet));
		if (!HiBH8lfKNxy.Contains(item))
		{
			if (HiBH8lfKNxy.Count < 128)
			{
				HiBH8lfKNxy.Add(item);
			}
			else
			{
				lhyH8UkA6a0 = true;
			}
		}
	}

	public bool NoteConfirmedUse(byte index, byte skillSlot, byte ppLeft)
	{
		UseRequest item = default(UseRequest);
		SpiritState spiritState = null;
		uint num = 0u;
		bool flag = false;
		while (true)
		{
			CallbackScope56_0 CS_0024_003C_003E8__locals15 = new CallbackScope56_0();
			while (true)
			{
				CS_0024_003C_003E8__locals15.xjkuvBhui8k = this;
				while (true)
				{
					GEVHLTWifrS();
					CS_0024_003C_003E8__locals15.cSjuvqtQqlr = new Pet(LvRH8StCXDu.MyUin, index);
					while (true)
					{
						if (!lhyH8UkA6a0)
						{
							goto IL_009d;
						}
						int num2 = 1;
						goto IL_00bd;
						IL_0425:
						if (DhnH8vyITkw.Contains((CS_0024_003C_003E8__locals15.cSjuvqtQqlr, CS_0024_003C_003E8__locals15.ljkuvvF0AuV)))
						{
							goto IL_04a5;
						}
						goto IL_048e;
						IL_00bd:
						bool flag2 = (byte)num2 != 0;
						if (flag2)
						{
							goto IL_00d6;
						}
						goto IL_040e;
						IL_040e:
						int num3;
						if (skillSlot < 1)
						{
							num3 = 12;
							goto IL_02c9;
						}
						goto IL_0468;
						IL_0248:
						if (item.tNpuq1X0JYS() != spiritState.Id || item.Entry != bL6H8Bw3mib.GetValueOrDefault(CS_0024_003C_003E8__locals15.cSjuvqtQqlr) || item.tjluvbqCi4Z() < Math.Max(IJ1H8mXQTLF, LvRH8StCXDu.Round))
						{
							goto IL_04a5;
						}
						if (item.tjluvbqCi4Z() != IJ1H8mXQTLF)
						{
							goto IL_048e;
						}
						goto IL_0425;
						IL_0468:
						if (skillSlot > 4)
						{
							goto IL_047e;
						}
						goto IL_0478;
						IL_0478:
						flag = false;
						goto IL_0484;
						IL_0484:
						flag2 = flag;
						goto IL_00d6;
						IL_00d6:
						if (!flag2)
						{
							goto IL_00ea;
						}
						goto IL_0405;
						IL_00ea:
						spiritState = o2eHLNOqpiL(CS_0024_003C_003E8__locals15.cSjuvqtQqlr);
						goto IL_0100;
						IL_0100:
						if (spiritState == null)
						{
							goto IL_0405;
						}
						goto IL_0113;
						IL_0113:
						if (spiritState.Id == 3277)
						{
							CS_0024_003C_003E8__locals15.ljkuvvF0AuV = spiritState.SkillIds[skillSlot - 1];
							num = CS_0024_003C_003E8__locals15.ljkuvvF0AuV;
							goto IL_0183;
						}
						goto IL_0405;
						IL_048e:
						return UBpH8W7CILs.Add(item);
						IL_0183:
						if (num - 3599 <= 1)
						{
							goto IL_0459;
						}
						goto IL_019f;
						IL_019f:
						flag2 = false;
						goto IL_01a5;
						IL_01a5:
						if (flag2)
						{
							goto IL_01b6;
						}
						goto IL_0462;
						IL_01b6:
						if (oZwH8qmdx7b.Contains((CS_0024_003C_003E8__locals15.cSjuvqtQqlr, skillSlot, CS_0024_003C_003E8__locals15.ljkuvvF0AuV, ppLeft)))
						{
							num3 = 33;
							goto IL_02c9;
						}
						UseRequest[] array = HiBH8lfKNxy.Where((UseRequest r) => r.Pet == CS_0024_003C_003E8__locals15.cSjuvqtQqlr && r.TeEuvHwIFyC() == CS_0024_003C_003E8__locals15.ljkuvvF0AuV && !CS_0024_003C_003E8__locals15.xjkuvBhui8k.BrOH8IaSxGN.Contains(r)).ToArray();
						if (array.Length == 1)
						{
							item = array[0];
							goto IL_0087;
						}
						goto IL_049f;
						IL_0087:
						BrOH8IaSxGN.Add(item);
						goto IL_0152;
						IL_02c9:
						int num4 = num3;
						while (true)
						{
							switch (num4)
							{
							case 11:
								break;
							case 13:
								goto IL_0087;
							case 4:
								goto IL_009d;
							case 10:
								goto IL_00d6;
							case 2:
								goto IL_00ea;
							case 23:
								goto IL_0100;
							case 9:
								goto IL_0113;
							case 15:
								goto IL_0152;
							case 8:
								goto IL_0183;
							case 26:
								goto IL_019f;
							case 21:
								goto IL_01a5;
							case 3:
								goto IL_01b6;
							case 1:
								goto IL_0248;
							case 1014:
								continue;
							case 6:
								goto IL_0405;
							case 14:
								goto IL_040e;
							case 20:
								goto IL_0425;
							case 19:
								goto IL_0459;
							case 33:
								goto IL_0462;
							case 22:
								goto IL_0468;
							case 0:
							case 7:
								goto IL_0478;
							default:
								goto IL_047e;
							case 5:
								goto IL_0484;
							case 18:
								goto IL_049f;
							case 17:
								goto IL_04a5;
							case 16:
								goto end_IL_006f;
							case 24:
								goto end_IL_04bb;
							case 25:
								goto end_IL_04c8;
							}
							break;
						}
						continue;
						IL_04a5:
						return false;
						IL_047e:
						flag = true;
						goto IL_0484;
						IL_0459:
						flag2 = true;
						goto IL_01a5;
						IL_009d:
						num2 = ((HAwH8jmxt2N == default(DateTime)) ? 1 : 0);
						goto IL_00bd;
						IL_0462:
						return false;
						IL_0405:
						return false;
						IL_049f:
						return false;
						IL_0152:
						oZwH8qmdx7b.Add((CS_0024_003C_003E8__locals15.cSjuvqtQqlr, skillSlot, CS_0024_003C_003E8__locals15.ljkuvvF0AuV, ppLeft));
						goto IL_0248;
						end_IL_006f:
						break;
					}
					continue;
					end_IL_04bb:
					break;
				}
				continue;
				end_IL_04c8:
				break;
			}
		}
	}

	private bool j5rHLAExjMu(Pet P_0, AttackResInfo P_1)
	{
		if (P_1.SkillType == 1 && !DhnH8vyITkw.Contains((P_0, P_1.SkillId)))
		{
			SpiritState spiritState = o2eHLNOqpiL(P_0);
			if (spiritState != null)
			{
				return UBpH8W7CILs.Contains(new UseRequest(P_0, spiritState.Id, IJ1H8mXQTLF, P_1.SkillId, bL6H8Bw3mib.GetValueOrDefault(P_0)));
			}
		}
		return false;
	}

	public void Begin()
	{
		cCFHLfHI4J6(LvRH8StCXDu.MyUin, (byte)LvRH8StCXDu.MyActiveIndex);
		cCFHLfHI4J6(LvRH8StCXDu.RivalUin, (byte)LvRH8StCXDu.RivalActiveIndex);
		NDAHL1FQovN();
		Y43H8ofhBt6();
	}

	private void NDAHL1FQovN()
	{
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(LvRH8StCXDu.MyUin, LvRH8StCXDu.MySpirits),
			(LvRH8StCXDu.RivalUin, LvRH8StCXDu.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				Pet key = new Pet(p_, (byte)item.Index);
				if (!uspH8rDi1ob.TryGetValue(key, out var value))
				{
					LureObservationState lureObservationState = (uspH8rDi1ob[key] = new LureObservationState());
					value = lureObservationState;
				}
				value.or8uqVqcpKA = item.Hp;
				value.esNuqlRyykj = item.MaxHp;
				value.cjJuqIigcUp = item.Guard.Active;
				if (!TWmH8DaCKqH.ContainsKey(key))
				{
					value.CwTuqqy0fiY = (int[])item.Stages.Clone();
				}
				if (value.NiQuqvgoNUx == null && item.PpKnown)
				{
					value.NiQuqvgoNUx = (byte[])item.Pps.Clone();
					value.o1SuqWf8asM = true;
				}
			}
		}
	}

	private void cCFHLfHI4J6(uint P_0, byte P_1)
	{
		CallbackScope60_0 CS_0024_003C_003E8__locals23 = new CallbackScope60_0();
		CS_0024_003C_003E8__locals23.si7uvZvoj9T = P_0;
		bool flag = !u1kHLRa0gIv(CS_0024_003C_003E8__locals23.si7uvZvoj9T);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = o2eHLNOqpiL(new Pet(CS_0024_003C_003E8__locals23.si7uvZvoj9T, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals23.zicuvUmyvHa = iBbH85nxWca.GetValueOrDefault(CS_0024_003C_003E8__locals23.si7uvZvoj9T);
		if (CS_0024_003C_003E8__locals23.zicuvUmyvHa == P_1)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals23.zicuvUmyvHa > 0)
		{
			Pet key = new Pet(CS_0024_003C_003E8__locals23.si7uvZvoj9T, CS_0024_003C_003E8__locals23.zicuvUmyvHa);
			bL6H8Bw3mib[key] = bL6H8Bw3mib.GetValueOrDefault(key) + 1;
		}
		Pet key2 = new Pet(CS_0024_003C_003E8__locals23.si7uvZvoj9T, P_1);
		bL6H8Bw3mib[key2] = bL6H8Bw3mib.GetValueOrDefault(key2) + 1;
		iBbH85nxWca[CS_0024_003C_003E8__locals23.si7uvZvoj9T] = P_1;
		if (CS_0024_003C_003E8__locals23.zicuvUmyvHa > 0)
		{
			MXEH8O98kBZ.Remove(new Pet(CS_0024_003C_003E8__locals23.si7uvZvoj9T, CS_0024_003C_003E8__locals23.zicuvUmyvHa));
		}
		if (CS_0024_003C_003E8__locals23.zicuvUmyvHa > 0 && IJ1H8mXQTLF != 0)
		{
			Pet[] array = new Pet[2]
			{
				new Pet(CS_0024_003C_003E8__locals23.si7uvZvoj9T, CS_0024_003C_003E8__locals23.zicuvUmyvHa),
				new Pet(CS_0024_003C_003E8__locals23.si7uvZvoj9T, P_1)
			};
			Pet[] array2 = array;
			foreach (Pet key3 in array2)
			{
				if (!faJH88n0fty.TryGetValue(key3, out var value) || value.Item2 < IJ1H8mXQTLF)
				{
					faJH88n0fty[key3] = (IJ1H8mXQTLF, IJ1H8mXQTLF);
				}
			}
		}
		(Pet, uint)[] array3 = W2TH8dIUHYG.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet == new Pet(CS_0024_003C_003E8__locals23.si7uvZvoj9T, CS_0024_003C_003E8__locals23.zicuvUmyvHa)).ToArray();
		foreach ((Pet, uint) key4 in array3)
		{
			W2TH8dIUHYG.Remove(key4);
		}
		if (CS_0024_003C_003E8__locals23.zicuvUmyvHa > 0)
		{
			kCpH836ubVK.Remove(new Pet(CS_0024_003C_003E8__locals23.si7uvZvoj9T, CS_0024_003C_003E8__locals23.zicuvUmyvHa));
		}
	}

	private void zMIHLzpjisV(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !u1kHLRa0gIv(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = o2eHLNOqpiL(new Pet(P_0, P_2));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (P_1 != P_2)
			{
				uint num = Math.Max(IJ1H8mXQTLF, LvRH8StCXDu.Round);
				XnuH8L4XSEg[new Pet(P_0, P_1)] = num + 1;
				Dictionary<Pet, (uint, uint)> dictionary = faJH88n0fty;
				Pet key = new Pet(P_0, P_1);
				(uint, uint) tuple = (faJH88n0fty[new Pet(P_0, P_2)] = (Math.Max(1u, num), num + 1));
				(uint, uint) value = tuple;
				dictionary[key] = value;
			}
			XnuH8L4XSEg.Remove(new Pet(P_0, P_2));
			cCFHLfHI4J6(P_0, P_2);
		}
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (!iBbH85nxWca.ContainsKey(change.Id))
		{
			iBbH85nxWca[change.Id] = change.OldIndex;
		}
		zMIHLzpjisV(change.Id, change.OldIndex, change.NewIndex);
		Y43H8ofhBt6();
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope63_0 CS_0024_003C_003E8__locals16 = new CallbackScope63_0();
		CS_0024_003C_003E8__locals16.P69uvw9XBwl = result;
		if (CS_0024_003C_003E8__locals16.P69uvw9XBwl.Round < IJ1H8mXQTLF || CS_0024_003C_003E8__locals16.P69uvw9XBwl.Round < LvRH8StCXDu.Round)
		{
			return;
		}
		if (iBbH85nxWca.Count == 0)
		{
			Begin();
		}
		if (IJ1H8mXQTLF != CS_0024_003C_003E8__locals16.P69uvw9XBwl.Round)
		{
			IJ1H8mXQTLF = CS_0024_003C_003E8__locals16.P69uvw9XBwl.Round;
			TWBH8YR4Mfv.Clear();
			ihBH84sFMC0.Clear();
			HEiH8eZRIBE.Clear();
			d4cH8ipUemQ.Clear();
			RVuH8F5NUYZ.Clear();
			BudH87fHtrY.Clear();
			zlQH8nqX5PD.Clear();
			JMyH8acHGoJ.Clear();
			a0aH8Vk1FiN.Clear();
			DhnH8vyITkw.Clear();
			Pet[] array = XnuH8L4XSEg.Where(delegate(KeyValuePair<Pet, uint> x)
			{
				KeyValuePair<Pet, uint> keyValuePair = x;
				return keyValuePair.Value < CS_0024_003C_003E8__locals16.P69uvw9XBwl.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> x)
			{
				KeyValuePair<Pet, uint> keyValuePair = x;
				return keyValuePair.Key;
			}).ToArray();
			foreach (Pet key in array)
			{
				XnuH8L4XSEg.Remove(key);
			}
			NDAHL1FQovN();
		}
		foreach (AttackResInfo item2 in CS_0024_003C_003E8__locals16.P69uvw9XBwl.Blocks.Select((FightBlock fightBlock) => fightBlock.Value).OfType<AttackResInfo>())
		{
			bool flag = !u1kHLRa0gIv(item2.OffenseId) || yPgHLka3Y7G(item2);
			if (!flag)
			{
				byte skillType = item2.SkillType;
				bool flag2 = ((skillType < 1 || skillType > 4) ? true : false);
				flag = flag2;
			}
			if (!flag && (item2.SkillType != 1 || TuvHLpejla9(item2)) && (item2.SkillType != 1 || !Pending(new Pet(item2.OffenseId, item2.OffenseIndex), item2.SkillId)))
			{
				TWBH8YR4Mfv.TryAdd(item2.OffenseId, item2);
			}
		}
		foreach (FightBlock block in CS_0024_003C_003E8__locals16.P69uvw9XBwl.Blocks)
		{
			AttackResInfo? attackResInfo;
			if (!(block.Value is BuffAffect buffAffect))
			{
				if ((attackResInfo = block.Value as AttackResInfo) is null || !u1kHLRa0gIv(attackResInfo.OffenseId) || !RVuH8F5NUYZ.Add(JsonSerializer.Serialize(attackResInfo)))
				{
					continue;
				}
				if (attackResInfo.SkillType == 5 || !BudH87fHtrY.Add(JsonSerializer.Serialize(new { attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillType, attackResInfo.SkillId, attackResInfo.DefenseId, attackResInfo.DefenseIndex })))
				{
					goto IL_04b4;
				}
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						zMIHLzpjisV(attackResInfo.OffenseId, attackResInfo.OffenseIndex, (byte)attackResInfo.SkillId);
						goto IL_047b;
					}
				}
				if (!XnuH8L4XSEg.ContainsKey(new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex)))
				{
					cCFHLfHI4J6(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				}
				goto IL_047b;
			}
			bHFH8PgcH6d(buffAffect.Id, buffAffect.Index, buffAffect.HpVar);
			BuffAffect other = buffAffect.Other;
			if (other != null)
			{
				bHFH8PgcH6d(other.Id, other.Index, other.HpVar);
			}
			continue;
			IL_0876:
			VF7H8K0QJX0(attackResInfo, cat);
			KoxH8Gh66n0(attackResInfo);
			continue;
			IL_047b:
			if (!XnuH8L4XSEg.ContainsKey(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
			{
				cCFHLfHI4J6(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
			}
			goto IL_04b4;
			IL_088a:
			int num2;
			bool flag3 = (byte)num2 != 0;
			if (flag3)
			{
				uint skillId2 = attackResInfo.SkillId;
				int num3;
				if (skillId2 - 3599 > 1)
				{
					if (cat != null)
					{
						CombatSkill? combatSkill = cat.Skill(attackResInfo.SkillId);
						num3 = ((combatSkill != null && combatSkill.DamageType == 3) ? 1 : 0);
					}
					else
					{
						num3 = 0;
					}
				}
				else
				{
					num3 = 1;
				}
				flag3 = (byte)num3 != 0;
			}
			Pet pet;
			if (flag3)
			{
				TWmH8DaCKqH[pet] = (IJ1H8mXQTLF, attackResInfo.SkillId);
			}
			bool flag4;
			bool flag5;
			if (flag4 && !flag5)
			{
				eeAH8y9y9BV(pet, attackResInfo);
			}
			if (flag4 && attackResInfo.SkillId == 3599)
			{
				W2TH8dIUHYG[(pet, attackResInfo.SkillId)] = (IJ1H8mXQTLF, IJ1H8mXQTLF + 2);
			}
			Pet pet2;
			if (flag4 && attackResInfo.SkillId == 3600)
			{
				(int, int)? tuple = nFHH8MS6QF3(pet2.NaluqYGhMq4(), pet2.rhMuqiaEr5y());
				if (tuple.HasValue && tuple.GetValueOrDefault().Item2 >= 3)
				{
					W2TH8dIUHYG[(pet, attackResInfo.SkillId)] = (IJ1H8mXQTLF, IJ1H8mXQTLF + 1);
				}
			}
			goto IL_0876;
			IL_04b4:
			pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
			int num4;
			if (attackResInfo.DefenseId == ADTHLQTkYGV(pet.NaluqYGhMq4()))
			{
				byte defenseIndex = attackResInfo.DefenseIndex;
				num4 = ((defenseIndex >= 1 && defenseIndex <= 6) ? 1 : 0);
			}
			else
			{
				num4 = 0;
			}
			bool flag6 = (byte)num4 != 0;
			Pet pet3 = ((!flag6) ? new Pet(ADTHLQTkYGV(pet.NaluqYGhMq4()), iBbH85nxWca.GetValueOrDefault(ADTHLQTkYGV(pet.NaluqYGhMq4()))) : new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex));
			pet2 = pet3;
			bool flag7 = attackResInfo.SkillType == 1 && vB8H8byVELm(pet, attackResInfo);
			bool flag8 = j5rHLAExjMu(pet, attackResInfo);
			flag3 = !yPgHLka3Y7G(attackResInfo);
			if (flag3)
			{
				byte skillType2 = attackResInfo.SkillType;
				bool flag9 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
				flag3 = flag9;
			}
			if (flag3 && (TuvHLpejla9(attackResInfo) || flag7 || flag8) && u1kHLRa0gIv(pet2.NaluqYGhMq4()))
			{
				byte b = pet2.rhMuqiaEr5y();
				if (b >= 1 && b <= 6 && (flag6 || zhpHL2buFPA(pet) != 0))
				{
					bool flag10 = Pending(pet, attackResInfo.SkillId);
					bool flag11 = (flag7 || flag8) && !DhnH8vyITkw.Contains((pet, attackResInfo.SkillId));
					AttackResInfo value;
					bool flag12 = TWBH8YR4Mfv.TryGetValue(attackResInfo.OffenseId, out value) && value.SkillType == attackResInfo.SkillType && value.OffenseIndex == attackResInfo.OffenseIndex && value.SkillId == attackResInfo.SkillId;
					flag4 = attackResInfo.SkillType == 1 && !DhnH8vyITkw.Contains((pet, attackResInfo.SkillId)) && !ihBH84sFMC0.Contains(pet.NaluqYGhMq4()) && (flag12 || flag11 || (flag10 && !TWBH8YR4Mfv.ContainsKey(pet.NaluqYGhMq4())));
					flag5 = attackResInfo.SkillType == 5 || !flag4 || (flag10 && !flag11);
					(Pet, uint, Pet) item = (pet, attackResInfo.SkillId, pet2);
					if (!HEiH8eZRIBE.Add(item) && (!flag4 || flag5 || d4cH8ipUemQ.Contains(item)))
					{
						goto IL_0876;
					}
					if (attackResInfo.SkillType == 1)
					{
						DhnH8vyITkw.Add((pet, attackResInfo.SkillId));
					}
					if (flag4 && !flag5)
					{
						ihBH84sFMC0.Add(pet.NaluqYGhMq4());
						d4cH8ipUemQ.Add(item);
					}
					Use(pet, pet2, attackResInfo, cat, flag4, flag5, flag6);
					if (flag4 && !flag5 && zhpHL2buFPA(pet) == 2)
					{
						SpiritState spiritState = o2eHLNOqpiL(pet);
						if (spiritState != null)
						{
							num2 = ((spiritState.SkillIds[0] == attackResInfo.SkillId) ? 1 : 0);
							goto IL_088a;
						}
					}
					num2 = 0;
					goto IL_088a;
				}
			}
			if (!yPgHLka3Y7G(attackResInfo))
			{
				byte skillType3 = attackResInfo.SkillType;
				if (skillType3 >= 1 && skillType3 <= 4 && attackResInfo.SkillType != 1)
				{
					ihBH84sFMC0.Add(pet.NaluqYGhMq4());
				}
			}
			goto IL_0876;
		}
		if (CS_0024_003C_003E8__locals16.P69uvw9XBwl.CombatResInfo != null && CS_0024_003C_003E8__locals16.P69uvw9XBwl.Spirit0Uid != CS_0024_003C_003E8__locals16.P69uvw9XBwl.Spirit1Uid && CS_0024_003C_003E8__locals16.P69uvw9XBwl.Blocks.Any(delegate(FightBlock fightBlock)
		{
			FightBlockKind kind = fightBlock.Kind;
			return (uint)kind <= 1u;
		}))
		{
			KWmH86k4vQC(CS_0024_003C_003E8__locals16.P69uvw9XBwl.Spirit0Uid, CS_0024_003C_003E8__locals16.P69uvw9XBwl.Spirit0Base);
			KWmH86k4vQC(CS_0024_003C_003E8__locals16.P69uvw9XBwl.Spirit1Uid, CS_0024_003C_003E8__locals16.P69uvw9XBwl.Spirit1Base);
		}
		Y43H8ofhBt6();
		trace?.Invoke($"spirit-lure round={IJ1H8mXQTLF} teams={Y9qH8c9DWlM.Count}");
	}

	private bool vB8H8byVELm(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope64_0 CS_0024_003C_003E8__locals5 = new CallbackScope64_0();
		CS_0024_003C_003E8__locals5.mqOuvXBcTAx = P_0;
		if (uspH8rDi1ob.TryGetValue(CS_0024_003C_003E8__locals5.mqOuvXBcTAx, out var value) && value.o1SuqWf8asM && value.NiQuqvgoNUx != null)
		{
			SpiritState spiritState = o2eHLNOqpiL(CS_0024_003C_003E8__locals5.mqOuvXBcTAx);
			if (spiritState != null)
			{
				int num = Array.IndexOf(spiritState.SkillIds, (ushort)P_1.SkillId);
				byte[] array = P_1.AttackAffects.LastOrDefault((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals5.mqOuvXBcTAx.NaluqYGhMq4() && af.Index == CS_0024_003C_003E8__locals5.mqOuvXBcTAx.rhMuqiaEr5y() && af.IsPp)?.PpVar;
				if (num >= 0 && num < value.NiQuqvgoNUx.Length && array != null && num < array.Length)
				{
					return array[num] < value.NiQuqvgoNUx[num];
				}
				return false;
			}
		}
		return false;
	}

	private void eeAH8y9y9BV(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope65_0 CS_0024_003C_003E8__locals4 = new CallbackScope65_0();
		CS_0024_003C_003E8__locals4.f4muvQqCHYV = P_0;
		if (uspH8rDi1ob.TryGetValue(CS_0024_003C_003E8__locals4.f4muvQqCHYV, out var value) && value.NiQuqvgoNUx != null && !P_1.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals4.f4muvQqCHYV.NaluqYGhMq4() && af.Index == CS_0024_003C_003E8__locals4.f4muvQqCHYV.rhMuqiaEr5y() && af.IsPp))
		{
			value.o1SuqWf8asM = false;
		}
	}

	private HashSet<int> dTWH8gK1ICb(Pet P_0, AttackResInfo P_1, CombatCatalog? cat, bool P_3)
	{
		int num = zhpHL2buFPA(P_0);
		if (num == 0 || !P_3)
		{
			return new HashSet<int> { 0 };
		}
		HashSet<int> hashSet = new HashSet<int> { 1 };
		uint skillId = P_1.SkillId;
		bool flag = skillId >= 3598 && skillId <= 3602;
		if (flag)
		{
			goto IL_00c3;
		}
		CombatSkill combatSkill = cat?.Skill(P_1.SkillId);
		bool flag2;
		if (combatSkill != null && combatSkill.PowerValue > 0)
		{
			int damageType = combatSkill.DamageType;
			if ((uint)(damageType - 1) <= 1u)
			{
				flag2 = true;
				goto IL_00ec;
			}
		}
		flag2 = false;
		goto IL_00ec;
		IL_00c3:
		bool flag3 = flag;
		if (num != 2 || !flag3)
		{
			hashSet.Add(0);
		}
		return hashSet;
		IL_00ec:
		flag = flag2;
		goto IL_00c3;
	}

	private HashSet<int> BGnH8HUaB7h(Pet P_0, AttackResInfo P_1, CombatCatalog? cat)
	{
		uint num = 0u;
		bool flag = false;
		bool? flag2 = null;
		bool? flag3 = null;
		int[] array = null;
		LureObservationState value = null;
		HashSet<int> hashSet = null;
		CombatSkill combatSkill = null;
		bool? flag4 = null;
		while (true)
		{
			int num2 = zhpHL2buFPA(P_0);
			while (true)
			{
				IL_0040:
				if (num2 != 0)
				{
					SpiritState spiritState = o2eHLNOqpiL(P_0);
					while (spiritState != null)
					{
						uint skillId = P_1.SkillId;
						if (skillId - 3599 > 1)
						{
							goto IL_05d9;
						}
						goto IL_05d0;
						IL_05d9:
						bool flag5 = false;
						goto IL_009e;
						IL_05d0:
						flag5 = true;
						goto IL_009e;
						IL_009e:
						while (true)
						{
							IL_009e_2:
							if (!flag5)
							{
								goto IL_00b2;
							}
							goto IL_0469;
							IL_0469:
							flag2 = true;
							goto IL_010f;
							IL_010f:
							flag3 = flag2;
							flag2 = flag3;
							goto IL_0118;
							IL_0118:
							flag5 = false;
							goto IL_011e;
							IL_011e:
							if (flag2 != flag5 && (spiritState.SkillIds[0] == P_1.SkillId || !spiritState.SkillIds.Contains((ushort)P_1.SkillId)))
							{
								if (flag3 == true)
								{
									goto IL_0549;
								}
								goto IL_023a;
							}
							goto IL_028b;
							IL_0106:
							bool? flag6;
							flag2 = flag6;
							goto IL_010f;
							IL_00fd:
							flag5 = flag;
							goto IL_0195;
							IL_00d6:
							flag = false;
							goto IL_00fd;
							IL_023a:
							int num3 = 0;
							goto IL_0240;
							IL_0240:
							flag5 = (byte)num3 != 0;
							goto IL_024b;
							IL_024b:
							if (!flag5)
							{
								goto IL_0195;
							}
							goto IL_025f;
							IL_025f:
							skillId = P_1.SkillId;
							goto IL_026a;
							IL_026a:
							int num4;
							if (skillId - 3599 <= 1)
							{
								num4 = 21;
								goto IL_02a0;
							}
							goto IL_00d6;
							IL_0195:
							if (flag5)
							{
								array = (int[])value.CwTuqqy0fiY.Clone();
								goto IL_01b9;
							}
							goto IL_0229;
							IL_02a0:
							int num5 = num4;
							while (true)
							{
								switch (num5)
								{
								case 7:
									break;
								case 19:
									goto IL_005f;
								case 27:
								case 36:
									goto IL_009e_2;
								case 31:
									goto IL_00b2;
								case 23:
									goto IL_00bc;
								default:
									goto IL_00d6;
								case 20:
									goto IL_00dd;
								case 34:
									goto IL_00e2;
								case 3:
								case 13:
									goto IL_00fd;
								case 2:
								case 46:
									goto IL_010f;
								case 10:
									goto IL_0118;
								case 30:
									goto IL_011e;
								case 22:
									goto IL_0195;
								case 14:
									goto IL_01b9;
								case 18:
									goto IL_0229;
								case 6:
									goto IL_024b;
								case 33:
									goto IL_025f;
								case 25:
									goto IL_026a;
								case 11:
									goto IL_028b;
								case 21:
									flag = true;
									goto IL_00fd;
								case 1027:
									continue;
								case 26:
									goto IL_0450;
								case 0:
									goto IL_0469;
								case 9:
									goto IL_0477;
								case 1:
									goto IL_0495;
								case 12:
									goto IL_04bb;
								case 24:
									goto IL_04cd;
								case 32:
									goto IL_04fd;
								case 39:
									goto IL_053f;
								case 38:
									goto IL_0549;
								case 16:
									goto IL_0569;
								case 37:
									goto IL_0585;
								case 35:
									goto IL_05b1;
								case 4:
									goto IL_05bb;
								case 15:
									goto IL_05d0;
								case 28:
									goto IL_05d9;
								case 5:
								case 29:
									goto end_IL_005f;
								case 8:
									goto end_IL_0040;
								}
								break;
							}
							break;
							IL_020c:
							if (num2 != 2)
							{
								goto IL_05a5;
							}
							goto IL_0450;
							IL_0549:
							if (spiritState.SkillIds[0] == P_1.SkillId)
							{
								goto IL_0569;
							}
							goto IL_023a;
							IL_0569:
							num3 = (uspH8rDi1ob.TryGetValue(P_0, out value) ? 1 : 0);
							goto IL_0240;
							IL_0450:
							if (!flag3.HasValue)
							{
								goto IL_05a5;
							}
							goto IL_0495;
							IL_0495:
							if (spiritState.SkillIds[0] != P_1.SkillId)
							{
								goto IL_05a5;
							}
							goto IL_053f;
							IL_01b9:
							if (!P_1.IsMiss && P_1.SkillId == 3600 && !JMyH8acHGoJ.Contains(P_0))
							{
								array[0] = Math.Clamp(array[0] + 1, -6, 6);
							}
							goto IL_04fd;
							IL_00b2:
							num = P_1.SkillId;
							goto IL_00bc;
							IL_00bc:
							if (num == 3598)
							{
								goto IL_00dd;
							}
							goto IL_0585;
							IL_00dd:
							flag = true;
							goto IL_00e2;
							IL_0585:
							if (num - 3601 <= 1)
							{
								num4 = 20;
								goto IL_02a0;
							}
							goto IL_05bb;
							IL_05a5:
							hashSet.Add(0);
							goto IL_053f;
							IL_05bb:
							flag = false;
							goto IL_00e2;
							IL_00e2:
							if (!flag)
							{
								goto IL_0477;
							}
							flag6 = false;
							goto IL_0106;
							IL_0477:
							if (cat == null)
							{
								goto IL_04bb;
							}
							object obj = cat.Skill(P_1.SkillId);
							goto IL_04c1;
							IL_04bb:
							obj = null;
							goto IL_04c1;
							IL_028b:
							return new HashSet<int> { 0 };
							IL_04c1:
							combatSkill = (CombatSkill)obj;
							goto IL_04cd;
							IL_04cd:
							if (combatSkill != null)
							{
								flag6 = combatSkill.DamageType == 3;
								goto IL_0106;
							}
							flag4 = null;
							goto IL_05b1;
							IL_053f:
							return hashSet;
							IL_0229:
							hashSet = Enumerable.Range(1, 6).ToHashSet();
							goto IL_020c;
							IL_05b1:
							flag6 = flag4;
							goto IL_0106;
							IL_04fd:
							hashSet = new HashSet<int> { Math.Min(6, 1 + array.Sum((int v) => Math.Abs(v))) };
							goto IL_020c;
						}
						goto IL_0040;
						end_IL_005f:
						break;
						IL_005f:;
					}
				}
				return new HashSet<int> { 0 };
				end_IL_0040:
				break;
			}
		}
	}

	private void Use(Pet caster, Pet target, AttackResInfo a, CombatCatalog? cat, bool fresh, bool continued, bool enemyTarget)
	{
		CallbackScope68_0 CS_0024_003C_003E8__locals14 = new CallbackScope68_0();
		bool flag = !fresh;
		if (!flag)
		{
			bool flag2 = zhpHL2buFPA(caster) == 0;
			if (flag2)
			{
				uint skillId = a.SkillId;
				bool flag3 = skillId - 3599 <= 3;
				flag2 = !flag3;
			}
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		bool flag4 = !a.IsMiss && enemyTarget;
		if (flag4 && !continued && a.SkillId == 3598)
		{
			MXEH8O98kBZ[caster] = IJ1H8mXQTLF + 5;
		}
		HashSet<int> hashSet = dTWH8gK1ICb(caster, a, cat, enemyTarget);
		HashSet<int> hashSet2 = BGnH8HUaB7h(caster, a, cat);
		object obj = ((!flag4 || a.SkillId != 3602) ? new HashSet<int> { 0 } : IAiH8EltVkN(caster, target, a));
		HashSet<int> hashSet3 = (HashSet<int>)obj;
		LureObservationState value;
		int num = (uspH8rDi1ob.TryGetValue(target, out value) ? value.CwTuqqy0fiY.Sum((int x) => Math.Max(0, x)) : 0);
		HashSet<Allocation> hashSet4 = Y3NHL9HIM6w(target.NaluqYGhMq4());
		HashSet<Allocation> hashSet5 = ((!continued) ? new HashSet<Allocation>() : new HashSet<Allocation>(hashSet4));
		HashSet<Allocation> hashSet6 = hashSet5;
		CS_0024_003C_003E8__locals14.Qhfuv9bvoj0 = target.rhMuqiaEr5y();
		bool flag5 = true;
		HashSet<int> hashSet7 = new HashSet<int>();
		foreach (Allocation item in hashSet4)
		{
			foreach (int item2 in hashSet)
			{
				int num2 = item.Ql7uqjflY7Z(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0);
				Allocation allocation = ((!flag4 || a.SkillId != 3601) ? item : item.ubnuqZdgfgX(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0, num2 / 2));
				Allocation allocation2 = allocation;
				bool flag6 = flag4 && a.SkillId == 3599;
				if (!flag6)
				{
					allocation2 = allocation2.tYXuqU1QlIG(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0, item2);
				}
				if (flag4 && a.SkillId == 3599)
				{
					if (num2 >= 3)
					{
						hashSet7.Add(Math.Min(70, 25 + 15 * (num2 - 3)));
					}
					else
					{
						flag5 = false;
					}
				}
				if (flag4 && a.SkillId == 3599 && num2 >= 3)
				{
					allocation2 = allocation2.ubnuqZdgfgX(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0, Math.Min(Math.Max(0, allocation2.Ql7uqjflY7Z(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0) - 1), (int)Math.Ceiling(1.5 * (double)num)));
				}
				flag = flag4;
				if (flag)
				{
					uint skillId2 = a.SkillId;
					bool flag7 = skillId2 - 3599 <= 1;
					flag = flag7;
				}
				if (flag)
				{
					allocation2 = allocation2.E9ouqmmKtkm(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0);
				}
				if (flag6)
				{
					allocation2 = allocation2.tYXuqU1QlIG(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0, item2);
				}
				foreach (int item3 in hashSet3)
				{
					foreach (int item4 in hashSet2)
					{
						hashSet6.Add(allocation2.tYXuqU1QlIG(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0, item3 + item4));
					}
				}
			}
		}
		int num3 = ((flag4 && a.SkillId == 3599) ? 1 : 0);
		if ((num3 & (flag5 ? 1 : 0)) != 0 && hashSet7.Count == 1)
		{
			kCpH836ubVK[target] = hashSet7.First();
		}
		int num4 = ((hashSet6.Count > 1 && !continued) ? 1 : 0);
		if ((num4 & (flag4 ? 1 : 0)) != 0 && zhpHL2buFPA(caster) == 2)
		{
			int? num5 = zDHH80Dk1Yy(caster, target, a);
			if (num5.HasValue)
			{
				CS_0024_003C_003E8__locals14.qIkuvkM6cCv = num5.GetValueOrDefault();
				if (hashSet6.Any((Allocation team) => team.Ql7uqjflY7Z(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0) == CS_0024_003C_003E8__locals14.qIkuvkM6cCv))
				{
					hashSet6.RemoveWhere((Allocation team) => team.Ql7uqjflY7Z(CS_0024_003C_003E8__locals14.Qhfuv9bvoj0) != CS_0024_003C_003E8__locals14.qIkuvkM6cCv);
				}
			}
		}
		Y9qH8c9DWlM[target.NaluqYGhMq4()] = hashSet6;
	}

	private static int? zDHH80Dk1Yy(Pet P_0, Pet P_1, AttackResInfo P_2)
	{
		CallbackScope69_0 CS_0024_003C_003E8__locals19 = new CallbackScope69_0();
		CS_0024_003C_003E8__locals19.VXpuvAov69W = P_1;
		CS_0024_003C_003E8__locals19.Q77uv1mJPJ3 = P_0;
		uint skillId = P_2.SkillId;
		if (skillId < 3598 || skillId > 3602)
		{
			return null;
		}
		CS_0024_003C_003E8__locals19.A2iuvfQ6eDU = P_2.AttackAffects.LastOrDefault((AttackAffect f) => f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0));
		if (CS_0024_003C_003E8__locals19.A2iuvfQ6eDU != null && !CS_0024_003C_003E8__locals19.A2iuvfQ6eDU.IsPp && CS_0024_003C_003E8__locals19.A2iuvfQ6eDU.RestrainType == 0)
		{
			HpVar hpVar = CS_0024_003C_003E8__locals19.A2iuvfQ6eDU.HpVar;
			if ((object)hpVar != null && hpVar.HitTimes == 1)
			{
				short hpV = hpVar.HpV;
				if (hpV >= 1 && hpV <= 6 && hpVar.HpLeft > 0 && CS_0024_003C_003E8__locals19.A2iuvfQ6eDU.Id == CS_0024_003C_003E8__locals19.Q77uv1mJPJ3.NaluqYGhMq4() && CS_0024_003C_003E8__locals19.A2iuvfQ6eDU.Index == CS_0024_003C_003E8__locals19.Q77uv1mJPJ3.rhMuqiaEr5y())
				{
					if (!P_2.AttackAffects.Any(delegate(AttackAffect f)
					{
						if (f.Id == CS_0024_003C_003E8__locals19.VXpuvAov69W.NaluqYGhMq4() && f.Index == CS_0024_003C_003E8__locals19.VXpuvAov69W.rhMuqiaEr5y())
						{
							HpVar hpVar2 = f.HpVar;
							if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
							{
								return hpVar2.HpV < 0;
							}
							return false;
						}
						return false;
					}))
					{
						return null;
					}
					skillId = P_2.SkillId;
					if ((skillId != 3598 && skillId != 3602) || P_2.AttackAffects.Any(delegate(AttackAffect f)
					{
						if (f.Id == CS_0024_003C_003E8__locals19.Q77uv1mJPJ3.NaluqYGhMq4() && f.Index == CS_0024_003C_003E8__locals19.Q77uv1mJPJ3.rhMuqiaEr5y())
						{
							HpVar hpVar2 = f.HpVar;
							if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
							{
								return hpVar2.HpV < 0;
							}
							return false;
						}
						return false;
					}))
					{
						if (P_2.SkillId == 3599 && !P_2.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f != CS_0024_003C_003E8__locals19.A2iuvfQ6eDU && f.Id == CS_0024_003C_003E8__locals19.Q77uv1mJPJ3.NaluqYGhMq4() && f.Index == CS_0024_003C_003E8__locals19.Q77uv1mJPJ3.rhMuqiaEr5y())
							{
								HpVar hpVar2 = f.HpVar;
								if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
								{
									return hpVar2.HpV > 0;
								}
								return false;
							}
							return false;
						}))
						{
							return null;
						}
						return CS_0024_003C_003E8__locals19.A2iuvfQ6eDU.HpVar.HpV;
					}
					return null;
				}
			}
		}
		return null;
	}

	private HashSet<int> IAiH8EltVkN(Pet P_0, Pet P_1, AttackResInfo P_2)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (uspH8rDi1ob.TryGetValue(P_0, out var value) && uspH8rDi1ob.TryGetValue(P_1, out var value2) && value.esNuqlRyykj > 0 && value2.esNuqlRyykj > 0)
		{
			int num = value.or8uqVqcpKA;
			int num2 = value2.or8uqVqcpKA;
			hashSet.Add((num <= num2) ? 1 : 0);
			foreach (AttackAffect attackAffect in P_2.AttackAffects)
			{
				bool flag = attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0);
				if (attackAffect.Id == P_0.NaluqYGhMq4())
				{
					if (attackAffect.Index == P_0.rhMuqiaEr5y() && flag)
					{
						num = attackAffect.HpVar.HpLeft;
					}
					if (attackAffect.HasAllHp && attackAffect.AllSpiritsHp.Count >= P_0.rhMuqiaEr5y())
					{
						num = attackAffect.AllSpiritsHp[P_0.rhMuqiaEr5y() - 1];
					}
				}
				if (attackAffect.Id == P_1.NaluqYGhMq4())
				{
					if (attackAffect.Index == P_1.rhMuqiaEr5y() && flag)
					{
						num2 = attackAffect.HpVar.HpLeft;
					}
					if (attackAffect.HasAllHp && attackAffect.AllSpiritsHp.Count >= P_1.rhMuqiaEr5y())
					{
						num2 = attackAffect.AllSpiritsHp[P_1.rhMuqiaEr5y() - 1];
					}
				}
				hashSet.Add((num <= num2) ? 1 : 0);
			}
			return hashSet;
		}
		return new HashSet<int> { 0, 1 };
	}

	private static int NVTH8u1B7K6(Pet P_0, AttackResInfo P_1, int P_2)
	{
		CallbackScope71_0 CS_0024_003C_003E8__locals6 = new CallbackScope71_0();
		CS_0024_003C_003E8__locals6.BgsuBbNK8hg = P_0;
		foreach (AttackAffect item in P_1.AttackAffects.Where((AttackAffect x) => x.Id == CS_0024_003C_003E8__locals6.BgsuBbNK8hg.NaluqYGhMq4()))
		{
			if (item.Index == CS_0024_003C_003E8__locals6.BgsuBbNK8hg.rhMuqiaEr5y() && (item.HpVar.HitTimes > 0 || (!item.IsPp && item.HpVar.HpV != 0)))
			{
				P_2 = item.HpVar.HpLeft;
			}
			if (item.HasAllHp && CS_0024_003C_003E8__locals6.BgsuBbNK8hg.rhMuqiaEr5y() > 0 && item.AllSpiritsHp.Count >= CS_0024_003C_003E8__locals6.BgsuBbNK8hg.rhMuqiaEr5y())
			{
				P_2 = item.AllSpiritsHp[CS_0024_003C_003E8__locals6.BgsuBbNK8hg.rhMuqiaEr5y() - 1];
			}
		}
		return P_2;
	}

	private void VF7H8K0QJX0(AttackResInfo P_0, CombatCatalog? cat)
	{
		CallbackScope72_0 CS_0024_003C_003E8__locals47 = new CallbackScope72_0();
		CS_0024_003C_003E8__locals47.QYhuBPWAi5C = this;
		CS_0024_003C_003E8__locals47.emxuBGEe6jh = P_0;
		CS_0024_003C_003E8__locals47.tLAuBKuqgjp = new Pet(CS_0024_003C_003E8__locals47.emxuBGEe6jh.DefenseId, CS_0024_003C_003E8__locals47.emxuBGEe6jh.DefenseIndex);
		bool flag = yPgHLka3Y7G(CS_0024_003C_003E8__locals47.emxuBGEe6jh) || CS_0024_003C_003E8__locals47.emxuBGEe6jh.IsMiss;
		byte skillType;
		if (!flag)
		{
			skillType = CS_0024_003C_003E8__locals47.emxuBGEe6jh.SkillType;
			bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
			flag = !flag2;
		}
		if (flag || CS_0024_003C_003E8__locals47.emxuBGEe6jh.AttackAffects.Count == 0 || !u1kHLRa0gIv(CS_0024_003C_003E8__locals47.tLAuBKuqgjp.NaluqYGhMq4()) || CS_0024_003C_003E8__locals47.emxuBGEe6jh.OffenseId != ADTHLQTkYGV(CS_0024_003C_003E8__locals47.tLAuBKuqgjp.NaluqYGhMq4()) || iBbH85nxWca.GetValueOrDefault(CS_0024_003C_003E8__locals47.tLAuBKuqgjp.NaluqYGhMq4()) != CS_0024_003C_003E8__locals47.tLAuBKuqgjp.rhMuqiaEr5y() || zhpHL2buFPA(CS_0024_003C_003E8__locals47.tLAuBKuqgjp) == 0 || !uspH8rDi1ob.TryGetValue(CS_0024_003C_003E8__locals47.tLAuBKuqgjp, out var value) || NVTH8u1B7K6(CS_0024_003C_003E8__locals47.tLAuBKuqgjp, CS_0024_003C_003E8__locals47.emxuBGEe6jh, value.or8uqVqcpKA) <= 0 || value.cjJuqIigcUp || MXEH8O98kBZ.GetValueOrDefault(CS_0024_003C_003E8__locals47.tLAuBKuqgjp) >= IJ1H8mXQTLF || (faJH88n0fty.TryGetValue(CS_0024_003C_003E8__locals47.tLAuBKuqgjp, out var value2) && IJ1H8mXQTLF >= value2.Item1 && IJ1H8mXQTLF <= value2.Item2))
		{
			return;
		}
		uint skillId = CS_0024_003C_003E8__locals47.emxuBGEe6jh.SkillId;
		bool? flag3;
		if (skillId - 3599 <= 3)
		{
			flag3 = true;
		}
		else
		{
			object obj = cat?.Skill(CS_0024_003C_003E8__locals47.emxuBGEe6jh.SkillId)?.Description;
			string text = (string)obj;
			flag3 = ((text == null) ? ((bool?)null) : new bool?(Regex.IsMatch(text, "(?:恐惧|冰冻|诅咒|混乱|迷惑|束缚|麻醉|睡眠|寄生|烧伤)对手|使对手(?:进入)?(?:剧毒|中毒)")));
		}
		if (flag3 == false)
		{
			return;
		}
		Pet[] array = (from i in new int[2]
			{
				CS_0024_003C_003E8__locals47.tLAuBKuqgjp.rhMuqiaEr5y() - 1,
				CS_0024_003C_003E8__locals47.tLAuBKuqgjp.rhMuqiaEr5y() + 1
			}
			where i >= 1 && i <= 6
			select new Pet(CS_0024_003C_003E8__locals47.tLAuBKuqgjp.NaluqYGhMq4(), (byte)i) into p
			where CS_0024_003C_003E8__locals47.QYhuBPWAi5C.uspH8rDi1ob.TryGetValue(p, out var value3) && value3.or8uqVqcpKA > 0
			select p).ToArray();
		if (array.Length == 0)
		{
			return;
		}
		bool flag4 = array.Any((Pet p) => NVTH8u1B7K6(p, CS_0024_003C_003E8__locals47.emxuBGEe6jh, CS_0024_003C_003E8__locals47.QYhuBPWAi5C.uspH8rDi1ob[p].or8uqVqcpKA) == 0);
		CS_0024_003C_003E8__locals47.D13uB6d5HRJ = uspH8rDi1ob.ToDictionary((KeyValuePair<Pet, LureObservationState> p) => p.Key, (KeyValuePair<Pet, LureObservationState> p) => p.Value.or8uqVqcpKA);
		foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals47.emxuBGEe6jh.AttackAffects)
		{
			Pet pet = new Pet(attackAffect.Id, attackAffect.Index);
			if (array.Contains(pet) && (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0)) && CS_0024_003C_003E8__locals47.D13uB6d5HRJ.GetValueOrDefault(pet) > 0 && CS_0024_003C_003E8__locals47.D13uB6d5HRJ.GetValueOrDefault(CS_0024_003C_003E8__locals47.tLAuBKuqgjp) > 0 && attackAffect.HpVar.HpLeft == 0 && uspH8rDi1ob[pet].esNuqlRyykj >= 2 && attackAffect.HpVar.HpV < 0 && attackAffect.HpVar.HpV == -(uspH8rDi1ob[pet].esNuqlRyykj / 2) && CS_0024_003C_003E8__locals47.D13uB6d5HRJ[pet] == array.Max((Pet m) => CS_0024_003C_003E8__locals47.D13uB6d5HRJ.GetValueOrDefault(m)))
			{
				flag4 = true;
			}
			if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
			{
				CS_0024_003C_003E8__locals47.D13uB6d5HRJ[pet] = attackAffect.HpVar.HpLeft;
			}
			if (attackAffect.HasAllHp)
			{
				for (int num = 0; num < attackAffect.AllSpiritsHp.Count && num < 6; num++)
				{
					CS_0024_003C_003E8__locals47.D13uB6d5HRJ[new Pet(attackAffect.Id, (byte)(num + 1))] = attackAffect.AllSpiritsHp[num];
				}
			}
		}
		if (!flag4)
		{
			return;
		}
		CS_0024_003C_003E8__locals47.CdduBoHwocx = new Pet(CS_0024_003C_003E8__locals47.emxuBGEe6jh.OffenseId, iBbH85nxWca.GetValueOrDefault(CS_0024_003C_003E8__locals47.emxuBGEe6jh.OffenseId));
		skillType = CS_0024_003C_003E8__locals47.CdduBoHwocx.rhMuqiaEr5y();
		flag = ((skillType < 1 || skillType > 6) ? true : false);
		if (!flag && a0aH8Vk1FiN.Add((CS_0024_003C_003E8__locals47.tLAuBKuqgjp, CS_0024_003C_003E8__locals47.emxuBGEe6jh.SkillId, CS_0024_003C_003E8__locals47.CdduBoHwocx)))
		{
			HashSet<Allocation> hashSet = Y3NHL9HIM6w(CS_0024_003C_003E8__locals47.CdduBoHwocx.NaluqYGhMq4());
			Y9qH8c9DWlM[CS_0024_003C_003E8__locals47.CdduBoHwocx.NaluqYGhMq4()] = hashSet.Concat(hashSet.Select((Allocation team) => team.tYXuqU1QlIG(CS_0024_003C_003E8__locals47.CdduBoHwocx.rhMuqiaEr5y(), 2))).ToHashSet();
		}
	}

	private void bHFH8PgcH6d(uint P_0, byte P_1, HpVar P_2)
	{
		Pet pet = new Pet(P_0, P_1);
		if (uspH8rDi1ob.TryGetValue(pet, out var value) && (P_2.HitTimes > 0 || P_2.HpV != 0))
		{
			if (P_2.HpLeft < value.or8uqVqcpKA)
			{
				JMyH8acHGoJ.Add(pet);
			}
			value.or8uqVqcpKA = P_2.HpLeft;
		}
	}

	private void KoxH8Gh66n0(AttackResInfo P_0)
	{
		using (List<AttackAffect>.Enumerator enumerator = P_0.AttackAffects.GetEnumerator())
		{
			int[] array = null;
			int num = 0;
			LureObservationState value = null;
			int num2 = 0;
			while (enumerator.MoveNext())
			{
				while (true)
				{
					IL_0029:
					AttackAffect current = enumerator.Current;
					if (!u1kHLRa0gIv(current.Id))
					{
						break;
					}
					LureObservationState value2;
					while (uspH8rDi1ob.TryGetValue(new Pet(current.Id, current.Index), out value2))
					{
						if (current.IsPp)
						{
							value2.NiQuqvgoNUx = (byte[])current.PpVar.Clone();
							value2.o1SuqWf8asM = true;
						}
						while (zlQH8nqX5PD.Add(JsonSerializer.Serialize(new
						{
							P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId, current.Id, current.Index, current.IsPp, current.HpVar, current.ProVars, current.HasAllHp,
							current.AllSpiritsHp
						})))
						{
							if (current.HpVar.HitTimes <= 0)
							{
								if (current.IsPp)
								{
									goto IL_00bd;
								}
								goto IL_0423;
							}
							goto IL_03e4;
							IL_00bd:
							array = new int[8]
							{
								current.ProVars.Pa,
								current.ProVars.Pd,
								current.ProVars.Ma,
								current.ProVars.Md,
								current.ProVars.Ve,
								current.ProVars.Sp,
								current.ProVars.Dp,
								current.ProVars.Crit
							};
							int num3 = 24;
							goto IL_0144;
							IL_0144:
							int num4 = num3;
							while (true)
							{
								switch (num4)
								{
								case 1:
									break;
								case 34:
									goto IL_00bd;
								case 2:
									JMyH8acHGoJ.Add(new Pet(current.Id, (byte)(num + 1)));
									goto case 16;
								case 16:
								case 19:
									value.or8uqVqcpKA = current.AllSpiritsHp[num];
									goto case 17;
								default:
									if (P_0.SkillId == 1750)
									{
										goto case 10;
									}
									goto case 15;
								case 24:
									num2 = 0;
									goto case 9;
								case 23:
									if (num >= 6)
									{
										goto end_IL_0464;
									}
									goto case 6;
								case 10:
									if (P_0.MyIntensify != byte.MaxValue || P_0.OtherIntensify != byte.MaxValue || current.ProVars.Crit != 2)
									{
										goto case 15;
									}
									goto case 8;
								case 11:
									num2++;
									goto case 9;
								case 14:
								case 20:
									if (num >= current.AllSpiritsHp.Count)
									{
										goto end_IL_0464;
									}
									goto case 23;
								case 15:
									if (!current.HasAllHp)
									{
										goto end_IL_0464;
									}
									goto case 21;
								case 8:
									value2.CwTuqqy0fiY[7] = 0;
									goto case 15;
								case 7:
									if (current.AllSpiritsHp[num] < value.or8uqVqcpKA)
									{
										goto case 2;
									}
									goto case 16;
								case 17:
									num++;
									goto case 14;
								case 21:
									num = 0;
									goto case 14;
								case 9:
									if (num2 < array.Length)
									{
										value2.CwTuqqy0fiY[num2] = Math.Clamp(value2.CwTuqqy0fiY[num2] + array[num2], -6, 6);
										goto case 11;
									}
									goto default;
								case 6:
								case 25:
									if (uspH8rDi1ob.TryGetValue(new Pet(current.Id, (byte)(num + 1)), out value))
									{
										goto case 7;
									}
									goto case 17;
								case 1014:
									continue;
								case 18:
									goto IL_03e4;
								case 13:
									goto IL_0423;
								case 26:
									goto IL_0445;
								case 12:
								case 22:
									goto IL_0464;
								case 5:
									goto IL_04d1;
								case 0:
								case 3:
									goto end_IL_0464;
								}
								break;
							}
							goto IL_0029;
							IL_03e4:
							if (current.HpVar.HpLeft < value2.or8uqVqcpKA)
							{
								JMyH8acHGoJ.Add(new Pet(current.Id, current.Index));
							}
							goto IL_0445;
							IL_0423:
							if (current.HpVar.HpV == 0)
							{
								num3 = 34;
								goto IL_0144;
							}
							goto IL_03e4;
							IL_0445:
							value2.or8uqVqcpKA = current.HpVar.HpLeft;
							goto IL_00bd;
							end_IL_0464:
							break;
							IL_0464:;
						}
						break;
						IL_04d1:;
					}
					break;
				}
			}
		}
		Pet key = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		if (TWmH8DaCKqH.TryGetValue(key, out var value3) && value3.Item1 == IJ1H8mXQTLF && value3.Item2 == P_0.SkillId && eT8H8JkBk8M.GetValueOrDefault(key) != IJ1H8mXQTLF && uspH8rDi1ob.TryGetValue(key, out var value4))
		{
			Array.Clear(value4.CwTuqqy0fiY);
		}
	}

	private void KWmH86k4vQC(uint P_0, SpiritProps8 P_1)
	{
		Pet key = new Pet(P_0, iBbH85nxWca.GetValueOrDefault(P_0));
		if (uspH8rDi1ob.TryGetValue(key, out var value))
		{
			value.CwTuqqy0fiY = new int[8]
			{
				P_1.Pa,
				P_1.Pd,
				P_1.Ma,
				P_1.Md,
				P_1.Ve,
				P_1.Sp,
				P_1.Dp,
				(P_1.Crit > 1) ? 2 : 0
			};
			for (int i = 0; i < value.CwTuqqy0fiY.Length; i++)
			{
				value.CwTuqqy0fiY[i] = Math.Clamp(value.CwTuqqy0fiY[i], -6, 6);
			}
			eT8H8JkBk8M[key] = IJ1H8mXQTLF;
		}
	}

	private void Y43H8ofhBt6()
	{
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(LvRH8StCXDu.MyUin, LvRH8StCXDu.MySpirits),
			(LvRH8StCXDu.RivalUin, LvRH8StCXDu.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				(int, int)? tuple3 = nFHH8MS6QF3(p_, (byte)item.Index);
				if (tuple3.HasValue)
				{
					(int, int) valueOrDefault = tuple3.GetValueOrDefault();
					if (valueOrDefault.Item1 > 0)
					{
						string text = ((valueOrDefault.Item1 == valueOrDefault.Item2) ? valueOrDefault.Item1.ToString() : null);
						string text2 = ((text == null) ? "灵引" : ("灵引 " + text + "层"));
						item.TalentDisplayMarks["spirit_lure"] = new TalentDisplayMark("spirit_lure", text2, text, HoverOnly: false, text2);
						if (!kCpH836ubVK.TryGetValue(new Pet(p_, (byte)item.Index), out var value))
						{
							item.TalentDisplayMarks.Remove("spirit_lure/vulnerable");
							continue;
						}
						item.TalentDisplayMarks["spirit_lure/vulnerable"] = new TalentDisplayMark("time_departure", $"暗殒灭 · 威力易伤（目标换下清除）\n对手灵引≥3层时，令其受到的威力伤害提升{value}%（25%+15%×（灵引层数-3），灵引6层时最高70%）。", null, HoverOnly: false, $"威力易伤{value}%");
						continue;
					}
				}
				item.TalentDisplayMarks.Remove("spirit_lure");
				item.TalentDisplayMarks.Remove("spirit_lure/vulnerable");
			}
		}
	}

	internal (int, int)? nFHH8MS6QF3(uint P_0, byte P_1)
	{
		if (P_1 < 1 || P_1 > 6 || false || !Y9qH8c9DWlM.TryGetValue(P_0, out var value))
		{
			return null;
		}
		int num = 6;
		int num2 = 0;
		foreach (Allocation item in value)
		{
			int val = item.Ql7uqjflY7Z(P_1);
			num = Math.Min(num, val);
			num2 = Math.Max(num2, val);
		}
		if (num2 != 0)
		{
			return (num, num2);
		}
		return null;
	}

	static SpiritLureMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		r4LH8xXF2wF = new HashSet<Allocation> { default(Allocation) };
	}
}
