using System.Collections.Generic;

namespace MxClient.Core.Pet;

public sealed record SpiritTrainUseResult(bool Ok, string Message, int Score, int Intimacy,
    IReadOnlyList<int> Attrs, int Num, string Raw);
