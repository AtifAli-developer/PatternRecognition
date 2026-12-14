namespace PatternRecognition.Core;

/// <summary>Distorts patterns with random spins.</summary>
public static class PatternNoise
{
    /// <summary>
    /// Picks a random cell <paramref name="picks"/> times and gives it a random spin. Cells can be picked
    /// more than once and may keep their old spin, so fewer cells than <paramref name="picks"/> change.
    /// </summary>
    public static SpinPattern Distort(SpinPattern pattern, int picks, Random random)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentOutOfRangeException.ThrowIfNegative(picks);
        ArgumentNullException.ThrowIfNull(random);

        int[] spins = pattern.ToSpins();
        for (int k = 0; k < picks; k++)
        {
            // The order of these random calls matches the original code, so equal seeds give equal noise.
            int row = random.Next(0, SpinPattern.Size);
            int column = random.Next(0, SpinPattern.Size);
            spins[row * SpinPattern.Size + column] = random.NextDouble() < 0.5 ? 1 : -1;
        }
        return SpinPattern.FromSpins(spins);
    }
}