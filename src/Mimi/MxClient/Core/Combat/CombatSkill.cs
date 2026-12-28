using System;

namespace MxClient.Core.Combat;

/// <summary>技能资料：基础数值来自 spirit_skills.json。</summary>
public sealed class CombatSkill
{
    public uint Id { get; init; }
    public string Name { get; init; }
    public int Property { get; init; }
    public int AttackType { get; init; }
    public int DamageType { get; init; }
    public string Power { get; init; }
    public int PpMax { get; init; }
    public int Speed { get; init; }
    public int CatchRate { get; init; }
    public int SuperFormId { get; init; }
    public string Src { get; init; }
    private string _description = "";
    internal HitRule DescriptionHitRule { get; private set; }
    public string Description
    {
        get => _description;
        init
        {
            _description = value;
            DescriptionHitRule = BattleAccuracy.FromDescription(value);
        }
    }

    // 非固定威力（例如 "--"）不作为可计算的数值威力。
    public int PowerValue => int.TryParse(Power, out int power) ? power : 0;

    public CombatSkill()
    {
        Name = "";
        Power = "--";
        Src = "";
        Description = "";
    }
}
