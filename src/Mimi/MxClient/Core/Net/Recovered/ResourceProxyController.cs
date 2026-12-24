using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Resources;
using MxClient.Startup;

namespace MxClient.Core.Net.Recovered;

internal static class ResourceProxyController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DisableAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ResourceResetResult> _003C_003Et__builder;

		public bool? compatibility;

		public bool allowElevation;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private bool _003Csaved_003E5__2;

		private ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ResourceResetResult result;
			try
			{
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00ac;
					}
					awaiter = HuogKc2nd7W.WaitAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				goto IL_00ac;
				IL_00ac:
				try
				{
					ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0239;
					}
					if (!compatibility.HasValue || compatibility != true)
					{
						ApplicationStartup.GetConfig().MorphStrictMode = false;
					}
					if (!compatibility.HasValue || ((compatibility == true) ? true : false))
					{
						ApplicationStartup.GetConfig().OfflineMode = false;
					}
					_003Csaved_003E5__2 = ApplicationStartup.GetConfig().TrySave();
					MitmProxy.StopAllOwned(compatibility);
					if ((!compatibility.HasValue || compatibility != true) ? true : false)
					{
						k9ugKxb02t0 = null;
					}
					if (MitmProxy.OwnedRunningCount() <= 0)
					{
						awaiter2 = HostsPatch.RemoveWithElevationAsync(allowElevation).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0239;
					}
					result = new ResourceResetResult(_003Csaved_003E5__2, _003Csaved_003E5__2 ? "已停止所选通道；另一拦截通道仍启用，hosts暂时保留。" : "代理状态已改变，但关闭配置保存失败，请重试。");
					goto end_IL_00ac;
					IL_0239:
					HostsOperationResult result2 = awaiter2.GetResult();
					bool flag = _003Csaved_003E5__2 && result2.Success && MitmProxy.OwnedRunningCount() == 0;
					PO4gKGkvvgd(flag ? "" : (((!_003Csaved_003E5__2) ? "关闭配置保存失败；" : "") + result2.Message));
					result = new ResourceResetResult(flag, flag ? "本进程拦截已停止，hosts和DNS已核验。请重新登录验证资源加载。" : OSqgKPlZQyP());
					end_IL_00ac:;
				}
				catch (Exception ex)
				{
					PO4gKGkvvgd(ex.Message);
					result = new ResourceResetResult(P_0: false, ex.Message);
				}
				finally
				{
					if (num < 0)
					{
						HuogKc2nd7W.Release();
					}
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

		static DisableAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EnsureStartedAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool allowElevation;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private MitmProxy _003Cproxy_003E5__2;

		private ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					if ((uint)(num - 1) <= 1u)
					{
						goto IL_00b8;
					}
					awaiter = HuogKc2nd7W.WaitAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				goto IL_00b8;
				IL_00b8:
				try
				{
					ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0309;
					}
					if (num == 2)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_02b8;
					}
					if (!mIUgKrTnm0x && ApplicationStartup.GetConfig().MorphStrictMode)
					{
						if (nqQgK0qWjOB())
						{
							awaiter2 = HostsPatch.EnsureWithElevationAsync(allowElevation).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0309;
						}
						string text = Path.Combine(AppContext.BaseDirectory, "assets", "mitm", "res.pfx");
						if (File.Exists(text))
						{
							if (Rd5gKHk7QFG(text))
							{
								_003Cproxy_003E5__2 = new MitmProxy();
								if (_003Cproxy_003E5__2.Start(text, "tianji"))
								{
									k9ugKxb02t0 = _003Cproxy_003E5__2;
									awaiter2 = HostsPatch.EnsureWithElevationAsync(allowElevation).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_02b8;
								}
								PO4gKGkvvgd(_003Cproxy_003E5__2.LastError);
								result = false;
							}
							else
							{
								PO4gKGkvvgd("证书未受信任（用户取消了安装）");
								result = false;
							}
						}
						else
						{
							PO4gKGkvvgd("缺少 assets\\mitm\\res.pfx");
							result = false;
						}
					}
					else
					{
						PO4gKGkvvgd("严格模式已关闭或客户端正在退出。");
						result = false;
					}
					goto end_IL_00b8;
					IL_02b8:
					HostsOperationResult result2 = awaiter2.GetResult();
					if (result2.Success)
					{
						PO4gKGkvvgd("");
						result = true;
					}
					else
					{
						_003Cproxy_003E5__2.Dispose();
						k9ugKxb02t0 = null;
						PO4gKGkvvgd(result2.Message);
						result = false;
					}
					goto end_IL_00b8;
					IL_0309:
					HostsOperationResult result3 = awaiter2.GetResult();
					PO4gKGkvvgd(result3.Success ? "" : result3.Message);
					result = result3.Success;
					end_IL_00b8:;
				}
				catch (Exception ex)
				{
					PO4gKGkvvgd(ex.Message);
					result = false;
				}
				finally
				{
					if (num < 0)
					{
						HuogKc2nd7W.Release();
					}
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

		static EnsureStartedAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReleaseForCloseAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ResourceResetResult> _003C_003Et__builder;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ResourceResetResult result2;
			try
			{
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00b6;
					}
					awaiter = HuogKc2nd7W.WaitAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				goto IL_00b6;
				IL_00b6:
				try
				{
					ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter awaiter2;
					if (num != 1)
					{
						mIUgKrTnm0x = true;
						MitmProxy.StopAllOwned();
						k9ugKxb02t0 = null;
						awaiter2 = HostsPatch.RemoveWithElevationAsync(allowElevation: true).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					HostsOperationResult result = awaiter2.GetResult();
					result2 = new ResourceResetResult(result.Success, result.Message);
				}
				catch (Exception ex)
				{
					result2 = new ResourceResetResult(P_0: false, ex.Message);
				}
				finally
				{
					if (num < 0)
					{
						HuogKc2nd7W.Release();
					}
				}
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

		static ReleaseForCloseAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RepairStaleAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<ResourceResetResult> _003C_003Et__builder;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ResourceResetResult result;
			try
			{
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00a9;
					}
					awaiter = HuogKc2nd7W.WaitAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				goto IL_00a9;
				IL_00a9:
				try
				{
					ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_01f3;
					}
					if (!mIUgKrTnm0x && MitmProxy.OwnedRunningCount() <= 0)
					{
						HostsStatus hostsStatus = HostsPatch.Inspect();
						bool listening;
						string error;
						if (!hostsStatus.Known)
						{
							result = new ResourceResetResult(P_0: false, hostsStatus.Error);
						}
						else if (hostsStatus.OwnedLines == 0)
						{
							result = new ResourceResetResult(P_0: true, "");
						}
						else if (HostsPatch.TryReadListener(out listening, out error))
						{
							if (!listening)
							{
								awaiter2 = HostsPatch.RemoveWithElevationAsync(allowElevation: true).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
								goto IL_01f3;
							}
							result = new ResourceResetResult(P_0: true, "检测到其他本机443监听，未擅自修改映射。");
						}
						else
						{
							result = new ResourceResetResult(P_0: false, error);
						}
					}
					else
					{
						result = new ResourceResetResult(P_0: true, "");
					}
					goto end_IL_00a9;
					IL_01f3:
					HostsOperationResult result2 = awaiter2.GetResult();
					result = new ResourceResetResult(result2.Success, result2.Message);
					end_IL_00a9:;
				}
				finally
				{
					if (num < 0)
					{
						HuogKc2nd7W.Release();
					}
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

		static RepairStaleAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct StartCompatibilityAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public MitmProxy proxy;

		public string pfx;

		public string password;

		public bool allowElevation;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00ac;
					}
					awaiter = HuogKc2nd7W.WaitAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				goto IL_00ac;
				IL_00ac:
				try
				{
					ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HostsOperationResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_01b3;
					}
					if (!mIUgKrTnm0x && ApplicationStartup.GetConfig().OfflineMode)
					{
						if (proxy.Running || proxy.Start(pfx, password, 443, compatibility: true))
						{
							awaiter2 = HostsPatch.EnsureWithElevationAsync(allowElevation).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_01b3;
						}
						PO4gKGkvvgd(proxy.LastError);
						result = false;
					}
					else
					{
						PO4gKGkvvgd("兼容模式已关闭或正在退出。");
						result = false;
					}
					goto end_IL_00ac;
					IL_01b3:
					HostsOperationResult result2 = awaiter2.GetResult();
					if (!result2.Success)
					{
						PO4gKGkvvgd(result2.Message);
						proxy.Dispose();
						result = false;
					}
					else
					{
						result = true;
					}
					end_IL_00ac:;
				}
				catch (Exception ex)
				{
					proxy.Dispose();
					PO4gKGkvvgd(ex.Message);
					result = false;
				}
				finally
				{
					if (num < 0)
					{
						HuogKc2nd7W.Release();
					}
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

		static StartCompatibilityAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static MitmProxy? k9ugKxb02t0;

	private static readonly SemaphoreSlim HuogKc2nd7W;

	private static bool mIUgKrTnm0x;

	[CompilerGenerated]
	private static string PPMgK5lR9lH;

	[CompilerGenerated]
	private static string v8PgKLshT6R;

	public static MitmProxy? Pg2gKKmWQPp => k9ugKxb02t0;

	[SpecialName]
	public static bool nqQgK0qWjOB()
	{
		return k9ugKxb02t0?.Running ?? false;
	}

	[SpecialName]
	[CompilerGenerated]
	public static string OSqgKPlZQyP()
	{
		return PPMgK5lR9lH;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void PO4gKGkvvgd(string P_0)
	{
		PPMgK5lR9lH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static string ElSgKotKFAc()
	{
		return v8PgKLshT6R;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void mY7gKMAHv72(string P_0)
	{
		v8PgKLshT6R = P_0;
	}

	public static bool VIBgu20eemg()
	{
		return Hchgu9Ni7y2(P_0: false).GetAwaiter().GetResult();
	}

	[AsyncStateMachine(typeof(EnsureStartedAsyncStateMachine))]
	public static Task<bool> Hchgu9Ni7y2(bool P_0)
	{
		EnsureStartedAsyncStateMachine stateMachine = default(EnsureStartedAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.allowElevation = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void pAlguk56I1k()
	{
		HuogKc2nd7W.Wait();
		try
		{
			MitmProxy.StopAllOwned();
			k9ugKxb02t0 = null;
			PO4gKGkvvgd(HostsPatch.Remove() ? "" : HostsPatch.LastError);
		}
		finally
		{
			HuogKc2nd7W.Release();
		}
	}

	public static bool MIogupBbZtW(MitmProxy P_0, string P_1, string P_2)
	{
		return nkugusRUDIG(P_0, P_1, P_2, P_3: false).GetAwaiter().GetResult();
	}

	[AsyncStateMachine(typeof(StartCompatibilityAsyncStateMachine))]
	public static Task<bool> nkugusRUDIG(MitmProxy P_0, string P_1, string P_2, bool P_3)
	{
		StartCompatibilityAsyncStateMachine stateMachine = default(StartCompatibilityAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.proxy = P_0;
		stateMachine.pfx = P_1;
		stateMachine.password = P_2;
		stateMachine.allowElevation = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ReleaseForCloseAsyncStateMachine))]
	public static Task<ResourceResetResult> N4lguTBcvo8()
	{
		ReleaseForCloseAsyncStateMachine stateMachine = default(ReleaseForCloseAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ResourceResetResult>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void c0xguAE1GKZ()
	{
		HuogKc2nd7W.Wait();
		try
		{
			mIUgKrTnm0x = false;
		}
		finally
		{
			HuogKc2nd7W.Release();
		}
	}

	[AsyncStateMachine(typeof(RepairStaleAsyncStateMachine))]
	public static Task<ResourceResetResult> iOggu1j2EFa()
	{
		RepairStaleAsyncStateMachine stateMachine = default(RepairStaleAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ResourceResetResult>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static Task<ResourceResetResult> IXsgufvgRc1(bool P_0)
	{
		return dBmgKy5ub74(null, P_0);
	}

	public static Task<ResourceResetResult> vTSguzrAO4D(bool P_0)
	{
		return dBmgKy5ub74(false, P_0);
	}

	public static Task<ResourceResetResult> WJAgKb55uSC(bool P_0)
	{
		return dBmgKy5ub74(true, P_0);
	}

	[AsyncStateMachine(typeof(DisableAsyncStateMachine))]
	private static Task<ResourceResetResult> dBmgKy5ub74(bool? P_0, bool P_1)
	{
		DisableAsyncStateMachine stateMachine = default(DisableAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<ResourceResetResult>.Create();
		stateMachine.compatibility = P_0;
		stateMachine.allowElevation = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static int iw6gKgAxwdI(IEnumerable<string> P_0)
	{
		int num = 0;
		foreach (string item in P_0.Distinct<string>(StringComparer.OrdinalIgnoreCase))
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				CacheDeleteResult cacheDeleteResult = CacheInjector.TryDelete(item);
				if (cacheDeleteResult.Removed)
				{
					num++;
				}
				else if (!cacheDeleteResult.Success)
				{
					PO4gKGkvvgd(cacheDeleteResult.Error);
				}
			}
		}
		CacheInjector.EndBrowserSession();
		return num;
	}

	public static bool Rd5gKHk7QFG(string P_0)
	{
		using X509Certificate2 x509Certificate = new X509Certificate2(P_0, "tianji");
		mY7gKMAHv72(x509Certificate.Thumbprint);
		StoreLocation[] array = new StoreLocation[2]
		{
			StoreLocation.CurrentUser,
			StoreLocation.LocalMachine
		};
		foreach (StoreLocation storeLocation in array)
		{
			using X509Store x509Store = new X509Store(StoreName.Root, storeLocation);
			try
			{
				x509Store.Open(OpenFlags.ReadOnly);
				if (x509Store.Certificates.Find(X509FindType.FindByThumbprint, x509Certificate.Thumbprint, validOnly: false).Count > 0)
				{
					return true;
				}
			}
			catch
			{
			}
		}
		using X509Store x509Store2 = new X509Store(StoreName.Root, StoreLocation.CurrentUser);
		try
		{
			x509Store2.Open(OpenFlags.ReadWrite);
			x509Store2.Add(x509Certificate);
			return true;
		}
		catch (Exception ex)
		{
			PO4gKGkvvgd("安装证书失败：" + ex.Message);
			return false;
		}
	}

	static ResourceProxyController()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		HuogKc2nd7W = new SemaphoreSlim(1, 1);
		PPMgK5lR9lH = "";
		v8PgKLshT6R = "";
	}
}
