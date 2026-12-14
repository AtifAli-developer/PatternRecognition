using System.Text.Json;
using PatternRecognition.Core;

namespace PatternRecognition.Tests;

/// <summary>
/// Checks the new code against results recorded from the original application
/// (see tools/LegacyRecorder). Every weight, cell and energy must be the same.
/// </summary>
public class LegacyEquivalenceTests
{
    private sealed record LegacyRun(
        string Pattern, int Noise, int NoiseSeed, int Damage, int DamageSeed,
        uint WeightHash, string[] Stages, int[][] Energies);

    [Theory]
    [InlineData("legacy-intact.json", 0)]
    [InlineData("legacy-damaged.json", 9000)]
    public void Every_recorded_run_is_reproduced_exactly(string file, int expectedDamage)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Reference", file);
        LegacyRun[] runs = JsonSerializer.Deserialize<LegacyRun[]>(File.ReadAllText(path), JsonSerializerOptions.Web)!;
        Assert.Equal(120, runs.Length);

        foreach (LegacyRun run in runs)
        {
            string label = $"{run.Pattern}, noise {run.Noise}, seed {run.NoiseSeed}";
            Assert.Equal(expectedDamage, run.Damage);
            Assert.Equal(4, run.Stages.Length);
            Assert.Equal(3, run.Energies.Length);

            HopfieldNetwork network = HopfieldNetwork
                .Train([.. StoredPatterns.All.Select(stored => stored.Pattern)])
                .Damage(run.Damage, new Random(run.DamageSeed));
            Assert.True(run.WeightHash == Hash(network), $"Weights differ: {label}");

            SpinPattern original = StoredPatterns.All.Single(stored => stored.Name == run.Pattern).Pattern;
            SpinPattern distorted = PatternNoise.Distort(original, run.Noise, new Random(run.NoiseSeed));
            Assert.True(run.Stages[0] == Flatten(distorted), $"Distorted pattern differs: {label}");

            var recall = new MetropolisRecall(network, distorted);
            for (int sweep = 1; sweep < run.Stages.Length; sweep++)
            {
                SpinPattern result = recall.Sweep();
                Assert.True(run.Stages[sweep] == Flatten(result), $"Sweep {sweep} differs: {label}");
                Assert.True(run.Energies[sweep - 1].SequenceEqual(recall.CellEnergies), $"Energies after sweep {sweep} differ: {label}");
            }
        }
    }

    private static string Flatten(SpinPattern pattern) =>
        string.Concat(pattern.ToSpins().Select(spin => spin == 1 ? '+' : '.'));

    private static uint Hash(HopfieldNetwork network)
    {
        uint hash = 2166136261;
        for (int from = 0; from < SpinPattern.CellCount; from++)
            for (int to = 0; to < SpinPattern.CellCount; to++)
                hash = unchecked((hash ^ (uint)network[from, to]) * 16777619);
        return hash;
    }
}