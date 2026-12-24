using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Net.Recovered;

internal static class GameDirectoryClient
{
	private ref struct DirectoryPacketReader
	{
		private ReadOnlySpan<byte> _remaining;
		public bool IsValid { get; private set; }
		public int FieldNumber { get; private set; }
		public int WireType { get; private set; }
		public ulong Integer { get; private set; }
		public ReadOnlySpan<byte> Bytes { get; private set; }

		public DirectoryPacketReader(ReadOnlySpan<byte> body)
		{
			_remaining = body;
			IsValid = true;
		}

		public bool MoveNext()
		{
			if (!IsValid || _remaining.IsEmpty)
				return false;
			if (!TryReadVarint(out ulong tag) || tag >> 3 is 0 or > 536870911)
				return Fail();

			FieldNumber = (int)(tag >> 3);
			WireType = (int)(tag & 7);
			Integer = 0;
			Bytes = default;
			switch (WireType)
			{
				case 0:
					if (!TryReadVarint(out ulong value))
						return Fail();
					Integer = value;
					return true;
				case 1: return ReadBytes(8);
				case 5: return ReadBytes(4);
				case 2:
					if (!TryReadVarint(out ulong length) || length > int.MaxValue)
						return Fail();
					return ReadBytes((int)length);
				default: return Fail();
			}
		}

		private bool Fail()
		{
			IsValid = false;
			return false;
		}

		private bool ReadBytes(int length)
		{
			if (length > _remaining.Length)
				return Fail();
			Bytes = _remaining[..length];
			_remaining = _remaining[length..];
			return true;
		}

		private bool TryReadVarint(out ulong value)
		{
			value = 0;
			for (int shift = 0; shift <= 63 && !_remaining.IsEmpty; shift += 7)
			{
				byte next = _remaining[0];
				_remaining = _remaining[1..];
				if (shift == 63 && next > 1)
					return false;
				value |= (ulong)(next & 0x7F) << shift;
				if (next < 128)
					return true;
			}
			return false;
		}

		static DirectoryPacketReader()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct QueryRoomsAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<IReadOnlyList<LiveProto.DirEntry>> _003C_003Et__builder;

		public uint uin;

		public byte[] activeToken;

		public CancellationToken ct;

		private CancellationTokenSource _003Ctimeout_003E5__2;

		private CancellationToken _003Ctoken_003E5__3;

		private SortedDictionary<ushort, LiveProto.DirEntry> _003Crooms_003E5__4;

		private ushort _003Ccursor_003E5__5;

		private int _003Cpages_003E5__6;

		private int _003CconsecutiveDisconnects_003E5__7;

		private TcpClient _003Cclient_003E5__8;

		private NetworkStream _003Cstream_003E5__9;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			IReadOnlyList<LiveProto.DirEntry> result;
			try
			{
				if ((uint)num > 1u)
				{
					if (uin == 0 || activeToken == null || activeToken.Length != 64 || !Array.TrueForAll(activeToken, delegate(byte b)
					{
						if (b < 65)
						{
							if (b >= 48 && b <= 57)
							{
								goto IL_004f;
							}
						}
						else if (b < 97)
						{
							if (b <= 70)
							{
								goto IL_004f;
							}
						}
						else if (b <= 102)
						{
							goto IL_004f;
						}
						return false;
						IL_004f:
						return true;
					}))
					{
						throw new InvalidOperationException("缺少当前游戏登录凭据，请重新进房间后查询");
					}
					_003Ctimeout_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(ct);
				}
				try
				{
					if ((uint)num > 1u)
					{
						_003Ctimeout_003E5__2.CancelAfter(TimeSpan.FromSeconds(25.0));
						_003Ctoken_003E5__3 = _003Ctimeout_003E5__2.Token;
						_003Crooms_003E5__4 = new SortedDictionary<ushort, LiveProto.DirEntry>();
						_003Ccursor_003E5__5 = 1;
						_003Cpages_003E5__6 = 0;
						_003CconsecutiveDisconnects_003E5__7 = 0;
						goto IL_04f7;
					}
					goto IL_00e4;
					IL_00e4:
					;
					int num10 = default(int);
					Unsafe.SkipInit<int>(out num10);
					bool flag = false;
					QueryRoomsAsyncStateMachine callbackState1 = this;
					try
					{
						ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						else
						{
							if (num == 1)
							{
								goto IL_0200;
							}
							awaiter = _003Cclient_003E5__8.ConnectAsync("dir.17roco.qq.com", 443, _003Ctoken_003E5__3).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						awaiter.GetResult();
						_003Cstream_003E5__9 = _003Cclient_003E5__8.GetStream();
						goto IL_0200;
						IL_0200:
						try
						{
							if (num != 1)
							{
								goto IL_0376;
							}
							ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0239;
							IL_0239:
							if (!jx5yjdSfgYn(awaiter2.GetResult(), out var P_, out var entries))
							{
								throw new InvalidDataException("目录服拒绝查询或房间列表不完整");
							}
							if (entries.Count != 0)
							{
								int num11 = P_ + entries.Count;
								if (num11 != _003Ccursor_003E5__5)
								{
									if (P_ >= _003Ccursor_003E5__5 && num11 <= 65535 && entries.Count <= 8)
									{
										IEnumerator<LiveProto.DirEntry> enumerator = entries.GetEnumerator();
										try
										{
											while (enumerator.MoveNext())
											{
												LiveProto.DirEntry current = enumerator.Current;
												_003Crooms_003E5__4[current.RoomId] = current;
											}
										}
										finally
										{
											if (num < 0)
											{
												enumerator?.Dispose();
											}
										}
										_003Ccursor_003E5__5 = (ushort)num11;
										_003Cpages_003E5__6++;
										_003CconsecutiveDisconnects_003E5__7 = 0;
										goto IL_0376;
									}
									throw new InvalidDataException("目录服返回了无效的分页位置");
								}
								result = _003Crooms_003E5__4.Values.ToArray();
							}
							else
							{
								result = _003Crooms_003E5__4.Values.ToArray();
							}
							goto end_IL_0138;
							IL_0376:
							if (_003Cpages_003E5__6 < 1024)
							{
								awaiter2 = sGWyjDwrg7j(_003Cstream_003E5__9, uin, _003Ccursor_003E5__5, activeToken, _003Ctoken_003E5__3).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_0239;
							}
						}
						finally
						{
							if (num < 0 && _003Cstream_003E5__9 != null)
							{
								((IDisposable)_003Cstream_003E5__9).Dispose();
							}
						}
						_003Cstream_003E5__9 = null;
						goto IL_04a5;
						end_IL_0138:;
					}
					catch (Exception ex) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						Exception ex2 = ex;
						return ((Func<bool>)delegate
						{
							if (!callbackState1._003Ctoken_003E5__3.IsCancellationRequested)
							{
								if (callbackState1._003CconsecutiveDisconnects_003E5__7 < 2)
								{
									num10 = ((!(ex2 is InvalidDataException)) ? 1 : 0);
									goto IL_007f;
								}
							}
							num10 = 0;
							goto IL_007f;
							IL_007f:
							flag = (byte)num10 != 0;
							if (flag)
							{
								flag = ((ex2 is SocketException || ex2 is IOException) ? true : false);
							}
							return flag;
						})();
					}).Invoke())
					{
						_003CconsecutiveDisconnects_003E5__7++;
						goto IL_04a5;
					}
					finally
					{
						if (num < 0 && _003Cclient_003E5__8 != null)
						{
							((IDisposable)_003Cclient_003E5__8).Dispose();
						}
					}
					goto end_IL_00b3;
					IL_04f7:
					if (_003Cpages_003E5__6 >= 1024)
					{
						throw new InvalidDataException("目录服没有确认房间列表结束");
					}
					_003Cclient_003E5__8 = new TcpClient
					{
						NoDelay = true
					};
					goto IL_00e4;
					IL_04a5:
					_003Cclient_003E5__8 = null;
					goto IL_04f7;
					end_IL_00b3:;
				}
				finally
				{
					if (num < 0 && _003Ctimeout_003E5__2 != null)
					{
						((IDisposable)_003Ctimeout_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctimeout_003E5__2 = null;
				_003Ctoken_003E5__3 = default(CancellationToken);
				_003Crooms_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctimeout_003E5__2 = null;
			_003Ctoken_003E5__3 = default(CancellationToken);
			_003Crooms_003E5__4 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static QueryRoomsAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReadRoomPageAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public ushort cursor;

		public byte[] activeToken;

		public uint uin;

		public NetworkStream stream;

		public CancellationToken ct;

		private byte[] _003Cbody_003E5__2;

		private byte[] _003Crequest_003E5__3;

		private byte[] _003Cheader_003E5__4;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private uint _003Ccmd_003E5__5;

		private uint _003CresponseUin_003E5__6;

		private byte[] _003Cresponse_003E5__7;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			byte[] result;
			try
			{
				ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter;
				int num2;
				switch (num)
				{
				case 1:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_0213;
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_01a4;
				default:
					_003Cbody_003E5__2 = JpByjJgTAPN(cursor, 8, activeToken);
					_003Crequest_003E5__3 = Adf.Create(458755u, uin, 0u, _003Cbody_003E5__2, 0).ToBytes();
					goto case 0;
				case 0:
					{
						try
						{
							if (num == 0)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								awaiter = stream.WriteAsync(_003Crequest_003E5__3, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							awaiter.GetResult();
						}
						finally
						{
							if (num < 0)
							{
								Array.Clear(_003Cbody_003E5__2);
								Array.Clear(_003Crequest_003E5__3);
							}
						}
						_003Cheader_003E5__4 = new byte[20];
						goto IL_0314;
					}
					IL_01a4:
					awaiter.GetResult();
					if (_003Ccmd_003E5__5 != 459012)
					{
						if (_003Ccmd_003E5__5 != 458756 || (_003CresponseUin_003E5__6 != 0 && _003CresponseUin_003E5__6 != uin))
						{
							throw new InvalidDataException("目录服返回了不匹配的房间列表");
						}
						result = _003Cresponse_003E5__7;
						break;
					}
					goto IL_0314;
					IL_0213:
					awaiter.GetResult();
					if (BinaryPrimitives.ReadUInt16BigEndian(_003Cheader_003E5__4) != 38183)
					{
						throw new InvalidDataException("目录服没有返回有效的游戏帧");
					}
					_003Ccmd_003E5__5 = BinaryPrimitives.ReadUInt32BigEndian(_003Cheader_003E5__4.AsSpan(4));
					_003CresponseUin_003E5__6 = BinaryPrimitives.ReadUInt32BigEndian(_003Cheader_003E5__4.AsSpan(8));
					num2 = BinaryPrimitives.ReadUInt16BigEndian(_003Cheader_003E5__4.AsSpan(18));
					_003Cresponse_003E5__7 = new byte[num2];
					awaiter = stream.ReadExactlyAsync(_003Cresponse_003E5__7, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 2;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01a4;
					IL_0314:
					awaiter = stream.ReadExactlyAsync(_003Cheader_003E5__4, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (awaiter.IsCompleted)
					{
						goto IL_0213;
					}
					_003C_003E1__state = 1;
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbody_003E5__2 = null;
				_003Crequest_003E5__3 = null;
				_003Cheader_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbody_003E5__2 = null;
			_003Crequest_003E5__3 = null;
			_003Cheader_003E5__4 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static ReadRoomPageAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[AsyncStateMachine(typeof(QueryRoomsAsyncStateMachine))]
	public static Task<IReadOnlyList<LiveProto.DirEntry>> OG1yjOeeVUd(uint P_0, byte[] P_1, CancellationToken P_2)
	{
		QueryRoomsAsyncStateMachine stateMachine = default(QueryRoomsAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<IReadOnlyList<LiveProto.DirEntry>>.Create();
		stateMachine.uin = P_0;
		stateMachine.activeToken = P_1;
		stateMachine.ct = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ReadRoomPageAsyncStateMachine))]
	private static Task<byte[]> sGWyjDwrg7j(NetworkStream P_0, uint P_1, ushort P_2, byte[] P_3, CancellationToken P_4)
	{
		ReadRoomPageAsyncStateMachine stateMachine = default(ReadRoomPageAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<byte[]>.Create();
		stateMachine.stream = P_0;
		stateMachine.uin = P_1;
		stateMachine.cursor = P_2;
		stateMachine.activeToken = P_3;
		stateMachine.ct = P_4;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static byte[] JpByjJgTAPN(ushort P_0, ushort P_1, ReadOnlySpan<byte> P_2)
	{
		if (P_2.Length != 64)
		{
			throw new ArgumentException("目录服登录凭据长度错误", "activeToken");
		}
		byte[] array = new byte[68];
		BinaryPrimitives.WriteUInt16BigEndian(array, P_0);
		BinaryPrimitives.WriteUInt16BigEndian(array.AsSpan(2), P_1);
		P_2.CopyTo(array.AsSpan(4));
		return array;
	}

	public static bool jx5yjdSfgYn(ReadOnlySpan<byte> P_0, out ushort P_1, out IReadOnlyList<LiveProto.DirEntry> entries)
	{
		P_1 = 0;
		entries = Array.Empty<LiveProto.DirEntry>();
		if (P_0.Length < 10 || BinaryPrimitives.ReadUInt32BigEndian(P_0) != 0)
		{
			return false;
		}
		ref ReadOnlySpan<byte> reference = ref P_0;
		int num = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(4, reference.Length - 4));
		if (num > P_0.Length - 10)
		{
			return false;
		}
		int num2 = 6 + num;
		reference = ref P_0;
		int num3 = num2 + 2;
		int num4 = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(num3, reference.Length - num3));
		if (P_0.Length != num2 + 4 + num4 * 20)
		{
			return false;
		}
		byte[] array = new byte[8 + num4 * 20];
		reference = ref P_0;
		num3 = num2 + 2;
		reference.Slice(num3, reference.Length - num3).CopyTo(array.AsSpan(6));
		LiveProto.DirReply dirReply = LiveProto.DecodeDirReply(array);
		if (!dirReply.Truncated && dirReply.Trailing == 0 && !dirReply.Entries.Any((LiveProto.DirEntry e) => e.RoomId == 0))
		{
			reference = ref P_0;
			num3 = num2;
			P_1 = BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(num3, reference.Length - num3));
			entries = dirReply.Entries;
			return true;
		}
		return false;
	}

	public static QueryLadder[] EQayjYGLOhE(ReadOnlySpan<byte> P_0)
	{
		List<QueryLadder> list = new List<QueryLadder>();
		DirectoryPacketReader directoryPacketReader = new DirectoryPacketReader(P_0);
		bool flag = false;
		while (directoryPacketReader.MoveNext())
		{
			if (directoryPacketReader.FieldNumber == 1 && directoryPacketReader.WireType == 2)
			{
				if (!IsSuccessfulStatus(directoryPacketReader.Bytes))
				{
					return Array.Empty<QueryLadder>();
				}
				flag = true;
			}
			else if (directoryPacketReader.FieldNumber == 2 && directoryPacketReader.WireType == 2)
			{
				QueryLadder? queryLadder = aw5yj4t0eeK(directoryPacketReader.Bytes);
				if (queryLadder.HasValue)
				{
					QueryLadder valueOrDefault = queryLadder.GetValueOrDefault();
					list.Add(valueOrDefault);
				}
			}
		}
		if (!flag || !directoryPacketReader.IsValid)
		{
			return Array.Empty<QueryLadder>();
		}
		return list.OrderBy((QueryLadder r) => r.Rank).ToArray();
	}

	private static QueryLadder? aw5yj4t0eeK(ReadOnlySpan<byte> P_0)
	{
		DirectoryPacketReader directoryPacketReader = new DirectoryPacketReader(P_0);
		uint num = 0u;
		int num2 = 0;
		int num3 = -1;
		int num4 = -1;
		int num5 = -1;
		string nickname = "";
		bool flag = false;
		while (directoryPacketReader.MoveNext())
		{
			if (directoryPacketReader.FieldNumber != 2 || directoryPacketReader.WireType != 2)
			{
				if (directoryPacketReader.WireType != 0 || directoryPacketReader.Integer > uint.MaxValue)
				{
					continue;
				}
				if (directoryPacketReader.FieldNumber == 1)
				{
					num = (uint)directoryPacketReader.Integer;
				}
				if (directoryPacketReader.Integer <= int.MaxValue)
				{
					switch (directoryPacketReader.FieldNumber)
					{
					case 3:
						num3 = (int)directoryPacketReader.Integer;
						break;
					case 5:
						num2 = (int)directoryPacketReader.Integer;
						break;
					case 9:
						num5 = (int)directoryPacketReader.Integer;
						flag = true;
						break;
					case 4:
						num4 = (int)directoryPacketReader.Integer;
						break;
					}
				}
			}
			else
			{
				nickname = CombatText.Decode(directoryPacketReader.Bytes);
			}
		}
		if (directoryPacketReader.IsValid && num != 0 && num2 > 0 && num3 >= 0 && num4 >= 0)
		{
			return new QueryLadder(num, num2, num4, num3, nickname, (flag && num5 >= 0 && num5 <= 25) ? new int?(num5) : ((int?)null));
		}
		return null;
	}

	public static LadderProfile? lEVyjeXq66i(ReadOnlySpan<byte> P_0)
	{
		DirectoryPacketReader directoryPacketReader = new DirectoryPacketReader(P_0);
		bool flag = false;
		uint winPoint = 0u;
		uint allNums = 0u;
		uint leftPlayTimes = 0u;
		int rankLevel = -1;
		while (true)
		{
			if (!directoryPacketReader.MoveNext())
			{
				if (!flag || !directoryPacketReader.IsValid)
				{
					return null;
				}
				return new LadderProfile(winPoint, allNums, leftPlayTimes, rankLevel);
			}
			if (directoryPacketReader.FieldNumber == 1 && directoryPacketReader.WireType == 2)
			{
				if (!IsSuccessfulStatus(directoryPacketReader.Bytes))
				{
					break;
				}
				flag = true;
			}
			else if (directoryPacketReader.WireType == 0 && directoryPacketReader.Integer <= uint.MaxValue)
			{
				switch (directoryPacketReader.FieldNumber)
				{
				case 20:
					allNums = (uint)directoryPacketReader.Integer;
					break;
				case 3:
					winPoint = (uint)directoryPacketReader.Integer;
					break;
				case 8:
					rankLevel = (int)directoryPacketReader.Integer;
					break;
				case 9:
					leftPlayTimes = (uint)directoryPacketReader.Integer;
					break;
				}
			}
		}
		return null;
	}

	public static byte[] CreateRankQueryBody(uint target)
	{
		if (target == 0)
			throw new ArgumentOutOfRangeException(nameof(target));

		Span<byte> body = stackalloc byte[6];
		body[0] = 8; // protobuf ?? 1??? UIN?varint ???
		int length = 1;
		while (target > 127)
		{
			body[length++] = (byte)((target & 0x7F) | 0x80);
			target >>= 7;
		}
		body[length++] = (byte)target;
		return body[..length].ToArray();
	}

	public static uint ReadRankQueryTarget(ReadOnlySpan<byte> body)
	{
		var reader = new DirectoryPacketReader(body);
		if (!reader.MoveNext() || reader.FieldNumber != 1 || reader.WireType != 0 || reader.Integer > uint.MaxValue)
			return 0;

		uint target = (uint)reader.Integer;
		return !reader.MoveNext() && reader.IsValid ? target : 0;
	}

	public static QueryRank? ParseRankReply(uint target, ReadOnlySpan<byte> body)
	{
		if (target == 0)
			return null;

		var reader = new DirectoryPacketReader(body);
		bool success = false;
		int rankLevel = -1, winTimes = -1, winNums = -1, fightTimes = -1;
		QueryStar? peakStars = null;
		while (reader.MoveNext())
		{
			if (reader.FieldNumber == 1 && reader.WireType == 2)
			{
				if (!IsSuccessfulStatus(reader.Bytes))
					return null;
				success = true;
				continue;
			}
			if (reader.FieldNumber == 4)
			{
				if (reader.WireType != 2)
					return null;
				peakStars = ParsePeakStars(reader.Bytes);
				if (!peakStars.HasValue || !peakStars.Value.IsValid())
					return null;
				continue;
			}
			if (reader.WireType != 0 || reader.Integer > int.MaxValue)
				continue;

			switch (reader.FieldNumber)
			{
				case 2: winTimes = (int)reader.Integer; break;
				case 3: rankLevel = (int)reader.Integer; break;
				case 5: winNums = (int)reader.Integer; break;
				case 6: fightTimes = (int)reader.Integer; break;
			}
		}
		if (!success || !reader.IsValid || rankLevel < 0 || winTimes < 0 || winNums < 0 || fightTimes < 0)
			return null;

		return new QueryRank(target, rankLevel, peakStars, winNums, winTimes, fightTimes);
	}

	private static QueryStar? ParsePeakStars(ReadOnlySpan<byte> body)
	{
		var reader = new DirectoryPacketReader(body);
		int rank = -1, smallRank = -1, stars = -1;
		while (reader.MoveNext())
		{
			if (reader.WireType != 0 || reader.Integer > int.MaxValue)
				continue;
			switch (reader.FieldNumber)
			{
				case 1: rank = (int)reader.Integer; break;
				case 2: smallRank = (int)reader.Integer; break;
				case 3: stars = (int)reader.Integer; break;
			}
		}
		return reader.IsValid && rank >= 0 && smallRank >= 0 && stars >= 0
			? new QueryStar(rank, smallRank, stars) : null;
	}

	private static bool IsSuccessfulStatus(ReadOnlySpan<byte> body)
	{
		var reader = new DirectoryPacketReader(body);
		bool success = false;
		while (reader.MoveNext())
		{
			if (reader.FieldNumber != 1 || reader.WireType != 0)
				continue;
			if (reader.Integer != 0)
				return false;
			success = true;
		}
		return reader.IsValid && success;
	}

	static GameDirectoryClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
