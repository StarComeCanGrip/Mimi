using System;
using System.Linq;

namespace MxClient.Core.Combat;

// PP in displayed slot order. Selection is simultaneous, so a later drain never
// invalidates an already selected action in the baseline model.
internal record struct MirrorStock(int A, int B, int C, int D)
{
    public readonly int this[int i] => i switch { 0 => A, 1 => B, 2 => C, 3 => D, _ => 0 };
    public readonly int Ready => (A > 0 ? 1 : 0) | (B > 0 ? 2 : 0) | (C > 0 ? 4 : 0) | (D > 0 ? 8 : 0);
    public void Change(int i, int delta, MirrorStock max)
    {
        int n = Math.Clamp(this[i] + delta, 0, max[i]);
        switch (i) { case 0: A=n; break; case 1: B=n; break; case 2: C=n; break; case 3: D=n; break; }
    }
    public void All(int delta, MirrorStock max, int except = -1)
    {
        for (int i=0;i<4;i++) if (i!=except) Change(i,delta,max);
    }
    public readonly int LowestExcept(int except)
    {
        int best = -1;
        for (int i=0;i<4;i++) if (i!=except && (best<0 || this[i]<this[best])) best=i;
        return best;
    }
    public override readonly string ToString() => $"{A}/{B}/{C}/{D}";
}
