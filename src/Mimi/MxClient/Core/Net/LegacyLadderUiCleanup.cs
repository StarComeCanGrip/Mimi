using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;

namespace MxClient.Core.Net;

public static class LegacyLadderUiCleanup
{
	[CompilerGenerated]
	private sealed class CallbackScope8_0
	{
		public string rj70NwCfmRk;

		static CallbackScope8_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string ResourcePath = "/plugins/LadderMatch/LadderMatchPluginLib.swf";

	public const string OriginalLegacyHash = "735ECB4CB25768F3391D6C8DB131178F09EFEED01CAB81EE3E45A6906C803BE9";

	public const string Version231Hash = "A2593D06E2D700BA3F80104AC8657C9572BDDE68CCE5EB138B4DC8FE48CB0FF7";

	private static int lcQgE4UAY7G;

	public static bool IsCandidateUrl(string? text)
	{
		Uri result;
		bool flag = Uri.TryCreate(text, UriKind.Absolute, out result);
		if (flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == "https" || scheme == "http") ? true : false);
			flag = flag2;
		}
		if (flag && result.IsDefaultPort && result.UserInfo.Length == 0 && result.Host.Equals("res.17roco.qq.com", StringComparison.OrdinalIgnoreCase))
		{
			return result.AbsolutePath.Equals("/plugins/LadderMatch/LadderMatchPluginLib.swf", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool IsRetiredHash(string hash)
	{
		if (!hash.Equals("735ECB4CB25768F3391D6C8DB131178F09EFEED01CAB81EE3E45A6906C803BE9", StringComparison.OrdinalIgnoreCase))
		{
			return hash.Equals("A2593D06E2D700BA3F80104AC8657C9572BDDE68CCE5EB138B4DC8FE48CB0FF7", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static bool ShouldSkipPrefetch(string url)
	{
		if (IsCandidateUrl(url))
		{
			if (MorphRuleSet.TryLoadForMutation(out var set, out var _))
			{
				return set.Match(url) == null;
			}
			return true;
		}
		return false;
	}

	public static void StartInBackground()
	{
		if (!OperatingSystem.IsWindows() || Interlocked.Exchange(ref lcQgE4UAY7G, 1) != 0)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				using Mutex mutex = new Mutex(initiallyOwned: false, "Local\\Tianji.LegacyLadderUiPatch");
				bool flag = false;
				try
				{
					try
					{
						flag = mutex.WaitOne(5000);
					}
					catch (AbandonedMutexException)
					{
						flag = true;
					}
					if (flag)
					{
						string text = AppConfig.OwnPath("legacy-ladder-ui.enabled");
						Directory.CreateDirectory(Path.GetDirectoryName(text));
						string text2 = text + "." + Guid.NewGuid().ToString("N") + ".tmp";
						try
						{
							File.WriteAllText(text2, "0:" + Guid.NewGuid().ToString("N"));
							File.Move(text2, text, overwrite: true);
						}
						finally
						{
							if (File.Exists(text2))
							{
								File.Delete(text2);
							}
						}
						string text3 = AppConfig.OwnPath("legacy-ladder-ui-applied.txt");
						if (File.Exists(text3))
						{
							ReplacementLedgerReport replacementLedgerReport = new ReplacementLedger(text3).Clear(EbOgEdpKBCX);
							RrBgEYUN7uK($"旧UI迁移 removed={replacementLedgerReport.Removed} retained={replacementLedgerReport.Tracked} failed={replacementLedgerReport.Failed} {replacementLedgerReport.Error}");
						}
					}
					else
					{
						RrBgEYUN7uK("旧UI迁移未取得锁，保留清单供下次启动重试。");
					}
				}
				finally
				{
					if (flag)
					{
						mutex.ReleaseMutex();
					}
				}
			}
			catch (Exception ex2)
			{
				RrBgEYUN7uK("旧UI迁移未完成：" + ex2.GetType().Name);
			}
		});
	}

	private static ReplacementDeleteResult EbOgEdpKBCX(string P_0)
	{
		CallbackScope8_0 CS_0024_003C_003E8__locals5 = new CallbackScope8_0();
		CS_0024_003C_003E8__locals5.rj70NwCfmRk = P_0;
		if (!IsCandidateUrl(CS_0024_003C_003E8__locals5.rj70NwCfmRk))
		{
			return new ReplacementDeleteResult(ReplacementDeleteState.Failed, "清单中非天梯资源未删除。");
		}
		CacheDeleteResult cacheDeleteResult = CacheInjector.L28ggDoRUiA(CS_0024_003C_003E8__locals5.rj70NwCfmRk, delegate
		{
			if (!MorphRuleSet.TryLoadForMutation(out var set, out var error))
			{
				return (false, error);
			}
			if (set.Match(CS_0024_003C_003E8__locals5.rj70NwCfmRk) != null)
			{
				return (false, "");
			}
			if (CacheProbe.Q40ggQCanoC(CS_0024_003C_003E8__locals5.rj70NwCfmRk, out var P_1, out error))
			{
				if (!P_1.Hit)
				{
					return (false, "");
				}
				if (string.IsNullOrEmpty(P_1.LocalFile) || !File.Exists(P_1.LocalFile))
				{
					return (false, "资源缓存暂不可读。");
				}
				if (new FileInfo(P_1.LocalFile).Length > 2097152)
				{
					return (false, "");
				}
				return (IsRetiredHash(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(P_1.LocalFile)))), "");
			}
			return (false, error);
		});
		return new ReplacementDeleteResult((!cacheDeleteResult.Success) ? ReplacementDeleteState.Failed : ((!cacheDeleteResult.Removed) ? ReplacementDeleteState.Missing : ReplacementDeleteState.Removed), cacheDeleteResult.Error);
	}

	private static void RrBgEYUN7uK(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_legacy_ladder_cleanup.log"), DateTime.Now.ToString("HH:mm:ss") + " " + P_0 + Environment.NewLine);
		}
		catch
		{
		}
	}

	static LegacyLadderUiCleanup()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
