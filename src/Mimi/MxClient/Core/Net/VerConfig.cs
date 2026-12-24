using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Data.Update;

namespace MxClient.Core.Net;

public static class VerConfig
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EnsureAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken ct;

		private TaskAwaiter _003C_003Eu__1;

		private ZipArchive _003Czip_003E5__2;

		private StreamReader _003Creader_003E5__3;

		private TaskAwaiter<byte[]> _003C_003Eu__2;

		private TaskAwaiter<string> _003C_003Eu__3;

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
					goto IL_055a;
				}
				if ((uint)(num - 1) <= 1u)
				{
					goto IL_00d9;
				}
				if (!Ready || Environment.TickCount64 - kkbgGBC9k3v >= 600000)
				{
					awaiter = iMxgGaOQj7D.WaitAsync(ct).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_055a;
				}
				result = true;
				goto end_IL_000b;
				IL_055a:
				awaiter.GetResult();
				goto IL_00d9;
				IL_00d9:
				try
				{
					TaskAwaiter<byte[]> awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter<byte[]>);
						num = (_003C_003E1__state = -1);
						goto IL_0501;
					}
					if (num == 2)
					{
						goto IL_01cd;
					}
					if (!Ready || Environment.TickCount64 - kkbgGBC9k3v >= 600000)
					{
						string requestUri = "https://res.17roco.qq.com/ver.config?fileVersion=0." + Random.Shared.Next(100000, 999999);
						awaiter2 = resourceClient.Value.GetByteArrayAsync(requestUri, ct).GetAwaiter();
						if (awaiter2.IsCompleted)
						{
							goto IL_0501;
						}
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					result = true;
					goto end_IL_00d9;
					IL_0501:
					byte[] result2 = awaiter2.GetResult();
					_003Czip_003E5__2 = new ZipArchive(new MemoryStream(result2), ZipArchiveMode.Read);
					goto IL_01cd;
					IL_01cd:
					try
					{
						if (num == 2)
						{
							goto IL_0269;
						}
						ZipArchiveEntry zipArchiveEntry = _003Czip_003E5__2.Entries.FirstOrDefault((ZipArchiveEntry e) => e.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
						if (zipArchiveEntry != null)
						{
							_003Creader_003E5__3 = new StreamReader(zipArchiveEntry.Open(), Encoding.UTF8);
							goto IL_0269;
						}
						Log("ver.config 里没有 xml");
						result = false;
						goto end_IL_01cd;
						IL_0269:
						try
						{
							TaskAwaiter<string> awaiter3;
							if (num == 2)
							{
								awaiter3 = _003C_003Eu__3;
								_003C_003Eu__3 = default(TaskAwaiter<string>);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								awaiter3 = _003Creader_003E5__3.ReadToEndAsync(ct).GetAwaiter();
								if (!awaiter3.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__3 = awaiter3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
									return;
								}
							}
							string result3 = awaiter3.GetResult();
							Match match = Regex.Match(result3, "<[^!?][^>]*\\bfrom=[\"']([^\"']+)[\"']");
							string text = Regex.Replace(match.Success ? match.Groups[1].Value : "", "\\D", "");
							if (Regex.IsMatch(text, "^[0-9]{1,20}$"))
							{
								Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
								IEnumerator enumerator = yungGVXf7Cj.Matches(result3).GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										Match match2 = (Match)enumerator.Current;
										Match match3 = sWngGlcxHb1.Match(match2.Value);
										Match match4 = b71gGIQf07w.Match(match2.Value);
										if (match3.Success && match4.Success && int.TryParse(match4.Groups[1].Value, out var result4))
										{
											dictionary[match3.Groups[1].Value] = result4;
										}
									}
								}
								finally
								{
									if (num < 0 && enumerator is IDisposable disposable)
									{
										disposable.Dispose();
									}
								}
								if (dictionary.Count != 0)
								{
									SourceStamp = text;
									kkbgGBC9k3v = Environment.TickCount64;
									KDRgG39X9aR = dictionary;
									Log($"ver.config ok entries={KDRgG39X9aR.Count} stamp={t5CgGvOC4sF}");
									result = true;
								}
								else
								{
									Log("ver.xml 没有 file 条目");
									result = false;
								}
							}
							else
							{
								result = false;
							}
						}
						finally
						{
							if (num < 0 && _003Creader_003E5__3 != null)
							{
								((IDisposable)_003Creader_003E5__3).Dispose();
							}
						}
						end_IL_01cd:;
					}
					finally
					{
						if (num < 0 && _003Czip_003E5__2 != null)
						{
							((IDisposable)_003Czip_003E5__2).Dispose();
						}
					}
					end_IL_00d9:;
				}
				catch (Exception ex)
				{
					Log("ver.config fail " + ex.Message);
					result = false;
				}
				finally
				{
					if (num < 0)
					{
						iMxgGaOQj7D.Release();
					}
				}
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

		static EnsureAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly SemaphoreSlim iMxgGaOQj7D;

	private static volatile Dictionary<string, int> KDRgG39X9aR;

	private static readonly Regex yungGVXf7Cj;

	private static readonly Regex sWngGlcxHb1;

	private static readonly Regex b71gGIQf07w;

	private static readonly Regex i4hgGW6YEiC;

	private static readonly Lazy<HttpClient> resourceClient;

	private static string t5CgGvOC4sF;

	private static long kkbgGBC9k3v;

	[CompilerGenerated]
	private static string ajBgGjYPsZi;

	public static bool Ready => KDRgG39X9aR.Count > 0;

	public static string Stamp => t5CgGvOC4sF;

	public static string SourceStamp
	{
		[CompilerGenerated]
		get
		{
			return ajBgGjYPsZi;
		}
		[CompilerGenerated]
		private set
		{
			ajBgGjYPsZi = value;
		}
	}

	public static IReadOnlyList<string> AllPaths => KDRgG39X9aR.Keys.ToList();

	[AsyncStateMachine(typeof(EnsureAsyncStateMachine))]
	public static Task<bool> EnsureAsync(CancellationToken ct = default(CancellationToken))
	{
		EnsureAsyncStateMachine stateMachine = default(EnsureAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static int VersionOf(string path)
	{
		if (!KDRgG39X9aR.TryGetValue(path.TrimStart('/'), out var value))
		{
			return 0;
		}
		return value;
	}

	public static string Query(string path)
	{
		int num = VersionOf(path);
		if (num <= 0)
		{
			return "?fileVersion=" + t5CgGvOC4sF;
		}
		return $"?fileVersion={t5CgGvOC4sF}_{num}";
	}

	public static string Url(string path)
	{
		return "https://res.17roco.qq.com/" + path.TrimStart('/') + Query(path);
	}

	public static string UrlWithQuery(string path, string query)
	{
		return "https://res.17roco.qq.com/" + path.TrimStart('/') + query;
	}

	public static async Task<byte[]?> GetAsync(string path, CancellationToken ct = default)
	{
		if (GuideResourcePolicy.IsBlocked(path))
		{
			return GuideResourcePolicy.DisabledContent(path);
		}

		try
		{
			byte[] content = await resourceClient.Value.GetByteArrayAsync(Url(path), ct);
			if (content.Length <= 2 || content[0] != 0x1f || content[1] != 0x8b)
			{
				return content;
			}

			using var input = new MemoryStream(content);
			using var gzip = new GZipStream(input, CompressionMode.Decompress);
			using var output = new MemoryStream();
			await gzip.CopyToAsync(output, ct);
			return output.ToArray();
		}
		catch (Exception exception)
		{
			Log("GET fail " + path + " " + exception.Message);
			return null;
		}
	}

	public static void LearnStamp(string? query)
	{
		if (string.IsNullOrEmpty(query) || query.IndexOf("fileVersion=", StringComparison.Ordinal) < 0)
		{
			return;
		}
		Match match = i4hgGW6YEiC.Match(query);
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			if (!(value == t5CgGvOC4sF))
			{
				Log("stamp " + t5CgGvOC4sF + " -> " + value);
				t5CgGvOC4sF = value;
			}
		}
	}

	private static void Log(string message)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_cache.log"), $"{DateTime.Now:HH:mm:ss.fff} ver: {message}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	static VerConfig()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		iMxgGaOQj7D = new SemaphoreSlim(1, 1);
		KDRgG39X9aR = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		yungGVXf7Cj = new Regex("<file\\b[^>]*>", RegexOptions.Compiled);
		sWngGlcxHb1 = new Regex("path=\"([^\"]+)\"", RegexOptions.Compiled);
		b71gGIQf07w = new Regex("version=\"(\\d+)\"", RegexOptions.Compiled);
		i4hgGW6YEiC = new Regex("fileVersion=(\\d{12})(?:_|&|$)", RegexOptions.Compiled);
		resourceClient = new Lazy<HttpClient>(() => new HttpClient(AngelUpdateClient.USWgL1Z3IfV())
		{
			Timeout = TimeSpan.FromSeconds(25.0)
		});
		t5CgGvOC4sF = "202011231232";
		ajBgGjYPsZi = "";
	}
}

