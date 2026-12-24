using System;
using System.Collections.Generic;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Net;

namespace MxClient.Core.Combat.Recovered;

internal sealed class LadderMatchRetryPolicy
{
    private const uint LoginRoom = 196609;
    private const uint EnterScene = 196612;
    private const uint LeaveScene = 196613;
    private const uint StartBattle = 720897;
    private const uint QueryLadderRank = 722196;
    private const uint CancelLadderMatch = 722199;
    private const uint RequestLadderMatch = 722201;
    private const uint QueryElementTeam = 722513;
    private const uint RequestElementMatch = 722514;
    private const uint CancelElementMatch = 722515;
    private const uint RetryRequestSerial = 1297630810;
    private const uint RankQuerySerial = 1297633346;
    private const int RankReplyWaitMs = 1500;

    // 0 表示禁止续匹；代次变化表示开关或模式已经改变，旧请求不能继续。
    private readonly Func<uint, uint, int> _getRetryGeneration;
    private readonly InboundHoldQueue _heldTimeoutReply;
    private readonly Action<string>? _notice;
    private Adf.Frame? _pendingMatchRequest;
    private int _requestGeneration;
    private uint _pendingRankAccount;

    public LadderMatchRetryPolicy(Func<uint, uint, int> getRetryGeneration,
        InboundHoldQueue heldTimeoutReply, Action<string>? notice)
    {
        _getRetryGeneration = getRetryGeneration;
        _heldTimeoutReply = heldTimeoutReply;
        _notice = notice;
    }

    // Relay 在这些命令之间串行处理，确保请求、取消和回包不会同时改动续匹状态。
    public static bool RequiresSerializedDispatch(uint command) => command is
        LoginRoom or EnterScene or LeaveScene or StartBattle or QueryLadderRank or
        CancelLadderMatch or RequestLadderMatch or QueryElementTeam or RequestElementMatch or CancelElementMatch;

    public RelayDecision? OnFrame(bool fromClient, Adf.Frame frame)
    {
        switch (frame.Head.CmdId)
        {
            case LoginRoom:
            case EnterScene:
            case LeaveScene:
            case StartBattle:
            case CancelLadderMatch:
            case CancelElementMatch:
                Reset();
                return null;
            case RequestLadderMatch:
            case RequestElementMatch:
                if (fromClient)
                {
                    ObserveMatchRequest(frame);
                    return null;
                }
                return OnMatchReply(frame);
            case QueryLadderRank:
                return fromClient ? null : OnRankReply(frame);
            default:
                return null;
        }
    }

    private void ObserveMatchRequest(Adf.Frame request)
    {
        bool hadPendingRequest = _pendingMatchRequest.HasValue || _heldTimeoutReply.HasPending;
        Reset();
        _requestGeneration = _getRetryGeneration(request.Head.Uin, request.Head.CmdId);

        // 重叠的手动请求沿用原有处理：清掉旧状态，但不自动接管新请求。
        if (hadPendingRequest || request.Head.Uin == 0 || request.Head.Version != 0 ||
            request.Head.CheckSum != 0 || _requestGeneration == 0)
            return;

        if (IsRetryableMatchRequest(request))
            _pendingMatchRequest = request;
    }

    private RelayDecision? OnMatchReply(Adf.Frame reply)
    {
        if (_pendingMatchRequest is not { } request ||
            request.Head.CmdId != reply.Head.CmdId || request.Head.Uin != reply.Head.Uin)
            return null;

        _pendingMatchRequest = null;
        if (_requestGeneration == 0 ||
            _requestGeneration != _getRetryGeneration(reply.Head.Uin, reply.Head.CmdId) ||
            !IsMatchTimeout(reply.Body))
            return null;

        if (reply.Head.CmdId == RequestElementMatch)
            return Retry(Adf.Create(RequestElementMatch, reply.Head.Uin, RetryRequestSerial, request.Body, 0));

        // 天梯请求需要用最新段位数据重新算 key。先暂存超时提示；查询失败或超时会放回客户端。
        if (_pendingRankAccount != 0 || !_heldTimeoutReply.Hold(reply.ToBytes(), RankReplyWaitMs))
            return null;

        _pendingRankAccount = reply.Head.Uin;
        return new RelayDecision(Forward: false, null,
            new SingleItemListAdapter<Adf.Frame>(Adf.Create(QueryLadderRank, reply.Head.Uin, RankQuerySerial, default, 0)));
    }

    private RelayDecision? OnRankReply(Adf.Frame reply)
    {
        if (reply.Head.Uin == 0 || reply.Head.Uin != _pendingRankAccount || reply.Head.Serial != RankQuerySerial)
            return null;

        _pendingRankAccount = 0;
        if (_requestGeneration != 0 &&
            _requestGeneration == _getRetryGeneration(reply.Head.Uin, RequestLadderMatch) &&
            TryReadLadderMatchKey(reply.Body, reply.Head.Uin, out uint key) &&
            _heldTimeoutReply.DiscardPending())
            return Retry(Adf.Create(RequestLadderMatch, reply.Head.Uin, RetryRequestSerial, CreateLadderMatchBody(key), 0));

        _heldTimeoutReply.FlushEarly();
        // 内部查询的回包不交给客户端；无法续匹时只交还原来的超时提示。
        return RelayDecision.Drop;
    }

    private void Reset()
    {
        _pendingMatchRequest = null;
        _requestGeneration = 0;
        _pendingRankAccount = 0;
        _heldTimeoutReply.DiscardPending();
    }

    private RelayDecision Retry(Adf.Frame request)
    {
        // Relay 自己发送的包不再经过 OnFrame，必须在这里登记，才能处理下一次超时。
        _pendingMatchRequest = request;
        _notice?.Invoke("匹配超时，已自动续排一次。");
        return new RelayDecision(Forward: false, null, new SingleItemListAdapter<Adf.Frame>(request));
    }

    private static bool IsRetryableMatchRequest(Adf.Frame request)
    {
        ReadOnlySpan<byte> body = request.Body;
        if (!TryReadProtoField(ref body, out ulong tag, out ulong value, out _) ||
            tag != 8 || value == 0 || value > uint.MaxValue)
            return false;

        if (request.Head.CmdId == RequestElementMatch)
            return value == request.Head.Uin && body.IsEmpty;

        return TryReadProtoField(ref body, out tag, out value, out _) &&
            tag == 16 && value == 0 && body.IsEmpty;
    }

    internal static bool IsMatchTimeout(ReadOnlySpan<byte> body) =>
        TryReadMatchResult(body, out _, out bool timedOut) && timedOut;

    internal static bool TryReadLadderMatchKey(ReadOnlySpan<byte> body, uint account, out uint key)
    {
        key = 0;
        if (!TryReadMatchResult(body, out int result, out _) || result != 0)
            return false;

        uint? score = null;
        uint? dailyChallengeCount = null;
        uint? battleCount = null;
        while (!body.IsEmpty)
        {
            if (!TryReadProtoField(ref body, out ulong tag, out ulong value, out _))
                return false;
            if (value > uint.MaxValue)
                continue;

            switch (tag)
            {
                case 24: score = (uint)value; break;
                case 72: dailyChallengeCount = (uint)value; break;
                case 160: battleCount = (uint)value; break;
            }
        }

        if (!score.HasValue || !dailyChallengeCount.HasValue || !battleCount.HasValue)
            return false;

        key = LadderMatchKey.Compute(account, score.Value, battleCount.Value, dailyChallengeCount.Value);
        return key != 0;
    }

    internal static byte[] CreateLadderMatchBody(uint key)
    {
        var body = new List<byte>(8) { 8 };
        while (key >= 128)
        {
            body.Add((byte)((key & 0x7F) | 0x80));
            key >>= 7;
        }
        body.Add((byte)key);
        body.Add(16);
        body.Add(0);
        return body.ToArray();
    }

    internal static bool TryReadElementTeamComplete(ReadOnlySpan<byte> body, out bool complete)
    {
        complete = false;
        if (!TryReadMatchResult(body, out int result, out _) || result != 0)
            return false;

        ulong total = 0;
        while (!body.IsEmpty)
        {
            if (!TryReadProtoField(ref body, out ulong tag, out _, out var teamEntry))
                return false;
            if (tag != 34)
                continue;

            while (!teamEntry.IsEmpty)
            {
                if (!TryReadProtoField(ref teamEntry, out tag, out ulong value, out _))
                    return false;
                if (tag != 48)
                    continue;
                if (value > uint.MaxValue)
                    return false;
                total += value + 1;
            }
        }
        complete = total == 6;
        return true;
    }

    internal static Adf.Frame CreateLadderLockedReply(Adf.Frame request)
    {
        byte[] message = CombatText.Encode("您正处于系别赛模式，天梯匹配为锁定状态。");
        byte[] status = [8, 255, 255, 255, 255, 15, 18, (byte)message.Length, .. message];
        byte[] body = [10, (byte)status.Length, .. status];
        return Adf.Create(RequestLadderMatch, request.Head.Uin, request.Head.Serial, body, 0);
    }

    internal static bool TryReadMatchResult(ReadOnlySpan<byte> body, out int result, out bool timedOut)
    {
        result = 0;
        timedOut = false;
        // 顶层字段 1 是状态消息，内部字段 1 是返回码，字段 2 是可选提示文本。
        if (!TryReadProtoField(ref body, out ulong tag, out _, out var status) || tag != 10 ||
            !TryReadProtoField(ref status, out tag, out ulong code, out _) || tag != 8)
            return false;

        result = (int)code;
        if (status.IsEmpty)
            return result == 0;

        if (!TryReadProtoField(ref status, out tag, out _, out var message) || tag != 18 || !status.IsEmpty)
            return false;

        timedOut = result == -1 &&
            (CombatText.Decode(message).Contains("匹配不到", StringComparison.Ordinal) ||
             Encoding.UTF8.GetString(message).Contains("匹配不到", StringComparison.Ordinal));
        return true;
    }

    internal static bool TryReadProtoField(ref ReadOnlySpan<byte> remaining, out ulong tag,
        out ulong value, out ReadOnlySpan<byte> bytes)
    {
        value = 0;
        bytes = default;
        if (!TryReadVarUInt64(ref remaining, out tag) || tag >> 3 == 0)
            return false;

        ulong length;
        switch (tag & 7)
        {
            case 0: return TryReadVarUInt64(ref remaining, out value);
            case 1: length = 8; break;
            case 2:
                if (!TryReadVarUInt64(ref remaining, out length))
                    return false;
                break;
            case 5: length = 4; break;
            default: return false;
        }

        if (length > (ulong)remaining.Length)
            return false;
        bytes = remaining[..(int)length];
        remaining = remaining[(int)length..];
        return true;
    }

    internal static bool TryReadVarUInt64(ref ReadOnlySpan<byte> remaining, out ulong value)
    {
        value = 0;
        for (int shift = 0; shift <= 63 && !remaining.IsEmpty; shift += 7)
        {
            byte next = remaining[0];
            remaining = remaining[1..];
            if (shift == 63 && next > 1)
                return false;

            value |= (ulong)(next & 0x7F) << shift;
            if (next < 128)
                return true;
        }
        return false;
    }

    static LadderMatchRetryPolicy()
    {
        MainObfuscationRuntime.y9vKDXS2hFZ();
    }
}
