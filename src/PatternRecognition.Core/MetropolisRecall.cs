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
    private readonly int[] _fields;
    private readonly int[] _cellEnergies = new int[SpinPattern.CellCount];

    /// <summary>Prepares a recall that starts from a distorted pattern.</summary>
    public MetropolisRecall(HopfieldNetwork network, SpinPattern start)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentNullException.ThrowIfNull(start);
        _network = network;
        _spins = start.ToSpins();
        _fields = [.. Enumerable.Range(0, _spins.Length).Select(cell => network.Field(_spins, cell))];
        UpdateCellEnergies();
    }

    /// <summary>Number of sweeps done so far.</summary>
    public int SweepCount { get; private set; }

    /// <summary>The pattern as it is now.</summary>
    public SpinPattern Current => SpinPattern.FromSpins(_spins);

    /// <summary>The total interaction energy of the current pattern, counting each pair of cells once.</summary>
    public double Energy => _spins.Zip(_fields).Sum(cell => -cell.First * cell.Second) / 2.0;

    /// <summary>Cell energies from the most recent trial flip, as the original code keeps them.</summary>
    internal IReadOnlyList<int> CellEnergies => _cellEnergies;

    /// <summary>Tries to flip every cell once, in row order, and returns the resulting pattern.</summary>
    public SpinPattern Sweep()
    {
        for (int cell = 0; cell < _spins.Length; cell++)
        {
            int before = _cellEnergies[cell];
            Flip(cell);
            UpdateCellEnergies();

            // As in the original, the energies are not recalculated after a rejected flip, so the next
            // cell is compared with energies from the rejected state. Changing this changes the results.
            if (_cellEnergies[cell] - before >= 0)
                Flip(cell);
        }
        SweepCount++;
        return Current;
    }

    /// <summary>Flips one cell and corrects the fields, which is much faster than calculating them again.</summary>
    private void Flip(int cell)
    {
        _spins[cell] = -_spins[cell];
        for (int other = 0; other < _fields.Length; other++)
            if (other != cell)
                _fields[other] += 2 * _network[other, cell] * _spins[cell];
    }

    private void UpdateCellEnergies()
    {
        for (int cell = 0; cell < _cellEnergies.Length; cell++)
            _cellEnergies[cell] = -_spins[cell] * _fields[cell];
    }
}