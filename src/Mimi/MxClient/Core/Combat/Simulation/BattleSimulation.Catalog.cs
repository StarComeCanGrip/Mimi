using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // One immutable plan per actual pairing of species and skill. Forks share the
    // plans, never the HP, PP, stages, field or decisions used to evaluate them.
    private sealed record Plan(Op[] Ops,bool Power,bool Partial,bool Formula=false)
    {
        internal bool Opaque => !Formula && !Power && Ops.Length==0;
    }
    private readonly Dictionary<(uint,uint),Plan> plans;
    internal bool Unresolved { get; private set; }
    internal bool AppliedPartial { get; private set; }
    internal bool ProbeMaximum { get; set; }
    internal bool NeedsProbe => plans.Values.Any(x=>x.Ops.Any(op=>op.Kind is Effect.UnspecifiedHit or Effect.UnspecifiedDrop)) ||
        Carries(Mine,1038) && Rival.Buffs.Exists(b=>b.Id==4) || Carries(Rival,1038) && Mine.Buffs.Exists(b=>b.Id==4);
    internal string[] PartialMoves => plans.Where(x=>x.Value.Partial)
        .Select(x=>$"{catalog.Skill(x.Key.Item2)?.Name ?? "未知技能"}({x.Key.Item2})"+(x.Value.Opaque?"效果未定":"部分效果")).Distinct().ToArray();

    private Dictionary<(uint,uint),Plan> CompileMoves()
    {
        var result=new Dictionary<(uint,uint),Plan>();
        foreach(var p in State.MySpirits.Concat(State.RivalSpirits))
        foreach(ushort id in p.SkillIds)
        {
            if(id==0 || id==3298 && p.Id==3152 || HasDedicatedRule(id) || id==1680 && p.Id==2348 || result.ContainsKey((p.Id,id))) continue;
            result[(p.Id,id)]=catalog.Skill(id) is {} move ? Compile(p,move) : new([],false,true);
        }
        return result;
    }

    private static readonly string[] Stats=["物攻","物防","魔攻","魔防","速度","命中","闪避"];
    private static readonly Regex StageText=new(@"^(强化|提升|提高|降低|削弱)(自身|对手|对方)(?:([1-6])级)?(物攻|物防|魔攻|魔防|速度|命中|闪避)(?:强化)?(?:([1-6])级)?$");
    private static readonly Regex Quantified=new(@"^(回复自身|恢复自身|获得|造成|额外造成|追加|吸取对手|删除对手全技能|删除对手最近使用技能|删除对手本回合技能|回复自身其他技能|回复自身全技能)([0-9]{1,4})(%最大精力|%精力|点精力|点护盾|点固伤|点固定伤害|PP)$");
    private static readonly Regex Protection=new(@"^免疫异常([与和及]负面)?([1-9])回合$");
    private static readonly Regex SimpleControl=new(@"^(?:令|使|让)?(?:对手|对方)?(?:陷入|进入)?(恐惧|睡眠|催眠|冰冻|麻醉|混乱|迷惑|束缚)(?:对手|对方)?$");
    private static readonly Regex Summoning=new(@"^召唤(暴晒|阴雨|冰雹|雷暴|暗黑城|血月|芬芳|迷雾|陨石|铁壁)(?:天气|环境)([1-9])回合$");

    private Plan Compile(SpiritState p,CombatSkill move)
    {
        if(HasFormula((int)move.Id)) return new([],false,true,true);
        var desc=Codex.SkillDesc(move.Id);
        string text=string.IsNullOrWhiteSpace(desc?.Desc)?move.Description:desc.Desc;
        if(!string.IsNullOrWhiteSpace(desc?.Desc2)) text+="\n"+desc.Desc2;
        if(ForumBattleRules.For(p.Id).Moves.TryGetValue(move.Id,out var full) &&
            !full.Contains("\n效果参照")) text=full[(full.IndexOf('\n')+1)..];
        bool power=move.DamageType is 1 or 2 && move.PowerValue>0;
        var ops=new List<Op>();
        bool partial=false;
        // Parse only complete, unconditional clauses. Do not lift an effect out
        // of a conditional, passive, delayed, random or multi-turn sub-rule.
        foreach(string raw in text.Split(['。','\n','；'],StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries))
        {
            if(raw is "必中" or "非必中" or "非必中，miss无效") continue;
            if(raw.Contains('：') || raw.StartsWith("被动") || raw.StartsWith("回合内"))
            {partial=true;break;}
            if(raw.Contains("概率") || raw.Contains("几率") || raw.Contains("机率"))
            {
                partial=true;
                int comma=raw.IndexOf('，');
                if(comma>0 && Parse(raw[..comma]) is {} unconditional) ops.Add(unconditional);
                continue;
            }
            if(raw.StartsWith("若") || raw.StartsWith("当") || raw.StartsWith("如果") ||
                raw.Contains("则"))
            {partial=true;continue;}
            string clause=Regex.Replace(raw,@"^(?:（\d+）|命中后|命中时)","");
            foreach(string part in clause.Split(["，","并","随后"],StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries))
            {
                if(part is "给对手造成一定伤害" or "给对手造成一定的伤害")
                {
                    if(!power) {ops.Add(new(Effect.UnspecifiedHit));partial=true;}
                    continue;
                }
                if(part=="降低对手速度等级") {ops.Add(new(Effect.UnspecifiedDrop));partial=true;continue;}
                if(Parse(part) is {} op) ops.Add(op);
                else partial=true;
            }
        }
        // Some catalog descriptions give only the scope. Reuse the client’s
        // verified guard durations, never equating conditional/partial immunity
        // with unconditional full protection.
        if(!ops.Any(x=>x.Kind==Effect.Guard) && text.Contains("免疫异常") &&
            AdviceGuard.For(p,move,Field) is {Conditional:false,Scope:"AllAbnormal",Turns:>0} g &&
            RuleBook.Skill(move.Id)?.GuardTurns==g.Turns)
        {
            ops.Add(new(Effect.Guard,g.Turns,Target:text.Contains("免疫异常与负面") || text.Contains("免疫异常和负面")));
            partial=true;
        }
        if(power)ops.Add(new(Effect.Power));
        return new(ops.ToArray(),power,partial || string.IsNullOrWhiteSpace(text) || !power && ops.Count==0);

        static Op? Parse(string part)
        {
            switch(part)
            {
                case "净化自身": case "净化自身异常与负面": return new(Effect.Cleanse);
                case "回复自身全部精力": case "回复自身全部血量": return new(Effect.Heal,100);
                case "清除对手正面强化": case "清除对方正面强化": return new(Effect.Clear);
                case "强制清除对手正面强化": return new(Effect.Clear,1);
                case "倒置对手正面强化": return new(Effect.Invert);
                case "获得1回合必闪": case "闪避后手非必中技能": return new(Effect.Dodge);
                case "驱逐对手": case "强制驱逐对手": return new(Effect.Expel);
            }
            if(Protection.Match(part) is {Success:true} guard)
                return new(Effect.Guard,int.Parse(guard.Groups[2].Value),Target:guard.Groups[1].Success);
            if(StageText.Match(part) is {Success:true} stage)
            {
                var g=stage.Groups;
                if(!int.TryParse(g[3].Value+g[5].Value,out int n) || n>6) return null;
                return new(Effect.Stage,g[1].Value is "降低" or "削弱"?-n:n,Array.IndexOf(Stats,g[4].Value),g[2].Value!="自身");
            }
            if(SimpleControl.Match(part) is {Success:true} status && (part.Contains("对手") || part.Contains("对方")))
                return new(Effect.Status,status.Groups[1].Value switch
                { "恐惧"=>8,"催眠" or "睡眠"=>1,"冰冻"=>4,"麻醉"=>2,"混乱"=>7,"迷惑"=>11,_=>13 });
            if(Summoning.Match(part) is {Success:true} weather)
                return new(Effect.Field,int.Parse(weather.Groups[2].Value),weather.Groups[1].Value switch
                { "暴晒"=>1,"阴雨"=>2,"冰雹"=>3,"雷暴"=>4,"暗黑城"=>5,"血月"=>13,"铁壁"=>15,"芬芳"=>16,"迷雾"=>17,_=>18 });
            if(Quantified.Match(part) is not {Success:true} q) return null;
            int value=int.Parse(q.Groups[2].Value);
            return (q.Groups[1].Value,q.Groups[3].Value) switch
            {
                ("回复自身" or "恢复自身","%最大精力" or "%精力")=>new(Effect.Heal,value),
                ("回复自身" or "恢复自身","点精力")=>new(Effect.Restore,value),
                ("获得","点护盾")=>new(Effect.Shield,value),
                ("造成" or "追加" or "额外造成","点固伤" or "点固定伤害")=>new(Effect.Fixed,value),
                ("吸取对手","点精力")=>new(Effect.Drain,value),
                ("删除对手全技能","PP")=>new(Effect.Delete,value),
                ("删除对手最近使用技能","PP")=>new(Effect.Delete,value,1),
                ("删除对手本回合技能","PP")=>new(Effect.Delete,value,2),
                ("回复自身其他技能","PP")=>new(Effect.Refund,value,1),
                ("回复自身全技能","PP")=>new(Effect.Refund,value),
                _=>null
            };
        }
    }

    private void ApplyCatalogMove(SpiritState p,SpiritState t,CombatSkill move,int enemy,bool first,bool miss)
    {
        if(!plans.TryGetValue((p.Id,move.Id),out var plan)) plan=Compile(p,move);
        AppliedPartial|=plan.Partial;
        if(plan.Formula)
        {
            FormulaMove(p,t,move,enemy,first,miss);
            return;
        }
        if(miss && BattleAccuracy.Rule(move,p,t,Field,State,catalog,first:first)!=HitRule.GuaranteedEffects) return;
        if(plan.Opaque)
        {
            // Neither predict a free hit for the other side nor advance a
            // fictitious future position. Only this cell stops at the cast.
            Unresolved=true;
            log?.Add($"{move.Name}({move.Id})效果未定，分支止于施放");
            return;
        }
        if(plan.Partial) log?.Add($"{move.Name}部分效果未定");
        ApplyEffects(p,t,move,enemy,first,miss,plan.Ops);
    }
}
