using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class PressureOneHp
{
    public const ushort Drain = 1449;
    public const ushort Armor = 1734;
    public const ushort Spring = 1710;
    public const ushort Chord = 3453;
    public const uint Boss = 117000u;
    public const int GuardianHp = 50;

    public static readonly int[] DrainSpecies;
    public static readonly int[] HealerSpecies;

    public static bool HasSkill(TeamPet pet, ushort skill, int pp = 1)
    {
        return pet.Skills.Any(s => s.Id == skill && s.Pp >= pp);
    }

    public static uint PpItem(IReadOnlyDictionary<uint, int> inventory)
    {
        return new uint[] { 16908290u, 16908294u, 16908291u, 16908295u, 16908292u, 16908296u }
            .FirstOrDefault(id => inventory.TryGetValue(id, out int count) && count > 0);
    }

    public static ushort DrainSkill(TeamPet pet, int minimumPp = 3)
    {
        if (HasSkill(pet, Armor, minimumPp))
            return Armor;
        return HasSkill(pet, Drain, minimumPp) ? Drain : (ushort)0;
    }

    public static bool IsGrass(int[]? features)
    {
        return features == null || features.Length == 0 || features.Any(f => f is 5 or 20);
    }

    public static OneHpHealer? SelectHealer(TeamPet pet, IReadOnlyList<TeamPet> roster, Func<int, int[]?> features)
    {
        if (!(pet.BagHp > 0) || roster.Count != 4 || roster.Select(OneHpPetKey.Of).Distinct().Count() != 4)
            return null;

        TeamPet[] bench = roster.Where(p => OneHpPetKey.Of(p) != OneHpPetKey.Of(pet)).ToArray();
        if (HasSkill(pet, Spring) && bench.All(p => !IsGrass(features(p.Species))))
            return new OneHpHealer(pet, Spring, OneHpHealKind.Spring);
        if (pet.Species == 3244 && HasSkill(pet, Chord) && pet.BagMaxHp.HasValue && ChordAmount(pet.BagMaxHp.Value + GuardianHp) == 50)
            return new OneHpHealer(pet, Chord, OneHpHealKind.Chord);
        return null;
    }

    public static int ChordAmount(int battleMaxHp)
    {
        return battleMaxHp * 15 / 100;
    }

    public static int NextDrainSlot(ushort skill, IReadOnlyList<(int Slot, int Hp)> bench)
    {
        IEnumerable<(int Slot, int Hp)> candidates = skill switch
        {
            Armor => bench.Where(p => p.Hp > 1).OrderByDescending(p => p.Hp).ThenBy(p => p.Slot),
            Drain => bench.Where(p => p.Hp > 1).OrderBy(p => p.Hp).ThenBy(p => p.Slot),
            _ => Enumerable.Empty<(int Slot, int Hp)>()
        };
        return candidates.Select(p => p.Slot).FirstOrDefault();
    }

    public static bool HasExactRoster(IReadOnlyList<TeamPet> actual, IReadOnlyList<OneHpPetKey> desired)
    {
        return actual.Count == desired.Count && actual.OrderBy(p => p.Slot).Select(OneHpPetKey.Of).SequenceEqual(desired);
    }

    internal static async Task<ushort?> ReadSettledHpAsync(OneHpPetKey goal, OneHpPetKey[] roster, Func<CancellationToken, Task<TeamPet[]>> read, CancellationToken ct)
    {
        async Task<ushort?> ReadOnceAsync()
        {
            TeamPet[] team = await read(ct);
            if (!HasExactRoster(team, roster))
                throw new InvalidOperationException("脱战后队伍已变化，请核对背包。");
            return team.Single(p => OneHpPetKey.Of(p) == goal).BagHp;
        }

        ushort? hp = await ReadOnceAsync();
        if (hp == 1)
            return hp;
        await Task.Delay(300, ct);
        return await ReadOnceAsync();
    }

    static PressureOneHp()
    {
        MainObfuscationRuntime.y9vKDXS2hFZ();
        DrainSpecies = new int[6] { 2831, 2830, 2166, 2213, 2330, 2604 };
        HealerSpecies = new int[17]
        {
            2344, 2445, 2746, 2747, 2804, 2816, 2823, 2892, 2893, 2991,
            3040, 3243, 3283, 3312, 3380, 3382, 3244
        };
    }
}
