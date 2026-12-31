using System.Drawing;
using MxClient.Core.Combat;
using MxClient.Core.Sniff;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private AiAssistantPanel CreateAiAssistant() =>
		new(SetStatus, () => ExecuteAdvice(false), ToggleAdviceLink, ToggleAutoMatch, OpenCancanLocalDuel)
		{
			TrainBag = OpenBagTraining,
			Bounds = fwi77cqedO(new Rectangle(0, 612, 959, 133)),
			Visible = false,
			AdviceModeChanged = () =>
			{
				ResetAdviceConsole();
				RefreshAiControls();
				RefreshBattleAdvice();
			}
		};

	private void RefreshAiControls()
	{
		_aiAssistantPanel.SetAutomation(_adviceLink.Enabled, _autoMatch != null);
		if (_workspaceButtons.TryGetValue("AI助手", out var button))
			button.Text = AssistantTabLabel("AI助手");
		rQSUAayTSL.CckDyTrlav();
	}

	private BattleAssistantPanel CreateBattleAssistant()
	{
		return new BattleAssistantPanel(SetStatus, gkk3YJs1oG, HqE3n3KuQJ, rjDaKCheOG, KUnn4ATKnb, GetMatchEvidence, SubmitManualEntry, GetEmergencyPets, SubmitManualSkill, w613GRvCGl, ORw7DfVFIY)
		{
			Bounds = fwi77cqedO(new Rectangle(0, 612, 959, 133)),
			Visible = false,
			AntiBanChanged = OnAntiBanChanged,
			BlockListAvoidanceChanged = OnBlockListAvoidanceChanged,
			CardProbeChanged = OnCardProbeChanged,
			DeathDedupChanged = qxhnd5CVFl,
			ElementManagementChanged = OnElementManagementChanged,
			GetCurrentTeam = GetAssistantTeam,
			GetPreparationStatus = GRP3I5aDva,
			MarkBarHeightChanged = uMvneftCi7,
			OpenAntiBan = KgZFzemYEN,
			OpenBlockList = xUB7BCq73m,
			OpenFeedback = Ed17j5B8Qg,
			ResistSwapRefreshChanged = N47nYOpN0A,
			StuckMonitorChanged = OnStuckMonitorChanged,
			SwapFixChanged = OnSwapFixChanged,
		};
	}

	private string? GetMatchEvidence()
	{
		return KZQteyapy2;
	}

	private TeamPet[]? GetAssistantTeam()
	{
		BattleWatcher battleWatcher = _battleWatcher;
		if (battleWatcher != null && battleWatcher.MyUin > 10000)
		{
			if (GetCurrentReplayAccount() == battleWatcher.MyUin && !C6SUb93R86() && !battleWatcher.ReplayActive)
			{
				return battleWatcher.MlpymVZu67L(battleWatcher.MyUin);
			}
		}
		return null;
	}

	private void OnBlockListAvoidanceChanged(bool enabled)
	{
		BattleWatcher battleWatcher = _battleWatcher;
		if (battleWatcher != null)
		{
			battleWatcher.Tap.fW4yXRuu5XY(enabled);
			cOu7ZsqKh7(enabled);
		}
	}

	private void OnStuckMonitorChanged(bool enabled)
	{
		MnZ3L5qfx8();
		SetStatus(enabled ? "卡秒检测已开启" : "卡秒检测已关闭");
	}

	private void OnCardProbeChanged(bool enabled)
	{
		BattleWatcher battleWatcher = _battleWatcher;
		if (battleWatcher != null)
		{
			battleWatcher.CardProbeEnabled = enabled;
		}
		SetStatus(enabled ? "卡模探针：已开启（只记录 0xB0003，不改包）" : "卡模探针：已关闭");
	}

	private void OnElementManagementChanged(bool enabled, bool lockLadder, bool applyImmediately)
	{
		ObserveUiTask(SetElementLadderAsync(enabled, lockLadder, applyImmediately));
	}

	private void OnAntiBanChanged(bool enabled)
	{
		if (!enabled)
		{
			W9MULQpDyu = GardenNavigationState.Idle;
		}
		SetStatus(enabled ? "防禁赛：已开启（打完天梯会问是否去宠物园）" : "防禁赛：已关闭");
	}

	private void OnSwapFixChanged(bool enabled)
	{
		BattleWatcher battleWatcher = _battleWatcher;
		if (battleWatcher != null)
		{
			battleWatcher.SwapFixEnabled = enabled;
		}
		SetStatus(enabled ? "卡模预案：已开启（出招前核对出战位）" : "卡模预案：已关闭");
	}
}
