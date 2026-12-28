using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;


namespace MxClient.Core.Combat;

internal enum DecisionPhase { Ready, Loading, Resolving, Animation }

public sealed class BattleSnapshot
{

	public long Version { get; init; }

	public long CapturedAtMs { get; init; }

	public bool InBattle { get; init; }

	internal bool HasSubmittedSkill { get; init; }
	internal DecisionPhase Phase { get; init; }
	internal long DecisionRevision { get; init; }
	internal long? DecisionOpenedAtMs { get; init; }
	internal bool PreviewOnly => Phase == DecisionPhase.Loading ||
		Phase == DecisionPhase.Animation && State.MyActive is { Died: false };

	public RoundDelaySnapshot Delay { get; init; }

	public bool Urgent { get; init; }

	public BattleState State { get; init; }

	public SpiritReadout[] Mine { get; init; }

	public SpiritReadout[] Rival { get; init; }

	public int MyTrainerLevel { get; init; }

	public int RivalTrainerLevel { get; init; }

	public int? MyLadderRank { get; init; }

	public int? RivalLadderRank { get; init; }

	internal string? IrOgesp8Mox { get; init; }

	internal string? Fjxge1s6wb0 { get; init; }

	[CompilerGenerated]
	private  bool NwFgicbD0AN;

	public int BroadcastGeneration { get; set; }

	public int BroadcastRevision { get; set; }

	public int BroadcastLines { get; set; }

	public BattleInsight Insight { get; set; }

	[SpecialName]
	[CompilerGenerated]
	internal bool BtOgefk53r2()
	{
		return NwFgicbD0AN;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void m7IgezpT1P3(bool P_0)
	{
		NwFgicbD0AN = P_0;
	}

	public SpiritReadout ReadoutOf(bool mine, int index)
	{
		List<SpiritState> list = (mine ? State.MySpirits : State.RivalSpirits);
		SpiritReadout[] array;
		if (!mine)
		{
			array = Rival;
		}
		else
		{
			array = Mine;
		}
		SpiritReadout[] array2 = array;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Index == index)
			{
				if (i >= array2.Length)
				{
					return SpiritReadout.Empty;
				}
				return array2[i];
			}
		}
		return SpiritReadout.Empty;
	}

	public string PpLine(bool mine)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (List<SpiritState>.Enumerator enumerator = (mine ? State.MySpirits : State.RivalSpirits).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SpiritState current = enumerator.Current;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(current.Index).Append(":[").Append(string.Join(",", current.Pps))
					.Append(']');
				if (!current.PpKnown)
				{
					stringBuilder.Append('?');
				}
			}
		}
		return stringBuilder.ToString();
	}

	public BattleSnapshot()
	{
		this.State = new BattleState();
		this.Mine = Array.Empty<SpiritReadout>();
		this.Rival = Array.Empty<SpiritReadout>();
		this.Insight = BattleInsight.Empty;
	}
}
