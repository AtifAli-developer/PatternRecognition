using System.Globalization;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using System.Windows.Media;

namespace PatternRecognition.App.Controls;

/// <summary>
/// A line chart of the energy at the start and after each sweep, with the number of cells each sweep
/// changed below it. Hover to read an energy.
/// </summary>
public sealed class EnergyChart : FrameworkElement
{
    private const double Left = 58, Right = 62, Top = 24, Bottom = 44;

    public static readonly DependencyProperty ValuesProperty = Register<IReadOnlyList<double>?>(nameof(Values), null);
    public static readonly DependencyProperty ChangesProperty = Register<IReadOnlyList<int>?>(nameof(Changes), null);
    public static readonly DependencyProperty SweepLimitProperty = Register(nameof(SweepLimit), 1);
    public static readonly DependencyProperty LineBrushProperty = Register<Brush?>(nameof(LineBrush), null);
    public static readonly DependencyProperty GridBrushProperty = Register<Brush?>(nameof(GridBrush), null);
    public static readonly DependencyProperty TextBrushProperty = Register<Brush?>(nameof(TextBrush), null);

    private int? _hovered;

    public IReadOnlyList<double>? Values { get => (IReadOnlyList<double>?)GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
    public IReadOnlyList<int>? Changes { get => (IReadOnlyList<int>?)GetValue(ChangesProperty); set => SetValue(ChangesProperty, value); }
    public int SweepLimit { get => (int)GetValue(SweepLimitProperty); set => SetValue(SweepLimitProperty, value); }
    public Brush? LineBrush { get => (Brush?)GetValue(LineBrushProperty); set => SetValue(LineBrushProperty, value); }
    public Brush? GridBrush { get => (Brush?)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }
    public Brush? TextBrush { get => (Brush?)GetValue(TextBrushProperty); set => SetValue(TextBrushProperty, value); }

    private int LastSweep => Math.Max(SweepLimit, (Values?.Count ?? 1) - 1);

    private double X(int sweep) => Left + (ActualWidth - Left - Right) * sweep / LastSweep;

    protected override void OnRender(DrawingContext drawing)
    {
        // Makes the whole area respond to the mouse, not only the line.
        drawing.DrawRectangle(Brushes.Transparent, null, new Rect(RenderSize));
        if (Values is not { Count: > 0 } values || ActualWidth < Left + Right + 20 || ActualHeight < Top + Bottom + 20)
            return;

        double step = NiceStep(Math.Max(values.Max() - values.Min(), 1));
        double low = Math.Floor(values.Min() / step) * step;
        double high = Math.Max(Math.Ceiling(values.Max() / step) * step, low + step);
        double Y(double value) => Top + (ActualHeight - Top - Bottom) * (high - value) / (high - low);

        const double AxisOpacity = 0.8;
        var gridPen = new Pen(GridBrush, 1);
        for (double tick = low; tick <= high + step / 2; tick += step)
        {
            drawing.DrawLine(gridPen, new Point(Left, Y(tick)), new Point(ActualWidth - Right, Y(tick)));
            FormattedText label = Text(Number(tick), TextBrush, FontWeights.Normal);
            drawing.PushOpacity(AxisOpacity);
            drawing.DrawText(label, new Point(Left - 8 - label.Width, Y(tick) - label.Height / 2));
            drawing.Pop();
        }
        for (int sweep = 0; sweep <= LastSweep; sweep++)
        {
            string name = sweep == 0 ? "Start" : sweep.ToString(CultureInfo.CurrentCulture);
            FormattedText label = Text(name, TextBrush, FontWeights.Normal);
            drawing.PushOpacity(AxisOpacity);
            drawing.DrawText(label, new Point(X(sweep) - label.Width / 2, ActualHeight - Bottom + 6));
            drawing.Pop();
        }

        double changesTop = ActualHeight - Bottom + 26;
        drawing.PushOpacity(AxisOpacity);
        drawing.DrawText(Text("Changed", TextBrush, FontWeights.Normal), new Point(0, changesTop));
        drawing.Pop();
        for (int i = 0; i < (Changes?.Count ?? 0); i++)
        {
            FormattedText count = Text(Changes![i].ToString(CultureInfo.CurrentCulture), TextBrush, FontWeights.SemiBold);
            drawing.DrawText(count, new Point(X(i + 1) - count.Width / 2, changesTop));
        }

        int? hovered = _hovered < values.Count ? _hovered : null;
        if (hovered is { } position)
            drawing.DrawLine(new Pen(TextBrush, 1), new Point(X(position), Top), new Point(X(position), ActualHeight - Bottom));

        var linePen = new Pen(LineBrush, 2) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        for (int i = 1; i < values.Count; i++)
            drawing.DrawLine(linePen, new Point(X(i - 1), Y(values[i - 1])), new Point(X(i), Y(values[i])));
        for (int i = 0; i < values.Count; i++)
        {
            double radius = i == hovered ? 6 : 4;
            drawing.DrawEllipse(LineBrush, null, new Point(X(i), Y(values[i])), radius, radius);
        }

        // Only one value is written out: the hovered one, or the latest.
        int labelled = hovered ?? values.Count - 1;
        FormattedText value = Text(Number(values[labelled]), TextBrush, FontWeights.SemiBold);
        drawing.DrawText(value, new Point(X(labelled) + 8, Y(values[labelled]) - value.Height - 3));
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        double sweep = (e.GetPosition(this).X - Left) / Math.Max(ActualWidth - Left - Right, 1) * LastSweep;
        Hover((int)Math.Clamp(Math.Round(sweep), 0, Math.Max((Values?.Count ?? 1) - 1, 0)));
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        Hover(null);
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);

    private void Hover(int? sweep)
    {
        if (_hovered == sweep)
            return;
        _hovered = sweep;
        InvalidateVisual();
    }

    /// <summary>A round step: 1, 2 or 5 times a power of ten.</summary>
    private static double NiceStep(double range)
    {
        double rough = range / 3;
        double power = Math.Pow(10, Math.Floor(Math.Log10(rough)));
        double multiple = (rough / power) switch { < 1.5 => 1, < 3.5 => 2, < 7.5 => 5, _ => 10 };
        return Math.Max(1, multiple * power);
    }

    private static string Number(double value) => value.ToString("#,0.#", CultureInfo.CurrentCulture);

    private FormattedText Text(string text, Brush? brush, FontWeight weight) => new(
        text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, weight, FontStretches.Normal),
        12, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);

    private static DependencyProperty Register<T>(string name, T defaultValue) => DependencyProperty.Register(
        name, typeof(T), typeof(EnergyChart),
        new FrameworkPropertyMetadata(defaultValue, FrameworkPropertyMetadataOptions.AffectsRender));
}
