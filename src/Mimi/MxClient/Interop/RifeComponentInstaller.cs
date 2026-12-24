using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Mimi.Deobfuscation;

namespace MxClient.Interop;

internal static class RifeComponentInstaller
{
	private static readonly (string, string)[] wvUgMKo16Oy;

	private static readonly string nYsgMPFN3oK;

	private static readonly string u4VgMG4sWBq;

	private static readonly string nJpgM6gxaNE;

	private static readonly string vX8gMoDiRLr;

	[SpecialName]
	internal static bool ljjgMETT71B()
	{
		return File.Exists(nJpgM6gxaNE);
	}

	internal static void dwNgofpTFKY(string P_0)
	{
		using FileStream fileStream = File.OpenRead(P_0);
		if (fileStream.Length == 22541156 && !(Convert.ToHexString(SHA256.HashData(fileStream)) != "B2CC39DFED8A590068DDD4768F59883E30C6928D7B08EE2619F693B02A0D7A54"))
		{
			Directory.CreateDirectory(nYsgMPFN3oK);
			using (K7ogMgOKi6m())
			{
				if (!File.Exists(vX8gMoDiRLr))
				{
					using (File.Create(vX8gMoDiRLr))
					{
					}
				}
				if (!tkQgM060wKN())
				{
					using (File.Open(vX8gMoDiRLr, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
					{
						string text = Path.Combine(nYsgMPFN3oK, ".install-" + Guid.NewGuid().ToString("N"));
						try
						{
							fileStream.Position = 0L;
							using ZipArchive source = new ZipArchive(fileStream, ZipArchiveMode.Read);
							source.ExtractToDirectory(text);
							if (Directory.Exists(u4VgMG4sWBq))
							{
								Directory.Delete(u4VgMG4sWBq, recursive: true);
							}
							Directory.Move(text, u4VgMG4sWBq);
						}
						finally
						{
							if (Directory.Exists(text))
							{
								Directory.Delete(text, recursive: true);
							}
						}
					}
				}
				if (!ljjgMETT71B())
				{
					File.WriteAllText(nJpgM6gxaNE, "");
				}
				return;
			}
		}
		throw new InvalidDataException("组件包与当前奶龙版本不匹配，或文件已损坏。");
	}

	internal static string? fA2gozT79fU(out FileStream? P_0)
	{
		P_0 = null;
		if (ljjgMETT71B())
		{
			FileStream fileStream = File.Open(vX8gMoDiRLr, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				if (ljjgMETT71B() && tkQgM060wKN())
				{
					P_0 = fileStream;
					return u4VgMG4sWBq;
				}
				return null;
			}
			finally
			{
				if (P_0 == null)
				{
					fileStream.Dispose();
				}
			}
		}
		return null;
	}

	internal static bool diigMb0hrZn()
	{
		if (!Directory.Exists(nYsgMPFN3oK))
		{
			return true;
		}
		using (K7ogMgOKi6m())
		{
			File.Delete(nJpgM6gxaNE);
			return rFvgMHjbher();
		}
	}

	internal static void yTUgMy9HgQV()
	{
		if (!Directory.Exists(u4VgMG4sWBq) || ljjgMETT71B())
		{
			return;
		}
		try
		{
			using (K7ogMgOKi6m())
			{
				if (!ljjgMETT71B())
				{
					rFvgMHjbher();
				}
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private static FileStream K7ogMgOKi6m()
	{
		return File.Open(Path.Combine(nYsgMPFN3oK, "change.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
	}

	private static bool rFvgMHjbher()
	{
		if (Directory.Exists(u4VgMG4sWBq))
		{
			try
			{
				using (File.Open(vX8gMoDiRLr, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
				{
					Directory.Delete(u4VgMG4sWBq, recursive: true);
					return true;
				}
			}
			catch (IOException)
			{
				return false;
			}
			catch (UnauthorizedAccessException)
			{
				return false;
			}
		}
		return true;
	}

	private static bool tkQgM060wKN()
	{
		(string, string)[] array = wvUgMKo16Oy;
		int num = 0;
		while (true)
		{
			if (num >= array.Length)
			{
				return true;
			}
			(string, string) tuple = array[num];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string path = Path.Combine(u4VgMG4sWBq, item);
			if (!File.Exists(path))
			{
				break;
			}
			using (FileStream source = File.OpenRead(path))
			{
				if (Convert.ToHexString(SHA256.HashData(source)) != item2)
				{
					return false;
				}
			}
			num++;
		}
		return false;
	}

	static RifeComponentInstaller()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		wvUgMKo16Oy = new(string, string)[7]
		{
			("TianjiRifeDisplay.dll", "6B314F7368E5B81B728BCD65304D091D9D01DC7176134DE4A8FD5D4A68933ECE"),
			("TianjiRife.dll", "626B491BB4E871439A215A6B114182C354F44376BF13D4D18039A5651691E5D2"),
			("ncnn.dll", "539B53BCE53C662123B0737708068796201EEC233F7857AC244C1F96C84457DA"),
			("rife-v4.6/flownet.bin", "F334ED2260149CE0188A6DCF049844E8B0CDD912E01CBCFB63553157D2508958"),
			("rife-v4.6/flownet.param", "28DF14D57A225725EE5386F52EBA422488450D37C9F40800ED4F62E8BA846692"),
			("rife-v4.22-lite/flownet.bin", "792DA5D62937199886BF8BB781AB8E0EDDF663854D57E4A43CD7B32E4E81B29B"),
			("rife-v4.22-lite/flownet.param", "091119E19A5891A5477DE8F90B3C9E979BAECE5EE57C27D4E4138A6CC2552CC3")
		};
		nYsgMPFN3oK = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tianji", "rife-components-v1");
		u4VgMG4sWBq = Path.Combine(nYsgMPFN3oK, "B2CC39DFED8A590068DDD4768F59883E30C6928D7B08EE2619F693B02A0D7A54");
		nJpgM6gxaNE = u4VgMG4sWBq + ".enabled";
		vX8gMoDiRLr = u4VgMG4sWBq + ".use";
	}
}
