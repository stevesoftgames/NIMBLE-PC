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
        preview.Undo();
        SetPending(false);
        Inform("Preview undone. Both sample apps can start again.");
    }

    private void SetPending(bool pending)
    {
        Undo.IsEnabled = pending;
        Optimize.IsEnabled = Simple.IsEnabled = Advanced.IsEnabled = Options.IsEnabled = !pending;
    }
}
