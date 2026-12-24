using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Resources;

namespace MxClient.Core.Net;

public static class TheaterCache
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ApplyAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken ct;

		public int mode;

		public ushort sourceScene;

		public int sourceVer;

		private TaskAwaiter _003C_003Eu__1;

		private string _003CnpcPath_003E5__2;

		private string _003CsceneUrl_003E5__3;

		private string _003CnpcUrl_003E5__4;

		private byte[] _003Cscene_003E5__5;

		private bool _003CuseSource_003E5__6;

		private TaskAwaiter<bool> _003C_003Eu__2;

		private string _003Cdir_003E5__7;

		private TaskAwaiter<byte[]?> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result = false;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_090b;
				}
				if ((uint)(num - 1) <= 4u)
				{
					goto IL_0061;
				}
				if (!ExtremeSmoothResourceSession.Y4ZgHde7040())
				{
					awaiter = a6fgGek6NbL.WaitAsync(ct).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_090b;
				}
				result = true;
				goto end_IL_0011;
				IL_090b:
				awaiter.GetResult();
				goto IL_0061;
				IL_0061:
				try
				{
					TaskAwaiter<bool> awaiter3;
					TaskAwaiter<byte[]> awaiter2;
					byte[] array2;
					bool flag;
					int num2;
					bool flag2;
					string text;
					byte[] result2;
					switch (num)
					{
					default:
						if (ExtremeSmoothResourceSession.Y4ZgHde7040())
						{
							result = true;
							break;
						}
						awaiter3 = VerConfig.EnsureAsync(ct).GetAwaiter();
						if (awaiter3.IsCompleted)
						{
							goto IL_012e;
						}
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					case 5:
						awaiter2 = _003C_003Eu__3;
						_003C_003Eu__3 = default(TaskAwaiter<byte[]>);
						num = (_003C_003E1__state = -1);
						goto IL_0384;
					case 3:
						awaiter2 = _003C_003Eu__3;
						_003C_003Eu__3 = default(TaskAwaiter<byte[]>);
						num = (_003C_003E1__state = -1);
						goto IL_024b;
					case 4:
						awaiter2 = _003C_003Eu__3;
						_003C_003Eu__3 = default(TaskAwaiter<byte[]>);
						num = (_003C_003E1__state = -1);
						goto IL_033e;
					case 1:
						awaiter3 = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter<bool>);
						num = (_003C_003E1__state = -1);
						goto IL_012e;
					case 2:
						{
							awaiter2 = _003C_003Eu__3;
							_003C_003Eu__3 = default(TaskAwaiter<byte[]>);
							num = (_003C_003E1__state = -1);
							goto IL_08b9;
						}
						IL_06c1:
						if (!SMVgGdSp0Ld(_003Cscene_003E5__5))
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
							defaultInterpolatedStringHandler.AppendLiteral("scene 不是 SWF，跳过（");
							byte[] array = _003Cscene_003E5__5;
							defaultInterpolatedStringHandler.AppendFormatted((array != null) ? array.Length : 0);
							defaultInterpolatedStringHandler.AppendLiteral("B）");
							j7MgG4PWR2X(defaultInterpolatedStringHandler.ToStringAndClear());
							_003Cscene_003E5__5 = null;
						}
						if (!yXrgGY1kpUr(array2))
						{
							j7MgG4PWR2X($"npc 不是 XML，跳过（{((array2 != null) ? array2.Length : 0)}B）");
							array2 = null;
						}
						flag = _003Cscene_003E5__5 != null && _003Cscene_003E5__5.Length != 0 && CacheInjector.Commit(_003CsceneUrl_003E5__3, _003Cscene_003E5__5, ".swf", "application/x-shockwave-flash");
						num2 = ((_003CuseSource_003E5__6 && array2 != null) ? ((array2.Length != 0) ? (CacheInjector.Commit(_003CnpcUrl_003E5__4, array2, ".xml", "text/xml") ? 1 : 0) : 0) : 0);
						flag2 = (byte)num2 != 0;
						text = $"{mode}|{sourceScene}.{sourceVer}";
						if (text != VWHgGifhdnY || !flag || !flag2)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 7);
							defaultInterpolatedStringHandler.AppendLiteral("mode=");
							defaultInterpolatedStringHandler.AppendFormatted(mode);
							defaultInterpolatedStringHandler.AppendLiteral(" src=");
							defaultInterpolatedStringHandler.AppendFormatted(sourceScene);
							defaultInterpolatedStringHandler.AppendLiteral(".");
							defaultInterpolatedStringHandler.AppendFormatted(sourceVer);
							defaultInterpolatedStringHandler.AppendLiteral(" scene=");
							defaultInterpolatedStringHandler.AppendFormatted(flag);
							defaultInterpolatedStringHandler.AppendLiteral("(");
							byte[] array3 = _003Cscene_003E5__5;
							defaultInterpolatedStringHandler.AppendFormatted((array3 != null) ? array3.Length : 0);
							defaultInterpolatedStringHandler.AppendLiteral("B) npc=");
							defaultInterpolatedStringHandler.AppendFormatted(flag2);
							defaultInterpolatedStringHandler.AppendLiteral("(");
							defaultInterpolatedStringHandler.AppendFormatted((array2 != null) ? array2.Length : 0);
							defaultInterpolatedStringHandler.AppendLiteral("B)");
							j7MgG4PWR2X(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						VWHgGifhdnY = text;
						result = flag;
						break;
						IL_012e:
						if (awaiter3.GetResult())
						{
							string path = $"res/scene/{144}/scene.swf";
							_003CnpcPath_003E5__2 = $"res/scene/{144}/npc.xml";
							_003CsceneUrl_003E5__3 = VerConfig.Url(path);
							_003CnpcUrl_003E5__4 = VerConfig.Url(_003CnpcPath_003E5__2);
							_003Cscene_003E5__5 = null;
							int num3 = mode;
							bool flag3 = (uint)(num3 - 1) <= 1u;
							_003CuseSource_003E5__6 = flag3 && sourceScene != 0 && sourceScene != 144;
							if (!_003CuseSource_003E5__6)
							{
								string path2 = Path.Combine(AppContext.BaseDirectory, "assets", "mitm", "scene144.swf");
								if (!File.Exists(path2))
								{
									goto IL_0353;
								}
								awaiter2 = File.ReadAllBytesAsync(path2, ct).GetAwaiter();
								if (awaiter2.IsCompleted)
								{
									goto IL_033e;
								}
								num = (_003C_003E1__state = 4);
								_003C_003Eu__3 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							string text2 = ((sourceVer > 1) ? $"{sourceScene}.{sourceVer}" : sourceScene.ToString());
							_003Cdir_003E5__7 = text2;
							awaiter2 = NifgGJlNx9p("res/scene/" + _003Cdir_003E5__7 + "/scene.swf", ct).GetAwaiter();
							if (awaiter2.IsCompleted)
							{
								goto IL_08b9;
							}
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						j7MgG4PWR2X("跳过：ver.config 不可用");
						result = false;
						break;
						IL_08b9:
						result2 = awaiter2.GetResult();
						_003Cscene_003E5__5 = result2;
						awaiter2 = NifgGJlNx9p("res/scene/" + _003Cdir_003E5__7 + "/npc.xml", ct).GetAwaiter();
						if (awaiter2.IsCompleted)
						{
							goto IL_024b;
						}
						num = (_003C_003E1__state = 3);
						_003C_003Eu__3 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
						IL_0353:
						awaiter2 = NifgGJlNx9p(_003CnpcPath_003E5__2, ct).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__3 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0384;
						IL_0384:
						array2 = awaiter2.GetResult();
						goto IL_06c1;
						IL_033e:
						result2 = awaiter2.GetResult();
						_003Cscene_003E5__5 = result2;
						goto IL_0353;
						IL_024b:
						array2 = awaiter2.GetResult();
						_003Cdir_003E5__7 = null;
						goto IL_06c1;
					}
				}
				catch (Exception ex)
				{
					j7MgG4PWR2X("apply ex " + ex.Message);
					result = false;
				}
				finally
				{
					if (num < 0)
					{
						a6fgGek6NbL.Release();
					}
				}
				end_IL_0011:;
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

		static ApplyAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct FetchAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public string path;

		public CancellationToken ct;

		private string _003Ckey_003E5__2;

		private TaskAwaiter<byte[]?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			byte[] result;
			try
			{
				TaskAwaiter<byte[]> awaiter;
				if (num != 0)
				{
					_003Ckey_003E5__2 = VerConfig.Url(path);
					Dictionary<string, byte[]> veVgGFowO4T = VeVgGFowO4T;
					bool lockTaken = false;
					try
					{
						Monitor.Enter(veVgGFowO4T, ref lockTaken);
						if (!VeVgGFowO4T.TryGetValue(_003Ckey_003E5__2, out var value))
						{
							goto end_IL_0032;
						}
						result = value;
						goto end_IL_0008;
						end_IL_0032:;
					}
					finally
					{
						if (num < 0 && lockTaken)
						{
							Monitor.Exit(veVgGFowO4T);
						}
					}
					awaiter = VerConfig.GetAsync(path, ct).GetAwaiter();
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
					_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
					num = (_003C_003E1__state = -1);
				}
				byte[] result2 = awaiter.GetResult();
				if (result2 != null && (path.EndsWith(".swf", StringComparison.OrdinalIgnoreCase) ? SMVgGdSp0Ld(result2) : yXrgGY1kpUr(result2)))
				{
					Dictionary<string, byte[]> veVgGFowO4T2 = VeVgGFowO4T;
					bool lockTaken2 = false;
					try
					{
						Monitor.Enter(veVgGFowO4T2, ref lockTaken2);
						VeVgGFowO4T[_003Ckey_003E5__2] = result2;
					}
					finally
					{
						if (num < 0 && lockTaken2)
						{
							Monitor.Exit(veVgGFowO4T2);
						}
					}
				}
				result = result2;
				end_IL_0008:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ckey_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ckey_003E5__2 = null;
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

		static FetchAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const ushort Scene = 144;

	private static readonly SemaphoreSlim a6fgGek6NbL;

	private static string VWHgGifhdnY;

	private static readonly Dictionary<string, byte[]> VeVgGFowO4T;

	[AsyncStateMachine(typeof(FetchAsyncStateMachine))]
	private static Task<byte[]?> NifgGJlNx9p(string P_0, CancellationToken P_1)
	{
		FetchAsyncStateMachine stateMachine = default(FetchAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<byte[]>.Create();
		stateMachine.path = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ApplyAsyncStateMachine))]
	public static Task<bool> ApplyAsync(int mode, ushort sourceScene, int sourceVer, CancellationToken ct = default(CancellationToken))
	{
		ApplyAsyncStateMachine stateMachine = default(ApplyAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.mode = mode;
		stateMachine.sourceScene = sourceScene;
		stateMachine.sourceVer = sourceVer;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool SMVgGdSp0Ld(byte[]? P_0)
	{
		bool flag = P_0 != null && P_0.Length > 8;
		if (flag)
		{
			byte b = P_0[0];
			bool flag2 = ((b == 67 || b == 70 || b == 90) ? true : false);
			flag = flag2;
		}
		if (flag && P_0[1] == 87)
		{
			return P_0[2] == 83;
		}
		return false;
	}

	private static bool yXrgGY1kpUr(byte[]? P_0)
	{
		if (P_0 != null && P_0.Length > 4)
		{
			if (P_0[0] != 60)
			{
				if (P_0[0] == 239 && P_0[1] == 187 && P_0[2] == 191)
				{
					return P_0[3] == 60;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static void j7MgG4PWR2X(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_cache.log"), $"{DateTime.Now:HH:mm:ss.fff} theater: {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	static TheaterCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		a6fgGek6NbL = new SemaphoreSlim(1, 1);
		VWHgGifhdnY = "";
		VeVgGFowO4T = new Dictionary<string, byte[]>();
	}
}
