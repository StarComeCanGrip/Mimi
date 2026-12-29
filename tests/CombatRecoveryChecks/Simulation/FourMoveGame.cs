internal static class FourMoveGame
{
    // Check for a pure saddle, then solve each small zero-sum matrix by support enumeration.
    internal static double Equilibrium(ReadOnlySpan<double> m, Span<double> policy)
    {
        policy.Clear();
        double best = double.NegativeInfinity, upper = double.PositiveInfinity;
        int pick = 0;
        for (int i = 0; i < 4; i++)
        {
            double row = double.PositiveInfinity, col = double.NegativeInfinity;
            for (int j = 0; j < 4; j++) { row = Math.Min(row, m[i * 4 + j]); col = Math.Max(col, m[j * 4 + i]); }
            if (row > best) { pick = i; best = row; }
            upper = Math.Min(upper, col);
        }
        policy[pick] = 1;
        if (upper - best < 1e-7) return best;
        Span<double> eq = stackalloc double[20];
        Span<int> rows = stackalloc int[4], cols = stackalloc int[4];
        for (int n = 2; n <= 4; n++)
            for (int r = 1; r < 16; r++)
            {
                if (System.Numerics.BitOperations.PopCount((uint)r) != n) continue;
                int nr = 0;
                for (int i = 0; i < 4; i++) if ((r & (1 << i)) != 0) rows[nr++] = i;
                for (int c = 1; c < 16; c++)
                {
                    if (System.Numerics.BitOperations.PopCount((uint)c) != n) continue;
                    int nc = 0;
                    for (int i = 0; i < 4; i++) if ((c & (1 << i)) != 0) cols[nc++] = i;
                    for (int j = 0; j < n; j++)
                    {
                        eq[j] = 1;
                        for (int i = 1; i < n; i++) eq[i * 5 + j] = m[rows[j] * 4 + cols[i]] - m[rows[j] * 4 + cols[0]];
                        eq[j * 5 + n] = j == 0 ? 1 : 0;
                    }
                    if (!Reduce(eq, n)) continue;
                    double low = double.PositiveInfinity;
                    for (int i = 0; i < 4; i++)
                    {
                        double v = 0;
                        for (int j = 0; j < n; j++) v += m[rows[j] * 4 + i] * eq[j * 5 + n];
                        low = Math.Min(low, v);
                    }
                    if (low > best + 1e-7)
                    {
                        best = low; policy.Clear();
                        for (int i = 0; i < n; i++) policy[rows[i]] = Math.Max(0, eq[i * 5 + n]);
                    }
                }
            }
        return best;
    }
    private static bool Reduce(Span<double> eq, int n)
    {
        for (int i = 0; i < n; i++)
        {
            int k = i;
            for (int j = i + 1; j < n; j++) if (Math.Abs(eq[j * 5 + i]) > Math.Abs(eq[k * 5 + i])) k = j;
            if (Math.Abs(eq[k * 5 + i]) < 1e-8) return false;
            if (k != i) for (int j = i; j <= n; j++) (eq[i * 5 + j], eq[k * 5 + j]) = (eq[k * 5 + j], eq[i * 5 + j]);
            double d = eq[i * 5 + i];
            for (int j = i; j <= n; j++) eq[i * 5 + j] /= d;
            for (int row = 0; row < n; row++) if (row != i)
                {
                    double f = eq[row * 5 + i];
                    for (int j = i; j <= n; j++) eq[row * 5 + j] -= f * eq[i * 5 + j];
                }
        }
        for (int i = 0; i < n; i++) if (eq[i * 5 + n] < -1e-7 || eq[i * 5 + n] > 1.0000001) return false;
        return true;
    }

}
