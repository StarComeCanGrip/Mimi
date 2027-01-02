using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

namespace MxClient.Core.Combat;

internal partial class ZeroSearch
{
    // Shared action vocabulary for both players. Positive IDs are skills, negative IDs species.
    // Indices 0 and 1 are reserved for unseen IDs and forced passes.
    protected int[] ids=[];
    private Dictionary<int,int> index=[];
    protected int Actions=>ids.Length;
    private bool includePanels;
    // 超出 ushort 技能编号范围，只标识新版局面输入，永不作为合法动作。
    // 沿用按词表扩展的三组输入，旧权重没有此列，不会读到未经训练的新特征。
    internal const int BattleContextKey=ushort.MaxValue+1;
    internal const int TeamEffectKey=BattleContextKey+1;
    internal const int StatusKey=TeamEffectKey+1;
    internal const int ProtectionKey=StatusKey+1;
    // Generic hard-control state. Duration and kind are needed to distinguish
    // the first and last turns of fear, sleep, and freeze.
    internal const int ControlContextKey=TargetBase+26,ControlWindowKey=TargetBase+27;
    internal const int SkillEffectBase=TargetBase+28;
    internal const int SkillEffectColumns=4*BattleSimulation.EffectsPerMove/3;
    internal const int EndgameKey=SkillEffectBase+SkillEffectColumns;
    internal const int OutcomeColumns=4*BattleSimulation.OutcomesPerMove/3;
    internal const int OutcomeBase=EndgameKey+1,WindowBase=OutcomeBase+OutcomeColumns;
    private int[] outcomeColumns=[];
    private int endgameColumn=-1;
    private int[] effectColumns=[];
    internal const int MarkBase=ProtectionKey;
    internal const int TalentBase=BattleContextKey+256;
    // Every slot keeps its own bloodline and mark type. Two columns x three planes = six positions.
    internal const int SlotBase=TalentBase+65536;
    internal const int SlotKindBase=SlotBase+12;
    internal const int TargetBase=SlotKindBase+256;
    internal const int SlotTalentBase=SlotKindBase+512;
    internal static IEnumerable<int> ContextKeys(IEnumerable<ushort> talents)
    {
        int[] kinds=Enum.GetValues<BattleSimulation.MarkKind>().Skip(1).Select(m=>(int)m).ToArray();
        var lines=talents.Distinct().Order().ToArray();
        return new[]{BattleContextKey,TeamEffectKey,StatusKey,ProtectionKey,ControlContextKey,ControlWindowKey}
            .Concat(kinds.Select(k=>MarkBase+k)).Concat(lines.Select(t=>TalentBase+t))
            .Concat(Enumerable.Range(SlotBase,12))
            .Concat(Enumerable.Range(TargetBase,26))
            .Concat(kinds.SelectMany(k=>new[]{SlotKindBase+2*k,SlotKindBase+2*k+1}))
            .Concat(lines.SelectMany(t=>new[]{SlotTalentBase+2*t,SlotTalentBase+2*t+1}));
    }
    private int statusContext=-1,protection=-1,controlContext=-1,controlWindow=-1;
    private bool hasTalents,hasSlots;
    private int teamEffect=-1;
    private int battleContext=-1;
    private int SideWidth=>20+3*Actions+(includePanels?70:0);
    protected int Width=>4+2*SideWidth;
    protected const int TeamWidth=12*16;
    // 实战可能逐次上报同一种异常。重复束缚仍只是一项，与自博弈的局面表示一致。
    internal static int StatusTypes(SpiritState pet)
    {
        var buffs=pet.Buffs;
        if(buffs.Count<2)return buffs.Count;
        int count=0;
        for(int i=0;i<buffs.Count;i++)
        {
            int j=0;
            while(j<i && buffs[j].Id!=buffs[i].Id)j++;
            if(j==i)count++;
        }
        return count;
    }
    // Indices are one-based here so a missing slot differs from an unknown ID.
    // PP is -1 for unknown, zero for exhausted. Never infer bench PP from team totals.
    protected void EncodeTeams(BattleState s,bool mine,Span<float> data)
    {
        data.Clear();
        for(int side=0;side<2;side++)
        {
            bool own=mine==(side==0);
            var lead=own?s.MyActive:s.RivalActive;
            foreach(var pet in own?s.MySpirits:s.RivalSpirits)
            {
                if(pet.Died || pet.Id==0 || pet.Index is <1 or >6)continue;
                var row=data.Slice((side*6+pet.Index-1)*16,16);
                row[0]=1+index.GetValueOrDefault(-(int)pet.Id);
                row[1]=pet.Hp/(float)Math.Max(1,(int)pet.MaxHp);
                row[2]=pet==lead?1:0;
                row[3]=pet.AbsorbingShield/400f;
                foreach(var guard in pet.Guards)
                    if(guard.Active && guard.Scope!="NonControl") row[4]=Math.Max(row[4],guard.Permanent?1:guard.Turns/8f);
                row[5]=BindRules.Active(pet)?1:0;
                row[6]=StatusTypes(pet)/4f;
                row[7]=pet.ImmuneDebuff?1:0;
                for(int j=0;j<4;j++)
                {
                    if(pet.SkillIds[j]==0)continue;
                    row[8+2*j]=1+index.GetValueOrDefault(pet.SkillIds[j]);
                    row[9+2*j]=pet.KnownPpAt(j) is byte pp?pp:-1;
                }
            }
        }
    }
    protected void Vocabulary(int[] keys,bool panels=false)
    {
        includePanels=panels;
        ids=keys;
        index=keys.Select((key,i)=>(key,i)).ToDictionary(x=>x.key,x=>x.i);
        battleContext=index.GetValueOrDefault(BattleContextKey,-1);
        teamEffect=index.GetValueOrDefault(TeamEffectKey,-1);
        statusContext=index.GetValueOrDefault(StatusKey,-1);
        protection=index.GetValueOrDefault(ProtectionKey,-1);
        controlContext=index.GetValueOrDefault(ControlContextKey,-1);
        controlWindow=index.GetValueOrDefault(ControlWindowKey,-1);
        hasTalents=keys.Any(k=>k>=TalentBase);
        hasSlots=index.ContainsKey(SlotBase);
        endgameColumn=index.GetValueOrDefault(EndgameKey,-1);
        effectColumns=index.ContainsKey(SkillEffectBase)
            ? Enumerable.Range(SkillEffectBase,SkillEffectColumns).Select(k=>index[k]).ToArray() : [];
        outcomeColumns=index.Keys.Any(k=>k>=OutcomeBase && k<WindowBase+4)
            ? Enumerable.Range(OutcomeBase,OutcomeColumns+4).Select(k=>index[k]).ToArray():[];
    }
    private int Key(BattleState s,bool mine,int move)
    {
        if(move<0) move=-(int)BattleState.Find(mine?s.MySpirits:s.RivalSpirits,-move)!.Id;
        return index.GetValueOrDefault(move);
    }
    private double PredictValue(BattleState state,bool mine,Network net,Span<float> logits,bool estimatePp=false,BattleSimulation? simulation=null)
    {
        Span<float> features=stackalloc float[Width];
        Encode(state,mine,features,estimatePp,simulation);
        if(net.HasTeams)
        {
            Span<float> teams=stackalloc float[TeamWidth];
            EncodeTeams(state,mine,teams);
            net.Predict(features,logits,teams);
        }
        else net.Predict(features,logits);
        return Math.Tanh(logits[Actions]);
    }
    protected void Encode(BattleState s,bool mine,Span<float> x,bool estimatePp=false,BattleSimulation? simulation=null)
    {
        x.Clear();
        bool dynamicSkills=effectColumns.Length!=0;
        x[0]=Math.Min(1,s.Round/100f);
        x[1]=s.Round%2;
        x[2]=s.Weather.ActiveId/20f;
        x[3]=s.WeatherLeft/8f;
        Span<float> window=stackalloc float[12];
        for(int side=0;side<2;side++)
        {
            bool own=mine==(side==0);
            var team=own?s.MySpirits:s.RivalSpirits;
            var lead=(own?s.MyActive:s.RivalActive)!;
            var y=x.Slice(4+side*SideWidth,SideWidth);
            // Continuous time through turn 180, unweighted surviving HP ratios
            // and known reserve PP. No instruction to stall or switch.
            if(endgameColumn>=0)
            {
                int count=0,reservePp=0,slot=20+endgameColumn;
                float ratios=0;
                bool known=true;
                foreach(var pet in team)
                {
                    if(pet.Died)continue;
                    count++;
                    if(pet.MaxHp>0)ratios+=pet.Hp/(float)pet.MaxHp;
                    if(pet==lead)continue;
                    for(int j=0;j<4;j++)
                    {
                        if(pet.SkillIds[j]==0)continue;
                        if(pet.KnownPpAt(j) is byte pp)reservePp+=pp;
                        else known=false;
                    }
                }
                y[slot]=Math.Max(0,1-s.Round/(float)BattleResultRules.RoundLimit);
                y[slot+Actions]=ratios/Math.Max(count,1);
                y[slot+2*Actions]=known?reservePp/(reservePp+1f):-1;
            }
            y[0]=lead.Hp/800f;
            y[1]=lead.AbsorbingShield/400f;
            y[2]=lead.Died?1:0;
            y[3]=StatusTypes(lead)/4f;
            int marks=dynamicSkills?0:VeilRules.Marks(lead);
            y[4]=marks&1;
            y[5]=marks>>1;
            // These two inputs are species-specific. Lucifer cannot have Veil marks.
            if(dynamicSkills)
            {
                if(simulation!=null)
                {
                    if(outcomeColumns.Length!=0)
                    {
                        var extra=simulation.SkillEffects(own,true);
                        simulation.TeamWindow(lead,window);
                        for(int j=0;j<outcomeColumns.Length;j++)
                        for(int plane=0;plane<3;plane++)
                            y[20+outcomeColumns[j]+plane*Actions]=j<OutcomeColumns
                                ?extra[3*j+plane]:window[3*(j-OutcomeColumns)+plane];
                    }
                    var measured=simulation.SkillEffects(own);
                    for(int j=0;j<effectColumns.Length;j++)
                        for(int plane=0;plane<3;plane++)
                            y[20+effectColumns[j]+plane*Actions]=measured[3*j+plane];
                }
            }
            else if(lead.Id==3307)
            {
                var lucifer=simulation?.LuciferOf(lead);
                int sly=lucifer?.Marks??LuciferRules.Marks(lead)??0;
                y[4]=sly/3f;
                y[5]=(lucifer?.Fallen??LuciferRules.Fallen(lead))?1:0;
            }
            else if(simulation!=null && lead.Id==3152 && index.ContainsKey(-3152))
                (y[4],y[5])=simulation.JadeFeatures(lead);
            else if(simulation!=null && lead.Id==3316 && index.ContainsKey(-3316))
                (y[4],y[5])=simulation.WuFeatures(lead,(own?s.RivalActive:s.MyActive)!);
            else if(simulation!=null && marks==0 && index.ContainsKey(-(int)lead.Id))
                (y[4],y[5])=simulation.LadderMarks(lead,(own?s.RivalActive:s.MyActive)!);
            foreach(var guard in lead.Guards)
                if(guard.Active && guard.Scope!="NonControl") y[6]=Math.Max(y[6],guard.Permanent?1:guard.Turns/8f);
            for(int i=0;i<7;i++) y[7+i]=lead.Stages[i]/6f;
            y[14]=lead.ImmuneDebuff?1:0;
            y[15]=BindRules.Active(lead)?1:0;
            y[16]=HardControl.StopsCommand(s,lead)?1:0;
            if(controlContext>=0 && controlWindow>=0 && simulation!=null)
            {
                var (kind,left,pending)=simulation.ControlReading(lead);
                if(kind!=0)
                {
                    if(kind==4)y[20+controlWindow]=1;
                    else y[20+controlContext+(kind-1)*Actions]=1;
                    y[20+controlWindow+Actions]=left/(float)HardControl.Duration;
                    y[20+controlWindow+2*Actions]=pending?1:0;
                }
            }
            if(battleContext>=0)
            {
                int slot=20+battleContext;
                y[slot]=lead.ImmuneExpel || FixedDamageForecast.Protected(lead,2635) || FixedDamageForecast.Protected(lead,3694)?1:0;
                y[slot+Actions]=simulation?.RemainingBind(lead)??(BindRules.Active(lead)?1:0);
                if(!dynamicSkills)y[slot+2*Actions]=simulation?.LieLayers(lead)??0;
            }
            if(teamEffect>=0 && simulation!=null)
            {
                int slot=20+teamEffect;
                (y[slot],y[slot+Actions],y[slot+2*Actions])=simulation.TeamBlessing(lead);
            }
            BattleSimulation.MarkReading marksNow=default;
            if(statusContext>=0)
            {
                int slot=20+statusContext;
                y[slot]=lead.Charmed?1:0;
                y[slot+Actions]=lead.StageLockTurns==255?1f:Math.Min(6,(int)lead.StageLockTurns)/7f;
                // 模拟器决定机制是否适用。存在位与两个状态值分开，零层仍能区分。
                if(!dynamicSkills && simulation!=null)
                {
                    marksNow=simulation.ReadMarks(lead,(own?s.RivalActive:s.MyActive)!);
                    if(marksNow.Kind!=BattleSimulation.MarkKind.None && index.TryGetValue(MarkBase+(int)marksNow.Kind,out int mark))
                    {
                        y[20+mark]=1;
                        y[20+mark+Actions]=marksNow.First;
                        y[20+mark+2*Actions]=marksNow.Second;
                    }
                }
            }
            if(protection>=0 && simulation!=null)
            {
                int slot=20+protection;
                (y[slot],y[slot+Actions],y[slot+2*Actions])=simulation.TeamProtection(lead);
            }
            y[20+index.GetValueOrDefault(-(int)lead.Id)]=1;
            foreach(var pet in team)
            {
                // 滋养可作用于已阵亡目标的后续结算，按实际目标位置保留。
                if(hasSlots && simulation!=null && pet.Index is >=1 and <=6 &&
                   index.TryGetValue(TargetBase+pet.Index-1,out int targetSlot))
                {
                    int offset=20+targetSlot;
                    if(!dynamicSkills)(y[offset],y[offset+Actions],y[offset+2*Actions])=simulation.FlowerTarget(pet);
                    if(!dynamicSkills && index.TryGetValue(TargetBase+14+pet.Index-1,out int persistent))
                        (y[20+persistent],y[20+persistent+Actions],y[20+persistent+2*Actions])=simulation.PersistentTarget(pet);
                    if(!dynamicSkills && index.TryGetValue(TargetBase+20+pet.Index-1,out int resources))
                        (y[20+resources],y[20+resources+Actions],y[20+resources+2*Actions])=simulation.TeamResources(pet);
                    int last=simulation.LastActiveSlot(pet);
                    if(last is >=0 and <4 && index.TryGetValue(TargetBase+6+2*last+(pet.Index-1)/3,out int action))
                        y[20+action+(pet.Index-1)%3*Actions]=1;
                }
                if(pet.Died) continue;
                if(statusContext>=0 && pet!=lead && pet.ImmuneExpel)y[20+statusContext+2*Actions]+=1/5f;
                if(hasSlots && pet.Index is >=1 and <=6)
                {
                    int pos=pet.Index-1, plane=20+pos%3*Actions;
                    int blood=pet.TalentLevel>0?pet.TalentId:0;
                    if(index.TryGetValue(SlotTalentBase+2*blood+pos/3,out int line))y[plane+line]=1;
                    var reading=dynamicSkills || pet==lead?marksNow:simulation?.ReadReserveMarks(pet,(own?s.RivalActive:s.MyActive)!)??default;
                    if(reading.Kind!=BattleSimulation.MarkKind.None &&
                       index.TryGetValue(SlotKindBase+2*(int)reading.Kind+pos/3,out int kind) &&
                       index.TryGetValue(SlotBase+pos,out int values))
                    {
                        y[plane+kind]=1;
                        y[20+values]=1;
                        y[20+values+Actions]=reading.First;
                        y[20+values+2*Actions]=reading.Second;
                    }
                    if(index.TryGetValue(SlotBase+6+pos,out int flags))
                    {
                        y[20+flags]=pet.ImmuneExpel?1:0;
                        y[20+flags+Actions]=pet.Charmed?1:0;
                        y[20+flags+2*Actions]=pet.StageLockTurns==255?1f:Math.Min(6,(int)pet.StageLockTurns)/7f;
                    }
                }
                // Same action IDs for all builds. Unknown bloodlines leave the new columns empty.
                if(hasTalents && index.TryGetValue(TalentBase+(pet.TalentLevel>0?pet.TalentId:0),out int talent))
                {
                    int slot=20+talent;
                    if(pet==lead)y[slot]=1;
                    else y[slot+Actions]+=1/6f;
                    y[slot+2*Actions]+=pet.Hp/(6f*Math.Max(1,(int)pet.MaxHp));
                }
                y[17]+=1/6f;
                y[18]+=pet.Hp/4800f;
                y[20+Actions+index.GetValueOrDefault(-(int)pet.Id)]+=pet.Hp/800f;
                // The skill-PP plane never stores negative species keys. The new
                // roster can therefore distinguish an unused exit from a spent one.
                if(!dynamicSkills && pet.Id==3152 && index.TryGetValue(-3152,out int jade))
                    y[20+2*Actions+jade]=simulation?.JadeRemaining(pet)??(BloodRules.HasAwakenedTalent(pet,81)?1:0);
                if(includePanels && pet.Index is >=1 and <=6)
                {
                    var panel=simulation?.PanelOf(pet)??BattlePanelEstimate.From(pet,catalog.Spirit(pet.Id),
                        own?s.MyGuardianStats:s.RivalGuardianStats);
                    if(!own && simulation==null && s.RivalEvidence is {} evidence)
                        panel=evidence.Apply(pet,panel);
                    var values=y.Slice(SideWidth-70+pet.Index*10,10);
                    values[0]=pet.MaxHp/800f;
                    for(int k=0;k<5;k++)values[k+1]=panel[k]/700f;
                    if(pet.Affiliation is >=1 and <=4)values[5+pet.Affiliation]=1;
                    if(pet==lead)values.CopyTo(y.Slice(SideWidth-70,10));
                }
                for(int j=0;j<4;j++)
                {
                    int pp=pet.KnownPpAt(j)??0;
                    if(estimatePp && pet.SkillIds[j]!=0 && pet.KnownPpAt(j)==null)
                        pp=pet.DisplayPpAt(j)??Math.Clamp(catalog.Skill(pet.SkillIds[j])?.PpMax??1,1,255);
                    y[19]+=pp/150f;
                    if(pet==lead && pet.SkillIds[j]!=0)
                        y[20+2*Actions+index.GetValueOrDefault(pet.SkillIds[j])]=(pp+1)/12f;
                }
            }
        }
    }
    // ZER1 has one hidden layer. ZER2 stores the depth after the hidden width.
    protected sealed partial class Network
    {
        private readonly float[] w,b,u,c;
        private readonly (float[] Weight,float[] Bias)[] extra;
        internal Network(string path,int[] keys,int width) : this(File.OpenRead(path),keys,width) { }
        internal Network(Stream input,int[] keys,int width)
        {
            using var r=new BinaryReader(input);
            int version=r.ReadInt32();
            if(version is <0x5a455231 or >0x5a45523a || r.ReadInt32()!=width || r.ReadInt32()!=keys.Length ||
                keys.Any(id=>id!=r.ReadInt32())) throw new InvalidDataException("model schema mismatch");
            float[] Read(int n)
            {
                if(n>(r.BaseStream.Length-r.BaseStream.Position)/sizeof(float))
                    throw new InvalidDataException("模型数据不完整");
                var values=new float[n];
                for(int i=0;i<n;i++)
                {
                    values[i]=r.ReadSingle();
                    if(!float.IsFinite(values[i]))throw new InvalidDataException("模型参数无效");
                }
                return values;
            }
            int h=r.ReadInt32();
            if(h is <1 or >256) throw new InvalidDataException();
            int depth=version==0x5a455231?1:r.ReadInt32();
            if(depth is <1 or >8) throw new InvalidDataException("invalid network depth");
            w=Read(width*h); b=Read(h);
            extra=new (float[],float[])[depth-1];
            for(int i=0;i<extra.Length;i++)extra[i]=(Read(h*h),Read(h));
            u=Read(h*(keys.Length+1)); c=Read(keys.Length+1);
            var output=new float[c.Length];
            if(version>=0x5a455233)
            {
                if(width!=184+6*keys.Length)throw new InvalidDataException("队伍模型需要能力面板");
                context=new TeamEncoder(Read,keys.Length,h,version>=0x5a455234,version>=0x5a455235,version>=0x5a455236,version>=0x5a455237,
                    version>=0x5a455238?ActionColumns(keys):[],version switch {0x5a455239=>16,0x5a45523a=>32,_=>0});
            }
            Predict(Read(width),output,HasTeams?Read(TeamWidth):default);
            float error=Read(c.Length).Zip(output,(a,z)=>Math.Abs(a-z)).Max();
            if(!(error<.0001f) || r.BaseStream.Position!=r.BaseStream.Length)
                throw new InvalidDataException($"model cross-check failed {error}");
            Console.WriteLine($"PyTorch/.NET max error {error:g3}");
        }
        internal static int[] ActionColumns(int[] keys)
        {
            bool extended=keys.Any(k=>k>=OutcomeBase && k<WindowBase+4);
            if(extended && !Enumerable.Range(WindowBase,4).All(k=>keys.Contains(k)))
                throw new InvalidDataException("Incomplete team window");
            int stride=(SkillEffectColumns+(extended?OutcomeColumns:0))/4;
            var columns=new int[4*stride];
            for(int j=0;j<columns.Length;j++)
            {
                int slot=j/stride,offset=j%stride;
                int index=Array.IndexOf(keys,offset<8?SkillEffectBase+8*slot+offset
                    :OutcomeBase+OutcomeColumns/4*slot+offset-8);
                if(index<0)throw new InvalidDataException("ZER8 missing skill effects");
                columns[j]=24+index;
            }
            return columns;
        }
        private static float Dot(ReadOnlySpan<float> x,ReadOnlySpan<float> row)
        {
            float sum=0;
            int i=0,n=Vector<float>.Count;
            for(;i<=x.Length-n;i+=n) sum+=Vector.Dot(new Vector<float>(x[i..]),new Vector<float>(row[i..]));
            for(;i<x.Length;i++) sum+=x[i]*row[i];
            return sum;
        }
        internal void Predict(ReadOnlySpan<float> x,Span<float> output,ReadOnlySpan<float> teams=default)
        {
            Span<float> hidden=stackalloc float[b.Length];
            for(int i=0;i<b.Length;i++) hidden[i]=Math.Max(0,b[i]+Dot(x,w.AsSpan(i*x.Length)));
            if(extra.Length>0)
            {
                Span<float> next=stackalloc float[b.Length];
                foreach(var (weight,bias) in extra)
                {
                    for(int i=0;i<b.Length;i++)
                        next[i]=Math.Max(0,bias[i]+Dot(hidden,weight.AsSpan(i*b.Length,b.Length)));
                    next.CopyTo(hidden);
                }
            }
            for(int i=0;i<c.Length;i++) output[i]=c[i]+Dot(hidden,u.AsSpan(i*b.Length));
            if(context!=null)context.Add(x,teams,hidden,output);
        }
    }
}
