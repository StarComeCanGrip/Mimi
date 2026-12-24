using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Mimi.Deobfuscation;
using MxClient.Core.Resources;

namespace MxClient.Core.Net;

public static class CombatPlaybackPatch
{
	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public CacheItem T2g0QVpukwl;

		public bool OWy0Ql7PTkI;

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string PatchedSha256 = "CF6EFC3AA2CAF9AB983EDA9EDDAA70D2EF56D5662C89A27BA35D3493D5D1BF56";

	private static readonly object tgqgHbNqWty;

	public static bool IsCandidatePath(string? path)
	{
		if (!string.IsNullOrWhiteSpace(path))
		{
			path = ((!Uri.TryCreate(path, UriKind.Absolute, out Uri result)) ? path.Split('?', '#')[0] : result.AbsolutePath);
			if (!path.Equals("/plugins/Combat/CombatPluginLib.swf", StringComparison.OrdinalIgnoreCase))
			{
				return path.Equals("/plugins/Combat/CombatPluginLib.60430.swf", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	public static bool PrepareCached()
	{
		if (OperatingSystem.IsWindows())
		{
			bool P_;
			int num = lnOgg1d7VEp(out P_);
			if (num > 0)
			{
				gsbggzPHNNI("removed rejected combat patch cache entries: " + num);
			}
			return !P_;
		}
		return true;
	}

	public static int RestoreCached()
	{
		bool P_;
		return lnOgg1d7VEp(out P_);
	}

	private static int lnOgg1d7VEp(out bool P_0)
	{
		int num = 0;
		P_0 = false;
		if (OperatingSystem.IsWindows())
		{
			try
			{
				lock (tgqgHbNqWty)
				{
					using IEnumerator<CacheItem> enumerator = CacheProbe.Enumerate().GetEnumerator();
					while (enumerator.MoveNext())
					{
						CallbackScope5_0 CS_0024_003C_003E8__locals9 = new CallbackScope5_0();
						CS_0024_003C_003E8__locals9.T2g0QVpukwl = enumerator.Current;
						if (!CombatPluginResourcePolicy.OEQHBZb7oOX(CS_0024_003C_003E8__locals9.T2g0QVpukwl.Url))
						{
							continue;
						}
						CS_0024_003C_003E8__locals9.OWy0Ql7PTkI = false;
						try
						{
							CacheDeleteResult cacheDeleteResult = CacheInjector.L28ggDoRUiA(CS_0024_003C_003E8__locals9.T2g0QVpukwl.Url, delegate
							{
								if (!CacheProbe.Q40ggQCanoC(CS_0024_003C_003E8__locals9.T2g0QVpukwl.Url, out var P_1, out var P_2))
								{
									return (false, P_2);
								}
								if (P_1.Hit)
								{
									if (File.Exists(P_1.LocalFile))
									{
										if (new FileInfo(P_1.LocalFile).Length > 2097152)
										{
											return (false, "");
										}
										CS_0024_003C_003E8__locals9.OWy0Ql7PTkI = CombatPluginResourcePolicy.rWEHBUs3HnK(XEvggf7rovT(File.ReadAllBytes(P_1.LocalFile)));
										return (CS_0024_003C_003E8__locals9.OWy0Ql7PTkI, "");
									}
									return (false, "缓存文件暂不可读，保留下次重试");
								}
								return (false, "");
							});
							if (cacheDeleteResult.Removed)
							{
								num++;
							}
							if (!cacheDeleteResult.Success)
							{
								P_0 |= CS_0024_003C_003E8__locals9.OWy0Ql7PTkI;
								gsbggzPHNNI("rejected patch cleanup deferred: " + cacheDeleteResult.Error);
							}
						}
						catch (Exception ex)
						{
							P_0 |= CS_0024_003C_003E8__locals9.OWy0Ql7PTkI;
							gsbggzPHNNI("rejected patch cleanup deferred: " + ex.Message);
						}
					}
				}
			}
			catch
			{
			}
			return num;
		}
		return num;
	}

	private static string XEvggf7rovT(byte[] P_0)
	{
		return Convert.ToHexString(SHA256.HashData(P_0));
	}

	private static void gsbggzPHNNI(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_flash_playback.log"), DateTime.Now.ToString("HH:mm:ss.fff") + " " + P_0 + Environment.NewLine);
		}
		catch
		{
		}
	}

	static CombatPlaybackPatch()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		tgqgHbNqWty = new object();
	}
}
