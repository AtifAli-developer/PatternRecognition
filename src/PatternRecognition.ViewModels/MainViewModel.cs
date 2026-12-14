using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PatternRecognition.Core;

namespace PatternRecognition.ViewModels;

/// <summary>The state and commands of the main screen, shared by the desktop and web apps.</summary>

public sealed partial class MainViewModel : ObservableObject
{
    private readonly HopfieldNetwork _network =
        HopfieldNetwork.Train([.. StoredPatterns.All.Select(stored => stored.Pattern)]);

    private int _noiseSeed = Random.Shared.Next();
    private CancellationTokenSource _run = new();

    public MainViewModel()
    {
        Distorted = Recovered = SelectedPattern.Pattern;
        Prepare();
    }

    public IReadOnlyList<NamedPattern> Patterns => StoredPatterns.All;

    /// <summary>How long each row is highlighted during a sweep.</summary>
    public TimeSpan RowDelay { get; init; } = TimeSpan.FromMilliseconds(80);

    /// <summary>Pause after each sweep.</summary>
    public TimeSpan SweepDelay { get; init; } = TimeSpan.FromMilliseconds(400);

    [ObservableProperty]
    public partial NamedPattern SelectedPattern { get; set; } = StoredPatterns.A;

    /// <summary>How many times a random cell gets a random spin.</summary>
    [ObservableProperty]
    public partial int Noise { get; set; } = 20;

    [ObservableProperty]
    public partial int SweepLimit { get; set; } = 3;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DistortedText))]
    public partial SpinPattern Distorted { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RecoveredText))]
    public partial SpinPattern Recovered { get; private set; }

    /// <summary>The row the current sweep is checking, or null when no sweep is running.</summary>
    [ObservableProperty]
    public partial int? ScanRow { get; private set; }

    /// <summary>Energy at the start, then after each sweep.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<double> Energies { get; private set; } = [];

    /// <summary>Number of cells that each finished sweep changed.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<int> Changes { get; private set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<PatternMatch> Matches { get; private set; } = [];

    [ObservableProperty]
    public partial string Headline { get; private set; } = "";

    [ObservableProperty]
    public partial string Detail { get; private set; } = "";

    public string DistortedText => WrongCells(Distorted);

    public string RecoveredText => WrongCells(Recovered);

    partial void OnSelectedPatternChanged(NamedPattern value) => Prepare();

    partial void OnNoiseChanged(int value) => Prepare();

    partial void OnSweepLimitChanged(int value) => Reset();

    /// <summary>Recovers the pattern, always starting from the distorted one.</summary>
    [RelayCommand]
    private async Task RunAsync()
    {
        Reset();
        CancellationToken cancellation = _run.Token;
        var recall = new MetropolisRecall(_network, Distorted);
        try
        {
            while (recall.SweepCount < SweepLimit)
            {
                SpinPattern before = recall.Current;
                SpinPattern after = recall.Sweep();

                Headline = $"Sweep {recall.SweepCount} of {SweepLimit}";
                Detail = "Checking every cell, row by row.";
                for (int row = 0; row < SpinPattern.Size; row++)
                {
                    ScanRow = row;
                    Recovered = Combine(after, before, rowsDone: row + 1);
                    await Pause(RowDelay, cancellation);
                }

                ScanRow = null;
                Energies = [.. Energies, recall.Energy];
                Changes = [.. Changes, after.CountDifferences(before)];
                Matches = PatternMatcher.Rank(after, Patterns);
                if (recall.SweepCount < SweepLimit)
                    await Pause(SweepDelay, cancellation);
            }
            (Headline, Detail) = Describe(Matches, SelectedPattern.Name);
            Detail += " " + DescribeChanges(Changes);
        }
        catch (OperationCanceledException)
        {
            // A setting changed or Reset was pressed, and Reset has already restored the window.
        }
    }

    /// <summary>Stops any run and goes back to the distorted pattern.</summary>
    [RelayCommand]
    private void Reset()
    {
        _run.Cancel();
        _run = new CancellationTokenSource();

        ScanRow = null;
        Recovered = Distorted;
        Energies = [new MetropolisRecall(_network, Distorted).Energy];
        Changes = [];
        Matches = PatternMatcher.Rank(Distorted, Patterns);
        (Headline, Detail) = ("Ready", "Press Run to recover the pattern.");
    }

    [RelayCommand]
    private void NewNoise()
    {
        _noiseSeed = Random.Shared.Next();
        Prepare();
    }

    /// <summary>Applies the current settings. The seed is kept, so moving the slider adds to the same noise.</summary>
    private void Prepare()
    {
        Distorted = PatternNoise.Distort(SelectedPattern.Pattern, Noise, new Random(_noiseSeed));
        Reset();
    }

    private static async Task Pause(TimeSpan time, CancellationToken cancellation)
    {
        await Task.Delay(time, cancellation);
        // The delay can finish just before a cancellation, so check again.
        cancellation.ThrowIfCancellationRequested();
    }

    /// <summary>
    /// The pattern part-way through a sweep. A sweep tries each cell once, in row order, so finished rows
    /// already have their new values and the others still have their old ones.
    /// </summary>
    private static SpinPattern Combine(SpinPattern after, SpinPattern before, int rowsDone)
    {
        int done = rowsDone * SpinPattern.Size;
        return SpinPattern.FromSpins([.. after.ToSpins()[..done], .. before.ToSpins()[done..]]);
    }

    internal static (string Headline, string Detail) Describe(IReadOnlyList<PatternMatch> matches, string chosen)
    {
        PatternMatch best = matches[0];
        string[] closest = [.. matches.Where(match => match.MatchingCells == best.MatchingCells).Select(match => match.Name)];
        if (closest.Length > 1)
            return ($"Unclear: {string.Join(" or ", closest)}", $"Each is a {best.Percent:0}% match.");

        string detail = $"{best.Percent:0}% match.";
        if (best.Name != chosen)
            detail += $" You chose {chosen}, so this is a wrong recognition.";
        return ($"Recognized: {best.Name}", detail);
    }

    internal static string DescribeChanges(IReadOnlyList<int> changes)
    {
        int lastChange = changes.Count;
        while (lastChange > 0 && changes[lastChange - 1] == 0)
            lastChange--;

        if (lastChange == 0)
            return "No sweep changed anything.";
        return lastChange == changes.Count
            ? "The last sweep still changed cells."
            : $"Nothing changed after sweep {lastChange}.";
    }

    private string WrongCells(SpinPattern pattern) => pattern.CountDifferences(SelectedPattern.Pattern) switch
    {
        0 => "Same as the original",
        1 => "1 wrong cell",
        int wrong => $"{wrong} wrong cells",
    };
}
