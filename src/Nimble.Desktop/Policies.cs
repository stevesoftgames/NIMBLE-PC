using Microsoft.Win32;
using Nimble.Core;
using System.IO;
using System.Security;
using static Nimble.Core.Diagnostics;

namespace Nimble.Desktop;

public static class Policies
{
    private const string Group = @"SOFTWARE\Policies\Microsoft\Windows\";
    private const string Device = @"SOFTWARE\Microsoft\PolicyManager\current\device\";

    public static Signal Inspect(Func<Signal> read)
    {
        try { return read(); }
        catch (Exception e) when (e is SecurityException or UnauthorizedAccessException or IOException)
        { return Signal.Unknown; }
    }

    private static Signal Value(RegistryKey root, string path, string name) => Inspect(() =>
    {
        using var key = root.OpenSubKey(path, writable: false);
        return key?.GetValueNames().Any(v => v.Equals(name, StringComparison.OrdinalIgnoreCase)
            || v.StartsWith(name + "_", StringComparison.OrdinalIgnoreCase)) == true
            ? Signal.Present : Signal.Absent;
    });

    public static Dictionary<string, Signal> Scan(Signal domain)
    {
        Signal Setting(string path, string name, string area, string deviceName) => Combine(
            Value(Registry.LocalMachine, Group + path, name),
            Value(Registry.CurrentUser, Group + path, name),
            Value(Registry.LocalMachine, Device + area, deviceName));

        return new()
        {
            ["Domain membership"] = domain,
            ["Background apps"] = Setting("AppPrivacy", "LetAppsRunInBackground", "Privacy", "LetAppsRunInBackground"),
            ["Widgets"] = Setting("Dsh", "AllowNewsAndInterests", "NewsAndInterests", "AllowNewsAndInterests"),
            ["Copilot"] = Setting("WindowsCopilot", "TurnOffWindowsCopilot", "WindowsAI", "TurnOffWindowsCopilot"),
            ["Recall"] = Setting("WindowsAI", "DisableAIDataAnalysis", "WindowsAI", "DisableAIDataAnalysis"),
            ["Promotions"] = Setting("CloudContent", "DisableWindowsConsumerFeatures", "Experience", "AllowWindowsConsumerFeatures")
        };
    }

    public static string Features()
    {
        string[]? packages = null;
        Inspect(() =>
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages");
            packages = key?.GetSubKeyNames();
            return Signal.Unknown;
        });
        string Find(string prefix) => packages?.Any(p =>
            p.StartsWith(prefix + "_", StringComparison.OrdinalIgnoreCase)) == true ? "detected" : "unconfirmed";
        return $"Widgets package {Find("MicrosoftWindows.Client.WebExperience")}   ·   Copilot package {Find("Microsoft.Copilot")}";
    }
}
