using Microsoft.Win32;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;

namespace Nimble.Desktop;

public static class Inventory
{
    private const string WindowsKey = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion";

    private static string? Read(string key, string name)
    {
        try { return Registry.GetValue(key, name, null) as string; }
        catch (Exception e) when (e is SecurityException or UnauthorizedAccessException or IOException)
        { return null; }
    }

    public static bool Supported() =>
        OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) &&
        RuntimeInformation.OSArchitecture == Architecture.X64 &&
        Read(WindowsKey, "InstallationType") == "Client";

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetPhysicallyInstalledSystemMemory(out ulong kilobytes);

    public static string Summary()
    {
        var edition = Read(WindowsKey, "EditionID") ?? "edition unavailable";
        var cpu = Read(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0",
                       "ProcessorNameString")?.Trim() ?? "Processor unavailable";
        var memory = GetPhysicallyInstalledSystemMemory(out var kb) && kb > 0
            ? $"{kb / 1048576d:0.#} GiB RAM" : Performance.UsableMemory();
        var storage = "Free space unavailable";
        try
        {
            var drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
            storage = $"{drive.AvailableFreeSpace / 1073741824d:N0} of {drive.TotalSize / 1073741824d:N0} GiB free on {drive.Name}";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or SecurityException) { }
        return $"Windows 11 {edition} x64   ·   Build {Environment.OSVersion.Version.Build}   ·   {memory}   ·   {storage}\n{cpu}";
    }
}
