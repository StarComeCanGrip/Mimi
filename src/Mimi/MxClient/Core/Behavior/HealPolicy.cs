using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class HealPolicy
{
	[CompilerGenerated]
	private sealed class CallbackScope31_0
	{
		public int HyfKourxMgF;

		static CallbackScope31_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope31_1
	{
		public int bWjKoPvXLj0;

		static CallbackScope31_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public int qKwKoolvBEX;

		public int peKKoMLD6el;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Regex UGFHqjgaX6t;

	private static readonly Regex tYpHqZYZbHt;

	private static readonly string[] gFMHqU8tTvC;

	private static readonly string[] TjVHqmFUcyB;

	private static readonly string[] mxHHqtULMP1;

	private static readonly string[] rg5HqwMAVC7;

	private static readonly string[] xTLHqCkDPPK;

	private static readonly string[] P6vHqhbG0d4;

	private static readonly string[] BmRHqXoDGCj;

	private static readonly string[] RiuHqRRmWCq;

	private static readonly string[] QjaHqQpk67g;

	private static readonly string[] FAnHqNZvoUJ;

	private static readonly string[] vyhHq2op948;

	private static readonly string[] nDEHq9KJLwC;

	private static readonly string[] DuTHqkmJmMF;

	private static readonly string[] aHWHqpy2RIW;

	private static readonly string[] NXfHqs3WfqS;

	private static readonly string[] d0JHqTajXTA;

	private static readonly string[] FMCHqAMwKwW;

	private static readonly string[] M6dHq19M16l;

	public const int ChangYuBieYin = 2647;

	public const int DiaoLongRuHuaHun = 3748;

	private static bool tKcHqvuGbpN(string P_0, string[] P_1)
	{
		foreach (string value in P_1)
		{
			if (P_0.Contains(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public static HealPlan Plan(string? description)
	{
		bool flag = false;
		string oldValue = null;
		int num = 0;
		HealScope healScope = HealScope.None;
		HealPlan healPlan = default(HealPlan);
		HealPlan result = default(HealPlan);
		HealPick healPick = HealPick.Static;
		bool flag2 = false;
		while (!string.IsNullOrWhiteSpace(description))
		{
			HealPlan? healPlan2 = null;
			bool flag3;
			while (true)
			{
				IL_0037:
				flag3 = false;
				string[] array = UGFHqjgaX6t.Split(description);
				while (true)
				{
					IL_0672:
					int num2 = 0;
					while (true)
					{
						IL_0057:
						if (num2 >= array.Length)
						{
							if (!healPlan2.HasValue)
							{
								break;
							}
							goto IL_0659;
						}
						while (true)
						{
							IL_008b:
							string text = array[num2];
							while (true)
							{
								IL_0099:
								if (text.Length != 0)
								{
									while (tKcHqvuGbpN(text, gFMHqU8tTvC))
									{
										while (!tKcHqvuGbpN(text, rg5HqwMAVC7))
										{
											while (true)
											{
												IL_05f4:
												string text2 = text.Replace("自身全体", "自身", StringComparison.Ordinal);
												while (true)
												{
													IL_00da:
													string text3 = text2;
													string[] m6dHq19M16l = M6dHq19M16l;
													int num3 = 7;
													while (true)
													{
														int num4 = num3;
														while (true)
														{
															int num6;
															int num8;
															int num9;
															int num5;
															int num7;
															bool benchOnly;
															switch (num4)
															{
															case 11:
																break;
															case 3:
															case 13:
																goto IL_0057;
															case 8:
															case 17:
																goto IL_008b;
															case 1:
																goto IL_0099;
															case 37:
																goto IL_00da;
															case 33:
																if (!tKcHqvuGbpN(text2, DuTHqkmJmMF))
																{
																	goto case 20;
																}
																num6 = 2;
																goto IL_057e;
															case 28:
																if (!tKcHqvuGbpN(text2, vyhHq2op948))
																{
																	if (!tKcHqvuGbpN(text2, d0JHqTajXTA))
																	{
																		goto case 27;
																	}
																	num6 = 5;
																}
																else
																{
																	num6 = 0;
																}
																goto IL_057e;
															case 0:
																flag = tKcHqvuGbpN(text2, QjaHqQpk67g);
																goto default;
															case 6:
																oldValue = m6dHq19M16l[num];
																goto case 46;
															case 47:
																flag3 = true;
																goto end_IL_0604;
															case 40:
																if (!tKcHqvuGbpN(text2, TjVHqmFUcyB))
																{
																	goto end_IL_0604;
																}
																goto case 4;
															case 14:
																if (healScope == HealScope.Ally)
																{
																	goto case 45;
																}
																num8 = 0;
																goto IL_059b;
															case 35:
																num6 = 0;
																goto IL_057e;
															case 18:
																healPlan2 = healPlan;
																goto end_IL_0604;
															case 12:
																return result;
															case 38:
																if (num < m6dHq19M16l.Length)
																{
																	goto case 6;
																}
																goto case 41;
															case 2:
																if (tYpHqZYZbHt.IsMatch(text2))
																{
																	goto IL_054b;
																}
																goto case 31;
															case 4:
																if (!tKcHqvuGbpN(text2, xTLHqCkDPPK))
																{
																	goto case 2;
																}
																goto IL_054b;
															case 26:
																if (!tKcHqvuGbpN(text2, BmRHqXoDGCj))
																{
																	goto end_IL_0604;
																}
																goto case 24;
															case 42:
																if (healPick == HealPick.Static)
																{
																	goto case 9;
																}
																goto case 16;
															case 24:
																if (tKcHqvuGbpN(text2, RiuHqRRmWCq))
																{
																	goto case 28;
																}
																goto case 47;
															case 36:
																if (!healPlan2.HasValue)
																{
																	goto case 18;
																}
																goto case 23;
															case 20:
																if (!tKcHqvuGbpN(text2, aHWHqpy2RIW))
																{
																	goto case 34;
																}
																num6 = 3;
																goto IL_057e;
															case 44:
																num9 = 2;
																goto IL_0554;
															case 27:
																if (tKcHqvuGbpN(text2, FMCHqAMwKwW))
																{
																	num6 = 6;
																}
																else
																{
																	if (!tKcHqvuGbpN(text2, nDEHq9KJLwC))
																	{
																		goto case 33;
																	}
																	num6 = 1;
																}
																goto IL_057e;
															case 7:
																num = 0;
																goto case 38;
															case 31:
																if (tKcHqvuGbpN(text2, P6vHqhbG0d4))
																{
																	goto case 26;
																}
																goto case 24;
															case 23:
																if (!n33HqB2d0Ih(healPlan, healPlan2.Value))
																{
																	goto end_IL_0604;
																}
																goto case 18;
															case 46:
																text3 = text3.Replace(oldValue, "", StringComparison.Ordinal);
																num++;
																goto case 38;
															default:
																if (!text2.Contains("场下", StringComparison.Ordinal))
																{
																	goto IL_05d7;
																}
																num5 = ((!flag) ? 1 : 0);
																goto IL_05b7;
															case 41:
																if (!tKcHqvuGbpN(text3, mxHHqtULMP1))
																{
																	goto case 40;
																}
																goto case 4;
															case 9:
																num7 = (tKcHqvuGbpN(text2, FAnHqNZvoUJ) ? 1 : 0);
																goto IL_055e;
															case 45:
																num8 = (text2.Contains("场下", StringComparison.Ordinal) ? 1 : 0);
																goto IL_059b;
															case 34:
																if (!tKcHqvuGbpN(text2, NXfHqs3WfqS))
																{
																	goto case 35;
																}
																num6 = 4;
																goto IL_057e;
															case 54:
																num5 = 0;
																goto IL_05b7;
															case 16:
																num7 = 0;
																goto IL_055e;
															case 1035:
																continue;
															case 15:
																goto IL_05f4;
															case 5:
																goto IL_0604;
															case 30:
																goto IL_0621;
															case 10:
															case 29:
															case 32:
															case 43:
																goto end_IL_0604;
															case 39:
																goto IL_0659;
															case 19:
																goto IL_0672;
															case 22:
																goto IL_06ac;
															case 21:
																goto end_IL_06ac;
																IL_054b:
																flag3 = true;
																goto end_IL_0604;
																IL_05b7:
																flag2 = (byte)num5 != 0;
																goto case 42;
																IL_055e:
																if ((num7 | (flag2 ? 1 : 0)) == 0)
																{
																	goto case 44;
																}
																num9 = 3;
																goto IL_0554;
																IL_0554:
																healScope = (HealScope)num9;
																goto case 14;
																IL_057e:
																healPick = (HealPick)num6;
																if (healPick == HealPick.Static)
																{
																	goto case 0;
																}
																flag = true;
																goto default;
																IL_059b:
																benchOnly = (byte)num8 != 0;
																healPlan = new HealPlan(healScope, healPick, benchOnly);
																goto case 36;
															}
															break;
														}
														break;
														IL_05d7:
														num3 = 54;
													}
													break;
												}
												break;
											}
											goto end_IL_0099;
											end_IL_0604:
											break;
											IL_0604:;
										}
										break;
										IL_0621:;
									}
								}
								num2++;
								goto IL_0057;
								end_IL_0099:
								break;
							}
							break;
						}
						goto IL_0037;
						IL_0659:
						return healPlan2.GetValueOrDefault();
					}
					break;
				}
				break;
			}
			if (!flag3)
			{
				return HealPlan.None;
			}
			return new HealPlan(HealScope.SelfOnly, HealPick.Static, BenchOnly: false);
			end_IL_06ac:
			break;
			IL_06ac:;
		}
		return HealPlan.None;
	}

	private static bool n33HqB2d0Ih(HealPlan P_0, HealPlan P_1)
	{
		if (!P_0.Specific || P_1.Specific)
		{
			if (!P_0.Specific && P_1.Specific)
			{
				return false;
			}
			if (P_0.Scope == HealScope.Team)
			{
				return P_1.Scope != HealScope.Team;
			}
			return false;
		}
		return true;
	}

	public static HealPlan PlanFor(int skillId, string? description, int ppNow, int ppMax = 3)
	{
		if (ppNow == 0)
		{
			return HealPlan.None;
		}
		if (skillId == 2647)
		{
			int num = ((ppNow >= 0) ? ppNow : ppMax);
			int num2 = num;
			if (num2 <= 0)
			{
				return HealPlan.None;
			}
			int num3 = num2 - 1;
			return new HealPlan(HealScope.Ally, (num3 >= 2) ? HealPick.LowestMaxHp : HealPick.LowestHpValue, BenchOnly: true);
		}
		return Plan(description);
	}

	public static HealPlan PpPlanFor(int skillId, int ppNow, bool extraPpCost = false, int sketchTarget = -1)
	{
		if (ppNow == 0)
		{
			return HealPlan.None;
		}
		int num = ppNow - (extraPpCost ? 1 : 0);
		HealPlan result;
		if (skillId > 1827)
		{
			if (skillId == 1871)
			{
				result = new HealPlan(HealScope.Ally, HealPick.LowestHpValue, BenchOnly: true);
			}
			else if (skillId != 2647)
			{
				if (skillId != 3748 || num < 3)
				{
					goto IL_0122;
				}
				HealPlan healPlan = new HealPlan(HealScope.Ally, HealPick.LowestMaxHp, BenchOnly: true);
				healPlan.n9pHqDgrPB0(P_0: true);
				healPlan.SYHHqY459Kn((num >= 5 && sketchTarget >= 0) ? new int?(sketchTarget) : ((int?)null));
				result = healPlan;
			}
			else
			{
				HealPlan healPlan2 = PlanFor(skillId, null, ppNow);
				healPlan2.n9pHqDgrPB0(P_0: true);
				result = healPlan2;
			}
		}
		else if (skillId != 1605)
		{
			if (skillId != 1827)
			{
				goto IL_0122;
			}
			result = new HealPlan(HealScope.Ally, HealPick.LowestHpValue, BenchOnly: true, 20);
		}
		else
		{
			result = new HealPlan(HealScope.Ally, HealPick.LowestHpValue, BenchOnly: true, 30);
		}
		goto IL_012b;
		IL_012b:
		return result;
		IL_0122:
		result = HealPlan.None;
		goto IL_012b;
	}

	public static HealScope Scope(string? description)
	{
		return Plan(description).Scope;
	}

	public static bool HealsTeam(string? description)
	{
		return Plan(description).HealsMates;
	}

	public static bool IsLowestHp(string? description)
	{
		return Plan(description).Pick == HealPick.LowestHp;
	}

	public static int PickOneTarget(IReadOnlyList<HealCandidate> allies, IEnumerable<(int Index, HealPlan Plan)> healers, int activeIndex = -1)
	{
		return PickPpTargets(allies, healers, activeIndex).Primary;
	}

	public static (int Primary, int Extra) PickPpTargets(IReadOnlyList<HealCandidate> allies, IEnumerable<(int Index, HealPlan Plan)> healers, int activeIndex = -1)
	{
		using (IEnumerator<(int, HealPlan)> enumerator = healers.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CallbackScope31_0 CS_0024_003C_003E8__locals11 = new CallbackScope31_0();
				(int, HealPlan) current = enumerator.Current;
				CS_0024_003C_003E8__locals11.HyfKourxMgF = current.Item1;
				HealPlan item = current.Item2;
				CallbackScope31_1 CS_0024_003C_003E8__locals12 = new CallbackScope31_1();
				if (!allies.Any((HealCandidate a) => a.Index == CS_0024_003C_003E8__locals11.HyfKourxMgF && a.Alive))
				{
					continue;
				}
				int num = (item.nShHqOMPMG3() ? CS_0024_003C_003E8__locals11.HyfKourxMgF : activeIndex);
				int num2 = PickTarget(allies, item, CS_0024_003C_003E8__locals11.HyfKourxMgF, num);
				if (num2 < 0)
				{
					continue;
				}
				int? num3 = item.IK6HqdN1CJQ();
				int item2;
				if (num3.HasValue)
				{
					CS_0024_003C_003E8__locals12.bWjKoPvXLj0 = num3.GetValueOrDefault();
					if (CS_0024_003C_003E8__locals12.bWjKoPvXLj0 != num2 && CS_0024_003C_003E8__locals12.bWjKoPvXLj0 != CS_0024_003C_003E8__locals11.HyfKourxMgF && CS_0024_003C_003E8__locals12.bWjKoPvXLj0 != num && allies.Any((HealCandidate a) => a.Index == CS_0024_003C_003E8__locals12.bWjKoPvXLj0 && a.Alive))
					{
						item2 = CS_0024_003C_003E8__locals12.bWjKoPvXLj0;
						goto IL_013f;
					}
				}
				item2 = -1;
				goto IL_013f;
				IL_013f:
				return (Primary: num2, Extra: item2);
			}
		}
		return (Primary: -1, Extra: -1);
	}

	public static int PickTarget(IReadOnlyList<HealCandidate> allies, string? description, int healerIndex)
	{
		return PickTarget(allies, Plan(description), healerIndex);
	}

	public static int PickTarget(IReadOnlyList<HealCandidate> allies, HealPlan plan, int healerIndex, int activeIndex = -1)
	{
		CallbackScope33_0 CS_0024_003C_003E8__locals6 = new CallbackScope33_0();
		CS_0024_003C_003E8__locals6.qKwKoolvBEX = healerIndex;
		if (plan.Scope != HealScope.Ally)
		{
			return -1;
		}
		List<HealCandidate> list = new List<HealCandidate>(allies.Count);
		foreach (HealCandidate ally in allies)
		{
			if (ally.Alive && ally.Index != CS_0024_003C_003E8__locals6.qKwKoolvBEX && (!plan.BenchOnly || ally.Index != activeIndex))
			{
				list.Add(ally);
			}
		}
		if (list.Count == 0)
		{
			return -1;
		}
		CS_0024_003C_003E8__locals6.peKKoMLD6el = (int)((plan.PreHealPercent > 0) ? ((long)allies.FirstOrDefault((HealCandidate a) => a.Index == CS_0024_003C_003E8__locals6.qKwKoolvBEX).MaxHp * (long)plan.PreHealPercent / 100) : 0);
		return (plan.Pick switch
		{
			HealPick.First => list.OrderBy((HealCandidate a) => a.Index), 
			HealPick.LowestHp => list.OrderBy(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.HpPercent;
			}).ThenByDescending(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.MaxHp;
			}).ThenBy(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.Index;
			}), 
			HealPick.HighestHp => list.OrderByDescending(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.Hp;
			}).ThenBy(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.Index;
			}), 
			HealPick.LowestMaxHp => list.OrderBy(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.MaxHp;
			}).ThenBy(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.Index;
			}), 
			HealPick.LowestHpValue => from a in list
				orderby (CS_0024_003C_003E8__locals6.peKKoMLD6el <= 0) ? a.Hp : Math.Min(a.MaxHp, a.Hp + CS_0024_003C_003E8__locals6.peKKoMLD6el), a.Index
				select a, 
			_ => list.OrderByDescending(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.MaxHp;
			}).ThenBy(delegate(HealCandidate a)
			{
				HealCandidate healCandidate = a;
				return healCandidate.Index;
			}), 
		}).First().Index;
	}

	static HealPolicy()
	{
		while (true)
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
			while (true)
			{
				UGFHqjgaX6t = new Regex("[。；;！!，,]|并|同时|且|则", RegexOptions.Compiled);
				while (true)
				{
					IL_0032:
					tYpHqZYZbHt = new Regex("(回复|恢复)自身(?![与和及、]|队友)", RegexOptions.Compiled);
					while (true)
					{
						IL_0049:
						gFMHqU8tTvC = new string[5] { "回复", "恢复", "治疗", "医治", "回血" };
						TjVHqmFUcyB = new string[3] { "治疗", "医治", "回血" };
						mxHHqtULMP1 = new string[5] { "精力", "生命", "HP", "血量", "血" };
						rg5HqwMAVC7 = new string[4] { "不可恢复", "无法恢复", "不可回复", "无法回复" };
						while (true)
						{
							IL_0104:
							xTLHqCkDPPK = new string[2] { "汲取", "吸取" };
							P6vHqhbG0d4 = new string[3] { "对手", "对方", "敌方" };
							while (true)
							{
								IL_0149:
								BmRHqXoDGCj = new string[3] { "队友", "己方", "我方" };
								while (true)
								{
									IL_0173:
									RiuHqRRmWCq = new string[5] { "队友", "场下", "全体", "全员", "宠物" };
									QjaHqQpk67g = new string[5] { "一只", "一名", "单个", "特定", "指定" };
									FAnHqNZvoUJ = new string[2] { "全体", "全员" };
									int num = 20;
									while (true)
									{
										IL_01fe:
										int num2 = num;
										while (true)
										{
											switch (num2)
											{
											case 4:
											case 8:
												break;
											case 0:
												goto IL_0032;
											case 12:
												goto IL_0049;
											case 13:
												goto IL_0104;
											case 2:
												goto IL_0149;
											case 9:
												goto IL_0173;
											case 11:
												M6dHq19M16l = d0JHqTajXTA.Concat(FMCHqAMwKwW).Concat(aHWHqpy2RIW).Concat(nDEHq9KJLwC)
													.Concat(DuTHqkmJmMF)
													.Concat(NXfHqs3WfqS)
													.ToArray();
												return;
											default:
												return;
											case 3:
												NXfHqs3WfqS = new string[3] { "精力最高", "血量最高", "生命最高" };
												num = 7;
												goto IL_01fe;
											case 10:
												DuTHqkmJmMF = new string[12]
												{
													"血量最低", "血量最少", "生命最低", "生命最少", "精力最低", "精力最少", "受伤最重", "最虚弱", "重伤", "危急",
													"濒死", "精力不济"
												};
												aHWHqpy2RIW = new string[4] { "精力上限最高", "血量上限最高", "生命上限最高", "上限最高" };
												goto case 3;
											case 7:
												d0JHqTajXTA = new string[5] { "最大生命值最低", "最大精力最低", "生命上限最低", "精力上限最低", "血量上限最低" };
												goto case 6;
											case 20:
												vyhHq2op948 = new string[5] { "队友数", "队友数量", "数量", "个数", "数目" };
												nDEHq9KJLwC = new string[1] { "首位" };
												goto case 10;
											case 6:
												FMCHqAMwKwW = new string[4] { "当前血量最低", "当前精力最低", "当前生命值最低", "当前生命最低" };
												goto case 11;
											case 1001:
												continue;
											case 5:
												goto end_IL_001b;
											}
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
						break;
					}
					break;
				}
				continue;
				end_IL_001b:
				break;
			}
		}
	}
}
