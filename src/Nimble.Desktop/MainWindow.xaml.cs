using Nimble.Core;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Nimble.Desktop;

public partial class MainWindow : Window
{
    private readonly StartupPreview preview = new(new(true, true));
    private bool light;
    private bool advanced;
    private readonly CancellationTokenSource lifetime = new();
    private Baseline? first;
    private Task<string>? scan;
    private Task<StartupInventory>? startupScan;

    private async void ShowStartup(object sender, RoutedEventArgs e)
    {
        if (startupScan is { IsCompleted: false }) return;
        StartupSummary.Text = "Checking sign-in locations…";
        StartupRows.ItemsSource = null;
        StartupSummary.BringIntoView();
        startupScan = Task.Run(StartupInventory.Scan);
        try
        {
            var inventory = await startupScan.WaitAsync(TimeSpan.FromSeconds(10), lifetime.Token);
            StartupSummary.Text = inventory.Summary;
            StartupRows.ItemsSource = inventory.Entries;
        }
        catch (OperationCanceledException) { return; }
        catch (Exception) { StartupSummary.Text = "Startup information unavailable. Reopen this section to retry."; }
        if (StartupPanel.IsExpanded && advanced) StartupSummary.BringIntoView();
    }

    protected override void OnClosed(EventArgs e)
    {
        lifetime.Cancel();
        lifetime.Dispose();
        base.OnClosed(e);
    }

    private async void ShowChecks(object sender, RoutedEventArgs e)
    {
        Report.Text = "Reading PC details…";
        Report.BringIntoView();
        scan ??= Task.Run(() => Hardware.Scan().Describe());
        try
        {
            Report.Text = await scan.WaitAsync(TimeSpan.FromSeconds(12), lifetime.Token);
        }
        catch (OperationCanceledException) { return; }
        catch (TimeoutException)
        {
            Report.Text = "Windows is taking longer than expected. Reopen this section to check again.";
        }
        catch (Exception)
        {
            Report.Text = "PC checks unavailable. System changes stay blocked.";
        }
        Report.BringIntoView();
    }

    private async void MeasurePerformance(object sender, RoutedEventArgs e)
    {
        MeasureButton.IsEnabled = false;
        var original = first == null ? "" : $"First   ·   {first.Summary}\n";
        Measurements.Text = original + "Measuring…";
        Measurements.BringIntoView();
        try
        {
            var result = await Performance.MeasureAsync(lifetime.Token);
            if (result == null)
                Measurements.Text = original + "No reliable sample available.";
            else if (first == null)
            {
                first = result;
                Measurements.Text = $"First   ·   {first.Summary}";
                MeasureButton.Content = "Measure again";
            }
            else
                Measurements.Text = original + $"Latest   ·   {result.Summary}\nBackground activity can change these numbers.";
            Measurements.BringIntoView();
        }
        catch (OperationCanceledException) { }
        finally { MeasureButton.IsEnabled = true; }
    }

    public MainWindow()
    {
        InitializeComponent();
        ApplyTheme();
        Details.Text = Inventory.Summary();
    }

    private void SwitchTheme(object sender, RoutedEventArgs e)
    {
        light = !light;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        Pattern.Opacity = SystemParameters.HighContrast ? 0 : light ? 0.065 : 0.055;
        void Set(string key, string dark, string day, Brush contrast) =>
            Resources[key] = SystemParameters.HighContrast ? contrast :
                new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? day : dark));
        Set("Canvas", "#080C11", "#F1F7F5", SystemColors.WindowBrush);
        Set("Panel", "#172129", "#DFECE8", SystemColors.ControlBrush);
        Set("Ink", "#F2FBF8", "#102521", SystemColors.WindowTextBrush);
        Set("Muted", "#B1C3C7", "#405852", SystemColors.WindowTextBrush);
        Set("Accent", "#63F2C2", "#00684E", SystemColors.HighlightBrush);
        Set("OnAccent", "#06251C", "#FFFFFF", SystemColors.HighlightTextBrush);
        Theme.Content = light ? "Dark theme" : "Light theme";
        HighlightMode();
    }

    private void HighlightMode()
    {
        Simple.FontWeight = advanced ? FontWeights.Normal : FontWeights.Bold;
        Advanced.FontWeight = advanced ? FontWeights.Bold : FontWeights.Normal;
        Simple.SetResourceReference(ForegroundProperty, advanced ? "Muted" : "Accent");
        Advanced.SetResourceReference(ForegroundProperty, advanced ? "Accent" : "Muted");
    }

    private void SelectMode(object sender, RoutedEventArgs e)
    {
        advanced = sender == Advanced;
        HighlightMode();
        Options.Visibility = advanced ? Visibility.Visible : Visibility.Collapsed;
        StartupPanel.Visibility = Options.Visibility;
        if (!advanced) StartupPanel.IsExpanded = false;
        Inform(advanced ? "Choose one or both sample apps." : "Preview keeping Music and Chat closed at startup.");
    }

    private void Inform(string message)
    {
        Result.Text = message;
        if (SystemParameters.ClientAreaAnimation)
            Result.BeginAnimation(OpacityProperty, new DoubleAnimation(0.4, 1, TimeSpan.FromMilliseconds(180)));
    }

    private void Run(object sender, RoutedEventArgs e)
    {
        if (!preview.Run(!advanced || Music.IsChecked == true, !advanced || Chat.IsChecked == true))
        {
            Inform("Choose at least one sample app.");
            return;
        }
        var apps = preview.Current.Music ? "Chat" : preview.Current.Chat ? "Music" : "Music and Chat";
        Inform($"Preview complete. Closed at startup — {apps}.");
        SetPending(true);
    }

    private void Restore(object sender, RoutedEventArgs e)
    {
        preview.Undo(sender == UndoMusic ? DemoApp.Music : sender == UndoChat ? DemoApp.Chat : null);
        SetPending(preview.CanUndo);
        if (preview.CanUndo)
            Inform($"Still closed at startup in this preview — {(preview.Current.Music ? "Chat" : "Music")}.");
        else Inform("Preview undone. Both sample apps can start again.");
    }

    private void SetPending(bool pending)
    {
        Undo.IsEnabled = pending;
        UndoMusic.Visibility = advanced && preview.CanRestore(DemoApp.Music) ? Visibility.Visible : Visibility.Collapsed;
        UndoChat.Visibility = advanced && preview.CanRestore(DemoApp.Chat) ? Visibility.Visible : Visibility.Collapsed;
        Optimize.IsEnabled = Simple.IsEnabled = Advanced.IsEnabled = Options.IsEnabled = !pending;
    }
}
