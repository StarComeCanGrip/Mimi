using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Replay;

using MxClient.UI.Controls;


using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class HuiyingSettingsPanel : ScalableFeaturePanel, IUiScalable
{
	private readonly ThemedCheckBox LPq2xrEeWJ;

	private readonly ThemedCheckBox dRb2c0LFRm;

	private readonly ThemedCheckBox NfJ2r9XgI0;

	private readonly ThemedCheckBox N9O254PlCA;

	private readonly ThemedCheckBox NZe2LAmUu0;

	private readonly ThemedCheckBox OcT28xEYmi;

	private readonly ThemedCheckBox xFR2O7aCF3;

	private readonly ThemedCheckBox zHU2DNPTMR;

	private readonly TextBox vY12JYuLI3;

	private bool GSl2dprhrd;

	[CompilerGenerated]
	private Action<bool>? r5K2Y9Ei3S;

	[CompilerGenerated]
	private Action<HuiyingAcceptance>? mkG24jiTML;

	[CompilerGenerated]
	private Action? ex22eMiEL0;

	[CompilerGenerated]
	private Action? zhJ2iDkR1A;

	[CompilerGenerated]
	private Action? sC12FxlQTT;

	[CompilerGenerated]
	private Action? WwZ27VU2Ct;

	[CompilerGenerated]
	private Action? dja2ndmDvX;

	[CompilerGenerated]
	private Action? dm52aKMoX0;

	[CompilerGenerated]
	private Action? NYI23OPfDU;

	[CompilerGenerated]
	private Action? hRA2Ve0pDC;

	[CompilerGenerated]
	private Action? Kpd2ll4QuI;

	[CompilerGenerated]
	private Action<bool>? kDx2I4ACZE;

	private bool qh92WveoP3;

	float IUiScalable.UiScale
	{
		set
		{
			kjuyHwuYGCL = value;
		}
	}

	public event Action<HuiyingAcceptance>? HCRNwaW31Q
	{
		[CompilerGenerated]
		add
		{
			Action<HuiyingAcceptance> action = mkG24jiTML;
			Action<HuiyingAcceptance> action2;
			do
			{
				action2 = action;
				Action<HuiyingAcceptance> value2 = (Action<HuiyingAcceptance>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref mkG24jiTML, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<HuiyingAcceptance> action = mkG24jiTML;
			Action<HuiyingAcceptance> action2;
			do
			{
				action2 = action;
				Action<HuiyingAcceptance> value2 = (Action<HuiyingAcceptance>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref mkG24jiTML, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void hCDNjFUrG4(Action<bool>? P_0)
	{
		Action<bool> action = r5K2Y9Ei3S;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref r5K2Y9Ei3S, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void WAtNZ7EqDh(Action<bool>? P_0)
	{
		Action<bool> action = r5K2Y9Ei3S;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref r5K2Y9Ei3S, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void dldNClLsrm(Action? P_0)
	{
		Action action = ex22eMiEL0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref ex22eMiEL0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void NUXNhOQpHt(Action? P_0)
	{
		Action action = ex22eMiEL0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref ex22eMiEL0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void bm6NR500nd(Action? P_0)
	{
		Action action = zhJ2iDkR1A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref zhJ2iDkR1A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void foxNQ0Hyf0(Action? P_0)
	{
		Action action = zhJ2iDkR1A;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref zhJ2iDkR1A, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void DWnN2BuN3m(Action? P_0)
	{
		Action action = sC12FxlQTT;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref sC12FxlQTT, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void yMPN9LAffn(Action? P_0)
	{
		Action action = sC12FxlQTT;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref sC12FxlQTT, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void BcINpUfMQl(Action? P_0)
	{
		Action action = WwZ27VU2Ct;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref WwZ27VU2Ct, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void U7UNslnjT8(Action? P_0)
	{
		Action action = WwZ27VU2Ct;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref WwZ27VU2Ct, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void bO8NAaQNu6(Action? P_0)
	{
		Action action = dja2ndmDvX;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref dja2ndmDvX, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Sv5N15De3Z(Action? P_0)
	{
		Action action = dja2ndmDvX;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref dja2ndmDvX, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void nw6NzggGYW(Action? P_0)
	{
		Action action = dm52aKMoX0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref dm52aKMoX0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Ftw2bFB1yF(Action? P_0)
	{
		Action action = dm52aKMoX0;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref dm52aKMoX0, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void vvc2gpNpKr(Action? P_0)
	{
		Action action = NYI23OPfDU;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref NYI23OPfDU, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void tVs2HklHdg(Action? P_0)
	{
		Action action = NYI23OPfDU;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref NYI23OPfDU, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void HJy2EqCxHR(Action? P_0)
	{
		Action action = hRA2Ve0pDC;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref hRA2Ve0pDC, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void M6t2ujeDmQ(Action? P_0)
	{
		Action action = hRA2Ve0pDC;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref hRA2Ve0pDC, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void L4b2PyaQv2(Action? P_0)
	{
		Action action = Kpd2ll4QuI;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Kpd2ll4QuI, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Fsd2GJRcch(Action? P_0)
	{
		Action action = Kpd2ll4QuI;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Kpd2ll4QuI, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void OkH2olvE7u(Action<bool>? P_0)
	{
		Action<bool> action = kDx2I4ACZE;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref kDx2I4ACZE, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void OfL2M489qA(Action<bool>? P_0)
	{
		Action<bool> action = kDx2I4ACZE;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref kDx2I4ACZE, value, action2);
		}
		while ((object)action != action2);
	}

	internal HuiyingSettingsPanel(Action<string>? status) : base(status)
	{
		vY12JYuLI3 = new TextBox();
		
		gmvyHqreSFH(0, 260, "奶龙回影");
		LPq2xrEeWJ = NkMyHBaHgte("协议默认启用", 8, 30, 112, true, delegate(bool P_0)
		{
			if (!GSl2dprhrd)
			{
				r5K2Y9Ei3S?.Invoke(P_0);
			}
		}, "默认启用，协议状态不可取消；同步内容可单独选择。");
		LPq2xrEeWJ.AutoCheck = false;
		LPq2xrEeWJ.TabStop = false;
		qx8yHZetLKV("使用协议", 138, 30, 110, delegate
		{
			ex22eMiEL0?.Invoke();
		});
		qx8yHZetLKV("打开窗口", 8, 65, 112, delegate
		{
			zhJ2iDkR1A?.Invoke();
		});
		qx8yHZetLKV("本机战绩", 138, 65, 110, delegate
		{
			sC12FxlQTT?.Invoke();
		});
		qx8yHZetLKV("一键同步", 8, 100, 76, delegate
		{
			WwZ27VU2Ct?.Invoke();
		});
		qx8yHZetLKV("重新上传", 90, 100, 86, delegate
		{
			Kpd2ll4QuI?.Invoke();
		}, "重新上传本机档案：恢复电脑仍保留、且当前已勾选的资料。旧战绩按本次服务端接收时间重新计期，较多时分批继续。");
		qx8yHZetLKV("停止同步", 182, 100, 66, delegate
		{
			dja2ndmDvX?.Invoke();
		});
		gmvyHqreSFH(266, 192, "同步内容");
		xFR2O7aCF3 = NkMyHBaHgte("资料卡", 274, 30, 82, false, delegate
		{
			KEvNO0XDU9();
		});
		dRb2c0LFRm = NkMyHBaHgte("背包", 366, 30, 82, false, delegate
		{
			KEvNO0XDU9();
		});
		NfJ2r9XgI0 = NkMyHBaHgte("仓库", 274, 65, 82, false, delegate
		{
			KEvNO0XDU9();
		});
		N9O254PlCA = NkMyHBaHgte("图鉴", 366, 65, 82, false, delegate
		{
			KEvNO0XDU9();
		});
		NZe2LAmUu0 = NkMyHBaHgte("战绩", 274, 100, 82, false, delegate
		{
			KEvNO0XDU9();
		}, "同步本人已保存的完整对局。新对局需在「回放助手」开启本机录制，并选择所需对局类型。");
		OcT28xEYmi = NkMyHBaHgte("原回放", 366, 100, 82, false, delegate(bool P_0)
		{
			if (!GSl2dprhrd)
			{
				kDx2I4ACZE?.Invoke(P_0);
			}
		}, "沿用共享数据协议的原回放上传开关");
		gmvyHqreSFH(464, 168, "手机查看");
		qx8yHZetLKV("手机配对", 472, 30, 78, delegate
		{
			dm52aKMoX0?.Invoke();
		}, "复制手机配对链接");
		zHU2DNPTMR = NkMyHBaHgte("Flash回放", 552, 30, 78, false, delegate
		{
			KEvNO0XDU9();
		}, "同步本机原版Flash回放所需的开场、结算和换宠入站包；需同时勾选战绩。不是录屏。");
		qx8yHZetLKV("撤销手机访问", 472, 65, 152, delegate
		{
			NYI23OPfDU?.Invoke();
		});
		qx8yHZetLKV("原回放协议", 472, 100, 152, delegate
		{
			hRA2Ve0pDC?.Invoke();
		});
		gmvyHqreSFH(638, 223, "同步日志");
		vY12JYuLI3.SetBounds(646, 25, 207, 95);
		vY12JYuLI3.Multiline = true;
		vY12JYuLI3.ReadOnly = true;
		vY12JYuLI3.ScrollBars = ScrollBars.Vertical;
		vY12JYuLI3.BorderStyle = BorderStyle.None;
		vY12JYuLI3.BackColor = ClientThemeManager.XH1y0BxwOkV;
		vY12JYuLI3.Font = q3SyHR9l8vm;
		vY12JYuLI3.Text = "登录游戏后，为当前账号启用个人档案同步。";
		base.Controls.Add(vY12JYuLI3);
	}

	private void KEvNO0XDU9()
	{
		if (!GSl2dprhrd)
		{
			mkG24jiTML?.Invoke(new HuiyingAcceptance(1, LPq2xrEeWJ.Checked, dRb2c0LFRm.Checked, NfJ2r9XgI0.Checked, N9O254PlCA.Checked, NZe2LAmUu0.Checked, xFR2O7aCF3.Checked, zHU2DNPTMR.Checked && NZe2LAmUu0.Checked, qh92WveoP3));
		}
	}

	internal void tiqNDX2aXI(HuiyingAcceptance? P_0, bool P_1)
	{
		GSl2dprhrd = true;
		try
		{
			LPq2xrEeWJ.Checked = true;
			qh92WveoP3 = P_0?.SyncPaused ?? false;
			dRb2c0LFRm.Checked = P_0?.Bag ?? false;
			NfJ2r9XgI0.Checked = P_0?.Warehouse ?? false;
			N9O254PlCA.Checked = P_0?.Pokedex ?? false;
			NZe2LAmUu0.Checked = P_0?.Battles ?? false;
			xFR2O7aCF3.Checked = P_0?.Profile ?? false;
			zHU2DNPTMR.Checked = P_0?.FlashReplay ?? false;
			OcT28xEYmi.Checked = P_1;
		}
		finally
		{
			GSl2dprhrd = false;
		}
	}

	internal void NB0NJWX5dG(string P_0)
	{
		if (base.IsDisposed)
		{
			return;
		}
		vY12JYuLI3.AppendText(Environment.NewLine + DateTime.Now.ToString("HH:mm:ss") + " " + P_0);
		if (vY12JYuLI3.Lines.Length > 80)
		{
			vY12JYuLI3.Lines = vY12JYuLI3.Lines.TakeLast(60).ToArray();
		}
		vY12JYuLI3.SelectionStart = vY12JYuLI3.TextLength;
		vY12JYuLI3.ScrollToCaret();
	}

	[CompilerGenerated]
	private void vgHNdYA2wl(bool P_0)
	{
		if (!GSl2dprhrd)
		{
			r5K2Y9Ei3S?.Invoke(P_0);
		}
	}

	[CompilerGenerated]
	private void rXtNYecIIu()
	{
		ex22eMiEL0?.Invoke();
	}

	[CompilerGenerated]
	private void BXtN4QTkst()
	{
		zhJ2iDkR1A?.Invoke();
	}

	[CompilerGenerated]
	private void mA6NeTO6pF()
	{
		sC12FxlQTT?.Invoke();
	}

	[CompilerGenerated]
	private void P3FNifG8H7()
	{
		WwZ27VU2Ct?.Invoke();
	}

	[CompilerGenerated]
	private void KmxNFw4joj()
	{
		Kpd2ll4QuI?.Invoke();
	}

	[CompilerGenerated]
	private void cmHN7WdWSj()
	{
		dja2ndmDvX?.Invoke();
	}

	[CompilerGenerated]
	private void DVPNnaE03Y(bool P_0)
	{
		KEvNO0XDU9();
	}

	[CompilerGenerated]
	private void URnNaJsUoH(bool P_0)
	{
		KEvNO0XDU9();
	}

	[CompilerGenerated]
	private void eJ0N3Af3ak(bool P_0)
	{
		KEvNO0XDU9();
	}

	[CompilerGenerated]
	private void T7bNVJmfZL(bool P_0)
	{
		KEvNO0XDU9();
	}

	[CompilerGenerated]
	private void oC1NleVJPr(bool P_0)
	{
		KEvNO0XDU9();
	}

	[CompilerGenerated]
	private void vlaNIdRW6p(bool P_0)
	{
		if (!GSl2dprhrd)
		{
			kDx2I4ACZE?.Invoke(P_0);
		}
	}

	[CompilerGenerated]
	private void taCNWrkLjr()
	{
		dm52aKMoX0?.Invoke();
	}

	[CompilerGenerated]
	private void VNGNqa92Qc(bool P_0)
	{
		KEvNO0XDU9();
	}

	[CompilerGenerated]
	private void kkoNvdOcaJ()
	{
		NYI23OPfDU?.Invoke();
	}

	[CompilerGenerated]
	private void t1kNB1Du6p()
	{
		hRA2Ve0pDC?.Invoke();
	}

	static HuiyingSettingsPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
