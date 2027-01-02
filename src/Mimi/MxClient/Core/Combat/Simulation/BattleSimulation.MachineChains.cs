using System.Runtime.CompilerServices;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    [InlineArray(3)]
    private struct MachineChains
    {
        private MachineChain first;
    }

    private void FinishMachineChains(SpiritState actor, SpiritState target, bool first, int enemy)
    {
        ref var chains = ref Fx(actor).Ladder.Visit.Machines;
        // 12:27 R34 先带出首格电浆雨，再轮到上回合延后的二格铦钢刃。
        // 与此前首格融毁光先于二格铦钢刃的样本一起，暂按槽位顺序恢复。
        while (!actor.Died && !target.Died)
        {
            MachineChain oldest = default;
            foreach (var move in actor.SkillIds)
                if (MachineMove(move) && chains[move-2638] is {Move:>0} chain && chain.Due==State.Round)
                {
                    oldest=chain;
                    break;
                }
            if (oldest.Move == 0) break;

            LadderFollow(actor, target, first, enemy, oldest.Move);
            chains[oldest.Move - 2638] = default;
        }
        if (target.Died && !actor.Died)
            DeferMachineTails(ref chains, State.Round);
    }

    private static void DeferMachineTails(ref MachineChains chains, uint due)
    {
        for (int i = 0; i < 3; i++)
            if (chains[i].Move != 0 && chains[i].Due == due)
                chains[i] = chains[i] with { DeferredUntil = due + 1 };
    }
}
