using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data;

public sealed class CombatSpiritRow
{

	public uint Id { get; init; }

	public string Name { get; init; }

	public int MType { get; init; }

	public int MtypeXml { get; init; }

	public int MSpeed { get; init; }

	public int MspeedXml { get; init; }

	public int Catchrate { get; init; }

	public CombatStats Stats { get; init; }

	public int[] Features { get; init; }

	public int[] Group { get; init; }

	public string Evolution { get; init; }

	public int EvolutionFormId { get; init; }

	public string Src { get; init; }

	public string IconSrc { get; init; }

	public string PreviewSrc { get; init; }

	public string Description { get; init; }

	public string GetForm { get; init; }

	public CombatSpiritRow()
	{
		this.Name = "";
		this.MSpeed = 2;
		this.Stats = CombatStats.Zero;
		this.Features = Array.Empty<int>();
		this.Group = Array.Empty<int>();
		this.Evolution = "";
		this.Src = "";
		this.IconSrc = "";
		this.PreviewSrc = "";
		this.Description = "";
		this.GetForm = "";
	}

	static CombatSpiritRow()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
