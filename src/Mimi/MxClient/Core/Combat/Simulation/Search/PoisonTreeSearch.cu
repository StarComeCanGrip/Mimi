// The shared C# engine produces one small continuation matrix per
// first-round action pair. CUDA evaluates every matrix's pure maximin value.
extern "C" __global__ void tree_minimax(const int* matrices, int* values,
                                         int count, int stride, int side) {
    int index = blockIdx.x;
    if (index >= count) return;
    const int* matrix = matrices + index * stride;
    int rows = matrix[0];
    int cols = matrix[1];
    __shared__ int row_min[16];
    int row = threadIdx.x;
    if (row < rows) {
        int worst = 2147483647;
        for (int col = 0; col < cols; ++col) {
            int value = matrix[2 + row * side + col];
            if (value < worst) worst = value;
        }
        row_min[row] = worst;
    }
    __syncthreads();
    if (row == 0) {
        int best = -2147483647;
        for (int r = 0; r < rows; ++r) if (row_min[r] > best) best = row_min[r];
        values[index] = best;
    }
}

// Keeps CudaSearch's common loader signature available for existing callers.
extern "C" __global__ void search(const int*, unsigned int*, long long,
                                   int, int, int, int, int) {}

// Exact reserve exposure for a whole side, indexed by usable opposing
// pets, available responders and one arbitrary four-slot PP mask change.
// Index zero of the variation dimension uses the live masks unchanged.
extern "C" __global__ void reserve_exposure(const double* table, double* scores,
                                            int actors, int foes, int count) {
    int key = blockIdx.x * blockDim.x + threadIdx.x;
    if (key >= count) return;
    int enemies = key & ((1 << foes) - 1);
    int alive = (key >> foes) & ((1 << actors) - 1);
    int change = (key >> (actors + foes)) - 1;
    double cost = 0.0, largest[6] = {};
    for (int j = 0; j < foes; ++j) {
        if (!(enemies & (1 << j))) continue;
        double best = 0.0, backup = 0.0;
        int owner = 0;
        for (int i = 0; i < actors; ++i) {
            if (!(alive & (1 << i))) continue;
            int mask = change >= 0 && (change >> 4) == i ? change & 15 : (int)table[i];
            double v = table[6 + (i*foes + j)*16 + mask];
            if (v > best) { backup = best; best = v; owner = i; }
            else if (v > backup) backup = v;
        }
        double gap = (best - backup)*0.5;
        if (gap > largest[owner]) largest[owner] = gap;
        cost += (120.0 - best) + gap;
    }
    for (int i = 0; i < actors; ++i) cost -= largest[i];
    scores[key] = cost;
}
