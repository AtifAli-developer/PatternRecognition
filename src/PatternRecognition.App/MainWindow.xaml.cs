using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using PatternRecognition.ViewModels;

namespace PatternRecognition.App;

public partial class MainWindow : Window
{
    // Follows the theme's text color, so the title bar always changes together with the window.
    private static readonly DependencyProperty ThemeTextBrushProperty = DependencyProperty.Register(
        "ThemeTextBrush", typeof(Brush), typeof(MainWindow),
        new PropertyMetadata(null, (window, _) => ((MainWindow)window).UpdateTitleBar()));

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();

        // Keep the whole window above the taskbar on small or scaled-up laptop screens.
        Width = Math.Min(Width, SystemParameters.WorkArea.Width - 24);
        Height = Math.Min(Height, SystemParameters.WorkArea.Height - 24);

        SetResourceReference(ThemeTextBrushProperty, "TextFillColorPrimaryBrush");
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        UpdateTitleBar();
    }

    /// <summary>Gives the title bar a dark background when the theme uses light text.</summary>
    private void UpdateTitleBar()
    {
        nint handle = new WindowInteropHelper(this).Handle;
        if (handle == 0 || GetValue(ThemeTextBrushProperty) is not SolidColorBrush text)
            return;

        const int UseImmersiveDarkMode = 20;
        int dark = text.Color.G > 128 ? 1 : 0;
        // Older Windows versions return an error here and simply keep the normal title bar.
        _ = DwmSetWindowAttribute(handle, UseImmersiveDarkMode, ref dark, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);
}
