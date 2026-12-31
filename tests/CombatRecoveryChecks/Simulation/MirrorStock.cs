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
