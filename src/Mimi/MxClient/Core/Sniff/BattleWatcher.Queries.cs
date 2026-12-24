using System;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Net;
using MxClient.Core.Net.Recovered;
using MxClient.Core.Pet;
using MxClient.Core.Pet.Recovered;
using MxClient.Core.Server;
using MxClient.Core.Server.Recovered;

namespace MxClient.Core.Sniff;

public sealed partial class BattleWatcher
{
	private const long OwnRankCacheLifetimeMs = 10 * 60_000;
	private const long OwnRankRetryIntervalMs = 60_000;
	private uint _lastOwnRankQueryAccount;
	private long _nextOwnRankQueryAt;
	private long _lastElementSettlementAt;
	private bool _ownRankQueryInFlight;

	internal async Task RefreshOwnElementRankAsync()
	{
		Task<QueryRank?> query;
		lock (_stateLock)
		{
			uint account = MyUin;
			long now = Environment.TickCount64;
			if (account == 0 || _disposed || !_hookActive || !SceneReady || InBattle || MatchRequestAt != 0
				|| RoutineBattleLease || _socketTap.ReplayActive || !CanInject || ServerBattleStuck || _ownRankQueryInFlight)
				return;

			if (_lastOwnRankQueryAccount == account && now < _nextOwnRankQueryAt)
				return;
			long earliestObservation = Math.Max(now - OwnRankCacheLifetimeMs, _lastElementSettlementAt);
			if (GetQueryObservations().HasRecentAccountPeakStars(account, earliestObservation))
				return;

			_lastOwnRankQueryAccount = account;
			_nextOwnRankQueryAt = now + OwnRankRetryIntervalMs;
			_ownRankQueryInFlight = true;
			query = QueryRankAsync(account, default);
		}

		try
		{
			await query.ConfigureAwait(false);
		}
		catch (Exception exception)
		{
			Log?.Invoke("本人系别星数刷新失败：" + exception.GetType().Name);
		}
		finally
		{
			lock (_stateLock)
				_ownRankQueryInFlight = false;
		}
	}

	internal async Task<QueryRank?> QueryCurrentOpponentRankAsync(OpponentRankKey requested, CancellationToken cancellationToken)
	{
		uint serial = NextQuerySerial();
		var completion = new TaskCompletionSource<QueryRank?>(TaskCreationOptions.RunContinuationsAsynchronously);
		bool IsCurrent() => !_disposed && _hookActive && CanInject &&
			OpponentRankQueryGate.MayQuery(OpponentRankQueryGate.Command, requested, GetCurrentOpponentRankKey(),
				InBattle, _hasLiveRankedOpponent, _socketTap.ReplayActive, RoutineBattleLease);

		void OnReply(Adf.Frame frame)
		{
			if (frame.Head.CmdId != OpponentRankQueryGate.Command || frame.Head.Uin != requested.Account || frame.Head.Serial != serial)
				return;

			lock (_stateLock)
			{
				if (!IsCurrent())
				{
					GetQueryObservations().ForgetRankRequest(requested.Account, serial);
					return;
				}

				QueryRank? rank = GameDirectoryClient.ParseRankReply(requested.Opponent, frame.Body);
				if (rank.HasValue)
				{
					GetQueryObservations().ObserveServerFrame(frame);
					s2uywdLHTYm = HnrywYrtMn5 = true;
				}
				else
				{
					int code = frame.Body.Length >= 4 && frame.Body[0] == 10 && frame.Body[2] == 8 ? frame.Body[3] : 0;
					Log?.Invoke($"opponent-rank reject generation={requested.Generation} code={code} len={frame.Body.Length} head={Convert.ToHexString(frame.Body, 0, Math.Min(frame.Body.Length, 16))}");
					GetQueryObservations().ForgetRankRequest(requested.Account, serial);
				}
				completion.TrySetResult(rank);
			}
		}

		// 必须先订阅再发包，并用同一个回调取消订阅，包含发送失败和取消的路径。
		FrameIn += OnReply;
		try
		{
			lock (_stateLock)
			{
				if (cancellationToken.IsCancellationRequested || !IsCurrent() ||
					!_opponentRankQueryGate.TryBegin(OpponentRankQueryGate.Command, requested, GetCurrentOpponentRankKey(),
						InBattle, _hasLiveRankedOpponent, _socketTap.ReplayActive, RoutineBattleLease))
					return null;

				byte[] body = GameDirectoryClient.CreateRankQueryBody(requested.Opponent);
				GetQueryObservations().ObserveClientFrame(Adf.Create(OpponentRankQueryGate.Command, requested.Account, serial, body, 0));
				if (!_socketTap.Inject(OpponentRankQueryGate.Command, body, serial, sceneOnly: true))
					return null;
			}

			Log?.Invoke($"opponent-rank request generation={requested.Generation} serial=0x{serial:X8}");
			QueryRank? rank = await completion.Task.WaitAsync(TimeSpan.FromSeconds(3), cancellationToken).ConfigureAwait(false);
			lock (_stateLock)
			{
				if (!IsCurrent())
					return null;
				Log?.Invoke($"opponent-rank reply generation={requested.Generation} rankLevel={rank?.RankLevel.ToString() ?? "unknown"}");
				return rank;
			}
		}
		catch (TimeoutException)
		{
			Log?.Invoke($"opponent-rank timeout generation={requested.Generation}");
			return null;
		}
		finally
		{
			FrameIn -= OnReply;
			GetQueryObservations().ForgetRankRequest(requested.Account, serial);
		}
	}

	internal async Task<QueryRank?> QueryRankAsync(uint target, CancellationToken cancellationToken)
	{
		if (target == 0)
			return null;

		uint serial = NextQuerySerial();
		Adf.Frame? response = await RequestQueryFrameAsync(722481u, GameDirectoryClient.CreateRankQueryBody(target),
			serial, candidate => candidate.Head.Serial == serial, cancellationToken, sceneOnly: true).ConfigureAwait(false);
		return response.HasValue ? GameDirectoryClient.ParseRankReply(target, response.Value.Body) : null;
	}

	internal async Task<GuardianSelection?> QueryOwnGuardianAsync(uint account, CancellationToken cancellationToken)
	{
		long sceneRevision = SceneRevision;
		long battleStartedAt = BattleStartedAt;
		bool IsCurrent() => account != 0 && !_disposed && _hookActive && MyUin == account
			&& SceneReady && SceneRevision == sceneRevision && BattleStartedAt == battleStartedAt
			&& CanInject && !InBattle && MatchRequestAt == 0 && !RoutineBattleLease
			&& !_socketTap.ReplayActive && !ServerBattleStuck;

		lock (_stateLock)
		{
			if (!IsCurrent())
				return null;
		}

		uint serial = NextQuerySerial();
		Adf.Frame? response = await RequestQueryFrameAsync(205434u, Array.Empty<byte>(), serial,
			candidate => IsCurrent() && candidate.Head.Serial == serial && GuardianSelectionParser.MtmgTqUonQy(candidate.Body) != null,
			cancellationToken, sceneOnly: true, stillCurrent: IsCurrent).ConfigureAwait(false);
		lock (_stateLock)
		{
			return IsCurrent() && response.HasValue ? GuardianSelectionParser.MtmgTqUonQy(response.Value.Body) : null;
		}
	}

	internal async Task<PlayerProfile?> QueryPlayerAsync(uint target, CancellationToken cancellationToken)
	{
		if (target == 0)
			return null;

		byte[] body = new byte[4];
		BinaryPrimitives.WriteUInt32BigEndian(body, target);
		uint serial = NextQuerySerial();
		Adf.Frame? response = await RequestQueryFrameAsync(196629u, body, serial,
			candidate => candidate.Head.Serial == serial && PlayerMarkCodec.DecodeUserDetail(candidate.Body)?.Uin == target,
			cancellationToken).ConfigureAwait(false);
		return response.HasValue ? PlayerMarkCodec.DecodeUserDetail(response.Value.Body) : null;
	}

	internal async Task<QueryLadder[]> QueryLadderAsync(CancellationToken cancellationToken)
	{
		uint serial = NextQuerySerial();
		Adf.Frame? response = await RequestQueryFrameAsync(722197u, Array.Empty<byte>(), serial,
			candidate => candidate.Head.Serial == serial && GameDirectoryClient.EQayjYGLOhE(candidate.Body).Length != 0,
			cancellationToken, sceneOnly: true).ConfigureAwait(false);
		return response.HasValue ? GameDirectoryClient.EQayjYGLOhE(response.Value.Body) : GetQueryObservations().GetLeaderboardSnapshot();
	}

	internal async Task<uint?> QueryOnlineSecondsAsync()
	{
		Adf.Frame? response = await RequestQueryFrameAsync(196659u, Array.Empty<byte>(), 1297633346u,
			candidate => candidate.Head.Serial == 1297633346 && candidate.Body.Length == 10,
			default, sceneOnly: true).ConfigureAwait(false);
		if (!response.HasValue)
			return null;

		try
		{
			CombatReader reader = new CombatReader(response.Value.Body);
			return CombatCodec.ReadReturnCode(reader).Code == 0 && reader.Remaining == 4 ? reader.U32() : null;
		}
		catch (CombatDecodeException)
		{
			return null;
		}
	}

	internal async Task<bool> RefreshElementLadderTeamAsync()
	{
		Adf.Frame? response = await RequestQueryFrameAsync(722513u, Array.Empty<byte>(), 1297633346u,
			candidate => candidate.Head.Serial == 1297633346 && LadderMatchRetryPolicy.TryReadElementTeamComplete(candidate.Body, out _),
			default, sceneOnly: true).ConfigureAwait(false);
		return response.HasValue;
	}

	internal async Task RefreshSettledRankAsync()
	{
		try
		{
			Task<QueryRank?> query;
			lock (_stateLock)
			{
				if (_disposed || !_hookActive || _pendingSettledRankBattleStartedAt == 0 || _pendingSettledRankBattleStartedAt != BattleStartedAt
					|| InBattle || MatchRequestAt != 0 || RoutineBattleLease || _socketTap.ReplayActive || !CanInject || ServerBattleStuck)
					return;

				_pendingSettledRankBattleStartedAt = 0;
				if (LastCombatType == 17 ? GetCachedRankLevel(LastRivalId).HasValue : GetCachedMaxStarLabel(LastRivalId) != null)
					return;

				_lastRankQueryAt = Environment.TickCount64;
				query = QueryRankAsync(LastRivalId, default);
			}
			await query.ConfigureAwait(false);
		}
		catch (Exception exception)
		{
			Log?.Invoke("对手段位补查失败：" + exception.GetType().Name);
		}
	}

	private async Task<Adf.Frame?> RequestQueryFrameAsync(uint command, byte[] body, uint serial,
		Func<Adf.Frame, bool> matches, CancellationToken cancellationToken, bool sceneOnly = false, Func<bool>? stillCurrent = null)
	{
		if (!_hookActive || _socketTap.ReplayActive || InBattle || !CanInject)
			return null;
		uint account = MyUin;
		if (account == 0)
			return null;

		var completion = new TaskCompletionSource<Adf.Frame>(TaskCreationOptions.RunContinuationsAsynchronously);
		void OnFrame(Adf.Frame frame)
		{
			if (!_socketTap.ReplayActive && frame.Head.CmdId == command && frame.Head.Uin == account && matches(frame))
				completion.TrySetResult(frame);
		}

		// Subscribe before injection: a reply may arrive before Inject returns.
		FrameIn += OnFrame;
		try
		{
			lock (_stateLock)
			{
				if (cancellationToken.IsCancellationRequested || InBattle || MatchRequestAt != 0 || RoutineBattleLease
					|| _socketTap.ReplayActive || !CanInject || MyUin != account || (stillCurrent != null && !stillCurrent()))
					return null;

				if (command == 722481)
					GetQueryObservations().ObserveClientFrame(Adf.Create(command, account, serial, body, 0));
				if (!_socketTap.Inject(command, body, serial, sceneOnly))
					return null;
			}

			Adf.Frame response = await completion.Task.WaitAsync(TimeSpan.FromSeconds(3), cancellationToken).ConfigureAwait(false);
			return MyUin == account ? response : null;
		}
		catch (TimeoutException)
		{
			return null;
		}
		finally
		{
			FrameIn -= OnFrame;
		}
	}

	private static uint NextQuerySerial()
	{
		return (uint)Random.Shared.NextInt64(1L, 4294967296L);
	}
}
