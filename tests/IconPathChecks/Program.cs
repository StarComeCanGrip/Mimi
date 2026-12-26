using System.Collections.Concurrent;
using System.Drawing.Imaging;
using System.Reflection;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: IconPathChecks <path-to-Mimi.dll>");
    return 2;
}

Type cacheType = Assembly.LoadFrom(Path.GetFullPath(args[0]))
    .GetType("MxClient.Core.Resources.IconPathCache", throwOnError: true)!;
string root = Directory.CreateTempSubdirectory("Mimi.IconPathChecks-").FullName;
try
{
    using var bitmap = new Bitmap(2, 2);
    bitmap.SetPixel(1, 1, Color.Red);
    using var stream = new MemoryStream();
    bitmap.Save(stream, ImageFormat.Bmp);
    byte[] image = stream.ToArray();

    await CheckLocalAsync();
    await CheckInflightAsync();
    await CheckRetriesAsync();
    Console.WriteLine("IconPathCache checks passed.");
    return 0;

    async Task CheckLocalAsync()
    {
        string directory = NewDirectory("local");
        var downloads = new ConcurrentQueue<string>();
        int callbackCount = 0;
        Action ready = () => Interlocked.Increment(ref callbackCount);
        var cache = new CacheProbe(cacheType, directory, key =>
        {
            downloads.Enqueue(key);
            return Task.FromResult(image);
        }, () => 0);

        Equal(null, cache.GetOrRequest(7, null, ready, false), "local-only miss");
        Equal(null, cache.RequestSkin(0, 1, ready), "zero skin id");
        Equal(null, cache.RequestSkin(7, 0, ready), "zero skin number");
        string path = Path.Combine(directory, "007-.png");
        File.WriteAllBytes(path, image);
        Equal(path, cache.GetOrRequest(7, " ", ready, false), "synchronous local hit with BMP bytes");
        File.Delete(path);
        Equal(path, cache.Cached("007-.PNG"), "memory hit after disk removal");
        Equal(path, cache.GetOrRequest(7, null, ready), "synchronous memory hit");
        Equal("007-.png", cache.RequestBase(7, null, ready), "default key on memory hit");
        await cache.IdleAsync();
        Equal(0, callbackCount, "local-only and memory requests do not notify");
        Equal(0, downloads.Count, "local-only and memory requests do not download");

        string queuedPath = Path.Combine(directory, "bundled.png");
        File.WriteAllBytes(queuedPath, image);
        Equal("bundled.png", cache.RequestBase(8, "folder/bundled", ready), "missing extension appended");
        await cache.IdleAsync();
        Equal(queuedPath, cache.Cached("bundled.png"), "queued local hit publishes path");
        Equal(1, callbackCount, "queued local hit notifies");
        Equal(0, downloads.Count, "queued local hit avoids download");
    }

    async Task CheckInflightAsync()
    {
        string directory = NewDirectory("inflight");
        string path = Path.Combine(directory, "portrait.PNG");
        File.WriteAllBytes(path, [1, 2, 3]);
        var started = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        int downloadCount = 0;
        int callbackCount = 0;
        int resolvedCount = 0;
        int localOnlyCount = 0;
        var cache = new CacheProbe(cacheType, directory, key =>
        {
            Interlocked.Increment(ref downloadCount);
            started.TrySetResult(key);
            return release.Task;
        }, () => 0);
        Action ready = () =>
        {
            Interlocked.Increment(ref callbackCount);
            if (cache.Cached("PORTRAIT.png") == path && File.ReadAllBytes(path).SequenceEqual(image))
                Interlocked.Increment(ref resolvedCount);
        };

        try
        {
            Equal(null, cache.GetOrRequest(9, "icons/portrait.PNG", ready), "corrupt local file queues download");
            Equal("portrait.PNG", await started.Task.WaitAsync(TimeSpan.FromSeconds(10)), "download receives filename and original case");
            Equal(null, cache.Cached("portrait.PNG"), "pending download has no published path");
            await Task.WhenAll(Enumerable.Range(0, 12).Select(index => Task.Run(() =>
                Equal("PORTRAIT.png", cache.RequestBase(10 + index, "PORTRAIT.png", ready), "concurrent request returns key"))));
            Equal(null, cache.GetOrRequest(9, "portrait.PNG", () => Interlocked.Increment(ref localOnlyCount), false), "local-only request does not join pending download");
            Equal("portrait.PNG", cache.RequestBase(9, "portrait.PNG", () => throw new InvalidOperationException()), "throwing callback registration");
            Equal("portrait.PNG", cache.RequestBase(9, "portrait.PNG", () => Interlocked.Increment(ref callbackCount)), "distinct callback registration");
            Equal(0, callbackCount, "callbacks wait for publication");
        }
        finally
        {
            release.TrySetResult(image);
            await cache.IdleAsync();
        }

        Equal(1, downloadCount, "one download across callers and filename casing");
        Equal(2, callbackCount, "equal delegates coalesce and distinct callbacks survive an exception");
        Equal(1, resolvedCount, "callback sees published path and replacement bytes");
        Equal(0, localOnlyCount, "local-only callback was not registered");
        Equal(1, Directory.GetFiles(directory).Length, "temporary file cleaned up");
    }

    async Task CheckRetriesAsync()
    {
        string directory = NewDirectory("retry");
        const string skinKey = "100422-.png";
        const string baseKey = "042-.png";
        long now = 1000;
        var attempts = new ConcurrentDictionary<string, int>();
        int callbackCount = 0;
        Action ready = () => Interlocked.Increment(ref callbackCount);
        int unexpectedCallbacks = 0;
        Action failedReady = () => Interlocked.Increment(ref unexpectedCallbacks);
        var cache = new CacheProbe(cacheType, directory, key => Task.FromResult(
            attempts.AddOrUpdate(key, 1, (_, count) => count + 1) == 1 ? new byte[] { 1, 2, 3 } : image),
            () => Interlocked.Read(ref now));

        Equal(skinKey, cache.RequestSkin(42, 3, failedReady), "skin filename formula");
        Equal(baseKey, cache.RequestBase(42, null, failedReady), "base filename formula");
        await cache.IdleAsync();
        Equal(null, cache.Cached(skinKey), "invalid skin bytes not published");
        Equal(null, cache.Cached(baseKey), "invalid base bytes not published");
        Equal(0, Directory.GetFiles(directory).Length, "invalid bytes not persisted");

        Equal(baseKey, cache.RequestBase(42, null, ready), "base retry at same clock tick");
        Interlocked.Exchange(ref now, 60999);
        Equal(skinKey, cache.RequestSkin(42, 3, failedReady), "skin key during cooldown");
        await cache.IdleAsync();
        Equal(2, attempts[baseKey], "base retries without cooldown");
        Equal(1, attempts[skinKey], "skin cooldown blocks download through 59999 ms");
        Equal(1, callbackCount, "base retry notified");

        Interlocked.Exchange(ref now, 61000);
        Equal(skinKey, cache.RequestSkin(42, 3, ready), "skin retry at cooldown deadline");
        await cache.IdleAsync();
        Equal(2, attempts[skinKey], "skin retries at 60000 ms");
        Equal(Path.Combine(directory, skinKey), cache.Cached(skinKey), "skin retry publishes path");
        Equal(2, callbackCount, "successful retries notify");
        Equal(0, unexpectedCallbacks, "failed and cooling requests never notify");
    }
}
finally
{
    Directory.Delete(root, recursive: true);
}

string NewDirectory(string name) => Directory.CreateDirectory(Path.Combine(root, name)).FullName;

static void Equal<TValue>(TValue expected, TValue actual, string scenario)
{
    if (!EqualityComparer<TValue>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"{scenario}: expected '{expected}', got '{actual}'.");
}

sealed class CacheProbe
{
    private const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.NonPublic;
    private readonly Type cacheType;
    private readonly object instance;

    internal CacheProbe(Type cacheType, string directory, Func<string, Task<byte[]>> download, Func<long> clock)
    {
        this.cacheType = cacheType;
        instance = cacheType.GetConstructor(InstanceMembers, null,
            [typeof(string), typeof(Func<string, Task<byte[]>>), typeof(Func<long>)], null)!
            .Invoke([directory, download, clock]);
    }

    internal string RequestBase(int id, string? iconSrc, Action ready) =>
        (string)Invoke("RequestBaseIcon", id, iconSrc, ready)!;

    internal string? RequestSkin(uint id, ushort skin, Action ready) =>
        (string?)Invoke("RequestSkinIcon", id, skin, ready);

    internal string? Cached(string key) => (string?)Invoke("GetCachedPath", key);

    internal string? GetOrRequest(int id, string? iconSrc, Action ready, bool allowDownload = true) =>
        (string?)Invoke("GetOrRequestPath", id, iconSrc, ready, allowDownload);

    internal Task IdleAsync() => ((Task)Invoke("WhenIdleAsync")!).WaitAsync(TimeSpan.FromSeconds(10));

    private object? Invoke(string method, params object?[] arguments) =>
        cacheType.GetMethod(method, InstanceMembers)!.Invoke(instance, arguments);
}
