using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class YoulingMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint COqK0FJXH9S = P_0;

		[CompilerGenerated]
		private byte aqgK07imMAY = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint nbmK0JSQgay()
		{
			return COqK0FJXH9S;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tkCK0dE8XWk(uint P_0)
		{
			COqK0FJXH9S = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte qYIK043Mf40()
		{
			return aqgK07imMAY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void goQK0eJ8et4(byte P_0)
		{
			aqgK07imMAY = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (YZsK0OAucfv(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool YZsK0OAucfv(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(nbmK0JSQgay().ToString());
			P_0.Append(", Index = ");
			P_0.Append(qYIK043Mf40().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(COqK0FJXH9S) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(aqgK07imMAY);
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
			if (EqualityComparer<uint>.Default.Equals(COqK0FJXH9S, P_0.COqK0FJXH9S))
			{
				return EqualityComparer<byte>.Default.Equals(aqgK07imMAY, P_0.aqgK07imMAY);
			}
			return false;
		}

		[CompilerGenerated]
		public void elGK0DTgaRF(out uint P_0, out byte P_1)
		{
			P_0 = nbmK0JSQgay();
			P_1 = qYIK043Mf40();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Resource(int P_0, ushort P_1) : IEquatable<Resource>
	{
		[CompilerGenerated]
		private int s3qK0B9BIR5 = P_0;

		[CompilerGenerated]
		private ushort sXYK0jawtgm = P_1;

		[SpecialName]
		[CompilerGenerated]
		public int km6K0VIXbep()
		{
			return s3qK0B9BIR5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void aL3K0lfaaQ0(int P_0)
		{
			s3qK0B9BIR5 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort M8OK0WPfeUb()
		{
			return sXYK0jawtgm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void yvEK0qbYACR(ushort P_0)
		{
			sXYK0jawtgm = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Resource");
			stringBuilder.Append(" { ");
			if (IWBK0aLpQUA(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool IWBK0aLpQUA(StringBuilder P_0)
		{
			P_0.Append("Count = ");
			P_0.Append(km6K0VIXbep().ToString());
			P_0.Append(", Immune = ");
			P_0.Append(M8OK0WPfeUb().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Resource P_0, Resource P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Resource P_0, Resource P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(s3qK0B9BIR5) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(sXYK0jawtgm);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Resource)
			{
				return Equals((Resource)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Resource P_0)
		{
			if (EqualityComparer<int>.Default.Equals(s3qK0B9BIR5, P_0.s3qK0B9BIR5))
			{
				return EqualityComparer<ushort>.Default.Equals(sXYK0jawtgm, P_0.sXYK0jawtgm);
			}
			return false;
		}

		[CompilerGenerated]
		public void e7cK03rgrdY(out int P_0, out ushort P_1)
		{
			P_0 = km6K0VIXbep();
			P_1 = M8OK0WPfeUb();
		}

		static Resource()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class YoulingCandidateState
	{
		public HashSet<Resource> KSIK0UsDJMy;

		public byte dtZK0mfTNIh;

		public byte qt1K0tZkrta;

		public byte o4KK0w4Bwxp;

		public byte y8NK0CxmIPb;

		public byte voDK0hsNSO8;

		public bool skHK0XqLr9N;

		public bool aRUK0ROX6Mw;

		public bool JRjK0Qfxnob;

		public bool wmpK0Ng4v10;

		public YoulingCandidateState()
		{
			KSIK0UsDJMy = new HashSet<Resource>
			{
				new Resource(0, 0)
			};
			o4KK0w4Bwxp = 1;
			y8NK0CxmIPb = 1;
			voDK0hsNSO8 = 1;
			aRUK0ROX6Mw = true;
		}

		static YoulingCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class YoulingCounterRange
	{
		public int IycK09SvOrm;

		public int lleK0kfls1a;

		static YoulingCounterRange()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope37_0
	{
		public Pet mlIKEaIbxi8;

		static CallbackScope37_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope44_0
	{
		public YoulingCandidateState eApKEV9TaMc;

		static CallbackScope44_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope46_0
	{
		public ushort KW0KEIff49I;

		static CallbackScope46_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_0
	{
		public Resource Fg8KEqUyYic;

		static CallbackScope48_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public Pet B4nKEZCBBeJ;

		public int PUcKEU6bJMc;

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public YoulingMechanics WQ3KEwYRF1W;

		public ushort o63KECf4CWb;

		public bool My5KEhRgpK2;

		public YoulingCandidateState FjvKEXnQiLX;

		public bool hSSKERgl1RZ;

		public byte PAoKEQnXDdc;

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public ushort vUwKE2FbrCv;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel M9IH72B4Rsh;

	public const uint Species = 3297u;

	public const uint Murmur = 3639u;

	public const uint Dream = 3640u;

	public const uint Bind = 3641u;

	public const uint Fright = 3642u;

	public const ushort Talent = 104;

	public const string StorageKey = "youling/self";

	public const string MarkKey = "youling";

	private readonly Dictionary<Pet, YoulingCandidateState> Y79H797sBfC;

	private readonly Dictionary<Pet, YoulingCounterRange> WhuH7kmcPIq;

	private readonly Dictionary<uint, byte> MiSH7phvpf4;

	private readonly Dictionary<Pet, uint> qKvH7s1IuJu;

	private readonly HashSet<Pet> d42H7T7P9JW;

	private readonly HashSet<Pet> tYSH7A4eCsr;

	private readonly HashSet<Pet> woZH715RA6u;

	private readonly HashSet<uint> nJ2H7fBPUbA;

	private readonly HashSet<string> sV7H7z8y4nH;

	private uint ooOHnbqtuPL;

	private bool m9rHnylrUed;

	private bool lNZHngi0rHe;

	public YoulingMechanics(CombatModel model)
	{
		M9IH72B4Rsh = model;
		Y79H797sBfC = new Dictionary<Pet, YoulingCandidateState>();
		WhuH7kmcPIq = new Dictionary<Pet, YoulingCounterRange>();
		MiSH7phvpf4 = new Dictionary<uint, byte>();
		qKvH7s1IuJu = new Dictionary<Pet, uint>();
		d42H7T7P9JW = new HashSet<Pet>();
		tYSH7A4eCsr = new HashSet<Pet>();
		woZH715RA6u = new HashSet<Pet>();
		nJ2H7fBPUbA = new HashSet<uint>();
		sV7H7z8y4nH = new HashSet<string>(StringComparer.Ordinal);
	}

	private bool cBHH7ahmq30()
	{
		if (!M9IH72B4Rsh.MySpirits.Any((SpiritState sp) => sp.Id == 3297 || sp.TalentId == 104))
		{
			return M9IH72B4Rsh.RivalSpirits.Any((SpiritState sp) => sp.Id == 3297 || sp.TalentId == 104);
		}
		return true;
	}

	private bool srdH73EgvPK(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != M9IH72B4Rsh.MyUin)
			{
				return P_0 == M9IH72B4Rsh.RivalUin;
			}
			return true;
		}
		return false;
	}

	private bool qtAH7VJawri(Pet P_0)
	{
		if (qKvH7s1IuJu.TryGetValue(P_0, out var value))
		{
			return ooOHnbqtuPL <= value;
		}
		return false;
	}

	private IEnumerable<SpiritState> FaVH7lEeArk(uint P_0)
	{
		if (P_0 == M9IH72B4Rsh.MyUin)
		{
			return M9IH72B4Rsh.MySpirits;
		}
		if (P_0 != M9IH72B4Rsh.RivalUin)
		{
			return Array.Empty<SpiritState>();
		}
		return M9IH72B4Rsh.RivalSpirits;
	}

	private SpiritState? XXFH7IQGn71(Pet P_0)
	{
		CallbackScope37_0 CS_0024_003C_003E8__locals3 = new CallbackScope37_0();
		CS_0024_003C_003E8__locals3.mlIKEaIbxi8 = P_0;
		return FaVH7lEeArk(CS_0024_003C_003E8__locals3.mlIKEaIbxi8.nbmK0JSQgay()).FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals3.mlIKEaIbxi8.qYIK043Mf40());
	}

	private static bool PjOH7WpGhQ0(AttackAffect P_0)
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

	private static bool N6mH7qHa0WG(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => PjOH7WpGhQ0(f) || f.HasAllHp || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
		}
		return true;
	}

	private void ut5H7vxjD7Z(Pet P_0, SpiritState P_1, YoulingCandidateState P_2)
	{
		P_2.dtZK0mfTNIh = (byte)(((IEnumerable<ushort>)P_1.SkillIds).Contains((ushort)3642) ? 2u : ((P_1.SkillIds.All((ushort n) => n != 0) || (P_0.nbmK0JSQgay() == M9IH72B4Rsh.MyUin && P_1.PpKnown)) ? 1u : (P_2.wmpK0Ng4v10 ? 2u : 3u)));
		P_2.qt1K0tZkrta = (byte)((P_1.TalentId != 0) ? ((!BloodRules.HasAwakenedTalent(P_1, 104)) ? 1u : 2u) : ((P_0.nbmK0JSQgay() != M9IH72B4Rsh.RivalUin) ? 1u : 3u));
	}

	private YoulingCandidateState? OatH7BGa18p(Pet P_0)
	{
		SpiritState spiritState = XXFH7IQGn71(P_0);
		if (spiritState == null || (spiritState.Id != 3297 && spiritState.TalentId != 104))
		{
			return null;
		}
		if (!Y79H797sBfC.TryGetValue(P_0, out var value))
		{
			value = new YoulingCandidateState();
			if (!lNZHngi0rHe)
			{
				value.KSIK0UsDJMy = (from n in Enumerable.Range(0, 4)
					select new Resource(n, 0)).ToHashSet();
				value.skHK0XqLr9N = true;
				value.o4KK0w4Bwxp = 7;
				value.y8NK0CxmIPb = (value.voDK0hsNSO8 = 3);
				value.aRUK0ROX6Mw = false;
			}
			Y79H797sBfC[P_0] = value;
		}
		ut5H7vxjD7Z(P_0, spiritState, value);
		return value;
	}

	public void Reset()
	{
		PLQH7hHKkpf();
		Y79H797sBfC.Clear();
		WhuH7kmcPIq.Clear();
		MiSH7phvpf4.Clear();
		qKvH7s1IuJu.Clear();
		d42H7T7P9JW.Clear();
		nJ2H7fBPUbA.Clear();
		tYSH7A4eCsr.Clear();
		woZH715RA6u.Clear();
		sV7H7z8y4nH.Clear();
		ooOHnbqtuPL = 0u;
		m9rHnylrUed = (lNZHngi0rHe = false);
	}

	public void Begin()
	{
		m9rHnylrUed = true;
		lNZHngi0rHe = M9IH72B4Rsh.Round == 0 && M9IH72B4Rsh.StartedAt != default(DateTime);
		uint[] array = new uint[2] { M9IH72B4Rsh.MyUin, M9IH72B4Rsh.RivalUin };
		foreach (uint num in array)
		{
			foreach (SpiritState item in FaVH7lEeArk(num))
			{
				Pet pet = new Pet(num, (byte)item.Index);
				WhuH7kmcPIq[pet] = new YoulingCounterRange
				{
					IycK09SvOrm = item.Hp,
					lleK0kfls1a = item.MaxHp
				};
				OatH7BGa18p(pet);
			}
			cLoH7jrWC9W(num, (byte)((num == M9IH72B4Rsh.MyUin) ? M9IH72B4Rsh.MyActiveIndex : M9IH72B4Rsh.RivalActiveIndex), P_2: true);
		}
		lNSH7Xn0QDw();
	}

	private void cLoH7jrWC9W(uint P_0, byte P_1, bool P_2 = false)
	{
		CallbackScope44_0 CS_0024_003C_003E8__locals12 = new CallbackScope44_0();
		bool flag = !srdH73EgvPK(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = XXFH7IQGn71(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = MiSH7phvpf4.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault > 0)
		{
			Pet key = new Pet(P_0, valueOrDefault);
			qKvH7s1IuJu[key] = Math.Max(ooOHnbqtuPL, M9IH72B4Rsh.Round);
			if (Y79H797sBfC.TryGetValue(key, out var value))
			{
				value.o4KK0w4Bwxp = 1;
			}
		}
		MiSH7phvpf4[P_0] = P_1;
		Pet pet = new Pet(P_0, P_1);
		qKvH7s1IuJu.Remove(pet);
		CS_0024_003C_003E8__locals12.eApKEV9TaMc = OatH7BGa18p(pet);
		if (CS_0024_003C_003E8__locals12.eApKEV9TaMc == null)
		{
			return;
		}
		if (!CS_0024_003C_003E8__locals12.eApKEV9TaMc.skHK0XqLr9N)
		{
			CS_0024_003C_003E8__locals12.eApKEV9TaMc.KSIK0UsDJMy = ((CS_0024_003C_003E8__locals12.eApKEV9TaMc.dtZK0mfTNIh == 2) ? new HashSet<Resource>
			{
				new Resource(3, 0)
			} : ((CS_0024_003C_003E8__locals12.eApKEV9TaMc.dtZK0mfTNIh == 1) ? new HashSet<Resource>
			{
				new Resource(0, 0)
			} : new HashSet<Resource>
			{
				new Resource(0, 0),
				new Resource(3, 0)
			}));
			CS_0024_003C_003E8__locals12.eApKEV9TaMc.skHK0XqLr9N = true;
		}
		else if (!P_2 && CS_0024_003C_003E8__locals12.eApKEV9TaMc.dtZK0mfTNIh != 1)
		{
			oOWH7ZajAWc(CS_0024_003C_003E8__locals12.eApKEV9TaMc, CS_0024_003C_003E8__locals12.eApKEV9TaMc.KSIK0UsDJMy.SelectMany(delegate(Resource r)
			{
				if (r.km6K0VIXbep() != 0)
				{
					return new Resource[1] { r };
				}
				Resource resource;
				if (CS_0024_003C_003E8__locals12.eApKEV9TaMc.dtZK0mfTNIh == 2)
				{
					Resource[] array = new Resource[1];
					resource = r;
					resource.aL3K0lfaaQ0(1);
					array[0] = resource;
					return array;
				}
				Resource[] array2 = new Resource[2]
				{
					r,
					default(Resource)
				};
				resource = r;
				resource.aL3K0lfaaQ0(1);
				array2[1] = resource;
				return array2;
			}));
		}
		if (!P_2 || lNZHngi0rHe)
		{
			CS_0024_003C_003E8__locals12.eApKEV9TaMc.o4KK0w4Bwxp = 1;
		}
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!m9rHnylrUed)
		{
			Begin();
		}
		byte valueOrDefault = MiSH7phvpf4.GetValueOrDefault(cs.Id);
		if (valueOrDefault == cs.OldIndex || valueOrDefault == cs.NewIndex)
		{
			cLoH7jrWC9W(cs.Id, cs.NewIndex);
		}
		lNSH7Xn0QDw();
	}

	private static void oOWH7ZajAWc(YoulingCandidateState P_0, IEnumerable<Resource> P_1)
	{
		HashSet<Resource> hashSet = P_1.Select(delegate(Resource r)
		{
			Resource result = r;
			result.aL3K0lfaaQ0(Math.Clamp(r.km6K0VIXbep(), 0, 3));
			return result;
		}).ToHashSet();
		if (hashSet.Count > 512)
		{
			CallbackScope46_0 CS_0024_003C_003E8__locals2 = new CallbackScope46_0();
			CS_0024_003C_003E8__locals2.KW0KEIff49I = hashSet.Aggregate<Resource, ushort>(16382, (ushort mask, Resource r) => (ushort)(mask & r.M8OK0WPfeUb()));
			hashSet = hashSet.Select((Resource r) => new Resource(r.km6K0VIXbep(), CS_0024_003C_003E8__locals2.KW0KEIff49I)).ToHashSet();
			P_0.aRUK0ROX6Mw = false;
		}
		if (hashSet.Count > 0)
		{
			P_0.KSIK0UsDJMy = hashSet;
		}
	}

	private static int FaYH7U859FP(uint P_0, CombatCatalog? P_1)
	{
		if (P_0 <= 2365)
		{
			if (P_0 == 399 || P_0 == 1786 || P_0 == 2365)
			{
				goto IL_006d;
			}
		}
		else if (P_0 == 2502 || P_0 == 3640 || P_0 == 3642)
		{
			goto IL_006d;
		}
		bool flag = false;
		goto IL_00af;
		IL_0071:
		bool flag2;
		int num;
		if (!flag2)
		{
			if (P_1 != null)
			{
				CombatSkill? combatSkill = P_1.Skill(P_0);
				if (combatSkill != null && combatSkill.DamageType == 3)
				{
					num = 4;
					goto IL_0097;
				}
			}
			num = 0;
		}
		else
		{
			num = 2;
		}
		goto IL_0097;
		IL_0122:
		bool flag3;
		int num2;
		if (flag3)
		{
			num2 = 4;
			goto IL_009a;
		}
		CombatSkill combatSkill2 = P_1?.Skill(P_0);
		if (combatSkill2 != null && combatSkill2.PowerValue > 0)
		{
			int damageType = combatSkill2.DamageType;
			if ((uint)(damageType - 1) <= 1u)
			{
				flag2 = true;
				goto IL_0071;
			}
		}
		flag2 = false;
		goto IL_0071;
		IL_0097:
		num2 = num;
		goto IL_009a;
		IL_00a6:
		flag3 = true;
		goto IL_0122;
		IL_0186:
		int result;
		return result;
		IL_009a:
		result = num2;
		goto IL_0186;
		IL_006d:
		flag = true;
		goto IL_00af;
		IL_00af:
		if (flag)
		{
			result = 2;
			goto IL_0186;
		}
		if (P_0 <= 405)
		{
			if (P_0 == 394 || P_0 == 401 || P_0 == 405)
			{
				goto IL_00a6;
			}
		}
		else if (P_0 == 1451 || P_0 == 3639 || P_0 == 3641)
		{
			goto IL_00a6;
		}
		flag3 = false;
		goto IL_0122;
	}

	public void ObserveRound(FightResult frame, CombatCatalog? cat, Action<string>? trace = null, Func<AttackResInfo, int, bool>? observedImplicit = null)
	{
		if (!m9rHnylrUed)
		{
			Begin();
		}
		if (frame.Round < ooOHnbqtuPL || frame.Round < M9IH72B4Rsh.Round || (Y79H797sBfC.Count == 0 && !cBHH7ahmq30()))
		{
			return;
		}
		if (frame.Round > ooOHnbqtuPL + 1)
		{
			foreach (var (pet2, youlingCandidateState2) in Y79H797sBfC.Where((KeyValuePair<Pet, YoulingCandidateState> x) => x.Value.skHK0XqLr9N))
			{
				oOWH7ZajAWc(youlingCandidateState2, youlingCandidateState2.KSIK0UsDJMy.SelectMany(delegate(Resource r)
				{
					CallbackScope48_0 CS_0024_003C_003E8__locals2 = new CallbackScope48_0();
					CS_0024_003C_003E8__locals2.Fg8KEqUyYic = r;
					return Enumerable.Range(0, 4).Select(delegate(int n)
					{
						Resource result = CS_0024_003C_003E8__locals2.Fg8KEqUyYic;
						result.aL3K0lfaaQ0(n);
						return result;
					});
				}));
				youlingCandidateState2.aRUK0ROX6Mw = false;
				if (MiSH7phvpf4.GetValueOrDefault(pet2.nbmK0JSQgay()) == pet2.qYIK043Mf40())
				{
					youlingCandidateState2.o4KK0w4Bwxp = 7;
				}
				if (youlingCandidateState2.qt1K0tZkrta != 1)
				{
					youlingCandidateState2.y8NK0CxmIPb = 3;
				}
			}
		}
		int num2;
		if (frame.Round != ooOHnbqtuPL)
		{
			ooOHnbqtuPL = frame.Round;
			sV7H7z8y4nH.Clear();
			d42H7T7P9JW.Clear();
			nJ2H7fBPUbA.Clear();
			tYSH7A4eCsr.Clear();
			woZH715RA6u.Clear();
			Pet[] array = qKvH7s1IuJu.Keys.Where((Pet P_0) => qKvH7s1IuJu[P_0] < ooOHnbqtuPL).ToArray();
			foreach (Pet key in array)
			{
				qKvH7s1IuJu.Remove(key);
			}
			num2 = 0;
		}
		else
		{
			num2 = 0;
		}
		foreach (FightBlock block in frame.Blocks)
		{
			if (block.Value is BuffAffect p_)
			{
				oi5H7Cq3QM0(p_);
				continue;
			}
			if (!(block.Value is AttackResInfo attackResInfo))
			{
				continue;
			}
			num2++;
			if (!srdH73EgvPK(attackResInfo.OffenseId) || !sV7H7z8y4nH.Add(JsonSerializer.Serialize(attackResInfo)))
			{
				continue;
			}
			Pet pet3 = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
			bool flag = observedImplicit?.Invoke(attackResInfo, num2) ?? false;
			bool flag2 = attackResInfo.SkillType == 1 && !flag && N6mH7qHa0WG(attackResInfo) && (!CombatModel.t4ggvr3bS3v(attackResInfo) || attackResInfo.IsMiss);
			if (attackResInfo.SkillType == 2)
			{
				uint skillId = attackResInfo.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					cLoH7jrWC9W(attackResInfo.OffenseId, (byte)attackResInfo.SkillId);
					nJ2H7fBPUbA.Add(attackResInfo.OffenseId);
					goto IL_0368;
				}
			}
			if (flag2 && !qtAH7VJawri(pet3))
			{
				cLoH7jrWC9W(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				if (srdH73EgvPK(attackResInfo.DefenseId) && !qtAH7VJawri(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
				{
					cLoH7jrWC9W(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
				}
			}
			goto IL_0368;
			IL_0368:
			int num3;
			if (MiSH7phvpf4.GetValueOrDefault(pet3.nbmK0JSQgay()) == pet3.qYIK043Mf40())
			{
				num3 = ((!qtAH7VJawri(pet3)) ? 1 : 0);
				if (num3 != 0)
				{
					YoulingCandidateState youlingCandidateState3 = OatH7BGa18p(pet3);
					if (youlingCandidateState3 != null)
					{
						int num4 = FaYH7U859FP(attackResInfo.SkillId, cat);
						if (attackResInfo.SkillId == 3642 && flag2 && youlingCandidateState3.dtZK0mfTNIh != 1)
						{
							youlingCandidateState3.dtZK0mfTNIh = 2;
							youlingCandidateState3.wmpK0Ng4v10 = true;
						}
						if ((flag2 || flag) && youlingCandidateState3.o4KK0w4Bwxp == 1 && num4 != 0)
						{
							youlingCandidateState3.o4KK0w4Bwxp = (byte)num4;
						}
						if (flag)
						{
							tYSH7A4eCsr.Add(pet3);
						}
						if (flag2 && d42H7T7P9JW.Add(pet3))
						{
							nJ2H7fBPUbA.Add(pet3.nbmK0JSQgay());
							youlingCandidateState3.y8NK0CxmIPb = 1;
							if (attackResInfo.SkillId == 3639 && !attackResInfo.IsMiss && youlingCandidateState3.dtZK0mfTNIh == 2)
							{
								oOWH7ZajAWc(youlingCandidateState3, youlingCandidateState3.KSIK0UsDJMy.Select(delegate(Resource r)
								{
									if (r.km6K0VIXbep() != 0)
									{
										return r;
									}
									Resource result = r;
									result.aL3K0lfaaQ0(1);
									return result;
								}));
							}
						}
					}
				}
			}
			else
			{
				num3 = 0;
			}
			IrUH7wWcQik(attackResInfo);
			if ((num3 & (flag2 ? 1 : 0)) != 0)
			{
				YoulingCandidateState youlingCandidateState4 = OatH7BGa18p(pet3);
				if (youlingCandidateState4 != null)
				{
					R4yH7mG6PUZ(pet3, youlingCandidateState4, attackResInfo);
				}
			}
		}
		foreach (Pet item in tYSH7A4eCsr.Where((Pet P_0) => !nJ2H7fBPUbA.Contains(P_0.nbmK0JSQgay())))
		{
			YoulingCandidateState youlingCandidateState5 = OatH7BGa18p(item);
			if (youlingCandidateState5 != null && youlingCandidateState5.qt1K0tZkrta != 1)
			{
				youlingCandidateState5.y8NK0CxmIPb = (byte)((youlingCandidateState5.qt1K0tZkrta == 2) ? 2u : 3u);
			}
		}
		foreach (Pet item2 in woZH715RA6u.Where((Pet P_0) => !nJ2H7fBPUbA.Contains(P_0.nbmK0JSQgay()) && !tYSH7A4eCsr.Contains(P_0)))
		{
			YoulingCandidateState youlingCandidateState6 = OatH7BGa18p(item2);
			if (youlingCandidateState6 != null && youlingCandidateState6.qt1K0tZkrta != 1)
			{
				youlingCandidateState6.y8NK0CxmIPb |= 3;
			}
		}
		lNSH7Xn0QDw();
		trace?.Invoke($"youling round={frame.Round} tracked={Y79H797sBfC.Count}");
	}

	private void R4yH7mG6PUZ(Pet P_0, YoulingCandidateState P_1, AttackResInfo P_2)
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals6 = new CallbackScope49_0();
		CS_0024_003C_003E8__locals6.B4nKEZCBBeJ = P_0;
		if (P_1.dtZK0mfTNIh != 2 || P_2.SkillType != 1)
		{
			return;
		}
		short[] array = (from f in P_2.AttackAffects
			where f.Id == CS_0024_003C_003E8__locals6.B4nKEZCBBeJ.nbmK0JSQgay() && f.Index == CS_0024_003C_003E8__locals6.B4nKEZCBBeJ.qYIK043Mf40() && !f.IsPp && f.HpVar.HitTimes > 0 && f.HpVar.HpV > 0
			select f.HpVar.HpV).ToArray();
		bool flag = array.Length == 0;
		if (!flag)
		{
			short num = array[^1];
			bool flag2 = ((num < 1 || num > 3) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		switch (P_2.SkillId)
		{
		case 394u:
		case 399u:
		case 401u:
		case 405u:
		case 1451u:
		case 1786u:
		case 3641u:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		bool flag3 = flag;
		bool flag4 = array.Length >= 2 && array.Take(array.Length - 1).Any((short n) => n > 3);
		if (!flag3 && !flag4)
		{
			return;
		}
		CS_0024_003C_003E8__locals6.PUcKEU6bJMc = array[^1];
		Resource[] array2 = P_1.KSIK0UsDJMy.Where((Resource r) => r.km6K0VIXbep() == CS_0024_003C_003E8__locals6.PUcKEU6bJMc).ToArray();
		if (array2.Length == 0)
		{
			P_1.aRUK0ROX6Mw = false;
		}
		IEnumerable<Resource> p_;
		if (array2.Length == 0)
		{
			p_ = P_1.KSIK0UsDJMy.Select(delegate(Resource r)
			{
				Resource result = r;
				result.aL3K0lfaaQ0(CS_0024_003C_003E8__locals6.PUcKEU6bJMc);
				return result;
			});
		}
		else
		{
			IEnumerable<Resource> enumerable = array2;
			p_ = enumerable;
		}
		oOWH7ZajAWc(P_1, p_);
	}

	private void KIrH7t4SFfQ(Pet P_0, YoulingCandidateState P_1, byte P_2, byte P_3, bool P_4 = false)
	{
		CallbackScope50_0 CS_0024_003C_003E8__locals23 = new CallbackScope50_0();
		CS_0024_003C_003E8__locals23.WQ3KEwYRF1W = this;
		CS_0024_003C_003E8__locals23.My5KEhRgpK2 = P_4;
		CS_0024_003C_003E8__locals23.FjvKEXnQiLX = P_1;
		CS_0024_003C_003E8__locals23.PAoKEQnXDdc = P_3;
		bool flag = ((P_2 < 1 || P_2 > 13) ? true : false);
		if (flag || CS_0024_003C_003E8__locals23.FjvKEXnQiLX.dtZK0mfTNIh == 1 || (0x2880 & (1 << (int)P_2)) != 0 || CS_0024_003C_003E8__locals23.PAoKEQnXDdc == 12 || (CS_0024_003C_003E8__locals23.PAoKEQnXDdc == 17 && CS_0024_003C_003E8__locals23.FjvKEXnQiLX.qt1K0tZkrta == 2))
		{
			return;
		}
		CS_0024_003C_003E8__locals23.o63KECf4CWb = (ushort)(1 << (int)P_2);
		SpiritState spiritState = XXFH7IQGn71(P_0);
		if (spiritState != null && spiritState.Guards.Any((GuardState g) => g.Active && g.Scope == "AllAbnormal" && (g.Permanent || (!g.CountdownUnknown && g.LastSettledRound >= CS_0024_003C_003E8__locals23.WQ3KEwYRF1W.ooOHnbqtuPL))))
		{
			return;
		}
		CS_0024_003C_003E8__locals23.hSSKERgl1RZ = spiritState != null && ((spiritState.FieldStatusKnown && (spiritState.ImmuneStatus & (0x8000 | (1 << P_2 - 1))) != 0) || spiritState.Guards.Any((GuardState g) => (g.Active || g.CountdownUnknown) && g.Scope == "AllAbnormal"));
		oOWH7ZajAWc(CS_0024_003C_003E8__locals23.FjvKEXnQiLX, CS_0024_003C_003E8__locals23.FjvKEXnQiLX.KSIK0UsDJMy.SelectMany(delegate(Resource r)
		{
			if (r.km6K0VIXbep() == 0 || (r.M8OK0WPfeUb() & CS_0024_003C_003E8__locals23.o63KECf4CWb) != 0)
			{
				return new Resource[1] { r };
			}
			return (!((CS_0024_003C_003E8__locals23.My5KEhRgpK2 || CS_0024_003C_003E8__locals23.FjvKEXnQiLX.dtZK0mfTNIh == 3 || !CS_0024_003C_003E8__locals23.FjvKEXnQiLX.aRUK0ROX6Mw) | CS_0024_003C_003E8__locals23.hSSKERgl1RZ) && (CS_0024_003C_003E8__locals23.PAoKEQnXDdc != 17 || CS_0024_003C_003E8__locals23.FjvKEXnQiLX.qt1K0tZkrta != 3)) ? new Resource[1]
			{
				new Resource(r.km6K0VIXbep() - 1, (ushort)(r.M8OK0WPfeUb() | CS_0024_003C_003E8__locals23.o63KECf4CWb))
			} : new Resource[2]
			{
				r,
				new Resource(r.km6K0VIXbep() - 1, (ushort)(r.M8OK0WPfeUb() | CS_0024_003C_003E8__locals23.o63KECf4CWb))
			};
		}));
		if (!CS_0024_003C_003E8__locals23.My5KEhRgpK2 && BuffNames.IsControl(P_2))
		{
			woZH715RA6u.Add(P_0);
		}
	}

	private void IrUH7wWcQik(AttackResInfo P_0)
	{
		Dictionary<(Pet, byte), bool> dictionary = new Dictionary<(Pet, byte), bool>();
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			Pet item = new Pet(attackAffect.Id, attackAffect.Index);
			foreach (BuffInfo item2 in attackAffect.BuffVars.Where(delegate(BuffInfo b)
			{
				if (b.BuffType == 1)
				{
					byte id = b.Id;
					if (id >= 1)
					{
						return id <= 13;
					}
					return false;
				}
				return false;
			}))
			{
				dictionary.TryAdd((item, item2.Id), value: false);
			}
			foreach (ImmunityInfo item3 in attackAffect.ImmunityVars.Where(delegate(ImmunityInfo i)
			{
				if (i.ImmunityType == 2)
				{
					ushort typeId = i.TypeId;
					if (typeId >= 1)
					{
						return typeId <= 13;
					}
					return false;
				}
				return false;
			}))
			{
				dictionary[(item, (byte)item3.TypeId)] = true;
			}
		}
		foreach (KeyValuePair<(Pet, byte), bool> item4 in dictionary)
		{
			item4.Deconstruct(out var key, out var value);
			(Pet, byte) tuple = key;
			bool p_ = value;
			YoulingCandidateState youlingCandidateState = OatH7BGa18p(tuple.Item1);
			if (youlingCandidateState != null)
			{
				KIrH7t4SFfQ(tuple.Item1, youlingCandidateState, tuple.Item2, P_0.Weather, p_);
			}
		}
		HashSet<Pet> hashSet = new HashSet<Pet>();
		foreach (AttackAffect attackAffect2 in P_0.AttackAffects)
		{
			Pet pet = new Pet(attackAffect2.Id, attackAffect2.Index);
			YoulingCandidateState youlingCandidateState2 = OatH7BGa18p(pet);
			if (PjOH7WpGhQ0(attackAffect2) && WhuH7kmcPIq.TryGetValue(pet, out var value2))
			{
				HpVar hpVar = attackAffect2.HpVar;
				if (youlingCandidateState2 != null && youlingCandidateState2.qt1K0tZkrta != 1 && P_0.OffenseId != pet.nbmK0JSQgay())
				{
					if (hpVar.HpV < 0 && hpVar.HpLeft == 1 && value2.IycK09SvOrm > 1)
					{
						hashSet.Add(pet);
						youlingCandidateState2.voDK0hsNSO8 |= 3;
					}
					if (hpVar.HpV > 0 && hashSet.Contains(pet) && value2.IycK09SvOrm == 1 && value2.lleK0kfls1a > 6 && (hpVar.HpV == value2.lleK0kfls1a / 2 || hpVar.HpV == (value2.lleK0kfls1a + 1) / 2))
					{
						youlingCandidateState2.voDK0hsNSO8 = 2;
						youlingCandidateState2.JRjK0Qfxnob = true;
					}
				}
				value2.IycK09SvOrm = hpVar.HpLeft;
			}
			if (!attackAffect2.HasAllHp || attackAffect2.AllSpiritsHp.Count < 6 || !srdH73EgvPK(attackAffect2.Id))
			{
				continue;
			}
			for (int num = 0; num < 6; num++)
			{
				if (WhuH7kmcPIq.TryGetValue(new Pet(attackAffect2.Id, (byte)(num + 1)), out var value3))
				{
					value3.IycK09SvOrm = attackAffect2.AllSpiritsHp[num];
				}
			}
		}
	}

	private void oi5H7Cq3QM0(BuffAffect P_0)
	{
		Pet key = new Pet(P_0.Id, P_0.Index);
		if ((P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0) && WhuH7kmcPIq.TryGetValue(key, out var value))
		{
			value.IycK09SvOrm = P_0.HpVar.HpLeft;
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			oi5H7Cq3QM0(other);
		}
	}

	private void PLQH7hHKkpf()
	{
		foreach (SpiritState item in M9IH72B4Rsh.MySpirits.Concat(M9IH72B4Rsh.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("youling/self");
		}
	}

	public void RefreshDisplay()
	{
		lNSH7Xn0QDw();
	}

	private void lNSH7Xn0QDw()
	{
		if (Y79H797sBfC.Count == 0)
		{
			return;
		}
		PLQH7hHKkpf();
		foreach (KeyValuePair<Pet, YoulingCandidateState> item in Y79H797sBfC)
		{
			item.Deconstruct(out var key, out var value);
			Pet p_ = key;
			YoulingCandidateState youlingCandidateState = value;
			SpiritState spiritState = XXFH7IQGn71(p_);
			if (spiritState == null || !youlingCandidateState.skHK0XqLr9N)
			{
				continue;
			}
			ut5H7vxjD7Z(p_, spiritState, youlingCandidateState);
			bool flag = youlingCandidateState.dtZK0mfTNIh == 2;
			bool flag2 = youlingCandidateState.qt1K0tZkrta == 2;
			if (!flag && !flag2)
			{
				continue;
			}
			List<string> list = new List<string>(3);
			List<string> list2 = new List<string>();
			string text = null;
			if (flag)
			{
				CallbackScope55_0 CS_0024_003C_003E8__locals2 = new CallbackScope55_0();
				int[] array = youlingCandidateState.KSIK0UsDJMy.Select((Resource r) => r.km6K0VIXbep()).Distinct().Order()
					.ToArray();
				string text2 = PetSlotListFormatter.gKtgCpeKWUS(array);
				text = ((array.Length == 1) ? text2 : null);
				list.Add("游灵" + PetSlotListFormatter.tXVgCTWAK91(array, 3));
				list2.Add("游灵：" + text2 + ((text == null) ? "（候选）" : "") + " / 3（全局保留）");
				list2.Add("游灵惊魂携带：已确认");
				list2.Add("每次任意伤害降低50+10×游灵数点（最低1点）；克制伤害上限为最大精力×(60%-5%×游灵数)。");
				list2.Add("主动后独立提示回复等于游灵数，不受增减疗。");
				CS_0024_003C_003E8__locals2.vUwKE2FbrCv = youlingCandidateState.KSIK0UsDJMy.Aggregate<Resource, ushort>(16382, (ushort mask, Resource r) => (ushort)(mask & r.M8OK0WPfeUb()));
				string[] array2 = (from id in Enumerable.Range(1, 13)
					where (CS_0024_003C_003E8__locals2.vUwKE2FbrCv & (1 << id)) != 0
					select BuffNames.Status((byte)id)).ToArray();
				if (array2.Length != 0)
				{
					list2.Add("已观察永久免疫：" + string.Join('、', array2));
				}
			}
			if (flag2)
			{
				string text3 = youlingCandidateState.o4KK0w4Bwxp switch
				{
					4 => "变化", 
					2 => "威力", 
					_ => null, 
				};
				list2.Add("游灵血脉：已觉醒");
				if (text3 != null)
				{
					list.Add(text3 + "形态");
					list2.Add("本次登场首招：" + text3 + "。换下重新选择。");
				}
				if (flag)
				{
					string text4 = ((youlingCandidateState.y8NK0CxmIPb == 2) ? "已准备" : ((youlingCandidateState.y8NK0CxmIPb != 1) ? "候选" : "未观察到准备"));
					list2.Add("下次主动强化：" + text4 + "（自动带出须已证，诱导不计）");
				}
				if (flag || youlingCandidateState.JRjK0Qfxnob)
				{
					string text5 = (youlingCandidateState.JRjK0Qfxnob ? "已观察触发" : ((youlingCandidateState.voDK0hsNSO8 != 1) ? "触发候选" : "尚未观察触发"));
					list2.Add("首次保命：" + text5 + "。保留1精力后立即回复50%最大精力。");
				}
				if (flag || text3 == "威力")
				{
					list2.Add("威力形态：威力必中、主动威力不暴击（掠魂除外），主动威力+15%+5%×威力技能数，全部固伤-20%-10%×威力技能数。");
				}
				if (flag || text3 == "变化")
				{
					list2.Add("变化形态：变化必中，主动变化固伤+15%+5%×变化技能数，全部威力-20%-10%×变化技能数。");
				}
				if (flag)
				{
					list2.Add("下次主动威力结算后净化负面并+1魔攻。下次主动变化的正面强化翻倍。");
				}
				if (youlingCandidateState.JRjK0Qfxnob)
				{
					list.Add("已掉甲");
				}
			}
			if (list.Count > 0)
			{
				spiritState.TalentDisplayMarks["youling/self"] = new TalentDisplayMark("youling", string.Join('\n', list2), text, HoverOnly: true, string.Join('·', list));
			}
		}
	}

	[CompilerGenerated]
	private bool TtLH7R7ajLo(Pet P_0)
	{
		return qKvH7s1IuJu[P_0] < ooOHnbqtuPL;
	}

	[CompilerGenerated]
	private bool dQUH7QiGhuf(Pet P_0)
	{
		return !nJ2H7fBPUbA.Contains(P_0.nbmK0JSQgay());
	}

	[CompilerGenerated]
	private bool TqvH7Nl6d75(Pet P_0)
	{
		if (!nJ2H7fBPUbA.Contains(P_0.nbmK0JSQgay()))
		{
			return !tYSH7A4eCsr.Contains(P_0);
		}
		return false;
	}

	static YoulingMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
