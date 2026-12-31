using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace MxClient.Core.Combat.Recovered;

internal sealed class VeilStanceMechanics
{
	private sealed class TrackedStanceState
	{
		[CompilerGenerated]
		private readonly SpiritState Wt5uAMJ7R4Q;

		public int hWsuASD98CN;

		public uint C1AuAx0uMAg;

		public uint uMEuAcYG31b;

		public bool PmTuArNQVX1;

		public bool YjBuA50rN0k;

		public bool ilRuALWTvhk;

		public TrackedStanceState(SpiritState P_0)
		{
			Wt5uAMJ7R4Q = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SpiritState LM2uA6bhvjT()
		{
			return Wt5uAMJ7R4Q;
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public AttackResInfo XgSuA3OJkTS;
	}

	[CompilerGenerated]
	private CombatModel H6THeql7vYv;

	private readonly FightBlockOccurrenceTracker _blockOccurrences;

	private readonly Dictionary<uint, TrackedStanceState> k13HeBhllU8;

	private bool XWqHejTrVY1;

	public VeilStanceMechanics(CombatModel P_0)
	{
		H6THeql7vYv = P_0;
		_blockOccurrences = new FightBlockOccurrenceTracker();
		k13HeBhllU8 = new Dictionary<uint, TrackedStanceState>();
	}

	private static bool x5THeiS3sLV(SpiritState? P_0)
	{
		return BloodRules.HasAwakenedTalent(P_0, 120);
	}

	private static void E7uHeFfdL6g(TrackedStanceState P_0)
	{
		P_0.LM2uA6bhvjT().TalentDisplayMarks.Remove("veil_fog");
		P_0.LM2uA6bhvjT().TalentDisplayMarks.Remove("veil_blade");
	}

	public void yivHe7wNjMx()
	{
		foreach (TrackedStanceState value in k13HeBhllU8.Values)
		{
			E7uHeFfdL6g(value);
		}
		k13HeBhllU8.Clear();
		_blockOccurrences.Reset();
		XWqHejTrVY1 = false;
	}

	public void DkiHenuHv5v()
	{
		XWqHejTrVY1 = H6THeql7vYv.MySpirits.Any(x5THeiS3sLV) || H6THeql7vYv.RivalSpirits.Any(x5THeiS3sLV);
		if (XWqHejTrVY1)
		{
			n1HHeaX5KGK(H6THeql7vYv.MyUin, (byte)H6THeql7vYv.MyActiveIndex);
			n1HHeaX5KGK(H6THeql7vYv.RivalUin, (byte)H6THeql7vYv.RivalActiveIndex);
		}
	}

	private void n1HHeaX5KGK(uint P_0, byte P_1)
	{
		List<SpiritState> list = H6THeql7vYv.State.SideOf(P_0);
		if (list == null)
		{
			return;
		}
		SpiritState spiritState = BattleState.Find(list, P_1);
		if (spiritState != null && spiritState.Id != 0 && (!k13HeBhllU8.TryGetValue(P_0, out var value) || value.LM2uA6bhvjT().Index != P_1))
		{
			if (k13HeBhllU8.Remove(P_0, out var value2))
			{
				E7uHeFfdL6g(value2);
			}
			if (x5THeiS3sLV(spiritState))
			{
				k13HeBhllU8[P_0] = new TrackedStanceState(spiritState);
			}
		}
	}

	public void Uv4He3i93he(ReplaceSpirit P_0)
	{
		if (XWqHejTrVY1)
		{
			n1HHeaX5KGK(P_0.Id, P_0.NewIndex);
		}
	}

	public void j3ZHeVXL4RZ(FightResult P_0, CombatCatalog? cat)
	{
		if (!XWqHejTrVY1)
		{
			return;
		}
		foreach (var item in _blockOccurrences.Read(P_0))
		{
			if (!(item.Item1.Value is AttackResInfo attackResInfo))
			{
				continue;
			}
			if (attackResInfo.SkillType == 2)
			{
				uint skillId = attackResInfo.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					n1HHeaX5KGK(attackResInfo.OffenseId, (byte)attackResInfo.SkillId);
				}
			}
			if (attackResInfo.SkillType != 1 || !k13HeBhllU8.TryGetValue(attackResInfo.OffenseId, out var value) || value.LM2uA6bhvjT().Index != attackResInfo.OffenseIndex || (!attackResInfo.IsMiss && (attackResInfo.AttackAffects.Count == 0 || CombatModel.t4ggvr3bS3v(attackResInfo))))
			{
				continue;
			}
			if (attackResInfo.SkillId != 3817)
			{
				if (attackResInfo.SkillId == 3818)
				{
					Sk8HeIKjCJe(attackResInfo, value);
				}
				else if (attackResInfo.SkillId == 3819 || (cat != null && cat.Skill(attackResInfo.SkillId)?.Property == 16))
				{
					value.ilRuALWTvhk = true;
				}
			}
			else
			{
                ObservePrison(attackResInfo,value,P_0,cat);
			}
		}
	}

    private void ObservePrison(AttackResInfo attack,TrackedStanceState stance,FightResult result,CombatCatalog? cat)
    {
        uint round=result.Round;
        if(stance.C1AuAx0uMAg!=round && !attack.IsMiss)
        {
            stance.C1AuAx0uMAg=round;
            stance.hWsuASD98CN++;
        }
        if(stance.uMEuAcYG31b==round)return;
        TrackedStanceState? opponent=null;
        AttackResInfo? reply=null;
        foreach(var block in result.Blocks)
        {
            if(block.Value is not AttackResInfo {SkillType:1} other || other.OffenseId==attack.OffenseId ||
               !k13HeBhllU8.TryGetValue(other.OffenseId,out var foe) || foe.LM2uA6bhvjT().Index!=other.OffenseIndex ||
               other.SkillId is not (3817 or 3819) && cat?.Skill(other.SkillId)?.Property!=16 ||
               !other.IsMiss && (other.AttackAffects.Count==0 || CombatModel.t4ggvr3bS3v(other)))continue;
            opponent=foe;
            reply=other;
            break;
        }
        (int Own,int Other) Read(AttackResInfo cast,TrackedStanceState actor,bool paired)
        {
            if(actor.LM2uA6bhvjT().TalentDisplayMarks.Values.Any(mark=>mark.FlatHealingReduction) ||
               FlatHealingMechanics.ghcgk60Dmwl(H6THeql7vYv,result,cast))return default;
            // The other guard may occur later in this result. Preview it without
            // consuming its use count or adding a second use when its block arrives.
            int uses=actor.hWsuASD98CN+(actor.C1AuAx0uMAg==round?0:1);
            return VeilRules.GuardDraws(uses,cast.MyDetreat,VeilRules.GuardReceipt(cast),paired);
        }
        var draws=VeilRules.MergeDraws(Read(attack,stance,opponent!=null),
            reply?.SkillId==3817 && opponent!=null?Read(reply,opponent,true):default);
        void Apply(TrackedStanceState actor,int mark)
        {
            if(mark==0 || actor.uMEuAcYG31b==round)return;
            actor.uMEuAcYG31b=round;
            if(mark==VeilRules.Blade)actor.YjBuA50rN0k=true;
            if(mark==VeilRules.Fog)actor.PmTuArNQVX1=true;
        }
        Apply(stance,draws.Mine);
        if(opponent!=null)Apply(opponent,draws.Rival);
    }

	private static void Sk8HeIKjCJe(AttackResInfo P_0, TrackedStanceState P_1)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals5 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals5.XgSuA3OJkTS = P_0;
		if (CS_0024_003C_003E8__locals5.XgSuA3OJkTS.IsMiss)
		{
			return;
		}
		byte[] array = null;
		bool flag = false;
		foreach (AttackAffect item in CS_0024_003C_003E8__locals5.XgSuA3OJkTS.AttackAffects.Where((AttackAffect a) => a.Id == CS_0024_003C_003E8__locals5.XgSuA3OJkTS.DefenseId && a.Index == CS_0024_003C_003E8__locals5.XgSuA3OJkTS.DefenseIndex))
		{
			if (item.HpVar.HitTimes > 0)
			{
				flag = true;
			}
			if (item.IsPp && item.PpVar.Length == 4)
			{
				byte[] ppVar = item.PpVar;
				if (array != null && array.Count((byte pp) => pp > 0) >= 2 && array.Select((byte pp) => Math.Max(pp - 1, 0)).SequenceEqual(((IEnumerable<byte>)ppVar).Select((Func<byte, int>)((byte pp) => pp))))
				{
					P_1.PmTuArNQVX1 = (P_1.ilRuALWTvhk = (flag = true));
				}
				array = ppVar;
			}
		}
		// A hit alone does not consume Blade. Only a confirmed Fog mark
        // (including a newly observed all-slot drain) clears it.
        if (flag && P_1.PmTuArNQVX1)
		{
			P_1.YjBuA50rN0k = false;
		}
	}

	public void Dy8HeW7i5jQ()
	{
		foreach (TrackedStanceState value in k13HeBhllU8.Values)
		{
			E7uHeFfdL6g(value);
			if (!value.LM2uA6bhvjT().Died)
			{
				if (value.PmTuArNQVX1)
				{
					value.LM2uA6bhvjT().TalentDisplayMarks["veil_fog"] = new TalentDisplayMark("veil_fog", "雾灵\n取得时先手值+1，该自然回合对手的精力回复和伤害降低15%。\n烙轨链命中可删对手全技能1PP并清除仗剑。", null, HoverOnly: true, "雾灵")
					{
						Origin = MarkOrigin.Self
					};
				}
				if (value.YjBuA50rN0k)
				{
					value.LM2uA6bhvjT().TalentDisplayMarks["veil_blade"] = new TalentDisplayMark("veil_blade", "仗剑\n取得时先手值−1，该自然回合自身的精力回复和伤害提升15%。\n烙轨链必中，先手值−1，后手必定暴击。", null, HoverOnly: true, "仗剑")
					{
						Origin = MarkOrigin.Self
					};
				}
			}
		}
	}
}
