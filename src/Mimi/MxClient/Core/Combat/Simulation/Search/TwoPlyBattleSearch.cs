using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
namespace MxClient.Core.Combat;

internal sealed record TwoPlyResult(string[] MineActions, string[] RivalActions, double[,] Opening,
    string[] ContinuationPlans, int EvaluatedLeaves, int RootMinIndex, int RootReplyIndex, double Value, int[] Commands)
{
    internal string Summary() => $"两回合稳健搜索：首回合 {MineActions[RootMinIndex]}，对手最坏回应 {RivalActions[RootReplyIndex]}，"+
        $"第二回合分支 {ContinuationPlans[RootMinIndex*RivalActions.Length+RootReplyIndex]}，"+
        $"最差收益 {Value:0.0}，次轮组合数 {EvaluatedLeaves}。";
}

internal static class TwoPlyBattleSearch
{
    internal static string Name(int action, BattleState state, bool mine, CombatCatalog catalog)
    {
        if(action>=0) return action==0?"等待":catalog.Skill((uint)action)?.Name??action.ToString();
        var member=(mine?state.MySpirits:state.RivalSpirits).First(p=>p.Index==-action);
        return $"换到#{member.Index} {catalog.Spirit(member.Id)?.Name}";
    }

    internal static TwoPlyResult Search(BattleSimulation initial, CombatCatalog catalog, CudaSearch? cuda=null, CancellationToken token=default, int[]? allowed=null)
    {
        initial.PrepareOutlook(token);
        bool replacing=initial.State.MyActive!.Died || initial.State.RivalActive!.Died;
        int[] mine=initial.LegalActions(true), rival=initial.LegalActions(false);
        if(allowed!=null) mine=mine.Where(allowed.Contains).ToArray();
        if(mine.Length==0 || rival.Length==0) throw new InvalidOperationException("无合法动作");
        var values=new double[mine.Length,rival.Length];
        double baseline=initial.Score();
        var plans=new string[mine.Length*rival.Length];
        var matrices=new List<double[,]>();
        var labels=new List<string>();
        var groups=new List<(int Cell,int Start,int Rows,int Cols,string[] Prefix)>();
        var orders=new List<(int Cell,int Start,int End)>();
        int leaves=0;

        BattleSimulation Step(BattleSimulation parent,int a,int b,bool win=true,int refund=0)
        {
            token.ThrowIfCancellationRequested();
            var branch=parent.Fork();
            branch.WinTie=win;
            branch.RefundCase=refund;
            branch.Advance(a,b);
            return branch;
        }
        void LastTurn(BattleSimulation parent)
        {
            int[] rows=parent.LegalActions(true),cols=parent.LegalActions(false);
            var table=new double[rows.Length,cols.Length];
            for(int i=0;i<rows.Length;i++) for(int j=0;j<cols.Length;j++)
            {
                var leaf=Step(parent,rows[i],cols[j]);
                double v=leaf.Score();
                if(leaf.Tied) v=(v+Step(parent,rows[i],cols[j],false).Score())/2;
                table[i,j]=Math.Round(v-baseline,2);
                leaves++;
            }
            var (x,y,_)=PureIndices(table);
            labels.Add($"{Name(rows[x],parent.State,true,catalog)} / {Name(cols[y],parent.State,false,catalog)}");
            matrices.Add(table);
        }
        void Expand(BattleSimulation after,int cell)
        {
            int start=matrices.Count;
            if(after.Unresolved || after.State.MySpirits.All(q=>q.Died) || after.State.RivalSpirits.All(q=>q.Died))
            {
                matrices.Add(new double[,]{{after.Score()-baseline}});
                labels.Add(after.Unresolved?"效果未定，分支止于施放":"已结束"); leaves++;
                groups.Add((cell,start,1,1,[""]));
            }
            else if(after.State.MyActive!.Died || after.State.RivalActive!.Died)
            {
                var rows=after.LegalActions(true);var cols=after.LegalActions(false);
                var prefix=new List<string>();
                foreach(int x in rows) foreach(int y in cols)
                {
                    prefix.Add($"补位 {Name(x,after.State,true,catalog)} / {Name(y,after.State,false,catalog)}，");
                    LastTurn(Step(after,x,y));
                }
                groups.Add((cell,start,rows.Length,cols.Length,prefix.ToArray()));
            }
            else
            {
                LastTurn(after);
                groups.Add((cell,start,1,1,[""]));
            }
        }
        for(int i=0;i<mine.Length;i++) for(int j=0;j<rival.Length;j++)
        {
            int cell=i*rival.Length+j;
            var after=Step(initial,mine[i],rival[j]);
            if(replacing)
            {
                var sub=Search(after,catalog,cuda,token);
                leaves+=sub.EvaluatedLeaves;
                values[i,j]=sub.Value+after.Score()-baseline;
                plans[cell]=sub.MineActions[sub.RootMinIndex]+" / "+sub.RivalActions[sub.RootReplyIndex];
                continue;
            }
            void ExpandDraw(BattleSimulation first,int draw)
            {
                Expand(first,cell);
                if(first.Tied) Expand(Step(initial,mine[i],rival[j],false,draw),cell);
                orders.Add((cell,groups.Count-(first.Tied?2:1),groups.Count));
            }
            ExpandDraw(after,0);
            for(int k=after.RefundMask;k>0;k=(k-1)&after.RefundMask)
                ExpandDraw(Step(initial,mine[i],rival[j],true,k),k);
        }
        var child=cuda?.EvaluateTreeMatrices(matrices.ToArray())??matrices.Select(PureValue).ToArray();
        for(int k=0;k<child.Length;k++)
            if(!double.IsFinite(child[k]) || Math.Abs(child[k]-PureValue(matrices[k]))>.006)
                throw new InvalidOperationException("CUDA 与 CPU 第二回合矩阵不一致");
        (double Value,string Label) ResolveGroup(int index)
        {
            var g=groups[index];
            var sub=new double[g.Rows,g.Cols];
            for(int x=0;x<g.Rows;x++) for(int y=0;y<g.Cols;y++) sub[x,y]=child[g.Start+x*g.Cols+y];
            var (x1,y1,v)=PureIndices(sub);
            int k=x1*g.Cols+y1;
            return (v,g.Prefix[k]+labels[g.Start+k]);
        }
        foreach(var g in orders)
        {
            var (v,label)=ResolveGroup(g.Start);
            if(g.End-g.Start==2)
            {
                var second=ResolveGroup(g.Start+1);
                v=(v+second.Value)/2;
                label=$"同速我先 {label}，敌先 {second.Label}";
            }
            ref double value=ref values[g.Cell/rival.Length,g.Cell%rival.Length];
            if(plans[g.Cell]==null || v<value)
            {
                value=v;
                plans[g.Cell]=label;
            }
        }
        var (row,column,best) = PureIndices(values);
        var openingNames=mine.Select(a=>Name(a,initial.State,true,catalog)).ToArray();
        var rivalNames=rival.Select(a=>Name(a,initial.State,false,catalog)).ToArray();
        return new(openingNames,rivalNames,values,plans,leaves,row,column,best,mine);
    }

    private static double PureValue(double[,] matrix)
        => PureIndices(matrix).Value;

    private static (int Row,int Column,double Value) PureIndices(double[,] matrix)
    {
        double best=double.NegativeInfinity; int chosenRow=0;
        for(int i=0;i<matrix.GetLength(0);i++)
        {
            double worst=double.PositiveInfinity;
            for(int j=0;j<matrix.GetLength(1);j++) worst=Math.Min(worst,matrix[i,j]);
            if(worst>best){best=worst;chosenRow=i;}
        }
        int chosenColumn=0;
        for(int j=1;j<matrix.GetLength(1);j++)
            if(matrix[chosenRow,j]<matrix[chosenRow,chosenColumn]) chosenColumn=j;
        return(chosenRow,chosenColumn,best);
    }
}
