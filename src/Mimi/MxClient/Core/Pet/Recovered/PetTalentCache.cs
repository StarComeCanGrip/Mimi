using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Resources;

namespace MxClient.Core.Pet.Recovered;

internal static class PetTalentCache
{
	[CompilerGenerated]
	private sealed class CallbackScope13_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int z3BK864jDx7;

			public AsyncTaskMethodBuilder vLIK8ogJ7k3;

			public CallbackScope13_0 bIVK8MoSpSO;

			private IEnumerator<int> qVhK8SiZ5eq;

			private TaskAwaiter OkEK8x8Bk1B;

			private void MoveNext()
			{
				int num = z3BK864jDx7;
				CallbackScope13_0 callbackScope13_ = bIVK8MoSpSO;
				try
				{
					if ((uint)num > 1u)
					{
						qVhK8SiZ5eq = callbackScope13_.yN407PKJTvI.Distinct().GetEnumerator();
					}
					try
					{
						TaskAwaiter awaiter;
						if (num != 0)
						{
							if (num != 1)
							{
								goto IL_0124;
							}
							awaiter = OkEK8x8Bk1B;
							OkEK8x8Bk1B = default(TaskAwaiter);
							num = (z3BK864jDx7 = -1);
							goto IL_00ac;
						}
						awaiter = OkEK8x8Bk1B;
						OkEK8x8Bk1B = default(TaskAwaiter);
						num = (z3BK864jDx7 = -1);
						goto IL_0137;
						IL_00ac:
						awaiter.GetResult();
						goto IL_0124;
						IL_0124:
						while (qVhK8SiZ5eq.MoveNext())
						{
							int current = qVhK8SiZ5eq.Current;
							if (current <= 0)
							{
								continue;
							}
							awaiter = ktHyYxnlLcB.Request(current, null, out Bitmap _).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (z3BK864jDx7 = 0);
								OkEK8x8Bk1B = awaiter;
								vLIK8ogJ7k3.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0137;
						}
						goto end_IL_0042;
						IL_0137:
						awaiter.GetResult();
						awaiter = Task.Delay(40).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (z3BK864jDx7 = 1);
							OkEK8x8Bk1B = awaiter;
							vLIK8ogJ7k3.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00ac;
						end_IL_0042:;
					}
					finally
					{
						if (num < 0 && qVhK8SiZ5eq != null)
						{
							qVhK8SiZ5eq.Dispose();
						}
					}
					qVhK8SiZ5eq = null;
				}
				catch (Exception exception)
				{
					z3BK864jDx7 = -2;
					vLIK8ogJ7k3.SetException(exception);
					return;
				}
				z3BK864jDx7 = -2;
				vLIK8ogJ7k3.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				vLIK8ogJ7k3.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public IEnumerable<int> yN407PKJTvI;

		static CallbackScope13_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly string eguyYM5XUso;

	private static readonly HttpClient FyVyYSKlIdk;

	private static readonly AsyncBitmapCache ktHyYxnlLcB;

	private static readonly PetSkillCache qovyYcwNmh1;

	static PetTalentCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		eguyYM5XUso = AppConfig.OwnDir;
		FyVyYSKlIdk = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(8.0)
		};
		ktHyYxnlLcB = new AsyncBitmapCache(Path.Combine(eguyYM5XUso, "talents"), (int id) => typeof(PetTalentCache).Assembly.GetManifestResourceStream($"Tianji.Bloodline.talent_{id}.png"), (int id) => FyVyYSKlIdk.GetByteArrayAsync($"https://res.17roco.qq.com/res/talent/{id}_small.png"));
		qovyYcwNmh1 = new PetSkillCache(OqtyYHKbQbD, sNWyYErvXtq);
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			qovyYcwNmh1.Shutdown();
		};
	}

	private static Dictionary<uint, ushort[]> OqtyYHKbQbD()
	{
		string text = AppConfig.OwnPath("pet_talents.json");
		try
		{
			return GiGyY0ZHv5V(File.ReadAllText(text));
		}
		catch (FileNotFoundException)
		{
		}
		catch (DirectoryNotFoundException)
		{
		}
		string text2;
		try
		{
			text2 = File.ReadAllText(Path.Combine(AppConfig.Dir, "pet_talents.json"));
		}
		catch (FileNotFoundException)
		{
			return new Dictionary<uint, ushort[]>();
		}
		catch (DirectoryNotFoundException)
		{
			return new Dictionary<uint, ushort[]>();
		}
		Dictionary<uint, ushort[]> result = GiGyY0ZHv5V(text2);
		PetSkillCacheLoader.gQnyo9KEkXI(text, text2, P_2: false);
		return result;
	}

	private static Dictionary<uint, ushort[]> GiGyY0ZHv5V(string P_0)
	{
		return (JsonSerializer.Deserialize<Dictionary<uint, ushort>>(P_0) ?? throw new InvalidDataException("血脉缓存内容为空，保留文件等待恢复。")).Where((KeyValuePair<uint, ushort> entry) => TalentPolicy.Ch5HOYAwHnn(entry.Value)).ToDictionary((KeyValuePair<uint, ushort> entry) => entry.Key, (KeyValuePair<uint, ushort> entry) => new ushort[1] { entry.Value });
	}

	private static void sNWyYErvXtq(IReadOnlyDictionary<uint, ushort[]> P_0)
	{
		Dictionary<uint, ushort> value = P_0.ToDictionary((KeyValuePair<uint, ushort[]> entry) => entry.Key, (KeyValuePair<uint, ushort[]> entry) => entry.Value[0]);
		PetSkillCacheLoader.gQnyo9KEkXI(AppConfig.OwnPath("pet_talents.json"), JsonSerializer.Serialize(value), P_2: true);
	}

	public static Task<bool> MFryYuEhXHO(CancellationToken P_0)
	{
		return qovyYcwNmh1.EnsureLoadedAsync(P_0);
	}

	public static void H5CyYKK2U2A(uint P_0, ushort P_1)
	{
		if (TalentPolicy.Ch5HOYAwHnn(P_1))
		{
			qovyYcwNmh1.FrJHBPsTZ6f(P_0, P_1);
		}
	}

	public static ushort RnKyYPsUKwu(uint P_0)
	{
		ushort num = qovyYcwNmh1.UABHB6BrNKG(P_0);
		if (num <= 0)
		{
			return TalentCatalog.Known(P_0);
		}
		return num;
	}

	public static IReadOnlyList<ushort> zb7yYG2I6WR(uint P_0)
	{
		ushort num = qovyYcwNmh1.UABHB6BrNKG(P_0);
		if (num <= 0)
		{
			return TalentCatalog.Candidates(P_0);
		}
		return new ushort[1] { num };
	}

	public static void Pw9yY6XEYyI(IEnumerable<int> P_0)
	{
		CallbackScope13_0 obj = new CallbackScope13_0();
		obj.yN407PKJTvI = P_0;
		Task.Run([AsyncStateMachine(typeof(CallbackScope13_0.AsyncCallbackStateMachine))] () =>
		{
			CallbackScope13_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope13_0.AsyncCallbackStateMachine);
			stateMachine.vLIK8ogJ7k3 = AsyncTaskMethodBuilder.Create();
			stateMachine.bIVK8MoSpSO = obj;
			stateMachine.z3BK864jDx7 = -1;
			stateMachine.vLIK8ogJ7k3.Start(ref stateMachine);
			return stateMachine.vLIK8ogJ7k3.Task;
		});
	}

	public static Bitmap? nfEyYoQn068(int P_0, Action P_1)
	{
		if (P_0 <= 0)
		{
			return null;
		}
		ktHyYxnlLcB.Request(P_0, P_1, out Bitmap image);
		return image;
	}
}
