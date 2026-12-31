using System;
using System.Drawing;
using System.Windows.Forms;
using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private const string ReportCardTitle = "战斗播报";
    private const string TeamCardTitle = "本阵点兵";

    private WorkspaceCardLayout PlanWorkspace(int gameWidth)
    {
        if (!tKKZvCSYPj())
            return default;

        _workspaceScreen = Screen.FromControl(this).WorkingArea;
        int availableBelow = _workspaceScreen.Height - aG9IaZfYAU(30 - GetFoldedToolbarHeight())
            - WXaZC5cvdg() - fwi77cqedO(ClientControlLayoutDefaults.N3WyHFrcT9o).Height - aG9IaZfYAU(4);
        if (availableBelow < aG9IaZfYAU(52))
            availableBelow = 0;
        return WorkspaceCardLayout.Plan(_assistantCardOpen, _assistantCardPinned, AreWindowsMerged(),
            _workspaceScreen.Width, gameWidth, aG9IaZfYAU(1), aG9IaZfYAU(320), aG9IaZfYAU(352),
            aG9IaZfYAU(163), availableBelow);
    }

    private void RefreshWorkspaceButtons()
    {
        string tab = GetSelectedAssistantName();
        foreach (var (name, button) in _workspaceButtons)
        {
            if (name == "AI助手") button.Text = AssistantTabLabel(name);
            bool selected = name switch
            {
                ReportCardTitle => _reportCard?.WantsVisible == true,
                TeamCardTitle => _teamCard?.WantsVisible == true,
                "更多功能" => _assistantCardOpen && !_workspaceButtons.ContainsKey(tab),
                _ => _assistantCardOpen && name == tab
            };
            button.BackColor = selected ? ClientSkinPalette.Selected : ClientSkinPalette.Card;
            button.ForeColor = ClientSkinPalette.Text;
            button.FlatAppearance.MouseOverBackColor = ClientSkinPalette.Selected;
        }
    }

    private void OnWorkspaceSelectionChanged(bool showTeam, bool showReport)
    {
        if (!tKKZvCSYPj() || AreWindowsMerged())
            return;
        if (_workspaceLayout.RailWidth != 0)
        {
            _teamCardOpen = showTeam;
            _reportCardOpen = showReport;
            LayoutBattleCards(aG9IaZfYAU(959), aG9IaZfYAU(30), animate: true);
        }
        else if (showReport != (_reportCard?.WantsVisible ?? false))
            ToggleBattleCard(ReportCardTitle);
        else if (showTeam != (_teamCard?.WantsVisible ?? false))
            ToggleBattleCard(TeamCardTitle);
    }

    private void ToggleBattleCard(string title)
    {
        if (!tKKZvCSYPj() || AreWindowsMerged())
            return;

        bool report = title == ReportCardTitle;
        var card = report ? _reportCard : _teamCard;
        bool open = report ? _reportCardOpen : _teamCardOpen;
        if (_workspaceLayout.RailWidth == 0)
        {
            open = open && (_activeOverlayCard == title || card?.IsFloating == true);
            if (open)
            {
                if (_activeOverlayCard == title)
                    _activeOverlayCard = null;
                card?.ReturnToDock();
            }
            else
                _activeOverlayCard = title;
        }
        if (report)
            _reportCardOpen = !open;
        else
            _teamCardOpen = !open;
        LayoutBattleCards(aG9IaZfYAU(959), aG9IaZfYAU(30), animate: true);
    }

    private void LayoutBattleCards(int gameWidth, int top, bool animate = false)
    {
        if (_reportCard is not { } report || _teamCard is not { } team || _workspaceOverview is not { } overview)
            return;
        if (AreWindowsMerged())
        {
            report.SetCardVisible(false);
            team.SetCardVisible(false);
            RefreshWorkspaceButtons();
            return;
        }

        Rectangle workspace = GetWorkspaceBounds(top);
        int railWidth = _workspaceLayout.RailWidth;
        bool showReport = _reportCardOpen && (railWidth > 0 || _activeOverlayCard == ReportCardTitle || report.IsFloating);
        bool showTeam = _teamCardOpen && (railWidth > 0 || _activeOverlayCard == TeamCardTitle || team.IsFloating);
        int width = WorkspaceCardLayout.CardWidth(gameWidth, railWidth, n8MUvkLxHJ);
        int contentHeight = overview.MAV4Ae0uDx(width).Height;
        var bounds = WorkspaceCardLayout.Arrange(gameWidth, workspace, railWidth, showReport, showTeam, contentHeight, n8MUvkLxHJ);
        report.ApplyTheme();
        team.ApplyTheme();
        report.SetWorkspaceBounds(bounds.Report, workspace);
        team.SetWorkspaceBounds(bounds.Team, workspace);
        if (showReport)
            GetWorkspaceReport().Bounds = report.Content.ClientRectangle;
        int contentWidth = Math.Max(1, width - (bounds.NeedsTeamScroll ? SystemInformation.VerticalScrollBarWidth : 0));
        overview.tVv4sRsndE(Math.Min(n8MUvkLxHJ, contentWidth / 320f));
        overview.af14TSMxV2(contentWidth);
        team.Content.AutoScrollMinSize = overview.Size;
        report.SetCardVisible(showReport, animate);
        team.SetCardVisible(showTeam, animate);
        _battleAssistantPanel.SyncWindowToggles(true, showTeam, showReport);
        _battleAssistantPanel.SetReportVisible(showReport);
        RefreshWorkspaceButtons();
    }
}
