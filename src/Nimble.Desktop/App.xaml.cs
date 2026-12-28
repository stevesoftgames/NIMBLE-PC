using System.Windows;

namespace Nimble.Desktop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        if (!Inventory.Supported())
        {
            MessageBox.Show("NIMBLE-PC requires Windows 11 on an x64 PC.", "NIMBLE-PC");
            Shutdown();
            return;
        }
        new MainWindow().Show();
    }
}
