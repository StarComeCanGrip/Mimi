using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private struct DragonflyStorage
    {
        internal byte Stars, DeletedSlots;
        internal bool HealReady, PowerCast, HealThisCast;
        internal int PowerDamage;
    }

    private static readonly int[] StorageResetOrder = [6, 5, 3, 1, 4, 0, 2];

    internal static bool HasDragonflyStorage(SpiritState p) =>
        p.Id == 3305 && BloodRules.HasAwakenedTalent(p, 106);

    internal int DragonflyStageRolls { get; private set; }

    internal (int Stars, bool HealReady) DragonflyStorageOf(SpiritState p) =>
        (Fx(p).Storage.Stars, Fx(p).Storage.HealReady);

    private void TrackDragonflyPpDeletion(SpiritState p, int slot)
    {
        if (HasDragonflyStorage(p)) Fx(p).Storage.DeletedSlots |= (byte)(1 << slot);
    }

    private void BeginDragonflyStorage(SpiritState p, CombatSkill move, int slot)
    {
        if (!HasDragonflyStorage(p)) return;
        ref var storage = ref Fx(p).Storage;
        bool change = move.DamageType == 3;
        bool power = move.DamageType is 1 or 2;
        if (change)
        {
            Change(p, slot, -1, ownUse: true);
            storage.Stars = (byte)Math.Min(3, storage.Stars + 1);
        }
        if (change || power && (storage.DeletedSlots & (1 << slot)) != 0)
        {
            storage.HealReady = true;
            if (p.StageLockTurns == 0)
            {
                bool mine = p == Mine;
                int stage = SkillRoll is int draw ? (mine ? draw : draw / 7) % 7 : Sample(mine, 7, 106);
                DragonflyStageRolls |= (stage + 1) << (mine ? 0 : 3);
                Up(p, stage);
            }
        }
        if (!power) return;
        storage.PowerCast = true;
        storage.HealThisCast = storage.HealReady;
        storage.HealReady = false;
    }

    private void SpendDragonflyStorage(SpiritState p)
    {
        ref var storage = ref Fx(p).Storage;
        if (!storage.PowerCast || storage.Stars != 3) return;

        storage.Stars = 0;
        int reset = -1;
        if (p.StageLockTurns == 0)
            foreach (int stage in StorageResetOrder)
                if (p.Stages[stage] > 0)
                {
                    reset = stage;
                    p.Stages[stage] = 0;
                    break;
                }

        for (int i = 0; i < p.SkillIds.Length; i++)
        {
            if (p.KnownPpAt(i) == null || catalog.Skill(p.SkillIds[i]) is not { } move) continue;
            Change(p, i, reset >= 0 && move.DamageType == 3 ? 2 : 1);
        }
    }

    private void TrackDragonflyPowerDamage(SpiritState p, SpiritState target, int damage)
    {
        if (Fx(p).Storage.HealThisCast && Fx(target).ReverseIncoming == 0 && !Fx(target).Reflect)
            Fx(p).Storage.PowerDamage += damage;
    }

    private void FinishDragonflyStorage(SpiritState p)
    {
        ref var storage = ref Fx(p).Storage;
        if (!storage.PowerCast) return;
        SpendDragonflyStorage(p);
        if (storage.HealThisCast && storage.PowerDamage > 0)
            Heal(p, Math.Min(150, storage.PowerDamage * 3 / 10));
        storage.PowerCast = storage.HealThisCast = false;
        storage.PowerDamage = 0;
    }

    private void LeaveDragonflyStorage(SpiritState p) => Fx(p).Storage = default;

    private void RestoreDragonflyStorage(SpiritState p, int move)
    {
        if (!HasDragonflyStorage(p)) return;
        if (move < 0)
        {
            LeaveDragonflyStorage(p);
            return;
        }

        ref var storage = ref Fx(p).Storage;
        switch (catalog.Skill((uint)move)?.DamageType)
        {
            case 3:
                storage.Stars = (byte)Math.Min(3, storage.Stars + 1);
                storage.HealReady = true;
                break;
            case 1 or 2:
                if (storage.Stars == 3) storage.Stars = 0;
                storage.HealReady = false;
                break;
        }
    }
}
