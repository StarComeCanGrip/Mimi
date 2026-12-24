using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Mimi.Deobfuscation;


namespace MxClient.Core.Update;

public static class UpdateThrottle
{
	public sealed class State
	{

		public string SnoozedVersion { get; set; }

		public string LastAutoDate { get; set; }

		public string LastAutoVersion { get; set; }

		public State()
		{
			this.SnoozedVersion = "";
			this.LastAutoDate = "";
			this.LastAutoVersion = "";
		}

		static State()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[SpecialName]
	private static string mSCyUHhWIJN()
	{
		int num = 1;
		string text = default(string);
		while (true)
		{
			switch (num)
			{
			case 989:
				continue;
			case 1:
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");
				break;
			}
			break;
		}
		try
		{
			Directory.CreateDirectory(text);
		}
		catch
		{
		}
		return Path.Combine(text, "update_state.json");
	}

	public static State Load()
	{
		try
		{
			if (!File.Exists(mSCyUHhWIJN()))
			{
				return new State();
			}
			return JsonSerializer.Deserialize<State>(File.ReadAllText(mSCyUHhWIJN())) ?? new State();
		}
		catch
		{
			return new State();
		}
	}

	public static void Save(State state)
	{
		try
		{
			File.WriteAllText(mSCyUHhWIJN(), JsonSerializer.Serialize(state));
		}
		catch
		{
		}
	}

	public static bool ShouldPrompt(string version, out string reason)
	{
		State state = Load();
		string text = DateTime.Now.ToString("yyyy-MM-dd");
		if (!string.IsNullOrEmpty(version) && state.SnoozedVersion == version)
		{
			reason = "用户选择稍后";
			return false;
		}
		if (!(state.LastAutoDate == text) || !(state.LastAutoVersion == version))
		{
			reason = "";
			return true;
		}
		reason = "今天已自动更新过一次";
		return false;
	}

	public static void Snooze(string version)
	{
		State state = Load();
		state.SnoozedVersion = version ?? "";
		Save(state);
	}

	public static void MarkAuto(string version)
	{
		State state = Load();
		state.LastAutoDate = DateTime.Now.ToString("yyyy-MM-dd");
		state.LastAutoVersion = version ?? "";
		state.SnoozedVersion = "";
		Save(state);
	}

	static UpdateThrottle()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
