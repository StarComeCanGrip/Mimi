using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class FightSettlementContext
{
	internal struct Death(int P_0, int P_1, AttackResInfo? P_2, BuffAffect? P_3, uint P_4, byte P_5, bool P_6 = true) : IEquatable<Death>
	{
		[CompilerGenerated]
		private int KExEcRBZVNS = P_0;

		[CompilerGenerated]
		private int hn7EcQMe9Rs = P_1;

		[CompilerGenerated]
		private AttackResInfo? NBNEcNv8mL6 = P_2;

		[CompilerGenerated]
		private BuffAffect? uwaEc23Xg9Z = P_3;

		[CompilerGenerated]
		private uint TqPEc9mqkP6 = P_4;

		[CompilerGenerated]
		private byte PkjEckWebsx = P_5;

		[CompilerGenerated]
		private bool r6cEcpZafUG = P_6;

		[SpecialName]
		[CompilerGenerated]
		public int N8bEcFP0wlm()
		{
			return KExEcRBZVNS;
		}

		[SpecialName]
		[CompilerGenerated]
		public void pnqEc7OLvyE(int P_0)
		{
			KExEcRBZVNS = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int WQTEcabDvPS()
		{
			return hn7EcQMe9Rs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sdHEc3V19h4(int P_0)
		{
			hn7EcQMe9Rs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public AttackResInfo? PSPEclgDSJi()
		{
			return NBNEcNv8mL6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xSqEcIWfdek(AttackResInfo? P_0)
		{
			NBNEcNv8mL6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public BuffAffect? DojEcqwTlkX()
		{
			return uwaEc23Xg9Z;
		}

		[SpecialName]
		[CompilerGenerated]
		public void f04EcvQmhrW(BuffAffect? P_0)
		{
			uwaEc23Xg9Z = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint iAFEcjNFDrF()
		{
			return TqPEc9mqkP6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TM5EcZViU09(uint P_0)
		{
			TqPEc9mqkP6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte QXPEcmSreBk()
		{
			return PkjEckWebsx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void kDqEctYZDgS(byte P_0)
		{
			PkjEckWebsx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool PEfEcC9EoTD()
		{
			return r6cEcpZafUG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void EK6Ech28o6a(bool P_0)
		{
			r6cEcpZafUG = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Death");
			stringBuilder.Append(" { ");
			if (dh7EceQWrhG(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool dh7EceQWrhG(StringBuilder P_0)
		{
			P_0.Append("Block = ");
			P_0.Append(N8bEcFP0wlm().ToString());
			P_0.Append(", Order = ");
			P_0.Append(WQTEcabDvPS().ToString());
			P_0.Append(", Action = ");
			P_0.Append(PSPEclgDSJi());
			P_0.Append(", Buff = ");
			P_0.Append(DojEcqwTlkX());
			P_0.Append(", Uin = ");
			P_0.Append(iAFEcjNFDrF().ToString());
			P_0.Append(", Index = ");
			P_0.Append(QXPEcmSreBk().ToString());
			P_0.Append(", OnField = ");
			P_0.Append(PEfEcC9EoTD().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Death P_0, Death P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Death P_0, Death P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<int>.Default.GetHashCode(KExEcRBZVNS) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(hn7EcQMe9Rs)) * -1521134295 + EqualityComparer<AttackResInfo>.Default.GetHashCode(NBNEcNv8mL6)) * -1521134295 + EqualityComparer<BuffAffect>.Default.GetHashCode(uwaEc23Xg9Z)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(TqPEc9mqkP6)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(PkjEckWebsx)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(r6cEcpZafUG);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Death)
			{
				return Equals((Death)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Death P_0)
		{
			if (EqualityComparer<int>.Default.Equals(KExEcRBZVNS, P_0.KExEcRBZVNS) && EqualityComparer<int>.Default.Equals(hn7EcQMe9Rs, P_0.hn7EcQMe9Rs) && EqualityComparer<AttackResInfo>.Default.Equals(NBNEcNv8mL6, P_0.NBNEcNv8mL6) && EqualityComparer<BuffAffect>.Default.Equals(uwaEc23Xg9Z, P_0.uwaEc23Xg9Z) && EqualityComparer<uint>.Default.Equals(TqPEc9mqkP6, P_0.TqPEc9mqkP6) && EqualityComparer<byte>.Default.Equals(PkjEckWebsx, P_0.PkjEckWebsx))
			{
				return EqualityComparer<bool>.Default.Equals(r6cEcpZafUG, P_0.r6cEcpZafUG);
			}
			return false;
		}

		[CompilerGenerated]
		public void D9lEciE62lm(out int P_0, out int P_1, out AttackResInfo? P_2, out BuffAffect? P_3, out uint P_4, out byte P_5, out bool P_6)
		{
			P_0 = N8bEcFP0wlm();
			P_1 = WQTEcabDvPS();
			P_2 = PSPEclgDSJi();
			P_3 = DojEcqwTlkX();
			P_4 = iAFEcjNFDrF();
			P_5 = QXPEcmSreBk();
			P_6 = PEfEcC9EoTD();
		}

		static Death()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Receipt : IEquatable<Receipt>
	{
		[CompilerGenerated]
		private readonly object WnsEr0G94dr;

		[CompilerGenerated]
		private readonly int OjXErE46mWF;

		[CompilerGenerated]
		private bool vHaEruFl8Et;

		public object Effect
		{
			[CompilerGenerated]
			get
			{
				return WnsEr0G94dr;
			}
			[CompilerGenerated]
			init
			{
				WnsEr0G94dr = value;
			}
		}

		public int Slot
		{
			[CompilerGenerated]
			get
			{
				return OjXErE46mWF;
			}
			[CompilerGenerated]
			init
			{
				OjXErE46mWF = value;
			}
		}

		public Receipt(object P_0, int P_1, bool P_2)
		{
			WnsEr0G94dr = P_0;
			OjXErE46mWF = P_1;
			vHaEruFl8Et = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool SBOErydii05()
		{
			return vHaEruFl8Et;
		}

		[SpecialName]
		[CompilerGenerated]
		public void zlWErgUM0xT(bool P_0)
		{
			vHaEruFl8Et = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Receipt");
			stringBuilder.Append(" { ");
			if (MCWEcTeVJQb(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool MCWEcTeVJQb(StringBuilder P_0)
		{
			P_0.Append("Effect = ");
			P_0.Append(Effect);
			P_0.Append(", Slot = ");
			P_0.Append(Slot.ToString());
			P_0.Append(", Team = ");
			P_0.Append(SBOErydii05().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Receipt P_0, Receipt P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Receipt P_0, Receipt P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<object>.Default.GetHashCode(WnsEr0G94dr) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OjXErE46mWF)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vHaEruFl8Et);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Receipt)
			{
				return Equals((Receipt)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Receipt P_0)
		{
			if (EqualityComparer<object>.Default.Equals(WnsEr0G94dr, P_0.WnsEr0G94dr) && EqualityComparer<int>.Default.Equals(OjXErE46mWF, P_0.OjXErE46mWF))
			{
				return EqualityComparer<bool>.Default.Equals(vHaEruFl8Et, P_0.vHaEruFl8Et);
			}
			return false;
		}

		[CompilerGenerated]
		public void eVsEcA0eE8A(out object P_0, out int P_1, out bool P_2)
		{
			P_0 = Effect;
			P_1 = Slot;
			P_2 = SBOErydii05();
		}

		static Receipt()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope23_0
	{
		public ContinuationEffectNotice xAaEr4657xA;

		static CallbackScope23_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope25_0
	{
		public FightSettlementContext GMLEra1l0H2;

		public Dictionary<(uint, int), int> fBCEr3pfpWR;

		public CombatModel jAeErVw0PR9;

		public Dictionary<uint, int> POnErlcUWQk;

		public int tsfErI1cFLe;

		public Dictionary<(uint, int), (Death, List<Receipt>)> jjsErWjihlm;

		public int rkBErqDILs4;

		public AttackResInfo TdYErvJxrVP;

		public Dictionary<uint, int> wYcErBy5xDl;

		public AttackResInfo iHJErjyQN4P;

		public Death ERUErZrb6jQ;

		internal void DJhEreb0vPV(Death death)
		{
			FightSettlementContext fightSettlementContext = GMLEra1l0H2;
			(fightSettlementContext.A9FgUk6pmqv ?? (fightSettlementContext.A9FgUk6pmqv = new List<Death>())).Add(death);
			if (!death.PEfEcC9EoTD())
			{
				return;
			}
			Death? j7ZgU9wMmhN = GMLEra1l0H2.J7ZgU9wMmhN;
			if (j7ZgU9wMmhN.HasValue)
			{
				Death valueOrDefault = j7ZgU9wMmhN.GetValueOrDefault();
				if (death.N8bEcFP0wlm() >= valueOrDefault.N8bEcFP0wlm())
				{
					return;
				}
			}
			GMLEra1l0H2.J7ZgU9wMmhN = death;
		}

		internal void bjREribVu28(uint uid, int index, int value, object effect, bool team = false)
		{
			(uint, int) key = (uid, index);
			if (!fBCEr3pfpWR.TryGetValue(key, out var value2))
			{
				return;
			}
			if (!team)
			{
				CombatModel combatModel = jAeErVw0PR9;
				if (combatModel != null && combatModel.DedupDeath && value2 == 0 && effect is AttackAffect { HpVar: { HitTimes: >0, HpV: <=0 } })
				{
					return;
				}
			}
			fBCEr3pfpWR[key] = value;
			if (POnErlcUWQk != null && value2 > 0 && value == 0)
			{
				POnErlcUWQk[uid] = tsfErI1cFLe;
			}
			if (value > 0)
			{
				if (jjsErWjihlm.Remove(key, out var value3) && value3.Item1.PEfEcC9EoTD())
				{
					FightSettlementContext fightSettlementContext = GMLEra1l0H2;
					(fightSettlementContext.yTSgU2Mqgg3 ?? (fightSettlementContext.yTSgU2Mqgg3 = new HashSet<Receipt>())).UnionWith(value3.Item2);
				}
				return;
			}
			if (value2 <= 0)
			{
				if (jjsErWjihlm.TryGetValue(key, out var value4))
				{
					value4.Item2.Add(new Receipt(effect, index, team));
				}
				return;
			}
			Dictionary<(uint, int), (Death, List<Receipt>)> dictionary = jjsErWjihlm;
			Death item = new Death(rkBErqDILs4, tsfErI1cFLe, TdYErvJxrVP, effect as BuffAffect, uid, (byte)index, wYcErBy5xDl[uid] == index);
			int num = 1;
			List<Receipt> list = new List<Receipt>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<Receipt> span = CollectionsMarshal.AsSpan(list);
			int index2 = 0;
			span[index2] = new Receipt(effect, index, team);
			dictionary[key] = (item, list);
		}

		internal void pfCErFphRrl(BuffAffect buff)
		{
			if (buff.HpVar.HitTimes > 0 || buff.HpVar.HpLeft > 0)
			{
				bjREribVu28(buff.Id, buff.Index, buff.HpVar.HpLeft, buff);
			}
			BuffAffect other = buff.Other;
			if (other != null)
			{
				pfCErFphRrl(other);
			}
		}

		internal void BwsEr7b3xS2(AttackResInfo head, uint uid)
		{
			int num = wYcErBy5xDl[uid];
			int num2 = jAeErVw0PR9?.pgCgvcQMYPb(head, uid, num) ?? ((head.OffenseId == uid) ? ((int)((head.SkillType == 2) ? head.SkillId : head.OffenseIndex)) : ((head.DefenseId != uid) ? num : head.DefenseIndex));
			int num3 = num2;
			if (num != num3 && fBCEr3pfpWR.ContainsKey((uid, num3)))
			{
				if (jjsErWjihlm.Remove((uid, num), out var value))
				{
					DJhEreb0vPV(value.Item1);
				}
				wYcErBy5xDl[uid] = num3;
			}
		}

		static CallbackScope25_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope25_1
	{
		public uint df8ErmKPtK3;

		static CallbackScope25_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope25_2
	{
		public AttackResInfo rxKErwOVNyB;

		static CallbackScope25_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private HashSet<Receipt>? yTSgU2Mqgg3;

	private Death? J7ZgU9wMmhN;

	private List<Death>? A9FgUk6pmqv;

	[CompilerGenerated]
	private int? LxdgUp6BcoB;

	private HashSet<int>? gS8gUsy2A9f;

	private (uint, byte, uint, ushort[], int, int)? KK8gUTeYoes;

	private HashSet<(uint, byte)>? aTigUA47NSe;

	private HashSet<BuffAffect>? cBvgU1aR7Nx;

	[SpecialName]
	internal IReadOnlyList<Death> xmKgUmDnQNx()
	{
		if (A9FgUk6pmqv != null)
		{
			return A9FgUk6pmqv;
		}
		return Array.Empty<Death>();
	}

	[SpecialName]
	[CompilerGenerated]
	internal int? CHvgUwSJQh3()
	{
		return LxdgUp6BcoB;
	}

	[SpecialName]
	[CompilerGenerated]
	private void yZBgUCJFyZG(int? P_0)
	{
		LxdgUp6BcoB = P_0;
	}

	[SpecialName]
	internal bool eXfgUXlYe6X()
	{
		return CHvgUwSJQh3().HasValue;
	}

	internal bool B8VgUVEvgv7(int P_0)
	{
		return gS8gUsy2A9f?.Contains(P_0) ?? false;
	}

	internal bool w1OgUlib71B(uint P_0, byte P_1)
	{
		return aTigUA47NSe?.Contains((P_0, P_1)) ?? false;
	}

	internal bool? I5mgUI3YUQl(uint P_0, byte P_1, uint P_2)
	{
		(uint, byte, uint, ushort[], int, int)? kK8gUTeYoes = KK8gUTeYoes;
		if (kK8gUTeYoes.HasValue)
		{
			(uint, byte, uint, ushort[], int, int) valueOrDefault = kK8gUTeYoes.GetValueOrDefault();
			if (P_0 == valueOrDefault.Item1 && P_1 == valueOrDefault.Item2 && P_2 != valueOrDefault.Item3)
			{
				int num = SpiritState.AXogiNLiqm9(valueOrDefault.Item4, P_2);
				if (num >= 0 && num != valueOrDefault.Item6)
				{
					return num < valueOrDefault.Item6;
				}
				return null;
			}
		}
		return null;
	}

	[SpecialName]
	internal bool ghFgUQqgkFF()
	{
		return J7ZgU9wMmhN.HasValue;
	}

	internal bool zd7gUWanvpd(object P_0, int P_1, bool P_2 = false)
	{
		return yTSgU2Mqgg3?.Contains(new Receipt(P_0, P_1, P_2)) ?? false;
	}

	internal bool xrRgUqoOviR(int P_0, uint P_1, byte P_2, uint P_3)
	{
		if (!B8VgUVEvgv7(P_0))
		{
			Death? j7ZgU9wMmhN = J7ZgU9wMmhN;
			if (j7ZgU9wMmhN.HasValue)
			{
				Death valueOrDefault = j7ZgU9wMmhN.GetValueOrDefault();
				if (P_0 >= valueOrDefault.WQTEcabDvPS())
				{
					if (valueOrDefault.N8bEcFP0wlm() > 0 && P_0 == valueOrDefault.WQTEcabDvPS())
					{
						AttackResInfo attackResInfo = valueOrDefault.PSPEclgDSJi();
						if (attackResInfo != null && P_1 == attackResInfo.OffenseId && P_2 == attackResInfo.OffenseIndex)
						{
							return P_3 == attackResInfo.SkillId;
						}
					}
					return false;
				}
			}
			return true;
		}
		return false;
	}

	internal bool KI5gUvN5i5W(ContinuationEffectNotice P_0)
	{
		Death? death = null;
		Death death2 = default(Death);
		object obj = null;
		(uint, byte)? tuple = null;
		bool? flag = null;
		bool result = false;
		Death death3 = default(Death);
		AttackResInfo attackResInfo = null;
		BuffAffect buffAffect = null;
		(uint, byte) tuple2 = default((uint, byte));
		bool flag2 = false;
		Death death4 = default(Death);
		(uint, byte, uint, ushort[], int, int)? tuple3 = null;
		while (true)
		{
			CallbackScope23_0 CS_0024_003C_003E8__locals38 = new CallbackScope23_0();
			while (true)
			{
				CS_0024_003C_003E8__locals38.xAaEr4657xA = P_0;
				while (true)
				{
					IL_0085:
					uint skillId;
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder >= CHvgUwSJQh3())
					{
						skillId = CS_0024_003C_003E8__locals38.xAaEr4657xA.SkillId;
						goto IL_0512;
					}
					if (!CS_0024_003C_003E8__locals38.xAaEr4657xA.OnDeath)
					{
						death = J7ZgU9wMmhN;
						goto IL_092b;
					}
					bool flag3 = !eXfgUXlYe6X();
					goto IL_01c3;
					IL_0760:
					if (buffAffect != null)
					{
						goto IL_07dd;
					}
					obj = CS_0024_003C_003E8__locals38.xAaEr4657xA.PZRg2EjGBCr();
					goto IL_0946;
					IL_07dd:
					if (buffAffect != death2.DojEcqwTlkX())
					{
						goto IL_0a19;
					}
					return true;
					IL_0a19:
					return cBvgU1aR7Nx?.Contains(buffAffect) ?? false;
					IL_081c:
					if (!flag3)
					{
						goto IL_0909;
					}
					goto IL_0830;
					IL_01c3:
					if (!flag3)
					{
						goto IL_081c;
					}
					skillId = CS_0024_003C_003E8__locals38.xAaEr4657xA.SkillId;
					goto IL_0200;
					IL_0830:
					death = J7ZgU9wMmhN;
					goto IL_083a;
					IL_0200:
					if (skillId == 2625)
					{
						goto IL_080f;
					}
					goto IL_0218;
					IL_0218:
					if (skillId == 2675)
					{
						goto IL_080f;
					}
					goto IL_0253;
					IL_0253:
					int num;
					if (skillId == 2797)
					{
						num = 25;
						goto IL_02df;
					}
					goto IL_0809;
					IL_0815:
					flag3 = flag2;
					goto IL_081c;
					IL_02df:
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 16:
							break;
						case 3:
							goto IL_0085;
						case 34:
							goto IL_0109;
						case 13:
							goto IL_015f;
						case 2:
							goto IL_0171;
						case 23:
							goto IL_01c3;
						case 10:
							goto IL_01ea;
						case 26:
							goto IL_0200;
						case 18:
							goto IL_0218;
						case 28:
							goto IL_0233;
						default:
							goto IL_0253;
						case 45:
							goto IL_026f;
						case 44:
							return result;
						case 1038:
							continue;
						case 6:
							goto IL_0509;
						case 35:
							goto IL_0512;
						case 15:
							goto IL_052a;
						case 30:
							goto IL_0542;
						case 27:
							goto IL_05e0;
						case 47:
							goto IL_05e9;
						case 39:
							goto IL_05ff;
						case 49:
							goto IL_060b;
						case 5:
							goto IL_0617;
						case 50:
							goto IL_0678;
						case 36:
							goto IL_06c5;
						case 29:
							goto IL_0701;
						case 8:
							goto IL_0710;
						case 12:
							goto IL_0734;
						case 48:
							goto IL_0760;
						case 7:
							goto IL_0786;
						case 38:
							goto IL_07b2;
						case 11:
							goto IL_07dd;
						case 24:
						case 32:
							goto IL_0800;
						case 19:
							goto IL_0809;
						case 25:
							goto IL_080f;
						case 41:
							goto IL_0815;
						case 37:
							goto IL_0830;
						case 31:
							goto IL_083a;
						case 22:
							goto IL_0853;
						case 46:
							goto IL_085f;
						case 14:
							goto IL_0878;
						case 4:
							goto IL_08d2;
						case 1:
							goto IL_0912;
						case 33:
							goto IL_092b;
						case 20:
							goto IL_0946;
						case 0:
							goto IL_0972;
						case 21:
							goto IL_0992;
						case 57:
							goto IL_099b;
						case 43:
							goto IL_09a6;
						case 9:
							goto IL_09ed;
						case 42:
							goto IL_0a19;
						case 17:
							goto end_IL_0071;
						}
						break;
					}
					break;
					IL_0809:
					flag2 = false;
					goto IL_0815;
					IL_092b:
					if (death.HasValue)
					{
						death2 = death.GetValueOrDefault();
						goto IL_0972;
					}
					goto IL_0992;
					IL_05e0:
					return true;
					IL_0972:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.Permanent)
					{
						goto IL_0992;
					}
					goto IL_099b;
					IL_099b:
					tuple3 = KK8gUTeYoes;
					goto IL_09a6;
					IL_09a6:
					if (tuple3.HasValue)
					{
						(uint, byte, uint, ushort[], int, int) valueOrDefault = tuple3.GetValueOrDefault();
						if (CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder >= valueOrDefault.Item5)
						{
							goto IL_0109;
						}
					}
					goto IL_059e;
					IL_0946:
					if (obj != null)
					{
						goto IL_09ed;
					}
					tuple = CS_0024_003C_003E8__locals38.xAaEr4657xA.iHwg260V8wQ;
					goto IL_0678;
					IL_0992:
					return true;
					IL_080f:
					flag2 = true;
					goto IL_0815;
					IL_0512:
					if (skillId != 3697)
					{
						goto IL_052a;
					}
					goto IL_0551;
					IL_052a:
					if (skillId == 3736)
					{
						goto IL_0551;
					}
					flag3 = false;
					goto IL_0557;
					IL_09ed:
					if (obj != death2.PSPEclgDSJi())
					{
						goto IL_015f;
					}
					return true;
					IL_0551:
					flag3 = true;
					goto IL_0557;
					IL_0557:
					if (flag3 && CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder == CHvgUwSJQh3())
					{
						death = J7ZgU9wMmhN;
						goto IL_05e9;
					}
					goto IL_0800;
					IL_015f:
					return obj == death2.DojEcqwTlkX();
					IL_0853:
					death4 = death.GetValueOrDefault();
					goto IL_085f;
					IL_05e9:
					if (death.HasValue)
					{
						goto IL_05ff;
					}
					goto IL_0800;
					IL_05ff:
					death3 = death.GetValueOrDefault();
					goto IL_060b;
					IL_060b:
					attackResInfo = death3.PSPEclgDSJi();
					goto IL_0617;
					IL_0617:
					if (attackResInfo == null)
					{
						num = 32;
						goto IL_02df;
					}
					if (death3.WQTEcabDvPS() == CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder && death3.iAFEcjNFDrF() != CS_0024_003C_003E8__locals38.xAaEr4657xA.OwnerUin)
					{
						goto IL_0710;
					}
					goto IL_0800;
					IL_083a:
					if (!death.HasValue)
					{
						goto IL_0909;
					}
					goto IL_0853;
					IL_0678:
					if (!tuple.HasValue)
					{
						if (w1OgUlib71B(CS_0024_003C_003E8__locals38.xAaEr4657xA.OwnerUin, CS_0024_003C_003E8__locals38.xAaEr4657xA.SourceIndex))
						{
							goto IL_0509;
						}
						goto IL_0171;
					}
					goto IL_0701;
					IL_085f:
					if (death4.N8bEcFP0wlm() > 0)
					{
						goto IL_0878;
					}
					goto IL_0909;
					IL_0710:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.PZRg2EjGBCr() == attackResInfo)
					{
						goto IL_0734;
					}
					goto IL_0800;
					IL_0734:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.SkillId == 3736)
					{
						goto IL_0786;
					}
					return true;
					IL_0786:
					if (attackResInfo.OffenseId == CS_0024_003C_003E8__locals38.xAaEr4657xA.OwnerUin)
					{
						goto IL_07b2;
					}
					return false;
					IL_07b2:
					return attackResInfo.OffenseIndex == CS_0024_003C_003E8__locals38.xAaEr4657xA.SourceIndex;
					IL_0171:
					return xrRgUqoOviR(CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder, CS_0024_003C_003E8__locals38.xAaEr4657xA.OwnerUin, CS_0024_003C_003E8__locals38.xAaEr4657xA.SourceIndex, CS_0024_003C_003E8__locals38.xAaEr4657xA.SkillId);
					IL_0509:
					return true;
					IL_0800:
					return false;
					IL_0109:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder > death2.WQTEcabDvPS() || CS_0024_003C_003E8__locals38.xAaEr4657xA.jZQgNzUfc0r() != null || CS_0024_003C_003E8__locals38.xAaEr4657xA.PZRg2EjGBCr() != null)
					{
						goto IL_059e;
					}
					goto IL_0912;
					IL_0701:
					tuple2 = tuple.GetValueOrDefault();
					goto IL_08d2;
					IL_08d2:
					if (tuple2.Item1 == death2.iAFEcjNFDrF())
					{
						return tuple2.Item2 == death2.QXPEcmSreBk();
					}
					return false;
					IL_0912:
					tuple = CS_0024_003C_003E8__locals38.xAaEr4657xA.iHwg260V8wQ;
					goto IL_01ea;
					IL_01ea:
					if (tuple.HasValue)
					{
						goto IL_059e;
					}
					goto IL_0233;
					IL_0233:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.IsExpiry)
					{
						goto IL_059e;
					}
					goto IL_026f;
					IL_026f:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.Kind == BroadcastContinuationKind.ImplicitSettlement)
					{
						flag = I5mgUI3YUQl(CS_0024_003C_003E8__locals38.xAaEr4657xA.OwnerUin, CS_0024_003C_003E8__locals38.xAaEr4657xA.SourceIndex, CS_0024_003C_003E8__locals38.xAaEr4657xA.SkillId);
						if (flag.HasValue)
						{
							goto IL_0542;
						}
					}
					goto IL_059e;
					IL_0878:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder == death4.WQTEcabDvPS())
					{
						return xmKgUmDnQNx().Any((Death d) => d.PEfEcC9EoTD() && d.WQTEcabDvPS() == CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder && d.iAFEcjNFDrF() == CS_0024_003C_003E8__locals38.xAaEr4657xA.OwnerUin && d.QXPEcmSreBk() == CS_0024_003C_003E8__locals38.xAaEr4657xA.SourceIndex);
					}
					goto IL_0909;
					IL_0542:
					return flag == true;
					IL_059e:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder >= death2.WQTEcabDvPS())
					{
						if (death2.N8bEcFP0wlm() == 0)
						{
							goto IL_07d4;
						}
						goto IL_06c5;
					}
					goto IL_05e0;
					IL_0909:
					return false;
					IL_06c5:
					if (CS_0024_003C_003E8__locals38.xAaEr4657xA.AfterOrder == death2.WQTEcabDvPS())
					{
						buffAffect = CS_0024_003C_003E8__locals38.xAaEr4657xA.jZQgNzUfc0r();
						goto IL_0760;
					}
					goto IL_07d4;
					IL_07d4:
					return false;
				}
				continue;
				end_IL_0071:
				break;
			}
		}
	}

	internal static FightSettlementContext QhagUBJr0RH(BattleState P_0, FightResult P_1, CombatModel? model = null)
	{
		CallbackScope25_0 CS_0024_003C_003E8__locals75 = new CallbackScope25_0();
		CS_0024_003C_003E8__locals75.jAeErVw0PR9 = model;
		CS_0024_003C_003E8__locals75.GMLEra1l0H2 = new FightSettlementContext();
		if (!P_1.Blocks.Any(delegate(FightBlock block)
		{
			object value3 = block.Value;
			return (value3 is AttackResInfo attackResInfo3) ? attackResInfo3.AttackAffects.Any((AttackAffect f) => (f.HpVar.HpLeft == 0 && (f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0))) || (f.HasAllHp && f.AllSpiritsHp.Contains(0))) : (value3 is BuffAffect p_ && Qs2gUjycuUx(p_));
		}))
		{
			return CS_0024_003C_003E8__locals75.GMLEra1l0H2;
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int> { [P_0.MyUin] = P_0.MyActiveIndex };
		uint key = P_0.RivalUin;
		dictionary[key] = P_0.RivalActiveIndex;
		CS_0024_003C_003E8__locals75.wYcErBy5xDl = dictionary;
		CS_0024_003C_003E8__locals75.fBCEr3pfpWR = new Dictionary<(uint, int), int>();
		CS_0024_003C_003E8__locals75.jjsErWjihlm = new Dictionary<(uint, int), (Death, List<Receipt>)>();
		CombatResultInfo combatResInfo = P_1.CombatResInfo;
		CS_0024_003C_003E8__locals75.POnErlcUWQk = ((combatResInfo != null && combatResInfo.Finished != 0) ? new Dictionary<uint, int>() : null);
		foreach (SpiritState mySpirit in P_0.MySpirits)
		{
			if (mySpirit.Id != 0)
			{
				CS_0024_003C_003E8__locals75.fBCEr3pfpWR[(P_0.MyUin, mySpirit.Index)] = mySpirit.Hp;
			}
		}
		foreach (SpiritState rivalSpirit in P_0.RivalSpirits)
		{
			if (rivalSpirit.Id != 0)
			{
				CS_0024_003C_003E8__locals75.fBCEr3pfpWR[(P_0.RivalUin, rivalSpirit.Index)] = rivalSpirit.Hp;
			}
		}
		CS_0024_003C_003E8__locals75.tsfErI1cFLe = 0;
		CS_0024_003C_003E8__locals75.rkBErqDILs4 = 0;
		CS_0024_003C_003E8__locals75.TdYErvJxrVP = null;
		int value;
		foreach (FightBlock block in P_1.Blocks)
		{
			value = CS_0024_003C_003E8__locals75.rkBErqDILs4++;
			if (!(block.Value is BuffAffect buff))
			{
				if (!(block.Value is AttackResInfo attackResInfo))
				{
					continue;
				}
				CS_0024_003C_003E8__locals75.TdYErvJxrVP = attackResInfo;
				value = CS_0024_003C_003E8__locals75.tsfErI1cFLe++;
				CS_0024_003C_003E8__locals75.BwsEr7b3xS2(attackResInfo, P_0.MyUin);
				CS_0024_003C_003E8__locals75.BwsEr7b3xS2(attackResInfo, P_0.RivalUin);
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
					{
						CS_0024_003C_003E8__locals75.bjREribVu28(attackAffect.Id, attackAffect.Index, attackAffect.HpVar.HpLeft, attackAffect);
					}
					if (attackAffect.HasAllHp && attackAffect.AllSpiritsHp.Count >= 6)
					{
						int num = 0;
						do
						{
							CS_0024_003C_003E8__locals75.bjREribVu28(attackAffect.Id, num + 1, attackAffect.AllSpiritsHp[num], attackAffect, team: true);
							num++;
						}
						while (num < 6);
					}
				}
			}
			else
			{
				CS_0024_003C_003E8__locals75.pfCErFphRrl(buff);
			}
		}
		foreach (var value4 in CS_0024_003C_003E8__locals75.jjsErWjihlm.Values)
		{
			CS_0024_003C_003E8__locals75.DJhEreb0vPV(value4.Item1);
		}
		List<Death> a9FgUk6pmqv = CS_0024_003C_003E8__locals75.GMLEra1l0H2.A9FgUk6pmqv;
		if (a9FgUk6pmqv != null && a9FgUk6pmqv.Count > 1)
		{
			CS_0024_003C_003E8__locals75.GMLEra1l0H2.A9FgUk6pmqv = a9FgUk6pmqv.OrderBy((Death d) => d.N8bEcFP0wlm()).ToList();
		}
		if (CS_0024_003C_003E8__locals75.POnErlcUWQk != null)
		{
			using Dictionary<uint, int>.Enumerator enumerator6 = CS_0024_003C_003E8__locals75.POnErlcUWQk.GetEnumerator();
			while (enumerator6.MoveNext())
			{
				CallbackScope25_1 CS_0024_003C_003E8__locals76 = new CallbackScope25_1();
				enumerator6.Current.Deconstruct(out key, out value);
				CS_0024_003C_003E8__locals76.df8ErmKPtK3 = key;
				int num2 = value;
				if (!CS_0024_003C_003E8__locals75.fBCEr3pfpWR.Any((KeyValuePair<(uint, int), int> kv) => kv.Key.Item1 == CS_0024_003C_003E8__locals76.df8ErmKPtK3 && kv.Value > 0))
				{
					CS_0024_003C_003E8__locals75.GMLEra1l0H2.yZBgUCJFyZG(Math.Min(CS_0024_003C_003E8__locals75.GMLEra1l0H2.CHvgUwSJQh3() ?? num2, num2));
				}
			}
		}
		Death? j7ZgU9wMmhN = CS_0024_003C_003E8__locals75.GMLEra1l0H2.J7ZgU9wMmhN;
		if (j7ZgU9wMmhN.HasValue)
		{
			CS_0024_003C_003E8__locals75.ERUErZrb6jQ = j7ZgU9wMmhN.GetValueOrDefault();
			if (CS_0024_003C_003E8__locals75.ERUErZrb6jQ.DojEcqwTlkX() == null)
			{
				CS_0024_003C_003E8__locals75.iHJErjyQN4P = CS_0024_003C_003E8__locals75.ERUErZrb6jQ.PSPEclgDSJi();
				if (CS_0024_003C_003E8__locals75.iHJErjyQN4P != null && CS_0024_003C_003E8__locals75.iHJErjyQN4P.DefenseId == CS_0024_003C_003E8__locals75.ERUErZrb6jQ.iAFEcjNFDrF() && CS_0024_003C_003E8__locals75.iHJErjyQN4P.DefenseIndex == CS_0024_003C_003E8__locals75.ERUErZrb6jQ.QXPEcmSreBk() && CS_0024_003C_003E8__locals75.iHJErjyQN4P.OffenseId != CS_0024_003C_003E8__locals75.ERUErZrb6jQ.iAFEcjNFDrF())
				{
					SpiritState spiritState = BattleState.Find((CS_0024_003C_003E8__locals75.iHJErjyQN4P.OffenseId == P_0.MyUin) ? P_0.MySpirits : P_0.RivalSpirits, CS_0024_003C_003E8__locals75.iHJErjyQN4P.OffenseIndex);
					if (spiritState != null)
					{
						int num3 = spiritState.QCogiQBbtDU(CS_0024_003C_003E8__locals75.iHJErjyQN4P.SkillId);
						if (num3 >= 0 && spiritState != null)
						{
							CallbackScope25_2 CS_0024_003C_003E8__locals77 = new CallbackScope25_2();
							FightBlock[] array = P_1.Blocks.Take(CS_0024_003C_003E8__locals75.ERUErZrb6jQ.N8bEcFP0wlm()).Reverse().TakeWhile(delegate(FightBlock b)
							{
								AttackResInfo attackResInfo3 = b.Value as AttackResInfo;
								bool flag2 = attackResInfo3 != null;
								if (flag2)
								{
									byte skillType = attackResInfo3.SkillType;
									bool flag3 = ((skillType == 1 || skillType == 5) ? true : false);
									flag2 = flag3;
								}
								return flag2 && attackResInfo3.OffenseId == CS_0024_003C_003E8__locals75.iHJErjyQN4P.OffenseId && attackResInfo3.OffenseIndex == CS_0024_003C_003E8__locals75.iHJErjyQN4P.OffenseIndex && attackResInfo3.DefenseId == CS_0024_003C_003E8__locals75.ERUErZrb6jQ.iAFEcjNFDrF() && attackResInfo3.DefenseIndex == CS_0024_003C_003E8__locals75.ERUErZrb6jQ.QXPEcmSreBk();
							})
								.Reverse()
								.ToArray();
							if (array.Length >= 2)
							{
								object value2 = array[0].Value;
								CS_0024_003C_003E8__locals77.rxKErwOVNyB = value2 as AttackResInfo;
								if (CS_0024_003C_003E8__locals77.rxKErwOVNyB != null && CS_0024_003C_003E8__locals77.rxKErwOVNyB.SkillType == 1 && CS_0024_003C_003E8__locals77.rxKErwOVNyB.SkillId != CS_0024_003C_003E8__locals75.iHJErjyQN4P.SkillId && spiritState.QCogiQBbtDU(CS_0024_003C_003E8__locals77.rxKErwOVNyB.SkillId) >= 0 && !P_1.Blocks.Take(CS_0024_003C_003E8__locals75.ERUErZrb6jQ.N8bEcFP0wlm() - array.Length).Any((FightBlock b) => b.Value is AttackResInfo { SkillType: var skillType } attackResInfo3 && skillType >= 1 && skillType <= 4 && attackResInfo3.OffenseId == CS_0024_003C_003E8__locals77.rxKErwOVNyB.OffenseId))
								{
									if (CS_0024_003C_003E8__locals77.rxKErwOVNyB.OffenseId == P_0.MyUin)
									{
										CombatModel combatModel = CS_0024_003C_003E8__locals75.jAeErVw0PR9;
										if (combatModel != null && combatModel.GetActionRequestTracker().HasDifferentAck(P_1.Round, CS_0024_003C_003E8__locals77.rxKErwOVNyB.OffenseIndex, CS_0024_003C_003E8__locals77.rxKErwOVNyB.SkillId))
										{
											goto IL_0a62;
										}
									}
									int num4 = CS_0024_003C_003E8__locals75.ERUErZrb6jQ.WQTEcabDvPS() - array.Length + 1;
									CS_0024_003C_003E8__locals75.GMLEra1l0H2.KK8gUTeYoes = (CS_0024_003C_003E8__locals75.iHJErjyQN4P.OffenseId, CS_0024_003C_003E8__locals75.iHJErjyQN4P.OffenseIndex, CS_0024_003C_003E8__locals77.rxKErwOVNyB.SkillId, (ushort[])spiritState.SkillIds.Clone(), num4, num3);
									for (int num5 = 1; num5 < array.Length - 1; num5++)
									{
										if (array[num5].Value is AttackResInfo { SkillType: 5, IsMiss: false, AttackAffects: { Count: 0 } } attackResInfo2 && CS_0024_003C_003E8__locals75.GMLEra1l0H2.I5mgUI3YUQl(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex, attackResInfo2.SkillId) == false)
										{
											FightSettlementContext fightSettlementContext = CS_0024_003C_003E8__locals75.GMLEra1l0H2;
											(fightSettlementContext.gS8gUsy2A9f ?? (fightSettlementContext.gS8gUsy2A9f = new HashSet<int>())).Add(num4 + num5);
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0a62;
		IL_0a59:
		bool flag = false;
		goto IL_0ba0;
		IL_0a46:
		return CS_0024_003C_003E8__locals75.GMLEra1l0H2;
		IL_0c93:
		BuffAffect buffAffect;
		HpVar hpVar = buffAffect.HpVar;
		if ((object)hpVar == null || hpVar.HpV >= 0)
		{
			goto IL_0a59;
		}
		flag = true;
		goto IL_0ba0;
		IL_0a62:
		j7ZgU9wMmhN = CS_0024_003C_003E8__locals75.GMLEra1l0H2.J7ZgU9wMmhN;
		Death valueOrDefault;
		if (j7ZgU9wMmhN.HasValue)
		{
			valueOrDefault = j7ZgU9wMmhN.GetValueOrDefault();
			if (valueOrDefault.DojEcqwTlkX() != null)
			{
				foreach (FightBlock item2 in P_1.Blocks.Take(valueOrDefault.N8bEcFP0wlm() - 1))
				{
					if (item2.Value is BuffAffect item)
					{
						FightSettlementContext fightSettlementContext2 = CS_0024_003C_003E8__locals75.GMLEra1l0H2;
						(fightSettlementContext2.cBvgU1aR7Nx ?? (fightSettlementContext2.cBvgU1aR7Nx = new HashSet<BuffAffect>())).Add(item);
					}
				}
				buffAffect = valueOrDefault.DojEcqwTlkX();
				if (buffAffect != null)
				{
					switch (buffAffect.BuffId)
					{
					case 3:
					case 5:
					case 6:
					case 9:
					case 10:
					case 12:
						goto IL_0c93;
					}
				}
				goto IL_0a59;
			}
		}
		goto IL_0a46;
		IL_0ba0:
		if (flag && P_1.CombatResInfo != null && !P_1.Blocks.Skip(valueOrDefault.N8bEcFP0wlm()).Any((FightBlock b) => (b.Value is AttackResInfo { SkillType: var skillType } && true && (skillType == 1 || skillType == 5)) ? true : false))
		{
			CS_0024_003C_003E8__locals75.GMLEra1l0H2.aTigUA47NSe = (from a in (from b in P_1.Blocks.Take(valueOrDefault.N8bEcFP0wlm() - 1)
					select b.Value).OfType<AttackResInfo>()
				where a.SkillType == 1
				select (OffenseId: a.OffenseId, OffenseIndex: a.OffenseIndex)).ToHashSet();
		}
		goto IL_0a46;
	}

	private static bool Qs2gUjycuUx(BuffAffect P_0)
	{
		if (P_0.HpVar.HpLeft != 0 || P_0.HpVar.HitTimes <= 0)
		{
			BuffAffect other = P_0.Other;
			if (other != null)
			{
				return Qs2gUjycuUx(other);
			}
			return false;
		}
		return true;
	}

	internal void z71gUZhfTCL()
	{
		J7ZgU9wMmhN = new Death(0, 0, null, null, 0u, 0);
		KK8gUTeYoes = null;
		gS8gUsy2A9f = null;
		aTigUA47NSe = null;
	}

	internal FightResult PW8gUU6CKtQ(FightResult P_0)
	{
		Death? j7ZgU9wMmhN = J7ZgU9wMmhN;
		if (j7ZgU9wMmhN.HasValue)
		{
			Death valueOrDefault = j7ZgU9wMmhN.GetValueOrDefault();
			FightResult fightResult = P_0.VyBgWfSvfdb();
			fightResult.Blocks.AddRange(P_0.Blocks.Take(valueOrDefault.N8bEcFP0wlm()));
			fightResult.Blocks.AddRange(from b in P_0.Blocks.Skip(valueOrDefault.N8bEcFP0wlm())
				where b.Value is AttackResInfo attackResInfo && attackResInfo.SkillType == 2
				select b);
			return fightResult;
		}
		return P_0;
	}

	static FightSettlementContext()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
