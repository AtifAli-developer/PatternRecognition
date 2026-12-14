namespace PatternRecognition.Core;

/// <summary>The network's memory: one interaction weight (J) for every pair of cells.</summary>
public sealed class HopfieldNetwork
{
    private const int N = SpinPattern.CellCount;
    private readonly int[,] _weights;

    private HopfieldNetwork(int[,] weights) => _weights = weights;

    /// <summary>The weight from one cell to another, with cells numbered in row order.</summary>
    public int this[int from, int to] => _weights[from, to];

    /// <summary>Builds the weights that store the given patterns.</summary>
    public static HopfieldNetwork Train(IReadOnlyCollection<SpinPattern> patterns)
    {
        ArgumentNullException.ThrowIfNull(patterns);
        if (patterns.Count == 0)
            throw new ArgumentException("At least one pattern is needed.", nameof(patterns));

        var weights = new int[N, N];
        foreach (SpinPattern pattern in patterns)
        {
            int[] spins = pattern.ToSpins();
            for (int a = 0; a < N; a++)
                for (int b = 0; b < N; b++)
                    weights[a, b] += spins[a] * spins[b];
        }

        // Integer division is deliberate. It keeps only the weights that every pattern agrees on.
        // Without it H, A and Robot are recalled more often, but B and C get much worse.
        for (int a = 0; a < N; a++)
            for (int b = 0; b < N; b++)
                weights[a, b] /= patterns.Count;

        return new HopfieldNetwork(weights);
    }

    /// <summary>
    /// Returns a copy in which a randomly picked weight was set to zero <paramref name="picks"/> times.
    /// Weights can be picked more than once, so 9,000 picks remove about 59% of them.
    /// </summary>
    public HopfieldNetwork Damage(int picks, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(picks);
        ArgumentNullException.ThrowIfNull(random);

        var weights = (int[,])_weights.Clone();
        for (int k = 0; k < picks; k++)
            weights[random.Next(0, N), random.Next(0, N)] = 0;
        return new HopfieldNetwork(weights);
    }

    /// <summary>The interaction energy of one cell with all the others.</summary>
    internal int CellEnergy(int[] spins, int cell)
    {
        int sum = 0;
        for (int other = 0; other < N; other++)
            if (other != cell)
                sum += _weights[cell, other] * spins[cell] * spins[other];
        return -sum;
    }
}