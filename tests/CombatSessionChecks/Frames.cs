using MxClient.Core.Combat;

internal static class Frames
{
    public const uint Player = 10000001;
    public const uint Rival = 10000002;

    public static byte[] Start()
    {
        var body = new CombatWriter().I32(0).U16(0).U8(1).U8(1);
        foreach (uint owner in new[] { Player, Rival })
        {
            body.U8(1).U32(owner).U16(0).U8(1).U16(2);
            foreach (uint species in new uint[] { 1, 2 })
            {
                body.U32(species).U8(50).U8(0).U16(100).U16(100)
                    .U16(0).U16(0).Bytes(new byte[24]);
            }
            body.Bytes(new byte[10]);
        }
        return body.Bytes(new byte[168]).ToArray();
    }

    public static byte[] Result(uint round, byte finished = 0, bool knockout = false)
    {
        var body = new CombatWriter().U32(round);
        if (knockout)
        {
            body.U8(2).U32(Rival).U8(1).U8(1).U8(0)
                .U8(1).I16(-100).U16(0).Bytes(new byte[18]);
        }
        return body.U8(3).U8(1).U8(finished).Bytes(new byte[24])
            .U32(Player).Bytes(new byte[12]).U32(Rival).Bytes(new byte[12]).ToArray();
    }

    public static byte[] Replacement(uint owner) =>
        new CombatWriter().U32(owner).U8(1).U8(1).U8(1).U8(2).U16(0).ToArray();
}
