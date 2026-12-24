using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class CombatModeWire
{
	public static readonly byte[] EmptyActivity;

	public static bool TryDropScene(ReadOnlySpan<byte> input, ushort scene, out byte[] output)
	{
		output = input.ToArray();
		if (scene == 0)
		{
			return false;
		}
		int i;
		for (i = 0; i + 1 < input.Length && (input[i] != 149 || input[i + 1] != 39); i++)
		{
		}
		if (i + 20 <= input.Length)
		{
			int num = i;
			if (!TryParseAll(input.Slice(num, input.Length - num), out var frames))
			{
				return false;
			}
			List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
			bool flag = false;
			foreach (Adf.Frame item in frames)
			{
				uint cmdId = item.Head.CmdId;
				ushort num2 = ((cmdId - 196611 > 1) ? ((ushort)((cmdId == 196613) ? ((uint)((item.Body.Length >= 2) ? ((ushort)((item.Body[0] << 8) | item.Body[1])) : 0)) : 0u)) : ((ushort)((item.Body.Length >= 8) ? ((ushort)((item.Body[6] << 8) | item.Body[7])) : 0)));
				bool flag2 = num2 == scene;
				if (flag2)
				{
					cmdId = item.Head.CmdId;
					bool flag3 = cmdId - 196611 <= 2;
					flag2 = flag3;
				}
				if (!flag2)
				{
					list.Add(item);
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				int num3 = i;
				foreach (Adf.Frame item2 in list)
				{
					num3 += 20 + item2.Body.Length;
				}
				byte[] array = new byte[num3];
				input.Slice(0, i).CopyTo(array);
				int num4 = i;
				foreach (Adf.Frame item3 in list)
				{
					byte[] array2 = item3.ToBytes();
					array2.CopyTo(array, num4);
					num4 += array2.Length;
				}
				output = array;
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool TryImitateVip(ReadOnlySpan<byte> input, uint myUin, out byte[] output)
	{
		output = input.ToArray();
		if (myUin != 0)
		{
			int i;
			for (i = 0; i + 1 < input.Length && (input[i] != 149 || input[i + 1] != 39); i++)
			{
			}
			if (i + 20 <= input.Length)
			{
				int num = i;
				if (TryParseAll(input.Slice(num, input.Length - num), out var frames))
				{
					bool flag = false;
					List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
					foreach (Adf.Frame item in frames)
					{
						byte[] array = item.Body;
						bool flag2 = false;
						if (item.Head.CmdId != 196611 || array.Length < 191)
						{
							if (item.Head.CmdId == 196609 && array.Length >= 193)
							{
								if (BinaryPrimitives.ReadUInt32BigEndian(array.AsSpan(12)) == myUin && array[101] != 1)
								{
									byte[] array2 = array.ToArray();
									array2[101] = 1;
									array2[102] = 5;
									BinaryPrimitives.WriteUInt32BigEndian(array2.AsSpan(103), 30u);
									array = array2;
									flag2 = true;
								}
							}
							else if (item.Head.CmdId != 196612 || array.Length < 191)
							{
								if (item.Head.CmdId == 196629 && array.Length >= 101 && BinaryPrimitives.ReadUInt32BigEndian(array.AsSpan(6)) == myUin && array[99] != 1)
								{
									byte[] array3 = array.ToArray();
									array3[99] = 1;
									array3[100] = 5;
									array = array3;
									flag2 = true;
								}
							}
							else if (BinaryPrimitives.ReadUInt32BigEndian(array.AsSpan(10)) == myUin && array[99] != 1)
							{
								byte[] array4 = array.ToArray();
								array4[99] = 1;
								array4[100] = 5;
								BinaryPrimitives.WriteUInt32BigEndian(array4.AsSpan(101), 30u);
								array = array4;
								flag2 = true;
							}
						}
						else
						{
							byte[] array5 = array.ToArray();
							for (int j = 10; j + 181 <= array5.Length; j += 181)
							{
								if (BinaryPrimitives.ReadUInt32BigEndian(array5.AsSpan(j)) == myUin)
								{
									if (array5[j + 89] != 1)
									{
										array5[j + 89] = 1;
										array5[j + 90] = 5;
										BinaryPrimitives.WriteUInt32BigEndian(array5.AsSpan(j + 91), 30u);
										flag2 = true;
									}
									break;
								}
							}
							array = array5;
						}
						if (flag2)
						{
							flag = true;
							Adf.Head head = item.Head;
							head.Length = (ushort)array.Length;
							list.Add(new Adf.Frame(head, array));
						}
						else
						{
							list.Add(item);
						}
					}
					if (flag)
					{
						int num2 = i;
						foreach (Adf.Frame item2 in list)
						{
							num2 += 20 + item2.Body.Length;
						}
						byte[] array6 = new byte[num2];
						input.Slice(0, i).CopyTo(array6);
						int num3 = i;
						foreach (Adf.Frame item3 in list)
						{
							byte[] array7 = item3.ToBytes();
							array7.CopyTo(array6, num3);
							num3 += array7.Length;
						}
						output = array6;
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public static bool TryReadSelfVip(ReadOnlySpan<byte> input, uint myUin, out bool isVip)
	{
		isVip = false;
		if (myUin == 0)
		{
			return false;
		}
		int i;
		for (i = 0; i + 1 < input.Length && (input[i] != 149 || input[i + 1] != 39); i++)
		{
		}
		if (i + 20 > input.Length)
		{
			return false;
		}
		int num = i;
		if (!TryParseAll(input.Slice(num, input.Length - num), out var frames))
		{
			return false;
		}
		foreach (Adf.Frame item in frames)
		{
			byte[] body = item.Body;
			if (item.Head.CmdId != 196611 || body.Length < 191)
			{
				if (item.Head.CmdId == 196609 && body.Length >= 193)
				{
					if (BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(12)) == myUin)
					{
						isVip = body[101] != 0;
						return true;
					}
				}
				else if (item.Head.CmdId == 196612 && body.Length >= 191)
				{
					if (BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(10)) == myUin)
					{
						isVip = body[99] != 0;
						return true;
					}
				}
				else if (item.Head.CmdId == 196629 && body.Length >= 101 && BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(6)) == myUin)
				{
					isVip = body[99] != 0;
					return true;
				}
				continue;
			}
			for (int j = 10; j + 181 <= body.Length; j += 181)
			{
				if (BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(j)) == myUin)
				{
					isVip = body[j + 89] != 0;
					return true;
				}
			}
		}
		return false;
	}

	public static bool TryFixVipHeal(ReadOnlySpan<byte> input, out byte[] output)
	{
		output = input.ToArray();
		int i;
		for (i = 0; i + 1 < input.Length && (input[i] != 149 || input[i + 1] != 39); i++)
		{
		}
		if (i + 20 > input.Length)
		{
			return false;
		}
		int num = i;
		if (!TryParseAll(input.Slice(num, input.Length - num), out var frames))
		{
			return false;
		}
		bool flag = false;
		foreach (Adf.Frame item in frames)
		{
			if (item.Head.CmdId == 720920 && item.Body.Length >= 6 && (item.Body[0] | item.Body[1] | item.Body[2] | item.Body[3]) != 0)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		return DStgBkt5DU2(input, i, frames, (Adf.Frame f) => f.Head.CmdId == 720920 && f.Body.Length >= 6 && (f.Body[0] | f.Body[1] | f.Body[2] | f.Body[3]) != 0, new byte[6], out output);
	}

	public static int TryDropInjectedHealErrors(ReadOnlySpan<byte> input, uint injSerial, out byte[] output)
	{
		output = input.ToArray();
		int i;
		for (i = 0; i + 1 < input.Length && (input[i] != 149 || input[i + 1] != 39); i++)
		{
		}
		if (i + 20 <= input.Length)
		{
			int num = i;
			if (!TryParseAll(input.Slice(num, input.Length - num), out var frames))
			{
				return 0;
			}
			List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
			int num2 = 0;
			foreach (Adf.Frame item in frames)
			{
				if (item.Head.CmdId == 720911 && item.Head.Serial == injSerial && (item.Body.Length < 4 || (item.Body[0] | item.Body[1] | item.Body[2] | item.Body[3]) != 0))
				{
					num2++;
				}
				else
				{
					list.Add(item);
				}
			}
			if (num2 == 0)
			{
				return 0;
			}
			int num3 = i;
			foreach (Adf.Frame item2 in list)
			{
				num3 += 20 + item2.Body.Length;
			}
			byte[] array = new byte[num3];
			input.Slice(0, i).CopyTo(array);
			int num4 = i;
			foreach (Adf.Frame item3 in list)
			{
				byte[] array2 = item3.ToBytes();
				array2.CopyTo(array, num4);
				num4 += array2.Length;
			}
			output = array;
			return num2;
		}
		return 0;
	}

	public static int TryDropOutgoing(ReadOnlySpan<byte> input, Func<uint, bool> drop, out byte[] rest)
	{
		int num = 0;
		List<Adf.Frame>.Enumerator enumerator = default(List<Adf.Frame>.Enumerator);
		int num2 = 0;
		byte[] array = null;
		int num3 = 0;
		ReadOnlySpan<byte> readOnlySpan = default(ReadOnlySpan<byte>);
		while (true)
		{
			rest = input.ToArray();
			while (true)
			{
				int num4 = 0;
				while (true)
				{
					IL_003c:
					if (num4 + 1 < input.Length)
					{
						goto IL_0055;
					}
					goto IL_00a1;
					IL_00a1:
					while (true)
					{
						IL_00a1_2:
						if (num4 + 20 > input.Length)
						{
							goto IL_03bb;
						}
						while (true)
						{
							IL_00c2:
							int num5 = num4;
							if (TryParseAll(input.Slice(num5, input.Length - num5), out var frames))
							{
								List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
								int num6 = 28;
								while (true)
								{
									IL_0103:
									int num7 = num6;
									while (true)
									{
										switch (num7)
										{
										case 6:
											break;
										case 17:
											goto IL_003c;
										case 1:
											goto IL_0055;
										case 12:
											goto IL_0078;
										case 5:
											goto IL_00a1_2;
										case 4:
											goto IL_00c2;
										case 19:
											return 0;
										case 15:
											if (list.Count != 0)
											{
												goto case 20;
											}
											num = 0;
											goto case 2;
										case 2:
											enumerator = list.GetEnumerator();
											goto case 13;
										case 14:
											num2 = 0;
											goto case 18;
										case 11:
											try
											{
												while (enumerator.MoveNext())
												{
													byte[] array2 = enumerator.Current.ToBytes();
													array2.CopyTo(array, num2);
													num2 += array2.Length;
												}
											}
											finally
											{
												((IDisposable)enumerator).Dispose();
											}
											rest = array;
											return num3;
										case 20:
											num = num4;
											goto case 2;
										case 8:
											enumerator = list.GetEnumerator();
											goto case 11;
										case 10:
											array = new byte[num];
											num6 = 14;
											goto IL_0103;
										case 16:
											if (num3 == 0)
											{
												goto case 19;
											}
											goto case 15;
										case 13:
											try
											{
												while (enumerator.MoveNext())
												{
													num += 20 + enumerator.Current.Body.Length;
												}
											}
											finally
											{
												((IDisposable)enumerator).Dispose();
											}
											goto case 10;
										case 28:
											num3 = 0;
											enumerator = frames.GetEnumerator();
											num6 = 21;
											goto IL_0103;
										case 18:
											if (list.Count <= 0)
											{
												goto case 8;
											}
											readOnlySpan = input.Slice(0, num4);
											goto case 9;
										case 21:
											try
											{
												while (enumerator.MoveNext())
												{
													Adf.Frame current = enumerator.Current;
													if (!drop(current.Head.CmdId))
													{
														list.Add(current);
													}
													else
													{
														num3++;
													}
												}
											}
											finally
											{
												((IDisposable)enumerator).Dispose();
											}
											goto case 16;
										case 9:
											readOnlySpan.CopyTo(array);
											num2 = num4;
											goto case 8;
										case 1009:
											continue;
										case 0:
											goto IL_03a9;
										default:
											goto IL_03bb;
										case 7:
											goto end_IL_0032;
										}
										break;
									}
									break;
								}
								break;
							}
							goto IL_03a9;
							IL_03a9:
							return 0;
						}
						break;
						IL_03bb:
						return 0;
					}
					break;
					IL_0055:
					if (input[num4] != 149)
					{
						goto IL_03cb;
					}
					goto IL_0078;
					IL_0078:
					if (input[num4 + 1] != 39)
					{
						goto IL_03cb;
					}
					goto IL_00a1;
					IL_03cb:
					num4++;
				}
				continue;
				end_IL_0032:
				break;
			}
		}
	}

	private static bool DStgBkt5DU2(ReadOnlySpan<byte> input, int P_1, List<Adf.Frame> P_2, Func<Adf.Frame, bool> P_3, byte[] P_4, out byte[] P_5)
	{
		List<Adf.Frame> list = new List<Adf.Frame>(P_2.Count);
		foreach (Adf.Frame item2 in P_2)
		{
			Adf.Frame item;
			if (!P_3(item2))
			{
				item = item2;
			}
			else
			{
				Adf.Head head = item2.Head;
				head.Length = (ushort)P_4.Length;
				item = new Adf.Frame(head, (byte[])P_4.Clone());
			}
			list.Add(item);
		}
		int num = P_1;
		foreach (Adf.Frame item3 in list)
		{
			num += 20 + item3.Body.Length;
		}
		byte[] array = new byte[num];
		input.Slice(0, P_1).CopyTo(array);
		int num2 = P_1;
		foreach (Adf.Frame item4 in list)
		{
			byte[] array2 = item4.ToBytes();
			array2.CopyTo(array, num2);
			num2 += array2.Length;
		}
		P_5 = array;
		return true;
	}

	public static bool TryReplaceActivity(ReadOnlySpan<byte> input, byte[] stub, out byte[] output)
	{
		return TryReplaceBody(input, 722197u, stub, out output);
	}

	public static bool TryReplaceTask(ReadOnlySpan<byte> input, byte[] stub, out byte[] output)
	{
		return TryReplaceBody(input, 917505u, stub, out output);
	}

	public static bool TryRewriteCanCombat(ReadOnlySpan<byte> input, byte mask, out byte[] output)
	{
		output = input.ToArray();
		int i;
		for (i = 0; i + 1 < input.Length && (input[i] != 149 || input[i + 1] != 39); i++)
		{
		}
		if (i + 20 > input.Length)
		{
			return false;
		}
		int num = i;
		if (!TryParseAll(input.Slice(num, input.Length - num), out var frames))
		{
			return false;
		}
		bool flag = false;
		List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
		foreach (Adf.Frame item in frames)
		{
			if (item.Head.CmdId == 720897)
			{
				byte[] array = (byte[])item.Body.Clone();
				if (CombatCodec.TrySetCanCombat(array, mask))
				{
					Adf.Head head = item.Head;
					head.Length = (ushort)array.Length;
					list.Add(new Adf.Frame(head, array));
					flag = true;
					continue;
				}
			}
			list.Add(item);
		}
		if (!flag)
		{
			return false;
		}
		int num2 = i;
		foreach (Adf.Frame item2 in list)
		{
			num2 += 20 + item2.Body.Length;
		}
		byte[] array2 = new byte[num2];
		input.Slice(0, i).CopyTo(array2);
		int num3 = i;
		foreach (Adf.Frame item3 in list)
		{
			byte[] array3 = item3.ToBytes();
			array3.CopyTo(array2, num3);
			num3 += array3.Length;
		}
		output = array2;
		return true;
	}

	public static bool TryReplaceBody(ReadOnlySpan<byte> input, uint cmdId, byte[] stub, out byte[] output)
	{
		output = input.ToArray();
		int i;
		for (i = 0; i + 1 < input.Length && (input[i] != 149 || input[i + 1] != 39); i++)
		{
		}
		if (i + 20 <= input.Length)
		{
			int num = i;
			if (TryParseAll(input.Slice(num, input.Length - num), out var frames))
			{
				bool flag = false;
				List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
				foreach (Adf.Frame item in frames)
				{
					if (item.Head.CmdId == cmdId)
					{
						Adf.Head head = item.Head;
						head.Length = (ushort)stub.Length;
						list.Add(new Adf.Frame(head, (byte[])stub.Clone()));
						flag = true;
					}
					else
					{
						list.Add(item);
					}
				}
				if (!flag)
				{
					return false;
				}
				int num2 = i;
				foreach (Adf.Frame item2 in list)
				{
					num2 += 20 + item2.Body.Length;
				}
				byte[] array = new byte[num2];
				input.Slice(0, i).CopyTo(array);
				int num3 = i;
				foreach (Adf.Frame item3 in list)
				{
					byte[] array2 = item3.ToBytes();
					array2.CopyTo(array, num3);
					num3 += array2.Length;
				}
				output = array;
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool TryParseAll(ReadOnlySpan<byte> data, out List<Adf.Frame> frames)
	{
		Adf.Frame frame = default(Adf.Frame);
		frames = new List<Adf.Frame>();
		int num = 0;
		while (true)
		{
			if (num < data.Length)
			{
				int num2 = num;
				int num3 = Adf.TryRead(data.Slice(num2, data.Length - num2), out frame);
				if (num3 <= 0)
				{
					break;
				}
				frames.Add(frame);
				num += num3;
				continue;
			}
			return frames.Count > 0;
		}
		frames.Clear();
		return false;
	}

	public static OutgoingRewrite RewriteOutgoing(ReadOnlySpan<byte> input, CombatModeFilter filter)
	{
		OutgoingRewrite result = new OutgoingRewrite(Changed: false, input.ToArray(), 0, 0, null);
		if (filter.Enabled && input.Length >= 20)
		{
			List<Adf.Frame>.Enumerator enumerator = default(List<Adf.Frame>.Enumerator);
			List<Adf.Frame> list = null;
			byte[] array = null;
			int num = 0;
			int num2 = 0;
			string notice = null;
			int num3 = 0;
			int num4 = 0;
			while (true)
			{
				if (TryParseAll(input, out var frames))
				{
					int num5 = 19;
					while (true)
					{
						int num6 = num5;
						while (true)
						{
							switch (num6)
							{
							case 6:
								break;
							case 3:
								enumerator = list.GetEnumerator();
								goto case 1;
							case 0:
								return new OutgoingRewrite(Changed: true, array, num, num2, notice);
							case 4:
								num2 = 0;
								notice = null;
								goto default;
							case 7:
								enumerator = list.GetEnumerator();
								goto case 8;
							case 8:
								try
								{
									while (enumerator.MoveNext())
									{
										num3 += 20 + enumerator.Current.Body.Length;
									}
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								array = new byte[num3];
								num4 = 0;
								goto case 3;
							case 1:
								try
								{
									while (enumerator.MoveNext())
									{
										byte[] array2 = enumerator.Current.ToBytes();
										array2.CopyTo(array, num4);
										num4 += array2.Length;
									}
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								goto case 0;
							case 2:
								try
								{
									while (enumerator.MoveNext())
									{
										Adf.Frame current = enumerator.Current;
										CombatModeResult combatModeResult = filter.Intercept(current.Head.CmdId);
										if (combatModeResult.Decision == CombatModeDecision.Replace)
										{
											num++;
											byte[] p_ = combatModeResult.Replacement ?? Array.Empty<byte>();
											list.Add(GLFgBphwdfa(current, current.Head.CmdId, p_));
											if (combatModeResult.FollowUps.Count > 0)
											{
												foreach (var (p_2, p_3) in combatModeResult.FollowUps)
												{
													list.Add(GLFgBphwdfa(current, p_2, p_3));
													num2++;
												}
											}
											if (combatModeResult.Notice != null)
											{
												notice = combatModeResult.Notice;
											}
										}
										else
										{
											list.Add(current);
										}
									}
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								if (num == 0)
								{
									goto case 9;
								}
								num3 = 0;
								goto case 7;
							case 9:
								return result;
							default:
								list = new List<Adf.Frame>(frames.Count + 2);
								enumerator = frames.GetEnumerator();
								goto case 2;
							case 999:
								continue;
							case 19:
								goto IL_0354;
							case 5:
								goto IL_0368;
							case 10:
								goto end_IL_0056;
							}
							break;
						}
						break;
						IL_0354:
						num = 0;
						num5 = 4;
					}
					continue;
				}
				goto IL_0368;
				IL_0368:
				return result;
				end_IL_0056:
				break;
			}
		}
		return result;
	}

	public static bool TryFilterIncoming(ReadOnlySpan<byte> input, CombatModeFilter filter, out byte[] output, out int dropped)
	{
		output = input.ToArray();
		dropped = 0;
		if (!filter.Enabled || input.Length < 20)
		{
			return false;
		}
		if (!TryParseAll(input, out var frames))
		{
			return false;
		}
		List<Adf.Frame> list = new List<Adf.Frame>(frames.Count);
		foreach (Adf.Frame item in frames)
		{
			if (!filter.ShouldForward(item.Head.CmdId))
			{
				dropped++;
			}
			else
			{
				list.Add(item);
			}
		}
		if (dropped == 0)
		{
			return false;
		}
		int num = 0;
		foreach (Adf.Frame item2 in list)
		{
			num += 20 + item2.Body.Length;
		}
		byte[] array = new byte[num];
		int num2 = 0;
		foreach (Adf.Frame item3 in list)
		{
			byte[] array2 = item3.ToBytes();
			array2.CopyTo(array, num2);
			num2 += array2.Length;
		}
		output = array;
		return true;
	}

	private static Adf.Frame GLFgBphwdfa(Adf.Frame P_0, uint P_1, byte[] P_2)
	{
		return new Adf.Frame(new Adf.Head(P_0.Head.Version, P_1, P_0.Head.Uin, P_0.Head.Serial, 0, (ushort)P_2.Length), P_2);
	}

	static CombatModeWire()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		EmptyActivity = Convert.FromHexString("0a3d08ffffffffffffffffff011230c4e3b2bbd4dac5c5d0d0b0f1d6d0a3acb8cfbdf4c8a5b2cebcd3c5c5cebbd5bdb6b7bdf8c8ebc5c5d0d0b0f1b0c9a1a3");
	}
}
