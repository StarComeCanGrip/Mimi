using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Net;

namespace MxClient.Core.Resources;

internal static class ResourceReplacementManager
{
	[CompilerGenerated]
	private sealed class CallbackScope14_0
	{
		public string NEh0276a0fX;

		public MorphRule Cf202nWKgks;

		public byte[] c1i02akoqqt;

		public string GQj023CivQM;

		static CallbackScope14_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_0
	{
		public string O3B02I6FbXa;

		public byte[] IhH02WYcqvZ;

		public string NMF02qPMdr4;

		public bool TnP02vBZ57i;

		static CallbackScope15_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct EnsureVersionConfigAsyncStateMachine : IAsyncStateMachine
	{
		public int jDhKO3iwqR8;

		public AsyncTaskMethodBuilder<bool> M9XKOVolf7e;

		private TaskAwaiter<bool> hvaKOlUKbIA;

		private void MoveNext()
		{
			int num = jDhKO3iwqR8;
			bool result;
			try
			{
				TaskAwaiter<bool> awaiter;
				if (num != 0)
				{
					awaiter = VerConfig.EnsureAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						jDhKO3iwqR8 = 0;
						hvaKOlUKbIA = awaiter;
						M9XKOVolf7e.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = hvaKOlUKbIA;
					hvaKOlUKbIA = default(TaskAwaiter<bool>);
					jDhKO3iwqR8 = -1;
				}
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				jDhKO3iwqR8 = -2;
				M9XKOVolf7e.SetException(exception);
				return;
			}
			jDhKO3iwqR8 = -2;
			M9XKOVolf7e.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine P_0)
		{
			M9XKOVolf7e.SetStateMachine(P_0);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
		{
			SetStateMachine(P_0);
		}

		static EnsureVersionConfigAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly object y8eguhsgCrA;

	private static readonly object MMrguXGWeds;

	private static long RDsguRF18LH;

	[SpecialName]
	private static ReplacementLedger UX3guZQ6qwR()
	{
		return new ReplacementLedger(YEVguwXpqN1());
	}

	[SpecialName]
	public static string naBgumsxceM()
	{
		return Path.Combine(Path.GetTempPath(), "mx_morph.log");
	}

	[SpecialName]
	private static string YEVguwXpqN1()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji", "morph-applied.txt");
	}

	public static (int, int, int, string) Y6kgunclXBd()
	{
		lock (MMrguXGWeds)
		{
			return we3guaLFf83();
		}
	}

	private static (int, int, int, string) we3guaLFf83()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (!MorphRuleSet.TryLoadForMutation(out var set, out var error))
		{
			return (0, 1, 0, "规则读取失败，未改缓存：" + error);
		}
		ReplacementLedgerReport replacementLedgerReport = UX3guZQ6qwR().Clear(tHegulmgnmG);
		if (replacementLedgerReport.Succeeded)
		{
			try
			{
				Task.Run([AsyncStateMachine(typeof(EnsureVersionConfigAsyncStateMachine))] () =>
				{
					EnsureVersionConfigAsyncStateMachine stateMachine = default(EnsureVersionConfigAsyncStateMachine);
					stateMachine.M9XKOVolf7e = AsyncTaskMethodBuilder<bool>.Create();
					stateMachine.jDhKO3iwqR8 = -1;
					stateMachine.M9XKOVolf7e.Start(ref stateMachine);
					return stateMachine.M9XKOVolf7e.Task;
				}).GetAwaiter().GetResult();
			}
			catch
			{
			}
			foreach (MorphRule rule in set.Rules)
			{
				if (!rule.Enabled || rule.Problem.Length != 0)
				{
					continue;
				}
				string P_;
				if (rule.Mode == "block")
				{
					num3++;
					Mm1gujPMhfm("skip block " + rule.Match);
				}
				else if (tWagu3ISKgk(rule.Match, out P_))
				{
					byte[] p_ = null;
					string text;
					try
					{
						if (!(rule.Mode == "local"))
						{
							if (string.Equals(rule.RemoteUrl, rule.Match, StringComparison.OrdinalIgnoreCase))
							{
								num3++;
								Mm1gujPMhfm("skip remote=same " + rule.Match);
								continue;
							}
							using HttpClient httpClient = new HttpClient
							{
								Timeout = TimeSpan.FromSeconds(8.0)
							};
							p_ = httpClient.GetByteArrayAsync(rule.RemoteUrl).GetAwaiter().GetResult();
							text = Path.GetExtension(new Uri(rule.RemoteUrl).AbsolutePath).TrimStart('.');
						}
						else
						{
							p_ = File.ReadAllBytes(rule.LocalPath);
							text = Path.GetExtension(rule.LocalPath).TrimStart('.');
						}
					}
					catch (Exception ex)
					{
						num2++;
						Mm1gujPMhfm("read fail " + rule.Match + ": " + ex.Message);
						continue;
					}
					if (string.IsNullOrEmpty(text))
					{
						text = RPAguBJZyaJ(P_);
					}
					bool flag = false;
					foreach (string item in new string[1] { P_ }.Concat(UR9guvXvOwi(P_)))
					{
						ReplacementLedgerReport replacementLedgerReport2 = GZWguIE2ud6(item, p_, text, rule);
						if (replacementLedgerReport2.Succeeded)
						{
							num++;
							flag = true;
							Mm1gujPMhfm("ok " + item + " <- " + ((rule.Mode == "local") ? rule.LocalPath : rule.RemoteUrl));
						}
						else
						{
							num2++;
							Mm1gujPMhfm("commit fail " + item + ": " + replacementLedgerReport2.Error);
						}
					}
					if (!flag)
					{
						num2++;
					}
				}
				else
				{
					num3++;
					Mm1gujPMhfm("skip pattern " + rule.Match);
				}
			}
			Mm1gujPMhfm($"apply done ok={num} fail={num2} skipped={num3}");
			return (num, num2, num3, (num2 > 0) ? "部分替换未完成，请查看诊断；清理记录已保留。" : "");
		}
		return (0, Math.Max(1, replacementLedgerReport.Failed), 0, "旧替换缓存未完成清理：" + replacementLedgerReport.Error);
	}

	private static bool tWagu3ISKgk(string P_0, out string P_1)
	{
		P_1 = "";
		object obj = P_0;
		if (obj == null)
		{
			obj = "";
		}
		string text = ((string)obj).Trim();
		if (text.Length != 0)
		{
			if (text.Length < 2 || text[0] != '/' || text[text.Length - 1] != '/')
			{
				if (!text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					if (!text.StartsWith('/'))
					{
						return false;
					}
					int num = text.IndexOf('?');
					string text2 = ((num >= 0) ? text.Substring(0, num) : text);
					string path = text2;
					object obj2;
					if (num < 0)
					{
						obj2 = "";
					}
					else
					{
						string text3 = text;
						int num2 = num;
						obj2 = text3.Substring(num2, text3.Length - num2);
					}
					string query = (string)obj2;
					P_1 = ((num >= 0) ? VerConfig.UrlWithQuery(path, query) : VerConfig.Url(path));
					return true;
				}
				P_1 = text;
				return true;
			}
			return false;
		}
		return false;
	}

	public static ReplacementLedgerReport E2IguVPFlJv(IEnumerable<MorphRule>? knownRules = null)
	{
		lock (MMrguXGWeds)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (MorphRule item in knownRules ?? Array.Empty<MorphRule>())
			{
				if (!tWagu3ISKgk(item.Match, out var P_))
				{
					continue;
				}
				foreach (string item2 in new string[1] { P_ }.Concat(UR9guvXvOwi(P_)))
				{
					hashSet.Add(item2);
				}
			}
			string text = Gm9guqFn7FU(hashSet);
			ReplacementLedgerReport replacementLedgerReport = UX3guZQ6qwR().Clear(tHegulmgnmG, hashSet);
			CacheInjector.EndBrowserSession();
			Mm1gujPMhfm($"clear removed={replacementLedgerReport.Removed} missing={replacementLedgerReport.Missing} failed={replacementLedgerReport.Failed} tracked={replacementLedgerReport.Tracked} error={replacementLedgerReport.Error}");
			ReplacementLedgerReport replacementLedgerReport2;
			if (text.Length == 0)
			{
				replacementLedgerReport2 = replacementLedgerReport;
			}
			else
			{
				replacementLedgerReport2 = replacementLedgerReport.Clone();
				replacementLedgerReport2.Succeeded = false;
				replacementLedgerReport2.Error = replacementLedgerReport.Error + " 旧版记录恢复未完成：" + text;
			}
			return replacementLedgerReport2;
		}
	}

	private static ReplacementDeleteResult tHegulmgnmG(string P_0)
	{
		CacheDeleteResult cacheDeleteResult = CacheInjector.TryDelete(P_0);
		int state = ((!cacheDeleteResult.Success) ? 2 : ((!cacheDeleteResult.Removed) ? 1 : 0));
		return new ReplacementDeleteResult((ReplacementDeleteState)state, cacheDeleteResult.Error);
	}

	private static ReplacementLedgerReport GZWguIE2ud6(string P_0, byte[] P_1, string P_2, MorphRule P_3)
	{
		CallbackScope14_0 CS_0024_003C_003E8__locals14 = new CallbackScope14_0();
		CS_0024_003C_003E8__locals14.NEh0276a0fX = P_0;
		CS_0024_003C_003E8__locals14.Cf202nWKgks = P_3;
		CS_0024_003C_003E8__locals14.c1i02akoqqt = P_1;
		CS_0024_003C_003E8__locals14.GQj023CivQM = P_2;
		return UX3guZQ6qwR().Commit(CS_0024_003C_003E8__locals14.NEh0276a0fX, delegate
		{
			if (!MorphRuleSet.TryLoadForMutation(out var set, out var error))
			{
				throw new IOException(error);
			}
			MorphRule morphRule = set.Match(CS_0024_003C_003E8__locals14.NEh0276a0fX);
			return morphRule != null && !(morphRule.Match != CS_0024_003C_003E8__locals14.Cf202nWKgks.Match) && !(morphRule.Mode != CS_0024_003C_003E8__locals14.Cf202nWKgks.Mode) && !(morphRule.LocalPath != CS_0024_003C_003E8__locals14.Cf202nWKgks.LocalPath) && !(morphRule.RemoteUrl != CS_0024_003C_003E8__locals14.Cf202nWKgks.RemoteUrl) && CacheInjector.Commit(CS_0024_003C_003E8__locals14.NEh0276a0fX, CS_0024_003C_003E8__locals14.c1i02akoqqt, CS_0024_003C_003E8__locals14.GQj023CivQM, MorphRuleSet.MimeOfPath("x." + CS_0024_003C_003E8__locals14.GQj023CivQM), 30);
		});
	}

	public static bool q9RguW8RDir(string P_0, byte[] P_1, string P_2)
	{
		CallbackScope15_0 CS_0024_003C_003E8__locals18 = new CallbackScope15_0();
		CS_0024_003C_003E8__locals18.O3B02I6FbXa = P_0;
		CS_0024_003C_003E8__locals18.IhH02WYcqvZ = P_1;
		CS_0024_003C_003E8__locals18.NMF02qPMdr4 = P_2;
		bool result;
		lock (MMrguXGWeds)
		{
			if (!LegacyLadderUiCleanup.ShouldSkipPrefetch(CS_0024_003C_003E8__locals18.O3B02I6FbXa))
			{
				CS_0024_003C_003E8__locals18.TnP02vBZ57i = false;
				ReplacementLedgerReport replacementLedgerReport = UX3guZQ6qwR().CommitConditional(CS_0024_003C_003E8__locals18.O3B02I6FbXa, delegate
				{
					if (!MorphRuleSet.TryLoadForMutation(out var set, out var error))
					{
						throw new IOException(error);
					}
					MorphRule morphRule = set.Match(CS_0024_003C_003E8__locals18.O3B02I6FbXa);
					if (morphRule == null || morphRule.Mode == "block")
					{
						return false;
					}
					if (!set.TryRewrite(CS_0024_003C_003E8__locals18.O3B02I6FbXa, ref CS_0024_003C_003E8__locals18.IhH02WYcqvZ, ref CS_0024_003C_003E8__locals18.NMF02qPMdr4))
					{
						throw new IOException("规则替换读取失败，未提交缓存。");
					}
					CS_0024_003C_003E8__locals18.TnP02vBZ57i = true;
					return true;
				}, () => CacheInjector.Commit(CS_0024_003C_003E8__locals18.O3B02I6FbXa, CS_0024_003C_003E8__locals18.IhH02WYcqvZ, CS_0024_003C_003E8__locals18.NMF02qPMdr4, CS_0024_003C_003E8__locals18.TnP02vBZ57i ? MorphRuleSet.MimeOfPath("x." + CS_0024_003C_003E8__locals18.NMF02qPMdr4) : ResPaths.ContentTypeOf(CS_0024_003C_003E8__locals18.NMF02qPMdr4), CS_0024_003C_003E8__locals18.TnP02vBZ57i ? 30 : 365));
				if (!replacementLedgerReport.Succeeded)
				{
					Mm1gujPMhfm("prefetch replacement failed: " + replacementLedgerReport.Error);
				}
				result = replacementLedgerReport.Succeeded;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	private static string Gm9guqFn7FU(HashSet<string> P_0)
	{
		try
		{
			if (File.Exists(naBgumsxceM()))
			{
				using (FileStream fileStream = new FileStream(naBgumsxceM(), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				{
					int num = (int)Math.Min(fileStream.Length, 2097152L);
					fileStream.Seek(-num, SeekOrigin.End);
					byte[] array = new byte[num];
					int i;
					int num2;
					for (i = 0; i < num; i += num2)
					{
						if ((num2 = fileStream.Read(array, i, num - i)) <= 0)
						{
							break;
						}
					}
					string[] array2 = Encoding.UTF8.GetString(array, 0, i).Split('\n');
					for (int j = 0; j < array2.Length; j++)
					{
						if (ReplacementLedger.TryLegacyAppliedUrl(array2[j].TrimEnd('\r'), out var url))
						{
							P_0.Add(url);
						}
					}
					return "";
				}
			}
			return "";
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	private static IEnumerable<string> UR9guvXvOwi(string P_0)
	{
		int num2 = 0;
		string text = null;
		while (true)
		{
			int num3 = num2;
			while (true)
			{
				IL_0049:
				if (num3 != 0)
				{
					goto IL_01e7;
				}
				while (true)
				{
					IL_0063:
					if (!Uri.TryCreate(P_0, UriKind.Absolute, out Uri result))
					{
						yield break;
					}
					while (true)
					{
						IL_0086:
						if (!result.Host.Equals("res.17roco.qq.com", StringComparison.OrdinalIgnoreCase))
						{
							int num4 = 15;
							while (true)
							{
								switch (num4)
								{
								case 6:
									break;
								case 5:
									goto IL_0049;
								default:
									goto IL_0063;
								case 2:
									goto IL_0086;
								case 996:
									continue;
								case 4:
								case 7:
								case 15:
									yield break;
								case 0:
									goto IL_0155;
								case 8:
									goto IL_01a2;
								case 3:
									goto IL_01e7;
								}
								break;
							}
							break;
						}
						goto IL_0155;
						IL_0155:
						string versionQuery;
						try
						{
							versionQuery = VerConfig.Query(result.AbsolutePath);
						}
						catch
						{
							versionQuery = "?fileVersion=" + VerConfig.Stamp;
						}
						text = ReplacementLedger.VersionVariant(P_0, versionQuery);
						goto IL_01a2;
						IL_01a2:
						if (text != null)
						{
							yield return text;
							break;
						}
						yield break;
					}
					break;
				}
				break;
				IL_01e7:
				if (num3 != 1)
				{
				}
				yield break;
			}
		}
	}

	private static string RPAguBJZyaJ(string P_0)
	{
		try
		{
			string text = Path.GetExtension(new Uri(P_0).AbsolutePath).TrimStart('.');
			return (text.Length != 0) ? text : "bin";
		}
		catch
		{
			return "bin";
		}
	}

	internal static void Mm1gujPMhfm(string P_0)
	{
		lock (y8eguhsgCrA)
		{
			try
			{
				long tickCount = Environment.TickCount64;
				if (tickCount - RDsguRF18LH > 3600000)
				{
					RDsguRF18LH = tickCount;
				}
				File.AppendAllText(naBgumsxceM(), DateTime.Now.ToString("HH:mm:ss.fff") + " " + P_0 + Environment.NewLine);
			}
			catch
			{
			}
		}
	}

	static ResourceReplacementManager()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		y8eguhsgCrA = new object();
		MMrguXGWeds = new object();
	}
}
