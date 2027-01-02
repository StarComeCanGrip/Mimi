using System;
using System.Linq;

namespace MxClient.Core.Combat;

// Only aggregate battle attributes leave the combat state. Equipment identifiers stay local.
internal sealed record BattleGear(int Attack, int Defense, int Magic, int Resist, int Speed, int Hp)
{
    internal static BattleGear? From(SpiritState pet)
    {
        if (pet.Equips.Count == 0) return null;
        int Sum(byte stat) => PrisonFlameEstimate.Equipment(pet,stat);
        return new(Sum(1),Sum(2),Sum(3),Sum(4),Sum(5),Sum(6));
    }

    internal void Restore(SpiritState pet)
    {
        byte key=0;
        foreach (int amount in new[]{Attack,Defense,Magic,Resist,Speed,Hp})
        {
            key++;
            if(amount is <0 or >1530) throw new ArgumentOutOfRangeException(nameof(amount));
            for(int left=amount;left>0;left-=255)
                pet.Equips.Add(new EquipInfo(0,key,(byte)Math.Min(255,left),0,0));
        }
    }
}

internal readonly record struct BattlePanelEstimate(int Attack,int Defense,int Magic,int Resist,int Speed,
    int? HpEffort,int Main,int SpeedEffort)
{
    internal int this[int stat] => stat switch
    {
        0=>Attack,1=>Defense,2=>Magic,3=>Resist,4=>Speed,_=>throw new ArgumentOutOfRangeException(nameof(stat))
    };

    internal static BattlePanelEstimate From(SpiritState p,CombatSpirit? species,GuardianPetStats? guardian)
    {
        var s=species?.Stats ?? default;
        var g=BattleGear.From(p);
        // The four affinity types each give 10 HP and 10 to their corresponding stat.
        int bond=p.Affiliation switch {3=>0,1=>1,4=>2,2=>3,_=>-1};
        int main=bond>=0 ? bond : (g?.Attack??0)!=(g?.Magic??0)
            ? (g!.Attack>g.Magic?0:2) : s.Atk>=s.Ma?0:2;
        // Neither a weapon nor affinity establishes offensive EVs on support Phoenix.
        // A measured or sampled panel already includes nature, effort and affinity.
        bool supportPhoenix=p.Id==2030 && p.Level==100;
        if(supportPhoenix && main==2)main=-1;
        // The three poison queen forms invest in HP and speed. Affinity still
        // adds its flat bonus, but does not imply another 252 offensive/defensive EVs.
        bool fastQueen=PoisonQueenRules.AppliesTo(p.Id);
        if(fastQueen)main=-1;
        int? hp=null;
        bool fullHpMagic=false;
        // Missing gear/guardian in older records must not masquerade as zero bonuses.
        if(fastQueen)hp=252;
        else if(p.Level==100 && p.MaxHp>0 && s.Hp>0 && guardian!=null && g!=null && p.Affiliation is >=1 and <=6)
        {
            int diff=p.MaxHp-(int)(2*s.Hp+141)-guardian.Energy-g.Hp-(bond>=0?10:0);
            if(diff is >=0 and <=63) hp=4*diff;
            // 姝绒 713 精力（含额外19点）超出仅按努力值反推的范围。18:30 R45
            // 同为11速慢于349的潘多拉，R36/37/43/59的伤害也支持精力魔攻投入。
            // 未读到面板时暂估满精力、加魔攻性格。实测或自博弈抽到的面板始终优先。
            else if(p.Id==3432 && diff is >63 and <=83 && bond==2 && p.OwnPanelSpeed is not >0 &&
                    p.OwnStats==null && g.Magic>0)
            {
                hp=252;
                fullHpMagic=true;
            }
            // 高精力叮咚的额外精力来源未列全。15:30 R29 褪色笑颜固伤107，
            // 与无速度努力接近。仅在超出普通精力上限且未读到面板时估作满精力投入。
            else if(p.Id==3400 && diff>63 && p.OwnPanelSpeed is not >0)hp=252;
        }
        // 510 total, 508 useful in multiples of four. Unknown HP leaves speed uncertain.
        // 16:10 R3 零精力努力的星河剑魂同先手快过 372 速械龙。仅此类未知面板按加速估计。
        bool assumeFast=(p.Id==3307 || p.Id==3114 && hp==0) &&
            p.OwnPanelSpeed is not >0 && p.Level==100 && s.Spd>0;
        int speedEffort=fastQueen || assumeFast?252:Math.Min(252,508-(main<0?0:252)-(hp??0));
        // 183026 己方面板为速度349、魔攻481（未计装备和守护兽）。
        // 204024 R23 两个15速变化招，潘多拉慢于358速塞勒姆，220719 R5也后手。
        // 仅在同类低精力投入、魔攻亲密与配装且缺实测面板时，暂估加魔攻减速性格。
        // 保留各自的努力值、装备和守护兽，不直接复制另一只宠物的面板。
        bool quietPandora=p.Id==3407 && p.Level==100 && p.OwnStats==null && p.OwnPanelSpeed is not >0 &&
            bond==2 && hp is >=0 and <=64 && g is {Magic:90,Resist:90,Speed:0,Hp:120} && guardian?.Energy==50;
        int Stat(int i,double seed,ushort? known,int gear,int guard)
        {
            int value;
            if(known is >0) value=known.Value;
            else if(quietPandora && i==2)value=FixedDamageForecast.Stat(seed,p.Level,252)*11/10+10;
            else if(quietPandora && i==4)value=FixedDamageForecast.Stat(seed,p.Level,speedEffort)*9/10;
            else if(fullHpMagic && i==2)value=(FixedDamageForecast.Stat(seed,p.Level,252)+20)*11/10+10;
            // 满攻恶灵总长的裸面板已含性格、努力和亲密。装备和守护在下方各加一次。
            else if(i==0 && p.Id==3366 && p.Level==100)value=470;
            else if(i==4 && assumeFast)value=(int)BattlePetSpeeds.FullSpeed(seed);
            else if(supportPhoenix && i==2) value=320+(bond==i?10:0);
            else if(seed<=0 || p.Level==0) return 0;
            else if(fastQueen) value=i==4 ? FixedDamageForecast.Stat(seed,p.Level,speedEffort)*11/10
                : FixedDamageForecast.Stat(seed,p.Level,0)+(bond==i?10:0);
            // 普通副防沿用缺省估计。高防种族不能一律套320。精力反推失败且装备、
            // 守护均已知时，副防用中间努力估计，保留实测面板和主项优先级。
            else if(i is 1 or 3 && main!=i && p.Level==100)
                value=Math.Max(320,FixedDamageForecast.Stat(seed,p.Level,
                    hp==null && guardian!=null && g!=null && p.MaxHp>0 ? 128 : 0));
            else value=FixedDamageForecast.Stat(seed,p.Level,i==main?252:i==4?speedEffort:0)+(bond==i?10:0);
            return value+gear+guard;
        }
        return new(Stat(0,s.Atk,p.OwnStats?.Attack??p.OwnPanelEvidence?.Attack,g?.Attack??0,guardian?.Attack??0),
            Stat(1,s.Def,p.OwnStats?.Defense,g?.Defense??0,guardian?.Defend??0),
            Stat(2,s.Ma,p.OwnStats?.MagicAttack,g?.Magic??0,guardian?.MagicAttack??0),
            Stat(3,s.Md,p.OwnStats?.MagicDefense,g?.Resist??0,guardian?.MagicDefend??0),
            Stat(4,s.Spd,p.OwnPanelSpeed,g?.Speed??0,0),hp,main,speedEffort);
    }
}
