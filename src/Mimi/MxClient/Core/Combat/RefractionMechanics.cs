using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class RefractionMechanics
{
	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint FKcur2ah623;

		[CompilerGenerated]
		private  byte cBFur9irTmy;

		public Pet(uint P_0, byte P_1)
		{
			FKcur2ah623 = P_0;
			cBFur9irTmy = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint k5qurCWkeHS()
		{
			return FKcur2ah623;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mTmurhim14o(uint P_0)
		{
			FKcur2ah623 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte We7urRun3bX()
		{
			return cBFur9irTmy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void a5lurQXaoqU(byte P_0)
		{
			cBFur9irTmy = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (Jyourt7rsb0(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Jyourt7rsb0(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(k5qurCWkeHS().ToString());
			P_0.Append(", Index = ");
			P_0.Append(We7urRun3bX().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(FKcur2ah623) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(cBFur9irTmy);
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
			if (EqualityComparer<uint>.Default.Equals(FKcur2ah623, P_0.FKcur2ah623))
			{
				return EqualityComparer<byte>.Default.Equals(cBFur9irTmy, P_0.cBFur9irTmy);
			}
			return false;
		}

		[CompilerGenerated]
		public void JqourwFWAm3(out uint P_0, out byte P_1)
		{
			P_0 = k5qurCWkeHS();
			P_1 = We7urRun3bX();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private  struct Plan : IEquatable<Plan>
	{
		[CompilerGenerated]
		private  int s47u5yarNPh;

		[CompilerGenerated]
		private  int Jdcu5gBCoCb;

		public Plan(int P_0, int P_1)
		{
			s47u5yarNPh = P_0;
			Jdcu5gBCoCb = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public int zf2urTsnSXg()
		{
			return s47u5yarNPh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xcDurAhffyB(int P_0)
		{
			s47u5yarNPh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int x6durfbWKXT()
		{
			return Jdcu5gBCoCb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tYTurzeH0ib(int P_0)
		{
			Jdcu5gBCoCb = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (sNSurpcucIh(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool sNSurpcucIh(StringBuilder P_0)
		{
			P_0.Append("Glow = ");
			P_0.Append(zf2urTsnSXg().ToString());
			P_0.Append(", Refracted = ");
			P_0.Append(x6durfbWKXT().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Plan P_0, Plan P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Plan P_0, Plan P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(s47u5yarNPh) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Jdcu5gBCoCb);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Plan)
			{
				return Equals((Plan)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Plan P_0)
		{
			if (EqualityComparer<int>.Default.Equals(s47u5yarNPh, P_0.s47u5yarNPh))
			{
				return EqualityComparer<int>.Default.Equals(Jdcu5gBCoCb, P_0.Jdcu5gBCoCb);
			}
			return false;
		}

		[CompilerGenerated]
		public void jbsursIb1wl(out int P_0, out int P_1)
		{
			P_0 = zf2urTsnSXg();
			P_1 = x6durfbWKXT();
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public uint fnPu5kapvOh;

		public RefractionMechanics Khnu5p5XgHB;

		public CallbackScope42_0()
		{
		}

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_0
	{
		public uint s7ku5AIvnLu;

		public CallbackScope43_0()
		{
		}

		static CallbackScope43_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_0
	{
		public FightResult eIYu5zkwRsp;

		public CallbackScope45_0()
		{
		}

		static CallbackScope45_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_1
	{
		public AttackResInfo E3BuLgaaoHA;

		public CallbackScope45_1()
		{
		}

		static CallbackScope45_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public Pet rj3uL0CL6YK;

		public CallbackScope52_0()
		{
		}

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_1
	{
		public int[] c8suLuNZixs;

		public CallbackScope52_1()
		{
		}

		static CallbackScope52_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_2
	{
		public int HbKuLPplfyY;

		public CallbackScope52_2()
		{
		}

		static CallbackScope52_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const ushort Talent = 132;

	public const uint Iris = 3422u;

	public const uint Ilis = 3423u;

	public const uint Rainbow = 3938u;

	public const uint Cloud = 3939u;

	public const uint Light = 3940u;

	public const uint Sky = 3941u;

	private readonly CombatModel llAH6GUCbod;

	private readonly Dictionary<Pet, HashSet<Plan>> lEBH66sRm0j;

	private readonly Dictionary<Pet, HashSet<Plan>> pjAH6omq0hE;

	private readonly Dictionary<uint, byte> sagH6M4B0eb;

	private readonly Dictionary<Pet, int> V7LH6SIpEy9;

	private readonly HashSet<Pet> BFYH6xFHWy0;

	private readonly HashSet<string> Yj4H6c0MgTx;

	private readonly HashSet<string> JNyH6rHfXtn;

	private readonly HashSet<uint> ewYH65oIFKe;

	private readonly Dictionary<(Pet, uint), uint> EN1H6Lf98KY;

	private readonly HashSet<string> gFdH68kcuKo;

	private readonly Dictionary<Pet, uint> MfLH6OpBNG1;

	private CombatCatalog? GIUH6DcE8na;

	private uint JG0H6JEyajZ;

	private bool j4wH6dhxCNw;

	private bool a9eH6Yy6GAi;

	public RefractionMechanics(CombatModel model)
	{
		lEBH66sRm0j = new Dictionary<Pet, HashSet<Plan>>();
		pjAH6omq0hE = new Dictionary<Pet, HashSet<Plan>>();
		sagH6M4B0eb = new Dictionary<uint, byte>();
		V7LH6SIpEy9 = new Dictionary<Pet, int>();
		BFYH6xFHWy0 = new HashSet<Pet>();
		Yj4H6c0MgTx = new HashSet<string>(StringComparer.Ordinal);
		JNyH6rHfXtn = new HashSet<string>(StringComparer.Ordinal);
		ewYH65oIFKe = new HashSet<uint>();
		EN1H6Lf98KY = new Dictionary<(Pet, uint), uint>();
		gFdH68kcuKo = new HashSet<string>(StringComparer.Ordinal);
		MfLH6OpBNG1 = new Dictionary<Pet, uint>();
		llAH6GUCbod = model;
	}

	private bool uDlHGRsDG26(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != llAH6GUCbod.MyUin)
			{
				return P_0 == llAH6GUCbod.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? e75HGQq210V(Pet P_0)
	{
		if (P_0.k5qurCWkeHS() != llAH6GUCbod.MyUin)
		{
			if (P_0.k5qurCWkeHS() != llAH6GUCbod.RivalUin)
			{
				return null;
			}
			return BattleState.Find(llAH6GUCbod.RivalSpirits, P_0.We7urRun3bX());
		}
		return BattleState.Find(llAH6GUCbod.MySpirits, P_0.We7urRun3bX());
	}

	private bool LNMHGNSnoxA(Pet P_0)
	{
		SpiritState spiritState = e75HGQq210V(P_0);
		bool flag = spiritState != null;
		if (flag)
		{
			bool flag2 = BloodRules.HasAwakenedTalent(spiritState, 132);
			if (!flag2)
			{
				bool flag3 = P_0.k5qurCWkeHS() == llAH6GUCbod.RivalUin && spiritState.TalentId == 0;
				if (flag3)
				{
					uint id = spiritState.Id;
					bool flag4 = id - 3422 <= 1;
					flag3 = flag4;
				}
				flag2 = flag3;
			}
			flag = flag2;
		}
		return flag;
	}

	private bool fYyHG2FYu3V(Pet P_0)
	{
		SpiritState spiritState = e75HGQq210V(P_0);
		if (spiritState != null)
		{
			return spiritState.TalentId == 0;
		}
		return false;
	}

	private static bool hp3HG9PYM9H(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private void wUlHGkuOf1V(Pet P_0)
	{
		if (!lEBH66sRm0j.ContainsKey(P_0) && LNMHGNSnoxA(P_0))
		{
			lEBH66sRm0j[P_0] = (j4wH6dhxCNw ? new HashSet<Plan>
			{
				new Plan(0, 0)
			} : Enumerable.Range(0, 7).SelectMany((int n) => Enumerable.Range(0, 4), delegate(int n, int r)
			{
				return new Plan((r == 3) ? (-1) : n, r);
			}).ToHashSet());
		}
	}

	public void Reset()
	{
		gFdH68kcuKo.Clear();
		MfLH6OpBNG1.Clear();
		lo7H6HPJldd();
		lEBH66sRm0j.Clear();
		pjAH6omq0hE.Clear();
		sagH6M4B0eb.Clear();
		V7LH6SIpEy9.Clear();
		BFYH6xFHWy0.Clear();
		Yj4H6c0MgTx.Clear();
		JNyH6rHfXtn.Clear();
		ewYH65oIFKe.Clear();
		EN1H6Lf98KY.Clear();
		JG0H6JEyajZ = 0u;
		j4wH6dhxCNw = (a9eH6Yy6GAi = false);
		GIUH6DcE8na = null;
	}

	public void Begin()
	{
		j4wH6dhxCNw = (a9eH6Yy6GAi = true);
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(llAH6GUCbod.MyUin, llAH6GUCbod.MySpirits),
			(llAH6GUCbod.RivalUin, llAH6GUCbod.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (num2, _) = tuple;
			using List<SpiritState>.Enumerator enumerator = tuple.Item2.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SpiritState current = enumerator.Current;
				Pet me617UurmlAMbiIRupiM = new Pet(num2, (byte)current.Index);
				V7LH6SIpEy9[me617UurmlAMbiIRupiM] = current.Hp;
				wUlHGkuOf1V(me617UurmlAMbiIRupiM);
			}
		}
		beJHGpdm1i0(llAH6GUCbod.MyUin, (byte)llAH6GUCbod.MyActiveIndex);
		beJHGpdm1i0(llAH6GUCbod.RivalUin, (byte)llAH6GUCbod.RivalActiveIndex);
		bvHH6udX0W7();
	}

	private void beJHGpdm1i0(uint P_0, byte P_1)
	{
		bool flag = !uDlHGRsDG26(P_0);
		if (flag)
		{
		}
		else
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			sagH6M4B0eb[P_0] = P_1;
			Pet me617UurmlAMbiIRupiM = new Pet(P_0, P_1);
			BFYH6xFHWy0.Add(me617UurmlAMbiIRupiM);
			wUlHGkuOf1V(me617UurmlAMbiIRupiM);
		}
	}

	private bool xDEHGsxug3M(AttackResInfo P_0)
	{
		if (P_0.SkillType != 2 && MfLH6OpBNG1.ContainsKey(new Pet(P_0.OffenseId, P_0.OffenseIndex)))
		{
			return sagH6M4B0eb.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex;
		}
		return false;
	}

	private void WDgHGTSK6AA(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !uDlHGRsDG26(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			if (P_1 == P_2)
			{
				P_1 = sagH6M4B0eb.GetValueOrDefault(P_0);
			}
			if (P_1 > 0 && P_1 != P_2)
			{
				MfLH6OpBNG1[new Pet(P_0, P_1)] = Math.Max(JG0H6JEyajZ, llAH6GUCbod.Round) + 1;
			}
			MfLH6OpBNG1.Remove(new Pet(P_0, P_2));
			beJHGpdm1i0(P_0, P_2);
		}
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		WDgHGTSK6AA(cs.Id, cs.OldIndex, cs.NewIndex);
		bvHH6udX0W7();
	}

	internal byte yILHGAaExPF(uint P_0)
	{
		return sagH6M4B0eb.GetValueOrDefault(P_0);
	}

	public bool BeginDecision(uint round)
	{
		return bvHH6udX0W7();
	}

	private static Plan ehSHG1fYFnK(Plan P_0)
	{
		if (P_0.x6durfbWKXT() >= 3)
		{
			Plan result = P_0;
			result.xcDurAhffyB(-1);
			return result;
		}
		if (P_0.zf2urTsnSXg() < 6)
		{
			Plan result = P_0;
			result.xcDurAhffyB(P_0.zf2urTsnSXg() + 1);
			return result;
		}
		return new Plan(0, P_0.x6durfbWKXT() + 1);
	}

	private void dtlHGf2ba6g(uint P_0, bool P_1)
	{
		CallbackScope42_0 CS_0024_003C_003E8__locals6 = new CallbackScope42_0();
		CS_0024_003C_003E8__locals6.fnPu5kapvOh = P_0;
		CS_0024_003C_003E8__locals6.Khnu5p5XgHB = this;
		Pet[] array = lEBH66sRm0j.Keys.Where(delegate(Pet p)
		{
			return p.k5qurCWkeHS() == CS_0024_003C_003E8__locals6.fnPu5kapvOh && CS_0024_003C_003E8__locals6.Khnu5p5XgHB.sagH6M4B0eb.GetValueOrDefault(CS_0024_003C_003E8__locals6.fnPu5kapvOh) != p.We7urRun3bX() && CS_0024_003C_003E8__locals6.Khnu5p5XgHB.V7LH6SIpEy9.GetValueOrDefault(p) > 0;
		}).ToArray();
		foreach (Pet me617UurmlAMbiIRupiM in array)
		{
			if (!pjAH6omq0hE.TryGetValue(me617UurmlAMbiIRupiM, out HashSet<Plan> value))
			{
				value = (pjAH6omq0hE[me617UurmlAMbiIRupiM] = new HashSet<Plan>(lEBH66sRm0j[me617UurmlAMbiIRupiM]));
			}
			HashSet<Plan> hashSet2 = value.Select(ehSHG1fYFnK).ToHashSet();
			if (!P_1 || fYyHG2FYu3V(me617UurmlAMbiIRupiM))
			{
				hashSet2.UnionWith(value);
			}
			lEBH66sRm0j[me617UurmlAMbiIRupiM] = hashSet2;
		}
	}

	private void XNMHGzrx3ad(uint P_0)
	{
		CallbackScope43_0 CS_0024_003C_003E8__locals2 = new CallbackScope43_0();
		CS_0024_003C_003E8__locals2.s7ku5AIvnLu = P_0;
		foreach (KeyValuePair<Pet, HashSet<Plan>> item in pjAH6omq0hE.Where<KeyValuePair<Pet, HashSet<Plan>>>((KeyValuePair<Pet, HashSet<Plan>> x) => x.Key.k5qurCWkeHS() == CS_0024_003C_003E8__locals2.s7ku5AIvnLu))
		{
			var (key, collection) = (KeyValuePair<Pet, HashSet<Plan>>)(item);
			lEBH66sRm0j[key] = new HashSet<Plan>(collection);
		}
	}

	private int lsEH6bSsZ2F(AttackResInfo P_0)
	{
		if (P_0.SkillId == 2434)
		{
			return 4;
		}
		uint skillId = P_0.SkillId;
		if (skillId == 3491)
		{
			goto IL_0088;
		}
		goto IL_00c1;
		IL_0097:
		bool flag = false;
		goto IL_0072;
		IL_00c1:
		if (skillId == 3911)
		{
			goto IL_0088;
		}
		goto IL_0097;
		IL_0088:
		flag = true;
		goto IL_0072;
		IL_0072:
		Match match = default(Match);
		char c = default(char);
		while (true)
		{
			IL_0072_2:
			object obj;
			if (!flag)
			{
				if (P_0.SkillId == 3268)
				{
					return Math.Clamp(2 + ((P_0.OffenseId == llAH6GUCbod.MyUin) ? llAH6GUCbod.RivalSpirits : llAH6GUCbod.MySpirits).Sum((SpiritState s) => s.GangB), 2, 5);
				}
				CombatCatalog? gIUH6DcE8na = GIUH6DcE8na;
				if (gIUH6DcE8na == null)
				{
					obj = null;
				}
				else
				{
					CombatSkill? combatSkill = gIUH6DcE8na.Skill(P_0.SkillId);
					if (combatSkill == null)
					{
						goto IL_0150;
					}
					obj = combatSkill.Description;
				}
				goto IL_0158;
			}
			int num = 16;
			while (true)
			{
				switch (num)
				{
				case 996:
					break;
				case 16:
					return 3;
				case 1:
					goto end_IL_0004;
				case 2:
				case 8:
					goto IL_0072_2;
				case 0:
					goto end_IL_0072;
				case 5:
					goto IL_009b;
				case 6:
					goto IL_00a5;
				case 4:
					goto IL_00c1;
				default:
					goto IL_0150;
				case 3:
					goto IL_0160;
				}
				continue;
				end_IL_0004:
				break;
			}
			goto IL_0057;
			IL_0165:
			match = Regex.Match((string)obj, "连续\\s*([2-9二三四五六七八九])\\s*回合发动");
			num = 5;
			goto IL_009b;
			IL_00a5:
			return 0;
			IL_0160:
			obj = "";
			goto IL_0165;
			IL_009b:
			if (!match.Success)
			{
				goto IL_00a5;
			}
			c = match.Groups[1].Value[0];
			if (char.IsAsciiDigit(c))
			{
				return c - 48;
			}
			goto IL_0057;
			IL_0150:
			obj = null;
			goto IL_0158;
			IL_0158:
			if (obj != null)
			{
				goto IL_0165;
			}
			goto IL_0160;
			IL_0057:
			return "〇一二三四五六七八九".IndexOf(c);
			end_IL_0072:
			break;
		}
		goto IL_0097;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null, Func<AttackResInfo, int, bool>? confirmedContinuation = null)
	{
		CallbackScope45_0 CS_0024_003C_003E8__locals62 = new CallbackScope45_0();
		CS_0024_003C_003E8__locals62.eIYu5zkwRsp = result;
		(uint, List<SpiritState>)[] array2 = default((uint, List<SpiritState>)[]);
		Pet key = default(Pet);
		int num5 = default(int);
		List<FightBlock>.Enumerator enumerator2 = default(List<FightBlock>.Enumerator);
		uint value2 = default(uint);
		int? num10 = default(int?);
		int num2 = default(int);
		bool flag4 = default(bool);
		bool flag5 = default(bool);
		int num12 = default(int);
		BuffAffect other = default(BuffAffect);
		while (CS_0024_003C_003E8__locals62.eIYu5zkwRsp.Round >= JG0H6JEyajZ && CS_0024_003C_003E8__locals62.eIYu5zkwRsp.Round >= llAH6GUCbod.Round)
		{
			if (lEBH66sRm0j.Count == 0)
			{
				goto IL_0c43;
			}
			goto IL_0c89;
			IL_0c89:
			GIUH6DcE8na = cat ?? GIUH6DcE8na;
			while (true)
			{
				IL_0bcf:
				if (sagH6M4B0eb.Count == 0)
				{
					beJHGpdm1i0(llAH6GUCbod.MyUin, (byte)llAH6GUCbod.MyActiveIndex);
					beJHGpdm1i0(llAH6GUCbod.RivalUin, (byte)llAH6GUCbod.RivalActiveIndex);
				}
				while (true)
				{
					IL_09fc:
					if (CS_0024_003C_003E8__locals62.eIYu5zkwRsp.Round != JG0H6JEyajZ)
					{
						while (true)
						{
							IL_0b64:
							if (CS_0024_003C_003E8__locals62.eIYu5zkwRsp.Round - JG0H6JEyajZ > 1)
							{
								a9eH6Yy6GAi = false;
							}
							while (true)
							{
								IL_0b7f:
								gFdH68kcuKo.Clear();
								while (true)
								{
									IL_0ca1:
									Pet[] array = (from x in MfLH6OpBNG1
										where x.Value < CS_0024_003C_003E8__locals62.eIYu5zkwRsp.Round
										select x.Key).ToArray();
									int num = 2;
									while (true)
									{
										switch (num)
										{
										case 1014:
											break;
										case 19:
											num2++;
											goto case 9;
										case 9:
										case 34:
											if (num2 < array.Length)
											{
												goto case 21;
											}
											JG0H6JEyajZ = CS_0024_003C_003E8__locals62.eIYu5zkwRsp.Round;
											Yj4H6c0MgTx.Clear();
											goto case 20;
										case 23:
											goto end_IL_0007;
										case 1:
										{
											(uint, List<SpiritState>) tuple = array2[num2];
											var (num3, _) = tuple;
											foreach (SpiritState item3 in tuple.Item2)
											{
												Pet me617UurmlAMbiIRupiM = new Pet(num3, (byte)item3.Index);
												V7LH6SIpEy9[me617UurmlAMbiIRupiM] = item3.Hp;
												wUlHGkuOf1V(me617UurmlAMbiIRupiM);
											}
											num2++;
											goto case 7;
										}
										case 12:
											goto IL_0976;
										case 10:
											pjAH6omq0hE.Clear();
											array2 = new(uint, List<SpiritState>)[2]
											{
												(llAH6GUCbod.MyUin, llAH6GUCbod.MySpirits),
												(llAH6GUCbod.RivalUin, llAH6GUCbod.RivalSpirits)
											};
											num2 = 0;
											goto case 7;
										case 26:
											goto IL_098e;
										case 8:
										case 11:
											goto IL_09fc;
										case 4:
											goto IL_0a22;
										case 7:
											if (num2 < array2.Length)
											{
												goto case 1;
											}
											goto IL_0a22;
										case 22:
											MfLH6OpBNG1.Remove(key);
											goto case 19;
										case 6:
											goto end_IL_09fc;
										case 2:
											num2 = 0;
											num = 34;
											goto case 9;
										case 21:
											key = array[num2];
											goto case 22;
										case 17:
											goto IL_0b64;
										case 3:
											goto IL_0b7f;
										case 20:
											JNyH6rHfXtn.Clear();
											ewYH65oIFKe.Clear();
											goto case 10;
										case 14:
											goto IL_0b9c;
										default:
											goto IL_0bcf;
										case 24:
											goto IL_0c2b;
										case 16:
											goto IL_0c43;
										case 0:
										case 5:
										case 18:
										case 25:
											return;
										case 15:
											goto IL_0ca1;
										}
										continue;
										end_IL_0007:
										break;
									}
									break;
								}
								break;
							}
							break;
						}
						goto IL_00b2;
					}
					goto IL_0a22;
					IL_098e:
					trace($"refraction round={JG0H6JEyajZ} sources={lEBH66sRm0j.Count}");
					return;
					IL_0a22:
					num5 = 0;
					goto IL_0c2b;
					IL_0c2b:
					enumerator2 = CS_0024_003C_003E8__locals62.eIYu5zkwRsp.Blocks.GetEnumerator();
					goto IL_00b2;
					IL_00b2:
					try
					{
						while (enumerator2.MoveNext())
						{
							while (true)
							{
								IL_0306:
								FightBlock current2 = enumerator2.Current;
								CallbackScope45_1 CS_0024_003C_003E8__locals64 = new CallbackScope45_1();
								while (true)
								{
									IL_0239:
									BuffAffect buffAffect = current2.Value as BuffAffect;
									while (true)
									{
										IL_062e:
										int num6;
										if (buffAffect == null)
										{
											while (true)
											{
												IL_046b:
												object value = current2.Value;
												CS_0024_003C_003E8__locals64.E3BuLgaaoHA = value as AttackResInfo;
												while (CS_0024_003C_003E8__locals64.E3BuLgaaoHA != null)
												{
													while (true)
													{
														IL_0206:
														num5++;
														while (uDlHGRsDG26(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId))
														{
															while (Yj4H6c0MgTx.Add(JsonSerializer.Serialize(CS_0024_003C_003E8__locals64.E3BuLgaaoHA)))
															{
																if (CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType == 1)
																{
																	num6 = 32;
																	goto IL_024c;
																}
																int num7 = 0;
																goto IL_0707;
																IL_024c:
																num7 = ((confirmedContinuation?.Invoke(CS_0024_003C_003E8__locals64.E3BuLgaaoHA, num5) ?? false) ? 1 : 0);
																goto IL_0707;
																IL_0707:
																Pet item = new Pet(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId, CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseIndex);
																if (num7 == 0 && CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType != 5 && gFdH68kcuKo.Add(JsonSerializer.Serialize(new
																{
																	CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId,
																	CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseIndex,
																	CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType,
																	CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId,
																	CS_0024_003C_003E8__locals64.E3BuLgaaoHA.DefenseId,
																	CS_0024_003C_003E8__locals64.E3BuLgaaoHA.DefenseIndex
																})))
																{
																	if (CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType == 2)
																	{
																		uint skillId = CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId;
																		if (skillId >= 1 && skillId <= 6)
																		{
																			WDgHGTSK6AA(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId, CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseIndex, (byte)CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId);
																		}
																	}
																	else if (!MfLH6OpBNG1.ContainsKey(new Pet(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId, CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseIndex)))
																	{
																		beJHGpdm1i0(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId, CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseIndex);
																	}
																	if (!MfLH6OpBNG1.ContainsKey(new Pet(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.DefenseId, CS_0024_003C_003E8__locals64.E3BuLgaaoHA.DefenseIndex)))
																	{
																		beJHGpdm1i0(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.DefenseId, CS_0024_003C_003E8__locals64.E3BuLgaaoHA.DefenseIndex);
																	}
																}
																if (num7 == 0 && !xDEHGsxug3M(CS_0024_003C_003E8__locals64.E3BuLgaaoHA))
																{
																	while (true)
																	{
																		IL_05ad:
																		byte skillType = CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType;
																		while (skillType >= 1)
																		{
																			while (skillType <= 4)
																			{
																				if (CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType != 1)
																				{
																					goto IL_02b7;
																				}
																				goto IL_0496;
																				IL_0496:
																				if (!hp3HG9PYM9H(CS_0024_003C_003E8__locals64.E3BuLgaaoHA))
																				{
																					break;
																				}
																				goto IL_02b7;
																				IL_02b7:
																				while (!ewYH65oIFKe.Contains(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId))
																				{
																					while (true)
																					{
																						IL_029d:
																						if (CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType == 1 && EN1H6Lf98KY.TryGetValue((item, CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId), out value2))
																						{
																							goto IL_0227;
																						}
																						int num8 = 0;
																						goto IL_0892;
																						IL_08ed:
																						object obj = null;
																						goto IL_0901;
																						IL_0227:
																						num8 = ((value2 >= JG0H6JEyajZ) ? 1 : 0);
																						goto IL_0892;
																						IL_0892:
																						bool flag = (byte)num8 != 0;
																						if (!flag)
																						{
																							goto IL_04f5;
																						}
																						goto IL_0899;
																						IL_04f5:
																						CombatCatalog? gIUH6DcE8na = GIUH6DcE8na;
																						if (gIUH6DcE8na == null)
																						{
																							goto IL_08ed;
																						}
																						obj = gIUH6DcE8na.Skill(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId);
																						goto IL_0901;
																						IL_0899:
																						if (CS_0024_003C_003E8__locals62.eIYu5zkwRsp.Blocks.Select((FightBlock x) => x.Value).OfType<AttackResInfo>().Any(delegate(AttackResInfo x)
																						{
																							if (x.OffenseId == CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId)
																							{
																								byte skillType2 = x.SkillType;
																								if (skillType2 >= 1 && skillType2 <= 4)
																								{
																									if (x.SkillType == 1)
																									{
																										if (!hp3HG9PYM9H(x))
																										{
																											goto IL_0063;
																										}
																									}
																									if (x.SkillId == CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId)
																									{
																										return x.SkillType != 1;
																									}
																									return true;
																								}
																							}
																							goto IL_0063;
																							IL_0063:
																							return false;
																						}))
																						{
																							goto end_IL_02b7;
																						}
																						goto IL_04f5;
																						IL_0901:
																						CombatSkill combatSkill = (CombatSkill)obj;
																						while (true)
																						{
																							IL_0255:
																							if (CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType == 1)
																							{
																								while (true)
																								{
																									IL_058e:
																									if (combatSkill == null)
																									{
																										goto IL_04dd;
																									}
																									int? num9 = combatSkill.DamageType;
																									goto IL_0914;
																									IL_04dd:
																									num10 = null;
																									goto IL_0532;
																									IL_0914:
																									int? num11 = num9;
																									while (true)
																									{
																										IL_01de:
																										bool flag2;
																										if (num11.HasValue)
																										{
																											num2 = num11.GetValueOrDefault();
																											if ((uint)(num2 - 1) <= 1u)
																											{
																												flag2 = true;
																												num6 = 49;
																												goto IL_0625;
																											}
																										}
																										goto IL_0670;
																										IL_0670:
																										flag2 = false;
																										goto IL_0625;
																										IL_0625:
																										while (true)
																										{
																											IL_0625_2:
																											bool flag3 = flag2;
																											while (true)
																											{
																												IL_0551:
																												if (!flag3)
																												{
																													while (true)
																													{
																														IL_059a:
																														uint skillId = CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId;
																														while (true)
																														{
																															IL_04ac:
																															if (skillId - 3939 <= 2)
																															{
																																num6 = 44;
																																while (true)
																																{
																																	switch (num6)
																																	{
																																	case 1038:
																																		break;
																																	case 13:
																																		goto end_IL_00b9;
																																	case 15:
																																		goto IL_01de;
																																	case 50:
																																		goto end_IL_0255;
																																	case 14:
																																		goto IL_0227;
																																	case 6:
																																		goto IL_0239;
																																	case 32:
																																		goto IL_024c;
																																	case 36:
																																		goto IL_0255;
																																	default:
																																		goto IL_0290;
																																	case 17:
																																		goto IL_029d;
																																	case 22:
																																		goto IL_02b7_2;
																																	case 18:
																																	case 29:
																																		goto IL_02d5;
																																	case 41:
																																		goto IL_0306;
																																	case 10:
																																		goto IL_0314;
																																	case 3:
																																		goto IL_046b;
																																	case 47:
																																		goto IL_0476;
																																	case 42:
																																		goto IL_048d;
																																	case 20:
																																		goto IL_0496;
																																	case 24:
																																		goto IL_04ac;
																																	case 2:
																																	case 7:
																																		goto IL_04d4;
																																	case 25:
																																		goto IL_04dd;
																																	case 40:
																																		goto IL_0507;
																																	case 8:
																																		goto IL_0518;
																																	case 38:
																																		goto IL_0532;
																																	case 16:
																																		goto end_IL_02b7;
																																	case 33:
																																		goto IL_0551;
																																	case 44:
																																		flag4 = true;
																																		goto IL_061c;
																																	case 46:
																																		goto IL_0562;
																																	case 39:
																																		goto IL_058e;
																																	case 45:
																																		goto IL_059a;
																																	case 0:
																																		goto IL_05ad;
																																	case 19:
																																		goto IL_05c0;
																																	case 58:
																																		goto IL_05ce;
																																	case 28:
																																		goto end_IL_05fd;
																																	case 31:
																																		goto IL_05fd;
																																	case 5:
																																		goto IL_061c;
																																	case 35:
																																	case 49:
																																		goto IL_0625_2;
																																	case 1:
																																		goto IL_062e;
																																	case 26:
																																		goto IL_063b;
																																	case 12:
																																		goto IL_065a;
																																	case 4:
																																		goto IL_0670;
																																	case 21:
																																		goto IL_0675;
																																	case 34:
																																		goto IL_067f;
																																	case 48:
																																		goto IL_069a;
																																	case 27:
																																		goto IL_06bf;
																																	case 23:
																																		goto IL_06ed;
																																	case 30:
																																		goto IL_06f9;
																																	case 37:
																																		goto IL_0899;
																																	case 43:
																																		goto IL_08ed;
																																	case 11:
																																		goto IL_091b;
																																	}
																																	continue;
																																	end_IL_00b9:
																																	break;
																																}
																																break;
																															}
																															flag4 = false;
																															goto IL_061c;
																															IL_061c:
																															flag3 = flag4;
																															goto IL_048d;
																														}
																														break;
																													}
																													break;
																												}
																												goto IL_048d;
																												IL_091b:
																												dtlHGf2ba6g(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId, flag5 && !flag);
																												goto IL_02d5;
																												IL_048d:
																												flag5 = flag3;
																												goto IL_0562;
																												IL_0562:
																												if (!flag5)
																												{
																													goto IL_065a;
																												}
																												goto IL_091b;
																												IL_065a:
																												if (combatSkill != null)
																												{
																													goto IL_04d4;
																												}
																												goto IL_067f;
																												IL_067f:
																												if (CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId == 3938)
																												{
																													goto IL_04d4;
																												}
																												goto IL_091b;
																												IL_04d4:
																												if (flag)
																												{
																													goto IL_02d5;
																												}
																												goto IL_0476;
																												IL_0476:
																												XNMHGzrx3ad(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId);
																												goto IL_02d5;
																											}
																											break;
																										}
																										break;
																									}
																									break;
																									IL_0532:
																									num9 = num10;
																									goto IL_0914;
																								}
																								goto IL_01c7;
																							}
																							goto IL_02d5;
																							IL_0675:
																							if (num12 <= 1)
																							{
																								goto end_IL_02b7;
																							}
																							goto IL_06bf;
																							IL_02d5:
																							if (flag)
																							{
																								goto end_IL_02b7;
																							}
																							goto IL_0314;
																							IL_0314:
																							if (CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType != 1)
																							{
																								goto IL_01c7;
																							}
																							goto IL_0518;
																							IL_01c7:
																							XNMHGzrx3ad(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId);
																							goto IL_0518;
																							IL_0518:
																							ewYH65oIFKe.Add(CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId);
																							goto IL_0507;
																							IL_0507:
																							if (CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType != 1)
																							{
																								goto end_IL_02b7;
																							}
																							num12 = lsEH6bSsZ2F(CS_0024_003C_003E8__locals64.E3BuLgaaoHA);
																							goto IL_0675;
																							IL_06bf:
																							EN1H6Lf98KY[(item, CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId)] = (uint)((int)JG0H6JEyajZ + num12 - 1);
																							goto end_IL_02b7;
																							end_IL_0255:
																							break;
																						}
																						break;
																					}
																					goto IL_0206;
																					end_IL_02b7:
																					break;
																					IL_02b7_2:;
																				}
																				break;
																				IL_06f9:;
																			}
																			break;
																			IL_0290:;
																		}
																		break;
																	}
																}
																using (List<AttackAffect>.Enumerator enumerator3 = CS_0024_003C_003E8__locals64.E3BuLgaaoHA.AttackAffects.GetEnumerator())
																{
																	while (enumerator3.MoveNext())
																	{
																		AttackAffect current3 = enumerator3.Current;
																		string item2 = JsonSerializer.Serialize(new
																		{
																			CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseId,
																			CS_0024_003C_003E8__locals64.E3BuLgaaoHA.OffenseIndex,
																			CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillType,
																			CS_0024_003C_003E8__locals64.E3BuLgaaoHA.SkillId,
																			current3.Id,
																			current3.Index,
																			current3.IsPp,
																			current3.HpVar,
																			current3.HasAllHp,
																			current3.AllSpiritsHp
																		});
																		if (!JNyH6rHfXtn.Add(item2))
																		{
																			continue;
																		}
																		oGWH6yR35MK(current3.Id, current3.Index, current3.HpVar, current3.IsPp);
																		if (current3.HasAllHp)
																		{
																			for (int num13 = 0; num13 < Math.Min(6, current3.AllSpiritsHp.Count); num13++)
																			{
																				V7LH6SIpEy9[new Pet(current3.Id, (byte)(num13 + 1))] = current3.AllSpiritsHp[num13];
																			}
																		}
																	}
																}
																break;
																end_IL_05fd:
																break;
																IL_05fd:;
															}
															break;
															IL_063b:;
														}
														break;
													}
													break;
													IL_069a:;
												}
												break;
											}
											break;
										}
										num6 = 58;
										goto IL_05ce;
										IL_05c0:
										other = buffAffect.Other;
										goto IL_06ed;
										IL_06ed:
										if (other != null)
										{
											oGWH6yR35MK(other.Id, other.Index, other.HpVar);
										}
										break;
										IL_05ce:
										oGWH6yR35MK(buffAffect.Id, buffAffect.Index, buffAffect.HpVar);
										goto IL_05c0;
									}
									break;
								}
								break;
							}
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					goto IL_0b9c;
					IL_0b9c:
					bvHH6udX0W7();
					goto IL_0976;
					IL_0976:
					if (trace == null)
					{
						return;
					}
					goto IL_098e;
					end_IL_09fc:
					break;
				}
				break;
			}
			continue;
			IL_0c43:
			if (!llAH6GUCbod.MySpirits.Concat(llAH6GUCbod.RivalSpirits).Any(delegate(SpiritState s)
			{
				bool flag6 = s.TalentId == 132;
				if (!flag6)
				{
					uint id = s.Id;
					bool flag7;
					if (id - 3422 > 1)
					{
						flag7 = false;
					}
					else
					{
						flag7 = true;
					}
					flag6 = flag7;
				}
				return flag6;
			}))
			{
				break;
			}
			goto IL_0c89;
		}
	}

	private void oGWH6yR35MK(uint P_0, byte P_1, HpVar P_2, bool P_3 = false)
	{
		if (P_2.HitTimes > 0)
		{
		}
		else if (P_3 || P_2.HpV == 0)
		{
			return;
		}
		V7LH6SIpEy9[new Pet(P_0, P_1)] = P_2.HpLeft;
	}

	private static string tkYH6g3eldO(IEnumerable<int> P_0)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		if (array[0] < 0)
		{
			return "待确认（已满3次，后续光彩规则未公开）";
		}
		if (array.Length != 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
			defaultInterpolatedStringHandler.AppendFormatted(array[0]);
			defaultInterpolatedStringHandler.AppendLiteral("～");
			defaultInterpolatedStringHandler.AppendFormatted(array[^1]);
			defaultInterpolatedStringHandler.AppendLiteral("（待确认）");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return array[0].ToString();
	}

	public (int GlowMin, int GlowMax, int TimesMin, int TimesMax)? Read(uint uid, byte index)
	{
		if (!lEBH66sRm0j.TryGetValue(new Pet(uid, index), out HashSet<Plan> value))
		{
			return null;
		}
		return (value.Min((Plan x) => x.zf2urTsnSXg()), value.Max((Plan x) => x.zf2urTsnSXg()), value.Min((Plan x) => x.x6durfbWKXT()), value.Max((Plan x) => x.x6durfbWKXT()));
	}

	private void lo7H6HPJldd()
	{
		foreach (SpiritState item in llAH6GUCbod.MySpirits.Concat(llAH6GUCbod.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("refraction/", StringComparison.Ordinal)).ToArray();
			int num2 = 0;
			for (; num2 < array.Length; num2++)
			{
				string key = array[num2];
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private int[]? WmdH60SZ2cb(Pet P_0)
	{
		SpiritState spiritState = e75HGQq210V(P_0);
		if (spiritState == null || spiritState.Id == 0)
		{
			return null;
		}
		CombatCatalog? gIUH6DcE8na = GIUH6DcE8na;
		if (gIUH6DcE8na == null)
		{
			return null;
		}
		return gIUH6DcE8na.Spirit(spiritState.Id)?.Features;
	}

	private static bool eFkH6EXV7Ge(int[]? P_0)
	{
		if (P_0 != null && P_0.Length > 0)
		{
			return P_0.All((int id) => id >= 1 && id <= AttrChart.Names.Length);
		}
		return false;
	}

	private bool bvHH6udX0W7()
	{
		int num = 2;
		Dictionary<Pet, HashSet<Plan>>.Enumerator enumerator = default(Dictionary<Pet, HashSet<Plan>>.Enumerator);
		string text = default(string);
		while (true)
		{
			switch (num)
			{
			case 990:
				continue;
			default:
				lo7H6HPJldd();
				enumerator = lEBH66sRm0j.GetEnumerator();
				break;
			case 2:
				text = string.Join('|', lEBH66sRm0j.Keys.Select((Pet P_0) => e75HGQq210V(P_0)?.TalentDisplayMarks.GetValueOrDefault("refraction/self")?.Tip));
				goto default;
			case 0:
				break;
			}
			break;
		}
		try
		{
			while (enumerator.MoveNext())
			{
				CallbackScope52_0 CS_0024_003C_003E8__locals13 = new CallbackScope52_0();
				enumerator.Current.Deconstruct(out var key, out var value);
				CS_0024_003C_003E8__locals13.rj3uL0CL6YK = key;
				HashSet<Plan> source = value;
				SpiritState spiritState = e75HGQq210V(CS_0024_003C_003E8__locals13.rj3uL0CL6YK);
				if (spiritState == null)
				{
					continue;
				}
				int[][] array = BFYH6xFHWy0.Where((Pet x) => x.k5qurCWkeHS() == CS_0024_003C_003E8__locals13.rj3uL0CL6YK.k5qurCWkeHS() && x != CS_0024_003C_003E8__locals13.rj3uL0CL6YK).Select(WmdH60SZ2cb).ToArray();
				int[] array2 = array.SelectMany((int[] types) => types ?? Array.Empty<int>()).Where(delegate(int id)
				{
					return id >= 1 && id <= 18;
				}).Distinct()
					.Order()
					.ToArray();
				bool flag = a9eH6Yy6GAi && array.All(eFkH6EXV7Ge);
				string text2 = $"光彩：{tkYH6g3eldO(source.Select((Plan x) => x.zf2urTsnSXg()))}层\n折射：{tkYH6g3eldO(source.Select((Plan x) => x.x6durfbWKXT()))} / 3次（全局保留）";
				text2 += $"\n折射回复效果加成：+{tkYH6g3eldO(source.Select((Plan x) => x.x6durfbWKXT() * 5))}%\n主动威力技能加成：+{tkYH6g3eldO(source.Select((Plan x) => x.x6durfbWKXT() * 30))}点威力。";
				text2 += "\n第1/2/3次折射依次获得魔攻/速度/双防强化；再次登场对应等级不足1时置为1。实际等级仍读取服务端。";
				text2 += "\n自身在场下存活时，队友每次主动使用威力技能获得1光彩，7层清空并折射；续段不当成新主动。";
				text2 = text2 + $"\n已观察登场队友：{array.Length}只；已确认的非神属性：" + ((array2.Length != 0) ? string.Join('/', array2.Select(AttrChart.Name)) : (flag ? "无" : "待确认"));
				text2 += "\n折射≥1次后，主动光系技能才使用已登场队友属性关系并重置对手正强化；最多达2倍克制，克制效果可无视星云。记录只放自身血脉，不给对手画常驻减益。";
				if (fYyHG2FYu3V(CS_0024_003C_003E8__locals13.rj3uL0CL6YK))
				{
					text2 += "\n对方血脉未公开：以上保留携带/未携带候选。";
				}
				int[] array3 = (from x in source
					where x.zf2urTsnSXg() >= 0
					select x.zf2urTsnSXg()).ToArray();
				string text3 = PetSlotListFormatter.gKtgCpeKWUS(array3);
				if (source.Any((Plan x) => x.zf2urTsnSXg() < 0))
				{
					text3 = ((array3.Length == 0) ? "" : (text3 + "或")) + "满折射后未记录";
				}
				string text4 = (fYyHG2FYu3V(CS_0024_003C_003E8__locals13.rj3uL0CL6YK) ? "携带时·" : "") + "光彩" + text3 + "·折射" + PetSlotListFormatter.tXVgCTWAK91(source.Select((Plan x) => x.x6durfbWKXT()), 3);
				if (!fYyHG2FYu3V(CS_0024_003C_003E8__locals13.rj3uL0CL6YK) && source.All((Plan plan) => plan.x6durfbWKXT() >= 1))
				{
					CallbackScope52_1 CS_0024_003C_003E8__locals16 = new CallbackScope52_1();
					uint num3 = ((CS_0024_003C_003E8__locals13.rj3uL0CL6YK.k5qurCWkeHS() == llAH6GUCbod.MyUin) ? llAH6GUCbod.RivalUin : llAH6GUCbod.MyUin);
					Pet me617UurmlAMbiIRupiM = new Pet(num3, yILHGAaExPF(num3));
					CS_0024_003C_003E8__locals16.c8suLuNZixs = WmdH60SZ2cb(me617UurmlAMbiIRupiM);
					object obj;
					if (!flag)
					{
						obj = "";
					}
					else
					{
						obj = "属性[" + ((array2.Length == 0) ? "无" : string.Join("、", array2.Select(AttrChart.Name))) + "]";
					}
					string text5 = (string)obj;
					if (CS_0024_003C_003E8__locals16.c8suLuNZixs != null && CS_0024_003C_003E8__locals16.c8suLuNZixs.Length > 0 && V7LH6SIpEy9.GetValueOrDefault(me617UurmlAMbiIRupiM) > 0)
					{
						bool flag2 = array2.Any(delegate(int atk)
						{
							CallbackScope52_2 CS_0024_003C_003E8__locals17 = new CallbackScope52_2();
							CS_0024_003C_003E8__locals17.HbKuLPplfyY = atk;
							return CS_0024_003C_003E8__locals16.c8suLuNZixs.Any((int def) => AttrChart.Of(CS_0024_003C_003E8__locals17.HbKuLPplfyY, def) > 0);
						});
						if (flag2 || (flag && eFkH6EXV7Ge(CS_0024_003C_003E8__locals16.c8suLuNZixs)))
						{
							text5 = text5 + ((text5.Length > 0) ? "·" : "") + (flag2 ? "修正克制(+1)" : "修正(0)");
						}
					}
					if (text5.Length > 0)
					{
						text4 = text4 + "·" + text5;
						text2 = text2 + "\n主动光系技能：" + text5;
					}
				}
				spiritState.TalentDisplayMarks["refraction/self"] = new TalentDisplayMark("refraction", text2, null, HoverOnly: true, text4);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return text != string.Join('|', lEBH66sRm0j.Keys.Select((Pet P_0) => e75HGQq210V(P_0)?.TalentDisplayMarks.GetValueOrDefault("refraction/self")?.Tip));
	}

	[CompilerGenerated]
	private string FnRH6KYqT35(Pet P_0)
	{
		return e75HGQq210V(P_0)?.TalentDisplayMarks.GetValueOrDefault("refraction/self")?.Tip;
	}

	[CompilerGenerated]
	private string vlQH6P9usUd(Pet P_0)
	{
		return e75HGQq210V(P_0)?.TalentDisplayMarks.GetValueOrDefault("refraction/self")?.Tip;
	}

	static RefractionMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
