// A CUDA leaf encodes status, rounds played and the score in fifths.
// Reduce children in script order. When tied, average both orders before
// solving the simultaneous-choice matrix. Ignore PP failures only at the
// exact node where they first occur.
internal static class CudaMatrix
{
    internal static double Reduce(uint[] results,int offset,int depth,int total,Span<double> policy,
        bool tied=false,double[]? show=null)
    {
        int bits=tied?5:4;
        int stride=1<<(bits*(depth-1));
        Span<double> matrix=stackalloc double[16],sub=stackalloc double[4];
        matrix.Clear();
        int rows=15,cols=15;
        for(int n=0;n<(1<<bits);n++)
        {
            int k=offset+n*stride;
            uint leaf=results[k];
            int status=(int)(leaf>>24),last=(int)(leaf>>16)&255;
            if (status>=4 && last==total-depth)
            {
                if (status is 4 or 6) rows&=~(1<<((n&15)/4));
                if (status is 5 or 6) cols&=~(1<<(n%4));
                continue;
            }
            double v=depth==1 || status is >0 and <4 && last<=total-depth+1
                ? ((int)(leaf&65535)-32768)/5.0 : Reduce(results,k,depth-1,total,sub,tied);
            matrix[n&15]+=tied?v*.5:v;
        }
        if(rows==0 || cols==0) return rows==cols?0:rows==0?-900:900;
        var value=MirrorSearch.Solve(matrix,rows,cols,policy);
        if (show!=null) matrix.CopyTo(show);
        return value;
    }
}
