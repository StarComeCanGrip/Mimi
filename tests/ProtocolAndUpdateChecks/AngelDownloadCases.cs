using System.Collections.Concurrent;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Text;

internal static class AngelDownloadCases
{
    public static async Task<List<object>> Run(Assembly assembly)
    {
        var type = assembly.GetType("MxClient.Core.Data.Update.AngelUpdateClient", true)!;
        var download = type.GetMethod("DownloadAsync")!;
        var results = new List<object>();
        string[] scenarios = ["plain", "gzip", "br", "deflate", "raw-deflate", "unknown-encoding", "empty", "large", "unknown-length",
            "not-modified", "status-then-ok", "network-then-ok", "timeout-then-ok", "always-network", "io-failure",
            "body-network-then-ok", "body-io", "bad-gzip", "canceled-send", "cancel-retry", "pre-canceled",
            "zero-attempts", "negative-attempts", "invalid-uri", "null-uri"];
        foreach (string scenario in scenarios)
        foreach (bool delayed in new[] { false, true })
        {
            using var cancellation = new CancellationTokenSource();
            using var handler = new ResponseHandler(scenario, delayed, cancellation);
            object client = Activator.CreateInstance(type, handler, "https://fixture.invalid/Angel.config",
                "https://fixture.invalid/weather.xml", TimeSpan.FromSeconds(5), "Mimi-Test")!;
            type.GetProperty("MaxAttempts")!.SetValue(client, scenario == "zero-attempts" ? 0 : scenario == "negative-attempts" ? -2 : 3);
            if (scenario == "pre-canceled") cancellation.Cancel();
            object? result = null; string? error = null; int? statusCode = null;
            bool taskCanceled = false, incompleteAtStart = false;
            try
            {
                string? url = scenario switch { "null-uri" => null, "invalid-uri" => ":invalid", _ => "https://fixture.invalid/asset.bin" };
                var task = (Task)download.Invoke(client, [url, cancellation.Token])!;
                incompleteAtStart = !task.IsCompleted;
                DateTime deadline = DateTime.UtcNow.AddSeconds(10);
                while (!task.IsCompleted)
                {
                    if (handler.Pending.TryDequeue(out var gate)) gate.SetResult();
                    else await Task.WhenAny(task, Task.Delay(2));
                    if (DateTime.UtcNow > deadline) throw new TimeoutException("Download fixture stalled: " + scenario);
                }
                taskCanceled = task.IsCanceled;
                await task;
                object asset = task.GetType().GetProperty("Result")!.GetValue(task)!;
                var bytes = (byte[])asset.GetType().GetProperty("Bytes")!.GetValue(asset)!;
                result = new
                {
                    bytes = Convert.ToHexString(bytes),
                    etag = asset.GetType().GetProperty("ETag")!.GetValue(asset),
                    lastModified = asset.GetType().GetProperty("LastModified")!.GetValue(asset),
                    declaredLength = asset.GetType().GetProperty("DeclaredLength")!.GetValue(asset)
                };
            }
            catch (Exception ex)
            {
                if (ex is TargetInvocationException invocation) ex = invocation.InnerException!;
                if (ex is TimeoutException) throw;
                error = ex.GetType().FullName;
                statusCode = ex is HttpRequestException request ? (int?)request.StatusCode : null;
            }
            finally { ((IDisposable)client).Dispose(); }
            if (handler.Disposed) throw new Exception("Client disposed a caller-owned handler.");
            if (scenario is "plain" or "gzip" or "br" or "deflate" or "empty" or "large" or "unknown-length"
                or "network-then-ok" or "status-then-ok" or "timeout-then-ok" or "zero-attempts" or "negative-attempts")
                if (error != null || result == null) throw new Exception("Expected successful download: " + scenario + " / " + error);
            if (delayed && handler.Calls > 0 && !incompleteAtStart) throw new Exception("Delayed fixture never suspended.");
            if (scenario == "always-network" && handler.Calls != 3) throw new Exception("Retry count changed.");
            if (scenario == "not-modified" && (handler.Calls != 1 || error != "System.IO.InvalidDataException")) throw new Exception("304 should fail without retry.");
            results.Add(new { scenario, delayed, forcedSuspensions = handler.Suspensions, requests = handler.Calls,
                error, statusCode, taskCanceled, result, trace = handler.Trace.ToArray() });
        }
        return results;
    }

    private sealed class ResponseHandler(string scenario, bool delayed, CancellationTokenSource cancellation) : HttpMessageHandler
    {
        public ConcurrentQueue<TaskCompletionSource> Pending { get; } = new();
        public List<string> Trace { get; } = [];
        public int Calls { get; private set; }
        public int Suspensions { get; private set; }
        public bool Disposed { get; private set; }

        public async Task Pause(string boundary)
        {
            if (!delayed) return;
            Trace.Add("pause:" + boundary);
            Suspensions++;
            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            Pending.Enqueue(gate);
            await gate.Task.ConfigureAwait(false);
            Trace.Add("resume:" + boundary);
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            int attempt = ++Calls;
            Trace.Add("send:" + attempt + ":" + request.Method + ":" + request.RequestUri);
            Trace.Add("headers:" + string.Join(';', request.Headers.OrderBy(h => h.Key).Select(h => h.Key + "=" + string.Join(',', h.Value))));
            await Pause("send:" + attempt);
            if (scenario == "canceled-send") { cancellation.Cancel(); token.ThrowIfCancellationRequested(); }
            if (scenario == "cancel-retry") { cancellation.CancelAfter(40); throw new HttpRequestException("retry canceled"); }
            if (scenario == "always-network" || scenario == "network-then-ok" && attempt == 1) throw new HttpRequestException("fixture network");
            if (scenario == "timeout-then-ok" && attempt == 1) throw new TaskCanceledException("fixture timeout");
            if (scenario == "io-failure") throw new IOException("fixture I/O");
            HttpStatusCode status = scenario == "not-modified" ? HttpStatusCode.NotModified
                : scenario == "status-then-ok" && attempt == 1 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK;
            byte[] bytes = scenario == "empty" ? [] : Encoding.UTF8.GetBytes(scenario == "large" ? new string('x', 70000) : "fixture 中文 payload");
            string? encoding = scenario is "gzip" or "br" or "deflate" ? scenario
                : scenario == "raw-deflate" ? "deflate" : scenario == "bad-gzip" ? "gzip" : scenario == "unknown-encoding" ? "custom" : null;
            if (scenario is "gzip" or "br" or "deflate" or "raw-deflate")
            {
                using var output = new MemoryStream();
                using (Stream compressor = scenario switch
                {
                    "gzip" => new GZipStream(output, CompressionMode.Compress, leaveOpen: true),
                    "br" => new BrotliStream(output, CompressionMode.Compress, leaveOpen: true),
                    "deflate" => new ZLibStream(output, CompressionMode.Compress, leaveOpen: true),
                    _ => new DeflateStream(output, CompressionMode.Compress, leaveOpen: true)
                }) compressor.Write(bytes);
                bytes = output.ToArray();
            }
            var content = new ResponseContent(this, bytes, scenario, attempt);
            if (encoding != null) content.Headers.ContentEncoding.Add(encoding);
            content.Headers.LastModified = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
            var response = new HttpResponseMessage(status) { Content = content };
            response.Headers.ETag = new System.Net.Http.Headers.EntityTagHeaderValue("\"fixture\"");
            return response;
        }

        protected override void Dispose(bool disposing)
        {
            Disposed = true;
            base.Dispose(disposing);
        }
    }

    private sealed class ResponseContent(ResponseHandler handler, byte[] bytes, string scenario, int attempt) : HttpContent
    {
        protected override bool TryComputeLength(out long length) { length = bytes.Length; return scenario != "unknown-length"; }
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) => Serialize(stream, CancellationToken.None);
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken token) => Serialize(stream, token);
        private async Task Serialize(Stream stream, CancellationToken token)
        {
            handler.Trace.Add("body:" + attempt);
            await handler.Pause("body:" + attempt);
            if (scenario == "body-network-then-ok" && attempt == 1) throw new HttpRequestException("fixture body network");
            if (scenario == "body-io") throw new IOException("fixture body I/O");
            await stream.WriteAsync(bytes, token);
        }
        protected override void Dispose(bool disposing)
        {
            handler.Trace.Add("dispose-body:" + attempt);
            base.Dispose(disposing);
        }
    }
}
