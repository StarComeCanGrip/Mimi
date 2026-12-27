using System.Collections;
using System.Reflection;
using System.Text;

sealed partial class Program
{
    void CheckAttacks()
    {
        var weather2684 = Query("HasWeather2684", "R9nHDm9Mgi4");
        var hit1805 = Query("HasHit1805", "O6gHDthHPC4");
        var heal2134 = Query("HasHeal2134", "sudHDCQYNIJ");
        var shift = Query("HasDefenseShift", "iw1HDh6SkMv");
        var thought = Query("HasThoughtWeather", "bS9HDRgDG7c");
        var hit2105 = Query("HasHit2105", "uJeHD9qdSCR");
        var guard2997 = Query("HasGuard2997", "z8BHDkR6kBM");
        var recovery3673 = Query("HasRecovery3673", "IKCHDpgPRS6");
        var sameDamage = Query("SameDamageType", "aa1HDsuIWdC");
        var attackType = hit1805.GetParameters()[0].ParameterType;
        var affects = attackType.GetProperty("AttackAffects")!;
        var affectType = affects.PropertyType.GetGenericArguments().Single();
        var rows = new StringBuilder();
        int count = 0, matches = 0;

        object Attack(uint skill, byte weather = 0, byte background = 0, ushort mask = 0,
            bool hurt = true, bool miss = false, bool shaut = true, byte type = 1)
        {
            var attack = Activator.CreateInstance(attackType)!;
            Set(attack, "SkillId", skill);
            Set(attack, "SkillType", type);
            Set(attack, "OffenseId", 101u);
            Set(attack, "OffenseIndex", (byte)2);
            Set(attack, "DefenseId", 202u);
            Set(attack, "DefenseIndex", (byte)3);
            Set(attack, "Weather", weather);
            Set(attack, "SkillBgFlag", background);
            Set(attack, "MyImbuff", mask);
            Set(attack, "IsHurt", hurt);
            Set(attack, "IsMiss", miss);
            Set(attack, "IsShaut", shaut);
            return attack;
        }

        void Affect(object attack, short hp, byte hits = 1, uint owner = 101, byte index = 2, bool allHp = false,
            short physical = 0, short magical = 0, bool pp = false)
        {
            var affect = Activator.CreateInstance(affectType)!;
            Set(affect, "Id", owner);
            Set(affect, "Index", index);
            Set(affect, "HasAllHp", allHp);
            Set(affect, "IsPp", pp);
            var hpType = affectType.GetProperty("HpVar")!.PropertyType;
            Set(affect, "HpVar", Activator.CreateInstance(hpType, hits, hp, (ushort)500));
            var props = affectType.GetProperty("ProVars")!.PropertyType;
            const short zero = 0;
            Set(affect, "ProVars", Activator.CreateInstance(props, zero, physical, zero, magical, zero, zero, zero, zero));
            ((IList)affects.GetValue(attack)!).Add(affect);
        }

        void Check(MethodInfo method, string label, bool expected, params object?[] arguments)
        {
            bool actual = (bool)method.Invoke(null, arguments)!;
            Equal(expected, actual, label);
            rows.Append($"{label}:{actual}\n");
            count++;
            if (actual) matches++;
        }

        foreach (var method in new[] { weather2684, hit1805, heal2134, thought, hit2105, recovery3673 })
            Check(method, $"null/{count}", false, (object?)null);
        Check(guard2997, "2997/null", false, null, true);
        foreach (byte weather in new byte[] { 0, 1, 4, 11, 22, 100, 255 })
        foreach (byte flag in new byte[] { 0, 1, 2, 3, 5, 6, 7, 255 })
        {
            string label = $"{weather}/{flag}";
            Check(weather2684, $"2684/{label}", weather == 1 && flag == 6, Attack(2684, weather, flag, miss: true));
            Check(hit1805, $"1805/{label}", weather is 1 or 11 && flag == 6, Attack(1805, weather, flag));
            Check(hit2105, $"2105/{label}", weather == 100 && flag == 0, Attack(2105, weather, flag));
            foreach (ushort mask in new ushort[] { 0, 5323, 32767, 32768, 65535 })
                Check(thought, $"3915/{label}/{mask}", weather == 4 && flag is >= 2 and <= 6 && mask >= 32768,
                    Attack(3915, weather, flag, mask));
        }

        foreach (var (method, skill, weather, background) in new (MethodInfo, uint, byte, byte)[]
                 { (weather2684, 2684, 1, 6), (hit1805, 1805, 11, 6), (hit2105, 2105, 100, 0),
                   (thought, 3915, 4, 2), (guard2997, 2997, 4, 3), (recovery3673, 3673, 22, 6), (heal2134, 2134, 0, 0) })
        foreach (string variant in new[] { "valid", "high", "type", "miss", "hurt", "shaut" })
        {
            var attack = Attack(variant == "high" ? skill | 0x10000u : skill, weather, background, ushort.MaxValue,
                variant != "hurt", variant == "miss", variant != "shaut", variant == "type" ? (byte)5 : (byte)1);
            Affect(attack, 260, allHp: true);
            bool expected = variant switch
            {
                "high" => false,
                "type" => skill is 2684 or 2134,
                "miss" => skill == 2684,
                "hurt" => skill is not (1805 or 2105 or 3673),
                "shaut" => skill != 2105,
                _ => true
            };
            if (method == guard2997) Check(method, $"{skill}/{variant}", expected, attack, false);
            else Check(method, $"{skill}/{variant}", expected, attack);
        }

        foreach (short hp in new short[] { -1, 0, 1, 49, 50, 51, 259, 260 })
        foreach (string receipt in new[] { "valid", "wrong-owner", "wrong-index", "zero-hits" })
        {
            uint owner = receipt == "wrong-owner" ? 202u : 101u;
            byte index = receipt == "wrong-index" ? (byte)3 : (byte)2;
            byte hits = receipt == "zero-hits" ? (byte)0 : (byte)1;
            bool valid = receipt == "valid";
            var healing = Attack(2134);
            Affect(healing, hp, hits, owner, index);
            Check(heal2134, $"2134/{hp}/{receipt}", valid && hp > 0, healing);
            var guarded = Attack(2997, mask: 5323);
            Affect(guarded, hp, hits, owner, index);
            Check(guard2997, $"2997/{hp}/{receipt}", valid && hp >= 50, guarded, false);
            foreach (var (weather, flag) in new (byte, byte)[] { (22, 6), (22, 5), (21, 6) })
            foreach (bool allHp in new[] { false, true })
            {
                var recovery = Attack(3673, weather, flag);
                Affect(recovery, hp, hits, owner, index, allHp);
                Check(recovery3673, $"3673/{hp}/{receipt}/{weather}/{flag}/{allHp}",
                    valid && allHp && (hp >= 260 || hp > 50 && weather == 22 && flag == 6), recovery);
            }
        }
        var split = Attack(3673);
        Affect(split, 260);
        Affect(split, 0, index: 9, allHp: true);
        Check(recovery3673, "3673/split", true, split);

        foreach (ushort mask in new ushort[] { 0, 5322, 5323, ushort.MaxValue })
        foreach (bool prior in new[] { false, true })
        foreach (bool field in new[] { false, true })
        {
            var attack = Attack(2997, 4, field ? (byte)3 : (byte)2, mask);
            Check(guard2997, $"2997/mask/{mask}/{prior}/{field}", mask is 5323 or ushort.MaxValue && (prior || field), attack, prior);
        }
        foreach (short damage in new short[] { -1, 0, 1 })
        foreach (string variant in new[] { "valid", "owner", "index", "hits", "heal", "hurt", "weather", "flag" })
        {
            var attack = Attack(2997, variant == "weather" ? (byte)3 : (byte)4,
                variant == "flag" ? (byte)2 : (byte)3, hurt: variant != "hurt");
            Affect(attack, damage, variant == "hits" ? (byte)0 : (byte)1,
                variant == "owner" ? 101u : 202u, variant == "index" ? (byte)2 : (byte)3);
            Affect(attack, variant == "heal" ? (short)49 : (short)50);
            Check(guard2997, $"2997/fallback/{damage}/{variant}", damage <= 0 && variant == "valid", attack, false);
        }

        foreach (short amount in new short[] { -2, 1, 3 })
        {
            var attack = Attack(0);
            Affect(attack, 0, physical: amount);
            Affect(attack, 0, magical: amount, pp: true);
            Affect(attack, 1, magical: amount);
            Affect(attack, 0, owner: 202, magical: amount);
            Affect(attack, 0, index: 3, magical: amount);
            Check(shift, $"shift/{amount}/filtered", false, attack, (int)amount);
            Affect(attack, 0, magical: amount);
            Check(shift, $"shift/{amount}/split", true, attack, (int)amount);
            var both = Attack(0);
            Affect(both, 0, physical: amount, magical: amount);
            Check(shift, $"shift/{amount}/both", true, both, (int)amount);
        }
        int?[] types = [null, int.MinValue, -1, 0, 1, 2, 3, 4, int.MaxValue];
        foreach (int? first in types)
        foreach (int? second in types)
            Check(sameDamage, $"damage/{first}/{second}", first is 1 or 2 or 3 && first == second, first, second);
        Report($"attack-queries={count} matches={matches}", rows,
            "4F4C0C380203F98C63FB20508DCBA33E495B3617950EB2C589636354EBE5D8A4");
    }
}
