using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Mimi.Deobfuscation;
using MxClient.Core;

using MxClient.Core.Resources;

namespace MxClient.UI.Wallpaper;

internal static class SceneBackgroundStore
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public Image Jl60FvFt23N;

		public CallbackScope2_0()
		{
		}

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[SpecialName]
	private static string Ijryd2R7sOE()
	{
		return Path.Combine(AppConfig.OwnDir, "scene-background");
	}

	internal static byte[] HLFydRFN5B4(string P_0)
	{
		CallbackScope2_0 CS_0024_003C_003E8__locals16 = new CallbackScope2_0();
		if (P_0.StartsWith("\\\\", StringComparison.Ordinal) || new Uri(Path.GetFullPath(P_0)).IsUnc)
		{
			throw new InvalidDataException("请选择本机磁盘中的图片");
		}
		string text = Path.GetExtension(P_0).ToLowerInvariant();
		bool flag;
		switch (text)
		{
		case ".png":
		case ".jpg":
		case ".jpeg":
			flag = true;
			break;
		default:
			if (text == ".bmp")
			{
				goto case ".png";
			}
			flag = false;
			break;
		}
		if (!flag)
		{
			throw new InvalidDataException("支持PNG、JPEG和BMP静态图片");
		}
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		long length = fileStream.Length;
		if (length > 0 && length <= 16777216)
		{
			flag = false;
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			throw new InvalidDataException("图片需小于16MB");
		}
		CS_0024_003C_003E8__locals16.Jl60FvFt23N = Image.FromStream(fileStream, useEmbeddedColorManagement: false, validateImageData: true);
		try
		{
			int width = CS_0024_003C_003E8__locals16.Jl60FvFt23N.Width;
			flag = ((width <= 0 || width > 8192) ? true : false);
			bool flag2 = flag;
			if (!flag2)
			{
				int height = CS_0024_003C_003E8__locals16.Jl60FvFt23N.Height;
				bool flag3 = ((height <= 0 || height > 8192) ? true : false);
				flag2 = flag3;
			}
			if (flag2 || (long)CS_0024_003C_003E8__locals16.Jl60FvFt23N.Width * (long)CS_0024_003C_003E8__locals16.Jl60FvFt23N.Height > 24000000 || CS_0024_003C_003E8__locals16.Jl60FvFt23N.FrameDimensionsList.Any((Guid id) => CS_0024_003C_003E8__locals16.Jl60FvFt23N.GetFrameCount(new FrameDimension(id)) > 1))
			{
				throw new InvalidDataException("请选择尺寸适中的单帧图片");
			}
			using Bitmap bitmap = new Bitmap(960, 560, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.Clear(Color.FromArgb(24, 32, 43));
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				double num4 = Math.Max((double)bitmap.Width / (double)CS_0024_003C_003E8__locals16.Jl60FvFt23N.Width, (double)bitmap.Height / (double)CS_0024_003C_003E8__locals16.Jl60FvFt23N.Height);
				graphics.DrawImage(rect: new RectangleF((float)(((double)bitmap.Width - (double)CS_0024_003C_003E8__locals16.Jl60FvFt23N.Width * num4) / 2.0), (float)(((double)bitmap.Height - (double)CS_0024_003C_003E8__locals16.Jl60FvFt23N.Height * num4) / 2.0), (float)((double)CS_0024_003C_003E8__locals16.Jl60FvFt23N.Width * num4), (float)((double)CS_0024_003C_003E8__locals16.Jl60FvFt23N.Height * num4)), image: CS_0024_003C_003E8__locals16.Jl60FvFt23N);
			}
			using MemoryStream memoryStream = new MemoryStream();
			bitmap.Save(memoryStream, ImageFormat.Png);
			byte[] array = memoryStream.ToArray();
			if (!NavigationIconValidator.w2fgGDAFMXi(array))
			{
				throw new InvalidDataException("图片转换后过大");
			}
			return array;
		}
		finally
		{
			if (CS_0024_003C_003E8__locals16.Jl60FvFt23N != null)
			{
				((IDisposable)CS_0024_003C_003E8__locals16.Jl60FvFt23N).Dispose();
			}
		}
	}

	internal static string WGkydQKtLx1(byte[] P_0)
	{
		if (!NavigationIconValidator.w2fgGDAFMXi(P_0))
		{
			throw new InvalidDataException("图片格式不兼容");
		}
		string text = Convert.ToHexString(SHA256.HashData(P_0)).ToLowerInvariant() + ".png";
		Directory.CreateDirectory(Ijryd2R7sOE());
		string text2 = Path.Combine(Ijryd2R7sOE(), text);
		string text3 = text2 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			File.WriteAllBytes(text3, P_0);
			File.Move(text3, text2, overwrite: true);
			return text;
		}
		finally
		{
			try
			{
				File.Delete(text3);
			}
			catch (IOException)
			{
			}
		}
	}

	internal static byte[] bKXydNY7VUi(string P_0)
	{
		if (!NavigationIconValidator.PHvgGOnuSrR(P_0))
		{
			throw new InvalidDataException("图片编号不兼容");
		}
		string text = Path.Combine(Ijryd2R7sOE(), P_0);
		if (new FileInfo(text).Length > 3145728)
		{
			throw new InvalidDataException("图片过大");
		}
		byte[] array = File.ReadAllBytes(text);
		if (!NavigationIconValidator.w2fgGDAFMXi(array) || Convert.ToHexString(SHA256.HashData(array)).ToLowerInvariant() + ".png" != P_0)
		{
			throw new InvalidDataException("图片已损坏，请重新选择");
		}
		return array;
	}

	static SceneBackgroundStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
