// From the repository root: prepare.py, build.cmd entries, artifacts/League/entries.exe
#include <array>
#include <cassert>
#include <fstream>
#include <sstream>
#include <iostream>
#include <algorithm>
#define ENTRY_STUDY
#include "battle.h"

namespace {
constexpr int roster[]={8,0,4,6,14,15,7,13,1,16};
constexpr int samples=12;
void equip(int gear){
    for(int side=0;side<2;++side)for(int ix:roster){
        auto& x=spec[ix+18*side];x=base::spec[ix];
        if(x.id==3229){
            x.hp=618;x.atk=171;x.def=367;x.ma=520;x.md=299;x.speed=401;
            x.m[3]={1033,8,10,6,2,90};
        }else{
            x.hp+=120;(x.atk>x.ma?x.atk:x.ma)+=90;
            ((gear>>side)&1?x.md:x.def)+=90;
        }
    }
}
Pet fresh(int ix){
    Pet p=init(ix);
    p.living=4;p.fallen=2;p.bench=3;p.allHp=p.hp*6;p.lost=p.hp*2;
    return p;
}
// Rival has already spent a real turn. Second snapshot uses an alternative
// opener, or a follow-up after guard. Do not carry effects targeting the old pet.
Duel start(int ix,int iy,int mode){
    Duel s={fresh(ix),fresh(iy+18),{0,0,1},0};
    auto& p=s.b;
    auto play=[&](int slot){
        Pet dummy=fresh(6);
        p.resetTurn(24);dummy.resetTurn(30);
        order(p,dummy,slot,4,true);
        act(p,dummy,slot,4,s.f,false);
        finish(p,s.f);s.f.end();
    };
    if(mode!=1)play(0);
    else switch(p.id()){
        case 3229:play(2);break;                  // storm
        case 3109:play(1);break;                  // fragrant
        case 2378:play(1);break;                  // bind on former target
        case 3366:play(0);play(3);break;           // attack boost
        case 3307:play(0);play(2);break;           // fallen
        case 3250:play(0);play(1);break;           // beast follow-up
        case 3305:play(0);play(2);p.stored=-1;break;
        case 3443:play(0);play(1);break;
        case 3174:play(0);play(1);break;
        case 2744:play(0);play(2);break;
    }
    // Worn guard, shield already broken. A sensitivity test, not a new opener.
    if(mode==2){p.hp=p.hp*3/5;p.shield=0;p.guard=lo(1,p.guard);s.f.left=lo(1,s.f.left);}
    return s;
}
bool done(const Duel& s){
    return !s.a.hp||!s.b.hp||s.a.expel||s.b.expel||!s.a.ready()||!s.b.ready();
}
int strength(const Pet& p){
    int pp=0;for(int i=0;i<4;++i)pp+=30*p.pp[i]/p.move(i).pp;
    return (1000*p.hp+400*p.shield)/p.maxhp()+pp+20*lo(3,p.guard)
        +25*(p.stages()-p.stages(-1))+40*p.count-45*p.bound-40*p.extra-45*p.reverse-35*p.weak;
}
int score(const Duel& s){
    if(!s.a.hp||!s.b.hp)return s.a.hp?2000:(s.b.hp?-2000:0);
    if(s.a.expel||s.b.expel)return 0;
    return strength(s.a)-strength(s.b);
}
bool before(Duel& s,int i,int j,int seed,bool forced=false){
    unsigned r=mix(4597u*s.f.turn+173u*(seed/2)+319);
    s.a.resetTurn(mix(r+(seed&1)));s.b.resetTurn(mix(r+1-(seed&1)));
    bool first=!forced&&lead(s.a,s.b,i,j,s.f,(mix(r+2)^seed)&1,0);
    order(s.a,s.b,i,j,first);
    return first;
}
void end(Duel& s){
    finish(s.a,s.f);finish(s.b,s.f);s.f.end();
}
void turn(Duel& s,int i,int j,int seed,bool forced){
    bool first=before(s,i,j,seed,forced);
    bool stress=seed%4>=2;
    if(first){act(s.a,s.b,i,j,s.f,stress);act(s.b,s.a,j,i,s.f,stress);}
    else{act(s.b,s.a,j,i,s.f,stress);act(s.a,s.b,i,j,s.f,stress);}
    end(s);
}
// The player chooses before seeing either the rival's move or the new rolls.
// Re-evaluate after observing the previous turn, never re-use its random draw.
struct Result {int value=-10000,i=-1,j=-1;};
Result search(const Duel& root,int depth,bool forced){
    if(!depth||done(root))return {score(root)};
    Result best;
    int n=depth>=2?samples:6;
    for(int i=0;i<4;++i)if(root.a.pp[i]){
        Result worst{10000,i,-1};
        for(int j=0;j<4;++j)if(root.b.pp[j]){
            int v=0;
            for(int k=0;k<n;k++){
                Duel s=root;
                turn(s,i,j,k,forced);
                v+=search(s,depth-1,false).value;
            }
            if(v/n<worst.value)worst={v/n,i,j};
            if(worst.value<=best.value)break;
        }
        if(worst.value>best.value)best=worst;
    }
    return best;
}
// Resolve the 8-priority switch on either side. A faster control/bind/KO
// prevents departure. A slower hit applies to the replacement with no guard.
bool swapIn(Duel& s,Pet incoming,int j,int seed){
    if(s.a.bound)return false;
    bool early=before(s,4,j,seed);
    if(early){incoming.resetTurn(s.a.roll);incoming.first=1;incoming.rate=s.a.rate;s.a=incoming;}
    act(s.b,s.a,j,4,s.f,seed%4>=2);
    bool legal=s.a.hp&&!s.a.expel&&!s.b.expel&&(early||(!s.a.stop&&!s.a.bound));
    if(!early&&legal)s.a=incoming;
    if(legal){s.b.extra=s.b.healCut=s.b.reverse=0;if(s.b.follow==3670)s.b.count=0;}
    end(s);
    return legal&&s.a.hp;
}
struct Probe {
    int total=0,blocked=0,cost=0,low=10000;
    void run(const Duel& root,bool protectedOld){
        for(int ix:roster)if(ix!=root.a.ix)
        for(int j=0;j<4;j++)if(root.b.pp[j])
        for(int k=0;k<samples;k++){
            Duel s=root;
            s.a=fresh(ix);s.a.hp=s.a.hp*7/10;s.a.shield=0;
            s.a.guard=protectedOld?2:0;
            if(s.a.guard&&s.a.id()==3109)s.a.mark=2;
            ++total;
            if(!swapIn(s,root.a,j,k)){++blocked;continue;}
            cost=hi(cost,strength(root.a)-strength(s.a));
            // One extra exchange after paying for the switch, with the actual
            // new target, field duration and remaining follow-ups.
            low=lo(low,search(s,1,false).value);
        }
    }
};
void retreat(std::ostringstream& row,const Duel& s,int i,bool forced){
    int blocked=0,landed=0;
    for(int ix:roster)if(ix+18!=s.b.ix)for(int k=0;k<samples;k++){
        Duel t={s.b,s.a,s.f,0};
        Pet next=fresh(ix+18);
        if(forced){
            t.a=next;before(t,4,i,k);t.a.first=1;t.b.first=0;
            act(t.b,t.a,i,4,t.f,k%4>=2);end(t);
        }else swapIn(t,next,i,k);
        if(t.a.ix==s.b.ix)++blocked;
        else if(strength(t.a)<strength(next))++landed;
    }
    row<<','<<blocked<<','<<landed;
}
void check(){
    equip(1);
    Duel s=start(16,16,0);
    assert(s.a.info().md==299&&s.a.move(3).id==1033);
    s.a.resetTurn(0);act(s.a,s.b,3,0,s.f,true);
    assert(s.a.s[2]==1&&s.a.s[4]==1&&s.b.hp==618);
    s=start(4,7,0);
    assert(!swapIn(s,fresh(8),1,0)&&s.a.bound);
    s=start(4,7,0);s.a.guard=2;
    assert(swapIn(s,fresh(8),1,0)&&s.a.hp==s.a.maxhp()&&!s.a.guard);
    s=start(4,0,0);s.b.mark=2;
    assert(swapIn(s,fresh(8),2,0)&&s.a.gap()>0);
    s=start(4,16,1);
    assert(s.b.count==2&&s.b.s[2]==1&&!before(s,0,3,0,true));
    assert(before(s,0,3,0)&&s.a.shield==0);
    turn(s,0,3,0,false);assert(s.b.count==1&&s.b.s[2]==2);
}
}
int main(int argc,char**){
    check();
    bool deep=argc>1;
    std::array<std::string,1200> rows;
    #pragma omp parallel for schedule(dynamic)
    for(int task=0;task<int(rows.size());task++){
        int gear=task%4,mode=task/4%3;
        equip(gear);
        Duel s=start(roster[task/12%10],roster[task/120],mode);
        std::ostringstream row;
        row<<s.a.id()<<','<<s.b.id()<<','<<gear<<','<<mode;
        for(int forced:{0,1}){
            auto r=search(s,deep?3:2,forced);
            row<<','<<r.value<<','<<s.a.move(r.i).id<<','<<s.b.move(r.j).id;
            retreat(row,s,r.i,forced);
            int follow[4]={},lost=0;
            for(int k=0;k<samples;k++){
                Duel t=s;turn(t,r.i,r.j,k,forced);
                if(!t.a.hp||t.a.stop||t.a.expel)++lost;
                if(!done(t))++follow[search(t,deep?2:1,false).i];
            }
            int best=int(std::max_element(follow,follow+4)-follow);
            row<<','<<(follow[best]?s.a.move(best).id:0)<<','<<lost;
        }
        Duel repeat=s;
        if(s.a.id()==3307){repeat.a.shield=0;repeat.a.variant=1;repeat.a.mark=1;}
        row<<','<<(s.a.id()==3307?search(repeat,deep?3:2,false).value:0);
        for(bool guard:{false,true}){
            Probe p;p.run(s,guard);
            row<<','<<p.blocked<<','<<p.total<<','<<p.cost<<','<<p.low;
        }
        rows[task]=row.str();
    }
    std::ofstream out(deep?"artifacts/League/entries3.csv":"artifacts/League/entries.csv");
    out<<"mine,rival,gear,state,score,move,reply,catch,landed,follow,lost,late,lateMove,lateReply,lateCatch,lateLanded,lateFollow,lateLost,repeat,"
        "blocked,total,cost,next,guardBlocked,guardTotal,guardCost,guardNext\n";
    for(auto& row:rows)out<<row<<'\n';
    std::cout<<rows.size()<<" contexts, switch and replacement checks passed\n";
    return !out;
}
