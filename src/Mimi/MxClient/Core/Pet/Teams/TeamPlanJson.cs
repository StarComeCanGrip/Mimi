using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MxClient.Core.Pet;

internal sealed record TeamPlan(string Name, IReadOnlyList<TeamPlanPet> Pets);

internal static class TeamPlanJson
{
    private static readonly JsonSerializerOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static List<TeamPlan> Parse(string json)
    {
        var plans = new List<TeamPlan>();
        if (JsonNode.Parse(json) is not JsonObject root) return plans;
        foreach (var (name, node) in root)
        {
            if (node is not JsonArray entries) continue;
            var pets = new List<TeamPlanPet>();
            foreach (var entry in entries)
            {
                if (entry is not JsonObject pet) continue;
                int id = pet["id"]?.GetValue<int>() ?? 0;
                long catchTime = pet["catchTime"]?.GetValue<long>() ?? 0;
                var equipment = ReadEquipment(pet["equips"]);
                if (id > 0 && catchTime is > 0 and <= uint.MaxValue)
                    pets.Add(new TeamPlanPet(id, (uint)catchTime, equipment));
            }
            if (pets.Count > 0) plans.Add(new TeamPlan(name, pets));
        }
        return plans;
    }

    private static List<PlanEquip>? ReadEquipment(JsonNode? node)
    {
        if (node is not JsonArray entries) return null;
        var equipment = new List<PlanEquip>();
        foreach (var entry in entries)
        {
            if (entry is not JsonObject item || item["sid"]?.GetValue<long>() is not long serverId) continue;
            if (item["uid"]?.GetValue<long>() is long uid && serverId is > 0 and <= uint.MaxValue && uid is >= 0 and <= uint.MaxValue)
                equipment.Add(new PlanEquip((uint)serverId, (uint)uid));
        }
        return equipment;
    }

    public static string Serialize(IEnumerable<TeamPlan> plans)
    {
        var root = new JsonObject();
        foreach (var plan in plans)
        {
            var pets = new JsonArray();
            foreach (var pet in plan.Pets)
            {
                var entry = new JsonObject { ["catchTime"] = pet.CatchTime, ["id"] = pet.Id };
                if (pet.Equips is { Count: > 0 })
                {
                    var equipment = new JsonArray();
                    foreach (var item in pet.Equips)
                        equipment.Add(new JsonObject { ["sid"] = item.ServerId, ["uid"] = item.Uid });
                    entry["equips"] = equipment;
                }
                pets.Add(entry);
            }
            root[plan.Name] = pets;
        }
        return root.ToJsonString(Options);
    }
}
