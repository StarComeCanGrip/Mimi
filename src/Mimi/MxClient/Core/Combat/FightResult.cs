using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class FightResult
{

	internal FightSettlementContext? wi2gqyHa9Yj { get; set; }

	public uint Round { get; set; }

	public List<FightBlock> Blocks { get; private set; }

	public CombatResultInfo? CombatResInfo { get; set; }

	public uint Spirit0Uid { get; set; }

	public SpiritProps8 Spirit0Base { get; set; }

	public uint Spirit0CaptureRatio { get; set; }

	public uint Spirit1Uid { get; set; }

	public SpiritProps8 Spirit1Base { get; set; }

	public uint Spirit1CaptureRatio { get; set; }

	public int Trailing { get; set; }

	internal FightResult VyBgWfSvfdb()
	{
		FightResult obj = (FightResult)MemberwiseClone();
		obj.Blocks = new List<FightBlock>();
		obj.wi2gqyHa9Yj = null;
		return obj;
	}

	public FightResult()
	{
		this.Blocks = new List<FightBlock>();
		this.Spirit0Base = new SpiritProps8(0, 0, 0, 0, 0, 0, 0, 0);
		this.Spirit1Base = new SpiritProps8(0, 0, 0, 0, 0, 0, 0, 0);
	}

	static FightResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
