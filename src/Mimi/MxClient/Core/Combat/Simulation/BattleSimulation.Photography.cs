using System;
using System.Collections.Generic;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // 论坛 152843 / 271 楼。相册跟宠物走，只有相纸每次登场重置。
    // 值类型避免两个搜索分支共享照片。完美照片按技能编号去重，不按对手阵位。
    private struct PhotoAlbum
    {
        private int one,two,three,four;
        internal int Paper,Ghosts,Count;
        internal readonly bool Full=>Count==4;
        internal readonly bool Contains(int id)=>id>0 && (id==one || id==two || id==three || id==four);
        internal readonly bool Matches(SpiritState t)
        {
            foreach(ushort id in t.SkillIds)if(Contains(id))return true;
            return false;
        }
        internal void Advance(bool power,int enemy)
        {
            if(power)
            {
                if(Full && Ghosts>0)Ghosts--;
                return;
            }
            if(Paper==0)return;
            Paper--;
            if(Full)Ghosts=Math.Min(6,Ghosts+2);
            else if(enemy>0)
            {
                if(Contains(enemy))Ghosts=Math.Min(6,Ghosts+1);
                else switch(++Count)
                {
                    case 1:one=enemy;break;
                    case 2:two=enemy;break;
                    case 3:three=enemy;break;
                    case 4:four=enemy;Ghosts=Math.Min(6,Ghosts+2);break;
                }
            }
        }
    }

    private static bool NoPhotoField(int field)=>field is 0 or 21 or 100;

    private void PhotoMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool miss,bool follow)
    {
        ref var album=ref Fx(p).Ladder.Photos;
        var cast=new MoveEffects(this,p,t,m,miss);
        if(miss)
        {
            if(m.Id==3970)Fx(p).Ladder.Visit.PhotoCut=false;
            if(m.Id==3969)GrantImmunity(p,m.Id,1);
            return;
        }
        switch(m.Id)
        {
            case 3968:
                cast.Protect(6,album.Full);
                Heal(p,p.MaxHp*45/100);
                break;
            case 3969:
                bool field=Field is not (0 or 100);
                // R46 先清掉对方刚开的乐园，保留三张残影的增疗，213×1.06=225。
                if(field)SetField(21,4);
                Heal(p,p.MaxHp*(field?30:20)/100);
                GrantImmunity(p,m.Id,2);
                if(field)cast.Delete();
                if(enemy>0 && Fx(t).Previous>0 && enemy!=Fx(t).Previous)
                {
                    Fx(t).Ladder.Visit.PhotoCost=true;
                    t.ExtraPp=true;
                }
                cast.Fixed(30*album.Count+15*album.Ghosts);
                if(album.Full)Slot(t,enemy,-2);
                break;
            case 3970:
                GrantImmunity(p,m.Id,1);
                // R37、R43 抓拍先手时扣的是对方已出过的招，R26、R45 后手才扣本回合招。
                // 拍照和必暴仍按本回合选招独立判定。
                // R23 对手选择换宠，没有本回合技能，不能回溯扣知己知彼。
                if(enemy>0)Slot(t,Fx(t).LastActive,-3);
                if(album.Count>=2)Up(p,2);
                if(album.Contains(enemy) && Fx(t).Ladder.Visit.NoCrit==0)Fx(p).Critical=true;
                // R43 游灵两只，每段减70。242+70=312，追加 floor(312×40%)-70=54。
                if(album.Matches(t))cast.PowerWithFixedHits(1,40,200);
                else cast.Hit();
                if(album.Ghosts>=2)Heal(p,60);
                Fx(p).Ladder.Visit.PhotoCut=album.Ghosts>=4;
                break;
            case 3971 when follow:
                int active=Fx(p).LastActive;
                if(active==3969)cast.Fixed(Math.Min(150,t.MaxHp/5));
                if(active==3970)Clear(t,true);
                if(!t.Died)cast.Hit(active==3968?20*album.Count:0);
                break;
            case 3971:
                Curse(t);
                // R18 后手时对方已重复出招，R57 先手时对方尚未出招，只群删一次。
                cast.Delete(enemy>0 && Fx(t).LastActiveRound==State.Round+1 && enemy==Fx(t).Previous?2:1);
                cast.Refund();
                if(NoPhotoField(Field))cast.Repeat(2);
                cast.Hit();
                break;
        }
    }

    private void FinishPhoto(SpiritState p,CombatSkill m,int enemy)
    {
        ref var a=ref Fx(p).Ladder;
        ref var album=ref a.Photos;
        // 18:30 R17 先回 50 再拍第一张；R35、R56 分别为 255、275，
        // 对应 250 × 1.02、250 × 1.10。论坛写 260，暂依两次实测。
        if(a.Visit.PhotoEntry && m.Id!=3968)Heal(p,Math.Min(250,50+80*album.Count));
        a.Visit.PhotoEntry=false;
        if(!Talent(p,131) || p.Died)return;
        bool power=m.DamageType is 1 or 2;
        if(power && album.Full && album.Ghosts>0)OtherPp(p,(int)m.Id,1);
        album.Advance(power,enemy==399 && Fx(p==Mine?Rival:Mine).Ladder.Visit.SecondStrike?0:enemy);
        if(album.Full)p.ImmuneDebuff=true;
        p.Hp=(ushort)Math.Min(p.MaxHp,p.Hp+album.Paper);
    }

    private void RestorePhoto(SpiritState p,SpiritState t,SimEvent e,Stack<SimEvent> later)
    {
        ref var a=ref Fx(p).Ladder;
        a.Visit.PhotoEntry=false;
        a.Visit.PhotoGuard=a.Photos.Matches(t);
        a.Visit.PhotoCut=e.Move==3970 && !e.Missed && a.Photos.Ghosts>=4;
        if(!Talent(p,131))return;
        // 后手技能可能在稍后的事件才可见。只查同一回合，续段不占相纸。
        int enemy=e.EarlierOpponentCast()?.Move??0;
        if(enemy==0 && !Attack(e.Move))
            foreach(var next in later)
            {
                if(next.Round!=e.Round)break;
                if(next.Mine!=e.Mine && !next.Follow && next.Actor==e.Target && next.Move>0)
                {enemy=next.Move;break;}
            }
        a.Photos.Advance(Attack(e.Move),enemy);
        if(e.Move==3969 && !e.Missed && t.ExtraPp)Fx(t).Ladder.Visit.PhotoCost=true;
    }
}
