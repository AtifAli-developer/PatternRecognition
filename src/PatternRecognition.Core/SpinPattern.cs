namespace PatternRecognition.Core;

/// <summary>An immutable 10×10 grid of spins, each +1 (on) or -1 (off).</summary>
public sealed class SpinPattern
{
    /// <summary>Number of rows and columns.</summary>
    public const int Size = 10;

    /// <summary>Total number of cells.</summary>
    public const int CellCount = Size * Size;

    private readonly int[] _spins;

    private SpinPattern(int[] spins) => _spins = spins;

    /// <summary>The spin at a row and column: +1 or -1.</summary>
    public int this[int row, int column]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegative(row);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, Size);
            ArgumentOutOfRangeException.ThrowIfNegative(column);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, Size);
            return _spins[row * Size + column];
        }
    }

    /// <summary>Creates a pattern from 100 spins in row order.</summary>
    public static SpinPattern FromSpins(ReadOnlySpan<int> spins)
    {
        if (spins.Length != CellCount)
            throw new ArgumentException($"Expected {CellCount} spins but got {spins.Length}.", nameof(spins));
        foreach (int spin in spins)
            if (spin is not (1 or -1))
                throw new ArgumentException($"Every spin must be +1 or -1, but one is {spin}.", nameof(spins));
        return new SpinPattern(spins.ToArray());
    }

    /// <summary>Creates a pattern from ten rows of text, where '+' is on and '.' is off.</summary>
    public static SpinPattern Parse(params string[] rows)
    {
        if (rows.Length != Size || rows.Any(row => row.Length != Size))
            throw new ArgumentException($"Expected {Size} rows of {Size} characters.", nameof(rows));
        return FromSpins(string.Concat(rows).Select(cell => cell switch
        {
            '+' => 1,
            '.' => -1,
            _ => throw new ArgumentException($"Unexpected character '{cell}'; use '+' or '.'.", nameof(rows)),
        }).ToArray());
    }

    /// <summary>Copies the spins, in row order, into a new array.</summary>
    public int[] ToSpins() => (int[])_spins.Clone();

    /// <summary>Counts the cells that differ from another pattern.</summary>
    public int CountDifferences(SpinPattern other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return _spins.Zip(other._spins).Count(pair => pair.First != pair.Second);
    }

    /// <summary>The pattern as ten lines of '+' and '.'.</summary>
    public override string ToString() => string.Join(Environment.NewLine,
        _spins.Select(spin => spin == 1 ? '+' : '.').Chunk(Size).Select(row => new string(row)));
}