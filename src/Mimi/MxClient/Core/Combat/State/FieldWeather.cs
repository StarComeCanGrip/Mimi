namespace MxClient.Core.Combat.State;

internal readonly record struct FieldWeather(int Id, int Remaining)
{
    internal static FieldWeather At(int id, uint endRound, uint round) =>
        id != 0 && endRound > round ? new(id, (int)(endRound - round)) : default;

    internal int ActiveId => Remaining > 0 ? Id : 0;
    internal int DisplayId => ActiveId == 100 ? 0 : ActiveId;
}
