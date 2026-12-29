// Simultaneous moves. Branch only on visible states after a whole turn.
// The first turn here cannot KO or expel either lead. Stop at turn two
// before the replacement decision. The score is a resource margin, not a win.
struct Board { Side left,right; Field f; };
struct Menu{
    int a[9],n=0;
    Menu(Side& s){
        for(int i=0;i<4;i++)if(s.active().pp[i])a[n++]=i;
        if(!s.active().bound)for(int k=0;k<6;k++)
            if(k!=s.front&&s.p[k].hp)a[n++]=10+k;
        if(!n)a[n++]=9;
    }
};
int moveCode(Side& s,int i){return i>=10?-s.p[i-10].id():s.active().move(i).id;}
bool rollHit(int id){
    switch(id){
        case 3819:case 3818:case 1761:case 1438:case 3072:case 3278:case 3002:
        case 2448:case 1994:case 2325:case 2326:case 2026:case 3670:case 3671:
        case 3672:case 2831:case 3654:case 3655:case 3464:case 3992:case 3412:
        case 614:case 2023:return true;
        default:return false;
    }
}
int branchRolls(Pet& p,int i){
    // 10 and 115 have the same damage tier and opposite parity.
    return (p.id()==3366&&p.move(i).type==16)||p.move(i).id==1762||
           p.move(i).id==3992||p.move(i).id==2830?2:1;
}
int material(Side& s){
    int v=0;
    for(auto& p:s.p){
        if(!p.hp){v-=p.maxhp()+600;continue;}
        v-=p.gap();
        v+=min(p.shield,500)*7/10+min(3,p.guard)*24+14*(p.stages()-p.stages(-1))
           -30*p.bound-18*p.extra-35*p.reverse-22*min(3,p.weak);
        for(int i=0;i<4;i++){
            int cap=p.move(i).pp;
            if(cap)v-=(cap-p.pp[i])*12+(!p.pp[i]?40:0);
        }
    }
    return v;
}
struct TreeStats{long long leaves=0,ties=0,miss=0,swaps=0;};
template<class Visit>
void branch(Board& s,int i,int j,Visit visit){
    auto& a=s.left.active();auto& b=s.right.active();
    int hitA=rollHit(a.move(i).id),hitB=rollHit(b.move(j).id);
    for(int ra=0;ra<branchRolls(a,i);ra++)for(int rb=0;rb<branchRolls(b,j);rb++){
        auto pa=a,pb=b;
        pa.resetTurn(10+105*ra);pb.resetTurn(10+105*rb);
        bool first=lead(pa,pb,i,j,s.f,0,0);
        bool tied=first!=lead(pa,pb,i,j,s.f,1,0);
        for(int t=0;t<=int(tied);t++)for(int ma=0;ma<=hitA;ma++)for(int mb=0;mb<=hitB;mb++){
            Board next=s;
            auto& l=next.left;auto& r=next.right;
            l.active()=pa;r.active()=pb;
            order(l.active(),r.active(),i,j,first||t);
            if(first||t){
                commit(l,r,i,j,next.f,ma,10);commit(r,l,j,i,next.f,mb,10);
            }else{
                commit(r,l,j,i,next.f,mb,10);commit(l,r,i,j,next.f,ma,10);
            }
            endTurn(l,next.f);endTurn(r,next.f);next.f.end();
            visit(next,tied,ma||mb);
        }
    }
}
struct Floor {int val=100000,reply=0;};
Floor second(Board& s,TreeStats& stats,bool priorTie,bool priorMiss,bool priorSwap){
    Floor best={-100000,0};
    Menu left(s.left),right(s.right);
    for(int a=0;a<left.n;a++){
        int i=left.a[a],worst=100000;
        for(int b=0;b<right.n;b++){
            int j=right.a[b];
            branch(s,i,j,[&](Board& v,bool tie,bool miss){
                ++stats.leaves;stats.miss+=miss||priorMiss;stats.ties+=tie||priorTie;
                stats.swaps+=priorSwap||i>=10||j>=10;
                worst=min(worst,material(v.left)-material(v.right));
            });
        }
        if(worst>best.val)best={worst,moveCode(s.left,i)};
    }
    return best;
}
Board boardOf(Team x,Team y){
    Board s={};s.f.turn=1;
    for(int k=0;k<6;k++){s.left.p[k]=init(x[k]);s.right.p[k]=init(y[k]);}
    s.left.refresh();s.right.refresh();
    return s;
}
void exhaustOpening(){
    Team mine={8,0,4,6,14,15};
    vector<Team> rivals;
    for(auto r:allOpeners(628))if(r.opponent[0]==7)rivals.push_back(r.opponent);
    if(rivals.size()!=5125)throw runtime_error("queen pool");
    vector<string> logs(rivals.size());
    long long leaves=0;
    #pragma omp parallel for schedule(dynamic,1) reduction(+:leaves)
    for(int idx=0;idx<int(rivals.size());++idx){
        Board s=boardOf(mine,rivals[idx]);Menu l(s.left),r(s.right);
        ostringstream csv;
        for(int a=0;a<l.n;a++)for(int b=0;b<r.n;b++){
            int i=l.a[a],j=r.a[b];TreeStats stats;Floor low;
            branch(s,i,j,[&](Board& next,bool tie,bool miss){
                if(!next.left.active().hp||!next.right.active().hp||next.left.active().expel||next.right.active().expel)
                    throw runtime_error("unexpected replacement");
                auto line=second(next,stats,tie,miss,i>=10||j>=10);
                if(line.val<low.val)low=line;
            });
            leaves+=stats.leaves;
            csv<<idx<<','<<moveCode(s.left,i)<<','<<moveCode(s.right,j)<<','<<low.val<<','<<low.reply<<','
               <<stats.leaves<<','<<stats.ties<<','<<stats.miss<<','<<stats.swaps<<'\n';
        }
        logs[idx]=csv.str();
    }
    ofstream outFile(out+"queen_tree.csv");
    outFile<<"opponent,mine,enemy,floor,next,leaves,ties,miss,switches\n";
    for(auto& text:logs)outFile<<text;
    ofstream opponents(out+"queen_opponents.csv");
    opponents<<"lead,p2,p3,p4,p5,p6,opponent\n";
    for(int k=0;k<int(rivals.size());k++){dump(opponents,rivals[k]);opponents<<k<<'\n';}
    cout<<"two-turn branches "<<leaves<<endl;
}
