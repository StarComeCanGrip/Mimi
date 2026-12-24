using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;

using MxClient.UI.Rendering;
using MxClient.UI.Theming;


namespace MxClient.UI.Controls;

internal sealed class AnimatedContextMenu : ContextMenuStrip
{
	private sealed class MenuRenderer : ToolStripProfessionalRenderer
	{

		public MenuRenderer() : base(new MenuColors())
		{
			
		}

		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs P_0)
		{
			if (!ClientSkinPalette.HasSkin)
			{
				base.OnRenderToolStripBackground(P_0);
			}
			else
			{
				ClientSkinPalette.DrawSurface(P_0.Graphics, P_0.ToolStrip.ClientRectangle, ClientSkinPalette.Card, ClientSkinPalette.Radius);
			}
		}

		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs P_0)
		{
			if (ClientSkinPalette.HasSkin)
			{
				if (P_0.Item.Selected)
				{
					if (P_0.Item.Enabled)
					{
						ClientSkinPalette.DrawSurface(P_0.Graphics, new Rectangle(2, 1, Math.Max(1, P_0.Item.Width - 4), Math.Max(1, P_0.Item.Height - 2)), ClientSkinPalette.Selected, 5);
					}
				}
			}
			else
			{
				base.OnRenderMenuItemBackground(P_0);
			}
		}

		protected override void OnRenderImageMargin(ToolStripRenderEventArgs P_0)
		{
			if (!ClientSkinPalette.HasSkin)
			{
				base.OnRenderImageMargin(P_0);
			}
		}

		protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs P_0)
		{
			if (ClientSkinPalette.HasSkin)
			{
				ClientThemeManager.oyPy0LG1BpL(P_0.Graphics, ClientSkinPalette.Edge, Rectangle.Inflate(P_0.ToolStrip.ClientRectangle, -1, -1), ClientSkinPalette.Radius);
			}
			else
			{
				base.OnRenderToolStripBorder(P_0);
			}
		}

		static MenuRenderer()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class MenuColors : ProfessionalColorTable
	{

		public override Color ToolStripDropDownBackground => ClientSkinPalette.Card;

		public override Color ImageMarginGradientBegin => ClientSkinPalette.Panel;

		public override Color ImageMarginGradientMiddle => ClientSkinPalette.Panel;

		public override Color ImageMarginGradientEnd => ClientSkinPalette.Panel;

		public override Color MenuItemSelected => ClientSkinPalette.Selected;

		public override Color MenuItemBorder => ClientSkinPalette.Edge;

		public override Color MenuBorder => ClientSkinPalette.Edge;

		public override Color SeparatorDark => ClientSkinPalette.Edge;

		public override Color SeparatorLight => ClientSkinPalette.Card;

		public override Color CheckBackground => ClientSkinPalette.Selected;

		public override Color CheckSelectedBackground => ClientSkinPalette.Selected;

		public override Color MenuItemSelectedGradientBegin => ClientSkinPalette.Selected;

		public override Color MenuItemSelectedGradientEnd => ClientSkinPalette.Selected;

		public MenuColors()
		{
		}

		static MenuColors()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly ToolStripRenderer bYny4039dSR;

	private readonly UiTransitionAnimator yKwy4Ef4dvK;

	private bool YPvy4u5FPqY;

	private static readonly ToolStripRenderer Voby4Kp2uYr;

	public AnimatedContextMenu()
	{
		yKwy4Ef4dvK = new UiTransitionAnimator();
		bYny4039dSR = base.Renderer;
	}

	protected override void OnOpening(CancelEventArgs P_0)
	{
		base.Renderer = (ClientSkinPalette.HasSkin ? Voby4Kp2uYr : bYny4039dSR);
		base.BackColor = (ClientSkinPalette.HasSkin ? ClientSkinPalette.Card : SystemColors.Menu);
		base.ForeColor = (ClientSkinPalette.HasSkin ? ClientSkinPalette.Text : SystemColors.MenuText);
		E4cy4gwuNfi(Items);
		base.OnOpening(P_0);
	}

	protected override void OnOpened(EventArgs P_0)
	{
		base.OnOpened(P_0);
		if (UiTransitionAnimator.wYQJuZxVeg())
		{
			YPvy4u5FPqY = base.AllowTransparency;
			yKwy4Ef4dvK.Bc6JHEIIEK(this, delegate(double num)
			{
				base.Opacity = 0.52 + 0.48 * num;
			}, JWCy4ypwx9f);
		}
	}

	protected override void OnClosed(ToolStripDropDownClosedEventArgs P_0)
	{
		if (yKwy4Ef4dvK.tY5JPxSdUU())
		{
			yKwy4Ef4dvK.La0JE8eue3(true);
		}
		base.OnClosed(P_0);
	}

	private void JWCy4ypwx9f()
	{
		if (base.AllowTransparency != YPvy4u5FPqY)
		{
			base.AllowTransparency = YPvy4u5FPqY;
		}
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			yKwy4Ef4dvK.Dispose();
		}
		base.Dispose(P_0);
	}

	private void E4cy4gwuNfi(ToolStripItemCollection P_0)
	{
		foreach (ToolStripItem item in P_0)
		{
			if (item is ToolStripDropDownItem { HasDropDownItems: not false } toolStripDropDownItem)
			{
				toolStripDropDownItem.DropDown.Renderer = base.Renderer;
				toolStripDropDownItem.DropDown.BackColor = base.BackColor;
				toolStripDropDownItem.DropDown.ForeColor = base.ForeColor;
				E4cy4gwuNfi(toolStripDropDownItem.DropDownItems);
			}
		}
	}

	static AnimatedContextMenu()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Voby4Kp2uYr = new MenuRenderer();
	}

	[CompilerGenerated]
	private void jmMy4HUTxrS(double P_0)
	{
		base.Opacity = 0.52 + 0.48 * P_0;
	}
}
