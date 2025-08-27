using System.Globalization;
using System.Text.RegularExpressions;

namespace PiMonitor.Api.src.Common.Infrastructure.HostMetrics.PiHost;

internal sealed class ProcFsReader
{
    public static async Task<CpuTimes> ReadCpuAsync(CancellationToken ct)
    {
        var line = await ReadFirstLineAsync("/proc/stat", ct);
        // cpu  <user> <nice> <system> <idle> <iowait> <irq> <softirq> ...
        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        double Get(int i) => double.Parse(parts[i], CultureInfo.InvariantCulture);
        return new CpuTimes(
            User: Get(1), Nice: Get(2), System: Get(3), Idle: Get(4),
            Iowait: parts.Length > 5 ? Get(5) : 0,
            Irq: parts.Length > 6 ? Get(6) : 0,
            SoftIrq: parts.Length > 7 ? Get(7) : 0);
    }

    public async Task<MemInfo> ReadMemAsync(CancellationToken ct)
    {
        string[] lines = await File.ReadAllLinesAsync("/proc/meminfo", ct);
        long total = 0, available = 0;
        foreach (var l in lines)
        {
            if (l.StartsWith("MemTotal:")) total = ParseKb(l);
            else if (l.StartsWith("MemAvailable:")) available = ParseKb(l);
        }
        return new MemInfo(total, available);

        static long ParseKb(string line)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return long.Parse(parts[1], CultureInfo.InvariantCulture);
        }
    }

    public async Task<double?> TryReadTempCAsync(string path, CancellationToken ct)
    {
        try
        {
            var raw = (await File.ReadAllTextAsync(path, ct)).Trim();
            if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return Math.Round(v / 1000.0, 1);
        }
        catch { }
        return null;
    }


    private static async Task<string> ReadFirstLineAsync(string path, CancellationToken ct)
    {
        using var fs = File.OpenRead(path);
        using var sr = new StreamReader(fs);
        return await sr.ReadLineAsync() ?? string.Empty;
    }
}

