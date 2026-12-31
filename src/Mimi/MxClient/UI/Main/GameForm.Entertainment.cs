using MxClient.Startup;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private void ShowEntertainmentPanel(bool visible)
    {
        if (visible && _entertainmentPanel == null)
        {
            var config = ApplicationStartup.GetConfig();
            var panel = new BattleSimulationPanel(SetStatus, config.VipImitation, config.AnimBlock, config.AutoContinueMatch, config.IsVirtualMovement)
            {
                Bounds = fPIlE0q1Y1(), Visible = false
            };
            _entertainmentPanel = panel;
            panel.AutoContinueMatchChanged += SetMatchRetry;
            panel.AnimationMaskChanged += SetAnimationMask;
            panel.eqqyHWCtRNs(n8MUvkLxHJ);
            panel.SkyCityRequested += dm0Vc8eAbx;
            panel.BossChanged += SelectSimulatedBoss;
            panel.ReturnToSceneRequested += ReturnToPreviousScene;
            panel.OnlineTimeCalibrationRequested += () => ObserveUiTask(CalibrateOnlineAsync());
            panel.DisconnectRequested += DisconnectFromGameRoom;
            panel.VipImitationChanged += SetPanelVipImitation;
            panel.FlightChanged += E70lM0KYbH;
            panel.VirtualMovementChanged += CjVlPD5hwh;
            PJVZAfoFnG().Controls.Add(panel);
        }
        if (_entertainmentPanel == null) return;
        _entertainmentPanel.Visible = visible;
        if (!visible) return;
        _entertainmentPanel.SetVipImitation(ApplicationStartup.GetConfig().VipImitation);
        qDVlKUwmt6();
        d9Blou48II();
        _entertainmentPanel.BringToFront();
    }

    private void SetMatchRetry(bool enabled)
    {
        var config = ApplicationStartup.GetConfig();
        if (config.AutoContinueMatch != enabled) _matchRetryGeneration++;
        config.AutoContinueMatch = enabled;
        config.Save();
        _battleWatcher?.Tap.SetAutoContinueMatch(enabled);
        SetStatus(enabled ? "自续匹配已开启，匹配超时后继续排当前模式。" : "自续匹配已关闭。");
    }

    private void ResetMatchRetryForGameLoad()
    {
        if (_autoMatch != null) StopAdviceLink("游戏重新加载，AI挂机已停止");
        _matchRetryGeneration++;
        _battleWatcher?.Tap.InvalidateMatchRetry();
        _flashHandlesLadderRetry = false;
        _flashHandlesElementRetry = false;
    }

    private void SetAnimationMask(int mask)
    {
        var config = ApplicationStartup.GetConfig();
        config.AnimBlock = mask;
        config.Save();
        _battleWatcher?.SetAnimBlock(mask);
        SetStatus("动画屏蔽：" + (mask == 0 ? "全部关闭" : "已更新（人物交互要换一次图才会清掉已经在场的人）"));
    }

    private void SelectSimulatedBoss(uint boss)
    {
        if (!xYaVoqZ1eA(boss, true))
        {
            xYaVoqZ1eA(0u, true);
            _entertainmentPanel?.ResetSimulation();
            SetStatus("模拟对战：请在非战斗场景操作，并先关闭方案编辑器的 BOSS 生效。");
            return;
        }
        SetStatus(boss == 0 ? "模拟对战已关闭" : $"已设置 BOSS {boss}，请去天空城点击小火龙。");
    }

    private void SetPanelVipImitation(bool enabled)
    {
        var config = ApplicationStartup.GetConfig();
        config.VipImitation = enabled;
        config.Save();
        V2ynot6DMR();
        d9Blou48II();
    }
}
