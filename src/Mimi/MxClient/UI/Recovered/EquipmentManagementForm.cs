using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using MxClient.UI.Theming;
using Mimi.Deobfuscation;
using MxClient.Core.Pet;
using MxClient.UI;

using MxClient.UI.Layout;



namespace MxClient.UI.Recovered;

internal sealed class EquipmentManagementForm : ClientSurfaceForm
{
	private static readonly (string, int)[] tbqYqD46Vc;

	private readonly List<bool> uIDYvy66FW;

	private readonly ComboBox srWYBnH3gC;

	private readonly ComboBox aHRYj7BWDY;

	private readonly ComboBox hxVYZuAF2a;

	private readonly ComboBox LC9YU9xwgl;

	private readonly CheckBox puqYm1FSep;

	private readonly CheckBox E62Yttn9YA;

	private readonly CheckBox cSMYwgf7Gm;

	private readonly Button EnPYCITxMn;

	private readonly Button QXTYhNFuIl;

	private readonly Button xvwYXEBwYp;

	private readonly Label TagYRX5IJQ;

	private readonly ToolTip HWmYQPbigN;

	[CompilerGenerated]
	private Action<int, EquipWish>? o2hYNXGLIr;

	[CompilerGenerated]
	private Action? wtuY25wtIa;

	[CompilerGenerated]
	private Action? ta9Y9eRUjh;

	public event Action<int, EquipWish>? McuYnQrfr6
	{
		[CompilerGenerated]
		add
		{
			Action<int, EquipWish> action = o2hYNXGLIr;
			Action<int, EquipWish> action2;
			do
			{
				action2 = action;
				Action<int, EquipWish> value2 = (Action<int, EquipWish>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref o2hYNXGLIr, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, EquipWish> action = o2hYNXGLIr;
			Action<int, EquipWish> action2;
			do
			{
				action2 = action;
				Action<int, EquipWish> value2 = (Action<int, EquipWish>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref o2hYNXGLIr, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? g0qYVkgkce
	{
		[CompilerGenerated]
		add
		{
			Action action = wtuY25wtIa;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref wtuY25wtIa, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = wtuY25wtIa;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref wtuY25wtIa, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? uZiYWVa7vm
	{
		[CompilerGenerated]
		add
		{
			Action action = ta9Y9eRUjh;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ta9Y9eRUjh, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = ta9Y9eRUjh;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ta9Y9eRUjh, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public EquipmentManagementForm()
	{
		uIDYvy66FW = new List<bool>();
		srWYBnH3gC = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDownList,
			Width = 150
		};
		aHRYj7BWDY = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDownList,
			Width = 110
		};
		hxVYZuAF2a = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDownList,
			Width = 150
		};
		LC9YU9xwgl = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDownList,
			Width = 110
		};
		puqYm1FSep = new CheckBox
		{
			Text = "仓库宠物",
			AutoSize = true,
			Checked = true
		};
		E62Yttn9YA = new CheckBox
		{
			Text = "背包后位",
			AutoSize = true
		};
		cSMYwgf7Gm = new CheckBox
		{
			Text = "所有宠物",
			AutoSize = true
		};
		EnPYCITxMn = new Button
		{
			Text = "立即穿戴",
			Width = 110,
			Height = 30
		};
		QXTYhNFuIl = new Button
		{
			Text = "背包全卸",
			Width = 110,
			Height = 30
		};
		xvwYXEBwYp = new Button
		{
			Text = "仓库全卸",
			Width = 110,
			Height = 30
		};
		TagYRX5IJQ = new Label
		{
			AutoSize = false,
			Width = 404,
			Height = 56,
			ForeColor = Color.FromArgb(102, 102, 102)
		};
		HWmYQPbigN = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		Text = "奶龙微端 · 装备管理";
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = (base.MinimizeBox = false);
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.CenterParent;
		base.AutoScaleMode = AutoScaleMode.None;
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		base.ClientSize = new Size(428, 222);
		Row("目标宠物:", srWYBnH3gC, 12, 12);
		Row("附加属性:", aHRYj7BWDY, 244, 12);
		Row("武器类型:", hxVYZuAF2a, 12, 46);
		Row("防具类型:", LC9YU9xwgl, 244, 46);
		(string, int)[] array = tbqYqD46Vc;
		for (int i = 0; i < array.Length; i++)
		{
			string item = array[i].Item1;
			aHRYj7BWDY.Items.Add(item);
		}
		hxVYZuAF2a.Items.AddRange(new object[2] { "物攻", "魔攻" });
		LC9YU9xwgl.Items.AddRange(new object[2] { "物防", "魔防" });
		aHRYj7BWDY.SelectedIndex = 2;
		hxVYZuAF2a.SelectedIndex = 1;
		LC9YU9xwgl.SelectedIndex = 1;
		srWYBnH3gC.SelectedIndexChanged += delegate
		{
			xi2YDVi4CD();
		};
		HWmYQPbigN.SetToolTip(hxVYZuAF2a, "切换目标宠物时自动按宠物的物攻 / 魔攻倾向选好，也可以手动改");
		base.Controls.Add(new Label
		{
			Text = "允许脱卸:",
			AutoSize = true,
			Location = new Point(12, 86)
		});
		puqYm1FSep.Location = new Point(84, 84);
		E62Yttn9YA.Location = new Point(176, 84);
		cSMYwgf7Gm.Location = new Point(268, 84);
		base.Controls.AddRange(new Control[3] { puqYm1FSep, E62Yttn9YA, cSMYwgf7Gm });
		HWmYQPbigN.SetToolTip(puqYm1FSep, "可以把仓库宠物身上的装备拆下来给目标穿");
		HWmYQPbigN.SetToolTip(E62Yttn9YA, "可以拆背包里除首发、目标以外宠物身上的装备");
		HWmYQPbigN.SetToolTip(cSMYwgf7Gm, "任何宠物身上的装备都可以拆（包括背包首发）");
		EnPYCITxMn.Location = new Point(12, 116);
		QXTYhNFuIl.Location = new Point(159, 116);
		xvwYXEBwYp.Location = new Point(306, 116);
		base.Controls.AddRange(new Control[3] { EnPYCITxMn, QXTYhNFuIl, xvwYXEBwYp });
		HWmYQPbigN.SetToolTip(EnPYCITxMn, "武器 / 防具按上面的类型挑，饰品不分类型；附加属性对上的优先，其次看基础数值");
		TagYRX5IJQ.Location = new Point(12, 156);
		TagYRX5IJQ.Text = "选好目标宠物和属性，点「立即穿戴」；战斗中不能操作。";
		base.Controls.Add(TagYRX5IJQ);
		EnPYCITxMn.Click += delegate
		{
			if (srWYBnH3gC.SelectedIndex < 0)
			{
				ckqYddaikH("背包里没有宠物（先点「刷新背包」）");
			}
			else
			{
				o2hYNXGLIr?.Invoke(srWYBnH3gC.SelectedIndex, new EquipWish((hxVYZuAF2a.SelectedIndex == 0) ? 1 : 3, (LC9YU9xwgl.SelectedIndex == 0) ? 2 : 4, tbqYqD46Vc[Math.Max(0, aHRYj7BWDY.SelectedIndex)].Item2, puqYm1FSep.Checked, E62Yttn9YA.Checked, cSMYwgf7Gm.Checked));
			}
		};
		QXTYhNFuIl.Click += delegate
		{
			wtuY25wtIa?.Invoke();
		};
		xvwYXEBwYp.Click += delegate
		{
			ta9Y9eRUjh?.Invoke();
		};
		UiScaleManager.GSPyFdn57jA(this, UiScaleManager.j2hyFnuv4WA);
		ClientThemeManager.j9Ey0EZQ9HN(this);
	}

	private void Row(string label, Control box, int x, int y)
	{
		base.Controls.Add(new Label
		{
			Text = label,
			AutoSize = true,
			Location = new Point(x, y + 4)
		});
		box.Location = new Point(x + 64, y);
		base.Controls.Add(box);
	}

	public void U0EYO0tW3n(IReadOnlyList<(string, bool)> pets)
	{
		int selectedIndex = srWYBnH3gC.SelectedIndex;
		srWYBnH3gC.Items.Clear();
		uIDYvy66FW.Clear();
		for (int i = 0; i < pets.Count; i++)
		{
			srWYBnH3gC.Items.Add($"{i + 1}.{pets[i].Item1}");
			uIDYvy66FW.Add(pets[i].Item2);
		}
		if (srWYBnH3gC.Items.Count > 0)
		{
			srWYBnH3gC.SelectedIndex = ((selectedIndex >= 0 && selectedIndex < srWYBnH3gC.Items.Count) ? selectedIndex : 0);
		}
		xi2YDVi4CD();
	}

	private void xi2YDVi4CD()
	{
		int selectedIndex = srWYBnH3gC.SelectedIndex;
		if (selectedIndex >= 0 && selectedIndex < uIDYvy66FW.Count)
		{
			int selectedIndex2 = (uIDYvy66FW[selectedIndex] ? 1 : 0);
			hxVYZuAF2a.SelectedIndex = selectedIndex2;
			LC9YU9xwgl.SelectedIndex = selectedIndex2;
		}
	}

	public void nKrYJSYuF7(bool P_0)
	{
		Button enPYCITxMn = EnPYCITxMn;
		Button qXTYhNFuIl = QXTYhNFuIl;
		bool flag = (xvwYXEBwYp.Enabled = !P_0);
		bool enabled = (qXTYhNFuIl.Enabled = flag);
		enPYCITxMn.Enabled = enabled;
		if (P_0)
		{
			ckqYddaikH("执行中，请稍候……");
		}
	}

	public void ckqYddaikH(string P_0)
	{
		TagYRX5IJQ.Text = P_0;
		HWmYQPbigN.SetToolTip(TagYRX5IJQ, P_0);
	}

	protected override void OnFormClosing(FormClosingEventArgs P_0)
	{
		if (P_0.CloseReason == CloseReason.UserClosing)
		{
			P_0.Cancel = true;
			Hide();
		}
		else
		{
			base.OnFormClosing(P_0);
		}
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			HWmYQPbigN.Dispose();
		}
		base.Dispose(P_0);
	}

	static EquipmentManagementForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		tbqYqD46Vc = new(string, int)[4]
		{
			("暴击", 9),
			("闪避", 8),
			("命中", 7),
			("抗暴", 10)
		};
	}

	[CompilerGenerated]
	private void OdWYY8V5bO(object? _, EventArgs P_1)
	{
		xi2YDVi4CD();
	}

	[CompilerGenerated]
	private void kYbY4XbnFx(object? _, EventArgs P_1)
	{
		if (srWYBnH3gC.SelectedIndex < 0)
		{
			ckqYddaikH("背包里没有宠物（先点「刷新背包」）");
		}
		else
		{
			o2hYNXGLIr?.Invoke(srWYBnH3gC.SelectedIndex, new EquipWish((hxVYZuAF2a.SelectedIndex == 0) ? 1 : 3, (LC9YU9xwgl.SelectedIndex == 0) ? 2 : 4, tbqYqD46Vc[Math.Max(0, aHRYj7BWDY.SelectedIndex)].Item2, puqYm1FSep.Checked, E62Yttn9YA.Checked, cSMYwgf7Gm.Checked));
		}
	}

	[CompilerGenerated]
	private void RD6YetDD0l(object? _, EventArgs P_1)
	{
		wtuY25wtIa?.Invoke();
	}

	[CompilerGenerated]
	private void a2xYiDm9Ts(object? _, EventArgs P_1)
	{
		ta9Y9eRUjh?.Invoke();
	}
}
