using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Media;

public sealed class GameRecorder
{
	public readonly struct VideoPreset : IEquatable<VideoPreset>
	{
		[CompilerGenerated]
		private readonly int PaI0kJ2UwGv;

		[CompilerGenerated]
		private readonly int OOM0kdt2Al6;

		[CompilerGenerated]
		private readonly int I8p0kYX3jgb;

		[CompilerGenerated]
		private readonly uint xBk0k439wTk;

		[CompilerGenerated]
		private readonly uint Wo00keEmvlp;

		public int Fps
		{
			[CompilerGenerated]
			get
			{
				return PaI0kJ2UwGv;
			}
			[CompilerGenerated]
			init
			{
				PaI0kJ2UwGv = value;
			}
		}

		public int MaxW
		{
			[CompilerGenerated]
			get
			{
				return OOM0kdt2Al6;
			}
			[CompilerGenerated]
			init
			{
				OOM0kdt2Al6 = value;
			}
		}

		public int MaxH
		{
			[CompilerGenerated]
			get
			{
				return I8p0kYX3jgb;
			}
			[CompilerGenerated]
			init
			{
				I8p0kYX3jgb = value;
			}
		}

		public uint BitRate
		{
			[CompilerGenerated]
			get
			{
				return xBk0k439wTk;
			}
			[CompilerGenerated]
			init
			{
				xBk0k439wTk = value;
			}
		}

		public uint Quality
		{
			[CompilerGenerated]
			get
			{
				return Wo00keEmvlp;
			}
			[CompilerGenerated]
			init
			{
				Wo00keEmvlp = value;
			}
		}

		public VideoPreset(int Fps, int MaxW, int MaxH, uint BitRate, uint Quality)
		{
			PaI0kJ2UwGv = Fps;
			OOM0kdt2Al6 = MaxW;
			I8p0kYX3jgb = MaxH;
			xBk0k439wTk = BitRate;
			Wo00keEmvlp = Quality;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("VideoPreset");
			stringBuilder.Append(" { ");
			if (U720kDD37JP(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool U720kDD37JP(StringBuilder P_0)
		{
			P_0.Append("Fps = ");
			P_0.Append(Fps.ToString());
			P_0.Append(", MaxW = ");
			P_0.Append(MaxW.ToString());
			P_0.Append(", MaxH = ");
			P_0.Append(MaxH.ToString());
			P_0.Append(", BitRate = ");
			P_0.Append(BitRate.ToString());
			P_0.Append(", Quality = ");
			P_0.Append(Quality.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(VideoPreset left, VideoPreset right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(VideoPreset left, VideoPreset right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<int>.Default.GetHashCode(PaI0kJ2UwGv) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OOM0kdt2Al6)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(I8p0kYX3jgb)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(xBk0k439wTk)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Wo00keEmvlp);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is VideoPreset)
			{
				return Equals((VideoPreset)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(VideoPreset other)
		{
			if (EqualityComparer<int>.Default.Equals(PaI0kJ2UwGv, other.PaI0kJ2UwGv) && EqualityComparer<int>.Default.Equals(OOM0kdt2Al6, other.OOM0kdt2Al6) && EqualityComparer<int>.Default.Equals(I8p0kYX3jgb, other.I8p0kYX3jgb) && EqualityComparer<uint>.Default.Equals(xBk0k439wTk, other.xBk0k439wTk))
			{
				return EqualityComparer<uint>.Default.Equals(Wo00keEmvlp, other.Wo00keEmvlp);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out int Fps, out int MaxW, out int MaxH, out uint BitRate, out uint Quality)
		{
			Fps = this.Fps;
			MaxW = this.MaxW;
			MaxH = this.MaxH;
			BitRate = this.BitRate;
			Quality = this.Quality;
		}

		static VideoPreset()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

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

		static ComVTableAccess()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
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
			MainObfuscationRuntime.y9vKDXS2hFZ();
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

		static ScreenCaptureNative()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static readonly int[] FpsChoices;

	public static readonly string[] QualityNames;

	public VideoPreset Settings { get; }

	public string FilePath { get; }

	private long QaIgowbGTyR;

	public bool StoppedAtLimit { get; private set; }

	public int Width { get; }

	public int Height { get; }

	public TimeSpan Duration { get; private set; }

	public int Frames { get; private set; }

	public string? Error { get; private set; }

	public bool Downgraded { get; private set; }

	public volatile bool Paused;

	[CompilerGenerated]
	private Action<GameRecorder>? QP8go9P01Lo;

	private readonly object kJKgokAZiE5;

	private Rectangle UTTgop12jON;

	private readonly ManualResetEventSlim M0XgosSlfwT;

	private Thread? hZPgoTjBm9D;

	public bool Running => hZPgoTjBm9D?.IsAlive ?? false;

	public event Action<GameRecorder>? Finished
	{
		[CompilerGenerated]
		add
		{
			Action<GameRecorder> action = QP8go9P01Lo;
			Action<GameRecorder> action2;
			do
			{
				action2 = action;
				Action<GameRecorder> value2 = (Action<GameRecorder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref QP8go9P01Lo, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GameRecorder> action = QP8go9P01Lo;
			Action<GameRecorder> action2;
			do
			{
				action2 = action;
				Action<GameRecorder> value2 = (Action<GameRecorder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref QP8go9P01Lo, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static VideoPreset Preset(int quality, int fps)
	{
		fps = (FpsChoices.Contains(fps) ? fps : 24);
		double num = fps switch
		{
			60 => 1.8, 
			30 => 1.2, 
			_ => 1.0, 
		};
		return Math.Clamp(quality, 0, 2) switch
		{
			1 => new VideoPreset(fps, 1920, 1080, (uint)(2500000.0 * num), 70u), 
			2 => new VideoPreset(fps, 2560, 1440, (uint)(5000000.0 * num), 80u), 
			_ => new VideoPreset(fps, 1280, 720, (uint)(1000000.0 * num), 60u), 
		};
	}

	[SpecialName]
	private int srngoasjZXn()
	{
		return Settings.Fps;
	}

	[SpecialName]
	internal long bgNgoVxsS7R()
	{
		return Interlocked.Read(in QaIgowbGTyR);
	}

	[SpecialName]
	internal void Q1PgolRpSLg(long P_0)
	{
		Interlocked.Exchange(ref QaIgowbGTyR, P_0);
	}

	public GameRecorder(string filePath, Rectangle region, VideoPreset settings, long limitBytes)
	{
		kJKgokAZiE5 = new object();
		M0XgosSlfwT = new ManualResetEventSlim(initialState: false);
		this.FilePath = filePath;
		QaIgowbGTyR = limitBytes;
		UTTgop12jON = region;
		this.Settings = settings;
		double num = Math.Min(1.0, Math.Min((double)settings.MaxW / (double)Math.Max(1, region.Width), (double)settings.MaxH / (double)Math.Max(1, region.Height)));
		this.Width = Math.Max(64, (int)((double)region.Width * num) & -2);
		this.Height = Math.Max(64, (int)((double)region.Height * num) & -2);
	}

	public void SetRegion(Rectangle r)
	{
		if (r.Width <= 0 || r.Height <= 0)
		{
			return;
		}
		lock (kJKgokAZiE5)
		{
			UTTgop12jON = r;
		}
	}

	[SpecialName]
	private Rectangle LxQgoZmgpFb()
	{
		lock (kJKgokAZiE5)
		{
			return UTTgop12jON;
		}
	}

	public void Start()
	{
		if (hZPgoTjBm9D == null)
		{
			hZPgoTjBm9D = new Thread(t70goDarHyy)
			{
				IsBackground = true,
				Name = "GameRecorder",
				Priority = ThreadPriority.BelowNormal
			};
			hZPgoTjBm9D.SetApartmentState(ApartmentState.MTA);
			hZPgoTjBm9D.Start();
		}
	}

	public void Stop()
	{
		M0XgosSlfwT.Set();
	}

	private unsafe void t70goDarHyy()
	{
		bool flag = false;
		while (true)
		{
			nint num = IntPtr.Zero;
			while (true)
			{
				nint num2 = IntPtr.Zero;
				nint num3 = IntPtr.Zero;
				nint num4 = IntPtr.Zero;
				while (true)
				{
					nint num5 = IntPtr.Zero;
					int num6 = 2;
					while (true)
					{
						int num7 = num6;
						while (true)
						{
							switch (num7)
							{
							case 3:
							case 5:
								try
								{
									QP8go9P01Lo?.Invoke(this);
									return;
								}
								catch
								{
									return;
								}
							case 0:
								if (Frames != 0 || Error != null)
								{
									goto case 3;
								}
								goto case 4;
							case 4:
								Error = "没有录到画面";
								goto case 3;
							case 14:
								try
								{
									iC1goiwB639(MediaFoundationNative.MFStartup(131184u, 0u), "MFStartup");
									flag = true;
									uint P_;
									try
									{
										num = hTXgoY0sIYo(FilePath, Width, Height, Settings, P_4: true, out P_);
									}
									catch
									{
										num = hTXgoY0sIYo(FilePath, Width, Height, Settings, P_4: false, out P_);
									}
									num2 = ScreenCaptureNative.VBF0k1lAI3U(IntPtr.Zero);
									num3 = ScreenCaptureNative.Dui0kz2EvSx(num2);
									ScreenCaptureNative.BitmapInfoHeader P_2 = new ScreenCaptureNative.BitmapInfoHeader
									{
										L98KOQ5TLKg = (uint)sizeof(ScreenCaptureNative.BitmapInfoHeader),
										ngYKONFpB9R = Width,
										e3dKO24lwwj = -Height,
										SMFKO9UxKRy = 1,
										LTUKOkqMqVZ = 32
									};
									num4 = ScreenCaptureNative.dRO0pybiAec(num3, ref P_2, 0u, out var P_3, IntPtr.Zero, 0u);
									if (num4 == IntPtr.Zero || P_3 == IntPtr.Zero)
									{
										throw new InvalidOperationException("CreateDIBSection 失败");
									}
									num5 = ScreenCaptureNative.aWV0pgTXlnt(num3, num4);
									ScreenCaptureNative.cY00p0YCrIe(num3, 4);
									ScreenCaptureNative.Xl20pExVXO5(num3, 0, 0, IntPtr.Zero);
									int p_ = Width * Height * 4;
									long num8 = 10000000L / (long)srngoasjZXn();
									Stopwatch stopwatch = Stopwatch.StartNew();
									long num9 = 0L;
									long num10 = -1L;
									long num11 = 0L;
									FileInfo fileInfo = new FileInfo(FilePath);
									double num12 = 0.0;
									bool flag2 = true;
									while (!M0XgosSlfwT.IsSet)
									{
										long num13 = num9 * 1000 / srngoasjZXn() - stopwatch.ElapsedMilliseconds;
										if (num13 > 0 && M0XgosSlfwT.Wait((int)num13))
										{
											break;
										}
										long num14 = stopwatch.ElapsedMilliseconds * srngoasjZXn() / 1000;
										if (num14 > num10)
										{
											num9 = num14 + 1;
											if (Paused)
											{
												continue;
											}
											if (stopwatch.ElapsedMilliseconds - num11 >= 1000)
											{
												num11 = stopwatch.ElapsedMilliseconds;
												fileInfo.Refresh();
												long num15 = bgNgoVxsS7R();
												if (fileInfo.Exists && fileInfo.Length >= num15 - Math.Min(num15 / 10, 4194304L))
												{
													StoppedAtLimit = true;
													break;
												}
											}
											long timestamp = Stopwatch.GetTimestamp();
											a1HgoJ0dhXm(num2, num3);
											num12 = num12 * 0.9 + Stopwatch.GetElapsedTime(timestamp).TotalMilliseconds * 0.1;
											if (flag2 && Frames > srngoasjZXn() && num12 > 500.0 / (double)srngoasjZXn())
											{
												flag2 = false;
												ScreenCaptureNative.cY00p0YCrIe(num3, 3);
												Downgraded = true;
											}
											H2Jgodkarlh(num, P_, P_3, p_, num14 * num8, num8);
											num10 = num14;
											Frames++;
										}
										else
										{
											num9 = num10 + 1;
										}
									}
									if (num10 >= 0)
									{
										Duration = TimeSpan.FromTicks((num10 + 1) * num8);
									}
									iC1goiwB639(ComVTableAccess.sWu0kFTEqxM(num, 11), "Finalize");
								}
								catch (Exception ex)
								{
									Error = ex.Message;
								}
								finally
								{
									if (num5 != IntPtr.Zero)
									{
										ScreenCaptureNative.aWV0pgTXlnt(num3, num5);
									}
									if (num4 != IntPtr.Zero)
									{
										ScreenCaptureNative.gZs0pHsfxXD(num4);
									}
									if (num3 != IntPtr.Zero)
									{
										ScreenCaptureNative.Re30pbH8k3l(num3);
									}
									if (num2 != IntPtr.Zero)
									{
										ScreenCaptureNative.l6u0kfl2LAl(IntPtr.Zero, num2);
									}
									if (num != IntPtr.Zero)
									{
										Marshal.Release(num);
									}
									if (flag)
									{
										MediaFoundationNative.TRD0kvYoCAX();
									}
								}
								goto case 0;
							case 995:
								break;
							case 2:
								goto end_IL_0549;
							default:
								goto end_IL_055b;
							case 6:
								goto end_IL_0568;
							case 7:
								goto end_IL_0575;
							}
							continue;
							end_IL_0549:
							break;
						}
						flag = false;
						num6 = 14;
						continue;
						end_IL_055b:
						break;
					}
					continue;
					end_IL_0568:
					break;
				}
				continue;
				end_IL_0575:
				break;
			}
		}
	}

	private void a1HgoJ0dhXm(nint P_0, nint P_1)
	{
		Rectangle rectangle = LxQgoZmgpFb();
		double num = Math.Min((double)Width / (double)rectangle.Width, (double)Height / (double)rectangle.Height);
		int num2 = Math.Max(1, (int)((double)rectangle.Width * num));
		int num3 = Math.Max(1, (int)((double)rectangle.Height * num));
		int p_ = (Width - num2) / 2;
		int p_2 = (Height - num3) / 2;
		if (num2 != Width || num3 != Height)
		{
			ScreenCaptureNative.wjs0pu2OUGI(P_1, 0, 0, Width, Height, 66u);
		}
		ScreenCaptureNative.weT0pKp7i6F(P_1, p_, p_2, num2, num3, P_0, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, 1087111200u);
	}

	private unsafe static void H2Jgodkarlh(nint P_0, uint P_1, nint P_2, int P_3, long P_4, long P_5)
	{
		nint buffer = IntPtr.Zero;
		nint sample = IntPtr.Zero;
		try
		{
			iC1goiwB639(MediaFoundationNative.MFCreateMemoryBuffer((uint)P_3, out buffer), "MFCreateMemoryBuffer");
			iC1goiwB639(ComVTableAccess.Lock(buffer, out var data), "Lock");
			Buffer.MemoryCopy((void*)P_2, (void*)data, P_3, P_3);
			ComVTableAccess.sWu0kFTEqxM(buffer, 4);
			iC1goiwB639(ComVTableAccess.w1B0k77jQFW(buffer, 6, (uint)P_3), "SetCurrentLength");
			iC1goiwB639(MediaFoundationNative.MFCreateSample(out sample), "MFCreateSample");
			iC1goiwB639(ComVTableAccess.Nx20kayCGBo(sample, 42, buffer), "AddBuffer");
			iC1goiwB639(ComVTableAccess.YH90knww2iN(sample, 36, P_4), "SetSampleTime");
			iC1goiwB639(ComVTableAccess.YH90knww2iN(sample, 38, P_5), "SetSampleDuration");
			iC1goiwB639(ComVTableAccess.TP70k3OcNg6(P_0, 6, P_1, sample), "WriteSample");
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

	private static nint hTXgoY0sIYo(string P_0, int P_1, int P_2, VideoPreset P_3, bool P_4, out uint P_5)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(P_0));
		nint num = Qlsgo4WuqgY(P_0, P_4);
		nint type = IntPtr.Zero;
		nint type2 = IntPtr.Zero;
		try
		{
			iC1goiwB639(MediaFoundationNative.MFCreateMediaType(out type), "MFCreateMediaType");
			kf5goFCjPdn(type, MediaFoundationNative.QEn0km4Aatp, MediaFoundationNative.nXb0kjCgILc);
			kf5goFCjPdn(type, MediaFoundationNative.YsZ0ktygXPX, MediaFoundationNative.ARn0kZgFAfE);
			O0lgo70Z8xo(type, MediaFoundationNative.zCk0kwcTQCQ, P_3.BitRate);
			O0lgo70Z8xo(type, MediaFoundationNative.D9x0kCBXPVx, 2u);
			TuggonPuZ98(type, MediaFoundationNative.jmC0khVktgA, pLugoekBEpi(P_1, P_2));
			TuggonPuZ98(type, MediaFoundationNative.p2F0kX921u3, pLugoekBEpi(P_3.Fps, 1));
			TuggonPuZ98(type, MediaFoundationNative.s3p0kRke388, pLugoekBEpi(1, 1));
			iC1goiwB639(ComVTableAccess.AddStream(num, type, out P_5), "AddStream");
			iC1goiwB639(MediaFoundationNative.MFCreateMediaType(out type2), "MFCreateMediaType");
			kf5goFCjPdn(type2, MediaFoundationNative.QEn0km4Aatp, MediaFoundationNative.nXb0kjCgILc);
			kf5goFCjPdn(type2, MediaFoundationNative.YsZ0ktygXPX, MediaFoundationNative.QBi0kU8kwjQ);
			O0lgo70Z8xo(type2, MediaFoundationNative.D9x0kCBXPVx, 2u);
			O0lgo70Z8xo(type2, MediaFoundationNative.jnm0kQDR6mn, (uint)(P_1 * 4));
			TuggonPuZ98(type2, MediaFoundationNative.jmC0khVktgA, pLugoekBEpi(P_1, P_2));
			TuggonPuZ98(type2, MediaFoundationNative.p2F0kX921u3, pLugoekBEpi(P_3.Fps, 1));
			TuggonPuZ98(type2, MediaFoundationNative.s3p0kRke388, pLugoekBEpi(1, 1));
			nint attrs = IntPtr.Zero;
			int num2;
			try
			{
				iC1goiwB639(MediaFoundationNative.MFCreateAttributes(out attrs, 2u), "MFCreateAttributes");
				O0lgo70Z8xo(attrs, MediaFoundationNative.Wkh0kpNaTjh, 3u);
				O0lgo70Z8xo(attrs, MediaFoundationNative.HQP0ksgLpH5, P_3.Quality);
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
			iC1goiwB639(num2, "SetInputMediaType（显卡编码器不接受这个尺寸 / 格式）");
			iC1goiwB639(ComVTableAccess.sWu0kFTEqxM(num, 5), "BeginWriting");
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

	private static nint Qlsgo4WuqgY(string P_0, bool P_1)
	{
		nint attrs = IntPtr.Zero;
		try
		{
			iC1goiwB639(MediaFoundationNative.MFCreateAttributes(out attrs, 3u), "MFCreateAttributes");
			O0lgo70Z8xo(attrs, MediaFoundationNative.K4Y0kN8pWtM, 1u);
			kf5goFCjPdn(attrs, MediaFoundationNative.tdW0k2S3aIx, P_1 ? MediaFoundationNative.I450kkaWtgB : MediaFoundationNative.dbu0k9vCWHI);
			try
			{
				File.Delete(P_0);
			}
			catch
			{
			}
			iC1goiwB639(MediaFoundationNative.MFCreateSinkWriterFromURL(P_0, IntPtr.Zero, attrs, out var writer), "MFCreateSinkWriterFromURL");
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
			iC1goiwB639(MediaFoundationNative.MFStartup(131184u, 0u), "MFStartup");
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

	private static ulong pLugoekBEpi(int P_0, int P_1)
	{
		return ((ulong)(uint)P_0 << 32) | (uint)P_1;
	}

	private static void iC1goiwB639(int P_0, string P_1)
	{
		if (P_0 < 0)
		{
			throw new InvalidOperationException($"{P_1} 失败（0x{P_0:X8}）");
		}
	}

	private static void kf5goFCjPdn(nint P_0, Guid P_1, Guid P_2)
	{
		iC1goiwB639(ComVTableAccess.n2x0kI5vee3(P_0, P_1, P_2), "SetGUID");
	}

	private static void O0lgo70Z8xo(nint P_0, Guid P_1, uint P_2)
	{
		iC1goiwB639(ComVTableAccess.ISm0kVYCF0L(P_0, P_1, P_2), "SetUINT32");
	}

	private static void TuggonPuZ98(nint P_0, Guid P_1, ulong P_2)
	{
		iC1goiwB639(ComVTableAccess.hAh0klIQHjD(P_0, P_1, P_2), "SetUINT64");
	}

	static GameRecorder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		FpsChoices = new int[3] { 24, 30, 60 };
		QualityNames = new string[3] { "流畅", "高清", "原画" };
	}
}
