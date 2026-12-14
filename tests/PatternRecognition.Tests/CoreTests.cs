using PatternRecognition.Core;

namespace PatternRecognition.Tests;

public class CoreTests
{
    private static HopfieldNetwork TrainAll() =>
        HopfieldNetwork.Train([.. StoredPatterns.All.Select(stored => stored.Pattern)]);

    [Fact]
    public void Undistorted_patterns_stay_unchanged()
    {
        foreach (NamedPattern stored in StoredPatterns.All)
        {
            var recall = new MetropolisRecall(TrainAll(), stored.Pattern);
            Assert.Equal(0, recall.Sweep().CountDifferences(stored.Pattern));
            Assert.Equal(1, recall.SweepCount);
        }
    }

    [Fact]
    public void Distorting_does_not_change_the_stored_pattern()
    {
        string before = StoredPatterns.A.Pattern.ToString();
        SpinPattern distorted = PatternNoise.Distort(StoredPatterns.A.Pattern, 50, new Random(1));
        Assert.NotEqual(before, distorted.ToString());
        Assert.Equal(before, StoredPatterns.A.Pattern.ToString());
    }

    [Fact]
    public void Damage_returns_a_copy_and_leaves_the_network_intact()
    {
        HopfieldNetwork network = TrainAll();
        HopfieldNetwork damaged = network.Damage(9000, new Random(1));
        Assert.Equal(1, network[0, 0]);
        Assert.True(CountZeros(damaged) > CountZeros(network));
    }

    [Fact]
    public void Invalid_input_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => SpinPattern.FromSpins(new int[99]));
        Assert.Throws<ArgumentException>(() => SpinPattern.FromSpins(new int[100]));
        Assert.Throws<ArgumentException>(() => SpinPattern.Parse("+++"));
        Assert.Throws<ArgumentException>(() => HopfieldNetwork.Train([]));
        Assert.Throws<ArgumentOutOfRangeException>(() => PatternNoise.Distort(StoredPatterns.A.Pattern, -1, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => StoredPatterns.A.Pattern[0, 10]);
    }

    private static int CountZeros(HopfieldNetwork network)
    {
        int zeros = 0;
        for (int from = 0; from < SpinPattern.CellCount; from++)
            for (int to = 0; to < SpinPattern.CellCount; to++)
                if (network[from, to] == 0) zeros++;
        return zeros;
    }
}