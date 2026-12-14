// Prints the accuracy table in the README. The seeds are fixed, so every run gives the same numbers.
using System.Globalization;
using PatternRecognition.Core;

const int RunsPerPattern = 1000;
const int Sweeps = 3;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
HopfieldNetwork network = HopfieldNetwork.Train([.. StoredPatterns.All.Select(stored => stored.Pattern)]);

Console.WriteLine("| Noise | Wrong cells before | Wrong cells after | Fully recovered | Identified after recovery | Identified directly |");
Console.WriteLine("|---:|---:|---:|---:|---:|---:|");
foreach (int noise in new[] { 10, 20, 40, 60, 80, 100 })
{
    int before = 0, after = 0, perfect = 0, identified = 0, direct = 0, runs = 0;
    foreach (NamedPattern stored in StoredPatterns.All)
        for (int seed = 0; seed < RunsPerPattern; seed++)
        {
            SpinPattern distorted = PatternNoise.Distort(stored.Pattern, noise, new Random(runs));
            var recall = new MetropolisRecall(network, distorted);
            for (int sweep = 0; sweep < Sweeps; sweep++)
                recall.Sweep();

            int wrong = recall.Current.CountDifferences(stored.Pattern);

            before += distorted.CountDifferences(stored.Pattern);
            after += wrong;
            perfect += wrong == 0 ? 1 : 0;
            identified += IsIdentified(recall.Current, stored) ? 1 : 0;
            direct += IsIdentified(distorted, stored) ? 1 : 0;
            runs++;
        }
    Console.WriteLine($"| {noise} | {(double)before / runs:0.0} | {(double)after / runs:0.0} | {100.0 * perfect / runs:0}% | {100.0 * identified / runs:0.0}% | {100.0 * direct / runs:0.0}% |");
}

// True when the pattern is closer to the right stored pattern than to any other.
static bool IsIdentified(SpinPattern pattern, NamedPattern expected)
{
    IReadOnlyList<PatternMatch> matches = PatternMatcher.Rank(pattern, StoredPatterns.All);
    return matches[0].Name == expected.Name && matches[0].MatchingCells > matches[1].MatchingCells;
}
