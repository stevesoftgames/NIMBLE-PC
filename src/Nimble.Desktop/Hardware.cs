using System.Runtime.InteropServices;
using System.Security;
using Nimble.Core;

namespace Nimble.Desktop;

public sealed record Hardware(string Computer, string Graphics, string Disks, Signal Domain)
{
    // Only local WMI SELECT queries. Keep each provider failure independent.
    private static List<T> Query<T>(string query, Func<dynamic, T> project, string scope = @"root\cimv2")
    {
        try
        {
            dynamic locator = Activator.CreateInstance(Type.GetTypeFromProgID("WbemScripting.SWbemLocator", true)!)!;
            dynamic service = locator.ConnectServer(".", scope);
            var rows = new List<T>();
            dynamic results = service.ExecQuery(query);
            int count = results.Count;
            for (int i = 0; i < count; i++)
                rows.Add(project(results.ItemIndex(i)));
            return rows;
        }
        catch (Exception e) when (e is COMException or UnauthorizedAccessException or SecurityException
            or InvalidCastException or FormatException or OverflowException or TypeLoadException
            or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        { return []; }
    }

    private static string Disk(dynamic row)
    {
        dynamic fields = row.Properties_;
        int? media = (int?)fields.Item("MediaType").Value;
        string kind = media switch { 3 => "HDD", 4 => "SSD", 5 => "Persistent memory", _ => "Disk" };
        var size = ulong.TryParse((string?)fields.Item("Size").Value, out ulong bytes) ? $" {bytes / 1e9:N0} GB" : "";
        return $"{kind}{size}   ·   {Diagnostics.Health((int?)fields.Item("HealthStatus").Value)}";
    }

    public static Hardware Scan()
    {
        var pc = Query<(string Description, Signal Domain)>(
            "SELECT Manufacturer,Model,NumberOfLogicalProcessors,PartOfDomain FROM Win32_ComputerSystem",
            r => ($"{r.Manufacturer} {r.Model}   ·   {r.NumberOfLogicalProcessors} logical processors",
                (bool?)r.PartOfDomain switch { true => Signal.Present, false => Signal.Absent, _ => Signal.Unknown }))
            .FirstOrDefault();
        var graphics = Query<string>("SELECT Name FROM Win32_VideoController", r => (string)r.Name);
        var disks = Query<string>("SELECT MediaType,Size,HealthStatus FROM MSFT_PhysicalDisk",
            Disk, @"root\Microsoft\Windows\Storage");
        return new(pc.Description ?? "Computer model unavailable",
            graphics.Count == 0 ? "Graphics unavailable" : "Graphics   ·   " + string.Join(", ", graphics),
            disks.Count == 0 ? "Physical drive health unavailable" :
                string.Join("\n", disks.Select((disk, i) => $"Drive {i + 1}   ·   {disk}")), pc.Domain);
    }

    public string Describe()
    {
        var signals = Policies.Scan(Domain);
        string List(Signal state) => string.Join(", ", signals.Where(p => p.Value == state).Select(p => p.Key));
        var found = List(Signal.Present);
        var missing = List(Signal.Unknown);
        var policy = found.Length == 0 ? "No management indicators found in completed checks." : $"Management indicators   ·   {found}";
        if (missing.Length > 0) policy += $"\nCould not verify   ·   {missing}";
        return $"{Computer}\n{Graphics}\n{Policies.Features()}\n\nWindows drive health report\n{Disks}\n\n{policy}\nPolicy checks are partial. All system changes stay blocked.";
    }
}

