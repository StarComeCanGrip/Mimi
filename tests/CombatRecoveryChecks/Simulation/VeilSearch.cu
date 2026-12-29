// Compiled by NVRTC, no host compiler or CUDA headers required.
// This kernel only handles the 3366 mirror, level 100, no bench switches.
// Move indices are guard / pierce / chain / branch. Each slot is one PP byte.
using U=unsigned;
using L=unsigned long long;
#define D __device__ __forceinline__
struct Pet {
    int hp,atk,def,spd,ma,md,aim,dodge,guard,uses,marks,reverse,wave,exit;
    U pp;
};
struct Board { Pet a,b; int moon; };
struct Config {
    int hp,atk,def,sa,sb,crit,roll,noReverse,mask,noMoon;
};
D int pos(int n){return max(0,n);}
D int positive(const Pet& p){return pos(p.atk)+pos(p.def)+pos(p.spd);}
D int negative(const Pet& p){return pos(-p.atk)+pos(-p.def)+pos(-p.spd)-p.ma-p.md-p.aim-p.dodge;}
D int count(const Pet& p){return (p.atk<0)+(p.def<0)+(p.spd<0)+(p.ma<0)+(p.md<0)+(p.aim<0)+(p.dodge<0);}
D void clean(Pet& p){p.atk=pos(p.atk);p.def=pos(p.def);p.spd=pos(p.spd);p.ma=p.md=p.aim=p.dodge=0;}
D int drop(int v,int mask,int bit){return max(-6,v-((mask>>bit)&1));}
D void weaken(Pet& p,int mask){
    p.atk=drop(p.atk,mask,0);p.def=drop(p.def,mask,1);p.ma=drop(p.ma,mask,2);
    p.md=drop(p.md,mask,3);p.spd=drop(p.spd,mask,4);p.aim=drop(p.aim,mask,5);p.dodge=drop(p.dodge,mask,6);
}
D int slot(U pp,int i){return (pp>>(8*i))&255;}
D void change(Pet& p,int i,int delta){
    int cap=slot(0x0a0f0a06u,i), old=slot(p.pp,i);
    p.pp+=U(min(cap,pos(old+delta))-old)<<(8*i);
}
D void all(Pet& p,int delta,int except=-1){
    #pragma unroll
    for(int i=0;i<4;i++) if(i!=except) change(p,i,delta);
}
D int hit(Pet& t,int raw){
    if(t.guard)raw=raw*(100-min(20,5+5*t.uses))/100;
    t.hp=pos(t.hp-raw);
    return raw;
}
D void heal(Pet& p,int n,double rate,int limit){
    if(!p.hp || !n)return;
    int amount=int(n*(100+5*__popc(p.marks))*rate/100.);
    if(p.reverse)hit(p,amount);else p.hp=min(limit,p.hp+amount);
}
D double factor(int n){return n<0?2./(2-n):1.+n/2.;}
D int priority(const Pet& p,int i,int x){return i<2?(i==0?14:10)+(x?-1:1):8-(i==2 && (p.marks&2));}
D bool act(Pet& p,Pet& t,int i,int j,int x,int y,bool first,bool hurt,int& moon,const Config& c){
    change(p,i,-1);
    if(i<2)p.marks|=1+x;
    double rate=(i<2 && x?1.15:1.)*(j<2 && !y?.85:1.);
    bool stop=false;
    if(!i){
        clean(p);p.guard=first?5:8;
        if(!c.noMoon)moon=p.guard;
        heal(p,min(550,200+50*(++p.uses)),rate,c.hp);
    }else{
        int power=i==1?90:i==2?120:100;
        if(i>1 && p.guard){power+=30;change(p,i,-1);}
        int gap=0;
        if(i==1)power+=min(110,15*negative(p)+25*positive(t));
        if(i==2){
            t.atk=min(0,t.atk);t.def=min(0,t.def);
            heal(p,120+30*count(p),rate,c.hp);
        }
        if(i==3){
            p.atk=min(3,p.atk+1);
            if(!first && hurt){p.def=min(6,p.def+1);t.reverse=1;}
            gap=t.hp-p.hp;
            if(gap<=0)power+=c.roll==0?20:c.roll==2?35:28;
            else heal(p,gap,rate,c.hp);
        }
        if(!p.hp)return false;
        double scale=p.guard && p.marks==3?1.:(i==1?.25:.5);
        if(i==1 && moon)scale*=1.3;
        if(i==2 && !first && (p.marks&2))scale*=c.crit/100.;
        double raw=(42.*power*(c.atk*factor(p.atk))/(c.def*factor(t.def))/50.+2.)*scale;
        int lo=int(raw*.8),hi=int(raw);
        int powerHit=c.roll==0?lo:c.roll==2?hi:lo+__double2int_rn((hi-lo)*.5);
        int dealt=hit(t,int(powerHit*rate));
        if(i==1){
            heal(p,min(300,50*negative(p)),rate,c.hp);clean(p);
            if(t.guard)all(p,1,1);else stop=true;
            p.wave+=min(200,dealt*(moon?60:40)/100);
        }else if(i==2){
            if(t.hp)hit(t,int(min(150,50+40*(c.hp-t.hp)/100)*rate));
            if(p.marks&1){all(t,-1);p.marks=1;}
        }else{
            if(gap>0 && t.hp)hit(t,int(min(120,gap)*rate));
            if(gap<=0)p.wave+=15;
        }
    }
    if(moon)heal(p,80,rate,c.hp);
    if(i>=2){
        change(p,x,1);
        if(x==1 || x==i)weaken(p,c.mask?c.mask:x==1?12:112);
    }
    int empty=0;
    #pragma unroll
    for(int k=0;k<4;k++)empty+=slot(p.pp,k)==0;
    if(empty>=2){all(p,1);p.exit=1;}
    return stop;
}
D void step(Board& s,int i,int j,int x,int y,bool tie,const Config& c){
    int diff=priority(s.a,i,x)-priority(s.b,j,y);
    if(!diff) diff=int(c.sa*factor(s.a.spd))-int(c.sb*factor(s.b.spd));
    bool first=diff>0 || (!diff && tie);
    Pet& p=first?s.a:s.b; Pet& t=first?s.b:s.a;
    int a=first?i:j,b=first?j:i,u=first?x:y,v=first?y:x;
    int before=t.hp;
    bool stop=act(p,t,a,b,u,v,true,false,s.moon,c);
    p.reverse=0;
    if(!stop && p.hp && t.hp)act(t,p,b,a,v,u,false,t.hp<before,s.moon,c);
    t.reverse=0;
    if(c.noReverse)p.reverse=0;
    s.moon=pos(s.moon-1);p.guard=pos(p.guard-1);t.guard=pos(t.guard-1);
}
D int score(const Pet& p,bool exit){
    int stock=12*min(3,slot(p.pp,0))+4*slot(p.pp,1)+3*slot(p.pp,2)+4*slot(p.pp,3);
    int common=5*(p.hp+stock)+2*p.wave;
    if(exit)return common;
    return common+5*(22*p.atk+15*p.def+20*min(3,p.guard)
        +(p.guard && p.marks==3?55:p.marks==2?22:p.marks==1?12:0)-100*p.reverse+6*min(3,p.uses));
}
D U hashPet(const Pet& p){
    U h=p.pp;
    #define ADD(v) h=h*31u+U(p.v)
    ADD(hp);ADD(atk);ADD(def);ADD(spd);ADD(ma);ADD(md);ADD(aim);ADD(dodge);
    ADD(guard);ADD(uses);ADD(marks);ADD(reverse);ADD(wave);ADD(exit);
    #undef ADD
    return h;
}

// mode 0 enumerates all paired action scripts in base 16, most significant turn first.
// mode 1 fixes guard then branch, then enumerates all four refunds against
// (2+2+4+4) legal move/draw pairs at each step. Codes 0..3 fix opening marks.
// Trace returns an end-state hash instead of scores or counters.
// mode 3/4 enumerates all 12 x 12 joint move/talent outcomes each round.
D void decode(int n,int& move,int& draw){
    move=n<4?n/2:1+n/4; draw=n<4?n%2:n%4;
}
extern "C" __global__ void search(const Config* config,U* out,L start,U length,
                                  int depth,int scenario,int mode,int trace){
    U ix=blockIdx.x*blockDim.x+threadIdx.x;
    if(ix>=length)return;
    Config c=*config;
    Board s={};s.a.hp=s.b.hp=c.hp;s.a.pp=s.b.pp=0x0a0f0a06u;
    if(mode==4 && scenario){
        int sc=scenario-1;
        step(s,0,0,sc>>1,sc&1,true,c);
    }
    L key=start+ix,divisor=1;
    if(mode==4)for(int i=1;i<depth;i++)divisor*=144;
    int status=0,last=0;
    for(int r=0;r<depth;r++){
        int i,j,x,y;
        if(mode==1){
            if(!r){i=j=0;x=scenario>>1;y=scenario&1;}
            else{int n=key%48;key/=48;i=3;x=n/12;decode(n%12,j,y);}
        }else if(mode==4){
            int n=key/divisor;key%=divisor;divisor/=144;
            decode(n/12,i,x);decode(n%12,j,y);
        }else if(mode==3){
            int n=key%144;key/=144;decode(n/12,i,x);decode(n%12,j,y);
        }else{
            int n=(key>>(4*(depth-1-r)))&15;
            i=n>>2;j=n&3;
            x=i<2?((scenario>>1)&1):((scenario>>2)&3);
            y=j<2?(scenario&1):((scenario>>4)&3);
        }
        if(!slot(s.a.pp,i) || !slot(s.b.pp,j)){
            status=!slot(s.a.pp,i)?(!slot(s.b.pp,j)?6:4):5;break;
        }
        last=r+1;
        step(s,i,j,x,y,!(scenario&64),c);
        if(!s.a.hp || !s.b.hp){status=!s.a.hp?2:1;break;}
        if(s.a.exit || s.b.exit){status=3;break;}
    }
    if(trace){
        out[ix]=(hashPet(s.a)*37u+hashPet(s.b))*31u+s.moon+U(status)*1234567u+last;
    }else if(mode==0 || mode==4){
        int v=status==1?8000+(depth-last)*50:status==2?-8000-(depth-last)*50:
            status>=4?0:score(s.a,status==3)-score(s.b,status==3);
        out[ix]=(U(status)<<24)|(U(last)<<16)|U(v+32768);
    }else{
        // Reduced on device. Histograms are reset per batch.
        atomicAdd(out+status,1u);
        atomicAdd(out+8+last*8+status,1u);
        atomicMin(out+128+status,ix);
    }
}
