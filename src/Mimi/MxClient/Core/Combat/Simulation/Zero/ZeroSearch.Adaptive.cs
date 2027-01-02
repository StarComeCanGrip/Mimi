using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal partial class ZeroSearch
{
    // One budget for a simultaneous-move tree. The base search is identical to
    // fixed PUCT. Later batches keep its children, chance splits and backups.
    protected sealed class AdaptiveTree
    {
        public const int MaxDepth=32,MaxFactor=4;
        private readonly int basis,limit;
        private readonly bool left,both;
        private int target,stable;
        public AdaptiveTree(int basis,bool left=true,bool both=false,int factor=MaxFactor)
        {
            if(basis<1 || basis>int.MaxValue/MaxFactor)throw new ArgumentOutOfRangeException(nameof(basis));
            this.basis=target=basis;
            if(factor<1 || factor>MaxFactor)throw new ArgumentOutOfRangeException(nameof(factor));
            limit=basis*factor;
            this.left=left;
            this.both=both;
        }
        public int BaseMove {get;private set;}
        public int Committed {get;private set;}
        public int CompletedVisits {get;private set;}
        public int Deepest {get;private set;}
        public int DepthLimit=>target==basis?SearchDepth:MaxDepth;
        private int lastA,lastB;
        private (double Sum,int Count)[]? replies;
        private double[]? qa,qb;

        public void ObserveDepth(int depth)=>Deepest=Math.Max(Deepest,depth);

        // Called after a complete traversal, never half way through a backup.
        public bool Continue(Node root)
        {
            if(root.LimitedVisits!=0 && root.Visits>=basis)return false;
            if(root.Visits<target)return true;
            int a=Choose(root.A),b=Choose(root.B);
            Committed=left?a:b;
            CompletedVisits=root.Visits;
            if(target==basis)BaseMove=Committed;
            else if(((both || left) && a!=lastA) || ((both || !left) && b!=lastB))stable=0;
            else stable++;
            lastA=a;
            lastB=b;
            // Ignore forced actions on the deciding side. In self-play either
            // player may need more evidence, including a mandatory replacement.
            bool Close(Arm[] arms)
            {
                if(arms.Length<2)return false;
                int top=0,next=0;
                foreach(var x in arms)
                    if(x.Visits>top){next=top;top=x.Visits;}
                    else next=Math.Max(next,x.Visits);
                return top<=.8*root.Visits && (stable<2 || top-next<.25*root.Visits);
            }
            if(target>=limit ||
                !(((left || both) && Close(root.A)) || ((!left || both) && Close(root.B))))return false;
            target+=Math.Min(limit-target,Math.Max(1,basis/2));
            return true;
        }

        public void Record(Node root,Arm a,Arm b,double score)
        {
            if(root.A.Length<2 || root.B.Length<2)return;
            replies??=new (double,int)[root.A.Length*root.B.Length];
            ref var cell=ref replies[Array.IndexOf(root.A,a)*root.B.Length+Array.IndexOf(root.B,b)];
            cell.Sum+=score;
            cell.Count++;
        }

        public (Arm A,Arm B) Select(Node node,int depth,Random rng)
        {
            if(depth!=0 || target==basis)
                return (Pick(node.A,node.Visits,rng),Pick(node.B,node.Visits,rng));
            // Compare all actions against the same empirical mix of replies.
            // Sparse action pairs shrink toward the arm mean. Neither side
            // may observe the action just chosen by its opponent.
            if(replies!=null && (qa==null || node.Visits%16==0))
            {
                qa??=new double[node.A.Length];
                qb??=new double[node.B.Length];
                Array.Clear(qa);
                Array.Clear(qb);
                for(int i=0;i<node.A.Length;i++)
                for(int j=0;j<node.B.Length;j++)
                {
                    var (sum,count)=replies[i*node.B.Length+j];
                    if(count==0)continue;
                    var a=node.A[i];var b=node.B[j];
                    qa[i]+=b.Visits*(sum-count*a.Sum/a.Visits)/(count+4)/node.Visits;
                    qb[j]+=a.Visits*(-sum-count*b.Sum/b.Visits)/(count+4)/node.Visits;
                }
            }
            return (SelectSide(node.A,qa,node.Visits,rng),SelectSide(node.B,qb,node.Visits,rng));
        }
        private static Arm SelectSide(Arm[] arms,double[]? correction,int visits,Random rng)
        {
            if(arms.Length==1)return arms[0];
            double best=double.NegativeInfinity,scale=1.65*Math.Sqrt(1+visits);
            int ties=0,pick=0;
            for(int i=0;i<arms.Length;i++)
            {
                var arm=arms[i];
                double prior=.95*arm.Prior+.05/arms.Length;
                double score=arm.Visits==0 ? double.PositiveInfinity :
                    arm.Sum/arm.Visits+(correction?[i]??0)+scale*prior/(1+arm.Visits);
                if(score>best){best=score;pick=i;ties=1;}
                else if(score==best && rng.Next(++ties)==0)pick=i;
            }
            return arms[pick];
        }
    }
}
