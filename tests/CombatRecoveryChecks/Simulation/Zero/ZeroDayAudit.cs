using System.Text.Json;
using MxClient.Core.Combat;
using MxClient.Core.Replay;

// Replay one recorded step at a time. The diagnostic never updates live stats or search weights.
internal sealed partial class ZeroTrial
{
    // Decode the first battle only. No action advice or session writes during an audit.
    private BattleExperience ReadReplay(string path,bool allowIncomplete=false)
    {
        var (plan,start)=ReplayPlan.LoadFirstBattle(path);
        var replay=plan.CreateReplay(start,catalog);
        BattleExperienceSession? session=null;
        foreach(var step in plan.Steps.Skip(start))
        {
            if(!BattleReplay.IsBattleFrame(step.Cmd))continue;
            var state=replay.Model.State;
            var before=session?.Before(state,state.Round+1);
            var version=replay.SnapshotVersion;
            replay.Feed(step.Cmd,step.Body);
            if(replay.SnapshotVersion==version)continue;
            state=replay.Model.State;
            switch(step.Cmd)
            {
                case ReplayPlan.CmdStart:
                    if(session!=null)throw new InvalidDataException("首场未结束就出现了第二个开局");
                    session=BattleExperienceSession.Start(state,true,false,true);break;
                case 720898 or 720904:session?.Ready(state);break;
                case 720903:session?.Switched(before,state,CombatCodec.DecodeReplaceSpirit(step.Body));break;
                case ReplayPlan.CmdRound:
                    var fight=CombatCodec.DecodeFightResult(step.Body);
                    if(Environment.GetEnvironmentVariable("MIMI_AUDIT_HITS")=="1")
                    {
                        foreach(var hit in fight.Blocks.Select(x=>x.Value).OfType<AttackResInfo>())
                        {
                            var deltas=hit.AttackAffects.Where(x=>!x.IsPp && x.HpVar!=null).Select(x=>
                                $"{(x.Id==state.MyUin?"M":"R")}{x.Index} {x.HpVar.HpV}={x.HpVar.HpLeft}");
                            var pp=hit.AttackAffects.Where(x=>x.IsPp).Select(x=>
                                $"{(x.Id==state.MyUin?"M":"R")}{x.Index} PP[{string.Join(",",x.PpVar)}]");
                            var stages=hit.AttackAffects.Where(x=>!x.IsPp && x.ProVars is {} v &&
                                (v.Pa!=0 || v.Pd!=0 || v.Ma!=0 || v.Md!=0 || v.Ve!=0 || v.Sp!=0 || v.Dp!=0 || v.Crit!=0))
                                .Select(x=>$"{(x.Id==state.MyUin?"M":"R")}{x.Index} Δ[{x.ProVars.Pa},{x.ProVars.Pd},{x.ProVars.Ma},{x.ProVars.Md},{x.ProVars.Ve},{x.ProVars.Sp},{x.ProVars.Dp},{x.ProVars.Crit}]");
                            Console.WriteLine($"{Path.GetFileNameWithoutExtension(path)} R{fight.Round} {hit.SkillId} {(hit.IsShaut?"*":"-")} {string.Join(" ",deltas.Concat(pp).Concat(stages))}");
                        }
                    }
                    session?.Settled(before,state,fight,replay.Rules.Continuations);
                    break;
            }
            if(step.Cmd==ReplayPlan.CmdRound && !replay.InBattle)break;
        }
        return session?.Finish(replay.Model.State.CombatType,replay.Model.State.Finished)
            ?? (allowIncomplete?session?.AuditSnapshot(replay.Model.State.CombatType):null)
            ?? throw new InvalidDataException("未找到可复核的对战回合");
    }

    // Old experience files have the player's submitted command, while the raw
    // stream has per-hit losses. Match the complete action sequence before
    // enriching any step. RestoreTurn consumes strictly earlier steps only.
    private BattleExperience ReadWithHits(string path)
    {
        var match=JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(path))!;
        string sidecar=Path.ChangeExtension(path,".hits.jsonl");
        if(!File.Exists(sidecar))return match;
        var raw=ReadReplay(sidecar);
        if(raw.Mode!=match.Mode || raw.Steps.Length!=match.Steps.Length)throw new InvalidDataException("对战和报文不匹配");
        for(int i=0;i<match.Steps.Length;i++)
        {
            var a=match.Steps[i];var b=raw.Steps[i];
            static object Signature(ExperienceAction x)=>(x.Side,x.Index,x.Kind,x.Skill,x.SwitchTo,x.Critical,x.Miss,x.Type);
            static object Pet(AdvicePet p)=>(p.Index,p.Species,p.Hp,p.Active);
            if(a.Round!=b.Round || !a.Actions.Select(Signature).SequenceEqual(b.Actions.Select(Signature)) ||
                !a.After.Mine.Select(Pet).SequenceEqual(b.After.Mine.Select(Pet)) ||
                !a.After.Rival.Select(Pet).SequenceEqual(b.After.Rival.Select(Pet)))
                throw new InvalidDataException($"R{a.Round} 对战和报文不匹配");
            for(int k=0;k<a.Actions.Length;k++)
                a.Actions[k]=a.Actions[k] with {TargetLoss=b.Actions[k].TargetLoss,
                    CriticalFlag=a.Actions[k].CriticalFlag??b.Actions[k].CriticalFlag,
                    Continuation=a.Actions[k].Continuation??b.Actions[k].Continuation,
                    TargetDamageHits=b.Actions[k].TargetDamageHits,ActorDamageHits=b.Actions[k].ActorDamageHits,
                    TargetHpChanges=b.Actions[k].TargetHpChanges??a.Actions[k].TargetHpChanges,
                    ActorHpChanges=b.Actions[k].ActorHpChanges??a.Actions[k].ActorHpChanges,
                    SelfTarget=b.Actions[k].SelfTarget || a.Actions[k].SelfTarget,
                    Facts=a.Actions[k].Facts | b.Actions[k].Facts,Receipt=b.Actions[k].Receipt??a.Actions[k].Receipt,
                    Star=b.Actions[k].Star??a.Actions[k].Star,
                    PrisonHeal=b.Actions[k].PrisonHeal,PrisonPercent=b.Actions[k].PrisonPercent};
        }
        return match;
    }

    private void AuditDay(DateOnly day,string[] external,bool onlyFiles=false,string? output=null)
    {
        string dir=output??(onlyFiles?$"{Dir}/audit-files":$"{Dir}/audit-{day:yyyyMMdd}");
        Directory.CreateDirectory(dir);
        using var file=new StreamWriter(dir+"/day.jsonl");
        using var coverage=onlyFiles?new StreamWriter(dir+"/coverage.jsonl"):null;
        var tested=new HashSet<(uint,ushort)>();
        using var probe=new StreamWriter(dir+"/damage-fit.jsonl");
        var unique=new HashSet<string>();
        var paths=onlyFiles?external:Directory.EnumerateFiles(BattleExperienceStore.Root,"*.json").Concat(external);
        foreach(var path in paths.OrderBy(Path.GetFileName))
        {
            string prefix=Path.GetFileName(path).Split('-')[0];
            if(!onlyFiles && (!DateOnly.TryParseExact(prefix,"yyyyMMdd",out var utc)||Math.Abs(utc.DayNumber-day.DayNumber)>1))continue;
            if(onlyFiles && !unique.Add(Path.GetFullPath(path)))continue;
            bool raw=onlyFiles && path.EndsWith(".jsonl",StringComparison.OrdinalIgnoreCase);
            var match=raw?ReadReplay(path,allowIncomplete:true):ReadWithHits(path);
            var local=match.EndedUtc.ToUniversalTime().AddHours(8);
            if(!onlyFiles && (DateOnly.FromDateTime(local)!=day||!unique.Add(match.EndedUtc.ToString("O"))))continue;
            var date=onlyFiles?(raw?Path.GetFileNameWithoutExtension(path):local.ToString("HHmmss")):local.ToString("dd-HHmm");
            if(raw && match.ResultCode==0)Console.WriteLine($"{date} 未结束，仅复核 {match.Steps.Length} 个已记录步骤");
            var fits=new Dictionary<(int slot,uint species,int stat),PanelHistory>();
            RivalPanelEvidence? evidence=null;
            // 仅用于外部录像的面板敏感性复算。输入物种编号及含装备、守护兽的总值。
            bool trialPanel=uint.TryParse(Environment.GetEnvironmentVariable("MIMI_AUDIT_SPECIES"),out var trialSpecies);
            int.TryParse(Environment.GetEnvironmentVariable("MIMI_AUDIT_MAGIC"),out int trialTotal);
            int.TryParse(Environment.GetEnvironmentVariable("MIMI_AUDIT_RESIST"),out int trialResist);
            int.TryParse(Environment.GetEnvironmentVariable("MIMI_AUDIT_PHYSICAL_DEFENSE"),out int trialDefense);
            var draws=onlyFiles && Environment.GetEnvironmentVariable("MIMI_AUDIT_POWER_DRAWS") is {Length:>0} json
                ?JsonSerializer.Deserialize<double[]>(json):null;
            if(draws?.Any(x=>x is <0 or >1)==true)throw new InvalidDataException("浮动抽样必须在 0 到 1 之间");
            for(int i=0;i<match.Steps.Length;i++)
            {
                var step=match.Steps[i];
                var state=BattleLab.RestoreTurn(match,i);
                state.CombatType=match.Mode;
                state.RivalEvidence=evidence;
                // Carry estimates forward only. The current state remains frozen for all audit branches.
                evidence=BattleSimulation.LearnRivalPanel(catalog,state,
                    BattleSimulation.RecordedEvents([step]),step.Round);
                var p=state.MyActive!; var t=state.RivalActive!;
                if(onlyFiles && trialPanel && t.Id==trialSpecies && t.OwnStats==null && (trialTotal>0 || trialResist>0 || trialDefense>0))
                {
                    var gear=BattleGear.From(t);
                    var guard=state.RivalGuardianStats;
                    static ushort? BaseStat(int total,int flat)=> total<=0?null:total>flat
                        ?checked((ushort)(total-flat)):throw new InvalidDataException("试算总值必须大于装备与守护加成之和");
                    t.OwnStats=new(null,BaseStat(trialDefense,(gear?.Defense??0)+(guard?.Defend??0)),
                        BaseStat(trialTotal,(gear?.Magic??0)+(guard?.MagicAttack??0)),
                        BaseStat(trialResist,(gear?.Resist??0)+(guard?.MagicDefend??0)));
                }
                bool replace=p.Died||t.Died;
                var actions=step.Actions.Where(x=>x.Kind=="Skill" && !BattleSimulation.EmptySlotFollow(step,x) ||
                    x.Kind=="Switch"&&(x.Type==21||replace && x.Type==17||x.Index==x.SwitchTo)).ToArray();
                ExperienceAction? A(bool own)=>actions.FirstOrDefault(x=>x.Side==(own?"Mine":"Rival"));
                var m=A(true);var r=A(false);
                // Replay diagnostics only. Do not use the receipt to select a move.
                (int Own,int Other) PrisonRoll(bool own,ExperienceAction? action,ExperienceAction? other)
                {
                    if(action is not {Skill:3817,PrisonHeal:>0} ||
                       !BloodRules.HasAwakenedTalent(own?p:t,120))return default;
                    bool opposing=other is {Kind:"Skill",Skill:uint id} && catalog.Skill(id) is {} skill &&
                        VeilRules.RandomPriority(own?t:p,skill);
                    int uses=1+SimEvent.CurrentUses(state.SimHistory,own,action.Index,3817);
                    return VeilRules.GuardDraws(uses,action.PrisonPercent,action.PrisonHeal,opposing);
                }
                var (mineMark,rivalMark)=VeilRules.MergeDraws(PrisonRoll(true,m,r),PrisonRoll(false,r,m));
                var follows=step.Actions.Where(x=>x.Skill.HasValue && (x.Continuation!=null || x.Kind=="Continuation" || BattleSimulation.EmptySlotFollow(step,x) ||
                    x.Kind=="Skill" && x.Skill==3655 && !ReferenceEquals(x,A(x.Side=="Mine"))))
                    .Select(x=>new SimLine.FollowRoll(1,x.Side=="Mine",x.Skill!.Value,x.Continuation?.Critical??x.Critical,x.Miss)).ToArray();
                var recorded=match.UnresolvedChoices?.FirstOrDefault(x=>x.Choice.Round==step.Round&&x.Choice.Actor==p.Index);
                bool FollowOnly(bool own)=>A(own)==null && (!own || recorded==null) &&
                    step.Actions.Any(x=>x.Side==(own?"Mine":"Rival") && BattleSimulation.EmptySlotFollow(step,x));
                BattleSimulation Build(double roll,Action<bool,uint,int>? observe=null,bool? order=null,SimLine.ChaiKeRoll[]? expressions=null,
                    BattleSimulation.PowerRolls? scale=null,bool thaw=false)=>Create(state,new SimLine("audit",[],Roll:roll,MineWinsTie:actions.FirstOrDefault()?.Side!="Rival",
                    MineDraws:mineMark==0?null:[mineMark-1],RivalDraws:rivalMark==0?null:[rivalMark-1],
                    MissMine:m?.Miss==true?[1]:null,MissRival:r?.Miss==true?[1]:null,
                    CriticalMine:m?.Critical==true?[1]:null,CriticalRival:r?.Critical==true?[1]:null){ObservePower=observe,ReplayFirst=order,RecordedAccuracy=true,FollowRolls=follows,ChaiKeRolls=expressions,
                        AuditPowerScale=scale,AuditInstantThaw=thaw,MineFollowOnly=FollowOnly(true),RivalFollowOnly=FollowOnly(false),
                        MineSelfTarget=m?.SelfTarget==true,RivalSelfTarget=r?.SelfTarget==true,
                        MinePlannerRecoil=Recoil(m,p),RivalPlannerRecoil=Recoil(r,t)});
                bool Recoil(ExperienceAction? action,SpiritState actor) =>
                    action is {Skill:1405,ActorHpChanges:{} changes} && changes.Any(h=>h.HpV == -actor.MaxHp);
                // Preserve per-cast power even on overkill. Net HP cannot distinguish
                // a barely lethal hit from a badly overestimated follow-up.
                var powers=new List<(bool mine,uint skill,int amount)>();
                void TrackPower(bool mine,uint skill,int amount)=>powers.Add((mine,skill,amount));
                var sim=Build(.5,TrackPower);
                if(i==0 && coverage!=null)
                foreach(bool ownSide in new[]{true,false})
                foreach(var member in ownSide?state.MySpirits:state.RivalSpirits)
                foreach(var move in member.SkillIds)
                {
                    if(move==0 || !tested.Add((member.Id,move)))continue;
                    var info=catalog.Skill(move);
                    string? error=null;
                    int checkedCases=0;
                    bool syntheticHp=false;
                    try
                    {
                        foreach(bool first in new[]{true,false})
                        foreach(bool miss in new[]{true,false})
                        {
                            var probeGame=Build(.5,order:first==ownSide);
                            var board=probeGame.State;
                            if(ownSide)board.MyActiveIndex=member.Index;else board.RivalActiveIndex=member.Index;
                            var actor=ownSide?board.MyActive!:board.RivalActive!;
                            var foe=ownSide?board.RivalActive!:board.MyActive!;
                            // Skill coverage probes use a private board. A fainted reserve
                            // cannot cast in the original position, or in a replacement step.
                            if(actor.Died){actor.Hp=actor.MaxHp;syntheticHp=true;}
                            if(foe.Died){foe.Hp=foe.MaxHp;syntheticHp=true;}
                            actor.SetKnownPp(Array.IndexOf(actor.SkillIds,move),(byte)Math.Max(1,(int)(info?.PpMax??1)));
                            var game=Create(board,new SimLine("coverage",[],MissMine:miss&&ownSide?[1]:null,
                                MissRival:miss&&!ownSide?[1]:null){ReplayFirst=first==ownSide});
                            var foeMove=foe.SkillIds.First(x=>x>0);
                            game.Play(ownSide?move:foeMove,ownSide?foeMove:move);
                            if(game.Unresolved || game.AppliedPartial)throw new InvalidOperationException("未完成结算");
                            if(game.State.MySpirits.Concat(game.State.RivalSpirits).Any(q=>q.Hp>q.MaxHp || q.Shield<0))
                                throw new InvalidOperationException("血量或护盾越界");
                            checkedCases++;
                        }
                    }
                    catch(Exception ex){error=ex.Message;}
                    coverage.WriteLine(JsonSerializer.Serialize(new{species=member.Id,pet=catalog.Spirit(member.Id)?.Name,
                        move,name=info?.Name,checkedCases,syntheticHp,error},Options));
                }
                int? Cmd(bool own)
                {
                    var x=A(own);
                    var legal=sim.LegalActions(own);
                    if(x?.Skill is uint id)return (int)id;
                    if(x?.SwitchTo is int slot)return -slot;
                    if(legal is [0])return 0;
                    if(own&&recorded?.Choice.Skill>0&&r?.Skill!=null)return (int)recorded.Choice.Skill;
                    if(own&&!replace&&recorded?.Choice.Target>0&&r?.Skill!=null)return -(int)recorded.Choice.Target;
                    if(legal is [var only]&&only>0&&step.Actions.Any(z=>z.Side==(own?"Mine":"Rival")&&z.Kind=="Continuation"&&z.Skill==only))return only;
                    return null;
                }
                int? a=Cmd(true),b=Cmd(false);
                string Name(int? v,bool mine)=>v==null?"未记录":v==0?"停动":TwoPlyBattleSearch.Name(v.Value,state,mine,catalog);
                var line=new{date,incomplete=match.ResultCode==0,EndedUtc=raw?(DateTime?)null:match.EndedUtc,i,step.Round,replace,mine=catalog.Spirit(p.Id)?.Name,rival=catalog.Spirit(t.Id)?.Name,
                    recordedFirst=actions.FirstOrDefault()?.Side,firstMove=actions.FirstOrDefault()?.Skill,mineMark,rivalMark,
                    a,b,ma=Name(a,true),mb=Name(b,false),crit=step.Actions.Any(z=>z.Critical),miss=step.Actions.Any(z=>z.Miss),partial=sim.PartialMoves,
                    panelEvidence=RivalPanelEvidence.Describe(t,state.RivalEvidence),
                    mp=sim.PanelOf(sim.State.MyActive!),rp=sim.PanelOf(sim.State.RivalActive!),typea=a>0?catalog.Skill((uint)a)?.DamageType:null,typeb=b>0?catalog.Skill((uint)b)?.DamageType:null};
                void Print(object result)=>file.WriteLine(JsonSerializer.Serialize(new{line,result,actual=step.After,
                    casts=step.Actions.Select(x=>new{x.Side,x.Kind,x.Skill,x.Miss,x.Critical,x.DirectHit,x.TargetLoss,x.SelfTarget,
                        x.CriticalFlag,x.Continuation,x.TargetDamageHits,x.ActorDamageHits,x.TargetHpChanges,x.ActorHpChanges,x.Star,x.PrisonHeal,x.PrisonPercent})},Options));
                if(a==null||b==null)
                {
                    if(!replace && (a==null)!=(b==null) && (a??b)>0)
                    {
                        bool missingMine=a==null;
                        var after=(missingMine?step.After.Mine:step.After.Rival).Single(q=>q.Active);
                        if(after.Hp==0)
                        {
                            var tries=sim.LegalActions(missingMine).Where(x=>x!=0).SelectMany(move=>
                                new[]{0.0,.5,1.0}.Select(roll=>
                            {
                                var probeHits=new List<int>();
                                var probeGame=Build(roll,(mine,id,n)=>{if(mine!=missingMine)probeHits.Add(n);});
                                // A speculative reply can tie on priority in an old replay
                                // with no speed data. Keep that probe separate from actual turns.
                                try { probeGame.Play(a??move,b??move); }
                                catch(Exception ex) when(ex is InvalidOperationException or ArgumentException)
                                {
                                    return (object)new{move,roll,Unresolved=true,error=ex.Message};
                                }
                                var victim=BattleState.Find(missingMine?probeGame.State.MySpirits:probeGame.State.RivalSpirits,after.Index)!;
                                var caster=missingMine?probeGame.State.RivalActive:probeGame.State.MyActive;
                                return new{move,roll,probeGame.FirstSide,victim.Hp,probeGame.Unresolved,probeHits,casterHp=caster?.Hp};
                            })).ToArray();
                            file.WriteLine(JsonSerializer.Serialize(new{line,result="缺少指令",actual=step.After,tries,
                                casts=step.Actions.Select(x=>new{x.Side,x.Kind,x.Skill,x.Miss,x.Critical,x.DirectHit,x.TargetLoss,
                                    x.CriticalFlag,x.Continuation,x.TargetDamageHits,x.ActorDamageHits,x.TargetHpChanges,x.ActorHpChanges})},Options));
                            continue;
                        }
                    }
                    Print("缺少指令");continue;
                }
                if(!sim.LegalActions(true).Contains(a.Value)||!sim.LegalActions(false).Contains(b.Value)){Print("动作不合法");continue;}
                object Run(BattleSimulation model)
                {
                    powers.Clear();
                    var turn=model.Play(a.Value,b.Value);
                    if(model.Unresolved)throw new InvalidOperationException("未建模");
                    return new{turn.Actions,turn.Field,model.State.WeatherLeft,model.Tied,model.RefundMask,model.FirstSide,
                        powerHits=powers.Select(q=>new{q.mine,q.skill,q.amount}).ToArray(),
                        model.LeagueChance,after=ExperienceBoard.Capture(model.State)};
                }
                try
                {
                    var mid=Run(sim);
                    // 回放固定原始判定，另列首回合冰冻解除后能否执行后手指令。
                    object? instantThaw=null;
                    if(!replace && a!=0 && b!=0 && sim.FirstSide is {} actedFirst)
                    {
                        bool own=actedFirst=="Rival";
                        var waiting=own?p:t;
                        var end=own?sim.State.MyActive:sim.State.RivalActive;
                        if(!HardControl.Active(waiting) && end is {Died:false} && end.Index==waiting.Index &&
                            end.Buffs.Exists(x=>x.Id==4))
                            instantThaw=Run(Build(.5,TrackPower,thaw:true));
                    }
                    object? ordered=null,orderedLo=null,orderedHi=null;
                    if(!replace && a!=0 && b!=0 && line.recordedFirst!=null && line.recordedFirst!=sim.FirstSide)
                    {
                        // Diagnostic only. Never feed the current recorded turn into the search or baseline.
                        var forced=Build(.5,TrackPower,order:line.recordedFirst=="Mine");
                        ordered=Run(forced);
                        orderedLo=Run(Build(0,TrackPower,order:line.recordedFirst=="Mine"));
                        orderedHi=Run(Build(1,TrackPower,order:line.recordedFirst=="Mine"));
                    }
                    var variants=new HashSet<string>();
                    // Keep joint HP outcomes, not a best-fitting result chosen from the replay.
                    var hpBranches=new List<object>();
                    var hpToleranceBranches=new List<object>();
                    var potionBranches=new List<object>();
                    const double powerTolerance=.05;
                    double Scale(double draw)=>1+(2*draw-1)*powerTolerance;
                    void Branch(double left,double right,int? draw,bool sensitivity=false)
                    {
                        if(!sensitivity && (left!=.5 || right!=.5))Branch(left,right,draw,true);
                        var trial=Build(.5,scale:sensitivity?new(Scale(left),Scale(right)):null);
                        trial.PowerDraw=new(left,right);trial.SkillRoll=draw;
                        trial.Advance(a.Value,b.Value);
                        if(trial.Unresolved)return;
                        (sensitivity?hpToleranceBranches:hpBranches).Add(new{left,right,draw,Mine=trial.State.MySpirits.ToDictionary(q=>q.Index,q=>q.Hp),
                            Rival=trial.State.RivalSpirits.ToDictionary(q=>q.Index,q=>q.Hp)});
                        if(sensitivity)return;
                        variants.Add(string.Join(",",trial.State.MySpirits.Where(q=>q.Died).Select(q=>q.Index)
                            .Concat(trial.State.RivalSpirits.Where(q=>q.Died).Select(q=>-q.Index))));
                    }
                    if(!replace)
                    {
                        Branch(0,1,null);Branch(1,0,null);
                        Branch(0,0,null,true);Branch(1,1,null,true);
                        // 魇梦哀歌可能给物防，也可能跳过。采样不同强化组合，保留所有分支。
                        if(a==3914 || b==3914)
                            foreach(int draw in new[]{0,159999,19,380,7600,152000})
                            foreach(double end in new[]{0.0,1.0})
                                Branch(end,end,draw);
                        if(a==3649 || b==3649)
                            foreach(int mineShot in a==3649 ? new[]{0,15} : new[]{0})
                            foreach(int rivalShot in b==3649 ? new[]{0,15} : new[]{0})
                            foreach(double end in new[]{0.0,1.0})
                                Branch(end,end,mineShot+400*rivalShot);
                        if(p.TalentId==53 || t.TalentId==53 || a is 3196 or 3197 || b is 3196 or 3197)
                            for(int mask=0;mask<16;mask++)
                            {
                                // 四个 5% 档抽样各取两端。回复药剂自伤生死分支需与威力端点交叉，
                                // 不能只在选中的自伤分支上改变威力，也不能把各分支当成等概率。
                                int draw=Enumerable.Range(0,4).Sum(j=>((mask>>j)&1)*19*(int)Math.Pow(20,j));
                                Branch(.5,.5,draw);
                                Branch(0,0,draw);
                                Branch(1,1,draw);
                                Branch(0,1,draw);
                                Branch(1,0,draw);
                                if(a!=3196 && b!=3196)continue;
                                var potionTrial=Build(.5,TrackPower);
                                potionTrial.SkillRoll=draw;
                                potionBranches.Add(new{draw,mid=Run(potionTrial)});
                            }
                    }
                    // 同次威力伤害同时影响满层明光的追伤和盾值，保留成对结果以核对两者。
                    var lightBranches=new List<object>();
                    if(!replace && (a==3385 || b==3385))
                        for(int percent=0;percent<=100;percent++)
                        {
                            var lightTrial=Build(percent/100.0);
                            lightTrial.Advance(a.Value,b.Value);
                            if(lightTrial.Unresolved)continue;
                            var caster=a==3385?lightTrial.State.MyActive!:lightTrial.State.RivalActive!;
                            var target=a==3385?lightTrial.State.RivalActive!:lightTrial.State.MyActive!;
                            lightBranches.Add(new{roll=percent,caster.Shield,target.Hp});
                        }
                    // Report all possible expressions separately. Never select one from the final HP.
                    var chai=new Dictionary<string,object>();
                    foreach(bool own in new[]{true,false})
                    {
                        int shift=own?0:2;
                        if(((sim.ChaiKeRolls>>shift)&3)==0)continue;
                        foreach(var expression in new[]{ChaiKeExpression.Smile,ChaiKeExpression.Neutral,ChaiKeExpression.Angry})
                        {
                            SimLine.ChaiKeRoll[] rolls=[new(1,own,expression)];
                            chai[(own?"Mine":"Rival")+expression]=Run(Build(.5,TrackPower,expressions:rolls));
                        }
                    }
                    // 电戟、踆乌首段与追伤在多段回执中分开，不能拿合计伤害反推物防。
                    // 仅输出对手未知物防的敏感性，保持主线面板、已知面板和模型输入不变。
                    var thunderDefense=new List<object>();
                    object? thunderTrial=null;
                    if(!replace && a is 3384 or 3385 && t.OwnStats==null && m is {Miss:false} && t.Shield==0 &&
                        Environment.GetEnvironmentVariable("MIMI_AUDIT_THUNDER")=="1")
                    {
                        int add=(BattleGear.From(t)?.Defense??0)+(state.RivalGuardianStats?.Defend??0);
                        // 可选诊断。先确定面板与随机结果，再同时核对血量、护盾、PP 和波及。
                        if(int.TryParse(Environment.GetEnvironmentVariable("MIMI_AUDIT_DEFENSE"),out int panelDef)
                            && panelDef>add && panelDef-add<=ushort.MaxValue && a==3384 && b==3196)
                        {
                            BattleSimulation sample;
                            try
                            {
                                t.OwnStats=new(null,(ushort)(panelDef-add),null,null);
                                sample=Build(0,TrackPower);
                            }
                            finally{t.OwnStats=null;}
                            sample.SkillRoll=7600; // 前两项成功，第三项未触发
                            thunderTrial=new{panelDef,roll=0,draw=sample.SkillRoll,turn=Run(sample)};
                        }
                        for(int defense=Math.Max(add+1,line.rp.Defense-80);defense<=line.rp.Defense+130;defense++)
                        {
                            int Trial(double roll)
                            {
                                int dealt=0;
                                BattleSimulation test;
                                try
                                {
                                    t.OwnStats=new(null,(ushort)(defense-add),null,null);
                                    test=Build(roll,(own,id,amount)=>{if(own && id==a)dealt=amount;});
                                }
                                finally{t.OwnStats=null;}
                                // 只检验对方未被药剂自伤击倒的情形。
                                test.SkillRoll=159999;
                                test.Advance(a.Value,b.Value);
                                return dealt;
                            }
                            thunderDefense.Add(new{defense,low=Trial(0),high=Trial(1)});
                        }
                    }
                    // 每段威力各取一次指定浮动，仅输出旁路试算，不参与基准分支或选招。
                    object? independent=null;
                    if(draws is {Length:>0})
                    {
                        int next=0;
                        BattleSimulation? sample=null;
                        sample=Build(.5,(mine,id,damage)=>
                        {
                            TrackPower(mine,id,damage);
                            sample!.PowerDraw=++next<draws.Length?new(draws[next],draws[next]):null;
                        });
                        sample.PowerDraw=new(draws[0],draws[0]);
                        independent=Run(sample);
                    }
                    Print(new{mid,lo=Run(Build(0,TrackPower)),hi=Run(Build(1,TrackPower)),independent,ordered,orderedLo,orderedHi,instantThaw,potionBranches,lightBranches,thunderDefense,thunderTrial,variants,hpBranches,
                        powerTolerance,hpToleranceBranches,chai});
                }
                catch(InvalidOperationException e){Print(e.Message);continue;}
                if(replace||a<=0||b<=0||p.OwnStats==null||t.OwnStats!=null||m?.Miss==true||r?.Miss==true)continue;
                foreach(bool own in new[]{true,false})
                {
                    var cast=A(own);
                    if(cast?.Skill is not uint skill || cast.DirectHit<25 || cast.Critical || (own?t:p).Shield>0)continue;
                    if(catalog.Skill(skill) is not {DamageType:1 or 2} move)continue;
                    int stat=(move.DamageType==1?0:2)+(own?1:0);
                    if((stat switch {0=>p.OwnStats.Defense,1=>p.OwnStats.Attack,2=>p.OwnStats.MagicDefense,_=>p.OwnStats.MagicAttack})==null)continue;
                    var panel=line.rp;
                    var gear=BattleGear.From(t);
                    var g=state.RivalGuardianStats;
                    int add=stat switch{0=>(gear?.Attack??0)+(g?.Attack??0),1=>(gear?.Defense??0)+(g?.Defend??0),
                        2=>(gear?.Magic??0)+(g?.MagicAttack??0),_=>(gear?.Resist??0)+(g?.MagicDefend??0)};
                    int Predict(int total,double roll)
                    {
                        var v=(ushort)(total-add);
                        t.OwnStats=new(stat==0?v:null,stat==1?v:null,stat==2?v:null,stat==3?v:null);
                        int hit=0,count=0;
                        BattleSimulation test;
                        try
                        {
                            test=Build(roll,(mine,id,value)=>
                            {
                                if(mine==own && id==skill){hit=value;count++;}
                            });
                        }
                        finally{t.OwnStats=null;}
                        if(test.PanelOf(test.State.RivalActive!)[stat]!=total)throw new InvalidDataException("重复计入面板加成");
                        test.Advance(a.Value,b.Value);
                        return count==1&&!test.Unresolved?hit:-1;
                    }
                    int prior=panel[stat];
                    var key=(t.Index,t.Id,stat);
                    if(!fits.TryGetValue(key,out var history))fits[key]=history=new PanelHistory();
                    int? estimate=history.Estimate();
                    int original=Predict(prior,.5);
                    if(original<=1)continue;
                    int? predicted=estimate.HasValue?Predict(estimate.Value,.5):null;
                    var sample=history.Observe(Math.Max(add+1,prior-130),prior+130,cast.DirectHit,Predict);
                    probe.WriteLine(JsonSerializer.Serialize(new{date,match.EndedUtc,i,step.Round,stat,prior,pet=t.Index,
                        line.rival,skill=move.Name,cast.DirectHit,original,estimate,predicted,sample.min,sample.max,sample.best},Options));
                }
            }
        }
        Console.WriteLine($"{(onlyFiles?"指定文件":day.ToString())} 共 {unique.Count} 场，结算与面板复核已保存到 {dir}");
    }

    // Estimates stay local to one opponent slot and one stat in a single match.
    private sealed class PanelHistory
    {
        private readonly List<int> centers=[];
        private int low, high=int.MaxValue;

        internal int? Estimate()
        {
            if(centers.Count<2 || low>high)return null;
            int mid=centers.Count/2;
            return Math.Clamp((centers[(centers.Count-1)/2]+centers[mid])/2,low,high);
        }

        internal (int? min,int? max,int? best) Observe(int lower,int upper,int observed,Func<int,double,int> predict)
        {
            // Reject flat, disjoint and clipped ranges. A single hit cannot fix a unique panel.
            var candidates=new List<int>();
            for(int j=lower;j<=upper;j++)
            {
                int lo=predict(j,0),hi=predict(j,1);
                if(lo>0&&lo<=observed&&observed<=hi)candidates.Add(j);
            }
            if(candidates.Count==0 || candidates[0]==lower || candidates[^1]==upper ||
                candidates[^1]-candidates[0]+1!=candidates.Count)return default;
            int best=candidates.MinBy(j=>Math.Abs(predict(j,.5)-observed));
            low=Math.Max(low,candidates[0]);
            high=Math.Min(high,candidates[^1]);
            centers.Add(best);
            centers.Sort();
            return (candidates[0],candidates[^1],best);
        }
    }
}
