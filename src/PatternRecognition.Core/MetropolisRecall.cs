namespace PatternRecognition.Core;

/// <summary>
/// Recovers a stored pattern from a distorted one by flipping cells and keeping the flips that lower
/// the interaction energy. This is the Metropolis algorithm at zero temperature: a flip that does not
/// lower the energy is always rejected.
/// </summary>
public sealed class MetropolisRecall
{
    private readonly HopfieldNetwork _network;
    private readonly int[] _spins;
    private readonly int[] _cellEnergies = new int[SpinPattern.CellCount];

    /// <summary>Prepares a recall that starts from a distorted pattern.</summary>
    public MetropolisRecall(HopfieldNetwork network, SpinPattern start)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(start);
        _network = network;
        _spins = start.ToSpins();
        UpdateCellEnergies();
    }

    /// <summary>Number of sweeps done so far.</summary>
    public int SweepCount { get; private set; }

    /// <summary>The pattern as it is now.</summary>
    public SpinPattern Current => SpinPattern.FromSpins(_spins);

    /// <summary>Cell energies from the most recent trial flip, as the original code keeps them.</summary>
    internal IReadOnlyList<int> CellEnergies => _cellEnergies;

    /// <summary>Tries to flip every cell once, in row order, and returns the resulting pattern.</summary>
    public SpinPattern Sweep()
    {
        for (int cell = 0; cell < _spins.Length; cell++)
        {
            int before = _cellEnergies[cell];
            _spins[cell] = -_spins[cell];
            UpdateCellEnergies();

            // As in the original, the energies are not recalculated after a rejected flip, so the next
            // cell is compared with energies from the rejected state. Changing this changes the results.
            if (_cellEnergies[cell] - before >= 0)
                _spins[cell] = -_spins[cell];
        }
        SweepCount++;
        return Current;
    }

    private void UpdateCellEnergies()
    {
        for (int cell = 0; cell < _cellEnergies.Length; cell++)
            _cellEnergies[cell] = _network.CellEnergy(_spins, cell);
    }
}