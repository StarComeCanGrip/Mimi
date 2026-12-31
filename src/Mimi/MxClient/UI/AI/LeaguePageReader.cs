using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MxClient.Core.Combat;

namespace MxClient.UI;

// Read only the visible Flash viewport. No clicks, external OCR, account IDs or saved images.
internal static class LeaguePageReader
{
    internal sealed record Rules(string Allowed,string Banned);
    internal static Rules Read(Bitmap screen,CombatCatalog catalog)
    {
        if(screen.Width<640 || screen.Height<360)throw new InvalidDataException("游戏窗口过小");
        using var page=new Bitmap(960,560);
        using(var g=Graphics.FromImage(page))
        {
            g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
            g.DrawImage(screen,new Rectangle(0,0,960,560),new Rectangle(0,0,screen.Width,screen.Height),GraphicsUnit.Pixel);
        }
        static int[] Mask(Bitmap b,int x,int y)
        {
            var rows=new int[17];
            for(int j=0;j<17;j++)for(int i=0;i<17;i++)
            {
                var c=b.GetPixel(x+i,y+j);
                if(c.R>210 && c.G>210 && c.B>210)rows[j]|=1<<i;
            }
            return rows;
        }
        using var font=new Font("宋体",17,FontStyle.Regular,GraphicsUnit.Pixel);
        using var tile=new Bitmap(24,24);
        using var dc=Graphics.FromImage(tile);
        dc.TextRenderingHint=TextRenderingHint.SingleBitPerPixelGridFit;
        var masks=new Dictionary<char,int[]>();
        int[] Glyph(char ch)
        {
            if(masks.TryGetValue(ch,out var m))return m;
            dc.Clear(Color.Black);
            TextRenderer.DrawText(dc,ch.ToString(),font,Point.Empty,Color.White,TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix);
            return masks[ch]=Mask(tile,0,0);
        }
        int Distance(int[] pixels,char ch)
        {
            int[] expected=Glyph(ch);
            int diff=0;
            for(int i=0;i<17;i++)diff+=System.Numerics.BitOperations.PopCount((uint)(pixels[i]^expected[i]));
            return diff;
        }
        // Locate the first row by an exact type label, then read complete rows from the same grid.
        var starts=AttrChart.Names.Select(x=>x[0]).Distinct().ToArray();
        var candidates=catalog.AllSpirits.Where(p=>p.Name.Length>0).Select(p=>p.Name).Distinct().ToArray();
        var letters=candidates.SelectMany(x=>x).Concat("、系："+string.Concat(AttrChart.Names)).Distinct().ToArray();
        var allowed=new List<string>();var bans=new List<string>();
        int x0=-1,y0=-1,best=16;
        for(int y=170;y<=202;y++)for(int x=270;x<=286;x++)
        {
            var cell=Mask(page,x,y);
            if(cell.All(row=>row==0))continue;
            foreach(char start in starts)
            {
                int score=Distance(cell,start);
                if(score>=best)continue;
                score+=Distance(Mask(page,x+17,y),AttrChart.Names.First(t=>t[0]==start).Length==1?'系':
                    AttrChart.Names.Where(t=>t[0]==start).Select(t=>t[1]).MinBy(ch=>Distance(Mask(page,x+17,y),ch)));
                if(score<best){best=score;x0=x;y0=y;}
            }
        }
        if(x0<0)throw new InvalidDataException("请打开系别排位赛的「本期禁赛宠物名单」，使用原始游戏缩放后重读。");
        for(int y=y0;y<=350;y+=21)
        {
            string line="";
            bool ended=false;
            for(int x=x0;x+17<=723;x+=17)
            {
                var cell=Mask(page,x,y);
                if(cell.All(n=>n==0)){ended=true;continue;}
                if(ended)throw new InvalidDataException("名单有空格或截断，请手工核对。");
                char match=letters.MinBy(c=>Distance(cell,c));
                if(Distance(cell,match)>4)throw new InvalidDataException("名单字形未识别完整，请按原始缩放重读或手动填写。");
                line+=match;
            }
            if(line.Length==0)break;
            var parts=line.Split("系：");
            if(parts.Length!=2 || !AttrChart.Names.Contains(parts[0]) || allowed.Contains(parts[0]))
                throw new InvalidDataException("未能完整识别开放属性。");
            allowed.Add(parts[0]);
            foreach(string name in parts[1].Split('、'))
            {
                if(!catalog.AllSpirits.Any(p=>p.Name==name && AttrChart.Name(p.Element)==parts[0]))
                    throw new InvalidDataException($"图鉴无法核对{parts[0]}系「{name}」，请手动核对。");
                bans.Add(name);
            }
        }
        if(allowed.Count!=3 || bans.Count!=bans.Distinct().Count())throw new InvalidDataException("名单不完整，请手工核对本期规则。");
        return new(string.Join("、",allowed),string.Join("、",bans));
    }
}
