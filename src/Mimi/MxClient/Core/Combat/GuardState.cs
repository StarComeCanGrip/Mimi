using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class GuardState
{
	private int p2Kgi4WIvXU;

	public int Turns
	{
		get
		{
			if (!Permanent && !CountdownUnknown)
			{
				return p2Kgi4WIvXU;
			}
			return 0;
		}
		set
		{
			p2Kgi4WIvXU = value;
		}
	}

	public bool Permanent { get; set; }

	public bool CountdownUnknown { get; set; }

	public int MinimumTurns { get; set; }

	public int MaximumTurns { get; set; }

	public GuardSource Source { get; set; }

	public string Skill { get; set; }

	public uint SkillId { get; set; }

	public uint RefreshedAtRound { get; set; }

	public uint LastSettledRound { get; set; }

	public uint StartedAtRound { get; set; }

	public int ElapsedTurns { get; set; }

	public string Scope { get; set; }

	public bool Active
	{
		get
		{
			if (!Permanent && Turns <= 0)
			{
				if (CountdownUnknown)
				{
					if (MinimumTurns <= 0)
					{
						return MaximumTurns > 0;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}

	public SourceMark Mark
	{
		get
		{
			SourceMark result;
			switch (Source)
			{
			case GuardSource.Inferred:
				result = SourceMark.Inferred;
				break;
			case GuardSource.Verified:
				result = SourceMark.Verified;
				break;
			case GuardSource.Server:
				result = SourceMark.Server;
				break;
			default:
				result = SourceMark.Unknown;
				break;
			}
			return result;
		}
	}

	[SpecialName]
	internal int znegid7QnyW()
	{
		return p2Kgi4WIvXU;
	}

	public void Clear()
	{
		Turns = 0;
		CountdownUnknown = false;
		int minimumTurns = (MaximumTurns = 0);
		MinimumTurns = minimumTurns;
		Permanent = false;
		Source = GuardSource.None;
		Skill = "";
		SkillId = 0u;
		RefreshedAtRound = 0u;
		LastSettledRound = 0u;
		StartedAtRound = 0u;
		ElapsedTurns = 0;
		Scope = "AllAbnormal";
	}

	internal GuardState BSlgiDKS3Jh()
	{
		GuardState guardState = new GuardState();
		guardState.W7egiJjuMtH(this);
		return guardState;
	}

	internal void W7egiJjuMtH(GuardState P_0)
	{
		p2Kgi4WIvXU = P_0.p2Kgi4WIvXU;
		Permanent = P_0.Permanent;
		CountdownUnknown = P_0.CountdownUnknown;
		MinimumTurns = P_0.MinimumTurns;
		MaximumTurns = P_0.MaximumTurns;
		Source = P_0.Source;
		Skill = P_0.Skill;
		SkillId = P_0.SkillId;
		RefreshedAtRound = P_0.RefreshedAtRound;
		LastSettledRound = P_0.LastSettledRound;
		StartedAtRound = P_0.StartedAtRound;
		ElapsedTurns = P_0.ElapsedTurns;
		Scope = P_0.Scope;
	}

	public GuardState()
	{
		this.Skill = "";
		this.Scope = "AllAbnormal";
	}

	static GuardState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
