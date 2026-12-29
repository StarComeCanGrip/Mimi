namespace delora {
struct Counts {
    int win=0,loss=0,trade=0,open=0,invalid=0,delta=0;
    void add(int v){
        if(v==20000)++invalid;
        else if(v==9000)++trade;
        else if(v>10000)++win;
        else if(v< -10000)++loss;
        else{++open;delta+=v;}
    }
};
inline string script(int code,int depth,bool snow){
    string s;
    for(int n=0;n<depth;++n)s+=(snow?"GRDS":"GRDB")[(code>>(6-2*n))&3];
    return s;
}
inline void verify(){
    Game g(0);
    g.turn(Storm,Guard,0,0);g.turn(Roar,Guard,1,0);
    if(g.a.spd!=1||g.a.ma!=2||g.a.left!=1)throw runtime_error("roar");
    Game h(0);
    h.b.ward=2;h.b.hp=170;h.a.hp=250;
    h.damage(h.a,h.b,140);h.damage(h.a,h.b,40);
    if(h.a.hp!=110||h.b.hp)throw runtime_error("peak retaliation");
    Game s(Snow);
    s.turn(Guard,Roar,0,0);
    if(s.a.hp!=s.maxhp||s.b.ma||s.b.spd||s.a.ice!=1)throw runtime_error("snow immunity");
    Game d(0);d.a.ice=3;d.b.last=0;d.a.pp[0]=0;
    d.act(d.a,d.b,Rage,true,false,0);
    if(d.a.ice||d.b.pp[0]!=4||d.a.pp[0]!=1||!d.hail)throw runtime_error("rage");
}
// Only count a third-turn lead if both pets actually made it to turn 3.
inline void thirdTurn(ostream& log,int flags){
    for(int b=0;b<256;b+=4){
        Counts group[3];
        for(unsigned seed=0;seed<4096;++seed){
            Game game(flags);
            game.turn(Storm,b>>6,0,seed);
            game.turn(Roar,(b>>4)&3,1,seed);
            if(!game.a.hp||!game.b.hp){group[0].add(game.result());continue;}
            bool first=game.turn(Guard,(b>>2)&3,2,seed);
            group[first?1:2].add(game.result());
        }
        for(int i=0;i<3;++i){
            const Counts& c=group[i];
            log<<flags<<','<<script(b,3,flags&Snow)<<','<<(i==0?"early":i==1?"first":"last")
               <<','<<c.win<<','<<c.loss<<','<<c.trade<<','<<c.open<<'\n';
        }
    }
}
}
int deloraReport(){
    using namespace delora;
    verify();
    Gpu gpu("delora.h");
    ofstream log(out+"delora.csv");
    ofstream split(out+"delora_turn3.csv");
    split<<"flags,rival,phase,win,loss,trade,open\n";
    log<<"flags,depth,mine,rival,win,loss,trade,open,invalid,open_delta_sum\n";
    vector<short> scores;
    long long cases=0;
    for(int flags:{0,int(Snow),int(Bulk),int(Miss),int(Late),int(Slow),int(Locked),int(MissRoars)}){
        thirdTurn(split,flags);
        for(int depth:{2,3,4}){
            int moves=1<<(2*depth),pairs=moves*moves;
            scores.resize(256*pairs);
            gpu.run(scores,flags,0,0,depth);
            int stride=256/moves;
            for(int a=0;a<256;a+=stride)for(int b=0;b<256;b+=stride){
                int code=a*256+b;
                Counts c;
                int index=a/stride*moves+b/stride;
                for(int seed=0;seed<256;++seed)c.add(scores[seed*pairs+index]);
                int k=mix(code+flags)&255;
                if(run(flags,code,depth,k)!=scores[k*pairs+index])throw runtime_error("delora CPU/GPU mismatch");
                if(!(flags&(Snow|Slow))&&a==b&&c.win!=c.loss)throw runtime_error("tie symmetry");
                log<<flags<<','<<depth<<','<<script(a,depth,false)<<','<<script(b,depth,flags&Snow)
                   <<','<<c.win<<','<<c.loss<<','<<c.trade<<','<<c.open<<','<<c.invalid<<','<<c.delta<<'\n';
                cases+=256;
            }
            log.flush();
        }
        cout<<"delora flags "<<flags<<" cases "<<cases<<endl;
    }
    if(!log||!split)throw runtime_error("delora output");
    return 0;
}
