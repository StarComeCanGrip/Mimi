using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class AodenuoSuppression
{
	[CompilerGenerated]
	private sealed class CallbackScope6_0
	{
		public OneHpPetKey EOU0z1Zubkw;

		public CallbackScope6_0()
		{
		}

		static CallbackScope6_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public OneHpPetKey V1gEbbGODK0;

		public IReadOnlyList<TeamPet> akvEbyQK2ch;

		public CallbackScope7_0()
		{
		}

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_1
	{
		public TeamPet rpBEbHfVEhk;

		public CallbackScope7_1()
		{
		}

		static CallbackScope7_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const int Species = 3220;

	public const ushort Skill = 3383;

	public const uint PpBoss = 803648u;

	public static TeamPet? SelectedTarget(IEnumerable<TeamPet> team)
	{
		return team.OrderBy((TeamPet p) => p.Slot).FirstOrDefault((TeamPet p) => p.Skills.Any(delegate(TeamSkill s)
		{
			ushort id = s.Id;
			return (id == 2433 || id == 2682 || id == 3383) ? true : false;
		}));
	}

	public static bool NeedsIsolation(TeamPet pet)
	{
		if (!pet.Skills.Any((TeamSkill s) => s.Id == 2682))
		{
			return pet.Skills.Any((TeamSkill s) => s.Id == 3383);
		}
		return false;
	}

	public static int Pp(TeamPet pet)
	{
		TeamSkill teamSkill = pet.Skills.FirstOrDefault((TeamSkill s) => s.Id == 3383);
		if (teamSkill.Id != 3383)
		{
			return -1;
		}
		return teamSkill.Pp;
	}

	public static RoutineGate CheckTeam(IReadOnlyList<TeamPet> team, OneHpPetKey target)
	{
		CallbackScope6_0 CS_0024_003C_003E8__locals2 = new CallbackScope6_0();
		CS_0024_003C_003E8__locals2.EOU0z1Zubkw = target;
		int count = team.Count;
		bool flag;
		if (count >= 1 && count <= 6)
		{
			flag = false;
		}
		else
		{
			flag = true;
		}
		if (flag || team.Any(delegate(TeamPet p)
		{
			return p.CatchTime == 0 || p.Species <= 0;
		}) || team.Select(OneHpPetKey.Of).Distinct().Count() != team.Count || !(from p in team
			orderby p.Slot
			select p.Slot).SequenceEqual(Enumerable.Range(1, team.Count)))
		{
			return RoutineGate.Block("背包实例或队伍顺序不完整，请刷新后再压防控。");
		}
		if (team.Any(delegate(TeamPet p)
		{
			bool flag2 = !p.BagHp.HasValue;
			if (!flag2)
			{
				ushort? bagMaxHp = p.BagMaxHp;
				bool flag3 = ((!bagMaxHp.HasValue || bagMaxHp.GetValueOrDefault() == 0) ? true : false);
				flag2 = flag3;
			}
			if (!flag2)
			{
				int? num3 = p.BagHp;
				int? num4 = p.BagMaxHp;
				return num3 > num4;
			}
			return true;
		}))
		{
			return RoutineGate.Block("未读到全部队友的有效精力，未执行压防控，请刷新背包。");
		}
		TeamPet teamPet = team.SingleOrDefault((TeamPet p) => OneHpPetKey.Of(p) == CS_0024_003C_003E8__locals2.EOU0z1Zubkw);
		if ((object)teamPet == null || !NeedsIsolation(teamPet) || Pp(teamPet) < 0)
		{
			return RoutineGate.Block("奥德诺实例或【震引明光】已变化，请手动配置技能并刷新后重试。");
		}
		return RoutineGate.Pass;
	}

	public static bool TeammatesUnchanged(IReadOnlyList<TeamPet> before, IReadOnlyList<TeamPet> after, OneHpPetKey target)
	{
		CallbackScope7_0 CS_0024_003C_003E8__locals10 = new CallbackScope7_0();
		CS_0024_003C_003E8__locals10.V1gEbbGODK0 = target;
		CS_0024_003C_003E8__locals10.akvEbyQK2ch = after;
		if (!CheckTeam(before, CS_0024_003C_003E8__locals10.V1gEbbGODK0).Blocked)
		{
			RoutineGate routineGate = CheckTeam(CS_0024_003C_003E8__locals10.akvEbyQK2ch, CS_0024_003C_003E8__locals10.V1gEbbGODK0);
			if (!routineGate.Blocked && PressureOneHp.HasExactRoster(CS_0024_003C_003E8__locals10.akvEbyQK2ch, before.OrderBy((TeamPet p) => p.Slot).Select(OneHpPetKey.Of).ToArray()))
			{
				return before.Where((TeamPet p) => OneHpPetKey.Of(p) != CS_0024_003C_003E8__locals10.V1gEbbGODK0).All(delegate(TeamPet p)
				{
					CallbackScope7_1 CS_0024_003C_003E8__locals13 = new CallbackScope7_1();
					CS_0024_003C_003E8__locals13.rpBEbHfVEhk = p;
					TeamPet teamPet = CS_0024_003C_003E8__locals10.akvEbyQK2ch.Single((TeamPet pet) => OneHpPetKey.Of(pet) == OneHpPetKey.Of(CS_0024_003C_003E8__locals13.rpBEbHfVEhk));
					if (teamPet.BagHp == CS_0024_003C_003E8__locals13.rpBEbHfVEhk.BagHp)
					{
						ushort? bagMaxHp = teamPet.BagMaxHp;
						int? num4;
						if (!bagMaxHp.HasValue)
						{
							int? num3 = null;
							num4 = num3;
						}
						else
						{
							num4 = bagMaxHp.GetValueOrDefault();
						}
						return num4 == CS_0024_003C_003E8__locals13.rpBEbHfVEhk.BagMaxHp;
					}
					return false;
				});
			}
		}
		return false;
	}

	public static bool UsedOnce(TeamPet before, TeamPet after)
	{
		if (before.CatchTime != 0 && OneHpPetKey.Of(before) == OneHpPetKey.Of(after) && Pp(before) > 0)
		{
			return Pp(after) == Pp(before) - 1;
		}
		return false;
	}

	static AodenuoSuppression()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
