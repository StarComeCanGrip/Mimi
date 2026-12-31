using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

internal sealed class BattleExperienceStore(string? directory = null)
{
	private static readonly JsonSerializerOptions Options = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
	private Task _pending = Task.CompletedTask;
	internal static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mimi", "BattleExperience");

	internal void Enqueue(BattleExperience match)
	{
		_pending = _pending.ContinueWith(_ => Save(match), CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
	}

	internal bool Drain(TimeSpan timeout) => _pending.Wait(timeout);

	private void Save(BattleExperience match)
	{
		try
		{
			string folder = directory ?? Root;
			Directory.CreateDirectory(folder);
			string path = Path.Combine(folder, $"{match.EndedUtc:yyyyMMdd-HHmmssfff}-{match.Outcome}-{Guid.NewGuid():N}.json");
			string temporary = path + ".tmp";
			try
			{
				using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
					JsonSerializer.Serialize(stream, match, Options);
				File.Move(temporary, path);
			}
			finally { File.Delete(temporary); }
		}
		catch (Exception error)
		{
			Trace.TraceWarning("对局经验保存失败：{0}", error.GetType().Name);
		}
	}
}
