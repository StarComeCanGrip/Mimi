using MxClient.Core.Combat;

internal sealed class SessionChecks
{
    private readonly CombatSession session;
    private readonly List<string> events = [];

    private SessionChecks(CombatSessionOptions? options = null)
    {
        session = new CombatSession(options);
        session.DecodeFailed += (_, error) => throw new InvalidOperationException("Synthetic frame failed", error);
        session.Started += (_, started) => Record($"started {started.CmdId}");
        session.ResourceLoaded += (_, loaded) => Record($"loaded {loaded.CmdId}");
        session.ActionSelected += (_, selected) => Record($"selected {selected.CmdId}");
        session.RoundSettled += (_, settled) =>
        {
            Equal("shared model", true, ReferenceEquals(session.Model, settled.Model));
            Equal("settled round", settled.Result.Round, settled.Model.Round);
            Record($"settled {settled.CmdId} round={settled.Result.Round} finished={settled.Model.Finished}");
        };
        session.SpiritSummoned += (_, summoned) =>
        {
            var change = summoned.Spirit;
            Equal("applied replacement", change, session.Model.LastSpiritChange);
            Record($"summoned {summoned.CmdId} {change.Id} {change.OldIndex}->{change.NewIndex} " +
                $"active={session.Model.MyActiveIndex}/{session.Model.RivalActiveIndex}");
        };
        session.AllMovieEnded += (_, ended) => Record($"ended {ended.CmdId} flag={ended.Flag}");
        session.HandleFrame(720897, Frames.Start());
        Equal("player", Frames.Player, session.Model.MyUin);
        Equal("rival", Frames.Rival, session.Model.RivalUin);
        ExpectEvents("started 720897 WaitingLoad sent=0");
    }

    private void Record(string label) => events.Add($"{label} {session.State} sent={session.Sent.Count}");

    private void ExpectEvents(params string[] expected)
    {
        Equal("callback order", string.Join(Environment.NewLine, expected), string.Join(Environment.NewLine, events));
        events.Clear();
    }

    private void ExpectSent(params uint[] expected)
    {
        Equal("in-memory commands", string.Join(",", expected), string.Join(",", session.Sent.Select(item => item.CmdId)));
        foreach (var item in session.Sent)
            Equal($"{item.CmdId} flag", "00000000", Convert.ToHexString(item.Body));
    }

    private static void Equal<T>(string label, T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"{label}: expected {expected}, got {actual}.");
    }

    public static void Opening()
    {
        var check = new SessionChecks();
        var session = check.session;
        Equal("automatic load", CombatState.WaitingOther, session.State);
        session.HandleFrame(720898, new byte[6]);
        Equal("loaded", CombatState.WaitingFight, session.State);
        session.HandleFrame(720899, new byte[10]);
        Equal("selected", CombatState.WaitingResult, session.State);
        session.HandleFrame(720900, Frames.Result(7));
        check.ExpectEvents(
            "loaded 720898 WaitingOther sent=1",
            "selected 720899 WaitingFight sent=1",
            "settled 720900 round=7 finished=0 PlayResult sent=1",
            "ended 720900 flag=7 WaitingFight sent=2");
        Equal("after settlement", CombatState.WaitingFight, session.State);
        check.ExpectSent(720898, 720902);
    }

    public static void Animated()
    {
        var check = new SessionChecks(new CombatSessionOptions
        {
            NoAnimation = false, AutoResLoad = false, AutoMovieEnd = false, AutoSkipAnimation = false
        });
        var session = check.session;
        session.HandleFrame(720898, new byte[6]);
        Equal("loaded", CombatState.SpiritOut, session.State);
        session.HandleFrame(720899, new byte[10]);
        Equal("selected", CombatState.WaitingResult, session.State);
        session.HandleFrame(720900, Frames.Result(3));
        Equal("after settlement", CombatState.WaitingFight, session.State);
        session.HandleFrame(720904, [0, 0, 0, 9]);
        check.ExpectEvents(
            "loaded 720898 WaitingLoad sent=0",
            "selected 720899 SpiritOut sent=0",
            "settled 720900 round=3 finished=0 PlayResult sent=0",
            "ended 720904 flag=9 WaitingFight sent=0");
        check.ExpectSent();
    }

    public static void MovieFlags()
    {
        var check = new SessionChecks();
        var session = check.session;
        session.HandleFrame(720900, Frames.Result(1));
        session.HandleFrame(720904, []);
        session.HandleFrame(720904, [1, 2, 3]);
        session.HandleFrame(720904, [1, 2, 3, 4, 5]);
        session.HandleFrame(720904, [1, 2, 3, 4]);
        check.ExpectEvents(
            "settled 720900 round=1 finished=0 PlayResult sent=1",
            "ended 720900 flag=1 WaitingFight sent=2",
            "ended 720904 flag=0 WaitingFight sent=2",
            "ended 720904 flag=0 WaitingFight sent=2",
            "ended 720904 flag=16909060 WaitingFight sent=2",
            "ended 720904 flag=16909060 WaitingFight sent=2");
        check.ExpectSent(720898, 720902);
    }

    public static void ReentrantMovie()
    {
        var check = new SessionChecks(new CombatSessionOptions { AutoMovieEnd = false });
        var session = check.session;
        session.RoundSettled += (_, _) =>
        {
            session.HandleFrame(720904, [0, 0, 0, 23]);
            check.Record("returned from 720904");
        };
        session.HandleFrame(720900, Frames.Result(4));
        check.ExpectEvents(
            "settled 720900 round=4 finished=0 PlayResult sent=1",
            "returned from 720904 PlayResultEnd sent=1",
            "ended 720904 flag=23 PlayResultEnd sent=1",
            "ended 720900 flag=4 WaitingFight sent=1");
        Equal("outer settlement resumes", CombatState.WaitingFight, session.State);
        check.ExpectSent(720898);
    }

    public static void ReentrantReplacement()
    {
        var check = new SessionChecks(new CombatSessionOptions { AutoSkipAnimation = false });
        var session = check.session;
        session.RoundSettled += (_, _) =>
        {
            session.HandleFrame(720903, Frames.Replacement(Frames.Rival));
            Equal("replacement applied synchronously", 2, session.Model.RivalActiveIndex);
            check.Record("returned from 720903");
            session.HandleFrame(720904, [0, 0, 0, 8]);
            check.Record("returned from 720904");
        };
        session.HandleFrame(720900, Frames.Result(2, knockout: true));
        check.ExpectEvents(
            "settled 720900 round=2 finished=0 PlayResult sent=1",
            "returned from 720903 WaitingFight sent=1",
            "returned from 720904 WaitingFight sent=1",
            "summoned 720903 10000002 1->2 active=1/2 WaitingFight sent=1",
            "ended 720904 flag=8 WaitingFight sent=1");
        check.ExpectSent(720898, 720902);
    }

    public static void NestedFinish()
    {
        var check = new SessionChecks();
        var session = check.session;
        session.RoundSettled += (_, settled) =>
        {
            if (settled.Result.Round != 1) return;
            session.HandleFrame(720900, Frames.Result(2, finished: 1));
            check.Record("returned from terminal 720900");
        };
        session.HandleFrame(720900, Frames.Result(1));
        check.ExpectEvents(
            "settled 720900 round=1 finished=0 PlayResult sent=1",
            "returned from terminal 720900 WaitingCall sent=1",
            "settled 720900 round=2 finished=1 WaitingCall sent=1",
            "ended 720900 flag=1 WaitingFight sent=2");
        Equal("outer state wins", CombatState.WaitingFight, session.State);
        Equal("inner round remains", 2u, session.Model.Round);
        Equal("inner finish remains", (byte)1, session.Model.Finished);
        check.ExpectSent(720898, 720902);
    }

    public static void AnimatedReentry()
    {
        var check = new SessionChecks(new CombatSessionOptions { NoAnimation = false });
        var session = check.session;
        session.RoundSettled += (_, _) =>
        {
            session.HandleFrame(720904, [0, 0, 0, 19]);
            check.Record("returned from 720904");
            session.HandleFrame(720903, Frames.Replacement(Frames.Rival));
            check.Record("returned from 720903");
        };
        session.HandleFrame(720900, Frames.Result(3, knockout: true));
        check.ExpectEvents(
            "settled 720900 round=3 finished=0 PlayResult sent=1",
            "returned from 720904 PlayResultEnd sent=1",
            "returned from 720903 PlayOtherChangeSpirit sent=1",
            "ended 720904 flag=19 PlayOtherChangeSpirit sent=1",
            "summoned 720903 10000002 1->2 active=1/2 PlayOtherChangeSpirit sent=1",
            "ended 720900 flag=3 WaitingFight sent=2");
        Equal("outer round resumes after replacement", CombatState.WaitingFight, session.State);
        check.ExpectSent(720898, 720902);
    }

    public static void TerminalMovie(bool noAnimation)
    {
        var check = new SessionChecks(new CombatSessionOptions { NoAnimation = noAnimation });
        var session = check.session;
        session.RoundSettled += (_, _) =>
        {
            session.HandleFrame(720904, [0, 0, 0, 17]);
            check.Record("returned from 720904");
        };
        session.HandleFrame(720900, Frames.Result(9, finished: 1));
        check.ExpectEvents(
            "settled 720900 round=9 finished=1 PlayResult sent=1",
            "returned from 720904 PlayResultEnd sent=1",
            "ended 720904 flag=17 PlayResultEnd sent=1");
        Equal("after terminal callback", noAnimation ? CombatState.WaitingCall : CombatState.PlayResultEnd, session.State);
        check.ExpectSent(720898);
    }

    public static void Replacements(bool noAnimation)
    {
        var check = new SessionChecks(new CombatSessionOptions { NoAnimation = noAnimation });
        var session = check.session;
        session.HandleFrame(720900, Frames.Result(5, knockout: true));
        Equal("rival lead knocked out", true, session.Model.RivalActive!.Died);
        session.HandleFrame(720903, Frames.Replacement(Frames.Rival));
        var rivalState = noAnimation ? CombatState.WaitingFight : CombatState.PlayOtherChangeSpirit;
        Equal("after rival replacement", rivalState, session.State);
        Equal("rival reserve HP", (ushort)100, session.Model.RivalActive!.Hp);
        session.HandleFrame(720904, [0, 0, 0, 5]);
        Equal("after movie end", rivalState, session.State);
        session.HandleFrame(720903, Frames.Replacement(Frames.Player));
        Equal("after player replacement", noAnimation ? CombatState.WaitingFight : CombatState.PlayMyChangeSpirit, session.State);
        Equal("replacement round", 5u, session.Model.Round);
        check.ExpectEvents(
            "settled 720900 round=5 finished=0 PlayResult sent=1",
            "ended 720900 flag=5 WaitingFight sent=2",
            "summoned 720903 10000002 1->2 active=1/2 PlayOtherChangeSpirit sent=2",
            $"ended 720904 flag=5 {rivalState} sent=2",
            "summoned 720903 10000001 1->2 active=2/2 PlayMyChangeSpirit sent=2");
        check.ExpectSent(720898, 720902);
    }

    public static void Finish(bool noAnimation)
    {
        var check = new SessionChecks(new CombatSessionOptions { NoAnimation = noAnimation });
        var session = check.session;
        session.HandleFrame(720903, Frames.Replacement(Frames.Rival));
        session.HandleFrame(720900, Frames.Result(6, finished: 2));
        var finalState = noAnimation ? CombatState.WaitingCall : CombatState.PlayResultEnd;
        Equal("terminal state", finalState, session.State);
        session.HandleFrame(720904, [0, 0, 0, 6]);
        Equal("late movie end", finalState, session.State);
        check.ExpectEvents(
            "summoned 720903 10000002 1->2 active=1/2 PlayOtherChangeSpirit sent=1",
            "settled 720900 round=6 finished=2 PlayResult sent=1",
            $"ended 720904 flag=6 {finalState} sent=1");
        check.ExpectSent(720898);

        session.HandleFrame(720897, Frames.Start());
        Equal("restart round", 0u, session.Model.Round);
        Equal("restart finish", (byte)0, session.Model.Finished);
        Equal("restart rival slot", 1, session.Model.RivalActiveIndex);
        Equal("restart replacement", null, session.Model.LastSpiritChange);
        session.HandleFrame(720900, Frames.Result(1));
        check.ExpectEvents(
            "started 720897 WaitingLoad sent=1",
            "settled 720900 round=1 finished=0 PlayResult sent=2",
            "ended 720900 flag=1 WaitingFight sent=3");
        check.ExpectSent(720898, 720898, 720902);
    }
}
