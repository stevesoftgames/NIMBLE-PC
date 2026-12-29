using Nimble.Core;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Nimble.Desktop;

public static class Performance
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Memory
    {
        public uint Length, Load;
        public ulong Total, Available, PageTotal, PageFree, VirtualTotal, VirtualFree, Extended;
    }

    [DllImport("kernel32.dll")]
    private static extern bool GlobalMemoryStatusEx(ref Memory memory);

    [DllImport("kernel32.dll")]
    private static extern bool GetSystemTimes(out ulong idle, out ulong kernel, out ulong user);

    [DllImport("kernel32.dll")]
    private static extern ushort GetActiveProcessorGroupCount();

    public static string UsableMemory()
    {
        var memory = new Memory { Length = (uint)Marshal.SizeOf<Memory>() };
        return GlobalMemoryStatusEx(ref memory) && memory.Total > 0
            ? $"{memory.Total / 1073741824d:0.#} GiB usable RAM" : "Memory unavailable";
    }

    public static async Task<Baseline?> MeasureAsync(CancellationToken token)
    {
        if (GetActiveProcessorGroupCount() != 1) return null;
        var samples = new Reading[Baseline.Intervals + 1];
        var timer = Stopwatch.StartNew();
        for (int i = 0; i < samples.Length; i++)
        {
            if (i > 0) await Task.Delay(1000, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            var memory = new Memory { Length = (uint)Marshal.SizeOf<Memory>() };
            if (!GetSystemTimes(out var idle, out var kernel, out var user) ||
                !GlobalMemoryStatusEx(ref memory)) return null;
            samples[i] = new(idle, kernel, user, memory.Total, memory.Available);
        }
        return Baseline.Calculate(samples, timer.Elapsed.TotalSeconds);
    }
}
