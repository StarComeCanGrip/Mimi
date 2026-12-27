using System.Collections.Generic;

namespace MxClient.Core.Pet;

public sealed record SpiritTrainState(bool Ok, string Message, int Times, int Limit, int PetId, int Level,
    long CatchTime, int Intimacy, int Type, IReadOnlyList<int> Attrs, string Raw = "")
{
    public string Describe() => $"ok={Ok} times={Times}/{Limit} pet={PetId} lv={Level} catch={CatchTime} " +
        $"intimacy={Intimacy} type={Type} attrs={string.Join(",", Attrs)}";
}
