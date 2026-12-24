using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

string directory = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
var assembly = Assembly.LoadFrom(Path.Combine(directory, "Mimi.dll"));
var type = assembly.GetType("MxClient.Core.Net.VerConfig", true)!;
const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
var clientField = type.GetField("resourceClient", flags) ?? type.GetField("Yu1gGqGRq0M", flags)!;
var client = ((Lazy<HttpClient>)clientField.GetValue(null)!).Value;
var handlerField = typeof(HttpMessageInvoker).GetField("_handler", BindingFlags.Instance | BindingFlags.NonPublic)!;
var originalHandler = (HttpMessageHandler)handlerField.GetValue(client)!;
using var redirect = new LoopbackRedirect();
handlerField.SetValue(client, redirect);
var method = type.GetMethod("GetAsync")!;
Task<byte[]?> Download(string path, CancellationToken ct = default) =>
    (Task<byte[]?>)method.Invoke(null, new object[] { path, ct })!;
var checks = new List<string>();
void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    checks.Add(message);
}

try
{
    byte[] plain = Encoding.UTF8.GetBytes("资源下载：异步恢复后内容应完全一致。" + new string('x', 150000));
    byte[] compressed;
    using (var output = new MemoryStream())
    {
        using (var gzip = new GZipStream(output, CompressionLevel.Fastest, leaveOpen: true))
            gzip.Write(plain);
        compressed = output.ToArray();
    }

    foreach (string scenario in new[] { "plain", "gzip", "empty", "invalid-gzip", "http-error", "cancel" })
    {
        byte[] payload = scenario switch
        {
            "gzip" => compressed,
            "empty" => Array.Empty<byte>(),
            "invalid-gzip" => new byte[] { 0x1f, 0x8b, 0xff, 0, 0, 0, 0, 0, 0, 0 },
            _ => plain
        };
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        redirect.Endpoint = new Uri($"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        using var cancellation = new CancellationTokenSource();
        var requestReceived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseResponse = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        async Task Serve()
        {
            using var connection = await listener.AcceptTcpClientAsync(timeout.Token);
            using var stream = connection.GetStream();
            using var reader = new StreamReader(stream, Encoding.ASCII, false, 1024, leaveOpen: true);
            string? line;
            do { line = await reader.ReadLineAsync(timeout.Token); } while (!string.IsNullOrEmpty(line));
            requestReceived.SetResult();
            await releaseResponse.Task.WaitAsync(timeout.Token);
            if (scenario == "cancel") return;
            string status = scenario == "http-error" ? "500 Internal Server Error" : "200 OK";
            byte[] header = Encoding.ASCII.GetBytes($"HTTP/1.1 {status}\r\nContent-Length: {payload.Length}\r\nConnection: close\r\n\r\n");
            await stream.WriteAsync(header, timeout.Token);
            await stream.WriteAsync(payload, timeout.Token);
        }

        Task server = Serve();
        Task<byte[]?> download = Download("test/resource.bin", cancellation.Token);
        await requestReceived.Task.WaitAsync(timeout.Token);
        Check(!download.IsCompleted, scenario + ": suspends while HTTP response is pending");
        if (scenario == "cancel") cancellation.Cancel();
        releaseResponse.SetResult();
        byte[]? result = await download.WaitAsync(timeout.Token);
        await server;
        if (scenario is "invalid-gzip" or "http-error" or "cancel")
            Check(result is null, scenario + ": preserves null-on-failure contract");
        else
            Check(result is not null && result.SequenceEqual(scenario == "empty" ? Array.Empty<byte>() : plain),
                scenario + ": returns exact expected bytes");
        Check(redirect.LastOriginalUri!.Host == "res.17roco.qq.com" &&
            redirect.LastOriginalUri.Query.StartsWith("?fileVersion="), scenario + ": preserves official resource URL");
    }

    int requests = redirect.Requests;
    byte[]? disabled = await Download("activity/2539/ui2539.swf");
    Check(disabled is { Length: > 0 } && redirect.Requests == requests, "blocked guide resource stays local");
    using var canceled = new CancellationTokenSource();
    canceled.Cancel();
    Check(await Download("test/resource.bin", canceled.Token) is null, "pre-canceled download returns null");
    var report = new { passed = true, checks = checks.Count, details = checks };
    string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(args[1], json);
    Console.WriteLine(json);
}
finally
{
    handlerField.SetValue(client, originalHandler);
}

sealed class LoopbackRedirect : DelegatingHandler
{
    public Uri Endpoint { get; set; } = null!;
    public Uri? LastOriginalUri { get; private set; }
    public int Requests { get; private set; }
    public LoopbackRedirect() : base(new SocketsHttpHandler { UseProxy = false }) { }
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests++;
        LastOriginalUri = request.RequestUri;
        request.RequestUri = new Uri(Endpoint, request.RequestUri!.PathAndQuery);
        return base.SendAsync(request, cancellationToken);
    }
}
