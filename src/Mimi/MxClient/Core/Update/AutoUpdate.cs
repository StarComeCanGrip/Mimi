using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Privacy;
using MxClient.Core.Server;

namespace MxClient.Core.Update;

public static class AutoUpdate
{
	private sealed class DownloadProgressAdapter : IProgress<(long Done, long Total)>
	{
		private readonly IProgress<AutoUpdateProgress>? Shh0VcLx8u7;

		private readonly Stopwatch VPx0Vrt17Vi;

		public DownloadProgressAdapter(IProgress<AutoUpdateProgress>? outer, Stopwatch P_1)
		{
			Shh0VcLx8u7 = outer;
			VPx0Vrt17Vi = P_1;
		}

		public void Report((long, long) P_0)
		{
			if (Shh0VcLx8u7 != null)
			{
				double num = Math.Max(0.001, VPx0Vrt17Vi.Elapsed.TotalSeconds);
				Shh0VcLx8u7.Report(new AutoUpdateProgress(P_0.Item1, P_0.Item2, (double)P_0.Item1 / num));
			}
		}

		static DownloadProgressAdapter()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope9_0
	{
		public string HZ50VYWPpmu;

		static CallbackScope9_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DownloadAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<AutoUpdatePackage> _003C_003Et__builder;

		public AutoUpdatePackage package;

		public CancellationToken ct;

		public IProgress<AutoUpdateProgress> progress;

		private string _003Cdirectory_003E5__2;

		private MimiManifestFile _003CmanifestFile_003E5__3;

		private Exception _003Clast_003E5__4;

		private int _003Cattempt_003E5__5;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			Exception ex3 = null;
			int num = _003C_003E1__state;
			AutoUpdatePackage result2;
			try
			{
				if (num == 0)
				{
					goto IL_01cf;
				}
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
				if (num == 1)
				{
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_050f;
				}
				_003Cdirectory_003E5__2 = Path.Combine(TempRoot, LUiyZwayK0Y(package.Version));
				Directory.CreateDirectory(_003Cdirectory_003E5__2);
				_003CmanifestFile_003E5__3 = new MimiManifestFile(package.ManifestPath, package.Sha256, package.Size, package.ManifestUrl, "application/octet-stream");
				_003Clast_003E5__4 = null;
				_003Cattempt_003E5__5 = 1;
				goto IL_0112;
				IL_0518:
				_003Cattempt_003E5__5++;
				goto IL_0112;
				IL_050f:
				awaiter.GetResult();
				goto IL_0518;
				IL_0531:
				_ = _003Clast_003E5__4 is AutoUpdateException;
				AutoUpdateException ex4 = null;
				string text;
				if (ex4 != null)
				{
					string downloadUrl = ex4.DownloadUrl;
					if (downloadUrl != null && downloadUrl.Length > 0)
					{
						text = downloadUrl;
						goto IL_0159;
					}
				}
				text = package.DownloadUrl;
				goto IL_0159;
				IL_0112:
				if (_003Cattempt_003E5__5 <= 2)
				{
					ct.ThrowIfCancellationRequested();
					goto IL_01cf;
				}
				goto IL_0531;
				IL_0159:
				string downloadUrl2 = text;
				bqDyZhIWMgP("download failed: " + _003Clast_003E5__4);
				throw new AutoUpdateException("DOWNLOAD_FAILED", "下载更新失败：" + (_003Clast_003E5__4?.Message ?? "未知错误"), downloadUrl2);
				IL_01cf:
				ex3 = null;
				DownloadAsyncStateMachine callbackState1 = this;
				int num2;
				try
				{
					ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter2;
					if (num != 0)
					{
						Stopwatch p_ = Stopwatch.StartNew();
						DownloadProgressAdapter downloadProgressAdapter = new DownloadProgressAdapter(progress, p_);
						awaiter2 = MimiUpdateClient.DownloadAsync(_003CmanifestFile_003E5__3, _003Cdirectory_003E5__2, downloadProgressAdapter, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					string result = awaiter2.GetResult();
					string text2 = MimiUpdateClient.Sha256File(result);
					if (!string.Equals(text2, package.Sha256, StringComparison.OrdinalIgnoreCase))
					{
						c75yZCcP5TM(result);
						throw new AutoUpdateException("HASH_MISMATCH", "下载完成但 SHA-256 不符（期望 " + package.Sha256 + "，实际 " + text2 + "）", package.DownloadUrl);
					}
					progress?.Report(new AutoUpdateProgress(package.Size, package.Size, 0.0));
					bqDyZhIWMgP("download ok: " + result + " sha=" + text2 + " attempt=" + _003Cattempt_003E5__5);
					AutoUpdatePackage autoUpdatePackage = package.Clone();
					autoUpdatePackage.Path = result;
					result2 = autoUpdatePackage;
				}
				catch (Exception ex5) when (ex5 is OperationCanceledException && ct.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception ex6) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					Exception ex7 = ex6;
					return ((Func<bool>)delegate
					{
						ex3 = ex7;
						return callbackState1._003Cattempt_003E5__5 < 2 && d3VyZIlrXM3(ex7);
					})();
				}).Invoke())
				{
					num2 = 1;
					goto IL_0437;
				}
				catch (Exception ex8)
				{
					_003Clast_003E5__4 = ex8;
					goto IL_0531;
				}
				goto end_IL_0024;
				IL_0437:
				if (num2 != 1)
				{
					goto IL_0518;
				}
				_003Clast_003E5__4 = ex3;
				bqDyZhIWMgP("download interrupted, retry once: " + ex3.Message);
				awaiter = Task.Delay(800, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
				if (awaiter.IsCompleted)
				{
					goto IL_050f;
				}
				_003C_003E1__state = 1;
				_003C_003Eu__2 = awaiter;
				_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
				return;
				end_IL_0024:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdirectory_003E5__2 = null;
				_003CmanifestFile_003E5__3 = null;
				_003Clast_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdirectory_003E5__2 = null;
			_003CmanifestFile_003E5__3 = null;
			_003Clast_003E5__4 = null;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static DownloadAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FetchAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<AutoUpdatePackage> _003C_003Et__builder;

		public string channel;

		public CancellationToken ct;

		public string localVersion;

		private ConfiguredTaskAwaitable<MimiManifest>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AutoUpdatePackage result2;
			try
			{
				if (num != 0 && !MimiUpdateClient.Enabled)
				{
					throw new AutoUpdateException("DISABLED", "没有配置更新地址或更新清单公钥，无法自动更新");
				}
				MimiManifest result;
				try
				{
					ConfiguredTaskAwaitable<MimiManifest>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = MimiUpdateClient.FetchManifestAsync(channel, 1, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<MimiManifest>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
					}
					result = awaiter.GetResult();
				}
				catch (MimiUpdateException ex)
				{
					throw new AutoUpdateException(ex.Reason, ex.Message, J5ZyZmMAyw6() + "/api/update/latest?channel=" + Uri.EscapeDataString(channel));
				}
				MimiManifestFile mimiManifestFile = SelectSelfUpdateFile(result);
				miWyZlqGwGi(mimiManifestFile);
				string downloadUrl = (MimiServerConfig.UpdateBaseUrl ?? throw new AutoUpdateException("DISABLED", "没有配置 TIANJI_UPDATE_URL")).TrimEnd('/') + "/" + mimiManifestFile.Url.TrimStart('/');
				if (!IsNewer(result.Version, localVersion))
				{
					throw new AutoUpdateException("NOT_NEWER", "服务端最新版本 " + result.Version + " 不高于当前版本 " + localVersion + "，没有可自更新的客户端包", downloadUrl);
				}
				bqDyZhIWMgP("manifest ok: version=" + result.Version + " file=" + mimiManifestFile.Path + " size=" + mimiManifestFile.Size + " sha=" + mimiManifestFile.Sha256);
				result2 = new AutoUpdatePackage(result.Version, MnxyZteQyV8(mimiManifestFile.Path), mimiManifestFile.Path, mimiManifestFile.Url, mimiManifestFile.Sha256.ToLowerInvariant(), mimiManifestFile.Size, downloadUrl, "");
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static FetchAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static string TempRoot => Path.Combine(Path.GetTempPath(), "tianji-update");

	public static string LogPath => Path.Combine(TempRoot, "auto-update.log");

	[AsyncStateMachine(typeof(FetchAsyncStateMachine))]
	public static Task<AutoUpdatePackage> FetchAsync(string localVersion, string channel = "stable", CancellationToken ct = default(CancellationToken))
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Task.FromException<AutoUpdatePackage>(new AutoUpdateException("OPERATOR_SERVICES_DISABLED", "本地测试模式：运营方联网服务已关闭"));
		}
		FetchAsyncStateMachine stateMachine = default(FetchAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<AutoUpdatePackage>.Create();
		stateMachine.localVersion = localVersion;
		stateMachine.channel = channel;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static MimiManifestFile SelectSelfUpdateFile(MimiManifest manifest)
	{
		CallbackScope9_0 CS_0024_003C_003E8__locals3 = new CallbackScope9_0();
		List<MimiManifestFile> list = manifest.Files.Where((MimiManifestFile f) => f.Path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count == 0)
		{
			throw new AutoUpdateException("NO_SELF_UPDATE_FILE", "更新清单里没有 exe 文件，不能自动更新");
		}
		CS_0024_003C_003E8__locals3.HZ50VYWPpmu = "Tianji-" + manifest.Version + "-win-x64.exe";
		MimiManifestFile mimiManifestFile = list.FirstOrDefault((MimiManifestFile f) => string.Equals(MnxyZteQyV8(f.Path), CS_0024_003C_003E8__locals3.HZ50VYWPpmu, StringComparison.OrdinalIgnoreCase));
		if ((object)mimiManifestFile != null)
		{
			return mimiManifestFile;
		}
		if (list.Count == 1)
		{
			return list[0];
		}
		List<MimiManifestFile> list2 = list.Where((MimiManifestFile f) => MnxyZteQyV8(f.Path).StartsWith("Tianji-", StringComparison.OrdinalIgnoreCase)).ToList();
		if (list2.Count == 1)
		{
			return list2[0];
		}
		throw new AutoUpdateException("NO_SELF_UPDATE_FILE", "更新清单里有 " + list.Count + " 个 exe，无法确定自更新文件（期望 " + CS_0024_003C_003E8__locals3.HZ50VYWPpmu + "）");
	}

	private static void miWyZlqGwGi(MimiManifestFile P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0.Url))
		{
			if (P_0.Size <= 0)
			{
				throw new AutoUpdateException("BAD_MANIFEST", "清单里的 exe 大小为 0：" + P_0.Path);
			}
			if (!IsSha256(P_0.Sha256))
			{
				throw new AutoUpdateException("BAD_MANIFEST", "清单里的 exe SHA-256 不合法：" + P_0.Path);
			}
			return;
		}
		throw new AutoUpdateException("BAD_MANIFEST", "清单里的 exe 没有下载地址：" + P_0.Path);
	}

	[AsyncStateMachine(typeof(DownloadAsyncStateMachine))]
	public static Task<AutoUpdatePackage> DownloadAsync(AutoUpdatePackage package, IProgress<AutoUpdateProgress>? progress = null, CancellationToken ct = default(CancellationToken))
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Task.FromException<AutoUpdatePackage>(new AutoUpdateException("OPERATOR_SERVICES_DISABLED", "本地测试模式：运营方联网服务已关闭"));
		}
		DownloadAsyncStateMachine stateMachine = default(DownloadAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<AutoUpdatePackage>.Create();
		stateMachine.package = package;
		stateMachine.progress = progress;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool d3VyZIlrXM3(Exception P_0)
	{
		bool result;
		if (!(P_0 is AutoUpdateException { Reason: var reason }))
		{
			if (!(P_0 is MimiUpdateException { Reason: var reason2 }))
			{
				if (!(P_0 is HttpRequestException))
				{
					if (!(P_0 is IOException))
					{
						if (!(P_0 is TaskCanceledException))
						{
							if (!(P_0 is SocketException))
							{
								goto IL_0182;
							}
							result = true;
						}
						else
						{
							result = true;
						}
					}
					else
					{
						result = true;
					}
				}
				else
				{
					result = true;
				}
			}
			else
			{
				switch (reason2)
				{
				case "HASH_MISMATCH":
				case "BAD_SIGNATURE":
				case "INVALID_PATH":
					result = false;
					break;
				default:
					{
						switch (reason2)
						{
						case "NO_MANIFEST":
						case "CLIENT_UPGRADE_REQUIRED":
						case "DISABLED":
							break;
						default:
							goto IL_00f5;
						}
						goto case "HASH_MISMATCH";
					}
					IL_00f5:
					result = true;
					break;
				}
			}
		}
		else
		{
			if (!(reason == "HASH_MISMATCH"))
			{
				string text = null;
				if (!(text == "BAD_MANIFEST") && !(text == "DISABLED"))
				{
					goto IL_0182;
				}
			}
			result = false;
		}
		goto IL_01cf;
		IL_0182:
		result = false;
		goto IL_01cf;
		IL_01cf:
		return result;
	}

	public static bool ApplyAndRestart(AutoUpdatePackage package, out string error)
	{
		return ApplyAndRestart(package, CurrentExePath(), Environment.ProcessId, out error);
	}

	public static bool ApplyAndRestart(AutoUpdatePackage package, string targetExe, int waitForPid, out string error)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			error = "本地测试模式：运营方联网服务已关闭";
			return false;
		}
		error = "";
		try
		{
			if (!string.IsNullOrWhiteSpace(package.Path) && File.Exists(package.Path))
			{
				string text = ((!string.IsNullOrWhiteSpace(targetExe)) ? targetExe : CurrentExePath());
				string targetExe2 = text;
				string text2 = BuildApplyArguments(package.Path, targetExe2, waitForPid, package.Sha256, package.DownloadUrl);
				if (Process.Start(new ProcessStartInfo
				{
					FileName = package.Path,
					Arguments = text2,
					UseShellExecute = false,
					WorkingDirectory = (Path.GetDirectoryName(package.Path) ?? TempRoot)
				}) != null)
				{
					bqDyZhIWMgP("updater started: " + package.Path + " " + text2);
					return true;
				}
				error = "无法启动更新进程";
				return false;
			}
			error = "下载文件不存在：" + package.Path;
			return false;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			bqDyZhIWMgP("updater start failed: " + ex);
			return false;
		}
	}

	public static string BuildApplyArguments(string newFile, string targetExe, int pid, string sha256, string downloadUrl)
	{
		StringBuilder stringBuilder = new StringBuilder("--apply-update ");
		stringBuilder.Append(Quote(Path.GetFullPath(newFile))).Append(' ');
		stringBuilder.Append(Quote(Path.GetFullPath(targetExe))).Append(' ');
		stringBuilder.Append(pid.ToString(CultureInfo.InvariantCulture));
		if (IsSha256(sha256))
		{
			stringBuilder.Append(' ').Append(sha256.ToLowerInvariant());
		}
		if (!string.IsNullOrWhiteSpace(downloadUrl))
		{
			stringBuilder.Append(' ').Append(Quote(downloadUrl));
		}
		return stringBuilder.ToString();
	}

	public static int ApplyFromCommandLine(string[] args, Action<string>? notify)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			notify?.Invoke("本地测试模式：运营方联网服务已关闭");
			return 1;
		}
		try
		{
			AutoUpdateApplyArguments autoUpdateApplyArguments = AutoUpdateApplyArguments.TryParse(args);
			if ((object)autoUpdateApplyArguments == null)
			{
				bqDyZhIWMgP("apply rejected: bad arguments: " + string.Join(" ", args));
				RqmyZZ8kyQV(notify, "自动更新失败，请手动下载：" + FallbackManualUrl());
				return 2;
			}
			return ECvyZW0rrXu(autoUpdateApplyArguments, notify);
		}
		catch (Exception ex)
		{
			bqDyZhIWMgP("apply crashed: " + ex);
			RqmyZZ8kyQV(notify, "自动更新失败，请手动下载：" + FallbackManualUrl() + "\n\n" + ex.Message);
			return 1;
		}
	}

	private static int ECvyZW0rrXu(AutoUpdateApplyArguments P_0, Action<string>? notify)
	{
		string fullPath = Path.GetFullPath(P_0.NewFile);
		string fullPath2 = Path.GetFullPath(P_0.Target);
		string p_ = ((P_0.DownloadUrl.Length > 0) ? P_0.DownloadUrl : FallbackManualUrl());
		string[] array = new string[8] { "apply start: new=", fullPath, " target=", fullPath2, " pid=", null, null, null };
		int result = P_0.Pid;
		array[5] = result.ToString();
		array[6] = " legacy=";
		bool flag = P_0.Legacy;
		array[7] = flag.ToString();
		bqDyZhIWMgP(string.Concat(array));
		if (!File.Exists(fullPath) || !File.Exists(fullPath2))
		{
			string text = ((!File.Exists(fullPath)) ? ("新文件不存在：" + fullPath) : ("目标程序不存在：" + fullPath2));
			bqDyZhIWMgP(text);
			return p2hyZvEgvME(notify, p_, text, null, fullPath2, 4);
		}
		if (string.Equals(fullPath, fullPath2, StringComparison.OrdinalIgnoreCase))
		{
			bqDyZhIWMgP("apply rejected: new file equals target");
			return p2hyZvEgvME(notify, p_, "更新文件与目标程序是同一个文件", null, fullPath2, 4);
		}
		long length = new FileInfo(fullPath).Length;
		string text2 = MimiUpdateClient.Sha256File(fullPath);
		if (P_0.Sha256.Length > 0 && !string.Equals(text2, P_0.Sha256, StringComparison.OrdinalIgnoreCase))
		{
			bqDyZhIWMgP("apply rejected: payload sha mismatch: " + text2 + " != " + P_0.Sha256);
			return p2hyZvEgvME(notify, p_, "下载的更新文件校验失败（SHA-256 不符）", null, fullPath2, 4);
		}
		if (!LooksLikeExecutable(fullPath))
		{
			bqDyZhIWMgP("apply rejected: payload is not a valid PE: " + fullPath);
			return p2hyZvEgvME(notify, p_, "下载的更新文件不是有效的 Windows 程序（PE 头不完整）", null, fullPath2, 4);
		}
		if (P_0.Pid > 0)
		{
			try
			{
				using Process process = Process.GetProcessById(P_0.Pid);
				if (!process.WaitForExit(60000))
				{
					result = P_0.Pid;
					bqDyZhIWMgP("apply aborted: old process " + result + " still running");
					result = 60;
					result = p2hyZvEgvME(notify, p_, "旧程序没有在 " + result + " 秒内退出，本次不替换", null, fullPath2, 3);
					goto IL_066c;
				}
			}
			catch (ArgumentException)
			{
			}
		}
		string directoryName = Path.GetDirectoryName(fullPath2);
		string text3 = Path.Combine(directoryName, "." + Path.GetFileName(fullPath2) + ".new-" + Environment.ProcessId.ToString(CultureInfo.InvariantCulture));
		if (T0nyZqiKODQ(fullPath, text3, length, text2, out var P_1))
		{
			string text4;
			try
			{
				text4 = NextBackupPath(fullPath2);
				File.Copy(fullPath2, text4, overwrite: false);
				if (new FileInfo(text4).Length != new FileInfo(fullPath2).Length)
				{
					throw new IOException("备份大小不一致");
				}
				bqDyZhIWMgP("backup ok: " + text4);
			}
			catch (Exception ex2)
			{
				c75yZCcP5TM(text3);
				bqDyZhIWMgP("apply aborted at backup: " + ex2);
				result = p2hyZvEgvME(notify, p_, "无法备份旧程序，本次不替换：" + ex2.Message, null, fullPath2, 6);
				goto IL_066c;
			}
			bool flag2 = false;
			int num = 0;
			Exception obj3 = default(Exception);
			Unsafe.SkipInit<Exception>(out obj3);
			Exception ex3 = null;
			int num3 = 0;
			int result2 = default(int);
			Unsafe.SkipInit<int>(out result2);
			Exception obj4 = default(Exception);
			while (!flag2)
			{
				try
				{
					File.Move(text3, fullPath2, overwrite: true);
					flag2 = true;
				}
				catch (Exception ex4) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					obj4 = ex4;
					return ((Func<bool>)delegate
					{
						obj3 = obj4;
						if (obj3 != null)
						{
							ex3 = obj3;
							while (true)
							{
								IL_0127:
								if (ex3 is IOException)
								{
									num3 = 12;
									while (true)
									{
										switch (num3)
										{
										case 992:
											break;
										default:
											goto end_IL_00b0;
										case 2:
											goto IL_00ec;
										case 12:
											goto IL_0110;
										case 1:
											goto IL_0127;
										case 0:
											goto end_IL_0127;
										}
										continue;
										end_IL_00b0:
										break;
									}
								}
								else if (ex3 is UnauthorizedAccessException)
								{
									goto IL_0110;
								}
								flag = false;
								goto IL_00ec;
								IL_0110:
								flag = true;
								goto IL_00ec;
								IL_00ec:
								result2 = (flag ? 1 : 0);
								goto IL_013e;
								end_IL_0127:
								break;
							}
						}
						result2 = 0;
						goto IL_013e;
						IL_013e:
						return (byte)result2 != 0;
					})();
				}).Invoke())
				{
					if (num + 1 < 20)
					{
						Thread.Sleep(300);
					}
					else
					{
						bqDyZhIWMgP("replace attempt failed: " + ex3.Message);
					}
				}
				num++;
				if (num >= 20)
				{
					break;
				}
			}
			if (flag2)
			{
				try
				{
					string text5 = MimiUpdateClient.Sha256File(fullPath2);
					if (new FileInfo(fullPath2).Length != length || !string.Equals(text5, text2, StringComparison.OrdinalIgnoreCase))
					{
						bqDyZhIWMgP("replace verify failed: " + text5 + " len=" + new FileInfo(fullPath2).Length);
						result = p2hyZvEgvME(notify, p_, "替换后的程序校验失败", text4, fullPath2, 7);
						goto IL_066c;
					}
				}
				catch (Exception ex5)
				{
					bqDyZhIWMgP("replace verify threw: " + ex5);
					result = p2hyZvEgvME(notify, p_, "替换后的程序无法读取：" + ex5.Message, text4, fullPath2, 7);
					goto IL_066c;
				}
				if (!P_0.NoLaunch)
				{
					try
					{
						using (Process.Start(new ProcessStartInfo
						{
							FileName = fullPath2,
							WorkingDirectory = directoryName,
							UseShellExecute = false
						}))
						{
							bqDyZhIWMgP("launch ok: " + fullPath2);
						}
					}
					catch (Exception ex6)
					{
						bqDyZhIWMgP("launch failed: " + ex6);
						result = p2hyZvEgvME(notify, p_, "新版本已替换但启动失败：" + ex6.Message, text4, fullPath2, 8);
						goto IL_066c;
					}
				}
				bqDyZhIWMgP("apply success: " + fullPath2 + " backup=" + text4);
				return 0;
			}
			c75yZCcP5TM(text3);
			bqDyZhIWMgP("apply aborted at replace: target unchanged, backup=" + text4);
			return AnVyZBy21dE(notify, p_, "无法替换程序文件（可能被杀毒软件或其它进程占用），旧版本没有改动", text4, 5);
		}
		c75yZCcP5TM(text3);
		bqDyZhIWMgP("apply aborted at staging: " + P_1);
		return p2hyZvEgvME(notify, p_, "无法写入程序目录（可能权限不足或被杀毒软件拦截）：" + P_1, null, fullPath2, 5);
		IL_066c:
		return result;
	}

	private static bool T0nyZqiKODQ(string P_0, string P_1, long P_2, string P_3, out string P_4)
	{
		P_4 = "";
		for (int i = 0; i < 5; i++)
		{
			try
			{
				File.Copy(P_0, P_1, overwrite: true);
				if (new FileInfo(P_1).Length == P_2 && string.Equals(MimiUpdateClient.Sha256File(P_1), P_3, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				P_4 = "写入后的文件校验不一致";
			}
			catch (Exception ex)
			{
				P_4 = ex.Message;
			}
			Thread.Sleep(300);
		}
		return false;
	}

	private static int p2hyZvEgvME(Action<string>? notify, string P_1, string P_2, string? backup, string P_4, int P_5)
	{
		bool flag = backup == null || pAyyZjVmEvh(backup, P_4);
		string text = "自动更新失败，请手动下载：" + P_1 + "\n\n" + P_2;
		if (backup != null)
		{
			text += (flag ? "\n\n旧版本已还原。" : ("\n\n旧版本备份在：" + backup + "\n请手动用它覆盖。"));
		}
		bqDyZhIWMgP(text.Replace("\n", " | "));
		RqmyZZ8kyQV(notify, text);
		if (!flag)
		{
			return 7;
		}
		return P_5;
	}

	private static int AnVyZBy21dE(Action<string>? notify, string P_1, string P_2, string? backup, int P_4)
	{
		string text = "自动更新失败，请手动下载：" + P_1 + "\n\n" + P_2;
		if (backup != null)
		{
			text = text + "\n\n旧版本备份在：" + backup;
		}
		bqDyZhIWMgP(text.Replace("\n", " | "));
		RqmyZZ8kyQV(notify, text);
		return P_4;
	}

	internal static bool pAyyZjVmEvh(string P_0, string P_1)
	{
		bool flag = false;
		Exception ex2 = default(Exception);
		for (int i = 0; i < 20; i++)
		{
			try
			{
				File.Copy(P_0, P_1, overwrite: true);
				bqDyZhIWMgP("restored backup: " + P_0);
				return true;
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				ex2 = ex;
				return ((Func<bool>)delegate
				{
					if (!(ex2 is IOException) && !(ex2 is UnauthorizedAccessException))
					{
						flag = false;
					}
					else
					{
						flag = true;
					}
					return flag;
				})();
			}).Invoke())
			{
				Thread.Sleep(300);
			}
			catch (Exception ex3)
			{
				bqDyZhIWMgP("restore failed: " + ex3);
				return false;
			}
		}
		bqDyZhIWMgP("restore failed: retries exhausted");
		return false;
	}

	private static void RqmyZZ8kyQV(Action<string>? notify, string P_1)
	{
		try
		{
			notify?.Invoke(P_1);
		}
		catch
		{
		}
	}

	public static string CurrentExePath()
	{
		string processPath = Environment.ProcessPath;
		if (string.IsNullOrWhiteSpace(processPath))
		{
			try
			{
				return Process.GetCurrentProcess().MainModule?.FileName ?? "";
			}
			catch
			{
				return "";
			}
		}
		return processPath;
	}

	public static string NextBackupPath(string target)
	{
		return NextBackupPath(target, DateTime.Now);
	}

	public static string NextBackupPath(string target, DateTime stamp)
	{
		string text = target + ".bak-" + stamp.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
		string text2 = text;
		int num = 1;
		while (File.Exists(text2) && num < 100)
		{
			text2 = text + "-" + num.ToString(CultureInfo.InvariantCulture);
			num++;
		}
		return text2;
	}

	public static string BackupPath(string target, DateTime stamp)
	{
		return target + ".bak-" + stamp.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
	}

	public static bool LooksLikeExecutable(string path)
	{
		try
		{
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			if (fileStream.Length < 68)
			{
				return false;
			}
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			if (binaryReader.ReadUInt16() != 23117)
			{
				return false;
			}
			fileStream.Position = 60L;
			int num = binaryReader.ReadInt32();
			if (num < 64 || num > fileStream.Length - 26)
			{
				return false;
			}
			fileStream.Position = num;
			if (binaryReader.ReadUInt32() != 17744)
			{
				return false;
			}
			fileStream.Position = num + 24;
			ushort num2 = binaryReader.ReadUInt16();
			if (num2 != 267 && num2 != 523)
			{
				return false;
			}
			if (num + 24 + 70 > fileStream.Length)
			{
				return false;
			}
			fileStream.Position = num + 24 + 68;
			ushort num3 = binaryReader.ReadUInt16();
			return (uint)(num3 - 2) <= 1u;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsNewer(string remote, string local)
	{
		Version version = g1dyZUqLnvU(remote);
		Version version2 = g1dyZUqLnvU(local);
		if ((object)version != null && (object)version2 != null)
		{
			return version > version2;
		}
		return false;
	}

	private static Version? g1dyZUqLnvU(string P_0)
	{
		string text = (P_0 ?? "").Trim();
		if (text.StartsWith("v", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text;
			text = text2.Substring(1, text2.Length - 1);
		}
		int num = text.IndexOfAny(new char[2] { '-', '+' });
		if (num > 0)
		{
			text = text.Substring(0, num);
		}
		if (!Version.TryParse(text, out Version result))
		{
			return null;
		}
		return result;
	}

	public static bool IsSha256(string value)
	{
		if (value != null && value.Length == 64)
		{
			return value.All(Uri.IsHexDigit);
		}
		return false;
	}

	private static string J5ZyZmMAyw6()
	{
		return (MimiServerConfig.UpdateBaseUrl ?? MimiServerConfig.LicenseBaseUrl ?? "").TrimEnd('/');
	}

	public static string FallbackManualUrl()
	{
		string text = J5ZyZmMAyw6();
		if (text.Length != 0)
		{
			return text + "/api/update/latest?channel=stable";
		}
		return "（未配置更新地址）";
	}

	private static string MnxyZteQyV8(string P_0)
	{
		string fileName = Path.GetFileName(P_0.Replace('/', Path.DirectorySeparatorChar));
		bool flag = string.IsNullOrWhiteSpace(fileName);
		if (!flag)
		{
			bool flag2 = ((fileName == "." || fileName == "..") ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			throw new AutoUpdateException("INVALID_PATH", "清单里的文件名不合法：" + P_0);
		}
		return fileName;
	}

	private static string LUiyZwayK0Y(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		foreach (char c in P_0)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			bool flag = char.IsLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag = flag2;
			}
			stringBuilder2.Append(flag ? c : '_');
		}
		string text = stringBuilder.ToString().Trim('.');
		if (text.Length != 0)
		{
			return text;
		}
		return "unknown";
	}

	private static void c75yZCcP5TM(string P_0)
	{
		try
		{
			if (File.Exists(P_0))
			{
				File.Delete(P_0);
			}
		}
		catch
		{
		}
	}

	public static string Quote(string value)
	{
		if (value.Length > 0 && value.IndexOfAny(new char[3] { ' ', '\t', '"' }) < 0)
		{
			return value;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length + 2);
		stringBuilder.Append('"');
		for (int i = 0; i < value.Length; i++)
		{
			int num = 0;
			while (i < value.Length && value[i] == '\\')
			{
				i++;
				num++;
			}
			if (i == value.Length)
			{
				stringBuilder.Append('\\', num * 2);
				break;
			}
			if (value[i] == '"')
			{
				stringBuilder.Append('\\', num * 2 + 1).Append('"');
				continue;
			}
			if (num > 0)
			{
				stringBuilder.Append('\\', num);
			}
			stringBuilder.Append(value[i]);
		}
		stringBuilder.Append('"');
		return stringBuilder.ToString();
	}

	private static void bqDyZhIWMgP(string P_0)
	{
		try
		{
			Directory.CreateDirectory(TempRoot);
			File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + " " + P_0 + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	static AutoUpdate()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
