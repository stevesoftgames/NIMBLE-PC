using Microsoft.Win32;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;

namespace Nimble.Desktop;

public sealed record StartupSource(string Label, Func<IEnumerable<string>> Names);
public sealed record StartupEntry(string Name, string Source);
public sealed record StartupInventory(StartupEntry[] Entries, string[] Unavailable, bool Truncated)
{
    public string Summary
    {
        get
        {
            var count = Entries.Length;
            string summary = count == 0
                ? "No entries found in the locations we could read."
                : $"{count} startup {(count == 1 ? "entry" : "entries")} listed.";
            if (Truncated) summary += " Some entries were omitted.";
            if (Unavailable.Length > 0) summary += "\nCould not check " + string.Join(", ", Unavailable) + ".";
            return summary;
        }
    }

    public static StartupInventory Scan() => Collect([
        new("Your account", () => RegistryNames(RegistryHive.CurrentUser)),
        new("All users", () => RegistryNames(RegistryHive.LocalMachine)),
        new("All users (32-bit)", () => RegistryNames(RegistryHive.LocalMachine, RegistryView.Registry32)),
        new("Your sign-in policy", () => RegistryNames(RegistryHive.CurrentUser, policy: true)),
        new("Computer sign-in policy", () => RegistryNames(RegistryHive.LocalMachine, policy: true)),
        new("Your Startup folder", () => FolderNames(Environment.SpecialFolder.Startup)),
        new("Shared Startup folder", () => FolderNames(Environment.SpecialFolder.CommonStartup))
    ]);

    private static string[] RegistryNames(RegistryHive hive, RegistryView view = RegistryView.Registry64,
        bool policy = false)
    {
        using var root = RegistryKey.OpenBaseKey(hive, view);
        const string prefix = @"SOFTWARE\Microsoft\Windows\CurrentVersion\";
        using var key = root.OpenSubKey(prefix + (policy ? @"Policies\Explorer\Run" : "Run"), writable: false);
        // Never retrieve launch commands, arguments or executable paths.
        return key?.GetValueNames() ?? [];
    }

    private static IEnumerable<string> FolderNames(Environment.SpecialFolder location)
    {
        var path = Environment.GetFolderPath(location, Environment.SpecialFolderOption.DoNotVerify);
        if (string.IsNullOrWhiteSpace(path) || path.StartsWith(@"\\") ||
            new DriveInfo(Path.GetPathRoot(path)!).DriveType != DriveType.Fixed)
            throw new IOException("Local folder unavailable.");
        return LocalFiles(path);
    }

    public static IEnumerable<string> LocalFiles(string path)
    {
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Redirected folder.");
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = false,
            IgnoreInaccessible = false,
            AttributesToSkip = FileAttributes.ReparsePoint
        };
        foreach (var file in Directory.EnumerateFiles(path, "*", options))
        {
            var name = Path.GetFileName(file);
            if (!name.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
                yield return name;
        }
    }

    private static string Label(string raw)
    {
        var text = new StringBuilder();
        foreach (var rune in raw.EnumerateRunes())
        {
            if (text.Length >= 100) { text.Append('…'); break; }
            if (Rune.GetUnicodeCategory(rune) is UnicodeCategory.Control or UnicodeCategory.Format
                or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator) text.Append(' ');
            else text.Append(rune.ToString());
        }
        return text.ToString().Trim() is { Length: > 0 } name ? name : "Unnamed entry";
    }

    public static StartupInventory Collect(IEnumerable<StartupSource> sources)
    {
        List<StartupEntry> entries = [];
        List<string> failed = [];
        bool truncated = false;
        foreach (var source in sources)
        {
            try
            {
                int count = 0;
                foreach (var raw in source.Names())
                {
                    if (++count > 100) { truncated = true; break; }
                    entries.Add(new(Label(raw), source.Label));
                }
            }
            catch (Exception e) when (e is SecurityException or UnauthorizedAccessException or IOException
                or ArgumentException or NotSupportedException)
            { failed.Add(source.Label); }
        }
        return new(entries.OrderBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase).ToArray(),
            failed.ToArray(), truncated);
    }
}
