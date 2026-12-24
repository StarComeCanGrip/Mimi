using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class SnowPressurePlan
{
	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public SnowPressureRoute gvgulXYptaC;

		public bool sq3ulRmD7OX;

		static CallbackScope21_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope22_0
	{
		public OneHpPetKey zZMul2q1wUJ;

		public bool Ahful9PAaJv;

		static CallbackScope22_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const int TargetSpecies = 2368;

	public const ushort Blessing = 1750;

	public const ushort Shadow = 1650;

	public const ushort Emperor = 1270;

	public const ushort Siphon = 3093;

	public const int GuardianHp = 50;

	public const int TargetBagHp = 40;

	public const int TargetBattleHp = 90;

	public const uint PrepBoss = 800501u;

	public const uint DrainBoss = 117000u;

	private static readonly SnowPressureRoute qlkH5TkC4tH;

	private static readonly SnowPressureRoute aiWH5Aa6s1e;

	private static readonly SnowPressureRoute I61H51ke7iB;

	[CompilerGenerated]
	private static readonly IReadOnlyList<SnowPressureRoute> lmUH5fbfewd;

	[CompilerGenerated]
	private static readonly IReadOnlyList<int> OD3H5zdCVPy;

	public static IReadOnlyList<SnowPressureRoute> Routes
	{
		[CompilerGenerated]
		get
		{
			return lmUH5fbfewd;
		}
	}

	public static IReadOnlyList<int> CandidateSpecies
	{
		[CompilerGenerated]
		get
		{
			return OD3H5zdCVPy;
		}
	}

	public static bool IsTarget(TeamPet pet)
	{
		if (pet.Species == 2368 && pet.CatchTime != 0)
		{
			int slot = pet.Slot;
			if (slot >= 1 && slot <= 6)
			{
				slot = pet.Level;
				if (slot >= 1)
				{
					return slot <= 100;
				}
				return false;
			}
		}
		return false;
	}

	public static ushort ExpectedSkill(int species)
	{
		ushort result;
		if (species <= 2370)
		{
			if (species == 1906)
			{
				result = 1270;
				goto IL_00a2;
			}
			if (species != 2330 && species != 2370)
			{
				goto IL_009e;
			}
		}
		else if (species > 2841)
		{
			if (species == 3001)
			{
				result = 3093;
				goto IL_00a2;
			}
			if (species != 3349)
			{
				goto IL_009e;
			}
		}
		else if (species != 2604 && species != 2841)
		{
			goto IL_009e;
		}
		result = 1650;
		goto IL_00a2;
		IL_00a2:
		return result;
		IL_009e:
		result = 0;
		goto IL_00a2;
	}

	public static SnowPressureRoute? RouteFor(TeamPet helper, bool requirePp = true)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals7 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals7.sq3ulRmD7OX = requirePp;
		int num = ((helper.CatchTime == 0 || helper.Species <= 0) ? 1 : 0);
		bool flag = (byte)num != 0;
		if (!flag)
		{
			int level = helper.Level;
			bool flag2 = ((level < 1 || level > 100) ? true : false);
			flag = flag2;
		}
		if (flag || helper.Skills == null)
		{
			return null;
		}
		CS_0024_003C_003E8__locals7.gvgulXYptaC = OxrH5klX4TU(ExpectedSkill(helper.Species));
		if ((object)CS_0024_003C_003E8__locals7.gvgulXYptaC == null || !helper.Skills.Any((TeamSkill s) => s.Id == CS_0024_003C_003E8__locals7.gvgulXYptaC.Skill && s.Pp >= (CS_0024_003C_003E8__locals7.sq3ulRmD7OX ? CS_0024_003C_003E8__locals7.gvgulXYptaC.Casts : 0)))
		{
			return null;
		}
		return CS_0024_003C_003E8__locals7.gvgulXYptaC;
	}

	public static SnowPressureHelper? SelectHelper(IEnumerable<TeamPet> pool, OneHpPetKey target, bool requirePp = true)
	{
		CallbackScope22_0 CS_0024_003C_003E8__locals6 = new CallbackScope22_0();
		CS_0024_003C_003E8__locals6.zZMul2q1wUJ = target;
		CS_0024_003C_003E8__locals6.Ahful9PAaJv = requirePp;
		if (CS_0024_003C_003E8__locals6.zZMul2q1wUJ.Species == 2368 && CS_0024_003C_003E8__locals6.zZMul2q1wUJ.CatchTime != 0)
		{
			return (from x in (from g in pool.Where((TeamPet p) => p.CatchTime != 0 && OneHpPetKey.Of(p) != CS_0024_003C_003E8__locals6.zZMul2q1wUJ).GroupBy(OneHpPetKey.Of)
					where g.Count() == 1
					select g.Single() into p
					select (p: p, RouteFor(p, CS_0024_003C_003E8__locals6.Ahful9PAaJv)) into x
					where (object)x.Item2 != null
					orderby YyfH5s2LFua(x.p.Species)
					select x).ThenBy<(TeamPet, SnowPressureRoute), int>(delegate((TeamPet Pet, SnowPressureRoute Route) x)
				{
					int slot = x.Pet.Slot;
					return (slot < 1 || slot > 6) ? int.MaxValue : x.Pet.Slot;
				}).ThenBy<(TeamPet, SnowPressureRoute), uint>(((TeamPet Pet, SnowPressureRoute Route) x) => x.Pet.CatchTime)
				select new SnowPressureHelper(x.Item1, x.Item2)).FirstOrDefault();
		}
		return null;
	}

	public static bool ValidateTarget(TeamPet target, SnowPressureRoute route, bool requirePreparationSkill = true)
	{
		if (RajH5pWnf5y(route) && IsTarget(target) && IHrH52qWC3f(target, out var P_, out var P_2) && P_2 >= route.InitialBagHp)
		{
			if (requirePreparationSkill || P_ != 0)
			{
				if (target.Skills != null)
				{
					return target.Skills.Any((TeamSkill s) => s.Id == 1750 && s.Pp > 0);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static PressurePotion[] Potions(SnowPressureRoute route)
	{
		if (!RajH5pWnf5y(route))
		{
			throw new ArgumentException("不是光雪裸40的已支持固定扣血路线", "route");
		}
		if (route.Skill == 1650)
		{
			return new PressurePotion[4]
			{
				new PressurePotion(16842756u, 100, "特制HP药剂"),
				new PressurePotion(16842754u, 30, "小瓶HP药剂"),
				new PressurePotion(16842754u, 30, "小瓶HP药剂"),
				new PressurePotion(16842754u, 30, "小瓶HP药剂")
			};
		}
		return PressurePotions.ForTarget(route.InitialBagHp);
	}

	public static Dictionary<uint, int> HpPurchases(PressurePotion[] needed, IReadOnlyDictionary<uint, int> stock)
	{
		int num = needed.Length;
		bool flag = ((num < 1 || num > 4) ? true : false);
		if (flag || needed.Any((PressurePotion p) => !doGH59gT037(p)))
		{
			throw new ArgumentException("仅能补购本方案所需的普通30/60/100血药", "needed");
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (IGrouping<uint, PressurePotion> item in needed.GroupBy(delegate(PressurePotion p)
		{
			PressurePotion pressurePotion = p;
			return pressurePotion.ItemId;
		}))
		{
			int value;
			int num2 = (stock.TryGetValue(item.Key, out value) ? value : 0);
			if (num2 >= 0 && num2 <= 65535)
			{
				if (num2 < item.Count())
				{
					dictionary.Add(item.Key, item.Count() - num2);
				}
				continue;
			}
			throw new ArgumentException("药品库存不完整", "stock");
		}
		return dictionary;
	}

	public static int ExpectedBattleHp(SnowPressureRoute route, int completedCasts)
	{
		if (!RajH5pWnf5y(route))
		{
			throw new ArgumentException("不是光雪裸40的已支持固定扣血路线", "route");
		}
		if (completedCasts < 0 || completedCasts > route.Casts)
		{
			throw new ArgumentOutOfRangeException("completedCasts");
		}
		return route.InitialBagHp + 50 - route.DrainPerCast * completedCasts;
	}

	public static bool VerifyBattleHp(SnowPressureRoute route, int completedCasts, int actualHp)
	{
		if (actualHp >= 0 && RajH5pWnf5y(route) && completedCasts >= 0 && completedCasts <= route.Casts)
		{
			return actualHp == ExpectedBattleHp(route, completedCasts);
		}
		return false;
	}

	public static bool VerifyZeroBag(TeamPet beforeTarget, TeamPet afterTarget)
	{
		if (!c8LH5NbCQk0(beforeTarget, afterTarget))
		{
			return false;
		}
		return afterTarget.BagHp == 0;
	}

	public static bool VerifyPotion(TeamPet before, TeamPet after, PressurePotion potion)
	{
		if (c8LH5NbCQk0(before, after) && before.Slot == after.Slot && doGH59gT037(potion) && IHrH52qWC3f(before, out var P_, out var P_2) && IHrH52qWC3f(after, out var P_3, out var _))
		{
			return P_3 == Math.Min(P_2, P_ + potion.Hp);
		}
		return false;
	}

	public static bool VerifyFinalBag(TeamPet beforeTarget, TeamPet afterTarget)
	{
		if (c8LH5NbCQk0(beforeTarget, afterTarget))
		{
			return afterTarget.BagHp == 40;
		}
		return false;
	}

	private static bool c8LH5NbCQk0(TeamPet P_0, TeamPet P_1)
	{
		if (IsTarget(P_0) && IsTarget(P_1) && OneHpPetKey.Of(P_0) == OneHpPetKey.Of(P_1) && IHrH52qWC3f(P_0, out var P_2, out var P_3) && P_3 >= 40 && IHrH52qWC3f(P_1, out P_2, out var P_4))
		{
			return P_4 == P_3;
		}
		return false;
	}

	private static bool IHrH52qWC3f(TeamPet P_0, out int P_1, out int P_2)
	{
		P_1 = (P_2 = 0);
		ushort? bagHp = P_0.BagHp;
		if (bagHp.HasValue)
		{
			ushort valueOrDefault = bagHp.GetValueOrDefault();
			bagHp = P_0.BagMaxHp;
			if (bagHp.HasValue)
			{
				ushort valueOrDefault2 = bagHp.GetValueOrDefault();
				P_1 = valueOrDefault;
				P_2 = valueOrDefault2;
				if (P_1 >= 0 && P_2 > 0)
				{
					return P_1 <= P_2;
				}
				return false;
			}
		}
		return false;
	}

	private static bool doGH59gT037(PressurePotion P_0)
	{
		uint itemId = P_0.ItemId;
		int hp = P_0.Hp;
		bool result;
		switch (itemId)
		{
		case 16842754u:
			if (hp == 30)
			{
				goto IL_006a;
			}
			goto default;
		case 16842755u:
			if (hp == 60)
			{
				goto IL_006a;
			}
			goto default;
		default:
			result = false;
			break;
		case 16842756u:
			{
				if (hp == 100)
				{
					goto IL_006a;
				}
				goto default;
			}
			IL_006a:
			result = true;
			break;
		}
		return result;
	}

	private static SnowPressureRoute? OxrH5klX4TU(ushort P_0)
	{
		switch (P_0)
		{
		default:
			if (P_0 != 3093)
			{
				return null;
			}
			return I61H51ke7iB;
		case 1270:
			return aiWH5Aa6s1e;
		case 1650:
			return qlkH5TkC4tH;
		}
	}

	private static bool RajH5pWnf5y(SnowPressureRoute? P_0)
	{
		if ((object)P_0 != null)
		{
			SnowPressureRoute snowPressureRoute = OxrH5klX4TU(P_0.Skill);
			if ((object)snowPressureRoute != null && P_0.InitialBagHp == snowPressureRoute.InitialBagHp && P_0.DrainPerCast == snowPressureRoute.DrainPerCast)
			{
				return P_0.Casts == snowPressureRoute.Casts;
			}
		}
		return false;
	}

	private static int YyfH5s2LFua(int P_0)
	{
		if (P_0 <= 2370)
		{
			if (P_0 == 1906)
			{
				return 1;
			}
			if (P_0 == 2330 || P_0 == 2370)
			{
				goto IL_00b5;
			}
		}
		else if (P_0 > 2841)
		{
			if (P_0 == 3001)
			{
				return 2;
			}
			if (P_0 == 3349)
			{
				goto IL_00a8;
			}
		}
		else
		{
			if (P_0 == 2604)
			{
				goto IL_00b5;
			}
			if (P_0 == 2841)
			{
				goto IL_00a8;
			}
		}
		return int.MaxValue;
		IL_00b5:
		return 0;
		IL_00a8:
		return 3;
	}

	static SnowPressurePlan()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		qlkH5TkC4tH = new SnowPressureRoute(1650, 190, 150, 1, "残焰幻影");
		aiWH5Aa6s1e = new SnowPressureRoute(1270, 240, 100, 2, "唯我独尊");
		I61H51ke7iB = new SnowPressureRoute(3093, 100, 60, 1, "灵魂虹吸");
		lmUH5fbfewd = Array.AsReadOnly(new SnowPressureRoute[3] { qlkH5TkC4tH, aiWH5Aa6s1e, I61H51ke7iB });
		OD3H5zdCVPy = Array.AsReadOnly(new int[7] { 2330, 2604, 2370, 1906, 3001, 2841, 3349 });
	}
}
