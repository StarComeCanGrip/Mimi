using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core;

public static class Adf
{
	public struct Head : IEquatable<Head>
	{
		[CompilerGenerated]
		private readonly ushort gnV0aV7RZAZ;

		[CompilerGenerated]
		private readonly uint W6l0alqmlSG;

		[CompilerGenerated]
		private readonly uint a5F0aI9JdJX;

		[CompilerGenerated]
		private readonly uint RGG0aWH09QW;

		[CompilerGenerated]
		private readonly short sh10aqpHG1F;

		[CompilerGenerated]
		private ushort rcn0avkUJ5k;

		public ushort Version
		{
			[CompilerGenerated]
			get
			{
				return gnV0aV7RZAZ;
			}
			[CompilerGenerated]
			init
			{
				gnV0aV7RZAZ = value;
			}
		}

		public uint CmdId
		{
			[CompilerGenerated]
			get
			{
				return W6l0alqmlSG;
			}
			[CompilerGenerated]
			init
			{
				W6l0alqmlSG = value;
			}
		}

		public uint Uin
		{
			[CompilerGenerated]
			get
			{
				return a5F0aI9JdJX;
			}
			[CompilerGenerated]
			init
			{
				a5F0aI9JdJX = value;
			}
		}

		public uint Serial
		{
			[CompilerGenerated]
			get
			{
				return RGG0aWH09QW;
			}
			[CompilerGenerated]
			init
			{
				RGG0aWH09QW = value;
			}
		}

		public short CheckSum
		{
			[CompilerGenerated]
			get
			{
				return sh10aqpHG1F;
			}
			[CompilerGenerated]
			init
			{
				sh10aqpHG1F = value;
			}
		}

		public ushort Length
		{
			[CompilerGenerated]
			get
			{
				return rcn0avkUJ5k;
			}
			[CompilerGenerated]
			set
			{
				rcn0avkUJ5k = value;
			}
		}

		public Head(ushort Version, uint CmdId, uint Uin, uint Serial, short CheckSum, ushort Length)
		{
			gnV0aV7RZAZ = Version;
			W6l0alqmlSG = CmdId;
			a5F0aI9JdJX = Uin;
			RGG0aWH09QW = Serial;
			sh10aqpHG1F = CheckSum;
			rcn0avkUJ5k = Length;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Head");
			stringBuilder.Append(" { ");
			if (ohO0a3CPmeJ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool ohO0a3CPmeJ(StringBuilder P_0)
		{
			P_0.Append("Version = ");
			P_0.Append(Version.ToString());
			P_0.Append(", CmdId = ");
			P_0.Append(CmdId.ToString());
			P_0.Append(", Uin = ");
			P_0.Append(Uin.ToString());
			P_0.Append(", Serial = ");
			P_0.Append(Serial.ToString());
			P_0.Append(", CheckSum = ");
			P_0.Append(CheckSum.ToString());
			P_0.Append(", Length = ");
			P_0.Append(Length.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Head left, Head right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Head left, Head right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<ushort>.Default.GetHashCode(gnV0aV7RZAZ) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(W6l0alqmlSG)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(a5F0aI9JdJX)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(RGG0aWH09QW)) * -1521134295 + EqualityComparer<short>.Default.GetHashCode(sh10aqpHG1F)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(rcn0avkUJ5k);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is Head)
			{
				return Equals((Head)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Head other)
		{
			if (EqualityComparer<ushort>.Default.Equals(gnV0aV7RZAZ, other.gnV0aV7RZAZ) && EqualityComparer<uint>.Default.Equals(W6l0alqmlSG, other.W6l0alqmlSG) && EqualityComparer<uint>.Default.Equals(a5F0aI9JdJX, other.a5F0aI9JdJX) && EqualityComparer<uint>.Default.Equals(RGG0aWH09QW, other.RGG0aWH09QW) && EqualityComparer<short>.Default.Equals(sh10aqpHG1F, other.sh10aqpHG1F))
			{
				return EqualityComparer<ushort>.Default.Equals(rcn0avkUJ5k, other.rcn0avkUJ5k);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out ushort Version, out uint CmdId, out uint Uin, out uint Serial, out short CheckSum, out ushort Length)
		{
			Version = this.Version;
			CmdId = this.CmdId;
			Uin = this.Uin;
			Serial = this.Serial;
			CheckSum = this.CheckSum;
			Length = this.Length;
		}

		static Head()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public struct Frame : IEquatable<Frame>
	{
		[CompilerGenerated]
		private readonly Head Gcc0ajjQKwH;

		[CompilerGenerated]
		private byte[] aKa0aZgf3N0;

		public Head Head
		{
			[CompilerGenerated]
			get
			{
				return Gcc0ajjQKwH;
			}
			[CompilerGenerated]
			init
			{
				Gcc0ajjQKwH = value;
			}
		}

		public byte[] Body
		{
			[CompilerGenerated]
			get
			{
				return aKa0aZgf3N0;
			}
			[CompilerGenerated]
			set
			{
				aKa0aZgf3N0 = value;
			}
		}

		public Frame(Head Head, byte[] Body)
		{
			Gcc0ajjQKwH = Head;
			aKa0aZgf3N0 = Body;
		}

		public byte[] ToBytes()
		{
			byte[] array = new byte[20 + Body.Length];
			BinaryPrimitives.WriteUInt16BigEndian(array, 38183);
			BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(2), Head.Version);
			BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(4), Head.CmdId);
			BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(8), Head.Uin);
			BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(12), Head.Serial);
			BinaryPrimitives.WriteInt16BigEndian(array.AsSpan(16), Head.CheckSum);
			BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(18), (ushort)Body.Length);
			Body.CopyTo(array, 20);
			return array;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Frame");
			stringBuilder.Append(" { ");
			if (sr40aBQwcHG(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool sr40aBQwcHG(StringBuilder P_0)
		{
			P_0.Append("Head = ");
			P_0.Append(Head.ToString());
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
			return EqualityComparer<Head>.Default.GetHashCode(Gcc0ajjQKwH) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(aKa0aZgf3N0);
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
			if (EqualityComparer<Head>.Default.Equals(Gcc0ajjQKwH, other.Gcc0ajjQKwH))
			{
				return EqualityComparer<byte[]>.Default.Equals(aKa0aZgf3N0, other.aKa0aZgf3N0);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out Head Head, out byte[] Body)
		{
			Head = this.Head;
			Body = this.Body;
		}

		static Frame()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const ushort Magic = 38183;

	public const int HeadLen = 20;

	public static int TryRead(ReadOnlySpan<byte> buffer, out Frame frame)
	{
		frame = default(Frame);
		if (buffer.Length >= 20)
		{
			if (BinaryPrimitives.ReadUInt16BigEndian(buffer) == 38183)
			{
				ref ReadOnlySpan<byte> reference = ref buffer;
				ushort num = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(18, reference.Length - 18));
				if (buffer.Length >= 20 + num)
				{
					reference = ref buffer;
					ushort version = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(2, reference.Length - 2));
					reference = ref buffer;
					uint cmdId = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(4, reference.Length - 4));
					reference = ref buffer;
					uint uin = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(8, reference.Length - 8));
					reference = ref buffer;
					uint serial = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(12, reference.Length - 12));
					reference = ref buffer;
					Head head = new Head(version, cmdId, uin, serial, BinaryPrimitives.ReadInt16BigEndian(reference.Slice(16, reference.Length - 16)), num);
					frame = new Frame(head, buffer.Slice(20, num).ToArray());
					return 20 + num;
				}
				return 0;
			}
			return -1;
		}
		return 0;
	}

	public static IReadOnlyList<Frame> SplitFrames(ReadOnlySpan<byte> data)
	{
		List<Frame> list = new List<Frame>();
		int num = 0;
		while (num + 20 <= data.Length)
		{
			int i;
			for (i = num; i + 1 < data.Length && (data[i] != 149 || data[i + 1] != 39); i++)
			{
			}
			if (i + 1 >= data.Length)
			{
				break;
			}
			int num2 = i;
			Frame frame;
			int num3 = TryRead(data.Slice(num2, data.Length - num2), out frame);
			if (num3 <= 0)
			{
				break;
			}
			list.Add(frame);
			num = i + num3;
		}
		return list;
	}

	public static Frame Create(uint cmdId, uint uin, uint serial, ReadOnlySpan<byte> body, ushort version = 0)
	{
		return new Frame(new Head(version, cmdId, uin, serial, 0, (ushort)body.Length), body.ToArray());
	}

	public static short ComputeCheckSum(ReadOnlySpan<byte> body)
	{
		return 0;
	}

	public static string Describe(Frame f)
	{
		return $"magic=0x{38183:X4} cmd=0x{f.Head.CmdId:X6} uin={f.Head.Uin} seq={f.Head.Serial} len={f.Body.Length}";
	}

	static Adf()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
