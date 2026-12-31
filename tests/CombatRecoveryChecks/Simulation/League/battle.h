// Shared between the NVRTC opening search and the host team rollouts.
#ifdef __CUDACC__
#define F __device__
#define CONST __constant__
#else
#define F inline
#define CONST constexpr
#endif
struct Move {int id,pri,pp,type,kind,power;};
struct Spec {int id,type,other,hp,atk,def,ma,md,speed,neutral; Move m[4];};
#ifdef ENTRY_STUDY
namespace base {
#include "data.h"
}
using base::matchup;
// Each worker can independently equip both sides, including mirror matches.
inline thread_local Spec spec[36];
#else
#include "data.h"
#endif
F int lo(int a,int b){return a<b?a:b;}
F int hi(int a,int b){return a>b?a:b;}
F int clampN(int n,int a,int b){return hi(a,lo(n,b));}
F int absN(int n){return n<0?-n:n;}
F int dec(int n){return hi(0,n-1);}
F float factor(int s){return s<0?2.f/(2-s):1+s*.5f;}
F unsigned mix(unsigned n){n^=n>>16;n*=0x7feb352du;n^=n>>15;n*=0x846ca68bu;return n^(n>>16);}
struct Field {
    int id,left,turn;
    F bool env(int k){return k==5||k==8||k==16;}
    F bool summon(int k,int n){
        if(id && env(k)!=env(id))return false;
        id=k;left=n;return true;
    }
    F void end(){++turn;if(left && !--left)id=0;}
};
struct Pet {
    int ix,hp,shield,pp[4],s[7],guard,last,prev,ward,mark,uses,charge;
    int poison,bound,weak,weakPct,weakTicked,reverse,healCut,hunt,extra,buff,armor;
    // One target-bound percentage. A fresh application replaces even a
    // lingering effect. Count the window at the source's next action.
    F void weaken(int pct,int turns){weakPct=pct;weak=turns;weakTicked=1;}
    F void tickWeak(){
        if(!weakTicked&&weak>0&&weak!=99&&!--weak)weakPct=0;
        weakTicked=1;
    }
    int follow,count,stored,bonus,stolen,slowed,blade,drain,stars,expel,lock,lotus;
    int bench,benchHp,living,wing,types,lost,allHp,wave,teamHeal,single,donate,dl,fallen,flightHp,lotusHeal;
    int hurt,highest,lastHit,before,stop,dodge,absorb,reflect,rate,first,roll,variant;
    F const Spec& info() const{return spec[ix];}
    F int id() const{return info().id;}
    F bool has(int k)const{return info().type==k||info().other==k;}
    F int maxhp()const{return info().hp;}
    F int gap()const{return maxhp()-hp;}
    F Move move(int k)const{return k<0||k>=4?Move{}:info().m[k];}
    F void add(int k,int n){
        if(k<0||k>=4)return;
        int old=pp[k];pp[k]=clampN(old+n,0,move(k).pp);
        if(id()==2542&&k==0&&old&&!pp[k])charge=0;
    }
    F void all(int n,int except=-1){for(int i=0;i<4;i++)if(i!=except)add(i,n);}
    F int empty(int kind=0)const{
        int n=0;for(int i=0;i<4;i++)n+=!pp[i]&&move(i).id&&(!kind||move(i).kind==kind);
        return n;
    }
    F int ready()const{int n=0;for(int i=0;i<4;i++)if(pp[i])n|=1<<i;return n;}
    F int stages(int sign=1,bool countOnly=false)const{
        int n=0;for(int i=0;i<7;i++)if(s[i]*sign>0)n+=countOnly?1:s[i]*sign;
        return n;
    }
    F void boost(int i,int n){s[i]=clampN(s[i]+n,-6,6);}
    F void clearPos(bool invert=false){for(int i=0;i<7;i++)if(s[i]>0)s[i]=invert?-s[i]:0;}
    F void clean(){poison=bound=0;for(int i=0;i<7;i++)s[i]=hi(0,s[i]);}
    F bool immune()const{return guard||ward||id()==3087||(id()==2378&&variant);}
    F bool debuffImmune()const{return guard&&id()!=2542&&id()!=2179&&id()!=2544&&id()!=3305&&!(id()==3109&&mark==2);}
    F bool control(bool hard=true){
        // 2378 inherently blocks sleep, fear, freeze, paralysis, infatuation
        // and confusion. Bind, poison and stat drops use separate checks.
        if(id()==2378)return false;
        if(id()==3109&&guard){if(mark==1)poison=poison?3:1;else boost(2,-1);}
        if(immune())return false;
        if(hard||roll%2)stop=1;
        return true;
    }
    F void protect(int n){clean();guard=n;}
    F void strip(){
        int order[7]={5,6,3,1,4,2,0};
        for(int k=0;k<7;k++)if(s[order[k]]>0){s[order[k]]=0;break;}
    }
    F void raw(int n){
        int block=lo(shield,n);shield-=block;hp=hi(0,hp-n+block);
    }
    F void heal(int n,int field){
        if(hp<=0||n<=0)return;
        if(field==8&&!has(8))n=n*3/4;
        n=n*rate/100;
        if(id()==3366)n=n*(100+5*((mark&1)+(mark>>1)))/100;
        if(id()==3109&&guard&&mark==2)n=n*11/10;
        if(healCut)n=n*(healCut==1?50:75)/100;
        if(reverse)raw(n+(reverse==9?lo(250,50*stages(-1)):0));else hp=lo(maxhp(),hp+n);
    }
    F void resetTurn(unsigned r){
        roll=int(r&0x7fffffff);rate=100;hurt=highest=lastHit=stop=first=0;
        wave=single=teamHeal=donate=lotusHeal=weakTicked=0;prev=last;before=hp;
        if(id()==2998)dodge=0;
    }
};
F Pet init(int ix){
    Pet p={};p.ix=ix;p.hp=p.maxhp();p.before=p.hp;p.last=p.prev=-1;p.rate=100;
    p.living=1;p.allHp=p.hp;p.all(100);
    if(p.id()==3307)p.shield=p.hp;
    return p;
}
F int priority(Pet& p,int i){
    if(i>=4)return 8;
    Move m=p.move(i);int n=m.pri;
    if(p.id()==3366&&m.type==16)n+=(p.roll&1)?-1:1;
    if(m.id==3818&&(p.mark&2))--n;
    if(p.id()==3305&&p.guard&&m.kind==3)--n;
    n-=p.slowed?1:0;
    return p.bound>0 && n>0?(n+1)/2:n;
}
F bool lead(Pet& a,Pet& b,int i,int j,Field f,int tie,int slower){
    int delta=priority(a,i)-priority(b,j);
    if(delta)return delta>0;
    if(f.id==6&&a.has(10)!=b.has(10))return a.has(10);
    int sa=int(a.info().speed*factor(a.s[4]));
    int sb=int((slower && b.id()!=2378?b.info().neutral:b.info().speed)*factor(b.s[4]));
    return sa!=sb?sa>sb:tie;
}
F void order(Pet& a,Pet& b,int i,int j,bool first){
    a.first=first;b.first=!first;
    if(a.id()==3366&&a.move(i).type==16){if(a.roll&1)a.rate=115;else b.rate=85;}
    if(b.id()==3366&&b.move(j).type==16){if(b.roll&1)b.rate=b.rate*115/100;else a.rate=a.rate*85/100;}
}
F int hit(Pet& p,Pet& t,int n,Field& f,bool power=false,int slot=-1){
    if(!t.hp||n<=0)return 0;
    n=n*p.rate/100;
    if(f.id==6&&p.first&&p.has(10))n=n*13/10;
    if(t.guard)switch(t.id()){
        case 3366:n=n*(100-lo(20,5+5*t.uses))/100;break;
        case 3443:n=lo(n,t.maxhp()*35/100);break;
        case 3250:if(t.stages())n=n*7/10;break;
        case 3305:if(!power)n-=40;break;
        case 2998:if(t.first)n=n*(100-lo(30,5*t.mark))/100;break;
        case 3307:if(t.variant&&!power)n-=hi(40,20+20*t.mark);break;
        case 3109:if(t.mark==1)n=n*(100-lo(80,10+20*(t.poison!=0)+15*p.stages()))/100;
                  else n-=lo(80,70+20*t.stages(-1));break;
        case 3174:if(power)for(int i=0;i<4;i++)n-=2*(p.move(i).pp+t.move(i).pp-t.pp[i]);break;
    }
    if(!power&&t.id()==3087&&t.lotus){t.lotusHeal+=n-n*6/10;n=n*6/10;}
    n=hi(1,n);
    if(t.absorb){t.heal(n,f.id);p.raw(n*3/10);return 0;}
    int shield=t.shield;
    t.raw(n);t.hurt+=n;t.highest=hi(t.highest,n);t.lastHit=n;
    if(shield&&!t.shield&&t.id()==2811&&t.guard)p.add(slot,-2);
    if(t.guard&&t.id()==3250&&t.hp&&t.hp<=200&&t.stages()){t.strip();t.shield=lo(300,t.shield+t.gap()*3/10);}
    if(!t.hp&&t.guard&&t.id()==3229)p.raw(lo(300,t.highest));
    if(power&&t.armor){
        if(p.immune()){p.all(-1);t.all(1,2);}else p.poison=1;
        if(t.reflect)p.raw(n);
    }
    return n;
}
F int attack(Pet& p,Pet& t,int slot,int power,Field& f,bool crit=false,int forceStage=99){
    if(!p.hp||!t.hp)return 0;
    Move m=p.move(slot);bool phys=m.kind==1;int e=m.type;
    if(m.id==3672&&p.variant&&f.id==5)e=16;
    int rel=matchup[(e-1)*21+t.info().type-1]+(t.info().other?matchup[(e-1)*21+t.info().other-1]:0);
    if(t.id()==2179&&t.guard)rel=0;
    if(p.id()==3366&&p.guard&&p.mark==3)rel=hi(0,rel);
    if((p.id()==3307&&p.guard&&t.has(p.variant?18:16))||(t.id()==3307&&t.guard&&!t.variant&&p.has(16)))rel=1;
    if(rel>0&&t.id()==3305&&t.guard)power-=40;
    if(rel<0){
        if(t.id()==3307){t.variant=1;t.mark=lo(3,t.mark+1);t.heal(t.mark,f.id);}
        if(p.id()==3307){p.variant=1;p.mark=lo(3,p.mark+1);p.heal(p.mark,f.id);}
    }
    float mult=rel<0?1.f/(1<<(-rel)):float(1<<rel);
    if((e==16&&f.id==13)||(e==6&&f.id==3))mult*=1.3f;
    if(f.id==16&&t.has(5))mult*=.5f;
    if(f.id==5&&t.has(16))mult*=.7f;
    if(f.id==8&&p.has(8)&&t.poison)mult*=1.3f;
    if(e==10&&(p.id()==3443||p.id()==3229))mult*=1.25f;
    if(e==8&&p.id()==3174)mult*=1.25f;
    if(t.id()==3307&&t.first&&!rel)mult*=.5f;
    if(t.id()==3307&&t.guard&&rel>0)mult*=.75f;
    if(t.id()==2544&&t.guard&&rel>0)mult*=.7f;
    if(t.id()==2542&&t.guard&&(p.has(7)||p.has(12)))mult*=.3f;
    if(p.weak)mult*=(100-p.weakPct)*.01f;
    if(p.buff)mult*=1.3f;
    if(t.buff)mult*=.7f;
    if(crit){mult*=1.5f;if(t.id()==2998&&t.guard)++t.mark;}
    int off=forceStage==99?p.s[phys?0:2]:forceStage;
    int def=t.s[phys?1:3];
    if(p.id()==3305&&p.guard&&p.empty(3))def=lo(def,-1);
    float a=(phys?p.info().atk:p.info().ma)*factor(off),b=(phys?t.info().def:t.info().md)*factor(def);
    int raw=int((.84f*hi(1,power)*a/b+2)*mult*(80+(p.roll%21))*.01f);
    if(t.id()==3307&&rel>0&&t.mark){raw=lo(raw,100);--t.mark;}
    if(p.id()==3307&&rel>0&&p.guard)for(int k=0;k<4;k++)if(!p.pp[k])p.add(k,1);
    return hit(p,t,hi(1,raw),f,true,slot);
}

// Fixed scenario seeds exercise normal hits, misses, ties and random passives.
// Confirmed auto-hit portions are resolved independently of the power segment.
F void activeMove(Pet& p,Pet& t,int i,int j,Field& f,bool stress){
    if(!p.hp||!t.hp||p.stop||i>=4)return;
    Move m=p.move(i),enemy=t.move(j);
    int k=m.id,h=p.maxhp(),u=t.maxhp(),r=p.roll,draw=(r>>4)%4;
    bool first=p.first,miss=t.dodge||(stress&&r%5==0);
    int power=m.power,d=0,n=0,gap=0;
    bool emptyBefore=p.empty()!=0;
    p.slowed=0;p.dodge=0;p.ward=0;
    p.add(i,p.extra?-2:-1);
    if(p.extra&&m.kind!=3)hit(t,p,60,f);
    if(!p.hp)return;
    int priorShield=p.shield;
    if(p.id()==2544)p.shield=lo(h/2,p.shield+h/4);
    if(p.id()==3366){
        if(m.type==16)p.mark|=(r&1)?2:1;
        else if(p.guard){power+=30;p.add(i,-1);}
    }
    if(p.id()==3305){
        if(m.kind==3){p.add(i,-1);p.stars=lo(3,p.stars+1);p.boost(r%7,1);p.drain=1;}
        else if(p.stars==3){
            p.stars=0;p.all(1);
            if(p.stages()){p.strip();for(int l=0;l<4;l++)if(p.move(l).kind==3)p.add(l,1);}
        }
    }
    if(p.id()==3250&&p.bonus&&m.kind!=3){power+=15*p.stored;--p.bonus;}
    if(p.id()==3443&&p.guard&&m.kind!=3&&k!=3991)p.mark=1+r%3;
    bool crit=p.id()==3443&&p.guard&&p.mark==3&&k!=3991;
    bool ignored=false;
    switch(k){
    case 3817:
        p.protect(first?5:8);f.summon(13,p.guard);p.heal(lo(550,200+50*++p.uses),f.id);break;
    case 3819:
        if(!first&&miss)break;
        d=attack(p,t,i,power+lo(110,15*p.stages(-1)+25*t.stages()),f);
        p.heal(lo(300,50*(p.stages(-1)+(p.bound>0)+(p.poison>0))),f.id);p.clean();
        if(!t.control())p.all(1,i);
        p.single+=lo(200,d*(f.id==13?6:4)/10);
        if(first&&enemy.kind==3)t.add(j,-1);
        break;
    case 3818:
        if(!(p.mark&2)&&miss)break;
        t.clearPos();p.heal(120+30*p.stages(-1,true),f.id);
        attack(p,t,i,power,f,!first&&(p.mark&2));hit(p,t,lo(150,50+t.gap()*4/10),f);
        if(p.mark&1){t.all(-1);p.mark=1;}break;
    case 3008:
        if(p.s[0]<3)p.boost(0,1);
        if(!first&&p.hurt){p.boost(1,1);t.reverse=2;}
        gap=t.hp-p.hp;
        if(gap<=0){power+=20+r%16;p.wave+=hi(15,15*(t.living-p.living));}
        else p.heal(gap,f.id);
        attack(p,t,i,power,f);if(gap>0)hit(p,t,lo(120,gap),f);break;
    case 1952:
        n=f.summon(13,6)?50:80;p.boost(5,-1);p.boost(6,-1);
        p.heal(h*n/100,f.id);p.all(1,i);p.guard=4;p.shield=hi(150,p.shield);break;
    case 1955:
        p.ward=1;
        if(t.hp<lo(450,150+50*p.stages(-1,true))){hit(p,t,9999,f);p.boost(0,1);}
        else t.add(t.last,-4);
        for(int l=0;l<7;l++)p.s[l]=hi(0,p.s[l]);break;
    case 1953:
        p.bound=p.poison=0;
        if(!t.control())for(int l=0;l<7;l++)if(t.s[l]>0){t.s[l]=0;p.boost(l,-1);}
        n=p.stages(-1,true);
        if(n>=3){t.add(t.last,-((t.move(t.last).pp+1)/2));p.clean();p.boost(0,1);power+=30*n;}
        else t.all(-2);
        attack(p,t,i,power,f);p.clean();break;
    case 1429:
        n=p.info().atk*6/10+70*hi(0,p.s[0])+55+r%26;
        p.raw(p.hp);hit(p,t,n,f);p.wave+=n*35/100;break;
    case 1761:{
        bool bound=t.bound!=0;
        if(!t.immune())t.bound=4;
        t.all(-2);
        if(!p.variant)t.clearPos(true);
        if(bound)d=hit(p,t,999,f);
        else if(!miss)d=attack(p,t,i,power,f,p.variant!=0);
        if(!p.variant)p.heal(d,f.id);else if(!bound)p.wave+=d*3/10;
        break;}
    case 1762:
        if(!t.control(false))p.all(1,i);
        if(!p.variant){
            if(!t.debuffImmune())for(int l=0;l<7;l++)if(p.s[l]<0)t.boost(l,p.s[l]);
            if(!t.immune()){t.poison=hi(t.poison,p.poison);t.bound=hi(t.bound,p.bound);}
            t.weaken(66,1);
        }else p.boost(2,2);
        p.clean();break;
    case 1763:
        p.heal(3*h/10,f.id);p.teamHeal+=h/5;
        if(first){if(!p.variant)p.absorb=1;else t.reverse=9;}break;
    case 1438:
        if(miss)break;
        for(int l=0;l<4;l++)t.add(l,-(t.move(l).pp/4));
        t.weaken(40,3);break;
    case 3069:case 3070:
        f.summon(k==3069?8:16,5);p.mark=k==3069?1:2;
        if(p.mark==2)p.clean();
        p.guard=5;p.heal(h*6/10,f.id);break;
    case 3071:
        f.summon(16,3);t.all(-lo(3,1+(p.stages(-1)+4)/5));
        for(int l=0;l<7;l++)n=lo(n,p.s[l]);
        attack(p,t,i,power+p.hp/5,f,false,-n);p.clean();p.all(1,i);
        p.teamHeal+=p.info().ma/10;p.heal(p.info().ma/10,f.id);break;
    case 3072:
        if(miss)break;
        if(p.hp<=h/2)p.shield=hi(p.shield,lo(120,p.gap()*3/10));
        if(!t.immune())t.bound=4;
        t.add(t.prev,-2);p.add(0,1);p.wave+=p.info().ma/10;
        if(p.poison||p.bound||p.stages(-1))t.clearPos();
        p.clean();for(int l=0;l<7;l++)n=hi(n,t.s[l]);
        attack(p,t,i,power+p.gap()/5,f,false,n);break;
    case 3276:
        p.protect(6);if(first)t.healCut=1;
        d=attack(p,t,i,power,f);p.heal(lo(first?500:600,(first?200:300)+d),f.id);break;
    case 3277:
        if(!f.summon(13,4))f.summon(8,4);
        p.boost(0,1);if(!t.immune()&&!t.has(8))t.poison=1;
        // Compare summed positive grades with absolute negative grades. Only the forced reset
        // bypasses immunity to negative effects, independently of poison.
        if(t.stages()>t.stages(-1)||!t.debuffImmune())
            for(int l=0;l<7;l++)t.s[l]=0;
        d=attack(p,t,i,power,f);hit(p,t,d,f);break;
    case 3278:
        if(miss)break;
        p.heal(150,f.id);t.control();t.all(-1);
        if(f.env(f.id)){p.teamHeal+=100;p.wave+=100;}else if(f.id)t.add(t.last,-1);
        d=attack(p,t,i,power,f);for(int l=0;l<2;l++)hit(p,t,d,f);break;
    case 3279:
        if(f.turn&1)p.add(p.prev,1);else p.all(1,i);
        d=attack(p,t,i,power,f);for(int l=0;l<3;l++)hit(p,t,d,f);break;
    case 3001:
        f.summon(8,5);p.lotus=5;
        p.heal(u/5,f.id);p.teamHeal+=u/5;
        hit(p,t,15*(p.stages(-1,true)+p.stages(-1)),f);p.clean();break;
    case 3002:
        if(!first&&miss){p.heal(h,f.id);break;}
        if(f.id!=8)f.id=f.left=0;
        if(t.immune()||t.has(8)){if(p.s[2]<3)p.boost(2,1);}else t.poison=1;
        d=attack(p,t,i,power+(first?0:10*p.bench),f);
        if(first)hit(p,t,15*p.bench,f);else p.wave+=3*d/10;break;
    case 1732:
        f.summon(8,6);p.protect(6);p.boost(0,2);
        if(p.armor&&!t.debuffImmune())t.boost(1,-1);break;
    case 1733:
        if(t.immune()||t.has(8)){t.all(-2);p.wave+=p.info().atk*15/100+25*hi(0,p.s[0]);}
        else t.poison=2;
        if(p.armor)t.clearPos();
        attack(p,t,i,power,f);break;
    case 1734:
        p.donate=hi(0,p.benchHp-1);p.heal(p.donate,f.id);
        p.shield=hi(p.shield,p.donate*3/2);p.armor=2;break;
    case 2088:
        if(f.summon(1,6))t.add(t.last,-4);else if(f.id==8)p.teamHeal+=h/5;
        if(!t.control())p.heal(h*3/10,f.id);
        if(p.armor)p.reflect=2;break;
    case 2447:
        if(!f.summon(13,6))f.summon(5,6);
        p.protect(5);p.shield=hi(p.shield,150);
        n=t.id()==3366||t.id()==3307||t.id()==3174||t.id()==2179||t.id()==3305||t.id()==3229||t.id()==3443||t.id()==2544;
        p.heal(h*(n?70:35)/100,f.id);break;
    case 2448:
        if(p.info().ma*factor(p.s[2])<t.info().ma*factor(t.s[2]))power+=(p.info().def+p.info().md)/10;
        if(!miss)attack(p,t,i,power,f);
        hit(p,t,hi(60,15*(p.living+t.living)),f);
        if(t.hunt==1)p.boost(3,1);
        if(t.hunt==2&&p.hp<h*3/10)p.dodge=1;break;
    case 1992:
        ++t.hunt;n=u*t.hunt/10;hit(p,t,n,f);p.heal(n,f.id);
        for(int l=0;l<4;l++)t.add(l,-((t.move(l).pp*t.hunt+9)/10));
        if(t.hunt>=3){p.all(1);t.hunt=0;}attack(p,t,i,power,f);break;
    case 1994:
        if(!miss){if(!t.control())p.boost(2,1);p.wave+=int(.15f*p.info().ma*factor(p.s[2]));}break;
    case 1460:f.summon(5,10);p.protect(4);p.heal(h/2,f.id);break;
    case 1458:
        if(!t.immune()&&t.id()!=3307)t.poison=3;
        if(t.hp*10<u*3)hit(p,t,9999,f);else attack(p,t,i,power,f);break;
    case 1459:
        t.all(-2);hit(p,t,t.empty()+75*t.stages(),f);
        if(!t.stages())t.all(-1);t.clearPos();break;
    case 1442:case 1310:
        hit(p,t,lo(500,p.gap()*3/2+(k==1310?60:50)*((p.poison>0)+(p.bound>0)+p.stages(-1,true))+10),f);
        p.clean();break;
    case 2324:
        if(p.lost*10>3*p.allHp)p.shield=hi(p.shield,300);
        p.protect(5);p.teamHeal+=h*(p.living<=4&&p.allHp>h?2:1)/5;
        p.heal(p.living<=4&&p.allHp>h?h:h/5,f.id);break;
    case 2325:
        if(!miss){
            if(!t.control()){t.all(-1);p.add(0,2);}
            attack(p,t,i,power+(first?30:0),f);
        }
        if(first)hit(p,t,100+10*(p.stages(1,true)+p.stages(-1,true)),f);
        else if(p.hurt)hit(p,t,p.lastHit*6/10,f);else t.add(j,-3);break;
    case 2326:
        if(!miss)p.add(0,2);
        if(t.stages())t.clearPos(true);else p.boost(0,1);
        if(!miss)attack(p,t,i,power,f);p.follow=k;p.count=1;break;
    case 2026:
        p.buff=2;crit=p.hp<t.hp;
        if(!crit){n=lo(300,(p.info().atk+p.hp-t.hp)*3/10);hit(p,t,n,f);p.wave+=n*3/10;}
        if(!miss)attack(p,t,i,power,f,crit);break;
    case 3669:f.summon(p.variant?5:22,6);p.protect(6);p.heal(h/2,f.id);break;
    case 3670:
        if(miss)break;
        p.follow=k;p.count=3;p.stored=j;
        n=lo(200,p.gap()/4+20*p.mark);p.heal(n,f.id);hit(p,t,n,f);break;
    case 3671:
        if(!p.variant&&miss)break;
        if(p.variant){f.summon(13,3);t.slowed=1;}
        power+=20*p.mark;
        if(f.id==22){p.variant=1;p.mark=lo(3,p.mark+1);}
        if(p.mark&&p.s[2]<2)p.boost(2,1);
        d=attack(p,t,i,power,f);ignored=!t.control();t.add(j,-3-(f.id==22&&ignored));
        if(p.mark&&t.has(18)){n=lo(120,u*15/100);hit(p,t,n,f);p.heal(n,f.id);}
        if(p.mark>=2)hit(p,t,lo(150,d/2),f);break;
    case 3672:
        if(p.variant&&miss)break;
        if(f.id&&f.id!=13&&!f.env(f.id))f.summon(22,3);
        if(!p.variant&&f.id==5){f.id=f.left=0;p.boost(2,1);}
        if(!t.immune()&&t.id()!=3307)t.poison=3;
        t.all(!p.variant&&t.has(16)?-2:-1);
        if(!p.variant&&t.has(16))p.boost(2,1);
        attack(p,t,i,power-20*p.mark,f);break;
    case 2829:p.protect(6);break;
    case 2830:
        if(!t.control(false)){if(p.s[0]<3)p.boost(0,1);p.mark+=2;}
        p.follow=k;p.count=2;hit(p,t,lo(140,20*(p.wing+p.mark)),f);break;
    case 2831:
        if(miss&&p.mark<3)break;
        if(!f.summon(6,5))for(int l=0;l<4;l++)if(l!=1&&!p.pp[l])p.add(l,lo(3,(p.mark+1)/2));
        crit=p.mark>=10;
        if(crit)p.mark-=3;else hit(p,t,p.mark*10,f);
        if(p.hurt){t.all(-1);p.heal(150,f.id);}else p.shield=hi(150,p.shield);
        attack(p,t,i,power,f,crit);break;
    case 2828:
        if(f.id&&!f.env(f.id))p.boost(0,1);
        attack(p,t,i,power+hi(0,30*(7-t.types)),f,f.env(f.id));break;
    case 3653:
        f.summon(6,6);p.protect(6);p.shield=lo(600,p.shield+p.hp/2+150);
        d=attack(p,t,i,power,f);break;
    case 3654:
        if(miss&&!p.empty(3))break;
        p.wave+=clampN(h/5-t.gap(),0,80);t.heal(h/5,f.id);
        if(p.stages())t.add(t.last,-lo(4,1+p.stages(1,true)));
        if(r%100<45)hit(p,t,lo(300,t.hp/5+50*t.stages(-1,true)),f);
        else if(r%100<90){for(int l=0;l<7;l++)p.boost(l,1);}
        else{p.reverse=t.reverse=2;t.heal(50,f.id);}break;
    case 3655:
        if(miss)break;
        if(!p.hurt&&f.env(f.id))f.id=f.left=0;
        if(p.shield)hit(p,t,lo(120,t.gap()*3/10),f);else t.control();
        if(p.stored==t.id()){t.all(-1);if(p.s[2]<2)p.boost(2,1);p.follow=k;p.count=1;}
        else {t.all(-2);for(int l=0;l<4;l++)if(p.move(l).kind==3&&!p.pp[l])p.add(l,1);}
        p.stored=t.id();d=attack(p,t,i,power+lo(80,p.gap()/5),f);break;
    case 1457:
        n=0;if(!t.has(6)&&t.control())++n;
        if(!t.immune()&&!t.has(8)){t.poison=1;++n;}
        if(n<2&&!t.debuffImmune()){t.boost(3,-1);++n;}
        if(n<2){hit(p,t,125,f);++n;}
        if(n<2){if(t.bench)t.expel=1;else p.dodge=1;}break;
    case 3463:
        f.summon(6,5);p.protect(5);p.heal(150+p.gap()*4/10,f.id);
        p.boost(0,1);p.boost(1,1);p.boost(4,1);break;
    case 3464:
        p.follow=k;p.count=2;p.stored=0;p.stolen=0;
        if(miss)break;
        t.control();p.stored=p.stages(1,true)+p.stages(-1,true);p.bonus=2;
        for(int l=0;l<7;l++){p.stolen|=absN(p.s[l])<<(3*l);p.s[l]=0;}
        attack(p,t,i,power,f);break;
    case 3465:
        t.all(-1);
        for(int l=2;l<7;l++)if(l!=4&&p.s[l]>0){++n;p.s[l]=0;}
        if(n){p.wave+=40+30*n;hit(p,t,40+30*n,f);}
        attack(p,t,i,power,f);
        if(!p.stages()){t.all(-1);hit(p,t,u/5,f);p.heal(u/5,f.id);p.boost(0,1);}
        else t.extra=3;break;
    case 3466:
        ignored=!f.summon(13,4);p.all(1,i);
        for(int l=0;l<7;l++){n=(l+r%7)%7;if(p.s[n]<=0){p.boost(n,1);break;}}
        t.healCut=5;
        if(ignored)for(int l=0;l<7;l++)if(t.s[l]>0){p.boost(l,1+emptyBefore);t.boost(l,-1-emptyBefore);}
        attack(p,t,i,power,f);break;
    case 3991:
        f.summon(6,6);p.protect(6);p.heal(h/2,f.id);
        attack(p,t,i,power+lo(40,4*enemy.pp),f);break;
    case 3992:
        if(miss)break;
        p.boost(4,1);
        for(int l=0;l<4;l++)n+=(p.move(l).power>0)-(t.move(l).power>0);
        if(n>=0)hit(p,t,100,f);
        if(!t.control(false))t.add(t.last,-2);
        d=attack(p,t,i,power+(p.mark==1?20:p.mark==2?50:p.mark?80:0),f,crit);break;
    case 512:
        p.boost(2,2);attack(p,t,i,power,f,crit);break;
    case 3022:
        if(f.id==6)p.all(1,i);
        if(p.hp<=t.hp)hit(p,t,80,f);
        if(t.hp>t.before){p.heal(t.hp-t.before,f.id);p.boost(0,-1);if(!t.debuffImmune())t.boost(t.info().atk>t.info().ma?0:2,-1);}
        else{t.add(j,-1);p.wave+=30;}
        d=attack(p,t,i,power+lo(100,absN(p.info().speed-t.info().speed)*(1+r%3)),f,crit);break;
    case 3411:p.protect(5);p.heal(p.gap()/2,f.id);break;
    case 3412:
        if(miss)break;
        f.summon(3,3);
        if(!t.has(6)&&t.control()){
            for(int l=1;l<4;l++)if(t.move(l).pri>t.move(n).pri)n=l;
            t.add(n,-3);p.all(1);
        }else{
            t.add(t.last,-1);
            if(p.empty())for(int l=0;l<4;l++)t.add(l,-((t.move(l).pp+9)/10));
        }
        p.all(1,i);
        if(p.mark>=3){p.mark-=3;d=attack(p,t,i,power+3*(20+r%6),f);hit(p,t,lo(180,d*6/10),f);}
        else attack(p,t,i,power,f);break;
    case 3413:
        f.summon(6,3);if(p.s[2]<3)p.boost(2,1);
        if(first)p.teamHeal+=lo(150,50*p.mark);else p.wave+=clampN(p.hurt/2,50,150);
        p.follow=k;p.count=2;p.stored=-p.hurt;attack(p,t,i,power,f);break;
    case 1033:
        p.boost(2,1);p.boost(4,1);
        if(!miss)attack(p,t,i,power,f);break;
    case 614:
        if(!miss&&!t.has(6)){hit(p,t,u*(16+r%10)/100,f);p.follow=k;p.count=5;}break;
    case 2022:
        f.summon(6,6);p.protect(4);p.heal(hi(h/5,h*6/10-priorShield),f.id);break;
    case 2024:
        t.clearPos();t.all(p.poison||p.bound||p.stages(-1)||p.empty()?-2:-1);
        p.clean();if(f.id&&!f.env(f.id))p.guard=hi(2,p.guard);if(!p.hurt)p.all(1,i);break;
    case 2023:
        power+=30*(p.stages(1,true)+p.stages(-1,true));
        if(first||!miss){t.control();if(first)t.reverse=1;}
        for(int l=0;l<7;l++)if(t.s[l]){p.boost(l,1);t.s[l]=0;++n;}
        if(!n)p.boost(0,1);
        if(first||!miss)attack(p,t,i,power,f);break;
    case 1355:t.add(t.last,-10);break;
    }
    if(p.id()==3305&&m.kind!=3&&d){
        if(p.guard&&!p.empty(3))hit(p,t,lo(120,t.gap()*3/10),f);
        if(p.drain){p.heal(lo(150,3*d/10),f.id);p.drain=0;}
    }
    if(p.id()==3443&&p.guard&&m.kind!=3&&k!=3991){
        if(p.mark==1){p.boost(5,1);p.heal(lo(180,d),f.id);p.all(1,i);}
        if(p.mark==2){p.boost(6,1);p.wave+=100;hit(p,t,100,f);}
        if(p.mark==3){p.boost(4,1);t.all(-2);}
    }
    if(p.id()==3366){
        if(m.type==17){p.add(draw,1);if(draw==i||draw==1)for(int z=0;z<2+r%3;z++)p.boost(((r>>7)%7+z)%7,-1);}
        if(p.empty()>=2&&p.lock<2){p.all(1);++p.lock;p.expel=t.expel=1;}
    }
    if(p.id()==2542&&i&&p.pp[0]==0&&++p.charge==3){p.add(0,1);p.charge=0;}
    if(f.id==13&&p.has(16)){
        if(k==1429&&!p.hp&&!p.reverse)p.hp=80;else p.heal(80,f.id);
    }
    if(f.id==22&&!p.has(18))for(int l=0;l<7;l++)p.s[l]=0;
    p.last=i;
}
F void act(Pet& p,Pet& t,int i,int j,Field& f,bool stress){
    if(!p.hp||!t.hp||p.stop||i>=4)return;
    t.tickWeak();
    if(p.lotus&&p.move(i).id!=3001){
        p.heal(t.maxhp()/5,f.id);p.teamHeal+=t.maxhp()/5;
        hit(p,t,15*(p.stages(-1,true)+p.stages(-1)),f);p.clean();
    }
    if(p.count&&p.move(i).id!=p.follow){
        --p.count;
        switch(p.follow){
        case 3464:
            if(!t.dodge&&(!stress||p.roll%5)){
                int threshold=50+20*p.stored;
                if(t.hp<threshold){hit(p,t,999,f);p.all(2);}
                else hit(p,t,lo(120,threshold),f);
                if(!p.count)for(int l=0;l<7;l++)p.boost(l,(p.stolen>>(3*l))&7);
            }break;
        case 3670:
            if(j==p.stored){t.heal(40+t.maxhp()*3/10,f.id);t.all(-2);f.summon(5,6);p.all(2,1);p.count=0;}
            else{p.boost(2,1);hit(p,t,lo(150,40+20*(p.dl+t.dl+p.has(16)+t.has(16))+15*t.fallen),f);}
            break;
        case 2830:hit(p,t,lo(140,20*(p.wing+p.mark)),f);if(!p.count)p.all(1,1);break;
        case 614:if(!t.has(6))hit(p,t,t.maxhp()*(16+p.roll%10)/100,f);break;
        case 3655:if(!t.dodge)attack(p,t,2,120,f);break;
        case 3413:
            if(p.first)p.teamHeal+=lo(150,50*p.mark);else p.wave+=clampN(p.hurt/2,50,150);
            if(p.mark>=2)p.mark=lo(20,p.mark+1);
            attack(p,t,2,p.move(2).power+lo(60,(p.stored+p.hurt)/4),f);
            p.stored=-p.hurt;break;
        case 2326:
            if(!t.dodge){p.add(0,2);attack(p,t,2,120,f,f.id!=0);}
            if(!f.id)hit(p,t,p.info().atk*3/10,f);break;
        }
    }
    activeMove(p,t,i,j,f,stress);
    if(p.guard&&p.id()==2998){
        p.mark++;p.heal(t.flightHp/20,f.id);if(p.first)p.dodge=1;else t.add(j,-1);
    }
    if(p.guard&&p.id()==3229){
        p.mark=lo(20,p.mark+1);p.heal(lo(150,p.mark*30),f.id);if(p.mark>=4)t.all(-1);
    }
}
F void finish(Pet& p,Field f){
    if(p.follow==3413&&p.count)p.stored+=p.hurt;
    if(p.poison)p.raw(lo(p.id()==3109&&p.guard?hi(p.hp-1,0):p.hp,p.maxhp()/(p.poison==1?8:6)));
    if(p.has(5)&&f.id==16)p.heal(60,f.id);
    p.guard=dec(p.guard);p.extra=dec(p.extra);p.lotus=dec(p.lotus);
    p.tickWeak(); // no extension when the source's switch was blocked
    p.healCut=dec(p.healCut);p.bound=dec(p.bound);p.buff=dec(p.buff);
    p.absorb=0;p.reverse=p.reverse==9?0:dec(p.reverse);p.reflect=dec(p.reflect);
    if(p.armor&&!--p.armor)p.shield=0;
    if(p.id()==2542&&p.guard&&p.hp)p.shield=hi(p.shield,150);
}
F int utility(const Pet& p){
    if(!p.hp)return -700;
    int stock=0;for(int k=0;k<4;k++)stock+=lo(4,p.pp[k])*(k?5:10);
    return p.hp+lo(p.shield,500)*7/10+lo(p.guard,3)*24+stock
        // 99 marks weakness until switch. Score its near-term impact only.
        +14*(p.stages()-p.stages(-1))+18*p.count-18*p.extra-35*p.reverse-30*p.bound-22*lo(3,p.weak)
        +lo(80,10*p.mark)-30*p.hunt;
}
struct Duel{Pet a,b;Field f;int splash;};
F int value(const Duel& s){
    if(!s.a.hp||!s.b.hp)return s.a.hp?5000-s.f.turn:(!s.b.hp?0:-5000+s.f.turn);
    return clampN(utility(s.a)-utility(s.b)+s.splash,-3500,3500);
}
F void step(Duel& s,int i,int j,int seed){
    Pet& a=s.a;Pet& b=s.b;
    unsigned r=mix(911u*s.f.turn+seed);
    a.resetTurn(r);b.resetTurn(mix(r));
    // Paired scenarios sample complementary turn-by-turn tie breaks.
    int tie=(a.id()==2378||b.id()==2378)
        ? int((mix(7919u*s.f.turn+(seed>>1))^seed)&1) : (seed&1);
    bool first=lead(a,b,i,j,s.f,tie,seed&2);
    order(a,b,i,j,first);
    if(first){act(a,b,i,j,s.f,seed&4);act(b,a,j,i,s.f,seed&4);}
    else{act(b,a,j,i,s.f,seed&4);act(a,b,i,j,s.f,seed&4);}
    finish(a,s.f);finish(b,s.f);s.f.end();
}
// Use the same table on host and device. An illegal script stores the first
// invalid ply, so reduction can distinguish PP denial from a lost exchange.
F int leaf(int a,int b,int seed,int code,int depth){
    Duel s={init(a),init(b),{0,0,1},0};
    for(int turn=0;turn<depth;turn++){
        int actions=(code>>(4*(depth-1-turn)))&15;
        int i=actions/4,j=actions%4;
        if(!s.a.pp[i]||!s.b.pp[j])return 10000+turn;
        step(s,i,j,seed);
        if(!s.a.hp||!s.b.hp||!s.a.ready()||!s.b.ready()||s.a.expel||s.b.expel)break;
    }
    return value(s);
}
#ifdef __CUDACC__
extern "C" __global__ void search(short* out,int a,int b,int seed,int depth,int start){
    int code=blockIdx.x*blockDim.x+threadIdx.x;
    out[code]=(short)leaf(a,b,seed,start+code,depth);
}
#endif
