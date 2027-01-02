using System;
using System.IO;

namespace MxClient.Core.Combat;

internal partial class ZeroSearch
{
    protected sealed partial class Network
    {
        private readonly TeamEncoder? context;
        internal bool HasTeams=>context!=null;

        // Shared per-pet projection. Pool active and reserve pets separately on each side.
        private sealed class TeamEncoder(Func<int,float[]> read,int actions,int hidden,bool matchups,bool allies,bool attention,bool skillAttention,int[] actionColumns,int actionWidth)
        {
            private readonly float[] embedding=read(actions*8),strength=read(actions);
            private readonly float[] pet=read(16*61),bias=read(16);
            private readonly float[] mix=read(32*(hidden+(allies?144:matchups?112:64))),offset=read(32);
            private readonly float[] head=read((actions+1)*32),intercept=read(actions+1);
            private readonly float[] query=matchups?read(8*32):[],queryBias=matchups?read(8):[];
            private readonly float[] petQuery=attention?read(8*16):[],petKey=attention?read(8*16):[];
            private readonly float[] petValue=attention?read(16*16):[];
            private readonly float sameSideBias=attention?read(1)[0]:0;
            private readonly float[] skillQuery=skillAttention?read(8*16):[],skillKey=skillAttention?read(8*16):[];
            private readonly float[] skillValue=skillAttention?read(32*16):[];
            private readonly float[] local=actionColumns.Length>0?read(16*(40+actionColumns.Length*3/4)+32):[];
            private readonly float[] transformer=actionWidth switch {16=>read(2160),32=>read(7808),_=>[]};

            private void AddSkillScores(ReadOnlySpan<float> x,ReadOnlySpan<float> teams,ReadOnlySpan<float> mixed,Span<float> output,
                ReadOnlySpan<float> pets,ReadOnlySpan<int> slots)
            {
                int columns=actionColumns.Length/4,effects=3*columns,width=effects+40;
                Span<float> vector=stackalloc float[width];
                Span<float> layers=stackalloc float[4*16];
                Span<int> moves=stackalloc int[4];
                moves.Fill(-1);
                mixed.CopyTo(vector[(effects+8)..]);
                for(int p=0;p<6;p++)
                {
                    var row=teams.Slice(p*16,16);
                    if(row[2]!=1)continue;
                    for(int slot=0;slot<4;slot++)
                    {
                        int k=(int)row[8+2*slot]-1;
                        if(k<2 || k>=actions || x[actionColumns[columns*slot]]<=0)continue;
                        moves[slot]=k;
                        var layer=layers.Slice(slot*16,16);
                        for(int j=0;j<effects;j++)vector[j]=x[actionColumns[columns*slot+j/3]+(j%3)*actions];
                        embedding.AsSpan(k*8,8).CopyTo(vector[effects..]);
                        for(int j=0;j<16;j++)layer[j]=Math.Max(0,local[16*width+j]+Dot(vector,local.AsSpan(j*width,width)));
                        output[k]+=Dot(layer,local.AsSpan(16*width+16,16));
                    }
                    break;
                }
                if(transformer.Length!=0 && slots.Length!=0)
                    CrossAttention(teams,pets,slots,layers,moves,output);
            }

            private static void Normalize(ReadOnlySpan<float> source,Span<float> dest)
            {
                float scale=1f/MathF.Sqrt(Dot(source,source)/source.Length+1e-5f);
                for(int j=0;j<source.Length;j++)dest[j]=source[j]*scale;
            }

            // Row-major tensors in ActionTransformer order. Only occupied slots
            // are read, including when a forced switch has no active pet.
            private void CrossAttention(ReadOnlySpan<float> teams,ReadOnlySpan<float> pets,ReadOnlySpan<int> slots,
                ReadOnlySpan<float> layers,ReadOnlySpan<int> moves,Span<float> output)
            {
                int d=actionWidth, Q=d==16?112:128,K=Q+d*d,V=K+16*d,O=V+16*d;
                int Up=O+d*d,Down=Up+2*d*d,Project=Down+2*d*d;
                Span<float> memory=stackalloc float[12*16],keys=stackalloc float[12*d],values=stackalloc float[12*d];
                Span<float> normalized=stackalloc float[d],q=stackalloc float[d],context=stackalloc float[d];
                Span<float> scores=stackalloc float[12],h=stackalloc float[d],ff=stackalloc float[2*d];
                foreach(int p in slots)
                {
                    int role=2*(p/6)+(teams[p*16+2]==1?1:0);
                    var row=memory.Slice(16*p,16);
                    for(int j=0;j<16;j++)row[j]=pets[16*p+j]+transformer[16*role+j];
                    Normalize(row,normalized);
                    for(int j=0;j<d;j++)
                    {
                        keys[d*p+j]=Dot(normalized[..16],transformer.AsSpan(K+16*j,16));
                        values[d*p+j]=Dot(normalized[..16],transformer.AsSpan(V+16*j,16));
                    }
                }
                for(int i=0;i<10;i++)
                {
                    int slot=i-4;
                    bool lead=slot>=0 && teams[slot*16+2]==1;
                    if(lead && d==32)continue; // Wider branch has no value readout.
                    int token=slot<0?moves[i]:(int)teams[16*slot]-1;
                    if(token<0 || (!lead && token<2))continue;
                    var input=slot<0?layers.Slice(i*16,16):memory.Slice(slot*16,16);
                    if(d==16)input.CopyTo(h);
                    else for(int j=0;j<d;j++)h[j]=Dot(input,transformer.AsSpan(Project+16*j,16));
                    Normalize(h,normalized);
                    for(int j=0;j<d;j++)q[j]=Dot(normalized,transformer.AsSpan(Q+d*j,d));
                    context.Clear();
                    for(int start=0;start<d;start+=8)
                    {
                        float max=float.NegativeInfinity,sum=0;
                        foreach(int p in slots)
                        {
                            scores[p]=Dot(q.Slice(start,8),keys.Slice(d*p+start,8))*.3535533905932738f;
                            max=Math.Max(max,scores[p]);
                        }
                        foreach(int p in slots)sum+=scores[p]=MathF.Exp(scores[p]-max);
                        foreach(int p in slots)
                        {
                            float weight=scores[p]/sum;
                            for(int j=start;j<start+8;j++)context[j]+=weight*values[d*p+j];
                        }
                    }
                    for(int j=0;j<d;j++)h[j]+=Dot(context,transformer.AsSpan(O+d*j,d));
                    Normalize(h,normalized);
                    for(int j=0;j<2*d;j++)ff[j]=Math.Max(0,Dot(normalized,transformer.AsSpan(Up+d*j,d)));
                    for(int j=0;j<d;j++)h[j]+=Dot(ff,transformer.AsSpan(Down+2*d*j,2*d));
                    Normalize(h,normalized);
                    output[lead?actions:token]+=Dot(normalized,transformer.AsSpan(slot<0?64:lead?96:64+d,d));
                }
            }

            private float Token(float raw,Span<float> target)
            {
                int key=(int)raw-1;
                if(raw==0){target.Clear();return 0;}
                if((uint)key>=strength.Length || raw!=key+1)throw new InvalidDataException("队伍特征编号越界");
                embedding.AsSpan(key*8,8).CopyTo(target);
                return Math.Abs(strength[key]);
            }

            private void Attend(Span<float> pets,ReadOnlySpan<int> slots)
            {
                Span<float> queries=stackalloc float[slots.Length*8];
                Span<float> keys=stackalloc float[slots.Length*8];
                Span<float> values=stackalloc float[slots.Length*16];
                for(int i=0;i<slots.Length;i++)
                {
                    var z=pets.Slice(slots[i]*16,16);
                    for(int j=0;j<8;j++)
                    {
                        queries[8*i+j]=Dot(z,petQuery.AsSpan(j*16,16));
                        keys[8*i+j]=Dot(z,petKey.AsSpan(j*16,16));
                    }
                    for(int j=0;j<16;j++)values[16*i+j]=Dot(z,petValue.AsSpan(j*16,16));
                }
                Span<float> scores=stackalloc float[slots.Length];
                Span<float> weighted=stackalloc float[16];
                for(int i=0;i<slots.Length;i++)
                {
                    int side=slots[i]/6;
                    var q=queries.Slice(i*8,8);
                    float max=float.NegativeInfinity;
                    for(int j=0;j<slots.Length;j++)
                    {
                        const float scale=0.3535533905932738f;
                        scores[j]=Dot(q,keys.Slice(j*8,8))*scale+(side==slots[j]/6?sameSideBias:0);
                        max=Math.Max(max,scores[j]);
                    }
                    float total=0;
                    for(int j=0;j<scores.Length;j++)
                    {
                        scores[j]=MathF.Exp(scores[j]-max);
                        total+=scores[j];
                    }
                    weighted.Clear();
                    for(int j=0;j<scores.Length;j++)
                    {
                        float probability=scores[j]/total;
                        for(int k=0;k<16;k++)weighted[k]+=probability*values[16*j+k];
                    }
                    var z=pets.Slice(slots[i]*16,16);
                    for(int k=0;k<16;k++)z[k]=Math.Max(0,z[k]+weighted[k]);
                }
            }

            private void AttendSkills(ReadOnlySpan<float> active,ReadOnlySpan<float> teams,Span<float> weighted)
            {
                Span<float> query=stackalloc float[8];
                Span<float> key=stackalloc float[8];
                Span<float> skills=stackalloc float[24*16];
                Span<float> scores=stackalloc float[24];
                for(int j=0;j<8;j++)query[j]=Dot(active,skillQuery.AsSpan(j*16,16));
                int count=0;
                float max=float.NegativeInfinity;
                for(int p=6;p<12;p++)
                {
                    var row=teams.Slice(p*16,16);
                    if(row[0]==0)continue;
                    for(int slot=8;slot<16;slot+=2)
                    {
                        float token=row[slot],pp=row[slot+1];
                        if(token==0 || pp==0)continue;
                        var features=skills.Slice(count*16,16);
                        Token(token,features[..8]);
                        features[8]=pp/12;
                        features[9]=pp>0?1:0;
                        features[10]=row[2];
                        features[11]=row[1];
                        features[12]=row[3];
                        features[13]=row[4];
                        features[14]=row[5];
                        features[15]=row[7];
                        for(int j=0;j<8;j++)key[j]=Dot(features,skillKey.AsSpan(j*16,16));
                        float score=Dot(query,key)*0.3535533905932738f;
                        scores[count++]=score;
                        max=Math.Max(max,score);
                    }
                }
                weighted.Clear();
                float total=0;
                for(int j=0;j<count;j++)
                {
                    scores[j]=MathF.Exp(scores[j]-max);
                    total+=scores[j];
                }
                for(int j=0;j<count;j++)
                {
                    float probability=scores[j]/total;
                    for(int k=0;k<16;k++)weighted[k]+=probability*skills[16*j+k];
                }
            }

            internal void Add(ReadOnlySpan<float> x,ReadOnlySpan<float> teams,ReadOnlySpan<float> trunk,Span<float> output)
            {
                if(teams.Length!=TeamWidth)throw new InvalidDataException("缺少队伍特征");
                Span<float> joined=stackalloc float[trunk.Length+(allies?144:matchups?112:64)];
                joined.Clear();
                trunk.CopyTo(joined);
                Span<float> input=stackalloc float[61];
                Span<float> pets=stackalloc float[12*16];
                Span<int> slots=stackalloc int[12];
                int count=0;
                float gain=0;
                for(int i=0;i<12;i++)
                {
                    var row=teams.Slice(i*16,16);
                    if(row[0]==0)continue;
                    slots[count++]=i;
                    gain=Math.Max(gain,Token(row[0],input[..8]));
                    row.Slice(1,7).CopyTo(input[8..]);
                    int side=i/6;
                    int panel=4+(side+1)*((x.Length-4)/2)-60+(i%6)*10;
                    x.Slice(panel,6).CopyTo(input[15..]);
                    for(int j=0;j<4;j++)
                    {
                        int k=21+j*10;
                        gain=Math.Max(gain,Token(row[8+j*2],input.Slice(k,8)));
                        float pp=row[9+j*2];
                        // Unknown PP is distinct from an exhausted skill. Keep passive
                        // information through the pet and the original skill channels.
                        if(allies && pp==0)input.Slice(k,8).Clear();
                        input[k+8]=pp/12;
                        input[k+9]=pp>0?1:0;
                    }
                    for(int j=0;j<16;j++)pets[i*16+j]=Math.Max(0,bias[j]+Dot(input,pet.AsSpan(j*61,61)));
                }
                if(gain==0 && local.Length==0)return;
                if(petQuery.Length!=0)Attend(pets,slots[..count]);
                foreach(int i in slots[..count])
                {
                    int side=i/6;
                    bool active=teams[i*16+2]>0;
                    int start=trunk.Length+side*32+(active?0:16);
                    for(int j=0;j<16;j++)
                    {
                        float z=pets[i*16+j];
                        joined[start+j]+=z*(active?1f:.2f);
                        if(matchups && !active)
                        {
                            int best=trunk.Length+80+16*side+j;
                            joined[best]=Math.Max(joined[best],z);
                        }
                    }
                }
                if(matchups)
                {
                    var team=joined[trunk.Length..];
                    for(int j=0;j<16;j++)
                    {
                        team[64+j]=team[j]*team[32+j];
                        if(allies)
                        {
                            team[112+j]=team[j]*team[80+j];
                            team[128+j]=team[32+j]*team[96+j];
                        }
                        team[80+j]*=team[32+j];
                        team[96+j]*=team[j];
                    }
                }
                Span<float> mixed=stackalloc float[32];
                Span<float> skillMean=stackalloc float[16];
                if(skillValue.Length!=0)AttendSkills(joined.Slice(trunk.Length,16),teams,skillMean);
                for(int i=0;i<32;i++)
                {
                    float value=offset[i]+Dot(joined,mix.AsSpan(i*joined.Length,joined.Length));
                    if(skillValue.Length!=0)value+=Dot(skillMean,skillValue.AsSpan(i*16,16));
                    mixed[i]=Math.Max(0,value);
                }
                Span<float> key=stackalloc float[8];
                for(int j=0;j<queryBias.Length;j++)
                    key[j]=queryBias[j]+Dot(mixed,query.AsSpan(j*32,32));
                for(int i=0;i<intercept.Length;i++)
                {
                    float delta=intercept[i]+Dot(mixed,head.AsSpan(i*32,32));
                    if(matchups && i<strength.Length)delta+=Dot(key,embedding.AsSpan(i*8,8));
                    output[i]+=gain*delta;
                }
                if(local.Length!=0)AddSkillScores(x,teams,mixed,output,pets,slots[..count]);
            }
        }
    }
}
