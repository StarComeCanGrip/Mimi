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

internal static class MirrorSearch
{
    internal static bool Has(int mask, int slot) => (mask & (1 << slot)) != 0;
    internal static int First(int mask) => System.Numerics.BitOperations.TrailingZeroCount((uint)mask);

    // Fill disabled actions with copies of the first legal one and fold the weights back.
    internal static double Solve(Span<double> matrix, int rows, int cols, Span<double> policy)
    {
        if ((rows & cols) == 15) return FourMoveGame.Equilibrium(matrix,policy);
        int r = First(rows), c = First(cols);
        for (int i=0;i<4;i++)
            for (int j=0;j<4;j++)
                if (!Has(rows,i) || !Has(cols,j))
                    matrix[4*i+j] = matrix[4*(Has(rows,i)?i:r)+(Has(cols,j)?j:c)];
        double v = FourMoveGame.Equilibrium(matrix,policy);
        for (int i=0;i<4;i++)
            if (!Has(rows,i)) { policy[r]+=policy[i]; policy[i]=0; }
        return v;
    }

    internal static string Plan(string[] names, double[] p) => string.Join(" ",Enumerable.Range(0,4)
        .Where(i=>p[i]>=.005).Select(i=>$"{names[i]}{p[i]:P0}"));
}
