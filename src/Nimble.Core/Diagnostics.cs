namespace Nimble.Core;

public enum Signal { Unknown, Absent, Present }

public static class Diagnostics
{
    public static Signal Combine(params Signal[] evidence) =>
        evidence.Contains(Signal.Present) ? Signal.Present :
        evidence.Length > 0 && evidence.All(s => s == Signal.Absent) ? Signal.Absent : Signal.Unknown;

    public static string Health(int? status) => status switch
    {
        0 => "Healthy",
        1 => "Warning",
        2 => "Unhealthy",
        _ => "Health unavailable"
    };
}

public readonly record struct Reading(ulong Idle, ulong Kernel, ulong User, ulong Total, ulong Available);

public sealed record Baseline(double Cpu, double Low, double High, double Memory, double Seconds)
{
    public const int Intervals = 5;

    public static Baseline? Calculate(IReadOnlyList<Reading> samples, double seconds)
    {
        if (samples.Count != Intervals + 1 || !double.IsFinite(seconds) || seconds is < 4.5 or > 7)
            return null;

        double busy = 0, total = 0, memory = 0, low = 100, high = 0;
        for (int i = 0; i < samples.Count; i++)
        {
            var current = samples[i];
            if (current.Total == 0 || current.Total != samples[0].Total || current.Available > current.Total)
                return null;
            memory += 100d * (current.Total - current.Available) / current.Total;
            if (i == 0) continue;

            var previous = samples[i - 1];
            if (current.Idle < previous.Idle || current.Kernel < previous.Kernel || current.User < previous.User)
                return null;
            // Windows kernel time includes idle time.
            double elapsed = (double)(current.Kernel - previous.Kernel) + (current.User - previous.User);
            ulong idle = current.Idle - previous.Idle;
            if (elapsed <= 0 || idle > current.Kernel - previous.Kernel) return null;
            double percent = 100 * (elapsed - idle) / elapsed;
            low = Math.Min(low, percent);
            high = Math.Max(high, percent);
            busy += elapsed - idle;
            total += elapsed;
        }
        return new(100 * busy / total, low, high, memory / samples.Count, seconds);
    }

    public string Summary => $"{Seconds:F1} s   ·   CPU {Cpu:F1}% (range {Low:F1}–{High:F1}%)   ·   RAM {Memory:F1}% in use";
}
