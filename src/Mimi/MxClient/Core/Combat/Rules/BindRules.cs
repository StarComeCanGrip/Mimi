namespace MxClient.Core.Combat;

internal static class BindRules
{
    internal const byte Status = 13;
    internal const int Duration = 4;
    internal static bool Active(SpiritState pet) => pet.Buffs.Exists(b => b.Id == Status);

    // Keep panel speed unchanged. Round the modified skill priority up once,
    // before comparing the two commands and applying field reversal.
    internal static int Priority(int priority, bool bound) =>
        bound && priority > 0 ? (priority + 1) / 2 : priority;
}
