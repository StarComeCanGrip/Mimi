using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using MxClient.Core.Combat;
using MxClient.Core.Data;
using MxClient.Core.Replay;

namespace MxClient.Core.Media;

internal static class NativeReplayPlanBuilder
{
    // This JSON is the boundary shared with the native ActionScript player.
    internal static string Build(string recording, string dataDirectory, bool mirror, CancellationToken cancellation)
    {
        var (source, start) = ReplayPlan.LoadFirstBattle(recording);
        if (start < 0) throw new InvalidDataException("录像缺少开场数据");
        return BuildPlan(source, start, dataDirectory, mirror, cancellation);
    }

    internal static string BuildBattle(ReplayRecording.Battle battle, string dataDirectory, bool mirror, CancellationToken cancellation) =>
        BuildPlan(ReplayPlan.LoadBattle(battle, cancellation), 0, dataDirectory, mirror, cancellation);

    private static string BuildPlan(ReplayPlan source, int start, string dataDirectory, bool mirror, CancellationToken cancellation)
    {
        source = source.WithPerspective(start, mirror);
        var opening = CombatCodec.DecodeStartResponse(source.Steps[start].Body);
        var catalog = CombatCatalog.Load(dataDirectory);
        using var spiritTable = GameDataFiles.Read<JsonDocument>(dataDirectory, "spirits.json");
        var descriptions = spiritTable.RootElement.EnumerateArray().GroupBy(p => p.GetProperty("id").GetUInt32())
            .ToDictionary(g => g.Key, g => g.Last());
        var assets = new Dictionary<string, object>();
        void Asset(string key, string category, string filename, string symbol)
        {
            if (string.IsNullOrWhiteSpace(filename) || Path.GetFileName(filename) != filename)
                throw new InvalidDataException("素材文件名无效：" + filename);
            assets.TryAdd(key, new { key, file = key + Path.GetExtension(filename), symbol,
                url = "https://res.17roco.qq.com/res/combat/" + category + "/" + Uri.EscapeDataString(filename) });
        }
        CombatSkill Skill(uint id) => catalog.Skill(id) ?? throw new InvalidDataException($"缺少技能 {id} 的资料");
        var sides = new[] { opening.MyInfo, opening.RivalInfo };
        var teams = sides.Select(side => side.Spirits.Select((pet, index) =>
        {
            if (!descriptions.TryGetValue(pet.Id, out var description))
                throw new InvalidDataException($"缺少宠物 {pet.Id} 的资料");
            if (pet.Index != index + 1 || pet.Skills.Count != 4)
                throw new InvalidDataException("当前录像的宠物或技能槽位不完整，暂不支持导出");
            ushort skin = index < side.Skins.Count ? side.Skins[index] : (ushort)0;
            string model = skin == 0 ? pet.Id.ToString() : (100000 + pet.Id * 10 + skin - 1).ToString();
            Asset("pet" + model, "spirits", skin == 0 ? description.GetProperty("src").GetString()! : model + "-.swf", "Spirit");
            Asset("icon" + model, "icons", skin == 0 ? description.GetProperty("iconSrc").GetString()! : model + "-.png", "");
            return new { index = pet.Index, id = pet.Id, name = description.GetProperty("name").GetString(),
                features = description.GetProperty("features"), model = "pet" + model, icon = "icon" + model,
                hp = pet.CurHp, maxHp = pet.MaxHp, level = pet.Level, buffs = Array.Empty<int>(), flags = Array.Empty<int>(), stages = new int[8],
                skills = pet.Skills.Select(s => { var skill = Skill(s.Id); return new { id = s.Id, name = skill.Name,
                    pp = s.PpLeft, property = skill.Property, maxPp = skill.PpMax, power = skill.Power,
                    speed = skill.Speed, damageType = skill.DamageType }; }).ToArray() };
        }).ToArray()).ToArray();
        if (teams.Any(t => t.Length == 0 || t.Length > 6)) throw new InvalidDataException("录像队伍数据无效");
        Asset("ball", "effects", Skill(17039362).Src, "Effect");
        var replay = source.CreateReplay(start, catalog);
        var events = new List<object>();
        var weathers = new Dictionary<string, string>();
        int time = 0, previous = -1, origin = source.Steps[start].Ts;
        uint rounds = 0;
        bool finished = false;
        replay.Clock = () => time;
        for (int i = start; i < source.Steps.Count; i++)
        {
            cancellation.ThrowIfCancellationRequested();
            var step = source.Steps[i];
            if (i > start && step.Cmd == ReplayPlan.CmdStart) break;
            time = step.Ts - origin;
            if (time < previous) throw new InvalidDataException("录像时间顺序异常");
            previous = time;
            replay.Feed(step.Cmd, step.Body);
            if (step.Cmd is not (720897 or 720900 or 720903)) continue;
            var state = replay.Snapshot?.State ?? throw new InvalidDataException("无法恢复战斗状态");
            rounds = state.Round;
            if (step.Cmd == ReplayPlan.CmdRound)
            {
                foreach (var block in CombatCodec.DecodeFightResult(step.Body).Blocks)
                {
                    if (block.Kind != FightBlockKind.Attack) continue;
                    var attack = (AttackResInfo)block.Value;
                    if (attack.SkillType is not (1 or 2 or 4 or 5))
                        throw new InvalidDataException($"暂不支持录像中的动作类型 {attack.SkillType}");
                    var skill = attack.SkillType == 1 ? Skill(attack.SkillId) : null;
                    string effect = skill == null ? "" : "effect" + Path.GetFileNameWithoutExtension(skill.Src);
                    if (skill != null) Asset(effect, "effects", skill.Src, "Effect");
                    events.Add(new { time, kind = "attack", round = state.Round,
                        side = attack.OffenseId == opening.MyInfo.Id ? 0 : 1, attack, effect,
                        skill = skill == null ? null : new { name = skill.Name, attackType = skill.AttackType } });
                }
            }
            if (state.WeatherId is not (0 or 100))
            {
                Asset("weather" + state.WeatherId, "weather", state.WeatherId + ".swf", "");
                weathers[state.WeatherId.ToString()] = catalog.Weather(state.WeatherId)?.Tooltip.Split('：')[0] ?? "";
            }
            events.Add(new { time, kind = "state", state = new { time, cmd = step.Cmd, round = state.Round,
                finished = state.Finished, myActive = state.MyActiveIndex, rivalActive = state.RivalActiveIndex,
                weather = state.WeatherId, weatherLeft = state.WeatherLeft,
                my = state.MySpirits.Select(PetState).ToArray(), rival = state.RivalSpirits.Select(PetState).ToArray(),
                lines = replay.Broadcast.Lines.TakeLast(4).ToArray() } });
            if (!replay.InBattle) { finished = true; break; }
        }
        if (!finished) throw new InvalidDataException("录像缺少完整终局，不能导出为完整对战");
        assets.Add("background", new { key = "background", file = "background-fast.png", symbol = "" });
        return JsonSerializer.Serialize(new { weathers, teams, names = sides.Select(s => s.NickName),
            uids = sides.Select(s => s.Id), assets = assets.Values, events, duration = time, rounds });
    }

    private static object PetState(SpiritState pet) => new { index = pet.Index, hp = pet.Hp, maxHp = pet.MaxHp,
        buffs = pet.Buffs.Select(b => (int)b.Id).ToArray(), shield = pet.Proxy, healing = pet.HealingRate,
        immune = pet.ImmuneStatus, debuff = pet.ImmuneDebuff, extraPp = pet.ExtraPp, expel = pet.ImmuneExpel,
        locked = pet.IntensifyLock, stages = pet.Stages.ToArray(), pps = Enumerable.Range(0, 4).Select(pet.KnownPpAt).ToArray() };
}
