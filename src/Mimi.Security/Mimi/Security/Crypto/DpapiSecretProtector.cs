using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Crypto;

public sealed class DpapiSecretProtector : ISecretProtector
{
	private struct DataBlob
	{
		public int xPBKcV5FGD;

		public nint rrFKFtlEWg;
	}

	private static readonly byte[] vqxe8iD4ed;

	public string Scheme => "dpapi-v1";

	public bool IsAvailable => OperatingSystem.IsWindows();

	public bool TryProtect(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> entropy, out byte[] blob, out string error)
	{
		blob = Array.Empty<byte>();
		byte[] array = default(byte[]);
		if (IsAvailable)
		{
			if (Ve6eXOXhAJ(true, plaintext.ToArray(), entropy.ToArray(), out array, out error))
			{
				blob = new byte[vqxe8iD4ed.Length + array.Length];
				goto IL_004d;
			}
		}
		else
		{
			while (true)
			{
				IL_0094:
				error = "DPAPI 只在 Windows 可用";
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 990:
						break;
					case 2:
						goto end_IL_0003;
					case 0:
						goto IL_004d;
					case 10:
						return false;
					default:
						goto IL_0094;
					}
					continue;
					end_IL_0003:
					break;
				}
				break;
			}
		}
		return false;
		IL_004d:
		vqxe8iD4ed.CopyTo(blob.AsSpan());
		array.CopyTo(blob.AsSpan(vqxe8iD4ed.Length));
		return true;
	}

	public bool TryUnprotect(ReadOnlySpan<byte> blob, ReadOnlySpan<byte> entropy, out byte[] plaintext, out string error)
	{
		plaintext = Array.Empty<byte>();
		if (IsAvailable)
		{
			if (blob.Length <= vqxe8iD4ed.Length || !blob.Slice(0, vqxe8iD4ed.Length).SequenceEqual(vqxe8iD4ed))
			{
				error = "不是 TJD1 封装";
				return false;
			}
			int num2 = vqxe8iD4ed.Length;
			ReadOnlySpan<byte> readOnlySpan = blob.Slice(num2, blob.Length - num2);
			byte[] array = readOnlySpan.ToArray();
			if (!Ve6eXOXhAJ(false, array, entropy.ToArray(), out plaintext, out error))
			{
				return false;
			}
			return true;
		}
		error = "DPAPI 只在 Windows 可用";
		return false;
	}

	private static bool Ve6eXOXhAJ(bool P_0, byte[] P_1, byte[] P_2, out byte[] P_3, out string P_4)
	{
		int num = 2;
		while (true)
		{
			P_3 = Array.Empty<byte>();
			while (true)
			{
				IL_0051:
				P_4 = "";
				DataBlob nQqdpFKrplUQKqMXZlJ = default(DataBlob);
				while (true)
				{
					IL_003a:
					DataBlob nQqdpFKrplUQKqMXZlJ2 = default(DataBlob);
					while (true)
					{
						IL_0213:
						DataBlob nQqdpFKrplUQKqMXZlJ3 = default(DataBlob);
						while (true)
						{
							IL_0208:
							nint num2 = IntPtr.Zero;
							nint num3 = IntPtr.Zero;
							num = 11;
							while (true)
							{
								switch (num)
								{
								case 992:
									break;
								case 2:
									goto end_IL_0005;
								default:
									goto IL_003a;
								case 1:
									goto IL_0051;
								case 11:
									try
									{
										num2 = Marshal.AllocHGlobal(P_1.Length);
										Marshal.Copy(P_1, 0, num2, P_1.Length);
										nQqdpFKrplUQKqMXZlJ.xPBKcV5FGD = P_1.Length;
										nQqdpFKrplUQKqMXZlJ.rrFKFtlEWg = num2;
										if (P_2.Length != 0)
										{
											num3 = Marshal.AllocHGlobal(P_2.Length);
											Marshal.Copy(P_2, 0, num3, P_2.Length);
											nQqdpFKrplUQKqMXZlJ2.xPBKcV5FGD = P_2.Length;
											nQqdpFKrplUQKqMXZlJ2.rrFKFtlEWg = num3;
										}
										if (P_0 ? bHke0WHklj(ref nQqdpFKrplUQKqMXZlJ, "tianji", ref nQqdpFKrplUQKqMXZlJ2, IntPtr.Zero, IntPtr.Zero, 1, out nQqdpFKrplUQKqMXZlJ3) : q61eG04yXo(ref nQqdpFKrplUQKqMXZlJ, IntPtr.Zero, ref nQqdpFKrplUQKqMXZlJ2, IntPtr.Zero, IntPtr.Zero, 1, out nQqdpFKrplUQKqMXZlJ3))
										{
											P_3 = new byte[nQqdpFKrplUQKqMXZlJ3.xPBKcV5FGD];
											Marshal.Copy(nQqdpFKrplUQKqMXZlJ3.rrFKFtlEWg, P_3, 0, nQqdpFKrplUQKqMXZlJ3.xPBKcV5FGD);
											return true;
										}
										P_4 = new Win32Exception(Marshal.GetLastWin32Error()).Message;
										return false;
									}
									catch (Exception ex)
									{
										P_4 = ex.GetType().Name + ": " + ex.Message;
										return false;
									}
									finally
									{
										if (nQqdpFKrplUQKqMXZlJ3.rrFKFtlEWg != IntPtr.Zero)
										{
											UHTeyShkh2(nQqdpFKrplUQKqMXZlJ3.rrFKFtlEWg);
										}
										CryptographicOperations.ZeroMemory(P_1);
										if (num2 != IntPtr.Zero)
										{
											Marshal.Copy(new byte[P_1.Length], 0, num2, P_1.Length);
											Marshal.FreeHGlobal(num2);
										}
										if (num3 != IntPtr.Zero)
										{
											Marshal.FreeHGlobal(num3);
										}
									}
								case 0:
									goto IL_0208;
								case 3:
									goto IL_0213;
								}
								continue;
								end_IL_0005:
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				break;
			}
		}
	}

	public static byte[] Entropy(string deviceTag, string purpose)
	{
		return SHA256.HashData(Encoding.UTF8.GetBytes(deviceTag + "|" + purpose + "|tianji-secret-v1"));
	}

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, EntryPoint = "CryptProtectData", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool bHke0WHklj(ref DataBlob P_0, string? P_1, ref DataBlob P_2, nint P_3, nint P_4, int P_5, out DataBlob P_6);

	[DllImport("crypt32.dll", EntryPoint = "CryptUnprotectData", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool q61eG04yXo(ref DataBlob P_0, nint P_1, ref DataBlob P_2, nint P_3, nint P_4, int P_5, out DataBlob P_6);

	[DllImport("kernel32.dll", EntryPoint = "LocalFree")]
	private static extern nint UHTeyShkh2(nint P_0);

	public DpapiSecretProtector()
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
	}

	static DpapiSecretProtector()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		vqxe8iD4ed = "TJD1"u8.ToArray();
	}
}
