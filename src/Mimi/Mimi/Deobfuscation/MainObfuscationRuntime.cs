using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Mimi.Deobfuscation;


namespace Mimi.Deobfuscation;

internal class MainObfuscationRuntime
{
	internal class RuntimeResourceReader
	{
		private BinaryReader DHRKJD9LhfN;

		public RuntimeResourceReader(Stream P_0)
		{
			DHRKJD9LhfN = new BinaryReader(P_0);
		}

		[SpecialName]
		internal Stream KR5785vTkC()
		{
			return DHRKJD9LhfN.BaseStream;
		}

		internal byte[] cLJKJ5NcZtJ(int P_0)
		{
			return DHRKJD9LhfN.ReadBytes(P_0);
		}

		internal int P3pKJLgPoKB(byte[] P_0, int P_1, int P_2)
		{
			return DHRKJD9LhfN.Read(P_0, P_1, P_2);
		}

		internal int f7oKJ8tUbsQ()
		{
			return DHRKJD9LhfN.ReadInt32();
		}

		internal void D46KJOc4IiB()
		{
			DHRKJD9LhfN.Close();
		}
	}

	private delegate void ObjectCallback(object o);

	internal class RuntimeStringTransform
	{
		internal static string N3WKJYvy0mP(string P_0, string P_1)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(P_0);
			byte[] key = new byte[32]
			{
				82, 102, 104, 110, 32, 77, 24, 34, 118, 181,
				51, 17, 18, 51, 12, 109, 10, 32, 77, 24,
				34, 158, 161, 41, 97, 28, 118, 181, 5, 25,
				1, 88
			};
			byte[] iV = LZ6KDnsXHRw(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = pkZKDUVlLt8();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}
	}

	private static bool OXbKJgFdo5r;

	private static bool nmSKJH7i9jE;

	private static uint[] tGqKJysOsQi;

	private static List<int> paRKJMslStk;

	private static object d4EKJ6JWJ1Y;

	private static byte[] NBLKJG5GKCD;

	private byte[] iZuKJxVR2r9;

	private static object Cu4KJEWxNgC;

	private static Assembly OUwKJu0xLwW;

	private static Dictionary<int, int> JrSKJ0SoAf9;

	private static List<string> CBDKJou3eiZ;

	private byte[] CubKJcQtmZ0;

	private static byte[] iMJKJKnxD0j;

	static MainObfuscationRuntime()
	{
		tGqKJysOsQi = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		OXbKJgFdo5r = false;
		nmSKJH7i9jE = false;
		JrSKJ0SoAf9 = null;
		Cu4KJEWxNgC = new object();
		OUwKJu0xLwW = Type.GetTypeFromHandle(typeof(global::Mimi.Deobfuscation.MainObfuscationRuntime).TypeHandle).Assembly;
		iMJKJKnxD0j = new byte[0];
		NBLKJG5GKCD = new byte[0];
		d4EKJ6JWJ1Y = new object();
		CBDKJou3eiZ = null;
		paRKJMslStk = null;
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	internal MainObfuscationRuntime()
	{
	}

	private void uLQGAh8CN7S()
	{
	}

	internal static byte[] HgAKDYwROs8(byte[] P_0)
	{
		uint[] array = new uint[16];
		uint num = (uint)((448 - P_0.Length * 8 % 512 + 512) % 512);
		if (num == 0)
		{
			num = 512u;
		}
		uint num2 = (uint)(P_0.Length + num / 8 + 8);
		ulong num3 = (ulong)P_0.Length * 8uL;
		byte[] array2 = new byte[num2];
		for (int i = 0; i < P_0.Length; i++)
		{
			array2[i] = P_0[i];
		}
		array2[P_0.Length] |= 128;
		for (int num4 = 8; num4 > 0; num4--)
		{
			array2[num2 - num4] = (byte)((num3 >> (8 - num4) * 8) & 0xFF);
		}
		uint num5 = (uint)(array2.Length * 8) / 32u;
		uint num6 = 1732584193u;
		uint num7 = 4023233417u;
		uint num8 = 2562383102u;
		uint num9 = 271733878u;
		for (uint num10 = 0u; num10 < num5 / 16; num10++)
		{
			uint num11 = num10 << 6;
			for (uint num12 = 0u; num12 < 61; num12 += 4)
			{
				array[num12 >> 2] = (uint)((array2[num11 + (num12 + 3)] << 24) | (array2[num11 + (num12 + 2)] << 16) | (array2[num11 + (num12 + 1)] << 8) | array2[num11 + num12]);
			}
			uint num13 = num6;
			uint num14 = num7;
			uint num15 = num8;
			uint num16 = num9;
			seyKD4Un7rT(ref num6, num7, num8, num9, 0u, 7, 1u, array);
			seyKD4Un7rT(ref num9, num6, num7, num8, 1u, 12, 2u, array);
			seyKD4Un7rT(ref num8, num9, num6, num7, 2u, 17, 3u, array);
			seyKD4Un7rT(ref num7, num8, num9, num6, 3u, 22, 4u, array);
			seyKD4Un7rT(ref num6, num7, num8, num9, 4u, 7, 5u, array);
			seyKD4Un7rT(ref num9, num6, num7, num8, 5u, 12, 6u, array);
			seyKD4Un7rT(ref num8, num9, num6, num7, 6u, 17, 7u, array);
			seyKD4Un7rT(ref num7, num8, num9, num6, 7u, 22, 8u, array);
			seyKD4Un7rT(ref num6, num7, num8, num9, 8u, 7, 9u, array);
			seyKD4Un7rT(ref num9, num6, num7, num8, 9u, 12, 10u, array);
			seyKD4Un7rT(ref num8, num9, num6, num7, 10u, 17, 11u, array);
			seyKD4Un7rT(ref num7, num8, num9, num6, 11u, 22, 12u, array);
			seyKD4Un7rT(ref num6, num7, num8, num9, 12u, 7, 13u, array);
			seyKD4Un7rT(ref num9, num6, num7, num8, 13u, 12, 14u, array);
			seyKD4Un7rT(ref num8, num9, num6, num7, 14u, 17, 15u, array);
			seyKD4Un7rT(ref num7, num8, num9, num6, 15u, 22, 16u, array);
			PadKDeCFZWh(ref num6, num7, num8, num9, 1u, 5, 17u, array);
			PadKDeCFZWh(ref num9, num6, num7, num8, 6u, 9, 18u, array);
			PadKDeCFZWh(ref num8, num9, num6, num7, 11u, 14, 19u, array);
			PadKDeCFZWh(ref num7, num8, num9, num6, 0u, 20, 20u, array);
			PadKDeCFZWh(ref num6, num7, num8, num9, 5u, 5, 21u, array);
			PadKDeCFZWh(ref num9, num6, num7, num8, 10u, 9, 22u, array);
			PadKDeCFZWh(ref num8, num9, num6, num7, 15u, 14, 23u, array);
			PadKDeCFZWh(ref num7, num8, num9, num6, 4u, 20, 24u, array);
			PadKDeCFZWh(ref num6, num7, num8, num9, 9u, 5, 25u, array);
			PadKDeCFZWh(ref num9, num6, num7, num8, 14u, 9, 26u, array);
			PadKDeCFZWh(ref num8, num9, num6, num7, 3u, 14, 27u, array);
			PadKDeCFZWh(ref num7, num8, num9, num6, 8u, 20, 28u, array);
			PadKDeCFZWh(ref num6, num7, num8, num9, 13u, 5, 29u, array);
			PadKDeCFZWh(ref num9, num6, num7, num8, 2u, 9, 30u, array);
			PadKDeCFZWh(ref num8, num9, num6, num7, 7u, 14, 31u, array);
			PadKDeCFZWh(ref num7, num8, num9, num6, 12u, 20, 32u, array);
			GhOKDisK0cj(ref num6, num7, num8, num9, 5u, 4, 33u, array);
			GhOKDisK0cj(ref num9, num6, num7, num8, 8u, 11, 34u, array);
			GhOKDisK0cj(ref num8, num9, num6, num7, 11u, 16, 35u, array);
			GhOKDisK0cj(ref num7, num8, num9, num6, 14u, 23, 36u, array);
			GhOKDisK0cj(ref num6, num7, num8, num9, 1u, 4, 37u, array);
			GhOKDisK0cj(ref num9, num6, num7, num8, 4u, 11, 38u, array);
			GhOKDisK0cj(ref num8, num9, num6, num7, 7u, 16, 39u, array);
			GhOKDisK0cj(ref num7, num8, num9, num6, 10u, 23, 40u, array);
			GhOKDisK0cj(ref num6, num7, num8, num9, 13u, 4, 41u, array);
			GhOKDisK0cj(ref num9, num6, num7, num8, 0u, 11, 42u, array);
			GhOKDisK0cj(ref num8, num9, num6, num7, 3u, 16, 43u, array);
			GhOKDisK0cj(ref num7, num8, num9, num6, 6u, 23, 44u, array);
			GhOKDisK0cj(ref num6, num7, num8, num9, 9u, 4, 45u, array);
			GhOKDisK0cj(ref num9, num6, num7, num8, 12u, 11, 46u, array);
			GhOKDisK0cj(ref num8, num9, num6, num7, 15u, 16, 47u, array);
			GhOKDisK0cj(ref num7, num8, num9, num6, 2u, 23, 48u, array);
			GX3KDFeOAiR(ref num6, num7, num8, num9, 0u, 6, 49u, array);
			GX3KDFeOAiR(ref num9, num6, num7, num8, 7u, 10, 50u, array);
			GX3KDFeOAiR(ref num8, num9, num6, num7, 14u, 15, 51u, array);
			GX3KDFeOAiR(ref num7, num8, num9, num6, 5u, 21, 52u, array);
			GX3KDFeOAiR(ref num6, num7, num8, num9, 12u, 6, 53u, array);
			GX3KDFeOAiR(ref num9, num6, num7, num8, 3u, 10, 54u, array);
			GX3KDFeOAiR(ref num8, num9, num6, num7, 10u, 15, 55u, array);
			GX3KDFeOAiR(ref num7, num8, num9, num6, 1u, 21, 56u, array);
			GX3KDFeOAiR(ref num6, num7, num8, num9, 8u, 6, 57u, array);
			GX3KDFeOAiR(ref num9, num6, num7, num8, 15u, 10, 58u, array);
			GX3KDFeOAiR(ref num8, num9, num6, num7, 6u, 15, 59u, array);
			GX3KDFeOAiR(ref num7, num8, num9, num6, 13u, 21, 60u, array);
			GX3KDFeOAiR(ref num6, num7, num8, num9, 4u, 6, 61u, array);
			GX3KDFeOAiR(ref num9, num6, num7, num8, 11u, 10, 62u, array);
			GX3KDFeOAiR(ref num8, num9, num6, num7, 2u, 15, 63u, array);
			GX3KDFeOAiR(ref num7, num8, num9, num6, 9u, 21, 64u, array);
			num6 += num13;
			num7 += num14;
			num8 += num15;
			num9 += num16;
		}
		byte[] array3 = new byte[16];
		Array.Copy(BitConverter.GetBytes(num6), 0, array3, 0, 4);
		Array.Copy(BitConverter.GetBytes(num7), 0, array3, 4, 4);
		Array.Copy(BitConverter.GetBytes(num8), 0, array3, 8, 4);
		Array.Copy(BitConverter.GetBytes(num9), 0, array3, 12, 4);
		return array3;
	}

	private static void seyKD4Un7rT(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + bRmKD7TS1hd(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + tGqKJysOsQi[P_6 - 1], P_5);
	}

	private static void PadKDeCFZWh(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + bRmKD7TS1hd(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + tGqKJysOsQi[P_6 - 1], P_5);
	}

	private static void GhOKDisK0cj(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + bRmKD7TS1hd(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + tGqKJysOsQi[P_6 - 1], P_5);
	}

	private static void GX3KDFeOAiR(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + bRmKD7TS1hd(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + tGqKJysOsQi[P_6 - 1], P_5);
	}

	private static uint bRmKD7TS1hd(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	internal static byte[] LZ6KDnsXHRw(byte[] P_0)
	{
		if (!kApKD3bC7Ov())
		{
			return MD5.HashData(P_0);
		}
		return HgAKDYwROs8(P_0);
	}

	private static void yiuKDaCigjT()
	{
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	internal static bool kApKD3bC7Ov()
	{
		if (!OXbKJgFdo5r)
		{
			bBwKDZq1YsV();
			OXbKJgFdo5r = true;
		}
		return nmSKJH7i9jE;
	}

	internal byte[] frkKDVky07E()
	{
		_ = "SpiuhXaWYzyDBQ7Xw9vbpX".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] Kg7KDlXT7L6()
	{
		_ = "az8hAzHm2Ye0SO51tt".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] kJBKDIRYu63()
	{
		return null;
	}

	internal byte[] RecKDW2lalB()
	{
		return null;
	}

	public static void fKMKDqp9qA3(RuntimeTypeHandle P_0)
	{
		try
		{
			Type typeFromHandle = Type.GetTypeFromHandle(P_0);
			if (JrSKJ0SoAf9 == null)
			{
				lock (Cu4KJEWxNgC)
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					BinaryReader binaryReader = new BinaryReader(Type.GetTypeFromHandle(typeof(global::Mimi.Deobfuscation.MainObfuscationRuntime).TypeHandle).Assembly.GetManifestResourceStream("5FcVaRo72UdceXCf44.Biqh2cMnOmY7cm87I9"));
					binaryReader.BaseStream.Position = 0L;
					byte[] array = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
					binaryReader.Close();
					if (array.Length != 0)
					{
						int num = array.Length % 4;
						int num2 = array.Length / 4;
						byte[] array2 = new byte[array.Length];
						uint num3 = 0u;
						uint num4 = 0u;
						if (num > 0)
						{
							num2++;
						}
						uint num5 = 0u;
						for (int i = 0; i < num2; i++)
						{
							int num6 = i * 4;
							uint num7 = 255u;
							int num8 = 0;
							if (i == num2 - 1 && num > 0)
							{
								num4 = 0u;
								for (int j = 0; j < num; j++)
								{
									if (j > 0)
									{
										num4 <<= 8;
									}
									num4 |= array[^(1 + j)];
								}
							}
							else
							{
								num5 = (uint)num6;
								num4 = (uint)((array[num5 + 3] << 24) | (array[num5 + 2] << 16) | (array[num5 + 1] << 8) | array[num5]);
							}
							num3 += FWwKDvdZTiU(num3);
							if (i == num2 - 1 && num > 0)
							{
								uint num9 = num3 ^ num4;
								for (int k = 0; k < num; k++)
								{
									if (k > 0)
									{
										num7 <<= 8;
										num8 += 8;
									}
									array2[num6 + k] = (byte)((num9 & num7) >> num8);
								}
							}
							else
							{
								uint num10 = num3 ^ num4;
								array2[num6] = (byte)(num10 & 0xFF);
								array2[num6 + 1] = (byte)((num10 & 0xFF00) >> 8);
								array2[num6 + 2] = (byte)((num10 & 0xFF0000) >> 16);
								array2[num6 + 3] = (byte)((num10 & 0xFF000000u) >> 24);
							}
						}
						array = array2;
						array2 = null;
						int num11 = array.Length / 8;
						RuntimeResourceReader gj5x8eKJrWtRA1O9943W2 = new RuntimeResourceReader(new MemoryStream(array));
						for (int l = 0; l < num11; l++)
						{
							int key = gj5x8eKJrWtRA1O9943W2.f7oKJ8tUbsQ();
							int value = gj5x8eKJrWtRA1O9943W2.f7oKJ8tUbsQ();
							dictionary.Add(key, value);
						}
						gj5x8eKJrWtRA1O9943W2.D46KJOc4IiB();
					}
					JrSKJ0SoAf9 = dictionary;
				}
			}
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField);
			foreach (FieldInfo fieldInfo in fields)
			{
				int metadataToken = fieldInfo.MetadataToken;
				int num12 = JrSKJ0SoAf9[metadataToken];
				bool flag = (num12 & 0x40000000) > 0;
				num12 &= 0x3FFFFFFF;
				MethodInfo methodInfo = (MethodInfo)Type.GetTypeFromHandle(typeof(global::Mimi.Deobfuscation.MainObfuscationRuntime).TypeHandle).Module.ResolveMethod(num12, typeFromHandle.GetGenericArguments(), new Type[0]);
				if (methodInfo.IsStatic)
				{
					fieldInfo.SetValue(null, Delegate.CreateDelegate(fieldInfo.FieldType, methodInfo));
					continue;
				}
				ParameterInfo[] parameters = methodInfo.GetParameters();
				int num13 = parameters.Length + 1;
				Type[] array3 = new Type[num13];
				if (methodInfo.DeclaringType.IsValueType)
				{
					array3[0] = methodInfo.DeclaringType.MakeByRefType();
				}
				else
				{
					array3[0] = Type.GetTypeFromHandle(typeof(global::System.Object).TypeHandle);
				}
				for (int n = 0; n < parameters.Length; n++)
				{
					array3[n + 1] = parameters[n].ParameterType;
				}
				DynamicMethod dynamicMethod = new DynamicMethod(string.Empty, methodInfo.ReturnType, array3, typeFromHandle, skipVisibility: true);
				ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
				for (int num14 = 0; num14 < num13; num14++)
				{
					switch (num14)
					{
					case 0:
						iLGenerator.Emit(OpCodes.Ldarg_0);
						break;
					case 1:
						iLGenerator.Emit(OpCodes.Ldarg_1);
						break;
					case 2:
						iLGenerator.Emit(OpCodes.Ldarg_2);
						break;
					case 3:
						iLGenerator.Emit(OpCodes.Ldarg_3);
						break;
					default:
						iLGenerator.Emit(OpCodes.Ldarg_S, num14);
						break;
					}
				}
				iLGenerator.Emit(OpCodes.Tailcall);
				iLGenerator.Emit(flag ? OpCodes.Callvirt : OpCodes.Call, methodInfo);
				iLGenerator.Emit(OpCodes.Ret);
				fieldInfo.SetValue(null, dynamicMethod.CreateDelegate(typeFromHandle));
			}
		}
		catch
		{
			throw;
		}
	}

	private static uint FWwKDvdZTiU(uint P_0)
	{
		return 0u;
	}

	internal static void yJxKDBFoSuL()
	{
	}

	private static int UDjKDjLUkKV()
	{
		return 5;
	}

	internal static void bBwKDZq1YsV()
	{
		try
		{
			using MD5 probe = MD5.Create();
		}
		catch
		{
			nmSKJH7i9jE = true;
			return;
		}
		try
		{
			nmSKJH7i9jE = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	internal static SymmetricAlgorithm pkZKDUVlLt8()
	{
		return Aes.Create();
	}

	private byte[] iXnKDmJyfej()
	{
		return null;
	}

	private byte[] jOsKDtRaSQP()
	{
		return null;
	}

	internal static void XidKDwf8gTs(HashAlgorithm P_0, Stream P_1, uint P_2, byte[] P_3)
	{
		while (P_2 != 0)
		{
			int num = ((P_2 > (uint)P_3.Length) ? P_3.Length : ((int)P_2));
			P_1.Read(P_3, 0, num);
			wfcKDChZpTZ(P_0, P_3, 0, num);
			P_2 -= (uint)num;
		}
	}

	internal static void wfcKDChZpTZ(HashAlgorithm P_0, byte[] P_1, int P_2, int P_3)
	{
		P_0.TransformBlock(P_1, P_2, P_3, P_1, P_2);
	}

	internal static uint C1JKDhArUXn(uint P_0, int P_1, long P_2, BinaryReader P_3)
	{
		for (int i = 0; i < P_1; i++)
		{
			P_3.BaseStream.Position = P_2 + (i * 40 + 8);
			uint num = P_3.ReadUInt32();
			uint num2 = P_3.ReadUInt32();
			P_3.ReadUInt32();
			uint num3 = P_3.ReadUInt32();
			if (num2 <= P_0 && P_0 < num2 + num)
			{
				return num3 + P_0 - num2;
			}
		}
		return 0u;
	}

	internal static void y9vKDXS2hFZ()
	{
	}

	private static Stream OEUKDRRDVov()
	{
		return new MemoryStream();
	}

	private static byte[] xVtKDQeWpE6(string P_0)
	{
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		int num = 0;
		int num2 = (int)fileStream.Length;
		byte[] array = new byte[num2];
		while (num2 > 0)
		{
			int num3 = fileStream.Read(array, num, num2);
			num += num3;
			num2 -= num3;
		}
		return array;
	}

	internal static object LacKDN6xKdx(object P_0)
	{
		try
		{
			if (File.Exists(((Assembly)P_0).Location))
			{
				return ((Assembly)P_0).Location;
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
				.ToString()))
			{
				return P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
					.ToString();
			}
		}
		catch
		{
		}
		return "";
	}

	private static byte[] ivJKD2PghTp(Stream P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	internal byte[] crPKD9L55MX()
	{
		_ = "ueE8gmnQXifYs9tmzWblw".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] HBEKDkjfxlh()
	{
		_ = "qDQFnwqesVHuIRcmZc".Length;
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void jjvKDpk8iNG(Stream P_0)
	{
		int num = 2;
		byte[] array = default(byte[]);
		byte[] array2 = default(byte[]);
		int num4 = default(int);
		int num5 = default(int);
		int num7 = default(int);
		int num11 = default(int);
		while (true)
		{
			BinaryReader binaryReader = new BinaryReader(P_0);
			int num2 = 1;
			if (HdH4xZK46y5XeUTBCZPc())
			{
				goto IL_0009;
			}
			goto IL_001a;
			IL_0009:
			switch (num2)
			{
			case 0:
				return;
			case 2:
				continue;
			case 1:
				try
				{
					YANYn8K4SSLhMijdUVqJ(wMBt3kK4MbqmVDvwYk04(binaryReader), 0L);
					int num3 = 69;
					if (!HdH4xZK46y5XeUTBCZPc())
					{
						goto IL_005a;
					}
					goto IL_0d0e;
					IL_0d0e:
					array = (byte[])g8vqEsK4crAX1vjWhcXU(binaryReader, (int)aLBAXcK4xIlrL3jgdtRI(wMBt3kK4MbqmVDvwYk04(binaryReader)));
					num3 = 0;
					if (HdH4xZK46y5XeUTBCZPc())
					{
						goto IL_005a;
					}
					goto IL_1162;
					IL_1162:
					array2[27] = (byte)num4;
					num3 = 186;
					if (VITlU4K4oR94RrJnN5F7() != null)
					{
						goto IL_005a;
					}
					goto IL_09af;
					IL_09af:
					array2[27] = 209;
					goto IL_0df8;
					IL_0df8:
					num4 = 138;
					num3 = 220;
					if (VITlU4K4oR94RrJnN5F7() != null)
					{
						goto IL_005a;
					}
					goto IL_0adf;
					IL_0adf:
					array2[28] = (byte)num4;
					goto IL_123c;
					IL_123c:
					array2[28] = 129;
					goto IL_0d86;
					IL_0d86:
					num5 = 139;
					num3 = 15;
					if (VITlU4K4oR94RrJnN5F7() == null)
					{
						goto IL_005a;
					}
					goto IL_0bab;
					IL_0bab:
					array2[7] = 95;
					num3 = 207;
					if (HdH4xZK46y5XeUTBCZPc())
					{
						goto IL_005a;
					}
					goto IL_04fa;
					IL_04fa:
					num5 = 135;
					num3 = 168;
					if (VITlU4K4oR94RrJnN5F7() != null)
					{
						goto IL_005a;
					}
					goto IL_0887;
					IL_0887:
					array2[3] = (byte)num5;
					num3 = 223;
					if (VITlU4K4oR94RrJnN5F7() != null)
					{
						goto IL_005a;
					}
					goto IL_1127;
					IL_1127:
					array2[3] = 185;
					goto IL_0410;
					IL_0410:
					array2[4] = 198;
					goto IL_07d5;
					IL_07d5:
					array2[4] = 166;
					num3 = 89;
					if (HdH4xZK46y5XeUTBCZPc())
					{
						goto IL_005a;
					}
					goto IL_049a;
					IL_049a:
					array2[13] = (byte)num4;
					goto IL_0ec2;
					IL_0ec2:
					array2[13] = 32;
					goto IL_05ee;
					IL_05ee:
					array2[14] = 97;
					goto IL_041e;
					IL_041e:
					array2[14] = 127;
					goto IL_0f77;
					IL_0f77:
					array2[14] = 147;
					goto IL_098a;
					IL_098a:
					num4 = 12;
					goto IL_0f86;
					IL_0f86:
					array2[14] = (byte)num4;
					num3 = 79;
					if (HdH4xZK46y5XeUTBCZPc())
					{
						goto IL_005a;
					}
					goto IL_124b;
					IL_124b:
					array2[12] = 158;
					num3 = 159;
					if (!HdH4xZK46y5XeUTBCZPc())
					{
						goto IL_005a;
					}
					goto IL_073f;
					IL_073f:
					num5 = 150;
					goto IL_05e1;
					IL_05e1:
					array2[12] = (byte)num5;
					int num6 = 45;
					goto IL_0056;
					IL_0056:
					num7 = num6;
					goto IL_0058;
					IL_0058:
					num3 = num7;
					goto IL_005a;
					IL_005a:
					while (true)
					{
						switch (num3)
						{
						case 5:
							return;
						default:
							if (num7 != 230)
							{
								if (num7 == 1210)
								{
									goto IL_0058;
								}
								goto case 165;
							}
							goto IL_0d7d;
						case 128:
							array2[22] = 5;
							num3 = 15;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 100;
						case 27:
							break;
						case 186:
							goto IL_041e;
						case 160:
							array2[2] = (byte)num5;
							goto case 187;
						case 84:
							num4 = 117;
							goto case 202;
						case 218:
							array2[1] = (byte)num5;
							num3 = 160;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 12;
						case 94:
							num4 = 168;
							num3 = 5;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 9;
						case 69:
							array2[21] = 161;
							num7 = 35;
							goto case 35;
						case 165:
							array2[2] = (byte)num5;
							goto case 61;
						case 30:
							num4 = 101;
							goto case 151;
						case 108:
							num5 = 17;
							goto case 24;
						case 142:
							goto IL_049a;
						case 37:
							array2[5] = (byte)num4;
							goto case 39;
						case 152:
							num4 = 173;
							goto case 63;
						case 18:
							array2[3] = 127;
							goto case 68;
						case 45:
							num4 = 104;
							goto case 60;
						case 24:
							array2[8] = (byte)num5;
							goto case 36;
						case 47:
							num4 = 130;
							goto IL_049a;
						case 141:
							num4 = 98;
							num3 = 123;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 135;
						case 196:
							goto IL_04fa;
						case 208:
							array2[30] = 126;
							num3 = 30;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 82;
						case 122:
							num5 = 141;
							num3 = 17;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 152;
						case 136:
							array2[0] = 29;
							goto case 26;
						case 169:
							array2[31] = 19;
							num3 = 189;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 119;
						case 77:
							array2[29] = (byte)num5;
							goto case 54;
						case 28:
							array2[0] = (byte)num4;
							num7 = 121;
							goto case 121;
						case 132:
							num4 = 116;
							num3 = 134;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 1;
						case 72:
							array2[10] = 84;
							num3 = 25;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto default;
						case 215:
							array2[12] = (byte)num4;
							num3 = 210;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 100;
						case 156:
							array2[9] = 127;
							goto case 107;
						case 3:
							goto IL_05e1;
						case 184:
							goto IL_05ee;
						case 129:
							array2[8] = 92;
							goto case 181;
						case 98:
							num5 = 163;
							goto case 93;
						case 139:
							array2[18] = 175;
							num3 = 49;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 101;
						case 203:
							array2[17] = (byte)num4;
							num3 = 10;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 208;
						case 207:
							num5 = 60;
							num3 = 2;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 170;
						case 150:
							array2[15] = 90;
							goto case 32;
						case 181:
							array2[8] = 146;
							goto case 23;
						case 130:
							array2[0] = (byte)num4;
							goto case 106;
						case 31:
							num5 = 87;
							num7 = 201;
							goto case 201;
						case 135:
							array2[20] = (byte)num4;
							goto case 111;
						case 57:
							array2[26] = (byte)num5;
							num3 = 200;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 84;
						case 15:
							array2[28] = (byte)num5;
							goto case 175;
						case 109:
							num5 = 111;
							num3 = 110;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 20;
						case 17:
							array2[11] = (byte)num5;
							goto case 113;
						case 33:
							array2[7] = 211;
							goto case 129;
						case 49:
							array2[23] = (byte)num4;
							num7 = 197;
							goto case 197;
						case 1:
							array2[15] = (byte)num4;
							goto case 43;
						case 11:
							array2[8] = (byte)num4;
							goto case 168;
						case 134:
							array2[16] = 96;
							goto case 127;
						case 176:
							array2[10] = 148;
							num3 = 142;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 72;
						case 81:
							goto IL_073f;
						case 116:
							array2[24] = 70;
							num3 = 194;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 181;
						case 90:
							array2[24] = 153;
							num7 = 116;
							goto case 116;
						case 172:
							array2[28] = (byte)num4;
							goto case 216;
						case 131:
							array2[24] = 194;
							num3 = 159;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 116;
						case 199:
							array2[26] = (byte)num5;
							num3 = 97;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 213;
						case 21:
							num5 = 100;
							num7 = 57;
							goto case 57;
						case 153:
							array2[2] = (byte)num4;
							goto case 94;
						case 158:
							array2[11] = (byte)num5;
							goto case 70;
						case 155:
							goto IL_07d5;
						case 78:
							num4 = 125;
							goto case 7;
						case 222:
							array2[31] = 151;
							num3 = 169;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 19;
						case 13:
							array2[5] = (byte)num5;
							goto case 164;
						case 197:
							array2[23] = 178;
							num7 = 51;
							goto case 51;
						case 70:
							array2[11] = 136;
							num3 = 195;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 122;
						case 19:
							array2[24] = (byte)num4;
							goto case 90;
						case 83:
							num4 = 73;
							goto case 99;
						case 166:
							num4 = 205;
							num7 = 204;
							goto case 204;
						case 180:
							array2[6] = 128;
							goto case 143;
						case 50:
							goto IL_0887;
						case 118:
							num4 = 83;
							num3 = 82;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 74;
						case 85:
							array2[7] = (byte)num4;
							goto case 149;
						case 91:
							array2[18] = (byte)num5;
							num6 = 192;
							goto IL_0056;
						case 40:
							array2[21] = 90;
							goto case 75;
						case 64:
							num4 = 85;
							num3 = 88;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 68;
						case 103:
							array2[17] = (byte)num4;
							goto case 53;
						case 138:
							array2[1] = (byte)num4;
							num3 = 98;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 127;
						case 177:
							array2[17] = 165;
							num3 = 92;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto IL_04fa;
						case 54:
							array2[29] = 204;
							goto case 157;
						case 179:
							num5 = 103;
							num7 = 160;
							goto case 160;
						case 29:
							array2[20] = (byte)num5;
							num6 = 141;
							goto IL_0056;
						case 146:
							array2[31] = 142;
							num3 = 83;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 145;
						case 99:
							array2[31] = (byte)num4;
							goto case 145;
						case 133:
							goto IL_098a;
						case 2:
							num4 = 160;
							num3 = 171;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 76;
						case 34:
							goto IL_09af;
						case 113:
							num4 = 211;
							goto case 14;
						case 48:
							array2[18] = (byte)num4;
							num3 = 34;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 139;
						case 101:
							num4 = 114;
							goto case 211;
						case 200:
							array2[27] = 78;
							goto case 163;
						case 75:
							array2[21] = 55;
							num3 = 62;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 105;
						case 194:
							num5 = 147;
							goto case 137;
						case 92:
							array2[17] = 134;
							goto case 195;
						case 7:
							array2[22] = (byte)num4;
							goto case 114;
						case 211:
							array2[18] = (byte)num4;
							goto case 22;
						case 60:
							array2[12] = (byte)num4;
							goto case 4;
						case 124:
							array2[9] = (byte)num4;
							goto case 41;
						case 6:
							num5 = 96;
							goto case 29;
						case 106:
							num4 = 199;
							goto case 28;
						case 178:
							num4 = 134;
							num3 = 147;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 189;
						case 88:
							array2[29] = (byte)num4;
							num3 = 204;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 188;
						case 0:
							array2 = new byte[32];
							num3 = 118;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 126;
						case 170:
							array2[7] = (byte)num5;
							goto case 58;
						case 55:
							array2[15] = (byte)num5;
							goto case 87;
						case 213:
							num5 = 128;
							goto case 218;
						case 71:
							goto IL_0adf;
						case 74:
							array2[19] = (byte)num4;
							num3 = 123;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 126;
						case 26:
							array2[1] = 187;
							num3 = 115;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 213;
						case 35:
							array2[21] = 74;
							goto case 40;
						case 4:
							num4 = 25;
							goto case 215;
						case 53:
							array2[17] = 149;
							num3 = 114;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 31;
						case 58:
							num4 = 118;
							num3 = 137;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 85;
						case 79:
							array2[15] = 56;
							goto case 132;
						case 193:
							array2[23] = 65;
							goto case 190;
						case 95:
							array2[5] = 85;
							goto case 154;
						case 127:
							array2[16] = 145;
							goto case 152;
						case 105:
							num5 = 228;
							goto case 198;
						case 162:
							array2[6] = 27;
							goto IL_0bab;
						case 44:
							goto IL_0bab;
						case 110:
							array2[31] = (byte)num5;
							goto case 222;
						case 188:
							array2[30] = 165;
							goto case 52;
						case 214:
							array2[4] = (byte)num4;
							goto case 95;
						case 209:
							num4 = 180;
							goto case 214;
						case 144:
							array2[7] = 162;
							num3 = 28;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 33;
						case 114:
							array2[22] = 152;
							goto case 128;
						case 125:
							array2[9] = (byte)num5;
							goto case 156;
						case 9:
							array2[3] = (byte)num4;
							num3 = 18;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 62;
						case 143:
							num4 = 132;
							goto case 161;
						case 171:
							array2[8] = (byte)num4;
							num3 = 40;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 108;
						case 119:
							array2[25] = 28;
							goto case 182;
						case 43:
							num5 = 134;
							num3 = 55;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 86;
						case 25:
							array2[10] = 76;
							num3 = 112;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 211;
						case 63:
							array2[16] = (byte)num4;
							goto case 177;
						case 189:
							array2[31] = 124;
							goto case 146;
						case 61:
							array2[2] = 187;
							num3 = 46;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 86;
						case 32:
							array2[16] = 115;
							num3 = 62;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 134;
						case 41:
							num5 = 154;
							num3 = 125;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 148;
						case 67:
							array2[25] = (byte)num5;
							goto case 173;
						case 59:
							goto IL_0d0e;
						case 112:
							num5 = 178;
							num3 = 158;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto case 157;
						case 219:
							num4 = 116;
							num3 = 120;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 52;
						case 12:
							num5 = 209;
							num3 = 104;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 21;
						case 117:
							goto IL_0d86;
						case 201:
							array2[18] = (byte)num5;
							num3 = 212;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 110;
						case 174:
							array2[12] = (byte)num5;
							goto case 30;
						case 80:
							num5 = 84;
							num3 = 76;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto IL_0d86;
						case 120:
							array2[13] = (byte)num4;
							goto case 47;
						case 36:
							num4 = 142;
							goto case 124;
						case 93:
							array2[1] = (byte)num5;
							goto case 179;
						case 220:
							goto IL_0df8;
						case 192:
							num4 = 123;
							goto case 48;
						case 168:
							array2[8] = 177;
							num3 = 103;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 2;
						case 86:
							array2[20] = 47;
							goto case 42;
						case 157:
							array2[29] = 114;
							goto case 66;
						case 149:
							array2[7] = 203;
							goto case 144;
						case 216:
							num5 = 57;
							goto case 77;
						case 183:
							num5 = 119;
							goto case 174;
						case 210:
							array2[13] = 159;
							num7 = 230;
							goto IL_0d7d;
						case 10:
							num4 = 145;
							goto case 103;
						case 8:
							array2[9] = (byte)num4;
							num3 = 205;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto IL_073f;
						case 102:
							num4 = 119;
							num3 = 127;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 138;
						case 167:
							goto IL_0ec2;
						case 73:
							array2[23] = (byte)num4;
							num3 = 130;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 217;
						case 148:
							num4 = 230;
							goto case 8;
						case 65:
							num5 = 216;
							num3 = 67;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 139;
						case 23:
							num4 = 57;
							num3 = 11;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 6;
						case 217:
							num4 = 102;
							goto case 49;
						case 185:
							num4 = 134;
							goto IL_1162;
						case 164:
							num4 = 131;
							goto case 37;
						case 107:
							array2[9] = 139;
							num3 = 62;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto default;
						case 52:
							array2[30] = 105;
							goto case 208;
						case 62:
							num5 = 76;
							goto case 115;
						case 173:
							num5 = 84;
							goto case 199;
						case 191:
							goto IL_0f77;
						case 221:
							goto IL_0f86;
						case 68:
							array2[3] = 48;
							goto IL_04fa;
						case 42:
							array2[21] = 128;
							goto case 69;
						case 123:
							array2[19] = 70;
							goto case 178;
						case 202:
							array2[26] = (byte)num4;
							num3 = 59;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 200;
						case 97:
							array2[26] = 44;
							num3 = 112;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 21;
						case 140:
							array2[20] = (byte)num4;
							goto case 86;
						case 187:
							num5 = 61;
							goto case 165;
						case 16:
							array2[23] = (byte)num4;
							goto case 193;
						case 198:
							array2[21] = (byte)num5;
							num3 = 78;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 109;
						case 161:
							array2[6] = (byte)num4;
							num3 = 41;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 162;
						case 20:
							num4 = 189;
							num3 = 169;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 16;
						case 89:
							array2[4] = 103;
							goto case 209;
						case 121:
							array2[0] = 137;
							goto case 136;
						case 151:
							array2[12] = (byte)num4;
							num3 = 56;
							if (HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto IL_049a;
						case 147:
							array2[20] = (byte)num4;
							num6 = 6;
							goto IL_0056;
						case 175:
							num4 = 222;
							num3 = 92;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 172;
						case 205:
							array2[10] = 98;
							goto case 176;
						case 126:
							num4 = 27;
							goto case 130;
						case 76:
							array2[1] = (byte)num5;
							goto case 102;
						case 137:
							array2[25] = (byte)num5;
							goto case 119;
						case 82:
							array2[30] = 115;
							num6 = 166;
							goto IL_0056;
						case 115:
							array2[9] = (byte)num5;
							num3 = 142;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 148;
						case 39:
							array2[5] = 33;
							goto case 180;
						case 51:
							array2[23] = 96;
							num6 = 20;
							goto IL_0056;
						case 96:
							goto IL_1127;
						case 212:
							num5 = 109;
							goto case 91;
						case 66:
							array2[29] = 118;
							num6 = 64;
							goto IL_0056;
						case 104:
							array2[1] = (byte)num5;
							num3 = 75;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 80;
						case 38:
							goto IL_1162;
						case 195:
							num4 = 83;
							goto case 203;
						case 87:
							array2[15] = 88;
							goto case 150;
						case 182:
							array2[25] = 134;
							num6 = 65;
							goto IL_0056;
						case 22:
							array2[19] = 193;
							num3 = 197;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 118;
						case 100:
							num4 = 73;
							num7 = 73;
							goto case 73;
						case 159:
							num4 = 114;
							num3 = 182;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 19;
						case 14:
							array2[11] = (byte)num4;
							num3 = 13;
							if (!HdH4xZK46y5XeUTBCZPc())
							{
								continue;
							}
							goto case 183;
						case 111:
							num4 = 84;
							num3 = 114;
							if (VITlU4K4oR94RrJnN5F7() != null)
							{
								continue;
							}
							goto case 140;
						case 190:
							array2[24] = 168;
							goto case 131;
						case 154:
							num5 = 106;
							num3 = 13;
							if (VITlU4K4oR94RrJnN5F7() == null)
							{
								continue;
							}
							goto default;
						case 206:
							goto IL_123c;
						case 56:
							goto IL_124b;
						case 46:
							num4 = 19;
							goto case 153;
						case 163:
							array2[27] = 94;
							num6 = 185;
							goto IL_0056;
						case 204:
							array2[30] = (byte)num4;
							goto case 109;
						case 145:
							{
								byte[] array3 = array2;
								byte[] array4 = new byte[16]
								{
									127, 0, 0, 0, 0, 0, 0, 0, 0, 0,
									0, 0, 0, 0, 0, 0
								};
								int num8 = 122;
								array4[0] = (byte)num8;
								array4[0] = 191;
								array4[1] = 55;
								num8 = 129;
								array4[1] = (byte)num8;
								array4[1] = 19;
								num8 = 128;
								array4[2] = (byte)num8;
								array4[2] = 166;
								array4[2] = 119;
								array4[2] = 69;
								array4[2] = 165;
								num8 = 127;
								array4[2] = (byte)num8;
								array4[3] = 140;
								num8 = 145;
								array4[3] = (byte)num8;
								int num9 = 141;
								array4[3] = (byte)num9;
								num9 = 89;
								array4[3] = (byte)num9;
								num8 = 81;
								array4[3] = (byte)num8;
								array4[4] = 96;
								array4[4] = 103;
								array4[4] = 69;
								array4[4] = 122;
								array4[4] = 108;
								num9 = 196;
								array4[5] = (byte)num9;
								num9 = 154;
								array4[5] = (byte)num9;
								array4[5] = 178;
								num8 = 68;
								array4[6] = (byte)num8;
								array4[6] = 137;
								num9 = 206;
								array4[6] = (byte)num9;
								num8 = 156;
								array4[6] = (byte)num8;
								array4[6] = 244;
								num8 = 151;
								array4[7] = (byte)num8;
								num9 = 150;
								array4[7] = (byte)num9;
								array4[7] = 128;
								num9 = 105;
								array4[7] = (byte)num9;
								array4[7] = 172;
								num8 = 162;
								array4[7] = (byte)num8;
								array4[8] = 86;
								array4[8] = 104;
								num8 = 108;
								array4[8] = (byte)num8;
								num8 = 170;
								array4[9] = (byte)num8;
								array4[9] = 135;
								num8 = 64;
								array4[9] = (byte)num8;
								array4[10] = 156;
								array4[10] = 193;
								num9 = 88;
								array4[10] = (byte)num9;
								num9 = 123;
								array4[10] = (byte)num9;
								array4[10] = 114;
								num9 = 206;
								array4[10] = (byte)num9;
								array4[11] = 100;
								array4[11] = 158;
								num9 = 182;
								array4[11] = (byte)num9;
								array4[12] = 115;
								num9 = 166;
								array4[12] = (byte)num9;
								num9 = 170;
								array4[12] = (byte)num9;
								array4[13] = 87;
								array4[13] = 108;
								array4[13] = 148;
								array4[13] = 106;
								num9 = 92;
								array4[13] = (byte)num9;
								array4[13] = 234;
								num9 = 106;
								array4[14] = (byte)num9;
								num8 = 187;
								array4[14] = (byte)num8;
								num8 = 168;
								array4[14] = (byte)num8;
								array4[14] = 109;
								num9 = 129;
								array4[14] = (byte)num9;
								num9 = 111;
								array4[14] = (byte)num9;
								num9 = 129;
								array4[15] = (byte)num9;
								array4[15] = 146;
								num8 = 78;
								array4[15] = (byte)num8;
								num8 = 88;
								array4[15] = (byte)num8;
								num8 = 194;
								array4[15] = (byte)num8;
								num9 = 252;
								array4[15] = (byte)num9;
								byte[] array5 = array4;
								if (RnsuabK45dcDoUNc4LIf(jZnH4uK4rMjtgHyKUepS(OUwKJu0xLwW), null))
								{
								}
								NBLKJG5GKCD = new MainObfuscationRuntime(array3, array5).JxBKDTh9dWj(array);
								return;
							}
							IL_0d7d:
							array2[13] = 117;
							goto case 219;
						}
						break;
					}
					goto IL_0410;
				}
				finally
				{
					int num10;
					if (binaryReader == null)
					{
						num10 = 0;
						if (HdH4xZK46y5XeUTBCZPc())
						{
							goto IL_154b;
						}
						goto IL_155c;
					}
					goto IL_1567;
					IL_154b:
					switch (num10)
					{
					case 1:
						goto IL_1567;
					case 0:
					case 2:
						goto end_IL_153a;
					}
					goto IL_155c;
					IL_155c:
					if (num11 == 990)
					{
						num10 = num11;
						goto IL_154b;
					}
					goto end_IL_153a;
					IL_1567:
					UOOOGlK4LavxiRrWB48e(binaryReader);
					end_IL_153a:;
				}
			}
			goto IL_001a;
			IL_001a:
			if (num == 990)
			{
				num2 = num;
				goto IL_0009;
			}
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static string sUQKDsuHQmM(int P_0)
	{
		if (NBLKJG5GKCD.Length == 0)
		{
			CBDKJou3eiZ = new List<string>();
			paRKJMslStk = new List<int>();
			jjvKDpk8iNG(Type.GetTypeFromHandle(typeof(global::Mimi.Deobfuscation.MainObfuscationRuntime).TypeHandle).GetTypeInfo().Assembly.GetManifestResourceStream("8Hdf4NyeVgtdCSg1t0.0uMMlJgZSctJcA7som"));
		}
		lock (d4EKJ6JWJ1Y)
		{
			int num = BitConverter.ToInt32(NBLKJG5GKCD, P_0);
			if (num < paRKJMslStk.Count && paRKJMslStk[num] == P_0)
			{
				return CBDKJou3eiZ[num];
			}
			try
			{
				byte[] array = new byte[num];
				Array.Copy(NBLKJG5GKCD, P_0 + 4, array, 0, num);
				string text = Encoding.Unicode.GetString(array, 0, array.Length);
				CBDKJou3eiZ.Add(text);
				paRKJMslStk.Add(P_0);
				Array.Copy(BitConverter.GetBytes(CBDKJou3eiZ.Count - 1), 0, NBLKJG5GKCD, P_0, 4);
				return text;
			}
			catch
			{
			}
		}
		return "";
	}

	private MainObfuscationRuntime(byte[] P_0, byte[] P_1)
	{
		iZuKJxVR2r9 = P_0;
		CubKJcQtmZ0 = P_1;
	}

	private byte[] JxBKDTh9dWj(byte[] P_0)
	{
		if (P_0.Length == 0)
		{
			return new byte[0];
		}
		int num = P_0.Length % 4;
		int num2 = P_0.Length / 4;
		byte[] array = new byte[P_0.Length];
		int num3 = iZuKJxVR2r9.Length / 4;
		uint num4 = 0u;
		uint num5 = 0u;
		uint num6 = 0u;
		if (num > 0)
		{
			num2++;
		}
		uint num7 = 0u;
		for (int i = 0; i < num2; i++)
		{
			int num8 = i % num3;
			int num9 = i * 4;
			num7 = (uint)(num8 * 4);
			num5 = (uint)((iZuKJxVR2r9[num7 + 3] << 24) | (iZuKJxVR2r9[num7 + 2] << 16) | (iZuKJxVR2r9[num7 + 1] << 8) | iZuKJxVR2r9[num7]);
			if (i == num2 - 1 && num > 0)
			{
				num6 = 0u;
				uint num10 = 255u;
				int num11 = 0;
				for (int j = 0; j < num; j++)
				{
					if (j > 0)
					{
						num6 <<= 8;
					}
					num6 |= P_0[^(1 + j)];
				}
				num4 += num5;
				num4 += hcsKDAx48mE(num4);
				uint num12 = num4 ^ num6;
				for (int k = 0; k < num; k++)
				{
					if (k > 0)
					{
						num10 <<= 8;
						num11 += 8;
					}
					array[num9 + k] = (byte)((num12 & num10) >> num11);
				}
			}
			else
			{
				num7 = (uint)num9;
				num6 = (uint)((P_0[num7 + 3] << 24) | (P_0[num7 + 2] << 16) | (P_0[num7 + 1] << 8) | P_0[num7]);
				num4 += num5;
				num4 += hcsKDAx48mE(num4);
				uint num13 = num4 ^ num6;
				array[num9] = (byte)(num13 & 0xFF);
				array[num9 + 1] = (byte)((num13 & 0xFF00) >> 8);
				array[num9 + 2] = (byte)((num13 & 0xFF0000) >> 16);
				array[num9 + 3] = (byte)((num13 & 0xFF000000u) >> 24);
			}
		}
		return array;
	}

	private uint hcsKDAx48mE(uint P_0)
	{
		uint num = P_0;
		uint num2 = 973202305u;
		uint num3 = 1582787682u;
		uint num4 = 1577548636u;
		uint num5 = 332884210u;
		ulong num6 = num4 * 1313243236;
		num6 |= 1;
		num3 = (uint)(num3 * num3 % num6);
		ulong num7 = 1907532890 * num4;
		if (num7 == 0L)
		{
			num7--;
		}
		_ = 698203908u % num7;
		num2 = (uint)(-502326134 - num3);
		ulong num8 = num3 * 183835789;
		num8 |= 1;
		num4 = (uint)(num4 * num4 % num8);
		uint num9 = ((num5 >> 6) | (num5 << 26)) ^ num3;
		uint num10 = num9 & 0xF0F0F0F;
		num5 = ((num9 & 0xF0F0F0F0u) >> 4) | (num10 << 4);
		num ^= num << 3;
		num += num2;
		num ^= num << 11;
		num += num4;
		num ^= num >> 27;
		num += num5;
		return (((num2 << 11) - num3) ^ num4) - num;
	}

	internal static string VoiKD1jYGu9(string P_0)
	{
		"17hKZyrE9AoAcbMQ".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	private static byte[] L8eKDfxJk7X(byte[] P_0)
	{
		return new MainObfuscationRuntime(new byte[32]
		{
			123, 5, 74, 12, 244, 156, 221, 154, 121, 221,
			183, 41, 121, 65, 9, 43, 67, 81, 23, 43,
			74, 63, 64, 23, 95, 185, 226, 244, 45, 194,
			211, 43
		}, new byte[16]
		{
			117, 254, 41, 121, 65, 52, 9, 43, 221, 154,
			12, 54, 68, 241, 68, 66
		}).JxBKDTh9dWj(P_0);
	}

	private byte[] VO4KDzGTV8I()
	{
		return null;
	}

	private byte[] C04KJb8UEol()
	{
		return null;
	}

	internal static object wMBt3kK4MbqmVDvwYk04(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	internal static void YANYn8K4SSLhMijdUVqJ(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long aLBAXcK4xIlrL3jgdtRI(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object g8vqEsK4crAX1vjWhcXU(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	internal static object jZnH4uK4rMjtgHyKUepS(object P_0)
	{
		return ((Assembly)P_0).EntryPoint;
	}

	internal static bool RnsuabK45dcDoUNc4LIf(object P_0, object P_1)
	{
		return (MethodInfo?)P_0 == (MethodInfo?)P_1;
	}

	internal static void UOOOGlK4LavxiRrWB48e(object P_0)
	{
		((IDisposable)P_0).Dispose();
	}

	internal static bool HdH4xZK46y5XeUTBCZPc()
	{
		return null == null;
	}

	internal static object VITlU4K4oR94RrJnN5F7()
	{
		return null;
	}

	internal static void F2msVPK4DSoDQiJm6Tja(bool P_0)
	{
		RSACryptoServiceProvider.UseMachineKeyStore = P_0;
	}

	internal static Type l7roK0K4JMDaxcmQQKUF(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static object y3kG0XK4djYQnprZo0PL(object P_0)
	{
		return ((Assembly)P_0).Location;
	}

	internal static int qQ8q3EK4YrBfFMseaOv3(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static object XTTKKyK440tHCxO3QxEI()
	{
		return SHA1.Create();
	}

	internal static object JwUA9vK4es9ITUycUi27(object P_0)
	{
		return CryptoConfig.MapNameToOID((string)P_0);
	}

	internal static bool kQZGYAK4injbNqIgLIJT(object P_0)
	{
		return File.Exists((string?)P_0);
	}

	internal static object fVJePBK4FOZlJopxBQBu(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	internal static object Drpjt8K47COtJ5l6Lvys(object P_0)
	{
		return ((RuntimeResourceReader)P_0).KR5785vTkC();
	}

	internal static void tQheQkK4nxLeUovUu5Pk(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long flbrhNK4aypWEEvFBhb1(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object UE2elMK43U0qbAa9CkDx(object P_0, int P_1)
	{
		return ((RuntimeResourceReader)P_0).cLJKJ5NcZtJ(P_1);
	}

	internal static object fbwI3OK4VuwGtjy7XxLq()
	{
		return pkZKDUVlLt8();
	}

	internal static void XaJJKuK4l7XCLvHDpu4C(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	internal static object uPuc39K4IQmJ0f8ZWoqr(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	internal static object AOM7FvK4WwfPMA0uBTuU()
	{
		return OEUKDRRDVov();
	}

	internal static void KqQMAEK4qsYBjc5gaCAK(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	internal static void NSlg1ZK4vyjTaL0AWwI8(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	internal static object fTpBw4K4Bur9o67gxOsc()
	{
		return Encoding.UTF8;
	}

	internal static object bRHr60K4jmSGy4fRIFmd(object P_0)
	{
		return ivJKD2PghTp((Stream)P_0);
	}

	internal static object aSEyQHK4ZjHXSBZsy2pE(object P_0, object P_1)
	{
		return ((Encoding)P_0).GetString((byte[])P_1);
	}

	internal static void XYk2YQK4UtXyS8NEIWds(object P_0, object P_1)
	{
		((AsymmetricAlgorithm)P_0).FromXmlString((string)P_1);
	}

	internal static void mGLpWcK4maSDiXJnxqsC(object P_0)
	{
		((Stream)P_0).Close();
	}

	internal static void Ma0112K4tulJjJWF0Z27(object P_0)
	{
		((RuntimeResourceReader)P_0).D46KJOc4IiB();
	}

	internal static void bXndjoK4wdCyXWXojy7v(object P_0, object P_1, uint P_2, object P_3)
	{
		XidKDwf8gTs((HashAlgorithm)P_0, (Stream)P_1, P_2, (byte[])P_3);
	}

	internal static ushort SHTHu9K4CsYQOpgbiHnS(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt16();
	}

	internal static int bRhZrmK4hAP5ENmMe8tw(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Stream)P_0).Read((byte[])P_1, P_2, P_3);
	}

	internal static void GUuG4BK4XFfNOP3PLMtf(object P_0, object P_1, int P_2, int P_3)
	{
		wfcKDChZpTZ((HashAlgorithm)P_0, (byte[])P_1, P_2, P_3);
	}

	internal static long JePSqiK4RyZ0ZL2HvaYh(object P_0)
	{
		return ((Stream)P_0).Position;
	}

	internal static uint qiUPnsK4QxxixHDXirlo(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt32();
	}

	internal static uint rqVQAAK4NyvRdnEUWvyA(uint P_0, int P_1, long P_2, object P_3)
	{
		return C1JKDhArUXn(P_0, P_1, P_2, (BinaryReader)P_3);
	}

	internal static long tJj31LK42QcVAnWbGM6p(long P_0, long P_1)
	{
		return Math.Min(P_0, P_1);
	}

	internal static object Ig0XUjK49TW1EyePynTB(object P_0, object P_1, int P_2, int P_3)
	{
		return ((HashAlgorithm)P_0).TransformFinalBlock((byte[])P_1, P_2, P_3);
	}

	internal static object xCc0TiK4k9wDRO3ZGWKZ(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	internal static object sYpwCpK4pxoXTDqWHU1D(object P_0)
	{
		return ((HashAlgorithm)P_0).Hash;
	}

	internal static bool ccTGybK4s7L5e4oumuej(object P_0, object P_1, object P_2, object P_3)
	{
		return ((RSACryptoServiceProvider)P_0).VerifyHash((byte[])P_1, (string)P_2, (byte[])P_3);
	}

	internal static void f13wWRK4TNS0vdIUX6kV(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	internal static object zsbFvsK4AbrcK9P14yfR(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	internal static object YTWtEHK41PCOkvhEO1K9(object P_0)
	{
		return ((AssemblyName)P_0).Name;
	}

	internal static object iPckrEK4fR7WBpCeQJqG(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	internal static bool slthqhK4802nehN466gG()
	{
		return null == null;
	}

	internal static object NjDdA6K4OIIxKmlQFXFf()
	{
		return null;
	}
}
