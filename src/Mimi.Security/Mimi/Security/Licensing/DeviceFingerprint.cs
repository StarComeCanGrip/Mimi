using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Mimi.Security.Deobfuscation;

using Microsoft.Win32;

namespace Mimi.Security.Licensing;

public static class DeviceFingerprint
{
	public const string Prefix = "tj1:";

	private static readonly byte[] kI90uwIYqt;

	public static string Current()
	{
		return Compute(Collect());
	}

	public static string Compute(DeviceComponents components)
	{
		string s = string.Join("|", components.MachineGuid.Trim().ToLowerInvariant(), components.MachineName.Trim().ToLowerInvariant(), components.UserName.Trim().ToLowerInvariant(), components.VolumeSerial.Trim().ToLowerInvariant());
		using HMACSHA256 hMACSHA = new HMACSHA256(kI90uwIYqt);
		byte[] inArray = hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(s));
		return "tj1:" + Convert.ToHexString(inArray).Substring(0, 24).ToLowerInvariant();
	}

	public static string Legacy()
	{
		return LegacyFor(Environment.MachineName, Environment.UserName);
	}

	public static string LegacyFor(string machineName, string userName)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(machineName + "|" + userName))).Substring(0, 12);
	}

	public static DeviceComponents Collect()
	{
		string machineGuid = "";
		try
		{
			if (OperatingSystem.IsWindows())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Cryptography");
				machineGuid = (registryKey?.GetValue("MachineGuid") as string) ?? "";
			}
		}
		catch
		{
		}
		string volumeSerial = "";
		try
		{
			if (eRQ02vkb7m(Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\", null, 0, out var num, out var _, out var _, null, 0))
			{
				volumeSerial = num.ToString("X8");
			}
		}
		catch
		{
		}
		return new DeviceComponents(machineGuid, Environment.MachineName, Environment.UserName, volumeSerial);
	}

	public static bool LooksValid(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (value.StartsWith("tj1:", StringComparison.Ordinal))
		{
			int length = "tj1:".Length;
			string text = value.Substring(length, value.Length - length);
			if (text.Length == 24)
			{
				return text.All(delegate(char ch)
				{
					if (ch < 'a')
					{
						if (ch >= '0' && ch <= '9')
						{
							goto IL_000d;
						}
					}
					else if (ch <= 'f')
					{
						goto IL_000d;
					}
					return false;
					IL_000d:
					return true;
				});
			}
			return false;
		}
		return false;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetVolumeInformation", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool eRQ02vkb7m(string rootPathName, StringBuilder? P_1, int P_2, out uint P_3, out uint P_4, out uint P_5, StringBuilder? P_6, int P_7);

	static DeviceFingerprint()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		kI90uwIYqt = SHA256.HashData(Encoding.UTF8.GetBytes("tianji-device-fingerprint-v1"));
	}
}
