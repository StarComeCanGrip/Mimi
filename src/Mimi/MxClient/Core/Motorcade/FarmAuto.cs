using System;
using Mimi.Deobfuscation;


namespace MxClient.Core.Motorcade;

public sealed class FarmAuto
{
	public delegate bool InjectHandler(uint cmdId, byte[] body, uint serial);

	public delegate void LogHandler(int color, string text);

	public const uint CmdQuery = 1179650u;

	public const uint CmdPlot = 1179652u;

	public const int PlotCount = 16;

	private readonly InjectHandler t3Bg6dxjWqb;

	private readonly LogHandler IvHg6Y2TI4O;

	private readonly int h9Qg64LGlKH;

	private uint iW0g6ebeVbG;

	private long JUyg6ipAJRk;

	private byte Erkg6F9gqQr;

	private bool uayg6nC3yky;

	private uint diEg6aAylSo;

	public bool Running => uayg6nC3yky;

	public byte CurrentPlot => Erkg6F9gqQr;

	public FarmAuto(InjectHandler inject, LogHandler? log = null, int intervalMs = 1000)
	{
		if (inject == null)
		{
			throw new ArgumentNullException("inject");
		}
		t3Bg6dxjWqb = inject;
		IvHg6Y2TI4O = log ?? ((LogHandler)delegate
		{
		});
		h9Qg64LGlKH = ((intervalMs < 100) ? 100 : intervalMs);
	}

	public void Start(uint uin, long nowMs)
	{
		diEg6aAylSo = uin;
		Erkg6F9gqQr = 0;
		uayg6nC3yky = true;
		JUyg6ipAJRk = nowMs;
		byte[] array = new byte[4]
		{
			(byte)(uin >> 24),
			(byte)(uin >> 16),
			(byte)(uin >> 8),
			0
		};
		array[3] = (byte)uin;
		if (t3Bg6dxjWqb(1179650u, array, ++iW0g6ebeVbG))
		{
			IvHg6Y2TI4O(0, "农场查询已发送");
			JUyg6ipAJRk = nowMs + h9Qg64LGlKH;
		}
		else
		{
			uayg6nC3yky = false;
			IvHg6Y2TI4O(255, "农场查询发送失败");
		}
	}

	public void Tick(long nowMs)
	{
		if (!uayg6nC3yky || nowMs < JUyg6ipAJRk)
		{
			return;
		}
		if (Erkg6F9gqQr < 16)
		{
			byte[] obj = new byte[5] { 6, 1, 0, 128, 0 };
			obj[4] = Erkg6F9gqQr;
			byte[] body = obj;
			if (!t3Bg6dxjWqb(1179652u, body, ++iW0g6ebeVbG))
			{
				IvHg6Y2TI4O(255, "地块 " + Erkg6F9gqQr + " 发送失败");
			}
			else
			{
				IvHg6Y2TI4O(0, "地块 " + Erkg6F9gqQr);
			}
			Erkg6F9gqQr++;
			JUyg6ipAJRk = nowMs + h9Qg64LGlKH;
		}
		else
		{
			uayg6nC3yky = false;
			IvHg6Y2TI4O(33023, "农场一轮结束：" + 16 + " 块");
		}
	}

	public void Stop(string reason)
	{
		if (uayg6nC3yky)
		{
			uayg6nC3yky = false;
			IvHg6Y2TI4O(255, "农场中止：" + reason);
		}
	}

	static FarmAuto()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
