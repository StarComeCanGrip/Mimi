using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class SkillRule
{

	public uint Id { get; }

	public string Name { get; }

	public SourceMark Source { get; }

	public string Condition { get; }

	public IReadOnlyList<SkillEffect> Effects { get; }

	public string GuardKnowledgeSource { get; init; }

	public string GuardKnowledgeScope { get; init; }

	public int GuardTurns => Effect(SkillEffectKind.Guard)?.Turns ?? 0;

	public SkillRule(uint id, string name, SourceMark source, string condition, SkillEffect[] effects)
	{
		this.GuardKnowledgeSource = "";
		this.GuardKnowledgeScope = "AllAbnormal";
		this.Id = id;
		this.Name = name;
		this.Source = source;
		this.Condition = condition;
		this.Effects = effects;
	}

	public SkillEffect? Effect(SkillEffectKind kind)
	{
		foreach (SkillEffect effect in Effects)
		{
			if (effect.Kind == kind)
			{
				SkillEffect result = effect;
				return result;
			}
		}
		return null;
	}

	public bool Has(SkillEffectKind kind)
	{
		return (object)Effect(kind) != null;
	}

	static SkillRule()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
