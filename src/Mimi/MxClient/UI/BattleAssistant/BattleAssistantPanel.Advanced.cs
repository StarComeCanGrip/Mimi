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
	private void CreateAdvancedControls()
	{
		var config = ApplicationStartup.GetConfig();
		ThemedCheckBox AddProtectionToggle(string text, int left, int top, int width, Func<bool> get, Action<bool> set,
			string? enabledMessage, string? disabledMessage, string? tip)
		{
			var toggle = new ThemedCheckBox { Text = text, Left = left, Top = top, Width = width, Height = 22, Font = _smallFont, Checked = get() };
			toggle.CheckedChanged += (_, _) =>
			{
				if (toggle.Checked == get()) return;
				set(toggle.Checked);
				config.Save();
				var message = toggle.Checked ? enabledMessage : disabledMessage;
				if (message != null) _setStatus?.Invoke(message);
				_refreshDisplay?.Invoke();
			};
			if (tip != null) _toolTip.SetToolTip(toggle, tip);
			_advancedControls.Add(toggle);
			Controls.Add(toggle);
			return toggle;
		}

		_stuckMonitor = AddProtectionToggle("卡秒监测", 100, 20, 96, () => config.IsStuckMonitor, delegate(bool v)
		{
			config.IsStuckMonitor = v;
			_bloodlineSettings?.RefreshOptionChecks();
			StuckMonitorChanged?.Invoke(v);
		}, "卡秒监测：已开启（每回合独立计时，结算后判定，只提醒）", "卡秒监测：已关闭", "每回合独立计时：结算后超过 9 秒才计一次，只提醒，不脱战");
		_matchGuard = AddProtectionToggle("卡匹配监测", 100, 48, 96, () => config.IsMatchGuard, delegate(bool v)
		{
			config.IsMatchGuard = v;
		}, "卡匹配监测：已开启（等待回执时记录时长）", "卡匹配监测：已关闭", "匹配或开战请求发出 5 秒后还没有有效回执，记录等待时长并继续匹配");
		_cardProbe = AddProtectionToggle("卡模探针", 100, 76, 96, () => config.IsCardModelProbe, delegate(bool v)
		{
			config.IsCardModelProbe = v;
			CardProbeChanged?.Invoke(v);
		}, "卡模探针：已开启（只记录 0xB0003，不改包）", "卡模探针：已关闭", "只记录 Flash 发出的 0xB0003 位置和技能，不改包");
		AddProtectionToggle("防禁赛", 100, 104, 96, () => config.AntiBanAfterLadder, delegate(bool v)
		{
			config.AntiBanAfterLadder = v;
			AntiBanChanged?.Invoke(v);
		}, "防禁赛：已开启（打完天梯会问是否去宠物园打野怪）", "防禁赛：已关闭", "打完天梯弹窗询问：要不要去宠物园打一只野怪再匹配，打完自动回大剧院");
		AddProtectionToggle("卡模预案", 200, 20, 90, () => config.IsSwapFix, delegate(bool v)
		{
			config.IsSwapFix = v;
			SwapFixChanged?.Invoke(v);
		}, "卡模预案：已开启（换宠后画面卡住时，出招自动对准实际出战精灵）", "卡模预案：已关闭", "换宠卡模预案：发招前先核对出战位，位置/技能/目标不对就地改正（明曦同款）");
		AddProtectionToggle("防卡换刷", 200, 48, 90, () => config.ResistSwapRefresh, delegate(bool v)
		{
			config.ResistSwapRefresh = v;
			ResistSwapRefreshChanged?.Invoke(v);
		}, "防卡换刷：已开启（换宠刷新被卡时，回合结束帧最多延后 3 秒再交给游戏）", "防卡换刷：已关闭", "换宠刷新被卡时，回合结束帧最多延后 3 秒再交给游戏；只延迟入站，不发包");
		AddProtectionToggle("阵亡去重", 200, 76, 90, () => config.IsDedupDeath, delegate(bool v)
		{
			config.IsDedupDeath = v;
			DeathDedupChanged?.Invoke(v);
		}, "阵亡去重：已开启（同一只宠阵亡后，同回合重复的伤害记录不再写血）", "阵亡去重：已关闭", "同一回合里同一只宠已经 0 血后，后面重复的伤害记录不再写血、不再触发阵亡规则；回血不受影响");
		AddProtectionToggle("黑名单避让", 300, 20, 104, () => config.RejectStallChallenges, delegate(bool v)
		{
			config.RejectStallChallenges = v;
			BlockListAvoidanceChanged?.Invoke(v);
		}, null, null, null);
		OutlinedActionButton outlinedActionButton = new OutlinedActionButton
		{
			Text = "举报反馈",
			Left = 524,
			Top = 94,
			Width = 96,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand
		};
		outlinedActionButton.Click += delegate
		{
			OpenFeedback?.Invoke();
		};
		_toolTip.SetToolTip(outlinedActionButton, "举报卡秒或查看卡加载证据");
		_advancedControls.Add(outlinedActionButton);
		base.Controls.Add(outlinedActionButton);
		OutlinedActionButton outlinedActionButton2 = new OutlinedActionButton
		{
			Text = "屏蔽名单",
			Left = 418,
			Top = 94,
			Width = 96,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand
		};
		outlinedActionButton2.Click += delegate
		{
			OpenBlockList?.Invoke();
		};
		_toolTip.SetToolTip(outlinedActionButton2, "查看当前同步的共享屏蔽名单");
		_advancedControls.Add(outlinedActionButton2);
		base.Controls.Add(outlinedActionButton2);
		OutlinedActionButton outlinedActionButton3 = new OutlinedActionButton
		{
			Text = "复制卡匹配证据",
			Left = 618,
			Top = 48,
			Width = 150,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand
		};
		outlinedActionButton3.Click += delegate
		{
			object obj = _getMatchEvidence?.Invoke();
			string text = (string)obj;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					Clipboard.SetText(text);
					_setStatus?.Invoke("卡匹配证据已复制");
					return;
				}
				catch
				{
					_setStatus?.Invoke("复制失败");
					return;
				}
			}
			_setStatus?.Invoke("暂无卡匹配证据");
		};
		OutlinedActionButton outlinedActionButton4 = new OutlinedActionButton
		{
			Text = "防禁赛",
			Left = 774,
			Top = 48,
			Width = 112,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand
		};
		outlinedActionButton4.Click += delegate
		{
			OpenAntiBan?.Invoke();
		};
		_toolTip.SetToolTip(outlinedActionButton4, "跳到宠物园打一只野怪，打完自动回原场景（天梯后防禁赛用）");
		_emergencyPets = new ComboBox
		{
			Left = 300,
			Top = 20,
			Width = 130,
			Height = 22,
			Font = _smallFont,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_emergencySkills = new ComboBox
		{
			Left = 436,
			Top = 20,
			Width = 160,
			Height = 22,
			Font = _smallFont,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_emergencyPets.SelectedIndexChanged += delegate
		{
			RefreshEmergencySkills();
		};
		_manualOnlyButton = new OutlinedActionButton
		{
			Text = "仅手动执行",
			Left = 696,
			Top = 20,
			Width = 100,
			Height = 22,
			Font = _smallFont,
			Enabled = false
		};
		OutlinedActionButton outlinedActionButton5 = new OutlinedActionButton
		{
			Text = "立即执行",
			Left = 300,
			Top = 48,
			Width = 100,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand,
			Enabled = (_useEmergencySkill != null)
		};
		outlinedActionButton5.Click += delegate
		{
			if (_emergencyPets?.SelectedItem is EmergencyPetOption emergencyPetOption && _emergencySkills?.SelectedItem is EmergencySkillOption emergencySkillOption)
			{
				_useEmergencySkill?.Invoke(emergencyPetOption.qWvxCORXH4(), emergencySkillOption.Id);
			}
			else
			{
				_setStatus?.Invoke("应急操作：先选宠物和技能");
			}
		};
		OutlinedActionButton outlinedActionButton6 = new OutlinedActionButton
		{
			Text = "强进对局",
			Left = 406,
			Top = 48,
			Width = 100,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand,
			Enabled = (_enterBattle != null)
		};
		outlinedActionButton6.Click += delegate
		{
			_enterBattle?.Invoke();
		};
		OutlinedActionButton outlinedActionButton7 = new OutlinedActionButton
		{
			Text = "免删库技能统计",
			Left = 418,
			Top = 20,
			Width = 136,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand,
			Enabled = (_showSkillStatistics != null)
		};
		outlinedActionButton7.Click += delegate
		{
			_showSkillStatistics?.Invoke();
		};
		OutlinedActionButton outlinedActionButton8 = new OutlinedActionButton
		{
			Text = "必中／非必中技能统计",
			Left = 564,
			Top = 20,
			Width = 146,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand
		};
		outlinedActionButton8.Click += delegate
		{
			using SkillAccuracyStatisticsForm skillAccuracyStatisticsForm = new SkillAccuracyStatisticsForm();
			skillAccuracyStatisticsForm.ShowDialog(FindForm());
		};
		Control[] array = new Control[7] { outlinedActionButton3, outlinedActionButton4, _emergencyPets, _emergencySkills, outlinedActionButton5, _manualOnlyButton, outlinedActionButton6 };
		Control[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].Visible = false;
		}
		base.Controls.AddRange(array);
		_advancedControls.AddRange(new ReadOnlyArrayAdapter<Control>(new Control[2] { outlinedActionButton7, outlinedActionButton8 }));
		base.Controls.AddRange(new Control[2] { outlinedActionButton7, outlinedActionButton8 });
		CreatePreparationCheck();
		CreateElementControls();
	}

	private void CreatePreparationCheck()
	{
		var config = ApplicationStartup.GetConfig();
		var checkPreparation = new ThemedCheckBox
		{
			Text = "微操检查",
			Left = 632,
			Top = 94,
			Width = 84,
			Height = 22,
			Font = _smallFont,
			Checked = config.MicroPreparationCheck
		};
		var preparationResult = new Label
		{
			Left = 720,
			Top = 94,
			Width = 228,
			Height = 22,
			Font = _smallFont,
			TextAlign = ContentAlignment.MiddleLeft,
			AutoEllipsis = true,
			Visible = false
		};
		_preparationResult = preparationResult;
		_toolTip.SetToolTip(checkPreparation, "只读最近一次背包快照，核对阵容、技能和剩余 PP。将鼠标移到结果上查看详情。");
		checkPreparation.CheckedChanged += delegate
		{
			config.MicroPreparationCheck = checkPreparation.Checked;
			config.Save();
			preparationResult.Visible = checkPreparation.Checked && _selectedTab == 1;
		};
		preparationResult.VisibleChanged += delegate
		{
			RefreshPreparationStatus();
		};
		_advancedControls.Add(checkPreparation);
		base.Controls.AddRange(new Control[2] { checkPreparation, preparationResult });
	}

	internal void RefreshPreparationStatus()
	{
		Label label = _preparationResult;
		if (label == null || !label.Visible)
		{
			return;
		}
		Func<(string, string)> m0fcV5MVQD = GetPreparationStatus;
		if (m0fcV5MVQD != null)
		{
			var (text, text2) = m0fcV5MVQD();
			if (label.Text != text)
			{
				label.Text = text;
			}
			if (_toolTip.GetToolTip(label) != text2)
			{
				_toolTip.SetToolTip(label, text2);
			}
		}
	}

	private void CreateElementControls()
	{
		var config = ApplicationStartup.GetConfig();
		Label label = new Label
		{
			Text = "系别模式",
			Left = 418,
			Top = 56,
			Width = 64,
			Height = 22,
			Font = _smallFont,
			TextAlign = ContentAlignment.MiddleLeft
		};
		var lockLadder = new ThemedCheckBox
		{
			Text = "锁定天梯",
			Left = 484,
			Top = 56,
			Width = 82,
			Height = 22,
			Font = _smallFont,
			Checked = (!config.ElementAutoManagement && config.LockLadderInElementMode)
		};
		_ladderLockToggle = lockLadder;
		lockLadder.CheckedChanged += delegate
		{
			if (!_syncingLadderLock)
			{
				ElementManagementChanged?.Invoke(config.ElementAutoManagement, lockLadder.Checked, arg3: false);
			}
		};
		ThemedRadioButton themedRadioButton = new ThemedRadioButton
		{
			Text = "自动管理",
			Left = 568,
			Top = 56,
			Width = 84,
			Height = 22,
			Font = _smallFont,
			FiGSSAGpFi = "ElementLadder",
			Checked = config.ElementAutoManagement
		};
		ThemedRadioButton themedRadioButton2 = new ThemedRadioButton
		{
			Text = "手动管理",
			Left = 654,
			Top = 56,
			Width = 84,
			Height = 22,
			Font = _smallFont,
			FiGSSAGpFi = "ElementLadder",
			Checked = !config.ElementAutoManagement
		};
		themedRadioButton.Click += delegate
		{
			ElementManagementChanged?.Invoke(arg1: true, lockLadder.Checked, arg3: true);
		};
		themedRadioButton2.Click += delegate
		{
			ElementManagementChanged?.Invoke(arg1: false, lockLadder.Checked, arg3: false);
		};
		_toolTip.SetToolTip(lockLadder, "拦住新的普通天梯匹配，系别匹配照常。");
		_toolTip.SetToolTip(themedRadioButton, "按服务器返回的系别阵容自动锁定或解除普通天梯。");
		_toolTip.SetToolTip(themedRadioButton2, "保留当前锁定状态，由你决定何时锁定或解除。");
		Control[] array = new Control[4] { label, lockLadder, themedRadioButton, themedRadioButton2 };
		_advancedControls.AddRange(array);
		base.Controls.AddRange(array);
	}

	internal void SetLadderLockChecked(bool isChecked)
	{
		if (_ladderLockToggle == null)
		{
			return;
		}
		_syncingLadderLock = true;
		try
		{
			_ladderLockToggle.Checked = isChecked;
		}
		finally
		{
			_syncingLadderLock = false;
		}
	}

	private void RefreshEmergencySkills()
	{
		if (_emergencySkills == null)
		{
			return;
		}
		_emergencySkills.Items.Clear();
		if (_emergencyPets?.SelectedItem is EmergencyPetOption emergencyPetOption)
		{
			foreach (EmergencySkillOption item in emergencyPetOption.QH4xNibRQg())
			{
				_emergencySkills.Items.Add(item);
			}
		}
		if (_emergencySkills.Items.Count > 0)
		{
			_emergencySkills.SelectedIndex = 0;
		}
	}

	private void RefreshEmergencyPets()
	{
		if (_emergencyPets == null)
		{
			return;
		}
		int num = (_emergencyPets.SelectedItem as EmergencyPetOption)?.qWvxCORXH4() ?? 0;
		_emergencyPets.Items.Clear();
		IReadOnlyList<EmergencyPetOption> readOnlyList = _getEmergencyPets?.Invoke();
		if (readOnlyList != null)
		{
			foreach (EmergencyPetOption item in readOnlyList)
			{
				_emergencyPets.Items.Add(item);
			}
		}
		if (_emergencyPets.Items.Count > 0)
		{
			int selectedIndex = 0;
			for (int i = 0; i < _emergencyPets.Items.Count; i++)
			{
				if (_emergencyPets.Items[i] is EmergencyPetOption emergencyPetOption && emergencyPetOption.qWvxCORXH4() == num)
				{
					selectedIndex = i;
					break;
				}
			}
			_emergencyPets.SelectedIndex = selectedIndex;
		}
		RefreshEmergencySkills();
	}
}
