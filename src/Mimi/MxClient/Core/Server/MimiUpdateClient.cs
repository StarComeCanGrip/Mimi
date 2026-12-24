using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Privacy;

namespace MxClient.Core.Server;

public static class MimiUpdateClient
{


	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct StageAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<MimiStageResult> _003C_003Et__builder;

		public MimiManifest manifest;

		public string destRoot;

		public CancellationToken ct;

		private long _003Cbytes_003E5__2;

		private IEnumerator<MimiManifestFile> _003C_003E7__wrap2;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MimiStageResult result;
			try
			{
				if (num == 0)
				{
					goto IL_02fe;
				}
				string error = null;
				if (VerifyManifest(manifest, out error))
				{
					Directory.CreateDirectory(destRoot);
					_003Cbytes_003E5__2 = 0L;
					_003C_003E7__wrap2 = manifest.Files.GetEnumerator();
					goto IL_02fe;
				}
				result = new MimiStageResult(Ok: false, error, destRoot, 0, 0L);
				goto end_IL_000b;
				IL_02fe:
				try
				{
					if (num != 0)
					{
						goto IL_00d1;
					}
					ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
					IL_00a9:
					string result2 = awaiter.GetResult();
					_003Cbytes_003E5__2 += new FileInfo(result2).Length;
					goto IL_00d1;
					IL_00d1:
					if (_003C_003E7__wrap2.MoveNext())
					{
						MimiManifestFile current = _003C_003E7__wrap2.Current;
						ct.ThrowIfCancellationRequested();
						awaiter = DownloadAsync(current, destRoot, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00a9;
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap2 != null)
					{
						_003C_003E7__wrap2.Dispose();
					}
				}
				_003C_003E7__wrap2 = null;
				var value = new
				{
					version = manifest.Version,
					channel = manifest.Channel,
					schemaVersion = manifest.SchemaVersion,
					minClient = manifest.MinClient,
					createdAt = manifest.CreatedAt,
					signature = manifest.Signature,
					alg = manifest.Alg,
					keyId = manifest.KeyId,
					signatureVerified = true,
					stagedAt = DateTimeOffset.UtcNow.ToString("O"),
					files = manifest.Files.Select((MimiManifestFile f) => new
					{
						path = f.Path,
						sha256 = f.Sha256,
						size = f.Size
					})
				};
				Directory.CreateDirectory(destRoot);
				File.WriteAllText(Path.Combine(destRoot, "tianji-manifest.json"), JsonSerializer.Serialize(value, new JsonSerializerOptions
				{
					PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
					WriteIndented = true
				}), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				result = new MimiStageResult(Ok: true, "已验证 " + manifest.Files.Count + " 个文件", destRoot, manifest.Files.Count, _003Cbytes_003E5__2);
				end_IL_000b:;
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

		static StageAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient ManifestHttpClient;

	private static readonly HttpClient DownloadHttpClient;

	public static bool Enabled
	{
		get
		{
			if (MimiServerConfig.UpdateEnabled)
			{
				return MimiServerConfig.ManifestPublicKey != null;
			}
			return false;
		}
	}

	public static async Task<MimiManifest> FetchManifestAsync(string channel = "stable", int schema = 1, CancellationToken ct = default(CancellationToken))
	{
		IReadOnlyList<string> baseUrls = MimiServerConfig.UpdateBaseUrls();
		if (baseUrls.Count == 0)
		{
			throw new MimiUpdateException("DISABLED", "未配置 TIANJI_UPDATE_URL");
		}
		HttpResponseMessage? response = null;
		string? baseUrl = null;
		Exception? lastNetwork = null;
		foreach (string candidate in baseUrls)
		{
			try
			{
				string requestUri = candidate + "/api/update/manifest?channel=" + Uri.EscapeDataString(channel) + "&schema=" + schema;
				response = await ManifestHttpClient.GetAsync(requestUri, ct).ConfigureAwait(false);
				baseUrl = candidate;
				break;
			}
			catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException) && !ct.IsCancellationRequested)
			{
				lastNetwork = ex;
			}
		}
		if (response == null || baseUrl == null)
		{
			throw new MimiUpdateException("NETWORK", "更新服务器不可达：" + (lastNetwork?.Message ?? "没有可用入口"));
		}
		MimiServerConfig.RuntimePreferredUpdateBaseUrl = baseUrl;
		using (response)
		{
			string text = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
			if (response.StatusCode == HttpStatusCode.NotFound)
			{
				throw new MimiUpdateException("NO_MANIFEST", "服务端没有 channel=" + channel + " 的清单");
			}
			if (response.StatusCode == HttpStatusCode.Conflict)
			{
				throw new MimiUpdateException("CLIENT_UPGRADE_REQUIRED", ReadErrorMessageProperty(text, "message") ?? "服务端数据需要更新客户端");
			}
			if (!response.IsSuccessStatusCode)
			{
				throw new MimiUpdateException("HTTP_" + (int)response.StatusCode, "拉清单失败 HTTP " + (int)response.StatusCode);
			}
			MimiManifest manifest = ParseManifest(text);
			if (!VerifyManifest(manifest, out string error))
			{
				throw new MimiUpdateException("BAD_SIGNATURE", error);
			}
			return manifest;
		}
	}

	public static MimiManifest ParseManifest(string json)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		JsonElement rootElement = jsonDocument.RootElement;
		List<MimiManifestFile> list = new List<MimiManifestFile>();
		if (rootElement.TryGetProperty("files", out var value) && value.ValueKind == JsonValueKind.Array)
		{
			foreach (JsonElement item in value.EnumerateArray())
			{
				list.Add(new MimiManifestFile(item.GetProperty("path").GetString() ?? "", item.GetProperty("sha256").GetString() ?? "", item.GetProperty("size").GetInt64(), item.TryGetProperty("url", out var value2) ? (value2.GetString() ?? "") : "", item.TryGetProperty("contentType", out var value3) ? value3.GetString() : null));
			}
		}
		object obj = rootElement.GetProperty("version").GetString();
		if (obj == null)
		{
			obj = "";
		}
		JsonElement value4;
		JsonElement value5;
		JsonElement value6;
		return new MimiManifest((string)obj, rootElement.GetProperty("channel").GetString() ?? "", rootElement.GetProperty("schemaVersion").GetInt32(), rootElement.TryGetProperty("minClient", out value4) ? (value4.GetString() ?? "") : "", rootElement.GetProperty("createdAt").GetString() ?? "", list, rootElement.GetProperty("signature").GetString() ?? "", rootElement.TryGetProperty("alg", out value5) ? (value5.GetString() ?? "") : "", rootElement.TryGetProperty("keyId", out value6) ? (value6.GetString() ?? "") : "");
	}

	public static bool VerifyManifest(MimiManifest manifest, out string error)
	{
		error = "";
		string manifestPublicKey = MimiServerConfig.ManifestPublicKey;
		if (manifestPublicKey != null)
		{
			if (!string.Equals(manifest.Alg, "ES256", StringComparison.Ordinal))
			{
				error = "alg 不是 ES256";
				return false;
			}
			if (manifest.Files.Count == 0)
			{
				error = "清单没有文件";
				return false;
			}
			string s = MimiCrypto.BuildManifestPayload(manifest.Version, manifest.Channel, manifest.SchemaVersion, manifest.MinClient, manifest.CreatedAt, manifest.Files.Select((MimiManifestFile f) => (Path: f.Path, Sha256: f.Sha256, Size: f.Size)));
			if (!MimiCrypto.Verify(manifestPublicKey, Encoding.UTF8.GetBytes(s), manifest.Signature))
			{
				error = "manifest 签名不匹配";
				return false;
			}
			return true;
		}
		error = "没有内置 manifest 公钥";
		return false;
	}

	public static Task<string> DownloadAsync(MimiManifestFile file, string destRoot, CancellationToken ct = default(CancellationToken))
	{
		return DownloadAsync(file, destRoot, null, ct);
	}

	public static async Task<string> DownloadAsync(MimiManifestFile file, string destRoot, IProgress<(long Done, long Total)>? progress, CancellationToken ct = default(CancellationToken))
	{
		IReadOnlyList<string> baseUrls = MimiServerConfig.UpdateBaseUrls();
		if (baseUrls.Count == 0)
		{
			throw new MimiUpdateException("DISABLED", "未配置 TIANJI_UPDATE_URL");
		}
		string target = ResolveDownloadPath(destRoot, file.Path);
		Directory.CreateDirectory(Path.GetDirectoryName(target));
		if (File.Exists(target) && new FileInfo(target).Length == file.Size)
		{
			if (string.Equals(Sha256File(target), file.Sha256, StringComparison.OrdinalIgnoreCase))
			{
				return target;
			}
			File.Delete(target);
		}
		long existing = File.Exists(target) ? new FileInfo(target).Length : 0;
		if (existing > file.Size)
		{
			File.Delete(target);
			existing = 0;
		}
		HttpResponseMessage? response = null;
		string? baseUrl = null;
		Exception? lastNetwork = null;
		foreach (string candidate in baseUrls)
		{
			try
			{
				string requestUri = new Uri(new Uri(candidate + "/"), file.Url.TrimStart('/')).ToString();
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
				if (existing > 0)
				{
					request.Headers.Range = new RangeHeaderValue(existing, null);
				}
				response = await DownloadHttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
				baseUrl = candidate;
				break;
			}
			catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException) && !ct.IsCancellationRequested)
			{
				lastNetwork = ex;
			}
		}
		if (response == null || baseUrl == null)
		{
			throw new MimiUpdateException("NETWORK", "更新下载不可达：" + (lastNetwork?.Message ?? "没有可用入口"));
		}
		MimiServerConfig.RuntimePreferredUpdateBaseUrl = baseUrl;
		using (response)
		{
			if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.PartialContent)
			{
				throw new MimiUpdateException("DOWNLOAD_FAILED", "下载 " + file.Path + " 失败 HTTP " + (int)response.StatusCode);
			}
			bool append = response.StatusCode == HttpStatusCode.PartialContent && existing > 0;
			long done = append ? existing : 0;
			progress?.Report((done, file.Size));
			await using (Stream stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false))
			{
				await using FileStream output = new FileStream(target, append ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.None, 65536, useAsync: true);
				byte[] buffer = new byte[65536];
				int read;
				while ((read = await stream.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
				{
					await output.WriteAsync(buffer.AsMemory(0, read), ct).ConfigureAwait(false);
					done += read;
					progress?.Report((done, file.Size));
				}
			}
			string hash = Sha256File(target);
			if (!string.Equals(hash, file.Sha256, StringComparison.OrdinalIgnoreCase))
			{
				long length = new FileInfo(target).Length;
				File.Delete(target);
				throw new MimiUpdateException("HASH_MISMATCH", file.Path + " SHA-256 不符（期望 " + file.Sha256 + "，实际 " + hash + "，大小 " + length + "/" + file.Size + "）");
			}
			return target;
		}
	}

	[AsyncStateMachine(typeof(StageAsyncStateMachine))]
	public static Task<MimiStageResult> StageAsync(MimiManifest manifest, string destRoot, CancellationToken ct = default(CancellationToken))
	{
		StageAsyncStateMachine stateMachine = default(StageAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<MimiStageResult>.Create();
		stateMachine.manifest = manifest;
		stateMachine.destRoot = destRoot;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static string Sha256File(string path)
	{
		using FileStream source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536);
		return Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant();
	}

	private static string ResolveDownloadPath(string P_0, string P_1)
	{
		string text = P_1.Replace('/', Path.DirectorySeparatorChar);
		if (Path.IsPathRooted(text))
		{
			throw new MimiUpdateException("INVALID_PATH", "非法路径: " + P_1);
		}
		string fullPath = Path.GetFullPath(P_0);
		string fullPath2 = Path.GetFullPath(Path.Combine(fullPath, text));
		if (!fullPath2.StartsWith(fullPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
		{
			throw new MimiUpdateException("INVALID_PATH", "路径逃逸: " + P_1);
		}
		return fullPath2;
	}

	private static string? ReadErrorMessageProperty(string P_0, string P_1)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement value;
			return (jsonDocument.RootElement.TryGetProperty(P_1, out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	static MimiUpdateClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		ManifestHttpClient = new OperatorServiceHttpClient
		{
			Timeout = MimiServerConfig.HttpTimeout
		};
		DownloadHttpClient = new OperatorServiceHttpClient
		{
			Timeout = TimeSpan.FromMinutes(10.0)
		};
	}
}
