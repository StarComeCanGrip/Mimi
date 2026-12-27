using System;
using System.Drawing;

namespace MxClient.UI.Layout;

internal readonly record struct WorkspaceCardLayout(WorkspaceCardPlacement Placement, int RailWidth, int BottomHeight)
{
    internal static WorkspaceCardLayout Plan(bool open, bool pinned, bool live, int workWidth, int gameWidth,
        int gap, int minimumRailWidth, int preferredRailWidth, int cardHeight, int availableBelow)
    {
        int remaining = Math.Max(0, workWidth - gameWidth - gap);
        int railWidth = !live && remaining >= minimumRailWidth ? Math.Min(remaining, preferredRailWidth) : 0;
        if (!open)
            return new(WorkspaceCardPlacement.Closed, railWidth, 0);
        if (pinned && availableBelow > 0)
            return new(WorkspaceCardPlacement.Bottom, railWidth, Math.Min(cardHeight, availableBelow));
        return new(WorkspaceCardPlacement.Floating, railWidth, 0);
    }

    internal static Point ClampOrigin(Point origin, Size size, Rectangle workspace) => new(
        Math.Clamp(origin.X, workspace.Left, Math.Max(workspace.Left, workspace.Right - size.Width)),
        Math.Clamp(origin.Y, workspace.Top, Math.Max(workspace.Top, workspace.Bottom - size.Height)));

    internal static Point FloatOrigin(Point origin, Size size, Rectangle workspace)
    {
        int offset = origin.X >= workspace.Left + 22 ? -22 : 22;
        return ClampOrigin(new Point(origin.X + offset, origin.Y - 18), size, workspace);
    }

    internal static bool ShouldStartDrag(Point delta, int threshold) =>
        Math.Abs(delta.X) + Math.Abs(delta.Y) >= threshold;

    internal static bool IsNearDock(Rectangle card, Rectangle dock, int tolerance) =>
        Math.Abs(card.Left - dock.Left) <= tolerance && Math.Abs(card.Top - dock.Top) <= tolerance;

    internal static int ReportHeight(int available, int preferredTeam, int minimumReport, int minimumTeam)
    {
        int minimum = Math.Min(available, minimumReport);
        return Math.Clamp(available - preferredTeam, minimum, Math.Max(minimum, available - minimumTeam));
    }

    internal static int CardWidth(int gameWidth, int railWidth, float scale) =>
        railWidth > 0 ? railWidth : Math.Min(gameWidth, (int)Math.Round(352 * scale));

    internal static WorkspaceCardBounds Arrange(int gameWidth, Rectangle workspace, int railWidth,
        bool showReport, bool showTeam, int teamContentHeight, float scale)
    {
        int Pixels(int units) => (int)Math.Round(units * scale);
        bool onRail = railWidth > 0;
        bool stacked = onRail && showReport && showTeam;
        int gap = Pixels(4);
        int header = Pixels(30);
        int width = CardWidth(gameWidth, railWidth, scale);
        int left = onRail ? gameWidth + Pixels(1) : Math.Max(0, gameWidth - width - gap);
        int available = Math.Max(0, workspace.Height - (stacked ? gap : 0));
        int preferredTeam = teamContentHeight + header;
        int reportHeight = stacked ? ReportHeight(available, preferredTeam, Pixels(200), Pixels(180))
            : Math.Min(available, Pixels(onRail ? 420 : 320));
        int teamHeight = Math.Min(preferredTeam, Math.Max(header, stacked ? available - reportHeight : available));
        int teamTop = stacked ? workspace.Top + reportHeight + gap : Math.Max(workspace.Top, workspace.Bottom - teamHeight);
        return new(new Rectangle(left, workspace.Top, width, reportHeight),
            new Rectangle(left, teamTop, width, teamHeight), teamHeight < preferredTeam);
    }
}

internal readonly record struct WorkspaceCardBounds(Rectangle Report, Rectangle Team, bool NeedsTeamScroll);
