using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class BattleInsight
{

	public bool InBattle { get; init; }

	public uint Round { get; init; }

	public byte Finished { get; init; }

	public int ResultType { get; init; }

	public byte CanCombat { get; init; }

	public CombatBar Bar { get; init; }

	public SideSnapshot Mine { get; init; }

	public SideSnapshot Rival { get; init; }

	public int MyCrits { get; init; }

	public int RivalCrits { get; init; }

	public int MyPartnerIndex { get; init; }

	public int RivalPartnerIndex { get; init; }

	public int MyActiveIndex { get; init; }

	public int RivalActiveIndex { get; init; }

	public int MyControlTurns { get; init; }

	public int RivalControlTurns { get; init; }

	public string MyControlLabel { get; init; }

	public string RivalControlLabel { get; init; }

	[CompilerGenerated]
	private static readonly BattleInsight pmPg4TTTkok;

	public static BattleInsight Empty
	{
		[CompilerGenerated]
		get
		{
			return pmPg4TTTkok;
		}
	}

	public string Verdict
	{
		get
		{
			if (!InBattle)
			{
				return "未开战";
			}
			return VerdictOf(Mine.Alive, Rival.Alive, Mine.HpPercent, Rival.HpPercent);
		}
	}

	public string RoundText
	{
		get
		{
			if (!InBattle)
			{
				return "等待战斗";
			}
			return "第 " + Round + " 回合";
		}
	}

	public static BattleInsight From(BattleState? state)
	{
		if (state == null)
		{
			return Empty;
		}
		SideSnapshot mine = Of(state.MySpirits);
		SideSnapshot rival = Of(state.RivalSpirits);
		bool inBattle = state.Finished == 0 && (mine.Total > 0 || rival.Total > 0);
		return new BattleInsight
		{
			InBattle = inBattle,
			Round = state.Round,
			Finished = state.Finished,
			ResultType = state.ResultType,
			CanCombat = (byte)state.CanCombat,
			Bar = state.Bar,
			Mine = mine,
			Rival = rival,
			MyCrits = state.MyCrits,
			RivalCrits = state.RivalCrits,
			MyPartnerIndex = state.MyPartnerIndex,
			RivalPartnerIndex = state.RivalPartnerIndex,
			MyActiveIndex = state.MyActiveIndex,
			RivalActiveIndex = state.RivalActiveIndex,
			MyControlTurns = (state.MyActive?.Guard.Turns ?? 0),
			RivalControlTurns = (state.RivalActive?.Guard.Turns ?? 0),
			MyControlLabel = ControlGuard.DurationLabel(state.MyActive?.Guard),
			RivalControlLabel = ControlGuard.DurationLabel(state.RivalActive?.Guard)
		};
	}

	public static SideSnapshot Of(IEnumerable<SpiritState>? list)
	{
		if (list == null)
		{
			return default(SideSnapshot);
		}
		int num = 0;
		int num2 = 14;
		int num10 = default(int);
		int num11 = default(int);
		int num5 = default(int);
		int num6 = default(int);
		int num4 = default(int);
		int num7 = default(int);
		int num13 = default(int);
		int num8 = default(int);
		while (true)
		{
			int num3 = num2;
			while (true)
			{
				switch (num3)
				{
				case 994:
					continue;
				case 0:
					num10 = 0;
					num11 = 0;
					goto end_IL_0003;
				default:
					foreach (SpiritState item in list)
					{
						num++;
						num5 += item.Hp;
						num6 += item.MaxHp;
						if (!item.Died)
						{
							num4++;
						}
						for (int i = 0; i < item.Pps.Length && i < item.SkillIds.Length; i++)
						{
							if (item.SkillIds[i] != 0)
							{
								num7 += item.Pps[i];
								if (item.Pps[i] != 0)
								{
								}
								else
								{
									num10++;
								}
							}
						}
						num11 += item.Buffs.Select((BuffInfo b) => b.Id).Distinct().Count();
						for (int num12 = 0; num12 < item.Stages.Length; num12++)
						{
							if (item.Stages[num12] > 0)
							{
								num13++;
							}
							else if (item.Stages[num12] < 0)
							{
								num8++;
							}
						}
					}
					break;
				case 5:
					num8 = 0;
					goto default;
				case 14:
					num4 = 0;
					goto case 2;
				case 6:
					goto end_IL_0003;
				case 2:
					num5 = 0;
					goto case 1;
				case 3:
					break;
				case 1:
					num6 = 0;
					num7 = 0;
					goto case 0;
				}
				return new SideSnapshot(num, num4, num5, num6, num7, num10, num11, num13, num8);
				end_IL_0003:
				break;
			}
			num13 = 0;
			num2 = 5;
		}
	}

	public static string VerdictOf(int myAlive, int rivalAlive, int myHpPct, int rivalHpPct)
	{
		int num2 = (myAlive - rivalAlive) * 20 + (myHpPct - rivalHpPct) / 2;
		if (num2 >= 20)
		{
			return "优势";
		}
		if (num2 <= -20)
		{
			return "劣势";
		}
		return "均势";
	}

	public BattleInsight()
	{
		this.MyControlLabel = "无";
		this.RivalControlLabel = "无";
	}

	static BattleInsight()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		pmPg4TTTkok = new BattleInsight();
	}
}
