using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class BattleRecovery
{
	public readonly struct Frame : IEquatable<Frame>
	{
		[CompilerGenerated]
		private readonly string TEoEEzeuC1s;

		[CompilerGenerated]
		private readonly uint WJUEubbQbF1;

		[CompilerGenerated]
		private readonly uint LeiEuy5G65B;

		[CompilerGenerated]
		private readonly byte[] TCCEugibrhG;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return TEoEEzeuC1s;
			}
			[CompilerGenerated]
			init
			{
				TEoEEzeuC1s = value;
			}
		}

		public uint Cmd
		{
			[CompilerGenerated]
			get
			{
				return WJUEubbQbF1;
			}
			[CompilerGenerated]
			init
			{
				WJUEubbQbF1 = value;
			}
		}

		public uint Serial
		{
			[CompilerGenerated]
			get
			{
				return LeiEuy5G65B;
			}
			[CompilerGenerated]
			init
			{
				LeiEuy5G65B = value;
			}
		}

		public byte[] Body
		{
			[CompilerGenerated]
			get
			{
				return TCCEugibrhG;
			}
			[CompilerGenerated]
			init
			{
				TCCEugibrhG = value;
			}
		}

		public Frame(string Name, uint Cmd, uint Serial, byte[] Body)
		{
			TEoEEzeuC1s = Name;
			WJUEubbQbF1 = Cmd;
			LeiEuy5G65B = Serial;
			TCCEugibrhG = Body;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Frame");
			stringBuilder.Append(" { ");
			if (JvoEEfPDWRk(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool JvoEEfPDWRk(StringBuilder P_0)
		{
			P_0.Append("Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Cmd = ");
			P_0.Append(Cmd.ToString());
			P_0.Append(", Serial = ");
			P_0.Append(Serial.ToString());
			P_0.Append(", Body = ");
			P_0.Append(Body);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Frame left, Frame right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Frame left, Frame right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<string>.Default.GetHashCode(TEoEEzeuC1s) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(WJUEubbQbF1)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(LeiEuy5G65B)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(TCCEugibrhG);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is Frame)
			{
				return Equals((Frame)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Frame other)
		{
			if (EqualityComparer<string>.Default.Equals(TEoEEzeuC1s, other.TEoEEzeuC1s) && EqualityComparer<uint>.Default.Equals(WJUEubbQbF1, other.WJUEubbQbF1) && EqualityComparer<uint>.Default.Equals(LeiEuy5G65B, other.LeiEuy5G65B))
			{
				return EqualityComparer<byte[]>.Default.Equals(TCCEugibrhG, other.TCCEugibrhG);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Name, out uint Cmd, out uint Serial, out byte[] Body)
		{
			Name = this.Name;
			Cmd = this.Cmd;
			Serial = this.Serial;
			Body = this.Body;
		}

		static Frame()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const int StuckInBattleCode = 61;

	public const uint CmdFight = 720899u;

	public const uint CmdMvEnd = 720902u;

	public const uint Serial = 1297630810u;

	public const int ActionWaitMs = 1200;

	public const int FrameGapMs = 120;

	public const int SettleMs = 1200;

	public const int MaxRounds = 3;

	public const int ServerBusyCode = 10;

	public static bool LooksStuckInBattle(int code, string? message = null)
	{
		if (code == 61)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(message))
		{
			if (!message.Contains("正在战斗") && !message.Contains("对局之中"))
			{
				return message.Contains("不能进行战斗");
			}
			return true;
		}
		return false;
	}

	public static Frame MvEnd()
	{
		return new Frame("mvend", 720902u, 1297630810u, new byte[4]);
	}

	public static Frame Escape(int slot)
	{
		return new Frame("flee" + slot, 720899u, 1297630810u, new byte[6]
		{
			4,
			(byte)slot,
			0,
			0,
			0,
			0
		});
	}

	public static Frame Swap(int from, int to)
	{
		return new Frame("swap" + from + ">" + to, 720899u, 1297630810u, new byte[6]
		{
			2,
			(byte)from,
			0,
			0,
			0,
			(byte)to
		});
	}

	public static Frame[] Round(int activeIndex = 1, int slots = 6)
	{
		List<Frame> list = new List<Frame>(2 + slots * 2) { MvEnd() };
		for (int i = 1; i <= slots; i++)
		{
			list.Add(Escape(i));
		}
		for (int j = 1; j <= slots; j++)
		{
			if (j != activeIndex)
			{
				list.Add(Swap(activeIndex, j));
				list.Add(Escape(j));
			}
		}
		return list.ToArray();
	}

	public static string Hint(int code)
	{
		return code switch
		{
			61 => "上一场对局尚未结束（0x3D）。请等约 1 分钟再试，连续点击会延长等待。", 
			10 => "服务端忙 / 这个场景不能开战（0x0A，大剧院 144 必回）。先切到战斗地图（脚本里的 355）再开。", 
			_ => "开战被服务端拒绝（0x" + code.ToString("X") + "）。", 
		};
	}

	static BattleRecovery()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
