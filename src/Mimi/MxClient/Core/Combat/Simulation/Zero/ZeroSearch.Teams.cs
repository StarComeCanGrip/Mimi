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
        private sealed class TeamEncoder(Func<int,float[]> read,int actions,int hidden,bool matchups,bool allies,bool attention,bool skillAttention)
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
                if(gain==0)return;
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
            }
        }
    }
}
