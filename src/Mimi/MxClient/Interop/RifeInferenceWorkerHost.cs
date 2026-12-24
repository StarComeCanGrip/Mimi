using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Mimi.Deobfuscation;

using MxClient.Interop;


namespace MxClient.Interop;

internal static class RifeInferenceWorkerHost
{
	[CompilerGenerated]
	private sealed class CallbackScope19_0
	{
		public string ih60pM1JhMN;

		public CallbackScope19_0()
		{
		}

		static CallbackScope19_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static string? e3mgMFncb1R;

	private static bool bxWgM7bba9P;

	private static FileStream? c50gMnq1lys;

	private static readonly Lazy<bool> Yc7gMaC3NNn;

	private static readonly Lazy<bool> waFgM37U6hN;

	[SpecialName]
	internal static bool AGbgMJ2hRL1()
	{
		return Yc7gMaC3NNn.Value;
	}

	[SpecialName]
	internal static bool REBgMYYqurU()
	{
		if (!AGbgMJ2hRL1())
		{
			return RifeComponentInstaller.ljjgMETT71B();
		}
		return true;
	}

	[SpecialName]
	internal static bool KP5gMer8Kwv()
	{
		if (!AGbgMJ2hRL1())
		{
			return RifeComponentInstaller.ljjgMETT71B();
		}
		return waFgM37U6hN.Value;
	}

	internal static void Vx5gMxXkLEV(string P_0)
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tianji", "rife-diagnostic.log");
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path, $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} {P_0}{Environment.NewLine}");
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	internal static int nymgMc03ufO(string[] P_0)
	{
		if (P_0.Length != 3 || !uint.TryParse(P_0[2], out var result) || result == 0 || !P_0[1].StartsWith($"Local\\Tianji.Rife.{result}.", StringComparison.Ordinal))
		{
			return 2;
		}
		try
		{
			T8TgM533tod(32771u);
			string text = v3KgM8JpYjy();
			return (text == null) ? 3 : IYdgMrjf3MD(P_0[1], result, text);
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			return ((ex is DllNotFoundException || ex is EntryPointNotFoundException || ex is BadImageFormatException) ? 1 : 0) != 0;
		}).Invoke())
		{
			return 3;
		}
	}

	[DllImport("TianjiRifeDisplay.dll", CharSet = CharSet.Unicode, EntryPoint = "rife_run_inference_worker", ExactSpelling = true)]
	private static extern int IYdgMrjf3MD(string P_0, uint P_1, string P_2);

	[DllImport("kernel32.dll", EntryPoint = "SetErrorMode", ExactSpelling = true)]
	private static extern uint T8TgM533tod(uint P_0);

	public static bool A4bgMLVT1vI()
	{
		bool result;
		try
		{
			string systemDirectory = Environment.SystemDirectory;
			string[] array = new string[4] { "msvcp140.dll", "vcruntime140.dll", "vcruntime140_1.dll", "vcomp140.dll" };
			int num = 0;
			while (true)
			{
				if (num < array.Length)
				{
					string path = array[num];
					if (!File.Exists(Path.Combine(systemDirectory, path)))
					{
						result = false;
						break;
					}
					num++;
					continue;
				}
				result = true;
				break;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static string? v3KgM8JpYjy()
	{
		if (e3mgMFncb1R == null)
		{
			try
			{
				using Stream stream = Type.GetTypeFromHandle(typeof(global::MxClient.Interop.RifeInferenceWorkerHost).TypeHandle).Assembly.GetManifestResourceStream("Tianji.RifeRuntime");
				if (stream == null)
				{
					FileStream fileStream;
					string text = RifeComponentInstaller.fA2gozT79fU(out fileStream);
					if (text == null)
					{
						return null;
					}
					try
					{
						Qd3gMO9PcSb(text);
						c50gMnq1lys = fileStream;
						return text;
					}
					finally
					{
						if (c50gMnq1lys == null)
						{
							fileStream?.Dispose();
						}
					}
				}
				string path = Convert.ToHexString(SHA256.HashData(stream));
				string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tianji", "rife-runtime-v2");
				string text3 = Path.Combine(text2, path);
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text2);
					string text4 = Path.Combine(text2, ".extract-" + Guid.NewGuid().ToString("N"));
					try
					{
						stream.Position = 0L;
						using ZipArchive source = new ZipArchive(stream, ZipArchiveMode.Read);
						source.ExtractToDirectory(text4);
						if (!IuQgMDhLGnf(text4))
						{
							return null;
						}
						try
						{
							Directory.Move(text4, text3);
						}
						catch (System.Exception obj) when (obj is IOException && IuQgMDhLGnf(text3))
						{
						}
					}
					finally
					{
						if (Directory.Exists(text4))
						{
							Directory.Delete(text4, recursive: true);
						}
					}
				}
				else
				{
				}
				if (!IuQgMDhLGnf(text3))
				{
					return null;
				}
				Qd3gMO9PcSb(text3);
				return text3;
			}
			catch
			{
				return null;
			}
		}
		if (c50gMnq1lys != null && !RifeComponentInstaller.ljjgMETT71B())
		{
			return null;
		}
		return e3mgMFncb1R;
	}

	private static void Qd3gMO9PcSb(string P_0)
	{
		if (!bxWgM7bba9P)
		{
			CallbackScope19_0 CS_0024_003C_003E8__locals3 = new CallbackScope19_0();
			CS_0024_003C_003E8__locals3.ih60pM1JhMN = Path.Combine(P_0, "TianjiRifeDisplay.dll");
			NativeLibrary.SetDllImportResolver(Type.GetTypeFromHandle(typeof(global::MxClient.Interop.RifeInferenceWorkerHost).TypeHandle).Assembly, delegate(string name, Assembly _, DllImportSearchPath? _)
			{
				return ((!string.Equals(name, "TianjiRifeDisplay", StringComparison.OrdinalIgnoreCase) && !string.Equals(name, "TianjiRifeDisplay.dll", StringComparison.OrdinalIgnoreCase)) || !File.Exists(CS_0024_003C_003E8__locals3.ih60pM1JhMN)) ? IntPtr.Zero : NativeLibrary.Load(CS_0024_003C_003E8__locals3.ih60pM1JhMN);
			});
			bxWgM7bba9P = true;
		}
		e3mgMFncb1R = P_0;
	}

	private static bool IuQgMDhLGnf(string P_0)
	{
		if (File.Exists(Path.Combine(P_0, "TianjiRifeDisplay.dll")) && File.Exists(Path.Combine(P_0, "TianjiRife.dll")) && File.Exists(Path.Combine(P_0, "ncnn.dll")) && File.Exists(Path.Combine(P_0, "rife-v4.6", "flownet.bin")))
		{
			return File.Exists(Path.Combine(P_0, "rife-v4.6", "flownet.param"));
		}
		return false;
	}

	static RifeInferenceWorkerHost()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Yc7gMaC3NNn = new Lazy<bool>(delegate
		{
			int num = 1;
			Stream manifestResourceStream = default(Stream);
			while (true)
			{
				switch (num)
				{
				case 989:
					continue;
				case 0:
					break;
				default:
					manifestResourceStream = Type.GetTypeFromHandle(typeof(global::MxClient.Interop.RifeInferenceWorkerHost).TypeHandle).Assembly.GetManifestResourceStream("Tianji.RifeRuntime");
					break;
				}
				break;
			}
			try
			{
				return manifestResourceStream != null;
			}
			finally
			{
				((IDisposable)manifestResourceStream)?.Dispose();
			}
		});
		waFgM37U6hN = new Lazy<bool>(delegate
		{
			try
			{
				using Stream stream = Type.GetTypeFromHandle(typeof(global::MxClient.Interop.RifeInferenceWorkerHost).TypeHandle).Assembly.GetManifestResourceStream("Tianji.RifeRuntime");
				if (stream == null)
				{
					return false;
				}
				using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
				if (zipArchive.GetEntry("rife-v4.22-lite/flownet.bin") == null)
				{
					return false;
				}
				return zipArchive.GetEntry("rife-v4.22-lite/flownet.param") != null;
			}
			catch (InvalidDataException)
			{
				return false;
			}
		});
	}
}
