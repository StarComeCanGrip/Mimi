using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.Core.Pet.Recovered;
using MxClient.Core.Sniff;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private Button? _emergencyButton;
	private EmergencyActionsForm? _emergencyForm;
	private int _panelGeneration = int.MinValue;
	private bool _panelInBattle;
	private long _lastEmergencyPopup;
	private string? _emergencyStatus;
	private long _statusExpiresAt;
	private int _statusGeneration;
	private uint _statusRound;

	private bool CanUseEmergencyPanel() =>
		_battleWatcher is { InBattle: true, CurrentBattleByRoutine: false } && !IsRoutineRunning() && !C6SUb93R86();

	private bool CanEnterManually() => _battleWatcher is
		{ InBattle: false, CanInject: true, RoutineBattleLease: false, ReplayActive: false } &&
		!IsRoutineRunning() && !C6SUb93R86();

	private bool CanSwitchManually(BattleWatcher watcher, BattleSnapshot snapshot) =>
		watcher.InBattle && snapshot.InBattle && watcher.CanInject && !IsRoutineRunning() &&
		!watcher.CurrentBattleByRoutine && !watcher.RoutineBattleLease && !C6SUb93R86() &&
		!watcher.ReplayActive && snapshot.State.MyActiveIndex is >= 1 and <= 6 && snapshot.State.Bar.CanChangeSpirit &&
		(snapshot.State.MyActive is not { Died: true } || snapshot.Phase == DecisionPhase.Ready);

	private static IReadOnlyList<EmergencyPetOption> BuildEmergencyPets(BattleState state, CombatCatalog? catalog) =>
		state.MySpirits.Select(pet => new EmergencyPetOption(pet.Index,
			catalog?.Spirit(pet.Id)?.Name ?? pet.Id.ToString(),
			pet.SkillIds.Select(id => new EmergencySkillOption(id, catalog?.Skill(id)?.Name ?? "")).ToArray())).ToArray();

	private IReadOnlyList<EmergencyPetOption> GetEmergencyPets() =>
		_battleWatcher is { } watcher
			? BuildEmergencyPets(watcher.Snapshot?.State ?? watcher.Model.State, watcher.Catalog)
			: Array.Empty<EmergencyPetOption>();

	private (IReadOnlyList<EmergencyPetOption> Pets, int Active, IReadOnlySet<int> Dead, bool CanSwitch) GetPanelState()
	{
		var watcher = _battleWatcher;
		if (watcher?.Snapshot is not { } snapshot) return (Array.Empty<EmergencyPetOption>(), 0, new HashSet<int>(), false);
		var state = snapshot.State;
		var dead = state.MySpirits.Where(pet => pet.Died || pet.Hp == 0).Select(pet => pet.Index).ToHashSet();
		return (BuildEmergencyPets(state, watcher.Catalog), state.MyActiveIndex, dead, CanSwitchManually(watcher, snapshot));
	}

	private void OnEmergencyDetected(string reason)
	{
		if (IsDisposed) return;
		SetStatus($"应急操作：检测到 {reason}，已弹出应急面板");
		long now = Environment.TickCount64;
		if (now - _lastEmergencyPopup < 8000) return;
		_lastEmergencyPopup = now;
		ShowEmergencyPanel(reason);
	}

	private void UpdateEmergencyButton()
	{
		ExpireEmergencyStatus();
		if (rQSUAayTSL == null || MwcUZEOeLN || IsDisposed) return;
		ProcessReservedAction();

		if (!CanUseEmergencyPanel())
		{
			if (_emergencyButton is not { Visible: true }) return;
			_emergencyButton.Hide();
			if (_battleWatcher?.InBattle != true) _emergencyForm?.Hide();
			return;
		}
		if (_emergencyButton == null)
		{
			_emergencyButton = new Button
			{
				Text = "应急",
				FlatStyle = FlatStyle.Flat,
				Cursor = Cursors.Hand,
				BackColor = Color.FromArgb(200, 90, 0),
				ForeColor = Color.White,
				Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold),
				TabStop = false
			};
			_emergencyButton.FlatAppearance.BorderSize = 0;
			_emergencyButton.Click += (_, _) => ShowEmergencyPanel(null);
			ThemedToolTips.pIXDsYlKFw(new ToolTip()).SetToolTip(_emergencyButton, "应急操作：补出招、换宠、强进对局");
			rQSUAayTSL.Controls.Add(_emergencyButton);
		}
		var bounds = fwi77cqedO(ClientControlLayoutDefaults.khLyHYsv89Z);
		int width = (int)Math.Round(52f * n8MUvkLxHJ);
		int height = (int)Math.Round(26f * n8MUvkLxHJ);
		int margin = (int)Math.Round(8f * n8MUvkLxHJ);
		_emergencyButton.SetBounds(bounds.Left + margin, bounds.Bottom - height - margin, width, height);
		_emergencyButton.Show();
		_emergencyButton.BringToFront();
	}

	private void ShowEmergencyPanel(string? reason)
	{
		if (IsDisposed) return;
		_emergencyForm ??= new EmergencyActionsForm(GetPanelState, SubmitManualSkill, SubmitManualSwitch,
			SubmitManualEntry, (actor, skill) => ReserveManualAction(actor, skill, 0),
			(actor, target) => ReserveManualAction(actor, 0, target), () => FinishManualReservation("已取消预约"));

		var anchor = _emergencyButton is { Visible: true } button
			? button.PointToScreen(Point.Empty) : new Point(rN8ZeMInl1().Left + 8, rN8ZeMInl1().Bottom - 8);
		_panelGeneration = _battleWatcher?.Snapshot?.BroadcastGeneration ?? int.MinValue;
		_panelInBattle = _battleWatcher?.InBattle == true;
		_emergencyForm.SetBattleState(_panelInBattle, CanEnterManually());
		_emergencyForm.RefreshOptions(resetSelection: true);
		_emergencyForm.ShowAt(anchor, this, reason);
		if (_manualReservation is { } pending) _emergencyForm.ShowStatus(pending.Description);
		else _emergencyForm.ResetReservation();
	}

	private void UpdateEmergencyPanel(BattleSnapshot snapshot)
	{
		ExpireEmergencyStatus(snapshot);
		if (_manualReservation != null) ProcessReservedAction();
		if (_emergencyForm is not { Visible: true, IsDisposed: false } panel) return;
		if (_panelInBattle && !snapshot.InBattle)
		{
			panel.Hide();
			_panelInBattle = false;
			return;
		}
		_panelInBattle = snapshot.InBattle;
		bool changed = _panelGeneration != snapshot.BroadcastGeneration;
		_panelGeneration = snapshot.BroadcastGeneration;
		panel.SetBattleState(snapshot.InBattle, CanEnterManually());
		panel.RefreshOptions(resetSelection: changed);
	}

	private void ClearLocalLoadingIndicator()
	{
		string message = _gameFlashHost == null || !_gameFlashHost.EdH4C2Oew8() ? "游戏画面尚未就绪。"
			: !_gameFlashHost.mfx4cwGEut() ? "当前游戏资源暂不支持清圈，请更新客户端后重试。"
			: "已执行清除本地加载圈，正在等待的请求仍由游戏处理。";
		SetStatus(message);
		_emergencyForm?.ShowStatus(message);
	}

	private void TrackEmergencyStatus(string message)
	{
		_emergencyStatus = message.StartsWith("应急操作：", StringComparison.Ordinal) ||
			message.StartsWith("应急换宠：", StringComparison.Ordinal) ? message : null;
		if (_emergencyStatus == null) return;
		var snapshot = _battleWatcher?.Snapshot;
		_statusExpiresAt = Environment.TickCount64 + 8000;
		_statusGeneration = snapshot?.BroadcastGeneration ?? int.MinValue;
		_statusRound = snapshot?.State.Round ?? 0;
	}

	private void ExpireEmergencyStatus(BattleSnapshot? snapshot = null)
	{
		if (_emergencyStatus == null || MUTtIrGNqQ != _emergencyStatus) return;
		bool expired = snapshot != null && (snapshot.BroadcastGeneration != _statusGeneration ||
			snapshot.State.Round > _statusRound || snapshot.State.Finished != 0);
		if (expired || Environment.TickCount64 >= _statusExpiresAt)
		{
			_emergencyStatus = null;
			SetStatus("");
		}
	}
}
