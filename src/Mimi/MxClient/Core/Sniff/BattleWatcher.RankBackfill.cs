using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MxClient.Core.Net.Recovered;
using MxClient.Core.Server.Recovered;

namespace MxClient.Core.Sniff;

public sealed partial class BattleWatcher
{
	internal async Task BackfillRivalRanksAsync()
	{
		try
		{
			uint target = 0;
			string label;
			List<uint> targets;
			lock (_stateLock)
			{
				long now = Environment.TickCount64;
				uint account = MyUin;
				bool queued = _rivalRankQueue.Count > 0 || _sceneRankQueue.Count > 0;
				if (now - _rankBudgetResetAt >= 60000)
				{
					_rankBudgetResetAt = now;
					_rankQueryBudget = 12;
				}
				long interval = queued ? 1500 + (long)(Random.Shared.NextDouble() * 1500) : 8000;
				if (now - _lastRankQueryAt < interval || _rankQueryBudget <= 0 || account == 0 || _disposed
					|| !_hookActive || _socketTap.ReplayActive || InBattle || MatchRequestAt != 0
					|| ServerBattleStuck || RoutineBattleLease || !CanInject || _socketTap.IdleMs < 60)
				{
					if (now - _lastRankBackfillLogAt >= 10000)
					{
						_lastRankBackfillLogAt = now;
						TraceRankBackfill($"skip queue={_rivalRankQueue.Count}/{_sceneRankQueue.Count} budget={_rankQueryBudget} inBattle={InBattle} match={MatchRequestAt != 0} stuck={ServerBattleStuck} lease={RoutineBattleLease} canInject={CanInject} scene={SceneReady} idle={_socketTap.IdleMs}ms account={account} hooked={_hookActive}");
					}
					return;
				}

				bool NeedsRank(uint candidate) => candidate != account
					&& (!_rankQueryAttempts.TryGetValue(candidate, out long queriedAt) || now - queriedAt >= 3600000)
					&& !GetQueryObservations().GetCachedRank(account, candidate, now).HasValue;

				while (_rivalRankQueue.TryDequeue(out uint rival))
				{
					if (!NeedsRank(rival)) continue;
					target = rival;
					break;
				}
				label = target != 0 ? "段位补查" : "场景资料卡预取";
				while (target == 0 && _sceneRankQueue.TryDequeue(out var candidate))
				{
					if (now - candidate.Item2 <= 60000 && NeedsRank(candidate.Item1))
						target = candidate.Item1;
				}
				if (target == 0)
				{
					if (now - _lastRankBackfillLogAt >= 10000)
					{
						_lastRankBackfillLogAt = now;
						TraceRankBackfill($"idle-empty rival={_rivalRankQueue.Count} scene={_sceneRankQueue.Count} marks={EugywMTtsUn.Count} account={account}");
					}
					return;
				}

				_lastRankQueryAt = now;
				_rankQueryAttempts[target] = now;
				targets = new List<uint>(3) { target };
				while (targets.Count < 3 && _sceneRankQueue.TryDequeue(out var candidate))
				{
					if (now - candidate.Item2 > 60000 || !NeedsRank(candidate.Item1) || _rankQueryAttempts.ContainsKey(candidate.Item1)) continue;
					_rankQueryAttempts[candidate.Item1] = now;
					targets.Add(candidate.Item1);
				}
				while (targets.Count < 3 && _rivalRankQueue.TryDequeue(out uint rival))
				{
					if (!NeedsRank(rival) || _rankQueryAttempts.ContainsKey(rival)) continue;
					_rankQueryAttempts[rival] = now;
					targets.Add(rival);
				}
				_rankQueryBudget -= targets.Count;
			}

			HashSet<uint> fresh = await QueryAssistantClient.bMcy2hyB4mf(targets, default).ConfigureAwait(false);
			List<uint> pending = fresh.Count == 0 ? targets : targets.Where(candidate => !fresh.Contains(candidate)).ToList();
			TraceRankBackfill($"batch {label} targets={targets.Count} fresh={fresh.Count} todo={pending.Count} budget={_rankQueryBudget}");
			if (pending.Count == 0) return;

			var firstQuery = QueryRankAsync(pending[0], default);
			foreach (uint candidate in pending.Skip(1))
				_ = QueryRankAsync(candidate, default);
			var rank = await firstQuery.ConfigureAwait(false);
			string result = rank.HasValue
				? $"rankLevel={rank.Value.RankLevel} maxStar={rank.Value.MaxStar?.Label() ?? "-"}"
				: "未取得有效段位";
			TraceRankBackfill(rank.HasValue ? $"got batch uin={pending[0]} {result}" : $"miss batch uin={pending[0]} {result}（服务端没给或拒绝）");
			Log?.Invoke($"{label} {pending[0]} → {result}");
		}
		catch (Exception exception)
		{
			Log?.Invoke("段位补查失败：" + exception.GetType().Name);
		}
	}
}
