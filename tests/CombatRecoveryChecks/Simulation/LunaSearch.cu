// 2542 mirror. slot order 1952 / 1955 / 1429 / 1953.
using U=unsigned;
using L=unsigned long long;
#define D __device__ __forceinline__
struct Config {int hpA,hpB,atkA,atkB,defA,defB,roll,flags,opening,wave;};
struct P {int hp,shield,guard,negative,attack,charge,last,wave,ward;U pp;};
struct State {P a,b;int moon;};
D int at(U pp,int i){return (pp>>(8*i))&255;}
D int cap(int i){return at(0x0a0a0601u,i);}
D void change(P& p,int i,int delta){
    int old=at(p.pp,i);
    p.pp+=U(min(cap(i),max(0,old+delta))-old)<<(8*i);
    if(!i && old && !at(p.pp,0))p.charge=0;
}
D void hit(P& p,int damage){
    int covered=min(p.shield,damage);p.shield-=covered;
    p.hp=max(0,p.hp-(damage-covered));
}
D bool act(P& p,P& t,int i,int& moon,bool mine,const Config& c){
    int hp=mine?c.hpA:c.hpB,attack=mine?c.atkA:c.atkB,defense=mine?c.defB:c.defA;
    change(p,i,-1);
    bool fear=false;
    if(i==0){
        if(!(c.flags&1))moon=6;
        p.guard=4;p.shield=150;p.negative=2;
        p.hp=min(hp,p.hp+hp*((c.flags&1)?8:5)/10);
        change(p,1,1);change(p,2,1);change(p,3,1);
    }else{
        if(i==1){
            p.ward=1;
            if(t.hp<min(450,150+50*p.negative)){hit(t,9999);p.attack=min(6,p.attack+1);}
            else if(t.last>=0)change(t,t.last,-4);
            p.negative=0;
        }else if(i==2){
            if(c.flags&2)p.hp=0;else hit(p,p.hp);
            int damage=attack*6/10+70*p.attack+(c.roll==0?55:c.roll==2?80:68);
            hit(t,damage);
            p.wave+=damage*35/100;
        }else{
            if(t.guard || t.ward){
                if(t.attack>0){p.attack=max(-6,p.attack-1);t.attack=0;}
            }else fear=true;
            int n=p.negative+(p.attack<0);
            int strength=115;
            if(n>=3){
                if(t.last>=0)change(t,t.last,-((cap(t.last)+1)/2));
                p.attack=min(6,max(p.attack,0)+1);
                strength+=30*n;
            }else{
                #pragma unroll
                for(int k=0;k<4;k++)change(t,k,-2);
            }
            double atk=attack*(p.attack<0?2./(2-p.attack):1.+p.attack*.5);
            double raw=(42.*strength*atk/defense/50.+2.)*(moon?.65:.5);
            int hi=int(raw),lo=int(raw*.8);
            hit(t,c.roll==0?lo:c.roll==2?hi:lo+__double2int_rn((hi-lo)*.5));
            p.attack=max(p.attack,0);p.negative=0;
        }
        if(!at(p.pp,0) && ++p.charge==3){change(p,0,1);p.charge=0;}
    }
    p.last=i;
    if(moon && (p.hp || (i==2 && !(c.flags&4))))p.hp=min(hp,p.hp+80);
    return fear;
}
D void step(State& s,int i,int j,const Config& c){
    if(s.a.guard)s.a.shield=150;
    if(s.b.guard)s.b.shield=150;
    bool first=i<j || (i==j && !(c.flags&8));
    P& p=first?s.a:s.b;P& t=first?s.b:s.a;
    int a=first?i:j,b=first?j:i;
    bool fear=act(p,t,a,s.moon,first,c);
    if(p.hp && t.hp && !fear && (!(c.flags&16) || at(t.pp,b)))act(t,p,b,s.moon,!first,c);
    p.guard=max(0,p.guard-1);t.guard=max(0,t.guard-1);
    p.ward=t.ward=0;
    s.moon=max(0,s.moon-1);
}
D U hashPet(const P& p){
    U h=p.pp;
    #define ADD(v) h=h*31u+U(p.v)
    ADD(hp);ADD(shield);ADD(guard);ADD(negative);ADD(attack);ADD(charge);ADD(last);ADD(wave);
    #undef ADD
    return h;
}
D int score(const P& p,const Config& c){
    return p.hp+p.shield+20*min(2,p.guard)+15*p.negative+45*p.attack+20*p.charge+
        75*at(p.pp,0)+8*at(p.pp,1)+5*at(p.pp,2)+10*at(p.pp,3)+c.wave*p.wave/10;
}
extern "C" __global__ void search(const Config* config,U* out,L start,U length,int depth,int scenario,int mode,int trace){
    U ix=blockIdx.x*blockDim.x+threadIdx.x;
    if(ix>=length)return;
    Config c=*config;
    State s={};s.a.hp=c.hpA;s.b.hp=c.hpB;s.a.pp=s.b.pp=0x0a0a0601u;s.a.last=s.b.last=-1;
    if(c.opening>=40){
        step(s,3,0,c);step(s,0,3,c);step(s,1,1,c);step(s,3,c.opening-39,c);
    }else if(c.opening>=36){
        step(s,3,0,c);step(s,0,3,c);step(s,1,c.opening-35,c);
    }else if(c.opening>=16){
        step(s,3,c.opening>=20?0:(c.opening-16)%4,c);
        if(c.opening>=20)step(s,(c.opening-20)/4,(c.opening-20)%4,c);
    }else{
        if(c.opening)step(s,0,0,c);
        if(c.opening>=2)step(s,(c.opening-2)/4+1,(c.opening-2)%4,c);
    }
    L key=start+ix;
    int status=0,last=0;
    for(int r=0;r<depth;r++){
        int pair=(key>>(4*(depth-r-1)))&15;
        int i=pair/4,j=pair%4;
        bool a=at(s.a.pp,i),b=at(s.b.pp,j);
        if(!a || !b){status=!a?(!b?6:4):5;break;}
        step(s,i,j,c);last=r+1;
        if(!s.a.hp || !s.b.hp){status=!s.a.hp?(!s.b.hp?3:2):1;break;}
        if(!s.a.pp || !s.b.pp){status=3;break;}
    }
    if(trace)out[ix]=(hashPet(s.a)*37u+hashPet(s.b))*31u+s.moon+U(status)*1234567u+last;
    else{
        int v=status==1?1600+(depth-last)*10:status==2?-1600-(depth-last)*10:
            status==3?(!s.a.hp && !s.b.hp?0:!s.a.pp?(!s.b.pp?0:-900):900):
            status>=4?0:score(s.a,c)-score(s.b,c);
        out[ix]=(U(status)<<24)|(U(last)<<16)|U(5*v+32768);
    }
}
