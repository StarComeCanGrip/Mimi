// Exact move-tree matchup study for two equipped specimens.
#define ENTRY_STUDY
#include "battle.h"
#include <algorithm>
#include <climits>
#include <iostream>
#include <stdexcept>
#include <string>
using namespace std;

struct State { Pet train, leopard; Field field; int round; };
static constexpr int Depth = 4;
static constexpr int Win = 100000;
static long long nodes;

static State initial() {
    copy_n(base::spec, 18, spec);
    // Defense-gear panels copied from the Dec 29 equipped roster fixture.
    spec[18] = base::spec[0];
    spec[18].hp=723; spec[18].atk=470; spec[18].def=314;
    spec[18].ma=211; spec[18].md=261; spec[18].speed=247;
    spec[26] = base::spec[8];
    spec[26].hp=678; spec[26].atk=489; spec[26].def=327;
    spec[26].ma=158; spec[26].md=294; spec[26].speed=394;
    State s{init(18),init(26),Field{0,0,1},1};
    if(s.train.id()!=3366||s.leopard.id()!=3174) throw runtime_error("pair fixture species changed");
    return s;
}

static State resolve(State s,int a,int b,unsigned seed) {
    auto& p=s.train; auto& q=s.leopard; auto& f=s.field;
    unsigned r=mix(seed + 7919u*s.round);
    p.resetTurn(r); q.resetTurn(mix(r));
    bool first=lead(p,q,a,b,f,(r>>5)&1,0);
    order(p,q,a,b,first);
    if(first){act(p,q,a,b,f,false);act(q,p,b,a,f,false);}
    else {act(q,p,b,a,f,false);act(p,q,a,b,f,false);}
    if(!p.hp&&q.weak)q.weak=99;
    if(!q.hp&&p.weak)p.weak=99;
    finish(p,f); finish(q,f); f.end(); ++s.round;
    return s;
}

static int terminal(const State& s,int depth) {
    if(!s.train.hp&&s.leopard.hp)return -Win-depth;
    if(!s.leopard.hp&&s.train.hp)return Win+depth;
    if(!s.train.hp&&!s.leopard.hp)return 0;
    return depth==0?utility(s.train)-utility(s.leopard):INT_MIN;
}

// Conservative perfect-read limits. One side chooses, then the opponent gets
// its worst legal response. A forced KO in this stricter tree survives hidden
// simultaneous selection as well.
static int trainFirst(const State& s,int depth) {
    ++nodes; int done=terminal(s,depth); if(done!=INT_MIN)return done;
    int best=INT_MIN;
    for(int a=0;a<4;++a)if(s.train.pp[a]) {
        int worst=INT_MAX;
        for(int b=0;b<4;++b)if(s.leopard.pp[b])
            worst=min(worst,trainFirst(resolve(s,a,b,0x33663174u),depth-1));
        if(worst!=INT_MAX)best=max(best,worst);
    }
    return best==INT_MIN?utility(s.train)-utility(s.leopard):best;
}
static int leopardFirst(const State& s,int depth) {
    ++nodes; int best=INT_MAX;
    int done=terminal(s,depth); if(done!=INT_MIN)return done;
    for(int b=0;b<4;++b)if(s.leopard.pp[b]) {
        int response=INT_MIN;
        for(int a=0;a<4;++a)if(s.train.pp[a])
            response=max(response,leopardFirst(resolve(s,a,b,0x31743366u),depth-1));
        if(response!=INT_MIN)best=min(best,response);
    }
    return best==INT_MAX?utility(s.train)-utility(s.leopard):best;
}
static string label(const Pet& p,int slot) { return to_string(p.move(slot).id); }
static void line(const string& title,State s) {
    nodes=0;
    int tr=trainFirst(s,Depth), le=leopardFirst(s,Depth);
    cout<<title<<"  深度"<<Depth<<"轮，恶灵择先最坏回应="<<tr
        <<"，豹子择先最坏回应="<<le<<"，节点="<<nodes<<"。";
    if(tr>=Win-Depth) cout<<"恶灵有强制击倒线。";
    else if(le<=-Win+Depth) cout<<"豹子有强制击倒线。";
    else cout<<"本深度未证明任何一方强制击倒。";
    cout<<" 血/PP 恶灵"<<s.train.hp<<"/";
    for(int k=0;k<4;k++)cout<<(k?",":"")<<int(s.train.pp[k]);
    cout<<" 豹"<<s.leopard.hp<<"/";
    for(int k=0;k<4;k++)cout<<(k?",":"")<<int(s.leopard.pp[k]);
    cout<<" 防回合 恶灵"<<s.train.guard<<" 豹"<<s.leopard.guard<<"\n";
}
int main() try {
    auto base=initial();
    cout<<"恶灵总长对凝魂恶豹 1v1 全招树；双方采用同一组防御装备实战面板，技能满PP，初始无天气。"
        <<"逐回合结算同速先后、出招、PP、自耗、护盾、强化和血脉，普通威力招按确认命中规则。\n";
    for(int a=0;a<4;++a) line("豹先孤爪；恶灵首回合"+label(base.train,a),resolve(base,a,0,0x51u));
    for(int b=0;b<4;++b) line("恶灵先囚界；豹子首回合"+label(base.leopard,b),resolve(base,0,b,0x62u));
    line("双方同回合孤爪/囚界",resolve(base,0,0,0x73u));
    return 0;
} catch(const exception& e) { cerr<<e.what()<<'\n'; return 1; }

