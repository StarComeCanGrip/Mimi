using System;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class SpecialPpPlans
{

	public static CustomPlan NogeOne(TeamPet target)
	{
		if (target.Species != 2962 || target.CatchTime == 0)
		{
			throw new InvalidOperationException("请刷新并选择诺格佩勒。");
		}
		TeamSkill teamSkill = target.Skills.FirstOrDefault((TeamSkill s) => s.Id == 2682);
		if (teamSkill.Id == 0 || teamSkill.Pp != 4)
		{
			throw new InvalidOperationException("诺格压1需要乾明四至当前为4PP，请恢复后重试。");
		}
		int num2 = -1;
		for (int num3 = 0; num3 < target.Skills.Count; num3++)
		{
			if (target.Skills[num3].Id == 2684)
			{
				num2 = num3;
				break;
			}
		}
		bool flag = ((num2 < 0 || num2 > 3) ? true : false);
		if (flag || target.Skills.Any((TeamSkill s) => s.Id == 2670))
		{
			throw new InvalidOperationException("诺格压1需要携带若木凰仪，且未携带萤光业焰。");
		}
		PlanOp planOp = new PlanOp(PlanAction.BagSkill, 1, 2962, 2670u, 2684u, target.CatchTime, 1, 0u, (byte)(num2 + 1), 2682, 4);
		PlanOp planOp2 = new PlanOp(PlanAction.Skill, 1, 2962, 2670u, 0u, target.CatchTime, 1, 0u, 0, 0);
		PlanOp planOp3 = ((planOp).Clone());
		planOp3.Value = 2684u;
		planOp3.Extra = 2670u;
		planOp3.ExpectedPp = 1;
		PlanOp planOp4 = planOp3;
		return new CustomPlan("诺格佩勒压1", 803648u, Enabled: true, RecordOps: true, RecordBag: true, null, new PlanStep[7]
		{
			planOp.ToStep("若木凰仪→萤光业焰；核对乾明四至4PP"),
			new PlanOp(PlanAction.Start, 0, 0, 803648u, 0u, 0u, 1, 0u, 0, 0).ToStep("开战"),
			planOp2.ToStep("萤光业焰"),
			planOp2.ToStep("萤光业焰"),
			planOp2.ToStep("萤光业焰"),
			new PlanOp(PlanAction.Escape, 0, 0, 0u, 0u, 0u, 1, 0u, 0, 0).ToStep("逃跑"),
			planOp4.ToStep("还原若木凰仪；核对乾明四至实际1PP")
		});
	}

	static SpecialPpPlans()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
