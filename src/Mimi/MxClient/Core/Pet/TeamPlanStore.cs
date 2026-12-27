using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MxClient.Core.Pet;

public sealed class TeamPlanStore
{
    private const string EmptyName = "阵容方案名不允许为空，请输入后再保存。";
    private const string MissingPlan = "没有这个方案";
    private const string DuplicateName = "存在相同名称方案";
    private List<TeamPlan> _plans = new();

    public TeamPlanStore(string file) => FilePath = file;

    public string FilePath { get; }
    public IReadOnlyList<string> Names => _plans.Select(plan => plan.Name).ToList();

    public static string PathFor(string baseDir, string uin) => Path.Combine(baseDir, "users", uin, "TeamConfig.json");

    public IReadOnlyList<TeamPlanPet>? Get(string name) => _plans.FirstOrDefault(plan => plan.Name == name)?.Pets;

    public bool Load(string? importFrom = null)
    {
        _plans.Clear();
        string? source = File.Exists(FilePath) ? FilePath : importFrom;
        if (!File.Exists(source)) return false;
        try { _plans = TeamPlanJson.Parse(File.ReadAllText(source, Encoding.UTF8)); }
        catch { return false; }

        if (source == FilePath || _plans.Count == 0) return false;
        Commit(_plans);
        return true;
    }

    public void Parse(string json)
    {
        _plans.Clear();
        _plans = TeamPlanJson.Parse(json);
    }

    public string ToJson() => TeamPlanJson.Serialize(_plans);

    internal static string? Validate(string name, IReadOnlyList<TeamPlanPet> pets)
    {
        if (string.IsNullOrWhiteSpace(name)) return EmptyName;
        if (pets == null || pets.Count == 0) return "当前背包未携带任何宠物，储存空阵容无意义。";
        return null;
    }

    public string? Save(string name, IReadOnlyList<TeamPlanPet> pets, bool overwrite)
    {
        if (Validate(name, pets) is string error) return error;
        name = name.Trim();
        int index = _plans.FindIndex(plan => plan.Name == name);
        if (index >= 0 && !overwrite) return DuplicateName;
        var updated = new List<TeamPlan>(_plans);
        var saved = new TeamPlan(name, pets.ToList());
        if (index < 0) updated.Add(saved);
        else updated[index] = saved;
        return Commit(updated);
    }

    public string? Rename(string from, string to)
    {
        to = (to ?? "").Trim();
        if (to.Length == 0) return EmptyName;
        int index = _plans.FindIndex(plan => plan.Name == from);
        if (index < 0) return MissingPlan;
        if (from == to) return null;
        if (Get(to) != null) return DuplicateName;
        var updated = new List<TeamPlan>(_plans);
        updated[index] = updated[index] with { Name = to };
        return Commit(updated);
    }

    public string? Delete(string name)
    {
        int index = _plans.FindIndex(plan => plan.Name == name);
        if (index < 0) return MissingPlan;
        var updated = new List<TeamPlan>(_plans);
        updated.RemoveAt(index);
        return Commit(updated);
    }

    private string? Commit(List<TeamPlan> updated)
    {
        string? staging = null;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            staging = FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(staging, TeamPlanJson.Serialize(updated), new UTF8Encoding(false));
            File.Move(staging, FilePath, overwrite: true);
            staging = null;
            _plans = updated;
            return null;
        }
        catch { return "无文件写入权限，阵容保存失败。"; }
        finally
        {
            if (staging != null)
            {
                try { File.Delete(staging); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
