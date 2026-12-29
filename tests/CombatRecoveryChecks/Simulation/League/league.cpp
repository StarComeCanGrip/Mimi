#include <cuda.h>
#include <nvrtc.h>
#include <iostream>
#include <fstream>
#include <sstream>
#include <vector>
#include <array>
#include <algorithm>
#include <numeric>
#include <chrono>
#include <cmath>
#include <stdexcept>
#include <omp.h>
#include "battle.h"
using namespace std;
string source(const string& path){
    ifstream f(path);if(!f)throw runtime_error(path);
    return string(istreambuf_iterator<char>(f),{});
}
static string root="tests/CombatRecoveryChecks/Simulation/League/",out="artifacts/League/";
void check(int n){if(n)throw runtime_error("CUDA/NVRTC error "+to_string(n));}
struct Gpu {
    CUcontext ctx; CUmodule module; CUfunction fn; CUdeviceptr buffer;
    static constexpr int batch=1<<18;
    explicit Gpu(const char* kernel="battle.h"){
        check(cuInit(0));CUdevice dev;check(cuDeviceGet(&dev,0));
        check(cuDevicePrimaryCtxRetain(&ctx,dev));check(cuCtxPushCurrent(ctx));
        char name[160];check(cuDeviceGetName(name,160,dev));cout<<name<<endl;
        auto src=source(root+kernel),data=source(out+"data.h");
        const char *header=data.c_str(),*path="data.h";nvrtcProgram p;
        check(nvrtcCreateProgram(&p,src.c_str(),"league.cu",1,&header,&path));
        const char* opts[]={"--std=c++17","--gpu-architecture=compute_75","--fmad=false"};
        auto rc=nvrtcCompileProgram(p,3,opts);size_t n;
        check(nvrtcGetProgramLogSize(p,&n));vector<char>log(n);nvrtcGetProgramLog(p,log.data());
        if(n>1)cerr<<log.data();check(rc);
        check(nvrtcGetPTXSize(p,&n));vector<char>code(n);check(nvrtcGetPTX(p,code.data()));
        check(nvrtcDestroyProgram(&p));check(cuModuleLoadData(&module,code.data()));
        check(cuModuleGetFunction(&fn,module,"search"));check(cuMemAlloc(&buffer,2*batch));
    }
    ~Gpu(){cuMemFree(buffer);cuModuleUnload(module);cuCtxPopCurrent(&ctx);cuDevicePrimaryCtxRelease(0);}
    void run(vector<short>& scores,int a,int b,int seed,int depth){
        for(int pos=0;pos<int(scores.size());pos+=batch){
            int n=min(batch,int(scores.size())-pos);
            void* args[]={&buffer,&a,&b,&seed,&depth,&pos};
            check(cuLaunchKernel(fn,n/128,1,1,128,1,1,0,0,args,nullptr));
            check(cuMemcpyDtoH(scores.data()+pos,buffer,n*2));
        }
    }
};
// Pure security value: commit to a legal move, then let the rival counter it.
// Reduce each observed state independently, never peek at this turn's reply.
int reduce(short* s,int depth,int total,int* values=nullptr,int* replies=nullptr){
    int stride=1<<(4*(depth-1)),best=-9000;
    for(int i=0;i<4;i++){
        int worst=9000,reply=-1;
        for(int j=0;j<4;j++){
            short* next=s+stride*(4*i+j);
            if(*next==10000+total-depth)continue;
            int v=depth==1?*next:reduce(next,depth-1,total);
            if(v<worst){worst=v;reply=j;}
        }
        if(reply<0)worst=-9000;
        if(values){values[i]=worst;replies[i]=reply;}
        best=max(best,worst);
    }
    return best;
}
struct Row{int move,score,reply,win;};
Row table[18][18];
void solve(Gpu& gpu,int depth,bool mirror,ofstream& log){
    vector<short> scores(1<<(4*depth));
    int pairs=0,checks=0;
    double start=omp_get_wtime();
    for(int a=0;a<18;a++)for(int b=0;b<18;b++)if((a==b)==mirror){
        int total[4]={},low[4]={9999,9999,9999,9999},reply[4]={},votes[4]={};
        for(int seed=0;seed<6;seed++){
            gpu.run(scores,a,b,seed,depth);
            for(unsigned k=0;k<48;k++){
                int index=mix(k+seed*71u)&(scores.size()-1);
                if(leaf(a,b,seed,index,depth)!=scores[index])throw runtime_error("GPU/CPU mismatch "+to_string(a)+"/"+to_string(b)+" script "+to_string(index));
                ++checks;
            }
            int v[4],r[4];int best=reduce(scores.data(),depth,depth,v,r);
            log<<a<<','<<b<<','<<seed;
            for(int i=0;i<4;i++){
                votes[i]+=v[i]==best;
                total[i]+=v[i];
                if(v[i]<low[i]){low[i]=v[i];reply[i]=r[i];}
                log<<','<<v[i]<<','<<r[i];
            }
            log<<'\n';
        }
        int pick=0;
        for(int i=1;i<4;i++)if(make_pair(low[i],total[i])>make_pair(low[pick],total[pick]))pick=i;
        table[a][b]={pick,total[pick]/6,reply[pick],low[pick]};
        ++pairs;
        if(mirror||pairs%36==0)cout<<spec[a].id<<" vs "<<spec[b].id<<" opener "<<spec[a].m[pick].id<<" floor "<<low[pick]<<" votes "<<votes[pick]<<" "<<omp_get_wtime()-start<<"s"<<endl;
    }
    log.flush();cout<<"pairs "<<pairs<<" cpu/gpu checked "<<checks<<" scripts "<<6LL*pairs*scores.size()<<" seconds "<<omp_get_wtime()-start<<endl;
}
void tests(){
    Pet p=init(7),t=init(6);Field f={0,0,1};
    auto expect=[](bool ok){if(!ok)throw runtime_error("fixture failed");};
    expect(spec[0].speed==247&&spec[5].speed==355&&spec[9].m[3].id==1438);
    expect(!p.control()&&!p.control(false)&&!p.stop&&!p.immune()&&!p.debuffImmune());
    Pet mirror=init(7);
    expect(p.info().speed==383&&lead(p,mirror,1,1,f,1,2)&&!lead(p,mirror,1,1,f,0,2));
    expect(lead(p,mirror,0,1,f,0,0)&&!lead(p,mirror,1,0,f,1,0));
    act(mirror,p,1,0,f,false);
    expect(p.bound&&p.pp[0]==3);
    p=init(7);
    p.hp-=90;t.dodge=1;t.s[0]=2;act(p,t,1,0,f,false);
    expect(t.bound&&t.pp[0]==4&&t.hp==t.maxhp()&&t.s[0]==-2);
    act(p,t,1,0,f,false);expect(!t.hp&&p.hp==p.maxhp());
    t=init(6);p=init(7);p.hp=100;p.first=1;act(p,t,0,0,f,false);
    hit(t,p,100,f);expect(p.hp==100+452*3/10+100&&t.hp==422&&p.teamHeal==90);
    p=init(7);p.variant=1;p.first=1;t.s[0]=-6;act(p,t,0,0,f,false);t.heal(50,0);expect(t.hp==122);
    t=init(0);t.dodge=1;act(p,t,3,0,f,false);expect(t.pp[0]==6&&!t.weak);
    t.dodge=0;act(p,t,3,0,f,false);expect(t.pp[0]==5&&t.pp[2]==12&&t.weak==3);
    Duel s={init(5),init(5),{0,0,1},0};
    step(s,3,0,3);step(s,0,3,3);step(s,1,3,3);expect(s.b.pp[3]==2);
    for(int a=0;a<18;a++)for(int b=0;b<18;b++)for(int k=0;k<16;k++){
        Duel u={init(a),init(b),{0,0,1},0};
        if(!u.a.pp[k/4]||!u.b.pp[k%4])continue;
        step(u,k/4,k%4,0);
        for(Pet* x:{&u.a,&u.b}){
            expect(x->hp>=0&&x->hp<=x->maxhp()&&x->shield>=0);
            for(int i=0;i<4;i++)expect(x->pp[i]>=0&&x->pp[i]<=x->move(i).pp);
        }
    }
    cout<<"fixtures passed"<<endl;
}
#include "delora.h"
#include "delora_report.h"
int main(int argc,char**argv)try{
    if(argc>1 && string(argv[1])=="delora")return deloraReport();
    tests();int depth=argc>1?stoi(argv[1]):4;
    if(depth<3||depth>6)return 1;
    Gpu gpu;
    ofstream(out+"depth.txt")<<depth;ofstream detail(out+"scenarios.csv");detail<<"a,b,scenario,v0,b0,v1,b1,v2,b2,v3,b3\n";
    solve(gpu,depth,true,detail);solve(gpu,depth,false,detail);
    ofstream result(out+"matrix.txt");
    for(auto& row:table)for(Row e:row)result<<e.move<<" "<<e.score<<" "<<e.reply<<" "<<e.win<<"\n";
    return 0;
}catch(exception& e){cerr<<e.what()<<endl;return 1;}
