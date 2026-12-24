using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;


namespace MxClient.Core.Resources;

internal static class EquipmentIconCache
{
	[CompilerGenerated]
	private sealed class CallbackScope3_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int j2VKMiOlJbB;

			public AsyncTaskMethodBuilder uAEKMFB7b9h;

			public CallbackScope3_0 nTmKM7msWx3;

			private TaskAwaiter<byte[]> b9PKMnMCEuA;

			private TaskAwaiter Be9KMaxUwjU;

			private void MoveNext()
			{
				int num = j2VKMiOlJbB;
				CallbackScope3_0 _003C_003Ec__DisplayClass3_1 = nTmKM7msWx3;
				try
				{
					try
					{
						TaskAwaiter<byte[]> awaiter;
						TaskAwaiter awaiter2;
						if (num == 0)
						{
							awaiter = b9PKMnMCEuA;
							b9PKMnMCEuA = default(TaskAwaiter<byte[]>);
							num = (j2VKMiOlJbB = -1);
						}
						else
						{
							if (num == 1)
							{
								awaiter2 = Be9KMaxUwjU;
								Be9KMaxUwjU = default(TaskAwaiter);
								num = (j2VKMiOlJbB = -1);
								goto IL_0082;
							}
							Directory.CreateDirectory(hn3YTT9Vfy);
							awaiter = da7YA1TaJR.GetByteArrayAsync("https://res.17roco.qq.com/res/combat/equipments/" + _003C_003Ec__DisplayClass3_1.fxdH98WDXeg + "_" + _003C_003Ec__DisplayClass3_1.Q10H9OuqpeG + ".png").GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (j2VKMiOlJbB = 0);
								b9PKMnMCEuA = awaiter;
								uAEKMFB7b9h.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						byte[] result = awaiter.GetResult();
						awaiter2 = File.WriteAllBytesAsync(_003C_003Ec__DisplayClass3_1.J6BH9DVo8q9, result).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (j2VKMiOlJbB = 1);
							Be9KMaxUwjU = awaiter2;
							uAEKMFB7b9h.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0082;
						IL_0082:
						awaiter2.GetResult();
						UCkY1fBvGP[(_003C_003Ec__DisplayClass3_1.fxdH98WDXeg, _003C_003Ec__DisplayClass3_1.Q10H9OuqpeG)] = _003C_003Ec__DisplayClass3_1.J6BH9DVo8q9;
						_003C_003Ec__DisplayClass3_1.eccH9J2LIVQ();
					}
					catch
					{
					}
				}
				catch (Exception exception)
				{
					j2VKMiOlJbB = -2;
					uAEKMFB7b9h.SetException(exception);
					return;
				}
				j2VKMiOlJbB = -2;
				uAEKMFB7b9h.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				uAEKMFB7b9h.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public int fxdH98WDXeg;

		public int Q10H9OuqpeG;

		public string J6BH9DVo8q9;

		public Action eccH9J2LIVQ;

		public CallbackScope3_0()
		{
		}

		static CallbackScope3_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly string hn3YTT9Vfy;

	private static readonly HttpClient da7YA1TaJR;

	private static readonly Dictionary<(int, int), string?> UCkY1fBvGP;

	public static string? VGOYscHjhT(uint P_0, int P_1, Action P_2)
	{
		CallbackScope3_0 CS_0024_003C_003E8__locals17 = new CallbackScope3_0();
		CS_0024_003C_003E8__locals17.eccH9J2LIVQ = P_2;
		CS_0024_003C_003E8__locals17.fxdH98WDXeg = EquipText.TypeOf(P_0);
		CS_0024_003C_003E8__locals17.Q10H9OuqpeG = EquipText.IdOf(P_0);
		if (CS_0024_003C_003E8__locals17.Q10H9OuqpeG == 0)
		{
			return null;
		}
		if (UCkY1fBvGP.TryGetValue((CS_0024_003C_003E8__locals17.fxdH98WDXeg, CS_0024_003C_003E8__locals17.Q10H9OuqpeG), out string value))
		{
			return value;
		}
		CS_0024_003C_003E8__locals17.J6BH9DVo8q9 = Path.Combine(hn3YTT9Vfy, CS_0024_003C_003E8__locals17.fxdH98WDXeg + "_" + CS_0024_003C_003E8__locals17.Q10H9OuqpeG + ".png");
		if (File.Exists(CS_0024_003C_003E8__locals17.J6BH9DVo8q9))
		{
			UCkY1fBvGP[(CS_0024_003C_003E8__locals17.fxdH98WDXeg, CS_0024_003C_003E8__locals17.Q10H9OuqpeG)] = CS_0024_003C_003E8__locals17.J6BH9DVo8q9;
			return CS_0024_003C_003E8__locals17.J6BH9DVo8q9;
		}
		UCkY1fBvGP[(CS_0024_003C_003E8__locals17.fxdH98WDXeg, CS_0024_003C_003E8__locals17.Q10H9OuqpeG)] = null;
		Task.Run([AsyncStateMachine(typeof(CallbackScope3_0.AsyncCallbackStateMachine))] () =>
		{
			CallbackScope3_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope3_0.AsyncCallbackStateMachine);
			stateMachine.uAEKMFB7b9h = AsyncTaskMethodBuilder.Create();
			stateMachine.nTmKM7msWx3 = CS_0024_003C_003E8__locals17;
			stateMachine.j2VKMiOlJbB = -1;
			stateMachine.uAEKMFB7b9h.Start(ref stateMachine);
			return stateMachine.uAEKMFB7b9h.Task;
		});
		return null;
	}

	static EquipmentIconCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		hn3YTT9Vfy = Path.Combine(AppConfig.OwnDir, "equips");
		da7YA1TaJR = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(8.0)
		};
		UCkY1fBvGP = new Dictionary<(int, int), string>();
	}
}
