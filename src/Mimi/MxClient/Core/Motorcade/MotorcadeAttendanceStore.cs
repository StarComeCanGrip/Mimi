using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Diag;
using MxClient.Core.Replay;

using MxClient.Core.Replay.Recovered;

namespace MxClient.Core.Motorcade;

internal static class MotorcadeAttendanceStore
{
	internal  struct Totals : IEquatable<Totals>
	{
		[CompilerGenerated]
		private  int AOr0TCiSlYD;

		[CompilerGenerated]
		private  int EFO0ThXDWSL;

		[CompilerGenerated]
		private  int Tr00TXZ6PI3;

		public Totals(int P_0, int P_1, int P_2)
		{
			AOr0TCiSlYD = P_0;
			EFO0ThXDWSL = P_1;
			Tr00TXZ6PI3 = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public int igw0TICiM3t()
		{
			return AOr0TCiSlYD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sTU0TWOxhpM(int P_0)
		{
			AOr0TCiSlYD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int bhp0TvkAivc()
		{
			return EFO0ThXDWSL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mx50TB5tHen(int P_0)
		{
			EFO0ThXDWSL = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int yn80TZT5qi6()
		{
			return Tr00TXZ6PI3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XfS0TUbI177(int P_0)
		{
			Tr00TXZ6PI3 = P_0;
		}

		[SpecialName]
		public int f7r0TtFqv4x()
		{
			return igw0TICiM3t() + bhp0TvkAivc() + yn80TZT5qi6();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Totals");
			stringBuilder.Append(" { ");
			if (Qf40TV1jquU(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Qf40TV1jquU(StringBuilder P_0)
		{
			P_0.Append("Wins = ");
			P_0.Append(igw0TICiM3t().ToString());
			P_0.Append(", Losses = ");
			P_0.Append(bhp0TvkAivc().ToString());
			P_0.Append(", Other = ");
			P_0.Append(yn80TZT5qi6().ToString());
			P_0.Append(", Total = ");
			P_0.Append(f7r0TtFqv4x().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Totals P_0, Totals P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Totals P_0, Totals P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<int>.Default.GetHashCode(AOr0TCiSlYD) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(EFO0ThXDWSL)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Tr00TXZ6PI3);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Totals)
			{
				return Equals((Totals)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Totals P_0)
		{
			if (EqualityComparer<int>.Default.Equals(AOr0TCiSlYD, P_0.AOr0TCiSlYD) && EqualityComparer<int>.Default.Equals(EFO0ThXDWSL, P_0.EFO0ThXDWSL))
			{
				return EqualityComparer<int>.Default.Equals(Tr00TXZ6PI3, P_0.Tr00TXZ6PI3);
			}
			return false;
		}

		[CompilerGenerated]
		public void STI0Tl77Zb3(out int P_0, out int P_1, out int P_2)
		{
			P_0 = igw0TICiM3t();
			P_1 = bhp0TvkAivc();
			P_2 = yn80TZT5qi6();
		}

		static Totals()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[SpecialName]
	private static string CRHgcYeRSw4()
	{
		return Path.Combine(AppConfig.OwnDir, "motorcade", "members");
	}

	[SpecialName]
	public static string rR4gceuFyu8()
	{
		return Path.Combine(AppConfig.OwnDir, "motorcade", "考勤");
	}

	public static Dictionary<uint, string> YpugcLl42Of()
	{
		Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
		if (!Directory.Exists(CRHgcYeRSw4()))
		{
			return dictionary;
		}
		foreach (string item in Directory.EnumerateFiles(CRHgcYeRSw4(), "*.txt"))
		{
			if (!uint.TryParse(Path.GetFileNameWithoutExtension(item), out var result) || result == 0)
			{
				continue;
			}
			try
			{
				using FileStream stream = new FileStream(item, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
				using StreamReader streamReader = new StreamReader(stream);
				dictionary[result] = streamReader.ReadToEnd();
			}
			catch (FileNotFoundException)
			{
			}
		}
		return dictionary;
	}

	public static void PcOgc8iBajT(uint P_0, string? P_1)
	{
		string text = Path.Combine(CRHgcYeRSw4(), $"{P_0}.txt");
		if (P_1 != null)
		{
			Directory.CreateDirectory(CRHgcYeRSw4());
			nM2gcOWBKaR(text, Encoding.UTF8.GetBytes(P_1));
		}
		else if (Directory.Exists(CRHgcYeRSw4()))
		{
			File.Delete(text);
		}
	}

	internal static void nM2gcOWBKaR(string P_0, byte[] P_1)
	{
		string text = P_0 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			File.WriteAllBytes(text, P_1);
			File.Move(text, P_0, overwrite: true);
		}
		finally
		{
			File.Delete(text);
		}
	}

	public static Dictionary<uint, Totals> J2rgcDnYLr4(DateTime P_0, CancellationToken P_1)
	{
		Dictionary<uint, Totals> dictionary = new Dictionary<uint, Totals>();
		bool flag = default(bool);
		Unsafe.SkipInit(out Exception obj2);
		Exception ex = default(Exception);
		int num3 = default(int);
		Unsafe.SkipInit(out int result);
		foreach (string item in ReplayAccountStorage.FilesForDate(BattleRecorder.RootDir, P_0))
		{
			P_1.ThrowIfCancellationRequested();
			try
			{
				ReplayPlan replayPlan = ReplayPlan.Load(item);
				int num = replayPlan.FirstStart();
				if (num < 0)
				{
					continue;
				}
				StartResponse startResponse = CombatCodec.DecodeStartResponse(replayPlan.Steps[num].Body);
				uint id = startResponse.MyInfo.Id;
				if (id == 0 || startResponse.Code.Code != 0 || !RecordPolicy.IsPlayer(startResponse.CombatType, startResponse.RivalInfo.Id))
				{
					continue;
				}
				for (int i = num + 1; i < replayPlan.Steps.Count; i++)
				{
					P_1.ThrowIfCancellationRequested();
					ReplayPlan.Step step = replayPlan.Steps[i];
					if (step.Cmd == 720897)
					{
						break;
					}
					if (step.Cmd != 720900)
					{
						continue;
					}
					CombatResultInfo combatResInfo = CombatCodec.DecodeFightResult(step.Body).CombatResInfo;
					byte finished;
					if (combatResInfo != null)
					{
						finished = combatResInfo.Finished;
						if ((uint)(finished - 1) <= 2u)
						{
							flag = true;
							goto IL_017c;
						}
					}
					flag = false;
					goto IL_017c;
					IL_017c:
					if (!flag)
					{
						continue;
					}
					Totals valueOrDefault = dictionary.GetValueOrDefault(id);
					Dictionary<uint, Totals> dictionary2 = dictionary;
					uint key = id;
					finished = combatResInfo.Finished;
					Totals value;
					if (finished == 1)
					{
						Totals kbi5Ki0T34jqJ4HIIuwp = valueOrDefault;
						kbi5Ki0T34jqJ4HIIuwp.mx50TB5tHen(valueOrDefault.bhp0TvkAivc() + 1);
						value = kbi5Ki0T34jqJ4HIIuwp;
					}
					else if (finished == 2)
					{
						Totals kbi5Ki0T34jqJ4HIIuwp = valueOrDefault;
						kbi5Ki0T34jqJ4HIIuwp.sTU0TWOxhpM(valueOrDefault.igw0TICiM3t() + 1);
						value = kbi5Ki0T34jqJ4HIIuwp;
					}
					else
					{
						Totals kbi5Ki0T34jqJ4HIIuwp = valueOrDefault;
						kbi5Ki0T34jqJ4HIIuwp.XfS0TUbI177(valueOrDefault.yn80TZT5qi6() + 1);
						value = kbi5Ki0T34jqJ4HIIuwp;
					}
					dictionary2[key] = value;
					break;
				}
			}
			catch (System.Exception obj) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				obj2 = obj as Exception;
				if (obj2 == null)
				{
					goto IL_02dd;
				}
				ex = obj2;
				if (!(ex is IOException))
				{
					while (true)
					{
						IL_02be:
						if (ex is UnauthorizedAccessException)
						{
							num3 = 5;
							while (true)
							{
								switch (num3)
								{
								case 996:
									break;
								case 4:
									goto end_IL_0242;
								case 16:
									goto IL_028d;
								case 2:
									goto IL_0298;
								case 5:
								case 6:
									goto end_IL_02be;
								case 0:
									goto IL_02b3;
								case 7:
									goto IL_02be;
								case 8:
									goto IL_02cd;
								default:
									goto IL_02dd;
								case 1:
									goto IL_02e4;
								}
								continue;
								end_IL_0242:
								break;
							}
							goto IL_027e;
						}
						if (ex is JsonException)
						{
							break;
						}
						goto IL_0298;
						IL_027e:
						if (ex is OverflowException)
						{
							break;
						}
						num3 = 16;
						goto IL_028d;
						IL_028d:
						if (ex is CombatDecodeException)
						{
							break;
						}
						goto IL_02cd;
						IL_02cd:
						flag = false;
						goto IL_02e4;
						IL_0298:
						if (ex is FormatException)
						{
							break;
						}
						goto IL_02b3;
						IL_02b3:
						if (ex is ArgumentException)
						{
							break;
						}
						goto IL_027e;
						end_IL_02be:
						break;
					}
				}
				flag = true;
				goto IL_02e4;
				IL_02e9:
				return (byte)result != 0;
				IL_02dd:
				result = 0;
				goto IL_02e9;
				IL_02e4:
				result = (flag ? 1 : 0);
				goto IL_02e9;
			}).Invoke())
			{
			}
		}
		return dictionary;
	}

	public static void ST4gcJjkBXl(string P_0, IEnumerable<string> P_1, IEnumerable<string[]> P_2)
	{
		Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
		Encoding encoding = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Join(",", P_1.Select(cCBgcdLLCMe))).Append("\r\n");
		foreach (string[] item in P_2)
		{
			stringBuilder.Append(string.Join(",", item.Select(cCBgcdLLCMe))).Append("\r\n");
		}
		nM2gcOWBKaR(P_0, encoding.GetBytes(stringBuilder.ToString()));
	}

	private static string cCBgcdLLCMe(string P_0)
	{
		string text = P_0.TrimStart();
		bool flag = text.Length > 0;
		if (!flag)
		{
			goto IL_0052;
		}
		char c = text[0];
		if ((uint)c > 45u)
		{
			if (c != '=' && c != '@')
			{
				goto IL_0097;
			}
		}
		else if (c != '+' && c != '-')
		{
			goto IL_0097;
		}
		bool flag2 = true;
		goto IL_002b;
		IL_0097:
		flag2 = false;
		goto IL_002b;
		IL_002b:
		flag = flag2;
		goto IL_0052;
		IL_0052:
		if (flag || P_0.StartsWith('\t'))
		{
			P_0 = "'" + P_0;
		}
		return "\"" + P_0.Replace("\"", "\"\"") + "\"";
	}

	static MotorcadeAttendanceStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
