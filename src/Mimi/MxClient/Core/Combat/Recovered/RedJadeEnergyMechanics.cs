using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class RedJadeEnergyMechanics
{
	private struct Levels(int P_0, int P_1) : IEquatable<Levels>
	{
		[CompilerGenerated]
		private int c3kurcZQlCX = P_0;

		[CompilerGenerated]
		private int F5RurrmaEGJ = P_1;

		[SpecialName]
		[CompilerGenerated]
		public int ze8urGW0IbT()
		{
			return c3kurcZQlCX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void zYRur69jNJk(int P_0)
		{
			c3kurcZQlCX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int zZturMZnVhC()
		{
			return F5RurrmaEGJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tPIurSPWPmg(int P_0)
		{
			F5RurrmaEGJ = P_0;
		}

		public Levels adqur0xhmJQ(Levels P_0)
		{
			return new Levels(Math.Min(100, ze8urGW0IbT() + P_0.ze8urGW0IbT()), Math.Min(100, zZturMZnVhC() + P_0.zZturMZnVhC()));
		}

		public Levels xBDurE6aOJg()
		{
			return new Levels(ze8urGW0IbT() / 2, zZturMZnVhC() / 2);
		}

		public Levels BT3uruu1oFh(Levels P_0)
		{
			return new Levels(Math.Min(ze8urGW0IbT(), P_0.ze8urGW0IbT()), Math.Max(zZturMZnVhC(), P_0.zZturMZnVhC()));
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Levels");
			stringBuilder.Append(" { ");
			if (ABZurKVahW0(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool ABZurKVahW0(StringBuilder P_0)
		{
			P_0.Append("Min = ");
			P_0.Append(ze8urGW0IbT().ToString());
			P_0.Append(", Max = ");
			P_0.Append(zZturMZnVhC().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Levels P_0, Levels P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Levels P_0, Levels P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(c3kurcZQlCX) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(F5RurrmaEGJ);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Levels)
			{
				return Equals((Levels)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Levels P_0)
		{
			if (EqualityComparer<int>.Default.Equals(c3kurcZQlCX, P_0.c3kurcZQlCX))
			{
				return EqualityComparer<int>.Default.Equals(F5RurrmaEGJ, P_0.F5RurrmaEGJ);
			}
			return false;
		}

		[CompilerGenerated]
		public void Vc1urPDrMMg(out int P_0, out int P_1)
		{
			P_0 = ze8urGW0IbT();
			P_1 = zZturMZnVhC();
		}

		static Levels()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class EnergyObservationState
	{
		[CompilerGenerated]
		private readonly SpiritState WnaurO8hkwH;

		public Levels YMeurDDceQd;

		public Levels? LwaurJc95uH;

		public bool BZmurdhOEGK;

		public bool Ll9urYqBiN7;

		public EnergyObservationState(SpiritState P_0)
		{
			WnaurO8hkwH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SpiritState IMNurLXiwM6()
		{
			return WnaurO8hkwH;
		}

		static EnergyObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Turn : IEquatable<Turn>
	{
		[CompilerGenerated]
		private bool J4KurW1s3HL;

		[CompilerGenerated]
		private readonly int? eTcurq7kZ9y;

		[CompilerGenerated]
		private bool zTkurv1EdpQ;

		public int? Slot
		{
			[CompilerGenerated]
			get
			{
				return eTcurq7kZ9y;
			}
			[CompilerGenerated]
			init
			{
				eTcurq7kZ9y = value;
			}
		}

		public Turn(bool P_0, int? P_1 = null, bool P_2 = true)
		{
			J4KurW1s3HL = P_0;
			eTcurq7kZ9y = P_1;
			zTkurv1EdpQ = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool mWturFvhdBv()
		{
			return J4KurW1s3HL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void P5tur75aXiO(bool P_0)
		{
			J4KurW1s3HL = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ilyurVdtvKt()
		{
			return zTkurv1EdpQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void CbaurlnkjnN(bool P_0)
		{
			zTkurv1EdpQ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Turn");
			stringBuilder.Append(" { ");
			if (cBLurek8AvU(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool cBLurek8AvU(StringBuilder P_0)
		{
			P_0.Append("Skill = ");
			P_0.Append(mWturFvhdBv().ToString());
			P_0.Append(", Slot = ");
			P_0.Append(Slot.ToString());
			P_0.Append(", Confirmed = ");
			P_0.Append(ilyurVdtvKt().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Turn P_0, Turn P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Turn P_0, Turn P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<bool>.Default.GetHashCode(J4KurW1s3HL) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(eTcurq7kZ9y)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(zTkurv1EdpQ);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Turn)
			{
				return Equals((Turn)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Turn P_0)
		{
			if (EqualityComparer<bool>.Default.Equals(J4KurW1s3HL, P_0.J4KurW1s3HL) && EqualityComparer<int?>.Default.Equals(eTcurq7kZ9y, P_0.eTcurq7kZ9y))
			{
				return EqualityComparer<bool>.Default.Equals(zTkurv1EdpQ, P_0.zTkurv1EdpQ);
			}
			return false;
		}

		[CompilerGenerated]
		public void Cdluri9CfKJ(out bool P_0, out int? P_1, out bool P_2)
		{
			P_0 = mWturFvhdBv();
			P_1 = Slot;
			P_2 = ilyurVdtvKt();
		}

		static Turn()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope26_0
	{
		public byte eb0urZ4DO26;

		static CallbackScope26_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel wIxHGjcSSX6;

	private readonly FightBlockOccurrenceTracker g3THGZkte9e;

	private readonly Dictionary<uint, byte> WqbHGUKWvKU;

	private readonly Dictionary<uint, EnergyObservationState> PqSHGmIC6pt;

	private readonly Dictionary<(uint, byte), ushort> s9RHGtg6lns;

	private readonly Dictionary<uint, Turn> WGNHGwFM4FL;

	private bool lJyHGCh473c;

	private bool CdDHGhe2MdB;

	private uint EsXHGXjyYt7;

	public RedJadeEnergyMechanics(CombatModel P_0)
	{
		wIxHGjcSSX6 = P_0;
		g3THGZkte9e = new FightBlockOccurrenceTracker();
		WqbHGUKWvKU = new Dictionary<uint, byte>();
		PqSHGmIC6pt = new Dictionary<uint, EnergyObservationState>();
		s9RHGtg6lns = new Dictionary<(uint, byte), ushort>();
		WGNHGwFM4FL = new Dictionary<uint, Turn>();
	}

	private static bool faSHGiIimCo(SpiritState? P_0)
	{
		return BloodRules.HasAwakenedTalent(P_0, 124);
	}

	private uint mywHGFiALKT(uint P_0)
	{
		if (P_0 != wIxHGjcSSX6.MyUin)
		{
			return wIxHGjcSSX6.MyUin;
		}
		return wIxHGjcSSX6.RivalUin;
	}

	public void hcSHG7Ai4bl()
	{
		foreach (EnergyObservationState value in PqSHGmIC6pt.Values)
		{
			value.IMNurLXiwM6().TalentDisplayMarks.Remove("red_jade_energy");
		}
		g3THGZkte9e.EjiHbK1rPca();
		WqbHGUKWvKU.Clear();
		PqSHGmIC6pt.Clear();
		s9RHGtg6lns.Clear();
		WGNHGwFM4FL.Clear();
		lJyHGCh473c = (CdDHGhe2MdB = false);
		EsXHGXjyYt7 = 0u;
	}

	public void UMIHGncJxSN()
	{
		lJyHGCh473c = wIxHGjcSSX6.MySpirits.Any(faSHGiIimCo) || wIxHGjcSSX6.RivalSpirits.Any(faSHGiIimCo);
		if (!lJyHGCh473c)
		{
			return;
		}
		foreach (SpiritState mySpirit in wIxHGjcSSX6.MySpirits)
		{
			s9RHGtg6lns[(wIxHGjcSSX6.MyUin, (byte)mySpirit.Index)] = mySpirit.Hp;
		}
		foreach (SpiritState rivalSpirit in wIxHGjcSSX6.RivalSpirits)
		{
			s9RHGtg6lns[(wIxHGjcSSX6.RivalUin, (byte)rivalSpirit.Index)] = rivalSpirit.Hp;
		}
		HWpHGauTJ52(wIxHGjcSSX6.MyUin, (byte)wIxHGjcSSX6.MyActiveIndex);
		HWpHGauTJ52(wIxHGjcSSX6.RivalUin, (byte)wIxHGjcSSX6.RivalActiveIndex);
		agOHGB4P6dP();
	}

	private void HWpHGauTJ52(uint P_0, byte P_1)
	{
		if (WqbHGUKWvKU.GetValueOrDefault(P_0) == P_1)
		{
			return;
		}
		List<SpiritState> list = wIxHGjcSSX6.State.SideOf(P_0);
		if (list == null)
		{
			return;
		}
		SpiritState spiritState = BattleState.Find(list, P_1);
		if (spiritState != null && spiritState.Id != 0)
		{
			WqbHGUKWvKU[P_0] = P_1;
			if (PqSHGmIC6pt.Remove(P_0, out var value))
			{
				value.IMNurLXiwM6().TalentDisplayMarks.Remove("red_jade_energy");
			}
			if (faSHGiIimCo(spiritState))
			{
				PqSHGmIC6pt[P_0] = new EnergyObservationState(spiritState);
			}
		}
	}

	public void zoRHG35R7JY(ReplaceSpirit P_0)
	{
		if (lJyHGCh473c)
		{
			HWpHGauTJ52(P_0.Id, P_0.NewIndex);
			agOHGB4P6dP();
		}
	}

	public void ruIHGVi3H8f(FightResult P_0, Func<AttackResInfo, int, bool> P_1)
	{
		if (!lJyHGCh473c || P_0.Round < EsXHGXjyYt7)
		{
			return;
		}
		if (P_0.Round != EsXHGXjyYt7)
		{
			foreach (KeyValuePair<uint, EnergyObservationState> item in PqSHGmIC6pt)
			{
				item.Deconstruct(out var key, out var value);
				uint p_ = key;
				EnergyObservationState energyObservationState = value;
				energyObservationState.YMeurDDceQd = VSHHGvp4sFp(p_, energyObservationState);
				energyObservationState.LwaurJc95uH = null;
				energyObservationState.BZmurdhOEGK = (energyObservationState.Ll9urYqBiN7 = false);
			}
			EsXHGXjyYt7 = P_0.Round;
			WGNHGwFM4FL.Clear();
			CdDHGhe2MdB = false;
		}
		foreach (var (fightBlock, p_2) in g3THGZkte9e.jhIHbPSdaYp(P_0))
		{
			if (fightBlock.Value is AttackResInfo p_3)
			{
				RcvHGlG2JhM(p_3, p_2, P_1);
			}
			if (fightBlock.Value is BuffAffect buffAffect)
			{
				s7iHGWBZx9Q(buffAffect.Id, buffAffect.Index, buffAffect.HpVar);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					s7iHGWBZx9Q(other.Id, other.Index, other.HpVar);
				}
			}
		}
		CdDHGhe2MdB |= P_0.CombatResInfo != null;
		agOHGB4P6dP();
	}

	private void RcvHGlG2JhM(AttackResInfo P_0, int P_1, Func<AttackResInfo, int, bool> P_2)
	{
		EnergyObservationState value = null;
		uint offenseId = P_0.OffenseId;
		byte skillType = P_0.SkillType;
		if (skillType >= 2 && skillType <= 4 && WqbHGUKWvKU.ContainsKey(offenseId))
		{
			WGNHGwFM4FL.TryAdd(offenseId, new Turn(P_0: false));
		}
		if (P_0.SkillType == 2)
		{
			uint skillId = P_0.SkillId;
			if (skillId >= 1 && skillId <= 6)
			{
				HWpHGauTJ52(offenseId, (byte)P_0.SkillId);
			}
		}
		EnergyObservationState energyObservationState = null;
		Levels levels = default(Levels);
		bool flag = P_0.SkillId != 0;
		if (flag)
		{
			skillType = P_0.SkillType;
			bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
			flag = flag2;
		}
		List<SpiritState> list;
		bool flag3;
		bool flag4;
		int num2;
		int num3;
		if (flag && WqbHGUKWvKU.GetValueOrDefault(offenseId) == P_0.OffenseIndex)
		{
			list = wIxHGjcSSX6.State.SideOf(offenseId);
			if (list != null)
			{
				flag3 = P_2(P_0, P_1);
				int num = ((P_0.AttackAffects.Count > 0 && !CombatModel.t4ggvr3bS3v(P_0)) ? 1 : 0);
				flag4 = (byte)num != 0;
				if (P_0.SkillType == 1)
				{
					num2 = ((!flag3) ? 1 : 0);
					if (num2 != 0)
					{
						num3 = ((flag4 || P_0.IsMiss || (offenseId == wIxHGjcSSX6.MyUin && wIxHGjcSSX6.GetActionRequestTracker().HasMatchingAck(EsXHGXjyYt7, P_0.OffenseIndex, P_0.SkillId))) ? 1 : 0);
						goto IL_016f;
					}
				}
				else
				{
					num2 = 0;
				}
				num3 = 0;
				goto IL_016f;
			}
		}
		goto IL_0369;
		IL_0369:
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (attackAffect.HpVar.HitTimes > 0 || !attackAffect.IsPp)
			{
				s7iHGWBZx9Q(attackAffect.Id, attackAffect.Index, attackAffect.HpVar);
			}
			if (!attackAffect.HasAllHp)
			{
				continue;
			}
			for (int i = 0; i < attackAffect.AllSpiritsHp.Count && i < 6; i++)
			{
				if (s9RHGtg6lns.ContainsKey((attackAffect.Id, (byte)(i + 1))))
				{
					s9RHGtg6lns[(attackAffect.Id, (byte)(i + 1))] = attackAffect.AllSpiritsHp[i];
				}
			}
		}
		if (energyObservationState != null)
		{
			energyObservationState.LwaurJc95uH = levels.BT3uruu1oFh(lOcHGqaAnfu(mywHGFiALKT(offenseId)));
		}
		return;
		IL_016f:
		bool flag5 = (byte)num3 != 0;
		bool flag6 = false;
		if (num2 != 0 && (!WGNHGwFM4FL.TryGetValue(offenseId, out var value2) || !value2.ilyurVdtvKt()))
		{
			WGNHGwFM4FL[offenseId] = (flag5 ? new Turn(P_0: true, UfJHGInVYuN(BattleState.Find(list, P_0.OffenseIndex), P_0.SkillId)) : new Turn(P_0: true, null, P_2: false));
			flag6 = flag5;
		}
		if (PqSHGmIC6pt.TryGetValue(offenseId, out value) && value.IMNurLXiwM6().Index == P_0.OffenseIndex)
		{
			if (flag6)
			{
				value.BZmurdhOEGK = true;
				value.Ll9urYqBiN7 = value.LwaurJc95uH.HasValue;
			}
			if (!value.LwaurJc95uH.HasValue && (flag5 || flag3 || (P_0.SkillType == 5 && flag4)))
			{
				energyObservationState = value;
				levels = lOcHGqaAnfu(mywHGFiALKT(offenseId));
			}
		}
		goto IL_0369;
	}

	private static int? UfJHGInVYuN(SpiritState? P_0, uint P_1)
	{
		if (P_0 == null || P_1 > 65535)
		{
			return null;
		}
		int num = Array.IndexOf(P_0.SkillIds, (ushort)P_1);
		if (num < 0 || Array.LastIndexOf(P_0.SkillIds, (ushort)P_1) != num)
		{
			return null;
		}
		return num;
	}

	private void s7iHGWBZx9Q(uint P_0, byte P_1, HpVar P_2)
	{
		if ((P_2.HitTimes > 0 || P_2.HpV != 0) && s9RHGtg6lns.ContainsKey((P_0, P_1)))
		{
			s9RHGtg6lns[(P_0, P_1)] = P_2.HpLeft;
		}
	}

	private Levels lOcHGqaAnfu(uint P_0)
	{
		CallbackScope26_0 CS_0024_003C_003E8__locals2 = new CallbackScope26_0();
		if (WqbHGUKWvKU.TryGetValue(P_0, out CS_0024_003C_003E8__locals2.eb0urZ4DO26))
		{
			List<SpiritState> list = wIxHGjcSSX6.State.SideOf(P_0);
			if (list != null)
			{
				int num = 0;
				int num2 = 0;
				foreach (SpiritState item in list.Where((SpiritState sp) => sp.Index != CS_0024_003C_003E8__locals2.eb0urZ4DO26 && sp.Id != 0))
				{
					if (item.MaxHp != 0 && s9RHGtg6lns.TryGetValue((P_0, (byte)item.Index), out var value))
					{
						if (value > 0)
						{
							num++;
						}
					}
					else
					{
						num2++;
					}
				}
				return new Levels(4 * num, 4 * (num + num2));
			}
		}
		return new Levels(0, 20);
	}

	private Levels VSHHGvp4sFp(uint P_0, EnergyObservationState P_1)
	{
		Levels result = P_1.YMeurDDceQd.adqur0xhmJQ(P_1.LwaurJc95uH.GetValueOrDefault());
		if (P_1.BZmurdhOEGK)
		{
			Turn value;
			bool flag = WGNHGwFM4FL.TryGetValue(mywHGFiALKT(P_0), out value);
			if ((!flag || value.mWturFvhdBv()) && (flag || !CdDHGhe2MdB))
			{
				int? slot = WGNHGwFM4FL[P_0].Slot;
				if (slot.HasValue && value.Slot.HasValue && slot != value.Slot)
				{
					return result;
				}
				Levels levels = result.xBDurE6aOJg();
				if (!P_1.Ll9urYqBiN7)
				{
					levels = levels.BT3uruu1oFh(P_1.YMeurDDceQd.xBDurE6aOJg().adqur0xhmJQ(P_1.LwaurJc95uH.GetValueOrDefault()));
				}
				if (!slot.HasValue || !value.Slot.HasValue)
				{
					return result.BT3uruu1oFh(levels);
				}
				return levels;
			}
			return result;
		}
		if (WGNHGwFM4FL.TryGetValue(P_0, out var value2) && !value2.ilyurVdtvKt())
		{
			return result.xBDurE6aOJg().BT3uruu1oFh(result.adqur0xhmJQ(lOcHGqaAnfu(mywHGFiALKT(P_0))));
		}
		return result;
	}

	private void agOHGB4P6dP()
	{
		foreach (var (num2, energyObservationState2) in PqSHGmIC6pt)
		{
			if (s9RHGtg6lns.GetValueOrDefault((num2, (byte)energyObservationState2.IMNurLXiwM6().Index)) == 0)
			{
				energyObservationState2.IMNurLXiwM6().TalentDisplayMarks.Remove("red_jade_energy");
				continue;
			}
			Levels levels = VSHHGvp4sFp(num2, energyObservationState2);
			string summary = ((levels.ze8urGW0IbT() == levels.zZturMZnVhC()) ? $"红玉能量{levels.ze8urGW0IbT()}" : "红玉能量");
			object obj = ((levels.ze8urGW0IbT() != levels.zZturMZnVhC()) ? "红玉能量" : $"红玉能量：{levels.ze8urGW0IbT()} / {100}");
			string text = (string)obj;
			energyObservationState2.IMNurLXiwM6().TalentDisplayMarks["red_jade_energy"] = new TalentDisplayMark("red_jade_energy", text + "\n每轮首次技能结算按敌方场下存活宠物数积攒。双方主动使用同槽技能时扣除一半，扣除量向上取整。换下后重新起算。", null, HoverOnly: true, summary)
			{
				Origin = MarkOrigin.Self
			};
		}
	}

	static RedJadeEnergyMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
