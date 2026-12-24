using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Controls;

namespace MxClient.UI.Recovered;

internal sealed class BattleSimulationPanel : ScalableFeaturePanel
{

	private readonly ThemedCheckBox db9FakSIpF;

	private readonly ThemedCheckBox lyMF34KqKY;

	private readonly ThemedCheckBox SNBFVIhc0g;

	private readonly ThemedCheckBox HRcFlbkdrb;

	private readonly NumericUpDown LlTFI9Pj8c;

	[CompilerGenerated]
	private Action? VTKFWE7HYi;

	[CompilerGenerated]
	private Action<uint>? p53FqSp309;

	public event Action? ReturnToSceneRequested;

	public event Action? OnlineTimeCalibrationRequested;

	public event Action? DisconnectRequested;



	[CompilerGenerated]
	private Action<bool>? fPeFm0oHrW;

	[CompilerGenerated]
	private Action<bool>? BurFtlmHej;

	[CompilerGenerated]
	private Action<bool>? MjSFwpsdOp;

	[CompilerGenerated]
	private Action<int>? v10FXSDiRF;

	[CompilerGenerated]
	private Action<bool>? ih0FR2go5E;

	private int HgUFQGjDWY;

	private bool rxuFNQgrCS;

	[SpecialName]
	[CompilerGenerated]
	public void HvaikD0w7o(Action? P_0)
	{
		Action action = VTKFWE7HYi;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref VTKFWE7HYi, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void BP0ipi651a(Action? P_0)
	{
		Action action = VTKFWE7HYi;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref VTKFWE7HYi, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void xWhiTr0cLt(Action<uint>? P_0)
	{
		Action<uint> action = p53FqSp309;
		Action<uint> action2;
		do
		{
			action2 = action;
			Action<uint> value = (Action<uint>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref p53FqSp309, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void qmdiAYFShA(Action<uint>? P_0)
	{
		Action<uint> action = p53FqSp309;
		Action<uint> action2;
		do
		{
			action2 = action;
			Action<uint> value = (Action<uint>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref p53FqSp309, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void RYnFSY9sb2(Action<bool>? P_0)
	{
		Action<bool> action = fPeFm0oHrW;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref fPeFm0oHrW, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void YM7FxfmU6T(Action<bool>? P_0)
	{
		Action<bool> action = fPeFm0oHrW;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref fPeFm0oHrW, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void lk3Fr04uA4(Action<bool>? P_0)
	{
		Action<bool> action = BurFtlmHej;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref BurFtlmHej, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void NW4F5cdZBX(Action<bool>? P_0)
	{
		Action<bool> action = BurFtlmHej;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref BurFtlmHej, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void XDRF841TxH(Action<bool>? P_0)
	{
		Action<bool> action = MjSFwpsdOp;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref MjSFwpsdOp, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void WWuFOekZXh(Action<bool>? P_0)
	{
		Action<bool> action = MjSFwpsdOp;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref MjSFwpsdOp, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void jnEF4vsNEs(Action<int>? P_0)
	{
		Action<int> action = v10FXSDiRF;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref v10FXSDiRF, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void MypFevIfZO(Action<int>? P_0)
	{
		Action<int> action = v10FXSDiRF;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref v10FXSDiRF, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void JLPFFETxlK(Action<bool>? P_0)
	{
		Action<bool> action = ih0FR2go5E;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref ih0FR2go5E, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void uI9F7WQEbd(Action<bool>? P_0)
	{
		Action<bool> action = ih0FR2go5E;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref ih0FR2go5E, value, action2);
		}
		while ((object)action != action2);
	}

	public BattleSimulationPanel(Action<string>? status, bool P_1, int P_2 = 0, bool P_3 = false, bool P_4 = false)
		: base(status)
	{
		gmvyHqreSFH(6, 78, "模拟对战");
		(int, string) value = default((int, string));
		SNBFVIhc0g = NkMyHBaHgte("勾选启用", 12, 30, 68, P_4: false, delegate
		{
			sF0iWvyALC();
		}, "启用后前往天空城，手动点击小火龙发起所填 BOSS 的对战。");
		LlTFI9Pj8c = new NumericUpDown
		{
			Minimum = 1m,
			Maximum = 999999m,
			Value = 117000m,
			Font = q3SyHR9l8vm,
			AccessibleName = "BOSS 编号"
		};
		LlTFI9Pj8c.SetBounds(12, 65, 66, 22);
		oX4yHQyw1ki.SetToolTip(LlTFI9Pj8c, "BOSS 编号，可直接输入");
		LlTFI9Pj8c.ValueChanged += delegate
		{
			if (SNBFVIhc0g.Checked)
			{
				sF0iWvyALC();
			}
		};
		base.Controls.Add(LlTFI9Pj8c);
		qx8yHZetLKV("天空城Go", 12, 100, 66, delegate
		{
			VTKFWE7HYi?.Invoke();
		}, "跳到天空城（场景 20）");
		gmvyHqreSFH(90, 270, "动画屏蔽");
		string[,] array = new string[3, 3]
		{
			{ "经验增加", "好友申请", "暴击特效" },
			{ "天赋改造", "强化升降", "阻止定格" },
			{ "人物交互", "天梯奖励", "" }
		};
		int[] array2 = new int[3] { 30, 65, 100 };
		HgUFQGjDWY = P_2;
		Dictionary<string, (int, string)> dictionary = new Dictionary<string, (int, string)>
		{
			["经验增加"] = (1, "屏蔽经验升级通知（保留计数助手的原始数据）"),
			["暴击特效"] = (8, "隐藏游戏内暴击特效，伤害与播报仍按实际结算"),
			["强化升降"] = (16, "隐藏游戏内出招造成的强化升降表现，计数助手仍按实际结算"),
			["天赋改造"] = (2, "不弹天赋改造的动画（只改交给游戏的下行包）"),
			["人物交互"] = (4, "场景里看不到别的玩家（进出、走动都不显示），只剩自己；不影响对战邀请")
		};
		for (int num = 0; num < 3; num++)
		{
			for (int num2 = 0; num2 < 3; num2++)
			{
				string text = array[num, num2];
				if (text.Length != 0)
				{
					if (dictionary.TryGetValue(text, out value))
					{
						int oSMH9i7gdq2;
						(oSMH9i7gdq2, _) = value;
						NkMyHBaHgte(text, 98 + num2 * 86, array2[num], 82, (P_2 & oSMH9i7gdq2) != 0, delegate(bool v)
						{
							HgUFQGjDWY = (v ? (HgUFQGjDWY | oSMH9i7gdq2) : (HgUFQGjDWY & ~oSMH9i7gdq2));
							v10FXSDiRF?.Invoke(HgUFQGjDWY);
						}, value.Item2);
					}
					else
					{
						NkMyHBaHgte(text, 98 + num2 * 86, array2[num], 82, P_4: false, null);
					}
				}
				else
				{
					NkMyHBaHgte("敬请期待", 98 + num2 * 86, array2[num], 82, P_4: false, null, "敬请期待");
				}
			}
		}
		gmvyHqreSFH(366, 170, "游戏选项");
		HRcFlbkdrb = NkMyHBaHgte("虚空位移", 374, 30, 78, P_4, delegate(bool obj2)
		{
			if (!rxuFNQgrCS)
			{
				MjSFwpsdOp?.Invoke(obj2);
			}
		}, "停止同步自己的普通走动，取消后恢复同步。");
		NkMyHBaHgte("定格状态", 454, 30, 78, P_4: false, null, "尚未核实定格对象和安全解除方法，暂不可用。");
		db9FakSIpF = NkMyHBaHgte("模仿会员", 374, 65, 78, P_1, delegate(bool obj2)
		{
			if (!rxuFNQgrCS)
			{
				fPeFm0oHrW?.Invoke(obj2);
			}
		}, "和「基础设置 → 模仿会员」是同一个开关：本地显示 VIP（只改下行包，服务器无感）");
		NkMyHBaHgte("自续匹配", 454, 65, 78, P_3, delegate(bool obj2)
		{
			ih0FR2go5E?.Invoke(obj2);
		}, "手动开始天梯、巅峰或系别匹配后，遇到匹配超时或匹配不到时继续排同一模式，取消匹配即停止。");
		lyMF34KqKY = NkMyHBaHgte("仿真飞行", 374, 100, 78, P_4: false, delegate(bool obj2)
		{
			if (!rxuFNQgrCS)
			{
				BurFtlmHej?.Invoke(obj2);
			}
		}, "勾选飞行，取消落地；按当前角色实际状态显示。需模仿会员且处于空闲场景。");
		lyMF34KqKY.Enabled = false;
		NkMyHBaHgte("体验改进", 454, 100, 78, P_4: true, null, "默认启用");
		const int commonActionsLeft = 542;
		gmvyHqreSFH(commonActionsLeft, 307, "常用功能");
		qx8yHZetLKV("校准在线", commonActionsLeft + 10, 30, 90, () => OnlineTimeCalibrationRequested?.Invoke(), "从游戏服务器读取在线时长，校准标题栏。");
		qx8yHZetLKV("返回场景", commonActionsLeft + 10, 65, 90, () => ReturnToSceneRequested?.Invoke(), "回到进剧院 / 跳图之前的那张地图（战斗中不跳）");
		uc1yHUavaqV(commonActionsLeft + 10, 100, 90);
		qx8yHZetLKV("断开连接", commonActionsLeft + 108, 100, 90, () => DisconnectRequested?.Invoke(), "断开当前游戏房间连接，保留登录状态。");
		BnCyHvJeOAn("灰色的项悬停看原因", commonActionsLeft + 206, 30, 96, Color.FromArgb(160, 160, 160), q3SyHR9l8vm);
	}

	public void qjxilCSByS(bool P_0)
	{
		if (db9FakSIpF.Checked == P_0)
		{
			return;
		}
		rxuFNQgrCS = true;
		try
		{
			db9FakSIpF.Checked = P_0;
		}
		finally
		{
			rxuFNQgrCS = false;
		}
	}

	public void mFniIqU2Tb(bool P_0)
	{
		bool flag = rxuFNQgrCS;
		rxuFNQgrCS = true;
		try
		{
			HRcFlbkdrb.Checked = P_0;
		}
		finally
		{
			rxuFNQgrCS = flag;
		}
	}

	private void sF0iWvyALC()
	{
		if (!rxuFNQgrCS)
		{
			p53FqSp309?.Invoke(SNBFVIhc0g.Checked ? ((uint)LlTFI9Pj8c.Value) : 0u);
		}
	}

	internal void osGiq82l5y()
	{
		rxuFNQgrCS = true;
		try
		{
			SNBFVIhc0g.Checked = false;
		}
		finally
		{
			rxuFNQgrCS = false;
		}
	}

	public void eLiiv4IAwc(bool? P_0, bool P_1)
	{
		rxuFNQgrCS = true;
		try
		{
			lyMF34KqKY.Checked = P_0 == true;
			lyMF34KqKY.Enabled = P_0.HasValue && P_1;
			oX4yHQyw1ki.SetToolTip(lyMF34KqKY, (!P_0.HasValue) ? "未读取到当前角色的飞行状态，请进入场景并使用新桥后重新打开。" : (P_1 ? "勾选飞行，取消落地；只改变自己的本地显示。" : "当前飞行状态已同步；请等对战、匹配或操作结束后再切换。需开启模仿会员。"));
		}
		finally
		{
			rxuFNQgrCS = false;
		}
	}

	[CompilerGenerated]
	private void wg7iBXDX0p(bool P_0)
	{
		sF0iWvyALC();
	}

	[CompilerGenerated]
	private void HtPijhqtNy(object? _, EventArgs P_1)
	{
		if (SNBFVIhc0g.Checked)
		{
			sF0iWvyALC();
		}
	}

	[CompilerGenerated]
	private void GVBiZ99JuY()
	{
		VTKFWE7HYi?.Invoke();
	}

	[CompilerGenerated]
	private void HF4iUPXJcx(bool P_0)
	{
		if (!rxuFNQgrCS)
		{
			MjSFwpsdOp?.Invoke(P_0);
		}
	}

	[CompilerGenerated]
	private void S8EimsjrZx(bool P_0)
	{
		if (!rxuFNQgrCS)
		{
			fPeFm0oHrW?.Invoke(P_0);
		}
	}

	[CompilerGenerated]
	private void P5wit6HGDG(bool P_0)
	{
		ih0FR2go5E?.Invoke(P_0);
	}

	[CompilerGenerated]
	private void iXhiwrP03h(bool P_0)
	{
		if (!rxuFNQgrCS)
		{
			BurFtlmHej?.Invoke(P_0);
		}
	}

	static BattleSimulationPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
