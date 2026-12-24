using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MxClient.UI.Rendering;
using Mimi.Deobfuscation;
using MxClient.UI.Theming;
using MxClient.UI.Recovered;






namespace MxClient.UI;

public class ClientSurfaceForm : Form
{
	[CompilerGenerated]
	private sealed class CallbackScope10_0
	{
		public double i2NHNmhZQeM;

		public DialogResult AXHHNtEahDE;

		public ClientSurfaceForm XXUHNw0l2m7;

		public CallbackScope10_0()
		{
		}

		static CallbackScope10_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private UiTransitionAnimator? IBjDjR5c6D;

	private bool hDsDZsyX0q;

	private bool gZIDUocHyM;

	private double LvFDm870kg;

	private bool TxpDtsa4MK;

	protected virtual bool UseWindowTransition
	{
		get
		{
			bool flag = base.Modal;
			if (flag)
			{
				bool flag2;
				if (!(this is GameForm) && !(this is LauncherForm))
				{
					flag2 = false;
				}
				else
				{
					flag2 = true;
				}
				flag = !flag2;
			}
			return flag;
		}
	}

	protected override void WndProc(ref Message m)
	{
		if (!GdiTextRenderer.vbuylOnhvlG(m.Msg))
		{
			base.WndProc(ref m);
			return;
		}
		using GdiTextRenderer.SavedDeviceContext xOfZTu0aoN7ic3NwqSrI = GdiTextRenderer.XroylYKjRFs(this, in m);
		if (!xOfZTu0aoN7ic3NwqSrI.WasSaved)
		{
			m.Result = IntPtr.Zero;
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		if (ClientSkinPalette.HasSkin)
		{
			if (base.TopLevel && base.FormBorderStyle != FormBorderStyle.None)
			{
				ClientAppearanceSettings.xsS6Omi003(this, ClientThemeManager.DGayE0bpXES);
			}
		}
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		if (ClientSkinPalette.HasSkin)
		{
			ClientThemeManager.j9Ey0EZQ9HN(this);
		}
		if (base.TopLevel && UseWindowTransition && UiTransitionAnimator.wYQJuZxVeg() && base.Visible && !hDsDZsyX0q && base.DialogResult == DialogResult.None)
		{
			LvFDm870kg = base.Opacity;
			TxpDtsa4MK = base.AllowTransparency;
			(IBjDjR5c6D ?? (IBjDjR5c6D = new UiTransitionAnimator())).Bc6JHEIIEK(this, delegate(double P_0)
			{
				base.Opacity = LvFDm870kg * (0.28 + 0.72 * P_0);
			}, LjZDqcf36F);
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		bool flag = e.CloseReason == CloseReason.UserClosing || (base.Modal && e.CloseReason == CloseReason.None);
		if (hDsDZsyX0q && flag && !gZIDUocHyM)
		{
			e.Cancel = true;
			return;
		}
		if (flag && !gZIDUocHyM && !e.Cancel && base.TopLevel && base.Visible && UseWindowTransition && UiTransitionAnimator.wYQJuZxVeg())
		{
			CallbackScope10_0 CS_0024_003C_003E8__locals17 = new CallbackScope10_0();
			CS_0024_003C_003E8__locals17.XXUHNw0l2m7 = this;
			CS_0024_003C_003E8__locals17.AXHHNtEahDE = base.DialogResult;
			CS_0024_003C_003E8__locals17.i2NHNmhZQeM = base.Opacity;
			if (IBjDjR5c6D == null)
			{
				LvFDm870kg = CS_0024_003C_003E8__locals17.i2NHNmhZQeM;
				TxpDtsa4MK = base.AllowTransparency;
			}
			bool flag2 = (e.Cancel = true);
			hDsDZsyX0q = flag2;
			(IBjDjR5c6D ?? (IBjDjR5c6D = new UiTransitionAnimator())).Bc6JHEIIEK(this, delegate(double t)
			{
				CS_0024_003C_003E8__locals17.XXUHNw0l2m7.Opacity = CS_0024_003C_003E8__locals17.i2NHNmhZQeM * (1.0 - 0.88 * t);
			}, delegate
			{
				CS_0024_003C_003E8__locals17.XXUHNw0l2m7.gZIDUocHyM = true;
				try
				{
					if (!CS_0024_003C_003E8__locals17.XXUHNw0l2m7.Modal)
					{
						CS_0024_003C_003E8__locals17.XXUHNw0l2m7.Close();
					}
					else
					{
						CS_0024_003C_003E8__locals17.XXUHNw0l2m7.DialogResult = ((CS_0024_003C_003E8__locals17.AXHHNtEahDE == DialogResult.None) ? DialogResult.Cancel : CS_0024_003C_003E8__locals17.AXHHNtEahDE);
					}
				}
				finally
				{
					if (!CS_0024_003C_003E8__locals17.XXUHNw0l2m7.Modal && !CS_0024_003C_003E8__locals17.XXUHNw0l2m7.IsDisposed)
					{
						CS_0024_003C_003E8__locals17.XXUHNw0l2m7.gZIDUocHyM = (CS_0024_003C_003E8__locals17.XXUHNw0l2m7.hDsDZsyX0q = false);
						CS_0024_003C_003E8__locals17.XXUHNw0l2m7.LjZDqcf36F();
					}
				}
			}, true);
			return;
		}
		UiTransitionAnimator? iBjDjR5c6D = IBjDjR5c6D;
		if (iBjDjR5c6D != null)
		{
			iBjDjR5c6D.La0JE8eue3();
		}
		base.OnFormClosing(e);
		if (!gZIDUocHyM && !hDsDZsyX0q)
		{
			return;
		}
		gZIDUocHyM = (hDsDZsyX0q = false);
		if (e.Cancel)
		{
			LjZDqcf36F();
		}
		else
		{
			if (!base.IsHandleCreated || base.IsDisposed || base.Disposing)
			{
				return;
			}
			BeginInvoke(delegate
			{
				if (base.Visible && !hDsDZsyX0q)
				{
					LjZDqcf36F();
				}
			});
		}
	}

	protected override void OnVisibleChanged(EventArgs e)
	{
		base.OnVisibleChanged(e);
		if (base.Visible || IBjDjR5c6D == null)
		{
			return;
		}
		IBjDjR5c6D.La0JE8eue3();
		gZIDUocHyM = (hDsDZsyX0q = false);
		if (!base.Disposing)
		{
			if (!base.IsDisposed && base.TopLevel)
			{
				LjZDqcf36F();
			}
		}
	}

	internal void GI8DWsK45U()
	{
		if (hDsDZsyX0q && !gZIDUocHyM)
		{
			UiTransitionAnimator? iBjDjR5c6D = IBjDjR5c6D;
			if (iBjDjR5c6D == null)
			{
			}
			else
			{
				iBjDjR5c6D.La0JE8eue3();
			}
			hDsDZsyX0q = false;
			LjZDqcf36F();
		}
	}

	private void LjZDqcf36F()
	{
		if (!base.Disposing && !base.IsDisposed)
		{
			if (base.Opacity != LvFDm870kg)
			{
				base.Opacity = LvFDm870kg;
			}
			if (base.AllowTransparency != TxpDtsa4MK)
			{
				base.AllowTransparency = TxpDtsa4MK;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			IBjDjR5c6D?.Dispose();
			IBjDjR5c6D = null;
		}
		base.Dispose(disposing);
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		base.OnPaintBackground(e);
		if (!ClientSkinPalette.HasSkin || BackgroundImage != null)
		{
			return;
		}
		if (!(this is GameForm) && !(this is LauncherForm))
		{
			if (!(this is TeamBattleOverviewForm) && !(this is BattleReportForm))
			{
				ClientSkinPalette.DrawBackground(e.Graphics, base.ClientRectangle);
			}
		}
	}

	public ClientSurfaceForm()
	{
		LvFDm870kg = 1.0;
	}

	[CompilerGenerated]
	private void yc7DvcFDyj(double P_0)
	{
		base.Opacity = LvFDm870kg * (0.28 + 0.72 * P_0);
	}

	[CompilerGenerated]
	private void KbPDBM30bP()
	{
		if (base.Visible && !hDsDZsyX0q)
		{
			LjZDqcf36F();
		}
	}

	static ClientSurfaceForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
