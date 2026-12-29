// Four-turn mirror only. Same kernel on the host and device. No bench,
// so neither Diamond's team healing nor its splash changes a duel.
#ifdef __CUDACC__
#define DM __device__
#else
#define DM inline
#endif
namespace delora {
enum MoveId {Guard, Rage, Storm, Roar};
enum Options {Snow=1, Bulk=2, Miss=8, Late=16, Slow=32, Locked=64, MissRoars=128};
DM int low(int a,int b){return a<b?a:b;}
DM unsigned random32(unsigned x){
    x^=x>>16;x*=0x7feb352du;x^=x>>15;x*=0x846ca68bu;return x^(x>>16);
}
struct Mon {
    int hp,ma=0,spd=0,ward=0,ice=0,left=0,prior=0,hurt=0,peak=0,last=-1;
    int pp[4]={6,10,9,10};
};
struct Game {
    int flags,maxhp,atk,def,wind=0,hail=0;
    Mon a,b;
    // Lv100 screenshot: 498+120 HP, 430+90 magic attack, 299 magic defense,
    // 401 speed. Bulk moves the +90 from physical to magic defense on both.
    DM Game(int opt):flags(opt),maxhp(618),atk(520),
        def(opt&Bulk?389:299),a{maxhp},b{maxhp}{}
    DM void damage(Mon& p,Mon& t,int n){
        t.hurt+=n;
        if(n>t.peak)t.peak=n;
        t.hp-=low(t.hp,n);
        if(!t.hp && t.ward)p.hp-=low(p.hp,low(300,t.peak));
    }
    DM int strike(Mon& p,Mon& t,bool first,bool wing,int power,unsigned r){
        // Ice vs wing/ice is neutral, as is wing. Only Storm gets Soaring.
        float mult=(wing?1.25f:1.f)*((first&&wind)||(!wing&&hail)?1.3f:1.f);
        int n=int((.84f*power*atk*(1+.5f*p.ma)/def+2)*mult*(80+r%21)*.01f);
        damage(p,t,n);
        return n;
    }
    DM void follow(Mon& p,Mon& t,bool first,unsigned r){
        --p.left;
        if(p.ice>=2)p.ice=low(20,p.ice+1);
        strike(p,t,first,true,90+low(60,(p.prior+p.hurt)/4),r);
        p.prior=-p.hurt;
    }
    DM void act(Mon& p,Mon& t,int move,bool first,bool snow,unsigned r){
        if(!p.hp||!t.hp)return;
        if(p.pp[move])--p.pp[move];
        bool tick=p.left && move!=Storm;
        unsigned tail=random32(r+29);
        if(tick&&!(flags&Late))follow(p,t,first,tail);
        if(!p.hp||!t.hp)return;
        bool hit=!(flags&Miss)||random32(r+17)%5!=0;
        switch(move){
        case Guard:
            p.ward=5;p.hp+=(maxhp-p.hp)/2;break;
        case Rage:
            if(hit){
                if(!(flags&Locked)){hail=3;wind=0;}
                // Ice targets are freeze-immune. Only the immunity branch applies.
                if(t.last>=0&&t.pp[t.last])--t.pp[t.last];
                bool empty=false;
                for(int i=0;i<4;++i)empty|=!p.pp[i];
                for(int i=0;i<4;++i){
                    if(empty&&t.pp[i])--t.pp[i];
                    if(i!=Rage)p.pp[i]=low(i==0?6:i==2?9:10,p.pp[i]+1);
                }
                bool burst=p.ice>=3;
                if(burst)p.ice-=3;
                int n=strike(p,t,first,false,100+(burst?60+3*(random32(r+13)%6):0),r);
                if(burst&&t.hp)damage(p,t,low(180,n*6/10));
            }
            break;
        case Storm:
            if(!(flags&Locked)){wind=3;hail=0;}
            if(p.ma<3)++p.ma;
            p.left=2;p.prior=-p.hurt;
            strike(p,t,first,true,90,r);break;
        case Roar:
            if(!snow){
                p.ma=low(6,p.ma+1);p.spd=low(6,p.spd+1);
                if(hit&&!(flags&MissRoars))strike(p,t,first,false,90,r);
            }
            break;
        }
        if(p.hp&&t.hp&&tick&&(flags&Late))follow(p,t,first,tail);
        p.last=move;
        if(p.hp&&p.ward){
            p.ice=low(20,p.ice+1);
            p.hp=low(maxhp,p.hp+low(150,p.ice*30));
            if(p.ice>=4)for(int i=0;i<4;++i)if(t.pp[i])--t.pp[i];
        }
    }
    DM int pri(int m,bool snow){return m==Guard?14:m==Rage?10:m==Roar&&snow?9:8;}
    DM bool turn(int i,int j,int n,unsigned seed){
        unsigned base=random32((seed/2)*97+7919*n+11);
        bool reverse=seed&1;
        unsigned x=random32(base+reverse),y=random32(base+!reverse);
        int delta=pri(i,false)-pri(j,flags&Snow);
        if(!delta)delta=401*(2+a.spd)/2-((flags&Slow)?365:401)*(2+b.spd)/2;
        bool first=delta?delta>0:((random32(base+2)^seed)&1);
        if(first){act(a,b,i,true,false,x);act(b,a,j,false,flags&Snow,y);}
        else{act(b,a,j,true,flags&Snow,y);act(a,b,i,false,false,x);}
        if(wind)--wind;
        if(hail)--hail;
        for(int k=0;k<2;++k){
            Mon& p=k?b:a;
            if(p.ward)--p.ward;
            p.prior+=p.hurt;p.hurt=p.peak=0;
        }
        return first;
    }
    DM int result()const{
        if(!a.hp&&!b.hp)return 9000;
        if(!b.hp)return 10000+a.hp;
        if(!a.hp)return -10000-b.hp;
        return a.hp-b.hp;
    }
};
DM int run(int flags,int code,int depth,int seed){
    Game g(flags);
    int a=code>>8,b=code&255;
    for(int n=0;n<depth&&g.a.hp&&g.b.hp;++n){
        int i=(a>>(6-2*n))&3,j=(b>>(6-2*n))&3;
        if(!g.a.pp[i]||!g.b.pp[j])return 20000;
        g.turn(i,j,n,seed);
    }
    return g.result();
}
}
#ifdef __CUDACC__
extern "C" __global__ void search(short* out,int flags,int unused,int seed,int depth,int offset){
    int k=blockIdx.x*blockDim.x+threadIdx.x;
    int index=offset+k,bits=2*depth,mask=(1<<bits)-1;
    int code=(((index>>bits)&mask)<<(16-bits))|((index&mask)<<(8-bits));
    out[k]=(short)delora::run(flags,code,depth,seed+(index>>(2*bits)));
}
#endif
#undef DM
