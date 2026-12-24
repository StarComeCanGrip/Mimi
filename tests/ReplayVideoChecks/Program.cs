using System.Diagnostics;
using System.Text.Json;
using System.Runtime.InteropServices;
using MxClient.Core.Media;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args[0] == "--inspect")
        {
            using var capture = OpenVideo(args[1]);
            int total = capture.FrameCount;
            byte[]? previous = null;
            using var sheet = new Bitmap(960, 600);
            using var graphics = Graphics.FromImage(sheet);
            graphics.Clear(Color.Black);
            using var font = new Font("Arial", 10);
            int[] positions = Enumerable.Range(0, 6).Select(i => (int)((long)Math.Max(0, total - 1) * i / 5)).ToArray();
            int decoded = 0, changed = 0, nextSample = 0;
            while (capture.Read(out var frame))
            {
                if (previous != null && frame.Zip(previous, (a, b) => Math.Abs(a - b)).Average() > 0.1) changed++;
                previous = (byte[])frame.Clone();
                if (nextSample < positions.Length && decoded == positions[nextSample])
                {
                    using var sample = new Bitmap(480, 180, PixelFormat.Format24bppRgb);
                    var pixels = sample.LockBits(new Rectangle(0, 0, 480, 180), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                    try { Marshal.Copy(frame, 0, pixels.Scan0, frame.Length); }
                    finally { sample.UnlockBits(pixels); }
                    graphics.DrawImageUnscaled(sample, nextSample % 2 * 480, nextSample / 2 * 200);
                    graphics.DrawString(TimeSpan.FromSeconds(decoded / capture.Fps).ToString(@"mm\:ss"), font, Brushes.White,
                        nextSample % 2 * 480 + 8, nextSample / 2 * 200 + 181);
                    nextSample++;
                }
                decoded++;
            }
            if (decoded != total || total == 0 || changed == 0)
                throw new Exception("Video is incomplete, empty, or contains no changing frames.");
            sheet.Save(Path.ChangeExtension(args[2], ".jpg"), ImageFormat.Jpeg);
            string inspection = JsonSerializer.Serialize(new { video = Path.GetFullPath(args[1]), frames = decoded,
                changedFrames = changed, width = capture.FrameWidth, height = capture.FrameHeight,
                fps = capture.Fps, durationSeconds = decoded / capture.Fps, bytes = new FileInfo(args[1]).Length },
                new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(args[2], inspection);
            Console.WriteLine(inspection);
            return;
        }
        string output = Path.GetFullPath(args[0]);
        Directory.CreateDirectory(output);
        if (args.Length >= 2)
        {
            using var stop = new CancellationTokenSource(TimeSpan.FromMinutes(args.Length >= 3 ? 20 : 0.05));
            using var signal = new System.Threading.Timer(_ =>
            {
                if (args.Length >= 3 && File.Exists(args[2])) stop.Cancel();
            }, null, 0, 200);
            string video = Path.Combine(output, args.Length >= 3 ? "full-battle.mp4" : "flash-window-sample.mp4");
            int frames = WindowVideoRecorder.Record((nint)long.Parse(args[1]), video, 24, 1280, 720,
                () => Console.WriteLine("Recording started."), stop.Token);
            string report = JsonSerializer.Serialize(Inspect(video, frames));
            File.WriteAllText(Path.ChangeExtension(video, ".json"), report);
            Console.WriteLine(report);
            return;
        }
        using var form = new Form
        {
            Text = "Replay video encoder verification",
            ClientSize = new System.Drawing.Size(321, 241),
            BackColor = System.Drawing.Color.Red,
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            Location = new System.Drawing.Point(-2000, -2000)
        };
        Exception? failure = null;
        form.Shown += async (_, _) =>
        {
            try
            {
                nint window = form.Handle;
                string video = Path.Combine(output, "中文 路径-红绿.mp4");
                using var stop = new CancellationTokenSource();
                var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var timer = Stopwatch.StartNew();
                var task = Task.Run(() => WindowVideoRecorder.Record(window, video, 24, 320, 240,
                    () => started.TrySetResult(), stop.Token));
                if (await Task.WhenAny(started.Task, task) == task)
                    await task;
                await Task.Delay(500);
                form.BackColor = System.Drawing.Color.Lime;
                form.Refresh();
                await Task.Delay(500);
                stop.Cancel();
                int frames = await task;
                double elapsed = timer.Elapsed.TotalSeconds;
                var result = Inspect(video, frames);
                using var capture = OpenVideo(video);
                capture.Read(out var image);
                var red = Mean(image);
                var green = red;
                while (capture.Read(out image)) green = Mean(image);
                if (red[2] < 180 || red[1] > 50 || green[1] < 180 || green[2] > 50)
                    throw new Exception("Decoded video did not preserve the window's red-to-green change.");
                if (Math.Abs(frames / 24.0 - elapsed) > 0.5)
                    throw new Exception("Video timing does not match elapsed recording time.");

                bool invalidRejected = false;
                try { WindowVideoRecorder.Record(0, Path.Combine(output, "invalid.mp4"), 24, 320, 240, () => { }, CancellationToken.None); }
                catch (IOException) { invalidRejected = true; }
                if (!invalidRejected || File.Exists(Path.Combine(output, "invalid.mp4")))
                    throw new Exception("Invalid window must fail without creating a video.");

                using var resizeStop = new CancellationTokenSource();
                var resizeReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var resizeTask = Task.Run(() => WindowVideoRecorder.Record(window, Path.Combine(output, "resized.partial.mp4"),
                    24, 320, 240, () => resizeReady.TrySetResult(), resizeStop.Token));
                if (await Task.WhenAny(resizeReady.Task, resizeTask) == resizeTask)
                    await resizeTask;
                form.ClientSize = new System.Drawing.Size(400, 300);
                bool resizeRejected = false;
                try { await resizeTask.WaitAsync(TimeSpan.FromSeconds(5)); }
                catch (IOException) { resizeRejected = true; }
                finally { resizeStop.Cancel(); }
                if (!resizeRejected)
                    throw new Exception("Window resize must stop recording instead of writing distorted frames.");
                string report = JsonSerializer.Serialize(new { result, invalidRejected, resizeRejected,
                    red, green },
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(Path.Combine(output, "checks.json"), report);
                Console.WriteLine(report);
            }
            catch (Exception ex) { failure = ex; }
            finally { form.Close(); }
        };
        Application.Run(form);
        if (failure != null)
            throw failure;
    }

    private static object Inspect(string video, int expectedFrames)
    {
        using var capture = OpenVideo(video);
        int frames = 0;
        while (capture.Read(out _)) frames++;
        if (frames != expectedFrames || frames == 0)
            throw new Exception($"Decoded {frames} frames, expected {expectedFrames}.");
        int width = (int)capture.FrameWidth, height = (int)capture.FrameHeight;
        if (width % 2 != 0 || height % 2 != 0)
            throw new Exception("MP4 dimensions must be even.");
        return new { video, frames, width, height, fps = capture.Fps, bytes = new FileInfo(video).Length };
    }

    private static double[] Mean(byte[] pixels)
    {
        var sums = new double[3];
        for (int i = 0; i < pixels.Length; i++) sums[i % 3] += pixels[i];
        return sums.Select(value => value / (pixels.Length / 3)).ToArray();
    }

    private static VideoReader OpenVideo(string path) => new(path);

    private sealed class VideoReader : IDisposable
    {
        private readonly Process decoder;
        private readonly Task<string> errors;
        private readonly byte[] pixels = new byte[480 * 180 * 3];
        public int FrameCount { get; }
        public int FrameWidth { get; }
        public int FrameHeight { get; }
        public double Fps { get; }

        public VideoReader(string path)
        {
            using var probe = Start("-hide_banner", "-nostats", "-i", Path.GetFullPath(path),
                "-map", "0:v:0", "-c:v", "copy", "-progress", "pipe:1", "-f", "null", "-");
            var diagnostics = probe.StandardError.ReadToEndAsync();
            string progress = probe.StandardOutput.ReadToEnd();
            probe.WaitForExit();
            string details = diagnostics.GetAwaiter().GetResult();
            if (probe.ExitCode != 0) throw new IOException(details);
            var stream = Regex.Match(details, @"Video: [^\r\n]*?, (\d+)x(\d+)[^\r\n]*? ([\d.]+) fps");
            if (!stream.Success) throw new IOException("Missing video dimensions/frame rate: " + details);
            FrameWidth = int.Parse(stream.Groups[1].Value);
            FrameHeight = int.Parse(stream.Groups[2].Value);
            Fps = double.Parse(stream.Groups[3].Value, CultureInfo.InvariantCulture);
            FrameCount = int.Parse(Regex.Matches(progress, @"(?m)^frame=(\d+)")[^1].Groups[1].Value);
            decoder = Start("-v", "error", "-xerror", "-i", Path.GetFullPath(path), "-map", "0:v:0",
                "-vf", "scale=480:180", "-pix_fmt", "bgr24", "-f", "rawvideo", "pipe:1");
            errors = decoder.StandardError.ReadToEndAsync();
        }

        public bool Read(out byte[] image)
        {
            image = pixels;
            int read = decoder.StandardOutput.BaseStream.Read(pixels);
            if (read > 0)
            {
                decoder.StandardOutput.BaseStream.ReadExactly(pixels.AsSpan(read));
                return true;
            }
            decoder.WaitForExit();
            if (decoder.ExitCode != 0) throw new IOException(errors.GetAwaiter().GetResult());
            return false;
        }

        private static Process Start(params string[] arguments)
        {
            var start = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "replay-video", "ffmpeg.exe"))
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true,
                RedirectStandardError = true, StandardErrorEncoding = Encoding.UTF8
            };
            foreach (string argument in arguments) start.ArgumentList.Add(argument);
            return Process.Start(start)!;
        }

        public void Dispose()
        {
            if (!decoder.HasExited) decoder.Kill(entireProcessTree: true);
            decoder.WaitForExit();
            decoder.Dispose();
        }
    }
}
