using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;


namespace MxClient.UI.Controls;

internal sealed class TransparentClickOverlay : Control
{
	[CompilerGenerated]
	private EventHandler? UqmDiuHP2W;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ExStyle |= 524288;
			return createParams;
		}
	}

	public event EventHandler? B4kDekqVtl
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = UqmDiuHP2W;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref UqmDiuHP2W, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = UqmDiuHP2W;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref UqmDiuHP2W, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[DllImport("user32.dll", EntryPoint = "SetLayeredWindowAttributes", SetLastError = true)]
	private static extern bool bmCDdGwjTA(nint P_0, uint P_1, byte P_2, uint P_3);

	public TransparentClickOverlay()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = Color.Black;
		base.TabStop = false;
		Cursor = Cursors.Default;
	}

	protected override void OnHandleCreated(EventArgs P_0)
	{
		base.OnHandleCreated(P_0);
		try
		{
			bmCDdGwjTA(base.Handle, 0u, 1, 2u);
		}
		catch
		{
		}
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		UqmDiuHP2W?.Invoke(this, EventArgs.Empty);
		base.OnMouseDown(P_0);
	}

	static TransparentClickOverlay()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
