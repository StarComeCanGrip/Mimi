using System.Drawing.Imaging;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;

if (args.Length != 1 || !File.Exists(args[0]))
{
    Console.Error.WriteLine("Usage: BitmapCacheChecks <path-to-Mimi.dll>");
    return 2;
}

try
{
    string assemblyPath = Path.GetFullPath(args[0]);
    Type cacheType = AssemblyLoadContext.Default.LoadFromAssemblyPath(assemblyPath)
        .GetType("MxClient.Core.Resources.AsyncBitmapCache", throwOnError: true)!;
    await new CacheChecks(cacheType).Run();
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

sealed class CacheChecks(Type cacheType)
{
    private const int ResourceId = 42;
    private const string FileName = "42_small.png";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    private static readonly byte[] DiskPng = Png(Color.Red);
    private static readonly byte[] BundledPng = Png(Color.Green);
    private static readonly byte[] DownloadPng = Png(Color.Blue);
    private static readonly byte[] Garbage = Encoding.ASCII.GetBytes("invalid PNG payload");

    private readonly ConstructorInfo constructor = cacheType.GetConstructor(
        [typeof(string), typeof(Func<int, Stream>), typeof(Func<int, Task<byte[]>>)])
        ?? throw new MissingMethodException(cacheType.FullName, ".ctor");

    private readonly ConstructorInfo? timedConstructor = cacheType.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
        null, [typeof(string), typeof(Func<int, Stream>), typeof(Func<int, Task<byte[]>>), typeof(Func<long>)], null);
    private long now;

    private readonly MethodInfo request = cacheType.GetMethod("Request",
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null,
        [typeof(int), typeof(Action), typeof(Bitmap).MakeByRefType()], null)
        ?? throw new MissingMethodException(cacheType.FullName, "Request");

    public async Task Run()
    {
        await InDirectory("disk before bundle and download", async directory =>
        {
            File.WriteAllBytes(Path.Combine(directory, FileName), DiskPng);
            object cache = Create(directory, UnexpectedBundle, UnexpectedDownload);
            await Load(cache, Color.Red);
        });

        await InDirectory("corrupt disk falls back to bundle", async directory =>
        {
            string path = Path.Combine(directory, FileName);
            File.WriteAllBytes(path, Garbage);
            object cache = Create(directory, OpenBundle(BundledPng), UnexpectedDownload);
            await Load(cache, Color.Green);
            Check(File.ReadAllBytes(path).SequenceEqual(Garbage), "Bundle hit rewrote the disk entry.");
        });

        await InDirectory("concurrent requests, callback deduplication, persistence", ConcurrentRequests);

        await InDirectory("invalid downloads are neither cached nor persisted", async directory =>
        {
            var invalidImages = new[] { Garbage, Png(Color.Blue, width: 1), Png(Color.Blue, uniform: true) };
            for (int index = 0; index < invalidImages.Length; index++)
            {
                byte[] payload = invalidImages[index];
                await CheckBackoff(directory, _ => Task.FromResult(payload));
            }
            Check(!Directory.EnumerateFileSystemEntries(directory).Any(), "Invalid download left a file.");
        });

        await InDirectory("download failure backoff and retry", async directory =>
        {
            int attempts = 0;
            object cache = await CheckBackoff(directory, _ => Interlocked.Increment(ref attempts) == 1
                ? Task.FromException<byte[]>(new HttpRequestException("offline test failure"))
                : Task.FromResult(DownloadPng));
            if (timedConstructor == null) await Task.Delay(TimeSpan.FromSeconds(30));
            else
            {
                now = 29_999;
                Check(RequestMiss(cache, () => { }).IsCompletedSuccessfully && attempts == 1, "Cooldown ended early.");
                now = 30_000;
            }
            await Load(cache, Color.Blue);
            Check(attempts == 2, $"Expected two download attempts, got {attempts}.");
            CheckPersisted(directory);
        });

        await InDirectory("temporary file cleanup when destination is blocked", async directory =>
        {
            string blockedPath = Path.Combine(directory, FileName);
            Directory.CreateDirectory(blockedPath);
            object cache = Create(directory, _ => null, _ => Task.FromResult(DownloadPng));
            await Load(cache, Color.Blue);
            Check(Directory.Exists(blockedPath), "Destination directory disappeared.");
            Check(Directory.EnumerateFileSystemEntries(directory).SequenceEqual(new[] { blockedPath }),
                "Failed move left a temporary file.");
        });
    }

    private async Task ConcurrentRequests(string directory)
    {
        string path = Path.Combine(directory, FileName);
        File.WriteAllBytes(path, Garbage);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        int downloads = 0;
        int sharedCalls = 0;
        var distinctCalls = new int[8];
        Action sharedCallback = () => Interlocked.Increment(ref sharedCalls);
        object cache = Create(directory, OpenBundle(Png(Color.Green, uniform: true)), id =>
        {
            Check(id == ResourceId, $"Unexpected download ID {id}.");
            Interlocked.Increment(ref downloads);
            started.TrySetResult();
            return release.Task;
        });
        Task first = RequestMiss(cache, sharedCallback);
        try
        {
            await started.Task.WaitAsync(Timeout);
            var requests = await Task.WhenAll(Enumerable.Range(0, distinctCalls.Length)
                .Select(index => Task.Run<Task>(() =>
                {
                    Task duplicate = RequestMiss(cache, sharedCallback);
                    Check(ReferenceEquals(first, duplicate), "Repeated request did not share the pending task.");
                    return RequestMiss(cache, () => Interlocked.Increment(ref distinctCalls[index]));
                }))).WaitAsync(Timeout);
            Check(downloads == 1 && sharedCalls == 0 && distinctCalls.All(count => count == 0),
                "Pending download was duplicated or a callback ran early.");
            Check(requests.All(pending => ReferenceEquals(first, pending)),
                "Concurrent requests did not share the pending task.");
        }
        finally
        {
            release.TrySetResult(DownloadPng);
            await first.WaitAsync(Timeout);
        }
        Check(downloads == 1 && sharedCalls == 1 && distinctCalls.All(count => count == 1),
            "Expected one download and one invocation per distinct callback.");
        using Bitmap image = await ReadHit(cache, Color.Blue, sharedCallback);
        Check(sharedCalls == 1, "Memory hit invoked the callback.");
        CheckPersisted(directory);
        await Load(Create(directory, UnexpectedBundle, UnexpectedDownload), Color.Blue);
    }

    private async Task<object> CheckBackoff(string directory, Func<int, Task<byte[]>> download)
    {
        int downloads = 0;
        int callbacks = 0;
        Action callback = () => Interlocked.Increment(ref callbacks);
        object cache = Create(directory, _ => null, id =>
        {
            Interlocked.Increment(ref downloads);
            return download(id);
        });
        await RequestMiss(cache, callback).WaitAsync(Timeout);
        Task retry = RequestMiss(cache, callback);
        Check(retry.IsCompletedSuccessfully, "Immediate retry did not complete synchronously during backoff.");
        await retry.WaitAsync(Timeout);
        Check(downloads == 1 && callbacks == 0, "Failed lookup invoked a callback or retried during backoff.");
        return cache;
    }

    private object Create(string directory, Func<int, Stream?> bundle, Func<int, Task<byte[]>> download) =>
        timedConstructor?.Invoke([directory, bundle, download, (Func<long>)(() => now)])
        ?? constructor.Invoke([directory, bundle, download]);

    private Task Request(object cache, Action? callback, out Bitmap? bitmap)
    {
        object?[] arguments = [ResourceId, callback, null];
        var pending = (Task)request.Invoke(cache, arguments)!;
        bitmap = (Bitmap?)arguments[2];
        return pending;
    }

    private Task RequestMiss(object cache, Action callback)
    {
        Task pending = Request(cache, callback, out Bitmap? bitmap);
        Check(bitmap is null, "Expected a cache miss.");
        return pending;
    }

    private async Task Load(object cache, Color expected)
    {
        int calls = 0;
        Action callback = () => Interlocked.Increment(ref calls);
        await RequestMiss(cache, callback).WaitAsync(Timeout);
        using Bitmap image = await ReadHit(cache, expected, callback);
        Check(calls == 1, $"Expected one ready callback, got {calls}.");
    }

    private async Task<Bitmap> ReadHit(object cache, Color expected, Action callback)
    {
        Task pending = Request(cache, callback, out Bitmap? bitmap);
        Check(pending.IsCompletedSuccessfully, "Memory hit did not complete synchronously.");
        await pending.WaitAsync(Timeout);
        if (bitmap is null)
            throw new InvalidOperationException("Expected a cached bitmap.");
        Check(bitmap.GetPixel(0, 0).ToArgb() == expected.ToArgb(), $"Expected {expected.Name} bitmap.");
        return bitmap;
    }

    private static void CheckPersisted(string directory)
    {
        string path = Path.Combine(directory, FileName);
        Check(File.Exists(path) && File.ReadAllBytes(path).SequenceEqual(DownloadPng),
            "Downloaded PNG bytes were not persisted.");
        Check(Directory.EnumerateFileSystemEntries(directory).SequenceEqual(new[] { path }),
            "Successful write left unexpected files.");
    }

    private static Func<int, Stream?> OpenBundle(byte[] payload) =>
        _ => new MemoryStream(payload, writable: false);

    private static Stream? UnexpectedBundle(int id) =>
        throw new InvalidOperationException($"Unexpected bundled lookup for {id}.");

    private static Task<byte[]> UnexpectedDownload(int id) =>
        throw new InvalidOperationException($"Unexpected download for {id}.");

    private static byte[] Png(Color color, int width = 3, bool uniform = false)
    {
        using var bitmap = new Bitmap(width, 3);
        using (Graphics graphics = Graphics.FromImage(bitmap))
            graphics.Clear(color);
        if (!uniform)
            bitmap.SetPixel(width - 1, 2, Color.White);
        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return stream.ToArray();
    }

    private static async Task InDirectory(string name, Func<string, Task> run)
    {
        DirectoryInfo directory = Directory.CreateTempSubdirectory("mimi-bitmap-checks-");
        try
        {
            await run(directory.FullName);
            Console.WriteLine($"PASS {name}");
        }
        catch (Exception error)
        {
            throw new InvalidOperationException($"FAIL {name}", error);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
