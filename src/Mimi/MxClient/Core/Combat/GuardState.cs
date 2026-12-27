namespace MxClient.Core.Combat;

public sealed class GuardState
{
	private int _turns;

	public int Turns
	{
		get => Permanent || CountdownUnknown ? 0 : _turns;
		set => _turns = value;
	}

	public bool Permanent { get; set; }
	public bool CountdownUnknown { get; set; }
	public int MinimumTurns { get; set; }
	public int MaximumTurns { get; set; }
	public GuardSource Source { get; set; }
	public string Skill { get; set; } = "";
	public uint SkillId { get; set; }
	public uint RefreshedAtRound { get; set; }
	public uint LastSettledRound { get; set; }
	public uint StartedAtRound { get; set; }
	public int ElapsedTurns { get; set; }
	public string Scope { get; set; } = "AllAbnormal";

	public bool Active => Permanent || Turns > 0 || (CountdownUnknown && (MinimumTurns > 0 || MaximumTurns > 0));

	public SourceMark Mark => Source switch
	{
		GuardSource.Inferred => SourceMark.Inferred,
		GuardSource.Verified => SourceMark.Verified,
		GuardSource.Server => SourceMark.Server,
		_ => SourceMark.Unknown
	};

	public void Clear()
	{
		SetDuration(0);
		Source = GuardSource.None;
		Skill = "";
		SkillId = 0;
		RefreshedAtRound = LastSettledRound = StartedAtRound = 0;
		ElapsedTurns = 0;
		Scope = "AllAbnormal";
	}

	internal void SetDuration(int turns)
	{
		_turns = turns;
		MinimumTurns = MaximumTurns = 0;
		Permanent = CountdownUnknown = false;
	}

	internal GuardState Clone() => (GuardState)MemberwiseClone();

	internal void CopyFrom(GuardState other)
	{
		_turns = other._turns;
		Permanent = other.Permanent;
		CountdownUnknown = other.CountdownUnknown;
		MinimumTurns = other.MinimumTurns;
		MaximumTurns = other.MaximumTurns;
		Source = other.Source;
		Skill = other.Skill;
		SkillId = other.SkillId;
		RefreshedAtRound = other.RefreshedAtRound;
		LastSettledRound = other.LastSettledRound;
		StartedAtRound = other.StartedAtRound;
		ElapsedTurns = other.ElapsedTurns;
		Scope = other.Scope;
	}
}
