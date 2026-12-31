using MxClient.Core.Combat;

namespace MxClient.Core;

internal readonly record struct AccountRankSummary(int? Level, long? Points, int? PeakStars)
{
    internal bool IsMaster => TrainerRank.IsMaster(Level);

    internal static AccountRankSummary Resolve(uint accountId, LadderProfile? profile, QueryRank? observed, QueryLadder[] leaderboard)
    {
        int? level = ValidLevel(profile?.RankLevel) ?? ValidLevel(observed?.RankLevel);
        long? points = profile?.WinPoint;
        int? stars = observed?.MaxStar is QueryStar peak && peak.IsValid() ? peak.Star : null;
        if (!level.HasValue || !points.HasValue)
        {
            foreach (var row in leaderboard)
            {
                if (row.Uin != accountId)
                    continue;
                level ??= ValidLevel(row.RankLevel);
                points ??= row.WinPoint;
                break;
            }
        }
        return new(level, points, stars);
    }

    private static int? ValidLevel(int? level) => level is >= 0 and <= 25 ? level : null;

    internal string FormatTitle()
    {
        string rank = Level.HasValue ? TrainerRank.Text(Level.Value) : "—";
        string title = IsMaster ? "尊贵的大师玩家 · " : "";
        string score = Points.HasValue ? $" {Points}分" : "";
        string stars = PeakStars.HasValue ? $"{PeakStars}星" : "—";
        return $"{title}天梯 {rank}{score} · 系别最高 {stars}";
    }
}
