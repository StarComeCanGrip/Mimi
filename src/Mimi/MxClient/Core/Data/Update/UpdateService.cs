using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Privacy;

namespace MxClient.Core.Data.Update;

public sealed record DatabaseUpdateResult(int Spirits, int Skills, string? BackupDirectory);

/// <summary>Explicit official-data updates; startup/background entry points stay disabled.</summary>
public sealed class UpdateService
{
    private static readonly Lazy<UpdateService> DefaultService = new(() => new UpdateService(DataStore.Default,
        new AngelUpdateClient(angelUrl: "https://res.17roco.qq.com/conf/Angel.config",
            weatherUrl: AngelUpdateClient.DefaultWeatherUrl)));
    private readonly AngelUpdateClient client;
    private readonly Func<DateTimeOffset> clock;
    private readonly UpdateServiceOptions options;

    public static UpdateService Default => DefaultService.Value;
    public UpdateState State { get; private set; } = new();
    public UpdateStatus Status { get; private set; } = new(UpdatePhase.Idle, "尚未更新");
    public event Action<UpdateStatus>? StatusChanged;

    public UpdateService(DataStore store, AngelUpdateClient client, Func<DateTimeOffset>? clock = null, UpdateServiceOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(store);
        this.client = client ?? throw new ArgumentNullException(nameof(client));
        this.clock = clock ?? (() => DateTimeOffset.UtcNow);
        this.options = options ?? new UpdateServiceOptions();
    }

    public void StartBackground(bool force = false) => Report(UpdatePhase.Disabled, LocalTestPrivacy.DisabledMessage);

    public Task<UpdateOutcome> RunAsync(CancellationToken ct = default)
        => Task.FromResult(Report(UpdatePhase.Disabled, LocalTestPrivacy.DisabledMessage));

    public async Task<DatabaseUpdateResult> UpdateDirectoryAsync(string directory, CancellationToken cancellation, IProgress<string>? progress = null)
    {
        cancellation.ThrowIfCancellationRequested();
        directory = Path.GetFullPath(directory);
        Directory.CreateDirectory(Path.GetDirectoryName(directory)!);
        // Multiple client processes can share the same EXE/data directory.
        using var updateLock = new FileStream(directory + ".update.lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
        void Progress(UpdatePhase phase, string message)
        {
            Report(phase, message);
            progress?.Report(message);
        }
        try
        {
            Progress(UpdatePhase.Downloading, "正在下载官方宠物和技能资料…");
            var angel = await client.DownloadAsync(client.AngelUrl, cancellation).ConfigureAwait(false);
            Progress(UpdatePhase.Downloading, "正在下载天气资料…");
            var weather = await client.DownloadAsync(client.WeatherUrl, cancellation).ConfigureAwait(false);
            foreach (var (asset, name) in new[] { (angel, "宠物技能"), (weather, "天气") })
                if (asset.DeclaredLength is > 0 && asset.DeclaredLength != asset.Bytes.LongLength)
                    throw new InvalidDataException(name + "文件字节长度不符");
            cancellation.ThrowIfCancellationRequested();
            Progress(UpdatePhase.Checking, "正在转换并校验数据库…");
            string hash = DataStore.Sha256Bytes(angel.Bytes);
            if (!string.IsNullOrWhiteSpace(options.ExpectedAngelSha256) &&
                !string.Equals(hash, options.ExpectedAngelSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("SHA-256 与预期不符");
            var documents = AngelConfigReader.ReadDocuments(angel.Bytes);
            if (documents.Count != options.RequiredDocuments)
                throw new InvalidDataException($"配置文档 {documents.Count} 份，应为 {options.RequiredDocuments}");
            var tables = CombatTableBuilder.Build(documents, Encoding.UTF8.GetString(weather.Bytes).TrimStart('\ufeff'));
            var counts = ManifestCounts.FromTables(tables);
            string? policyError = DataUpdatePolicy.Check(counts, DataStore.TryCountsForDirectory(directory), tables.WeatherRows, options.RequiredWeatherRows);
            if (policyError != null) throw new InvalidDataException(policyError);
            var manifest = new DataManifest
            {
                SourceVersion = "manual-official-update", SourceUrl = client.AngelUrl, SourceSha256 = hash,
                SourceBytes = angel.Bytes.LongLength, GeneratedAt = clock().ToString("O"), Counts = counts
            };
            Progress(UpdatePhase.Checking, "正在保存数据库…");
            string? backup = DataStore.ReplaceDirectory(directory, tables, manifest, cancellation);
            State.LastSuccessUtc = clock();
            State.LastResult = "updated";
            State.SourceSha256 = hash;
            Progress(UpdatePhase.UpToDate, "数据库已保存");
            return new DatabaseUpdateResult(tables.SpiritRows, tables.SkillRows, backup);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            Report(UpdatePhase.Skipped, "数据库更新已取消");
            throw;
        }
        catch (Exception ex)
        {
            Report(UpdatePhase.Failed, "数据库更新失败", ex.Message);
            throw;
        }
    }

    private UpdateOutcome Report(UpdatePhase phase, string message, string? detail = null)
    {
        Status = new UpdateStatus(phase, message, detail);
        StatusChanged?.Invoke(Status);
        return new UpdateOutcome(phase, message);
    }
}
