using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Startup;

namespace MxClient.UI.Theming;

internal static class ClientFontManager
{
	private static string OZnyFbr0XNW;

	private static float RPVyFypCLAQ;

	private static PrivateFontCollection? k3byFgR6XO4;

	private static FontFamily? bTQyFHPQaJL;

	[DllImport("gdi32.dll", CharSet = CharSet.Unicode, EntryPoint = "AddFontResourceEx")]
	private static extern int QCqyiToFbRl(string P_0, uint P_1, nint P_2);

	static ClientFontManager()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		OZnyFbr0XNW = "";
		RPVyFypCLAQ = 1f;
		try
		{
			AppConfig config = ApplicationStartup.GetConfig();
			RPVyFypCLAQ = Math.Clamp((float)Math.Clamp(config.UiFontScale, 80, 130) / 100f * Math.Clamp((config.UiFontSize <= 0f) ? 9f : config.UiFontSize, 6f, 16f) / 9f, 1f, 1.5f);
			if (!string.IsNullOrWhiteSpace(config.UiFontFile) && File.Exists(config.UiFontFile))
			{
				QCqyiToFbRl(config.UiFontFile, 16u, IntPtr.Zero);
				k3byFgR6XO4 = new PrivateFontCollection();
				k3byFgR6XO4.AddFontFile(config.UiFontFile);
				if (k3byFgR6XO4.Families.Length != 0)
				{
					bTQyFHPQaJL = k3byFgR6XO4.Families[0];
				}
			}
			if (bTQyFHPQaJL == null && !string.IsNullOrWhiteSpace(config.UiFontFamily))
			{
				OZnyFbr0XNW = config.UiFontFamily.Trim();
			}
		}
		catch
		{
			bTQyFHPQaJL = null;
			OZnyFbr0XNW = "";
			RPVyFypCLAQ = 1f;
		}
	}

	[SpecialName]
	public static string ePYyifRLVn8()
	{
		object obj = bTQyFHPQaJL?.Name;
		if (obj == null)
		{
			if (OZnyFbr0XNW.Length <= 0)
			{
				return "Microsoft YaHei UI";
			}
			obj = OZnyFbr0XNW;
		}
		return (string)obj;
	}

	public static Font B4KyiA3rHH5(string P_0, float P_1, float P_2, FontStyle P_3 = FontStyle.Regular)
	{
		float num = P_1 * 1.3333334f * ((P_0 == "Microsoft YaHei UI") ? RPVyFypCLAQ : 1f);
		if (num > P_2)
		{
			num = P_2;
		}
		FontFamily fontFamily = bTQyFHPQaJL;
		if (fontFamily != null)
		{
			try
			{
				return new Font(fontFamily, num, P_3, GraphicsUnit.Pixel);
			}
			catch
			{
			}
		}
		string familyName = ((OZnyFbr0XNW.Length > 0) ? OZnyFbr0XNW : P_0);
		return new Font(familyName, num, P_3, GraphicsUnit.Pixel);
	}

	public static Font Xi3yi1K7ByU(string P_0, float P_1, FontStyle P_2 = FontStyle.Regular)
	{
		if (P_0 != "Microsoft YaHei UI")
		{
			return new Font(P_0, P_1 * 1.3333334f, P_2, GraphicsUnit.Pixel);
		}
		float emSize = P_1 * 1.3333334f * RPVyFypCLAQ;
		FontFamily fontFamily = bTQyFHPQaJL;
		if (fontFamily != null)
		{
			try
			{
				return new Font(fontFamily, emSize, P_2, GraphicsUnit.Pixel);
			}
			catch
			{
			}
		}
		string familyName = ((OZnyFbr0XNW.Length > 0) ? OZnyFbr0XNW : P_0);
		return new Font(familyName, emSize, P_2, GraphicsUnit.Pixel);
	}
}
