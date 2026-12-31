// Host six-on-six rollouts. No game client or model calls.
#include <array>
#include <vector>
#include <algorithm>
#include <fstream>
#include <iostream>
#include <numeric>
#include <stdexcept>
#include <random>
#include <sstream>
#include <set>
#include <string>
#include <omp.h>
#include "battle.h"
using namespace std;
using Team=array<int,6>;
vector<Team> pool;
int opening[36][36],adv[36][36];
string out="artifacts/League/";
struct Side{
    Pet p[6];int front,age,lot[6];
    Pet& active(){return p[front];}
    int count(){int n=0;for(auto& a:p)n+=a.hp>0;return n;}
    int benchTarget(bool highest=true){
        int best=-1;
        for(int k=0;k<6;k++)if(k!=front&&p[k].hp&&
          (best<0||(highest?p[k].hp>p[best].hp:p[k].hp<p[best].hp)))best=k;
        return best;
    }
    void refresh(){
        Pet& a=active();
        a.living=count();a.bench=a.living-(a.hp!=0);
        a.wing=a.types=a.lost=a.benchHp=a.allHp=a.dl=a.flightHp=0;
        a.fallen=6-a.living;
        unsigned attrs=0;
        for(int k=0;k<6;k++){
            auto& x=p[k];a.allHp+=x.maxhp();a.lost+=x.gap();
            if(k==front||!x.hp)continue;
            a.benchHp=max(a.benchHp,x.hp);a.wing+=x.has(10)||x.has(18);
            a.flightHp+=x.maxhp()*(1+(x.has(10)||x.has(18)));
            a.dl+=x.has(16)||x.has(18);
            attrs|=1u<<x.info().type;
            if(x.info().other)attrs|=1u<<x.info().other;
        }
        while(attrs){attrs&=attrs-1;++a.types;}
    }
    int bestBench(int target){
        int best=-1,v=-9999;
        for(int k=0;k<6;k++)if(k!=front&&p[k].hp){
            Pet& x=p[k];
            int w=adv[x.ix][target]+x.hp/2+x.shield/3+(x.ready()?0:-1800);
            if(w>v){best=k;v=w;}
        }
        return best;
    }
    void enter(int k,Side& enemy,bool voluntary=true){
        auto& x=active();
        x.weak=x.weakPct=0;x.rate=100;
        if((voluntary||!x.hp)&&enemy.active().weak)enemy.active().weak=99;
        x.guard=x.ward=x.hunt=x.extra=x.armor=x.lotus=x.buff=x.slowed=x.reverse=x.dodge=x.healCut=x.count=x.shield=0;
        x.expel=x.absorb=x.uses=x.stop=x.reflect=x.drain=x.lotusHeal=0;
        if(x.id()!=3307)x.mark=0;
        x.poison=x.bound=0;
        auto& y=enemy.active();
        y.extra=y.healCut=y.reverse=0;
        if(y.follow==3670)y.count=0;
        front=k;age=0;
        auto& z=active();
        if(z.id()==3307&&z.variant&&!z.mark)z.mark=1;
    }
};
void send(Side& side,Side& foe,int i,int j,Field& f,bool stress){
    Pet& p=side.active();Pet& t=foe.active();
    if(!p.hp||!t.hp||p.stop||i>=4)return;
    int donor=side.benchTarget(),target=foe.benchTarget(),k=p.move(i).id;
    act(p,t,i,j,f,stress);
    if(donor>=0&&p.donate)side.p[donor].hp=max(1,side.p[donor].hp-p.donate);
    if(k==3001&&target>=0)foe.lot[target]+=1+(t.has(9)||t.has(11));
    if(k==3002&&p.first)for(int x=0;x<6;x++)if(foe.lot[x]&&foe.p[x].hp)hit(p,t,25,f);
    if(target>=0&&p.single)foe.p[target].hp=max(1,foe.p[target].hp-p.single);
    if(p.move(i).kind!=3&&side.lot[side.front]){
        p.add(i,-4);p.raw(15*side.lot[side.front]);side.lot[side.front]=0;
    }
    for(int l=0;l<6;l++){
        if(l!=foe.front&&foe.p[l].hp&&p.wave)foe.p[l].hp=max(1,foe.p[l].hp-p.wave);
        if(l!=side.front&&side.p[l].hp&&p.teamHeal)side.p[l].heal(p.teamHeal,f.id);
    }
    if(t.lotusHeal){
        int low=foe.benchTarget(false);
        if(low>=0)foe.p[low].heal(t.lotusHeal,f.id);
        t.lotusHeal=0;
    }
}
int evalPet(Pet& x,Side& own,Side& foe){
    int support=0,wave=min(x.single,max(0,foe.active().benchHp-1));
    if(x.teamHeal)for(int k=0;k<6;k++)if(k!=own.front&&own.p[k].hp)
        support+=min(x.teamHeal,own.p[k].gap());
    if(x.wave)for(int k=0;k<6;k++)if(k!=foe.front&&foe.p[k].hp)
        wave+=min(x.wave,foe.p[k].hp-1);
    return (x.hp?utility(x):-1600)+(wave+support-x.donate)/2-(x.stop?50:0);
}
// Simultaneous action selection. Re-evaluate all legal local replies with a
// forecast seed independent from the seed later drawn for the actual move.
// Compare the exchange against staying in. Faster attacks hit the departing
// pet. For slower attacks score each possible recipient on its actual HP/PP.
struct SwitchLine {int slot=-1,score=-100000;};
SwitchLine switchLine(Side& own,Side& foe,Field field,unsigned seed,int risk,int stay,int danger,bool proactive){
    Pet& old=own.active();Pet& enemy=foe.active();
    SwitchLine best;
    if(old.bound||!old.bench)return best;
    int current=adv[old.ix][enemy.ix], base=utility(old)-utility(enemy);
    int entry[6]={},eligible=0;
    for(int k=0;k<6;k++)if(k!=own.front&&own.p[k].hp&&own.p[k].ready()){
        auto& z=own.p[k];
        // Preserve an endangered front or improve a bad matchup, including on turn one.
        int gain=(adv[z.ix][enemy.ix]-current)/(proactive?2:4);
        int cost=85+min(old.shield,500)/2+min(old.guard,3)*20+(z.hp<z.maxhp()/3?120:0);
        entry[k]=base+gain-cost;
        if(!old.ready()||danger||entry[k]>stay-70)eligible|=1<<k;
    }
    if(!eligible)return best;
    Pet a=old,b=enemy;a.resetTurn(seed);b.resetTurn(mix(seed));
    int slow=0,count=0,sum=0,worst=100000;
    for(int j=0;j<4;j++)if(b.pp[j]){
        // A tie may hit the outgoing pet. Also check the incoming pet below.
        if(lead(a,b,10,j,field,1,0))slow|=1<<j;
        if(lead(a,b,10,j,field,0,0))continue;
        Pet p=a,t=b;Field f=field;order(p,t,10,j,false);act(t,p,j,10,f,false);
        if(!p.hp||p.stop||p.bound||p.expel)return best;
        int delta=utility(p)-utility(t)-base;
        sum+=delta;worst=min(worst,delta);++count;
    }
    for(int k=0;k<6;k++)if(eligible&(1<<k)){
        int total=sum,low=worst,n=count;
        if(slow){
            Side incoming=own,other=foe;
            incoming.enter(k,other);incoming.refresh();other.refresh();
            for(int j=0;j<4;j++)if(slow&(1<<j)){
                Pet p=incoming.active(),t=other.active();Field f=field;
                p.resetTurn(seed);t.resetTurn(mix(seed));t.first=0;
                int before=utility(p)-utility(t);
                act(t,p,j,10,f,false);
                if(!p.hp||p.stop||p.expel){low=-100000;break;}
                int delta=utility(p)-utility(t)-before;
                total+=delta;low=min(low,delta);++n;
            }
        }
        if(low==-100000)continue;
        int score=entry[k]+(n?(risk*low+(4-risk)*total/n)/4:0);
        if(score>best.score)best={k,score};
    }
    return best;
}
struct Choices{int a,b;};
Choices choose(Side& left,Side& right,Field field,unsigned seed,int style,bool proactive=false){
    auto& x=left.active();auto& y=right.active();
    int low[4]={},high[4]={},tot[4]={},opp[4]={},n=0,m=0;
    int dangerA[4]={},dangerB[4]={};
    fill(low,low+4,100000);fill(high,high+4,100000);
    int nx=x.ready()?4:1,ny=y.ready()?4:1;
    for(int ii=0;ii<nx;ii++)if(nx==1||x.pp[ii]){
        int i=nx==1?9:ii;
        ++n;
        for(int jj=0;jj<ny;jj++)if(ny==1||y.pp[jj]){
            int j=ny==1?9:jj;
            ++m;
            Pet a=x,b=y;Field f=field;
            a.resetTurn(seed);b.resetTurn(mix(seed));
            bool first=lead(a,b,i,j,f,(seed>>3)&1,0);
            order(a,b,i,j,first);
            if(first){act(a,b,i,j,f,false);act(b,a,j,i,f,false);}
            else{act(b,a,j,i,f,false);act(a,b,i,j,f,false);}
            int v=evalPet(a,left,right)-evalPet(b,right,left);
            // Compare survivable lines first, then avoid losing an action to
            // any reply. If all moves are unsafe, compare their team value.
            dangerA[ii]=max(dangerA[ii],!a.hp?2:a.stop);
            dangerB[jj]=max(dangerB[jj],!b.hp?2:b.stop);
            low[ii]=min(low[ii],v);high[jj]=min(high[jj],-v);tot[ii]+=v;opp[jj]-=v;
        }
    }
    auto move=[&](Side& s,Side& other,int* worst,int* sum,int* danger,int count,int risk){
        Pet& z=s.active();Pet& target=other.active();
        int best=-999999,choice=9,safest=3;
        for(int i=0;i<4;i++)if(z.pp[i])safest=min(safest,danger[i]);
        // Infer a possible retreat from the public board, not the opponent's
        // selected action. Retain the stay-in safety checks for every move.
        int reserve=-1;
        if(!target.bound&&target.bench&&(!target.ready()||target.hp<target.maxhp()/3||
           adv[target.ix][z.ix]<-200)){
            int k=other.bestBench(z.ix);
            if(k>=0&&other.p[k].ready()&&(!target.ready()||
               adv[other.p[k].ix][z.ix]>adv[target.ix][z.ix]+200))reserve=k;
        }
        for(int i=0;i<4;i++)if(z.pp[i]&&danger[i]==safest){
            int v=worst[i]==100000?0:(risk*worst[i]+(4-risk)*sum[i]/max(1,count))/4;
            if(!s.age&&opening[z.ix][target.ix]==i)v+=90;
            if(z.id()==3366&&target.id()==3366&&!z.guard&&i==0)v+=170;
            if(reserve>=0){
                Pet a=z,b=target;Field f=field;
                a.resetTurn(seed);b.resetTurn(mix(seed));
                bool early=lead(a,b,i,10+reserve,f,(seed>>3)&1,0);
                order(a,b,i,10+reserve,early);
                if(!early){
                    Side swapped=other,same=s;
                    swapped.enter(reserve,same);swapped.refresh();same.refresh();
                    b=swapped.active();b.resetTurn(seed);a=same.active();a.resetTurn(seed);
                }
                int base=utility(a)-utility(b);
                act(a,b,i,10+reserve,f,false);
                bool caught=early&&(!b.hp||b.stop||b.bound);
                int gain=utility(a)-utility(b)-base+(caught?150:0);
                v+=clampN(gain/4,-120,160);
            }
            if(v>best){choice=i;best=v;}
        }
        bool pivot=proactive && &s==&right && adv[z.ix][target.ix]<-200 && (s.age||field.turn==1);
        auto line=switchLine(s,other,field,seed,risk,best,safest,pivot);
        if(line.slot>=0&&(choice==9||line.score>best))return 10+line.slot;
        return choice;
    };
    return {move(left,right,low,tot,dangerA,m/max(1,n),style%3+1),move(right,left,high,opp,dangerB,n,(style/3)%3+1)};
}
bool commit(Side& s,Side& e,int action,int other,Field& f,bool stress,unsigned rand){
    if(!s.active().hp||!e.active().hp||s.active().stop)return false;
    if(action>=10){
        if(!s.p[action-10].hp||s.active().bound)return false;
        s.enter(action-10,e);s.active().resetTurn(rand);s.refresh();e.refresh();
        return true;
    }
    send(s,e,action,other,f,stress);++s.age;
    return false;
}
void endTurn(Side& s,Field f){
    auto& h=s.active();
    bool reviveWing=h.guard&&h.id()==2998;
    finish(h,f);
    if(!h.hp&&reviveWing)for(Pet& z:s.p)if(z.hp&&(z.has(10)||z.has(18)))z.heal(min(350,h.mark*70),f.id);
}
struct Match{int result,round,switches;};
struct SwitchStats{int mine=0,rival=0,earlyMine=0,earlyRival=0,both=0;};
// Optional counterfactual. Leave the default policy in charge whenever a
// requested action becomes illegal or the scripted pet has already left.
struct Opening{
    int mine[2],foe[3];bool land;
    int used=0,hits=0,chosen[2]={-1,-1},enemy[2]={-1,-1},blocked=0;
    Pet front[2]={},queen[2]={};
    int select(Side& side,Side& other,int requested,int fallback){
        if(requested<0||side.front)return fallback;
        if(requested<4)return side.active().pp[requested]?requested:fallback;
        int slot=requested==10?side.bestBench(other.active().ix):requested-10;
        if(side.active().bound||slot<1||slot>=6||!side.p[slot].hp){++blocked;return fallback;}
        return 10+slot;
    }
};
struct Scenario {
    virtual void start(Side&,Side&,Field&)=0;
    virtual void decide(Side&,Side&,Field,int&,int&)=0;
    virtual void observe(Side&,Side&,Field)=0;
};
Match play(const Team& a,const Team& b,int la,int lb,unsigned seed,int style,ostream* trace=nullptr,int forced=-1,SwitchStats* stats=nullptr,bool proactive=false,Opening* test=nullptr,Scenario* scenario=nullptr){
    Side x={},y={};int sw=0;
    for(int k=0;k<6;k++){x.p[k]=init(a[k]);y.p[k]=init(b[k]);}
    x.front=la;y.front=lb;Field f={0,0,1};
    if(scenario)scenario->start(x,y,f);
    for(;f.turn<=100;f.end()){
        x.refresh();y.refresh();
        auto [i,j]=choose(x,y,f,mix(seed+377u*f.turn),style,proactive);
        if(scenario)scenario->decide(x,y,f,i,j);
        if(f.turn==1&&forced>=0)i=forced;
        if(test&&f.turn<=3){
            j=test->select(y,x,test->foe[f.turn-1],j);
            if(f.turn<=2){
                i=test->select(x,y,test->mine[f.turn-1],i);
                test->chosen[f.turn-1]=i;test->enemy[f.turn-1]=j;
            }
        }
        auto& p=x.active();auto& t=y.active();
        unsigned rand=mix(seed+7919u*f.turn);
        p.resetTurn(rand);t.resetTurn(mix(rand));
        bool first=lead(p,t,i,j,f,(rand>>5)&1,0);
        order(p,t,i,j,first);
        if(trace)*trace<<f.turn<<","<<p.id()<<","<<t.id()<<","<<p.hp<<","<<t.hp<<","<<(i<4?p.move(i).id:i>=10?-x.p[i-10].id():0)<<","<<(j<4?t.move(j).id:j>=10?-y.p[j-10].id():0)<<","<<first;
        int before=sw;
        auto take=[&](Side& s,Side& e,int action,int other){
            if(!s.active().hp||!e.active().hp||s.active().stop)return;
            bool stress=(style&1)!=0;
            if(test&&f.turn<=2 && &s==&y && s.active().move(action).id==1438&&s.front==0){
                ++test->used;
                if(test->land&&test->foe[f.turn-1]==3)stress=false;
                if(!e.active().dodge&&(!stress||s.active().roll%5))++test->hits;
            }
            if(commit(s,e,action,other,f,stress,rand)){
                ++sw;
                if(stats){
                    if(&s==&x){++stats->mine;stats->earlyMine+=f.turn==1;}
                    else{++stats->rival;stats->earlyRival+=f.turn==1;}
                }
            }
        };
        if(first){take(x,y,i,j);take(y,x,j,i);}
        else{take(y,x,j,i);take(x,y,i,j);}
        if(stats&&sw-before==2)++stats->both;
        // A faster KO can remove the source before its next action expires
        // the window. Preserve it before the end-of-turn fallback tick.
        if(!x.active().hp&&y.active().weak)y.active().weak=99;
        if(!y.active().hp&&x.active().weak)x.active().weak=99;
        endTurn(x,f);endTurn(y,f);
        if(scenario)scenario->observe(x,y,f);
        if(test&&f.turn<=2){
            test->front[f.turn-1]=x.p[0];test->queen[f.turn-1]=y.p[0];
            test->blocked+=(i>=10&&x.front!=i-10);
        }
        if(trace)*trace<<","<<x.active().hp<<","<<y.active().hp<<","<<f.id<<"\n";
        int l=x.count(),r=y.count();
        if(!l||!r)return {(l>0)-(r>0),f.turn,sw};
        bool ex=x.active().expel,ey=y.active().expel;
        const bool trainX=x.active().id()==3366&&ex&&ey,trainY=y.active().id()==3366&&ex&&ey;
        auto replace=[&](Side& s,Side& e,bool expelled,bool lowest){
            if(s.active().hp&&!expelled)return;
            int k=s.bestBench(e.active().ix);
            if(expelled&&s.active().hp){
                if(lowest)k=s.benchTarget(false);
                else{int slot=rand%max(1,s.count()-1);for(int j=0;j<6;j++)if(j!=s.front&&s.p[j].hp&&slot--==0)k=j;}
            }
            if(k>=0)s.enter(k,e,false);
            s.active().expel=0;
        };
        if(first){replace(x,y,ex,trainY);replace(y,x,ey,trainX);}
        else{replace(y,x,ey,trainX);replace(x,y,ex,trainY);}
    }
    return {0,100,sw};
}
struct Entry{
    Team team;
    int win=0,loss=0,draw=0;
    long long turns=0,sw=0;
    void add(Match m){
        win+=m.result>0;loss+=m.result<0;draw+=!m.result;
        turns+=m.round;sw+=m.switches;
    }
};
struct Trial{Team opponent;unsigned seed;int style;};
Team leadWith(Team t,int k){
    rotate(t.begin(),t.begin()+k,t.begin()+k+1);
    return t;
}
void enumerate(Team t,int n,int start){
    if(n==6){pool.push_back(t);return;}
    for(int i=start;i<18;i++){
        int same=0;
        for(int j=0;j<n;j++)same+=spec[t[j]].type==spec[i].type;
        if(same>=3)continue;
        t[n]=i;enumerate(t,n+1,i+1);
    }
}
void setup(){
    ifstream matrix(out+"matrix.txt");
    int depth=0;
    ifstream(out+"depth.txt")>>depth;
    if(depth!=6)throw runtime_error("run league.exe 6 first");
    for(int a=0;a<18;a++)for(int b=0;b<18;b++){
        int reply,floor,score;
        if(!(matrix>>opening[a][b]>>score>>reply>>floor)||opening[a][b]<0||opening[a][b]>=4||
           !spec[a].m[opening[a][b]].pp)throw runtime_error("invalid matrix");
        adv[a][b]=clampN(score,-750,750);
    }
    enumerate({},0,0);
    if(pool.size()!=15375)throw runtime_error("invalid roster count");
}
vector<Trial> drawTrials(int n,unsigned key,bool balanced=false){
    mt19937 rng(key);
    vector<Trial> trials;
    vector<int> index(pool.size());iota(index.begin(),index.end(),0);
    shuffle(index.begin(),index.end(),rng);
    for(int j=0;j<n;j++){
        Team t=pool[index[j%pool.size()]];
        int k=rng()%6;
        if(balanced){
            do{t=pool[rng()%pool.size()];k=int(find(t.begin(),t.end(),j%18)-t.begin());}while(k==6);
        }
        trials.push_back({leadWith(t,k),unsigned(rng()),int(rng()%18)});
    }
    return trials;
}
void dump(ostream& csv,const Team& t){
    for(int x:t)csv<<spec[x].id<<',';
}
// Fixed opening counterfactual, same opponents and random numbers for each
// action. Neither side knows the other side's selected action in advance.
vector<Trial> allOpeners(unsigned key);
void compareMoves(){
    ifstream csv(out+"all_openers.csv");
    string header;getline(csv,header);
    Team team;
    for(int& i:team){
        int id;char comma;
        if(!(csv>>id>>comma)||comma!=',')throw runtime_error("missing winner");
        i=0;while(i<18&&spec[i].id!=id)++i;
        if(i==18)throw runtime_error("unknown species");
    }
    vector<Trial> byLead[18];
    for(auto& trial:allOpeners(628))byLead[trial.opponent[0]].push_back(trial);
    Entry rows[18][5]={};
    #pragma omp parallel for schedule(dynamic,1)
    for(int k=0;k<90;k++){
        int enemy=k/5,forced=k%5-1;
        if(forced>=0&&!spec[team[0]].m[forced].pp)continue;
        for(const auto& q:byLead[enemy])
            rows[enemy][forced+1].add(play(team,q.opponent,0,0,q.seed,q.style,nullptr,forced));
    }
    ofstream output(out+"first_moves.csv");
    output<<"lead,enemy,action,wins,losses,draws\n";
    for(int j=0;j<18;j++)for(int i=0;i<5;i++){
        auto& e=rows[j][i];
        if(e.win+e.loss+e.draw==0)continue;
        output<<spec[team[0]].id<<','<<spec[j].id<<','<<(i?spec[team[0]].m[i-1].id:0)<<','
              <<e.win<<','<<e.loss<<','<<e.draw<<'\n';
    }
}
long long games=0;
void rankTeams(string name,vector<Entry>& entries,const vector<Trial>& trials){
    double start=omp_get_wtime();
    int size=int(entries.size());
    #pragma omp parallel for schedule(dynamic,1)
    for(int k=0;k<size;k++){
        Entry e={entries[k].team};
        for(const auto& q:trials)e.add(play(e.team,q.opponent,0,0,q.seed,q.style));
        entries[k]=e;
    }
    sort(entries.begin(),entries.end(),[](const Entry& a,const Entry& b){
        if(a.win!=b.win)return a.win>b.win;
        if(a.loss!=b.loss)return a.loss<b.loss;
        return a.team<b.team;
    });
    ofstream csv(out+name+".csv");
    csv<<"lead,p2,p3,p4,p5,p6,wins,losses,draws,rounds,switches\n";
    for(auto& e:entries){
        dump(csv,e.team);csv<<e.win<<','<<e.loss<<','<<e.draw<<','<<e.turns<<','<<e.sw<<'\n';
    }
    games+=size*trials.size();
    cout<<name<<" "<<size<<" x "<<trials.size()<<" in "<<omp_get_wtime()-start<<"s top ";
    dump(cout,entries.front().team);cout<<entries.front().win<<" wins; cumulative "<<games<<endl;
}
// Keep the best overall entries plus representatives of each opener.
void shortlist(vector<Entry>& entries,int limit,int perLead){
    int kept[18]={};vector<Entry> next;
    for(auto& e:entries)if(next.size()<limit||kept[e.team[0]]<perLead){
        ++kept[e.team[0]];next.push_back(e);
    }
    entries.swap(next);
}
// Changing the opener can rescue a team screened out on a poor first matchup.
// Also revisit all legal single substitutions around the leading teams.
void neighbors(vector<Entry>& entries){
    set<Team> candidates;
    vector<Team> core;
    for(auto& e:entries){
        candidates.insert(e.team);
        Team t=e.team;sort(t.begin(),t.end());
        if(core.size()<8&&find(core.begin(),core.end(),t)==core.end())core.push_back(t);
    }
    for(auto& t:pool)for(auto& ref:core){
        Team common;
        if(set_intersection(t.begin(),t.end(),ref.begin(),ref.end(),common.begin())-common.begin()<5)continue;
        for(int k=0;k<6;k++)candidates.insert(leadWith(t,k));
        break;
    }
    entries.clear();for(auto& t:candidates)entries.push_back({t});
}
vector<Trial> allOpeners(unsigned key){
    mt19937 rng(key);
    vector<Trial> trials;
    for(auto& t:pool)for(int k=0;k<6;k++)
        trials.push_back({leadWith(t,k),unsigned(rng()),int(rng()%18)});
    return trials;
}
vector<Entry> readTeams(const string& label){
    ifstream f("artifacts/League/"+label+".csv");
    string header;getline(f,header);
    vector<Entry> result;
    while(f.peek()!=EOF){
        Team team;
        for(int& ix:team){
            int id;char comma;
            if(!(f>>id>>comma)||comma!=',')throw runtime_error("invalid team table");
            ix=0;while(ix<18&&spec[ix].id!=id)++ix;
            if(ix==18)throw runtime_error("invalid species");
        }
        getline(f,header);result.push_back({team});
    }
    if(result.empty())throw runtime_error("empty team table");
    return result;
}
void queenTest(){
    int q=7;
    if(spec[q].id!=2378)throw runtime_error("roster changed");
    Pet queen=init(q),foe=init(8);
    Field field={0,0,1};
    if(queen.control()||queen.control(false)||queen.stop||queen.immune()||queen.debuffImmune())
        throw runtime_error("control immunity scope");
    foe.dodge=1;foe.boost(0,2);queen.hp=100;
    act(queen,foe,1,0,field,false);
    if(foe.hp!=foe.maxhp()||!foe.bound||foe.s[0]!=-2||foe.pp[0]!=4)
        throw runtime_error("bind and drain on miss");
    act(queen,foe,1,0,field,false);
    if(foe.hp||queen.hp!=queen.maxhp())throw runtime_error("execution on miss");
    foe=init(8);foe.guard=1;queen.add(0,-1);queen.add(3,-1);
    int pp=queen.pp[2];act(queen,foe,2,0,field,false);
    if(queen.pp[0]!=5||queen.pp[1]!=9||queen.pp[2]!=pp-1||queen.pp[3]!=6||foe.weakPct!=66)
        throw runtime_error("other slots only");
    Side x={},y={};
    for(int k=0;k<6;k++){x.p[k]=init(k);y.p[k]=init(6+k);}
    x.p[0]=init(q);x.p[1].hp=1;x.p[2].hp=0;x.p[0].hp=100;x.p[0].first=1;
    send(x,y,0,1,field,false);hit(y.active(),x.active(),100,field);
    if(x.p[0].hp!=335||x.p[1].hp!=91||x.p[2].hp||y.p[0].gap()!=30)
        throw runtime_error("team heal and reflected damage");
    x.p[0]=init(q);x.p[0].all(-100);y.p[0]=init(q);
    x.refresh();y.refresh();
    if(choose(x,y,field,19,0).a>=10)throw runtime_error("10 bind interrupts 8 switch");
    y.p[0].all(-100);
    auto swaps=choose(x,y,field,19,0);
    if(swaps.a<10||swaps.b<10||swaps.a==12)throw runtime_error("turn one double switch");
    x.active().bound=1;
    if(choose(x,y,field,19,0).a>=10)throw runtime_error("bound cannot switch");
    x.active().bound=0;y.active()=init(8);x.active().hp=1;
    if(choose(x,y,field,19,0).a>=10)throw runtime_error("KO before switching");
}
void compareQueen(){
    auto finalists=readTeams("all_openers");
    auto rivals=readTeams("repeat");
    if(finalists.size()!=16||rivals.size()!=16)throw runtime_error("full baseline required");
    auto hasQueen=[](Team t){return find(t.begin(),t.end(),7)!=t.end();};
    auto base=find_if(finalists.begin(),finalists.end(),[&](auto& e){return !hasQueen(e.team);});
    if(base==finalists.end())throw runtime_error("no reference without queen");
    Team prior=base->team;
    vector<Entry> list;
    out+="queen_control_";
    for(auto e:readTeams("screen"))if(hasQueen(e.team))list.push_back(e);
    if(list.size()!=30750)throw runtime_error("queen pool mismatch");
    shortlist(list,600,12);
    rankTeams("semis",list,drawTrials(576,622,true));
    shortlist(list,30,1);
    set<Team> checks;
    for(auto e:list)checks.insert(e.team);
    for(auto e:readTeams("final"))if(hasQueen(e.team))checks.insert(e.team);
    set<Team> forced;
    for(auto e:finalists)if(hasQueen(e.team))forced.insert(e.team);
    forced.insert(prior);
    for(int i=0;i<6;i++){
        Team t=prior;t[i]=7;
        sort(t.begin()+1,t.end());Team swap=t;
        sort(t.begin(),t.end());
        if(!binary_search(pool.begin(),pool.end(),t))continue;
        forced.insert(swap);
        for(int l=0;l<6;l++)checks.insert(leadWith(t,l));
    }
    list.clear();for(auto t:checks)list.push_back({t});
    rankTeams("final",list,drawTrials(int(pool.size()),623));
    for(int i=0;i<10;i++)forced.insert(list[i].team);
    list.clear();for(auto t:forced)list.push_back({t});
    rankTeams("all",list,allOpeners(627));
    rankTeams("repeat",list,drawTrials(int(pool.size()),624));
    vector<Trial> hard;
    mt19937 rng(625);
    for(auto& e:rivals)for(int i=0;i<600;i++)hard.push_back({e.team,unsigned(rng()),i%18});
    rankTeams("elite",list,hard);
}
void auditPivots(){
    set<Team> candidates;
    for(auto label:{"all_openers","queen_control_all"})
        for(auto e:readTeams(label))candidates.insert(e.team);
    auto trials=drawTrials(int(pool.size()),624);
    vector<Team> teams(candidates.begin(),candidates.end());
    ofstream csv(out+"pivots.csv");
    csv<<"lead,p2,p3,p4,p5,p6,wins,losses,draws,rounds,switches,rivalSwitched,earlyRival\n";
    #pragma omp parallel for schedule(dynamic,1)
    for(int k=0;k<int(teams.size());k++){
        Entry e={teams[k]};int changed=0,early=0;
        for(auto& r:trials){
            SwitchStats c;
            e.add(play(e.team,r.opponent,0,0,r.seed,r.style,nullptr,-1,&c,true));
            changed+=c.rival>0;early+=c.earlyRival;
        }
        #pragma omp critical
        {
            dump(csv,e.team);
            csv<<e.win<<','<<e.loss<<','<<e.draw<<','<<e.turns<<','<<e.sw<<','<<changed<<','<<early<<'\n';
        }
    }
}
void auditSwitches(){
    auto full=readTeams("all_openers"),q=readTeams("queen_control_all");
    vector<Team> teams={full.front().team};
    for(bool include:{true,false})for(auto& row:q)
        if((find(row.team.begin(),row.team.end(),7)!=row.team.end())==include){
            if(row.team!=teams.front())teams.push_back(row.team);
            break;
        }
    auto trials=drawTrials(int(pool.size()),624);
    ofstream csv(out+"switches.csv");
    csv<<"lead,p2,p3,p4,p5,p6,opponent,seed,result,mine,rival,earlyMine,earlyRival,both,vsQueen\n";
    for(auto& t:teams){
        bool saved=false;
        for(auto& r:trials){
            SwitchStats c;
            auto m=play(t,r.opponent,0,0,r.seed,r.style,nullptr,-1,&c);
            if(m.switches!=c.mine+c.rival)throw runtime_error("switch count mismatch");
            dump(csv,t);
            csv<<spec[r.opponent[0]].id<<','<<r.seed<<','<<m.result<<','<<c.mine<<','<<c.rival<<','
               <<c.earlyMine<<','<<c.earlyRival<<','<<c.both<<','
               <<(find(r.opponent.begin(),r.opponent.end(),7)!=r.opponent.end())<<'\n';
            if(!saved&&c.mine&&c.rival&&c.earlyRival){
                ofstream trace(out+"switch_example_"+to_string(&t-teams.data())+".csv");
                trace<<"turn,mine,theirs,hp,enemyHP,action,reply,first,after,enemyAfter,field\n";
                play(t,r.opponent,0,0,r.seed,r.style,&trace);saved=true;
            }
        }
    }
}
#include "queen_opening.h"
#include "opening_tree.h"
#include "queen_suo.h"
int main(int argc,char** argv)try{
#ifdef ENTRY_STUDY
    // Alternate CPU build for equipped teams. Share the opening priors only.
    if(argc<2||string(argv[1])!="suo")throw runtime_error("expected suo");
    copy_n(base::spec,18,spec);
#endif
    setup();
    queenTest();
    Side a={},b={};
    for(int k=0;k<6;k++){a.p[k]=init(k);b.p[k]=init(6+k);}
    a.p[0]=init(16);b.p[0]=init(2);
    a.refresh();b.refresh();
    for(unsigned seed=0;seed<18;seed++)
        if(choose(a,b,{0,0,1},mix(seed),seed).a!=0)throw runtime_error("unprotected vs fear");
    omp_set_num_threads(min(16,omp_get_max_threads()));
    if(argc>1&&string(argv[1])=="suo"){suo::run(argc>2?argv[2]:"base");return 0;}
    if(argc>1&&string(argv[1])=="drain"){auditDrain();return 0;}
    if(argc>1&&string(argv[1])=="tree"){exhaustOpening();return 0;}
    if(argc>1&&string(argv[1])=="queen"){compareQueen();return 0;}
    if(argc>1&&string(argv[1])=="switches"){auditSwitches();return 0;}
    if(argc>1&&string(argv[1])=="pivots"){auditPivots();return 0;}
    if(argc>1&&string(argv[1])=="moves"){compareMoves();return 0;}
    vector<Entry> entries;
    for(auto& t:pool)for(int k=0;k<6;k++)entries.push_back({leadWith(t,k)});
    if(argc>1&&string(argv[1])=="test"){
        vector<Entry> sample;
        mt19937 rng(91);
        for(int i=0;i<3000;i++)sample.push_back(entries[rng()%entries.size()]);
        rankTeams("benchmark",sample,drawTrials(54,42,true));
        for(int k=0;k<18;k++){
            Team mine=leadWith(pool.front(),0);
            auto enemy=*find_if(pool.begin(),pool.end(),[&](const Team& t){return find(t.begin(),t.end(),k)!=t.end();});
            int lead=int(find(enemy.begin(),enemy.end(),k)-enemy.begin());
            auto m=play(mine,enemy,0,lead,91,k);
            if(m.round<1||m.round>100)throw runtime_error("turn range");
        }
        return 0;
    }
    rankTeams("screen",entries,drawTrials(36,621,true));
    shortlist(entries,1800,32);
    rankTeams("semis",entries,drawTrials(576,622,true));
    shortlist(entries,100,2);
    neighbors(entries);
    rankTeams("neighbors",entries,drawTrials(648,626,true));
    shortlist(entries,80,1);
    rankTeams("final",entries,drawTrials(int(pool.size()),623));
    entries.resize(16);
    rankTeams("all_openers",entries,allOpeners(627));
    Team champion=entries[0].team;
    vector<Entry> leads;
    for(int k=0;k<6;k++){
        Team t=leadWith(champion,k);sort(t.begin()+1,t.end());leads.push_back({t});
    }
    auto holdout=drawTrials(int(pool.size()),624);
    rankTeams("repeat",entries,holdout);
    rankTeams("leads",leads,holdout);
    vector<Trial> hard;
    mt19937 rng(625);
    for(auto& e:entries)for(int i=0;i<600;i++)hard.push_back({e.team,unsigned(rng()),i%18});
    rankTeams("elite",entries,hard);
    ofstream log(out+"validation.csv");
    log<<"lead,p2,p3,p4,p5,p6,seed,style,result,turns,switches\n";
    bool won=false,lost=false;
    for(const auto& q:holdout){
        auto m=play(champion,q.opponent,0,0,q.seed,q.style);
        dump(log,q.opponent);
        log<<q.seed<<','<<q.style<<','<<m.result<<','<<m.round<<','<<m.switches<<'\n';
        if((!won&&m.result>0)||(!lost&&m.result<0)){
            ofstream trace(out+(m.result>0?"win.csv":"loss.csv"));
            trace<<"turn,mine,theirs,hp,enemyHP,action,reply,first,after,enemyAfter,field\n";
            play(champion,q.opponent,0,0,q.seed,q.style,&trace);
            if(m.result>0)won=true;else lost=true;
        }
    }
    return 0;
}catch(exception& e){cerr<<e.what()<<endl;return 1;}

