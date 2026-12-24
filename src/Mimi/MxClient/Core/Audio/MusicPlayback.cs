using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace MxClient.Core.Audio;

internal static class MusicPlayback
{
    // Flash uses the default session. Music needs its own WASAPI session in the same process.
    internal static readonly Guid SessionId = new("cad1d903-6f80-40d1-8b12-2b37189505ef");

    internal static void Play(string path, Action started, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!File.Exists(path))
            throw new FileNotFoundException("找不到随微端附带的音乐文件", path);
        using var source = new MediaFoundationReader(path);
        using var devices = new MMDeviceEnumerator();
        using var output = devices.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        using var client = output.AudioClient;
        var format = source.WaveFormat;
        client.Initialize(AudioClientShareMode.Shared, AudioClientStreamFlags.AutoConvertPcm |
            AudioClientStreamFlags.SrcDefaultQuality | AudioClientStreamFlags.NoPersist,
            TimeSpan.FromMilliseconds(60).Ticks, 0, format, SessionId);
        var render = client.AudioRenderClient;
        int capacity = client.BufferSize;
        var samples = new byte[capacity * format.BlockAlign];

        void Fill(int availableFrames)
        {
            if (availableFrames == 0) return;
            int requiredBytes = availableFrames * format.BlockAlign;
            int filled = 0;
            while (filled < requiredBytes)
            {
                token.ThrowIfCancellationRequested();
                int remaining = requiredBytes - filled;
                int read = source.Read(samples, filled, remaining);
                if (read == 0)
                {
                    source.Position = 0;
                    read = source.Read(samples, filled, remaining);
                    if (read == 0) throw new InvalidDataException("音乐文件没有音频数据");
                }
                filled += read;
            }
            IntPtr buffer = render.GetBuffer(availableFrames);
            Marshal.Copy(samples, 0, buffer, requiredBytes);
            render.ReleaseBuffer(availableFrames, AudioClientBufferFlags.None);
        }

        Fill(capacity);
        token.ThrowIfCancellationRequested();
        client.Start();
        try
        {
            started();
            while (!token.WaitHandle.WaitOne(10))
                Fill(capacity - client.CurrentPadding);
        }
        finally { client.Stop(); }
    }
}
