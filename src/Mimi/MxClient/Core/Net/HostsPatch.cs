using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Net.Recovered;

namespace MxClient.Core.Net;

public static class HostsPatch
{
	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public ProcessStartInfo tDE0NIJ8DvP;

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ElevateAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HostsOperationResult> _003C_003Et__builder;

		public bool add;

		private Process _003Cchild_003E5__2;

		private ConfiguredTaskAwaitable<Process>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HostsOperationResult result;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<Process>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<Process>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0328;
					}
					if (num == 1)
					{
						goto IL_0170;
					}
					CallbackScope18_0 CS_0024_003C_003E8__locals2 = new CallbackScope18_0();
					string text = Environment.ProcessPath ?? throw new IOException("无法定位当前客户端。");
					if (!Path.GetFileName(text).Equals("dotnet.exe", StringComparison.OrdinalIgnoreCase))
					{
						CS_0024_003C_003E8__locals2.tDE0NIJ8DvP = new ProcessStartInfo
						{
							FileName = text,
							Arguments = (add ? "--tianji-hosts-add " : "--tianji-hosts-remove ") + Environment.ProcessId,
							UseShellExecute = true,
							Verb = "runas",
							WindowStyle = ProcessWindowStyle.Hidden
						};
						awaiter = Task.Run(() => Process.Start(CS_0024_003C_003E8__locals2.tDE0NIJ8DvP)).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0328;
					}
					result = new HostsOperationResult(Success: false, "请从客户端exe运行资源修复。");
					goto end_IL_000b;
					IL_0170:
					try
					{
						ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
						if (num == 1)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0229;
						}
						if (_003Cchild_003E5__2 != null)
						{
							awaiter2 = _003Cchild_003E5__2.WaitForExitAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0229;
						}
						result = new HostsOperationResult(Success: false, "未启动管理员修复进程。");
						goto end_IL_0170;
						IL_0229:
						awaiter2.GetResult();
						if (_003Cchild_003E5__2.ExitCode == 0)
						{
							HostsStatus hostsStatus = Inspect();
							int num2 = ((hostsStatus.Known && hostsStatus.OtherMappings.Length == 0 && ((!add) ? (hostsStatus.OwnedLines == 0) : (hostsStatus.OwnedLines > 0))) ? 1 : 0);
							bool flag = (byte)num2 != 0;
							result = new HostsOperationResult(flag, flag ? "" : "管理员操作后核验未通过，请查看诊断。");
						}
						else
						{
							result = new HostsOperationResult(Success: false, "管理员操作未完成，返回码：" + _003Cchild_003E5__2.ExitCode);
						}
						end_IL_0170:;
					}
					finally
					{
						if (num < 0 && _003Cchild_003E5__2 != null)
						{
							((IDisposable)_003Cchild_003E5__2).Dispose();
						}
					}
					goto end_IL_000b;
					IL_0328:
					Process result2 = awaiter.GetResult();
					_003Cchild_003E5__2 = result2;
					goto IL_0170;
					end_IL_000b:;
				}
				catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
				{
					result = new HostsOperationResult(Success: false, "管理员授权已取消，未报告清理成功。");
				}
				catch (Exception ex2)
				{
					result = new HostsOperationResult(Success: false, "管理员操作失败：" + ex2.Message);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

		static ElevateAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EnsureWithElevationAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HostsOperationResult> _003C_003Et__builder;

		public bool allowElevation;

		private ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HostsOperationResult result;
			try
			{
				ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_00e7;
				}
				HostsMutationResult p_ = FQ8g0vdlDM7(P_0: true);
				if (!CHRg0qvrRGc(p_))
				{
					if (allowElevation && p_.TQRgEbKXWbP())
					{
						awaiter = L8yg0B5oPoe(P_0: true).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00e7;
					}
					result = new HostsOperationResult(Success: false, p_.EkOgEHhOthL());
				}
				else
				{
					result = new HostsOperationResult(Success: true, "");
				}
				goto end_IL_000a;
				IL_00e7:
				result = awaiter.GetResult();
				end_IL_000a:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

		static EnsureWithElevationAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RemoveWithElevationAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HostsOperationResult> _003C_003Et__builder;

		public bool allowElevation;

		private HostsStatus _003Cstate_003E5__2;

		private ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HostsOperationResult result;
			try
			{
				ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_022b;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_0209;
				}
				bool flag = false;
				HostsMutationResult p_ = FQ8g0vdlDM7(P_0: false);
				if (CHRg0qvrRGc(p_))
				{
					goto IL_010a;
				}
				if (allowElevation && p_.TQRgEbKXWbP())
				{
					awaiter = L8yg0B5oPoe(P_0: false).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_022b;
				}
				result = new HostsOperationResult(Success: false, p_.EkOgEHhOthL());
				goto end_IL_0008;
				IL_0209:
				HostsOperationResult result2 = awaiter.GetResult();
				bool flag2;
				if (result2.Success)
				{
					flag2 = true;
					goto IL_0253;
				}
				result = result2;
				goto end_IL_0008;
				IL_010a:
				_003Cstate_003E5__2 = Inspect();
				if (_003Cstate_003E5__2.Known)
				{
					if (_003Cstate_003E5__2.OwnedLines <= 0 && _003Cstate_003E5__2.OtherMappings.Length == 0)
					{
						flag2 = flag || Vupg0jeqJP1();
						if (!(!flag2 & allowElevation))
						{
							goto IL_0253;
						}
						awaiter = L8yg0B5oPoe(P_0: false).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_0209;
						}
						_003C_003E1__state = 1;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					result = new HostsOperationResult(Success: false, "hosts仍有资源站映射，请查看诊断；未知映射未自动删除。");
				}
				else
				{
					result = new HostsOperationResult(Success: false, "无法核验hosts：" + _003Cstate_003E5__2.Error);
				}
				goto end_IL_0008;
				IL_022b:
				HostsOperationResult result3 = awaiter.GetResult();
				if (result3.Success)
				{
					flag = true;
					goto IL_010a;
				}
				result = result3;
				goto end_IL_0008;
				IL_0253:
				string text = (_003Cstate_003E5__2.Missing ? "系统 hosts 文件不存在，无文件映射可清理。" : "已核验 hosts 中无资源站映射。");
				result = (flag2 ? new HostsOperationResult(Success: true, text + "DNS 缓存已刷新。") : new HostsOperationResult(Success: false, "hosts已核验清理，但DNS刷新未完成：" + LastError));
				end_IL_0008:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cstate_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cstate_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

		static RemoveWithElevationAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private static string B0ug0UoQ0iL;

	public static string LastError
	{
		[CompilerGenerated]
		get
		{
			return B0ug0UoQ0iL;
		}
		[CompilerGenerated]
		private set
		{
			B0ug0UoQ0iL = value;
		}
	}

	private static string oX9g0VFNLTZ()
	{
		string directory = null;
		if (OperatingSystem.IsWindows())
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters");
			object obj = registryKey?.GetValue("DataBasePath", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
			object obj2 = ((obj == null) ? null : ((obj as string) ?? throw new IOException("Windows 的 hosts 目录配置格式无效。")));
			directory = (string)obj2;
		}
		return kY8g0lsCBkK(directory, Environment.SystemDirectory, Environment.GetFolderPath(Environment.SpecialFolder.Windows));
	}

	internal static string kY8g0lsCBkK(string? directory, string P_1, string P_2)
	{
		string text = ((directory == null) ? Path.Combine(P_1, "drivers", "etc") : directory.Replace("%SystemRoot%", P_2, StringComparison.OrdinalIgnoreCase).Replace("%windir%", P_2, StringComparison.OrdinalIgnoreCase).Replace("%SystemDrive%", (Path.GetPathRoot(P_2) ?? "").TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase));
		if (Regex.IsMatch(text, "%[^%]+%"))
		{
			throw new IOException("Windows 的 hosts 目录配置含有无法解析的环境变量。");
		}
		if (!Path.IsPathFullyQualified(text))
		{
			throw new IOException("Windows 的 hosts 目录配置不是完整路径。");
		}
		return Path.Combine(text, "hosts");
	}

	private static byte[]? I7Pg0ISMFN6(string P_0)
	{
		try
		{
			return File.ReadAllBytes(P_0);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			return null;
		}
	}

	public static HostsStatus Inspect()
	{
		try
		{
			return cpsg0WG7RCc(oX9g0VFNLTZ());
		}
		catch (Exception ex)
		{
			return new HostsStatus(Readable: false, 0, Array.Empty<string>(), ex.Message, "", Missing: false);
		}
	}

	internal static HostsStatus cpsg0WG7RCc(string P_0)
	{
		try
		{
			byte[] array = I7Pg0ISMFN6(P_0);
			if (array != null)
			{
				HostsFileInspection hostsFileInspection = HostsFilePolicy.Inspect(array);
				return new HostsStatus(Readable: true, hostsFileInspection.OwnedLineCount, hostsFileInspection.OtherMappings, "", P_0, Missing: false);
			}
			return new HostsStatus(Readable: false, 0, Array.Empty<string>(), "", P_0, Missing: true);
		}
		catch (Exception ex)
		{
			return new HostsStatus(Readable: false, 0, Array.Empty<string>(), ex.Message, P_0, Missing: false);
		}
	}

	public static bool Present()
	{
		HostsStatus hostsStatus = Inspect();
		if ((object)hostsStatus != null && hostsStatus.Readable)
		{
			return hostsStatus.OwnedLines > 0;
		}
		return false;
	}

	public static bool Ensure()
	{
		return CHRg0qvrRGc(FQ8g0vdlDM7(P_0: true));
	}

	public static bool TryReadListener(out bool listening, out string error)
	{
		try
		{
			listening = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any((IPEndPoint x) => x.Port == 443 && (IPAddress.IsLoopback(x.Address) || x.Address.Equals(IPAddress.Any) || x.Address.Equals(IPAddress.IPv6Any)));
			error = "";
			return true;
		}
		catch (Exception ex)
		{
			listening = false;
			error = ex.Message;
			return false;
		}
	}

	public static bool HealIfStale(int port = 443)
	{
		HostsStatus hostsStatus = Inspect();
		if (hostsStatus.Readable && hostsStatus.OwnedLines > 0)
		{
			return Remove();
		}
		return false;
	}

	public static bool Remove()
	{
		return CHRg0qvrRGc(FQ8g0vdlDM7(P_0: false));
	}

	private static bool CHRg0qvrRGc(HostsMutationResult P_0)
	{
		LastError = P_0.EkOgEHhOthL();
		return P_0.TJPg01yjmEm();
	}

	private static HostsMutationResult FQ8g0vdlDM7(bool P_0)
	{
		Mutex mutex = null;
		bool flag = false;
		HostsMutationResult result;
		try
		{
			mutex = new Mutex(initiallyOwned: false, "Local\\Tianji.ResourceHosts.Mutation");
			try
			{
				flag = mutex.WaitOne(5000);
			}
			catch (AbandonedMutexException)
			{
				flag = true;
			}
			string text;
			byte[] array;
			byte[] array2;
			if (!flag)
			{
				result = new HostsMutationResult(P_0: false, P_1: false, "hosts正在由另一操作使用，请稍后重试。");
			}
			else
			{
				text = oX9g0VFNLTZ();
				array = I7Pg0ISMFN6(text);
				if (array == null)
				{
					result = (P_0 ? new HostsMutationResult(P_0: false, P_1: false, "系统 hosts 文件不存在，无法启用资源代理：" + text) : new HostsMutationResult(P_0: true, P_1: false, ""));
				}
				else
				{
					array2 = (P_0 ? HostsFilePolicy.EnsureOwned(array) : HostsFilePolicy.RemoveOwned(array));
					if (array != array2)
					{
						if (P_0)
						{
							goto IL_0126;
						}
						if (TryReadListener(out var listening, out var error))
						{
							if (!listening)
							{
								goto IL_0126;
							}
							result = new HostsMutationResult(P_0: false, P_1: false, "本机443仍有程序监听。请正常退出其他辅助/奶龙实例后重试，未修改hosts。");
						}
						else
						{
							result = new HostsMutationResult(P_0: false, P_1: false, "无法确认443监听状态，未修改hosts：" + error);
						}
					}
					else
					{
						result = new HostsMutationResult(P_0: true, P_1: false, "");
					}
				}
			}
			goto end_IL_0007;
			IL_0126:
			string text2 = text + ".tianji-" + Guid.NewGuid().ToString("N") + ".tmp";
			string destinationBackupFileName = text + ".tianji-backup-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N");
			try
			{
				File.WriteAllBytes(text2, array2);
				if (!File.ReadAllBytes(text).SequenceEqual(array))
				{
					throw new IOException("hosts已被其他程序修改，操作停止。");
				}
				File.Replace(text2, text, destinationBackupFileName);
			}
			finally
			{
				try
				{
					File.Delete(text2);
				}
				catch
				{
				}
			}
			if (!File.ReadAllBytes(text).SequenceEqual(array2))
			{
				throw new IOException("hosts写入后的核验未通过。");
			}
			result = new HostsMutationResult(P_0: true, P_1: false, "");
			end_IL_0007:;
		}
		catch (Exception ex2)
		{
			result = new HostsMutationResult(P_0: false, ex2 is UnauthorizedAccessException || (ex2.HResult & 0xFFFF) == 5, ex2.Message);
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
		return result;
	}

	[AsyncStateMachine(typeof(RemoveWithElevationAsyncStateMachine))]
	public static Task<HostsOperationResult> RemoveWithElevationAsync(bool allowElevation)
	{
		RemoveWithElevationAsyncStateMachine stateMachine = default(RemoveWithElevationAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<HostsOperationResult>.Create();
		stateMachine.allowElevation = allowElevation;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(EnsureWithElevationAsyncStateMachine))]
	public static Task<HostsOperationResult> EnsureWithElevationAsync(bool allowElevation)
	{
		EnsureWithElevationAsyncStateMachine stateMachine = default(EnsureWithElevationAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<HostsOperationResult>.Create();
		stateMachine.allowElevation = allowElevation;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ElevateAsyncStateMachine))]
	private static Task<HostsOperationResult> L8yg0B5oPoe(bool P_0)
	{
		ElevateAsyncStateMachine stateMachine = default(ElevateAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<HostsOperationResult>.Create();
		stateMachine.add = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static int RunHelper(bool add, int parentId)
	{
		int result;
		try
		{
			using Process process = Process.GetProcessById(parentId);
			if (!process.HasExited && string.Equals(process.MainModule?.FileName, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase))
			{
				if (add && (!TryReadListener(out var listening, out var _) || !listening))
				{
					result = 5;
				}
				else if (!(add ? Ensure() : Remove()))
				{
					result = 2;
				}
				else
				{
					HostsStatus hostsStatus = Inspect();
					result = ((!hostsStatus.Known || hostsStatus.OtherMappings.Length != 0 || (add ? (hostsStatus.OwnedLines == 0) : ((byte)hostsStatus.OwnedLines != 0))) ? 3 : ((!add && !Vupg0jeqJP1()) ? 6 : 0));
				}
			}
			else
			{
				result = 4;
			}
		}
		catch
		{
			result = 1;
		}
		return result;
	}

	private static bool Vupg0jeqJP1()
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = Path.Combine(Environment.SystemDirectory, "ipconfig.exe"),
				Arguments = "/flushdns",
				UseShellExecute = false,
				CreateNoWindow = true,
				WindowStyle = ProcessWindowStyle.Hidden
			});
			if (process != null && process.WaitForExit(15000) && process.ExitCode == 0)
			{
				return true;
			}
			LastError = "ipconfig未成功完成。";
		}
		catch (Exception ex)
		{
			LastError = ex.Message;
		}
		return false;
	}

	static HostsPatch()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		B0ug0UoQ0iL = "";
	}
}
