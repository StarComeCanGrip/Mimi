using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Pet.Recovered;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed partial class BattleAssistantPanel
{
	private void CreateBloodlineSettings()
	{
		_bloodlineSettings = new BloodlineDisplaySettingsPanel(ApplicationStartup.GetConfig(), delegate
		{
			bool isStuckMonitor = ApplicationStartup.GetConfig().IsStuckMonitor;
			ThemedCheckBox themedCheckBox = _stuckMonitor;
			if (themedCheckBox != null && themedCheckBox.Checked != isStuckMonitor)
			{
				themedCheckBox.Checked = isStuckMonitor;
				StuckMonitorChanged?.Invoke(isStuckMonitor);
			}
			_refreshDisplay?.Invoke();
			Invalidate();
		}, _smallFont);
		base.Controls.Add(_bloodlineSettings);
		LayoutBloodlineSettings();
	}

	private void LayoutBloodlineSettings()
	{
		if (_bloodlineSettings != null)
		{
			_bloodlineSettings.ApplyDisplayScale(_uiScale);
			_bloodlineSettings.SetBounds(ScalePixels(_reportVisible ? 96 : 292), ScalePixels(21), ScalePixels((_reportVisible ? 662 : 466) - 20), ScalePixels(108));
		}
	}

	private void ShowBloodlineSettings(bool visible)
	{
		if (_bloodlineSettings != null)
		{
			_bloodlineSettings.Visible = visible;
			if (visible)
			{
				_bloodlineSettings.RefreshOptionChecks();
			}
		}
	}

	private void EditMarkOrder()
	{
		using BattleMarkOrderForm battleMarkOrderForm = new BattleMarkOrderForm(ApplicationStartup.GetConfig(), GetCurrentTeam);
		if (battleMarkOrderForm.ShowDialog(FindForm()) == DialogResult.OK)
		{
			AppConfig config = ApplicationStartup.GetConfig();
			if (config.BloodlineMarkDisplayOrder == null)
			{
				config.BloodlineMarkDisplayOrder = ApplicationStartup.GetConfig().MarkDisplayOrder?.Where(BattleMarkCatalog.IsBloodlineKey).ToList() ?? new List<string>();
			}
			ApplicationStartup.GetConfig().MarkDisplayOrder = battleMarkOrderForm.MarkOrder;
			ApplicationStartup.GetConfig().MarkGroupDisplayOrder = battleMarkOrderForm.GroupOrder;
			ApplicationStartup.GetConfig().MarkGroupVisibility = battleMarkOrderForm.GroupVisibility;
			ApplicationStartup.GetConfig().MimiCounterDisplayOrder = battleMarkOrderForm.CounterOrder;
			ApplicationStartup.GetConfig().BattleSummaryOrder = battleMarkOrderForm.SummaryOrder;
			ApplicationStartup.GetConfig().BattleSummaryVisibility = battleMarkOrderForm.SummaryVisibility;
			ApplicationStartup.GetConfig().Save();
			_bloodlineSettings?.RefreshOptionChecks();
			_refreshDisplay?.Invoke();
		}
	}

	private void CreateWindowToggles()
	{
		var config = ApplicationStartup.GetConfig();
		_overviewToggle = new ThemedCheckBox
		{
			Text = "本阵点兵",
			Left = 762,
			Top = 24,
			Width = 92,
			Height = 22,
			Font = _smallFont,
			Checked = config.IsDetectionFloating
		};
		_overviewToggle.CheckedChanged += delegate
		{
			if (!_syncingWindowToggles)
			{
				if (!_usingWindowSelection)
				{
					config.IsDetectionFloating = _overviewToggle.Checked;
					config.Save();
					_toggleOverview?.Invoke();
				}
				else
				{
					WindowSelectionChanged?.Invoke(_overviewToggle.Checked, _reportToggle?.Checked ?? false);
				}
			}
		};
		base.Controls.Add(_overviewToggle);
		_reportToggle = new ThemedCheckBox
		{
			Text = "战斗播报",
			Left = 858,
			Top = 24,
			Width = 80,
			Height = 22,
			Font = _smallFont,
			Checked = config.IsBroadcastExpanded
		};
		_reportToggle.CheckedChanged += delegate
		{
			if (!_syncingWindowToggles)
			{
				if (!_usingWindowSelection)
				{
					_toggleReport?.Invoke(_reportToggle.Checked);
				}
				else
				{
					WindowSelectionChanged?.Invoke(_overviewToggle?.Checked ?? false, _reportToggle.Checked);
				}
			}
		};
		base.Controls.Add(_reportToggle);
	}

	internal void SyncWindowToggles(bool useWindowSelection, bool overviewChecked, bool reportChecked)
	{
		_usingWindowSelection = useWindowSelection;
		_syncingWindowToggles = true;
		try
		{
			if (_overviewToggle != null)
			{
				_overviewToggle.Checked = overviewChecked;
			}
			if (_reportToggle != null)
			{
				_reportToggle.Checked = reportChecked;
			}
		}
		finally
		{
			_syncingWindowToggles = false;
		}
	}

	internal void SetWindowsMerged(bool merged)
	{
		if (_overviewToggle != null)
		{
			_overviewToggle.Enabled = !merged;
		}
		if (_reportToggle != null)
		{
			_reportToggle.Enabled = !merged;
		}
	}

	public void SetReportChecked(bool isChecked)
	{
		if (_reportToggle == null || _reportToggle.Checked == isChecked || _usingWindowSelection)
		{
			return;
		}
		_syncingWindowToggles = true;
		try
		{
			_reportToggle.Checked = isChecked;
		}
		finally
		{
			_syncingWindowToggles = false;
		}
	}
}
