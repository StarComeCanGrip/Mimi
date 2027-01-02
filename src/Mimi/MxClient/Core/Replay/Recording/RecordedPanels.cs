using System;
using System.Linq;
using System.Text.Json;
using MxClient.Core.Combat;

namespace MxClient.Core.Replay;

// Local JSONL metadata. Never turn a panel into a network frame or a team observation.
internal sealed record RecordedPanels(RecordedPanels.Pet[] Mine, RecordedPanels.Pet[] Rival)
{
    internal sealed record Pet(int Index, uint Id, byte Level, int MaxHp, ushort[] Skills,
        BattlePanelStats? Panel, ushort? PanelSpeed, BattleGear? Gear, GuardianPetStats? Guardian,
        BattlePanelEstimate EstimatedTotal)
    {
        public ushort TalentId {get;init;}
        public ushort TalentLevel {get;init;}
        public byte Sex {get;init;}
        public byte Affiliation {get;init;}
        public byte Closeness {get;init;}
        public byte? NatureId {get;init;}
        public int[]? Efforts {get;init;}
        public ushort[]? Talents {get;init;}
        public int? TeamSnapshotAgeSeconds {get;init;}
        public bool FromTeamSnapshot {get;init;}
    }

    internal static RecordedPanels Capture(BattleState state, CombatCatalog? catalog,
        TeamPet[]? team=null, int? ageSeconds=null)
    {
        // 只给本局录像补缺。过期的背包快照不进入实时判断，也不能跨阵容复用。
        bool matches=ageSeconds is >=0 and <=1800 && team!=null && team.Length==state.MySpirits.Count &&
            state.MySpirits.All(p=>OwnBattlePanelEvidence.MatchTeamPet(p,team) is {} entry &&
                OwnBattlePanelEvidence.Complete(entry) && (entry.BagMaxHp is null or 0 ||
                entry.BagMaxHp==p.MaxHp || entry.BagMaxHp+(BattleGear.From(p)?.Hp??0)==p.MaxHp ||
                entry.BagMaxHp+(BattleGear.From(p)?.Hp??0)+(state.MyGuardianStats?.Energy??0)==p.MaxHp));
        Pet Copy(SpiritState pet, GuardianPetStats? guardian, bool own)
        {
            var entry=own && matches?OwnBattlePanelEvidence.MatchTeamPet(pet,team!):null;
            bool fill=entry!=null && (pet.OwnStats is not {Attack:>0,Defense:>0,MagicAttack:>0,MagicDefense:>0} ||
                pet.OwnPanelSpeed is not >0);
            if(fill)
            {
                pet=pet.Copy();
                var stats=pet.OwnStats;
                pet.OwnStats=new(stats?.Attack??entry!.PanelAttack,stats?.Defense??entry!.PanelDefense,
                    stats?.MagicAttack??entry!.PanelMagic,stats?.MagicDefense??entry!.PanelMagicDefense);
                pet.OwnPanelSpeed??=entry!.PanelSpeed;
            }
            return new(pet.Index, pet.Id, pet.Level, pet.MaxHp, pet.SkillIds.ToArray(),
                own ? pet.OwnStats : null, own ? pet.OwnPanelSpeed : null, BattleGear.From(pet), guardian,
                BattlePanelEstimate.From(pet, catalog?.Spirit(pet.Id), guardian))
            {
                TalentId=pet.TalentId,TalentLevel=pet.TalentLevel,NatureId=entry?.NatureId,
                Sex=pet.Sex,Affiliation=pet.Affiliation,Closeness=pet.Closeness,
                Efforts=entry?.Efforts.Select(x=>(int)x).ToArray(),Talents=entry?.Talents.ToArray(),
                TeamSnapshotAgeSeconds=entry==null?null:ageSeconds,FromTeamSnapshot=fill
            };
        }
        return new(state.MySpirits.Select(p => Copy(p, state.MyGuardianStats, true)).ToArray(),
            state.RivalSpirits.Select(p => Copy(p, state.RivalGuardianStats, false)).ToArray());
    }

    internal string Line(int ts) => JsonSerializer.Serialize(new { t = "panels", v = 1, ts, pets = this });

    internal static RecordedPanels? Read(JsonElement entry)
    {
        if (!entry.TryGetProperty("t", out var type) || !type.ValueEquals("panels") ||
            !entry.TryGetProperty("v", out var version) || version.GetInt32() != 1 ||
            !entry.TryGetProperty("pets", out var pets) ||
            !pets.TryGetProperty("Mine", out var mine) || mine.GetArrayLength() is < 1 or > 6 ||
            !pets.TryGetProperty("Rival", out var rival) || rival.GetArrayLength() > 6) return null;
        var result = pets.Deserialize<RecordedPanels>();
        if (result?.Mine == null || result.Mine.Any(p => p == null || p.Index is < 1 or > 6 ||
            p.Skills is not { Length: 4 }) || result.Mine.DistinctBy(p => p.Index).Count() != result.Mine.Length)
            return null;
        return result;
    }

    // Base attributes are constant for a battle. A late team response may fill earlier gaps.
    // The start frame already contains gear, guardian and HP. Never add those twice.
    internal void Restore(BattleState state)
    {
        foreach (var pet in state.MySpirits)
        {
            var saved = Mine.FirstOrDefault(p => p.Index == pet.Index && p.Id == pet.Id &&
                p.Level == pet.Level && p.MaxHp == pet.MaxHp && p.Skills.SequenceEqual(pet.SkillIds));
            if (saved == null) continue;
            if (saved.PanelSpeed is > 0) pet.OwnPanelSpeed = saved.PanelSpeed;
            if (saved.Panel is { } panel)
                pet.OwnStats = new(panel.Attack ?? pet.OwnStats?.Attack, panel.Defense ?? pet.OwnStats?.Defense,
                    panel.MagicAttack ?? pet.OwnStats?.MagicAttack, panel.MagicDefense ?? pet.OwnStats?.MagicDefense);
        }
    }
}
