using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.UI.Controls;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class GraphicsSettingsForm : ClientSurfaceForm
{
	private static readonly Font EYeQsHPWH1;

	private readonly ThemedRadioButton wVmQTNx3oR;

	private readonly SegmentedChoiceControl wC2QAQjbgi;

	private readonly SegmentedChoiceControl S8nQ13jqWN;

	private readonly SegmentedChoiceControl a08QfSPu2b;

	private readonly Label NsoQzS8OIQ;

	private readonly Label q9jNb5ZtkU;

	private readonly OutlinedActionButton uYuNyPwAPI;

	private readonly OutlinedActionButton H5hNgsldu3;

	private bool yT9NHX1Ajh;

	private readonly Label bXGN0XB8eY;

	private readonly OutlinedActionButton EtGNEcOrLu;

	private readonly OutlinedActionButton NeENu7YtoF;

	private readonly OutlinedActionButton D0nNKRUZhh;

	public byte[]? b2RQnkbx5p { get; private set; }

	[CompilerGenerated]
	private bool JLbNGv54lW;

	[CompilerGenerated]
	private EventHandler? XFaN6F9Cxd;

	[CompilerGenerated]
	private EventHandler? HyVNoyOCbr;

	[CompilerGenerated]
	private EventHandler? MjxNMy9mg2;

	[CompilerGenerated]
	private EventHandler? roFNSsJinT;

	protected override bool UseWindowTransition
	{
		get
		{
			if (!yT9NHX1Ajh)
			{
				return base.UseWindowTransition;
			}
			return false;
		}
	}

	public event EventHandler? g0kQCuOsTH
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = XFaN6F9Cxd;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref XFaN6F9Cxd, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = XFaN6F9Cxd;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref XFaN6F9Cxd, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler? n9eQR5cUXX
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = HyVNoyOCbr;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref HyVNoyOCbr, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = HyVNoyOCbr;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref HyVNoyOCbr, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler? r9EQ24a09p
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = MjxNMy9mg2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref MjxNMy9mg2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = MjxNMy9mg2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref MjxNMy9mg2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler? XwgQpNHExu
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = roFNSsJinT;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref roFNSsJinT, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = roFNSsJinT;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref roFNSsJinT, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool hRrQaLIG2H()
	{
		return JLbNGv54lW;
	}

	[SpecialName]
	[CompilerGenerated]
	private void wpCQ3r5uPs(bool P_0)
	{
		JLbNGv54lW = P_0;
	}

	[SpecialName]
	public bool jv5QlL9a33()
	{
		if (b2RQnkbx5p == null)
		{
			return hRrQaLIG2H();
		}
		return true;
	}

	[SpecialName]
	public bool gpBQWyHose()
	{
		return wVmQTNx3oR.Checked;
	}

	[SpecialName]
	public RifeLoadProfile hpsQv3inbK()
	{
		return (RifeLoadProfile)wC2QAQjbgi.p7kx0U7AgR();
	}

	[SpecialName]
	public GameFrameBackend GiAQjUnHqb()
	{
		return (GameFrameBackend)S8nQ13jqWN.p7kx0U7AgR();
	}

	[SpecialName]
	public bool iEQQUU6hxH()
	{
		return a08QfSPu2b.p7kx0U7AgR() == 1;
	}

	public GraphicsSettingsForm(int P_0, bool P_1, RifeLoadProfile P_2, GameFrameBackend P_3, bool P_4, bool P_5, bool P_6, bool P_7, bool P_8 = false, bool P_9 = false)
	{
		Text = "奶龙微端 · 画面设置";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(440, 560);
		Font = ClientThemeManager.xkcyEbAWtZs;
		BackColor = Color.FromArgb(240, 240, 240);
		ForeColor = Color.FromArgb(51, 51, 51);
		NsoQzS8OIQ = new Label
		{
			Bounds = new Rectangle(16, 15, 180, 24),
			Font = EYeQsHPWH1
		};
		vpYQ5OYUFr(P_0);
		Label label = Detail("在「播放控制」中修改", 248, 15, 176, 24);
		label.TextAlign = ContentAlignment.TopRight;
		BufferedPanel bufferedPanel = new BufferedPanel
		{
			Bounds = new Rectangle(16, 48, 408, 111),
			BackColor = Color.White
		};
		bufferedPanel.Controls.Add(new BufferedPanel
		{
			Bounds = new Rectangle(14, 11, 3, 15),
			BackColor = Color.FromArgb(203, 163, 96)
		});
		bufferedPanel.Controls.Add(new Label
		{
			Text = "画面策略",
			Bounds = new Rectangle(24, 9, 114, 20),
			Font = EYeQsHPWH1
		});
		ThemedRadioButton themedRadioButton = new ThemedRadioButton
		{
			Text = "画质优先",
			FiGSSAGpFi = "strategy",
			Bounds = new Rectangle(14, 32, 112, 22),
			Checked = !P_1,
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		wVmQTNx3oR = new ThemedRadioButton
		{
			Text = "流畅优先",
			FiGSSAGpFi = "strategy",
			Bounds = new Rectangle(14, 70, 112, 22),
			Checked = P_1,
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		bufferedPanel.Controls.AddRange(new Control[4]
		{
			themedRadioButton,
			wVmQTNx3oR,
			Detail("全尺寸处理，保留更多特效细节。", 136, 34, 255, 24),
			Detail("缩小处理尺寸，血条和技能栏保持清晰。", 136, 72, 255, 28)
		});
		BufferedPanel bufferedPanel2 = new BufferedPanel
		{
			Bounds = new Rectangle(16, 167, 408, 64),
			BackColor = Color.White
		};
		bufferedPanel2.Controls.Add(new Label
		{
			Text = "处理预算",
			Bounds = new Rectangle(14, 11, 112, 22),
			Font = EYeQsHPWH1
		});
		SegmentedChoiceControl segmentedChoiceControl = new SegmentedChoiceControl();
		segmentedChoiceControl.AccessibleName = "处理预算";
		segmentedChoiceControl.Bounds = new Rectangle(136, 8, 255, 24);
		segmentedChoiceControl.Font = ClientThemeManager.xkcyEbAWtZs;
		segmentedChoiceControl.ESDxghVBLH(new string[4] { "节能 · 最高 48 帧", "均衡", "性能", "最高预算" });
		segmentedChoiceControl.mLcxEkJ8QI((int)((!Enum.IsDefined(P_2)) ? RifeLoadProfile.Balanced : P_2));
		wC2QAQjbgi = segmentedChoiceControl;
		bufferedPanel2.Controls.Add(wC2QAQjbgi);
		bufferedPanel2.Controls.Add(Detail("预算越高，客户端越积极地处理画面。", 14, 39, 377, 20));
		BufferedPanel bufferedPanel3 = new BufferedPanel
		{
			Bounds = new Rectangle(16, 239, 408, 64),
			BackColor = Color.White
		};
		bufferedPanel3.Controls.Add(new Label
		{
			Text = "画面引擎",
			Bounds = new Rectangle(14, 11, 112, 22),
			Font = EYeQsHPWH1
		});
		S8nQ13jqWN = new SegmentedChoiceControl
		{
			AccessibleName = "画面引擎",
			Bounds = new Rectangle(136, 8, 255, 24),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		bufferedPanel3.Controls.Add(S8nQ13jqWN);
		bufferedPanel3.Controls.Add(Detail("实验引擎遇到兼容问题时自动切回经典引擎。", 14, 39, 377, 20));
		BufferedPanel bufferedPanel4 = new BufferedPanel
		{
			Bounds = new Rectangle(16, 311, 408, 44),
			BackColor = Color.White
		};
		q9jNb5ZtkU = Detail("", 14, 13, 178, 20);
		uYuNyPwAPI = new OutlinedActionButton
		{
			Text = "导入组件…",
			Bounds = new Rectangle(203, 9, 94, 26),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		H5hNgsldu3 = new OutlinedActionButton
		{
			Text = "移除组件",
			Bounds = new Rectangle(305, 9, 87, 26),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		uYuNyPwAPI.Click += delegate(object? _, EventArgs e)
		{
			HyVNoyOCbr?.Invoke(this, e);
		};
		H5hNgsldu3.Click += delegate(object? _, EventArgs e)
		{
			MjxNMy9mg2?.Invoke(this, e);
		};
		bufferedPanel4.Controls.AddRange(new Control[3] { q9jNb5ZtkU, uYuNyPwAPI, H5hNgsldu3 });
		TdqQJbOrKn(P_6, P_7, P_4, P_3);
		BufferedPanel bufferedPanel5 = new BufferedPanel
		{
			Bounds = new Rectangle(16, 363, 408, 76),
			BackColor = Color.White
		};
		bXGN0XB8eY = Detail(P_8 ? "本机静态图片 · 极限流畅时生效" : "默认163背景 · 极限流畅时生效", 14, 8, 380, 20);
		EtGNEcOrLu = new OutlinedActionButton
		{
			Text = "选择本机图片…",
			Bounds = new Rectangle(14, 36, 176, 26),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		OutlinedActionButton outlinedActionButton = (D0nNKRUZhh = new OutlinedActionButton
		{
			Text = "恢复163背景",
			Bounds = new Rectangle(204, 36, 188, 26),
			Font = ClientThemeManager.xkcyEbAWtZs
		});
		EtGNEcOrLu.Click += delegate(object? _, EventArgs e)
		{
			roFNSsJinT?.Invoke(this, e);
		};
		outlinedActionButton.Click += delegate
		{
			b2RQnkbx5p = null;
			wpCQ3r5uPs(P_0: true);
			bXGN0XB8eY.Text = "默认163背景 · 点击应用保存";
		};
		bufferedPanel5.Controls.AddRange(new Control[3] { bXGN0XB8eY, EtGNEcOrLu, outlinedActionButton });
		BufferedPanel bufferedPanel6 = new BufferedPanel
		{
			Bounds = new Rectangle(16, 447, 408, 55),
			BackColor = Color.White
		};
		bufferedPanel6.Controls.Add(new Label
		{
			Text = "战斗界面",
			Bounds = new Rectangle(14, 8, 112, 22),
			Font = EYeQsHPWH1
		});
		segmentedChoiceControl = new SegmentedChoiceControl();
		segmentedChoiceControl.AccessibleName = "战斗界面";
		segmentedChoiceControl.Bounds = new Rectangle(136, 5, 255, 24);
		segmentedChoiceControl.Font = ClientThemeManager.xkcyEbAWtZs;
		segmentedChoiceControl.ESDxghVBLH(new string[2] { "当前战斗界面（默认）", "旧版战斗界面（48帧）" });
		segmentedChoiceControl.mLcxEkJ8QI(P_9 ? 1 : 0);
		a08QfSPu2b = segmentedChoiceControl;
		bufferedPanel6.Controls.Add(a08QfSPu2b);
		bufferedPanel6.Controls.Add(Detail("切换后，刷新重登生效。", 136, 32, 255, 20));
		OutlinedActionButton outlinedActionButton2 = new OutlinedActionButton
		{
			Text = "录屏对照…",
			Bounds = new Rectangle(16, 518, 114, 26),
			Font = ClientThemeManager.xkcyEbAWtZs,
			Visible = P_5
		};
		outlinedActionButton2.Click += delegate(object? _, EventArgs e)
		{
			XFaN6F9Cxd?.Invoke(this, e);
		};
		OutlinedActionButton outlinedActionButton3 = new OutlinedActionButton
		{
			Text = "取消",
			DialogResult = DialogResult.Cancel,
			Bounds = new Rectangle(248, 518, 82, 26),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		OutlinedActionButton outlinedActionButton4 = (NeENu7YtoF = new OutlinedActionButton
		{
			Text = "应用",
			DialogResult = DialogResult.OK,
			Bounds = new Rectangle(342, 518, 82, 26),
			Font = ClientThemeManager.xkcyEbAWtZs
		});
		base.Controls.AddRange(new Control[11]
		{
			NsoQzS8OIQ, label, bufferedPanel, bufferedPanel2, bufferedPanel3, bufferedPanel4, bufferedPanel5, bufferedPanel6, outlinedActionButton2, outlinedActionButton3,
			outlinedActionButton4
		});
		base.AcceptButton = outlinedActionButton4;
		base.CancelButton = outlinedActionButton3;
	}

	internal void vpYQ5OYUFr(int P_0)
	{
		Label nsoQzS8OIQ = NsoQzS8OIQ;
		bool flag = ((P_0 == 48 || P_0 == 60) ? true : false);
		nsoQzS8OIQ.Text = (flag ? $"目标帧率\u3000{P_0} 帧" : "目标帧率\u300024 帧 · 原画");
	}

	internal void Xe0QLMX4sm()
	{
		yT9NHX1Ajh = true;
		q9jNb5ZtkU.Text = "正在处理插帧组件…";
		OutlinedActionButton outlinedActionButton = uYuNyPwAPI;
		bool flag = (H5hNgsldu3.Enabled = false);
		bool enabled = flag;
		outlinedActionButton.Enabled = enabled;
	}

	internal void rGKQ8U5GZ1(bool P_0)
	{
		EtGNEcOrLu.Enabled = !P_0;
		OutlinedActionButton neENu7YtoF = NeENu7YtoF;
		bool flag = (D0nNKRUZhh.Enabled = !P_0);
		bool enabled = flag;
		neENu7YtoF.Enabled = enabled;
		if (P_0)
		{
			bXGN0XB8eY.Text = "正在准备静态图片…";
		}
	}

	internal void N0dQOGqGJu(byte[] P_0)
	{
		b2RQnkbx5p = P_0;
		wpCQ3r5uPs(P_0: false);
		bXGN0XB8eY.Text = "本机静态图片已选择 · 点击应用保存";
	}

	internal void oofQD3c4JU()
	{
		bXGN0XB8eY.Text = "图片未应用，请重新选择";
	}

	internal void TdqQJbOrKn(bool P_0, bool P_1, bool P_2, GameFrameBackend P_3)
	{
		yT9NHX1Ajh = false;
		q9jNb5ZtkU.Text = (P_1 ? "插帧组件 · 已内置" : (P_0 ? "插帧组件 · 已安装" : "插帧组件 · 未安装"));
		uYuNyPwAPI.Enabled = !P_1;
		H5hNgsldu3.Enabled = P_0 && !P_1;
		string[] array = new string[4] { "经典引擎", "NVIDIA 光流 · 实验", "GPU 块匹配 · 实验", "Lite 模型 · 实验" };
		S8nQ13jqWN.ESDxghVBLH(P_2 ? array : array[..^1]);
		S8nQ13jqWN.mLcxEkJ8QI((int)(((uint)P_3 < S8nQ13jqWN.Fi2xydGhn9().Length) ? P_3 : GameFrameBackend.Standard));
	}

	protected override void OnFormClosing(FormClosingEventArgs P_0)
	{
		base.OnFormClosing(P_0);
		if (yT9NHX1Ajh && P_0.CloseReason == CloseReason.UserClosing)
		{
			P_0.Cancel = true;
			base.DialogResult = DialogResult.None;
		}
	}

	private static Label Detail(string text, int x, int y, int width, int height)
	{
		return new Label
		{
			Text = text,
			Bounds = new Rectangle(x, y, width, height),
			ForeColor = Color.DimGray,
			Font = ClientThemeManager.xkcyEbAWtZs
		};
	}

	static GraphicsSettingsForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		EYeQsHPWH1 = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f, FontStyle.Bold);
	}

	[CompilerGenerated]
	private void e9JQdNuAdb(object? _, EventArgs P_1)
	{
		HyVNoyOCbr?.Invoke(this, P_1);
	}

	[CompilerGenerated]
	private void QI1QYFXuXI(object? _, EventArgs P_1)
	{
		MjxNMy9mg2?.Invoke(this, P_1);
	}

	[CompilerGenerated]
	private void dkvQ4NT4El(object? _, EventArgs P_1)
	{
		roFNSsJinT?.Invoke(this, P_1);
	}

	[CompilerGenerated]
	private void y5MQeZOUya(object? _, EventArgs P_1)
	{
		b2RQnkbx5p = null;
		wpCQ3r5uPs(P_0: true);
		bXGN0XB8eY.Text = "默认163背景 · 点击应用保存";
	}

	[CompilerGenerated]
	private void tMFQifwPXa(object? _, EventArgs P_1)
	{
		XFaN6F9Cxd?.Invoke(this, P_1);
	}
}
