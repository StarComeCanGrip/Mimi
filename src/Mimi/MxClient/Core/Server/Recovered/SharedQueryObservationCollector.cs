using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Net.Recovered;

namespace MxClient.Core.Server.Recovered;

internal sealed class SharedQueryObservationCollector
{
	private sealed class PendingBattleUpload
	{
		[CompilerGenerated]
		private QueryBattle dU30BV3tgt9;

		[CompilerGenerated]
		private bool I3i0BluJCN8;

		public PendingBattleUpload(QueryBattle P_0, bool P_1)
		{
			dU30BV3tgt9 = P_0;
			I3i0BluJCN8 = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public QueryBattle eBA0Bicb94q()
		{
			return dU30BV3tgt9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void nDl0BFBEZFf(QueryBattle P_0)
		{
			dU30BV3tgt9 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool SrY0BnNPVZV()
		{
			return I3i0BluJCN8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UYQ0Baudwmu(bool P_0)
		{
			I3i0BluJCN8 = P_0;
		}

		static PendingBattleUpload()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public QueryBattle WVJ0B2BZlnW;

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public SharedQueryObservationCollector M110BkVPU9u;

		public QueryCollection pgG0BphJbIu;

		public SharedDataPermit ztc0BsMm9Ab;

		public CancellationTokenSource Oqb0BT76XKo;

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public string LR20B1fJCQm;

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SendAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public QueryCollection batch;

		public CancellationTokenSource upload;

		public SharedDataPermit permit;

		private CallbackScope52_0 _003C_003E8__1;

		public SharedQueryObservationCollector _003C_003E4__this;

		private bool _003Csent_003E5__2;

		private int _003CladderRanks_003E5__3;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SharedQueryObservationCollector sharedQueryObservationCollector = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E8__1 = new CallbackScope52_0();
					_003Csent_003E5__2 = false;
					_003CladderRanks_003E5__3 = batch.Ladder.Count((QueryLadder row) => row.RankLevel.HasValue);
					_003C_003E8__1.LR20B1fJCQm = null;
				}
				try
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0151;
					}
					if (!upload.IsCancellationRequested)
					{
						SendAsyncStateMachine callbackState1 = this;
						awaiter = QueryAssistantClient.QMvy2CSO8xQ(batch, permit, upload.Token, delegate(string status)
						{
							callbackState1._003C_003E8__1.LR20B1fJCQm = status;
						}).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0151;
					}
					goto end_IL_0074;
					IL_0151:
					bool result = awaiter.GetResult();
					_003Csent_003E5__2 = result;
					end_IL_0074:;
				}
				catch (Exception ex) when (ex is OperationCanceledException && upload.IsCancellationRequested)
				{
				}
				catch (Exception ex2)
				{
					_003C_003E8__1.LR20B1fJCQm = ex2.GetType().Name;
				}
				finally
				{
					if (num < 0)
					{
						object _syncRoot = sharedQueryObservationCollector._syncRoot;
						bool lockTaken = false;
						try
						{
							Monitor.Enter(_syncRoot, ref lockTaken);
							if (_003Csent_003E5__2 && (object)sharedQueryObservationCollector.zXtyNyrfbxN == batch)
							{
								sharedQueryObservationCollector.zXtyNyrfbxN = null;
							}
							if (sharedQueryObservationCollector.et7yNKXyV2L == permit)
							{
								sharedQueryObservationCollector.SAqyNGxf5jU = Environment.TickCount64 + (_003Csent_003E5__2 ? 5000 : 30000);
							}
							sharedQueryObservationCollector.A6LyNgMWvNf = null;
							upload.Dispose();
							sharedQueryObservationCollector.uFQyNPAuyJB = false;
						}
						finally
						{
							if (num < 0 && lockTaken)
							{
								Monitor.Exit(_syncRoot);
							}
						}
						if (_003C_003E8__1.LR20B1fJCQm != null && (batch.Ranks.Length != 0 || _003CladderRanks_003E5__3 > 0))
						{
							sharedQueryObservationCollector.vVFyQtH5cyy?.Invoke($"段位共享上报：{_003C_003E8__1.LR20B1fJCQm}，资料 {batch.Ranks.Length} 条，榜单段位 {_003CladderRanks_003E5__3} 条");
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static SendAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly object _syncRoot;

	private readonly Dictionary<uint, QueryPlayer> UJPyQQRAvia;

	private readonly Dictionary<uint, (QueryPlayer, long)> SvgyQN9vLrj;

	private readonly Dictionary<uint, (QueryRank, DateTimeOffset)> HWAyQ2lXCO5;

	private readonly Dictionary<uint, (uint, uint, long)> _pendingRankRequests;

	private readonly Dictionary<(uint, uint), (QueryRank, long)> _observedRanks;

	private readonly Queue<QueryBattle> groyQpUYaFJ;

	private QueryLadder[] _leaderboardRows;

	private readonly Dictionary<uint, int> _leaderboardRankLevels;

	private uint _leaderboardAccountId;

	private long _leaderboardObservedAt;

	private LadderProfile? _ladderProfile;

	private uint _ladderProfileAccountId;

	private (uint, int, long) _ownRankObservation;

	private QueryLadder[] cYdyNbFKfUB;

	private QueryCollection? zXtyNyrfbxN;

	private CancellationTokenSource? A6LyNgMWvNf;

	private DateTimeOffset AZkyNHSxrjU;

	private DateTimeOffset egAyN0h3s40;

	private (uint, byte[])? IUayNElop4s;

	private PendingBattleUpload? EUByNutv3Dx;

	private volatile SharedDataPermit? et7yNKXyV2L;

	private bool uFQyNPAuyJB;

	private long SAqyNGxf5jU;

	private long bRXyN6ptTdH;

	private long jU3yNoY5LS2;

	internal Action<string>? vVFyQtH5cyy { get; set; }

	public void SbtyQYsIh9X(SharedDataPermit? P_0)
	{
		lock (_syncRoot)
		{
			if (!(et7yNKXyV2L == P_0))
			{
				et7yNKXyV2L = P_0;
				UJPyQQRAvia.Clear();
				SvgyQN9vLrj.Clear();
				HWAyQ2lXCO5.Clear();
				_pendingRankRequests.Clear();
				groyQpUYaFJ.Clear();
				cYdyNbFKfUB = Array.Empty<QueryLadder>();
				zXtyNyrfbxN = null;
				EUByNutv3Dx = null;
				AZkyNHSxrjU = default(DateTimeOffset);
				egAyN0h3s40 = default(DateTimeOffset);
				SAqyNGxf5jU = 0L;
				A6LyNgMWvNf?.Cancel();
			}
		}
	}

	private bool rFcyQ4qIXla(uint P_0)
	{
		SharedDataPermit sharedDataPermit = et7yNKXyV2L;
		if ((object)sharedDataPermit != null && sharedDataPermit.xgmyAy1AuXt() == SharedDataAccess.QueryUpload && sharedDataPermit.CgHyTfhFr52() == P_0)
		{
			return !sharedDataPermit.GVvyA0fYq1G().IsCancellationRequested;
		}
		return false;
	}

	public void j6XyQe1Kx5o()
	{
		lock (_syncRoot)
		{
			IUayNElop4s = null;
			_pendingRankRequests.Clear();
			_observedRanks.Clear();
			_leaderboardRows = Array.Empty<QueryLadder>();
			_leaderboardRankLevels.Clear();
			_leaderboardAccountId = 0u;
			_leaderboardObservedAt = 0L;
			_ladderProfile = null;
			_ownRankObservation = default((uint, int, long));
			EUByNutv3Dx = null;
		}
	}

	public void MRxyQiYLJcy()
	{
		lock (_syncRoot)
		{
			EUByNutv3Dx = null;
		}
	}

	public byte[]? VJfyQFbLl1P(uint P_0)
	{
		lock (_syncRoot)
		{
			(uint, byte[])? iUayNElop4s = IUayNElop4s;
			object obj;
			if (iUayNElop4s.HasValue)
			{
				(uint, byte[]) valueOrDefault = iUayNElop4s.GetValueOrDefault();
				if (valueOrDefault.Item1 == P_0)
				{
					obj = (byte[])valueOrDefault.Item2.Clone();
					goto IL_0064;
				}
			}
			obj = null;
			goto IL_0064;
			IL_0064:
			return (byte[])obj;
		}
	}

	[SpecialName]
	public QueryLadder[] GetLeaderboardSnapshot()
	{
		return Volatile.Read(in _leaderboardRows);
	}

	internal AccountRankSummary GetAccountRankSummary(uint accountId)
	{
		lock (_syncRoot)
		{
			LadderProfile? profile = _ladderProfileAccountId == accountId ? _ladderProfile : null;
			QueryRank? observed = _observedRanks.TryGetValue((accountId, accountId), out var entry) ? entry.Item1 : null;
			var leaderboard = _leaderboardAccountId == accountId ? _leaderboardRows : Array.Empty<QueryLadder>();
			return AccountRankSummary.Resolve(accountId, profile, observed, leaderboard);
		}
	}

	internal bool HasRecentAccountPeakStars(uint accountId, long earliestObservation)
	{
		lock (_syncRoot)
		{
			return _observedRanks.TryGetValue((accountId, accountId), out var observation)
				&& observation.Item2 >= earliestObservation
				&& observation.Item1.MaxStar is QueryStar peak && peak.IsValid();
		}
	}

	public LadderProfile? GetLadderProfile()
	{
		lock (_syncRoot)
		{
			return _ladderProfile;
		}
	}

	public bool KuLyQ75EctR(long P_0)
	{
		if (P_0 >= Volatile.Read(in jU3yNoY5LS2))
		{
			return P_0 - Volatile.Read(in bRXyN6ptTdH) >= 60000;
		}
		return false;
	}

	public QueryRank? GetCachedRank(uint account, uint target, long referenceTime)
	{
		lock (_syncRoot)
		{
			return _observedRanks.TryGetValue((account, target), out var observation) &&
				observation.Item2 >= referenceTime - 600_000 ? observation.Item1 : null;
		}
	}

	public int? GetCachedRankLevel(uint account, uint target, long referenceTime)
	{
		lock (_syncRoot)
		{
			long earliestObservation = referenceTime - 600_000;
			bool hasCardRank = _observedRanks.TryGetValue((account, target), out var card) &&
				card.Item2 >= earliestObservation && card.Item1.RankLevel is >= 0 and <= 25;
			var own = _ownRankObservation;

			// ???????????????????????????????????
			if (account != 0 && account == target && own.Item1 == account && own.Item3 >= earliestObservation &&
				(!hasCardRank || own.Item3 >= card.Item2) &&
				(_leaderboardAccountId != account || own.Item3 >= _leaderboardObservedAt || !_leaderboardRankLevels.ContainsKey(target)))
				return own.Item2;

			if (hasCardRank && (_leaderboardAccountId != account || _leaderboardObservedAt < card.Item2))
				return card.Item1.RankLevel;

			if (_leaderboardAccountId == account && _leaderboardObservedAt >= earliestObservation &&
				_leaderboardRankLevels.TryGetValue(target, out int rankLevel))
				return rankLevel;

			return hasCardRank ? card.Item1.RankLevel : null;
		}
	}

	public void ForgetRankRequest(uint account, uint serial)
	{
		lock (_syncRoot)
		{
			if (_pendingRankRequests.TryGetValue(serial, out var request) && request.Item1 == account)
				_pendingRankRequests.Remove(serial);
		}
	}

	public void ObserveClientFrame(Adf.Frame frame)
	{
		int tokenOffset = frame.Head.CmdId switch
		{
			196609 when frame.Body.Length == 66 => 2,
			458753 when frame.Body.Length == 72 => 8,
			_ => -1
		};
		if (tokenOffset >= 0 && frame.Head.Uin != 0)
		{
			byte[] token = frame.Body.AsSpan(tokenOffset, 64).ToArray();
			if (!token.All(value => char.IsAsciiHexDigit((char)value)))
				return;
			lock (_syncRoot)
			{
				if (IUayNElop4s is { } previous && previous.Item1 != frame.Head.Uin)
				{
					_observedRanks.Clear();
					_leaderboardRows = Array.Empty<QueryLadder>();
					_leaderboardRankLevels.Clear();
					_leaderboardAccountId = 0;
					_leaderboardObservedAt = 0;
					_ladderProfile = null;
					_ownRankObservation = default;
				}
				IUayNElop4s = (frame.Head.Uin, token);
				_pendingRankRequests.Clear();
				EUByNutv3Dx = null;
			}
			return;
		}
		if (frame.Head.CmdId != 722481 || frame.Head.Uin == 0)
			return;
		uint target = GameDirectoryClient.ReadRankQueryTarget(frame.Body);
		if (target == 0)
			return;
		lock (_syncRoot)
		{
			if (_pendingRankRequests.Count >= 128)
				_pendingRankRequests.Clear();
			_pendingRankRequests[frame.Head.Serial] = (frame.Head.Uin, target, Environment.TickCount64);
		}
	}

	public uint ObserveServerFrame(Adf.Frame frame)
	{
		if (frame.Head.CmdId == 722196)
		{
			LadderProfile? profile = GameDirectoryClient.lEVyjeXq66i(frame.Body);
			if (!profile.HasValue)
				return 0;
			lock (_syncRoot)
			{
				_ladderProfileAccountId = frame.Head.Uin;
				_ladderProfile = profile.Value;
			}
			if (frame.Head.Uin == 0 || profile.Value.RankLevel is < 0 or > 25)
				return 0;
			E9fyQIfPGcP(frame.Head.Uin, profile.Value.RankLevel);
			return frame.Head.Uin;
		}

		if (frame.Head.CmdId == 722481)
		{
			lock (_syncRoot)
			{
				long now = Environment.TickCount64;
				if (!_pendingRankRequests.TryGetValue(frame.Head.Serial, out var request) || request.Item1 != frame.Head.Uin)
					return 0;
				_pendingRankRequests.Remove(frame.Head.Serial);
				if (now - request.Item3 > 20_000)
					return 0;
				QueryRank? parsed = GameDirectoryClient.ParseRankReply(request.Item2, frame.Body);
				if (!parsed.HasValue)
					return 0;

				QueryRank rank = parsed.Value;
				uint observedTarget = 0;
				if (rank.RankLevel is >= 0 and <= 25 || rank.MaxStar is { } peak && peak.IsValid())
				{
					var key = (request.Item1, rank.Uin);
					if (_observedRanks.Count >= 256 && !_observedRanks.ContainsKey(key))
						_observedRanks.Clear();
					_observedRanks[key] = (rank, now);
					observedTarget = rank.Uin;
				}

				if (rFcyQ4qIXla(frame.Head.Uin) && rank.RankLevel is >= 0 and <= 25 &&
					(HWAyQ2lXCO5.Count < 64 || HWAyQ2lXCO5.ContainsKey(rank.Uin)))
				{
					AZkyNHSxrjU = DateTimeOffset.UtcNow;
					HWAyQ2lXCO5[rank.Uin] = (rank with
					{
						Source = "official-card",
						MaxStar = rank.MaxStar is { } stars && stars.IsValid() ? stars : null
					}, AZkyNHSxrjU);
				}
				return observedTarget;
			}
		}

		if (frame.Head.CmdId != 722197)
			return 0;
		long receivedAt = Environment.TickCount64;
		Volatile.Write(ref bRXyN6ptTdH, receivedAt);
		QueryLadder[] rows = GameDirectoryClient.EQayjYGLOhE(frame.Body);
		if (rows.Length == 0)
		{
			Volatile.Write(ref jU3yNoY5LS2, receivedAt + 1_800_000);
			return 0;
		}
		lock (_syncRoot)
		{
			Volatile.Write(ref _leaderboardRows, rows);
			_leaderboardRankLevels.Clear();
			_leaderboardAccountId = frame.Head.Uin;
			_leaderboardObservedAt = receivedAt;
			if (_leaderboardAccountId != 0)
			{
				foreach (QueryLadder row in rows)
					if (row.RankLevel is >= 0 and <= 25)
						_leaderboardRankLevels[row.Uin] = row.RankLevel.Value;
			}
		}
		if (!rFcyQ4qIXla(frame.Head.Uin))
			return 0;
		QueryLadder[] uploadRows = rows.Length > 128 ? rows.AsSpan(0, 128).ToArray() : rows;
		if (uploadRows.Select(row => row.Uin).Distinct().Count() != uploadRows.Length)
			return 0;
		lock (_syncRoot)
		{
			if (!rFcyQ4qIXla(frame.Head.Uin))
				return 0;
			cYdyNbFKfUB = uploadRows;
			foreach (QueryLadder row in uploadRows)
				V4nyQqWOsKn(new QueryPlayer(row.Uin, row.Nickname, null));
			AZkyNHSxrjU = egAyN0h3s40 = DateTimeOffset.UtcNow;
		}
		return 0;
	}

	private void E9fyQIfPGcP(uint P_0, int P_1)
	{
		lock (_syncRoot)
		{
			_ownRankObservation = (P_0, P_1, Environment.TickCount64);
			if (rFcyQ4qIXla(P_0) && (HWAyQ2lXCO5.Count < 64 || HWAyQ2lXCO5.ContainsKey(P_0)) && (!HWAyQ2lXCO5.TryGetValue(P_0, out var value) || !value.Item1.MaxStar.HasValue))
			{
				AZkyNHSxrjU = DateTimeOffset.UtcNow;
				HWAyQ2lXCO5[P_0] = (new QueryRank(P_0, P_1, null, 0, 0, 0, "ladder-profile"), AZkyNHSxrjU);
			}
		}
	}

	public void exLyQW4j51p(PlayerProfile P_0, uint P_1)
	{
		bool flag = !rFcyQ4qIXla(P_1) || P_0.Uin == 0;
		if (!flag)
		{
			int length = P_0.Nickname.Length;
			bool flag2 = ((length > 64 || length == 0) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		lock (_syncRoot)
		{
			if (rFcyQ4qIXla(P_1))
			{
				V4nyQqWOsKn(new QueryPlayer(P_0.Uin, P_0.Nickname, P_0.TrainerLevel));
			}
		}
	}

	private void V4nyQqWOsKn(QueryPlayer P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0.Nickname) || P_0.Nickname.Length > 64 || P_0.Nickname.Any(char.IsControl) || (UJPyQQRAvia.Count >= 128 && !UJPyQQRAvia.ContainsKey(P_0.Uin)))
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		if (SvgyQN9vLrj.TryGetValue(P_0.Uin, out var value))
		{
			if (!P_0.TrainerLevel.HasValue && value.Item1.Nickname == P_0.Nickname)
			{
				return;
			}
			if (!P_0.TrainerLevel.HasValue)
			{
				P_0 = P_0 with
				{
					TrainerLevel = value.Item1.TrainerLevel
				};
			}
			if (P_0 == value.Item1 && tickCount - value.Item2 < 1800000)
			{
				return;
			}
		}
		if (SvgyQN9vLrj.Count >= 4096)
		{
			SvgyQN9vLrj.Clear();
		}
		SvgyQN9vLrj[P_0.Uin] = (P_0, tickCount);
		UJPyQQRAvia[P_0.Uin] = P_0;
		AZkyNHSxrjU = DateTimeOffset.UtcNow;
	}

	public void A92yQvKAxmw(StartResponse P_0, uint P_1, bool P_2)
	{
		if (!rFcyQ4qIXla(P_1))
		{
			return;
		}
		lock (_syncRoot)
		{
			EUByNutv3Dx = null;
			bool flag = !rFcyQ4qIXla(P_1);
			if (!flag)
			{
				byte combatType = P_0.CombatType;
				bool flag2 = ((combatType == 17 || combatType == 21) ? true : false);
				flag = !flag2;
			}
			if (flag || P_1 == 0 || P_0.MyInfo.Id != P_1 || P_0.MyInfo.Spirits.Count != 6)
			{
				return;
			}
			SpiritInfo[] array = P_0.MyInfo.Spirits.OrderBy((SpiritInfo p) => p.Index).ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				flag = array[num].Index != num + 1;
				if (!flag)
				{
					uint id = array[num].Id;
					bool flag3 = ((id > 65535 || id == 0) ? true : false);
					flag = flag3;
				}
				if (flag)
				{
					return;
				}
			}
			QueryBattle p_ = new QueryBattle(Guid.NewGuid().ToString("N"), P_1, P_0.CombatType, 0, 0u, 0, null, array.Select((SpiritInfo p) => (ushort)p.Id).ToArray(), default(DateTimeOffset));
			EUByNutv3Dx = new PendingBattleUpload(p_, P_2);
		}
	}

	public void MmayQBV7iHf(FightResult P_0, bool P_1, int P_2)
	{
		if ((object)et7yNKXyV2L == null)
		{
			return;
		}
		lock (_syncRoot)
		{
			CallbackScope50_0 CS_0024_003C_003E8__locals8 = new CallbackScope50_0();
			PendingBattleUpload eUByNutv3Dx = EUByNutv3Dx;
			if (eUByNutv3Dx == null || !rFcyQ4qIXla(eUByNutv3Dx.eBA0Bicb94q().Uin))
			{
				return;
			}
			eUByNutv3Dx.UYQ0Baudwmu(eUByNutv3Dx.SrY0BnNPVZV() && P_1);
			CS_0024_003C_003E8__locals8.WVJ0B2BZlnW = eUByNutv3Dx.eBA0Bicb94q();
			if (P_0.Round > CS_0024_003C_003E8__locals8.WVJ0B2BZlnW.Rounds)
			{
				bool flag = P_0.Blocks.Any((FightBlock b) => b.Value is AttackResInfo { SkillType: 2 } attackResInfo && attackResInfo.OffenseId == CS_0024_003C_003E8__locals8.WVJ0B2BZlnW.Uin);
				CS_0024_003C_003E8__locals8.WVJ0B2BZlnW = CS_0024_003C_003E8__locals8.WVJ0B2BZlnW with
				{
					Rounds = P_0.Round,
					Swaps = CS_0024_003C_003E8__locals8.WVJ0B2BZlnW.Swaps + (flag ? 1 : 0)
				};
				eUByNutv3Dx.nDl0BFBEZFf(CS_0024_003C_003E8__locals8.WVJ0B2BZlnW);
			}
			CombatResultInfo combatResInfo = P_0.CombatResInfo;
			if (combatResInfo == null || combatResInfo.Finished == 0)
			{
				return;
			}
			EUByNutv3Dx = null;
			byte finished = combatResInfo.Finished;
			if ((uint)(finished - 1) <= 2u)
			{
				if (groyQpUYaFJ.Count >= 32)
				{
					groyQpUYaFJ.Dequeue();
				}
				groyQpUYaFJ.Enqueue(CS_0024_003C_003E8__locals8.WVJ0B2BZlnW with
				{
					Result = combatResInfo.Finished,
					Delays = (eUByNutv3Dx.SrY0BnNPVZV() ? new int?(P_2) : ((int?)null)),
					ObservedAt = DateTimeOffset.UtcNow
				});
			}
		}
	}

	public void nxuyQjKEcrQ()
	{
		CallbackScope51_0 CS_0024_003C_003E8__locals15 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals15.M110BkVPU9u = this;
		if ((object)et7yNKXyV2L == null)
		{
			return;
		}
		lock (_syncRoot)
		{
			long tickCount = Environment.TickCount64;
			CS_0024_003C_003E8__locals15.ztc0BsMm9Ab = et7yNKXyV2L;
			if ((object)CS_0024_003C_003E8__locals15.ztc0BsMm9Ab == null || !rFcyQ4qIXla(CS_0024_003C_003E8__locals15.ztc0BsMm9Ab.CgHyTfhFr52()) || uFQyNPAuyJB || tickCount < SAqyNGxf5jU)
			{
				return;
			}
			CS_0024_003C_003E8__locals15.pgG0BphJbIu = zXtyNyrfbxN;
			if ((object)CS_0024_003C_003E8__locals15.pgG0BphJbIu == null)
			{
				if (UJPyQQRAvia.Count == 0 && HWAyQ2lXCO5.Count == 0 && cYdyNbFKfUB.Length == 0 && groyQpUYaFJ.Count == 0)
				{
					return;
				}
				DateTimeOffset dateTimeOffset = ((HWAyQ2lXCO5.Count > 0) ? HWAyQ2lXCO5.Values.Min<(QueryRank, DateTimeOffset), DateTimeOffset>(((QueryRank Rank, DateTimeOffset At) row) => row.At) : AZkyNHSxrjU);
				if (cYdyNbFKfUB.Length != 0 && (egAyN0h3s40 < dateTimeOffset || dateTimeOffset == default(DateTimeOffset)))
				{
					dateTimeOffset = egAyN0h3s40;
				}
				CS_0024_003C_003E8__locals15.pgG0BphJbIu = new QueryCollection(UJPyQQRAvia.Values.ToArray(), cYdyNbFKfUB, HWAyQ2lXCO5.Values.Select<(QueryRank, DateTimeOffset), QueryRank>(((QueryRank Rank, DateTimeOffset At) row) => row.Rank).ToArray(), (groyQpUYaFJ.Count > 0) ? groyQpUYaFJ.Dequeue() : null, (dateTimeOffset == default(DateTimeOffset)) ? DateTimeOffset.UtcNow : dateTimeOffset);
				UJPyQQRAvia.Clear();
				HWAyQ2lXCO5.Clear();
				cYdyNbFKfUB = Array.Empty<QueryLadder>();
				egAyN0h3s40 = default(DateTimeOffset);
				AZkyNHSxrjU = default(DateTimeOffset);
			}
			zXtyNyrfbxN = CS_0024_003C_003E8__locals15.pgG0BphJbIu;
			uFQyNPAuyJB = true;
			CS_0024_003C_003E8__locals15.Oqb0BT76XKo = CancellationTokenSource.CreateLinkedTokenSource(CS_0024_003C_003E8__locals15.ztc0BsMm9Ab.GVvyA0fYq1G());
			A6LyNgMWvNf = CS_0024_003C_003E8__locals15.Oqb0BT76XKo;
			Task.Run(() => CS_0024_003C_003E8__locals15.M110BkVPU9u.NOkyQZsY7WA(CS_0024_003C_003E8__locals15.pgG0BphJbIu, CS_0024_003C_003E8__locals15.ztc0BsMm9Ab, CS_0024_003C_003E8__locals15.Oqb0BT76XKo));
		}
	}

	[AsyncStateMachine(typeof(SendAsyncStateMachine))]
	private Task NOkyQZsY7WA(QueryCollection P_0, SharedDataPermit P_1, CancellationTokenSource P_2)
	{
		SendAsyncStateMachine stateMachine = default(SendAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.batch = P_0;
		stateMachine.permit = P_1;
		stateMachine.upload = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public SharedQueryObservationCollector()
	{
		_syncRoot = new object();
		UJPyQQRAvia = new Dictionary<uint, QueryPlayer>();
		SvgyQN9vLrj = new Dictionary<uint, (QueryPlayer, long)>();
		HWAyQ2lXCO5 = new Dictionary<uint, (QueryRank, DateTimeOffset)>();
		_pendingRankRequests = new Dictionary<uint, (uint, uint, long)>();
		_observedRanks = new Dictionary<(uint, uint), (QueryRank, long)>();
		groyQpUYaFJ = new Queue<QueryBattle>();
		_leaderboardRows = Array.Empty<QueryLadder>();
		_leaderboardRankLevels = new Dictionary<uint, int>();
		cYdyNbFKfUB = Array.Empty<QueryLadder>();
	}

	static SharedQueryObservationCollector()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
