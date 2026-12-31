using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace MxClient.Core.Combat;

internal partial class ZeroSearch
{
    protected sealed partial class Network
    {
        // The first self-play generation has uniform priors and neutral values.
        // Random hidden features break symmetry once the output heads learn.
        internal static Network FromScratch(int width,int actions,int seed)
        {
            const int hidden=96;
            var rng=new Random(seed);
            float[] Layer(int inputs)
            {
                float scale=MathF.Sqrt(6f/inputs);
                var layer=new float[inputs*hidden];
                for(int i=0;i<layer.Length;i++)layer[i]=(2*rng.NextSingle()-1)*scale;
                return layer;
            }
            return new(Layer(width),new float[hidden],[(Layer(hidden),new float[hidden])],
                new float[(actions+1)*hidden],new float[actions+1]);
        }

        private Network(float[] input,float[] first,(float[] Weight,float[] Bias)[] hidden,float[] output,float[] bias)
        {
            w=input;b=first;extra=hidden;u=output;c=bias;
        }

        internal void Save(string path,int[] keys,float[] sample)
        {
            using var writer=new BinaryWriter(File.Create(path));
            writer.Write(0x5a455232);writer.Write(sample.Length);writer.Write(keys.Length);
            foreach(int key in keys)writer.Write(key);
            writer.Write(b.Length);writer.Write(extra.Length+1);
            void Write(float[] values)=>writer.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(values.AsSpan()));
            Write(w);Write(b);
            foreach(var layer in extra){Write(layer.Weight);Write(layer.Bias);}
            Write(u);Write(c);
            var result=new float[c.Length];
            Predict(sample,result);
            Write(sample);Write(result);
        }

        // Portable fallback. Sparse first-layer updates, masked visit cross-entropy
        // and terminal value error. All hidden layers take gradients.
        internal void Fit(float[][] rows,int seed,CancellationToken token)
        {
            int h=b.Length,actions=c.Length-1,width=w.Length/h;
            var layers=new[]{(Weight:w,Bias:b)}.Concat(extra).Append((Weight:u,Bias:c)).ToArray();
            var activations=layers.Select(l=>new float[l.Bias.Length]).ToArray();
            var gradient=layers.Select(l=>new float[l.Bias.Length]).ToArray();
            var nonzero=new int[width];
            new Random(seed).Shuffle(rows);
            foreach(var row in rows)
            {
                token.ThrowIfCancellationRequested();
                int used=0;
                for(int j=0;j<width;j++)if(row[j]!=0)nonzero[used++]=j;
                for(int l=0;l<layers.Length;l++)
                {
                    var (weights,biases)=layers[l];
                    var input=l==0?row:activations[l-1];
                    int stride=l==0?width:h;
                    for(int i=0;i<biases.Length;i++)
                    {
                        float sum=biases[i];
                        if(l==0)
                        {
                            for(int t=0;t<used;t++){int j=nonzero[t];sum+=weights[i*stride+j]*input[j];}
                        }
                        else sum+=Dot(input,weights.AsSpan(i*stride,stride));
                        activations[l][i]=l==layers.Length-1?sum:Math.Max(0,sum);
                    }
                }
                var y=activations[^1];var grad=gradient[^1];
                float peak=float.NegativeInfinity,total=0;
                for(int i=0;i<actions;i++)if(row[width+i]>=0)peak=Math.Max(peak,y[i]);
                for(int i=0;i<actions;i++)total+=grad[i]=row[width+i]<0?0:MathF.Exp(y[i]-peak);
                for(int i=0;i<actions;i++)if(row[width+i]>=0)grad[i]=grad[i]/total-row[width+i];
                float value=MathF.Tanh(y[actions]);
                grad[actions]=(value-row[^1])*(1-value*value);
                for(int l=layers.Length-1;l>=0;l--)
                {
                    var (weights,biases)=layers[l];
                    var input=l==0?row:activations[l-1];
                    if(l>0)Array.Clear(gradient[l-1]);
                    int stride=l==0?width:h;
                    for(int i=0;i<biases.Length;i++)
                    {
                        float delta=gradient[l][i];
                        if(delta==0 || l<layers.Length-1 && activations[l][i]<=0)continue;
                        float step=.00005f*Math.Clamp(delta,-1,1);
                        biases[i]-=step;
                        for(int t=0;t<(l==0?used:h);t++)
                        {
                            int j=l==0?nonzero[t]:t;
                            ref float weight=ref weights[i*stride+j];
                            if(l>0)gradient[l-1][j]+=weight*delta;
                            weight-=step*input[j];
                        }
                    }
                }
            }
        }
    }
}
