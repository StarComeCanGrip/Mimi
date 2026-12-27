using System.Linq;

namespace MxClient.Core.Pet.Recovered;

internal sealed record SpecialRoutineOption(SpecialRoutineKind Kind, string Name, int Species, ushort Skill, string Description)
{
    internal static readonly SpecialRoutineOption[] All =
    [
        new(SpecialRoutineKind.NogeOne, "诺格佩勒 · 压 1 PP", 2962, 2682, "暂换萤光业焰，执行后还原技能，并核对乾明四至为 1 PP。需要时自动调整首位，结束后还原队伍。"),
        new(SpecialRoutineKind.NogeZero, "诺格佩勒 · 压 0 PP", 2962, 2682, "执行原来的乾明四至压 PP 流程，每次施放 3 次；若仍有剩余 PP，结束时会提示。"),
        new(SpecialRoutineKind.Aodenuo, "钧霆奥德诺 · 防控 PP", 3220, 3383, "执行原来的震引明光专用流程，临时隔离队友，完成后恢复队伍。"),
        new(SpecialRoutineKind.Elena, "圣湮伊莱娜 · 防控 PP", 2810, 2433, "执行原来的壁立长云三场流程，只操作这里选择的伊莱娜。")
    ];

    public override string ToString() => Name;

    internal bool Matches(MicroOperationPet pet) => pet.Species == Species;

    internal string? ValidationError(MicroOperationPet pet)
    {
        if (!Matches(pet)) return "请选择对应宠物。";
        if (pet.CatchTime == 0) return "请刷新队伍，确认当前宠物。";
        var skill = pet.Skills.FirstOrDefault(candidate => candidate.Id == Skill);
        if (skill == null) return "所选宠物未携带需要的防控技能，请更换技能后刷新。";
        if (skill.Pp < 0) return "当前 PP 未知，请刷新队伍。";
        if (Kind == SpecialRoutineKind.NogeOne)
        {
            if (skill.Pp == 1) return "乾明四至已是 1 PP，无需再压。";
            if (skill.Pp != 4) return "请先将乾明四至恢复到 4 PP，再执行压 1。";
            if (!pet.Skills.Any(candidate => candidate.Id == 2684)) return "压 1 需要携带若木凰仪，请更换技能后刷新。";
            if (pet.Skills.Any(candidate => candidate.Id == 2670)) return "已携带萤光业焰，请恢复原技能配置后再执行压 1。";
        }
        return skill.Pp == 0 ? "当前防控技能已是 0 PP，无需再压。" : null;
    }
}
