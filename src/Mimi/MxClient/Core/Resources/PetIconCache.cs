using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core.Resources;

internal static class PetIconCache
{
	[CompilerGenerated]
	private sealed class CallbackScope12_0
	{
		public string g6f0n2SsBpA;

		public bool fPl0n9fnRcO;

		public bool SrI0nktNqcr;

		static CallbackScope12_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ResolveAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string file;

		public bool checkLocalCache;

		public bool skin;

		private string _003Ctemp_003E5__2;

		private string _003Cpath_003E5__3;

		private TaskAwaiter<byte[]> _003C_003Eu__1;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			HashSet<Action> value = null;
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num > 1u)
				{
					_003Ctemp_003E5__2 = null;
				}
				try
				{
					TaskAwaiter<byte[]> awaiter;
					TaskAwaiter awaiter2;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<byte[]>);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						if (num == 1)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(TaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0222;
						}
						_003Cpath_003E5__3 = Path.Combine(WG5yaeFSS0l(), file);
						if (AfGya7pFQCn.ContainsKey(file) || (checkLocalCache && dYZyadWvCmk(_003Cpath_003E5__3)))
						{
							goto IL_023d;
						}
						Directory.CreateDirectory(WG5yaeFSS0l());
						awaiter = ie9yaFHObxo.GetByteArrayAsync("https://res.17roco.qq.com/res/combat/icons/" + Uri.EscapeDataString(file)).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					byte[] result = awaiter.GetResult();
					MemoryStream memoryStream = new MemoryStream(result);
					try
					{
						mblyaYgrVmq(memoryStream);
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)memoryStream)?.Dispose();
						}
					}
					_003Ctemp_003E5__2 = _003Cpath_003E5__3 + "." + Guid.NewGuid().ToString("N") + ".tmp";
					awaiter2 = File.WriteAllBytesAsync(_003Ctemp_003E5__2, result).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0222;
					IL_023d:
					AfGya7pFQCn[file] = _003Cpath_003E5__3;
					_003Cpath_003E5__3 = null;
					goto end_IL_0049;
					IL_0222:
					awaiter2.GetResult();
					File.Move(_003Ctemp_003E5__2, _003Cpath_003E5__3, overwrite: true);
					goto IL_023d;
					end_IL_0049:;
				}
				catch
				{
					if (skin)
					{
						object gTjyanGRZnQ = PetIconCache.gTjyanGRZnQ;
						bool lockTaken = false;
						try
						{
							Monitor.Enter(gTjyanGRZnQ, ref lockTaken);
							LLXya3uXZpw[file] = Environment.TickCount64 + 60000;
						}
						finally
						{
							if (num < 0 && lockTaken)
							{
								Monitor.Exit(gTjyanGRZnQ);
							}
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						if (_003Ctemp_003E5__2 != null)
						{
							try
							{
								File.Delete(_003Ctemp_003E5__2);
							}
							catch
							{
							}
						}
						object gTjyanGRZnQ2 = PetIconCache.gTjyanGRZnQ;
						bool lockTaken2 = false;
						try
						{
							Monitor.Enter(gTjyanGRZnQ2, ref lockTaken2);
							LUCyaaeqpPf.Remove(file, out value);
						}
						finally
						{
							if (num < 0 && lockTaken2)
							{
								Monitor.Exit(gTjyanGRZnQ2);
							}
						}
					}
				}
				if (AfGya7pFQCn.ContainsKey(file) && value != null)
				{
					HashSet<Action>.Enumerator enumerator = value.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Action current = enumerator.Current;
							try
							{
								current();
							}
							catch
							{
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator).Dispose();
						}
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctemp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctemp_003E5__2 = null;
			_003C_003Et__builder.SetResult();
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

		static ResolveAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient ie9yaFHObxo;

	private static readonly ConcurrentDictionary<string, string> AfGya7pFQCn;

	private static readonly object gTjyanGRZnQ;

	private static readonly Dictionary<string, HashSet<Action>> LUCyaaeqpPf;

	private static readonly Dictionary<string, long> LLXya3uXZpw;

	[SpecialName]
	public static string WG5yaeFSS0l()
	{
		return Path.Combine(AppConfig.OwnDir, "icons");
	}

	public static string EZ1yardAM8f(int P_0, string? iconSrc, Action P_2)
	{
		string text = rReyaOdSuda(P_0, iconSrc);
		if (!AfGya7pFQCn.ContainsKey(text))
		{
			CXoyaDmGbCw(text, P_2, P_2: true);
		}
		return text;
	}

	public static string? Ao9ya5kULOO(string P_0)
	{
		if (!AfGya7pFQCn.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	public static string? FinyaLJsUI3(uint P_0, ushort P_1, Action P_2)
	{
		if (P_1 == 0 || P_0 == 0)
		{
			return null;
		}
		string text = FormattableString.Invariant($"{100000 + (long)P_0 * 10L + P_1 - 1}-.png");
		if (!AfGya7pFQCn.ContainsKey(text))
		{
			CXoyaDmGbCw(text, P_2, P_2: true, P_3: true);
		}
		return text;
	}

	public static string? mivya8iJl1c(int P_0, string? P_1, Action onReady, bool P_3 = true)
	{
		try
		{
			string text = rReyaOdSuda(P_0, P_1);
			if (!AfGya7pFQCn.TryGetValue(text, out var value))
			{
				string text2 = Path.Combine(WG5yaeFSS0l(), text);
				lock (gTjyanGRZnQ)
				{
					if (AfGya7pFQCn.TryGetValue(text, out value))
					{
						return value;
					}
					if (LUCyaaeqpPf.TryGetValue(text, out var value2))
					{
						if (P_3)
						{
							value2.Add(onReady);
						}
						return null;
					}
				}
				if (!dYZyadWvCmk(text2))
				{
					if (P_3)
					{
						CXoyaDmGbCw(text, onReady, P_2: false);
					}
					return Ao9ya5kULOO(text);
				}
				return AfGya7pFQCn.GetOrAdd(text, text2);
			}
			return value;
		}
		catch
		{
			return null;
		}
	}

	private static string rReyaOdSuda(int P_0, string? iconSrc)
	{
		string text = (string.IsNullOrWhiteSpace(iconSrc) ? (P_0.ToString("D3") + "-.png") : Path.GetFileName(iconSrc));
		if (!text.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			return text + ".png";
		}
		return text;
	}

	private static void CXoyaDmGbCw(string P_0, Action P_1, bool P_2, bool P_3 = false)
	{
		CallbackScope12_0 CS_0024_003C_003E8__locals12 = new CallbackScope12_0();
		CS_0024_003C_003E8__locals12.g6f0n2SsBpA = P_0;
		CS_0024_003C_003E8__locals12.fPl0n9fnRcO = P_2;
		CS_0024_003C_003E8__locals12.SrI0nktNqcr = P_3;
		lock (gTjyanGRZnQ)
		{
			if (AfGya7pFQCn.ContainsKey(CS_0024_003C_003E8__locals12.g6f0n2SsBpA))
			{
				return;
			}
			if (LUCyaaeqpPf.TryGetValue(CS_0024_003C_003E8__locals12.g6f0n2SsBpA, out var value))
			{
				value.Add(P_1);
				return;
			}
			if (CS_0024_003C_003E8__locals12.SrI0nktNqcr && LLXya3uXZpw.TryGetValue(CS_0024_003C_003E8__locals12.g6f0n2SsBpA, out var value2))
			{
				if (Environment.TickCount64 < value2)
				{
					return;
				}
				LLXya3uXZpw.Remove(CS_0024_003C_003E8__locals12.g6f0n2SsBpA);
			}
			LUCyaaeqpPf.Add(CS_0024_003C_003E8__locals12.g6f0n2SsBpA, new HashSet<Action> { P_1 });
		}
		Task.Run(() => v8fyaJwTi5j(CS_0024_003C_003E8__locals12.g6f0n2SsBpA, CS_0024_003C_003E8__locals12.fPl0n9fnRcO, CS_0024_003C_003E8__locals12.SrI0nktNqcr));
	}

	[AsyncStateMachine(typeof(ResolveAsyncStateMachine))]
	private static Task v8fyaJwTi5j(string P_0, bool P_1, bool P_2)
	{
		ResolveAsyncStateMachine stateMachine = default(ResolveAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.file = P_0;
		stateMachine.checkLocalCache = P_1;
		stateMachine.skin = P_2;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool dYZyadWvCmk(string P_0)
	{
		if (!File.Exists(P_0))
		{
			return false;
		}
		try
		{
			using FileStream p_ = File.OpenRead(P_0);
			mblyaYgrVmq(p_);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void mblyaYgrVmq(Stream P_0)
	{
		using (Image.FromStream(P_0, useEmbeddedColorManagement: false, validateImageData: true))
		{
		}
	}

	public static string? exCya4NDRjb(int P_0, Action P_1)
	{
		return mivya8iJl1c(P_0, null, P_1);
	}

	static PetIconCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		ie9yaFHObxo = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(12.0)
		};
		AfGya7pFQCn = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		gTjyanGRZnQ = new object();
		LUCyaaeqpPf = new Dictionary<string, HashSet<Action>>(StringComparer.OrdinalIgnoreCase);
		LLXya3uXZpw = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
	}
}
