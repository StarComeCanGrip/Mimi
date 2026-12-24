using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data.Update;

public sealed class DataManifest
{
	public const int CurrentSchemaVersion = 1;

	public const string FileName = "manifest.json";

	private static readonly JsonSerializerOptions XCog8iI5RxA;

	private static readonly JsonSerializerOptions nmLg8FC4GaI;

	[JsonPropertyName("schemaVersion")]
	public int SchemaVersion { get; set; }

	[JsonPropertyName("sourceVersion")]
	public string SourceVersion { get; set; }

	[JsonPropertyName("sourceSha256")]
	public string SourceSha256 { get; set; }

	[JsonPropertyName("generatedAt")]
	public string GeneratedAt { get; set; }

	[JsonPropertyName("sourceUrl")]
	public string SourceUrl { get; set; }

	[JsonPropertyName("sourceBytes")]
	public long SourceBytes { get; set; }

	[JsonPropertyName("counts")]
	public ManifestCounts Counts { get; set; }

	[JsonPropertyName("files")]
	public Dictionary<string, string> Files { get; set; }

	public static DataManifest? TryRead(string directory, out string? error)
	{
		error = null;
		if (string.IsNullOrWhiteSpace(directory))
		{
			error = "目录为空";
			return null;
		}
		string path = Path.Combine(directory, "manifest.json");
		if (File.Exists(path))
		{
			try
			{
				DataManifest dataManifest = JsonSerializer.Deserialize<DataManifest>(File.ReadAllText(path), XCog8iI5RxA);
				if (dataManifest == null)
				{
					error = "manifest.json 内容为空";
					return null;
				}
				if (dataManifest.Counts == null)
				{
					dataManifest.Counts = new ManifestCounts();
				}
				if (dataManifest.Files == null)
				{
					dataManifest.Files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				}
				else
				{
				}
				return dataManifest;
			}
			catch (Exception ex)
			{
				error = "manifest.json 解析失败: " + ex.Message;
				return null;
			}
		}
		return null;
	}

	public static DataManifest? TryRead(string directory)
	{
		string error;
		return TryRead(directory, out error);
	}

	public static void Write(string directory, DataManifest manifest)
	{
		ArgumentNullException.ThrowIfNull(manifest, "manifest");
		Directory.CreateDirectory(directory);
		string text = Path.Combine(directory, "manifest.json");
		string text2 = text + ".tmp";
		File.WriteAllText(text2, JsonSerializer.Serialize(manifest, nmLg8FC4GaI), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		File.Move(text2, text, overwrite: true);
	}

	public void Write(string directory)
	{
		Write(directory, this);
	}

	public DataManifest()
	{
		this.SchemaVersion = 1;
		this.SourceVersion = "";
		this.SourceSha256 = "";
		this.GeneratedAt = "";
		this.SourceUrl = "";
		this.Counts = new ManifestCounts();
		this.Files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}

	static DataManifest()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		XCog8iI5RxA = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			ReadCommentHandling = JsonCommentHandling.Skip,
			AllowTrailingCommas = true
		};
		nmLg8FC4GaI = new JsonSerializerOptions
		{
			WriteIndented = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
	}
}
