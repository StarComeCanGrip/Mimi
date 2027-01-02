// One block per perspective. Dense matrices are transposed once on the host.
// Preserve the .NET eight-float dot grouping and the order of the nonzero blocks.
__device__ float dot8(const float *x,const float *w,int n) {
    float a=x[0]*w[0]+x[1]*w[n], b=x[2]*w[2*n]+x[3]*w[3*n];
    float c=x[4]*w[4*n]+x[5]*w[5*n], d=x[6]*w[6*n]+x[7]*w[7*n];
    return (a+b)+(c+d);
}
__device__ float linear(const float *x,const float *w,int cols,int rows,int j) {
    float s=0;
    int i=0;
    for(;i+8<=cols;i+=8) s+=dot8(x+i,w+i*rows+j,rows);
    for(;i<cols;i++) s+=x[i]*w[i*rows+j];
    return s+w[cols*rows+j];
}
__device__ float project16(const float *z,const float *row) {
    return dot8(z,row,1)+dot8(z+8,row+8,1);
}
__device__ float project32(const float *z,const float *row) {
    return project16(z,row)+project16(z+16,row+16);
}
__device__ float rms32(float v) {
    float sum=v*v;
    for(int m=1;m<32;m*=2)sum+=__shfl_xor_sync(0xffffffff,sum,m);
    return v*rsqrtf(sum/32+1e-5f);
}
__device__ float rms16(float v) {
    float sum=v*v;
    for(int m=1;m<16;m*=2)sum+=__shfl_xor_sync(0xffffffff,sum,m,16);
    return v*rsqrtf(sum/16+1e-5f);
}
extern "C" __global__ void search(const float *models,const float *input,float *output,int stride,int outStride) {
    int i=threadIdx.x;
    const float *x=input+blockIdx.x*stride+1;
    const float *model=models+__float_as_int(x[-1]);
    const int *meta=(const int*)model;
    int version=meta[0]-0x5a455230, width=meta[1], n=meta[2], h=meta[3+n], depth=version==1?1:meta[4+n];
    const float *w=model+n+(version==1?4:5);
    float *y=output+blockIdx.x*outStride;
    __shared__ float a[256+144],b[256],features[12][61],z[12][16],mix[32],query[8],gain;
    __shared__ int starts[64],length;
    // 184 dense columns and at most 22 active sparse columns (two teams).
    // Only the first warp scans. Each iteration processes 32 groups of eight.
    if(i<32) {
        int used=0;
        for(int base=0;base<width/8;base+=32) {
            int at=(base+i)*8;
            float any=0;
            if(at+8<=width) {
                #pragma unroll
                for(int k=0;k<8;k++) any+=fabsf(x[at+k]);
            }
            unsigned mask=__ballot_sync(0xffffffff,any!=0);
            int slot=used+__popc(mask&((1u<<i)-1));
            if(any!=0 && slot<64) starts[slot]=at;
            used+=__popc(mask);
        }
        if(i==0) length=used;
    }
    __syncthreads();
    if(i<h) {
        float s=0;
        int groups=length<=64?length:width/8;
        for(int k=0;k<groups;k++){
            int at=length<=64?starts[k]:k*8;
            s+=dot8(x+at,w+at*h+i,h);
        }
        for(int k=width/8*8;k<width;k++) s+=x[k]*w[k*h+i];
        a[i]=fmaxf(0,s+w[width*h+i]);
    }
    w+=(width+1)*h;
    __syncthreads();
    for(int l=1;l<depth;l++){
        if(i<h) b[i]=fmaxf(0,linear(a,w,h,h,i));
        __syncthreads();
        if(i<h) a[i]=b[i];
        __syncthreads();
        w+=(h+1)*h;
    }
    const float *baseOut=w;
    if(version<=2) {
        for(int k=i;k<=n;k+=256)y[k]=linear(a,baseOut,h,n+1,k);
        return;
    }
    const float *embed=baseOut+(h+1)*(n+1),*strength=embed+n*8,*pet=strength+n;
    const float *team=x+width;
    int joined=h+(version>=5?144:version==4?112:64);
    const float *mixer=pet+62*16,*head=mixer+(joined+1)*32,*key=head+33*(n+1);
    if(i==0) {
        float g=0;
        for(int p=0;p<12;p++) {
            const float *row=team+p*16;
            if(row[0]==0)continue;
            for(int k=0;k<5;k++){
                int id=(int)row[k?6+2*k:0]-1;
                if(id>=0)g=fmaxf(g,fabsf(strength[id]));
            }
        }
        gain=g;
    }
    for(int j=i;j<12*61;j+=256){
        int p=j/61,k=j%61;
        const float *row=team+p*16;
        float v=0;
        if(k<8) {
            int id=(int)row[0]-1;
            if(id>=0)v=embed[id*8+k];
        } else if(k<15)v=row[k-7];
        else if(k<21)v=x[4+(p/6+1)*((width-4)/2)-60+p%6*10+k-15];
        else {
            int slot=8+2*((k-21)/10),col=(k-21)%10;
            int id=(int)row[slot]-1;
            float pp=row[slot+1];
            if(col==8)v=pp/12;
            else if(col==9)v=pp>0;
            else if(id>=0 && (version<5 || pp!=0))v=embed[id*8+col];
        }
        features[p][k]=v;
    }
    __syncthreads();
    if(i<192) {
        int p=i/16,k=i%16;
        z[p][k]=team[p*16]==0?0:fmaxf(0,linear(features[p],pet,61,16,k));
    }
    __syncthreads();
    if(version>=6) {
        const float *petQuery=key+33*8,*petKey=petQuery+8*16,*petValue=petKey+8*16;
        float sameSideBias=petValue[16*16];
        __shared__ float q[12][8],k[12][8],v[12][16],weights[12][16];
        if(i<96) {
            int p=i/8,col=i%8;
            q[p][col]=project16(z[p],petQuery+col*16);
            k[p][col]=project16(z[p],petKey+col*16);
        }
        if(i<192) {
            int p=i/16,col=i%16;
            v[p][col]=project16(z[p],petValue+col*16);
        }
        __syncthreads();
        if(i<192) {
            // Each half warp handles one query row, with four padding lanes.
            int p=i/16,j=i%16;
            bool valid=team[p*16]!=0 && j<12 && team[j*16]!=0;
            float score=valid?dot8(q[p],k[j],1)*0.3535533905932738f+(p/6==j/6?sameSideBias:0):-__int_as_float(0x7f800000);
            float max=score;
            for(int mask=8;mask>0;mask>>=1)max=fmaxf(max,__shfl_xor_sync(0xffffffff,max,mask,16));
            float weight=valid?expf(score-max):0;
            float total=weight;
            for(int mask=8;mask>0;mask>>=1)total+=__shfl_xor_sync(0xffffffff,total,mask,16);
            weights[p][j]=valid?weight/total:0;
        }
        __syncthreads();
        if(i<192) {
            int p=i/16,col=i%16;
            float weighted=0;
            if(team[p*16]!=0)
                for(int j=0;j<12;j++)weighted+=weights[p][j]*v[j][col];
            z[p][col]=fmaxf(0,z[p][col]+weighted);
        }
        __syncthreads();
    }
    float *t=a+h;
    if(i<32) {
        int side=i/16,k=i%16;
        float active=0,reserve=0,best=0;
        for(int j=0;j<6;j++){
            int p=side*6+j;
            if(team[16*p+2]>0)active+=z[p][k];
            else { reserve+=z[p][k]*.2f; best=fmaxf(best,z[p][k]); }
        }
        t[side*32+k]=active;
        t[side*32+16+k]=reserve;
        t[80+i]=best;
    }
    __syncthreads();
    if(i<16 && version>=4) {
        t[64+i]=t[i]*t[32+i];
        if(version>=5){
            t[112+i]=t[i]*t[80+i];
            t[128+i]=t[32+i]*t[96+i];
        }
        t[80+i]*=t[32+i];
        t[96+i]*=t[i];
    }
    __syncthreads();
    if(version>=7) {
        const float *skillQuery=key+33*8+(2*8+16)*16+1;
        const float *skillKey=skillQuery+8*16,*skillValue=skillKey+8*16;
        __shared__ float skillFeatures[24][16],skillQ[8],skillWeights[24],skillMean[16];
        // Rows correspond to the four skill slots of each opposing pet.
        if(i<24) {
            const float *row=team+(6+i/4)*16;
            int slot=8+2*(i%4),id=(int)row[slot]-1;
            float pp=row[slot+1];
            float *f=skillFeatures[i];
            if(row[0]!=0 && id>=0 && pp!=0) {
                for(int j=0;j<8;j++)f[j]=embed[id*8+j];
                f[8]=pp/12;
                f[9]=pp>0;
                f[10]=row[2];
                f[11]=row[1];
                f[12]=row[3];
                f[13]=row[4];
                f[14]=row[5];
                f[15]=row[7];
            } else {
                for(int j=0;j<16;j++)f[j]=0;
            }
        }
        if(i<8)skillQ[i]=project16(t,skillQuery+i*16);
        __syncthreads();
        if(i<32) {
            bool valid=false;
            if(i<24) {
                const float *row=team+(6+i/4)*16;
                int slot=8+2*(i%4);
                valid=row[0]!=0 && row[slot]!=0 && row[slot+1]!=0;
            }
            float score=-__int_as_float(0x7f800000);
            if(valid) {
                float skillK[8];
                for(int j=0;j<8;j++)skillK[j]=project16(skillFeatures[i],skillKey+j*16);
                score=dot8(skillQ,skillK,1)*0.3535533905932738f;
            }
            float max=score;
            for(int mask=16;mask>0;mask>>=1)max=fmaxf(max,__shfl_xor_sync(0xffffffff,max,mask));
            float weight=valid?expf(score-max):0;
            float total=weight;
            for(int mask=16;mask>0;mask>>=1)total+=__shfl_xor_sync(0xffffffff,total,mask);
            if(i<24)skillWeights[i]=valid?weight/total:0;
        }
        __syncthreads();
        if(i<16) {
            float sum=0;
            for(int j=0;j<24;j++)sum+=skillWeights[j]*skillFeatures[j][i];
            skillMean[i]=sum;
        }
        __syncthreads();
        if(i<32)mix[i]=fmaxf(0,linear(a,mixer,joined,32,i)+project16(skillMean,skillValue+i*16));
    } else if(i<32)mix[i]=fmaxf(0,linear(a,mixer,joined,32,i));
    __syncthreads();
    if(i<8 && version>=4)query[i]=linear(mix,key,32,8,i);
    __syncthreads();
    for(int k=i;k<=n;k+=256){
        float delta=linear(mix,head,32,n+1,k);
        if(k<n && version>=4)delta+=dot8(query,embed+8*k,1);
        y[k]=linear(a,baseOut,h,n+1,k)+gain*delta;
    }
    if(version>=8) {
        const float *local=key+33*8+(2*8+16)*16+1+(2*8+32)*16;
        const int *columns=meta+4;
        int stride=meta[3],effects=3*stride,localWidth=effects+40;
        __shared__ float vectors[4][100], layer[4][16];
        __shared__ int move[4];
        if(i<4) {
            int id=-1;
            for(int p=0;p<6;p++)if(team[p*16+2]==1)id=(int)team[p*16+8+2*i]-1;
            move[i]=(id>=2 && id<n && x[columns[i*stride]]>0)?id:-1;
        }
        __syncthreads();
        int slot=i/64,col=i%64;
        if(move[slot]>=0)for(;col<localWidth;col+=64)
            vectors[slot][col]=col<effects?x[columns[slot*stride+col/3]+(col%3)*n]:
                col<effects+8?embed[move[slot]*8+col-effects]:mix[col-effects-8];
        __syncthreads();
        if(i<64 && move[i/16]>=0)
            layer[i/16][i%16]=fmaxf(0,linear(vectors[i/16],local,localWidth,16,i%16));
        __syncthreads();
        if(i==0)for(int j=0;j<4;j++)if(move[j]>=0)y[move[j]]+=project16(layer[j],local+16*localWidth+16);
        if(version==10) {
            // 16-wide pet memory, four 8-wide heads, policy-only readout.
            const float *role=local+16*localWidth+32,*read=role+64,*Q=read+64,*K=Q+1024,
                        *V=K+512,*O=V+512,*up=O+1024,*down=up+2048,*project=down+2048;
            __shared__ float mem[12][16],normalized[12][16],keys[12][32],values[12][32];
            __shared__ float q[10][32],norm[10][32],residual[10][32],context[10][32],weights[40][16],ff[10][64];
            if(i<192){
                int p=i/16,j=i%16,kind=2*(p/6)+(team[16*p+2]==1);
                float v=team[16*p]!=0?z[p][j]+role[16*kind+j]:0;
                mem[p][j]=v;
                normalized[p][j]=rms16(v);
            }
            __syncthreads();
            int j=i%32;
            for(int p=i/32;p<12;p+=8){
                keys[p][j]=project16(normalized[p],K+16*j);
                values[p][j]=project16(normalized[p],V+16*j);
            }
            for(int p=i/32;p<10;p+=8){
                float v=p>=4?project16(mem[p-4],project+16*j):
                             (move[p]>=0?project16(layer[p],project+16*j):0);
                residual[p][j]=v;
                norm[p][j]=rms32(v);
            }
            __syncthreads();
            for(int p=i/32;p<10;p+=8)q[p][j]=project32(norm[p],Q+32*j);
            __syncthreads();
            for(int a=i/16;a<40;a+=16){
                int pos=i%16,c=(a%4)*8;
                bool use=pos<12 && team[16*pos]!=0;
                float score=use?dot8(q[a/4]+c,keys[pos]+c,1)*.3535533905932738f:-__int_as_float(0x7f800000);
                float top=score;
                for(int m=8;m>0;m/=2)top=fmaxf(top,__shfl_xor_sync(0xffffffff,top,m,16));
                float weight=use?expf(score-top):0,total=weight;
                for(int m=8;m>0;m/=2)total+=__shfl_xor_sync(0xffffffff,total,m,16);
                weights[a][pos]=use?weight/total:0;
            }
            __syncthreads();
            for(int p=i/32;p<10;p+=8){
                float sum=0;
                for(int r=0;r<12;r++)sum+=weights[4*p+j/8][r]*values[r][j];
                context[p][j]=sum;
            }
            __syncthreads();
            for(int p=i/32;p<10;p+=8){
                residual[p][j]+=project32(context[p],O+32*j);
                norm[p][j]=rms32(residual[p][j]);
            }
            __syncthreads();
            for(int u=i;u<640;u+=256)
                ff[u/64][u%64]=fmaxf(0,project32(norm[u/64],up+32*(u%64)));
            __syncthreads();
            for(int p=i/32;p<10;p+=8){
                float add=project32(ff[p],down+64*j)+project32(ff[p]+32,down+64*j+32);
                norm[p][j]=rms32(residual[p][j]+add);
            }
            __syncthreads();
            if(i==0){
                for(int r=0;r<6;r++){
                    int id=(int)team[16*r]-1;
                    if(id>=2 && team[16*r+2]!=1)y[id]+=project32(norm[r+4],read+32);
                }
                for(int r=0;r<4;r++)if(move[r]>=0)y[move[r]]+=project32(norm[r],read);
            }
        } else if(version==9) {
            // ActionTransformer: role, three zero-start readouts, Q/K/V/O, FFN.
            const float *role=local+16*localWidth+32,*read=role+64,*Q=read+48,*K=Q+256,*V=K+256,
                        *O=V+256,*up=O+256,*down=up+512;
            __shared__ float mem[12][16],norm[12][16],keys[12][16],values[12][16];
            __shared__ float q[10][16],context[10][16],w9[20][16],ff[10][32];
            int p=i/16,j=i%16;
            if(i<192){
                int kind=2*(p/6)+(team[16*p+2]==1);
                float v=team[16*p]!=0?z[p][j]+role[16*kind+j]:0;
                mem[p][j]=v;
                norm[p][j]=rms16(v);
            }
            __syncthreads();
            if(i<192){
                keys[p][j]=project16(norm[p],K+16*j);
                values[p][j]=project16(norm[p],V+16*j);
            }
            float residual=0;
            if(i<160){
                residual=p<4?(move[p]>=0?layer[p][j]:0):mem[p-4][j];
                context[p][j]=rms16(residual);
            }
            __syncthreads();
            if(i<160)q[p][j]=project16(context[p],Q+16*j);
            __syncthreads();
            for(int a9=p;a9<20;a9+=16){
                int c=(a9%2)*8;
                bool use=j<12 && team[16*j]!=0;
                float score=use?dot8(q[a9/2]+c,keys[j]+c,1)*.3535533905932738f:-__int_as_float(0x7f800000);
                float top=score;
                for(int m=8;m>0;m/=2)top=fmaxf(top,__shfl_xor_sync(0xffffffff,top,m,16));
                float weight=use?expf(score-top):0,total=weight;
                for(int m=8;m>0;m/=2)total+=__shfl_xor_sync(0xffffffff,total,m,16);
                w9[a9][j]=use?weight/total:0;
            }
            __syncthreads();
            if(i<160){
                float sum=0;
                for(int r=0;r<12;r++)sum+=w9[2*p+j/8][r]*values[r][j];
                context[p][j]=sum;
            }
            __syncthreads();
            if(i<160){
                residual+=project16(context[p],O+j*16);
                norm[p][j]=rms16(residual);
            }
            __syncthreads();
            for(int u=i;u<320;u+=256)
                ff[u/32][u%32]=fmaxf(0,project16(norm[u/32],up+16*(u%32)));
            __syncthreads();
            if(i<160){
                float add=project16(ff[p],down+32*j)+project16(ff[p]+16,down+32*j+16);
                norm[p][j]=rms16(residual+add);
            }
            __syncthreads();
            if(i==0){
                for(int r=0;r<6;r++){
                    int id=(int)team[16*r]-1;
                    if(id>=0 && team[16*r+2]==1)y[n]+=project16(norm[r+4],read+32);
                    else if(id>=2)y[id]+=project16(norm[r+4],read+16);
                }
                for(int r=0;r<4;r++)if(move[r]>=0)y[move[r]]+=project16(norm[r],read);
            }
        }
    }
}
