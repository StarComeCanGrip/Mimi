using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class PassiveRule
{

	public PassiveKind Kind { get; }

	public SourceMark Source { get; }

	public string Condition { get; }

	public IReadOnlyList<uint> Species { get; }

	public IReadOnlyList<ushort> Talents { get; }

	public IReadOnlyDictionary<string, int> Parameters { get; }

	public PassiveRule(PassiveKind kind, SourceMark source, string condition, uint[] species, ushort[] talents, Dictionary<string, int> parameters)
	{
		this.Kind = kind;
		this.Source = source;
		this.Condition = condition;
		this.Species = species;
		this.Talents = talents;
		this.Parameters = parameters;
	}

	public int P(string key, int fallback = 0)
	{
		if (!Parameters.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return value;
	}

	public bool Matches(SpiritState sp)
	{
		if (Species.Contains(sp.Id))
		{
			return true;
		}
		if (sp.TalentId != 0)
		{
			return Talents.Contains(sp.TalentId);
		}
		return false;
	}

	static PassiveRule()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
