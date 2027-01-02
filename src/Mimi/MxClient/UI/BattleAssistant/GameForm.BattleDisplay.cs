using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Data;
using MxClient.Core.Diagnostics;
using MxClient.Core.Pet;
using MxClient.Core.Pet.Recovered;
using MxClient.Core.Resources;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.BattleAssistant;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;
using MxClient.Core.Net;
using MxClient.Core.Diag;
using MxClient.Core.Server;
using MxClient.Core.Media;
using MxClient.Core.Behavior;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private AdviceSession? _adviceSession;
	private AdviceConsole? _adviceConsole;
	private DateTime? _adviceBattleStart;
	private ZeroSearch? _winEstimator;

	private void EndAdviceBattle()
	{
		_adviceSession?.Dispose();
		_adviceSession = null;
		_winEstimator = null;
		_adviceBattleStart = null;
	}

	private void ResetAdviceConsole()
	{
		StopAdviceLink("推荐模式已切换，联动停止");
		_shownAdvice = null;
		EndAdviceBattle();
		_adviceConsole?.Dispose();
		_adviceConsole = null;
		if (!ApplicationStartup.GetConfig().UseCodexAdvice) return;
		_adviceConsole = new AdviceConsole(() =>
		{
			try { BeginInvoke(() => SetStatus("推荐窗口无法打开，技能上方仍显示建议")); }
			catch (InvalidOperationException) { }
		});
	}

	private void RefreshBattleAdvice()
	{
		if (!IsDisposed && !Disposing && !SnapshotMode && _lastBattleSnapshot != null && _battleRefreshPump?.HasPending != true)
			UpdateFrostSwordSkillOverlay(_lastBattleSnapshot);
	}

	private BattleAdvice? GetBattleAdvice(BattleSnapshot snapshot, AppConfig config)
	{
		if (!config.ShowBattleAdvice)
		{
			_adviceSession?.Update(null);
			return null;
		}
		bool useModel = config.UseCodexAdvice && _battleWatcher is { InBattle: true, ReplayActive: false };
		if (!useModel) _adviceSession?.Update(null);
		if (!BattleAdvisor.CanPlan(snapshot) || snapshot.PreviewOnly && !useModel)
		{
			_adviceSession?.SuspendPresentation();
			return null;
		}
		var catalog = _battleWatcher?.Catalog;
		var forecast = BattleForecast.Build(snapshot.State, catalog);
		// Zero owns the entire decision, including replacement and preview.
		// A missing local suggestion also disables the session's timeout fallback.
		var local = useModel && config.AdviceProviders?.LocalZero == true
			? null : BattleAdvisor.Recommend(snapshot.State, catalog, forecast);
		if (!useModel) return _adviceLink.Linked ? null : local;
		_adviceBattleStart = snapshot.State.StartedAt;
		if (_adviceLink.Linked && snapshot.State.MyActive is { Died: true } && local is { Slot: < 0 } &&
			!snapshot.State.MySpirits.Any(pet => pet.Index != -local.Slot && BattleAdvisor.CanEnter(snapshot.State, pet)))
		{
			_adviceSession?.Pause();
			return snapshot.PreviewOnly ? null : local;
		}
		var providers = config.AdviceProviders!;
		_adviceSession ??= new AdviceSession(providers.DecideAsync, action => BeginInvoke(action), RefreshBattleAdvice,
			() => { SetStatus(providers.LocalSearch ? "本地推演不可用，请核对本回合建议" : "AI 调用失败，请核对本回合建议"); RefreshBattleAdvice(); },
			report: notice =>
			{
				if (notice.Kind == AdviceKind.Turn)
				{
					string mode = _autoMatch != null ? "AI挂机" : _adviceLink.Linked ? "AI联动" : "仅推荐";
					notice = notice with { Text = $"{mode}  ·  {notice.Text}" };
				}
				_adviceConsole?.Write(notice);
			}, plan: providers.LocalSearch ? null : providers.PlanAsync);
        var board = AdviceBoard.Capture(snapshot.State, catalog, local, forecast);
        if (providers.LocalSearch && catalog != null)
            board = board with { Simulation = new LocalBattleInput(snapshot.State, catalog)
                { DecisionOpenedAtMs = snapshot.DecisionOpenedAtMs } };
        return _adviceSession.UpdateForDisplay(board,
			snapshot.PreviewOnly, _adviceLink.Linked);
	}

	private void ApplyBattleSnapshot(BattleSnapshot snapshot)
	{
		using (_uiWorkMeter?.Measure(UiWorkKind.SnapshotApply) ?? default)
		{
			if (SnapshotMode || IsDisposed) return;
			_lastBattleSnapshot = snapshot;
			ReportReplacement(snapshot);
			if (snapshot.Phase == DecisionPhase.Loading) UpdateFrostSwordSkillOverlay(snapshot);
			if (_battleWatcher != null)
			{
				_battleWatcher.CardProbeEnabled = ApplicationStartup.GetConfig().IsCardModelProbe;
				_battleWatcher.SwapFixEnabled = ApplicationStartup.GetConfig().IsSwapFix;
				_battleWatcher.SetResistSwapRefresh(ApplicationStartup.GetConfig().ResistSwapRefresh);
				_battleWatcher.SetDeathDedup(ApplicationStartup.GetConfig().IsDedupDeath);
			}
			bool flag = EA7XGGDGjV.UWWHWIVeVbn((!snapshot.InBattle) ? 0 : (_battleWatcher?.BattleStartedAt ?? 0));
			if (snapshot.InBattle != REBw4ghyvM)
			{
				REBw4ghyvM = snapshot.InBattle;
				QVS7N7YVyg();
				if (TU0mqVXT13 > 1m)
				{
					FlashPlaybackResourceSession playback = _playbackResources;
					if (playback != null && playback.ROGgHmRlpN6())
					{
						decimal? savedSpeed = Fkhmjdk7Wg;
						decimal currentSpeed = W0mZMK27f6();
						if (savedSpeed != currentSpeed)
						{
							SetSpeed(TU0mqVXT13);
							QVS7N7YVyg();
						}
					}
				}
				MimiPresence.BeatNow();
				kxH7ssoiLG();
			}
			else if (flag)
			{
				kxH7ssoiLG();
			}
			if (snapshot.Phase != DecisionPhase.Loading) UpdateFrostSwordSkillOverlay(snapshot);
			try
			{
				UpdateBattleDisplay(snapshot);
				BhVqZpnFh5(snapshot);
				ju8V1DfFHE(snapshot);
			}
			catch (Exception ex)
			{
				_shownAdvice = null;
				_adviceSession?.Pause();
				StopAdviceLink("对战显示更新失败，联动停止");
				qtOILAAUid("battle-apply failed v=" + snapshot.Version + ": " + ex.Message);
			}
		}
	}

	private void OnBattlePresentationVisibilityChanged(object? sender, EventArgs args)
	{
		if (sender == BtFXmYRTvm && _lastBattleSnapshot != null) UpdateFrostSwordSkillOverlay(_lastBattleSnapshot);
	}

	private void UpdateFrostSwordSkillOverlay(BattleSnapshot snapshot)
	{
		_shownAdvice = null;
		if (IsDisposed || Disposing || SnapshotMode) return;
		try
		{
			var state = snapshot.State;
			var config = ApplicationStartup.GetConfig();
			System.Windows.Forms.Control? host = BtFXmYRTvm is { Visible: true, IsDisposed: false, Disposing: false }
				? BtFXmYRTvm : _gameFlashHost;
			bool showXiaoyu = BattleDisplayOptionCatalog.IsMarkEnabled(config, "xiaoyu");
			bool showEnergy = BattleDisplayOptionCatalog.IsMarkEnabled(config, "lingya");
			bool showDew = BattleDisplayOptionCatalog.IsMarkEnabled(config, "linglu");
			bool showSword = BattleDisplayOptionCatalog.IsMarkEnabled(config, "frost_sword");
			bool showDragon = BattleDisplayOptionCatalog.IsMarkEnabled(config, "frost_dragon");
			bool showMarks = LongjingSkillDisplay.ShowMarks(state, showEnergy, showDew) ||
				(showSword && (FrostSwordSkillDisplay.ShowMarks(state.MyActive) || FrostSwordSkillDisplay.ShowMarks(state.RivalActive))) ||
				(showDragon && (FrostDragonSkillDisplay.ShowMarks(state.MyActive) || FrostDragonSkillDisplay.ShowMarks(state.RivalActive))) ||
				(showXiaoyu && (XiaoyuSkillDisplay.ShowMarks(state.MyActive) || XiaoyuSkillDisplay.ShowMarks(state.RivalActive)));
			bool live = snapshot.InBattle && state.Finished == 0 && host is { IsDisposed: false, Disposing: false };
			ObserveAdviceLink(snapshot);
			_adviceGate.Observe(snapshot);
			if (_adviceBattleStart is { } start && (!snapshot.InBattle || state.Finished != 0 || state.StartedAt != start))
			{
				EndAdviceBattle();
				_adviceConsole?.Write("等待下一场对战", AdviceKind.End);
			}
			_adviceSession?.ObserveState(snapshot);
			if (!live && !snapshot.PreviewOnly) _adviceSession?.SuspendPresentation();
			var advice = snapshot.InBattle && state.Finished == 0 && (live || snapshot.PreviewOnly) ? GetBattleAdvice(snapshot, config) : null;
			_adviceGate.ObserveRecommendation(advice);
			if (live && !snapshot.PreviewOnly) _battleWatcher?.ShowDecision(snapshot, advice);
			BattleWinEstimate? winEstimate = null;
			if (live && config.ShowBattleAdvice && config.AdviceProviders?.LocalZero == true &&
				_battleWatcher is { InBattle: true, ReplayActive: false, Catalog: { } liveCatalog })
			{
				try { winEstimate = (_winEstimator ??= new ZeroSearch(liveCatalog)).EstimateLive(snapshot); }
				catch (Exception error) { qtOILAAUid("win estimate failed: " + error.Message); }
			}
			if (!live || (!showMarks && advice == null && winEstimate == null && (_frostSwordSkillOverlay == null || _frostSwordSkillOverlay.Host != host)))
			{
				_frostSwordSkillOverlay?.Dispose();
				_frostSwordSkillOverlay = null;
				return;
			}
			if (_frostSwordSkillOverlay is not { IsDisposed: false } || _frostSwordSkillOverlay.Host != host)
			{
				_frostSwordSkillOverlay?.Dispose();
				_frostSwordSkillOverlay = new MxClient.UI.Controls.BattleSkillEffectOverlay(host);
			}
			_frostSwordSkillOverlay.UpdatePresentation(state, showXiaoyu, showEnergy, showDew, showSword, showDragon, advice,
				config.ShowBattleAdvice ? _battleWatcher?.Catalog : null, winEstimate);
			if (advice != null && config.UseCodexAdvice)
			{
				_shownAdvice = (snapshot, advice);
				RecordAdviceAction(snapshot, advice, "shown");
				if (_adviceLink.Linked && (advice.FromCodex || _adviceSession?.WaitingForModel != true))
					QueueAdviceClick();
			}
		}
		catch (Exception ex)
		{
			StopAdviceLink("推荐显示异常，联动停止");
			_adviceSession?.Pause();
			_frostSwordSkillOverlay?.Dispose();
			_frostSwordSkillOverlay = null;
			qtOILAAUid("frost overlay failed: " + ex.Message);
		}
	}

	private void UpdateBattleDisplay(BattleSnapshot snapshot)
	{
		if (SnapshotMode || base.IsDisposed)
		{
			return;
		}
		var state = snapshot.State;
		var catalog = _battleWatcher?.Catalog;
		_rivalTurnDescription = RivalTurnDisplay.Format(state, catalog, snapshot.InBattle);
		_fieldDescription = CombatWeather.DescribeField(snapshot, catalog);
		foreach (SpiritState mySpirit in state.MySpirits)
		{
			PetSkillCacheLoader.y0uyoXIgdBn(mySpirit.Id, mySpirit.SkillIds);
		}
		List<SpiritState> displayedTeam = (_showOwnTeam ? state.MySpirits : state.RivalSpirits);
		if (TraceBattleUpdates)
		{
			long lagMs = Environment.TickCount64 - snapshot.CapturedAtMs;
			qtOILAAUid($"battle v={snapshot.Version} apply showMine={_showOwnTeam} spirits={displayedTeam.Count} round={state.Round} " +
				$"inBattle={snapshot.InBattle} lag={lagMs}ms pending={_battleRefreshPump?.Pending?.Version.ToString() ?? "-"} coalesced={_battleRefreshPump?.Coalesced ?? 0}");
			try
			{
				ClientTraceLogs.x4GgxA4HCIs(DateTime.Now.ToString("HH:mm:ss.fff") + $" apply v={snapshot.Version} round={state.Round} " + $"mine={snapshot.PpLine(mine: true)} rival={snapshot.PpLine(mine: false)} lag={lagMs}ms" + Environment.NewLine);
			}
			catch
			{
			}
		}
		iRGtaNYtB1 = !snapshot.InBattle;
		if (displayedTeam.Count == 0)
		{
			_petCardRenderer.Cards = null;
			_ownPetCards = null;
			atcURbyy7I = null;
			_myBattleReportSummary = (_rivalBattleReportSummary = "");
			_ownTimeWheel = (_rivalTimeWheel = null);
			_battleAssistantPanel.SetBattleInsight(BattleInsight.Empty);
		}
		else
		{
			var builder = new BattlePetCardBuilder(this, snapshot, catalog);
			_ownPetCards = builder.BuildCards(state.MySpirits, true, false);
			BattlePetCardViewModel[] rivalCards = null;
			if (!_showOwnTeam)
			{
				rivalCards = builder.BuildCards(state.RivalSpirits, false, false);
			}
			BattlePetCardViewModel myCard = _ownPetCards.FirstOrDefault((BattlePetCardViewModel c) => c.TeamIndex == state.MyActiveIndex);
			BattlePetCardViewModel rivalCard = (rivalCards ?? builder.BuildCards(state.RivalSpirits, false, true)).FirstOrDefault((BattlePetCardViewModel c) => c.TeamIndex == state.RivalActiveIndex);

			bool inBattle = snapshot.InBattle;
			var speeds = inBattle ? BattlePetSpeeds.FromBattle(state, catalog) : default;
			string mySpeed = inBattle ? "面板速度 " + (speeds.OwnPanel?.ToString() ?? "未读取") : "";
			string rivalSpeed = inBattle ? $"平速满速 {speeds.RivalNeutral?.ToString() ?? "—"} / 极限速度 {speeds.RivalMaximum?.ToString() ?? "—"}" : "";
			if (inBattle && state.MyActive is { Id: 3300, OwnPanelSpeed: > 0 } mine)
				mySpeed += " · 当前估速 " + BattlePetSpeeds.Effective(mine, mine.OwnPanelSpeed.Value);
			if (inBattle && state.RivalActive is { Id: 3300 } enemy && BattlePetSpeeds.Maximum(enemy, catalog) is int maximum)
				rivalSpeed += " · 当前满速估 " + BattlePetSpeeds.Effective(enemy, maximum);
			_myBattleReportSummary = FormatBattlePetSummary("我方", myCard, mySpeed);
			_rivalBattleReportSummary = FormatBattlePetSummary("对方", rivalCard, rivalSpeed);
            if(inBattle && state.RivalActive is {} activeRival)
                _rivalBattleReportSummary += "\n"+RivalPanelEvidence.Describe(activeRival,state.RivalEvidence,state.MyActive?.OwnStats==null);
			_ownTimeWheel = myCard?.TimeWheel;
			_rivalTimeWheel = rivalCard?.TimeWheel;
			_petCardRenderer.Cards = (_showOwnTeam ? _ownPetCards : rivalCards);
			esRVe0JQYt(snapshot, _ownPetCards, rivalCards);
			_battleAssistantPanel.SetBattleInsight(snapshot.Insight);
			int guardian = (_showOwnTeam ? state.MyGuardian : state.RivalGuardian);
			if (state.StartedAt != default(DateTime) && state.StartedAt != _lastDisplayedBattleStart)
			{
				_lastDisplayedBattleStart = state.StartedAt;
				SetStatus("开战[" + state.StartedAt.ToString("HH:mm:ss") + "]");
			}
			atcURbyy7I = new BattleWatcherDisplayState
			{
				E4pyn9Z5yli = FormatBattlePlayerName(snapshot),
				eZmyn2uNOJW = "暴击比=" + state.MyCrits + ":" + state.RivalCrits,
				JElynNJtvAa = ((guardian > 0) ? ("守护兽:+" + guardian) : "")
			};
		}
		uMvneftCi7();
		UpdateEmergencyPanel(snapshot);
		BattleReportForm report = _embeddedReport ?? _battleReportWindow;
		if (report != null && !report.IsDisposed && report.Visible)
		{
			report.AIMLj5Y8HI(_myBattleReportSummary, _rivalBattleReportSummary, _ownTimeWheel, _rivalTimeWheel);
			report.mBLLTaYEck(snapshot);
		}
		CriIpDarV9(snapshot);
		UFH380QoSw(snapshot);
		t4paudd93E();
		_displayedSnapshotVersion = snapshot.Version;
	}
}
