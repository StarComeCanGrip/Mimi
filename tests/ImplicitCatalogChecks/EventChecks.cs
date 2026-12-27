using System.Text;

sealed partial class Program
{
    void CheckCasts()
    {
        var classify = Query("ClassifyCast", "DSBHDB3wfpK");
        var empty = Query("IsEmptyFollowUp", "JGaHDTjZE9m");
        var castType = classify.GetParameters()[0].ParameterType;
        var rows = new StringBuilder();
        int count = 0, followUps = 0;
        object Cast(uint skill, byte type = 5, bool miss = false, bool affects = false, int? phase = null,
            string kind = "Unspecified")
        {
            var cast = Activator.CreateInstance(castType, 1u, 1, 101u, (byte)1, (byte)2, skill, type, 202u, (byte)3,
                miss, false, false, (byte)0, (byte)0, (byte)0)!;
            Set(cast, "HasAffects", affects);
            Set(cast, "ImplicitPhase", phase);
            Set(cast, "ContinuationKind", Enum.Parse(classify.ReturnType, kind));
            return cast;
        }

        void Check(object cast, string label, bool expectedEmpty, string? expectedKind = null)
        {
            string kind = classify.Invoke(null, [cast])!.ToString()!;
            bool followUp = (bool)empty.Invoke(null, [cast])!;
            Equal(expectedEmpty, followUp, $"empty {label}");
            if (expectedKind != null) Equal(expectedKind, kind, $"classification {label}");
            rows.Append($"{label}:{kind},{followUp}\n");
            count++;
            if (followUp) followUps++;
        }

        Equal(false, empty.Invoke(null, [null]), "null follow-up");
        var plain = Cast(0);
        foreach (uint skill in Skills())
        {
            Set(plain, "SkillId", skill);
            bool allowed = skill is 300 or 464 or 1569 or 1636 or 1771 or 2105 or 2857 or 2997 or 3069 or 3070
                or 3482 or 3498 or 3666 or 3675 or 3677 or 3746 or 3915 or 3940;
            Check(plain, skill.ToString(), allowed, skill switch
            {
                0 or 2331 => "Unspecified",
                44 or 3268 or 3909 => "ContinuousSkill",
                160 or 185 or 1750 or 3296 or 3309 or 3398 or 3448 or 3874 => "ImplicitSettlement",
                _ => null
            });
            if (!allowed) continue;
            Check(Cast(skill, type: 1), $"{skill}/type", false);
            Check(Cast(skill, miss: true), $"{skill}/miss", false);
            Check(Cast(skill, affects: true), $"{skill}/affects", false);
            foreach (int phase in new[] { -1, 0, 1, int.MaxValue })
                Check(Cast(skill, phase: phase), $"{skill}/phase={phase}", phase <= 0);
        }
        foreach (uint skill in new uint[] { 0, 44, 160, 1750, 2331, 3296, 3309, uint.MaxValue })
        foreach (int phase in new[] { -1, 0, 1 })
        foreach (string kind in new[] { "Unspecified", "ContinuousSkill", "ImplicitSettlement", "ConditionalSettlement", "DelayedSettlement" })
        {
            string expected = kind != "Unspecified" ? kind : skill switch
            {
                2331 => "Unspecified",
                160 or 1750 or 3296 or 3309 => "ImplicitSettlement",
                _ => "ContinuousSkill"
            };
            Check(Cast(skill, phase: phase, kind: kind), $"{skill}/{phase}/{kind}", false, expected);
        }
        Report($"casts={count} empty={followUps}", rows,
            "1EE80E12CD7C94D7E885409FAB11F2B1B2A27358ABB553A7A8F35EEE893643E2");
    }

    void CheckGuards()
    {
        var known = Query("HasKnownGuardPhase", "W8JHDIracP0");
        var phase = Query("GuardPhase", "OTFHDqtTUMT");
        var guardType = phase.GetParameters()[0].ParameterType;
        var rows = new StringBuilder();
        int count = 0;
        foreach (uint skill in new uint[] { 0, 44, 1750, 3268, 3296, 3909, 0x10000 + 44, uint.MaxValue })
        foreach (bool permanent in new[] { false, true })
        foreach (bool unknown in new[] { false, true })
        foreach (int minimum in new[] { -1, 0, 1, 3 })
        foreach (int elapsed in new[] { -1, 0, 1, 2, 8, int.MaxValue })
        {
            var guard = Activator.CreateInstance(guardType)!;
            Set(guard, "SkillId", skill);
            Set(guard, "Turns", 3);
            Set(guard, "Permanent", permanent);
            Set(guard, "CountdownUnknown", unknown);
            Set(guard, "MinimumTurns", minimum);
            Set(guard, "MaximumTurns", 5);
            Set(guard, "ElapsedTurns", elapsed);
            bool hasPhase = (bool)known.Invoke(null, [guard])!;
            int actual = (int)phase.Invoke(null, [guard])!;
            string label = $"{skill}/{permanent}/{unknown}/{minimum}/{elapsed}";
            Equal(!unknown || minimum > 0, hasPhase, $"known {label}");
            int offset = skill is 44 or 1750 ? 0 : 1;
            Equal(hasPhase ? Math.Max(0, elapsed - offset) : 0, actual, $"phase {label}");
            rows.Append($"{label}:{hasPhase},{actual}\n");
            count++;
        }
        Report($"guards={count}", rows,
            "97512493B36D09F6765F97B1F21C11BC06C60CDD08520B284CC3D572B4151B9C");
    }
}
