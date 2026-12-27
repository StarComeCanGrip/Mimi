using System;
using System.IO;
using System.Runtime.InteropServices;

namespace MxClient.Core.Media;

public sealed partial class GameRecorder
{
	private static class ComVTableAccess
	{
		private unsafe static nint Slot(nint obj, int i)
		{
			return *(nint*)((nint)(*(IntPtr*)obj) + (nint)i * (nint)sizeof(nint));
		}

		public unsafe static int sWu0kFTEqxM(nint P_0, int P_1)
		{
			return ((delegate* unmanaged[Stdcall]<nint, int>)Slot(P_0, P_1))(P_0);
		}

		public unsafe static int w1B0k77jQFW(nint P_0, int P_1, uint P_2)
		{
			return ((delegate* unmanaged[Stdcall]<nint, uint, int>)Slot(P_0, P_1))(P_0, P_2);
		}

		public unsafe static int YH90knww2iN(nint P_0, int P_1, long P_2)
		{
			return ((delegate* unmanaged[Stdcall]<nint, long, int>)Slot(P_0, P_1))(P_0, P_2);
		}

		public unsafe static int Nx20kayCGBo(nint P_0, int P_1, nint P_2)
		{
			return ((delegate* unmanaged[Stdcall]<nint, nint, int>)Slot(P_0, P_1))(P_0, P_2);
		}

		public unsafe static int TP70k3OcNg6(nint P_0, int P_1, uint P_2, nint P_3)
		{
			return ((delegate* unmanaged[Stdcall]<nint, uint, nint, int>)Slot(P_0, P_1))(P_0, P_2, P_3);
		}

		public unsafe static int ISm0kVYCF0L(nint P_0, Guid P_1, uint P_2)
		{
			return ((delegate* unmanaged[Stdcall]<nint, Guid*, uint, int>)Slot(P_0, 21))(P_0, &P_1, P_2);
		}

		public unsafe static int hAh0klIQHjD(nint P_0, Guid P_1, ulong P_2)
		{
			return ((delegate* unmanaged[Stdcall]<nint, Guid*, ulong, int>)Slot(P_0, 22))(P_0, &P_1, P_2);
		}

		public unsafe static int n2x0kI5vee3(nint P_0, Guid P_1, Guid P_2)
		{
			return ((delegate* unmanaged[Stdcall]<nint, Guid*, Guid*, int>)Slot(P_0, 24))(P_0, &P_1, &P_2);
		}

		public unsafe static int Lock(nint buf, out nint data)
		{
			nint num = 0;
			uint num2 = 0u;
			uint num3 = 0u;
			int result = ((delegate* unmanaged[Stdcall]<nint, nint*, uint*, uint*, int>)Slot(buf, 3))(buf, &num, &num2, &num3);
			data = num;
			return result;
		}

		public unsafe static int AddStream(nint w, nint type, out uint index)
		{
			uint num = 0u;
			int result = ((delegate* unmanaged[Stdcall]<nint, nint, uint*, int>)Slot(w, 3))(w, type, &num);
			index = num;
			return result;
		}

		public unsafe static int fBG0kWIkB3J(nint P_0, uint P_1, nint P_2, nint P_3)
		{
			return ((delegate* unmanaged[Stdcall]<nint, uint, nint, nint, int>)Slot(P_0, 4))(P_0, P_1, P_2, P_3);
		}
	}

	private static class MediaFoundationNative
	{
		public struct TransformRegisterTypeInfo
		{
			public Guid qnIKOhhldjk;

			public Guid OhBKOXMfoKN;
		}

		public static readonly Guid nXb0kjCgILc;

		public static readonly Guid ARn0kZgFAfE;

		public static readonly Guid QBi0kU8kwjQ;

		public static readonly Guid QEn0km4Aatp;

		public static readonly Guid YsZ0ktygXPX;

		public static readonly Guid zCk0kwcTQCQ;

		public static readonly Guid D9x0kCBXPVx;

		public static readonly Guid jmC0khVktgA;

		public static readonly Guid p2F0kX921u3;

		public static readonly Guid s3p0kRke388;

		public static readonly Guid jnm0kQDR6mn;

		public static readonly Guid K4Y0kN8pWtM;

		public static readonly Guid tdW0k2S3aIx;

		public static readonly Guid dbu0k9vCWHI;

		public static readonly Guid I450kkaWtgB;

		public static readonly Guid Wkh0kpNaTjh;

		public static readonly Guid HQP0ksgLpH5;

		public static readonly Guid yok0kT067dc;

		[DllImport("mfplat.dll")]
		public static extern int MFStartup(uint version, uint flags);

		[DllImport("mfplat.dll", EntryPoint = "MFShutdown")]
		public static extern int TRD0kvYoCAX();

		[DllImport("mfplat.dll")]
		public static extern int MFCreateAttributes(out nint attrs, uint initialSize);

		[DllImport("mfplat.dll")]
		public static extern int MFCreateMediaType(out nint type);

		[DllImport("mfplat.dll")]
		public static extern int MFCreateMemoryBuffer(uint maxLength, out nint buffer);

		[DllImport("mfplat.dll")]
		public static extern int MFCreateSample(out nint sample);

		[DllImport("mfplat.dll", EntryPoint = "MFTEnumEx")]
		public static extern int iY90kBwuA0q(Guid P_0, uint P_1, nint P_2, ref TransformRegisterTypeInfo P_3, out nint P_4, out uint P_5);

		[DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode)]
		public static extern int MFCreateSinkWriterFromURL(string url, nint byteStream, nint attributes, out nint writer);

		static MediaFoundationNative()
		{
			nXb0kjCgILc = new Guid("73646976-0000-0010-8000-00AA00389B71");
			ARn0kZgFAfE = new Guid("34363248-0000-0010-8000-00AA00389B71");
			QBi0kU8kwjQ = new Guid("00000016-0000-0010-8000-00AA00389B71");
			QEn0km4Aatp = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
			YsZ0ktygXPX = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
			zCk0kwcTQCQ = new Guid("20332624-fb0d-4d9e-bd0d-cbf6786c102e");
			D9x0kCBXPVx = new Guid("e2724bb8-e676-4806-b4b2-a8d6efb44ccd");
			jmC0khVktgA = new Guid("1652c33d-d6b2-4012-b834-72030849a37d");
			p2F0kX921u3 = new Guid("c459a2e8-3d2c-4e44-b132-fee5156c7bb0");
			s3p0kRke388 = new Guid("c6376a1e-8d0a-4027-be45-6d9a0ad39bb6");
			jnm0kQDR6mn = new Guid("644b4e48-1e02-4516-b0eb-c01ca9d49ac6");
			K4Y0kN8pWtM = new Guid("a634a91c-822b-41b9-a494-4de4643612b0");
			tdW0k2S3aIx = new Guid("150ff23f-4abc-478b-ac4f-e1916fba1cca");
			dbu0k9vCWHI = new Guid("dc6cd05d-b9d0-40ef-bd35-fa622c1ab28a");
			I450kkaWtgB = new Guid("9ba876f1-419f-4b77-a1e0-35959d9d4004");
			Wkh0kpNaTjh = new Guid("1c0608e9-370c-4710-8a58-cb6181c42423");
			HQP0ksgLpH5 = new Guid("fcbf57a3-7ea5-4b0c-9644-69b40c39c391");
			yok0kT067dc = new Guid("f79eac7d-e545-4387-bdee-d647d7bde42a");
		}
	}

	private static class ScreenCaptureNative
	{
		public struct BitmapInfoHeader
		{
			public uint L98KOQ5TLKg;

			public int ngYKONFpB9R;

			public int e3dKO24lwwj;

			public ushort SMFKO9UxKRy;

			public ushort LTUKOkqMqVZ;

			public uint aIFKOp9GFON;

			public uint ApxKOsJZ1FG;

			public int vorKOTPjTfS;

			public int YZLKOAfOFIr;

			public uint LLwKO1sWZip;

			public uint oPVKOfAfIjZ;
		}

		[DllImport("user32.dll", EntryPoint = "GetDC")]
		public static extern nint VBF0k1lAI3U(nint P_0);

		[DllImport("user32.dll", EntryPoint = "ReleaseDC")]
		public static extern int l6u0kfl2LAl(nint P_0, nint P_1);

		[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleDC")]
		public static extern nint Dui0kz2EvSx(nint P_0);

		[DllImport("gdi32.dll", EntryPoint = "DeleteDC")]
		public static extern bool Re30pbH8k3l(nint P_0);

		[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection")]
		public static extern nint dRO0pybiAec(nint P_0, ref BitmapInfoHeader P_1, uint P_2, out nint P_3, nint P_4, uint P_5);

		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		public static extern nint aWV0pgTXlnt(nint P_0, nint P_1);

		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern bool gZs0pHsfxXD(nint P_0);

		[DllImport("gdi32.dll", EntryPoint = "SetStretchBltMode")]
		public static extern int cY00p0YCrIe(nint P_0, int P_1);

		[DllImport("gdi32.dll", EntryPoint = "SetBrushOrgEx")]
		public static extern bool Xl20pExVXO5(nint P_0, int P_1, int P_2, nint P_3);

		[DllImport("gdi32.dll", EntryPoint = "PatBlt")]
		public static extern bool wjs0pu2OUGI(nint P_0, int P_1, int P_2, int P_3, int P_4, uint P_5);

		[DllImport("gdi32.dll", EntryPoint = "StretchBlt")]
		public static extern bool weT0pKp7i6F(nint P_0, int P_1, int P_2, int P_3, int P_4, nint P_5, int P_6, int P_7, int P_8, int P_9, uint P_10);
	}

	private unsafe static void WriteFrame(nint P_0, uint P_1, nint P_2, int P_3, long P_4, long P_5)
	{
		nint buffer = IntPtr.Zero;
		nint sample = IntPtr.Zero;
		try
		{
			CheckResult(MediaFoundationNative.MFCreateMemoryBuffer((uint)P_3, out buffer), "MFCreateMemoryBuffer");
			CheckResult(ComVTableAccess.Lock(buffer, out var data), "Lock");
			Buffer.MemoryCopy((void*)P_2, (void*)data, P_3, P_3);
			ComVTableAccess.sWu0kFTEqxM(buffer, 4);
			CheckResult(ComVTableAccess.w1B0k77jQFW(buffer, 6, (uint)P_3), "SetCurrentLength");
			CheckResult(MediaFoundationNative.MFCreateSample(out sample), "MFCreateSample");
			CheckResult(ComVTableAccess.Nx20kayCGBo(sample, 42, buffer), "AddBuffer");
			CheckResult(ComVTableAccess.YH90knww2iN(sample, 36, P_4), "SetSampleTime");
			CheckResult(ComVTableAccess.YH90knww2iN(sample, 38, P_5), "SetSampleDuration");
			CheckResult(ComVTableAccess.TP70k3OcNg6(P_0, 6, P_1, sample), "WriteSample");
		}
		finally
		{
			if (sample != IntPtr.Zero)
			{
				Marshal.Release(sample);
			}
			if (buffer != IntPtr.Zero)
			{
				Marshal.Release(buffer);
			}
		}
	}

	private static nint OpenWriter(string P_0, int P_1, int P_2, VideoPreset P_3, bool P_4, out uint P_5)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(P_0));
		nint num = CreateSinkWriter(P_0, P_4);
		nint type = IntPtr.Zero;
		nint type2 = IntPtr.Zero;
		try
		{
			CheckResult(MediaFoundationNative.MFCreateMediaType(out type), "MFCreateMediaType");
			SetGuid(type, MediaFoundationNative.QEn0km4Aatp, MediaFoundationNative.nXb0kjCgILc);
			SetGuid(type, MediaFoundationNative.YsZ0ktygXPX, MediaFoundationNative.ARn0kZgFAfE);
			SetUInt32(type, MediaFoundationNative.zCk0kwcTQCQ, P_3.BitRate);
			SetUInt32(type, MediaFoundationNative.D9x0kCBXPVx, 2u);
			SetUInt64(type, MediaFoundationNative.jmC0khVktgA, PackRatio(P_1, P_2));
			SetUInt64(type, MediaFoundationNative.p2F0kX921u3, PackRatio(P_3.Fps, 1));
			SetUInt64(type, MediaFoundationNative.s3p0kRke388, PackRatio(1, 1));
			CheckResult(ComVTableAccess.AddStream(num, type, out P_5), "AddStream");
			CheckResult(MediaFoundationNative.MFCreateMediaType(out type2), "MFCreateMediaType");
			SetGuid(type2, MediaFoundationNative.QEn0km4Aatp, MediaFoundationNative.nXb0kjCgILc);
			SetGuid(type2, MediaFoundationNative.YsZ0ktygXPX, MediaFoundationNative.QBi0kU8kwjQ);
			SetUInt32(type2, MediaFoundationNative.D9x0kCBXPVx, 2u);
			SetUInt32(type2, MediaFoundationNative.jnm0kQDR6mn, (uint)(P_1 * 4));
			SetUInt64(type2, MediaFoundationNative.jmC0khVktgA, PackRatio(P_1, P_2));
			SetUInt64(type2, MediaFoundationNative.p2F0kX921u3, PackRatio(P_3.Fps, 1));
			SetUInt64(type2, MediaFoundationNative.s3p0kRke388, PackRatio(1, 1));
			nint attrs = IntPtr.Zero;
			int num2;
			try
			{
				CheckResult(MediaFoundationNative.MFCreateAttributes(out attrs, 2u), "MFCreateAttributes");
				SetUInt32(attrs, MediaFoundationNative.Wkh0kpNaTjh, 3u);
				SetUInt32(attrs, MediaFoundationNative.HQP0ksgLpH5, P_3.Quality);
				num2 = ComVTableAccess.fBG0kWIkB3J(num, P_5, type2, attrs);
			}
			finally
			{
				if (attrs != IntPtr.Zero)
				{
					Marshal.Release(attrs);
				}
			}
			if (num2 < 0)
			{
				num2 = ComVTableAccess.fBG0kWIkB3J(num, P_5, type2, IntPtr.Zero);
			}
			CheckResult(num2, "SetInputMediaType（显卡编码器不接受这个尺寸 / 格式）");
			CheckResult(ComVTableAccess.sWu0kFTEqxM(num, 5), "BeginWriting");
			return num;
		}
		catch
		{
			Marshal.Release(num);
			throw;
		}
		finally
		{
			if (type != IntPtr.Zero)
			{
				Marshal.Release(type);
			}
			if (type2 != IntPtr.Zero)
			{
				Marshal.Release(type2);
			}
		}
	}

	private static nint CreateSinkWriter(string P_0, bool P_1)
	{
		nint attrs = IntPtr.Zero;
		try
		{
			CheckResult(MediaFoundationNative.MFCreateAttributes(out attrs, 3u), "MFCreateAttributes");
			SetUInt32(attrs, MediaFoundationNative.K4Y0kN8pWtM, 1u);
			SetGuid(attrs, MediaFoundationNative.tdW0k2S3aIx, P_1 ? MediaFoundationNative.I450kkaWtgB : MediaFoundationNative.dbu0k9vCWHI);
			try
			{
				File.Delete(P_0);
			}
			catch
			{
			}
			CheckResult(MediaFoundationNative.MFCreateSinkWriterFromURL(P_0, IntPtr.Zero, attrs, out var writer), "MFCreateSinkWriterFromURL");
			return writer;
		}
		finally
		{
			if (attrs != IntPtr.Zero)
			{
				Marshal.Release(attrs);
			}
		}
	}

	public static string? Probe()
	{
		bool flag = false;
		try
		{
			if (!OperatingSystem.IsWindowsVersionAtLeast(10))
			{
				return "需要 Windows 10 及以上";
			}
			CheckResult(MediaFoundationNative.MFStartup(131184u, 0u), "MFStartup");
			flag = true;
			MediaFoundationNative.TransformRegisterTypeInfo P_ = new MediaFoundationNative.TransformRegisterTypeInfo
			{
				qnIKOhhldjk = MediaFoundationNative.nXb0kjCgILc,
				OhBKOXMfoKN = MediaFoundationNative.ARn0kZgFAfE
			};
			nint P_2;
			uint P_3;
			int num = MediaFoundationNative.iY90kBwuA0q(MediaFoundationNative.yok0kT067dc, 68u, IntPtr.Zero, ref P_, out P_2, out P_3);
			if (num >= 0)
			{
				for (int i = 0; i < P_3; i++)
				{
					Marshal.Release(Marshal.ReadIntPtr(P_2, i * IntPtr.Size));
				}
				if (P_2 != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(P_2);
				}
				return (P_3 != 0) ? null : "没有找到显卡硬件编码器（为了不拖慢游戏，不用 CPU 录）";
			}
			return $"查询显卡编码器失败（0x{num:X8}）";
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
		finally
		{
			if (flag)
			{
				MediaFoundationNative.TRD0kvYoCAX();
			}
		}
	}

	private static ulong PackRatio(int P_0, int P_1)
	{
		return ((ulong)(uint)P_0 << 32) | (uint)P_1;
	}

	private static void CheckResult(int P_0, string P_1)
	{
		if (P_0 < 0)
		{
			throw new InvalidOperationException($"{P_1} 失败（0x{P_0:X8}）");
		}
	}

	private static void SetGuid(nint P_0, Guid P_1, Guid P_2)
	{
		CheckResult(ComVTableAccess.n2x0kI5vee3(P_0, P_1, P_2), "SetGUID");
	}

	private static void SetUInt32(nint P_0, Guid P_1, uint P_2)
	{
		CheckResult(ComVTableAccess.ISm0kVYCF0L(P_0, P_1, P_2), "SetUINT32");
	}

	private static void SetUInt64(nint P_0, Guid P_1, ulong P_2)
	{
		CheckResult(ComVTableAccess.hAh0klIQHjD(P_0, P_1, P_2), "SetUINT64");
	}
}
