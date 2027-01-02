using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // Bud 0 is absent, 1..4 are zero to three nourishments, -1 is harvested.
    private static bool FlowerUser(SpiritState p)=>Talent(p,99) || Talent(p,100);
    private bool HarvestFixed(SpiritState p)=>Talent(p,100) && Fx(p).Ladder.Flowers>0;

    private static bool FlowerAlive(SpiritState q,int mask)=>mask==0?!q.Died:(mask&(1<<q.Index))!=0;

    private void FlowerCast(SpiritState p,SpiritState t,int id,bool observed,int targets=0)
    {
        bool power=Attack(id);
        if(!power && id!=3490)return;
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        var foes=Team(p.SimulationSlot>=State.MySpirits.Count);
        foreach(var q in foes)
        {
            ref var bud=ref Fx(q).Ladder.Bud;
            if(q==t || !FlowerAlive(q,targets) || bud<=0)continue;
            // 224629 R10–13、R36–37：满三层仍为场下存活目标回复20，采撷后停止。
            if(bud<4)bud++;
            if(!observed)Heal(q,20);
        }
        if(!power)return;
        // 224629 R36刚采萌少，R37掠魂回86；R45刚采火王，R46煌明回147。
        // 刚采的这次先移除滋养增疗，下一次攻击已采目标才施加每次回复减50。
        bool alreadyHarvested=b.Bud<0;
        if(b.Bud==4)
        {
            b.Bud=-1;a.Flowers++;
            if(!observed)OtherPp(p,0,1);
        }
        if(b.Bud>=0)return;
        if(alreadyHarvested)b.Visit.Weaken=true;
        if(Talent(p,100))b.Visit.HarvestCost=true;
        else foreach(var q in foes)
        {
            // 第一次采撷当回合，后手华光缚灵和平波鹤唳都能正常提升强化。
            if(!observed && !alreadyHarvested){Fx(q).Ladder.FlowerLockPending=true;continue;}
            Fx(q).Ladder.FlowerLock=true;
            if(!observed)q.StageLockTurns=255;
        }
    }

    private void StarBloom(SpiritState p,SpiritState t,bool observed,int targets=0)
    {
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        var foes=Team(p.SimulationSlot>=State.MySpirits.Count);
        int stages=0,harvested=0;
        foreach(var q in foes)
        {
            ref var bud=ref Fx(q).Ladder.Bud;
            if(q==t || FlowerAlive(q,targets) || bud<2)continue;
            bud=-1;a.Flowers++;harvested++;
            if(!observed)
            {
                int count=Items(q);
                if(Clear(q,true,true))stages+=count;
            }
        }
        if(observed){if(b.Bud==1)b.Bud++;return;}
        if(harvested>0){Up(p,2,Math.Max(1,(stages+1)/2));OtherPp(t,0,-2);}
        if(b.Bud==1)b.Bud++;
        else if(b.Bud<0){Damage(t,Math.Min(150,50+25*a.Flowers),element:20);Slot(p,3492,1);}
        int alive=foes.Count(q=>!q.Died && Fx(q).Ladder.Bud>=2);
        Heal(p,Math.Min(p.MaxHp*35/100,150+25*alive));
        GrantImmunity(p,3490,5);
    }
}
