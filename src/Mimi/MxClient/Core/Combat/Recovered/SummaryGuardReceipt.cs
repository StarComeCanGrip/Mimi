namespace MxClient.Core.Combat.Recovered;

internal readonly record struct SummaryGuardReceipt(uint Skill, uint EndsAt, bool Exact, bool FromThoughtModel = false);
