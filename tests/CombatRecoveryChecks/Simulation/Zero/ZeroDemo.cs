using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Shared builds have no access to the developer's match library.
    private IEnumerable<(string id,string label,BattleState state)> DemoOpenings()
    {
        SimPet earl=new(2941,690,[2635,2636,2637,1132],257);
        SimPet queen=new(2378,700,[1763,1438,1761,1762],360);
        SimPet veil=new(3366,700,[3817,3819,3818,3008],250,Talent:120);
        SimPet leopard=new(3174,680,[3276,3277,3278,3279],390,Talent:75);
        SimPet flower=new(3109,650,[3071,3072,3069,3070],260);
        SimPet ice=new(3229,675,[3411,3412,3413,1033],400,Talent:90);
        SimPet flyer=new(3305,660,[3653,2132,3655,1457],350,Talent:106);
        SimPet dog=new(3443,660,[3991,1310,3022,3992],380,Talent:90);
        SimPet[] a=[earl,queen,veil,flower,leopard,ice], b=[veil,flyer,dog,leopard,queen,earl];
        BattleState Demo(SimPet[] mine,SimPet[] rival)
        {
            var state=BattleLab.Load(new([],mine,rival),catalog);
            state.CombatType=21;
            return state;
        }
        yield return ("demo-a","练习赛    ·    你用恶魔伯爵首发",Demo(b,a));
        yield return ("demo-b","练习赛    ·    你用恶灵总长首发",Demo(a,b));
        SimPet tiger=new(2604,655,[1733,1448,1734,1732],301);
        yield return ("demo-tiger","练习赛    ·    你用元夕白鄂首发",Demo(a,[tiger,flyer,veil,leopard,queen,dog]));
    }
}
