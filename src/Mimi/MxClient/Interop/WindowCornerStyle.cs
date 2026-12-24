using System;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

namespace MxClient.Interop;

internal static class WindowCornerStyle
{

	[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
	private static extern int ry5ylSyo7lZ(nint P_0, int P_1, ref int P_2, int P_3);

	public static void NUDylxubD2Y(nint P_0)
	{
		if (P_0 != IntPtr.Zero)
		{
			try
			{
				int num = 3;
				ry5ylSyo7lZ(P_0, 33, ref num, 4);
			}
			catch
			{
			}
		}
	}

	static WindowCornerStyle()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
