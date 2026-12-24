using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Deobfuscation;

internal class SecurityObfuscationRuntime
{
	internal class RuntimeResourceReader
	{
		private BinaryReader LJNwFCDQxi;

		public RuntimeResourceReader(Stream P_0)
		{
			LJNwFCDQxi = new BinaryReader(P_0);
		}

		[SpecialName]
		internal Stream KR5785vTkC()
		{
			return LJNwFCDQxi.BaseStream;
		}

		internal byte[] MoJwudyIi1(int P_0)
		{
			return LJNwFCDQxi.ReadBytes(P_0);
		}

		internal int JowwP06iHY(byte[] P_0, int P_1, int P_2)
		{
			return LJNwFCDQxi.Read(P_0, P_1, P_2);
		}

		internal int ISqwrl3f4N()
		{
			return LJNwFCDQxi.ReadInt32();
		}

		internal void yyMwc5C4mp()
		{
			LJNwFCDQxi.Close();
		}
	}

	private delegate void ObjectCallback(object o);

	internal class RuntimeStringTransform
	{
		internal static string YAgwzakETo(string P_0, string P_1)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(P_0);
			byte[] key = new byte[32]
			{
				82, 102, 104, 110, 32, 77, 24, 34, 118, 181,
				51, 17, 18, 51, 12, 109, 10, 32, 77, 24,
				34, 158, 161, 41, 97, 28, 118, 181, 5, 25,
				1, 88
			};
			byte[] iV = V5sw8jXKWC(Encoding.Unicode.GetBytes(P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = HKJwfry6k0();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.Close();
			return Convert.ToBase64String(memoryStream.ToArray());
		}
	}

	private static Assembly pWuwDKI8je;

	private static uint[] yI6waVtYQM;

	private static Dictionary<int, int> P4ywZYVKd8;

	private byte[] IICwAWd1TU;

	private static List<string> LRowJAhy8f;

	private static byte[] gHLwtyQAA2;

	private byte[] G6xwsUH2U8;

	private static List<int> eTwwS3JCBC;

	private static byte[] Vj3w4smLHE;

	private static bool v0ew9vsu9J;

	private static object fZhwlWteNY;

	private static bool PE2wLjcvop;

	private static object iwbwCDeTJJ;

	static SecurityObfuscationRuntime()
	{
		yI6waVtYQM = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		v0ew9vsu9J = false;
		PE2wLjcvop = false;
		P4ywZYVKd8 = null;
		iwbwCDeTJJ = new object();
		pWuwDKI8je = Type.GetTypeFromHandle(typeof(global::Mimi.Security.Deobfuscation.SecurityObfuscationRuntime).TypeHandle).Assembly;
		gHLwtyQAA2 = new byte[0];
		Vj3w4smLHE = new byte[0];
		fZhwlWteNY = new object();
		LRowJAhy8f = null;
		eTwwS3JCBC = null;
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	internal SecurityObfuscationRuntime()
	{
	}

	private void Ym3WKmTRGB()
	{
	}

	internal static byte[] KhmKzbXKgh(byte[] P_0)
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
			zIuwqWFSnn(ref num6, num7, num8, num9, 0u, 7, 1u, array);
			zIuwqWFSnn(ref num9, num6, num7, num8, 1u, 12, 2u, array);
			zIuwqWFSnn(ref num8, num9, num6, num7, 2u, 17, 3u, array);
			zIuwqWFSnn(ref num7, num8, num9, num6, 3u, 22, 4u, array);
			zIuwqWFSnn(ref num6, num7, num8, num9, 4u, 7, 5u, array);
			zIuwqWFSnn(ref num9, num6, num7, num8, 5u, 12, 6u, array);
			zIuwqWFSnn(ref num8, num9, num6, num7, 6u, 17, 7u, array);
			zIuwqWFSnn(ref num7, num8, num9, num6, 7u, 22, 8u, array);
			zIuwqWFSnn(ref num6, num7, num8, num9, 8u, 7, 9u, array);
			zIuwqWFSnn(ref num9, num6, num7, num8, 9u, 12, 10u, array);
			zIuwqWFSnn(ref num8, num9, num6, num7, 10u, 17, 11u, array);
			zIuwqWFSnn(ref num7, num8, num9, num6, 11u, 22, 12u, array);
			zIuwqWFSnn(ref num6, num7, num8, num9, 12u, 7, 13u, array);
			zIuwqWFSnn(ref num9, num6, num7, num8, 13u, 12, 14u, array);
			zIuwqWFSnn(ref num8, num9, num6, num7, 14u, 17, 15u, array);
			zIuwqWFSnn(ref num7, num8, num9, num6, 15u, 22, 16u, array);
			LxrwXmaNgP(ref num6, num7, num8, num9, 1u, 5, 17u, array);
			LxrwXmaNgP(ref num9, num6, num7, num8, 6u, 9, 18u, array);
			LxrwXmaNgP(ref num8, num9, num6, num7, 11u, 14, 19u, array);
			LxrwXmaNgP(ref num7, num8, num9, num6, 0u, 20, 20u, array);
			LxrwXmaNgP(ref num6, num7, num8, num9, 5u, 5, 21u, array);
			LxrwXmaNgP(ref num9, num6, num7, num8, 10u, 9, 22u, array);
			LxrwXmaNgP(ref num8, num9, num6, num7, 15u, 14, 23u, array);
			LxrwXmaNgP(ref num7, num8, num9, num6, 4u, 20, 24u, array);
			LxrwXmaNgP(ref num6, num7, num8, num9, 9u, 5, 25u, array);
			LxrwXmaNgP(ref num9, num6, num7, num8, 14u, 9, 26u, array);
			LxrwXmaNgP(ref num8, num9, num6, num7, 3u, 14, 27u, array);
			LxrwXmaNgP(ref num7, num8, num9, num6, 8u, 20, 28u, array);
			LxrwXmaNgP(ref num6, num7, num8, num9, 13u, 5, 29u, array);
			LxrwXmaNgP(ref num9, num6, num7, num8, 2u, 9, 30u, array);
			LxrwXmaNgP(ref num8, num9, num6, num7, 7u, 14, 31u, array);
			LxrwXmaNgP(ref num7, num8, num9, num6, 12u, 20, 32u, array);
			sPxw0uyT0X(ref num6, num7, num8, num9, 5u, 4, 33u, array);
			sPxw0uyT0X(ref num9, num6, num7, num8, 8u, 11, 34u, array);
			sPxw0uyT0X(ref num8, num9, num6, num7, 11u, 16, 35u, array);
			sPxw0uyT0X(ref num7, num8, num9, num6, 14u, 23, 36u, array);
			sPxw0uyT0X(ref num6, num7, num8, num9, 1u, 4, 37u, array);
			sPxw0uyT0X(ref num9, num6, num7, num8, 4u, 11, 38u, array);
			sPxw0uyT0X(ref num8, num9, num6, num7, 7u, 16, 39u, array);
			sPxw0uyT0X(ref num7, num8, num9, num6, 10u, 23, 40u, array);
			sPxw0uyT0X(ref num6, num7, num8, num9, 13u, 4, 41u, array);
			sPxw0uyT0X(ref num9, num6, num7, num8, 0u, 11, 42u, array);
			sPxw0uyT0X(ref num8, num9, num6, num7, 3u, 16, 43u, array);
			sPxw0uyT0X(ref num7, num8, num9, num6, 6u, 23, 44u, array);
			sPxw0uyT0X(ref num6, num7, num8, num9, 9u, 4, 45u, array);
			sPxw0uyT0X(ref num9, num6, num7, num8, 12u, 11, 46u, array);
			sPxw0uyT0X(ref num8, num9, num6, num7, 15u, 16, 47u, array);
			sPxw0uyT0X(ref num7, num8, num9, num6, 2u, 23, 48u, array);
			NNXwGPGrgF(ref num6, num7, num8, num9, 0u, 6, 49u, array);
			NNXwGPGrgF(ref num9, num6, num7, num8, 7u, 10, 50u, array);
			NNXwGPGrgF(ref num8, num9, num6, num7, 14u, 15, 51u, array);
			NNXwGPGrgF(ref num7, num8, num9, num6, 5u, 21, 52u, array);
			NNXwGPGrgF(ref num6, num7, num8, num9, 12u, 6, 53u, array);
			NNXwGPGrgF(ref num9, num6, num7, num8, 3u, 10, 54u, array);
			NNXwGPGrgF(ref num8, num9, num6, num7, 10u, 15, 55u, array);
			NNXwGPGrgF(ref num7, num8, num9, num6, 1u, 21, 56u, array);
			NNXwGPGrgF(ref num6, num7, num8, num9, 8u, 6, 57u, array);
			NNXwGPGrgF(ref num9, num6, num7, num8, 15u, 10, 58u, array);
			NNXwGPGrgF(ref num8, num9, num6, num7, 6u, 15, 59u, array);
			NNXwGPGrgF(ref num7, num8, num9, num6, 13u, 21, 60u, array);
			NNXwGPGrgF(ref num6, num7, num8, num9, 4u, 6, 61u, array);
			NNXwGPGrgF(ref num9, num6, num7, num8, 11u, 10, 62u, array);
			NNXwGPGrgF(ref num8, num9, num6, num7, 2u, 15, 63u, array);
			NNXwGPGrgF(ref num7, num8, num9, num6, 9u, 21, 64u, array);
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

	private static void zIuwqWFSnn(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + IJ4wy7eS6T(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + yI6waVtYQM[P_6 - 1], P_5);
	}

	private static void LxrwXmaNgP(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + IJ4wy7eS6T(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + yI6waVtYQM[P_6 - 1], P_5);
	}

	private static void sPxw0uyT0X(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + IJ4wy7eS6T(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + yI6waVtYQM[P_6 - 1], P_5);
	}

	private static void NNXwGPGrgF(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + IJ4wy7eS6T(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + yI6waVtYQM[P_6 - 1], P_5);
	}

	private static uint IJ4wy7eS6T(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	internal static byte[] V5sw8jXKWC(byte[] P_0)
	{
		if (!Bu8wepbDJ6())
		{
			return MD5.HashData(P_0);
		}
		return KhmKzbXKgh(P_0);
	}

	private static void P6Fwx52T9n()
	{
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	internal static bool Bu8wepbDJ6()
	{
		if (!v0ew9vsu9J)
		{
			I2MwVlNJ6u();
			v0ew9vsu9J = true;
		}
		return PE2wLjcvop;
	}

	internal byte[] P6SwKJa6ZM()
	{
		_ = "xVPUw3j6Qx0R550uH".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] e1dwwEKGNm()
	{
		_ = "r8gCMCev5Cn2pdjHabKP".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] oWsw13Luc0()
	{
		_ = "SodV96VnnP36MOB5cz".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] Uliw3UdZoi()
	{
		_ = "QnL9wwRDon8UbtnNlDj".Length;
		return new byte[2] { 1, 2 };
	}

	public static void VqNw5eGgxX(RuntimeTypeHandle P_0)
	{
		try
		{
			Type typeFromHandle = Type.GetTypeFromHandle(P_0);
			if (P4ywZYVKd8 == null)
			{
				lock (iwbwCDeTJJ)
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					BinaryReader binaryReader = new BinaryReader(Type.GetTypeFromHandle(typeof(global::Mimi.Security.Deobfuscation.SecurityObfuscationRuntime).TypeHandle).Assembly.GetManifestResourceStream("iqwN0m3xb2FSLtC9q1.hHHNZ15sjrsbHumlZA"));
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
							num3 += tfSw7WpqSR(num3);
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
						RuntimeResourceReader cIbOCPw2dDjXvNlEYdj = new RuntimeResourceReader(new MemoryStream(array));
						for (int l = 0; l < num11; l++)
						{
							int key = cIbOCPw2dDjXvNlEYdj.ISqwrl3f4N();
							int value = cIbOCPw2dDjXvNlEYdj.ISqwrl3f4N();
							dictionary.Add(key, value);
						}
						cIbOCPw2dDjXvNlEYdj.yyMwc5C4mp();
					}
					P4ywZYVKd8 = dictionary;
				}
			}
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField);
			foreach (FieldInfo fieldInfo in fields)
			{
				int metadataToken = fieldInfo.MetadataToken;
				int num12 = P4ywZYVKd8[metadataToken];
				bool flag = (num12 & 0x40000000) > 0;
				num12 &= 0x3FFFFFFF;
				MethodInfo methodInfo = (MethodInfo)Type.GetTypeFromHandle(typeof(global::Mimi.Security.Deobfuscation.SecurityObfuscationRuntime).TypeHandle).Module.ResolveMethod(num12, typeFromHandle.GetGenericArguments(), new Type[0]);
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

	private static uint tfSw7WpqSR(uint P_0)
	{
		return 0u;
	}

	internal static void lDPwvGH3k5()
	{
	}

	private static int rCwwU5YdQv()
	{
		return 5;
	}

	internal static void I2MwVlNJ6u()
	{
		try
		{
			using MD5 probe = MD5.Create();
		}
		catch
		{
			PE2wLjcvop = true;
			return;
		}
		try
		{
			PE2wLjcvop = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	internal static SymmetricAlgorithm HKJwfry6k0()
	{
		return Aes.Create();
	}

	private byte[] gETwNju1IC()
	{
		return null;
	}

	private byte[] aHJwWpxQfb()
	{
		return null;
	}

	internal static void l29wM9jDdx(HashAlgorithm P_0, Stream P_1, uint P_2, byte[] P_3)
	{
		while (P_2 != 0)
		{
			int num = ((P_2 > (uint)P_3.Length) ? P_3.Length : ((int)P_2));
			P_1.Read(P_3, 0, num);
			YlFwTmueW5(P_0, P_3, 0, num);
			P_2 -= (uint)num;
		}
	}

	internal static void YlFwTmueW5(HashAlgorithm P_0, byte[] P_1, int P_2, int P_3)
	{
		P_0.TransformBlock(P_1, P_2, P_3, P_1, P_2);
	}

	internal static uint RegwdI4hdK(uint P_0, int P_1, long P_2, BinaryReader P_3)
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

	internal static void PYHwOQkJ5s()
	{
	}

	private static Stream wpGwiaI92e()
	{
		return new MemoryStream();
	}

	private static byte[] cBJwbYYCrx(string P_0)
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

	internal static object mpBwQkr6mk(object P_0)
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

	private static byte[] EwAw6IlZmw(Stream P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	internal byte[] NwYwBHsQcB()
	{
		_ = "IHyxkzz5j4Sg75wVsFhaU".Length;
		return new byte[2] { 1, 2 };
	}

	internal byte[] MNZwgyDwBX()
	{
		_ = "oB5rck1l3XCvfGVmOZn".Length;
		return new byte[2] { 1, 2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void saewI7CUBa(Stream P_0)
	{
		byte[] array = default;
		int num4 = default;
		int num6 = default;
		int num = 2;
		BinaryReader binaryReader;
		while (true)
		{
			binaryReader = new BinaryReader(P_0);
			int num2 = 0;
			if (Fkod9537fa3YghklbM7() == null)
			{
				break;
			}
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 990)
					{
						num2 = num;
						continue;
					}
					goto end_IL_000c;
				case 0:
					return;
				case 1:
					break;
				case 2:
					goto end_IL_000c;
				}
				goto end_IL_134c;
				end_IL_000c:
				break;
			}
			continue;
			end_IL_134c:
			break;
		}
		try
		{
			t5vbdG3UxGMVQScqZ8f(MZjdAv3vCi0GZo1Mb1R(binaryReader), 0L);
			int num3 = 86;
			if (Afe12l35y3wF4bcOrUR())
			{
				goto IL_004d;
			}
			goto IL_0cf3;
			IL_0cf3:
			
			
			array[27] = (byte)num4;
			goto IL_076a;
			IL_076a:
			array[28] = 93;
			num3 = 209;
			if (!Afe12l35y3wF4bcOrUR())
			{
				goto IL_004d;
			}
			goto IL_0a53;
			IL_0a53:
			num4 = 124;
			num3 = 74;
			if (Afe12l35y3wF4bcOrUR())
			{
				goto IL_004d;
			}
			goto IL_0ce7;
			IL_0ce7:
			array[25] = (byte)num4;
			int num5 = 71;
			goto IL_0049;
			IL_0049:
			num6 = num5;
			goto IL_004b;
			IL_004b:
			num3 = num6;
			goto IL_004d;
			IL_004d:
			byte[] array2 = default(byte[]);
			while (true)
			{
				switch (num3)
				{
				case 119:
					return;
				default:
					if (num6 != 221)
					{
						if (num6 == 1201)
						{
							goto IL_004b;
						}
						goto case 31;
					}
					num4 = 84;
					goto case 64;
				case 82:
					array[13] = (byte)num4;
					goto case 166;
				case 35:
					num4 = 36;
					goto case 60;
				case 40:
					num4 = 93;
					num3 = 84;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 149;
				case 68:
					array[22] = 77;
					num5 = 221;
					goto IL_0049;
				case 198:
					array[4] = 158;
					goto case 189;
				case 22:
					array[20] = 11;
					goto case 91;
				case 178:
					num4 = 164;
					goto case 45;
				case 33:
					array[0] = 140;
					num3 = 20;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 112;
				case 181:
					array[15] = 39;
					num3 = 184;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 77;
				case 139:
					array[0] = (byte)num4;
					goto case 137;
				case 30:
					array[29] = 137;
					goto case 108;
				case 46:
					num4 = 222;
					goto case 110;
				case 138:
					array[14] = (byte)num4;
					goto case 18;
				case 59:
					num4 = 155;
					goto case 207;
				case 111:
					array[15] = (byte)num4;
					num3 = 32;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 122;
				case 7:
					num4 = 44;
					goto IL_0cf3;
				case 70:
					num4 = 37;
					num3 = 21;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 25;
				case 76:
					array[5] = 131;
					num3 = 81;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 46;
				case 112:
					num4 = 41;
					goto case 141;
				case 38:
					array[5] = (byte)num4;
					goto case 193;
				case 132:
					array[17] = 173;
					num3 = 15;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 166;
				case 129:
					array[10] = 191;
					goto case 3;
				case 48:
					num4 = 59;
					num6 = 92;
					goto case 92;
				case 211:
					array[27] = 118;
					num3 = 129;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 1;
				case 126:
					array[24] = 54;
					num5 = 213;
					goto IL_0049;
				case 67:
					array[1] = 51;
					num3 = 136;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 170;
				case 153:
					num4 = 112;
					goto case 195;
				case 1:
					num4 = 84;
					goto case 208;
				case 15:
					num4 = 128;
					num6 = 154;
					goto case 154;
				case 41:
					array[16] = (byte)num4;
					goto case 150;
				case 66:
					num4 = 147;
					goto case 199;
				case 13:
					num4 = 160;
					num3 = 25;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 125;
				case 123:
					array[10] = (byte)num4;
					goto case 55;
				case 32:
					num4 = 52;
					num6 = 23;
					goto case 23;
				case 81:
					array[3] = (byte)num4;
					num5 = 163;
					goto IL_0049;
				case 212:
					array[21] = (byte)num4;
					goto case 177;
				case 161:
					array[2] = (byte)num4;
					goto case 191;
				case 80:
					array[8] = 110;
					num3 = 91;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 93;
				case 154:
					array[18] = (byte)num4;
					num3 = 0;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 94;
				case 100:
					array[26] = (byte)num4;
					num3 = 39;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 124;
				case 0:
					array[18] = 88;
					num3 = 12;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 156;
				case 197:
					array[31] = 51;
					goto case 178;
				case 172:
					array[29] = (byte)num4;
					goto case 155;
				case 20:
					array[31] = 91;
					goto case 107;
				case 36:
					num4 = 146;
					goto case 172;
				case 25:
					array[25] = 93;
					num5 = 99;
					goto IL_0049;
				case 143:
					array[4] = (byte)num4;
					num3 = 74;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 76;
				case 203:
					array[21] = (byte)num4;
					goto case 14;
				case 4:
					array[29] = (byte)num4;
					num3 = 158;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 36;
				case 95:
					num4 = 116;
					num3 = 161;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 165;
				case 69:
					num4 = 95;
					num6 = 182;
					goto case 182;
				case 137:
					num4 = 140;
					goto case 61;
				case 174:
					array[7] = (byte)num4;
					num6 = 43;
					goto case 43;
				case 58:
					array[12] = 100;
					num3 = 209;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 50;
				case 90:
					array[7] = (byte)num4;
					goto case 133;
				case 10:
					array[28] = 246;
					goto case 35;
				case 128:
					num4 = 147;
					num3 = 109;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 87;
				case 127:
					num4 = 124;
					goto case 82;
				case 114:
					num4 = 176;
					num3 = 8;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 121;
				case 84:
					array[1] = 95;
					num3 = 78;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 158;
				case 89:
					break;
				case 130:
					array[1] = 34;
					num3 = 28;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 12;
				case 12:
					num4 = 164;
					goto case 180;
				case 208:
					array[27] = (byte)num4;
					num3 = 217;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 7;
				case 115:
					array[3] = (byte)num4;
					num3 = 9;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 29;
				case 145:
					array[13] = (byte)num4;
					num6 = 52;
					goto case 52;
				case 150:
					num4 = 202;
					num3 = 148;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 128;
				case 166:
					num4 = 138;
					num6 = 138;
					goto case 138;
				case 183:
					array[23] = 79;
					goto case 48;
				case 171:
					array[11] = (byte)num4;
					goto case 134;
				case 17:
					array[15] = (byte)num4;
					goto case 202;
				case 106:
					num4 = 124;
					goto case 100;
				case 11:
					num4 = 116;
					goto case 173;
				case 24:
					array[17] = 194;
					num6 = 132;
					goto case 132;
				case 180:
					array[18] = (byte)num4;
					goto case 156;
				case 151:
					array[18] = (byte)num4;
					goto case 96;
				case 50:
					num4 = 92;
					goto case 105;
				case 125:
					array[20] = (byte)num4;
					num3 = 22;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto default;
				case 206:
					array[4] = (byte)num4;
					num3 = 198;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto IL_0cf3;
				case 113:
					num4 = 121;
					num3 = 38;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 185;
				case 122:
					array[1] = (byte)num4;
					goto case 67;
				case 62:
					array[4] = 111;
					goto case 26;
				case 21:
					array[9] = (byte)num4;
					goto case 164;
				case 149:
					array[17] = (byte)num4;
					goto case 184;
				case 118:
					array[14] = 156;
					goto case 88;
				case 205:
					array[20] = (byte)num4;
					goto case 204;
				case 144:
					array[9] = 107;
					num5 = 146;
					goto IL_0049;
				case 159:
					array[9] = (byte)num4;
					goto case 69;
				case 190:
					array[23] = 125;
					num3 = 158;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto default;
				case 47:
					array[30] = 69;
					num3 = 36;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 19;
				case 148:
					array[16] = (byte)num4;
					goto case 40;
				case 60:
					array[29] = (byte)num4;
					goto case 113;
				case 98:
					num4 = 188;
					num3 = 31;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 40;
				case 85:
					num4 = 172;
					num3 = 38;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 157;
				case 120:
					num4 = 118;
					goto case 145;
				case 134:
					array[11] = 149;
					num3 = 102;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 150;
				case 92:
					array[23] = (byte)num4;
					goto case 190;
				case 189:
					num4 = 230;
					goto case 143;
				case 99:
					num4 = 135;
					goto IL_0ce7;
				case 42:
					array[2] = 142;
					num3 = 116;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 121;
				case 91:
					num4 = 154;
					num3 = 212;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 204;
				case 37:
					array[1] = (byte)num4;
					num3 = 191;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 84;
				case 78:
					array[1] = 16;
					goto case 117;
				case 3:
					num4 = 106;
					num6 = 171;
					goto case 171;
				case 56:
					num4 = 98;
					num6 = 151;
					goto case 151;
				case 155:
					array[29] = 183;
					goto case 175;
				case 44:
					goto IL_0a53;
				case 182:
					array[9] = (byte)num4;
					goto case 70;
				case 194:
					num4 = 205;
					goto case 206;
				case 65:
					array[5] = (byte)num4;
					goto case 85;
				case 55:
					array[10] = 124;
					goto case 129;
				case 201:
					array[20] = 109;
					num5 = 187;
					goto IL_0049;
				case 152:
					array[13] = 192;
					num3 = 199;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 120;
				case 18:
					num4 = 138;
					goto case 142;
				case 108:
					num4 = 171;
					goto case 4;
				case 19:
					array[30] = 88;
					goto case 5;
				case 147:
					array[19] = (byte)num4;
					goto case 140;
				case 43:
					array[7] = 196;
					num3 = 92;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 53;
				case 86:
					array2 = (byte[])inndC43fCrSVd5pU94O(binaryReader, (int)pVPOWI3V0caBWplv2wT(MZjdAv3vCi0GZo1Mb1R(binaryReader)));
					goto case 210;
				case 158:
					array[23] = 118;
					goto case 98;
				case 29:
					num4 = 118;
					goto case 72;
				case 162:
					num4 = 163;
					goto case 186;
				case 142:
					array[14] = (byte)num4;
					num6 = 79;
					goto case 79;
				case 109:
					array[16] = (byte)num4;
					num5 = 59;
					goto IL_0049;
				case 179:
					array[26] = 138;
					goto case 106;
				case 160:
					num4 = 24;
					goto case 196;
				case 16:
					num4 = 136;
					num3 = 23;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 111;
				case 52:
					array[13] = 19;
					goto case 127;
				case 88:
					num4 = 140;
					num6 = 17;
					goto case 17;
				case 74:
					array[28] = (byte)num4;
					goto case 10;
				case 170:
					num4 = 101;
					goto case 39;
				case 39:
					array[22] = (byte)num4;
					goto case 157;
				case 165:
					array[23] = (byte)num4;
					goto case 183;
				case 103:
					num4 = 195;
					goto case 205;
				case 168:
					num4 = 168;
					goto case 41;
				case 167:
					num4 = 114;
					goto case 174;
				case 72:
					array[3] = (byte)num4;
					goto case 114;
				case 14:
					array[21] = 21;
					goto case 11;
				case 2:
					array[8] = (byte)num4;
					goto case 80;
				case 192:
					array[12] = 185;
					num3 = 152;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 109;
				case 156:
					array[18] = 126;
					goto case 101;
				case 184:
					array[17] = 159;
					num3 = 24;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 171;
				case 200:
					num4 = 71;
					goto case 27;
				case 96:
					num4 = 144;
					goto case 147;
				case 49:
					array[8] = (byte)num4;
					num3 = 0;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 34;
				case 209:
					array[26] = (byte)num4;
					num3 = 145;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 211;
				case 204:
					array[20] = 176;
					goto case 13;
				case 105:
					array[12] = (byte)num4;
					goto case 192;
				case 53:
					num4 = 13;
					num3 = 90;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 59;
				case 71:
					num4 = 54;
					goto case 87;
				case 23:
					array[15] = (byte)num4;
					num6 = 181;
					goto case 181;
				case 187:
					num4 = 99;
					goto case 63;
				case 94:
					array[19] = (byte)num4;
					num3 = 142;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 57;
				case 51:
					goto IL_0ce7;
				case 97:
					goto IL_0cf3;
				case 107:
					array[31] = 154;
					goto case 197;
				case 140:
					num4 = 149;
					num3 = 94;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 154;
				case 8:
					array[3] = (byte)num4;
					num3 = 62;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 98;
				case 93:
					array[8] = 156;
					goto case 144;
				case 188:
					array[12] = 108;
					goto case 58;
				case 196:
					array[24] = (byte)num4;
					goto case 126;
				case 26:
					num4 = 205;
					goto case 176;
				case 185:
					array[29] = (byte)num4;
					goto case 30;
				case 186:
					array[6] = (byte)num4;
					goto case 167;
				case 63:
					array[20] = (byte)num4;
					num3 = 145;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 103;
				case 133:
					num4 = 14;
					num6 = 49;
					goto case 49;
				case 117:
					num4 = 182;
					goto case 161;
				case 199:
					array[30] = (byte)num4;
					goto case 20;
				case 177:
					num4 = 160;
					goto case 203;
				case 131:
					array[22] = (byte)num4;
					num3 = 142;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 75;
				case 210:
					array = new byte[32];
					num3 = 83;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 94;
				case 135:
					array[11] = (byte)num4;
					num3 = 50;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 188;
				case 64:
					array[22] = (byte)num4;
					num3 = 118;
					if (!Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 95;
				case 173:
					array[22] = (byte)num4;
					goto case 170;
				case 83:
					num4 = 112;
					goto case 139;
				case 116:
					num4 = 170;
					num6 = 81;
					goto case 81;
				case 87:
					array[25] = (byte)num4;
					num6 = 179;
					goto case 179;
				case 75:
					array[22] = 114;
					goto case 68;
				case 157:
					num4 = 199;
					num3 = 54;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 131;
				case 101:
					array[18] = 86;
					goto case 56;
				case 193:
					array[5] = 234;
					goto case 6;
				case 191:
					array[2] = 118;
					num6 = 42;
					goto case 42;
				case 164:
					num4 = 179;
					goto case 123;
				case 73:
					num4 = 122;
					goto case 65;
				case 79:
					array[14] = 128;
					goto case 118;
				case 9:
					array[30] = 27;
					goto case 47;
				case 207:
					array[16] = (byte)num4;
					goto case 168;
				case 195:
					array[6] = (byte)num4;
					num6 = 104;
					goto case 104;
				case 34:
					num4 = 125;
					num3 = 2;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 170;
				case 175:
					array[30] = 53;
					goto case 9;
				case 176:
					array[4] = (byte)num4;
					num3 = 194;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 124;
				case 202:
					num4 = 145;
					num3 = 54;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 24;
				case 104:
					array[6] = 63;
					goto case 162;
				case 45:
					array[31] = (byte)num4;
					goto case 121;
				case 61:
					array[0] = (byte)num4;
					goto case 33;
				case 163:
					num4 = 124;
					goto case 115;
				case 141:
					array[0] = (byte)num4;
					goto case 130;
				case 54:
					array[15] = (byte)num4;
					num3 = 16;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 10;
				case 28:
					num4 = 115;
					num3 = 122;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto default;
				case 124:
					num4 = 77;
					goto case 209;
				case 5:
					array[30] = 143;
					goto case 66;
				case 110:
					array[5] = (byte)num4;
					num3 = 73;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 116;
				case 77:
					array[16] = 105;
					num3 = 128;
					if (Afe12l35y3wF4bcOrUR())
					{
						continue;
					}
					goto case 156;
				case 146:
					num4 = 93;
					goto case 159;
				case 213:
					num4 = 157;
					num3 = 172;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 169;
				case 57:
					array[19] = 106;
					goto case 201;
				case 136:
					num4 = 96;
					goto case 37;
				case 169:
					array[25] = (byte)num4;
					goto case 25;
				case 27:
					array[24] = (byte)num4;
					num3 = 160;
					if (Fkod9537fa3YghklbM7() == null)
					{
						continue;
					}
					goto case 37;
				case 6:
					array[6] = 135;
					num3 = 196;
					if (Fkod9537fa3YghklbM7() != null)
					{
						continue;
					}
					goto case 153;
				case 31:
					array[24] = (byte)num4;
					goto case 200;
				case 102:
					num4 = 55;
					goto case 135;
				case 121:
				{
					byte[] array3 = array;
					byte[] array4 = new byte[16];
					int num7 = 96;
					array4[0] = (byte)num7;
					array4[0] = 107;
					num7 = 78;
					array4[0] = (byte)num7;
					array4[0] = 100;
					array4[0] = 43;
					array4[1] = 131;
					int num8 = 166;
					array4[1] = (byte)num8;
					num7 = 71;
					array4[1] = (byte)num7;
					array4[1] = 100;
					num8 = 241;
					array4[1] = (byte)num8;
					num7 = 99;
					array4[2] = (byte)num7;
					array4[2] = 136;
					array4[2] = 118;
					array4[2] = 159;
					num7 = 111;
					array4[2] = (byte)num7;
					num7 = 112;
					array4[2] = (byte)num7;
					array4[3] = 100;
					num8 = 213;
					array4[3] = (byte)num8;
					num7 = 120;
					array4[3] = (byte)num7;
					array4[3] = 250;
					num7 = 166;
					array4[4] = (byte)num7;
					array4[4] = 128;
					array4[4] = 37;
					array4[5] = 173;
					num8 = 124;
					array4[5] = (byte)num8;
					array4[5] = 141;
					array4[6] = 214;
					array4[6] = 158;
					num8 = 145;
					array4[6] = (byte)num8;
					array4[7] = 65;
					num8 = 100;
					array4[7] = (byte)num8;
					array4[7] = 100;
					num8 = 97;
					array4[8] = (byte)num8;
					array4[8] = 109;
					array4[8] = 124;
					num8 = 102;
					array4[8] = (byte)num8;
					num8 = 72;
					array4[8] = (byte)num8;
					array4[9] = 111;
					num8 = 110;
					array4[9] = (byte)num8;
					array4[9] = 197;
					array4[10] = 124;
					array4[10] = 153;
					num8 = 90;
					array4[10] = (byte)num8;
					array4[11] = 85;
					array4[11] = 104;
					num8 = 106;
					array4[11] = (byte)num8;
					array4[11] = 15;
					num8 = 90;
					array4[11] = (byte)num8;
					num8 = 192;
					array4[11] = (byte)num8;
					array4[12] = 166;
					num7 = 66;
					array4[12] = (byte)num7;
					num7 = 127;
					array4[12] = (byte)num7;
					num8 = 125;
					array4[12] = (byte)num8;
					num7 = 10;
					array4[12] = (byte)num7;
					array4[12] = 198;
					num7 = 149;
					array4[13] = (byte)num7;
					num8 = 101;
					array4[13] = (byte)num8;
					num7 = 118;
					array4[13] = (byte)num7;
					num7 = 178;
					array4[13] = (byte)num7;
					num8 = 155;
					array4[14] = (byte)num8;
					num8 = 147;
					array4[14] = (byte)num8;
					array4[14] = 184;
					num8 = 204;
					array4[14] = (byte)num8;
					array4[15] = 162;
					num8 = 115;
					array4[15] = (byte)num8;
					array4[15] = 225;
					byte[] array5 = array4;
					if (oGhYN43Wb5Qf5cL4H66(gFocPO3NEU1webogdgG(pWuwDKI8je), null))
					{
					}
					Vj3w4smLHE = new SecurityObfuscationRuntime(array3, array5).v7ewp6beFL(array2);
					return;
				}
				}
				break;
			}
			goto IL_076a;
		}
		finally
		{
			if (binaryReader != null)
			{
				goto IL_1339;
			}
			int num9 = 1;
			if (Fkod9537fa3YghklbM7() == null)
			{
				goto IL_131d;
			}
			goto end_IL_130c;
			IL_1339:
			hmglKY3M3YCcsL10WAh(binaryReader);
			num9 = 1;
			if (Fkod9537fa3YghklbM7() != null)
			{
				goto IL_131d;
			}
			goto end_IL_130c;
			IL_131d:
			int num10 = default(int);
			while (true)
			{
				switch (num9)
				{
				default:
					if (num10 == 990)
					{
						goto IL_131b;
					}
					break;
				case 2:
					break;
				case 0:
				case 1:
					goto end_IL_131d;
				}
				goto IL_1339;
				IL_131b:
				num9 = num10;
				continue;
				end_IL_131d:
				break;
			}
			end_IL_130c:;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static string RKAwofZMrR(int P_0)
	{
		if (Vj3w4smLHE.Length == 0)
		{
			LRowJAhy8f = new List<string>();
			eTwwS3JCBC = new List<int>();
			saewI7CUBa(Type.GetTypeFromHandle(typeof(global::Mimi.Security.Deobfuscation.SecurityObfuscationRuntime).TypeHandle).GetTypeInfo().Assembly.GetManifestResourceStream("AtwiqPXrmpXXeNGIMs.1AtWFd0Ny0RQ5gwUXL"));
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
		}
		lock (fZhwlWteNY)
		{
			int num = BitConverter.ToInt32(Vj3w4smLHE, P_0);
			if (num < eTwwS3JCBC.Count && eTwwS3JCBC[num] == P_0)
			{
				return LRowJAhy8f[num];
			}
			try
			{
				byte[] array = new byte[num];
				Array.Copy(Vj3w4smLHE, P_0 + 4, array, 0, num);
				string text = Encoding.Unicode.GetString(array, 0, array.Length);
				LRowJAhy8f.Add(text);
				eTwwS3JCBC.Add(P_0);
				Array.Copy(BitConverter.GetBytes(LRowJAhy8f.Count - 1), 0, Vj3w4smLHE, P_0, 4);
				return text;
			}
			catch
			{
			}
		}
		return "";
	}

	private SecurityObfuscationRuntime(byte[] P_0, byte[] P_1)
	{
		G6xwsUH2U8 = P_0;
		IICwAWd1TU = P_1;
	}

	private byte[] v7ewp6beFL(byte[] P_0)
	{
		if (P_0.Length == 0)
		{
			return new byte[0];
		}
		int num = P_0.Length % 4;
		int num2 = P_0.Length / 4;
		byte[] array = new byte[P_0.Length];
		int num3 = G6xwsUH2U8.Length / 4;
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
			num5 = (uint)((G6xwsUH2U8[num7 + 3] << 24) | (G6xwsUH2U8[num7 + 2] << 16) | (G6xwsUH2U8[num7 + 1] << 8) | G6xwsUH2U8[num7]);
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
				num4 += clpwHTgs5j(num4);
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
				num4 += clpwHTgs5j(num4);
				uint num13 = num4 ^ num6;
				array[num9] = (byte)(num13 & 0xFF);
				array[num9 + 1] = (byte)((num13 & 0xFF00) >> 8);
				array[num9 + 2] = (byte)((num13 & 0xFF0000) >> 16);
				array[num9 + 3] = (byte)((num13 & 0xFF000000u) >> 24);
			}
		}
		return array;
	}

	private uint clpwHTgs5j(uint P_0)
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

	internal static string hUbwk1ZsBm(string P_0)
	{
		"6keRADbQ2DjGpCtnXXc".Trim();
		byte[] array = Convert.FromBase64String(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	private static byte[] AXSwj2JrHr(byte[] P_0)
	{
		return new SecurityObfuscationRuntime(new byte[32]
		{
			123, 5, 74, 12, 244, 156, 221, 154, 121, 221,
			183, 41, 121, 65, 9, 43, 67, 81, 23, 43,
			74, 63, 64, 23, 95, 185, 226, 244, 45, 194,
			211, 43
		}, new byte[16]
		{
			117, 254, 41, 121, 65, 52, 9, 43, 221, 154,
			12, 54, 68, 241, 68, 66
		}).v7ewp6beFL(P_0);
	}

	private byte[] v0Awh5NUC4()
	{
		return null;
	}

	private byte[] sPJwnNcdvb()
	{
		return null;
	}

	internal static object MZjdAv3vCi0GZo1Mb1R(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	internal static void t5vbdG3UxGMVQScqZ8f(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long pVPOWI3V0caBWplv2wT(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object inndC43fCrSVd5pU94O(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	internal static object gFocPO3NEU1webogdgG(object P_0)
	{
		return ((Assembly)P_0).EntryPoint;
	}

	internal static bool oGhYN43Wb5Qf5cL4H66(object P_0, object P_1)
	{
		return (MethodInfo?)P_0 == (MethodInfo?)P_1;
	}

	internal static void hmglKY3M3YCcsL10WAh(object P_0)
	{
		((IDisposable)P_0).Dispose();
	}

	internal static bool Afe12l35y3wF4bcOrUR()
	{
		return null == null;
	}

	internal static object Fkod9537fa3YghklbM7()
	{
		return null;
	}

	internal static void TKjk5X3Ogq9i8y0439m(bool P_0)
	{
		RSACryptoServiceProvider.UseMachineKeyStore = P_0;
	}

	internal static Type pUacnY3ive5EsKHVAcs(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static object QLZr183bBlQltkSoKdh(object P_0)
	{
		return ((Assembly)P_0).Location;
	}

	internal static int T0JFr73QXDk3tUkWWIK(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static object sMQBXd36RJQhlLHKisC()
	{
		return SHA1.Create();
	}

	internal static object xiQBe63BHU5P7ZJNoCk(object P_0)
	{
		return CryptoConfig.MapNameToOID((string)P_0);
	}

	internal static bool xsvhPn3gS9WFL0blDNd(object P_0)
	{
		return File.Exists((string?)P_0);
	}

	internal static object a31Z6Z3IIswb7ISoP5P(object P_0, object P_1)
	{
		return ((Assembly)P_0).GetManifestResourceStream((string)P_1);
	}

	internal static object lTuWO03o56V4vAhJvE7(object P_0)
	{
		return ((RuntimeResourceReader)P_0).KR5785vTkC();
	}

	internal static void tqNQMe3p29ag0hmAk0t(object P_0, long P_1)
	{
		((Stream)P_0).Position = P_1;
	}

	internal static long HN9OGs3HJp6NLKTEUwi(object P_0)
	{
		return ((Stream)P_0).Length;
	}

	internal static object Wp2Yst3kRncInucUJnN(object P_0, int P_1)
	{
		return ((RuntimeResourceReader)P_0).MoJwudyIi1(P_1);
	}

	internal static object z0B2SV3j2tpxVdbS05A()
	{
		return HKJwfry6k0();
	}

	internal static void IKEmKB3hQoYxRbPtWE9(object P_0, CipherMode P_1)
	{
		((SymmetricAlgorithm)P_0).Mode = P_1;
	}

	internal static object BDD8LG3nOkVtchsSYOF(object P_0, object P_1, object P_2)
	{
		return ((SymmetricAlgorithm)P_0).CreateDecryptor((byte[])P_1, (byte[]?)P_2);
	}

	internal static object vgG2to3aJt54dXcDK5o()
	{
		return wpGwiaI92e();
	}

	internal static void CwIaK7393Ia3aGaYtdk(object P_0, object P_1, int P_2, int P_3)
	{
		((Stream)P_0).Write((byte[])P_1, P_2, P_3);
	}

	internal static void WudmkE3LfsWy8bDe5yM(object P_0)
	{
		((CryptoStream)P_0).FlushFinalBlock();
	}

	internal static object q5HkwO3ZXyL3ZJ0wVoO()
	{
		return Encoding.UTF8;
	}

	internal static object nvib6s3CKpDmZXeIB5F(object P_0)
	{
		return EwAw6IlZmw((Stream)P_0);
	}

	internal static object e8diPe3DIL9IXDS30Qx(object P_0, object P_1)
	{
		return ((Encoding)P_0).GetString((byte[])P_1);
	}

	internal static void mNYTUc3ttUkcRFpOeM0(object P_0, object P_1)
	{
		((AsymmetricAlgorithm)P_0).FromXmlString((string)P_1);
	}

	internal static void DVTPqj3Rty3V1V2aZES(object P_0)
	{
		((Stream)P_0).Close();
	}

	internal static void y3PHpC34shGe6eYAivm(object P_0)
	{
		((RuntimeResourceReader)P_0).yyMwc5C4mp();
	}

	internal static void Rpi2XG3lyBWbwT0wW0V(object P_0, object P_1, uint P_2, object P_3)
	{
		l29wM9jDdx((HashAlgorithm)P_0, (Stream)P_1, P_2, (byte[])P_3);
	}

	internal static ushort I9N6cH3J8Xu214etvWg(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt16();
	}

	internal static int y3bHR53SsMp9oUmC8pj(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Stream)P_0).Read((byte[])P_1, P_2, P_3);
	}

	internal static void SXAdrS3YD2DDYyCum8V(object P_0, object P_1, int P_2, int P_3)
	{
		YlFwTmueW5((HashAlgorithm)P_0, (byte[])P_1, P_2, P_3);
	}

	internal static long VAWN7o3snJ3OckZZ8nq(object P_0)
	{
		return ((Stream)P_0).Position;
	}

	internal static uint pPIrEu3AVnOwOtCvvgt(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt32();
	}

	internal static uint eg3Fp7320G38nsXDpUk(uint P_0, int P_1, long P_2, object P_3)
	{
		return RegwdI4hdK(P_0, P_1, P_2, (BinaryReader)P_3);
	}

	internal static long XHlCj43ukMgwT1K9qZb(long P_0, long P_1)
	{
		return Math.Min(P_0, P_1);
	}

	internal static object u5LlJP3Pyy07pTcbTrZ(object P_0, object P_1, int P_2, int P_3)
	{
		return ((HashAlgorithm)P_0).TransformFinalBlock((byte[])P_1, P_2, P_3);
	}

	internal static object tZuTWs3rfdowPA0FFHM(object P_0, int P_1)
	{
		return ((BinaryReader)P_0).ReadBytes(P_1);
	}

	internal static object e2Zywl3cFDF2a2MdZJf(object P_0)
	{
		return ((HashAlgorithm)P_0).Hash;
	}

	internal static bool yQy8BV3FKoSiZFkZWcS(object P_0, object P_1, object P_2, object P_3)
	{
		return ((RSACryptoServiceProvider)P_0).VerifyHash((byte[])P_1, (string)P_2, (byte[])P_3);
	}

	internal static void aiWPEo3E9qVPBJTYwBJ(object P_0)
	{
		((BinaryReader)P_0).Close();
	}

	internal static object k0vyQW3mGiASBWNGtbg(object P_0)
	{
		return ((Assembly)P_0).GetName();
	}

	internal static object fv7VNo3zUtsHmcfZRRd(object P_0)
	{
		return ((AssemblyName)P_0).Name;
	}

	internal static object QFfTeE5qsF4vNALXOrF(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	internal static bool TFQHRq3TXEdxLQv5MGm()
	{
		return null == null;
	}

	internal static object XT94BQ3dmPYylmc9usS()
	{
		return null;
	}
}
