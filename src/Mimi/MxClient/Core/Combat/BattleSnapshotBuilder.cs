using System;
using System.Collections.Generic;

namespace MxClient.Core.Combat;

public static class BattleSnapshotBuilder
{

	public static BattleSnapshot Capture(CombatModel model, CombatRules rules, BattleBroadcast broadcast, bool inBattle, long version, long nowMs, Func<uint, int>? trainerLevelOf = null, bool urgent = false, Func<uint, int?>? ladderRankOf = null, Func<uint, string?>? elementRankOf = null, bool liveRankedOpponent = false)
	{
		BattleState battleState = model.State.Copy();
		BattleSnapshot obj = new BattleSnapshot
		{
			Version = version,
			CapturedAtMs = nowMs,
			InBattle = inBattle,
			HasSubmittedSkill = model.HasSubmittedSkill,
			Phase = rules.Phase,
			DecisionRevision = rules.DecisionRevision,
			DecisionOpenedAtMs = rules.DecisionOpenedAtMs,
			Delay = rules.Delay.Snapshot,
			Urgent = urgent,
			State = battleState,
			Mine = H0EgiO21aO4(rules, battleState.MySpirits, true),
			Rival = H0EgiO21aO4(rules, battleState.RivalSpirits, false),
			MyTrainerLevel = (trainerLevelOf?.Invoke(battleState.MyUin) ?? 0),
			RivalTrainerLevel = (trainerLevelOf?.Invoke(battleState.RivalUin) ?? 0),
			MyLadderRank = ((battleState.CombatType != 17) ? ((int?)null) : ladderRankOf?.Invoke(battleState.MyUin)),
			RivalLadderRank = ((battleState.CombatType != 17) ? ((int?)null) : ladderRankOf?.Invoke(battleState.RivalUin)),
			IrOgesp8Mox = ((battleState.CombatType != 21) ? null : elementRankOf?.Invoke(battleState.MyUin)),
			Fjxge1s6wb0 = ((battleState.CombatType != 21) ? null : elementRankOf?.Invoke(battleState.RivalUin))
		};
		obj.m7IgezpT1P3(liveRankedOpponent);
		obj.BroadcastGeneration = broadcast.Generation;
		obj.BroadcastRevision = broadcast.Revision;
		obj.BroadcastLines = broadcast.LineCount;
		obj.Insight = BattleInsight.From(battleState);
		return obj;
	}

	private static SpiritReadout[] H0EgiO21aO4(CombatRules P_0, List<SpiritState> P_1, bool P_2)
	{
		if (P_1.Count == 0)
		{
			return Array.Empty<SpiritReadout>();
		}
		SpiritReadout[] array = new SpiritReadout[P_1.Count];
		for (int i = 0; i < P_1.Count; i++)
		{
			int index = P_1[i].Index;
			array[i] = new SpiritReadout(P_0.BudOf(P_2, index), P_0.LayerOf(P_2, index), P_0.GangQiLabel(P_2, index));
		}
		return array;
	}
}
