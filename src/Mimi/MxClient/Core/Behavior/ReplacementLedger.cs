using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed class ReplacementLedger
{
	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public string RhOKo3J2DJL;

		public Func<bool> vOVKoVkSbdJ;

		public ReplacementLedger miOKoleydO6;

		public Func<bool> S1KKoIQSaAM;

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope6_0
	{
		public IEnumerable<string> fBoKoqgmU4T;

		public ReplacementLedger V7aKovj83i0;

		public Func<string, ReplacementDeleteResult> uSCKoB5VybC;

		static CallbackScope6_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly string x8THBzIwPj5;

	private readonly string eNyHjbRLby1;

	private readonly int VRUHjyuE23E;

	public ReplacementLedger(string indexPath, int timeoutMs = 5000)
	{
		if ((timeoutMs < 1 || timeoutMs > 30000) ? true : false)
		{
			throw new ArgumentOutOfRangeException("timeoutMs");
		}
		x8THBzIwPj5 = Path.GetFullPath(indexPath);
		VRUHjyuE23E = timeoutMs;
		string s = (OperatingSystem.IsWindows() ? x8THBzIwPj5.ToUpperInvariant() : x8THBzIwPj5);
		eNyHjbRLby1 = (OperatingSystem.IsWindows() ? "Local\\" : "") + "Tianji.ReplacementLedger." + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
	}

	public ReplacementLedgerReport Commit(string url, Func<bool> commit)
	{
		return CommitConditional(url, () => true, commit);
	}

	public ReplacementLedgerReport CommitConditional(string url, Func<bool> prepareReplacement, Func<bool> commit)
	{
		CallbackScope5_0 CS_0024_003C_003E8__locals11 = new CallbackScope5_0();
		CS_0024_003C_003E8__locals11.RhOKo3J2DJL = url;
		CS_0024_003C_003E8__locals11.vOVKoVkSbdJ = prepareReplacement;
		CS_0024_003C_003E8__locals11.miOKoleydO6 = this;
		CS_0024_003C_003E8__locals11.S1KKoIQSaAM = commit;
		ArgumentNullException.ThrowIfNull(CS_0024_003C_003E8__locals11.vOVKoVkSbdJ, "prepareReplacement");
		ArgumentNullException.ThrowIfNull(CS_0024_003C_003E8__locals11.S1KKoIQSaAM, "commit");
		return e5hHBTKqWuF(delegate(HashSet<string> urls)
		{
			vyQHBfSKd8H(CS_0024_003C_003E8__locals11.RhOKo3J2DJL);
			if (CS_0024_003C_003E8__locals11.vOVKoVkSbdJ())
			{
				urls.Add(CS_0024_003C_003E8__locals11.RhOKo3J2DJL);
				CS_0024_003C_003E8__locals11.miOKoleydO6.gGkHB1e3GWq(urls);
			}
			try
			{
				bool flag = CS_0024_003C_003E8__locals11.S1KKoIQSaAM();
				return new ReplacementLedgerReport(flag, IndexSaved: true, urls.Count, flag ? 1 : 0, 0, 0, (!flag) ? 1 : 0, flag ? "" : "替换提交未完成，记录已保留。");
			}
			catch (Exception ex)
			{
				return new ReplacementLedgerReport(Succeeded: false, IndexSaved: true, urls.Count, 0, 0, 0, 1, ex.Message);
			}
		});
	}

	public ReplacementLedgerReport Clear(Func<string, ReplacementDeleteResult> delete, IEnumerable<string>? explicitUrls = null)
	{
		CallbackScope6_0 CS_0024_003C_003E8__locals9 = new CallbackScope6_0();
		CS_0024_003C_003E8__locals9.fBoKoqgmU4T = explicitUrls;
		CS_0024_003C_003E8__locals9.V7aKovj83i0 = this;
		CS_0024_003C_003E8__locals9.uSCKoB5VybC = delete;
		ArgumentNullException.ThrowIfNull(CS_0024_003C_003E8__locals9.uSCKoB5VybC, "delete");
		return e5hHBTKqWuF(delegate(HashSet<string> urls)
		{
			if (CS_0024_003C_003E8__locals9.fBoKoqgmU4T != null)
			{
				foreach (string item in CS_0024_003C_003E8__locals9.fBoKoqgmU4T)
				{
					vyQHBfSKd8H(item);
					urls.Add(item);
				}
			}
			CS_0024_003C_003E8__locals9.V7aKovj83i0.gGkHB1e3GWq(urls);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			string text = "";
			string[] array = urls.ToArray();
			foreach (string text2 in array)
			{
				ReplacementDeleteResult replacementDeleteResult;
				try
				{
					replacementDeleteResult = CS_0024_003C_003E8__locals9.uSCKoB5VybC(text2);
				}
				catch (Exception ex)
				{
					replacementDeleteResult = new ReplacementDeleteResult(ReplacementDeleteState.Failed, ex.Message);
				}
				switch (replacementDeleteResult.State)
				{
				case ReplacementDeleteState.Removed:
					num++;
					urls.Remove(text2);
					break;
				default:
					num3++;
					if (text.Length == 0)
					{
						text = ((replacementDeleteResult.Error.Length > 0) ? replacementDeleteResult.Error : "缓存删除失败。");
					}
					break;
				case ReplacementDeleteState.Missing:
					num2++;
					urls.Remove(text2);
					break;
				}
			}
			try
			{
				CS_0024_003C_003E8__locals9.V7aKovj83i0.gGkHB1e3GWq(urls);
			}
			catch (Exception ex2)
			{
				return new ReplacementLedgerReport(Succeeded: false, IndexSaved: false, -1, 0, num, num2, num3, "无法保存清理结果，旧清单保留供重试：" + ex2.Message);
			}
			return new ReplacementLedgerReport(num3 == 0, IndexSaved: true, urls.Count, 0, num, num2, num3, text);
		});
	}

	private ReplacementLedgerReport e5hHBTKqWuF(Func<HashSet<string>, ReplacementLedgerReport> P_0)
	{
		Mutex mutex = null;
		bool flag = false;
		try
		{
			mutex = new Mutex(initiallyOwned: false, eNyHjbRLby1);
			try
			{
				flag = mutex.WaitOne(VRUHjyuE23E);
			}
			catch (AbandonedMutexException)
			{
				flag = true;
			}
			if (!flag)
			{
				return new ReplacementLedgerReport(Succeeded: false, IndexSaved: false, -1, 0, 0, 0, 0, "替换清单正在使用，请稍后重试。");
			}
			return P_0(BYpHBA4DnJH());
		}
		catch (Exception ex2)
		{
			return new ReplacementLedgerReport(Succeeded: false, IndexSaved: false, -1, 0, 0, 0, 0, ex2.Message);
		}
		finally
		{
			if (flag)
			{
				try
				{
					mutex.ReleaseMutex();
				}
				catch
				{
				}
			}
			mutex?.Dispose();
		}
	}

	private HashSet<string> BYpHBA4DnJH()
	{
		string[] array;
		try
		{
			array = File.ReadAllLines(x8THBzIwPj5);
		}
		catch (FileNotFoundException)
		{
			array = Array.Empty<string>();
		}
		catch (DirectoryNotFoundException)
		{
			array = Array.Empty<string>();
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				vyQHBfSKd8H(text);
				hashSet.Add(text);
			}
		}
		return hashSet;
	}

	private void gGkHB1e3GWq(HashSet<string> P_0)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(x8THBzIwPj5));
		string text = x8THBzIwPj5 + ".tmp-" + Guid.NewGuid().ToString("N");
		try
		{
			using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
			{
				using StreamWriter streamWriter = new StreamWriter(fileStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 1024, leaveOpen: true);
				foreach (string item in P_0.OrderBy<string, string>((string x) => x, StringComparer.Ordinal))
				{
					streamWriter.WriteLine(item);
				}
				streamWriter.Flush();
				fileStream.Flush(flushToDisk: true);
			}
			if (!File.Exists(x8THBzIwPj5))
			{
				File.Move(text, x8THBzIwPj5);
			}
			else
			{
				File.Replace(text, x8THBzIwPj5, null);
			}
		}
		finally
		{
			try
			{
				File.Delete(text);
			}
			catch
			{
			}
		}
	}

	private static void vyQHBfSKd8H(string P_0)
	{
		Uri result = null;
		int num;
		if (!string.IsNullOrWhiteSpace(P_0) && !(P_0 != P_0.Trim()) && !P_0.Contains('\r') && !P_0.Contains('\n'))
		{
			result = null;
			num = ((!Uri.TryCreate(P_0, UriKind.Absolute, out result)) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		if (!flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == "http" || scheme == "https") ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			throw new InvalidDataException("替换清单包含无效URL，未覆盖原清单。");
		}
	}

	public static bool TryLegacyAppliedUrl(string line, out string url)
	{
		url = "";
		if (line.Length >= 20 && line.Length <= 32768 && line[2] == ':' && line[5] == ':' && line[8] == '.' && !(line.Substring(12, 4) != " ok "))
		{
			int num = line.IndexOf(" <- ", 16, StringComparison.Ordinal);
			if (num >= 0)
			{
				string text = line.Substring(16, num - 16);
				Uri result;
				bool flag = !Uri.TryCreate(text, UriKind.Absolute, out result);
				if (!flag)
				{
					string scheme = result.Scheme;
					bool flag2 = ((scheme == "http" || scheme == "https") ? true : false);
					flag = !flag2;
				}
				if (flag || !result.Host.Equals("res.17roco.qq.com", StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				url = text;
				return true;
			}
			return false;
		}
		return false;
	}

	public static string? VersionVariant(string url, string versionQuery)
	{
		Uri result;
		bool flag = !Uri.TryCreate(url, UriKind.Absolute, out result);
		if (!flag)
		{
			string scheme = result.Scheme;
			flag = (!(scheme == "http") && !(scheme == "https")) || 1 == 0;
		}
		if (flag || !result.Host.Equals("res.17roco.qq.com", StringComparison.OrdinalIgnoreCase) || result.Fragment.Length > 0)
		{
			return null;
		}
		string[] array = result.Query.TrimStart('?').Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			if (Uri.UnescapeDataString(array[i].Split('=')[0]).Equals("fileVersion", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
		}
		string text = versionQuery.TrimStart('?', '&');
		if (text.Length == 0)
		{
			return null;
		}
		string text2 = ((!url.Contains('?')) ? "?" : ((url.EndsWith('?') || url.EndsWith('&')) ? "" : "&"));
		return url + text2 + text;
	}

	static ReplacementLedger()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
