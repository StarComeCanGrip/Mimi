using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class BloodRules
{
	private sealed class BloodlineObservationState
	{
		public (bool, int) USJEuZBTBOV;

		public int wuFEuUbK5uv;

		public readonly List<int> NT0Eum58TwB;

		public readonly HashSet<int> fkuEutnyMJl;

		public int F83EuwVReij;

		public int hDwEuC7V6RV;

		public BloodlineObservationState()
		{
			NT0Eum58TwB = new List<int>();
			fkuEutnyMJl = new HashSet<int>();
		}

		static BloodlineObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class BloodlineHitAccumulator
	{
		public readonly List<int> mpBEuNj68Hy;

		public int RbsEu2f9PNO;

		public int cfNEu9eT2eG;

		public uint mRoEukr8mmL;

		[SpecialName]
		public int QsJEuRJg5rU()
		{
			if (mRoEukr8mmL == 0)
			{
				return 5;
			}
			return 7;
		}

		public void S63EuXBMchR()
		{
			if (RbsEu2f9PNO < QsJEuRJg5rU())
			{
				RbsEu2f9PNO++;
			}
		}

		public BloodlineHitAccumulator()
		{
			mpBEuNj68Hy = new List<int>();
		}

		static BloodlineHitAccumulator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class BloodlineRoundToggleState
	{
		public bool OAJEusicyTV;

		public int UL2EuT5aCbW;

		public int zAREuAaL03Y;

		public BloodlineRoundToggleState()
		{
			OAJEusicyTV = true;
		}

		static BloodlineRoundToggleState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class BloodlineCounterRange
	{
		public int AN4EufyZK4O;

		public int vwoEuzdAQFS;

		static BloodlineCounterRange()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope63_0
	{
		public bool evxEKEi5v7C;

		static CallbackScope63_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope69_0
	{
		public IReadOnlyCollection<int> TR6EKu7VvIu;
	}

	[CompilerGenerated]
	private sealed class CallbackScope69_1
	{
		public int jhnEKPUj0So;

		static CallbackScope69_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope72_0
	{
		public CombatCatalog i0YEK6FeIC0;

		static CallbackScope72_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const ushort TalentShiYuan = 24;

	public const ushort TalentChongNeng = 31;

	public const ushort TalentEquation = 59;

	public const ushort TalentYuCai = 121;

	public const int EquationBaseFireCap = 5;

	public const int EquationFieldFireCap = 7;

	public const int EquationFieldTurns = 5;

	private readonly CombatModel MKhgaaJjUZN;

	private readonly Dictionary<(bool, int), BloodlineObservationState> V0fga3wUZnJ;

	private readonly Dictionary<(bool, int), BloodlineHitAccumulator> EWmgaVNIgQ8;

	private readonly Dictionary<(bool, int), BloodlineRoundToggleState> uGXgalNiewr;

	private readonly Dictionary<(bool, int), int> vlmgaI54xW9;

	private uint P4AgaWJgvZ0;

	private readonly HashSet<uint> L5Agaq6QYyE;

	private readonly Dictionary<(bool, int), (uint, int)> IdDgavdZ6go;

	private bool DDpgaB2xGC1;

	private bool EUdgaj10eyW;

	private int y8BgaZPxFL6;

	private int JDRgaU6TntW;

	private readonly Dictionary<(bool, int), uint> uvsgam2PjDg;

	public Action<string>? Trace { get; set; }

	public const ushort TalentYongTan = 118;

	public const ushort TalentXuanXu = 119;

	private readonly Dictionary<(bool, ushort), BloodlineCounterRange> Mftgaw0NJfD;

	private uint ELEgaCffKFX;

	private int VkPgahSsf4Y;

	private uint uZhgaXUP1iW;

	public BloodRules(CombatModel model)
	{
		V0fga3wUZnJ = new Dictionary<(bool, int), BloodlineObservationState>();
		EWmgaVNIgQ8 = new Dictionary<(bool, int), BloodlineHitAccumulator>();
		uGXgalNiewr = new Dictionary<(bool, int), BloodlineRoundToggleState>();
		vlmgaI54xW9 = new Dictionary<(bool, int), int>();
		L5Agaq6QYyE = new HashSet<uint>();
		IdDgavdZ6go = new Dictionary<(bool, int), (uint, int)>();
		uvsgam2PjDg = new Dictionary<(bool, int), uint>();
		Mftgaw0NJfD = new Dictionary<(bool, ushort), BloodlineCounterRange>();
		MKhgaaJjUZN = model;
	}

	public void Reset()
	{
		Mftgaw0NJfD.Clear();
		IdDgavdZ6go.Clear();
		ELEgaCffKFX = 0u;
		VkPgahSsf4Y = 0;
		uZhgaXUP1iW = 0u;
		V0fga3wUZnJ.Clear();
		EWmgaVNIgQ8.Clear();
		uGXgalNiewr.Clear();
		vlmgaI54xW9.Clear();
		P4AgaWJgvZ0 = 0u;
		L5Agaq6QYyE.Clear();
		DDpgaB2xGC1 = (EUdgaj10eyW = false);
		y8BgaZPxFL6 = (JDRgaU6TntW = 0);
		uvsgam2PjDg.Clear();
	}

	private void Yl9gaGx73lp(CombatCatalog? P_0, uint P_1, uint P_2 = 0u)
	{
		bool[] array = new bool[2] { true, false };
		bool[] array2 = array;
		foreach (bool flag in array2)
		{
			int num = (flag ? MKhgaaJjUZN.MyActiveIndex : MKhgaaJjUZN.RivalActiveIndex);
			int num2 = (flag ? y8BgaZPxFL6 : JDRgaU6TntW);
			if (num <= 0 || num == num2)
			{
				continue;
			}
			if (!flag)
			{
				JDRgaU6TntW = num;
			}
			else
			{
				y8BgaZPxFL6 = num;
			}
			if (num2 <= 0)
			{
				continue;
			}
			IdDgavdZ6go.Remove((flag, num2));
			SpiritState sp = Dt8gao0hMXD(flag, num);
			uGXgalNiewr.Remove((flag, num2));
			if (TalentOf(sp) == 31)
			{
				int num3;
				if (P_2 != (flag ? MKhgaaJjUZN.MyUin : MKhgaaJjUZN.RivalUin))
				{
					SpiritState spiritState = Dt8gao0hMXD(flag, num2);
					num3 = (int)((spiritState != null && spiritState.Died && uvsgam2PjDg.TryGetValue((flag, num2), out var value)) ? Math.Max(1u, value) : P_1);
				}
				else
				{
					num3 = (int)Math.Max(1u, MKhgaaJjUZN.Round);
				}
				uint num4 = (uint)num3;
				uGXgalNiewr[(flag, num)] = new BloodlineRoundToggleState
				{
					OAJEusicyTV = (num4 % 2 == 1)
				};
			}
			if (TalentOf(sp) != 59)
			{
				continue;
			}
			BloodlineHitAccumulator bloodlineHitAccumulator = NtEgaYCIgq9((flag, num));
			bloodlineHitAccumulator.cfNEu9eT2eG++;
			(int, int) tuple = hHpga6UC3Qm(Dt8gao0hMXD(flag, num2), P_0);
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			int[] array3 = new int[2] { item, item2 };
			int[] array4 = array3;
			foreach (int num5 in array4)
			{
				if (num5 != 0 && !AttrChart.IsGod(num5) && !bloodlineHitAccumulator.mpBEuNj68Hy.Contains(num5))
				{
					bloodlineHitAccumulator.mpBEuNj68Hy.Add(num5);
					Trace?.Invoke($"blood: equation +{AttrChart.Name(num5)} from idx={num2} (mine={flag})");
				}
			}
		}
	}

	public static ushort TalentOf(SpiritState? sp)
	{
		if (sp == null)
		{
			return 0;
		}
		if (sp.TalentId == 0)
		{
			if (!SpeciesBloodlineCatalog.vIyHOgR4Ks6.TryGetValue(sp.Id, out var value))
			{
				return 0;
			}
			return value;
		}
		return sp.TalentId;
	}

	public static bool HasAwakenedTalent(SpiritState? sp, ushort talent)
	{
		if (sp != null && sp.TalentId == talent)
		{
			return sp.TalentLevel > 0;
		}
		return false;
	}

	private static (int, int) hHpga6UC3Qm(SpiritState? P_0, CombatCatalog? P_1)
	{
		object obj = ((P_0 == null) ? null : P_1?.Spirit(P_0.Id)?.Features);
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return (0, 0);
		}
		return (array[0], (array.Length > 1) ? array[1] : 0);
	}

	private SpiritState? Dt8gao0hMXD(bool P_0, int P_1)
	{
		return BattleState.Find(P_0 ? MKhgaaJjUZN.MySpirits : MKhgaaJjUZN.RivalSpirits, P_1);
	}

	private SpiritState? zwfgaMIdun3(bool P_0)
	{
		return Dt8gao0hMXD(P_0, P_0 ? MKhgaaJjUZN.MyActiveIndex : MKhgaaJjUZN.RivalActiveIndex);
	}

	public void OnBattleStart(CombatCatalog? cat)
	{
		bool[] array = new bool[2] { true, false };
		bool[] array2 = array;
		foreach (bool flag in array2)
		{
			SpiritState spiritState = zwfgaMIdun3(flag);
			if (spiritState != null && TalentOf(spiritState) == 31)
			{
				uGXgalNiewr[(flag, spiritState.Index)] = new BloodlineRoundToggleState
				{
					OAJEusicyTV = true
				};
			}
			SpiritState spiritState2 = zwfgaMIdun3(flag);
			if (spiritState2 != null && TalentOf(spiritState2) == 59)
			{
				NtEgaYCIgq9((flag, spiritState2.Index)).cfNEu9eT2eG = 1;
			}
		}
		y8BgaZPxFL6 = MKhgaaJjUZN.MyActiveIndex;
		JDRgaU6TntW = MKhgaaJjUZN.RivalActiveIndex;
		kKega7cdahb(cat);
	}

	public void OnReplace(ReplaceSpirit cs, CombatCatalog? cat)
	{
		bool flag = cs.Id == MKhgaaJjUZN.MyUin;
		if (flag || cs.Id == MKhgaaJjUZN.RivalUin)
		{
			int num = y8BgaZPxFL6;
			int jDRgaU6TntW = JDRgaU6TntW;
			int myActiveIndex = MKhgaaJjUZN.MyActiveIndex;
			int rivalActiveIndex = MKhgaaJjUZN.RivalActiveIndex;
			if (num != myActiveIndex || jDRgaU6TntW != rivalActiveIndex)
			{
				zeAgaSYcFmc();
			}
			uWlgac0G12M(MKhgaaJjUZN.Round + 1);
			bool flag2 = Dt8gao0hMXD(flag, flag ? y8BgaZPxFL6 : JDRgaU6TntW)?.Died ?? false;
			Yl9gaGx73lp(cat, MKhgaaJjUZN.Round + 1, flag2 ? cs.Id : 0u);
			kKega7cdahb(cat);
		}
	}

	public void OnRound(FightResult res, CombatCatalog? cat)
	{
		(uint, int) value = default((uint, int));
		uWlgac0G12M(res.Round);
		int num = y8BgaZPxFL6;
		int num2 = JDRgaU6TntW;
		(int, int) tuple = (y8BgaZPxFL6, JDRgaU6TntW);
		Yl9gaGx73lp(cat, res.Round);
		bool flag = res.Round > ELEgaCffKFX;
		if (flag)
		{
			ELEgaCffKFX = res.Round;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		if (res.Round > P4AgaWJgvZ0)
		{
			P4AgaWJgvZ0 = res.Round;
			L5Agaq6QYyE.Clear();
		}
		foreach (FightBlock block in res.Blocks)
		{
			if (!(block.Value is AttackResInfo { D75gIrxWbTl: var d75gIrxWbTl } attackResInfo))
			{
				continue;
			}
			if (d75gIrxWbTl.HasValue)
			{
				(int, int) valueOrDefault = d75gIrxWbTl.GetValueOrDefault();
				(int, int) tuple2 = tuple;
				(int, int) tuple3 = valueOrDefault;
				if (tuple2.Item1 != tuple3.Item1 || tuple2.Item2 != tuple3.Item2)
				{
					zeAgaSYcFmc();
					tuple = valueOrDefault;
				}
			}
			bool flag2;
			if (attackResInfo.OffenseId == MKhgaaJjUZN.MyUin || attackResInfo.OffenseId == MKhgaaJjUZN.RivalUin)
			{
				byte skillType = attackResInfo.SkillType;
				if (skillType >= 1 && skillType <= 4 && hashSet.Add(attackResInfo.OffenseId) && attackResInfo.SkillType == 1)
				{
					flag2 = attackResInfo.SkillId != 0;
					goto IL_030e;
				}
			}
			flag2 = false;
			goto IL_030e;
			IL_030e:
			if (flag)
			{
				num = MKhgaaJjUZN.pgCgvcQMYPb(attackResInfo, MKhgaaJjUZN.MyUin, num);
				num2 = MKhgaaJjUZN.pgCgvcQMYPb(attackResInfo, MKhgaaJjUZN.RivalUin, num2);
				TtngaDbM03V(attackResInfo, res.Round, cat, flag2, num, num2);
			}
			bool flag3 = attackResInfo.OffenseId == MKhgaaJjUZN.MyUin;
			if (!flag3 && attackResInfo.OffenseId != MKhgaaJjUZN.RivalUin)
			{
				continue;
			}
			bool flag4 = attackResInfo.SkillType == 1;
			int num3;
			if (res.Round == P4AgaWJgvZ0)
			{
				byte skillType = attackResInfo.SkillType;
				if (skillType >= 1 && skillType <= 4)
				{
					num3 = (L5Agaq6QYyE.Add(attackResInfo.OffenseId) ? 1 : 0);
					goto IL_0445;
				}
			}
			num3 = 0;
			goto IL_0445;
			IL_0445:
			bool flag5 = (byte)(num3 & (flag4 ? 1 : 0)) != 0;
			SpiritState spiritState = Dt8gao0hMXD(flag3, attackResInfo.OffenseIndex);
			object obj = ((!flag4) ? null : cat?.Skill(attackResInfo.SkillId));
			CombatSkill combatSkill = (CombatSkill)obj;
			bool flag6 = combatSkill != null && combatSkill.PowerValue > 0;
			ushort num4 = TalentOf(spiritState);
			int num5 = ((flag && num4 == 59 && spiritState != null && attackResInfo.SkillId == 3149) ? 1 : 0);
			bool flag7 = (byte)num5 != 0;
			if (flag7)
			{
				byte skillType = attackResInfo.SkillType;
				bool flag8 = ((skillType == 1 || skillType == 5) ? true : false);
				flag7 = flag8;
			}
			if (flag7 && (flag2 || attackResInfo.AttackAffects.Count > 0 || attackResInfo.IsMiss || attackResInfo.IsHurt))
			{
				(bool, int) tuple4 = (flag3, spiritState.Index);
				IdDgavdZ6go.TryGetValue(tuple4, out value);
				if (value.Item1 != res.Round)
				{
					int num6 = (flag2 ? 1 : ((value.Item2 == 1 && value.Item1 + 1 == res.Round) ? 2 : 0));
					int num7 = num6;
					IdDgavdZ6go[tuple4] = (res.Round, num7);
					if (num7 == 2)
					{
						BloodlineHitAccumulator bloodlineHitAccumulator = NtEgaYCIgq9(tuple4);
						bloodlineHitAccumulator.S63EuXBMchR();
						Trace?.Invoke($"blood: program final +1 fire={bloodlineHitAccumulator.RbsEu2f9PNO} mine={flag3}");
					}
				}
			}
			if (num4 == 24 && flag6 && spiritState != null)
			{
				byte offenseIndex = attackResInfo.OffenseIndex;
				int num8;
				if (flag3)
				{
					(num8, _) = tuple;
				}
				else
				{
					num8 = tuple.Item2;
				}
				if (offenseIndex == num8)
				{
					byte defenseIndex = attackResInfo.DefenseIndex;
					int num9;
					if (!flag3)
					{
						(num9, _) = tuple;
					}
					else
					{
						num9 = tuple.Item2;
					}
					if (defenseIndex == num9)
					{
						BloodlineObservationState bloodlineObservationState = FIBgadP6gTT((flag3, spiritState.Index));
						(bool, int) tuple7 = (!flag3, attackResInfo.DefenseIndex);
						(bool, int) uSJEuZBTBOV = bloodlineObservationState.USJEuZBTBOV;
						(bool, int) tuple8 = tuple7;
						if (uSJEuZBTBOV.Item1 != tuple8.Item1 || uSJEuZBTBOV.Item2 != tuple8.Item2)
						{
							bloodlineObservationState.USJEuZBTBOV = tuple7;
							bloodlineObservationState.wuFEuUbK5uv = 0;
						}
						var (num10, num11) = hHpga6UC3Qm(Dt8gao0hMXD(tuple7.Item1, tuple7.Item2), cat);
						if ((num10 > 0 && !bloodlineObservationState.NT0Eum58TwB.Contains(num10)) || (num11 > 0 && !bloodlineObservationState.NT0Eum58TwB.Contains(num11)))
						{
							if (++bloodlineObservationState.wuFEuUbK5uv == 3)
							{
								ufJga4mtLgw(bloodlineObservationState, num10, num11);
								bloodlineObservationState.wuFEuUbK5uv = 0;
							}
						}
						else
						{
							bloodlineObservationState.wuFEuUbK5uv = 0;
						}
					}
				}
			}
			if (flag && flag2 && num4 == 59 && spiritState != null)
			{
				BloodlineHitAccumulator bloodlineHitAccumulator2 = NtEgaYCIgq9((flag3, spiritState.Index));
				if (attackResInfo.SkillId == 3147)
				{
					bloodlineHitAccumulator2.mRoEukr8mmL = res.Round + 5 + 1;
					bloodlineHitAccumulator2.S63EuXBMchR();
				}
				if (combatSkill != null && combatSkill.Property != 17)
				{
					bloodlineHitAccumulator2.S63EuXBMchR();
				}
				if (bloodlineHitAccumulator2.RbsEu2f9PNO >= 4 && (attackResInfo.SkillId == 3150 || (attackResInfo.SkillId == 3148 && bloodlineHitAccumulator2.mpBEuNj68Hy.Count >= 4 && !attackResInfo.IsMiss)))
				{
					int num12 = ((attackResInfo.SkillId != 3150 || bloodlineHitAccumulator2.RbsEu2f9PNO <= 5) ? 3 : 2);
					int val = num12;
					bloodlineHitAccumulator2.RbsEu2f9PNO = Math.Min(bloodlineHitAccumulator2.cfNEu9eT2eG, val);
					Trace?.Invoke($"blood: equation reset skill={attackResInfo.SkillId} fire={bloodlineHitAccumulator2.RbsEu2f9PNO} entries={bloodlineHitAccumulator2.cfNEu9eT2eG} mine={flag3}");
				}
			}
			if (flag5)
			{
				object obj2 = combatSkill?.Name;
				if ((string)obj2 == "济寿散蚨" && HasAwakenedTalent(spiritState, 121))
				{
					ref bool reference = ref flag3 ? ref DDpgaB2xGC1 : ref EUdgaj10eyW;
					if (!reference)
					{
						reference = true;
						List<SpiritState> list = ((!flag3) ? MKhgaaJjUZN.MySpirits : MKhgaaJjUZN.RivalSpirits);
						foreach (SpiritState item in list)
						{
							if (!item.Died)
							{
								item.QingFu = Math.Max(item.QingFu, 2);
							}
						}
						Trace?.Invoke($"blood: qingfu x2 to all foes (caster mine={flag3})");
					}
				}
			}
			if (flag5 && L5Agaq6QYyE.Count == 1 && spiritState != null)
			{
				int qingFu = spiritState.QingFu;
				if (qingFu > 0 && qingFu < 4)
				{
					spiritState.QingFu++;
				}
			}
			if (flag5 && flag6 && spiritState != null && HasAwakenedTalent(spiritState, 121))
			{
				SpiritState spiritState2 = Dt8gao0hMXD(!flag3, attackResInfo.DefenseIndex);
				if (spiritState2 != null && spiritState2.QingFu >= 4)
				{
					spiritState2.QingFu = 1;
					(bool, int) key = (flag3, spiritState.Index);
					vlmgaI54xW9[key] = Math.Min(6, (vlmgaI54xW9.TryGetValue(key, out var value2) ? value2 : 0) + 1);
					Trace?.Invoke($"blood: qingfu recycled from idx={spiritState2.Index} count={vlmgaI54xW9[key]}");
				}
			}
			bool flag9 = false;
			foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
			{
				bool flag10 = attackAffect.Id == MKhgaaJjUZN.MyUin;
				if (!flag10 && attackAffect.Id != MKhgaaJjUZN.RivalUin)
				{
					continue;
				}
				SpiritState spiritState3 = Dt8gao0hMXD(flag10, attackAffect.Index);
				byte skillType = attackResInfo.SkillType;
				if ((skillType == 1 || skillType == 5) && attackResInfo.OffenseId != attackResInfo.DefenseId && attackAffect.Id == attackResInfo.DefenseId && attackAffect.Index == attackResInfo.DefenseIndex && attackAffect.HpVar.HitTimes > 0 && HasAwakenedTalent(spiritState3, 24))
				{
					int num13 = ((attackResInfo.OtherDetreat != 0) ? (60 * attackResInfo.OtherDetreat / 100) : 60);
					if (flag9 && num13 > 0 && attackAffect.HpVar.HpV == num13 && attackAffect.HpVar.HpLeft == 1 + num13)
					{
						TgQgax0hBSe(flag10, attackAffect.Index);
					}
					HpVar hpVar = attackAffect.HpVar;
					if ((object)hpVar != null && hpVar.HpLeft == 1)
					{
						short hpV = hpVar.HpV;
						if (hpV > -350)
						{
							flag9 = hpV < 0;
							goto IL_0a87;
						}
					}
					flag9 = false;
				}
				goto IL_0a87;
				IL_0a87:
				if (attackAffect.HpVar.HpV >= 0)
				{
					continue;
				}
				int num14 = -attackAffect.HpVar.HpV;
				switch (TalentOf(spiritState3))
				{
				case 24:
					if (num14 == 350)
					{
						TgQgax0hBSe(flag10, attackAffect.Index);
					}
					break;
				case 31:
				{
					if (uGXgalNiewr.TryGetValue((flag10, spiritState3.Index), out var value3))
					{
						int num15 = Math.Max(1, (int)attackAffect.HpVar.HitTimes);
						if (value3.OAJEusicyTV)
						{
							value3.UL2EuT5aCbW = Math.Min(8, value3.UL2EuT5aCbW + num15);
						}
						else if (num14 == rk4gaiXUGZh(value3, jcpgae3M9Wt(spiritState3, cat, "黑炎铁壁")))
						{
							value3.zAREuAaL03Y = Math.Min(3, value3.zAREuAaL03Y + 1);
						}
					}
					break;
				}
				case 59:
					if (flag && num14 == 1)
					{
						NtEgaYCIgq9((flag10, spiritState3.Index)).S63EuXBMchR();
					}
					break;
				}
			}
		}
		bool[] array = new bool[2] { true, false };
		foreach (bool flag11 in array)
		{
			List<SpiritState> list2 = (flag11 ? MKhgaaJjUZN.MySpirits : MKhgaaJjUZN.RivalSpirits);
			foreach (SpiritState item2 in list2)
			{
				if (item2.Died && item2.MaxHp > 0)
				{
					uvsgam2PjDg.TryAdd((flag11, item2.Index), res.Round);
				}
				else
				{
					uvsgam2PjDg.Remove((flag11, item2.Index));
				}
			}
		}
		kKega7cdahb(cat);
	}

	private void zeAgaSYcFmc()
	{
		foreach (BloodlineObservationState value in V0fga3wUZnJ.Values)
		{
			value.wuFEuUbK5uv = 0;
		}
	}

	private void TgQgax0hBSe(bool P_0, int P_1)
	{
		BloodlineObservationState bloodlineObservationState = FIBgadP6gTT((P_0, P_1));
		bloodlineObservationState.hDwEuC7V6RV = Math.Min(140, bloodlineObservationState.hDwEuC7V6RV + 35);
		Trace?.Invoke($"blood: shiyuan limit hit -> limit bonus {bloodlineObservationState.hDwEuC7V6RV}");
	}

	public void RefreshDisplay(CombatCatalog? cat)
	{
		kKega7cdahb(cat);
	}

	public bool BeginDecision(uint round, CombatCatalog? cat)
	{
		if (!uWlgac0G12M(round))
		{
			return false;
		}
		kKega7cdahb(cat);
		return true;
	}

	private bool uWlgac0G12M(uint P_0)
	{
		bool result = false;
		foreach (BloodlineHitAccumulator value in EWmgaVNIgQ8.Values)
		{
			if (value.mRoEukr8mmL != 0 && P_0 >= value.mRoEukr8mmL)
			{
				value.mRoEukr8mmL = 0u;
				if (value.RbsEu2f9PNO > 5)
				{
					value.RbsEu2f9PNO = 5;
				}
				result = true;
			}
		}
		return result;
	}

	private static bool FN4garvlUT8(int P_0, CombatCatalog? P_1)
	{
		return (P_1?.Weather(P_0)?.Tooltip ?? "").Split('：')[0].EndsWith("环境");
	}

	private static ushort[] Hquga591meF(SpiritState? sp, bool P_1)
	{
		if (sp == null)
		{
			return Array.Empty<ushort>();
		}
		bool flag = sp.TalentLevel > 0;
		if (flag)
		{
			ushort talentId = sp.TalentId;
			bool flag2 = (uint)(talentId - 118) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return new ushort[1] { sp.TalentId };
		}
		if (!P_1 && sp.TalentId == 0 && CombatModel.IsSalem(sp))
		{
			return new ushort[2] { 118, 119 };
		}
		return Array.Empty<ushort>();
	}

	private BloodlineCounterRange dXQgaL7btGA(bool P_0, ushort P_1)
	{
		if (!Mftgaw0NJfD.TryGetValue((P_0, P_1), out var value))
		{
			return Mftgaw0NJfD[(P_0, P_1)] = new BloodlineCounterRange();
		}
		return value;
	}

	private static void xuwga8pqNDe(BloodlineCounterRange P_0, int P_1)
	{
		P_0.AN4EufyZK4O = Math.Min(6, P_0.AN4EufyZK4O + P_1);
	}

	private static void jpKgaOiY96O(BloodlineCounterRange P_0)
	{
		P_0.vwoEuzdAQFS = Math.Min(3, P_0.vwoEuzdAQFS + 1);
	}

	private void TtngaDbM03V(AttackResInfo P_0, uint P_1, CombatCatalog? cat, bool P_3, int P_4, int P_5)
	{
		int vkPgahSsf4Y = VkPgahSsf4Y;
		bool flag = ((vkPgahSsf4Y == 0 || vkPgahSsf4Y == 21 || vkPgahSsf4Y == 100) ? true : false);
		bool flag2 = !flag && P_1 < uZhgaXUP1iW;
		bool flag3 = flag2 && !FN4garvlUT8(VkPgahSsf4Y, cat);
		bool flag4 = flag2 && FN4garvlUT8(VkPgahSsf4Y, cat);
		bool flag5 = P_0.Weather == 21;
		int num = ((P_0.Weather == 100 || P_0.SkillBgFlag == 0) ? 1 : 0);
		bool flag6 = (byte)num != 0;
		int num2 = ((flag3 && P_0.Weather != 0 && !flag5 && !flag6) ? ((P_0.Weather != VkPgahSsf4Y) ? 1 : 0) : 0);
		bool flag7 = (byte)num2 != 0;
		bool flag8 = P_0.OffenseId == MKhgaaJjUZN.MyUin;
		bool flag9 = P_3 && flag7 && P_0.OffenseIndex == (flag8 ? P_4 : P_5);
		if (P_3)
		{
			SpiritState sp = Dt8gao0hMXD(flag8, P_0.OffenseIndex);
			CombatSkill combatSkill = cat?.Skill(P_0.SkillId);
			bool flag10 = combatSkill != null && combatSkill.PowerValue <= 0;
			bool flag11 = (P_0 != null && P_0.Weather == 20 && P_0.SkillBgFlag == 4 && combatSkill != null && combatSkill.PowerValue > 0) || (P_0 != null && P_0.SkillId == 3812 && P_0.Weather == 3 && P_0.SkillBgFlag == 4);
			bool flag12 = P_0.SkillId == 3811 && !P_0.IsMiss;
			SpiritState spiritState = ((flag12 && P_0.DefenseId == (flag8 ? MKhgaaJjUZN.RivalUin : MKhgaaJjUZN.MyUin)) ? Dt8gao0hMXD(!flag8, P_0.DefenseIndex) : null);
			bool flag13 = false;
			ushort[] array = Hquga591meF(sp, flag8);
			foreach (ushort num3 in array)
			{
				BloodlineCounterRange bloodlineCounterRange = dXQgaL7btGA(flag8, num3);
				if (flag12)
				{
					if (bloodlineCounterRange.vwoEuzdAQFS == 0 && spiritState != null && spiritState.Charmed)
					{
						jpKgaOiY96O(bloodlineCounterRange);
						flag13 = true;
					}
					if (bloodlineCounterRange.vwoEuzdAQFS > 0)
					{
						xuwga8pqNDe(bloodlineCounterRange, 1);
					}
				}
				if (num3 == 118 && flag9)
				{
					xuwga8pqNDe(bloodlineCounterRange, 1);
				}
				int num4 = ((num3 != 118) ? 5 : 3);
				int num5 = bloodlineCounterRange.AN4EufyZK4O;
				if (num3 == 119 && !flag3 && !flag11)
				{
					num5 += ((!(!flag4 && flag10)) ? 1 : 2);
				}
				if (flag12)
				{
					num5 = Math.Min(6, num5);
				}
				if (num5 >= num4 && bloodlineCounterRange.vwoEuzdAQFS < 3)
				{
					num5 -= num4;
					jpKgaOiY96O(bloodlineCounterRange);
					Trace?.Invoke($"blood: salem({num3}) melody->song songs={bloodlineCounterRange.vwoEuzdAQFS} mine={flag8}");
				}
				bloodlineCounterRange.AN4EufyZK4O = Math.Min(6, num5);
			}
			if (flag13 && spiritState != null)
			{
				MKhgaaJjUZN.tvqgvKGpnpa(flag8, P_0.OffenseIndex, spiritState, P_1);
			}
		}
		if (P_0.Weather == 0)
		{
			return;
		}
		int num6 = (flag5 ? ((P_0.SkillId == 3676) ? 1 : ((P_0.SkillId == 3639 && flag4) ? 1 : 0)) : 0);
		bool flag14 = (byte)num6 != 0;
		int num7 = (flag2 ? ((flag6 || flag14) ? 1 : 0) : 0);
		bool flag15 = (byte)num7 != 0;
		bool[] array2 = new bool[2] { true, false };
		foreach (bool flag16 in array2)
		{
			ushort[] array = Hquga591meF(Dt8gao0hMXD(flag16, flag16 ? P_4 : P_5), flag16);
			foreach (ushort num8 in array)
			{
				BloodlineCounterRange p_ = dXQgaL7btGA(flag16, num8);
				if (num8 == 118)
				{
					if (flag15 && flag3)
					{
						jpKgaOiY96O(p_);
					}
					else if (flag7 && (!flag9 || flag16 != flag8))
					{
						xuwga8pqNDe(p_, 1);
					}
				}
				else if (flag15 && flag4)
				{
					jpKgaOiY96O(p_);
				}
			}
		}
		if (flag6)
		{
			VkPgahSsf4Y = 0;
			uZhgaXUP1iW = 0u;
		}
		else
		{
			VkPgahSsf4Y = P_0.Weather;
			uZhgaXUP1iW = P_1 + P_0.SkillBgFlag;
		}
	}

	private string e4YgaJ9JapN(bool P_0, SpiritState P_1, ushort[] P_2, CombatCatalog? cat)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ushort num in P_2)
		{
			BloodlineCounterRange value;
			BloodlineCounterRange bloodlineCounterRange = (Mftgaw0NJfD.TryGetValue((P_0, num), out value) ? value : new BloodlineCounterRange());
			int value2 = ((num == 118) ? 3 : 5);
			if (P_2.Length > 1)
			{
				stringBuilder.Append("【若是").Append((num == 118) ? "咏叹调" : "宣叙调").Append("】");
			}
			else
			{
				stringBuilder.Append((num == 118) ? "咏叹调" : "宣叙调").Append("（塞勒姆血脉，推断）");
			}
			stringBuilder.Append('\n');
			stringBuilder.Append("歌曲 ").Append(bloodlineCounterRange.vwoEuzdAQFS).Append('/')
				.Append(3);
			if (bloodlineCounterRange.vwoEuzdAQFS > 0)
			{
				stringBuilder.Append("：威力技能 ×").Append((0.5 + 0.5 * (double)bloodlineCounterRange.vwoEuzdAQFS).ToString("0.#")).Append("，每次出招回复 ")
					.Append(bloodlineCounterRange.vwoEuzdAQFS)
					.Append(" 精力");
			}
			stringBuilder.Append('\n');
			stringBuilder.Append("旋律 ").Append(bloodlineCounterRange.AN4EufyZK4O).Append('/')
				.Append(6)
				.Append("（出招时满 ")
				.Append(value2)
				.Append(" 段转 1 首歌曲，速度等级置 1）\n");
			stringBuilder.Append((num == 118) ? "得旋律：天气被替换；得歌曲：天气提前被清除\n独有：双方克制伤害 -25%；星云天气下可克制神系\n" : "得旋律：场上不是天气时出招（无天气无环境用变化技能再 +1）；得歌曲：环境提前被清除\n独有：任意环境下威力伤害 +25%\n");
		}
		stringBuilder.Append("天气或环境自然到期本身不增加歌曲或旋律\n");
		stringBuilder.Append("璇花点韶：尚未唱歌且目标已魅惑时，解除魅惑、唱 1 首并回复全技能 2 PP；唱过歌（含本次）时获得 1 段旋律\n");
		if (MKhgaaJjUZN.State.CharmTurns > 0)
		{
			SpiritState spiritState = Dt8gao0hMXD(MKhgaaJjUZN.State.CharmTargetMine, MKhgaaJjUZN.State.CharmTargetIndex);
			if (spiritState != null && !spiritState.Charmed)
			{
				stringBuilder.Append("魅惑进度：").Append(cat?.Spirit(spiritState.Id)?.Name ?? ("#" + spiritState.Id)).Append(" 已连续在场 ")
					.Append(MKhgaaJjUZN.State.CharmTurns)
					.Append("/3");
			}
		}
		return stringBuilder.ToString().TrimEnd('\n');
	}

	public string CharmTip(bool charmedMine)
	{
		CallbackScope63_0 CS_0024_003C_003E8__locals4 = new CallbackScope63_0();
		CS_0024_003C_003E8__locals4.evxEKEi5v7C = !charmedMine;
		ushort[] array = Hquga591meF((CS_0024_003C_003E8__locals4.evxEKEi5v7C ? MKhgaaJjUZN.MySpirits : MKhgaaJjUZN.RivalSpirits).FirstOrDefault((SpiritState x) => Hquga591meF(x, CS_0024_003C_003E8__locals4.evxEKEi5v7C).Length != 0), CS_0024_003C_003E8__locals4.evxEKEi5v7C);
		string text = "塞勒姆在场时，回复后的精力不超过最大精力的 85%（咏叹调）";
		string text2 = "无法对塞勒姆造成克制（宣叙调）";
		string text3 = "魅惑（塞勒姆在场 3 回合后本局永久）";
		if (array.Length != 1)
		{
			return text3;
		}
		return text3 + "\n" + ((array[0] == 118) ? text : text2);
	}

	private BloodlineObservationState FIBgadP6gTT((bool, int) P_0)
	{
		if (!V0fga3wUZnJ.TryGetValue(P_0, out var value))
		{
			return V0fga3wUZnJ[P_0] = new BloodlineObservationState();
		}
		return value;
	}

	private BloodlineHitAccumulator NtEgaYCIgq9((bool, int) P_0)
	{
		if (!EWmgaVNIgQ8.TryGetValue(P_0, out var value))
		{
			return EWmgaVNIgQ8[P_0] = new BloodlineHitAccumulator();
		}
		return value;
	}

	private void ufJga4mtLgw(BloodlineObservationState P_0, int P_1, int P_2)
	{
		int[] array = new int[2] { P_1, P_2 };
		int[] array2 = array;
		foreach (int num in array2)
		{
			if (num == 0 || P_0.NT0Eum58TwB.Contains(num))
			{
				continue;
			}
			P_0.NT0Eum58TwB.Add(num);
			int num2 = 20;
			if (num != 17 && !AttrChart.IsGod(num))
			{
				foreach (int item in AttrChart.Restrains(num))
				{
					if (P_0.fkuEutnyMJl.Add(item))
					{
						num2 += 5;
					}
				}
			}
			P_0.F83EuwVReij = Math.Min(120, P_0.F83EuwVReij + num2);
			Trace?.Invoke($"blood: shiyuan plunder {AttrChart.Name(num)} +{num2} -> {P_0.F83EuwVReij}");
		}
	}

	private static bool jcpgae3M9Wt(SpiritState P_0, CombatCatalog? cat, string P_2)
	{
		ushort[] skillIds = P_0.SkillIds;
		int num = 0;
		while (true)
		{
			if (num >= skillIds.Length)
			{
				return false;
			}
			ushort num2 = skillIds[num];
			if (num2 != 0)
			{
				object obj = cat?.Skill(num2)?.Name;
				if ((string)obj == P_2)
				{
					break;
				}
			}
			num++;
		}
		return true;
	}

	private static int rk4gaiXUGZh(BloodlineRoundToggleState P_0, bool P_1)
	{
		if (!P_1)
		{
			return 90 + 90 * P_0.zAREuAaL03Y;
		}
		return 120 + 120 * P_0.zAREuAaL03Y;
	}

	public static int EquationScore(IReadOnlyCollection<int> acquired, int foeMain, int foeSub)
	{
		CallbackScope69_0 P_ = new CallbackScope69_0
		{
			TR6EKu7VvIu = acquired
		};
		int num = 0;
		if (CFXganOs3XK(foeMain, ref P_))
		{
			num++;
		}
		if (CFXganOs3XK(foeSub, ref P_))
		{
			num++;
		}
		if (foeMain != 0 && AttrChart.Of(17, foeMain) == -1)
		{
			num--;
		}
		if (foeSub != 0 && AttrChart.Of(17, foeSub) == -1)
		{
			num--;
		}
		return num;
	}

	public static string ScoreText(int score)
	{
		return (score >= 2) ? "双重克制(+2)" : (score switch
		{
			-1 => "抵抗(-1)", 
			1 => "克制(+1)", 
			0 => "不克制不抵抗(0)", 
			_ => "强力抵抗(-2)", 
		});
	}

	private static string crygaFWpImF(int P_0, int P_1)
	{
		if (P_0 != 0)
		{
			if (P_1 != 0)
			{
				return AttrChart.Name(P_0) + "/" + AttrChart.Name(P_1);
			}
			return AttrChart.Name(P_0);
		}
		return "未知属性";
	}

	private void kKega7cdahb(CombatCatalog? P_0)
	{
		CallbackScope72_0 CS_0024_003C_003E8__locals7 = new CallbackScope72_0();
		CS_0024_003C_003E8__locals7.i0YEK6FeIC0 = P_0;
		bool[] array = new bool[2] { true, false };
		foreach (bool flag in array)
		{
			SpiritState spiritState = zwfgaMIdun3(!flag);
			(int, int) tuple = hHpga6UC3Qm(spiritState, CS_0024_003C_003E8__locals7.i0YEK6FeIC0);
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			List<SpiritState> list = ((!flag) ? MKhgaaJjUZN.RivalSpirits : MKhgaaJjUZN.MySpirits);
			foreach (SpiritState item3 in list)
			{
				item3.BloodKey = "";
				item3.BloodCount = -1;
				item3.BloodTip = "";
				item3.BloodSummary = null;
				item3.PowerBonus = 0;
				item3.EquationNote = "";
				item3.CharmNote = (item3.Charmed ? CharmTip(flag) : "");
				ushort[] array2 = Hquga591meF(item3, flag);
				if (array2.Length == 0)
				{
					(bool, int) key = (flag, item3.Index);
					BloodlineObservationState bloodlineObservationState;
					int num2;
					object obj;
					string text;
					string value3;
					StringBuilder stringBuilder2;
					switch (TalentOf(item3))
					{
					case 31:
					{
						if (uGXgalNiewr.TryGetValue(key, out var value4))
						{
							bool flag2 = jcpgae3M9Wt(item3, CS_0024_003C_003E8__locals7.i0YEK6FeIC0, "黑炎铁壁");
							item3.BloodKey = "chongneng";
							item3.BloodCount = (value4.OAJEusicyTV ? value4.UL2EuT5aCbW : value4.zAREuAaL03Y);
							item3.BloodTip = ((!value4.OAJEusicyTV) ? $"充能机甲（偶数回合登场{(flag2 ? "" : "，未带黑炎铁壁")}）：已限伤 b={value4.zAREuAaL03Y}/3\n每段伤害不超过 {rk4gaiXUGZh(value4, flag2)}（推断）" : (flag2 ? $"充能机甲（奇数回合登场）：已受击 a={value4.UL2EuT5aCbW}/8\n每段伤害减少 {Math.Max(0, 75 - 15 * value4.UL2EuT5aCbW)} 点（推断）" : $"充能机甲（奇数回合登场，未带黑炎铁壁）：已受击 a={value4.UL2EuT5aCbW}/8\n每段伤害减少 {Math.Max(20, 60 - 10 * value4.UL2EuT5aCbW)}%（推断）"));
							if (HasAwakenedTalent(item3, 31) && item3.SkillIds.Length == 4 && item3.SkillIds.All(delegate(ushort id)
							{
								bool flag3 = id != 0;
								if (!flag3)
								{
									goto IL_00a5;
								}
								int? num5 = CS_0024_003C_003E8__locals7.i0YEK6FeIC0?.Skill(id)?.DamageType;
								int? num6 = num5;
								bool flag4;
								if (num6.HasValue)
								{
									int valueOrDefault = num6.GetValueOrDefault();
									if ((uint)(valueOrDefault - 1) <= 1u)
									{
										flag4 = true;
										goto IL_00ab;
									}
								}
								flag4 = false;
								goto IL_00ab;
								IL_00a5:
								return flag3;
								IL_00ab:
								flag3 = flag4;
								goto IL_00a5;
							}))
							{
								item3.BloodTip += "\n永久免控：未携带变化类技能（换下失效）。";
							}
						}
						break;
					}
					case 121:
						if (HasAwakenedTalent(item3, 121))
						{
							int value2;
							int num = (vlmgaI54xW9.TryGetValue(key, out value2) ? value2 : 0);
							item3.BloodKey = "qingfu";
							item3.BloodCount = num;
							item3.BloodTip = $"鬻财：已回收青蚨 {num}/6 次（推断）\n护盾每次 +20% 最大精力（总上限 300）；速度强化置为 -{Math.Min(6, num)}\n物攻视为 +{Math.Min(6, num) * 10}% 最大精力";
						}
						break;
					case 24:
					{
						bloodlineObservationState = (V0fga3wUZnJ.TryGetValue(key, out var value5) ? value5 : null);
						num2 = (bloodlineObservationState?.F83EuwVReij ?? 0) + (bloodlineObservationState?.hDwEuC7V6RV ?? 0);
						item3.BloodKey = "shiyuan";
						item3.PowerBonus = num2;
						item3.BloodCount = num2;
						if (bloodlineObservationState != null)
						{
							List<int> nT0Eum58TwB = bloodlineObservationState.NT0Eum58TwB;
							if (nT0Eum58TwB != null && nT0Eum58TwB.Count > 0)
							{
								obj = string.Join("、", from name in bloodlineObservationState.NT0Eum58TwB.Select(AttrChart.Name)
									where name.Length > 0
									select name);
								goto IL_0721;
							}
						}
						obj = "";
						goto IL_0721;
					}
					case 59:
						{
							BloodlineHitAccumulator value;
							BloodlineHitAccumulator bloodlineHitAccumulator = (EWmgaVNIgQ8.TryGetValue(key, out value) ? value : new BloodlineHitAccumulator());
							item3.BloodKey = "equation";
							item3.BloodCount = bloodlineHitAccumulator.RbsEu2f9PNO;
							StringBuilder stringBuilder = new StringBuilder("属性方程：火力 ").Append(bloodlineHitAccumulator.RbsEu2f9PNO).Append("（推断）\n").Append("当前增长上限 ")
								.Append(bloodlineHitAccumulator.QsJEuRJg5rU())
								.Append((bloodlineHitAccumulator.mRoEukr8mmL != 0) ? "（力场庇护）\n" : "\n");
							stringBuilder.Append("能源倾泻已获取：").Append((bloodlineHitAccumulator.mpBEuNj68Hy.Count > 0) ? string.Join("、", bloodlineHitAccumulator.mpBEuNj68Hy.Select(AttrChart.Name)) : "无（只有机械系）").Append('\n');
							if (spiritState != null && item != 0)
							{
								int score = EquationScore(bloodlineHitAccumulator.mpBEuNj68Hy, item, item2);
								item3.EquationNote = "能源倾泻 对 " + (CS_0024_003C_003E8__locals7.i0YEK6FeIC0?.Spirit(spiritState.Id)?.Name ?? ("#" + spiritState.Id)) + "（" + crygaFWpImF(item, item2) + "）：" + ScoreText(score);
								stringBuilder.Append(item3.EquationNote);
							}
							item3.BloodTip = stringBuilder.ToString().TrimEnd('\n');
							break;
						}
						IL_0721:
						text = (string)obj;
						value3 = ((text.Length > 0) ? ("属性[" + text.Replace("恶魔", "恶魇", StringComparison.Ordinal) + "]") : "属性×");
						item3.BloodSummary = $"增威{num2}点·{value3}·噬元{bloodlineObservationState?.wuFEuUbK5uv ?? 0}/3";
						stringBuilder2 = new StringBuilder("噬元械龙：技能威力 +").Append(num2).Append("（推断）\n");
						stringBuilder2.Append("掠夺 ").Append(bloodlineObservationState?.F83EuwVReij ?? 0).Append('/')
							.Append(120)
							.Append("：")
							.Append((text.Length > 0) ? text : "还没有")
							.Append('\n');
						if (bloodlineObservationState != null && bloodlineObservationState.wuFEuUbK5uv > 0)
						{
							SpiritState spiritState2 = Dt8gao0hMXD(bloodlineObservationState.USJEuZBTBOV.Item1, bloodlineObservationState.USJEuZBTBOV.Item2);
							if (spiritState2 != null)
							{
								stringBuilder2.Append("对当前目标（").Append(CS_0024_003C_003E8__locals7.i0YEK6FeIC0?.Spirit(spiritState2.Id)?.Name ?? ("#" + spiritState2.Id)).Append("）已打 ")
									.Append(bloodlineObservationState.wuFEuUbK5uv)
									.Append("/3\n");
							}
						}
						stringBuilder2.Append("限伤（单段 350）加成 ").Append(bloodlineObservationState?.hDwEuC7V6RV ?? 0).Append('/')
							.Append(140);
						item3.BloodTip = stringBuilder2.ToString();
						break;
					}
				}
				else if (array2.Length == 1)
				{
					BloodlineCounterRange value6;
					BloodlineCounterRange bloodlineCounterRange = (Mftgaw0NJfD.TryGetValue((flag, array2[0]), out value6) ? value6 : new BloodlineCounterRange());
					item3.Chorus = bloodlineCounterRange.vwoEuzdAQFS;
					item3.Melody = bloodlineCounterRange.AN4EufyZK4O;
					item3.BloodKey = "salem";
					item3.BloodCount = bloodlineCounterRange.vwoEuzdAQFS;
					item3.BloodTip = e4YgaJ9JapN(flag, item3, array2, CS_0024_003C_003E8__locals7.i0YEK6FeIC0);
				}
				else
				{
					int num3 = (item3.Melody = -1);
					int chorus = num3;
					item3.Chorus = chorus;
				}
			}
		}
	}

	[CompilerGenerated]
	internal static bool CFXganOs3XK(int P_0, ref CallbackScope69_0 P_1)
	{
		CallbackScope69_1 CS_0024_003C_003E8__locals4 = new CallbackScope69_1();
		CS_0024_003C_003E8__locals4.jhnEKPUj0So = P_0;
		if (CS_0024_003C_003E8__locals4.jhnEKPUj0So != 0)
		{
			if (AttrChart.Of(17, CS_0024_003C_003E8__locals4.jhnEKPUj0So) != 1)
			{
				return P_1.TR6EKu7VvIu.Any((int a) => AttrChart.Of(a, CS_0024_003C_003E8__locals4.jhnEKPUj0So) == 1);
			}
			return true;
		}
		return false;
	}

	static BloodRules()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
