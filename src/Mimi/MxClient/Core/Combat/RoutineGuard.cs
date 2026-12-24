using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RoutineGuard
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public int F2Su8EJArFG;

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope4_0
	{
		public TeamPet NFau8K6UAov;

		static CallbackScope4_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope4_1
	{
		public ushort p8uu8GorP2w;

		static CallbackScope4_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope4_2
	{
		public uint Rlmu8olyDy4;

		static CallbackScope4_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public CombatCatalog YT8u8SsqlXR;

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const int MinLevel = 20;

	public static TeamPet? Lead(IReadOnlyList<TeamPet>? team)
	{
		if (team == null || team.Count <= 0)
		{
			return null;
		}
		return team.OrderBy((TeamPet p) => p.Slot).First();
	}

	private static TeamPet? SNgHM0aRltW(IReadOnlyList<TeamPet>? team, int P_1)
	{
		CallbackScope2_0 CS_0024_003C_003E8__locals2 = new CallbackScope2_0();
		CS_0024_003C_003E8__locals2.F2Su8EJArFG = P_1;
		return team?.FirstOrDefault((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals2.F2Su8EJArFG);
	}

	public static RoutineGate CheckTeam(IReadOnlyList<TeamPet>? team)
	{
		if (team != null && team.Count != 0)
		{
			TeamPet teamPet = Lead(team);
			if (teamPet.Level > 100)
			{
				return RoutineGate.Pass;
			}
			int level = teamPet.Level;
			if (level > 0 && level < 20)
			{
				return RoutineGate.Block($"首发 Lv{teamPet.Level} < {20}：低等级队会被服务端拒绝、客户端卡在结算（实测 Lv6~10）");
			}
			return RoutineGate.Pass;
		}
		return RoutineGate.Block("还没收到 0xB061A 队伍快照：进一次宠物/背包界面刷新，再点这个按钮");
	}

	public static RoutineGate CheckPreset(IReadOnlyList<TeamPet>? team, RoutinePreset preset, IEnumerable<WpeStep>? frames)
	{
		CallbackScope4_0 CS_0024_003C_003E8__locals11 = new CallbackScope4_0();
		RoutineGate result = CheckTeam(team);
		if (!result.Blocked)
		{
			CS_0024_003C_003E8__locals11.NFau8K6UAov = Lead(team);
			if (preset.Species == 0 || CS_0024_003C_003E8__locals11.NFau8K6UAov.Species == (int)preset.Species)
			{
				if (preset.Skills.Length == 0 || CS_0024_003C_003E8__locals11.NFau8K6UAov.Skills.Count <= 0 || preset.Skills.Any(delegate(ushort s)
				{
					CallbackScope4_1 CS_0024_003C_003E8__locals13 = new CallbackScope4_1();
					CS_0024_003C_003E8__locals13.p8uu8GorP2w = s;
					return CS_0024_003C_003E8__locals11.NFau8K6UAov.Skills.Any((TeamSkill k) => k.Id == CS_0024_003C_003E8__locals13.p8uu8GorP2w);
				}))
				{
					RoutineNeeds routineNeeds = RoutineNeeds.Of(preset.Name, frames);
					foreach (var swap in routineNeeds.Swaps)
					{
						int item = swap.From;
						int item2 = swap.To;
						int[] array = new int[2] { item, item2 };
						foreach (int num2 in array)
						{
							TeamPet teamPet = SNgHM0aRltW(team, num2);
							if ((object)teamPet == null)
							{
								return RoutineGate.Block($"脚本要换到 {num2} 号位，队伍里没有这只（快照只有 {team.Count} 只）");
							}
							int level = teamPet.Level;
							if (level > 0 && level < 20)
							{
								return RoutineGate.Block($"{num2} 号位 Lv{teamPet.Level} < {20}：低等级队会被服务端拒绝、客户端卡在结算");
							}
						}
					}
					using (List<(int, uint)>.Enumerator enumerator2 = routineNeeds.Skills.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							CallbackScope4_2 CS_0024_003C_003E8__locals12 = new CallbackScope4_2();
							(int, uint) current2 = enumerator2.Current;
							var (num3, _) = current2;
							CS_0024_003C_003E8__locals12.Rlmu8olyDy4 = current2.Item2;
							TeamPet teamPet2 = SNgHM0aRltW(team, num3);
							if ((object)teamPet2 != null)
							{
								if (teamPet2.Skills.Count != 0)
								{
									TeamSkill teamSkill = teamPet2.Skills.FirstOrDefault((TeamSkill k) => k.Id == CS_0024_003C_003E8__locals12.Rlmu8olyDy4);
									if (teamSkill.Id == 0)
									{
										return RoutineGate.Block($"{num3} 号位没有技能 0x{CS_0024_003C_003E8__locals12.Rlmu8olyDy4:X}：脚本按别的技能组录的，服务端会拒绝");
									}
									if (teamSkill.Pp <= 0)
									{
										return RoutineGate.Block($"{num3} 号位技能 0x{CS_0024_003C_003E8__locals12.Rlmu8olyDy4:X} 的 PP 已空：先回 PP 再压");
									}
								}
								continue;
							}
							return RoutineGate.Block($"脚本要在 {num3} 号位出招，队伍里没有这只");
						}
					}
					return RoutineGate.Pass;
				}
				return RoutineGate.Block($"首发没有「{preset.Name}」要的技能（0x{string.Join("/0x", preset.Skills.Select((ushort s) => s.ToString("X")))}）：脚本按别的技能组录的");
			}
			return RoutineGate.Block($"首发不是「{preset.Name}」要的宠物（0x{preset.Species:X}）：先把它换到 1 号位");
		}
		return result;
	}

	public static RoutineGate CheckSuppress(IReadOnlyList<TeamPet>? team, CombatCatalog? catalog)
	{
		CallbackScope5_0 CS_0024_003C_003E8__locals3 = new CallbackScope5_0();
		CS_0024_003C_003E8__locals3.YT8u8SsqlXR = catalog;
		RoutineGate result = CheckTeam(team);
		if (result.Blocked)
		{
			return result;
		}
		TeamPet teamPet = Lead(team);
		if (teamPet.Skills.Count == 0)
		{
			return RoutineGate.Pass;
		}
		List<CombatSkill> list = (from s in teamPet.Skills.Select(delegate(TeamSkill k)
			{
				CombatCatalog combatCatalog = CS_0024_003C_003E8__locals3.YT8u8SsqlXR;
				if (combatCatalog == null)
				{
					return (CombatSkill)null;
				}
				TeamSkill teamSkill = k;
				return combatCatalog.Skill(teamSkill.Id);
			})
			where s != null
			select s).ToList();
		if (CS_0024_003C_003E8__locals3.YT8u8SsqlXR == null || list.Count != 0)
		{
			if (list.Count > 0 && !list.Any((CombatSkill s) => s.Speed < 14))
			{
				return RoutineGate.Block("首发没有 <14 速的技能（天怒神罚 14 速）：野怪抢不到先手，压不动血");
			}
			return RoutineGate.Pass;
		}
		return RoutineGate.Block("首发的技能都不在本地技能表：先更新战斗数据，否则发不出动作（服务端不理）");
	}

	static RoutineGuard()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
