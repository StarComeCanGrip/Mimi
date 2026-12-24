using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Diagnostics;

namespace MxClient.UI.Wallpaper;

internal sealed class VideoWallpaperPlayer : IDisposable
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private struct MediaPropertyVariant
	{
		[FieldOffset(0)]
		public ushort atZ05E87sXr;
	}

	[CompilerGenerated]
	private sealed class CallbackScope41_0
	{
		public VideoWallpaperPlayer xnD05K94VvW;

		public string GRv05PXSaAq;

		static CallbackScope41_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Guid YS8TzXilZ1;

	private static readonly Guid KuhAbcaHpv;

	private static readonly Guid c43Ay5MX2t;

	private static readonly Guid m4GAgvsbFP;

	private static readonly Guid V9lAHUyiO7;

	private static readonly Guid bwPA08GSye;

	private static readonly Guid yYWAEcYL7n;

	private static readonly Guid TGEAuUTsZU;

	private static readonly Guid m3wAKQ6IRf;

	private readonly object AkeAPXJXnj;

	private Bitmap? wIiAGGaNOu;

	private bool W9EA6OZtJh;

	private bool tAWAoMHZy6;

	private volatile bool d87AMCZ5ge;

	[CompilerGenerated]
	private Action? grWASVBxdG;

	public event Action? VTcTfmtmOo
	{
		[CompilerGenerated]
		add
		{
			Action action = grWASVBxdG;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref grWASVBxdG, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = grWASVBxdG;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref grWASVBxdG, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	public bool PilTsiRNvm()
	{
		return d87AMCZ5ge;
	}

	public VideoWallpaperPlayer(string P_0)
	{
		AkeAPXJXnj = new object();
		W9EA6OZtJh = true;
		CallbackScope41_0 obj = new CallbackScope41_0();
		obj.GRv05PXSaAq = P_0;
		obj.xnD05K94VvW = this;
		Thread thread = new Thread((ThreadStart)delegate
		{
			obj.xnD05K94VvW.uK6TqYq8Ub(obj.GRv05PXSaAq);
		});
		thread.IsBackground = true;
		thread.Name = "LauncherWallpaper";
		thread.Priority = ThreadPriority.BelowNormal;
		thread.SetApartmentState(ApartmentState.MTA);
		thread.Start();
	}

	public void dr6Tloa1eN(bool P_0)
	{
		lock (AkeAPXJXnj)
		{
			if (W9EA6OZtJh != P_0)
			{
				W9EA6OZtJh = P_0;
				Monitor.PulseAll(AkeAPXJXnj);
			}
		}
	}

	public bool oHbTIEpZCl(Graphics P_0, int P_1, int P_2)
	{
		lock (AkeAPXJXnj)
		{
			if (wIiAGGaNOu == null || PilTsiRNvm())
			{
				return false;
			}
			InterpolationMode interpolationMode = P_0.InterpolationMode;
			P_0.InterpolationMode = InterpolationMode.Bilinear;
			try
			{
				AnimatedWallpaperImage.V35ADfaqEF(P_0, wIiAGGaNOu, P_1, P_2);
			}
			finally
			{
				P_0.InterpolationMode = interpolationMode;
			}
			return true;
		}
	}

	private bool qFqTWrXe0I(Stopwatch P_0, long P_1, nint P_2)
	{
		bool result = false;
		long num = 0L;
		while (true)
		{
			lock (AkeAPXJXnj)
			{
				if (tAWAoMHZy6)
				{
					result = false;
					break;
				}
				if (!W9EA6OZtJh)
				{
					P_0.Stop();
					Monitor.Wait(AkeAPXJXnj);
					P_0.Start();
					continue;
				}
				num = P_1 - P_0.Elapsed.Ticks;
				if (num <= 0)
				{
					result = true;
					break;
				}
				if (P_2 == 0)
				{
					long val = (num - 1) / 10000 + 1;
					Monitor.Wait(AkeAPXJXnj, (int)Math.Min(val, 2147483647L));
					continue;
				}
			}
			long P_3 = -Math.Min(num, 166666L);
			if (PvWTNfTfIJ(P_2, ref P_3, 0, 0, 0, P_5: false))
			{
				Wo3T2CCO4V(P_2, 32u);
			}
			else
			{
				Thread.Sleep(1);
			}
		}
		return result;
	}

	private unsafe void uK6TqYq8Ub(string P_0)
	{
		nint num = 0;
		nint num2 = 0;
		bool flag = false;
		bool flag2 = false;
		Exception ex3 = default(Exception);
		try
		{
			iQmTwLykIA(Cy3TX6tdEV(0, 0u));
			uint num3 = 0u;
			long num4 = 0L;
			nint num5 = 0;
			flag = true;
			iQmTwLykIA(MFStartup(131184u, 0u));
			flag2 = true;
			try
			{
				num = dHZTv00VFk(P_0, P_1: true);
			}
			catch (COMException)
			{
				num = dHZTv00VFk(P_0, P_1: false);
			}
			(int, int, int) tuple = dRUTZlXRX5(num);
			delegate* unmanaged[Stdcall]<nint, uint, uint, uint*, uint*, long*, nint*, int> delegate_002A = (delegate* unmanaged[Stdcall]<nint, uint, uint, uint*, uint*, long*, nint*, int>)Slot(num, 9);
			num2 = t2YTQkrQ9s(0, 0, 2u, 1048578u);
			Stopwatch stopwatch = new Stopwatch();
			long? num6 = null;
			long num7 = 0L;
			long num8 = -1L;
			while (qFqTWrXe0I(stopwatch, 0L, num2))
			{
				num5 = 0;
				try
				{
					iQmTwLykIA(delegate_002A(num, 4294967292u, 0u, null, &num3, &num4, &num5));
					if ((num3 & 1) != 0)
					{
						throw new InvalidDataException("视频流无法读取。");
					}
					if ((num3 & 2) != 0)
					{
						if (!num6.HasValue)
						{
							throw new InvalidDataException("视频没有可播放的画面。");
						}
						if (!qFqTWrXe0I(stopwatch, Math.Max(num7 + 166666, num4 - num6.Value), num2))
						{
							break;
						}
						Guid empty = Guid.Empty;
						MediaPropertyVariant mediaPropertyVariant = new MediaPropertyVariant
						{
							atZ05E87sXr = 20
						};
						iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, Guid*, MediaPropertyVariant*, int>)Slot(num, 8))(num, &empty, &mediaPropertyVariant));
						stopwatch.Reset();
						num6 = null;
						num7 = 0L;
						num8 = -1L;
						continue;
					}
					if ((num3 & 0x20) != 0)
					{
						tuple = dRUTZlXRX5(num);
					}
					if (num5 == 0)
					{
						continue;
					}
					if (!num6.HasValue)
					{
						num6 = num4;
						stopwatch.Restart();
					}
					long num9 = num4 - num6.Value;
					long num10 = (num9 + 1000) * 60 / 10000000;
					if (num9 >= 0 && num10 > num8)
					{
						if (!qFqTWrXe0I(stopwatch, num9, num2))
						{
							break;
						}
						MOQTUEakPQ(num5, tuple.Item1, tuple.Item2, tuple.Item3);
						num7 = num9;
						num8 = num10;
						grWASVBxdG?.Invoke();
					}
				}
				finally
				{
					UiQTCjutgZ(num5);
				}
			}
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			ex3 = ex2;
			return ((Func<bool>)delegate
			{
				bool flag3 = LauncherForm.Wd19d4Q7t4(ex3);
				if (!flag3)
				{
					bool flag4 = ((ex3 is DllNotFoundException || ex3 is EntryPointNotFoundException || ex3 is BadImageFormatException) ? true : false);
					flag3 = flag4;
				}
				return flag3;
			})();
		}).Invoke())
		{
			ExceptionDiagnostics.mnOgxveYiC5(ex3, "launcher_wallpaper_video", P_2: false);
			d87AMCZ5ge = true;
			grWASVBxdG?.Invoke();
		}
		finally
		{
			if (num2 != 0)
			{
				Vo3T9BDOxG(num2);
			}
			UiQTCjutgZ(num);
			if (flag2)
			{
				WvATkdGEdg();
			}
			if (flag)
			{
				sKhTRjlUZO();
			}
		}
	}

	private unsafe static nint dHZTv00VFk(string P_0, bool P_1)
	{
		nint attributes = 0;
		nint P_2 = 0;
		nint type = 0;
		try
		{
			iQmTwLykIA(MFCreateAttributes(out attributes, 1u));
			Guid guid = (P_1 ? KuhAbcaHpv : YS8TzXilZ1);
			iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, Guid*, uint, int>)Slot(attributes, 21))(attributes, &guid, 1u));
			iQmTwLykIA(dqkTpBRgju(P_0, attributes, out P_2));
			delegate* unmanaged[Stdcall]<nint, uint, int, int> delegate_002A = (delegate* unmanaged[Stdcall]<nint, uint, int, int>)Slot(P_2, 4);
			iQmTwLykIA(delegate_002A(P_2, 4294967294u, 0));
			iQmTwLykIA(delegate_002A(P_2, 4294967292u, 1));
			iQmTwLykIA(MFCreateMediaType(out type));
			gpMTh5O46a(type, c43Ay5MX2t, yYWAEcYL7n);
			gpMTh5O46a(type, m4GAgvsbFP, TGEAuUTsZU);
			if (P_1)
			{
				z9FTB5WO5A(P_2, type);
			}
			iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, uint, nint, nint, int>)Slot(P_2, 7))(P_2, 4294967292u, 0, type));
			nint result = P_2;
			P_2 = 0;
			return result;
		}
		finally
		{
			UiQTCjutgZ(type);
			UiQTCjutgZ(P_2);
			UiQTCjutgZ(attributes);
		}
	}

	private unsafe static void z9FTB5WO5A(nint P_0, nint P_1)
	{
		nint p_ = 0;
		try
		{
			iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, uint, uint, nint*, int>)Slot(P_0, 5))(P_0, 4294967292u, 0u, &p_));
			var (num, num2) = VkJTjq0Eo3(p_);
			if (num > 1920 || num2 > 1080)
			{
				double num3 = Math.Min(1280.0 / (double)num, 1080.0 / (double)num2);
				uint num4 = Math.Max(2u, (uint)((double)num * num3) & 0xFFFFFFFEu);
				uint num5 = Math.Max(2u, (uint)((double)num2 * num3) & 0xFFFFFFFEu);
				ulong num6 = ((ulong)num4 << 32) | num5;
				Guid v9lAHUyiO = V9lAHUyiO7;
				iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, Guid*, ulong, int>)Slot(P_1, 22))(P_1, &v9lAHUyiO, num6));
			}
		}
		finally
		{
			UiQTCjutgZ(p_);
		}
	}

	private unsafe static (int, int) VkJTjq0Eo3(nint P_0)
	{
		Guid v9lAHUyiO = V9lAHUyiO7;
		ulong num = 0uL;
		iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, Guid*, ulong*, int>)Slot(P_0, 8))(P_0, &v9lAHUyiO, &num));
		int num2 = (int)(num >> 32);
		int num3 = (int)(num & 0xFFFFFFFFu);
		bool flag = ((num2 <= 0 || num2 > 4096) ? true : false);
		if (!flag)
		{
			flag = ((num3 <= 0 || num3 > 4096) ? true : false);
		}
		if (flag || (long)num2 * (long)num3 > 8847360)
		{
			throw new InvalidDataException("视频尺寸过大。");
		}
		return (num2, num3);
	}

	private unsafe static (int, int, int) dRUTZlXRX5(nint P_0)
	{
		nint num = 0;
		try
		{
			iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, uint, nint*, int>)Slot(P_0, 6))(P_0, 4294967292u, &num));
			(int, int) tuple = VkJTjq0Eo3(num);
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			Guid guid = bwPA08GSye;
			uint item3 = 0u;
			if (((delegate* unmanaged[Stdcall]<nint, Guid*, uint*, int>)Slot(num, 7))(num, &guid, &item3) >= 0)
			{
				return (item, item2, (int)item3);
			}
			return (item, item2, -item * 4);
		}
		finally
		{
			UiQTCjutgZ(num);
		}
	}

	private unsafe void MOQTUEakPQ(nint P_0, int P_1, int P_2, int P_3)
	{
		nint num = 0;
		num = 0;
		try
		{
			iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, nint*, int>)Slot(P_0, 41))(P_0, &num));
			if (O04TmSLpdm(num, P_1, P_2))
			{
				return;
			}
			byte* ptr = default(byte*);
			uint num2 = 0u;
			iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, byte**, uint*, uint*, int>)Slot(num, 3))(num, &ptr, null, &num2));
			try
			{
				int num3 = P_1 * 4;
				long num4 = Math.Abs((long)P_3);
				if (num4 >= num3 && num4 * (P_2 - 1) + num3 <= num2 && ptr != null)
				{
					if (P_3 < 0)
					{
						ptr += num4 * (P_2 - 1);
					}
					TaaTtQotNb(ptr, P_1, P_2, P_3);
					return;
				}
				throw new InvalidDataException("视频帧大小与媒体格式不匹配。");
			}
			finally
			{
				((delegate* unmanaged[Stdcall]<nint, int>)Slot(num, 4))(num);
			}
		}
		finally
		{
			UiQTCjutgZ(num);
		}
	}

	private unsafe bool O04TmSLpdm(nint P_0, int P_1, int P_2)
	{
		Guid iid = m3wAKQ6IRf;
		if (Marshal.QueryInterface(P_0, in iid, out var ppv) < 0)
		{
			return false;
		}
		try
		{
			delegate* unmanaged[Stdcall]<nint, uint, byte**, int*, byte**, uint*, int> delegate_002A = (delegate* unmanaged[Stdcall]<nint, uint, byte**, int*, byte**, uint*, int>)Slot(ppv, 10);
			byte* ptr = default(byte*);
			int num = 0;
			byte* ptr2 = default(byte*);
			uint num2 = 0u;
			if (delegate_002A(ppv, 1u, &ptr, &num, &ptr2, &num2) < 0)
			{
				return false;
			}
			try
			{
				long num3 = ptr - ptr2;
				long val = num3 + (long)(P_2 - 1) * (long)num;
				if (ptr != null && ptr2 != null && Math.Abs((long)num) >= P_1 * 4 && Math.Min(num3, val) >= 0 && Math.Max(num3, val) + P_1 * 4 <= num2)
				{
					TaaTtQotNb(ptr, P_1, P_2, num);
					return true;
				}
				throw new InvalidDataException("视频帧大小与媒体格式不匹配。");
			}
			finally
			{
				((delegate* unmanaged[Stdcall]<nint, int>)Slot(ppv, 4))(ppv);
			}
		}
		finally
		{
			UiQTCjutgZ(ppv);
		}
	}

	private unsafe void TaaTtQotNb(byte* P_0, int P_1, int P_2, int P_3)
	{
		lock (AkeAPXJXnj)
		{
			if (tAWAoMHZy6)
			{
				return;
			}
			Bitmap bitmap = wIiAGGaNOu;
			if (bitmap == null || bitmap.Width != P_1 || wIiAGGaNOu.Height != P_2)
			{
				wIiAGGaNOu?.Dispose();
				wIiAGGaNOu = new Bitmap(P_1, P_2, PixelFormat.Format32bppRgb);
			}
			int num = P_1 * 4;
			BitmapData bitmapData = wIiAGGaNOu.LockBits(new Rectangle(0, 0, P_1, P_2), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
			try
			{
				for (int i = 0; i < P_2; i++)
				{
					Buffer.MemoryCopy(P_0 + (long)i * (long)P_3, (void*)(bitmapData.Scan0 + i * bitmapData.Stride), num, num);
				}
			}
			finally
			{
				wIiAGGaNOu.UnlockBits(bitmapData);
			}
		}
	}

	public void Dispose()
	{
		lock (AkeAPXJXnj)
		{
			tAWAoMHZy6 = true;
			wIiAGGaNOu?.Dispose();
			wIiAGGaNOu = null;
			Monitor.PulseAll(AkeAPXJXnj);
		}
	}

	private unsafe static nint Slot(nint target, int index)
	{
		return *(nint*)((nint)(*(IntPtr*)target) + (nint)index * (nint)sizeof(nint));
	}

	private static void iQmTwLykIA(int P_0)
	{
		if (P_0 < 0)
		{
			throw new COMException("无法读取视频画面。", P_0);
		}
	}

	private static void UiQTCjutgZ(nint P_0)
	{
		if (P_0 != 0)
		{
			Marshal.Release(P_0);
		}
	}

	private unsafe static void gpMTh5O46a(nint P_0, Guid P_1, Guid P_2)
	{
		iQmTwLykIA(((delegate* unmanaged[Stdcall]<nint, Guid*, Guid*, int>)Slot(P_0, 24))(P_0, &P_1, &P_2));
	}

	[DllImport("ole32.dll", EntryPoint = "CoInitializeEx", ExactSpelling = true)]
	private static extern int Cy3TX6tdEV(nint P_0, uint P_1);

	[DllImport("ole32.dll", EntryPoint = "CoUninitialize", ExactSpelling = true)]
	private static extern void sKhTRjlUZO();

	[DllImport("kernel32.dll", EntryPoint = "CreateWaitableTimerExW", ExactSpelling = true)]
	private static extern nint t2YTQkrQ9s(nint P_0, nint P_1, uint P_2, uint P_3);

	[DllImport("kernel32.dll", EntryPoint = "SetWaitableTimer", ExactSpelling = true)]
	private static extern bool PvWTNfTfIJ(nint P_0, ref long P_1, int P_2, nint P_3, nint P_4, bool P_5);

	[DllImport("kernel32.dll", EntryPoint = "WaitForSingleObject", ExactSpelling = true)]
	private static extern uint Wo3T2CCO4V(nint P_0, uint P_1);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", ExactSpelling = true)]
	private static extern bool Vo3T9BDOxG(nint P_0);

	[DllImport("mfplat.dll", ExactSpelling = true)]
	private static extern int MFStartup(uint version, uint flags);

	[DllImport("mfplat.dll", EntryPoint = "MFShutdown", ExactSpelling = true)]
	private static extern int WvATkdGEdg();

	[DllImport("mfplat.dll", ExactSpelling = true)]
	private static extern int MFCreateAttributes(out nint attributes, uint capacity);

	[DllImport("mfplat.dll", ExactSpelling = true)]
	private static extern int MFCreateMediaType(out nint type);

	[DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode, EntryPoint = "MFCreateSourceReaderFromURL", ExactSpelling = true)]
	private static extern int dqkTpBRgju(string P_0, nint P_1, out nint P_2);

	static VideoWallpaperPlayer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		YS8TzXilZ1 = new Guid("fb394f3d-ccf1-42ee-bbb3-f9b845d5681d");
		KuhAbcaHpv = new Guid("0f81da2c-b537-4672-a8b2-a681b17307a3");
		c43Ay5MX2t = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
		m4GAgvsbFP = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
		V9lAHUyiO7 = new Guid("1652c33d-d6b2-4012-b834-72030849a37d");
		bwPA08GSye = new Guid("644b4e48-1e02-4516-b0eb-c01ca9d49ac6");
		yYWAEcYL7n = new Guid("73646976-0000-0010-8000-00aa00389b71");
		TGEAuUTsZU = new Guid("00000016-0000-0010-8000-00aa00389b71");
		m3wAKQ6IRf = new Guid("33ae5ea6-4316-436f-8ddd-d73d22f829ec");
	}
}
