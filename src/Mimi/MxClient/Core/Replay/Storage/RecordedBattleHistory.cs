using System;
using System.Collections.Generic;
using System.IO;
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
        var pets = state.RivalSpirits.Select(pet => $"{pet.Index}. {catalog?.Spirit(pet.Id)?.Name ?? $"#{pet.Id}"}");
        return $"本机最近对局 · {state.RivalName}（{target}）\n" + string.Join("\n", pets);
    }

    internal static string? Read(BattleHistoryQuery query, uint target, uint account, CombatCatalog? catalog, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        return ReadFromDirectory(query, target, account, catalog, cancellation, BattleRecorder.RootDir, BattleRecorder.CurrentPath, DateTime.Now);
    }

    internal static string? ReadFromDirectory(BattleHistoryQuery query, uint target, uint account, CombatCatalog? catalog,
        CancellationToken cancellation, string root, string? activeFile, DateTime now)
    {
        cancellation.ThrowIfCancellationRequested();
        if (account == 0) return null;
        ReplayAccountStorage.MigrateForQuery(root, account, activeFile, now, cancellation);
        var files = RecentFiles(root, account, now, cancellation);
        int wins = 0, losses = 0, escapes = 0;
        bool ladder = query == BattleHistoryQuery.LadderResults;
        foreach (FileInfo file in files)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                var plan = ReplayPlan.LoadFile(file.FullName, cancellation);
                int first = plan.FirstStart();
                if (first < 0) continue;
                var start = CombatCodec.DecodeStartResponse(plan.Steps[first].Body);
                if (start.Code.Code != 0 || start.CombatType is not (17 or 21)) continue;
                if (query == BattleHistoryQuery.Lineup)
                {
                    string? lineup = Lineup(start, target, file, catalog);
                    if (lineup != null) return lineup;
                    continue;
                }
                if (start.MyInfo.Id != target || start.CombatType != (ladder ? 17 : 21)) continue;
                switch (ReadSettlement(plan, first, cancellation))
                {
                    case 1: losses++; break;
                    case 2: wins++; break;
                    case 3: escapes++; break;
                }
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                continue;
            }
        }
        cancellation.ThrowIfCancellationRequested();
        int total = wins + losses + escapes;
        string mode = ladder ? "天梯" : "系别";
        return total == 0 ? null : $"今日{mode}战绩（{target}） · {total} 场\n胜 {wins} · 负 {losses} · 逃跑 {escapes}\n统计当天最近最多 {FileLimit} 份自动回放中的完整结算";
    }

    private static IEnumerable<FileInfo> RecentFiles(string root, uint account, DateTime now, CancellationToken cancellation) =>
        ReplayAccountStorage.AccountFilesForDay(root, account, now, includeImports: false)
            .OrderByDescending(file =>
            {
                cancellation.ThrowIfCancellationRequested();
                return file.LastWriteTimeUtc;
            })
            .Take(FileLimit);

    private static string? Lineup(StartResponse start, uint target, FileInfo file, CombatCatalog? catalog)
    {
        var player = start.MyInfo.Id == target ? start.MyInfo : start.RivalInfo.Id == target ? start.RivalInfo : null;
        if (player == null || player.Spirits.Count == 0) return null;
        var pets = player.Spirits.OrderBy(pet => pet.Index).Select(pet => $"{pet.Index}. {catalog?.Spirit(pet.Id)?.Name ?? $"#{pet.Id}"}");
        return $"本机回放阵容 · {player.NickName}（{target}）\n{file.LastWriteTime:yyyy-MM-dd HH:mm}\n" + string.Join("\n", pets);
    }

    private static byte ReadSettlement(ReplayPlan plan, int start, CancellationToken cancellation)
    {
        for (int index = start + 1; index < plan.Steps.Count; index++)
        {
            cancellation.ThrowIfCancellationRequested();
            var step = plan.Steps[index];
            if (step.Cmd == ReplayPlan.CmdStart) break;
            if (step.Cmd == ReplayPlan.CmdRound && CombatCodec.DecodeSettlement(step.Body) is > 0 and var result)
                return result;
        }
        return 0;
    }
}
