using System;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Sniff;

public sealed partial class BattleWatcher
{
    // A request without a reply can outlive the matchmaking screen.
    private const long IntimacyMatchReplyWindowMs = 60_000;
    private (uint Command, uint Account, bool? Queued) _intimacyMatch;
    private int _matchStopRevision;
    private int _matchTimeoutRevision;

    internal (bool Pending, int StopRevision, int TimeoutRevision) MatchQueueStatus
    {
        get
        {
            lock (_stateLock)
                return (_intimacyMatch.Command is 722201 or 722514 or 722542 && _intimacyMatch.Queued != false,
                    _matchStopRevision, _matchTimeoutRevision);
        }
    }

    private void ObserveIntimacyMatchRequest(uint command, uint account, long now)
    {
        MatchRequestAt = now;
        _intimacyMatch = (command, account, null);
    }

    private void OnIntimacyMatchReply(Adf.Frame frame)
    {
        if (frame.Head.CmdId is not (722201 or 722514 or 722542) || _socketTap.ReplayActive)
            return;
        lock (_stateLock)
            ObserveIntimacyMatchReply(frame.Head.CmdId, frame.Head.Uin, frame.Body);
    }

    private void ObserveIntimacyMatchReply(uint command, uint account, byte[] body)
    {
        if (_intimacyMatch.Command != command || _intimacyMatch.Account != account || _intimacyMatch.Queued == false)
            return;
        // Only the first field of the nested status is needed. Other fields vary by match mode.
        ReadOnlySpan<byte> reply = body;
        if (LadderMatchRetryPolicy.TryReadProtoField(ref reply, out var tag, out _, out var status) && tag == 10 &&
            LadderMatchRetryPolicy.TryReadProtoField(ref status, out tag, out var result, out _) && tag == 8)
        {
            _intimacyMatch.Queued = result == 0;
            if (result != 0)
            {
                if (LadderMatchRetryPolicy.IsMatchTimeout(body)) _matchTimeoutRevision++;
                else _matchStopRevision++;
            }
        }
    }

    private void ObserveIntimacyMatchCancel(uint command, uint account)
    {
        uint opening = command switch { 722199 => 722201u, 722515 => 722514u, 722543 => 722542u, _ => 0u };
        if (opening != 0 && _intimacyMatch.Command == opening && _intimacyMatch.Account == account)
        {
            _intimacyMatch.Queued = false;
            _matchStopRevision++;
        }
    }

    internal bool IsMatchingForIntimacy
    {
        get
        {
            lock (_stateLock)
                return (_intimacyMatch.Account == 0 || _intimacyMatch.Account == MyUin) &&
                    ShouldWaitForIntimacyMatch(Environment.TickCount64, MatchRequestAt, _intimacyMatch.Queued);
        }
    }

    internal static bool ShouldWaitForIntimacyMatch(long now, long requested, bool? queued) =>
        requested != 0 && (queued ?? (now - requested < IntimacyMatchReplyWindowMs));
}
