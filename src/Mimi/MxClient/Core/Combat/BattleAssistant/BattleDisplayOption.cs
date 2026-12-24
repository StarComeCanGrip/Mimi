using System;

namespace MxClient.Core.Combat.Recovered;

internal sealed record BattleDisplayOption(string Id, string Name, BattleDisplayCategory Category, string Tip,
	Func<AppConfig, bool> Read, Action<AppConfig, bool> Write, params string[] Keys);
