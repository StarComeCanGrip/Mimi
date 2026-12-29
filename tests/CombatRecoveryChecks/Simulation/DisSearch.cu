// Dispel mirror. Pack four PP slots, in Eat/Fang/Howl/Moon order.
// The CPU re-solves every simultaneous move matrix with illegal branches removed.
using U=unsigned;
using L=unsigned long long;
#define D __device__ __forceinline__
struct Config { int hp,atk,def,ma,md,order,roll,flags,weight,opening; };
struct Pet { int hp,sat,atk,guard,lock,marked,repeat,bonus,dodge; U pp; };
struct Board { Pet a,b; int weather; };
D int slot(U pp,int i){return (pp>>(i*8))&255;}
D int capacity(int i){return slot(0x050a0b08u,i);}
D void change(Pet& p,int i,int delta){
    int old=slot(p.pp,i);
    p.pp+=U(min(capacity(i),max(0,old+delta))-old)<<(8*i);
}
D bool legal(const Pet& p,int i){return p.lock?!i:p.repeat?i==3:slot(p.pp,i)>0;}
D int hit(Pet& t,int n){
    if(t.guard && n>200){t.sat=min(10,t.sat+1);n=200;}
    t.hp=max(0,t.hp-n);
    return n;
}
D void heal(Pet& p,int n,int limit){p.hp=min(limit,p.hp+n*(100+2*p.sat)/100);}
D bool act(Pet& p,Pet& t,int i,int j,int& field,bool hurt,bool cover,bool both,const Config& c){
    bool active=!p.repeat,stop=false;
    p.repeat=0;
    if(active && !(c.flags&1))change(p,i,-1);
    if(i!=1 || t.marked || !(c.flags&2)){
        if(i<2 && !(c.flags&4))field=i==0?6:4;
        double strength;
        if(i==0){
            if(!t.marked){t.marked=1;p.dodge++;}
            heal(p,c.hp*40/100,c.hp);p.guard=6;
            strength=80;
        }else if(i==1){
            p.atk=max(1,p.atk);
            strength=120+5*p.sat;
        }else if(i==2){
            if(!t.guard)t.lock=2;
            else{t.atk=0;t.dodge=0;}
            strength=hurt?130:100;
        }else{
            if(active){
                p.atk=min(6,p.atk+1);p.bonus=field>0;field=0;p.repeat=1;
            }
            strength=100+(p.bonus && (active || (c.flags&8))?30:0);
        }
        if(i<2)strength*=1.25;
        double scale=i==3?1.:.5;
        if(i<2 && field)scale*=1.3;
        double atk=(i&1)?c.atk*(1.+p.atk*.5):c.ma;
        double raw=(42.*strength*atk/((i&1)?c.def:c.md)/50.+2.)*scale;
        int lo=int(raw*.8),hi=int(raw);
        int n=c.roll==0?lo:c.roll==2?hi:lo+__double2int_rn((hi-lo)*.5);
        int dealt=hit(t,cover?n*65/100:n);
        if(i==1){
            stop=!t.guard;
            if(both)change(t,j,t.marked?-4:-3);
            change(p,0,1);change(p,2,1);change(p,3,1);
            if(both && t.hp)hit(t,min(150,dealt*35/100));
        }else if(i==2){
            #pragma unroll
            for(int k=0;k<4;k++)change(t,k,-(capacity(k)*(hurt?2:1)+9)/10);
            if(!hurt){
                int best=slot(p.pp,0)<=slot(p.pp,1)?0:1;
                if(slot(p.pp,3)<slot(p.pp,best))best=3;
                change(p,best,2);
            }
        }
    }
    if(field)heal(p,80,c.hp);
    if(active && p.hp==c.hp)p.sat=min(10,p.sat+2);
    return stop;
}
D void step(Board& s,int a,int b,bool tie,const Config& c){
    bool ca=!s.a.lock,cb=!s.b.lock;
    if(!ca){s.a.lock--;s.a.repeat=0;}
    if(!cb){s.b.lock--;s.b.repeat=0;}
    bool first=ca && (!cb || (!a && b) || ((!a)==(!b) && tie));
    Pet& p=first?s.a:s.b;Pet& t=first?s.b:s.a;
    int i=first?a:b,j=first?b:a;
    if(c.flags&1){
        if(ca && !s.a.repeat)change(s.a,a,-1);
        if(cb && !s.b.repeat)change(s.b,b,-1);
    }
    int before=t.hp;
    bool shield=i==3 && !p.repeat,stop=false,both=ca && cb;
    if(ca||cb)stop=act(p,t,i,j,s.weather,false,(c.flags&16)&&both&&j==3&&!t.repeat,both,c);
    if(both && !stop && t.hp && (!(c.flags&32) || slot(t.pp,j) || t.repeat))
        act(t,p,j,i,s.weather,t.hp<before,shield,true,c);
    else if(stop)t.repeat=0;
    s.weather=max(0,s.weather-1);p.guard=max(0,p.guard-1);t.guard=max(0,t.guard-1);
}
D int score(const Pet& p,const Config& c){
    int a=slot(p.pp,0),b=slot(p.pp,1);
    return p.hp+12*p.sat+23*p.atk+18*min(p.guard,2)-165*p.lock+(p.marked?0:18)
        +c.weight*(14*min(3,a)+12*min(5,b)+3*a+3*b+4*slot(p.pp,2)+5*slot(p.pp,3));
}
D U hashPet(const Pet& p){
    U h=p.pp;
    #define ADD(v) h=h*31u+U(p.v)
    ADD(hp);ADD(sat);ADD(atk);ADD(guard);ADD(lock);ADD(marked);ADD(repeat);ADD(bonus);ADD(dodge);
    #undef ADD
    return h;
}
extern "C" __global__ void search(const Config* config,U* out,L start,U length,
                                  int depth,int scenario,int mode,int trace){
    U ix=blockIdx.x*blockDim.x+threadIdx.x;
    if(ix>=length)return;
    Config c=*config;
    Board s={};s.a.hp=s.b.hp=c.hp;s.a.pp=s.b.pp=0x050a0b08u;
    for(int n=0;n<min(c.opening,3);n++){
        int mine=n==2 && c.opening>=4?2:n?1:0;
        step(s,mine,n?1:0,c.order>0,c);
    }
    if(c.opening>=5)step(s,0,c.opening-5,c.order>0,c);
    L key=start+ix;
    int status=0,last=0;
    for(int r=0;r<depth;r++){
        int bits=c.order?4:5;
        int pair=(key>>(bits*(depth-1-r)))&31;
        int i=(pair>>2)&3,j=pair&3;
        bool a=legal(s.a,i),b=legal(s.b,j);
        if(!a || !b){status=!a?(!b?6:4):5;break;}
        last=r+1;
        step(s,i,j,c.order?c.order>0:(pair&16)!=0,c);
        if(!s.a.hp || !s.b.hp){status=s.a.hp?1:2;break;}
        if((!s.a.pp && !s.a.repeat && !s.a.lock) || (!s.b.pp && !s.b.repeat && !s.b.lock)){status=3;break;}
    }
    if(trace)out[ix]=(hashPet(s.a)*37u+hashPet(s.b))*31u+s.weather+U(status)*1234567u+last;
    else{
        int v=status==1?1600+(depth-last)*10:status==2?-1600-(depth-last)*10:
            status==3?(!s.a.pp?(!s.b.pp?0:-900):900):status>=4?0:score(s.a,c)-score(s.b,c);
        out[ix]=(U(status)<<24)|(U(last)<<16)|U(v*5+32768);
    }
}
