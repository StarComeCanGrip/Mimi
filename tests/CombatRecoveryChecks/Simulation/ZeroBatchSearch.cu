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
}
