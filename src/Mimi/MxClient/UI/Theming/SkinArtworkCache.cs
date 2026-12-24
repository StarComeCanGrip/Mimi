using System;
using System.Buffers.Binary;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Mimi.Deobfuscation;
using MxClient.Core;

namespace MxClient.UI.Theming;

internal static class SkinArtworkCache
{
	private static readonly ImageAttributes pvayIuac2EG;

	private static Image? D0fyIK1axHr;

	[CompilerGenerated]
	private static string sQ7yIPiXtGK;

	[CompilerGenerated]
	private static byte[]? xUNyIG5CY6S;

	[CompilerGenerated]
	private static string goYyI6e4DOX;

	public static readonly Color AZwyIo4Xbju;

	public static readonly Color mDTyIMDo0EX;

	public static readonly Color V0YyIS5Uq2r;

	public static readonly Color wxbyIxkDves;

	public static readonly Color xZoyIcOGec0;

	public static readonly Color wnGyIr0ym9b;

	public static readonly Color aKcyI5qy02P;

	public static readonly Color SjUyILSI3YO;

	public static readonly Color TxiyI8JXXrq;

	public static readonly Color i7pyIOWucQq;

	public static byte[]? Sr4ylTGPJAs
	{
		[CompilerGenerated]
		get
		{
			return xUNyIG5CY6S;
		}
		[CompilerGenerated]
		private set
		{
			xUNyIG5CY6S = value;
		}
	}

	internal static string ChromeStyle
	{
		[CompilerGenerated]
		private get
		{
			return goYyI6e4DOX;
		}
		[CompilerGenerated]
		set
		{
			goYyI6e4DOX = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static string fwOyl29d6Hm()
	{
		return sQ7yIPiXtGK;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void yyKyl9yNj8B(string P_0)
	{
		sQ7yIPiXtGK = P_0;
	}

	[SpecialName]
	public static bool UFbylf2EXXC()
	{
		if (Sr4ylTGPJAs != null)
		{
			return !ClientThemeManager.DGayE0bpXES;
		}
		return false;
	}

	[SpecialName]
	public static bool uaEyIbWa6ZU()
	{
		if (Sr4ylTGPJAs != null && ClientThemeManager.DGayE0bpXES)
		{
			return ChromeStyle == "frost-scroll";
		}
		return false;
	}

	[SpecialName]
	public static bool dHOyIgg2pdt()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return uaEyIbWa6ZU();
		}
		return false;
	}

	[SpecialName]
	public static bool UNjyI0DuBVr()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return UFbylf2EXXC();
		}
		return false;
	}

	private static string Fg9ylUOvhgM(string P_0, string? configDir)
	{
		return Path.Combine(configDir ?? AppConfig.OwnDir, "skin-artwork", P_0 + ".jpg");
	}

	internal static byte[]? HqeylmQdo7a(string? P_0, string? P_1 = null)
	{
		if (P_0 == null || P_0.Length != 64 || !P_0.All(Uri.IsHexDigit))
		{
			return null;
		}
		try
		{
			FileInfo fileInfo = new FileInfo(Fg9ylUOvhgM(P_0, P_1));
			bool flag = !fileInfo.Exists;
			if (!flag)
			{
				long length = fileInfo.Length;
				bool flag2 = ((length < 4 || length > 2000000) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				return null;
			}
			byte[] array = File.ReadAllBytes(fileInfo.FullName);
			return Convert.ToHexString(SHA256.HashData(array)).Equals(P_0, StringComparison.OrdinalIgnoreCase) ? array : null;
		}
		catch
		{
			return null;
		}
	}

	internal static bool LKZyltabq6T(string? P_0, out string id, string? P_2)
	{
		id = "";
		if (string.IsNullOrEmpty(P_0) || P_0.Length > 3000000)
		{
			return false;
		}
		byte[] array = Convert.FromBase64String(P_0);
		bool result = false;
		using (Image image = TWpylCw86bq(array))
		{
			if (image != null)
			{
				string text = Convert.ToHexString(SHA256.HashData(array));
				string text2 = Fg9ylUOvhgM(text, P_2);
				Directory.CreateDirectory(Path.GetDirectoryName(text2));
				if (HqeylmQdo7a(text, P_2) == null)
				{
					string text3 = text2 + "." + Guid.NewGuid().ToString("N") + ".tmp";
					try
					{
						File.WriteAllBytes(text3, array);
						File.Move(text3, text2, overwrite: true);
					}
					finally
					{
						if (File.Exists(text3))
						{
							File.Delete(text3);
						}
					}
				}
				id = text;
				result = true;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	internal static void OTRylwHkvmn(string? P_0, string? P_1 = null)
	{
		if (P_0 == null)
		{
			P_0 = "";
		}
		if (!(P_0 == fwOyl29d6Hm()))
		{
			byte[] array = HqeylmQdo7a(P_0, P_1);
			Image image = ((array == null) ? null : TWpylCw86bq(array));
			D0fyIK1axHr?.Dispose();
			D0fyIK1axHr = image;
			Sr4ylTGPJAs = ((image == null) ? null : array);
			yyKyl9yNj8B((image == null) ? "" : P_0);
		}
	}

	private static Image? TWpylCw86bq(byte[] P_0)
	{
		int num = P_0.Length;
		bool flag = ((num < 4 || num > 2000000) ? true : false);
		if (!flag && P_0[0] == byte.MaxValue && P_0[1] == 216 && zxlylhi5dB1(P_0))
		{
			Image result;
			try
			{
				using MemoryStream stream = new MemoryStream(P_0);
				using Image image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
				object obj;
				if (image.RawFormat.Guid == ImageFormat.Jpeg.Guid)
				{
					num = image.Width;
					if (num >= 480 && num <= 2048)
					{
						num = image.Height;
						if (num >= 280 && num <= 2048)
						{
							obj = new Bitmap(image);
							goto IL_00eb;
						}
					}
				}
				obj = null;
				goto IL_00eb;
				IL_00eb:
				result = (Image)obj;
			}
			catch
			{
				result = null;
			}
			return result;
		}
		return null;
	}

	private static bool zxlylhi5dB1(ReadOnlySpan<byte> P_0)
	{
		int i = 2;
		int num2;
		while (true)
		{
			if (i + 3 >= P_0.Length || P_0[i++] != byte.MaxValue)
			{
				return false;
			}
			for (; i < P_0.Length && P_0[i] == byte.MaxValue; i++)
			{
			}
			if (i + 2 >= P_0.Length)
			{
				return false;
			}
			byte b = P_0[i++];
			if ((uint)(b - 217) <= 1u)
			{
				return false;
			}
			ref ReadOnlySpan<byte> reference = ref P_0;
			int num = i;
			num2 = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(num, reference.Length - num));
			if (num2 >= 2 && num2 <= P_0.Length - i)
			{
				if (b >= 192 && b <= 207 && b != 196 && b != 200 && b != 204)
				{
					break;
				}
				i += num2;
				continue;
			}
			return false;
		}
		if (num2 >= 8)
		{
			ref ReadOnlySpan<byte> reference = ref P_0;
			int num = i + 3;
			ushort num3 = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(num, reference.Length - num));
			if (num3 >= 280 && num3 <= 2048)
			{
				reference = ref P_0;
				num = i + 5;
				num3 = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(num, reference.Length - num));
				if (num3 < 480)
				{
					return false;
				}
				return num3 <= 2048;
			}
		}
		return false;
	}

	internal static Color n1gylXg29bO(Color P_0)
	{
		if (!UFbylf2EXXC())
		{
			return P_0;
		}
		int num = P_0.ToArgb();
		if (num <= -789517)
		{
			if (num <= -986896)
			{
				if (num == -1447447 || num == -986896)
				{
					goto IL_008c;
				}
			}
			else if (num == -855310 || num == -789517)
			{
				goto IL_008c;
			}
		}
		else if (num <= -328966)
		{
			if (num == -394759 || num == -328966)
			{
				goto IL_00f3;
			}
		}
		else if (num == -131587 || num == -65794)
		{
			goto IL_00f3;
		}
		Color result = P_0;
		goto IL_0101;
		IL_008c:
		result = AZwyIo4Xbju;
		goto IL_0101;
		IL_00f3:
		result = mDTyIMDo0EX;
		goto IL_0101;
		IL_0101:
		return result;
	}

	internal static Color HRfylRMcJqj(Color P_0)
	{
		Color color;
		if (UFbylf2EXXC())
		{
			int num = P_0.ToArgb();
			if (num > -5921371)
			{
				if (num != -4605511 && num != -3092272 && num != -2302756)
				{
					goto IL_009b;
				}
				color = Color.FromArgb(183, 201, 204);
			}
			else
			{
				if (num != -6578006 && num != -5921371)
				{
					goto IL_009b;
				}
				color = Color.FromArgb(145, 171, 176);
			}
			goto IL_00ac;
		}
		Color result = P_0;
		goto IL_00a6;
		IL_00ac:
		result = color;
		goto IL_00a6;
		IL_00a6:
		return result;
		IL_009b:
		color = P_0;
		goto IL_00ac;
	}

	private static ImageAttributes UVnylQRxdMk()
	{
		ImageAttributes imageAttributes = new ImageAttributes();
		imageAttributes.SetColorMatrix(new ColorMatrix
		{
			Matrix33 = 0.25f
		});
		return imageAttributes;
	}

	public static void EZ3ylNicByL(Graphics P_0, Rectangle P_1)
	{
		if (!ClientSkinPalette.HasSkin && (UFbylf2EXXC() || uaEyIbWa6ZU()))
		{
			Image d0fyIK1axHr = D0fyIK1axHr;
			if (d0fyIK1axHr != null && P_1.Width > 0 && P_1.Height > 0)
			{
				int num = ((P_1.Width < 280) ? (d0fyIK1axHr.Width / 2) : d0fyIK1axHr.Width);
				int srcHeight = Math.Clamp((int)Math.Round((double)num * (double)P_1.Height / (double)P_1.Width), 1, d0fyIK1axHr.Height / 2);
				P_0.DrawImage(d0fyIK1axHr, P_1, 0, d0fyIK1axHr.Height / 12, num, srcHeight, GraphicsUnit.Pixel, pvayIuac2EG);
			}
		}
	}

	static SkinArtworkCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		pvayIuac2EG = UVnylQRxdMk();
		sQ7yIPiXtGK = "";
		while (true)
		{
			goYyI6e4DOX = "";
			while (true)
			{
				AZwyIo4Xbju = Color.FromArgb(228, 237, 242);
				while (true)
				{
					mDTyIMDo0EX = Color.FromArgb(246, 248, 247);
					while (true)
					{
						IL_0070:
						V0YyIS5Uq2r = Color.FromArgb(76, 108, 112);
						int num = 3;
						while (true)
						{
							IL_0089:
							int num2 = num;
							while (true)
							{
								switch (num2)
								{
								case 0:
									break;
								case 2:
									goto IL_0070;
								case 3:
									wxbyIxkDves = Color.FromArgb(149, 76, 86);
									goto case 5;
								case 4:
									TxiyI8JXXrq = Color.FromArgb(119, 101, 79);
									goto case 6;
								case 6:
									i7pyIOWucQq = Color.FromArgb(242, 233, 215);
									return;
								case 5:
									xZoyIcOGec0 = Color.FromArgb(16, 28, 42);
									wnGyIr0ym9b = Color.FromArgb(34, 51, 69);
									num = 16;
									goto IL_0089;
								case 7:
									return;
								case 16:
									aKcyI5qy02P = Color.FromArgb(49, 67, 83);
									SjUyILSI3YO = Color.FromArgb(216, 184, 131);
									goto case 4;
								case 996:
									continue;
								case 1:
									goto end_IL_0050;
								default:
									goto end_IL_01d2;
								}
								break;
							}
							break;
						}
						break;
					}
					continue;
					end_IL_0050:
					break;
				}
				continue;
				end_IL_01d2:
				break;
			}
		}
	}
}
