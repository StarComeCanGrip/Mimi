using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet;

public static class SpiritTrainCredentialsScanner
{
	private struct MemoryBasicInformation
	{
		public nint moD0XbQXk5Z;

		public nint zLo0XySBmUO;

		public uint XHG0XgIKX4M;

		public nint hxO0XHUwtOX;

		public uint vQS0X078djP;

		public uint JIL0XEQISZm;

		public uint a1d0XuIg9aL;
	}

	public sealed class SpiritTrainUrlHit : IEquatable<SpiritTrainUrlHit>
	{

		[CompilerGenerated]
		private Type J8h0XGHev1c
		{
			[CompilerGenerated]
			get
			{
				return typeof(SpiritTrainUrlHit);
			}
		}

		public string Api { get; init; }

		public SpiritTrainCredentials Credentials { get; init; }

		public SpiritTrainUrlHit(string Api, SpiritTrainCredentials Credentials)
		{
			this.Api = Api;
			this.Credentials = Credentials;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SpiritTrainUrlHit");
			stringBuilder.Append(" { ");
			if (xie0XKmoxfL(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool xie0XKmoxfL(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Api = ");
			P_0.Append((object?)Api);
			P_0.Append(", Credentials = ");
			P_0.Append(Credentials);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(SpiritTrainUrlHit? left, SpiritTrainUrlHit? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(SpiritTrainUrlHit? left, SpiritTrainUrlHit? right)
		{
			if ((object)left == right)
			{
				return true;
			}
			return left?.Equals(right) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(J8h0XGHev1c) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Api)) * -1521134295 + EqualityComparer<SpiritTrainCredentials>.Default.GetHashCode(this.Credentials);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as SpiritTrainUrlHit);
		}

		[CompilerGenerated]
		public bool Equals(SpiritTrainUrlHit? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && J8h0XGHev1c == other.J8h0XGHev1c && EqualityComparer<string>.Default.Equals(this.Api, other.Api))
				{
					return EqualityComparer<SpiritTrainCredentials>.Default.Equals(this.Credentials, other.Credentials);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private SpiritTrainUrlHit(SpiritTrainUrlHit original)
		{
			this.Api = original.Api;
			this.Credentials = original.Credentials;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Api, out SpiritTrainCredentials Credentials)
		{
			Api = this.Api;
			Credentials = this.Credentials;
		}

		static SpiritTrainUrlHit()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class CredentialCandidateSets
	{
		public readonly HashSet<string> OgZ0XS5bu1j;

		public readonly HashSet<string> uZb0XxAnnMT;

		public readonly HashSet<string> Pqc0Xcxi99T;

		public readonly HashSet<string> V6r0Xrxv7uA;

		public CredentialCandidateSets()
		{
			OgZ0XS5bu1j = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			uZb0XxAnnMT = new HashSet<string>(StringComparer.Ordinal);
			Pqc0Xcxi99T = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			V6r0Xrxv7uA = new HashSet<string>(StringComparer.Ordinal);
		}

		static CredentialCandidateSets()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_0
	{
		public uint nhv0Xerq3j2;

		static CallbackScope28_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope32_0
	{
		public string vFS0XiDf888;
	}

	[CompilerGenerated]
	private sealed class CandidatesIterator : IEnumerable<Process>, IEnumerable, IEnumerator<Process>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Process _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private bool includeBrowsers;

		public bool _003C_003E3__includeBrowsers;

		private List<Process> _003Cwebviews_003E5__2;

		private IEnumerator<Process> _003C_003E7__wrap2;

		Process IEnumerator<Process>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public CandidatesIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 2:
				try
				{
					break;
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			case -4:
			case 3:
				try
				{
					break;
				}
				finally
				{
					_003C_003Em__Finally2();
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				Process current2;
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 3:
					_003C_003E1__state = -4;
					goto IL_00d9;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E2__current = Process.GetCurrentProcess();
					_003C_003E1__state = 1;
					return true;
				case 2:
					_003C_003E1__state = -3;
					goto IL_015d;
				case 1:
					{
						_003C_003E1__state = -1;
						List<Process> list = new List<Process>();
						_003Cwebviews_003E5__2 = new List<Process>();
						Process[] processes = Process.GetProcesses();
						foreach (Process process in processes)
						{
							if (process.Id == Environment.ProcessId)
							{
								continue;
							}
							string processName = process.ProcessName;
							if (!processName.Contains("Mx-Micro", StringComparison.OrdinalIgnoreCase) && !processName.Contains("明曦", StringComparison.OrdinalIgnoreCase) && !processName.Contains("Tianji", StringComparison.OrdinalIgnoreCase) && !processName.Contains("iexplore", StringComparison.OrdinalIgnoreCase) && !processName.Contains("Flash", StringComparison.OrdinalIgnoreCase) && (!includeBrowsers || (!processName.Contains("msedge", StringComparison.OrdinalIgnoreCase) && !processName.Contains("chrome", StringComparison.OrdinalIgnoreCase))))
							{
								if (processName.Contains("msedgewebview2", StringComparison.OrdinalIgnoreCase))
								{
									_003Cwebviews_003E5__2.Add(process);
								}
							}
							else
							{
								list.Add(process);
							}
						}
						_003C_003E7__wrap2 = list.OrderByDescending(sEVyzYyY5Hp).Take(6).GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_015d;
					}
					IL_00d9:
					if (_003C_003E7__wrap2.MoveNext())
					{
						Process current = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 3;
						return true;
					}
					_003C_003Em__Finally2();
					_003C_003E7__wrap2 = null;
					return false;
					IL_015d:
					if (!_003C_003E7__wrap2.MoveNext())
					{
						_003C_003Em__Finally1();
						_003C_003E7__wrap2 = null;
						_003C_003E7__wrap2 = _003Cwebviews_003E5__2.OrderByDescending(sEVyzYyY5Hp).Take(includeBrowsers ? 8 : 4).GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_00d9;
					}
					current2 = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current2;
					_003C_003E1__state = 2;
					return true;
				}
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<Process> IEnumerable<Process>.GetEnumerator()
		{
			CandidatesIterator candidatesIterator;
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				candidatesIterator = new CandidatesIterator(0);
			}
			else
			{
				_003C_003E1__state = 0;
				candidatesIterator = this;
			}
			candidatesIterator.includeBrowsers = _003C_003E3__includeBrowsers;
			return candidatesIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Process>)this).GetEnumerator();
		}

		static CandidatesIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Regex XJEyzlcMmWF;

	private static readonly Regex rOfyzIA4AHU;

	private static readonly Regex rBkyzWjADwB;

	private static readonly Regex uBTyzq8Bgp7;

	private static readonly Regex yLgyzvDY6RN;

	private static readonly Regex H88yzBLGlbK;

	private static readonly Regex JGNyzjd6jus;

	[DllImport("kernel32.dll", EntryPoint = "OpenProcess", SetLastError = true)]
	private static extern nint nnpyzLsUUcJ(int P_0, bool P_1, int P_2);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
	private static extern bool nkhyz8orODo(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "VirtualQueryEx", SetLastError = true)]
	private static extern nint a0qyzOQy1Yl(nint P_0, nint P_1, out MemoryBasicInformation P_2, nint P_3);

	[DllImport("kernel32.dll", EntryPoint = "ReadProcessMemory", SetLastError = true)]
	private static extern bool rFryzDif8MD(nint P_0, nint P_1, byte[] P_2, nint P_3, out nint P_4);

	private static string SbgyzJT97vW(string P_0)
	{
		if (!P_0.StartsWith("spirit_train", StringComparison.Ordinal))
		{
			if (!P_0.StartsWith("vip_tab_state", StringComparison.Ordinal))
			{
				return "privacy_agreement";
			}
			return "vip_tab_state";
		}
		return "spirit_train";
	}

	public static IReadOnlyList<SpiritTrainUrlHit> ExtractHits(string? text)
	{
		List<SpiritTrainUrlHit> list = new List<SpiritTrainUrlHit>();
		if (!string.IsNullOrEmpty(text))
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			{
				foreach (Match item in XJEyzlcMmWF.Matches(text))
				{
					SpiritTrainCredentials spiritTrainCredentials = SpiritTrainCredentials.ParseUrl("https://17roco.qq.com/cgi-bin/" + item.Value);
					if ((object)spiritTrainCredentials != null && hashSet.Add(spiritTrainCredentials.AngelKey + "|" + spiritTrainCredentials.Skey + "|" + spiritTrainCredentials.Unknown))
					{
						list.Add(new SpiritTrainUrlHit(SbgyzJT97vW(item.Value), spiritTrainCredentials));
					}
				}
				return list;
			}
		}
		return list;
	}

	public static IReadOnlyList<SpiritTrainCredentials> ExtractFrom(string? text)
	{
		return (from h in ExtractHits(text)
			select h.Credentials).ToList();
	}

	public static IReadOnlyList<SpiritTrainUrlHit> FindUrlHits(int perProcess = 8, Action<string>? trace = null, bool includeBrowsers = false)
	{
		List<SpiritTrainUrlHit> list = new List<SpiritTrainUrlHit>();
		HashSet<string> p_ = new HashSet<string>(StringComparer.Ordinal);
		foreach (Process item in wRpyzdxjiQm(includeBrowsers))
		{
			int count = list.Count;
			try
			{
				pnQyz715R56(item.Id, perProcess, list, p_, j04yz4Qrlxj(item));
			}
			catch (Exception ex)
			{
				trace?.Invoke("扫 " + item.ProcessName + " 失败：" + ex.Message);
			}
			if (list.Count > count)
			{
				trace?.Invoke(item.ProcessName + "(" + item.Id + ") 命中 " + (list.Count - count) + " 条");
			}
			if (list.Count >= perProcess || list.Count > count)
			{
				break;
			}
		}
		return list;
	}

	public static IReadOnlyList<SpiritTrainCredentials> FindUrls(int perProcess = 8, Action<string>? trace = null, bool includeBrowsers = false)
	{
		return (from h in FindUrlHits(perProcess, trace, includeBrowsers)
			select h.Credentials).ToList();
	}

	public static SpiritTrainCredentials? Find()
	{
		return FindUrls(1).FirstOrDefault();
	}

	[IteratorStateMachine(typeof(CandidatesIterator))]
	private static IEnumerable<Process> wRpyzdxjiQm(bool P_0 = false)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new CandidatesIterator(-2)
		{
			_003C_003E3__includeBrowsers = P_0
		};
	}

	private static long sEVyzYyY5Hp(Process P_0)
	{
		try
		{
			return P_0.WorkingSet64;
		}
		catch
		{
			return 0L;
		}
	}

	private static long j04yz4Qrlxj(Process P_0)
	{
		try
		{
			return Math.Max(805306368L, P_0.WorkingSet64 + 335544320);
		}
		catch
		{
			return 805306368L;
		}
	}

	public static IReadOnlyList<string> CandidateNames(bool includeBrowsers = false)
	{
		return (from p in wRpyzdxjiQm(includeBrowsers)
			select p.ProcessName + "(" + p.Id + ")").ToList();
	}

	public static SpiritTrainCredentials? FindValidated(int petId, uint uin, Action<string>? trace = null, bool includeBrowsers = false)
	{
		CallbackScope28_0 CS_0024_003C_003E8__locals6 = new CallbackScope28_0();
		CS_0024_003C_003E8__locals6.nhv0Xerq3j2 = uin;
		IReadOnlyList<SpiritTrainUrlHit> readOnlyList = FindUrlHits(8, trace, includeBrowsers);
		trace?.Invoke("内存里找到 " + readOnlyList.Count + " 条含凭证的 CGI URL（spirit_train/vip_tab_state/privacy_agreement）");
		IReadOnlyList<SpiritTrainUrlHit> readOnlyList2;
		if (CS_0024_003C_003E8__locals6.nhv0Xerq3j2 == 0)
		{
			readOnlyList2 = readOnlyList;
		}
		else
		{
			IReadOnlyList<SpiritTrainUrlHit> readOnlyList3 = readOnlyList.OrderByDescending((SpiritTrainUrlHit h) => (h.Credentials.AngelUin == CS_0024_003C_003E8__locals6.nhv0Xerq3j2.ToString(CultureInfo.InvariantCulture)) ? 1 : 0).ToList();
			readOnlyList2 = readOnlyList3;
		}
		foreach (SpiritTrainUrlHit item in readOnlyList2)
		{
			SpiritTrainCredentials credentials = item.Credentials;
			try
			{
				SpiritTrainState result = new SpiritTrainClient(credentials).QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
				if (result.Ok)
				{
					trace?.Invoke("URL 验活成功：" + credentials.Describe() + " times=" + result.Times + "/" + result.Limit);
					return credentials;
				}
				trace?.Invoke("URL 验活失败：" + credentials.Describe() + " msg=" + result.Message);
			}
			catch (Exception ex)
			{
				trace?.Invoke("URL 验活异常：" + ex.Message);
			}
		}
		trace?.Invoke("没有可用 URL，退回候选键扫描（pet=" + petId + " uin=" + CS_0024_003C_003E8__locals6.nhv0Xerq3j2 + "）");
		int num = 0;
		int num2 = 0;
		foreach (Process item2 in wRpyzdxjiQm())
		{
			try
			{
				CredentialCandidateSets credentialCandidateSets = LOuyzexl6HJ(item2.Id);
				num2++;
				trace?.Invoke("进程 " + item2.ProcessName + "(" + item2.Id + ") 候选 key=" + credentialCandidateSets.OgZ0XS5bu1j.Count + " skey=" + credentialCandidateSets.uZb0XxAnnMT.Count + " unk=" + credentialCandidateSets.Pqc0Xcxi99T.Count + " uin=" + credentialCandidateSets.V6r0Xrxv7uA.Count);
				if (credentialCandidateSets.OgZ0XS5bu1j.Count == 0 || credentialCandidateSets.uZb0XxAnnMT.Count == 0 || credentialCandidateSets.Pqc0Xcxi99T.Count == 0)
				{
					continue;
				}
				List<string> list = new List<string>();
				if (CS_0024_003C_003E8__locals6.nhv0Xerq3j2 != 0)
				{
					list.Add(CS_0024_003C_003E8__locals6.nhv0Xerq3j2.ToString(CultureInfo.InvariantCulture));
				}
				foreach (string item3 in credentialCandidateSets.V6r0Xrxv7uA)
				{
					if (!list.Contains(item3))
					{
						list.Add(item3);
					}
				}
				foreach (string item4 in list.Take(4))
				{
					foreach (string item5 in credentialCandidateSets.OgZ0XS5bu1j.Take(6))
					{
						foreach (string item6 in credentialCandidateSets.uZb0XxAnnMT.Take(4))
						{
							foreach (string item7 in credentialCandidateSets.Pqc0Xcxi99T.Take(4))
							{
								if (++num <= 48)
								{
									SpiritTrainCredentials spiritTrainCredentials = new SpiritTrainCredentials(item4, item5, item6, item7);
									try
									{
										SpiritTrainState result2 = new SpiritTrainClient(spiritTrainCredentials).QueryAsync(petId, 0, default(CancellationToken), 0L).GetAwaiter().GetResult();
										if (result2.Ok)
										{
											trace?.Invoke("候选验活成功：" + spiritTrainCredentials.Describe() + " times=" + result2.Times + "/" + result2.Limit);
											return spiritTrainCredentials;
										}
									}
									catch
									{
									}
									continue;
								}
								trace?.Invoke("已达尝试上限 48 次，停止");
								return null;
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				trace?.Invoke("扫描异常 " + item2.ProcessName + "：" + ex2.Message);
			}
		}
		trace?.Invoke("候选扫描结束：进程=" + num2 + " 尝试=" + num + " 次，没有验活成功");
		return null;
	}

	private static CredentialCandidateSets LOuyzexl6HJ(int P_0)
	{
		CredentialCandidateSets credentialCandidateSets = new CredentialCandidateSets();
		nint num = nnpyzLsUUcJ(4112, P_1: false, P_0);
		if (num != IntPtr.Zero)
		{
			try
			{
				long num2 = 0L;
				MemoryBasicInformation P_1 = default(MemoryBasicInformation);
				int num3 = 0;
				long num4;
				for (; num2 < 140737488289792L; num2 += num4)
				{
					if (num3 >= 536870912)
					{
						break;
					}
					if (a0qyzOQy1Yl(num, (nint)num2, out P_1, Marshal.SizeOf<MemoryBasicInformation>()) == IntPtr.Zero)
					{
						break;
					}
					num4 = P_1.hxO0XHUwtOX;
					if (num4 <= 0)
					{
						break;
					}
					if (P_1.vQS0X078djP == 4096 && (P_1.JIL0XEQISZm & 1) == 0 && (P_1.JIL0XEQISZm & 0x100) == 0)
					{
						we1yziiiS0V(num, P_1.moD0XbQXk5Z, num4, credentialCandidateSets);
						if (credentialCandidateSets.OgZ0XS5bu1j.Count > 64 && credentialCandidateSets.uZb0XxAnnMT.Count > 64 && credentialCandidateSets.Pqc0Xcxi99T.Count > 64)
						{
							break;
						}
						num3 += (int)Math.Min(num4, 2147483647L);
					}
				}
			}
			finally
			{
				nkhyz8orODo(num);
			}
			return credentialCandidateSets;
		}
		return credentialCandidateSets;
	}

	private static void we1yziiiS0V(nint P_0, nint P_1, long P_2, CredentialCandidateSets P_3)
	{
		int num = 5;
		byte[] array = null;
		int num2 = 0;
		long num3 = 0L;
		nint P_4 = 0;
		int num4 = 0;
		while (true)
		{
			int num5 = num;
			while (true)
			{
				switch (num5)
				{
				default:
					Buffer.BlockCopy(array, 1048576, array, 0, 8192);
					goto case 16;
				case 9:
					if (num2 < 1048576)
					{
						return;
					}
					goto default;
				case 3:
				case 8:
					if (num3 >= P_2)
					{
						return;
					}
					num2 = (int)Math.Min(1048576L, P_2 - num3);
					if (!rFryzDif8MD(P_0, (nint)(P_1 + num3), array, num2, out P_4))
					{
						return;
					}
					goto case 2;
				case 16:
					num3 += 1048576;
					goto case 3;
				case 1:
				case 6:
					return;
				case 2:
					num4 = (int)P_4;
					if (num4 <= 0)
					{
						return;
					}
					yQCyzFtKfD8(Encoding.ASCII.GetString(array, 0, num4), P_3);
					goto case 0;
				case 4:
					num3 = 0L;
					goto case 3;
				case 0:
					yQCyzFtKfD8(Encoding.Unicode.GetString(array, 0, num4 - num4 % 2), P_3);
					goto case 9;
				case 997:
					break;
				case 5:
					goto end_IL_0163;
				}
				continue;
				end_IL_0163:
				break;
			}
			array = new byte[1056768];
			num = 4;
		}
	}

	private static void yQCyzFtKfD8(string P_0, CredentialCandidateSets P_1)
	{
		CallbackScope32_0 P_2 = new CallbackScope32_0
		{
			vFS0XiDf888 = P_0
		};
		oy0yzV6kU2E(rOfyzIA4AHU, P_1.OgZ0XS5bu1j, ref P_2);
		oy0yzV6kU2E(rBkyzWjADwB, P_1.uZb0XxAnnMT, ref P_2);
		oy0yzV6kU2E(uBTyzq8Bgp7, P_1.Pqc0Xcxi99T, ref P_2);
		oy0yzV6kU2E(H88yzBLGlbK, P_1.OgZ0XS5bu1j, ref P_2);
		oy0yzV6kU2E(JGNyzjd6jus, P_1.uZb0XxAnnMT, ref P_2);
		oy0yzV6kU2E(JGNyzjd6jus, P_1.Pqc0Xcxi99T, ref P_2);
		oy0yzV6kU2E(yLgyzvDY6RN, P_1.V6r0Xrxv7uA, ref P_2);
	}

	private static void pnQyz715R56(int P_0, int P_1, List<SpiritTrainUrlHit> P_2, HashSet<string> P_3, long P_4)
	{
		nint num = nnpyzLsUUcJ(4112, P_1: false, P_0);
		if (num == IntPtr.Zero)
		{
			return;
		}
		try
		{
			long num2 = 0L;
			int num3 = 0;
			long num4;
			for (; num2 < 140737488289792L; num2 += num4)
			{
				if (num3 >= P_4)
				{
					break;
				}
				if (a0qyzOQy1Yl(num, (nint)num2, out var P_5, Marshal.SizeOf<MemoryBasicInformation>()) == IntPtr.Zero)
				{
					break;
				}
				num4 = P_5.hxO0XHUwtOX;
				if (num4 <= 0)
				{
					break;
				}
				if (P_5.vQS0X078djP == 4096 && (P_5.JIL0XEQISZm & 1) == 0 && (P_5.JIL0XEQISZm & 0x100) == 0)
				{
					xOyyznqpkc2(num, P_5.moD0XbQXk5Z, num4, P_1, P_2, P_3);
					if (P_2.Count >= P_1)
					{
						break;
					}
					num3 += (int)Math.Min(num4, 2147483647L);
				}
			}
		}
		finally
		{
			nkhyz8orODo(num);
		}
	}

	private static void xOyyznqpkc2(nint P_0, nint P_1, long P_2, int P_3, List<SpiritTrainUrlHit> P_4, HashSet<string> P_5)
	{
		byte[] array = new byte[1056768];
		for (long num = 0L; num < P_2; num += 1048576)
		{
			int num2 = (int)Math.Min(1048576L, P_2 - num);
			if (!rFryzDif8MD(P_0, (nint)(P_1 + num), array, num2, out var P_6))
			{
				break;
			}
			int num3 = (int)P_6;
			if (num3 > 0)
			{
				GcOyz3mrlUM(ExtractHits(Encoding.Unicode.GetString(array, 0, num3 - num3 % 2)), P_4, P_5);
				if (P_4.Count >= P_3)
				{
					break;
				}
				GcOyz3mrlUM(ExtractHits(Encoding.ASCII.GetString(array, 0, num3)), P_4, P_5);
				if (P_4.Count < P_3 && num2 >= 1048576)
				{
					Buffer.BlockCopy(array, 1048576, array, 0, 8192);
					continue;
				}
				break;
			}
			break;
		}
	}

	private static string tfMyzap6bwY(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		foreach (char c in P_0)
		{
			bool flag = (c >= ' ' && c < '\u007f') || (c >= '一' && c <= '鿿') || (c >= '\u3000' && c <= '〿');
			stringBuilder.Append(flag ? c : '.');
		}
		return stringBuilder.ToString();
	}

	public static List<string> DumpNeedles(Process p, string[] needles, int maxHits, int window = 320)
	{
		List<string> list = new List<string>();
		nint num = nnpyzLsUUcJ(4112, P_1: false, p.Id);
		MemoryBasicInformation P_ = default(MemoryBasicInformation);
		nint P_2 = 0;
		if (num != IntPtr.Zero)
		{
			long num2 = j04yz4Qrlxj(p);
			try
			{
				long num3 = 0L;
				long num4 = 0L;
				HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
				byte[] array = new byte[1052672];
				long num5;
				for (; num3 < 140737488289792L; num3 += num5)
				{
					if (num4 >= num2)
					{
						break;
					}
					if (list.Count >= maxHits)
					{
						break;
					}
					if (a0qyzOQy1Yl(num, (nint)num3, out P_, Marshal.SizeOf<MemoryBasicInformation>()) == IntPtr.Zero)
					{
						break;
					}
					num5 = P_.hxO0XHUwtOX;
					if (num5 <= 0)
					{
						break;
					}
					if (P_.vQS0X078djP != 4096 || (P_.JIL0XEQISZm & 1) != 0 || (P_.JIL0XEQISZm & 0x100) != 0)
					{
						continue;
					}
					for (long num6 = 0L; num6 < num5; num6 += 1048576)
					{
						if (list.Count >= maxHits)
						{
							break;
						}
						int num7 = (int)Math.Min(1048576L, num5 - num6);
						if (!rFryzDif8MD(num, (nint)(P_.moD0XbQXk5Z + num6), array, num7, out P_2))
						{
							break;
						}
						int num8 = (int)P_2;
						if (num8 <= 0)
						{
							break;
						}
						string[] array2 = new string[3] { "u16", "utf8", "ascii" };
						foreach (string text in array2)
						{
							string text2 = ((text == "u16") ? Encoding.Unicode.GetString(array, 0, num8 - num8 % 2) : ((!(text == "utf8")) ? Encoding.ASCII.GetString(array, 0, num8) : Encoding.UTF8.GetString(array, 0, num8)));
							string text3 = text2;
							foreach (string text4 in needles)
							{
								int startIndex = 0;
								while (list.Count < maxHits)
								{
									startIndex = text3.IndexOf(text4, startIndex, StringComparison.Ordinal);
									if (startIndex >= 0)
									{
										int num9 = Math.Max(0, startIndex - 40);
										int length = Math.Min(window, text3.Length - num9);
										string text5 = tfMyzap6bwY(text3.Substring(num9, length));
										if (hashSet.Add(text5))
										{
											list.Add("[" + text + "] " + p.ProcessName + "(" + p.Id + ") " + text5);
										}
										startIndex += text4.Length;
										continue;
									}
									break;
								}
							}
						}
						if (num7 < 1048576)
						{
							break;
						}
						Buffer.BlockCopy(array, 1048576, array, 0, 4096);
					}
					num4 += (int)Math.Min(num5, 2147483647L);
				}
			}
			finally
			{
				nkhyz8orODo(num);
			}
			return list;
		}
		list.Add("open failed: " + p.ProcessName + "(" + p.Id + ")");
		return list;
	}

	private static void GcOyz3mrlUM(IReadOnlyList<SpiritTrainUrlHit> P_0, List<SpiritTrainUrlHit> P_1, HashSet<string> P_2)
	{
		foreach (SpiritTrainUrlHit item in P_0)
		{
			SpiritTrainCredentials credentials = item.Credentials;
			if (P_2.Add(credentials.AngelKey + "|" + credentials.Skey + "|" + credentials.Unknown))
			{
				P_1.Add(item);
			}
		}
	}

	static SpiritTrainCredentialsScanner()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		XJEyzlcMmWF = new Regex("(?:spirit_train|vip_tab_state|privacy_agreement)\\?[^\\s\"'<>\\x00]{20,400}", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		rOfyzIA4AHU = new Regex("angel_key[\\s\"':=]+([0-9a-fA-F]{64})", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		rBkyzWjADwB = new Regex("skey[\\s\"':=]+([A-Za-z0-9@_\\-\\.]{8,64})", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		uBTyzq8Bgp7 = new Regex("unkown[\\s\"':=]+([0-9a-fA-F]{32})", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		yLgyzvDY6RN = new Regex("(?:angel_uin|uin)[\\s\"':=]+(\\d{6,12})", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		H88yzBLGlbK = new Regex("(?<![0-9a-fA-F])([0-9a-fA-F]{64})(?![0-9a-fA-F])", RegexOptions.Compiled);
		JGNyzjd6jus = new Regex("(?<![0-9a-fA-F])([0-9a-fA-F]{32})(?![0-9a-fA-F])", RegexOptions.Compiled);
	}

	[CompilerGenerated]
	internal static void oy0yzV6kU2E(Regex P_0, HashSet<string> P_1, ref CallbackScope32_0 P_2)
	{
		foreach (Match item in P_0.Matches(P_2.vFS0XiDf888))
		{
			if (P_1.Count < 200)
			{
				P_1.Add(item.Groups[1].Value);
			}
		}
	}
}
