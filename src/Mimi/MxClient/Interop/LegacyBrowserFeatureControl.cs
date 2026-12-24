using System;
using System.IO;
using Mimi.Deobfuscation;
using Microsoft.Win32;

namespace MxClient.Interop;

internal static class LegacyBrowserFeatureControl
{

	public static void Yb86uOd76T(int P_0 = 11001)
	{
		try
		{
			string fileName = Path.GetFileName(Environment.ProcessPath ?? "Mimi.exe");
			using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Internet Explorer\\Main\\FeatureControl\\FEATURE_BROWSER_EMULATION");
			registryKey?.SetValue(fileName, P_0, RegistryValueKind.DWord);
			using RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Internet Explorer\\Main\\FeatureControl\\FEATURE_FLASH_ALLOW_OVERRIDE");
			registryKey2?.SetValue(fileName, 1, RegistryValueKind.DWord);
		}
		catch
		{
		}
	}

	static LegacyBrowserFeatureControl()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
