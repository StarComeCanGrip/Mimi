using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;




namespace MxClient.Core.Combat;

public static class RuleBook
{
	private static readonly Dictionary<uint, SkillRule> vDHHMXBuAsI;

	private static readonly List<PassiveRule> AwqHMRHRSE1;

	public static IReadOnlyList<PassiveRule> AllPassives => AwqHMRHRSE1;

	public static IReadOnlyCollection<SkillRule> AllSkills => vDHHMXBuAsI.Values;

	static RuleBook()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		vDHHMXBuAsI = new Dictionary<uint, SkillRule>();
		AwqHMRHRSE1 = new List<PassiveRule>();
		PassiveRule[] hLSH5afwdxx = BuiltInCombatRules.hLSH5afwdxx;
		foreach (PassiveRule item in hLSH5afwdxx)
		{
			AwqHMRHRSE1.Add(item);
		}
		SkillRule[] k45H53h0T2P = BuiltInCombatRules.k45H53h0T2P;
		foreach (SkillRule skillRule in k45H53h0T2P)
		{
			vDHHMXBuAsI[skillRule.Id] = skillRule;
		}
		GuardKnowledgeDefinition[] nS4gA5VsMbk = GuardKnowledgeCatalog.NS4gA5VsMbk;
		for (int i = 0; i < nS4gA5VsMbk.Length; i++)
		{
			GuardKnowledgeDefinition u1tOXOgTB1E7MLBaXwaA = nS4gA5VsMbk[i];
			vDHHMXBuAsI.TryGetValue(u1tOXOgTB1E7MLBaXwaA.Id, out SkillRule value);
			bool flag;
			if (value != null && value.GuardTurns > 0)
			{
				SourceMark source = value.Source;
				if ((uint)(source - 2) <= 1u)
				{
					flag = true;
					goto IL_014d;
				}
			}
			flag = false;
			goto IL_014d;
			IL_014d:
			if (!flag)
			{
				object obj;
				if (value == null)
				{
					obj = null;
				}
				else
				{
					obj = value.Effects.Where((SkillEffect e) => e.Kind != SkillEffectKind.Guard).ToList();
				}
				if (obj == null)
				{
					obj = new List<SkillEffect>();
				}
				List<SkillEffect> list = (List<SkillEffect>)obj;
				list.Add(new SkillEffect(SkillEffectKind.Guard, u1tOXOgTB1E7MLBaXwaA.PFHgThvmiJA()));
				vDHHMXBuAsI[u1tOXOgTB1E7MLBaXwaA.Id] = new SkillRule(u1tOXOgTB1E7MLBaXwaA.Id, u1tOXOgTB1E7MLBaXwaA.Name, value?.Source ?? SourceMark.Inferred, "宝典完整解析：自身固定防控", list.ToArray())
				{
					GuardKnowledgeSource = u1tOXOgTB1E7MLBaXwaA.Source,
					GuardKnowledgeScope = u1tOXOgTB1E7MLBaXwaA.wuvgT2FddU2()
				};
			}
		}
	}

	public static SkillRule? Skill(uint id)
	{
		if (!vDHHMXBuAsI.TryGetValue(id, out SkillRule value))
		{
			return null;
		}
		return value;
	}

	public static PassiveRule? PassiveFor(SpiritState? sp)
	{
		if (sp == null)
		{
			return null;
		}
		foreach (PassiveRule item in AwqHMRHRSE1)
		{
			if (item.Matches(sp))
			{
				return item;
			}
		}
		return null;
	}

	public static PassiveRule? PassiveFor(uint speciesId)
	{
		foreach (PassiveRule item in AwqHMRHRSE1)
		{
			if (item.Species.Contains(speciesId))
			{
				return item;
			}
		}
		return null;
	}

	public static bool Is(SpiritState? sp, PassiveKind kind)
	{
		if (sp?.Id == 3447)
			return kind == PassiveKind.FrostDragon;
		PassiveRule? passiveRule = PassiveFor(sp);
		if (passiveRule == null)
		{
			return false;
		}
		return passiveRule.Kind == kind;
	}

	public static bool IsEquation(SpiritState sp)
	{
		return Is(sp, PassiveKind.Equation);
	}

	public static int GuardTurns(uint skillId)
	{
		return Skill(skillId)?.GuardTurns ?? 0;
	}
}
