using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Deobfuscation;

internal class EmbeddedAssemblyResolver
{
	private enum CompressionHeaderField
	{

	}

	internal class QuickLzResourceCodec
	{
		private unsafe static uint yyWKJUoEHmn(void* P_0, uint P_1)
		{
			uint result = 0u;
			if (BitConverter.IsLittleEndian)
			{
				result = *(uint*)P_0;
			}
			else
			{
				switch (P_1)
				{
				case 4u:
					result = (uint)(*(byte*)P_0 | (((byte*)P_0)[1] << 8) | (((byte*)P_0)[2] << 16) | (((byte*)P_0)[3] << 24));
					break;
				case 3u:
					result = (uint)(*(byte*)P_0 | (((byte*)P_0)[1] << 8) | (((byte*)P_0)[2] << 16));
					break;
				case 2u:
					result = (uint)(*(byte*)P_0 | (((byte*)P_0)[1] << 8));
					break;
				case 1u:
					result = *(byte*)P_0;
					break;
				}
			}
			return result;
		}

		private unsafe static void dv7KJmdym4l(uint P_0, void* P_1, uint P_2)
		{
			if (BitConverter.IsLittleEndian)
			{
				switch (P_2)
				{
				case 2u:
				case 3u:
				case 4u:
					*(uint*)P_1 = P_0;
					break;
				case 1u:
					*(byte*)P_1 = (byte)P_0;
					break;
				}
				return;
			}
			switch (P_2)
			{
			case 4u:
				*(byte*)P_1 = (byte)P_0;
				((sbyte*)P_1)[1] = (sbyte)(byte)(P_0 >> 8);
				((sbyte*)P_1)[2] = (sbyte)(byte)(P_0 >> 16);
				((sbyte*)P_1)[3] = (sbyte)(byte)(P_0 >> 24);
				break;
			case 3u:
				*(byte*)P_1 = (byte)P_0;
				((sbyte*)P_1)[1] = (sbyte)(byte)(P_0 >> 8);
				((sbyte*)P_1)[2] = (sbyte)(byte)(P_0 >> 16);
				break;
			case 2u:
				*(byte*)P_1 = (byte)P_0;
				((sbyte*)P_1)[1] = (sbyte)(byte)(P_0 >> 8);
				break;
			case 1u:
				*(byte*)P_1 = (byte)P_0;
				break;
			}
		}

		private unsafe static bool ATUKJtG8qA6(void* P_0, void* P_1, uint P_2)
		{
			bool flag = true;
			uint num = 0u;
			while (flag && num < P_2)
			{
				flag = ((byte*)P_0)[num] == ((byte*)P_1)[num];
				num++;
			}
			return flag;
		}

		private unsafe static bool T3QKJwlMKaF(void* P_0, string P_1)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(P_1);
			fixed (byte* ptr = bytes)
			{
				return ATUKJtG8qA6(P_0, ptr, (uint)bytes.Length);
			}
		}

		private unsafe static void FWVKJCAACH6(void* P_0, byte P_1, uint P_2)
		{
			for (uint num = 0u; num < P_2; num++)
			{
				((sbyte*)P_0)[num] = (sbyte)P_1;
			}
		}

		private unsafe static void YlPKJhVoQ5w(void* P_0, void* P_1, uint P_2)
		{
			for (uint num = 0u; num < P_2; num++)
			{
				((sbyte*)P_0)[num] = ((sbyte*)P_1)[num];
			}
		}

		private unsafe static void DYEKJXhgY3m(void* P_0, string P_1)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(P_1);
			fixed (byte* ptr = bytes)
			{
				YlPKJhVoQ5w(P_0, ptr, (uint)bytes.Length);
			}
		}

		private unsafe static void fKLKJRUxWCx(byte* P_0, byte* P_1, uint P_2)
		{
			if (BitConverter.IsLittleEndian)
			{
				if (P_2 < 5)
				{
					*(int*)P_0 = *(int*)P_1;
					return;
				}
				byte* ptr = P_0 + P_2;
				while (P_0 < ptr)
				{
					*(int*)P_0 = *(int*)P_1;
					P_0 += 4;
					P_1 += 4;
				}
			}
			else if (P_2 > 8 && P_1 + P_2 < P_0)
			{
				YlPKJhVoQ5w(P_0, P_1, P_2);
			}
			else
			{
				byte* ptr2 = P_0 + P_2;
				while (P_0 < ptr2)
				{
					*P_0 = *P_1;
					P_0++;
					P_1++;
				}
			}
		}

		private unsafe static uint kl9KJQeSi20(byte[] P_0, uint P_1, CompressionHeaderField P_2)
		{
			uint result = 0u;
			fixed (byte* ptr = P_0)
			{
				if (T3QKJwlMKaF(ptr + P_1, "QCLZ"))
				{
					result = ((uint*)(ptr + P_1))[(int)P_2];
				}
			}
			return result;
		}

		private static uint H1IKJNrGvob(byte[] P_0)
		{
			return kl9KJQeSi20(P_0, 0u, (CompressionHeaderField)2);
		}

		public static uint cIIKJ25CiO1(byte[] P_0, uint P_1)
		{
			return kl9KJQeSi20(P_0, P_1, (CompressionHeaderField)3);
		}

		private unsafe static uint hTqKJ9ONk2I(byte[] P_0, uint P_1, byte[] P_2, uint P_3)
		{
			fixed (byte* ptr = P_0)
			{
				fixed (byte* ptr2 = P_2)
				{
					byte* ptr3 = ptr + P_1;
					uint num = 32u;
					byte* ptr4 = ptr3 + P_3 - 1;
					byte* ptr5 = ptr3 + 1;
					byte** ptr6 = (byte**)(ptr2 + P_3 + 36000 - sizeof(byte*) * 4096 - (long)(ptr2 + P_3) % 8L);
					byte* ptr7 = ptr2 + num;
					byte* ptr8 = ptr2 + num + 4 + 1;
					byte* ptr9 = ptr8;
					byte* ptr10 = ptr5;
					uint num2 = 1073741824u;
					uint* ptr11 = (uint*)ptr2;
					byte* ptr12 = ptr4 - 16;
					DYEKJXhgY3m(ptr11, "QCLZ");
					*ptr2 = 81;
					ptr2[1] = 67;
					ptr2[2] = 76;
					ptr2[3] = 90;
					dv7KJmdym4l(3u, ptr11 + 1, 4u);
					dv7KJmdym4l(P_3, ptr11 + 3, 4u);
					for (uint num3 = 0u; num3 < 4096; num3++)
					{
						ptr6[num3] = ptr3;
					}
					(ptr2 + num)[4] = *ptr3;
					while (ptr5 < ptr12 - 2050)
					{
						if ((num2 & 1) == 1)
						{
							if (ptr8 + 2050 + 128 > ptr2 + P_3 + 2050 + 256)
							{
								YlPKJhVoQ5w(ptr2 + num, ptr3, P_3);
								dv7KJmdym4l(0u, ptr11 + 4, 4u);
								dv7KJmdym4l(P_3 + num + 4, ptr11 + 2, 4u);
								DYEKJXhgY3m(ptr2 + yyWKJUoEHmn(ptr11 + 2, 4u) - 4, "QCLZ");
								return yyWKJUoEHmn(ptr11 + 2, 4u);
							}
							dv7KJmdym4l((uint)((num2 >> 1) | int.MinValue), ptr7, 4u);
							ptr7 = ptr8;
							ptr8 += 4;
							num2 = 2147483648u;
							if (ptr8 - ptr9 > ptr5 - ptr10 && ptr5 + 4100 < ptr12)
							{
								for (; ptr5 < ptr10 + 2050 - 32; ptr5 += 31)
								{
									dv7KJmdym4l(2147483648u, ptr8 - 4, 4u);
									fKLKJRUxWCx(ptr8, ptr5, 31u);
									ptr8 += 35;
								}
								ptr10 = ptr5;
								ptr9 = ptr8;
								ptr7 = ptr8 - 4;
							}
						}
						uint num4;
						if (yyWKJUoEHmn(ptr5, 4u) == yyWKJUoEHmn(ptr5 + 1, 4u))
						{
							num4 = yyWKJUoEHmn(ptr5, 4u);
							byte* ptr13 = ptr5;
							for (ptr5 += 5; num4 == yyWKJUoEHmn(ptr5, 4u) && ptr5 < ptr13 + 2050 - 4; ptr5 += 4)
							{
							}
							dv7KJmdym4l(((num4 & 0xFF) << 16) | (uint)(int)(ptr5 - ptr13 << 4) | 0xF, ptr8, 4u);
							ptr8 += 3;
							num2 = (num2 >> 1) | 0x80000000u;
							continue;
						}
						num4 = yyWKJUoEHmn(ptr5, 4u);
						uint num3 = ((num4 >> 12) ^ num4) & 0xFFF;
						byte* ptr14 = ptr6[num3];
						ptr6[num3] = ptr5;
						if ((!BitConverter.IsLittleEndian) ? (ptr5 - ptr14 <= 131071 && ptr5 - ptr14 > 3 && *ptr5 == *ptr14 && ptr5[1] == ptr14[1] && ptr5[2] == ptr14[2]) : (ptr5 - ptr14 <= 131071 && ptr5 - ptr14 > 3 && ((*(uint*)ptr14 ^ *(uint*)ptr5) & 0xFFFFFF) == 0))
						{
							uint num5 = (uint)(ptr5 - ptr14);
							if ((!BitConverter.IsLittleEndian) ? (ptr14[3] != ptr5[3]) : (*(uint*)ptr14 != *(uint*)ptr5))
							{
								if (num5 <= 63)
								{
									*ptr8 = (byte)(num5 << 2);
									ptr8++;
									num2 = (num2 >> 1) | 0x80000000u;
									ptr5 += 3;
								}
								else if (num5 <= 16383)
								{
									dv7KJmdym4l((num5 << 2) | 1, ptr8, 2u);
									ptr8 += 2;
									num2 = (num2 >> 1) | 0x80000000u;
									ptr5 += 3;
								}
								else
								{
									*ptr8 = *ptr5;
									ptr8++;
									ptr5++;
									num2 >>= 1;
								}
							}
							else
							{
								num2 = (num2 >> 1) | 0x80000000u;
								uint num6;
								for (num6 = 3u; ptr14[num6] == ptr5[num6] && num6 < 2050; num6++)
								{
								}
								ptr5 += num6;
								if (num6 <= 18 && num5 <= 1023)
								{
									dv7KJmdym4l((num6 - 3 << 2) | (num5 << 6) | 2, ptr8, 2u);
									ptr8 += 2;
								}
								else if (num6 <= 34 && num5 <= 65535)
								{
									dv7KJmdym4l((num6 - 3 << 3) | (num5 << 8) | 3, ptr8, 3u);
									ptr8 += 3;
								}
								else if (num6 >= 3)
								{
									dv7KJmdym4l((num6 - 3 << 4) | (num5 << 15) | 7, ptr8, 4u);
									ptr8 += 4;
								}
							}
						}
						else
						{
							*ptr8 = *ptr5;
							ptr8++;
							ptr5++;
							num2 >>= 1;
						}
					}
					while (ptr5 <= ptr4)
					{
						if ((num2 & 1) == 1)
						{
							dv7KJmdym4l((num2 >> 1) | 0x80000000u, ptr7, 4u);
							ptr7 = ptr8;
							ptr8 += 4;
							num2 = 2147483648u;
						}
						*ptr8 = *ptr5;
						ptr8++;
						ptr5++;
						num2 >>= 1;
					}
					while ((num2 & 1) != 1)
					{
						num2 >>= 1;
					}
					dv7KJmdym4l((num2 >> 1) | 0x80000000u, ptr7, 4u);
					ptr8 += 4;
					dv7KJmdym4l(1u, ptr11 + 4, 4u);
					dv7KJmdym4l((uint)(ptr8 - ptr2 - 1 + 4), ptr11 + 2, 4u);
					DYEKJXhgY3m(ptr2 + yyWKJUoEHmn(ptr11 + 2, 4u) - 4, "QCLZ");
				}
			}
			return H1IKJNrGvob(P_2);
		}

		private unsafe static uint y5IKJkBiQBa(byte[] P_0, uint P_1, byte[] P_2)
		{
			fixed (byte* ptr = P_0)
			{
				fixed (byte* ptr2 = P_2)
				{
					byte* ptr3 = ptr + P_1;
					uint num = 32u;
					byte* ptr4 = ptr3 + num;
					byte* ptr5 = ptr2;
					uint* ptr6 = (uint*)ptr3;
					byte* ptr7 = ptr2 + yyWKJUoEHmn(ptr6 + 3, 4u);
					uint num2 = 1u;
					uint[] array = new uint[16]
					{
						4u, 0u, 1u, 0u, 2u, 0u, 1u, 0u, 3u, 0u,
						1u, 0u, 2u, 0u, 1u, 0u
					};
					byte* ptr8 = ptr7 - 4;
					if (!T3QKJwlMKaF(ptr6, "QCLZ"))
					{
						return 0u;
					}
					if (yyWKJUoEHmn(ptr6 + 1, 4u) != 3)
					{
						return 0u;
					}
					if (!T3QKJwlMKaF(ptr3 + yyWKJUoEHmn(ptr6 + 2, 4u) - 4, "QCLZ"))
					{
						return 0u;
					}
					if (yyWKJUoEHmn(ptr6 + 4, 4u) != 1)
					{
						YlPKJhVoQ5w(ptr2, ptr3 + num, yyWKJUoEHmn(ptr6 + 3, 4u));
						return yyWKJUoEHmn(ptr6 + 3, 4u);
					}
					if (ptr5 >= ptr8)
					{
						ptr4 += 4;
						while (ptr5 < ptr7)
						{
							*ptr5 = *ptr4;
							ptr5++;
							ptr4++;
						}
						return (uint)(ptr5 - ptr2);
					}
					while (true)
					{
						if (num2 == 1)
						{
							num2 = yyWKJUoEHmn(ptr4, 4u);
							ptr4 += 4;
						}
						uint num3 = yyWKJUoEHmn(ptr4, 4u);
						if ((num2 & 1) == 1)
						{
							num2 >>= 1;
							if ((num3 & 3) == 0)
							{
								uint num4 = (num3 & 0xFF) >> 2;
								fKLKJRUxWCx(ptr5, ptr5 - num4, 3u);
								ptr5 += 3;
								ptr4++;
							}
							else if ((num3 & 2) == 0)
							{
								uint num4 = (num3 & 0xFFFF) >> 2;
								fKLKJRUxWCx(ptr5, ptr5 - num4, 3u);
								ptr5 += 3;
								ptr4 += 2;
							}
							else if ((num3 & 1) == 0)
							{
								uint num4 = (num3 & 0xFFFF) >> 6;
								uint num5 = ((num3 >> 2) & 0xF) + 3;
								fKLKJRUxWCx(ptr5, ptr5 - num4, num5);
								ptr5 += num5;
								ptr4 += 2;
							}
							else if ((num3 & 4) == 0)
							{
								uint num4 = (num3 & 0xFFFFFF) >> 8;
								uint num5 = ((num3 >> 3) & 0x1F) + 3;
								fKLKJRUxWCx(ptr5, ptr5 - num4, num5);
								ptr5 += num5;
								ptr4 += 3;
							}
							else if ((num3 & 8) == 0)
							{
								uint num4 = num3 >> 15;
								uint num5 = ((num3 >> 4) & 0x7FF) + 3;
								fKLKJRUxWCx(ptr5, ptr5 - num4, num5);
								ptr5 += num5;
								ptr4 += 4;
							}
							else
							{
								byte b = (byte)(num3 >> 16);
								uint num5 = (num3 >> 4) & 0xFFF;
								FWVKJCAACH6(ptr5, b, num5);
								ptr5 += num5;
								ptr4 += 3;
							}
						}
						else
						{
							fKLKJRUxWCx(ptr5, ptr4, 4u);
							ptr5 += array[num2 & 0xF];
							ptr4 += array[num2 & 0xF];
							num2 >>= (int)(byte)array[num2 & 0xF];
							if (ptr5 >= ptr8)
							{
								break;
							}
						}
					}
					while (ptr5 < ptr7)
					{
						if (num2 == 1)
						{
							ptr4 += 4;
							num2 = 2147483648u;
						}
						*ptr5 = *ptr4;
						ptr5++;
						ptr4++;
						num2 >>= 1;
					}
					return (uint)(ptr5 - ptr2);
				}
			}
		}

		private static byte[] ea1KJpI6YNx(string P_0)
		{
			byte[] array = null;
			FileStream fileStream = File.Open(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
				return array;
			}
			finally
			{
				fileStream.Close();
			}
		}

		public static byte[] I3vKJsdUh3K(string P_0)
		{
			return qHAKJAsiTsG(ea1KJpI6YNx(P_0));
		}

		public static byte[] uSkKJTtNlOx(string P_0)
		{
			return C9rKJ1muuSD(ea1KJpI6YNx(P_0));
		}

		public static byte[] qHAKJAsiTsG(byte[] P_0)
		{
			return jAuKJzlsRi9(P_0, 0u, Convert.ToUInt32(P_0.Length));
		}

		public static byte[] C9rKJ1muuSD(byte[] P_0)
		{
			return xc3KdbO3NBX(P_0, 0u);
		}

		internal static object BQLKJf719hj(byte[] P_0)
		{
			return Type.GetTypeFromHandle(typeof(global::System.Reflection.Assembly).TypeHandle).GetMethod("Load ".Trim(), new Type[1] { typeof(byte[]) }).Invoke(null, new object[1] { P_0 });
		}

		public static byte[] jAuKJzlsRi9(byte[] P_0, uint P_1, uint P_2)
		{
			byte[] array = new byte[P_2 + 36000];
			uint num = hTqKJ9ONk2I(P_0, P_1, array, P_2);
			byte[] array2 = new byte[num];
			for (uint num2 = 0u; num2 < num; num2++)
			{
				array2[num2] = array[num2];
			}
			return array2;
		}

		public static byte[] xc3KdbO3NBX(byte[] P_0, uint P_1)
		{
			uint num = cIIKJ25CiO1(P_0, P_1);
			byte[] array = null;
			if (num != 0)
			{
				array = new byte[num];
				y5IKJkBiQBa(P_0, P_1, array);
			}
			return array;
		}
	}

	private static string[] ShvKJWO1Jr7 = new string[0];

	private static object taWKJqFcgl5 = null;

	private static bool nxlKJvhar1m = false;

	private static bool U52KJBxdaXl = false;

	private static void P5hKJVfqxEt()
	{
		int num = 266;
		int num9 = default(int);
		byte[] array7 = default(byte[]);
		byte[] array3 = default(byte[]);
		byte[] array2 = default(byte[]);
		int num3 = default(int);
		int num16 = default(int);
		int num4 = default(int);
		uint num19 = default(uint);
		int num22 = default(int);
		uint num36 = default(uint);
		byte[] array5 = default(byte[]);
		int num20 = default(int);
		uint num21 = default(uint);
		byte[] array6 = default(byte[]);
		uint num24 = default(uint);
		int num18 = default(int);
		int num15 = default(int);
		uint num17 = default(uint);
		MemoryStream memoryStream = default(MemoryStream);
		int num25 = default(int);
		int num14 = default(int);
		int num12 = default(int);
		int num23 = default(int);
		byte[] array4 = default(byte[]);
		uint num34 = default(uint);
		byte[] array8 = default(byte[]);
		int num11 = default(int);
		BrotliStream brotliStream = default(BrotliStream);
		int num6 = default(int);
		int num8 = default(int);
		uint num13 = default(uint);
		while (!nxlKJvhar1m)
		{
			while (true)
			{
				IL_1515:
				MainObfuscationRuntime.RuntimeResourceReader RuntimeResourceReader = new MainObfuscationRuntime.RuntimeResourceReader((Stream)CupadyKYfZ4v2dxFVFH5(YCV5QcKY1CSuhdmG2fqX(typeof(MainObfuscationRuntime).TypeHandle).Assembly, "6K64DVH7pncVIA2exW.0FaW1W0Ja3k8J3XAu9"));
				while (true)
				{
					IL_1f0a:
					GjXcC5K4bx5s1aROYSnB(EVZFYHKYzhUpXEyfeikS(RuntimeResourceReader), 0L);
					while (true)
					{
						IL_0c86:
						byte[] array = new byte[0];
						int num2 = 89;
						if (B8R8PQKYAHYaZwvxPGl4() != null)
						{
							goto IL_0012;
						}
						goto IL_1a32;
						IL_0012:
						int num10;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num != 414)
								{
									if (num == 1395)
									{
										goto IL_0010;
									}
									goto case 246;
								}
								num9 = 115;
								num = 116;
								goto case 116;
							case 140:
								array7 = array3;
								num10 = 71;
								goto IL_000e;
							case 226:
								array2[18] = 53;
								goto case 308;
							case 252:
								array2[5] = (byte)num3;
								goto case 50;
							case 148:
								num16++;
								goto case 132;
							case 367:
								num4 = 126;
								num = 301;
								goto case 301;
							case 266:
								break;
							case 23:
								num9 = 144;
								num = 12;
								goto case 12;
							case 171:
								array2[14] = (byte)num9;
								num2 = 266;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 238;
							case 210:
								num3 = 166;
								num2 = 69;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 3;
							case 200:
								array2[22] = 138;
								num2 = 75;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 298;
							case 81:
								array3[14] = (byte)num4;
								goto case 187;
							case 117:
								array3 = new byte[16];
								goto case 77;
							case 393:
								num4 = 93;
								num2 = 52;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 220;
							case 101:
								array3[2] = (byte)num4;
								num2 = 23;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 263;
							case 298:
								array2[22] = 73;
								num2 = 9;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 158;
							case 329:
								array2[5] = (byte)num9;
								goto case 315;
							case 125:
								num3 = 158;
								num2 = 78;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 381;
							case 158:
								array2[13] = (byte)num9;
								goto case 396;
							case 275:
								array2[5] = (byte)num9;
								num2 = 80;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 4;
							case 311:
								num9 = 99;
								goto case 183;
							case 322:
								num3 = 164;
								goto case 194;
							case 377:
								num9 = 159;
								num2 = 48;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 287;
							case 90:
								num4 = 102;
								num2 = 72;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 58;
							case 227:
								array3[13] = (byte)num4;
								num2 = 174;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 334;
							case 73:
								array3[0] = (byte)num4;
								num2 = 374;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 157;
							case 119:
								array3[11] = 146;
								goto case 68;
							case 407:
								array3[10] = 106;
								goto case 192;
							case 398:
								num3 = 90;
								goto case 299;
							case 163:
								array3[7] = 146;
								num2 = 313;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 319;
							case 325:
								array3[4] = 169;
								goto case 174;
							case 346:
								array3[12] = (byte)num4;
								goto case 79;
							case 289:
								array2[24] = 144;
								goto case 395;
							case 357:
								array2[4] = (byte)num9;
								goto case 267;
							case 371:
								num19 = 0u;
								goto case 338;
							case 258:
								array2[8] = (byte)num3;
								goto case 382;
							case 309:
								num22++;
								goto case 25;
							case 294:
								num36 <<= 8;
								num2 = 62;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 230;
							case 342:
								num9 = 56;
								goto case 328;
							case 257:
								num3 = 128;
								num = 203;
								goto case 203;
							case 270:
								array2[24] = 97;
								goto case 94;
							case 405:
								array5[num20 + 1] = (byte)((num21 & 0xFF00) >> 8);
								goto case 216;
							case 196:
								array2[23] = (byte)num9;
								num2 = 270;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 351;
							case 82:
								num9 = 193;
								goto case 279;
							case 151:
								array2[13] = (byte)num3;
								num10 = 335;
								goto IL_000e;
							case 184:
								array2[27] = (byte)num9;
								num10 = 149;
								goto IL_000e;
							case 116:
								array2[12] = (byte)num9;
								num2 = 379;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 201;
							case 319:
								array3[8] = 90;
								goto case 129;
							case 400:
								num4 = 134;
								goto case 150;
							case 300:
								array2[5] = (byte)num3;
								num2 = 255;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 139;
							case 14:
								num4 = 113;
								num2 = 91;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 164;
							case 185:
								num4 = 203;
								goto case 60;
							case 143:
								array3[0] = 116;
								num2 = 333;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 221;
							case 46:
								num9 = 154;
								goto case 254;
							case 42:
								array2[27] = (byte)num9;
								goto case 211;
							case 394:
								array3[10] = 134;
								goto case 247;
							case 145:
								array3[12] = 157;
								num2 = 336;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 253;
							case 291:
								array2[15] = 93;
								num2 = 216;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 223;
							case 264:
								num19 <<= 8;
								goto case 310;
							case 49:
								array2[23] = (byte)num9;
								goto case 286;
							case 197:
								num3 = 131;
								goto case 306;
							case 354:
								array3[12] = 141;
								goto case 190;
							case 331:
								array2[10] = (byte)num9;
								goto case 292;
							case 176:
								num4 = 137;
								goto case 347;
							case 127:
								array3[1] = (byte)num4;
								num2 = 235;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 297;
							case 10:
								array2[4] = (byte)num3;
								goto case 356;
							case 217:
								num3 = 164;
								num2 = 180;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 213;
							case 48:
								array2[14] = 188;
								num2 = 107;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 112;
							case 261:
								num3 = 120;
								num2 = 300;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 157;
							case 183:
								array2[0] = (byte)num9;
								num2 = 194;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 373;
							case 99:
								num4 = 150;
								goto case 100;
							case 132:
							case 363:
								if (num16 >= array7.Length)
								{
									goto case 375;
								}
								goto case 312;
							case 244:
								array2[12] = 76;
								num2 = 245;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 112;
							case 77:
								num4 = 195;
								goto case 73;
							case 147:
								array5[num20] = (byte)(num21 & 0xFF);
								num2 = 405;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 202;
							case 313:
								array2[30] = (byte)num3;
								num2 = 317;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 0;
							case 59:
								array3[9] = 100;
								goto case 99;
							case 212:
								num19 = (uint)((array6[num24 + 3] << 24) | (array6[num24 + 2] << 16) | (array6[num24 + 1] << 8) | array6[num24]);
								goto case 93;
							case 21:
								num18 = 0;
								num2 = 80;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 233;
							case 361:
								num4 = 103;
								num2 = 259;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 101;
							case 104:
								num9 = 98;
								goto case 97;
							case 157:
								array3[0] = 120;
								num2 = 155;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 143;
							case 26:
								array2[12] = (byte)num9;
								num2 = 293;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 377;
							case 307:
								goto IL_0c86;
							case 146:
								num15 = array6.Length / 4;
								num2 = 18;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 175;
							case 281:
								num13 += num17;
								goto case 108;
							case 213:
								array2[9] = (byte)num3;
								num2 = 207;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 24;
							case 370:
								array2[25] = (byte)num9;
								goto case 364;
							case 123:
								array2[26] = (byte)num9;
								goto case 167;
							case 392:
								array2[16] = 92;
								goto case 114;
							case 178:
								array2[29] = (byte)num9;
								goto case 302;
							case 45:
								num9 = 168;
								num2 = 296;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 49;
							case 243:
								num17 = 0u;
								goto case 371;
							case 8:
								array2[3] = 110;
								goto case 88;
							case 323:
								array2[23] = (byte)num9;
								num2 = 178;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 45;
							case 138:
								array3[6] = (byte)num4;
								goto case 367;
							case 32:
								array3[13] = (byte)num4;
								num2 = 43;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 82;
							case 102:
								num16 = 0;
								goto case 132;
							case 63:
								array2[30] = (byte)num9;
								num2 = 7;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 33;
							case 353:
								array2[9] = (byte)num3;
								goto case 19;
							case 97:
								array2[15] = (byte)num9;
								goto case 165;
							case 118:
								num9 = 161;
								num = 136;
								goto case 136;
							case 167:
								num3 = 128;
								num2 = 96;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 329;
							case 284:
								array2[2] = (byte)num9;
								goto case 220;
							case 296:
								array3[12] = 117;
								num2 = 128;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 354;
							case 349:
								num3 = 202;
								num2 = 378;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 202;
							case 11:
								array3[1] = (byte)num4;
								goto case 86;
							case 232:
								array3[8] = 143;
								goto case 126;
							case 186:
								array2[27] = (byte)num9;
								goto case 36;
							case 107:
								array2[28] = 98;
								goto case 219;
							case 153:
								num9 = 150;
								goto case 256;
							case 128:
								num24 = 0u;
								goto case 65;
							case 321:
								memoryStream = new MemoryStream();
								num2 = 250;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 80;
							case 310:
								num19 |= array6[^(1 + num25)];
								goto case 106;
							case 106:
								num25++;
								goto case 91;
							case 345:
								array2[20] = (byte)num9;
								num2 = 282;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 252;
							case 304:
								num3 = 85;
								goto case 204;
							case 251:
								array3[14] = (byte)num4;
								num = 352;
								goto case 352;
							case 105:
								if (num22 > 0)
								{
									goto case 294;
								}
								goto case 161;
							case 260:
								array3[4] = 173;
								num2 = 318;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 325;
							case 130:
								array2[20] = 118;
								goto case 89;
							case 399:
								num9 = 229;
								goto case 284;
							case 292:
								num3 = 173;
								goto case 327;
							case 364:
								array2[25] = 105;
								num2 = 98;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 246;
							case 324:
								array2[3] = (byte)num9;
								goto case 177;
							case 278:
							{
								int num35 = num14 % num12;
								num20 = num14 * 4;
								num24 = (uint)(num35 * 4);
								goto case 340;
							}
							case 378:
								array2[21] = (byte)num3;
								goto case 202;
							case 91:
							case 318:
								if (num25 < num23)
								{
									goto case 56;
								}
								goto case 93;
							case 114:
								num9 = 101;
								goto case 255;
							case 305:
								array3[2] = (byte)num4;
								goto case 185;
							case 340:
								num17 = (uint)((array4[num24 + 3] << 24) | (array4[num24 + 2] << 16) | (array4[num24 + 1] << 8) | array4[num24]);
								goto case 274;
							case 43:
								array3[13] = 128;
								goto case 55;
							case 337:
								array2[10] = 141;
								goto case 359;
							case 351:
								num3 = 216;
								goto case 152;
							case 308:
								num9 = 171;
								goto case 74;
							case 389:
								num4 = 88;
								goto case 81;
							case 25:
							case 64:
								if (num22 < num23)
								{
									goto case 105;
								}
								num2 = 1;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 326;
							case 333:
								num4 = 122;
								goto case 11;
							case 190:
								array3[12] = 136;
								num2 = 3;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 145;
							case 161:
								array5[num20 + num22] = (byte)((num34 & num36) >> num18);
								num2 = 309;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 301;
							case 131:
								array5[num20 + 3] = (byte)((num21 & 0xFF000000u) >> 24);
								goto case 326;
							case 54:
								array3[2] = 97;
								goto case 361;
							case 402:
								array2[2] = 120;
								num2 = 290;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 139;
							case 388:
								array2[31] = 151;
								num2 = 332;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 142;
							case 16:
								array2[1] = (byte)num3;
								num = 288;
								goto case 288;
							case 53:
								array2[30] = (byte)num3;
								goto case 242;
							case 375:
								array6 = array8;
								goto case 18;
							case 71:
								num11 = 1;
								num2 = 102;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 171;
							case 327:
								array2[10] = (byte)num3;
								goto case 337;
							case 0:
								num9 = 26;
								goto case 63;
							case 156:
								array3[4] = (byte)num4;
								num2 = 113;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 208;
							case 126:
								num4 = 205;
								goto case 316;
							case 201:
								num4 = 221;
								num = 127;
								goto case 127;
							case 206:
								array2[14] = (byte)num3;
								goto case 40;
							case 207:
								array2[9] = 84;
								goto case 6;
							case 397:
								array2[15] = (byte)num9;
								goto case 121;
							case 286:
								num9 = 145;
								num2 = 398;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 196;
							case 343:
								array2[28] = (byte)num9;
								num2 = 304;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 173;
							case 55:
								num4 = 116;
								num2 = 162;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 205;
							case 78:
								num3 = 97;
								goto case 313;
							case 256:
								array2[11] = (byte)num9;
								num = 386;
								goto case 386;
							case 86:
								array3[1] = 160;
								goto case 201;
							case 273:
								num3 = 196;
								goto case 320;
							case 222:
								num3 = 108;
								num2 = 16;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 324;
							case 142:
								num9 = 210;
								goto case 193;
							case 169:
								if (num23 <= 0)
								{
									goto case 109;
								}
								goto case 137;
							case 24:
								array2[26] = 6;
								goto case 273;
							case 141:
								num9 = 145;
								goto case 158;
							case 61:
								array2[7] = 108;
								goto case 7;
							case 254:
								array2[20] = (byte)num9;
								goto case 208;
							case 245:
								num3 = 79;
								goto case 151;
							case 18:
								num23 = array6.Length % 4;
								goto case 146;
							case 134:
								nxlKJvhar1m = true;
								num2 = 183;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								return;
							case 209:
								array3[6] = 201;
								goto case 160;
							case 152:
								array2[7] = (byte)num3;
								num2 = 210;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 197;
							case 316:
								array3[8] = (byte)num4;
								num2 = 73;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 240;
							case 203:
								array2[4] = (byte)num3;
								goto case 339;
							case 57:
								array3[10] = (byte)num4;
								goto case 394;
							case 205:
								array3[13] = (byte)num4;
								goto case 58;
							case 396:
								array2[13] = 207;
								goto case 295;
							case 274:
								num36 = 255u;
								num2 = 21;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 269;
							case 272:
								array2[30] = (byte)num9;
								goto case 23;
							case 301:
								array3[6] = (byte)num4;
								num2 = 209;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 145;
							case 376:
								num4 = 110;
								num2 = 306;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 251;
							case 369:
								array2[25] = (byte)num3;
								num2 = 0;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 336;
							case 285:
								array2[19] = 138;
								num2 = 5;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 4;
							case 162:
								num12 = array4.Length / 4;
								num2 = 51;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 314;
							case 268:
								array2[30] = (byte)num9;
								goto case 51;
							case 366:
								array2[3] = (byte)num3;
								goto case 154;
							case 334:
								num4 = 170;
								goto case 32;
							case 194:
								array2[11] = (byte)num3;
								goto case 153;
							case 231:
								array2[2] = 127;
								goto case 133;
							case 234:
								array3[5] = (byte)num4;
								goto case 135;
							case 312:
								array4[num16] ^= array7[num16];
								num = 148;
								goto case 148;
							case 181:
								array2[15] = 162;
								num2 = 156;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 104;
							case 225:
								return;
							case 352:
								array3[14] = 147;
								num2 = 189;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 297;
							case 47:
								array3[9] = 109;
								goto case 59;
							case 168:
							case 380:
								taWKJqFcgl5 = XsKQl7K4HnoDaMXlVuaT(array);
								goto case 221;
							case 41:
								array2[17] = 118;
								goto case 20;
							case 379:
								num9 = 48;
								goto case 26;
							case 202:
								array2[21] = 224;
								goto case 120;
							case 195:
								array2[6] = 173;
								goto case 29;
							case 365:
								array2[28] = (byte)num9;
								num2 = 31;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 256;
							case 182:
								if (num11 == 0)
								{
									num = 380;
									goto case 168;
								}
								goto case 172;
							case 249:
								if (num23 > 0)
								{
									num = 13;
									goto case 13;
								}
								goto case 355;
							case 283:
								array2[20] = (byte)num3;
								num2 = 272;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 130;
							case 189:
								array3[15] = 190;
								goto case 87;
							case 72:
								array3[15] = (byte)num4;
								goto case 140;
							case 122:
								array2[3] = (byte)num9;
								num2 = 64;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 35;
							case 299:
								array2[0] = (byte)num3;
								goto case 311;
							case 326:
							case 362:
								num14++;
								goto case 303;
							case 265:
								goto IL_1515;
							case 87:
								array3[15] = 108;
								goto case 236;
							case 60:
								array3[2] = (byte)num4;
								num = 54;
								goto case 54;
							case 237:
								array2[7] = (byte)num3;
								num = 111;
								goto case 111;
							case 174:
								num4 = 16;
								num2 = 0;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 234;
							case 218:
								array2[0] = (byte)num9;
								num10 = 398;
								goto IL_000e;
							case 160:
								num4 = 94;
								goto case 239;
							case 3:
								array3[3] = 212;
								num2 = 38;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 260;
							case 179:
								num3 = 132;
								num2 = 280;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 84;
							case 9:
								array2[23] = 71;
								goto case 276;
							case 387:
								taWKJqFcgl5 = XsKQl7K4HnoDaMXlVuaT(bVWjaTK4ui7Q4AamTEhd(memoryStream));
								goto case 115;
							case 66:
								num3 = 154;
								goto case 283;
							case 175:
								array5 = new byte[array6.Length];
								num2 = 162;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 239;
							case 271:
								if (num14 == num15 - 1)
								{
									num2 = 141;
									if (B8R8PQKYAHYaZwvxPGl4() != null)
									{
										continue;
									}
									goto case 249;
								}
								goto case 355;
							case 51:
								num9 = 90;
								num = 272;
								goto case 272;
							case 198:
								array2[17] = 164;
								goto case 226;
							case 65:
								num14 = 0;
								num2 = 63;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 303;
							case 40:
								num3 = 112;
								goto case 401;
							case 44:
								num9 = 98;
								goto case 344;
							case 34:
								array2[6] = (byte)num9;
								goto case 195;
							case 30:
								num13 += num17;
								goto case 212;
							case 276:
								num9 = 213;
								goto case 323;
							case 70:
								array2[11] = (byte)num3;
								num10 = 414;
								goto IL_000e;
							case 314:
								num13 = 0u;
								num10 = 243;
								goto IL_000e;
							case 7:
								num3 = 49;
								goto case 237;
							case 38:
								num4 = 164;
								goto case 156;
							case 68:
								array3[11] = 91;
								num2 = 277;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 120;
							case 187:
								num4 = 104;
								num = 229;
								goto case 229;
							case 12:
								array2[30] = (byte)num9;
								num2 = 72;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 78;
							case 74:
								array2[18] = (byte)num9;
								goto case 75;
							case 287:
								array2[12] = (byte)num9;
								goto case 62;
							case 109:
								num24 = (uint)num20;
								goto case 30;
							case 98:
								num3 = 90;
								goto case 360;
							case 80:
								if (num14 == num15 - 1)
								{
									goto case 169;
								}
								goto case 109;
							case 382:
								array2[9] = 160;
								num2 = 107;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 217;
							case 341:
								array2[16] = 104;
								goto case 392;
							case 360:
								array2[25] = (byte)num3;
								num10 = 28;
								goto IL_000e;
							case 13:
								num34 = num13 ^ num19;
								goto case 103;
							case 149:
								num9 = 122;
								num2 = 42;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 181;
							case 230:
								num18 += 8;
								goto case 161;
							case 94:
								array2[24] = 111;
								num10 = 214;
								goto IL_000e;
							case 204:
								array2[29] = (byte)num3;
								num2 = 315;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 118;
							case 120:
								array2[22] = 125;
								goto case 200;
							case 192:
								num4 = 122;
								goto case 57;
							case 170:
								num9 = 32;
								num2 = 178;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 132;
							case 221:
							case 358:
							case 384:
								ShvKJWO1Jr7 = (string[])Ig5PtqK4GDJoM8rpGJf6((Assembly)taWKJqFcgl5);
								goto case 134;
							case 17:
								array2[1] = 141;
								num2 = 210;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 344;
							case 233:
								num15++;
								num10 = 128;
								goto IL_000e;
							case 373:
								array2[1] = 138;
								goto case 17;
							case 4:
								num3 = 138;
								goto case 252;
							case 35:
								num9 = 164;
								goto case 324;
							case 95:
								num4 = 89;
								num2 = 138;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 400;
							case 395:
								array2[24] = 24;
								goto case 124;
							case 332:
								array2[31] = 206;
								goto case 385;
							case 290:
								array2[2] = 133;
								num2 = 386;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 399;
							case 220:
								num9 = 117;
								num = 122;
								goto case 122;
							case 277:
								num4 = 130;
								goto case 248;
							case 100:
								array3[9] = (byte)num4;
								num = 407;
								goto case 407;
							case 103:
								num22 = 0;
								num2 = 306;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 25;
							case 136:
								array2[29] = (byte)num9;
								goto case 39;
							case 320:
								array2[27] = (byte)num3;
								goto case 241;
							case 37:
								array3[3] = 122;
								goto case 176;
							case 216:
								array5[num20 + 2] = (byte)((num21 & 0xFF0000) >> 16);
								goto case 131;
							case 193:
								array2[19] = (byte)num9;
								num10 = 66;
								goto IL_000e;
							case 280:
								num9 = 105;
								num2 = 330;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 331;
							case 238:
								num3 = 119;
								goto case 206;
							case 355:
								num21 = num13 ^ num19;
								num2 = 197;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 147;
							case 401:
								array2[14] = (byte)num3;
								goto case 48;
							case 269:
								array = array5;
								num2 = 182;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 170;
							case 336:
								array2[25] = 10;
								goto case 391;
							case 259:
								array3[10] = 186;
								num = 119;
								goto case 119;
							case 113:
								array3[4] = 126;
								goto case 383;
							case 129:
								array3[8] = 71;
								goto case 232;
							case 92:
							case 228:
								taWKJqFcgl5 = XsKQl7K4HnoDaMXlVuaT(Pvx4x6K4P73j0iG6JH9b(array, 0u));
								goto case 221;
							case 263:
								num4 = 88;
								num = 224;
								goto case 224;
							case 368:
								num9 = 62;
								goto case 343;
							case 335:
								num3 = 175;
								goto case 83;
							case 52:
								array3[14] = (byte)num4;
								goto case 376;
							case 159:
								goto IL_1a32;
							case 214:
								num3 = 126;
								num2 = 335;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 374;
							case 22:
								num3 = 142;
								goto case 10;
							case 96:
								array2[26] = (byte)num3;
								num2 = 24;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 320;
							case 293:
								array3[5] = 81;
								goto case 400;
							case 112:
								array2[14] = 232;
								num2 = 223;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 181;
							case 215:
								num9 = 109;
								num = 184;
								goto case 184;
							case 236:
								array3[15] = 122;
								goto case 90;
							case 89:
								array2[20] = 111;
								goto case 403;
							case 155:
								array2[4] = 139;
								goto case 297;
							case 385:
								array4 = array2;
								goto case 117;
							case 381:
								array2[28] = (byte)num3;
								goto case 107;
							case 19:
								array2[9] = 169;
								goto case 280;
							case 328:
								array2[29] = (byte)num9;
								goto case 170;
							case 240:
								array3[9] = 95;
								goto case 47;
							case 386:
								array2[11] = 97;
								goto case 173;
							case 199:
								num9 = 100;
								goto case 218;
							case 374:
								array2[24] = (byte)num3;
								goto case 289;
							case 188:
								array2[12] = (byte)num9;
								num2 = 94;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 244;
							case 224:
								array3[3] = (byte)num4;
								num2 = 10;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 390;
							case 39:
								array2[29] = 97;
								goto case 342;
							case 306:
								array2[7] = (byte)num3;
								num2 = 61;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 106;
							case 239:
								array3[7] = (byte)num4;
								goto case 14;
							case 180:
								num3 = 189;
								goto case 258;
							case 404:
								array2[15] = (byte)num9;
								num2 = 379;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 341;
							case 223:
								num9 = 105;
								num2 = 2;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 397;
							case 317:
								array2[5] = (byte)num3;
								goto case 261;
							case 344:
								array2[8] = (byte)num9;
								num10 = 180;
								goto IL_000e;
							case 67:
								array2[25] = (byte)num3;
								goto case 27;
							case 20:
								num9 = 124;
								goto case 76;
							case 56:
								if (num25 > 0)
								{
									num2 = 264;
									if (B8R8PQKYAHYaZwvxPGl4() == null)
									{
										continue;
									}
									break;
								}
								goto case 310;
							case 139:
								num9 = 28;
								goto case 275;
							case 191:
								array2[11] = 35;
								goto case 15;
							case 246:
								array2[3] = (byte)num9;
								num2 = 303;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 155;
							case 137:
								num19 = 0u;
								num = 281;
								goto case 281;
							case 50:
								num9 = 151;
								goto case 34;
							case 5:
								array2[19] = 146;
								num2 = 44;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 142;
							case 88:
								num9 = 47;
								num2 = 363;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 246;
							case 250:
								brotliStream = new BrotliStream(new MemoryStream(array), CompressionMode.Decompress);
								goto case 85;
							case 267:
								array2[4] = 166;
								goto case 22;
							case 84:
								array2[17] = (byte)num3;
								num2 = 198;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 376;
							case 76:
								array2[17] = (byte)num9;
								goto case 179;
							case 241:
								array2[27] = 148;
								goto case 215;
							case 115:
								RrcxlOK4KtNwwXDJDkO2(memoryStream);
								num2 = 287;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 221;
							case 339:
								num9 = 104;
								num2 = 329;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 45;
							case 1:
								goto IL_1d49;
							case 350:
								num9 = 157;
								goto case 372;
							case 330:
								num3 = 126;
								num2 = 410;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 353;
							case 75:
								array2[18] = 80;
								goto case 285;
							case 391:
								num9 = 125;
								goto case 123;
							case 229:
								array3[14] = (byte)num4;
								goto case 393;
							case 303:
							case 348:
								if (num14 < num15)
								{
									goto case 278;
								}
								num2 = 275;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 269;
							case 235:
								num4 = 178;
								num2 = 163;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 305;
							case 390:
								array3[3] = 103;
								goto case 37;
							case 279:
								array2[1] = (byte)num9;
								goto case 222;
							case 29:
								array2[6] = 244;
								num2 = 394;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 351;
							case 403:
								array2[20] = 90;
								num2 = 96;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 46;
							case 253:
								num4 = 244;
								num = 346;
								goto case 346;
							case 172:
								if (num11 == 1)
								{
									goto case 321;
								}
								num2 = 4;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 92;
							case 359:
								array2[10] = 122;
								num2 = 395;
								if (B8R8PQKYAHYaZwvxPGl4() != null)
								{
									continue;
								}
								goto case 191;
							case 27:
								num3 = 102;
								num = 369;
								goto case 369;
							case 79:
								num4 = 168;
								goto case 227;
							case 288:
								array2[1] = 78;
								goto case 231;
							case 177:
								num3 = 146;
								num2 = 366;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 12;
							case 133:
								array2[2] = 90;
								goto case 350;
							case 124:
								num9 = 92;
								goto case 370;
							case 248:
								array3[11] = (byte)num4;
								goto case 110;
							case 2:
								array3[13] = (byte)num4;
								num2 = 223;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 389;
							case 211:
								num9 = 128;
								goto case 186;
							case 356:
								array2[4] = 164;
								num10 = 257;
								goto IL_000e;
							case 406:
								goto IL_1f0a;
							case 295:
								num9 = 91;
								goto case 171;
							case 36:
								array2[27] = 243;
								goto case 125;
							case 302:
								num3 = 112;
								num2 = 209;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 53;
							case 262:
								goto IL_1f4e;
							case 108:
								num25 = 0;
								num2 = 91;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 184;
							case 242:
								num9 = 143;
								num2 = 187;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 268;
							case 383:
								array3[4] = 119;
								num = 260;
								goto case 260;
							case 255:
								array2[16] = (byte)num9;
								num2 = 41;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 312;
							case 28:
								num3 = 99;
								goto case 67;
							case 33:
								array2[31] = 94;
								goto case 388;
							case 315:
								num3 = 146;
								goto case 317;
							case 297:
								num9 = 75;
								num2 = 357;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 169;
							case 347:
								array3[3] = (byte)num4;
								goto case 3;
							case 219:
								num9 = 138;
								goto case 365;
							case 58:
								num4 = 156;
								goto case 2;
							case 135:
								array3[5] = 156;
								num2 = 293;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 241;
							case 85:
								try
								{
									VS7DUZK40TqBvVNakM3f(brotliStream, memoryStream);
									int num5 = 4;
									if (B8R8PQKYAHYaZwvxPGl4() != null)
									{
										while (true)
										{
											switch (num5)
											{
											default:
												if (num6 == 988)
												{
													num5 = num6;
													continue;
												}
												break;
											case 0:
												break;
											}
											break;
										}
									}
								}
								finally
								{
									int num7;
									if (brotliStream != null)
									{
										num7 = 1;
										if (LQqrefKYTqRqWu9tlucA())
										{
											goto IL_2077;
										}
										goto IL_208e;
									}
									goto end_IL_2067;
									IL_2077:
									while (true)
									{
										switch (num7)
										{
										default:
											if (num8 == 989)
											{
												goto IL_2076;
											}
											break;
										case 1:
											break;
										case 0:
											goto end_IL_2077;
										}
										goto IL_208e;
										IL_2076:
										num7 = num8;
										continue;
										end_IL_2077:
										break;
									}
									goto end_IL_2067;
									IL_208e:
									Ba1Ip2K4EULYqsxf4IoQ(brotliStream);
									num7 = 4;
									if (!LQqrefKYTqRqWu9tlucA())
									{
										goto IL_2077;
									}
									end_IL_2067:;
								}
								goto case 387;
							case 150:
								array3[6] = (byte)num4;
								num2 = 95;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 188;
							case 83:
								array2[13] = (byte)num3;
								goto case 141;
							case 6:
								array2[9] = 198;
								num2 = 155;
								if (!LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 330;
							case 173:
								num3 = 141;
								goto case 70;
							case 69:
								array2[1] = (byte)num3;
								num2 = 82;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 366;
							case 247:
								array3[10] = 150;
								goto case 259;
							case 282:
								array2[21] = 134;
								goto case 349;
							case 164:
								array3[7] = (byte)num4;
								num2 = 163;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								break;
							case 110:
								array3[12] = 90;
								num2 = 296;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 395;
							case 338:
								if (num23 <= 0)
								{
									goto case 128;
								}
								goto case 233;
							case 165:
								array2[15] = 169;
								num2 = 291;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 33;
							case 62:
								num9 = 156;
								num2 = 188;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 209;
							case 31:
								num3 = 95;
								goto case 166;
							case 208:
								num9 = 161;
								goto case 345;
							case 154:
								array2[3] = 112;
								num2 = 8;
								if (B8R8PQKYAHYaZwvxPGl4() == null)
								{
									continue;
								}
								goto case 55;
							case 111:
								array2[8] = 206;
								num2 = 44;
								if (LQqrefKYTqRqWu9tlucA())
								{
									continue;
								}
								goto case 158;
							case 166:
								array2[28] = (byte)num3;
								goto case 368;
							case 15:
								array2[11] = 50;
								goto case 322;
							case 121:
								num9 = 51;
								num = 404;
								goto case 404;
							case 372:
								array2[2] = (byte)num9;
								goto case 402;
							case 93:
							case 144:
							{
								uint num26 = num13;
								num13 = 255u;
								uint num27 = 620200425u;
								uint num28 = num26;
								uint num29 = 1345341785u;
								uint num30 = 756690420u;
								uint num31 = 189839404u;
								if (num27 == 0)
								{
									num27--;
								}
								uint num32 = num30 / num27 + num27;
								num27 = (num30 - num30) * num32 + num30;
								ulong num33 = num30 * num28;
								num33 |= 1;
								num29 = (uint)(num29 * num29 % num33);
								if (num28 == 0)
								{
									num28--;
								}
								num32 = num27 / num28 + num28;
								num28 = num27 - num27 + num32 + num27;
								num30 += num27;
								num29 = 294 * (num29 & 0x7FFFF) + (num29 >> 19);
								num28 = 7068 * (num28 & 0x7FFFF) - (num28 >> 19);
								num27 = 67471 * num27 - num30;
								num28 ^= num28 << 5;
								num28 += num28;
								num28 ^= num28 << 21;
								num28 += num30;
								num28 ^= num28 >> 3;
								num28 += num31;
								num28 = (((num29 << 19) + num28) ^ num28) + num28;
								num13 = num26 + (uint)(double)num28;
								goto case 271;
							}
							}
							break;
						}
						break;
						IL_1a32:
						array8 = (byte[])oUPpfuK4gSPk1u70NFBo(RuntimeResourceReader, (int)If78gGK4yk0FbjR0SZ2a(EVZFYHKYzhUpXEyfeikS(RuntimeResourceReader)));
						num2 = 47;
						if (B8R8PQKYAHYaZwvxPGl4() != null)
						{
							goto IL_0012;
						}
						goto IL_1d49;
						IL_1d49:
						array2 = new byte[32];
						goto IL_1f4e;
						IL_1f4e:
						array2[0] = 213;
						num10 = 199;
						goto IL_000e;
						IL_000e:
						num = num10;
						goto IL_0010;
						IL_0010:
						num2 = num;
						goto IL_0012;
					}
					break;
				}
				break;
			}
		}
	}

	internal static string[] rycKJlC0cl3(Assembly P_0)
	{
		if (P_0 == Type.GetTypeFromHandle(typeof(global::Mimi.Deobfuscation.EmbeddedAssemblyResolver).TypeHandle).Assembly)
		{
			if (!nxlKJvhar1m)
			{
				P5hKJVfqxEt();
			}
			List<string> list = new List<string>();
			list.AddRange(P_0.GetManifestResourceNames());
			list.AddRange(((Assembly)taWKJqFcgl5).GetManifestResourceNames());
			return list.ToArray();
		}
		return P_0.GetManifestResourceNames();
	}

	private static Assembly IpKKJICABak(object P_0, ResolveEventArgs P_1)
	{
		if (!nxlKJvhar1m)
		{
			P5hKJVfqxEt();
		}
		string name = P_1.Name;
		for (int i = 0; i < ShvKJWO1Jr7.Length; i++)
		{
			if (ShvKJWO1Jr7[i] == name)
			{
				return (Assembly)taWKJqFcgl5;
			}
		}
		return null;
	}

	public EmbeddedAssemblyResolver()
	{
		AppDomain.CurrentDomain.ResourceResolve += IpKKJICABak;
	}

	internal static void kLjw4iIsCLsZtxc4lksN0j()
	{
		if (!U52KJBxdaXl)
		{
			U52KJBxdaXl = true;
			new EmbeddedAssemblyResolver();
		}
	}

	internal static Type YCV5QcKY1CSuhdmG2fqX(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static object CupadyKYfZ4v2dxFVFH5(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	internal static object EVZFYHKYzhUpXEyfeikS(object P_0)
	{
		return ((MainObfuscationRuntime.RuntimeResourceReader)P_0).KR5785vTkC();
	}

	internal static void GjXcC5K4bx5s1aROYSnB(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long If78gGK4yk0FbjR0SZ2a(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object oUPpfuK4gSPk1u70NFBo(object P_0, int P_1)
	{
		return ((MainObfuscationRuntime.RuntimeResourceReader)P_0).cLJKJ5NcZtJ(P_1);
	}

	internal static object XsKQl7K4HnoDaMXlVuaT(object P_0)
	{
		return QuickLzResourceCodec.BQLKJf719hj((byte[])P_0);
	}

	internal static void VS7DUZK40TqBvVNakM3f(object P_0, object P_1)
	{
		((Stream)P_0).CopyTo((Stream)P_1);
	}

	internal static void Ba1Ip2K4EULYqsxf4IoQ(object P_0)
	{
		((IDisposable)P_0).Dispose();
	}

	internal static object bVWjaTK4ui7Q4AamTEhd(object P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	internal static void RrcxlOK4KtNwwXDJDkO2(object P_0)
	{
		((Stream)P_0).Dispose();
	}

	internal static object Pvx4x6K4P73j0iG6JH9b(object P_0, uint P_1)
	{
		return QuickLzResourceCodec.xc3KdbO3NBX((byte[])P_0, P_1);
	}

	internal static object Ig5PtqK4GDJoM8rpGJf6(object P_0)
	{
		return ((Assembly)P_0).GetManifestResourceNames();
	}

	internal static bool LQqrefKYTqRqWu9tlucA()
	{
		return null == null;
	}

	internal static object B8R8PQKYAHYaZwvxPGl4()
	{
		return null;
	}
}
