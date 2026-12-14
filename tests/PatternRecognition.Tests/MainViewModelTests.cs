using PatternRecognition.Core;
using PatternRecognition.ViewModels;

namespace PatternRecognition.Tests;

public class MainViewModelTests
{
    private static MainViewModel Create() => new() { RowDelay = TimeSpan.Zero, SweepDelay = TimeSpan.Zero };

    [Fact]
    public async Task Run_does_the_chosen_number_of_sweeps()
    {
        MainViewModel model = Create();
        model.Noise = 0;
        model.SelectedPattern = StoredPatterns.Robot;
        model.SweepLimit = 2;
        await model.RunCommand.ExecuteAsync(null);

        Assert.Equal(3, model.Energies.Count);
        Assert.Equal([0, 0], model.Changes);
        Assert.Equal("Recognized: Robot", model.Headline);
        Assert.Equal("100% match. No sweep changed anything.", model.Detail);
        Assert.Equal("Same as the original", model.RecoveredText);
        Assert.Null(model.ScanRow);
    }

    [Fact]
    public async Task Every_sweep_scans_all_rows_even_when_nothing_changes()
    {
        MainViewModel model = Create();
        model.Noise = 0;
        var rows = new List<int>();
        model.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(model.ScanRow) && model.ScanRow is { } row)
                rows.Add(row);
        };
        await model.RunCommand.ExecuteAsync(null);

        int[] oneSweep = [.. Enumerable.Range(0, 10)];
        Assert.Equal([.. oneSweep, .. oneSweep, .. oneSweep], rows);
    }

    [Fact]
    public async Task Running_again_starts_from_the_same_distorted_pattern()
    {
        MainViewModel model = Create();
        SpinPattern distorted = model.Distorted;
        await model.RunCommand.ExecuteAsync(null);
        string first = model.Recovered.ToString();
        await model.RunCommand.ExecuteAsync(null);

        Assert.Same(distorted, model.Distorted);
        Assert.Equal(first, model.Recovered.ToString());
        Assert.Equal(4, model.Energies.Count);
        Assert.Equal(3, model.Changes.Count);
    }

    [Fact]
    public async Task Reset_stops_a_run_and_returns_to_the_start()
    {
        var model = new MainViewModel { RowDelay = TimeSpan.FromMinutes(1) };
        var scanning = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        model.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(model.ScanRow) && model.ScanRow is not null)
                scanning.TrySetResult();
        };
        Task run = model.RunCommand.ExecuteAsync(null);
        await scanning.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await Task.Delay(200);

        model.ResetCommand.Execute(null);
        await run.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Equal("Ready", model.Headline);
        Assert.Null(model.ScanRow);
        Assert.Same(model.Distorted, model.Recovered);
        Assert.Empty(model.Changes);
        Assert.Single(model.Energies);
        Assert.True(model.RunCommand.CanExecute(null));
    }

    [Fact]
    public void Description_is_honest_about_ties_and_wrong_results()
    {
        Assert.Equal("Unclear: B or C",
            MainViewModel.Describe([new("B", 80), new("C", 80), new("A", 60)], "B").Headline);

        var (headline, detail) = MainViewModel.Describe([new("B", 90), new("C", 80)], "C");
        Assert.Equal("Recognized: B", headline);
        Assert.Contains("You chose C", detail);
    }

    [Fact]
    public void Description_says_when_the_sweeps_stopped_changing_cells()
    {
        Assert.Equal("Nothing changed after sweep 1.", MainViewModel.DescribeChanges([9, 0, 0]));
        Assert.Equal("Nothing changed after sweep 3.", MainViewModel.DescribeChanges([9, 0, 2, 0]));
        Assert.Equal("The last sweep still changed cells.", MainViewModel.DescribeChanges([9, 1]));
    }
}
