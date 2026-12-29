// Paired trials use the tournament's first_moves.csv opponents and seeds.
struct DrainCase{Team team;int a,b,x,y,z;bool land;};
void auditDrain(){
    Team main={8,0,4,6,14,15};
    if(spec[main[0]].id!=3174||spec[7].id!=2378||spec[7].m[3].id!=1438)
        throw runtime_error("unexpected drain roster");
    vector<Trial> trials;
    for(auto r:allOpeners(628))if(r.opponent[0]==7)trials.push_back(r);
    if(trials.size()!=5125)throw runtime_error("queen opponents");
    vector<DrainCase> cases;
    for(int k=0;k<6;k++){
        Team t=leadWith(main,k);
        for(auto m:vector<array<int,2>>{{-1,-1},{3,3},{3,1},{3,0},{3,2},{1,1},{2,1}})
            cases.push_back({t,-1,-1,m[0],m[1],-1,true});
        cases.push_back({t,-1,-1,3,3,-1,false});
        cases.push_back({t,-1,-1,3,3,10,true});
        cases.push_back({t,-1,-1,3,3,0,true});
    }
    for(int a:{0,1,2,3,11,12,13,14,15})for(int b:{-1,0,1,2,3,11,12,13,14,15}){
        if(a>=10&&b!=-1)continue;
        for(int reply:{0,1,2,3,10})cases.push_back({main,a,b,3,reply,-1,true});
        cases.push_back({main,a,b,3,3,10,true});
        cases.push_back({main,a,b,3,3,0,true});
        cases.push_back({main,a,b,3,3,-1,false});
        cases.push_back({main,a,b,-1,-1,-1,false});
    }
    ofstream csv(out+"queen_opening.csv");
    csv<<"lead,a,b,x,y,z,land,wins,losses,draws,uses2,hits2,blocked,first9,firstMine,secondMine,hp1,qhp1,hp2,qhp2,weak2,ko2,qko2";
    for(int turn:{1,2})for(int i=0;i<4;i++)csv<<",pp"<<turn<<i;
    csv<<"\n";
    vector<string> lines(cases.size());
    #pragma omp parallel for schedule(dynamic,1)
    for(int idx=0;idx<int(cases.size());++idx){
        auto [team,a,b,x,y,z,land]=cases[idx];
        Entry e={team};
        int used=0,hits=0,blocked=0,start=0,h1=0,h2=0,q1=0,q2=0,weak=0,ko=0,qko=0,pp[2][4]={};
        int choices[2][16]={};
        for(auto& r:trials){
            Opening trial={{a,b},{x,y,z},land};
            e.add(play(team,r.opponent,0,0,r.seed,r.style,nullptr,-1,nullptr,false,&trial));
            used+=trial.used==2;hits+=trial.hits==2;blocked+=trial.blocked!=0;
            start+=trial.enemy[0]==3;
            h1+=trial.front[0].hp;q1+=trial.queen[0].hp;
            h2+=trial.front[1].hp;q2+=trial.queen[1].hp;
            weak+=trial.front[1].weak>0;ko+=!trial.front[1].hp;qko+=!trial.queen[1].hp;
            for(int turn=0;turn<2;turn++){
                if(trial.chosen[turn]>=0)++choices[turn][trial.chosen[turn]];
                for(int i=0;i<4;i++)pp[turn][i]+=trial.front[turn].pp[i];
            }
        }
        auto id=[&](int slot){return slot<0?0:slot>=10?-spec[team[slot-10]].id:slot<4?spec[team[0]].m[slot].id:0;};
        auto rival=[](int slot){return slot<0?0:slot==10?-1:spec[7].m[slot].id;};
        auto common=[&](int t){return id(int(max_element(choices[t],choices[t]+16)-choices[t]));};
        ostringstream row;
        row<<spec[team[0]].id<<','<<id(a)<<','<<id(b)<<','<<rival(x)<<','<<rival(y)<<','<<rival(z)<<','<<land
           <<','<<e.win<<','<<e.loss<<','<<e.draw<<','<<used<<','<<hits<<','<<blocked<<','<<start
           <<','<<common(0)<<','<<common(1)<<','<<h1<<','<<q1<<','<<h2<<','<<q2<<','<<weak<<','<<ko<<','<<qko;
        for(auto& t:pp)for(int n:t)row<<','<<n;
        lines[idx]=row.str();
    }
    for(auto& row:lines)csv<<row<<'\n';
    cout<<"queen drain "<<cases.size()<<" x "<<trials.size()<<endl;
}
