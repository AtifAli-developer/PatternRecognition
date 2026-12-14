using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Media;
using PatternRecognition.Core;

namespace PatternRecognition.App.Controls;

/// <summary>
/// Draws a pattern. Cells that differ from <see cref="Reference"/> are marked: an extra cell is filled in
/// the error color, and a missing cell is an outline. <see cref="ScanRow"/> gets a frame around it.
/// </summary>
public sealed class PatternView : FrameworkElement
{
    public static readonly DependencyProperty PatternProperty = Register<SpinPattern?>(nameof(Pattern));
    public static readonly DependencyProperty ReferenceProperty = Register<SpinPattern?>(nameof(Reference));
    public static readonly DependencyProperty OnBrushProperty = Register<Brush?>(nameof(OnBrush));
    public static readonly DependencyProperty OffBrushProperty = Register<Brush?>(nameof(OffBrush));
    public static readonly DependencyProperty ErrorBrushProperty = Register<Brush?>(nameof(ErrorBrush));
    public static readonly DependencyProperty ScanRowProperty = Register<int?>(nameof(ScanRow));
    public static readonly DependencyProperty ScanBrushProperty = Register<Brush?>(nameof(ScanBrush));

    public SpinPattern? Pattern { get => (SpinPattern?)GetValue(PatternProperty); set => SetValue(PatternProperty, value); }
    public SpinPattern? Reference { get => (SpinPattern?)GetValue(ReferenceProperty); set => SetValue(ReferenceProperty, value); }
    public Brush? OnBrush { get => (Brush?)GetValue(OnBrushProperty); set => SetValue(OnBrushProperty, value); }
    public Brush? OffBrush { get => (Brush?)GetValue(OffBrushProperty); set => SetValue(OffBrushProperty, value); }
    public Brush? ErrorBrush { get => (Brush?)GetValue(ErrorBrushProperty); set => SetValue(ErrorBrushProperty, value); }
    public int? ScanRow { get => (int?)GetValue(ScanRowProperty); set => SetValue(ScanRowProperty, value); }
    public Brush? ScanBrush { get => (Brush?)GetValue(ScanBrushProperty); set => SetValue(ScanBrushProperty, value); }

    protected override void OnRender(DrawingContext drawing)
    {
        if (Pattern is not { } pattern)
            return;

        double cell = Math.Min(ActualWidth, ActualHeight) / SpinPattern.Size;
        double gap = cell * 0.12;
        double size = cell - gap;
        if (size <= 4)
            return;

        double left = (ActualWidth - cell * SpinPattern.Size + gap) / 2;
        double top = (ActualHeight - cell * SpinPattern.Size + gap) / 2;
        double radius = size * 0.18;
        var missing = new Pen(ErrorBrush, 2);

        for (int row = 0; row < SpinPattern.Size; row++)
            for (int column = 0; column < SpinPattern.Size; column++)
            {
                var square = new Rect(left + column * cell, top + row * cell, size, size);
                bool on = pattern[row, column] == 1;
                bool wrong = Reference is { } reference && reference[row, column] != pattern[row, column];

                Brush? fill = !on ? OffBrush : wrong ? ErrorBrush : OnBrush;
                drawing.DrawRoundedRectangle(fill, null, square, radius, radius);
                if (wrong && !on)
                {
                    square.Inflate(-1, -1);
                    drawing.DrawRoundedRectangle(null, missing, square, radius, radius);
                }
            }

        if (ScanRow is { } scan)
        {
            var frame = new Rect(left, top + scan * cell, cell * SpinPattern.Size - gap, size);
            frame.Inflate(4, 4);
            drawing.DrawRoundedRectangle(null, new Pen(ScanBrush, 2), frame, radius + 4, radius + 4);
        }
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);

    private static DependencyProperty Register<T>(string name) => DependencyProperty.Register(
        name, typeof(T), typeof(PatternView),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
}
