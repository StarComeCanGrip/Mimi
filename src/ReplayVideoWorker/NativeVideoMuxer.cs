using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

internal static class NativeVideoMuxer
{
    // Receives hardware-encoded H.264. FFmpeg only packages it; it does not re-encode.
    internal static async Task Run(string path, int port, string ffmpeg)
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();
        Console.WriteLine("Encoder ready");
        var context = await listener.GetContextAsync();
        using var socket = (await context.AcceptWebSocketAsync(null)).WebSocket;
        var start = new ProcessStartInfo(ffmpeg) { UseShellExecute = false, RedirectStandardInput = true, CreateNoWindow = true };
        foreach (var arg in new[] { "-hide_banner", "-loglevel", "error", "-y", "-r", "24", "-f", "h264",
                     // WebCodecs encodes canvas RGB as full-range YUV without saying so; untagged, players crush dark tones.
                     "-i", "pipe:0", "-c:v", "copy", "-bsf:v", "h264_metadata=video_full_range_flag=1", "-movflags", "+faststart", Path.GetFullPath(path) })
            start.ArgumentList.Add(arg);
        using var mux = Process.Start(start);
        try
        {
            var bytes = new byte[8 * 1024 * 1024];
            int frames = 0;
            var clock = Stopwatch.StartNew();
            while (true)
            {
                int offset = 0;
                WebSocketReceiveResult message;
                do
                {
                    if (offset == bytes.Length) throw new IOException("Encoded message exceeds 8 MB");
                    message = await socket.ReceiveAsync(new ArraySegment<byte>(bytes, offset, bytes.Length - offset), CancellationToken.None);
                    offset += message.Count;
                } while (!message.EndOfMessage);
                if (message.MessageType == WebSocketMessageType.Text)
                {
                    string report = Encoding.UTF8.GetString(bytes, 0, offset);
                    using var json = JsonDocument.Parse(report);
                    var root = json.RootElement;
                    if (!root.GetProperty("status").GetString().StartsWith("complete") ||
                        root.GetProperty("events").GetInt32() != root.GetProperty("total").GetInt32() || frames == 0)
                        throw new IOException("Playback did not finish");
                    mux.StandardInput.Close();
                    await mux.WaitForExitAsync();
                    if (mux.ExitCode != 0) throw new IOException("MP4 mux failed");
                    File.WriteAllText(Path.ChangeExtension(path, ".json"), report);
                    string result = $"{{\"frames\":{frames},\"seconds\":{clock.Elapsed.TotalSeconds.ToString(CultureInfo.InvariantCulture)}}}";
                    await socket.SendAsync(Encoding.UTF8.GetBytes(result), WebSocketMessageType.Text, true, CancellationToken.None);
                    Console.WriteLine(result);
                    return;
                }
                if (message.MessageType != WebSocketMessageType.Binary)
                    throw new IOException("Stream closed before playback finished");
                await mux.StandardInput.BaseStream.WriteAsync(bytes.AsMemory(0, offset));
                frames++;
            }
        }
        finally
        {
            if (!mux.HasExited) mux.Kill();
        }
    }
}
