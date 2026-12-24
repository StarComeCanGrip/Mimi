using System;
using System.IO;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.UI.Wallpaper;

internal static class WallpaperBrightnessStore
{
	public static int u8D9oB8rXo(int P_0)
	{
		return Math.Clamp(P_0, 0, 100);
	}

	public static int WDd9Me96Nq(int P_0)
	{
		return (int)Math.Round(255.0 * (double)(100 - u8D9oB8rXo(P_0)) / 100.0);
	}

	public static int DeZ9SWGVdn(string P_0)
	{
		if (!File.Exists(P_0))
		{
			return 100;
		}
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
		if (fileStream.Length > 4096)
		{
			throw new InvalidDataException("背景亮度设置文件过大。");
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(fileStream);
		if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && jsonDocument.RootElement.TryGetProperty("Version", out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var value2) && value2 == 2 && jsonDocument.RootElement.TryGetProperty("Brightness", out var value3) && value3.ValueKind == JsonValueKind.Number)
		{
			if (!value3.TryGetInt32(out var value4))
			{
				return 100;
			}
			return u8D9oB8rXo(value4);
		}
		return 100;
	}

	public static void cSC9xfELpe(string P_0, int P_1)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(P_0)));
		string text = P_0 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			using (FileStream utf8Json = new FileStream(text, FileMode.CreateNew, FileAccess.Write))
			{
				using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(utf8Json);
				utf8JsonWriter.WriteStartObject();
				utf8JsonWriter.WriteNumber("Version", 2);
				utf8JsonWriter.WriteNumber("Brightness", u8D9oB8rXo(P_1));
				utf8JsonWriter.WriteEndObject();
			}
			File.Move(text, P_0, overwrite: true);
		}
		finally
		{
			File.Delete(text);
		}
	}

	static WallpaperBrightnessStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
