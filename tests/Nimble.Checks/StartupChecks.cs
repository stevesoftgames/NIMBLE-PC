using System.IO;
using Nimble.Desktop;

internal static class StartupChecks
{
    public static void Run()
    {
        var folder = Directory.CreateTempSubdirectory("NimbleStartup-");
        try
        {
            var shortcut = Path.Combine(folder.FullName, "Sample.lnk");
            File.WriteAllText(shortcut, "fixture only");
            File.WriteAllText(Path.Combine(folder.FullName, "desktop.ini"), "ignored");
            Directory.CreateDirectory(Path.Combine(folder.FullName, "nested"));
            File.WriteAllText(Path.Combine(folder.FullName, "nested", "hidden.lnk"), "ignored");
            using var locked = File.Open(shortcut, FileMode.Open, FileAccess.Read, FileShare.None);
            var result = StartupInventory.Collect([
                new("Folder", () => StartupInventory.LocalFiles(folder.FullName)),
                new("Missing", () => StartupInventory.LocalFiles(Path.Combine(folder.FullName, "missing"))),
                new("Denied", () => throw new UnauthorizedAccessException()),
                new("Personal", () => ["Sample.lnk", " \t", "Line\n\u202Ebreak", new string('a', 120)])
            ]);
            if (result.Entries.Length != 5 || result.Truncated ||
                !result.Unavailable.SequenceEqual(["Missing", "Denied"]) ||
                result.Entries.Count(e => e.Name == "Sample.lnk") != 2 ||
                !result.Entries.Contains(new StartupEntry("Sample.lnk", "Folder")) ||
                !result.Entries.Any(e => e.Name == "Unnamed entry") ||
                result.Entries.Any(e => e.Name.Contains('\n') || e.Name.Contains('\u202E') || e.Name.Length > 101))
                throw new InvalidOperationException("Startup source isolation failed.");
            var many = StartupInventory.Collect([new("Large", () => Enumerable.Repeat("entry", 101))]);
            if (!many.Truncated || many.Entries.Length != 100 || StartupInventory.Collect([]).Entries.Length != 0)
                throw new InvalidOperationException("Startup list limits failed.");
            Console.WriteLine("PASS startup folders, locked shortcuts, missing and denied sources, labels and limits");
        }
        finally { folder.Delete(true); }
    }
}
