using Nimble.Core;
using Nimble.Desktop;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static class Program
{
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException(name);
    }

    [STAThread]
    private static void Main(string[] args)
    {
        if (args is ["--interrupt-apply"] or ["--interrupt-restore"])
        {
            RecoveryChecks.Interrupt(args[0] == "--interrupt-restore");
            return;
        }
        RecoveryChecks.Run();
        StartupChecks.Run();
        Check(Diagnostics.Combine(Signal.Absent, Signal.Present, Signal.Unknown) == Signal.Present, "managed");
        Check(Diagnostics.Combine(Signal.Absent, Signal.Unknown) == Signal.Unknown, "partial");
        Check(Diagnostics.Combine(Signal.Absent, Signal.Absent) == Signal.Absent, "absent");
        Check(Policies.Inspect(() => throw new UnauthorizedAccessException()) == Signal.Unknown, "denied");
        Check(Diagnostics.Health(0) == "Healthy" && Diagnostics.Health(1) == "Warning" &&
            Diagnostics.Health(2) == "Unhealthy" && Diagnostics.Health(null) == Diagnostics.Health(5)
            && Diagnostics.Health(5) == "Health unavailable", "drive health");
        var samples = Enumerable.Range(0, 6).Select(i =>
            new Reading((ulong)i * 60, (ulong)i * 80, (ulong)i * 20, 1000, 250)).ToArray();
        Check(Baseline.Calculate(samples, 5) is { Cpu: 40, Memory: 75, Low: 40, High: 40 }, "baseline");
        Check(Baseline.Calculate(samples, 30) == null && Baseline.Calculate([], 5) == null, "interrupted");
        samples[5] = samples[5] with { Idle = 320 };
        Check(Baseline.Calculate(samples, 5) is { Cpu: 36, Low: 20, High: 40 }, "range");
        samples[5] = samples[5] with { Available = 1200 };
        Check(Baseline.Calculate(samples, 5) == null, "invalid RAM");
        samples[5] = samples[0];
        Check(Baseline.Calculate(samples, 5) == null, "counter reset");
        Console.WriteLine("PASS policy, drive health, timing, CPU and memory fixtures");
        if (args.Contains("--probe"))
        {
            var hardware = Task.Run(Hardware.Scan).WaitAsync(TimeSpan.FromSeconds(20)).GetAwaiter().GetResult();
            Console.WriteLine(hardware.Disks);
            Console.WriteLine($"Computer readable: {hardware.Computer != "Computer model unavailable"}, graphics readable: {hardware.Graphics != "Graphics unavailable"}, policy signals checked: {Policies.Scan(hardware.Domain).Count}");
            Check(hardware.Describe().Contains("blocked"), "safety notice");
            var sample = Performance.MeasureAsync(default).GetAwaiter().GetResult();
            Console.WriteLine(sample?.Summary ?? "Sample unavailable");
        }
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
        void Render(string theme)
        {
            var root = (Grid)window.Content;
            root.Background = window.Background;
            root.Measure(new Size(830, 810));
            root.Arrange(new Rect(0, 0, 830, 810));
            root.UpdateLayout();
            var bitmap = new RenderTargetBitmap(830, 810, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(root);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using var file = System.IO.File.Create($".cli/{theme}.png");
            encoder.Save(file);
        }
        window.Measure(new Size(850, 690));
        window.Arrange(new Rect(0, 0, 850, 690));
        Check(Find<TextBlock>("Details").Text.Contains("Build"), "inventory");
        Check(Find<Image>("Logo").Source.Width > 0 && ((BitmapImage)window.Resources["Symbol"]).PixelWidth > 0, "branding");
        if (args.Contains("--render")) Render("dark");
        Click("Optimize");
        Check(ButtonFor("Undo").IsEnabled && !ButtonFor("Optimize").IsEnabled, "simple mode");
        Click("Undo");
        Click("Theme");
        Check(Equals(ButtonFor("Theme").Content, "Dark theme"), "theme");
        if (args.Contains("--render")) Render("light");
        var startup = Find<Expander>("StartupPanel");
        Check(startup.Visibility == Visibility.Collapsed, "simple mode startup hidden");
        Click("Advanced");
        Check(startup.Visibility == Visibility.Visible, "advanced startup panel");
        window.Measure(new Size(530, 440));
        window.Arrange(new Rect(0, 0, 530, 440));
        Check(Find<Expander>("DiagnosticsPanel").Header is string && ButtonFor("MeasureButton").Focusable,
            "diagnostics controls");
        Find<CheckBox>("Chat").IsChecked = Find<CheckBox>("Music").IsChecked = false;
        Click("Optimize");
        Check(!ButtonFor("Undo").IsEnabled, "empty plan");
        Find<CheckBox>("Music").IsChecked = true;
        Click("Optimize");
        Check(Find<TextBlock>("Result").Text.EndsWith("Music."), "advanced selection");
        Click("Undo");
        Check(ButtonFor("Optimize").IsEnabled, "undo");
        Find<CheckBox>("Chat").IsChecked = true;
        Click("Optimize");
        Click("UndoMusic");
        Check(ButtonFor("UndoMusic").Visibility == Visibility.Collapsed &&
            ButtonFor("UndoChat").Visibility == Visibility.Visible && ButtonFor("Undo").IsEnabled, "single restore");
        Click("UndoChat");
        Check(ButtonFor("Optimize").IsEnabled && !ButtonFor("Undo").IsEnabled, "last restore");
        if (args.Contains("--probe"))
        {
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
            var frame = new DispatcherFrame();
            var deadline = DateTime.UtcNow.AddSeconds(30);
            var tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            var measurements = Find<TextBlock>("Measurements");
            var panel = Find<Expander>("DiagnosticsPanel");
            startup.IsExpanded = true;
            panel.IsExpanded = true;
            Click("MeasureButton");
            tick.Tick += (_, _) =>
            {
                if (DateTime.UtcNow > deadline || measurements.Text.Contains("Latest")) frame.Continue = false;
                else if (ButtonFor("MeasureButton").IsEnabled && measurements.Text.StartsWith("First"))
                    Click("MeasureButton");
            };
            tick.Start();
            Dispatcher.PushFrame(frame);
            tick.Stop();
            var rows = Find<ItemsControl>("StartupRows");
            Check(rows.ItemsSource is StartupEntry[], "startup inventory completed");
            Console.WriteLine($"PASS read-only startup panel ({rows.Items.Count} entries, names omitted)");
            Click("Simple");
            Check(!startup.IsExpanded && startup.Visibility == Visibility.Collapsed, "startup view closed");
            Check(Find<TextBlock>("Report").Text.Contains("blocked"), "WPF report");
            Check(measurements.Text.Contains("First") && measurements.Text.Contains("Latest"), "WPF comparison");
            Console.WriteLine("PASS expanded report and repeat WPF measurement");
        }
        window.Close();
        Console.WriteLine("PASS WPF layout, inventory summary, modes, theme, preview and undo");
    }
}
