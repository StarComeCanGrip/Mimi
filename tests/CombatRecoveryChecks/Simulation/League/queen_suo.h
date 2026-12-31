// Matched-seed, full-team counterfactuals. Run teams.exe suo after setup().
namespace suo {
const Team ours={7,8,0,4,14,15},theirs={6,8,7,0,14,15};
const Team dec29={25,26,18,24,34,33}; // separate copies for our side
bool reduced=false;
#ifdef ENTRY_STUDY
void equipDec29(){
    auto panel=[](int ix,int hp,int atk,int def,int ma,int md,int spd){
        auto& z=spec[ix+18];z=base::spec[ix];
        z.hp=hp;z.atk=atk;z.def=def;z.ma=ma;z.md=md;z.speed=spd;
    };
    panel(7,710,198,318,287,292,383);
    panel(8,678,489,327,158,294,394);
    panel(0,723,470,314,211,261,247);
    panel(6,645,157,340,454,346,257);
    panel(16,668,171,277,430,299,401);
    panel(15,636,184,276,431,293,379);
    spec[34].m[3]={1033,8,10,6,2,90};
    spec[33].m[3]={512,8,15,10,2,80};
}
#endif
enum Study { Suo, Bench, Leopard, Mirror };
struct TrialCase : Scenario {
    Study study;
    int mask,guard,sample;
    string plan,response;
    bool ended=false,cut=false,reserve=false,left=false,escaped=false,blocked=false,alive=false,enemyAlive=false;
    bool twoAlive=false,twoHandled=false;
    int rounds=0,ko=0,foeKo=0,q14=0,q10=0,herb=0,attempt=0,target=0;
    TrialCase(Study s,int m,int g,int n,string a,string b):
        study(s),mask(m),guard(g),sample(n),plan(a),response(b){}
    void start(Side& x,Side& y,Field& f) override {
        if(reduced){
            auto& q=x.p[0];q.hp=468;
            q.pp[0]=3;q.pp[1]=7;q.pp[2]=3;q.pp[3]=6; // canonical order by move ID
        }
        if(mask&1)x.p[1].hp=0;
        if(mask&2)y.p[1].hp=0;
        if(mask&4)y.p[2].hp=0;
        if(study==Bench){
            // Same two active pets for every resource ablation, across nine pairings.
            x.front=3+sample%3;y.front=3+sample/3%3;
            if(plan=="loseQ"||plan=="loseBoth"||plan=="tradeQ")x.p[0].hp=0;
            if(plan=="loseS"||plan=="loseBoth")y.p[0].hp=0;
            if(plan=="loseEnemyQ"||plan=="tradeQ")y.p[2].hp=0;
            if(plan=="cutHerb")y.p[0].pp[2]=0;
            if(plan=="trimEnemyQ"||plan=="trimBothQ")y.p[2].pp[0]=y.p[2].pp[2]=0;
            if(plan=="trimQ"||plan=="trimBothQ"||plan=="costlyCut")x.p[0].pp[0]=x.p[0].pp[2]=0;
            if(plan=="costlyCut")y.p[0].pp[2]=0;
            return;
        }
        if(study==Suo && guard){
            // Simulate one completed 14-priority guard before the free entry.
            Pet dummy=init(4);
            act(y.active(),dummy,guard-1,9,f,false);
            finish(y.active(),f);f.end();
        }
        if(study==Leopard&&guard){
            auto& p=y.active();p.guard=4;p.add(0,-1);p.add(1,-1);
            p.boost(0,1);p.last=1;f={13,3,3};
        }
        if(study==Leopard&&plan=="spent")x.p[0].pp[0]=0;
        target=y.front;
    }
    static int pick(Pet& p,initializer_list<int> slots,int fallback){
        for(int k:slots)if(p.pp[k])return k;
        return fallback;
    }
    void decide(Side& x,Side& y,Field f,int& i,int& j) override {
        if(study==Bench||ended)return;
        auto& q=x.active();auto& s=y.active();
        // Both policies read the public state, never the opposing choice.
        int r=rounds++;
        int pivot=x.p[1].hp?11:10+x.bestBench(s.ix);
        if(study==Suo){
            if(response=="herb")j=pick(s,{2,3,1,0},j);
            if(response=="vine")j=pick(s,{3,2,0,1},j);
            if(response=="mist"||response=="branch"){
                int protect=response=="mist"?0:1;
                j=pick(s,{s.guard>1&&s.hp>s.maxhp()/2?2:protect,3,2,protect,1-protect},j);
            }
            if(response=="mix"){
                int react=q.last==3||q.last==0?3:2;
                j=pick(s,{s.guard>1&&s.hp>s.maxhp()/2?react:1,react,2,3,0},j);
            }
            if(response=="exit"&&!s.bound)j=10+y.bestBench(q.ix);
            if(plan=="drain")i=pick(q,{3,1,0,2},i);
            if(plan=="seal")i=pick(q,{1,3,0,2},i);
            if(plan=="charm")i=pick(q,{r%2?2:3,3,1,0},i);
            if(plan=="charmPivot")i=s.weak&&!q.bound?pivot:pick(q,{2,0,1,3},i);
            if(plan=="pivot"||plan=="weakPivot"||plan=="cut"||plan=="budget"){
                bool protect=plan=="budget"&&y.p[1].hp&&(q.pp[0]<=2||q.pp[1]<=4||q.hp<q.maxhp()/2);
                bool go=plan=="pivot"||(plan=="weakPivot"&&s.weak)||!s.pp[2]||protect;
                if(go&&!q.bound)i=pivot;
                else if(q.bound&&q.pp[2])i=2;
                else i=pick(q,{3,1,0,2},i);
            }
        }
        if(study==Leopard){
            if(response=="rush")j=pick(s,{!s.guard?0:!s.stages()?1:3,2,1,0},j);
            if(response=="claw")j=pick(s,{s.guard?2:0,2,1,3},j);
            if(plan=="reflect")i=pick(q,{0,2,1,3},i);
            if(plan=="weakSeal"||plan=="charmSeal")
                i=pick(q,{r%2?1:plan=="weakSeal"?3:2,0,1},i);
            if(plan=="charmPivot"||plan=="charmWeakPivot"){
                if(!r)i=2;
                else if(r==1&&plan=="charmWeakPivot")i=3;
                else if(!q.bound)i=pivot;
            }
            if(plan=="weakExit"||plan=="sealExit"||plan=="guardExit"){
                // Try one exchange only. Never count an attempted escape as completed.
                if(!r)i=plan=="weakExit"?3:plan=="sealExit"?1:0;
                else if(r==1)i=plan=="guardExit"?3:1;
                else if(r==2&&plan=="guardExit")i=1;
                else if(!q.bound)i=pivot;
            }
            if(plan=="adapt"||plan=="spent"){
                if(s.weak&&s.stages()&&q.pp[1])i=1;
                else if(s.guard&&q.pp[2]&&q.hp>q.maxhp()*3/4&&q.pp[0]<3)i=2;
                else i=pick(q,{0,1,3,2},i);
            }
        }
        if(study==Mirror){
            if(plan=="duel"&&r<2)i=pick(q,{1},i);
            if(plan=="cleanse"&&r<2)i=pick(q,{r?2:1},i);
            if(plan=="pivot"&&!q.bound)i=10+x.bestBench(s.ix);
            if(response=="duel"&&r<2)j=pick(s,{1},j);
            if(response=="cleanse"&&r<2)j=pick(s,{r?2:1},j);
        }
        attempt=i>=10;
    }
    void observe(Side& x,Side& y,Field) override {
        // Count KOs credited by active matchup, including recoil and end-turn damage.
        if(x.front==1&&!y.active().hp)++ko;
        if(y.front==1&&!x.active().hp)++foeKo;
        if(study==Bench||ended)return;
        auto& q=x.p[0];auto& s=y.p[target];
        alive=q.hp>0;enemyAlive=s.hp>0;
        if(rounds==2){
            twoAlive=alive;
            twoHandled=alive&&s.hp&&y.front==target&&s.weak&&!s.stages();
        }
        blocked|=attempt&&!x.front;
        left=x.front!=0;escaped=y.front!=target;
        cut=study==Suo&&s.hp&&!s.pp[2];
        reserve=q.hp&&q.pp[0]&&q.pp[1];
        q14=q.hp?q.pp[0]:0;q10=q.hp?q.pp[1]:0;herb=s.hp?s.pp[2]:0;
        ended=left||escaped||!q.hp||!s.hp;
    }
};
void verify(){
    Field f={0,0,1};
    Pet q=init(7),s=init(6);
    int step=0;
    auto check=[&](bool pass){++step;if(!pass)throw runtime_error("queen/suo regression "+to_string(step));};
    check(q.move(3).id==1438&&s.move(2).id==3071);
    for(int guard:{0,1,2})for(int negatives:{0,1,2,3}){
        Pet leopard=init(8),target=init(6);
        target.guard=guard?4:0;target.mark=guard;
        target.boost(0,1);target.boost(1,2);
        check(target.stages(1,true)==2&&target.stages()==3);
        for(int k=0;k<negatives;k++)target.boost(2+k,negatives==1?-4:-1);
        const int loss=target.stages(-1);
        check(target.stages(-1,true)==negatives);
        Field testField={0,0,1};
        act(leopard,target,1,0,testField,false);
        // Mist shields non-forced resets. Branch only blocks status.
        // +1/+2 vs no negatives or -1/-1 forces the reset. A single
        // -4 or the equality case -1/-1/-1 leaves it non-forced.
        bool blocked=guard==1&&(negatives==1||negatives==3);
        check(target.stages()==(blocked?3:0)&&target.stages(-1)==(blocked?loss:0));
    }
    // Compare damage, not just final stages. Identical rolls with a cleared
    // defense boost must match a neutral target on this very hit.
    auto chargeDamage=[](int defense,int speed){
        Pet a=init(8),b=init(6);Field field={0,0,1};
        b.guard=4;b.mark=1;b.boost(1,defense);b.boost(4,speed);
        act(a,b,1,0,field,false);return b.gap();
    };
    check(chargeDamage(3,0)==chargeDamage(0,0));
    check(chargeDamage(3,-1)==chargeDamage(0,0));
    check(chargeDamage(3,-3)<chargeDamage(0,0));
    auto vineDamage=[](int boost,int negative){
        Pet a=init(6),b=init(0);Field field={0,0,1};
        a.boost(2,negative);b.boost(0,boost);
        act(a,b,3,0,field,false);return b.gap();
    };
    check(vineDamage(3,-1)==vineDamage(0,0));
    check(vineDamage(3,0)>vineDamage(3,-1));
    for(int r=1;r<=3;r++){
        q.resetTurn(1);s.resetTurn(2);
        check(lead(q,s,3,2,f,0,0));
        order(q,s,3,2,true);act(q,s,3,2,f,false);act(s,q,2,3,f,false);
        check(s.pp[2]==12-4*r&&q.pp[3]==6-2*r&&s.pp[3]==10-r&&s.weakPct==40);
        finish(q,f);finish(s,f);f.end();
    }
    q=init(7);s=init(6);q.roll=5;act(q,s,3,2,f,true);
    check(!s.weak&&s.pp[2]==12);
    q.last=3;q.resetTurn(1);act(s,q,3,3,f,false);
    check(q.bound&&q.pp[3]==3&&s.pp[2]==12); // Miss still spent one PP.
    for(int g:{0,1}){
        q=init(7);s=init(6);act(s,q,g,2,f,false);act(q,s,2,g,f,false);
        check(g?s.s[2]==-1:s.poison==1);
        act(s,q,2,2,f,false);check(q.pp[3]==(g?4:5));
    }
    q=init(7);s=init(8);s.guard=4;s.boost(0,2);act(q,s,1,1,f,false);
    check(s.s[0]==-2&&!s.bound);
    s.weak=3;int normal=utility(s);s.weak=99;check(utility(s)==normal);
    for(int slot:{2,3}){
        Side x={},y={};
        x.p[0]=init(7);x.p[1]=init(0);y.p[0]=init(8);y.p[1]=init(4);
        auto& t=y.p[0];auto& caster=x.p[0];
        t.guard=6;
        int duration=slot==2?1:3,pct=slot==2?66:40;
        act(caster,t,slot,0,f,false);
        finish(t,f);check(t.weak==duration&&t.weakPct==pct);
        for(int k=1;k<duration;k++){
            t.resetTurn(1);caster.resetTurn(2);
            act(caster,t,0,1,f,false);finish(t,f);check(t.weak==duration-k);
        }
        t.resetTurn(1);caster.resetTurn(2);
        Side swapped=x,other=y;
        other.enter(1,swapped);swapped.enter(1,other);
        check(!other.active().weak&&!other.p[0].weak);
        Side lost=x,survivor=y;
        lost.active().hp=0;lost.enter(1,survivor,false);
        check(survivor.active().weak==99&&survivor.active().weakPct==pct);
        survivor.enter(1,lost);check(!survivor.p[0].weak&&!survivor.active().weak);
        caster.bound=1;
        check(!commit(x,y,11,0,f,false,5));finish(t,f);check(!t.weak&&!t.weakPct);
        lost=x;survivor=y;lost.active().hp=0;lost.enter(1,survivor,false);
        check(!survivor.active().weak);
        caster.bound=0;t.weaken(pct,1);
        check(commit(x,y,11,0,f,false,5));
        for(int k=0;k<5;k++){t.resetTurn(k);act(x.active(),t,0,0,f,false);finish(t,f);}
        check(t.weak==99&&t.weakPct==pct);
        y.enter(1,x);check(!y.active().weak&&!t.weak&&!t.weakPct);
        y.enter(0,x);check(!y.active().weak);
    }
    q=init(7);s=init(8);s.guard=5;act(q,s,2,0,f,false);
    check(s.weakPct==66);act(q,s,3,0,f,false);check(s.weakPct==40&&s.weak==3);
    act(q,s,2,0,f,false);check(s.weakPct==66&&s.weak==1);
    s.weak=99;q.roll=5;act(q,s,3,0,f,true);check(s.weakPct==66&&s.weak==99);
    act(q,s,3,0,f,false);check(s.weakPct==40&&s.weak==3);
}
struct Row{Study study;int mask,guard,n;string plan,response;};
void run(string profile){
    verify();
    bool personal=profile=="dec29"||profile=="dec29r5";
    reduced=profile=="dec29r5";
    if(!personal&&profile!="base")throw runtime_error("unknown roster");
#ifdef ENTRY_STUDY
    for(int a=0;a<36;a++)for(int b=0;b<36;b++){
        opening[a][b]=opening[a%18][b%18];adv[a][b]=adv[a%18][b%18];
    }
#else
    if(personal)throw runtime_error("build.cmd suo required");
#endif
    vector<Row> rows;
    for(int m=0;m<8;m++){
        for(int g:{0,1,2})for(auto a:{"auto","pivot","weakPivot","drain","seal","cut","charm","budget","charmPivot"})
            for(auto b:{"auto","herb","vine","mist","branch","mix","exit"})
                rows.push_back({Suo,m,g,180,a,b});
        for(auto a:{"intact","cutHerb","costlyCut","trimQ","trimEnemyQ","trimBothQ","loseQ","loseS","loseBoth","loseEnemyQ","tradeQ"})
            if(!(m&4)||(string(a)!="tradeQ"&&string(a)!="loseEnemyQ"&&string(a)!="trimEnemyQ"&&string(a)!="trimBothQ"))
                rows.push_back({Bench,m,0,1458,a,"auto"});
        if(!(m&4))for(auto a:{"auto","duel","cleanse","pivot"})for(auto b:{"auto","duel","cleanse"})
            rows.push_back({Mirror,m,0,540,a,b});
    }
    for(int g:{0,1})for(auto a:{"auto","reflect","weakSeal","charmSeal","adapt","spent","weakExit","sealExit","guardExit","charmPivot","charmWeakPivot"})
        for(auto b:{"auto","rush","claw"})rows.push_back({Leopard,0,g,540,a,b});
    vector<string> output(rows.size());
    #pragma omp parallel for schedule(dynamic,1)
    for(int k=0;k<int(rows.size());++k){
        auto v=rows[k];
        int w=0,l=0,t=0,d=0,c=0,p=0,e=0,b=0,r=0,a=0,z=0,u=0,h=0,ko=0,foe=0,alive=0,other=0;
        int two=0,handled=0;
        for(int n=0;n<v.n;n++){
#ifdef ENTRY_STUDY
            // Same panel convention as entries.cpp. Alternate physical/magic
            // defense across matched runs, shared by both teams.
            for(int ix=0;ix<18;ix++){
                auto& z=spec[ix];z=base::spec[ix];z.hp+=120;
                (z.atk>z.ma?z.atk:z.ma)+=90;
                ((n/18)%2?z.md:z.def)+=90;
            }
            if(personal)equipDec29();
#endif
            TrialCase trial(v.study,v.mask,v.guard,n,v.plan,v.response);
            int front=v.study==Leopard?1:v.study==Mirror?2:0;
            auto match=play(personal?dec29:ours,theirs,0,front,mix(291226u+n),v.study==Bench?n/81:n%18,
                nullptr,-1,nullptr,false,nullptr,&trial);
            alive+=trial.alive;other+=trial.enemyAlive;
            two+=trial.twoAlive;handled+=trial.twoHandled;
            w+=match.result>0;l+=match.result<0;
            t+=match.round-(v.guard?(v.study==Suo?1:2):0);
            d+=trial.rounds;c+=trial.cut;p+=trial.left;e+=trial.escaped;b+=trial.blocked;
            r+=trial.reserve;a+=trial.q14;z+=trial.q10;h+=trial.herb;
            u+=trial.rounds>=10;ko+=trial.ko;foe+=trial.foeKo;
        }
        ostringstream s;
        s<<v.study<<','<<v.mask<<','<<v.guard<<','<<v.plan<<','<<v.response;
        for(int value:{v.n,w,l,v.n-w-l,t,d,u,c,p,e,b,r,a,z,h,ko,foe,alive,other,two,handled})s<<','<<value;
        output[k]=s.str();
    }
#ifdef ENTRY_STUDY
    ofstream csv(out+"queen_suo_"+(personal?profile:"gear")+".csv");
#else
    ofstream csv(out+"queen_suo.csv");
#endif
    csv<<"study,mask,guard,plan,reply,n,wins,losses,draws,turns,duel,tenPlus,herbEmpty,pivot,escape,blocked,reserve,q14,q10,enemySlot3,leopardKOs,rivalLeopardKOs,alive,enemyAlive,twoAlive,twoHandled\n";
    for(auto& line:output)csv<<line<<'\n';
    csv.close();if(!csv)throw runtime_error("cannot save queen_suo.csv");
    cout<<rows.size()<<" matched scenario groups\n";
}
}
