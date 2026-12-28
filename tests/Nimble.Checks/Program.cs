using Nimble.Core;
using Nimble.Desktop;
using System.Windows;
using System.Windows.Controls;

internal static class Program
{
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException(name);
    }

    [STAThread]
    private static void Main()
    {
        for (int i = 0; i < 16; i++)
        {
            var original = new SampleApps((i & 1) != 0, (i & 2) != 0);
            var session = new StartupPreview(original);
            var expected = new SampleApps((i & 5) == 1, (i & 10) == 2);
            Check(session.Run((i & 4) != 0, (i & 8) != 0) == (expected != original), "change detection");
            Check(session.Current == expected, "selection");
            if (session.CanUndo) Check(!session.Run(true, true), "backup protected");
            session.Undo();
            session.Undo();
            Check(!session.CanUndo && session.Current == original, "restore");
        }
        Console.WriteLine("PASS 16 startup combinations and undo");
        Console.WriteLine($"Windows 11 x64 gate on this host = {Inventory.Supported()}");
        var window = new MainWindow();
        T Find<T>(string name) => (T)window.FindName(name);
        Button ButtonFor(string name) => Find<Button>(name);
        void Click(string name) => ButtonFor(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        window.Measure(new Size(850, 690));
        window.Arrange(new Rect(0, 0, 850, 690));
        Check(Find<TextBlock>("Details").Text.Contains("Build"), "inventory");
        Click("Optimize");
        Check(ButtonFor("Undo").IsEnabled && !ButtonFor("Optimize").IsEnabled, "simple mode");
        Click("Undo");
        Click("Theme");
        Check(Equals(ButtonFor("Theme").Content, "Dark theme"), "theme");
        Click("Advanced");
        Find<CheckBox>("Chat").IsChecked = Find<CheckBox>("Music").IsChecked = false;
        Click("Optimize");
        Check(!ButtonFor("Undo").IsEnabled, "empty plan");
        Find<CheckBox>("Music").IsChecked = true;
        Click("Optimize");
        Check(Find<TextBlock>("Result").Text.EndsWith("Music."), "advanced selection");
        Click("Undo");
        Check(ButtonFor("Optimize").IsEnabled, "undo");
        window.Close();
        Console.WriteLine("PASS WPF layout, inventory summary, modes, theme, preview and undo");
    }
}
