using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace MxClient.Core.Resources;

internal sealed class AsyncBitmapCache
{
    private sealed class Entry
    {
        internal Bitmap? Image;
        internal Task Loading = Task.CompletedTask;
        internal long RetryAfter;
        internal readonly HashSet<Action> Callbacks = new();
    }

    private readonly string _directory;
    private readonly Func<int, Stream?> _openBundled;
    private readonly Func<int, Task<byte[]>> _download;
    private readonly Func<long> _clock;
    private readonly Dictionary<int, Entry> _entries = new();

    public AsyncBitmapCache(string directory, Func<int, Stream?> openBundled, Func<int, Task<byte[]>> download)
        : this(directory, openBundled, download, () => Environment.TickCount64) { }

    internal AsyncBitmapCache(string directory, Func<int, Stream?> openBundled, Func<int, Task<byte[]>> download, Func<long> clock)
    {
        _directory = directory;
        _openBundled = openBundled;
        _download = download;
        _clock = clock;
    }

    internal Task Request(int id, Action? onReady, out Bitmap? image)
    {
        lock (_entries)
        {
            if (!_entries.TryGetValue(id, out var entry)) _entries[id] = entry = new Entry();
            image = entry.Image;
            if (image != null || _clock() < entry.RetryAfter) return Task.CompletedTask;
            if (onReady != null) entry.Callbacks.Add(onReady);
            if (entry.Loading.IsCompleted) entry.Loading = Task.Run(() => ResolveAsync(id, entry));
            return entry.Loading;
        }
    }

    private async Task ResolveAsync(int id, Entry entry)
    {
        string path = Path.Combine(_directory, id + "_small.png");
        var image = ReadPng(() => File.OpenRead(path)) ?? ReadPng(() => _openBundled(id));
        if (image == null)
        {
            try
            {
                byte[] bytes = await _download(id).ConfigureAwait(false);
                image = ReadPng(() => new MemoryStream(bytes, writable: false));
                if (image != null) await ImageCacheFile.WriteAsync(path, bytes).ConfigureAwait(false);
            }
            catch (Exception error) when (error is HttpRequestException or OperationCanceledException or IOException or UnauthorizedAccessException)
            {
            }
        }

        Action[] callbacks;
        lock (_entries)
        {
            entry.Image = image;
            if (image == null) entry.RetryAfter = _clock() + 30_000;
            callbacks = entry.Callbacks.ToArray();
            entry.Callbacks.Clear();
        }
        if (image == null) return;
        foreach (var callback in callbacks)
        {
            try { callback(); }
            catch (InvalidOperationException) { }
        }
    }

    private static Bitmap? ReadPng(Func<Stream?> open)
    {
        try
        {
            using var stream = open();
            if (stream == null) return null;
            using var image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
            if (image.RawFormat.Guid != ImageFormat.Png.Guid || image.Width <= 1 || image.Height <= 1) return null;
            using var bitmap = new Bitmap(image);
            var first = bitmap.GetPixel(0, 0);
            for (int row = 0; row < bitmap.Height; row++)
            for (int column = 0; column < bitmap.Width; column++)
            {
                var pixel = bitmap.GetPixel(column, row);
                if (pixel != first && (pixel.A != 0 || first.A != 0)) return (Bitmap)bitmap.Clone();
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or ExternalException or OutOfMemoryException)
        {
        }
        return null;
    }
}
