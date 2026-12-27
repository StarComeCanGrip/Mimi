namespace MxClient.Core.Behavior;

public readonly record struct HealCandidate(int Index, int HpPercent, int MaxHp, bool Alive, int Hp = 0);
