using PatternRecognition.Core;

namespace PatternRecognition.Tests;

public class PatternMatcherTests
{
    [Fact]
    public void Every_stored_pattern_is_identified_as_itself()
    {
        foreach (NamedPattern stored in StoredPatterns.All)
        {
            IReadOnlyList<PatternMatch> ranking = PatternMatcher.Rank(stored.Pattern, StoredPatterns.All);
            Assert.Equal(new PatternMatch(stored.Name, 100), ranking[0]);
            Assert.True(ranking[1].MatchingCells < 100);
            Assert.Equal(5, ranking.Count);
        }
    }

    [Fact]
    public void Wrong_cells_lower_the_match()
    {
        int[] spins = StoredPatterns.H.Pattern.ToSpins();
        spins[0] = -spins[0];
        spins[99] = -spins[99];
        PatternMatch best = PatternMatcher.Rank(SpinPattern.FromSpins(spins), StoredPatterns.All)[0];
        Assert.Equal("H", best.Name);
        Assert.Equal(98, best.Percent);
    }
}
