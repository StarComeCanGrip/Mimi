namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void OverthrowFaith(SpiritState actor, SpiritState target, CombatSkill move, bool miss)
    {
        bool summoned = CallField(actor, 17, 5);
        Up(actor, 2);
        if (miss) return;

        var cast = new MoveEffects(this, actor, target, move, miss);
        int fixedDamage = State.CombatType == 2 ? 200 : (target.MaxHp - target.Hp) * 3 / 10;
        cast.Fixed(fixedDamage);
        if (!target.Died && !actor.Died) cast.Hit(summoned ? 35 : 0);
    }
}
