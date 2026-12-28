using MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool Supported(int id) => id is 1401 or 2592 or 2397 or 2398 or 2399 or 3650 or 3651 or 3652 or 1768
        or 3993 or 3994 or 3995 or 3996;

    private void Summon(int field,int turns)
    {
        if (!AdviceField.CanSummon(Field,field,catalog)) { log.Add("召场失败"); return; }
        State.WeatherId = field;
        State.WeatherEndRound = State.Round + 1 + (uint)turns;
    }

    private void Guard(SpiritState p, uint id, int turns, bool negative)
    {
        p.GetOrCreateGuard(id).SetDuration(turns);
        p.FieldStatusKnown = true;
        p.ImmuneStatus = 32768;
        p.ImmuneDebuff = negative;
        Fx(p).Confused = 0;
        Fx(p).Paralyzed = false;
        p.Buffs.Clear();
    }

    private void Heal(SpiritState p, int amount)
    {
        if (p.Died) return;
        if (Fx(p).Reverse) { Damage(p,amount); log.Add("倒疗"); }
        else p.Hp = (ushort)Math.Min(p.MaxHp,p.Hp+amount);
    }

    private void Damage(SpiritState target, int amount, bool power = false, int element = 0)
    {
        if (target.Died || amount <= 0) return;
        if (!power && FixedDamageForecast.Protected(target,2397)) amount = amount * 4 / 10;
        if (FixedDamageForecast.Protected(target,3993))
            amount = (element is 14 or 16) == (amount*2 >= target.MaxHp) ? amount*4/10 : amount-40;
        amount = Math.Max(1,amount);
        int absorbed = Math.Min(amount,target.Shield);
        target.Shield -= absorbed;
        int lost = Math.Min(target.Hp,amount-absorbed);
        target.Hp -= (ushort)lost;
        Fx(target).Hurt |= lost > 0;
        log.Add($"扣{lost}"+(absorbed>0?$"盾-{absorbed}":""));
    }

    private void Bench(bool mine,int amount)
    {
        int loss = 0;
        foreach (var member in Team(mine).Where(p => p != Lead(mine) && p.Hp > 1))
        {
            int delta = Math.Min(member.Hp-1,amount);
            member.Hp -= (ushort)delta;
            loss += delta;
        }
        if (loss > 0) log.Add($"后排合计-{loss}");
    }

    private int Stat(SpiritState p,int index)
    {
        var stats = catalog.Spirit(p.Id)!.Stats;
        ushort? actual = index switch { 0 => p.OwnStats?.Attack, 1 => p.OwnStats?.Defense,
            2 => p.OwnStats?.MagicAttack, _ => p.OwnStats?.MagicDefense };
        double seed = index switch { 0 => stats.Atk, 1 => stats.Def, 2 => stats.Ma, _ => stats.Md };
        return actual ?? FixedDamageForecast.Stat(seed,p.Level,index%2==0?255:128);
    }

    private int Power(SpiritState p, SpiritState target, CombatSkill move, int bonus = 0)
    {
        int stat = move.DamageType == 1 ? 0 : 2;
        var defender = catalog.Spirit(target.Id);
        double factor = (Fx(p).NeutralAttack ? 1 : Math.Pow(2,BattleMatchup.Relation(move.Property,defender,Field,false))) *
            AdviceField.PowerReduction(Field,defender,move.DamageType);
        if (BattleMatchup.WeatherFactor(Field,move.Property)>0) factor *= Field == 1 ? 1.4 : 1.3;
        if (Fx(target).Electron > 0 && catalog.Spirit(p.Id)!.Features.Any(f => f is 4 or 17)) factor *= 1.25;
        if (p.CrystalExcited == true && move.Property is 4 or 17) bonus += 50;
        int power = move.PowerValue + bonus + p.PowerBonus;
        var range = BattleDamageCalculator.Power(p.Level,power,Stat(p,stat),Stat(target,stat+1),
            p.Stages[stat],target.Stages[stat+1],factor) ?? throw new InvalidOperationException("缺少威力面板");
        int hit = range.Min + (int)Math.Round((range.Max-range.Min)*line.Roll);
        Damage(target,hit,true,move.Property);
        if (!target.Died && FixedDamageForecast.Protected(target,2397))
        {
            int slot = Array.IndexOf(target.SkillIds,(ushort)2397);
            if (slot < 0 || target.KnownPpAt(slot) is not byte pp) throw new InvalidOperationException("铠甲 PP 未知");
            int reflected = VioletRules.Counter(target.MaxHp-target.Hp,catalog.Skill(2397)!.PpMax-pp);
            log.Add("铠甲反伤");
            Damage(p,reflected);
        }
        return hit;
    }

    private void Resolve(bool mine, SpiritState p, SpiritState target, CombatSkill move, int enemy, bool first, bool miss)
    {
        Status self = Fx(p), other = Fx(target);
        bool soul = self.FullSoul && move.DamageType is 1 or 2;
        if (soul) self.FullSoul = false;
        switch (move.Id)
        {
            case 1401:
                int tier = p.Hp*4 <= p.MaxHp ? 2 : p.Hp*2 < p.MaxHp ? 1 : 0;
                if (!miss) Power(p,target,move,50*tier);
                OtherPp(target,0,-1-tier);
                if (tier > 0) foreach (var ally in Team(mine)) Heal(ally,p.MaxHp*tier/5);
                break;
            case 2592:
                if (!miss)
                {
                    int gap = Math.Abs(Stat(target,1)-Stat(target,3));
                    Power(p,target,move,Math.Min(200,105+gap/5)-move.PowerValue);
                    if (Field != 18) Damage(target,Math.Max(0,(target.Hp*35-gap*70)/100),element:move.Property);
                }
                if (other.LastSkill > 0 && Array.IndexOf(target.SkillIds,(ushort)other.LastSkill) is >= 0 and var last)
                    Change(target,last,-2);
                self.Ink = true;
                break;
            case 2397:
                Summon(VioletRules.Mist,5);
                Guard(p,2397,5,true);
                Heal(p,p.MaxHp/2);
                break;
            case 2398:
                if (!miss)
                {
                    int amount = VioletRules.ColdSong(p.MaxHp,Stat(p,2));
                    Damage(target,amount,element:move.Property);
                    Bench(!mine,amount);
                    self.Dodge = true;
                }
                if (Field == VioletRules.Mist) { other.Extra = 3; target.ExtraPp = true; }
                else { other.Mark = true; other.Reverse = true; }
                break;
            case 2399:
                if (miss) break;
                // Evaluate both timings explicitly. A newly generated shield is not guaranteed protection.
                bool immune = VioletRules.TripleImmune(target,Field);
                if (target.Id == 3300 && !other.HadShield && target.Shield > 0 && !line.NewShieldImmediate &&
                    !target.FieldStatusKnown && !target.Guards.Any(g => g.Active) && Field != 12)
                { immune = false; log.Add("按新盾尚未免控推演"); }
                if (!immune) { other.Locked = 2; log.Add("下轮起禁锢2"); }
                else if (!target.ImmuneDebuff && target.StageLockTurns == 0)
                    for (int i=0;i<target.Stages.Length;i++) target.Stages[i] = Math.Min(0,target.Stages[i]);
                bool hurtFirst = self.Hurt;
                Power(p,target,move,hurtFirst ? 30 : 0);
                for (int i=0;i<4;i++)
                    if (catalog.Skill(target.SkillIds[i]) is { } skill)
                        Change(target,i,-VioletRules.Delete(skill.PpMax,hurtFirst));
                if (!hurtFirst && VioletRules.RecoverSlot(p) is int back) Change(p,back,2);
                break;
            case 3650:
                bool charged = p.CrystalExcited == true;
                Summon(charged ? 4 : 18,6);
                Guard(p,3650,6,charged);
                Heal(p,p.MaxHp*(charged ? 55 : 50)/100);
                break;
            case 3651:
                if (Field != 18)
                {
                    if (BloodRules.IsEnvironment(Field,catalog) && Field != 21)
                        State.WeatherEndRound = State.Round + (uint)Math.Max(0,State.WeatherLeft-3);
                    else Summon(18,Math.Min(5,State.WeatherLeft+2));
                }
                p.Stages[0] = Math.Max(1,p.Stages[0]);
                if (Field == 18) p.Shield = Math.Min(400,p.Shield+30*Math.Min(State.WeatherLeft,5));
                if (!miss)
                {
                    if (p.CrystalExcited == true && other.Electron == 0)
                    {
                        other.Electron = 3;
                        target.ExtraPp = true;
                        if (!self.MatrixUsed)
                        {
                            p.Stages[1] = Math.Min(6,p.Stages[1]+1);
                            p.Stages[3] = Math.Min(6,p.Stages[3]+1);
                            self.MatrixUsed = true;
                        }
                    }
                    Power(p,target,move);
                }
                if (p.CrystalExcited != true) log.Add("基态极矩续段未模拟");
                break;
            case 1768:
                if (miss) break;
                int stages = p.Stages.Sum(x => Math.Max(x,0));
                int mountain = Power(p,target,move,Math.Min(stages*50,300));
                Damage(target,mountain*3/10,element:move.Property);
                if (target.Stages.All(x => x<=0)) OtherPp(target,0,-2);
                if (Field == 9) Heal(p,p.MaxHp/5); else Bench(!mine,mountain*3/10);
                break;
            case 3652:
                bool powerReply = enemy>0 && catalog.Skill((uint)enemy)?.DamageType is 1 or 2;
                if (powerReply) Summon(4,3);
                if (miss) break;
                Power(p,target,move);
                if (!AdviceControl.Immune(target,2,Field)) other.Paralyzed = true;
                int delete = 1;
                if (!self.Hurt)
                {
                    if (p.Stages[1]!=target.Stages[1] || p.Stages[3]!=target.Stages[3]) delete++;
                    foreach (int i in new[]{1,3}) p.Stages[i] = target.Stages[i];
                    foreach (int i in new[]{0,2}) target.Stages[i] = Math.Min(0,target.Stages[i]);
                }
                OtherPp(target,0,-delete);
                if (Array.IndexOf(p.SkillIds,(ushort)3650) is >= 0 and var charge) Change(p,charge,1);
                if (powerReply) Damage(target,(p.MaxHp-p.Hp)*35/100,element:move.Property);
                else if (other.Electron > 0) { other.Electron = 0; target.ExtraPp = other.Extra>0; other.PriorityPenalty = 1; }
                break;
            case 3993:
                Guard(p,3993,5,false);
                Heal(p,p.MaxHp*4/10);
                self.FullSoul = p.Hp == p.MaxHp;
                if (!miss) Power(p,target,move);
                break;
            case 3994:
                if (miss) break;
                Power(p,target,move);
                if (!AdviceControl.Immune(target,7,Field))
                {
                    other.Confused = 1;
                    Heal(p,p.MaxHp);
                    OtherPp(p,3994,2);
                }
                self.RecordedSkill = enemy;
                self.Record = 4;
                break;
            case 3995:
                if (!first) Summon(1,4);
                if (miss) break;
                Power(p,target,move,Math.Min(80,20*target.Stages.Sum(s=>Math.Max(0,s))));
                p.Stages[2] = Math.Min(6,p.Stages[2]+1);
                Damage(target,Math.Min(150,Stat(target,3)/5),element:move.Property);
                if (target.Stages.Any(s=>s>=2)) log.Add("清强追伤未模拟");
                break;
            case 3996:
                if (miss) break;
                Damage(target,Math.Min(300,60+(p.MaxHp-p.Hp)*4/10),element:move.Property);
                OtherPp(p,3996,1);
                if (p.Hp*2<=p.MaxHp)
                    for (int i=0;i<4;i++)
                        if (catalog.Skill(target.SkillIds[i]) is { } m) Change(target,i,-Math.Min(5,(m.PpMax*15+99)/100));
                log.Add("诅咒与精力记录未模拟");
                break;
            default: throw new NotSupportedException($"未知技能 {move.Id}");
        }
        if (soul && !miss && !p.Died)
        {
            Damage(target,80,element:move.Property);
            if (enemy > 0 && Array.IndexOf(target.SkillIds,(ushort)enemy) is >= 0 and var slot) Change(target,slot,-2);
        }
        if (move.Id != 3994 && self.Record > 0 && --self.Record >= 0 && self.RecordedSkill == enemy)
            log.Add("触发吞光复读，追加段未模拟");
    }
}
