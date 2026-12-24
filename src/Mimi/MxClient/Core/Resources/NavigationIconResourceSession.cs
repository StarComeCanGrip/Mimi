using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Net;

namespace MxClient.Core.Resources;

internal sealed class NavigationIconResourceSession : IDisposable
{
	[CompilerGenerated]
	private readonly string aQNgKA3gHrj;

	private readonly List<string> AZkgK17fOsN;

	private readonly object ijKgKfw42nE;

	private int RgBgKzGRBYK;

	[SpecialName]
	[CompilerGenerated]
	internal string wvagKs1ispe()
	{
		return aQNgKA3gHrj;
	}

	internal static NavigationIconResourceSession nRugKkLhDxJ(bool P_0)
	{
		NavigationIconResourceSession navigationIconResourceSession = new NavigationIconResourceSession();
		try
		{
			string[] array = ExtremeSmoothResourcePolicy.e5SgHPx1EqA(P_0);
			foreach (string text in array)
			{
				using Stream stream = typeof(NavigationIconResourceSession).Assembly.GetManifestResourceStream("Tianji.Navigation." + text + ".png") ?? throw new IOException("缺少原版导航图标");
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				byte[] array2 = memoryStream.ToArray();
				if (!ExtremeSmoothResourcePolicy.H9bgH62O9SE(array2))
				{
					throw new InvalidDataException("原版导航图标格式不兼容");
				}
				string text2 = ExtremeSmoothResourcePolicy.qCigHGL9w3E(navigationIconResourceSession.wvagKs1ispe(), text);
				if (!text2.StartsWith(navigationIconResourceSession.wvagKs1ispe(), StringComparison.Ordinal))
				{
					throw new InvalidDataException("拒绝写原版共享资源地址");
				}
				navigationIconResourceSession.AZkgK17fOsN.Add(text2);
				if (!CacheInjector.Commit(text2, array2, "png", "image/png", 1))
				{
					throw new IOException("原版导航图标未就绪");
				}
				CacheEntry cacheEntry = CacheProbe.Query(text2);
				if (!cacheEntry.Hit || cacheEntry.Size != array2.Length || !File.ReadAllBytes(cacheEntry.LocalFile).AsSpan().SequenceEqual(array2))
				{
					throw new IOException("原版导航图标未能读回");
				}
			}
			return navigationIconResourceSession;
		}
		catch
		{
			navigationIconResourceSession.Dispose();
			throw;
		}
	}

	internal string vGOgKp9JRt0(byte[] P_0)
	{
		if (!NavigationIconValidator.w2fgGDAFMXi(P_0))
		{
			throw new InvalidDataException("静态背景不兼容");
		}
		string text = wvagKs1ispe() + "background-" + Guid.NewGuid().ToString("N") + ".png";
		lock (ijKgKfw42nE)
		{
			if (RgBgKzGRBYK != 0)
			{
				throw new ObjectDisposedException("NativeNavigationAssets");
			}
			AZkgK17fOsN.Add(text);
		}
		try
		{
			if (!CacheInjector.Commit(text, P_0, "png", "image/png", 1))
			{
				throw new IOException("静态背景缓存失败");
			}
			CacheEntry cacheEntry = CacheProbe.Query(text);
			if (cacheEntry.Hit && cacheEntry.Size == P_0.Length && File.ReadAllBytes(cacheEntry.LocalFile).AsSpan().SequenceEqual(P_0))
			{
				if (Volatile.Read(in RgBgKzGRBYK) != 0)
				{
					throw new ObjectDisposedException("NativeNavigationAssets");
				}
				return text;
			}
			throw new IOException("静态背景缓存校验失败");
		}
		catch
		{
			CacheInjector.Delete(text);
			throw;
		}
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref RgBgKzGRBYK, 1) == 0)
		{
			string[] array;
			lock (ijKgKfw42nE)
			{
				array = AZkgK17fOsN.ToArray();
			}
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				CacheInjector.Delete(array2[i]);
			}
		}
	}

	public NavigationIconResourceSession()
	{
		aQNgKA3gHrj = "https://res.17roco.qq.com/tianji-native/" + Guid.NewGuid().ToString("N") + "/";
		AZkgK17fOsN = new List<string>();
		ijKgKfw42nE = new object();
	}

	static NavigationIconResourceSession()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
