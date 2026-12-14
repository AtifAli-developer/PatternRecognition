namespace PatternRecognition.Core;

/// <summary>How closely a pattern matches one stored pattern.</summary>
public sealed record PatternMatch(string Name, int MatchingCells)
{
    /// <summary>Matching cells as a percentage of all cells.</summary>
    public double Percent => 100.0 * MatchingCells / SpinPattern.CellCount;
}

/// <summary>Identifies a pattern by comparing it with the stored ones.</summary>
public static class PatternMatcher
{
    /// <summary>Compares a pattern with every stored pattern, closest first.</summary>
    public static IReadOnlyList<PatternMatch> Rank(SpinPattern pattern, IEnumerable<NamedPattern> stored)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentNullException.ThrowIfNull(stored);
        return [.. stored
            .Select(item => new PatternMatch(item.Name, SpinPattern.CellCount - pattern.CountDifferences(item.Pattern)))
            .OrderByDescending(match => match.MatchingCells)];
    }
}
