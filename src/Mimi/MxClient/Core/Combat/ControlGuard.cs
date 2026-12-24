using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static class ControlGuard
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope12_0
	{
		public Dictionary<uint, int> wuYEJtQDLeu;

		public Dictionary<(uint, int), int> DrHEJw0Hd2D;

		public HashSet<uint> s8hEJCeWLsI;

		public BattleState CgqEJhSBCl0;
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public bool itpEJQJGGAN;

		public SpiritState tCyEJNKntCV;

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_1
	{
		public GuardState t56EJ9kufof;

		static CallbackScope7_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Regex YAngCF4lc5x;

	private static readonly Regex FI3gC7LhG0Q;

	private static readonly Regex squgCn9Lchs;

	private static readonly char[] GongCaekV5I;

	public static bool ReplacesGuard(uint skillId, uint previousSkillId)
	{
		bool result = false;
		while (true)
		{
			if (skillId <= 2861)
			{
				goto IL_0251;
			}
			goto IL_0023;
			IL_0023:
			if (skillId <= 3189)
			{
				if (skillId == 3069)
				{
					if (previousSkillId != 3070)
					{
						break;
					}
					goto IL_0065;
				}
				goto IL_006e;
			}
			goto IL_02f8;
			IL_0337:
			if (previousSkillId != 3240)
			{
				break;
			}
			goto IL_0065;
			IL_00c1:
			if (skillId != 3943 || previousSkillId != 3942)
			{
				break;
			}
			goto IL_0065;
			IL_006e:
			if (skillId == 3070)
			{
				if (previousSkillId != 3069)
				{
					break;
				}
				goto IL_0065;
			}
			goto IL_0099;
			IL_0382:
			if (skillId != 2394)
			{
				if (skillId != 2861 || previousSkillId != 2859)
				{
					break;
				}
				goto IL_0065;
			}
			goto IL_0409;
			IL_0099:
			if (skillId != 3189 || previousSkillId != 3188)
			{
				break;
			}
			int num = 28;
			goto IL_0106;
			IL_0354:
			if (skillId != 3240)
			{
				if (skillId != 3241)
				{
					break;
				}
				goto IL_0337;
			}
			goto IL_03be;
			IL_0065:
			return true;
			IL_0106:
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 3:
					break;
				case 35:
					goto IL_0023;
				case 28:
					goto IL_0065;
				case 27:
					goto IL_006e;
				case 22:
					goto IL_0099;
				case 10:
					goto IL_00c1;
				case 0:
					goto IL_00e9;
				case 6:
				case 33:
					return result;
				case 1024:
					continue;
				case 5:
					goto IL_0234;
				case 2:
					goto IL_0251;
				case 34:
					goto IL_02d8;
				case 29:
					goto IL_02f8;
				case 18:
					goto IL_030f;
				case 7:
					goto IL_0337;
				case 21:
					goto IL_0354;
				case 31:
					goto IL_0382;
				case 9:
					goto IL_03be;
				case 13:
					goto IL_03d8;
				case 26:
					goto IL_0409;
				case 19:
					goto IL_0423;
				default:
					goto end_IL_000b;
				}
				break;
			}
			continue;
			IL_0409:
			if (previousSkillId != 2393)
			{
				break;
			}
			goto IL_0065;
			IL_0251:
			if (skillId <= 2227)
			{
				if (skillId == 1838)
				{
					goto IL_0234;
				}
				if (skillId != 1839)
				{
					goto IL_0423;
				}
				goto IL_00e9;
			}
			if (skillId <= 2393)
			{
				if (skillId != 2228)
				{
					goto IL_030f;
				}
				if (previousSkillId != 2227)
				{
					break;
				}
				goto IL_0065;
			}
			goto IL_0382;
			IL_0234:
			if (previousSkillId != 1839)
			{
				break;
			}
			goto IL_0065;
			IL_02f8:
			if (skillId > 3241)
			{
				goto IL_03d8;
			}
			goto IL_0354;
			IL_0423:
			if (skillId != 2227)
			{
				break;
			}
			goto IL_02d8;
			IL_02d8:
			if (previousSkillId != 2228)
			{
				num = 43;
				goto IL_0106;
			}
			goto IL_0065;
			IL_03be:
			if (previousSkillId != 3241)
			{
				break;
			}
			goto IL_0065;
			IL_00e9:
			if (previousSkillId != 1838)
			{
				break;
			}
			goto IL_0065;
			IL_03d8:
			if (skillId != 3942)
			{
				goto IL_00c1;
			}
			if (previousSkillId != 3943)
			{
				break;
			}
			goto IL_0065;
			IL_030f:
			if (skillId != 2393 || previousSkillId != 2394)
			{
				break;
			}
			goto IL_0065;
			end_IL_000b:
			break;
		}
		return false;
	}

	public static bool PersistsOnBench(uint skillId)
	{
		if (skillId == 1604 || skillId == 3383)
		{
			return true;
		}
		return false;
	}

	public static bool KeepsGuardOnLeave(uint skillId)
	{
		if (skillId != 2622)
		{
			return PersistsOnBench(skillId);
		}
		return true;
	}

	public static string DurationLabel(GuardState? guard)
	{
		if (guard != null)
		{
			if (!guard.Permanent)
			{
				if (!guard.CountdownUnknown)
				{
					if (guard.Turns <= 0)
					{
						return "无";
					}
					return guard.Turns.ToString();
				}
				return "未定";
			}
			return "永久";
		}
		return "无";
	}

	public static string ScopeLabel(string scope)
	{
		return scope switch
		{
			"ControlExceptBindAndDebuff" => "睡眠、冰冻、恐惧、麻醉、迷惑、混乱与负面强化", 
			"PureShield" => "冰冻、睡眠、烧伤、中毒、寄生", 
			"NonControl" => "烧伤、诅咒、寄生、中毒、剧毒", 
			"ControlOnly" => "睡眠、冰冻、恐惧、麻醉、迷惑、混乱、束缚", 
			"AllExceptBurn" => "除烧伤外的异常状态", 
			"AllExceptPoisonParasite" => "除中毒、剧毒、寄生外的异常状态", 
			"ControlAndCurse" => "七种控制异常与诅咒", 
			"SleepFreezeFear" => "睡眠、冰冻、恐惧", 
			"SleepFreezeFearBindAndDebuff" => "睡眠、冰冻、恐惧、束缚与负面强化", 
			"AllExceptCurse" => "除诅咒外的异常状态", 
			"ControlExceptBind" => "睡眠、冰冻、恐惧、麻醉、迷惑、混乱", 
			"ConfusionAndCurse" => "混乱、诅咒", 
			"ControlExceptConfusion" => "睡眠、冰冻、恐惧、麻醉、迷惑、束缚", 
			_ => "所有异常状态", 
		};
	}

	public static string ShortScopeLabel(string scope)
	{
		if (scope == null)
		{
			goto IL_012a;
		}
		switch (scope.Length)
		{
		case 10:
			break;
		case 14:
			goto IL_0107;
		default:
			goto IL_012a;
		case 17:
			goto IL_0136;
		case 23:
			goto IL_0197;
		case 15:
			goto IL_01bd;
		case 26:
			goto IL_022b;
		case 11:
			goto IL_024e;
		case 28:
			goto IL_0271;
		case 13:
			goto IL_0291;
		case 22:
			goto IL_02b7;
		}
		char c = scope[0];
		string result;
		if (c == 'N')
		{
			if (!(scope == "NonControl"))
			{
				goto IL_012a;
			}
			result = "部分免疫";
		}
		else
		{
			if (c != 'P' || !(scope == "PureShield"))
			{
				goto IL_012a;
			}
			result = "冰冻睡眠及三种掉血异常免疫";
		}
		goto IL_0222;
		IL_024e:
		if (!(scope == "ControlOnly"))
		{
			goto IL_012a;
		}
		result = "控制免疫";
		goto IL_0222;
		IL_0291:
		if (!(scope == "AllExceptBurn"))
		{
			goto IL_012a;
		}
		result = "异常免疫（烧伤除外）";
		goto IL_0222;
		IL_0222:
		return result;
		IL_012a:
		result = "防控";
		goto IL_0222;
		IL_0197:
		if (!(scope == "AllExceptPoisonParasite"))
		{
			goto IL_012a;
		}
		result = "异常免疫（毒与寄生除外）";
		goto IL_0222;
		IL_0271:
		if (scope == "SleepFreezeFearBindAndDebuff")
		{
			result = "四控及负面免疫";
			goto IL_0222;
		}
		goto IL_012a;
		IL_02b7:
		if (!(scope == "ControlExceptConfusion"))
		{
			goto IL_012a;
		}
		result = "控制免疫（混乱除外）";
		goto IL_0222;
		IL_01bd:
		c = scope[0];
		if (c == 'C')
		{
			if (!(scope == "ControlAndCurse"))
			{
				goto IL_012a;
			}
			result = "控制及诅咒免疫";
		}
		else
		{
			if (c != 'S' || !(scope == "SleepFreezeFear"))
			{
				goto IL_012a;
			}
			result = "睡眠、冰冻、恐惧免疫";
		}
		goto IL_0222;
		IL_0107:
		if (!(scope == "AllExceptCurse"))
		{
			goto IL_012a;
		}
		result = "异常免疫（诅咒除外）";
		goto IL_0222;
		IL_0136:
		c = scope[3];
		if (c == 'f')
		{
			if (!(scope == "ConfusionAndCurse"))
			{
				goto IL_012a;
			}
			result = "混乱诅咒免疫";
		}
		else
		{
			if (c != 't' || !(scope == "ControlExceptBind"))
			{
				goto IL_012a;
			}
			result = "控制免疫（束缚除外）";
		}
		goto IL_0222;
		IL_022b:
		if (!(scope == "ControlExceptBindAndDebuff"))
		{
			goto IL_012a;
		}
		result = "六控及负面免疫";
		goto IL_0222;
	}

	public static string ActiveSummary(SpiritState pet)
	{
		CallbackScope7_0 CS_0024_003C_003E8__locals15 = new CallbackScope7_0();
		CS_0024_003C_003E8__locals15.tCyEJNKntCV = pet;
		if (CS_0024_003C_003E8__locals15.tCyEJNKntCV.Died)
		{
			return "";
		}
		bool flag = CS_0024_003C_003E8__locals15.tCyEJNKntCV.FieldStatusKnown;
		if (flag)
		{
			ushort immuneStatus = CS_0024_003C_003E8__locals15.tCyEJNKntCV.ImmuneStatus;
			bool flag2 = ((immuneStatus == 0 || immuneStatus == 8191) ? true : false);
			flag = !flag2;
		}
		CS_0024_003C_003E8__locals15.itpEJQJGGAN = flag && (CS_0024_003C_003E8__locals15.tCyEJNKntCV.ImmuneStatus & 0x8000) == 0;
		GuardState[] source = CS_0024_003C_003E8__locals15.tCyEJNKntCV.Guards.Where((GuardState g) => g.Active && (!CS_0024_003C_003E8__locals15.itpEJQJGGAN || g.SkillId != 1097 || !(g.Scope == "AllAbnormal"))).ToArray();
		GuardState[] array = source.Where((GuardState g) => g.Scope == "AllAbnormal").ToArray();
		if (array.Length == 0 || array.All(delegate(GuardState g)
		{
			CallbackScope7_1 CS_0024_003C_003E8__locals16 = new CallbackScope7_1();
			CS_0024_003C_003E8__locals16.t56EJ9kufof = g;
			return !CS_0024_003C_003E8__locals16.t56EJ9kufof.Permanent && CS_0024_003C_003E8__locals16.t56EJ9kufof.CountdownUnknown && CS_0024_003C_003E8__locals15.tCyEJNKntCV.gNZgi2753Ta().Any((SummaryGuardReceipt r) => r.TDJg1gX68NJ() == CS_0024_003C_003E8__locals16.t56EJ9kufof.SkillId && r.kPkg1PUdlSp());
		}))
		{
			string text = SummaryGuardTracker.lC7g1JfLv8W(CS_0024_003C_003E8__locals15.tCyEJNKntCV);
			if (text != null)
			{
				return text;
			}
		}
		if (array.Length != 0)
		{
			source = array;
		}
		IEnumerable<string> enumerable = from g in source
			group g by g.Scope into g
			orderby (g.Key == "NonControl") ? 1 : 0, g.Key
			where !g.Any((GuardState x) => x.Permanent)
			select ShortScopeLabel(g.Key) + W77gCesugwV(g);
		if (CS_0024_003C_003E8__locals15.tCyEJNKntCV.Id == 2806 && source.Any((GuardState g) => g.SkillId == 2429 && (g.Turns > 0 || (g.CountdownUnknown && g.MinimumTurns > 0))))
		{
			enumerable = enumerable.Append("轮回");
		}
		return string.Join("·", enumerable);
	}

	private static string W77gCesugwV(IEnumerable<GuardState> P_0)
	{
		GuardState[] source = P_0.ToArray();
		int num = source.Max((GuardState g) => (!g.CountdownUnknown) ? g.Turns : g.MinimumTurns);
		bool flag = source.Any((GuardState g) => g.CountdownUnknown && g.MaximumTurns <= 0);
		int num2 = source.Max((GuardState g) => (!g.CountdownUnknown) ? g.Turns : g.MaximumTurns);
		if (flag || num != num2)
		{
			return "";
		}
		return num + "回合";
	}

	public static int KnownVariableTurns(uint skillId, SpiritState? caster)
	{
		if (skillId != 2393 || caster == null || !caster.IsOpeningEntry)
		{
			return 0;
		}
		return 2;
	}

	public static bool PausesWhenInterrupted(uint skillId)
	{
		if (skillId > 3383)
		{
			if (skillId <= 3615)
			{
				if (skillId <= 3495)
				{
					if (skillId != 3402 && skillId - 3489 > 1 && skillId != 3495)
					{
						goto IL_0279;
					}
				}
				else if (skillId != 3497 && skillId != 3598 && skillId != 3615)
				{
					goto IL_0279;
				}
			}
			else if (skillId <= 3768)
			{
				if (skillId != 3673 && skillId != 3694 && skillId != 3768)
				{
					goto IL_0279;
				}
			}
			else if (skillId > 3807)
			{
				if (skillId - 3810 > 1 && skillId != 3910)
				{
					goto IL_0279;
				}
			}
			else if (skillId != 3790 && skillId != 3807)
			{
				goto IL_0279;
			}
		}
		else if (skillId <= 3037)
		{
			if (skillId > 2682)
			{
				if (skillId != 2710 && skillId != 2891 && skillId != 3037)
				{
					goto IL_0279;
				}
			}
			else if (skillId != 1541 && skillId - 1604 > 1 && skillId != 2682)
			{
				goto IL_0279;
			}
		}
		else if (skillId > 3180)
		{
			if (skillId <= 3240)
			{
				if (skillId != 3183 && skillId != 3240)
				{
					goto IL_0279;
				}
			}
			else if (skillId != 3267 && skillId != 3383)
			{
				goto IL_0279;
			}
		}
		else if (skillId != 3044 && skillId != 3146 && skillId != 3180)
		{
			goto IL_0279;
		}
		return true;
		IL_0279:
		return false;
	}

	public static bool PausesAfterMiss(uint skillId)
	{
		return skillId == 3240;
	}

	public static HashSet<uint> InterruptedOwners(BattleState state, FightResult result)
	{
		CallbackScope12_0 P_ = default(CallbackScope12_0);
		P_.CgqEJhSBCl0 = state;
		P_.s8hEJCeWLsI = new HashSet<uint>();
		P_.wuYEJtQDLeu = new Dictionary<uint, int>
		{
			[P_.CgqEJhSBCl0.MyUin] = P_.CgqEJhSBCl0.MyActiveIndex,
			[P_.CgqEJhSBCl0.RivalUin] = P_.CgqEJhSBCl0.RivalActiveIndex
		};
		P_.DrHEJw0Hd2D = new Dictionary<(uint, int), int>();
		foreach (SpiritState mySpirit in P_.CgqEJhSBCl0.MySpirits)
		{
			if (mySpirit.Id != 0)
			{
				P_.DrHEJw0Hd2D[(P_.CgqEJhSBCl0.MyUin, mySpirit.Index)] = mySpirit.Hp;
			}
		}
		foreach (SpiritState rivalSpirit in P_.CgqEJhSBCl0.RivalSpirits)
		{
			if (rivalSpirit.Id != 0)
			{
				P_.DrHEJw0Hd2D[(P_.CgqEJhSBCl0.RivalUin, rivalSpirit.Index)] = rivalSpirit.Hp;
			}
		}
		foreach (FightBlock block in result.Blocks)
		{
			if (!(block.Value is AttackResInfo attackResInfo))
			{
				continue;
			}
			uint[] array = new uint[2]
			{
				P_.CgqEJhSBCl0.MyUin,
				P_.CgqEJhSBCl0.RivalUin
			};
			foreach (uint num2 in array)
			{
				int num3;
				if (attackResInfo.OffenseId == num2 && attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						num3 = (int)attackResInfo.SkillId;
						goto IL_02a0;
					}
				}
				num3 = ((attackResInfo.OffenseId == num2 && attackResInfo.OffenseIndex > 0) ? attackResInfo.OffenseIndex : ((attackResInfo.DefenseId != num2 || attackResInfo.DefenseIndex <= 0) ? P_.wuYEJtQDLeu[num2] : attackResInfo.DefenseIndex));
				goto IL_02a0;
				IL_02a0:
				int num4 = num3;
				if (P_.DrHEJw0Hd2D.ContainsKey((num2, num4)))
				{
					P_.wuYEJtQDLeu[num2] = num4;
				}
			}
			foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
			{
				if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
				{
					nkSgCiceSvM(attackAffect.Id, attackAffect.Index, attackAffect.HpVar.HpLeft, ref P_);
				}
				if (attackAffect.HasAllHp && attackAffect.AllSpiritsHp.Count >= 6)
				{
					for (int i = 0; i < attackAffect.AllSpiritsHp.Count; i++)
					{
						nkSgCiceSvM(attackAffect.Id, i + 1, attackAffect.AllSpiritsHp[i], ref P_);
					}
				}
			}
		}
		return P_.s8hEJCeWLsI;
	}

	public static int SpecifiedTurns(string? description)
	{
		if (!string.IsNullOrEmpty(description) && (description.Contains("免疫", StringComparison.Ordinal) || description.Contains("防控", StringComparison.Ordinal) || description.Contains("不会被控制", StringComparison.Ordinal)))
		{
			int num = 0;
			foreach (Match item in FI3gC7LhG0Q.Matches(description))
			{
				int num2 = description.LastIndexOfAny(GongCaekV5I, item.Index) + 1;
				Regex regex = squgCn9Lchs;
				int num3 = num2;
				if (regex.IsMatch(description.Substring(num3, item.Index - num3)))
				{
					continue;
				}
				string value = item.Groups["turns"].Value;
				int result;
				int num4 = ((!int.TryParse(value, out result)) ? ("一二三四五六七八九十".IndexOf(value, StringComparison.Ordinal) + 1) : result);
				int num5 = num4;
				if ((num5 >= 1 && num5 <= 12) || 1 == 0)
				{
					if (num != 0 && num != num5)
					{
						return 0;
					}
					num = num5;
				}
			}
			return num;
		}
		return 0;
	}

	public static bool IsControlSkill(string? description)
	{
		if (!string.IsNullOrEmpty(description) && description.Contains("免疫异常"))
		{
			return description.Contains("回合");
		}
		return false;
	}

	public static int ParseTurns(string? description, int fallback = 5)
	{
		if (string.IsNullOrEmpty(description))
		{
			return fallback;
		}
		Match match = YAngCF4lc5x.Match(description);
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result) && result > 0 && result <= 12)
		{
			return result;
		}
		int num = 1;
		while (true)
		{
			if (num > 10)
			{
				return fallback;
			}
			if (description.Contains(num switch
			{
				2 => "二", 
				1 => "一", 
				7 => "七", 
				9 => "九", 
				4 => "四", 
				6 => "六", 
				3 => "三", 
				8 => "八", 
				5 => "五", 
				_ => "十", 
			} + "回合"))
			{
				break;
			}
			num++;
		}
		return num;
	}

	public static bool ExpiringSoon(int turnsLeft, bool actedFirst)
	{
		return turnsLeft == 1 && actedFirst;
	}

	public static string ExpiringText(bool mine)
	{
		return "⚠ " + (mine ? "我方" : "对方") + "防控即将消失（剩 1 回合，先手出手后消失）";
	}

	public static string Describe(int myTurns, int rivalTurns)
	{
		if (rivalTurns <= 0)
		{
			return $"防控：对方无（可控）· 我方 {myTurns}";
		}
		return $"防控：对方 {rivalTurns} 回合（免疫中）· 我方 {myTurns}";
	}

	static ControlGuard()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		YAngCF4lc5x = new Regex("([0-9]+)\\s*回合", RegexOptions.Compiled);
		FI3gC7LhG0Q = new Regex("(?<turns>[0-9]{1,2}|[一二三四五六七八九十])\\s*回合(?:(?:内|中)[，、]?)?\\s*(?:自身|自己)?\\s*(?:免疫(?:所有)?(?:异常(?:状态)?|控制(?:类?异常)?)|不会被控制|获得防控)|(?:免疫(?:所有)?(?:异常(?:状态)?|控制(?:类?异常)?)|不会被控制|获得防控)(?:(?:及|与|和|、)负面(?:强化)?)?(?:(?:并)?召唤[^，。；、：]{1,18}?(?:均持续|持续)|[，,]?(?:均持续|持续))?\\s*(?<turns>[0-9]{1,2}|[一二三四五六七八九十])\\s*回合", RegexOptions.Compiled);
		squgCn9Lchs = new Regex("若|如果|则|几率|概率|先手时|后手时|成功时|失败时|首回合|次回合|末回合|后续回合|短暂|暂时|短时间|对手(?:可|会)?$|使对手|忽视对手", RegexOptions.Compiled);
		GongCaekV5I = new char[7] { '。', '！', '；', ';', '：', ':', '\n' };
	}

	[CompilerGenerated]
	internal static void nkSgCiceSvM(uint P_0, int P_1, int P_2, ref CallbackScope12_0 P_3)
	{
		if (P_3.wuYEJtQDLeu.TryGetValue(P_0, out var value))
		{
			if (P_1 == value && P_2 == 0 && P_3.DrHEJw0Hd2D.TryGetValue((P_0, P_1), out var value2) && value2 > 0)
			{
				P_3.s8hEJCeWLsI.Add(P_3.CgqEJhSBCl0.MyUin);
				P_3.s8hEJCeWLsI.Add(P_3.CgqEJhSBCl0.RivalUin);
			}
			P_3.DrHEJw0Hd2D[(P_0, P_1)] = P_2;
		}
	}
}
