using System;
using System.Linq;
using System.Threading;
using MxClient.Core.Combat;
using MxClient.Core.Diag;
using MxClient.Core.Replay.Recovered;

namespace MxClient.Core.Replay;

internal enum BattleHistoryQuery { Lineup, LadderResults, ElementResults }

internal static class RecordedBattleHistory
{
    private const int FileLimit = 150;

    internal static string? ReadLiveLineup(BattleState? state, uint target, CombatCatalog? catalog)
    {
        if (state == null || state.CombatType is not (17 or 21) || state.RivalUin != target || state.RivalSpirits.Count == 0)
            return null;
        var pets = state.RivalSpirits.Select(p => $"{p.Index}. {catalog?.Spirit(p.Id)?.Name ?? $"#{p.Id}"}");
        return $"本机最近对局 · {state.RivalName}（{target}）\n" + string.Join("\n", pets);
    }

    internal static string? Read(BattleHistoryQuery query, uint target, uint account, CombatCatalog? catalog, CancellationToken cancellation)
    {
        DateTime now = DateTime.Now;
        ReplayAccountStorage.MigrateLegacyFiles(BattleRecorder.RootDir, account, BattleRecorder.CurrentPath, now);
        var files = ReplayAccountStorage.AccountFilesForDay(BattleRecorder.RootDir, account, now, includeImports: false)
            .OrderByDescending(file => file.LastWriteTimeUtc).Take(FileLimit);
        int wins = 0, losses = 0, escapes = 0;
        foreach (var file in files)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                var plan = ReplayPlan.Load(file.FullName);
                int first = plan.FirstStart();
                if (first < 0)
                    continue;
                var start = CombatCodec.DecodeStartResponse(plan.Steps[first].Body);
                if (start.Code.Code != 0 || start.CombatType is not (17 or 21))
                    continue;

                if (query == BattleHistoryQuery.Lineup)
                {
                    var player = start.MyInfo.Id == target ? start.MyInfo : start.RivalInfo.Id == target ? start.RivalInfo : null;
                    if (player == null || player.Spirits.Count == 0)
                        continue;
                    var pets = player.Spirits.OrderBy(p => p.Index).Select(p => $"{p.Index}. {catalog?.Spirit(p.Id)?.Name ?? $"#{p.Id}"}");
                    return $"本机回放阵容 · {player.NickName}（{target}）\n{file.LastWriteTime:yyyy-MM-dd HH:mm}\n" + string.Join("\n", pets);
                }

                int combatType = query == BattleHistoryQuery.LadderResults ? 17 : 21;
                if (start.MyInfo.Id != target || start.CombatType != combatType)
                    continue;
                switch (ReadSettlement(plan, first))
                {
                    case 1: losses++; break;
                    case 2: wins++; break;
                    case 3: escapes++; break;
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // An unreadable recording should not hide results from the other files.
            }
        }
        int total = wins + losses + escapes;
        string mode = query == BattleHistoryQuery.LadderResults ? "天梯" : "系别";
        return total == 0 ? null : $"今日{mode}战绩（{target}） · {total} 场\n胜 {wins} · 负 {losses} · 逃跑 {escapes}\n统计当天最近最多 {FileLimit} 份自动回放中的完整结算";
    }

    private static byte ReadSettlement(ReplayPlan plan, int start)
    {
        for (int index = start + 1; index < plan.Steps.Count; index++)
        {
            var step = plan.Steps[index];
            if (step.Cmd == ReplayPlan.CmdStart)
                break;
            if (step.Cmd == ReplayPlan.CmdRound && CombatCodec.DecodeSettlement(step.Body) is > 0 and var result)
                return result;
        }
        return 0;
    }
}
