using System;
using System.Collections.Generic;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static class TalentCatalog
{

	public static int SingleCount => SpeciesBloodlineCatalog.vIyHOgR4Ks6.Count;

	public static int MultiCount => SpeciesBloodlineCatalog.dIuHOHeKK75.Count;

	public static int SpeciesWithBloodline => SingleCount + MultiCount;

	public static int NoneCount => SpeciesBloodlineCatalog.akDHO0owy7p.Count;

	public static IReadOnlyDictionary<uint, ushort> Seeds()
	{
		return SpeciesBloodlineCatalog.vIyHOgR4Ks6;
	}

	public static ushort[] Candidates(uint speciesId)
	{
		if (SpeciesBloodlineCatalog.dIuHOHeKK75.TryGetValue(speciesId, out var value))
		{
			return (ushort[])value.Clone();
		}
		if (SpeciesBloodlineCatalog.vIyHOgR4Ks6.TryGetValue(speciesId, out var value2))
		{
			return new ushort[1] { value2 };
		}
		return Array.Empty<ushort>();
	}

	public static ushort Known(uint speciesId)
	{
		ushort[] array = Candidates(speciesId);
		if (array.Length == 0)
		{
			return 0;
		}
		return array[0];
	}

	public static bool HasBloodline(uint speciesId)
	{
		if (!SpeciesBloodlineCatalog.vIyHOgR4Ks6.ContainsKey(speciesId))
		{
			return SpeciesBloodlineCatalog.dIuHOHeKK75.ContainsKey(speciesId);
		}
		return true;
	}

	public static bool KnownNone(uint speciesId)
	{
		return SpeciesBloodlineCatalog.akDHO0owy7p.Contains(speciesId);
	}

	static TalentCatalog()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
