using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace MxClient.Core.Resources;

internal static class PetIconCache
{
    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(12) };
    internal static IconPathCache Shared { get; } = new(Path.Combine(AppConfig.OwnDir, "icons"),
        file => Client.GetByteArrayAsync("https://res.17roco.qq.com/res/combat/icons/" + Uri.EscapeDataString(file)),
        () => Environment.TickCount64);
}

internal sealed class IconPathCache
{
    private sealed class Request
    {
        internal readonly HashSet<Action> Callbacks = new();
        internal Task Loading = Task.CompletedTask;
    }

    private readonly string _directory;
    private readonly Func<string, Task<byte[]>> _download;
    private readonly Func<long> _clock;
    private readonly ConcurrentDictionary<string, string> _paths = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Request> _pending = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, long> _retryAfter = new(StringComparer.OrdinalIgnoreCase);

    internal IconPathCache(string directory, Func<string, Task<byte[]>> download, Func<long> clock)
    {
        _directory = directory;
        _download = download;
        _clock = clock;
    }

    internal string? GetCachedPath(string key) => _paths.TryGetValue(key, out var path) ? path : null;

    internal string RequestBaseIcon(int id, string? iconSrc, Action onReady)
    {
        string key = BaseKey(id, iconSrc);
        if (!_paths.ContainsKey(key)) Queue(key, onReady, checkDisk: true);
        return key;
    }

    internal string? RequestSkinIcon(uint id, ushort skin, Action onReady)
    {
        if (id == 0 || skin == 0) return null;
        string key = FormattableString.Invariant($"{100000 + (long)id * 10 + skin - 1}-.png");
        if (!_paths.ContainsKey(key)) Queue(key, onReady, checkDisk: true, skin: true);
        return key;
    }

    internal string? GetOrRequestPath(int id, string? iconSrc, Action onReady, bool allowDownload = true)
    {
        string key = BaseKey(id, iconSrc);
        if (_paths.TryGetValue(key, out var path)) return path;
        lock (_pending)
        {
            if (_paths.TryGetValue(key, out path)) return path;
            if (_pending.TryGetValue(key, out var request))
            {
                if (allowDownload) request.Callbacks.Add(onReady);
                return null;
            }
        }
        path = Path.Combine(_directory, key);
        if (IsValidFile(path)) return _paths.GetOrAdd(key, path);
        if (allowDownload) Queue(key, onReady, checkDisk: false);
        return GetCachedPath(key);
    }

    private static string BaseKey(int id, string? iconSrc)
    {
        string file = string.IsNullOrWhiteSpace(iconSrc) ? $"{id:D3}-.png" : Path.GetFileName(iconSrc);
        return file.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? file : file + ".png";
    }

    private void Queue(string key, Action callback, bool checkDisk, bool skin = false)
    {
        lock (_pending)
        {
            if (_paths.ContainsKey(key)) return;
            if (_pending.TryGetValue(key, out var existing))
            {
                existing.Callbacks.Add(callback);
                return;
            }
            if (skin && _retryAfter.TryGetValue(key, out long deadline))
            {
                if (_clock() < deadline) return;
                _retryAfter.Remove(key);
            }
            var request = new Request();
            request.Callbacks.Add(callback);
            _pending.Add(key, request);
            request.Loading = Task.Run(() => ResolveAsync(key, request, checkDisk, skin));
        }
    }

    private async Task ResolveAsync(string key, Request request, bool checkDisk, bool skin)
    {
        try
        {
            string path = Path.Combine(_directory, key);
            if (!_paths.ContainsKey(key) && (!checkDisk || !IsValidFile(path)))
            {
                byte[] bytes = await _download(key).ConfigureAwait(false);
                using (var source = new MemoryStream(bytes, writable: false)) Validate(source);
                await ImageCacheFile.WriteAsync(path, bytes).ConfigureAwait(false);
            }
            Action[] callbacks;
            lock (_pending)
            {
                _paths[key] = path;
                callbacks = request.Callbacks.ToArray();
            }
            foreach (var callback in callbacks)
            {
                try { callback(); }
                catch (Exception error) { Trace.WriteLine(error.Message); }
            }
        }
        catch (Exception error)
        {
            if (skin) lock (_pending) _retryAfter[key] = _clock() + 60_000;
            Trace.WriteLine(error.Message);
        }
        finally
        {
            lock (_pending) _pending.Remove(key);
        }
    }

    internal Task WhenIdleAsync()
    {
        lock (_pending) return Task.WhenAll(_pending.Values.Select(request => request.Loading));
    }

    private static bool IsValidFile(string path)
    {
        if (!File.Exists(path)) return false;
        try
        {
            using var source = File.OpenRead(path);
            Validate(source);
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException
            or System.Runtime.InteropServices.ExternalException or OutOfMemoryException)
        {
            return false;
        }
    }

    private static void Validate(Stream source)
    {
        using var image = Image.FromStream(source, useEmbeddedColorManagement: false, validateImageData: true);
    }
}
