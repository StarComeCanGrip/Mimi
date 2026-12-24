using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Behavior;


namespace MxClient.Core.Pet.Recovered;

internal static class PetSkillCacheLoader
{
	private static readonly PetSkillCache ugyyokQCjhM;

	static PetSkillCacheLoader()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		ugyyokQCjhM = new PetSkillCache(nqEyoQNTTpF, EXCyo2EBI7b);
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			ugyyokQCjhM.Shutdown();
		};
	}

	public static void dyuyowUZ23T()
	{
		ugyyokQCjhM.Warm();
	}

	public static Task<bool> FYIyoCQkkq2(CancellationToken P_0 = default(CancellationToken))
	{
		return ugyyokQCjhM.EnsureLoadedAsync(P_0);
	}

	public static bool cmCyoh7tS50(int P_0 = 200)
	{
		return ugyyokQCjhM.Shutdown(P_0);
	}

	public static void y0uyoXIgdBn(uint P_0, ushort[] P_1)
	{
		ugyyokQCjhM.Learn(P_0, P_1);
	}

	public static ushort[] DOayoR5H2tP(uint P_0)
	{
		return ugyyokQCjhM.Known(P_0);
	}

	private static Dictionary<uint, ushort[]> nqEyoQNTTpF()
	{
		string text = AppConfig.OwnPath("pet_skills.json");
		try
		{
			return GwByoNyNNi5(File.ReadAllText(text));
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
			text2 = File.ReadAllText(Path.Combine(AppConfig.Dir, "pet_skills.json"));
		}
		catch (FileNotFoundException)
		{
			return new Dictionary<uint, ushort[]>();
		}
		catch (DirectoryNotFoundException)
		{
			return new Dictionary<uint, ushort[]>();
		}
		Dictionary<uint, ushort[]> result = GwByoNyNNi5(text2);
		gQnyo9KEkXI(text, text2, false);
		return result;
	}

	private static Dictionary<uint, ushort[]> GwByoNyNNi5(string P_0)
	{
		return JsonSerializer.Deserialize<Dictionary<uint, ushort[]>>(P_0) ?? throw new InvalidDataException("技能缓存内容为空，保留文件等待恢复。");
	}

	private static void EXCyo2EBI7b(IReadOnlyDictionary<uint, ushort[]> P_0)
	{
		gQnyo9KEkXI(AppConfig.OwnPath("pet_skills.json"), JsonSerializer.Serialize(P_0), true);
	}

	internal static void gQnyo9KEkXI(string P_0, string P_1, bool P_2)
	{
		string? directoryName = Path.GetDirectoryName(P_0);
		Directory.CreateDirectory(directoryName);
		string text = Path.Combine(directoryName, $".{Path.GetFileNameWithoutExtension(P_0)}.{Environment.ProcessId}.{Guid.NewGuid():N}.tmp");
		try
		{
			using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				using StreamWriter streamWriter = new StreamWriter(fileStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 1024, leaveOpen: true);
				streamWriter.Write(P_1);
				streamWriter.Flush();
				fileStream.Flush(flushToDisk: true);
			}
			File.Move(text, P_0, P_2);
		}
		finally
		{
			try
			{
				File.Delete(text);
			}
			catch
			{
			}
		}
	}
}
