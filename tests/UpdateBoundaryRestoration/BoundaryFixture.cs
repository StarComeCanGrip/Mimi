using System.Collections;
using System.Collections.Concurrent;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MxClient.Core.Server;
using MxClient.Core.Update;

var observations = new List<object>();
foreach (string method in new[] { "self", "manifest", "download" })
{
    var scenarios = new List<string> { "success", "second-root", "timeout-fallback", "all-network", "io-failure",
        "pre-canceled", "canceled-send", "no-roots", "http404", "http409", "http500", "body-network", "body-io" };
    if (method != "download") scenarios.AddRange(["null-channel", "unicode-channel"]);
    if (method == "manifest") scenarios.AddRange(["malformed-json", "verify-failure", "conflict-malformed", "conflict-no-message"]);
    if (method == "download") scenarios.AddRange(["existing-valid", "existing-wrong", "existing-long", "partial", "range-ignored",
        "partial-empty", "hash-mismatch", "read-io", "read-cancel", "dispose-failure", "progress-failure-start",
        "progress-failure-later", "size-mismatch", "invalid-path", "null-file", "null-destination", "absolute-url"]);
    foreach (string scenario in scenarios)
    foreach (bool delayed in new[] { false, true })
    {
        using var state = new Scenario(method, scenario, delayed);
        BoundaryContext.Current = state;
        object? value = null; string? error = null, reason = null, message = null;
        try
        {
            string? channel = scenario == "null-channel" ? null : scenario == "unicode-channel" ? "test + 中文" : "stable";
            Task task;
            if (method == "self")
            {
                const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
                var entry = typeof(SelfUpdate).GetMethod("GetManifestTextAsync", flags) ?? typeof(SelfUpdate).GetMethod("trDyZ1uCHXZ", flags)!;
                task = (Task)entry.Invoke(null, [channel, state.Cancellation.Token])!;
            }
            else if (method == "manifest") task = MimiUpdateClient.FetchManifestAsync(channel!, 2, state.Cancellation.Token);
            else task = MimiUpdateClient.DownloadAsync(scenario == "null-file" ? null! : state.File,
                scenario == "null-destination" ? null! : state.Destination, new ProgressRecorder(state), state.Cancellation.Token);
            DateTime deadline = DateTime.UtcNow.AddSeconds(10);
            while (!task.IsCompleted)
            {
                if (state.Pending.TryDequeue(out var gate)) gate.SetResult();
                else await Task.WhenAny(task, Task.Delay(1));
                if (DateTime.UtcNow > deadline) throw new TimeoutException("Boundary fixture stalled.");
            }
            await task;
            object? result = task.GetType().GetProperty("Result")!.GetValue(task);
            value = result switch
            {
                null => null,
                ITuple tuple => new { candidate = tuple[0], text = tuple[1] },
                string path => state.Normalize(path),
                MimiManifest manifest => manifest.Version,
                _ => throw new Exception("Unexpected result type: " + result.GetType())
            };
        }
        catch (Exception ex)
        {
            if (ex is TargetInvocationException invocation) ex = invocation.InnerException!;
            if (ex is TimeoutException) throw;
            error = ex.GetType().FullName;
            reason = (ex as MimiUpdateException)?.Reason;
            message = state.Normalize(ex.Message);
        }
        var files = Directory.GetFiles(state.Root, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal)
            .Select(path => new { path = state.Normalize(path), length = new FileInfo(path).Length,
                hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant() }).ToArray();
        if (state.Pending.Count != 0) throw new Exception("Boundary gate outlived the operation.");
        if (scenario == "success" && (error != null || value == null)) throw new Exception("Normal path failed: " + method + " " + message);
        if (method == "download" && scenario == "existing-valid" && state.Requests != 0) throw new Exception("Valid local file was downloaded again.");
        observations.Add(new { method, scenario, delayed, value, error, reason, message, requests = state.Requests,
            suspensions = state.Suspensions, trace = state.Trace.ToArray(), files });
    }
}
File.WriteAllText(args[0], JsonSerializer.Serialize(observations, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine("Executed " + observations.Count + " update boundary scenarios.");

internal static class BoundaryContext
{
    public static Scenario Current = null!;
    public static readonly HttpClient Client = new(new BoundaryHandler()) { Timeout = TimeSpan.FromSeconds(5) };
}

internal sealed class Scenario : IDisposable
{
    public string Method { get; }
    public string Name { get; }
    public bool Delayed { get; }
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "mimi-update-boundary-" + Guid.NewGuid().ToString("N"));
    public string Destination => Path.Combine(Root, "destination");
    public byte[] Payload { get; } = Enumerable.Range(0, 70003).Select(i => (byte)(i % 251)).ToArray();
    public MimiManifestFile File { get; }
    public CancellationTokenSource Cancellation { get; } = new();
    public ConcurrentQueue<TaskCompletionSource> Pending { get; } = new();
    public List<string> Trace { get; } = [];
    public int Requests;
    public int Suspensions;

    public Scenario(string method, string name, bool delayed)
    {
        Method = method; Name = name; Delayed = delayed;
        Directory.CreateDirectory(Root);
        File = new(name == "invalid-path" ? "../escape.bin" : "asset.bin",
            name == "absolute-url" ? "https://other.fixture.invalid/asset.bin" : "/asset.bin",
            name == "hash-mismatch" ? new string('0', 64) : Convert.ToHexString(SHA256.HashData(Payload)).ToLowerInvariant(),
            Payload.Length + (name == "size-mismatch" ? 1 : 0));
        if (name is "existing-valid" or "existing-wrong" or "existing-long" or "partial" or "range-ignored")
        {
            Directory.CreateDirectory(Destination);
            byte[] initial = name switch
            {
                "existing-valid" => Payload,
                "existing-wrong" => new byte[Payload.Length],
                "existing-long" => new byte[Payload.Length + 1],
                _ => Payload[..12300]
            };
            System.IO.File.WriteAllBytes(Path.Combine(Destination, File.Path), initial);
        }
        if (name == "pre-canceled") Cancellation.Cancel();
    }

    public string Normalize(string text) => text.Replace(Root, "<root>", StringComparison.Ordinal);
    public async Task Pause(string boundary)
    {
        if (!Delayed) return;
        Trace.Add("pause:" + boundary);
        Suspensions++;
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Pending.Enqueue(gate);
        await gate.Task.ConfigureAwait(false);
        Trace.Add("resume:" + boundary);
    }

    public void Dispose()
    {
        Cancellation.Dispose();
        Directory.Delete(Root, recursive: true);
    }
}

internal sealed class ProgressRecorder(Scenario state) : IProgress<(long Done, long Total)>
{
    public void Report((long Done, long Total) value)
    {
        state.Trace.Add($"progress:{value.Done}:{value.Total}");
        if (state.Name == "progress-failure-start" || state.Name == "progress-failure-later" && value.Done > 0)
            throw new InvalidOperationException("fixture progress failure");
    }
}

internal sealed class BoundaryHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        var state = BoundaryContext.Current;
        int attempt = ++state.Requests;
        state.Trace.Add("send:" + attempt + ":" + request.RequestUri + ":range=" + request.Headers.Range);
        await state.Pause("send:" + attempt);
        if (state.Name == "canceled-send") { state.Cancellation.Cancel(); token.ThrowIfCancellationRequested(); }
        if (state.Name == "all-network" || state.Name == "second-root" && attempt == 1) throw new HttpRequestException("fixture network");
        if (state.Name == "timeout-fallback" && attempt == 1) throw new TaskCanceledException("fixture timeout");
        if (state.Name == "io-failure") throw new IOException("fixture I/O");
        HttpStatusCode status = state.Name switch
        {
            "http404" => HttpStatusCode.NotFound,
            "http409" or "conflict-malformed" or "conflict-no-message" => HttpStatusCode.Conflict,
            "http500" => HttpStatusCode.InternalServerError,
            "partial" or "partial-empty" => HttpStatusCode.PartialContent,
            _ => HttpStatusCode.OK
        };
        string json = state.Name is "malformed-json" or "conflict-malformed" ? "{bad"
            : state.Name == "conflict-no-message" ? "{\"version\":\"fixture\"}"
            : "{\"version\":\"fixture\",\"message\":\"fixture message\"}";
        byte[] bytes = state.Method == "download" ? state.Name == "partial" ? state.Payload[12300..] : state.Payload : Encoding.UTF8.GetBytes(json);
        return new HttpResponseMessage(status) { Content = new BoundaryContent(state, bytes, attempt) };
    }
}

internal sealed class BoundaryContent(Scenario state, byte[] bytes, int attempt) : HttpContent
{
    protected override bool TryComputeLength(out long length) { length = bytes.Length; return true; }
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) => Serialize(stream, CancellationToken.None);
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken token) => Serialize(stream, token);
    private async Task Serialize(Stream stream, CancellationToken token)
    {
        state.Trace.Add("serialize:" + attempt);
        await state.Pause("serialize:" + attempt);
        CheckBodyFailure();
        await stream.WriteAsync(bytes, token);
    }
    protected override Task<Stream> CreateContentReadStreamAsync() => CreateStream(CancellationToken.None);
    protected override Task<Stream> CreateContentReadStreamAsync(CancellationToken token) => CreateStream(token);
    private async Task<Stream> CreateStream(CancellationToken token)
    {
        state.Trace.Add("stream:create:" + attempt);
        await state.Pause("stream:create:" + attempt);
        CheckBodyFailure();
        token.ThrowIfCancellationRequested();
        return new BoundaryReadStream(state, bytes);
    }
    private void CheckBodyFailure()
    {
        if (state.Name == "body-network" && attempt == 1) throw new HttpRequestException("fixture body network");
        if (state.Name == "body-io") throw new IOException("fixture body I/O");
    }
    protected override void Dispose(bool disposing)
    {
        state.Trace.Add("response:dispose:" + attempt);
        base.Dispose(disposing);
    }
}

internal sealed class BoundaryReadStream(Scenario state, byte[] bytes) : MemoryStream(bytes, writable: false)
{
    private int reads;
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default)
    {
        int index = ++reads;
        state.Trace.Add("read:" + index);
        await state.Pause("read:" + index);
        if (state.Name == "read-io" && index == 2) throw new IOException("fixture read failure");
        if (state.Name == "read-cancel" && index == 2) state.Cancellation.Cancel();
        token.ThrowIfCancellationRequested();
        return base.Read(buffer.Span[..Math.Min(buffer.Length, 16384)]);
    }
    public override async ValueTask DisposeAsync()
    {
        state.Trace.Add("stream:dispose-async");
        await state.Pause("stream:dispose");
        base.Dispose(true);
        if (state.Name == "dispose-failure") throw new IOException("fixture dispose failure");
    }
    protected override void Dispose(bool disposing)
    {
        state.Trace.Add("stream:dispose-sync");
        base.Dispose(disposing);
    }
}

internal sealed class TrackedRoots(Scenario state) : IReadOnlyList<string>
{
    private readonly string[] values = state.Name == "no-roots" ? [] : ["https://first.fixture.invalid", "https://second.fixture.invalid"];
    public int Count { get { state.Trace.Add("roots:count"); return values.Length; } }
    public string this[int index] => values[index];
    public IEnumerator<string> GetEnumerator() { state.Trace.Add("roots:enumerate"); return new Enumerator(state, values); }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    private sealed class Enumerator(Scenario state, string[] values) : IEnumerator<string>
    {
        private int index = -1;
        public string Current { get { state.Trace.Add("roots:current:" + index); return values[index]; } }
        object IEnumerator.Current => Current;
        public bool MoveNext() { index++; state.Trace.Add("roots:next:" + index); return index < values.Length; }
        public void Reset() => throw new NotSupportedException();
        public void Dispose() => state.Trace.Add("roots:dispose");
    }
}

namespace Mimi.Deobfuscation
{
    internal static class MainObfuscationRuntime { public static void y9vKDXS2hFZ() { } }
}

namespace MxClient.Core.Update
{
    public static partial class SelfUpdate
    {
        private static readonly HttpClient l7MyUge4NjN = BoundaryContext.Client;
        private static readonly HttpClient UpdateHttpClient = BoundaryContext.Client;
        static SelfUpdate() { Mimi.Deobfuscation.MainObfuscationRuntime.y9vKDXS2hFZ(); }
    }
}

namespace MxClient.Core.Server
{
    public sealed record MimiManifest(string Version);
    public sealed record MimiManifestFile(string Path, string Url, string Sha256, long Size);
    public sealed class MimiUpdateException(string reason, string message) : Exception(message) { public string Reason { get; } = reason; }
    public static class MimiServerConfig
    {
        public static IReadOnlyList<string> UpdateBaseUrls()
        {
            BoundaryContext.Current.Trace.Add("roots:get");
            return new TrackedRoots(BoundaryContext.Current);
        }
        public static string RuntimePreferredUpdateBaseUrl
        {
            set => BoundaryContext.Current.Trace.Add("preferred:" + value);
        }
    }
    public static partial class MimiUpdateClient
    {
        private static readonly HttpClient oMMykNgoEOb = BoundaryContext.Client;
        private static readonly HttpClient NxRyk2bB4rI = BoundaryContext.Client;
        private static readonly HttpClient ManifestHttpClient = BoundaryContext.Client;
        private static readonly HttpClient DownloadHttpClient = BoundaryContext.Client;
        static MimiUpdateClient() { Mimi.Deobfuscation.MainObfuscationRuntime.y9vKDXS2hFZ(); }
        public static MimiManifest ParseManifest(string text)
        {
            BoundaryContext.Current.Trace.Add("manifest:parse:" + text);
            using var document = JsonDocument.Parse(text);
            return new(document.RootElement.GetProperty("version").GetString()!);
        }
        public static bool VerifyManifest(MimiManifest manifest, out string error)
        {
            BoundaryContext.Current.Trace.Add("manifest:verify:" + manifest.Version);
            error = "fixture signature failure";
            return BoundaryContext.Current.Name != "verify-failure";
        }
    }
}
