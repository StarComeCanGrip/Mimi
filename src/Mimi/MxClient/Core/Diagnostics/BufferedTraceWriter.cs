using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Diagnostics;

internal sealed class BufferedTraceWriter : IDisposable
{
	private static readonly Encoding x4agxGjSuIt;

	private readonly object HlLgx6Ua2UW;

	private readonly Queue<string> AiugxoJVJEB;

	private readonly AutoResetEvent r7SgxMxoU3B;

	private readonly Thread yHLgxSrtD8V;

	private readonly string d9OgxxkFVyO;

	private readonly int s6YgxcQ6D3t;

	private readonly int hCxgxryri2S;

	private readonly int pHugx5ip8vX;

	private readonly long ua2gxLfuJnF;

	private readonly Action<IReadOnlyList<string>> ISmgx8su62g;

	private int a42gxOKtW3X;

	private long YpVgxDStKE3;

	private long nD5gxJ0tX0p;

	private long Kh8gxdZqPJU;

	private long XyIgxYyWTqH;

	private long wq9gx4ECAMS;

	private DateTime V5igxeGiFen;

	private bool YiTgxiJNCpX;

	private bool VMNgxFfnZr3;

	private int nD5gx7HJD5f;

	internal BufferedTraceWriter(string P_0, int P_1 = 1024, int P_2 = 524288, long P_3 = 8388608L, int P_4 = 250, Action<IReadOnlyList<string>>? writeBatch = null)
	{
		HlLgx6Ua2UW = new object();
		AiugxoJVJEB = new Queue<string>();
		r7SgxMxoU3B = new AutoResetEvent(initialState: false);
		VMNgxFfnZr3 = true;
		if (P_1 < 1 || P_2 < 1 || P_3 < 1 || P_4 < 1)
		{
			throw new ArgumentOutOfRangeException("maxPending");
		}
		d9OgxxkFVyO = P_0;
		s6YgxcQ6D3t = P_1;
		hCxgxryri2S = P_2;
		ua2gxLfuJnF = P_3;
		pHugx5ip8vX = Math.Min(P_4, 60000);
		ISmgx8su62g = writeBatch ?? new Action<IReadOnlyList<string>>(tW7gxgOSOMn);
		yHLgxSrtD8V = new Thread(jpcgxyvjsgX)
		{
			IsBackground = true,
			Name = "tianji-trace-writer"
		};
		yHLgxSrtD8V.Start();
	}

	[SpecialName]
	public long dQZgxHN1XHU()
	{
		lock (HlLgx6Ua2UW)
		{
			return XyIgxYyWTqH;
		}
	}

	[SpecialName]
	public long X77gxEcTRRh()
	{
		lock (HlLgx6Ua2UW)
		{
			return wq9gx4ECAMS;
		}
	}

	[SpecialName]
	public int Cd2gxKZxDSk()
	{
		lock (HlLgx6Ua2UW)
		{
			return AiugxoJVJEB.Count;
		}
	}

	public bool C35gSAJHeSQ(string P_0)
	{
		lock (HlLgx6Ua2UW)
		{
			if (!YiTgxiJNCpX)
			{
				YpVgxDStKE3++;
				if (AiugxoJVJEB.Count == s6YgxcQ6D3t || P_0.Length > Math.Min(hCxgxryri2S, 16384) || P_0.Length > hCxgxryri2S - a42gxOKtW3X)
				{
					Kh8gxdZqPJU++;
					XyIgxYyWTqH++;
					V5igxeGiFen = DateTime.Now;
					return false;
				}
				AiugxoJVJEB.Enqueue(P_0);
				a42gxOKtW3X += P_0.Length;
				return true;
			}
			return false;
		}
	}

	public bool TRwgS1LgcMi(TimeSpan P_0)
	{
		long num = Environment.TickCount64 + qg6gSzQ75qh(P_0);
		lock (HlLgx6Ua2UW)
		{
			long ypVgxDStKE = YpVgxDStKE3;
			tdggxb5aU9j();
			while (true)
			{
				if (nD5gxJ0tX0p >= ypVgxDStKE)
				{
					return VMNgxFfnZr3;
				}
				int num2 = (int)Math.Max(0L, num - Environment.TickCount64);
				if (num2 == 0 || !yHLgxSrtD8V.IsAlive)
				{
					break;
				}
				Monitor.Wait(HlLgx6Ua2UW, num2);
			}
			return false;
		}
	}

	public bool L6CgSfMMYFg(TimeSpan P_0)
	{
		lock (HlLgx6Ua2UW)
		{
			YiTgxiJNCpX = true;
		}
		tdggxb5aU9j();
		bool num = yHLgxSrtD8V.Join(qg6gSzQ75qh(P_0));
		if (num && Interlocked.Exchange(ref nD5gx7HJD5f, 1) == 0)
		{
			r7SgxMxoU3B.Dispose();
		}
		return num;
	}

	public void Dispose()
	{
		L6CgSfMMYFg(TimeSpan.FromMilliseconds(200.0));
	}

	private static int qg6gSzQ75qh(TimeSpan P_0)
	{
		return (int)Math.Clamp(P_0.TotalMilliseconds, 0.0, 5000.0);
	}

	private void tdggxb5aU9j()
	{
		try
		{
			r7SgxMxoU3B.Set();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void jpcgxyvjsgX()
	{
		bool yiTgxiJNCpX;
		do
		{
			r7SgxMxoU3B.WaitOne(pHugx5ip8vX);
			string[] array;
			long kh8gxdZqPJU;
			DateTime v5igxeGiFen;
			long ypVgxDStKE;
			lock (HlLgx6Ua2UW)
			{
				array = AiugxoJVJEB.ToArray();
				AiugxoJVJEB.Clear();
				a42gxOKtW3X = 0;
				kh8gxdZqPJU = Kh8gxdZqPJU;
				v5igxeGiFen = V5igxeGiFen;
				Kh8gxdZqPJU = 0L;
				ypVgxDStKE = YpVgxDStKE3;
				yiTgxiJNCpX = YiTgxiJNCpX;
			}
			if (array.Length == 0 && kh8gxdZqPJU == 0L)
			{
				continue;
			}
			bool flag = false;
			try
			{
				IReadOnlyList<string> obj = array;
				if (kh8gxdZqPJU != 0L)
				{
					string[] array2 = array;
					int num = 0;
					string[] array3 = new string[1 + array2.Length];
					ReadOnlySpan<string> readOnlySpan = new ReadOnlySpan<string>(array2);
					readOnlySpan.CopyTo(new Span<string>(array3).Slice(num, readOnlySpan.Length));
					num += readOnlySpan.Length;
					array3[num] = v5igxeGiFen.ToString("HH:mm:ss.fff") + " trace-gap dropped=" + kh8gxdZqPJU + Environment.NewLine;
					obj = new ReadOnlyArrayAdapter<string>(array3);
				}
				ISmgx8su62g(obj);
				flag = true;
			}
			catch
			{
			}
			lock (HlLgx6Ua2UW)
			{
				if (!flag)
				{
					wq9gx4ECAMS++;
					XyIgxYyWTqH += array.Length;
					Kh8gxdZqPJU += kh8gxdZqPJU + array.Length;
					V5igxeGiFen = DateTime.Now;
					YpVgxDStKE3++;
				}
				VMNgxFfnZr3 = flag;
				nD5gxJ0tX0p = ypVgxDStKE;
				Monitor.PulseAll(HlLgx6Ua2UW);
			}
		}
		while (!yiTgxiJNCpX);
	}

	private void tW7gxgOSOMn(IReadOnlyList<string> P_0)
	{
		FileInfo fileInfo = new FileInfo(d9OgxxkFVyO);
		long num = ((!fileInfo.Exists) ? 0 : fileInfo.Length);
		long num2 = num;
		StringBuilder stringBuilder = new StringBuilder();
		long num3 = 0L;
		foreach (string item in P_0)
		{
			int byteCount = x4agxGjSuIt.GetByteCount(item);
			if (num2 + num3 > 0 && num2 + num3 + byteCount > ua2gxLfuJnF)
			{
				if (stringBuilder.Length != 0)
				{
					File.AppendAllText(d9OgxxkFVyO, stringBuilder.ToString(), x4agxGjSuIt);
				}
				if (File.Exists(d9OgxxkFVyO))
				{
					File.Move(d9OgxxkFVyO, d9OgxxkFVyO + ".1", overwrite: true);
				}
				stringBuilder.Clear();
				num2 = (num3 = 0L);
			}
			stringBuilder.Append(item);
			num3 += byteCount;
		}
		if (stringBuilder.Length != 0)
		{
			File.AppendAllText(d9OgxxkFVyO, stringBuilder.ToString(), x4agxGjSuIt);
		}
	}

	static BufferedTraceWriter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		x4agxGjSuIt = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
	}
}
