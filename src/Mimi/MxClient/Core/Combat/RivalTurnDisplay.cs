using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RivalTurnDisplay
{
	public static bool BeginRound(BattleState state, uint round)
	{
		if (round <= state.RivalTurnAction.Round)
		{
			return false;
		}
		state.RivalTurnAction = new RivalTurnAction(round, RivalActionKind.None);
		return true;
	}

	public static void ObserveRound(BattleState state, FightResult result)
	{
		BeginRound(state, result.Round);
		if (state.RivalUin == 0 || state.RivalUin == state.MyUin || result.Round != state.RivalTurnAction.Round || state.RivalTurnAction.PrimarySeen)
		{
			return;
		}
		foreach (FightBlock block in result.Blocks)
		{
			AttackResInfo attackResInfo = block.Value as AttackResInfo;
			bool flag = attackResInfo == null || attackResInfo.OffenseId != state.RivalUin;
			if (!flag)
			{
				byte skillType = attackResInfo.SkillType;
				bool flag2 = ((skillType < 1 || skillType > 4) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				continue;
			}
			RivalActionKind rivalActionKind;
			switch (attackResInfo.SkillType)
			{
			case 4:
				rivalActionKind = RivalActionKind.Escape;
				break;
			case 2:
				rivalActionKind = RivalActionKind.Swap;
				break;
			case 1:
				if (attackResInfo.SkillId == 0)
				{
					goto default;
				}
				rivalActionKind = RivalActionKind.Skill;
				break;
			case 3:
				rivalActionKind = RivalActionKind.Item;
				break;
			default:
				rivalActionKind = RivalActionKind.Other;
				break;
			}
			RivalActionKind rivalActionKind2 = rivalActionKind;
			int num;
			if (attackResInfo.SkillType != 2)
			{
				num = 0;
			}
			else
			{
				uint skillId = attackResInfo.SkillId;
				int num2 = (int)((skillId < 1 || skillId > 6) ? attackResInfo.OffenseIndex : attackResInfo.SkillId);
				num = num2;
			}
			state.RivalTurnAction = new RivalTurnAction(result.Round, rivalActionKind2, (rivalActionKind2 == RivalActionKind.Skill) ? attackResInfo.SkillId : 0u, (num >= 1 && num <= 6) ? num : 0, PrimarySeen: true);
			break;
		}
	}

	public static void Replaced(BattleState state, ReplaceSpirit change)
	{
		bool flag = state.RivalUin == 0 || state.RivalUin == state.MyUin || change.Id != state.RivalUin || change.NewIndex == state.RivalActiveIndex;
		if (!flag)
		{
			byte newIndex = change.NewIndex;
			bool flag2 = ((newIndex < 1 || newIndex > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = BattleState.Find(state.RivalSpirits, change.NewIndex);
		if (spiritState != null && spiritState.Id != 0)
		{
			uint num = state.Round + 1;
			if (num >= state.RivalTurnAction.Round)
			{
				BeginRound(state, num);
				state.RivalTurnAction = new RivalTurnAction(num, RivalActionKind.Swap, 0u, change.NewIndex, state.RivalTurnAction.PrimarySeen);
			}
		}
	}

	public static string Format(BattleState state, CombatCatalog? catalog, bool inBattle)
	{
		if (!inBattle)
		{
			return "";
		}
		RivalTurnAction rivalTurnAction = state.RivalTurnAction;
		string text;
		switch (rivalTurnAction.Kind)
		{
		case RivalActionKind.Swap:
			text = EQNHoLe6FP0(state, catalog, rivalTurnAction.SpiritIndex);
			break;
		case RivalActionKind.Other:
			text = "行动已结算";
			break;
		case RivalActionKind.Skill:
		{
			object obj = catalog?.Skill(rivalTurnAction.SkillId)?.Name;
			if (obj == null)
			{
				obj = $"技能#{rivalTurnAction.SkillId}";
			}
			text = (string)obj;
			break;
		}
		case RivalActionKind.Item:
			text = "使用道具";
			break;
		case RivalActionKind.Escape:
			text = "逃跑";
			break;
		default:
			text = "等待对方行动";
			break;
		}
		string text2 = text;
		return "对方本回合：" + text2;
	}

	private static string EQNHoLe6FP0(BattleState P_0, CombatCatalog? catalog, int P_2)
	{
		SpiritState spiritState = BattleState.Find(P_0.RivalSpirits, P_2);
		object obj;
		if (spiritState == null || spiritState.Id == 0)
		{
			obj = "待确认";
		}
		else
		{
			obj = catalog?.Spirit(spiritState.Id)?.Name;
			if (obj == null)
			{
				obj = $"{P_2}号位";
			}
		}
		string text = (string)obj;
		return "换宠·" + text;
	}

	static RivalTurnDisplay()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
