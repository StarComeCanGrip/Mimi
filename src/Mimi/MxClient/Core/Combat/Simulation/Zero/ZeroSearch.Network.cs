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
        x[0]=Math.Min(1,s.Round/100f);
        x[1]=s.Round%2;
        x[2]=s.Weather.ActiveId/20f;
        x[3]=s.WeatherLeft/8f;
        for(int side=0;side<2;side++)
        {
            bool own=mine==(side==0);
            var team=own?s.MySpirits:s.RivalSpirits;
            var lead=(own?s.MyActive:s.RivalActive)!;
            var y=x.Slice(4+side*SideWidth,SideWidth);
            y[0]=lead.Hp/800f;
            y[1]=lead.AbsorbingShield/400f;
            y[2]=lead.Died?1:0;
            y[3]=StatusTypes(lead)/4f;
            int marks=VeilRules.Marks(lead);
            y[4]=marks&1;
            y[5]=marks>>1;
            // These two inputs are species-specific. Lucifer cannot have Veil marks.
            if(lead.Id==3307)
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
            if(battleContext>=0)
            {
                int slot=20+battleContext;
                y[slot]=lead.ImmuneExpel || FixedDamageForecast.Protected(lead,2635) || FixedDamageForecast.Protected(lead,3694)?1:0;
                y[slot+Actions]=simulation?.RemainingBind(lead)??(BindRules.Active(lead)?1:0);
                y[slot+2*Actions]=simulation?.LieLayers(lead)??0;
            }
            y[20+index.GetValueOrDefault(-(int)lead.Id)]=1;
            foreach(var pet in team)
            {
                if(pet.Died) continue;
                y[17]+=1/6f;
                y[18]+=pet.Hp/4800f;
                y[20+Actions+index.GetValueOrDefault(-(int)pet.Id)]+=pet.Hp/800f;
                // The skill-PP plane never stores negative species keys. The new
                // roster can therefore distinguish an unused exit from a spent one.
                if(pet.Id==3152 && index.TryGetValue(-3152,out int jade))
                    y[20+2*Actions+jade]=simulation?.JadeRemaining(pet)??(BloodRules.HasAwakenedTalent(pet,81)?1:0);
                if(includePanels && pet.Index is >=1 and <=6)
                {
                    var panel=simulation?.PanelOf(pet)??BattlePanelEstimate.From(pet,catalog.Spirit(pet.Id),
                        own?s.MyGuardianStats:s.RivalGuardianStats);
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
            if(version is <0x5a455231 or >0x5a455237 || r.ReadInt32()!=width || r.ReadInt32()!=keys.Length ||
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
                context=new TeamEncoder(Read,keys.Length,h,version>=0x5a455234,version>=0x5a455235,version>=0x5a455236,version>=0x5a455237);
            }
            Predict(Read(width),output,HasTeams?Read(TeamWidth):default);
            float error=Read(c.Length).Zip(output,(a,z)=>Math.Abs(a-z)).Max();
            if(!(error<.0001f) || r.BaseStream.Position!=r.BaseStream.Length)
                throw new InvalidDataException($"model cross-check failed {error}");
            Console.WriteLine($"PyTorch/.NET max error {error:g3}");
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
