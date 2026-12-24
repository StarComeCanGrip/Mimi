using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core;

public static class LiveProto
{
	public readonly struct DirEntry : IEquatable<DirEntry>
	{
		[CompilerGenerated]
		private readonly byte QTK0ahna6Uo;

		[CompilerGenerated]
		private readonly ushort sfW0aXTUFgx;

		[CompilerGenerated]
		private readonly byte idK0aRXoSbe;

		[CompilerGenerated]
		private readonly ushort gY10aQfip96;

		[CompilerGenerated]
		private readonly ushort Lc70aNnF1SZ;

		[CompilerGenerated]
		private readonly byte HIx0a2CVFRo;

		[CompilerGenerated]
		private readonly uint mLt0a91mmBp;

		[CompilerGenerated]
		private readonly uint hBi0ak772ZG;

		[CompilerGenerated]
		private readonly ushort P0J0apeKWlM;

		[CompilerGenerated]
		private readonly byte vw10asvnHG0;

		public byte Group
		{
			[CompilerGenerated]
			get
			{
				return QTK0ahna6Uo;
			}
			[CompilerGenerated]
			init
			{
				QTK0ahna6Uo = value;
			}
		}

		public ushort RoomId
		{
			[CompilerGenerated]
			get
			{
				return sfW0aXTUFgx;
			}
			[CompilerGenerated]
			init
			{
				sfW0aXTUFgx = value;
			}
		}

		public byte Flag
		{
			[CompilerGenerated]
			get
			{
				return idK0aRXoSbe;
			}
			[CompilerGenerated]
			init
			{
				idK0aRXoSbe = value;
			}
		}

		public ushort Capacity
		{
			[CompilerGenerated]
			get
			{
				return gY10aQfip96;
			}
			[CompilerGenerated]
			init
			{
				gY10aQfip96 = value;
			}
		}

		public ushort Online
		{
			[CompilerGenerated]
			get
			{
				return Lc70aNnF1SZ;
			}
			[CompilerGenerated]
			init
			{
				Lc70aNnF1SZ = value;
			}
		}

		public byte Flags
		{
			[CompilerGenerated]
			get
			{
				return HIx0a2CVFRo;
			}
			[CompilerGenerated]
			init
			{
				HIx0a2CVFRo = value;
			}
		}

		public uint Raw4
		{
			[CompilerGenerated]
			get
			{
				return mLt0a91mmBp;
			}
			[CompilerGenerated]
			init
			{
				mLt0a91mmBp = value;
			}
		}

		public uint Seq
		{
			[CompilerGenerated]
			get
			{
				return hBi0ak772ZG;
			}
			[CompilerGenerated]
			init
			{
				hBi0ak772ZG = value;
			}
		}

		public ushort Port
		{
			[CompilerGenerated]
			get
			{
				return P0J0apeKWlM;
			}
			[CompilerGenerated]
			init
			{
				P0J0apeKWlM = value;
			}
		}

		public byte Pad
		{
			[CompilerGenerated]
			get
			{
				return vw10asvnHG0;
			}
			[CompilerGenerated]
			init
			{
				vw10asvnHG0 = value;
			}
		}

		public uint NodeLe => BinaryPrimitives.ReverseEndianness(Raw4);

		public DirEntry(byte Group, ushort RoomId, byte Flag, ushort Capacity, ushort Online, byte Flags, uint Raw4, uint Seq, ushort Port, byte Pad)
		{
			QTK0ahna6Uo = Group;
			sfW0aXTUFgx = RoomId;
			idK0aRXoSbe = Flag;
			gY10aQfip96 = Capacity;
			Lc70aNnF1SZ = Online;
			HIx0a2CVFRo = Flags;
			mLt0a91mmBp = Raw4;
			hBi0ak772ZG = Seq;
			P0J0apeKWlM = Port;
			vw10asvnHG0 = Pad;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DirEntry");
			stringBuilder.Append(" { ");
			if (wmw0aCl2HR6(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool wmw0aCl2HR6(StringBuilder P_0)
		{
			P_0.Append("Group = ");
			P_0.Append(Group.ToString());
			P_0.Append(", RoomId = ");
			P_0.Append(RoomId.ToString());
			P_0.Append(", Flag = ");
			P_0.Append(Flag.ToString());
			P_0.Append(", Capacity = ");
			P_0.Append(Capacity.ToString());
			P_0.Append(", Online = ");
			P_0.Append(Online.ToString());
			P_0.Append(", Flags = ");
			P_0.Append(Flags.ToString());
			P_0.Append(", Raw4 = ");
			P_0.Append(Raw4.ToString());
			P_0.Append(", Seq = ");
			P_0.Append(Seq.ToString());
			P_0.Append(", Port = ");
			P_0.Append(Port.ToString());
			P_0.Append(", Pad = ");
			P_0.Append(Pad.ToString());
			P_0.Append(", NodeLe = ");
			P_0.Append(NodeLe.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(DirEntry left, DirEntry right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(DirEntry left, DirEntry right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((((EqualityComparer<byte>.Default.GetHashCode(QTK0ahna6Uo) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(sfW0aXTUFgx)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(idK0aRXoSbe)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(gY10aQfip96)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(Lc70aNnF1SZ)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(HIx0a2CVFRo)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(mLt0a91mmBp)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(hBi0ak772ZG)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(P0J0apeKWlM)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(vw10asvnHG0);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is DirEntry)
			{
				return Equals((DirEntry)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(DirEntry other)
		{
			if (EqualityComparer<byte>.Default.Equals(QTK0ahna6Uo, other.QTK0ahna6Uo) && EqualityComparer<ushort>.Default.Equals(sfW0aXTUFgx, other.sfW0aXTUFgx) && EqualityComparer<byte>.Default.Equals(idK0aRXoSbe, other.idK0aRXoSbe) && EqualityComparer<ushort>.Default.Equals(gY10aQfip96, other.gY10aQfip96) && EqualityComparer<ushort>.Default.Equals(Lc70aNnF1SZ, other.Lc70aNnF1SZ) && EqualityComparer<byte>.Default.Equals(HIx0a2CVFRo, other.HIx0a2CVFRo) && EqualityComparer<uint>.Default.Equals(mLt0a91mmBp, other.mLt0a91mmBp) && EqualityComparer<uint>.Default.Equals(hBi0ak772ZG, other.hBi0ak772ZG) && EqualityComparer<ushort>.Default.Equals(P0J0apeKWlM, other.P0J0apeKWlM))
			{
				return EqualityComparer<byte>.Default.Equals(vw10asvnHG0, other.vw10asvnHG0);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out byte Group, out ushort RoomId, out byte Flag, out ushort Capacity, out ushort Online, out byte Flags, out uint Raw4, out uint Seq, out ushort Port, out byte Pad)
		{
			Group = this.Group;
			RoomId = this.RoomId;
			Flag = this.Flag;
			Capacity = this.Capacity;
			Online = this.Online;
			Flags = this.Flags;
			Raw4 = this.Raw4;
			Seq = this.Seq;
			Port = this.Port;
			Pad = this.Pad;
		}

		static DirEntry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public sealed class DirReply
	{

		public uint Code { get; set; }

		public ushort MsgLen { get; set; }

		public ushort Count { get; set; }

		public List<DirEntry> Entries { get; }

		public int Trailing { get; set; }

		public bool Truncated { get; set; }

		public DirReply()
		{
			this.Entries = new List<DirEntry>();
		}

		static DirReply()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint CmdLoginRoom = 196609u;

	public const uint CmdRoleList = 196611u;

	public const uint CmdChangeScene = 196612u;

	public const uint CmdStart = 720897u;

	public const uint CmdDirRecommend = 458753u;

	public const uint CmdDirRecommendReply = 458754u;

	public static byte[] BuildLoginRoom(ushort roomType, string token)
	{
		byte[] bytes = Encoding.ASCII.GetBytes((token ?? "").Trim());
		byte[] array = new byte[64];
		Array.Copy(bytes, array, Math.Min(bytes.Length, 64));
		byte[] array2 = new byte[2 + array.Length];
		BinaryPrimitives.WriteUInt16BigEndian(array2, roomType);
		array.CopyTo(array2, 2);
		return array2;
	}

	public static byte[] BuildRoleList(ushort scene)
	{
		byte[] array = new byte[2];
		BinaryPrimitives.WriteUInt16BigEndian(array, scene);
		return array;
	}

	public static byte[] BuildChangeScene(ushort from, ushort to, ushort n = 1)
	{
		byte[] array = new byte[10];
		BinaryPrimitives.WriteUInt16BigEndian(array, from);
		BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(2), to);
		BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(8), n);
		return array;
	}

	public static ushort SceneOf(byte[] body)
	{
		if (body.Length < 6 || BinaryPrimitives.ReadInt32BigEndian(body) != 0)
		{
			return 0;
		}
		int num = 6 + BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(4));
		if (body.Length < num + 2)
		{
			return 0;
		}
		return BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(num));
	}

	public static ushort SceneVersionOf(byte[] body)
	{
		if (SceneOf(body) == 0)
		{
			return 0;
		}
		int num = 6 + BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(4));
		if (body.Length < num + 4)
		{
			return 0;
		}
		return BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(num + 2));
	}

	public static ushort LoginRoomScene(byte[] body)
	{
		if (body.Length < 10)
		{
			return 0;
		}
		return BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(8));
	}

	public static ushort LoginRoomRoom(byte[] body)
	{
		if (body.Length < 8)
		{
			return 0;
		}
		return BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(6));
	}

	public static string NormalizeCode(string? raw)
	{
		string text = (raw ?? "").Trim();
		Match match = Regex.Match(text, "[?&]code=([0-9A-Fa-f]+)");
		if (!match.Success)
		{
			return text.ToUpperInvariant();
		}
		return match.Groups[1].Value.ToUpperInvariant();
	}

	public static string? FindToken(string raw)
	{
		Match match = Regex.Match(raw ?? "", "[0-9A-Fa-f]{64}");
		if (!match.Success)
		{
			match = Regex.Match(raw ?? "", "[0-9A-Fa-f]{40}");
		}
		if (match.Success)
		{
			return match.Value.ToUpperInvariant();
		}
		return null;
	}

	public static string TokenText(byte[] body)
	{
		if (body.Length < 66)
		{
			return "";
		}
		return Encoding.ASCII.GetString(body, 2, 64).TrimEnd('\0');
	}

	public static byte[] BuildDirRecommend(string token, ushort ver = 2)
	{
		byte[] array = new byte[72];
		BinaryPrimitives.WriteUInt16BigEndian(array, ver);
		byte[] bytes = Encoding.ASCII.GetBytes((token ?? "").Trim());
		Array.Copy(bytes, 0, array, 8, Math.Min(bytes.Length, 64));
		return array;
	}

	public static DirReply DecodeDirReply(byte[] body)
	{
		DirReply dirReply = new DirReply();
		if (body != null && body.Length >= 8)
		{
			dirReply.Code = BinaryPrimitives.ReadUInt32BigEndian(body);
			dirReply.MsgLen = BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(4));
			dirReply.Count = BinaryPrimitives.ReadUInt16BigEndian(body.AsSpan(6));
			for (int i = 0; i < dirReply.Count; i++)
			{
				int num = 8 + i * 20;
				if (num + 20 <= body.Length)
				{
					Span<byte> span = body.AsSpan(num, 20);
					List<DirEntry> entries = dirReply.Entries;
					byte b = span[0];
					ref Span<byte> reference = ref span;
					ushort roomId = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(1, reference.Length - 1));
					byte flag = span[3];
					reference = ref span;
					ushort capacity = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(4, reference.Length - 4));
					reference = ref span;
					ushort online = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(6, reference.Length - 6));
					byte flags = span[8];
					reference = ref span;
					uint raw = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(9, reference.Length - 9));
					reference = ref span;
					uint seq = BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(13, reference.Length - 13));
					reference = ref span;
					entries.Add(new DirEntry(b, roomId, flag, capacity, online, flags, raw, seq, BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(17, reference.Length - 17)), span[19]));
					continue;
				}
				dirReply.Truncated = true;
				break;
			}
			dirReply.Trailing = body.Length - (8 + dirReply.Entries.Count * 20);
			return dirReply;
		}
		return dirReply;
	}

	public static uint ParseUin(string? raw)
	{
		uint result = 0u;
		uint result2 = 0u;
		object obj = raw;
		if (obj == null)
		{
			obj = "";
		}
		string text = ((string)obj).Trim();
		if (text.Length != 0)
		{
			if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = text;
				text = text2.Substring(2, text2.Length - 2);
			}
			if (text.Length == 0)
			{
				return 0u;
			}
			if (!text.All(char.IsAsciiDigit) || !uint.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out result))
			{
				if (!uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2))
				{
					return 0u;
				}
				return result2;
			}
			return result;
		}
		return 0u;
	}

	static LiveProto()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
